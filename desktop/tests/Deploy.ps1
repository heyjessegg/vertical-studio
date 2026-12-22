$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot '..\deploy.ps1')
$fixture = Join-Path $PSScriptRoot ('..\.cache\deploy-' + [guid]::NewGuid())
$build = Join-Path $fixture 'build'
$install = Join-Path $fixture 'installed'
$files = @('VerticalStudio.exe','AutoExport.exe','VerticalStudio.ico','Share Clips.html',
    'StudioBrowser\TikTokStudio.exe','StudioBrowser\Microsoft.Web.WebView2.Core.dll',
    'StudioBrowser\Microsoft.Web.WebView2.WinForms.dll','StudioBrowser\WebView2Loader.dll',
    'StudioBrowser\LICENSE.txt','StudioBrowser\NOTICE.txt',
    'Instructions\Studio.cs','Instructions\Layouts.cs','Instructions\Publish.cs','Instructions\TikTokStudio.cs',
    'Instructions\Quick Start.txt','Instructions\Auto Export Guide.txt','Instructions\Publishing.txt')
$preserved = @('Valorant\preset.txt','Rocket League\preset.txt','Exports\fixture.mp4','Source Clips\fixture.mp4','Folders.json','Auto Export\Processed.txt','Layouts\Preset-fixture.json','Layouts\Images\fixture.png','Layouts\AutoExport.json')
foreach ($relative in $files) {
    foreach ($directory in @($build,$install)) {
        $target = Join-Path $directory $relative
        New-Item -ItemType Directory -Force (Split-Path $target -Parent) | Out-Null
        Set-Content -LiteralPath $target -Value $directory
    }
}
foreach ($relative in $preserved) {
    $target = Join-Path $install $relative
    New-Item -ItemType Directory -Force (Split-Path $target -Parent) | Out-Null
    Set-Content -LiteralPath $target -Value 'private fixture'
}
Install-StudioBuild -BuildDirectory $build -InstallDirectory $install
foreach ($relative in $preserved) {
    if ((Get-Content -LiteralPath (Join-Path $install $relative) -Raw).Trim() -ne 'private fixture') { throw "Changed preserved file: $relative" }
}
$backup = Get-ChildItem -LiteralPath (Join-Path $install 'Update Backups') -Directory | Select-Object -First 1
foreach ($relative in $files) {
    if ((Get-Content -LiteralPath (Join-Path $backup.FullName $relative) -Raw).Trim() -ne $install) { throw "Backup mismatch: $relative" }
}
$failed = $false
try { Install-StudioBuild -BuildDirectory $build -InstallDirectory $build } catch { $failed = $true }
if (!$failed) { throw 'Same-folder deployment was accepted' }
# A later file failure must restore files already copied in this attempt.
Set-Content -LiteralPath (Join-Path $build 'VerticalStudio.exe') -Value 'next build'
$locked = [IO.File]::Open((Join-Path $install 'AutoExport.exe'), 'Open', 'Read', 'Read')
$failed = $false
try { Install-StudioBuild -BuildDirectory $build -InstallDirectory $install } catch { $failed = $true } finally { $locked.Dispose() }
if (!$failed) { throw 'Locked destination was accepted' }
if ((Get-Content -LiteralPath (Join-Path $install 'VerticalStudio.exe') -Raw).Trim() -ne $build) { throw 'Rollback did not restore the editor' }
Write-Output 'Deployment fixtures passed. Program files verified, backups retained, presets and media preserved.'
