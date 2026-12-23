# Only replace modal interaction and the browser handoff in this isolated assembly.
$allSource=Get-Content src\Publish.cs -Raw
$browser='var type=System.Reflection.Assembly.GetExecutingAssembly().GetType("StudioWindow",true);'
$window='var window=(Form)Activator.CreateInstance(type,new object[]{selected,caption});window.Show(TopLevelControl??this);'
$review='return dialog.ShowDialog(this)==DialogResult.OK;'
$notice='MessageBox.Show(this,status.Text,"Publish selected platforms");'
foreach($hook in @($browser,$window,$review,$notice,'const int intervalMs=60000;')){if(!$allSource.Contains($hook)){throw 'Review combined publishing test hooks'}}
$allSource.Replace($browser,'').Replace($window,'AllPublishQA.Studio(selected,caption);').Replace($review,'return AllPublishQA.Review(dialog);').Replace($notice,'AllPublishQA.Messages.Add(status.Text);').Replace('const int intervalMs=60000;','const int intervalMs=100;') | Set-Content "$run\AllPublishSource.cs" -Encoding UTF8
& $cc /nologo /main:AllPublishQA /r:System.Net.Http.dll /r:System.Web.Extensions.dll /r:System.Web.dll /r:System.Security.dll "/out:$run\PublishAll.exe" src\Studio.cs src\Layouts.cs "$run\AllPublishSource.cs" tests\PublishAll.cs
if($LASTEXITCODE){throw 'Combined publishing fixture build failed'}
& "$run\PublishAll.exe" $run "$run\fixture.mp4" "$bin\ffmpeg7.exe"
if($LASTEXITCODE){throw 'Combined publishing checks failed'}
