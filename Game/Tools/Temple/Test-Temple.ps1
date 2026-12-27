# Run a single opt-in player check, without sending keys to the desktop.
[CmdletBinding()]
param(
    [Parameter(Mandatory)] [string]$Player,
    [int]$Width=1600,
    [int]$Height=900,
    [ValidateSet(0,1)] [int]$Progress=0,
    [ValidateSet(30,60)] [int]$Hz=60,
    [switch]$Capture,
    [switch]$Lettering,
    [switch]$Lite,
    [switch]$Explore,
    [switch]$Devices,
    [switch]$Vault
)
$ErrorActionPreference='Stop'
$exe=(Resolve-Path -LiteralPath $Player).Path
$folder=Split-Path -Path $exe -Parent
$out=Join-Path $folder 'Checks'
New-Item -ItemType Directory -Force -Path $out | Out-Null
$log=Join-Path $out "Temple-$Progress-$Width-$Height-$Hz.log"
if($Width -lt 800 -or $Height -lt 540){throw 'Use a desktop resolution.'}
$arguments=@('--temple','--temple-qa','-batchmode','-force-d3d11',
             '-screen-fullscreen','0','-screen-width',$Width,'-screen-height',$Height,'-logFile',('"'+$log+'"'))
if($Progress -eq 1){$arguments+='--temple-progress=1'}
if($Capture -or $Lettering){$arguments+='--temple-capture'}
if($Lettering){$arguments+='--temple-lettering'}
if($Hz -eq 30){$arguments+='--temple-30'}
if($Lite){$arguments+='--temple-lite'}
if($Explore){$arguments+='--temple-explore'}
if($Devices){$arguments+='--temple-devices'}
if($Vault){$arguments+='--temple-vault'}
$start=Get-Date
$game=Start-Process -FilePath $exe -WorkingDirectory $folder -ArgumentList $arguments -WindowStyle Hidden -PassThru
if(!$game.WaitForExit(125000)){throw "Player check timed out. See $log"}
$report=Get-Content -LiteralPath $log -Encoding utf8
$report | Where-Object {$_ -match '^\[Temple(Check|QA|Mesh|Shot)\]|Exception:|^Error'}
if($game.ExitCode -ne 0 -or !($report -match '^\[TempleCheck\] PASS') -or ($report -match 'Exception:|^\[TempleCheck\] FAIL|^Shader error|^Error')){
    throw "Failed player check. See $log"
}
if($Capture -or $Lettering){
    $set=if($Progress -eq 1){'Opened'}else{'Sealed'}
    $photos=Join-Path $out $set
    $expected=@('Arrival','Dawn','Step','Gate','Select','Cancel','Column','Cross','Return')
    if($Progress -eq 1){$expected+='Unlocked'}else{$expected+='Locked'}
    if($Lettering){$expected+='Alternate'}
    if($Vault){$expected+='Vault'}
    if($Explore){$expected+=@('Brass','Atelier','Ginkgo')}
    foreach($stem in $expected){
        $file=Get-Item -LiteralPath (Join-Path $photos "$stem.png")
        if($file.Length -lt $Width*$Height/15 -or $file.LastWriteTime -lt $start){throw "Missing or blank still $stem"}
    }
    Write-Output "Screenshots saved to $photos"
}
