param([string]$Destination)
$ErrorActionPreference = 'Stop'

function Get-StudioProgramFiles {
    @('VerticalStudio.exe','VerticalStudio.ico','Share Clips.html',
      'Microsoft.Web.WebView2.Core.dll','Microsoft.Web.WebView2.WinForms.dll','WebView2Loader.dll','WebView2-LICENSE.txt','WebView2-NOTICE.txt',
      'Instructions\Studio.cs','Instructions\Layouts.cs','Instructions\Publish.cs','Instructions\TikTokStudio.cs',
      'Instructions\Quick Start.txt','Instructions\Auto Export Guide.txt','Instructions\Publishing.txt')
}
function Get-StudioRetiredFiles {
    @('AutoExport.exe','StudioBrowser\TikTokStudio.exe','StudioBrowser\Microsoft.Web.WebView2.Core.dll','StudioBrowser\Microsoft.Web.WebView2.WinForms.dll','StudioBrowser\WebView2Loader.dll','StudioBrowser\LICENSE.txt','StudioBrowser\NOTICE.txt')
}

function Install-StudioBuild {
    param([string]$BuildDirectory, [string]$InstallDirectory)
    $buildRoot = [IO.Path]::GetFullPath($BuildDirectory).TrimEnd('\')
    $installRoot = [IO.Path]::GetFullPath($InstallDirectory).TrimEnd('\')
    if (!$installRoot -or $installRoot.StartsWith($buildRoot + '\', [StringComparison]::OrdinalIgnoreCase) -or $buildRoot.StartsWith($installRoot + '\', [StringComparison]::OrdinalIgnoreCase) -or $installRoot -eq $buildRoot) {
        throw 'Build and installation folders must be separate.'
    }
    # Only program files and bundled instructions belong in an update.
    $files = @(Get-StudioProgramFiles)
    $retired = @(Get-StudioRetiredFiles)
    foreach ($relative in $files) {
        if (!(Test-Path -LiteralPath (Join-Path $buildRoot $relative) -PathType Leaf)) { throw "Build file missing: $relative" }
    }
    if (!(Test-Path -LiteralPath (Join-Path $installRoot 'VerticalStudio.exe') -PathType Leaf)) {
        throw 'Choose an existing Vertical Studio installation. This updater preserves its presets and local state.'
    }
    $backup = Join-Path $installRoot ('Update Backups\' + (Get-Date -Format 'yyyyMMdd-HHmmss') + '-' + [guid]::NewGuid().ToString('N'))
    $existing = @{}
    foreach ($relative in @($files + $retired)) {
        $target = Join-Path $installRoot $relative
        $existing[$relative] = Test-Path -LiteralPath $target -PathType Leaf
        if ($existing[$relative]) {
            $saved = Join-Path $backup $relative
            New-Item -ItemType Directory -Force ([IO.Path]::GetDirectoryName($saved)) | Out-Null
            Copy-Item -LiteralPath $target -Destination $saved
        }
    }
    $changed = [Collections.Generic.List[string]]::new()
    try {
        foreach ($relative in $files) {
            $source = Join-Path $buildRoot $relative
            $target = Join-Path $installRoot $relative
            New-Item -ItemType Directory -Force ([IO.Path]::GetDirectoryName($target)) | Out-Null
            $changed.Add($relative)
            Copy-Item -LiteralPath $source -Destination $target -Force
            if ((Get-FileHash -LiteralPath $source).Hash -ne (Get-FileHash -LiteralPath $target).Hash) { throw "Installed file verification failed: $relative" }
        }
        foreach ($relative in $retired) {
            if ($existing[$relative]) { $changed.Add($relative); Remove-Item -LiteralPath (Join-Path $installRoot $relative) }
        }
    } catch {
        $failure = $_
        foreach ($relative in $changed) {
            $target = Join-Path $installRoot $relative
            if ($existing[$relative]) { Copy-Item -LiteralPath (Join-Path $backup $relative) -Destination $target -Force }
            elseif (Test-Path -LiteralPath $target -PathType Leaf) { Remove-Item -LiteralPath $target }
        }
        throw $failure
    }
    Write-Output "Installed and hash-verified $($files.Count) program files. Backup at $backup"
}

function Update-StudioShortcuts {
    param([string]$InstallDirectory,[string[]]$ShortcutDirectories)
    $installRoot=[IO.Path]::GetFullPath($InstallDirectory).TrimEnd('\')
    $shell=New-Object -ComObject WScript.Shell
    try {
        foreach($directory in $ShortcutDirectories | Select-Object -Unique) {
            if(!(Test-Path -LiteralPath $directory -PathType Container)){continue}
            foreach($file in Get-ChildItem -LiteralPath $directory -Filter *.lnk -File) {
                $link=$shell.CreateShortcut($file.FullName)
                try {
                    $watcher=$link.TargetPath -ieq (Join-Path $installRoot 'AutoExport.exe')
                    $browser=$link.TargetPath -ieq (Join-Path $installRoot 'StudioBrowser\TikTokStudio.exe')
                    if(!$watcher -and !$browser){continue}
                    $backup=Join-Path $installRoot ('Update Backups\Shortcuts-'+[guid]::NewGuid().ToString('N'))
                    New-Item -ItemType Directory -Path $backup | Out-Null
                    Copy-Item -LiteralPath $file.FullName -Destination (Join-Path $backup $file.Name)
                    $link.TargetPath=Join-Path $installRoot 'VerticalStudio.exe'
                    $link.Arguments=if($watcher){'--background'}else{'--publish'}
                    $link.WorkingDirectory=$installRoot
                    $link.Save()
                } finally {[void][Runtime.InteropServices.Marshal]::ReleaseComObject($link)}
            }
        }
    } finally {[void][Runtime.InteropServices.Marshal]::ReleaseComObject($shell)}
}

# Dot sourcing exposes the copy operation to isolated fixture tests only.
if ($MyInvocation.InvocationName -eq '.') { return }
if (!$Destination) {
    $Destination = git -C (Split-Path $PSScriptRoot -Parent) config --local --get verticalstudio.deploypath
    if (!$Destination) { throw 'Configure verticalstudio.deploypath locally or supply -Destination.' }
}
$Destination = [IO.Path]::GetFullPath($Destination)
function Assert-StudioClosed {
    $active = @(Get-CimInstance Win32_Process -Filter "Name='VerticalStudio.exe' OR Name='AutoExport.exe' OR Name='TikTokStudio.exe'" | Where-Object {
        $_.ExecutablePath -and $_.ExecutablePath.StartsWith($Destination.TrimEnd('\') + '\', [StringComparison]::OrdinalIgnoreCase)
    })
    if ($active.Count) { throw 'Close the editor and TikTok window, and choose Quit after this clip in Auto Export before updating.' }
}
$activeApp=@(Get-CimInstance Win32_Process -Filter "Name='VerticalStudio.exe'" | Where-Object {$_.ExecutablePath -ieq (Join-Path $Destination 'VerticalStudio.exe')})
$sourcePath=Join-Path $Destination 'Instructions\Studio.cs'
if($activeApp.Count -and (Test-Path -LiteralPath $sourcePath) -and ([IO.File]::ReadAllText($sourcePath).Contains('class AppHost:ApplicationContext'))) {
    Start-Process -FilePath (Join-Path $Destination 'VerticalStudio.exe') -ArgumentList '--shutdown' -WorkingDirectory $Destination -WindowStyle Hidden -Wait
    $deadline=[DateTime]::UtcNow.AddSeconds(60)
    do { $activeApp=@(Get-CimInstance Win32_Process -Filter "Name='VerticalStudio.exe'" | Where-Object {$_.ExecutablePath -ieq (Join-Path $Destination 'VerticalStudio.exe')});if(!$activeApp.Count){break};Start-Sleep -Seconds 1 } while([DateTime]::UtcNow -lt $deadline)
}
Assert-StudioClosed
& (Join-Path $PSScriptRoot 'build.ps1')
& (Join-Path $PSScriptRoot 'test.ps1')
& (Join-Path $PSScriptRoot 'tests\Deploy.ps1')
Assert-StudioClosed
Install-StudioBuild -BuildDirectory (Join-Path $PSScriptRoot 'out') -InstallDirectory $Destination
Update-StudioShortcuts -InstallDirectory $Destination -ShortcutDirectories @([Environment]::GetFolderPath('DesktopDirectory'),[Environment]::GetFolderPath('Startup'),(Join-Path $Destination 'Auto Export'))
