# Invokes only the given player. The virtual keyboard never sends desktop input.
[CmdletBinding(DefaultParameterSetName='Route')]
param(
    [Parameter(Mandatory)] [string]$Player,
    [int]$Width = 1280,
    [int]$Height = 720,
    [ValidateSet(30,60,120,144)][int]$Hz = 60,
    [Parameter(ParameterSetName='Observe')][switch]$Observe,
    [Parameter(ParameterSetName='Ascent')][switch]$Ascent,
    [Parameter(ParameterSetName='Footfalls')][switch]$Footfalls,
    [Parameter(ParameterSetName='Studies')][switch]$Studies,
    [switch]$Tower,
    [int]$Timeout = 90
)
$ErrorActionPreference = "Stop"
$playerPath = (Resolve-Path -LiteralPath $Player).Path
$folder = Split-Path -Parent $playerPath
$checks = Join-Path $folder "Checks"
New-Item -ItemType Directory -Force -Path $checks | Out-Null
$name = if ($Observe) { 'observe' } elseif ($Ascent) { "ascent-$Hz-$Width" } elseif ($Footfalls) { "foot-$Hz-$Width" } else { "route-$Hz-$Width" }
if ($Studies) { $name = "studies-$Hz-$Width" }
if ($Tower) { $name = "tower-$name" }
$log = Join-Path $checks "$name.log"
$arguments = @('--porch-check','-batchmode','-screen-fullscreen','0','-screen-width',$Width,'-screen-height',$Height,'-logFile',('"' + $log + '"'))
if ($Tower) { $arguments += '--tower' }
if ($Observe) {
    $arguments += '--observe'
    $Timeout = [math]::Max(260, $Timeout)
} else {
    if ($Ascent) { $arguments += '--ascent-check' }
    if ($Studies) { $arguments += '--study-check' }
    if ($Footfalls) { $arguments += '--foot-check' }
    $arguments += "--hz$Hz"
}
$process = Start-Process -FilePath $playerPath -WorkingDirectory $folder -ArgumentList $arguments -WindowStyle Hidden -PassThru
if (!$process.WaitForExit($Timeout * 1000)) {
    $null = $process.CloseMainWindow()
    throw "Player timed out. See $log."
}
$lines = Get-Content -LiteralPath $log -Encoding utf8
$lines | Where-Object {$_ -match '^\[(Check|Sample|T0\d|QA)\]|Exception:|^Error'}
$expected = switch ($PSCmdlet.ParameterSetName) {
    'Observe'   { 'T08 observation' }
    'Ascent'    { 'T02 full climb' }
    'Footfalls' { 'T05 short cloak' }
    'Studies'   { 'T05 alternate settings' }
    'Route'     { 'T01 including second crossing' }
}
if (!$expected -or $process.ExitCode -ne 0 -or !($lines -match "^\[Check\] PASS $expected\b") -or
    ($lines -match 'Exception:|^\[Check\] FAIL|^Shader error|^Error')) {
    throw "Player check failed. See $log."
}
