# Build and validation

## 0.1.3 regional check

F1 → Distant Echoes → Regions. Toggle [+] or [-] beside Abyss, Main world and Sea of Sorrow. Each button changes visibility only. Start with Main world open. Open all three, edit one value, close and reopen the section and check that other regions are unchanged. Reset the changed value. Existing Act III entries in older config files are inactive.

Check DE_ACTIVE foldouts=True, then DE_WAIT and DE_FIRST for region and settings. With Quick test off, Abyss should use the original gap and full effect, Main world should use 60% rate and Sea 20%. For a quick comparison use the test switch below. Verify a transition during a cry keeps the starting profile, allowing normal local source changes. The next fresh room draw should use its new zone. Forced events must retain native behaviour.

## Listening check

F1 → Distant Echoes → Testing → Quick test. Enable in the main menu before loading a save, or enter a fresh eligible Act III room after toggling. The next eligible draw uses 5 seconds instead of the usual random pause. Without interruptions allow about 14–21 seconds between starts, including the original clip length. Existing waits stay in progress. Turn off and switch rooms to resume saved Frequency, or restart the game. The switch starts off every session. DE_WAIT records the first applied gap and subsequent effective mode changes.

Duration 1–100 is sampled at the next scheduled cry. The additional fade covers the last 35% of the requested duration, leaving the original onset. At 100 there is no extra fade. Vibration 0–100 scales controller feedback independently. The native clip and event clock continue underneath.

Check DE_TIMING for first bound length and DE_FADED for first completed envelope per region change. No extra fade marker is expected at Duration 100. motorScaled indicates a reduced strength request, not measured motor output. Interruptions can prevent completion. Listen for smooth recovery and no second burst. Check controller feel and unrelated impacts.

## Local gate

Windows .NET SDK 8, Steam game root with BepInEx 5.4.23.2 and HarmonyX 2.9.0. Supply the actual root as GameDir. Do not copy game assemblies into Git or CI.

```powershell
dotnet run --project tests/Policy.csproj -c Release
dotnet build DistantEchoes.csproj -c Release -warnaserror "-p:GameDir=$GameDir"
pwsh -NoProfile -File tests/CheckProfiles.ps1 -GameDir $GameDir
```

The local profile check uses Configuration Manager 18.3 from BepInEx/plugins/ConfigurationManager and an isolated temporary config. It verifies the native settings metadata for all eight visibility combinations and independent persistence, without rendering Unity GUI.

CI runs the independent scope and scaling policy only. The local gate additionally requires a clean source revision, real reference build, checking the three injection sites with installed HarmonyX GetOriginalInstructions, version metadata and SHA256. Use bin/Release/netstandard2.1/DistantEchoes.dll. Install only that DLL into BepInEx/plugins while closed. Exclude overlapping suppression plugins. Remove our DLL while closed to revert.

F1 with Configuration Manager or edit BepInEx/config/NikichMods.DistantEchoes.cfg for normal settings. Frequency and Duration are 1–100 percent, gains 0–100. At 100% Frequency with Quick test off, allow 45–280 seconds of unpaused eligible time. Turn Quick test off before normal exploration.
