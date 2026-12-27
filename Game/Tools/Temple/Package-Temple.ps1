# Package only the Win64 player. The build, its logs and other projects are left intact.
[CmdletBinding()]
param(
    [Parameter(Mandatory)][string]$Player,
    [Parameter(Mandatory)][string]$Output
)
$ErrorActionPreference='Stop'
$exe=Get-Item -LiteralPath $Player
if($exe.Name -ne 'Hourmorrow.exe'){throw 'Choose the program built by TempleBuilder.'}
$source=$exe.DirectoryName
$status=Get-Content -LiteralPath (Join-Path $source 'BuildStatus.txt')
if($status[0] -notmatch '^PASS ' -or $status[1] -ne 'Assets/Boot/Boot.unity' -or
    $status[2] -ne 'Assets/SideScroll/Porch/MirrorPorch.unity' -or
    $status[3] -ne 'Assets/Temple/Scenes/Temple.unity'){throw 'Expected Boot, porch and temple in a successful build.'}
$dest=[IO.Path]::GetFullPath($Output)
$archive=$dest+'.zip'
if((Test-Path -LiteralPath $dest) -or (Test-Path -LiteralPath $archive)){
    throw 'Use a fresh output name to preserve older packages.'
}
if($dest.StartsWith($source+[IO.Path]::DirectorySeparatorChar,[StringComparison]::OrdinalIgnoreCase)){
    throw 'Package outside the player directory.'
}
$null=New-Item -ItemType Directory -Path $dest
foreach($dir in @('Hourmorrow_Data','MonoBleedingEdge','D3D12')){
    Copy-Item -LiteralPath (Join-Path $source $dir) -Recurse -Destination $dest
}
foreach($name in @('Hourmorrow.exe','UnityCrashHandler64.exe','UnityPlayer.dll')){
    if(!(Test-Path -LiteralPath (Join-Path $source $name) -PathType Leaf)){throw "Missing runtime file $name"}
}
Get-ChildItem -LiteralPath $source -File | Where-Object {
    $_.Extension -eq '.dll' -or $_.Name -in @('Hourmorrow.exe','UnityCrashHandler64.exe')
} | Copy-Item -Destination $dest
$lic=Join-Path $dest 'Licenses'
$null=New-Item -ItemType Directory -Path $lic
Copy-Item -LiteralPath (Join-Path $PSScriptRoot '../../../LICENSE') -Destination (Join-Path $lic 'Hourmorrow_make.txt')
foreach($name in @('mashanzheng-OFL.txt','zcoolxiaowei-OFL.txt')){
    Copy-Item -LiteralPath (Join-Path $PSScriptRoot "../../Assets/Temple/Fonts/$name") -Destination $lic
}
function Write-TempleLauncher([string]$Name,[string]$Flags){
    $lines=@('@echo off','cd /d "%~dp0"',('start "" "%~dp0Hourmorrow.exe" --temple -force-d3d11'+$Flags))
    [IO.File]::WriteAllLines((Join-Path $dest "$Name.cmd"),$lines,[Text.Encoding]::ASCII)
}
Write-TempleLauncher '进入时间神殿' ''
Write-TempleLauncher '两关解锁试验' ' --temple-progress=1'
Write-TempleLauncher '毛笔字版神殿' ' --temple-brush'
Copy-Item -LiteralPath (Join-Path $PSScriptRoot 'Player.zh-CN.txt') -Destination (Join-Path $dest '试玩说明.txt')
Add-Type -AssemblyName System.IO.Compression.FileSystem
[IO.Compression.ZipFile]::CreateFromDirectory($dest,$archive,[IO.Compression.CompressionLevel]::Optimal,$true,[Text.Encoding]::UTF8)
Get-FileHash -LiteralPath $archive -Algorithm SHA256
