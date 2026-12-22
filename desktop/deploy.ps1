param([string]$Destination)
$ErrorActionPreference = 'Stop'

function Install-StudioBuild {
    param([string]$BuildDirectory, [string]$InstallDirectory)
    $buildRoot = [IO.Path]::GetFullPath($BuildDirectory).TrimEnd('\')
    $installRoot = [IO.Path]::GetFullPath($InstallDirectory).TrimEnd('\')
    if (!$installRoot -or $installRoot.StartsWith($buildRoot + '\', [StringComparison]::OrdinalIgnoreCase) -or $buildRoot.StartsWith($installRoot + '\', [StringComparison]::OrdinalIgnoreCase) -or $installRoot -eq $buildRoot) {
        throw 'Build and installation folders must be separate.'
    }
    # Only program files and bundled instructions belong in an update.
    $files = @('VerticalStudio.exe','AutoExport.exe','VerticalStudio.ico','Share Clips.html',
        'StudioBrowser\TikTokStudio.exe','StudioBrowser\Microsoft.Web.WebView2.Core.dll',
        'StudioBrowser\Microsoft.Web.WebView2.WinForms.dll','StudioBrowser\WebView2Loader.dll',
        'StudioBrowser\LICENSE.txt','StudioBrowser\NOTICE.txt',
        'Instructions\Studio.cs','Instructions\Layouts.cs','Instructions\Publish.cs','Instructions\TikTokStudio.cs',
        'Instructions\Quick Start.txt','Instructions\Auto Export Guide.txt','Instructions\Publishing.txt')
    foreach ($relative in $files) {
        if (!(Test-Path -LiteralPath (Join-Path $buildRoot $relative) -PathType Leaf)) { throw "Build file missing: $relative" }
    }
    if (!(Test-Path -LiteralPath (Join-Path $installRoot 'VerticalStudio.exe') -PathType Leaf)) {
        throw 'Choose an existing Vertical Studio installation. This updater preserves its presets and local state.'
    }
    $backup = Join-Path $installRoot ('Update Backups\' + (Get-Date -Format 'yyyyMMdd-HHmmss') + '-' + [guid]::NewGuid().ToString('N'))
    $existing = @{}
    foreach ($relative in $files) {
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
Assert-StudioClosed
& (Join-Path $PSScriptRoot 'build.ps1')
& (Join-Path $PSScriptRoot 'test.ps1')
& (Join-Path $PSScriptRoot 'tests\Deploy.ps1')
Assert-StudioClosed
Install-StudioBuild -BuildDirectory (Join-Path $PSScriptRoot 'out') -InstallDirectory $Destination
