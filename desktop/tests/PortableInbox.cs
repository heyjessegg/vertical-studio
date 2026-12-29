using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Collections;
using System.Drawing;
using System.Windows.Forms;
using System.Threading;
// Exercise the extracted release assembly without Main, a watcher or account access.
class PortableInboxQA {
 static BindingFlags flags=BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Static|BindingFlags.Instance;
 static object Field(object value,string name){return value.GetType().GetField(name,flags).GetValue(value);}
 static void Check(bool value,string message){if(!value)throw new Exception(message);}
 static void Wait(Func<bool> ready){var until=DateTime.UtcNow.AddSeconds(30);while(!ready()){if(DateTime.UtcNow>until)throw new Exception("Extracted inbox timed out");Application.DoEvents();Thread.Sleep(20);}}
 [STAThread] static int Main(string[] args){try{
  Application.EnableVisualStyles();string root=Path.GetFullPath(args[0]);var assembly=Assembly.LoadFrom(Path.Combine(root,"VerticalStudio.exe"));var studio=assembly.GetType("Studio");studio.GetField("home",flags).SetValue(null,root);
  var store=assembly.GetType("Studio+ReviewInboxStore");Check(((IList)store.GetMethod("Load").Invoke(null,null)).Count==0,"Package contains review state");
  string source=Path.GetFullPath(args[1]),output=Path.Combine(root,"TrimChecks","Finished.mp4");Check(File.Exists(output),"Run PortableTrims before this fixture");
  object moments=studio.GetMethod("HighlightWindows",flags).Invoke(null,new object[]{new double[]{.25,.75},1.0,5.0,3.0});
  store.GetMethod("Record").Invoke(null,new object[]{source,output,"Valorant",1.0,moments,"Synthetic extracted-package review"});
  var entries=(IList)store.GetMethod("Load").Invoke(null,null);var entry=entries[0];Check(entries.Count==1&&((IList)Field(entry,"Events")).Count==2,"Event metadata did not persist");
  store.GetMethod("Dismiss").Invoke(null,new object[]{entry,true});Check((bool)Field(((IList)store.GetMethod("Load").Invoke(null,null))[0],"Dismissed")&&File.Exists(output),"Dismiss changed media or lost state");store.GetMethod("Dismiss").Invoke(null,new object[]{entry,false});
  using(var form=new Form{ClientSize=new Size(1048,760)})using(var inbox=(Panel)Activator.CreateInstance(assembly.GetType("Studio+ReviewInbox"),flags,null,new object[]{null},null)){
   form.Controls.Add(inbox);form.Show();inbox.GetType().GetMethod("RefreshInbox").Invoke(inbox,null);var list=(ListView)Field(inbox,"list");Wait(()=>list.Items.Count==1);list.Items[0].Selected=true;Wait(()=>Field(inbox,"timeline")!=null);var timeline=(Control)Field(inbox,"timeline");Check(((IList)Field(timeline,"EventMarkers")).Count==2,"Shipped timeline omitted event markers");
   int x=(int)timeline.GetType().GetMethod("Pixel").Invoke(timeline,new object[]{.75});timeline.GetType().GetMethod("OnMouseDown",flags).Invoke(timeline,new object[]{new MouseEventArgs(MouseButtons.Left,1,x,7,0)});Check((double)Field(timeline,"Position")==.75,"Shipped marker did not seek");
   Wait(()=>!(bool)Field(Field(inbox,"preview"),"loading"));using(var image=new Bitmap(form.Width,form.Height)){form.DrawToBitmap(image,new Rectangle(Point.Empty,image.Size));image.Save(Path.Combine(root,"portable-inbox.png"));}form.Close();
  }
  string identity=(string)studio.GetMethod("HighlightIdentity",flags).Invoke(null,new object[]{output});studio.GetMethod("TrimFinishedVideo",flags).Invoke(null,new object[]{output,identity,.1,.8,CancellationToken.None});entry=((IList)store.GetMethod("Load").Invoke(null,null))[0];var cues=(IList)Field(entry,"Events");Check(cues.Count==2&&Math.Abs((double)Field(cues[0],"Time")-.15)<.001&&Math.Abs((double)Field(cues[1],"Time")-.65)<.001,"Shipped trim did not move event markers");
  Check((bool)store.GetMethod("Current").Invoke(null,new object[]{entry}),"Trim identity not updated");Console.WriteLine("Extracted inbox passed: clean defaults, persistence, dismiss/restore without deletion, visible/clickable event markers and same-file trim remapping. Synthetic footage only; no watcher or account access.");return 0;
 }catch(Exception ex){Console.Error.WriteLine(ex);return 1;}}
}
