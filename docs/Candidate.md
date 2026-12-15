# Distant Echoes 0.1.0 • activation and first wait confirmed

Source [1aca7c0158b416a3129def788ee3f62305a3883f](https://github.com/NikichMods/DistantEchoes/commit/1aca7c0158b416a3129def788ee3f62305a3883f) on dev/0.1.0. [Windows policy CI](https://github.com/NikichMods/DistantEchoes/actions/runs/49471995023) passed its test step. Local SDK 8.0.426, [commands](Build.md) with --no-incremental for the Release build. Clean source, zero warnings, policy checks passed. Loader 0.1.0, assembly 0.1.0.0. DistantEchoes-0.1.0.dll SHA256 287FC9105FE4B87A0756FC8D97475F3950EB9274C3C03610410884A461782A86. Installed as one DistantEchoes.dll with identical hash while closed, conflicting Calm Act III 1.2.0 backed up outside loader. Configuration Manager 18.3 remains.

[Readiness and tradeoffs](Evidence.md). Installed HarmonyX 2.9.0 read the real methods. Iterator, wait and curve instruction counts changed 78→80, 41→44 and 153→155 respectively. All rejected truncated streams missing the required site. A separate Windows PowerShell .NET Framework dry run generated four of six hooks. DoNewRumble hit an interface method limitation and GetWaitTime an ECall restriction. Rebuilding during unpatch also failed in that environment. Keep partial hooks inert on setup failure. This does not establish Mono activation or failure. No game session observed yet.

## Live session, 2026-12-15

Installed hash matched. BepInEx loaded 0.1.0 and DE_ACTIVE confirmed setup on the expected MVID. DE_WAIT showed a native 91.6 s draw scaled to 458.0 s at 20%. The saved configuration subsequently showed Frequency 100. A change does not reschedule an existing WaitForSeconds. Only the first draw is logged, so later timing and resets cannot be inferred. No DE_FIRST or plugin failure at this live snapshot (BepInEx log SHA256 80C63303F6587327B58BE509DC510C0A09A4B22B8D28BA7FC88CBFA0F5420B1C). Player reported no audible cry yet.

The same session subsequently recorded DE_FIRST scheduled=true sound=30 shake=25 image=50, coinciding with the player's report of the event (BepInEx snapshot SHA256 B23697B104D7CBEDEE1D026CE782C658FF833CB3310C57A8451AF30CA4EB2138). Scheduled entry confirmed. Frequency was saved at 100 but the effective draw is unknown. The marker precedes playback and does not measure final gains.

Next collect listening impressions and check natural exploration at 20%, transitions and recovery. Check forced effects, Bay variants and invariants when encountered. No stable promotion or release.

### First listening feedback

At saved Frequency 100 the player heard a quieter, somewhat more distant cry. Duration and sustained gamepad vibration still made the event feel intrusive. No clear separate assessment of image or music attenuation. No acceptance. Investigate shorter perceived duration and weaker controller feedback while preserving native scheduling and event timing. No new settings agreed yet. See [host timing and vibration](https://github.com/NikichMods/SilksongResearch/blob/main/docs/WorldRumble.md#duration-and-controller-feedback).
