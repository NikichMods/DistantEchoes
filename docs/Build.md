# Build and validation

## 0.1.4 listening check

F1 → Distant Echoes → Sea of Sorrow. Check the [six controls](Design.md) and their reset values. Previously saved Sea of Sorrow entries take priority over defaults. Older Act III, Layout, Main world and Abyss sections are unbound.

Enable Testing → Quick test before entering an eligible maritime room in Act III. Expect the first draw to use 5 seconds and later starts about 14–21 seconds apart if uninterrupted. Check DE_ACTIVE, DE_WAIT, DE_FIRST, DE_TIMING and DE_FADED. Listen for natural recovery and check controller feel. With the default duration, the fade should finish around 6.6–10.9 seconds. Some zones have no image effect. Turn off Quick test and enter another eligible room to check a normal draw at 20%.

Compare on land with Quick test still enabled in a separate pass. Check DE_OUTSIDE for the first native outside draw. No forced five-second gaps or new attenuated events there. Check a border transition for a smooth tail. Previously issued waits can survive a transition. Preserve native forced events and control feedback. Keep Quick test off during ordinary play.

## Local gate

Windows .NET SDK 8, Steam game root with BepInEx 5.4.23.2 and HarmonyX 2.9.0. Supply the actual root as GameDir. Do not copy game assemblies into Git or CI.

```powershell
dotnet run --project tests/Policy.csproj -c Release
dotnet build DistantEchoes.csproj -c Release -warnaserror "-p:GameDir=$GameDir"
pwsh -NoProfile -File tests/CheckProfiles.ps1 -GameDir $GameDir
```

The local profile check uses Configuration Manager 18.3 from BepInEx/plugins/ConfigurationManager and an isolated temporary config. It verifies the native settings metadata for the six controls, defaults, old-section exclusions and persistence, without rendering Unity GUI.

CI runs the independent scope and scaling policy only. The local gate additionally requires a clean source revision, real reference build, checking the three injection sites with installed HarmonyX GetOriginalInstructions, version metadata and SHA256. Use bin/Release/netstandard2.1/DistantEchoes.dll. Install only that DLL into BepInEx/plugins while closed. Exclude overlapping suppression plugins. Remove our DLL while closed to revert.

F1 with Configuration Manager or edit BepInEx/config/NikichMods.DistantEchoes.cfg for normal settings. Frequency and Duration are 1–100 percent, gains 0–100. At 100% Frequency with Quick test off, allow 45–280 seconds of unpaused eligible time. Turn Quick test off before normal exploration.
