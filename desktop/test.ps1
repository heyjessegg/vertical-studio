# No real account or clip folder required. Run build.ps1 first.
$ErrorActionPreference = 'Stop'
Push-Location $PSScriptRoot
try {
    if(@(Get-ChildItem out -Filter *.exe -Recurse -File).Count -ne 1 -or !(Test-Path out\VerticalStudio.exe)){throw 'Build must contain only the unified application executable'}
    $cc = "$env:windir\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
    $authRun=Join-Path $PSScriptRoot ('.cache\google-reconnect-'+[guid]::NewGuid())
    New-Item -ItemType Directory -Path $authRun | Out-Null
    & $cc /nologo /main:GoogleReconnectQA /r:System.Net.Http.dll /r:System.Web.Extensions.dll /r:System.Web.dll /r:System.Security.dll "/out:$authRun\GoogleReconnect.exe" src\Studio.cs src\Layouts.cs src\Publish.cs tests\GoogleReconnect.cs
    if ($LASTEXITCODE) {throw 'Google reconnect fixture build failed'}
    & "$authRun\GoogleReconnect.exe" $authRun
    if ($LASTEXITCODE) {throw 'Google reconnect checks failed'}
    $bin = (Get-ChildItem "$env:LOCALAPPDATA\Medal\recorder-*\ffmpeg7.exe" | Sort-Object LastWriteTime -Descending | Select-Object -First 1).Directory.FullName
    if (!$bin) {throw 'Medal recorder tools not found'}
    $run = Join-Path $PSScriptRoot ('.cache\run-' + [guid]::NewGuid())
    foreach ($folder in 'Clips\Valorant','Clips\Rocket League','Exports','Auto Export') {
        New-Item -ItemType Directory -Force (Join-Path $run $folder) | Out-Null
    }
    foreach ($test in 'Watcher','GameGate','AppHost','Publishing','Recovery','Settings','Reference','Activity','VisualRegression') {
        & $cc /nologo /r:System.Net.Http.dll /r:System.Web.Extensions.dll "/out:$run\$test.exe" "tests\$test.cs"
        if ($LASTEXITCODE) {throw "Compile failed for $test"}
    }
    & $cc /nologo /main:UpdateQA /r:System.Net.Http.dll /r:System.Web.Extensions.dll /r:System.Web.dll /r:System.Security.dll /r:System.IO.Compression.dll /r:System.IO.Compression.FileSystem.dll "/out:$run\Updates.exe" src\Studio.cs src\Layouts.cs src\Publish.cs tests\Updates.cs
    if ($LASTEXITCODE) {throw 'Update fixture build failed'}
    $helperSource = Join-Path $run 'UpdateHelper.cs'
    (Get-Content src\Studio.cs -Raw).Replace('Local\heyjesseVerticalStudioApplication', ('Local\VerticalStudioUpdateQA-' + [guid]::NewGuid())) | Set-Content $helperSource
    & $cc /nologo /target:winexe /main:Studio /r:System.Net.Http.dll /r:System.Web.Extensions.dll /r:System.Web.dll /r:System.Security.dll "/out:$run\UpdateHelper.exe" $helperSource src\Layouts.cs src\Publish.cs
    if ($LASTEXITCODE) {throw 'Isolated update helper build failed'}
    & "$run\Updates.exe" $run "$PSScriptRoot\out" "$run\UpdateHelper.exe"
    if ($LASTEXITCODE) {throw 'Update safety checks failed'}
    & $cc /nologo /main:GameSelectionQA /r:System.Net.Http.dll /r:System.Web.Extensions.dll /r:System.Web.dll /r:System.Security.dll "/out:$run\GameSelection.exe" src\Studio.cs src\Layouts.cs src\Publish.cs tests\GameSelection.cs
    if ($LASTEXITCODE) {throw 'Game selection fixture build failed'}
    & "$run\GameSelection.exe" $run
    if ($LASTEXITCODE) {throw 'Game selection checks failed'}
    & "$run\Settings.exe" "$PSScriptRoot\out\VerticalStudio.exe" $run
    if ($LASTEXITCODE) {throw 'Settings checks failed'}
    & "$run\Activity.exe" "$PSScriptRoot\out\VerticalStudio.exe" $run
    if ($LASTEXITCODE) {throw 'Activity checks failed'}
    & "$run\AppHost.exe" "$PSScriptRoot\out\VerticalStudio.exe" $run
    if ($LASTEXITCODE) {throw 'Unified app lifecycle checks failed'}
    & "$bin\ffmpeg7.exe" -nostdin -loglevel error -f lavfi -i testsrc2=size=1280x720:rate=60 -f lavfi -i sine=frequency=440 -t 2 -c:v libx264 -preset ultrafast -c:a aac "$run\fixture.mp4"
    if ($LASTEXITCODE) {throw 'Fixture generation failed'}
    & $cc /nologo /main:RocketTest /r:System.Net.Http.dll /r:System.Web.Extensions.dll /r:System.Web.dll /r:System.Security.dll "/out:$run\RocketTrim.exe" src\Studio.cs src\Layouts.cs src\Publish.cs tests\RocketTrim.cs
    if ($LASTEXITCODE) {throw 'Rocket trim fixture compilation failed'}
    & "$run\RocketTrim.exe" "$run\RocketTrim"
    if ($LASTEXITCODE) {throw 'Rocket trim checks failed'}
    & $cc /nologo /main:AutoTrimTest /r:System.Net.Http.dll /r:System.Web.Extensions.dll /r:System.Web.dll /r:System.Security.dll "/out:$run\AutoTrim.exe" src\Studio.cs src\Layouts.cs src\Publish.cs tests\AutoTrim.cs
    if ($LASTEXITCODE) {throw 'Auto trim fixture build failed'}
    & "$run\AutoTrim.exe" $run "$run\fixture.mp4"
    if ($LASTEXITCODE) {throw 'Auto trim checks failed'}
    & $cc /nologo /main:ReviewInboxTest /r:System.Net.Http.dll /r:System.Web.Extensions.dll /r:System.Web.dll /r:System.Security.dll "/out:$run\ReviewInbox.exe" src\Studio.cs src\Layouts.cs src\Publish.cs tests\ReviewInbox.cs
    if ($LASTEXITCODE) {throw 'Review inbox fixture build failed'}
    & "$run\ReviewInbox.exe" $run "$run\fixture.mp4"
    if ($LASTEXITCODE) {throw 'Review inbox checks failed'}
    & $cc /nologo /main:TwitchOverlayQA /r:System.Net.Http.dll /r:System.Web.Extensions.dll /r:System.Web.dll /r:System.Security.dll "/out:$run\TwitchOverlays.exe" src\Studio.cs src\Layouts.cs src\Publish.cs tests\TwitchOverlays.cs
    if ($LASTEXITCODE) {throw 'Twitch overlay fixture build failed'}
    & "$run\TwitchOverlays.exe" $run "$run\fixture.mp4"
    if ($LASTEXITCODE) {throw 'Twitch overlay checks failed'}
    & $cc /nologo /main:BatchStateQA /r:System.Net.Http.dll /r:System.Web.Extensions.dll /r:System.Web.dll /r:System.Security.dll "/out:$run\BatchState.exe" src\Studio.cs src\Layouts.cs src\Publish.cs tests\BatchState.cs
    if ($LASTEXITCODE) {throw 'Batch state fixture build failed'}
    & "$run\BatchState.exe" $run "$run\fixture.mp4"
    if ($LASTEXITCODE) {throw 'Batch state regression checks failed'}
    & $cc /nologo /r:System.Web.Extensions.dll "/out:$run\Polish.exe" tests\Polish.cs
    if ($LASTEXITCODE) {throw 'Polish fixture build failed'}
    & "$run\Polish.exe" "$PSScriptRoot\out\VerticalStudio.exe" $run "$run\fixture.mp4"
    if ($LASTEXITCODE) {throw 'Polish workflow checks failed'}
    & $cc /nologo /r:System.Web.Extensions.dll "/out:$run\Finishing.exe" tests\Finishing.cs
    if ($LASTEXITCODE) {throw 'Finishing fixture build failed'}
    & "$run\Finishing.exe" "$PSScriptRoot\out\VerticalStudio.exe" $run "$run\fixture.mp4"
    if ($LASTEXITCODE) {throw 'Timeline and export workflow checks failed'}
    . .\tests\recovery-ui.ps1
    . .\tests\publish-all.ps1
    & $cc /nologo /main:CaptionQA /r:System.Net.Http.dll /r:System.Web.Extensions.dll /r:System.Web.dll /r:System.Security.dll "/out:$run\Captions.exe" src\Studio.cs src\Layouts.cs src\Publish.cs tests\Captions.cs
    if ($LASTEXITCODE) {throw 'Caption fixture build failed'}
    & "$run\Captions.exe"
    if ($LASTEXITCODE) {throw 'Caption checks failed'}
    & "$run\Reference.exe" "$PSScriptRoot\out\VerticalStudio.exe" $run "$run\fixture.mp4"
    if ($LASTEXITCODE) {throw 'Preset reference checks failed'}
    & "$run\VisualRegression.exe" "$PSScriptRoot\out\VerticalStudio.exe" $run "$bin\ffmpeg7.exe"
    if ($LASTEXITCODE) {throw 'Visual regression checks failed'}
    & $cc /nologo /main:ProjectQA /r:System.Net.Http.dll /r:System.Web.Extensions.dll /r:System.Web.dll /r:System.Security.dll "/out:$run\Projects.exe" src\Studio.cs src\Layouts.cs src\Publish.cs tests\Projects.cs
    if ($LASTEXITCODE) {throw 'Project fixture build failed'}
    & "$run\Projects.exe" $run "$bin\ffmpeg7.exe" "$run\fixture.mp4"
    if ($LASTEXITCODE) {throw 'Project and timeline checks failed'}
    & $cc /nologo /main:CutQA /r:System.Net.Http.dll /r:System.Web.Extensions.dll /r:System.Web.dll /r:System.Security.dll "/out:$run\Cuts.exe" src\Studio.cs src\Layouts.cs src\Publish.cs tests\Cuts.cs
    if ($LASTEXITCODE) {throw 'Cut fixture build failed'}
    & "$run\Cuts.exe" $run "$bin\ffmpeg7.exe"
    if ($LASTEXITCODE) {throw 'Timeline split/delete checks failed'}
    . .\tests\layouts.ps1
    & $cc /nologo /main:HighlightQA /r:System.Net.Http.dll /r:System.Web.Extensions.dll /r:System.Web.dll /r:System.Security.dll "/out:$run\Highlights.exe" src\Studio.cs src\Layouts.cs src\Publish.cs tests\Highlights.cs
    if ($LASTEXITCODE) {throw 'Highlight fixture build failed'}
    & $cc /nologo /main:RoadmapQA /r:System.Net.Http.dll /r:System.Web.Extensions.dll /r:System.Web.dll /r:System.Security.dll "/out:$run\Roadmap.exe" src\Studio.cs src\Layouts.cs src\Publish.cs tests\Roadmap.cs
    if ($LASTEXITCODE) {throw 'Roadmap fixture build failed'}
    & "$run\Roadmap.exe" $run "$run\fixture.mp4"
    if ($LASTEXITCODE) {throw 'Review/setup checks failed'}
    & "$run\Highlights.exe" $run "$bin\ffmpeg7.exe"
    if ($LASTEXITCODE) {throw 'Local highlight checks failed'}
    & "$run\Watcher.exe" "$PSScriptRoot\out\VerticalStudio.exe" $bin "$PSScriptRoot\out" $run "$run\fixture.mp4" "$run\fixture.mp4"
    if ($LASTEXITCODE) {throw 'Watcher test failed'}
    & "$run\GameGate.exe" "$PSScriptRoot\out\VerticalStudio.exe" $run "$run\fixture.mp4"
    if ($LASTEXITCODE) {throw 'Game-aware Auto Export checks failed'}
    foreach ($game in 'Valorant','Rocket League') {
        $video = Get-ChildItem "$run\Exports\$game" -Filter *.mp4
        $format = & "$bin\ffprobe.exe" -v error -select_streams v:0 -show_entries stream=width,height,r_frame_rate -of csv=p=0 $video.FullName
        if ($format -ne '1080,1920,60/1') {throw "Unexpected $game format $format"}
        Write-Output "$game $format"
    }
    . .\tests\formats-and-caption.ps1
    # Accelerate the polling clock only in the isolated test assembly.
    $source = Get-Content src\Publish.cs -Raw
    if (!$source.Contains('const int intervalMs=60000;')) {throw 'Review status check timing'}
    $source.Replace('const int intervalMs=60000;', 'const int intervalMs=100;') | Set-Content "$run\Fast.cs" -Encoding UTF8
    & $cc /nologo /target:winexe /main:Studio /r:System.Net.Http.dll /r:System.Web.Extensions.dll /r:System.Web.dll /r:System.Security.dll "/out:$run\Fast.exe" src\Studio.cs src\Layouts.cs "$run\Fast.cs"
    if ($LASTEXITCODE) {throw 'Build of isolated test assembly failed'}
    foreach ($test in 'Publishing','Recovery') {
        & "$run\$test.exe" "$run\Fast.exe" "$run\$test.bin"
        if ($LASTEXITCODE) {throw "$test failed"}
    }
    # Isolate the UI fixture from any installed watcher mutex and account state.
    (Get-Content src\Studio.cs -Raw).Replace('Local\heyjesseVerticalStudioAutoExport', ('Local\VerticalStudioSettingsTest-' + [guid]::NewGuid())) | Set-Content "$run\SettingsStudio.cs" -Encoding UTF8
    & $cc /nologo /main:SettingsUI /r:System.Net.Http.dll /r:System.Web.Extensions.dll /r:System.Web.dll /r:System.Security.dll "/out:$run\SettingsUI.exe" "$run\SettingsStudio.cs" src\Layouts.cs src\Publish.cs tests\SettingsUI.cs
    if ($LASTEXITCODE) {throw 'Settings UI fixture build failed'}
    & "$run\SettingsUI.exe" $run
    if ($LASTEXITCODE) {throw 'Settings UI checks failed'}
    Write-Output "Offline checks passed. Artifacts in $run"
} finally {Pop-Location}
