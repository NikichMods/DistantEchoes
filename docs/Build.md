# Build and validation

Windows .NET SDK 8, Steam game root with BepInEx 5.4.23.2 and HarmonyX 2.9.0. Supply the actual root as GameDir. Do not copy game assemblies into Git or CI.

```powershell
dotnet run --project tests/Policy.csproj -c Release
dotnet build DistantEchoes.csproj -c Release -warnaserror "-p:GameDir=$GameDir"
```

CI runs the independent scope and scaling policy only. The local gate additionally requires a clean source revision, real reference build, checking the three injection sites with installed HarmonyX GetOriginalInstructions, version metadata and SHA256. Use bin/Release/netstandard2.1/DistantEchoes.dll. Install only that DLL into BepInEx/plugins while closed. Exclude overlapping suppression plugins. Remove our DLL while closed to revert.

F1 with Configuration Manager or edit BepInEx/config/NikichMods.DistantEchoes.cfg. Values are percentages. Frequency 1–100 applies on the next scheduled draw, other gains 0–100. To compare quickly, set Frequency to 100 before entering an eligible Act III room. Allow 45–280 seconds of unpaused eligible time there. Check DE_ACTIVE, DE_WAIT and DE_FIRST in LogOutput.log. Compare with all settings at 100. Check transitions and a forced event separately when available. Return Frequency to 20 before normal exploration.
