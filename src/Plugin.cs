// SPDX-License-Identifier: MPL-2.0
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using BepInEx;
using BepInEx.Bootstrap;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;

namespace DistantEchoes
{
    [BepInPlugin(Id, "Distant Echoes", Build.Version)]
    [BepInDependency(ManagerId, BepInDependency.DependencyFlags.SoftDependency)]
    [BepInIncompatibility("local.silksong.calmact3")]
    [BepInIncompatibility("com.tisawesomeness.shutupgms")]
    public sealed class Plugin : BaseUnityPlugin
    {
        private const string Id = "NikichMods.DistantEchoes";
        private static readonly Scope Events = new Scope();
        private const string ManagerId = "com.bepis.bepinex.configurationmanager";
        private static readonly Dictionary<Region, Profile> Profiles = new Dictionary<Region, Profile>();
        private static MethodInfo gameInstance, mapZone;
        private static Profile active;
        private static Region lastWait, lastEvent;
        private static FieldInfo local, group, signal, entries, start, stop;
        private static ManualLogSource log;
        private static ConfigEntry<bool> quickTest;
        private static int lastReportedRate;
        private static bool reportedTiming, reportedFade, motorScaled;
        private Action rebuild;
        private bool queued;

        private Action FindRefresh()
        {
            if (!Chainloader.PluginInfos.TryGetValue(ManagerId, out var info)) return null;
            try
            {
                var manager = info.Instance;
                var method = manager.GetType().GetMethod("BuildSettingList", Type.EmptyTypes);
                rebuild = (Action)method.CreateDelegate(typeof(Action), manager);
                return QueueRefresh;
            }
            catch (Exception ex)
            {
                log.LogWarning($"DE_MENU fallback=expanded {ex.Message}");
                return null;
            }
        }

        private void QueueRefresh()
        {
            if (queued || rebuild == null) return;
            queued = true;
            StartCoroutine(RefreshNextFrame());
        }

        private System.Collections.IEnumerator RefreshNextFrame()
        {
            yield return null; // Finish the current IMGUI pass before rebuilding its list.
            queued = false;
            try { rebuild(); }
            catch (Exception ex)
            {
                rebuild = null;
                log.LogWarning($"DE_MENU action=reopen-F1 {ex.Message}");
            }
        }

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
                var refresh = FindRefresh();
                foreach (var region in new[] { Region.Abyss, Region.World, Region.Sea })
                    Profiles.Add(region, new Profile(Config, region, refresh));
                quickTest = Config.Bind("Testing", "Quick test", false,
                    "5-second gaps. Enable before room entry. Resets on restart.");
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
                log.LogInfo($"DE_ACTIVE version={Build.Version} mvid={identity} profiles={Profiles.Count} foldouts={refresh != null}");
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

        private static Region Resolve(object owner)
        {
            if (!Events.Enabled) return Region.Unknown;
            try
            {
                var selected = group.GetValue(owner);
                if (selected == null || !(entries.GetValue(selected) is Array list) || list.Length != 1)
                    return Region.Unknown;
                var entry = list.GetValue(0);
                if (!Scope.Matches((bool)local.GetValue(owner), (string)signal.GetValue(selected),
                    (string)start.GetValue(entry), (string)stop.GetValue(entry))) return Region.Unknown;
                var game = gameInstance.Invoke(null, null);
                return game == null ? Region.Unknown : Preset.FromZone(Convert.ToInt32(mapZone.Invoke(game, null)));
            }
            catch (Exception ex)
            {
                Events.Enabled = false;
                log.LogError($"DE_SCOPE action=disabled-for-session fallback=vanilla {ex}");
                return Region.Unknown;
            }
        }

        private static void Schedule(object owner) => Events.Schedule(owner);
        private static void Begin(object __instance)
        {
            Events.Begin(__instance, Events.Scheduled(__instance) ? Resolve(__instance) : Region.Unknown);
            if (!Events.Applies(__instance)) return;
            active = Profiles[Events.Current];
            if (lastEvent != Events.Current)
            {
                lastEvent = Events.Current;
                reportedTiming = reportedFade = false;
                log.LogInfo($"DE_FIRST region={lastEvent} scheduled=true sound={active.Sound.Value} shake={active.Shake.Value} image={active.Image.Value}");
            }
        }

        private static float Gap(float seconds, object owner, float clip)
        {
            var region = clip == 0 ? Resolve(owner) : Events.Current;
            if (region == Region.Unknown || !Events.CanAdjustGap(owner, clip == 0, true)) return seconds;
            bool quick = quickTest.Value;
            int currentRate = Profiles[region].Frequency.Value;
            var result = Events.Gap(owner, clip == 0, true, seconds, currentRate, quick);
            int mode = quick ? -1 : currentRate;
            if (mode != lastReportedRate || region != lastWait)
            {
                lastWait = region;
                lastReportedRate = mode;
                log.LogInfo($"DE_WAIT region={region} native={seconds:F1} adjusted={result:F1} rate={currentRate} quick={quick} clip={clip:F2}");
            }
            return result;
        }

        private static void BindShake(object __instance, float newLength, Func<float, float> onProcessMagnitude)
        {
            var owner = onProcessMagnitude?.Target;
            if (!Events.Applies(owner)) return;
            Events.Bind(owner, __instance, newLength, active.Duration.Value);
            motorScaled = false;
            if (!reportedTiming)
            {
                reportedTiming = true;
                log.LogInfo($"DE_TIMING region={lastEvent} clipSeconds={newLength:F2} duration={active.Duration.Value} vibration={active.Vibration.Value}");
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
            __result = Events.Vibration(__instance, timeElapsed, __result, active?.Vibration.Value ?? 100);
            if (__result < input) motorScaled = true;
        }

        private static void Volume(object __instance, ref float __result) =>
            __result = Events.Gain(__instance, __result, active?.Sound.Value ?? 100);
        private static void Motion(object __instance, ref float __result) =>
            __result = Events.Gain(__instance, __result, active?.Shake.Value ?? 100);
        private static float Alpha(float value, object owner) => Events.Gain(owner, value, active?.Image.Value ?? 100);
    }
}
