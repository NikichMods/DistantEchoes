# Build and validation

## 0.1.2 listening check

F1 → Distant Echoes → Testing → Quick test. Enable in the main menu before loading a save, or enter a fresh eligible Act III room after toggling. The next eligible draw uses 5 seconds instead of the usual random pause. Without interruptions allow about 14–21 seconds between starts, including the original clip length. Existing waits stay in progress. Turn off and switch rooms to resume saved Frequency, or restart the game. The switch starts off every session. DE_WAIT records the first applied gap and subsequent effective mode changes.

Keep Frequency at 100 during comparison. Start with Duration 60 and Vibration 15. Duration 1–100 is sampled at the next scheduled cry. The additional fade covers the last 35% of the requested duration, leaving the original onset. At 100 there is no extra fade. Vibration 0–100 scales controller feedback independently. The native clip and event clock continue underneath.

Check DE_TIMING for first bound length and DE_FADED for first completed envelope. motorScaled indicates a reduced strength request, not measured motor output. Interruptions can prevent completion. Listen for smooth recovery after about 5.6–9.3 s and no second burst. Check controller feel, a room transition, and unrelated impacts. Compare Duration 100 or Vibration 0 if needed.

## Local gate

Windows .NET SDK 8, Steam game root with BepInEx 5.4.23.2 and HarmonyX 2.9.0. Supply the actual root as GameDir. Do not copy game assemblies into Git or CI.

```powershell
dotnet run --project tests/Policy.csproj -c Release
dotnet build DistantEchoes.csproj -c Release -warnaserror "-p:GameDir=$GameDir"
```

CI runs the independent scope and scaling policy only. The local gate additionally requires a clean source revision, real reference build, checking the three injection sites with installed HarmonyX GetOriginalInstructions, version metadata and SHA256. Use bin/Release/netstandard2.1/DistantEchoes.dll. Install only that DLL into BepInEx/plugins while closed. Exclude overlapping suppression plugins. Remove our DLL while closed to revert.

F1 with Configuration Manager or edit BepInEx/config/NikichMods.DistantEchoes.cfg for normal settings. Frequency and Duration are 1–100 percent, gains 0–100. At 100% Frequency with Quick test off, allow 45–280 seconds of unpaused eligible time. Check DE_ACTIVE, DE_WAIT and DE_FIRST in LogOutput.log. Compare with all percentages at 100. Check transitions and a forced event separately when available. Return Frequency to 20 before normal exploration.
