# Implementation evidence

## 0.1.4 Sea of Sorrow only

READY for narrowing all six settings and Quick test. The verified [zone inputs](https://github.com/NikichMods/SilksongResearch/blob/main/docs/WorldRumble.md#map-zones-and-local-overrides) and 0.1.3 owner paths below still apply on the same assembly hash. Require map zone 14, 42, 43 or 44 at a fresh draw and at scheduled entry. Keep native initial and repeat gaps, volume, motion, alpha, duration and controller strength everywhere else, including unknown zones. Forced calls clear the binding even inside the sea. No new hooks.

OnSceneStarted can crossfade the source and return without replacing a running wait. Preserve already issued waits and finish the active event with its original scope. Reclassify on the next scheduled entry regardless of the previous wait. Never force a restart or revive a faded sound at a border. Test both crossing directions, every known zone, forced reuse, and quick gaps on and off. Check actual region logs and listen through a border in game.

READY for a single settings section. Use six native Config.Bind ranges under the same Sea of Sorrow keys, retaining the agreed trial defaults. Drop layout state, custom drawing and menu refresh. Old unbound sections are ignored. Test the resulting entry count, units, reset defaults and persistence with installed BepInEx and Configuration Manager. Earlier gate records below are historical.

## 0.1.3 pre-implementation gates

- READY for zone routing. On the inspected MVID, GameManager.UnsafeInstance returns the singleton field. GetCurrentMapZoneEnum returns the scene zone used by CanRumbleInScene. Resolve only on eligible gap draws and scheduled starts. Map 37 to Abyss, 14 and 42–44 to Sea of Sorrow, remaining known zones to Main world. Missing or unknown zones leave native inputs alone. The six consumers remain the verified gap, gain, shake, image, duration and controller paths below. Keep one profile for an active scheduled event even through crossfades. A forced call invalidates the association. Check routing, transitions, unknown zone and forced reuse in tests. Verify actual DE_WAIT and DE_FIRST in each region and listen through a transition.
- READY for independent F1 sections. Installed Configuration Manager 18.3 DrawSinglePlugin collapses only entire plugins. ConfigSettingEntry reads tags via SetFromAttributes. CollectSettings filters Browsable, BuildFilteredSettingList groups by Category and orders by descending Order. Use the supported CustomDrawer for disclosure buttons only. Refresh through public BuildSettingList on the next frame, outside the current layout. Use the native range editor and reset. Show raw percent numbers with units in names because the built-in percentage display normalizes against the minimum of 1. No patches to manager code or mouse input. Without the adapter keep all values in separate config sections. Test actual tag interpretation and storage locally, then exercise independent opening and persistence in F1.

## 0.1.2 quick listening gate

READY for a temporary F1 switch on the verified gap input. Comparing perceived fade and controller strength requires repeated real events. The vanilla 45–280 s draw and resets on room changes make this slow even at 100%. ForceRumble and DoRumbleNow would bypass scheduled classification. Expanding the slider for a five-second upper bound would require 5600% and make small frequency changes awkward.

Use the existing target, origin and enabled checks before substituting a five-second gap for an eligible draw. GetWaitTime still adds original clip length, writes timestamps and returns the coroutine wait. Keep scene eligibility, prevention, forced calls, overlap rules and native broadcasts. No new hooks, menu drawing, save writes or timer cancellation. Reset the opt-in at startup. Verify normal, test, disabled, unrelated and forced cases in policy tests. In game, compare DE_WAIT on mode changes, DE_FIRST, DE_TIMING and DE_FADED and listen to consecutive cries. A fast run cannot establish ordinary pacing. Remove the trial control before stable promotion unless separately adopted.

[Static evidence and host identity](https://github.com/NikichMods/SilksongResearch/blob/main/docs/WorldRumble.md). Target inspected Steam 1.1.33404 including Bay and undersea bindings. No runtime acceptance yet.

[ShutUpGMS](https://github.com/Tisawesomeness/ShutUpGMS/blob/HEAD/ShutUpGMS.cs) skips the common method. Installed [Calm Act III](https://www.nexusmods.com/hollowknightsilksong/mods/1476) 1.2.0 metadata targets prevention and DoNewRumble, also has unrelated gameplay patches. Avoid both combinations. No third-party implementation or assets imported.

## Pre-implementation gates

Only persistent WorldRumbleManager with the black thread register and one matching roar entry on the inspected build. Use a one-shot marker immediately before the iterator call. Each DoNewRumble consumes it, clearing eligibility for forced calls even on the same manager. Keep scene switching, natural cancellation, play duration, prevention, event thresholds, particles, wind, saves and gameplay untouched. Exact MVID required because private iterator and serialized semantics cannot be inferred by name. Check instruction matches before activation, keep hooks inert on setup failure. Recheck assets on updates.

| Property | Gate and native consumption | Live check |
|---|---|---|
| Frequency | READY. Scale only the GetWaitTime random gap before addition, timestamps and yield. Zero clip time covers initial and resumed draws. Leave scene-local first draws and forced duration calls alone. No random veto. | Check sampled gap then listen in one eligible room. Room transitions reset waits, so 20% is a rate hypothesis. |
| Combined sound | READY. Multiply GetVolumeMultiplier for scheduled owner only, preserving all native source and crossfade factors up to UpdateVolume. Trial 30% prioritizes cry. | Listen to onset, tail and room change, compare 100%. |
| Camera | READY. Scale OnProcessMagnitude output before offset calculation, after native modifiers, independent of curve callbacks. | Compare motion at 25% and 100% with same base game shake setting. |
| Image | READY. Scale only FadeWithRumble AlphaSelf argument inside the curve callback. No global setting or threshold edits. | Compare transient contrast and saturation in base zone, check recovery. |
| Separate stems, music | BLOCKED. One combined clip. No isolated music control in manager or confirmed listener chain. | Assess residual ducking. No mixer or event suppression. |

Reject shared amplitude edits because of nonvisual consumers. Revisit spectral changes only after listening. A longer native gap may make events rare during fast traversal. Reconsider tuning before adding scheduling logic.

## Second candidate gates before implementation

[Timing and vibration](https://github.com/NikichMods/SilksongResearch/blob/main/docs/WorldRumble.md#duration-and-controller-feedback), same assembly hash. Keep the scheduled manager boundary above. DoNewRumble passes its own OnProcessMagnitude delegate and the clip length to the nested CameraShake.Setup. Bind only that instance by delegate target. Clear the binding before the next event on the same manager, including forced calls. Other managers and shared emitters stay untouched.

- READY for vibration. CameraShakeTracker.UpdateShake passes GetVibrationStrength to VibrationEmission.SetStrength. Multiply this one shake's curve result, keeping the native zone scaling and mixer. Test 15% and zero on the target, with ordinary gamepad feedback as control.
- READY for perceived duration. The tracker advances ElapsedTime, updates vibration, then supplies the same time to GetOffsetAndRotation before CurveEvaluated drives volume and image and GetTargetOffset reads motion. Apply a smooth falling multiplier only to the four presentation gains, independently evaluating vibration at its own callback time. No change to the shared curve, threshold broadcasts, particles, music, cancellation, clip length, waits or forced effects. Changing GetLength would move game timing without stopping audio. Check onset, smooth tail and no resurgence through the original clip length, including a room transition. At 100% bypass the additional fade. Verify in-game under normal camera settings. A suppressed camera update or source change still needs live observation.
