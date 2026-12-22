# Run from test.ps1 inside the isolated test directory.
& $cc /nologo "/out:$run\Formats.exe" tests\Formats.cs
if ($LASTEXITCODE) {throw "Format checker build failed"}
& "$run\Formats.exe" "$PWD\out\VerticalStudio.exe" "$bin\ffmpeg7.exe" $video.FullName "$run\instagram.mp4"
if ($LASTEXITCODE) {throw "Format routing failed"}
$shape = & "$bin\ffprobe.exe" -v error -select_streams v:0 -show_entries stream=width,height,r_frame_rate -of csv=p=0 "$run\instagram.mp4"
if ($shape -ne '720,1280,30/1') {throw "Unexpected Instagram output $shape"}
Write-Output "Instagram $shape"
Copy-Item out\*.dll $run
New-Item -ItemType Directory -Force "$run\work" | Out-Null
Copy-Item tests\fixture.html "$run\work"
$helper = Get-Content src\TikTokStudio.cs -Raw
if (!$helper.Contains('#if LOCAL_TEST')) {throw 'Missing local fixture mode'}
$helper.Replace('void Say(string text){','void Say(string text){Console.WriteLine(text);').Replace('File.ReadAllText("work/fixture.html")','File.ReadAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"work","fixture.html"))').Replace('if(result=="wait")','Console.WriteLine(result);if(result=="wait")').Replace('Width=1350;', 'Opacity=0;ShowInTaskbar=false;Width=1350;').Replace('Application.Run(new StudioWindow','Task.Delay(45000).ContinueWith(t=>Environment.Exit(3));Application.Run(new StudioWindow') | Set-Content "$run\Window.cs" -Encoding UTF8
& $cc /nologo /platform:x64 /define:LOCAL_TEST /main:IntegratedBrowserQA /r:System.Net.Http.dll /r:System.Web.Extensions.dll /r:System.Web.dll /r:System.Security.dll "/r:$run\Microsoft.Web.WebView2.Core.dll" "/r:$run\Microsoft.Web.WebView2.WinForms.dll" "/out:$run\Window.exe" src\Studio.cs src\Layouts.cs src\Publish.cs "$run\Window.cs" tests\IntegratedBrowser.cs
if ($LASTEXITCODE) {throw 'WebView fixture build failed'}
Push-Location $run
$previousDir=[Environment]::CurrentDirectory
[Environment]::CurrentDirectory=$run
try {
    & "$run\Window.exe" "$run\fixture.mp4" "$bin\ffmpeg7.exe"
    if ($LASTEXITCODE) {throw "Local caption test failed"}
} finally {[Environment]::CurrentDirectory=$previousDir; Pop-Location}
