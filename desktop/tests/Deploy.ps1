$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot '..\deploy.ps1')
$fixture = [IO.Path]::GetFullPath((Join-Path $PSScriptRoot ('..\.cache\deploy-' + [guid]::NewGuid())))
$build = Join-Path $fixture 'build'
$install = Join-Path $fixture 'installed'
$files = @(Get-StudioProgramFiles)
$retired = @(Get-StudioRetiredFiles)
$preserved = @('Valorant\preset.txt','Rocket League\preset.txt','Exports\fixture.mp4','Source Clips\fixture.mp4','Folders.json','Auto Export\Processed.txt','Layouts\Preset-fixture.json','Layouts\Images\fixture.png','Layouts\AutoExport.json','Projects\Example.vstudio.json','Projects\Recovery.vstudio.json','Projects\Recovery.vstudio.json.bak')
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
foreach($relative in $retired){$target=Join-Path $install $relative;New-Item -ItemType Directory -Force (Split-Path $target -Parent) | Out-Null;Set-Content -LiteralPath $target -Value 'old program'}
Install-StudioBuild -BuildDirectory $build -InstallDirectory $install
foreach($relative in $retired){if(Test-Path -LiteralPath (Join-Path $install $relative)){throw 'Retired executable or dependency remained'}}
foreach ($relative in $preserved) {
    if ((Get-Content -LiteralPath (Join-Path $install $relative) -Raw).Trim() -ne 'private fixture') { throw "Changed preserved file: $relative" }
}
$backup = Get-ChildItem -LiteralPath (Join-Path $install 'Update Backups') -Directory | Select-Object -First 1
foreach($relative in $retired){if((Get-Content -LiteralPath (Join-Path $backup.FullName $relative) -Raw).Trim() -ne 'old program'){throw 'Retired program backup missing'}}
foreach ($relative in $files) {
    if ((Get-Content -LiteralPath (Join-Path $backup.FullName $relative) -Raw).Trim() -ne $install) { throw "Backup mismatch: $relative" }
}
$failed = $false
try { Install-StudioBuild -BuildDirectory $build -InstallDirectory $build } catch { $failed = $true }
if (!$failed) { throw 'Same-folder deployment was accepted' }
# A later file failure must restore files already copied in this attempt.
Set-Content -LiteralPath (Join-Path $build 'VerticalStudio.exe') -Value 'next build'
$locked = [IO.File]::Open((Join-Path $install 'WebView2Loader.dll'), 'Open', 'Read', 'Read')
$failed = $false
try { Install-StudioBuild -BuildDirectory $build -InstallDirectory $install } catch { $failed = $true } finally { $locked.Dispose() }
if (!$failed) { throw 'Locked destination was accepted' }
if ((Get-Content -LiteralPath (Join-Path $install 'VerticalStudio.exe') -Raw).Trim() -ne $build) { throw 'Rollback did not restore the editor' }
# Failing during retirement must restore binaries already removed as well as copied files.
foreach($relative in $retired){$target=Join-Path $install $relative;New-Item -ItemType Directory -Force (Split-Path $target -Parent) | Out-Null;Set-Content -LiteralPath $target -Value 'old program'}
$locked=[IO.File]::Open((Join-Path $install 'StudioBrowser\TikTokStudio.exe'),'Open','Read','Read')
$failed=$false
try{Install-StudioBuild -BuildDirectory $build -InstallDirectory $install}catch{$failed=$true}finally{$locked.Dispose()}
if(!$failed){throw 'Locked retired executable was accepted'}
foreach($relative in $retired){if((Get-Content -LiteralPath (Join-Path $install $relative) -Raw).Trim() -ne 'old program'){throw 'Retirement rollback lost an old program'}}
if((Get-Content -LiteralPath (Join-Path $install 'VerticalStudio.exe') -Raw).Trim() -ne $build){throw 'Retirement rollback did not restore current program'}
$links=Join-Path $fixture 'Shortcuts';New-Item -ItemType Directory $links | Out-Null
$shell=New-Object -ComObject WScript.Shell
try {
    $path=Join-Path $links 'Old watcher.lnk';$link=$shell.CreateShortcut($path);$link.TargetPath=Join-Path $install 'AutoExport.exe';$link.Save()
    Update-StudioShortcuts -InstallDirectory $install -ShortcutDirectories @($links)
    $updated=$shell.CreateShortcut($path)
    if($updated.TargetPath -ine (Join-Path $install 'VerticalStudio.exe') -or $updated.Arguments -ne '--background'){throw 'Old watcher shortcut did not migrate'}
}finally{[void][Runtime.InteropServices.Marshal]::ReleaseComObject($shell)}
Write-Output 'Deployment fixtures passed. Program files verified, backups retained, presets and media preserved.'
