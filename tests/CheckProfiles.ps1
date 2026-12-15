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
$constructor = $plugin.GetType('DistantEchoes.Profile', $true).GetConstructors(
    [Reflection.BindingFlags]'NonPublic,Instance')[0]
$regions = $plugin.GetType('DistantEchoes.Region', $true)
$sections = 'Abyss','Main world','Sea of Sorrow'
$script:refreshes = 0
$refresh = [Action]{ $script:refreshes++ }

function New-TestConfig([string]$path, [Action]$action) {
    $file = [BepInEx.Configuration.ConfigFile]::new($path, $false)
    foreach ($name in 'Abyss','World','Sea') {
        $null = $constructor.Invoke(@($file, [Enum]::Parse($regions, $name), $action))
    }
    return ,$file
}

function Get-ProfileRows($file) {
    foreach ($value in $file.Values) {
        $row = $entry.Invoke(@($value, $null))
        if ($row.Browsable -ne $false) { $row }
    }
}

$path = [IO.Path]::GetTempFileName()
try {
    Set-Content -LiteralPath $path -Value "[Act III]`nFrequency = 100`nSound = 30"
    $file = New-TestConfig $path $refresh
    $initial = @(Get-ProfileRows $file)
    if ($initial.Count -ne 9 -or @($initial | Where-Object { $_.Entry.Definition.Section -eq 'Main world' }).Count -ne 6) {
        throw 'Unexpected initial layout'
    }
    foreach ($mask in 0..7) {
        $shown = @()
        for ($i = 0; $i -lt 3; $i++) {
            $header = $file.Values | Where-Object {
                $_.Definition.Section -eq 'Layout' -and $_.Definition.Key -eq $sections[$i]
            }
            $header.Value = ($mask -band (1 -shl $i)) -ne 0
            if ($header.Value) { $shown += $sections[$i] }
        }
        $rows = @(Get-ProfileRows $file | Sort-Object Order -Descending)
        if (@($rows | Where-Object { $_.CustomDrawer -and $_.HideDefaultButton }).Count -ne 3) { throw 'Headers' }
        if ($rows.Count -ne 3 + 6 * $shown.Count) { throw "Row count for mask $mask" }
        foreach ($row in $rows) {
            if ($row.HideSettingName) { $region = $row.DispName }
            elseif ($row.Entry.Definition.Section -ne $region -or $shown -notcontains $region) { throw 'Misplaced row' }
        }
    }
    if ($script:refreshes -ne 12) { throw 'Refresh callback count' }
    $sound = $file.Values | Where-Object { $_.Definition.Section -eq 'Sea of Sorrow' -and $_.Definition.Key -eq 'Sound' }
    $sound.Value = 41
    $file = New-TestConfig $path $refresh
    $rows = @(Get-ProfileRows $file | Sort-Object Order -Descending)
    $mix = ($rows | Where-Object { $_.DispName -eq 'Sound (%)' }).Entry.Value
    if ($rows.Count -ne 21 -or ($mix -join ',') -ne '100,65,41') { throw 'Profile isolation or persistence' }
    $plain = New-TestConfig $path $null
    if ($plain.Values.Count -ne 18) { throw 'Optional adapter fallback' }
    'All eight layouts, independent settings, reload and plain config passed.'
}
finally {
    [IO.File]::Delete($path)
}
