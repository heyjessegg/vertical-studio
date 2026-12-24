# Build a portable archive from program files only, never an installed app folder.
param([switch]$SkipChecks)
$ErrorActionPreference = 'Stop'
if (!$SkipChecks) {
    & "$PSScriptRoot\build.ps1"
    & "$PSScriptRoot\test.ps1"
}
. "$PSScriptRoot\deploy.ps1"
$repo = Split-Path $PSScriptRoot -Parent
# Reject stale copied sources even when reusing a tested build.
foreach ($name in 'Studio.cs','Layouts.cs','Publish.cs','TikTokStudio.cs') {
    if ((Get-FileHash "$PSScriptRoot\src\$name").Hash -ne (Get-FileHash "$PSScriptRoot\out\Instructions\$name").Hash) { throw 'Build sources are stale. Run build and tests before packaging.' }
}
$stage = Join-Path $PSScriptRoot ('.cache\package-' + [guid]::NewGuid().ToString('N'))
$package = Join-Path $stage 'Vertical Studio'
New-Item -ItemType Directory -Path $package | Out-Null
foreach ($relative in Get-StudioProgramFiles) {
    $source = Join-Path "$PSScriptRoot\out" $relative
    $target = Join-Path $package $relative
    New-Item -ItemType Directory -Force ([IO.Path]::GetDirectoryName($target)) | Out-Null
    Copy-Item -LiteralPath $source -Destination $target
}
# Original silent test-pattern footage; never package recordings from disk.
New-Item -ItemType Directory (Join-Path $package 'Demo') | Out-Null
$ff = Get-ChildItem "$env:LOCALAPPDATA\Medal\recorder-*\ffmpeg7.exe" -ErrorAction SilentlyContinue | Sort-Object LastWriteTime -Descending | Select-Object -First 1 -ExpandProperty FullName
if (!$ff) {
    $ff = Join-Path $PSScriptRoot 'out\Tools\ffmpeg-9.1\bin\ffmpeg.exe'
    if (!(Test-Path $ff)) { throw 'Video tools are needed to generate the original demo.' }
}
& $ff -nostdin -loglevel error -f lavfi -i testsrc2=size=1280x720:rate=30 -t 8 -c:v libx264 -preset ultrafast -pix_fmt yuv420p -an -movflags +faststart (Join-Path $package 'Demo\Original demo.mp4')
if ($LASTEXITCODE) { throw 'Demo generation failed' }
Copy-Item "$PSScriptRoot\docs\Portable release.md" (Join-Path $package 'Read me first.md')
Copy-Item "$repo\LICENSE.txt" (Join-Path $package 'LICENSE.txt')
$manifest = [ordered]@{
    Format = 1
    SourceRevision = (git -C $repo rev-parse HEAD)
    WorkingTreeChanges = [bool](git -C $repo status --porcelain --untracked-files=no)
    Files = @(Get-ChildItem -LiteralPath $package -Recurse -File | Sort-Object FullName | ForEach-Object {
        [ordered]@{ Path = $_.FullName.Substring($package.Length+1).Replace('\','/'); Bytes = $_.Length; SHA256 = (Get-FileHash -LiteralPath $_.FullName).Hash.ToLowerInvariant() }
    })
}
$manifest | ConvertTo-Json -Depth 5 | Set-Content -LiteralPath (Join-Path $package 'Build manifest.json') -Encoding UTF8
$archive = Join-Path $PSScriptRoot '.cache\Vertical-Studio-Windows-x64.zip'
# Windows PowerShell 5 Compress-Archive can emit backslashes. Keep one canonical
# ZIP path format for both the package validator and the in-app updater.
Add-Type -AssemblyName System.IO.Compression
Add-Type -AssemblyName System.IO.Compression.FileSystem
$stream = [IO.File]::Create($archive)
try {
    $zip = [IO.Compression.ZipArchive]::new($stream, [IO.Compression.ZipArchiveMode]::Create)
    try {
        foreach ($file in Get-ChildItem -LiteralPath $package -Recurse -File | Sort-Object FullName) {
            $entryName = 'Vertical Studio/' + $file.FullName.Substring($package.Length+1).Replace('\','/')
            [IO.Compression.ZipFileExtensions]::CreateEntryFromFile($zip, $file.FullName, $entryName, [IO.Compression.CompressionLevel]::Optimal) | Out-Null
        }
    } finally { $zip.Dispose() }
} finally { $stream.Dispose() }
& "$PSScriptRoot\tests\Package.ps1" -Archive $archive
((Get-FileHash -LiteralPath $archive).Hash.ToLowerInvariant() + '  ' + [IO.Path]::GetFileName($archive)) | Set-Content -LiteralPath ($archive + '.sha256') -Encoding ASCII
Write-Output "Portable package: $archive. No accounts, presets, logs, FFmpeg binaries or startup shortcuts included."
