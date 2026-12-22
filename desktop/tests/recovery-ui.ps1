# Replace only modal responses in an isolated test assembly. Production keeps real dialogs.
$recoverySource = Get-Content src\Publish.cs -Raw
$confirm = 'return MessageBox.Show(this,s,"Vertical Studio",MessageBoxButtons.YesNo,MessageBoxIcon.Question,MessageBoxDefaultButton.Button2)==DialogResult.Yes;'
$notice = 'MessageBox.Show(this,ex.Message+"\nCheck Instagram before retrying.","Instagram");'
if (!$recoverySource.Contains($confirm) -or !$recoverySource.Contains($notice)) {throw 'Review recovery dialog test hooks'}
$recoverySource.Replace($confirm, 'return RecoveryUI.Confirm(s);').Replace($notice, 'RecoveryUI.Messages.Add(ex.Message);') | Set-Content "$run\RecoveryPublish.cs" -Encoding UTF8
& $cc /nologo /main:RecoveryUI /r:System.Net.Http.dll /r:System.Web.Extensions.dll /r:System.Web.dll /r:System.Security.dll "/out:$run\RecoveryUI.exe" src\Studio.cs src\Layouts.cs "$run\RecoveryPublish.cs" tests\RecoveryUI.cs
if ($LASTEXITCODE) {throw 'Publisher recovery UI fixture build failed'}
& "$run\RecoveryUI.exe" $run "$run\fixture.mp4" "$bin\ffmpeg7.exe"
if ($LASTEXITCODE) {throw 'Publisher recovery UI checks failed'}
