// SPDX-License-Identifier: MPL-2.0
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;

namespace DistantEchoes
{
    [BepInPlugin(Id, "Distant Echoes", Build.Version)]
    [BepInIncompatibility("local.silksong.calmact3")]
    [BepInIncompatibility("com.tisawesomeness.shutupgms")]
    public sealed class Plugin : BaseUnityPlugin
    {
        private const string Id = "NikichMods.DistantEchoes";
        private static readonly Scope Events = new Scope();
        private static SeaSettings settings;
        private static MethodInfo gameInstance, mapZone;
        private static FieldInfo local, group, signal, entries, start, stop;
        private static ManualLogSource log;
        private static ConfigEntry<bool> quickTest;
        private static int lastReportedRate;
        private static bool reportedEvent, reportedTiming, reportedFade, motorScaled, reportedOutside;

        private void Awake()
        {
            log = Logger;
            var harmony = new Harmony(Id);
            try
            {
                var host = AccessTools.TypeByName("WorldRumbleManager");
                var identity = host?.Module.ModuleVersionId.ToString();
                if (identity != Scope.Host)
                {
                    log.LogWarning($"DE_HOST mvid={identity ?? "missing"} fallback=vanilla unsupported build");
                    return;
                }
                var manager = host.Assembly.GetType("GameManager", true);
                gameInstance = Method(manager, "get_UnsafeInstance");
                mapZone = Method(manager, "GetCurrentMapZoneEnum");
                settings = new SeaSettings(Config);
                quickTest = Config.Bind("Testing", "Quick test", false,
                    "5-second gaps in Sea of Sorrow only. Enable before room entry. Resets on restart.");
                // BepInEx persists edits immediately. Never resume a listening trial on startup.
                quickTest.Value = false;

                local = Field(host, "isInScene");
                group = Field(host, "sceneRumbleGroup");
                signal = Field(group.FieldType, "SendEventToRegister");
                entries = Field(group.FieldType, "Rumbles");
                var entry = entries.FieldType.GetElementType();
                start = Field(entry, "SendEventOver");
                stop = Field(entry, "SendEventUnder");

                var iterator = host.GetNestedType("<DoRumbles>d__57", BindingFlags.NonPublic);
                harmony.Patch(Method(iterator, "MoveNext"), transpiler: Hook(nameof(MarkCall)));
                harmony.Patch(Method(host, "DoNewRumble"), prefix: Hook(nameof(Begin)));
                harmony.Patch(Method(host, "GetWaitTime"), transpiler: Hook(nameof(Wait)));
                harmony.Patch(Method(host, "GetVolumeMultiplier"), postfix: Hook(nameof(Volume)));
                harmony.Patch(Method(host, "OnProcessMagnitude"), postfix: Hook(nameof(Motion)));
                harmony.Patch(Method(host, "OnRumbleCurveEvaluated"), transpiler: Hook(nameof(Fade)));
                var effect = host.GetNestedType("CameraShake", BindingFlags.NonPublic)
                    ?? throw new TypeLoadException("WorldRumbleManager.CameraShake");
                harmony.Patch(Method(effect, "Setup"), postfix: Hook(nameof(BindShake)));
                harmony.Patch(Method(effect, "GetOffsetAndRotation"), prefix: Hook(nameof(Advance)));
                harmony.Patch(Method(effect, "GetVibrationStrength"), postfix: Hook(nameof(Controller)));
                Events.Enabled = true;
                log.LogInfo($"DE_ACTIVE version={Build.Version} mvid={identity} scope=SeaOfSorrow rate={settings.Frequency.Value}");
            }
            catch (Exception ex)
            {
                Events.Enabled = false;
                log.LogError($"DE_SETUP fallback=vanilla hooks=inert {ex}");
                // Inert hooks are safe even if Harmony cannot rebuild the failed method.
            }
        }

        private static MethodInfo Method(Type owner, string name) =>
            AccessTools.DeclaredMethod(owner, name) ?? throw new MissingMethodException(name);
        private static FieldInfo Field(Type owner, string name) =>
            AccessTools.DeclaredField(owner, name) ?? throw new MissingFieldException(name);
        private static HarmonyMethod Hook(string name) => new HarmonyMethod(Method(typeof(Plugin), name));
        private static CodeInstruction Call(string name) =>
            new CodeInstruction(OpCodes.Call, Method(typeof(Plugin), name));

        // Keep the host's call, random draw and alpha setter. Insert only at unique sites.
        private static IEnumerable<CodeInstruction> MarkCall(IEnumerable<CodeInstruction> instructions)
        {
            var code = instructions.ToList();
            int i = Enumerable.Range(1, code.Count - 1).Single(n =>
                code[n].operand is MethodInfo m && m.Name == "DoNewRumble" &&
                code[n - 1].opcode == OpCodes.Ldloc_1);
            code.InsertRange(i, new[] { new CodeInstruction(OpCodes.Dup), Call(nameof(Schedule)) });
            return code;
        }

        private static IEnumerable<CodeInstruction> Wait(IEnumerable<CodeInstruction> instructions)
        {
            var code = instructions.ToList();
            int i = Enumerable.Range(0, code.Count - 2).Single(n =>
                code[n].operand is MethodInfo m && m.Name == "GetRandomValue" &&
                code[n + 1].opcode == OpCodes.Ldarg_1 && code[n + 2].opcode == OpCodes.Add);
            code.InsertRange(i + 1, new[] { new CodeInstruction(OpCodes.Ldarg_0),
                new CodeInstruction(OpCodes.Ldarg_1), Call(nameof(Gap)) });
            return code;
        }

        private static IEnumerable<CodeInstruction> Fade(IEnumerable<CodeInstruction> instructions)
        {
            var code = instructions.ToList();
            int i = Enumerable.Range(2, code.Count - 2).Single(n =>
                code[n].operand is MethodInfo m && m.Name == "set_AlphaSelf" &&
                code[n - 1].opcode == OpCodes.Ldarg_1 &&
                code[n - 2].operand is FieldInfo f && f.Name == "FadeWithRumble");
            code.InsertRange(i, new[] { new CodeInstruction(OpCodes.Ldarg_0), Call(nameof(Alpha)) });
            return code;
        }

        private static int TargetZone(object owner)
        {
            if (!Events.Enabled) return 0;
            try
            {
                var selected = group.GetValue(owner);
                if (selected == null || !(entries.GetValue(selected) is Array list) || list.Length != 1)
                    return 0;
                var entry = list.GetValue(0);
                if (!Scope.Matches((bool)local.GetValue(owner), (string)signal.GetValue(selected),
                    (string)start.GetValue(entry), (string)stop.GetValue(entry))) return 0;
                var game = gameInstance.Invoke(null, null);
                return game == null ? 0 : Convert.ToInt32(mapZone.Invoke(game, null));
            }
            catch (Exception ex)
            {
                Events.Enabled = false;
                log.LogError($"DE_SCOPE action=disabled-for-session fallback=vanilla {ex}");
                return 0;
            }
        }

        private static void Schedule(object owner) => Events.Schedule(owner);
        private static void Begin(object __instance)
        {
            int zone = Events.Scheduled(__instance) ? TargetZone(__instance) : 0;
            Events.Begin(__instance, zone);
            if (!reportedEvent && Events.Applies(__instance))
            {
                reportedEvent = true;
                log.LogInfo($"DE_FIRST zone={zone} scheduled=true sound={settings.Sound.Value} shake={settings.Shake.Value} image={settings.Image.Value}");
            }
        }

        private static float Gap(float seconds, object owner, float clip)
        {
            if (!Events.Enabled) return seconds;
            int zone = TargetZone(owner);
            bool initial = clip == 0;
            if (!Events.CanAdjustGap(owner, initial, zone))
            {
                if (!reportedOutside && zone > 0 && !Scope.IsSea(zone))
                {
                    reportedOutside = true;
                    log.LogInfo($"DE_OUTSIDE zone={zone} gap={seconds:F1} action=unchanged");
                }
                return seconds;
            }
            bool quick = quickTest.Value;
            int rate = settings.Frequency.Value;
            var result = Events.Gap(owner, initial, zone, seconds, rate, quick);
            int mode = quick ? -1 : rate;
            if (mode != lastReportedRate)
            {
                lastReportedRate = mode;
                log.LogInfo($"DE_WAIT zone={zone} native={seconds:F1} adjusted={result:F1} rate={rate} quick={quick} clip={clip:F2}");
            }
            return result;
        }

        private static void BindShake(object __instance, float newLength, Func<float, float> onProcessMagnitude)
        {
            var owner = onProcessMagnitude?.Target;
            if (!Events.Applies(owner)) return;
            Events.Bind(owner, __instance, newLength, settings.Duration.Value);
            motorScaled = false;
            if (!reportedTiming)
            {
                reportedTiming = true;
                log.LogInfo($"DE_TIMING clipSeconds={newLength:F2} duration={settings.Duration.Value} vibration={settings.Vibration.Value}");
            }
        }

        private static void Advance(object __instance, float elapsedTime)
        {
            if (Events.Advance(__instance, elapsedTime) && !reportedFade)
            {
                reportedFade = true;
                log.LogInfo($"DE_FADED elapsedSeconds={elapsedTime:F2} motorScaled={motorScaled}");
            }
        }

        private static void Controller(object __instance, float timeElapsed, ref float __result)
        {
            float input = __result;
            __result = Events.Vibration(__instance, timeElapsed, __result, settings.Vibration.Value);
            if (__result < input) motorScaled = true;
        }

        private static void Volume(object __instance, ref float __result) =>
            __result = Events.Gain(__instance, __result, settings.Sound.Value);
        private static void Motion(object __instance, ref float __result) =>
            __result = Events.Gain(__instance, __result, settings.Shake.Value);
        private static float Alpha(float value, object owner) => Events.Gain(owner, value, settings.Image.Value);
    }
}
