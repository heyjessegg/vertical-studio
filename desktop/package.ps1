# Build a portable archive from program files only, never an installed app folder.
param([switch]$SkipChecks)
$ErrorActionPreference = 'Stop'
if (!$SkipChecks) {
    & "$PSScriptRoot\build.ps1"
    & "$PSScriptRoot\test.ps1"
}
. "$PSScriptRoot\deploy.ps1"
$stage = Join-Path $PSScriptRoot ('.cache\package-' + [guid]::NewGuid().ToString('N'))
$package = Join-Path $stage 'Vertical Studio'
New-Item -ItemType Directory -Path $package | Out-Null
foreach ($relative in Get-StudioProgramFiles) {
    $source = Join-Path "$PSScriptRoot\out" $relative
    $target = Join-Path $package $relative
    New-Item -ItemType Directory -Force ([IO.Path]::GetDirectoryName($target)) | Out-Null
    Copy-Item -LiteralPath $source -Destination $target
}
# Original test-pattern footage: generated locally, no recordings or game artwork.
$ff = Get-ChildItem "$env:LOCALAPPDATA\Medal\recorder-*\ffmpeg7.exe" -ErrorAction SilentlyContinue | Sort-Object LastWriteTime -Descending | Select-Object -First 1 -ExpandProperty FullName
if (!$ff) {
    $ff = Join-Path $PSScriptRoot 'out\Tools\ffmpeg-9.1\bin\ffmpeg.exe'
    if (!(Test-Path $ff)) { throw 'Video tools are needed to generate the original demo.' }
}
New-Item -ItemType Directory (Join-Path $package 'Demo') | Out-Null
& $ff -nostdin -loglevel error -f lavfi -i testsrc2=size=1280x720:rate=30 -f lavfi -i sine=frequency=440:sample_rate=48000 -t 8 -c:v libx264 -preset ultrafast -pix_fmt yuv420p -c:a aac -movflags +faststart (Join-Path $package 'Demo\Original demo.mp4')
if ($LASTEXITCODE) { throw 'Demo generation failed' }
Copy-Item "$PSScriptRoot\docs\Portable release.md" (Join-Path $package 'Read me first.md')
$archive = Join-Path $PSScriptRoot '.cache\Vertical-Studio-Windows-x64.zip'
Compress-Archive -LiteralPath $package -DestinationPath $archive -Force
Get-FileHash -LiteralPath $archive
Write-Output "Portable package: $archive. No accounts, presets, logs, FFmpeg binaries or startup shortcuts included."
