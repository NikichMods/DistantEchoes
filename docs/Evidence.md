# First candidate readiness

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
