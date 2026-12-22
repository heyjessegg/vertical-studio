# Windows x64, .NET Framework 4.8. Build in a writable checkout.
$ErrorActionPreference = "Stop"
Push-Location $PSScriptRoot
try {
    $compiler = "$env:windir\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
    $version = "1.0.4402.50"
    $archive = ".cache\webview2-$version.zip"
    $sdk = ".cache\webview2-$version"
    New-Item -ItemType Directory -Force .cache,out,out\Instructions | Out-Null
    if (!(Test-Path $archive)) {
        Invoke-WebRequest "https://api.nuget.org/v3-flatcontainer/microsoft.web.webview2/$version/microsoft.web.webview2.$version.nupkg" -UseBasicParsing -OutFile $archive
    }
    if ((Get-FileHash $archive).Hash -ne "CE932A5FC2E49A050839434EEC3D31F8FF0B7CB8E2FFCC79CB541B256F4B1F2B") {
        throw "Unexpected WebView2 SDK hash"
    }
    Expand-Archive $archive -DestinationPath $sdk -Force
    $core = "$sdk\lib\net462\Microsoft.Web.WebView2.Core.dll"
    $forms = "$sdk\lib\net462\Microsoft.Web.WebView2.WinForms.dll"
    Copy-Item $core,$forms,"$sdk\runtimes\win-x64\native\WebView2Loader.dll" out -Force
    Copy-Item "$sdk\LICENSE.txt" out\WebView2-LICENSE.txt -Force
    Copy-Item "$sdk\NOTICE.txt" out\WebView2-NOTICE.txt -Force
    Copy-Item assets\* out -Recurse -Force
    Copy-Item docs\*.txt,src\*.cs out\Instructions -Force
    $common = @('/nologo','/optimize','/target:winexe','/win32icon:assets\VerticalStudio.ico','/r:System.Web.Extensions.dll')
    $sources = @('/r:System.Net.Http.dll','/r:System.Web.dll','/r:System.Security.dll','src\Studio.cs','src\Layouts.cs','src\Publish.cs')
    & $compiler @common /platform:x64 /main:Studio /out:out\VerticalStudio.exe "/r:$core" "/r:$forms" @sources src\TikTokStudio.cs
    if ($LASTEXITCODE) {throw "Editor build failed"}
    foreach ($old in @('out\AutoExport.exe','out\StudioBrowser\TikTokStudio.exe','out\StudioBrowser\Microsoft.Web.WebView2.Core.dll','out\StudioBrowser\Microsoft.Web.WebView2.WinForms.dll','out\StudioBrowser\WebView2Loader.dll','out\StudioBrowser\LICENSE.txt','out\StudioBrowser\NOTICE.txt')) {
        if (Test-Path -LiteralPath $old) {Remove-Item -LiteralPath $old}
    }
    $disabled = 'out\Auto Export\Auto Export disabled.lnk'
    New-Item -ItemType Directory -Force 'out\Auto Export' | Out-Null
    $link = (New-Object -ComObject WScript.Shell).CreateShortcut((Join-Path $PSScriptRoot $disabled))
    $link.TargetPath = (Resolve-Path out\VerticalStudio.exe).Path
    $link.Arguments = '--background'
    $link.WorkingDirectory = (Resolve-Path out).Path
    $link.Save()

    Write-Output "Built desktop\out. No app or startup task started."
} finally { Pop-Location }
