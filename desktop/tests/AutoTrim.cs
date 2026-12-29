using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Threading;
partial class Studio {
 public static void AutoTrimQA(string root,string fixture){
  home=Path.Combine(root,"AutoTrim");Directory.CreateDirectory(home);gameProcessRunning=n=>false;
  string clips=Path.Combine(home,"Clips"),exports=Path.Combine(home,"Exports"),state=Path.Combine(home,"State");Directory.CreateDirectory(clips);
  var settings=new FolderSettings{Clips=clips,Exports=exports,AutoTrimValorant=true,AutoExportGames=new[]{"Valorant"}};settings.Save();
  if(!FolderSettings.Load().AutoTrimValorant)throw new Exception("Trim setting lost");
  var windows=HighlightWindows(new[]{1.0,6.0,20.0,29.0},30,5,3);
  if(windows.Count!=3||windows[0].Start!=0||windows[0].End!=9||windows[0].Events!=2||windows[2].End!=30)throw new Exception("5/3 overlap/clamping failed");
  using(var parent=new AutoRenderGuard(()=>"")){using(var child=new AutoRenderGuard(()=>"")){}if(autoRenderGuard!=parent)throw new Exception("Nested guard lost");}
  var custom=LayoutLibrary.FromLegacy(0,Default(0));custom.Id=Guid.NewGuid().ToString("N");custom.Name="Fixture Twitch";custom.Elements.Add(LayoutLibrary.TwitchOverlay("Twitch tag","fixture_channel"));LayoutLibrary.Save(custom);File.WriteAllText(LayoutLibrary.RulesFile,new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(new List<GameRule>{new GameRule{Game="Valorant",PresetId=custom.Id}}));
  var worker=new AutoQueue(clips,exports,state);worker.Seed();int scans=0;
  autoHighlightScan=(path,progress)=>{scans++;return new List<HighlightMoment>{new HighlightMoment(.25,1.25,1){Cues=new List<EventCue>{new EventCue{Time=.75,Kind="Kill"}}}};};
  string source=Path.Combine(clips,"Valorant-one.mp4");File.Copy(fixture,source);string original=HighlightIdentity(source);
  worker.Scan();Thread.Sleep(8200);worker.Scan();
  var completed=ActivitySnapshot.Load(state).Items.Single(x=>x.Status=="Completed");
  var review=ReviewInboxStore.Load().Single();if(review.Output!=completed.Output||review.Events.Count!=1||review.Events[0].Time!=.5||review.Events[0].Kind!="Kill")throw new Exception("Auto Export review markers were not saved");
  if(scans!=1||Math.Abs(FinishedDuration(completed.Output)-1)>.15||!completed.Error.Contains("Review before posting")||HighlightIdentity(source)!=original)throw new Exception("Automatic trimmed output failed");
  worker.Scan();if(scans!=1)throw new Exception("Duplicate scanned");
  autoHighlightScan=(path,progress)=>new List<HighlightMoment>();File.Copy(fixture,Path.Combine(clips,"Valorant-two.mp4"));worker.Scan();Thread.Sleep(8200);worker.Scan();
  var fallback=ActivitySnapshot.Load(state).Items.Single(x=>x.Source.EndsWith("two.mp4"));if(fallback.Status!="Completed"||!fallback.Error.Contains("Full clip")||Math.Abs(FinishedDuration(fallback.Output)-2)>.15)throw new Exception("No-event fallback failed");
  string saved=fallback.Output,identity=HighlightIdentity(saved);byte[] bytes=File.ReadAllBytes(saved);
  string backup=TrimFinishedVideo(saved,identity,.25,1.25,CancellationToken.None);
  if(!File.ReadAllBytes(backup).SequenceEqual(bytes)||Math.Abs(FinishedDuration(saved)-1)>.15)throw new Exception("Replacement/backup failed");
  if(Probe(saved,"-select_streams v:0 -show_entries stream=width,height")!="1080,1920"||String.IsNullOrEmpty(Probe(saved,"-select_streams a:0 -show_entries stream=codec_name")))throw new Exception("Layout/audio lost");
  bytes=File.ReadAllBytes(saved);bool rejected=false;try{TrimFinishedVideo(saved,identity,0,.5,CancellationToken.None);}catch(IOException){rejected=true;}if(!rejected||!bytes.SequenceEqual(File.ReadAllBytes(saved)))throw new Exception("Stale source overwritten");
  rejected=false;try{TrimFinishedVideo(saved,HighlightIdentity(saved),0,.5,new CancellationToken(true));}catch(OperationCanceledException){rejected=true;}if(!rejected||!bytes.SequenceEqual(File.ReadAllBytes(saved)))throw new Exception("Cancelled trim changed source");
  if(Directory.GetFiles(Path.GetDirectoryName(saved),"*.mp4").Length!=2)throw new Exception("Scratch output leaked");
  Exception uiError=null;using(var timer=new System.Windows.Forms.Timer{Interval=400}){timer.Tick+=(o,e)=>{var dialog=System.Windows.Forms.Application.OpenForms.Cast<System.Windows.Forms.Form>().FirstOrDefault(f=>f.Text=="Trim saved video");if(dialog==null)return;timer.Stop();try{var values=dialog.Controls.OfType<System.Windows.Forms.NumericUpDown>().ToArray();values[0].Value=.8m;values[1].Value=.2m;dialog.Controls.OfType<System.Windows.Forms.Button>().Single(b=>b.Text=="Save trim to this video").PerformClick();if(!dialog.Controls.OfType<System.Windows.Forms.Label>().Any(l=>l.Text.Contains("at least 0.1")))throw new Exception("Invalid UI range accepted");using(var image=new System.Drawing.Bitmap(dialog.Width,dialog.Height)){dialog.DrawToBitmap(image,new System.Drawing.Rectangle(System.Drawing.Point.Empty,image.Size));image.Save(Path.Combine(home,"trim-dialog.png"));}}catch(Exception ex){uiError=ex;}finally{dialog.Close();}};timer.Start();if(TrimFinishedDialog(null,saved))throw new Exception("Cancel reported saved");}if(uiError!=null)throw uiError;if(!bytes.SequenceEqual(File.ReadAllBytes(saved)))throw new Exception("Dialog cancel modified video");
 }
}
class AutoTrimTest {
 [STAThread] static int Main(string[] args){try{Studio.AutoTrimQA(args[0],args[1]);Console.WriteLine("Auto trim passed: 5/3 merge/clamp, settings, nested guards, queue render, deduplication, full-clip fallback, replace/backup, dimensions/audio, stale/cancel preservation.");return 0;}catch(Exception ex){Console.Error.WriteLine(ex);return 1;}}
}
