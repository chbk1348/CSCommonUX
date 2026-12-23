# Light.cs and Dark.cs must fill every token in Tokens.cs, and text must stay readable.
# Usage: powershell -File Tests/theme-check.ps1 <mod dll> <game Managed folder>
param([string]$Dll, [string]$Managed)
$ErrorActionPreference = 'Stop'
Get-ChildItem $Managed -Filter *.dll | ?{ $_.Name -match '^(UnityEngine|ColossalManaged|ICities|Assembly-CSharp)' } | %{ [void][Reflection.Assembly]::LoadFrom($_.FullName) }
$asm = [Reflection.Assembly]::LoadFrom((Resolve-Path $Dll).Path)
$flags = [Reflection.BindingFlags]'Static,Public,NonPublic'
$theme = $asm.GetType('CSModernUX.CSModernTheme'); $use = $theme.GetMethod('Use', $flags)
$tokens = @{}
foreach ($t in 'Pal', 'Look') { foreach ($f in $asm.GetType("CSModernUX.$t").GetFields($flags)) {
  if (!$f.IsInitOnly -and !$f.IsLiteral -and $f.IsPublic -and $f.FieldType.Name -in 'Color', 'Single') { $tokens["$t.$($f.Name)"] = $f } } }
$unset = New-Object UnityEngine.Color 9, 9, 9, 9
function Lum($c) { $v = $c.r, $c.g, $c.b | %{ if ($_ -le 0.03928) { $_ / 12.92 } else { [Math]::Pow(($_ + 0.055) / 1.055, 2.4) } }; 0.2126 * $v[0] + 0.7152 * $v[1] + 0.0722 * $v[2] }
function Ratio($a, $b) { $x = Lum $a; $y = Lum $b; ([Math]::Max($x, $y) + 0.05) / ([Math]::Min($x, $y) + 0.05) }
$pairs = 'InkTxt/GroundDeep', 'InkSub/GroundDeep', 'InkDim/GroundDeep', 'InkDim/GroundCard', 'InkDim/GroundRaised', 'Txt/Win', 'Sub/Win', 'Dim/Win', 'Dim/Band', 'PlateSub/Plate', 'SemGood/GroundDeep', 'SemWarn/GroundDeep', 'SemBad/GroundDeep', 'OnSemBad/SemBad',
  'OnAccentF1/AccentF1', 'OnAccentNascar/AccentNascar', 'OnAccentWec/AccentWec', 'PrimaryInk/Win', 'OnPrimary/Primary' | %{ $p = $_ -split '/'; , @("Pal.$($p[0])", "Pal.$($p[1])") }
$pairs += , @('Look.PastelInk', 'Look.PastelFill'); $pairs += , @('Look.BarOff', 'Look.BarSurface')
$bad = 0
foreach ($light in $true, $false) { foreach ($pal in [Enum]::GetValues($asm.GetType('CSModernUX.CSModernPalette'))) {
  foreach ($f in $tokens.Values) { if ($f.FieldType.Name -eq 'Single') { $f.SetValue($null, [single]-9) } else { $f.SetValue($null, $unset) } }
  [void]$use.Invoke($null, @($light, $pal)); $k = "$(if ($light) { 'Light' } else { 'Dark' })/$pal"
  foreach ($n in $tokens.Keys) { $v = $tokens[$n].GetValue($null); if (($v -is [single] -and $v -eq -9) -or ($v -isnot [single] -and $v.r -eq 9)) { "FAIL $k $n not set"; $bad++ } }
  foreach ($p in $pairs) { $r = Ratio $tokens[$p[0]].GetValue($null) $tokens[$p[1]].GetValue($null); if ($r -lt 4.5) { "LOW $k $($p[0]) on $($p[1]) $($r.ToString('0.00'))"; $bad++ } }
} }
"tokens $($tokens.Count), problems $bad, default $($theme.GetField('DefaultPalette', $flags).GetValue($null))"
exit [int]($bad -gt 0)
