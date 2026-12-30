using System;
using System.IO;
using System.Linq;
using System.Drawing;
using System.Reflection;
using System.Collections.Generic;
using System.Windows.Forms;
partial class Studio {
 public static void ReviewInboxQA(string root,string fixture){
  home=Path.Combine(root,"ReviewInbox");Directory.CreateDirectory(home);gameProcessRunning=n=>false;EnsureTools();
  var settings=new FolderSettings{Clips=Path.Combine(home,"Clips"),Exports=Path.Combine(home,"Exports")};Directory.CreateDirectory(settings.Clips);settings.Save();
  string source=Path.Combine(settings.Clips,"RocketLeague.mp4"),output=Path.Combine(settings.Exports,"review.mp4");Directory.CreateDirectory(settings.Exports);File.Copy(fixture,source);Render(source,1,Default(1),0,2,output,false,false,p=>{});
  var windows=HighlightWindows(new[]{1.0,6.0,20.0,29.0},30,5,3);var mapped=ReviewInboxStore.MapEvents(windows);
  if(!mapped.Select(x=>x.Time).SequenceEqual(new[]{1.0,6.0,14.0,22.0}))throw new Exception("Merged/gapped output event mapping failed");
  var longWindows=HighlightWindows(Enumerable.Range(0,40).Select(i=>1.0+i*3),125,5,3);if(ReviewInboxStore.MapEvents(longWindows).Count!=40)throw new Exception("90-second boundaries duplicated/lost events");
  var moments=new List<HighlightMoment>{new HighlightMoment(0,2,3){Cues=new List<EventCue>{new EventCue{Time=.25,Kind="Goals"},new EventCue{Time=1,Kind="Saves"},new EventCue{Time=1.75,Kind="Assists"}}}};
  ReviewInboxStore.Record(source,output,"Rocket League",2,moments,"Review detected goals, saves and assists before posting.");var entry=ReviewInboxStore.Load().Single();
  if(!ReviewInboxStore.Current(entry)||entry.Events.Count!=3||ReviewInboxStore.ForSource(source).Count!=3)throw new Exception("Review persistence/source cues failed");
  ReviewInboxStore.Dismiss(entry,true);if(!ReviewInboxStore.Load().Single().Dismissed||!File.Exists(output))throw new Exception("Dismiss deleted/lost state");ReviewInboxStore.Dismiss(entry,false);
  Directory.CreateDirectory(settings.StateFolder());File.WriteAllText(Path.Combine(settings.StateFolder(),"Activity.json"),new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(new ActivitySnapshot{Items=new List<ActivityItem>{new ActivityItem{Key="fixture",Source=source,Output=output,Status="Completed"}}}));
  ReviewInboxStore.ImportHistory(settings.StateFolder());if(ReviewInboxStore.Load().Count!=1)throw new Exception("History duplicated an inbox item");
  using(var timeline=new ClipTimeline{Width=600,Height=92,Duration=2,CanTrim=true,EventMarkers=entry.Events}){
   double sought=-1;timeline.Change=(a,b,p)=>sought=p;
   typeof(ClipTimeline).GetMethod("OnMouseDown",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(timeline,new object[]{new MouseEventArgs(MouseButtons.Left,1,timeline.Pixel(1),7,0)});
   if(sought!=1||timeline.Start!=0||timeline.End!=0)throw new Exception("Marker click did not seek or changed trim");
   typeof(ClipTimeline).GetMethod("OnKeyDown",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(timeline,new object[]{new KeyEventArgs(Keys.N)});if(sought!=1.75)throw new Exception("Next event keyboard seek failed");
   typeof(ClipTimeline).GetMethod("OnKeyDown",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(timeline,new object[]{new KeyEventArgs(Keys.P)});if(sought!=1)throw new Exception("Previous event keyboard seek failed");
   timeline.SetView(2,.5);if(timeline.TimeAt(timeline.Pixel(1))!=1)throw new Exception("Zoomed marker mapping failed");
  }
  Action<Func<bool>> wait=condition=>{var until=DateTime.UtcNow.AddSeconds(30);while(!condition()){if(DateTime.UtcNow>until)throw new Exception("Inbox UI timeout");Application.DoEvents();System.Threading.Thread.Sleep(20);}};
  int handoffs=0;bool trimRequested=false;using(var form=new Form{ClientSize=new Size(1048,760)})using(var inbox=new ReviewInbox((item,trim)=>{if(item.Output!=output)throw new Exception("Wrong review handoff");handoffs++;trimRequested=trim;})){
   form.Controls.Add(inbox);form.Show();inbox.RefreshInbox();
   var list=(ListView)typeof(ReviewInbox).GetField("list",BindingFlags.NonPublic|BindingFlags.Instance).GetValue(inbox);
   wait(()=>list.Items.Count==1);if(list.SelectedItems.Count!=1)throw new Exception("First review clip was not selected automatically");
   wait(()=>typeof(ReviewInbox).GetField("timeline",BindingFlags.NonPublic|BindingFlags.Instance).GetValue(inbox)!=null);
   if(list.Columns.Cast<ColumnHeader>().Sum(c=>c.Width)>list.ClientSize.Width)throw new Exception("Inbox columns overflow");var strip=(ClipTimeline)typeof(ReviewInbox).GetField("timeline",BindingFlags.NonPublic|BindingFlags.Instance).GetValue(inbox);if(strip.EventMarkers.Count!=3)throw new Exception("Inbox markers missing");
   wait(()=>!((bool)typeof(ReviewPreview).GetField("loading",BindingFlags.NonPublic|BindingFlags.Instance).GetValue(typeof(ReviewInbox).GetField("preview",BindingFlags.NonPublic|BindingFlags.Instance).GetValue(inbox))));using(var image=new Bitmap(form.Width,form.Height)){form.DrawToBitmap(image,new Rectangle(Point.Empty,image.Size));image.Save(Path.Combine(home,"review-inbox.png"));}
   var detail=(Panel)typeof(ReviewInbox).GetField("detail",BindingFlags.NonPublic|BindingFlags.Instance).GetValue(inbox);var actions=detail.Controls.OfType<FlowLayoutPanel>().Single();actions.Controls.OfType<Button>().Single(b=>b.Text=="Review").PerformClick();if(handoffs!=1||trimRequested)throw new Exception("Share handoff failed");actions.Controls.OfType<Button>().Single(b=>b.Text=="Edit trim").PerformClick();if(handoffs!=2||!trimRequested)throw new Exception("Trim handoff failed");if(ReviewInboxStore.Load().Single().Dismissed)throw new Exception("Handoff dismissed review without permission");
   actions.Controls.OfType<Button>().Single(b=>b.Text=="Dismiss").PerformClick();wait(()=>list.Items.Count==0);if(!File.Exists(output)||!ReviewInboxStore.Load().Single().Dismissed)throw new Exception("Dismiss damaged video/state");
   var show=(CheckBox)typeof(ReviewInbox).GetField("dismissed",BindingFlags.NonPublic|BindingFlags.Instance).GetValue(inbox);show.Checked=true;wait(()=>list.Items.Count==1);wait(()=>detail.Controls.OfType<FlowLayoutPanel>().Any());detail.Controls.OfType<FlowLayoutPanel>().Single().Controls.OfType<Button>().Single(b=>b.Text=="Restore").PerformClick();wait(()=>list.Items.Count==0);if(ReviewInboxStore.Load().Single().Dismissed)throw new Exception("Restore failed");form.Close();
  }
  string identity=HighlightIdentity(output);TrimFinishedVideo(output,identity,.5,1.5,System.Threading.CancellationToken.None);entry=ReviewInboxStore.Load().Single();if(entry.Events.Count!=1||entry.Events[0].Kind!="Saves"||entry.Events[0].Time!=.5||!ReviewInboxStore.Current(entry))throw new Exception("Same-file trimming did not remap markers");
  File.SetLastWriteTimeUtc(output,DateTime.UtcNow.AddMinutes(1));if(ReviewInboxStore.Current(entry))throw new Exception("Changed output trusted stale markers");
  File.Delete(output);if(ReviewInboxStore.Current(entry))throw new Exception("Missing output reported available");
  string nextOutput=Path.Combine(settings.Exports,"next.mp4");File.Copy(fixture,nextOutput);ReviewInboxStore.Record(source,nextOutput,"Valorant",2,new List<HighlightMoment>(),"");
  using(var form=new Form{ClientSize=new Size(1048,760)})using(var inbox=new ReviewInbox((item,trim)=>{throw new Exception("Next clip unexpectedly opened publishing");})){
   form.Controls.Add(inbox);form.Show();inbox.RefreshInbox();var flags=BindingFlags.NonPublic|BindingFlags.Instance;var list=(ListView)typeof(ReviewInbox).GetField("list",flags).GetValue(inbox);var detail=(Panel)typeof(ReviewInbox).GetField("detail",flags).GetValue(inbox);wait(()=>list.Items.Count==2&&list.SelectedItems.Count==1);string first=((ReviewEntry)list.SelectedItems[0].Tag).Id;
   detail.Controls.OfType<FlowLayoutPanel>().Single().Controls.OfType<Button>().Single(b=>b.Text=="Next clip").PerformClick();if(list.SelectedItems.Count!=1||((ReviewEntry)list.SelectedItems[0].Tag).Id==first)throw new Exception("Next clip did not advance");if(ReviewInboxStore.Load().Any(x=>x.Dismissed))throw new Exception("Next clip changed review decisions");if(detail.Controls.OfType<FlowLayoutPanel>().Single().Controls.OfType<Button>().Single(b=>b.Text=="Review").Enabled)throw new Exception("Missing clip permits sharing");form.Close();
  }
  Console.WriteLine("Review inbox passed: durable events, merged/gapped/split mapping, source markers, dismiss/restore preservation, history deduplication, marker seeking/zoom, synthetic UI and same-file trim remapping/stale-output guards.");
 }
}
class ReviewInboxTest{[STAThread]static int Main(string[] args){try{Application.EnableVisualStyles();Studio.ReviewInboxQA(args[0],args[1]);return 0;}catch(Exception ex){Console.Error.WriteLine(ex);return 1;}}}
