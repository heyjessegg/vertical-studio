# All custom presets, assets, game rules, queue state and UI work stay in the fixture.
$layoutMutex = 'Local\VerticalStudioLayoutsTest-' + [guid]::NewGuid()
(Get-Content src\Layouts.cs -Raw).Replace('Local\heyjesseVerticalStudioAutoExport', $layoutMutex) | Set-Content "$run\TestLayouts.cs" -Encoding UTF8
& $cc /nologo /main:LayoutTests /r:System.Net.Http.dll /r:System.Web.Extensions.dll /r:System.Web.dll /r:System.Security.dll "/out:$run\Layouts.exe" src\Studio.cs "$run\TestLayouts.cs" src\Publish.cs tests\Layouts.cs
if ($LASTEXITCODE) {throw 'Layout fixture build failed'}
& "$run\Layouts.exe" $run "$bin\ffmpeg7.exe"
if ($LASTEXITCODE) {throw 'Custom layout checks failed'}
