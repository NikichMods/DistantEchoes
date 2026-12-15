# Distant Echoes 0.1.4 • installed, Sea of Sorrow gameplay pending

[Source 7ff47c921ec7138ae81cda2c3f4a361798dd235e](https://github.com/NikichMods/DistantEchoes/commit/7ff47c921ec7138ae81cda2c3f4a361798dd235e) on dev/0.1.4. [Windows policy CI](https://github.com/NikichMods/DistantEchoes/actions/runs/49588227968) passed. Local SDK 8.0.426, [commands](Build.md) with --no-incremental, clean source and zero warnings. Loader 0.1.4, assembly 0.1.4.0. DistantEchoes-0.1.4.dll SHA256 60CF633D2ACABC3D0594B4ECD85D23FF43C7C3C1B9E5884B08F74F6F78BCFE8B. Installed one matching DistantEchoes.dll while closed. Preserved previous binary and config outside loader.

Local checks passed for all known zones and unknown inputs, quick and ordinary draws, border crossings, forced reuse, fade and controller scaling. Configuration Manager 18.3 read the six controls in an isolated file. Defaults, ignored legacy sections and persistence passed. HarmonyX matched all three target sites and rejected each missing site. The last observed game session used 0.1.2. [F1, listening, controller and border checks](Build.md) remain pending. No gameplay acceptance or release.

## 0.1.3 • superseded before observed gameplay

[Source 599348f3e2948c8018cf18f299a345d6055fa717](https://github.com/NikichMods/DistantEchoes/commit/599348f3e2948c8018cf18f299a345d6055fa717) on dev/0.1.3. [Windows policy CI](https://github.com/NikichMods/DistantEchoes/actions/runs/49478667509) passed. Local SDK 8.0.426, [commands](Build.md) with --no-incremental, clean source and zero warnings. Loader 0.1.3, assembly 0.1.3.0. DistantEchoes-0.1.3.dll SHA256 BDAF99A7A34827001ECA3BD4EA5A18DF9BDB1CE5002B3F8029BD7FF9ABDFD45F. Installed one matching DistantEchoes.dll while closed. Preserved previous binary and config outside loader.

Local checks covered zone routing, defaults, scheduled and forced reuse, timing, gains, controller, three matching IL sites and missing-site rejection. CheckProfiles.ps1 verified all eight combinations using the installed manager's settings metadata, including independent edits and reload, plus plain config fallback. No Unity rendering or actual zone traversal verified yet. Next [F1 and listening check](Build.md). No stable promotion or release.

## 0.1.2 • live listening trial

[Source 4bdd013dfd186f9721f6ab2a7c7c7913b0cdf21b](https://github.com/NikichMods/DistantEchoes/commit/4bdd013dfd186f9721f6ab2a7c7c7913b0cdf21b) on dev/0.1.2. [Windows policy CI](https://github.com/NikichMods/DistantEchoes/actions/runs/49475630209) passed. Local SDK 8.0.426, [commands](Build.md) with --no-incremental, clean source and zero warnings. Loader 0.1.2, assembly 0.1.2.0. DistantEchoes-0.1.2.dll SHA256 38D2CBA401C7E64653D9E923F9A8E406DDC01B8DF4235340155433EED873D9DB. Previous copy preserved outside loader. Installed one matching DistantEchoes.dll while closed, Frequency 100 unchanged.

Quick test, normal and excluded waits, duration and controller checks passed. Three existing IL injection sites matched and rejected truncated input. Isolated BepInEx 5.4.23.2 config round trip verified clearing the test switch preserves Frequency 100. Configuration Manager 18.3 owns the hover tooltip via SettingsWindow and DrawTooltip. Persistence away from the setting has not been reproduced.

Live 2026-12-15, installed hash matched. BepInEx snapshot SHA256 7F82A60A8DC1C37F78739B74607634955C34D7E823672DDDCC0486CDA3F6C947. DE_WAIT showed 221.5 s unchanged, then 154.9 → 5 s with Quick test and later 190.8 s unchanged with it off. Scheduled start confirmed. First 9.40 s clip bound with Duration 60 and Vibration 15, DE_FADED at 5.65 s with motorScaled=True. This proves an adjusted request, not measured motor output. The preferred settings subsequently saved (see Design) differ from this first logged event. No formal acceptance or release.

## 0.1.1 • superseded before observed gameplay

[Source 434c01ecb53ada83b5698cb33d97bd57219800d4](https://github.com/NikichMods/DistantEchoes/commit/434c01ecb53ada83b5698cb33d97bd57219800d4) on dev/0.1.1. [Windows policy CI](https://github.com/NikichMods/DistantEchoes/actions/runs/49474934472) passed. Local SDK 8.0.426, [build commands](Build.md) with --no-incremental, clean source, zero warnings. Loader 0.1.1, assembly 0.1.1.0. DistantEchoes-0.1.1.dll SHA256 0A122D921FDA738746E5381DD20E3B98D18A2EF961B3E98E760EBE3984849968. Verified the previous payload outside the loader and installed one matching DistantEchoes.dll while closed. Saved Frequency 100 preserved.

All four clip durations passed envelope, synchronized controller, unrelated shake, forced reuse, mute, bypass and timing tests. Checked the three existing IL sites and rejection of truncated inputs with installed HarmonyX. New Setup, GetOffsetAndRotation and GetVibrationStrength hook signatures verified against the game by reflection in modern .NET. Legacy Windows .NET Framework cannot load the nested type due to an interface method, so this is not a full hook execution test. Check activation, DE_TIMING and DE_FADED in Unity. Assess 60% duration, 15% controller feedback and smooth recovery using [the listening check](Build.md). No acceptance or release.

## 0.1.0 • historical activation and first wait confirmed

Source [1aca7c0158b416a3129def788ee3f62305a3883f](https://github.com/NikichMods/DistantEchoes/commit/1aca7c0158b416a3129def788ee3f62305a3883f) on dev/0.1.0. [Windows policy CI](https://github.com/NikichMods/DistantEchoes/actions/runs/49471995023) passed its test step. Local SDK 8.0.426, [commands](Build.md) with --no-incremental for the Release build. Clean source, zero warnings, policy checks passed. Loader 0.1.0, assembly 0.1.0.0. DistantEchoes-0.1.0.dll SHA256 287FC9105FE4B87A0756FC8D97475F3950EB9274C3C03610410884A461782A86. Installed as one DistantEchoes.dll with identical hash while closed, conflicting Calm Act III 1.2.0 backed up outside loader. Configuration Manager 18.3 remains.

[Readiness and tradeoffs](Evidence.md). Installed HarmonyX 2.9.0 read the real methods. Iterator, wait and curve instruction counts changed 78→80, 41→44 and 153→155 respectively. All rejected truncated streams missing the required site. A separate Windows PowerShell .NET Framework dry run generated four of six hooks. DoNewRumble hit an interface method limitation and GetWaitTime an ECall restriction. Rebuilding during unpatch also failed in that environment. Keep partial hooks inert on setup failure. This does not establish Mono activation or failure. No game session observed yet.

## Live session, 2026-12-15

Installed hash matched. BepInEx loaded 0.1.0 and DE_ACTIVE confirmed setup on the expected MVID. DE_WAIT showed a native 91.6 s draw scaled to 458.0 s at 20%. The saved configuration subsequently showed Frequency 100. A change does not reschedule an existing WaitForSeconds. Only the first draw is logged, so later timing and resets cannot be inferred. No DE_FIRST or plugin failure at this live snapshot (BepInEx log SHA256 80C63303F6587327B58BE509DC510C0A09A4B22B8D28BA7FC88CBFA0F5420B1C). Player reported no audible cry yet.

The same session subsequently recorded DE_FIRST scheduled=true sound=30 shake=25 image=50, coinciding with the player's report of the event (BepInEx snapshot SHA256 B23697B104D7CBEDEE1D026CE782C658FF833CB3310C57A8451AF30CA4EB2138). Scheduled entry confirmed. Frequency was saved at 100 but the effective draw is unknown. The marker precedes playback and does not measure final gains.

Next collect listening impressions and check natural exploration at 20%, transitions and recovery. Check forced effects, Bay variants and invariants when encountered. No stable promotion or release.

### First listening feedback

At saved Frequency 100 the player heard a quieter, somewhat more distant cry. Duration and sustained gamepad vibration still made the event feel intrusive. No clear separate assessment of image or music attenuation. No acceptance. Investigate shorter perceived duration and weaker controller feedback while preserving native scheduling and event timing. No new settings agreed yet. See [host timing and vibration](https://github.com/NikichMods/SilksongResearch/blob/main/docs/WorldRumble.md#duration-and-controller-feedback).
