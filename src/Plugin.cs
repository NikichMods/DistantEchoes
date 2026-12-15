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
        private static ConfigEntry<int> rate, audio, shake, image;
        private static FieldInfo local, group, signal, entries, start, stop;
        private static ManualLogSource log;
        private static bool reportedGap, reportedEvent;

        private ConfigEntry<int> Percent(string key, int value, string help, int min = 0) =>
            Config.Bind("Act III", key, value, new ConfigDescription(help, new AcceptableValueRange<int>(min, 100)));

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
                rate = Percent("Frequency", 20, "Percent of native rate. Applies at the next wait or room entry.", 1);
                audio = Percent("Sound", 30, "Combined cry and rumble volume in percent.");
                shake = Percent("Shake", 25, "Camera offset strength in percent.");
                image = Percent("Image", 50, "Transient contrast and desaturation in percent where present.");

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
                Events.Enabled = true;
                log.LogInfo($"DE_ACTIVE version={Build.Version} mvid={identity} rate={rate.Value} sound={audio.Value} shake={shake.Value} image={image.Value}");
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

        private static bool Target(object owner)
        {
            if (!Events.Enabled) return false;
            try
            {
                var selected = group.GetValue(owner);
                if (selected == null || !(entries.GetValue(selected) is Array list) || list.Length != 1)
                    return false;
                var entry = list.GetValue(0);
                return Scope.Matches((bool)local.GetValue(owner), (string)signal.GetValue(selected),
                    (string)start.GetValue(entry), (string)stop.GetValue(entry));
            }
            catch (Exception ex)
            {
                Events.Enabled = false;
                log.LogError($"DE_SCOPE action=disabled-for-session fallback=vanilla {ex}");
                return false;
            }
        }

        private static void Schedule(object owner) => Events.Schedule(owner);
        private static void Begin(object __instance)
        {
            Events.Begin(__instance, Target(__instance));
            if (!reportedEvent && Events.Applies(__instance))
            {
                reportedEvent = true;
                log.LogInfo($"DE_FIRST scheduled=true sound={audio.Value} shake={shake.Value} image={image.Value}");
            }
        }

        private static float Gap(float seconds, object owner, float clip)
        {
            bool target = Target(owner);
            var result = Events.Gap(owner, clip == 0, target, seconds, rate.Value);
            if (target && !reportedGap)
            {
                reportedGap = true;
                log.LogInfo($"DE_WAIT native={seconds:F1} adjusted={result:F1} rate={rate.Value}");
            }
            return result;
        }

        private static void Volume(object __instance, ref float __result) =>
            __result = Events.Gain(__instance, __result, audio.Value);
        private static void Motion(object __instance, ref float __result) =>
            __result = Events.Gain(__instance, __result, shake.Value);
        private static float Alpha(float value, object owner) => Events.Gain(owner, value, image.Value);
    }
}
