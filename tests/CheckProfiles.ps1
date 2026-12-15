# SPDX-License-Identifier: MPL-2.0
# Run in a fresh PowerShell 7 process after the local Release build.
param([Parameter(Mandatory)][string]$GameDir)
$ErrorActionPreference = 'Stop'
$core = Join-Path $GameDir 'BepInEx/core'
$managed = Join-Path $GameDir 'Hollow Knight Silksong_Data/Managed'
foreach ($name in 'Mono.Cecil','MonoMod.Utils','MonoMod.RuntimeDetour','0Harmony','BepInEx') {
    [void][Reflection.Assembly]::LoadFrom("$core/$name.dll")
}
foreach ($name in 'UnityEngine.CoreModule','UnityEngine','UnityEngine.IMGUIModule') {
    [void][Reflection.Assembly]::LoadFrom("$managed/$name.dll")
}
$cm = [Reflection.Assembly]::LoadFrom("$GameDir/BepInEx/plugins/ConfigurationManager/ConfigurationManager.dll")
$entry = $cm.GetType('ConfigurationManager.ConfigSettingEntry', $true).GetConstructors(
    [Reflection.BindingFlags]'Public,NonPublic,Instance')[0]
$plugin = [Reflection.Assembly]::LoadFrom("$PSScriptRoot/../bin/Release/netstandard2.1/DistantEchoes.dll")
$constructor = $plugin.GetType('DistantEchoes.SeaSettings', $true).GetConstructors(
    [Reflection.BindingFlags]'NonPublic,Instance')[0]

function Read-SeaSettings([string]$path) {
    $file = [BepInEx.Configuration.ConfigFile]::new($path, $false)
    $null = $constructor.Invoke((,$file))
    if ($file.Values.Count -ne 6) { throw 'Expected six controls' }
    foreach ($value in $file.Values) {
        $row = $entry.Invoke(@($value, $null))
        if ($row.Category -ne 'Sea of Sorrow' -or $row.CustomDrawer -or $row.ShowRangeAsPercent -ne $false) {
            throw 'Unexpected setting metadata'
        }
        $row
    }
}

$path = [IO.Path]::GetTempFileName()
try {
    Set-Content -LiteralPath $path -Value "[Act III]`nFrequency = 100`n[Abyss]`nSound = 100`n[Layout]`nSea of Sorrow = false`n[Main world]`nShake = 60"
    $rows = @(Read-SeaSettings $path | Sort-Object Order -Descending)
    if (($rows.Entry.Definition.Key -join ',') -ne 'Frequency,Duration,Sound,Shake,Image,Vibration') { throw 'Controls' }
    if (($rows.Entry.Value -join ',') -ne '20,70,30,25,50,35') { throw 'Defaults' }
    $rows[2].Entry.Value = 41
    $rows = @(Read-SeaSettings $path | Sort-Object Order -Descending)
    if (($rows.Entry.Value -join ',') -ne '20,70,41,25,50,35') { throw 'Existing sea values' }
    if ($rows[2].Entry.DefaultValue -ne 30) { throw 'Reset target' }
    'DLC controls, defaults, legacy exclusions and persistence passed.'
}
finally {
    [IO.File]::Delete($path)
}
