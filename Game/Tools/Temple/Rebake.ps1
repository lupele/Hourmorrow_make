# Offline Art -> Game transfer. Never overwrites Unity assets, the character, or other scenes.
[CmdletBinding()]
param(
    [string]$Python='python',
    [string]$Source=(Join-Path $PSScriptRoot '../../Builds/TempleSource'),
    [string]$Output=(Join-Path $PSScriptRoot '../../Builds/TempleTransfer')
)
$ErrorActionPreference='Stop'
$Source=(Resolve-Path -LiteralPath $Source).Path
foreach($part in @('Ground','Dial','Trees','Aerial')){
    if(!(Test-Path -LiteralPath (Join-Path $Source "$part.glb") -PathType Leaf)){
        throw "Missing transfer group $part. Export the four GLBs from Sanctuary.blend first."
    }
}
$target=[IO.Path]::GetFullPath($Output)
if(Test-Path -LiteralPath $target){throw "Choose an unused transfer folder. Already exists: $target"}
New-Item -ItemType Directory -Path $target | Out-Null
$cache=Join-Path $target 'Work'
$art=Join-Path $target 'Court'
New-Item -ItemType Directory -Path $cache,$art | Out-Null
foreach($part in @('Ground','Dial','Trees','Aerial')){
    Copy-Item -LiteralPath (Join-Path $Source "$part.glb") -Destination $cache
}
Copy-Item -LiteralPath (Join-Path $PSScriptRoot 'palette.json') -Destination $cache
$pack=Join-Path $PSScriptRoot 'pack.py'
& $Python -X utf8 $pack --source $cache --output $art
if($LASTEXITCODE -ne 0){throw 'Geometry preparation failed'}
Add-Type -Path (Join-Path $PSScriptRoot 'Daybreak.cs')
[Daybreak]::Bake($cache,48,28)
& $Python -X utf8 $pack --source $cache --output $art --final
if($LASTEXITCODE -ne 0){throw 'Geometry transfer failed'}
& $Python -X utf8 (Join-Path $PSScriptRoot 'pack_light.py') $cache $art
if($LASTEXITCODE -ne 0){throw 'Light transfer failed'}
Get-ChildItem -LiteralPath $art -File | Get-FileHash -Algorithm SHA256 | Select-Object Hash, Path
