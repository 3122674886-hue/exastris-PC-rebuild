# Render one or more station shots with the tuned grade.
#   .\work\render_shot.ps1 -Tag g8 -Cams "-1089.2,-64.0,111.9,180,-3"
# Unity has to run outside the DSH sandbox (it hangs on the Sentinel licence
# dialog inside it), so call this with danger-full-access.
param(
  [string]$Tag = "shot",
  [string]$Cams = "-1089.2,-64.0,111.9,180,-3",
  [string]$Fov = "55",
  [string]$Exposure = "0.27",
  [string]$Lift = "0.11",
  [string]$High = "0.92",
  [string]$Sat = "2.1",
  [string]$Shadows = "0.10",
  [string]$TopComp = "0.55",
  [string]$CloudOp = "0.35",
  [string]$SkyOnly = "0",
  [string]$Extra = ""
)
$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$unity = 'D:\tools\unity_dl\Unity 2020.3.45f1c1\Editor\Unity.exe'
$proj  = 'D:\tools\test\scene\proj\ExportedProject'
$out   = Join-Path $root (Join-Path 'tmp\sky' $Tag)

Get-Process Unity* -ErrorAction SilentlyContinue | Stop-Process -Force -ErrorAction SilentlyContinue
$env:EXA_CHUNK = 'c01_railwaystation'
$env:EXA_FOV = $Fov
$env:EXA_CAMS = $Cams
$env:EXA_EXPOSURE = $Exposure
$env:EXA_LIFT = $Lift
$env:EXA_HIGAIN = $High
$env:EXA_SAT = $Sat
$env:EXA_SHADOWS = $Shadows
$env:EXA_TOPCOMP = $TopComp
$env:EXA_CLOUDOP = $CloudOp
$env:EXA_SKYONLY = $SkyOnly
if ($Extra) { Invoke-Expression $Extra }

$log = Join-Path $root (Join-Path 'tmp\sky' "render_$Tag.log")
& $unity -batchmode -quit -projectPath $proj -executeMethod ShowScene.Run -logFile $log | Out-Null
Write-Host "exit=$LASTEXITCODE"

New-Item -ItemType Directory -Force -Path $out | Out-Null
Get-ChildItem 'D:\tools\test\c01_railwaystation_show_*.png' |
  Where-Object { $_.LastWriteTime -gt (Get-Date).AddMinutes(-4) } |
  ForEach-Object { Copy-Item $_.FullName (Join-Path $out $_.Name) -Force }
Get-ChildItem $out -File | Select-Object Name, Length | Format-Table -AutoSize
