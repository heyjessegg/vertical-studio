using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Drawing;
using System.Windows.Forms;
using System.Web.Script.Serialization;
class ActivityQA {
 static void Check(bool ok,string message){if(!ok)throw new Exception(message);}
 [STAThread] static void Main(string[] args){
 var studio=Assembly.LoadFrom(args[0]).GetType("Studio");
 string root=Path.Combine(args[1],"ActivityUI");Directory.CreateDirectory(root);
 var type=studio.GetNestedType("ActivityWindow",BindingFlags.NonPublic);
 Application.EnableVisualStyles();
 using(var window=(Form)Activator.CreateInstance(type,new object[]{root})){
 var flags=BindingFlags.Instance|BindingFlags.NonPublic;
 var grid=(DataGridView)type.GetField("grid",flags).GetValue(window);
 var summary=(Label)type.GetField("summary",flags).GetValue(window);
 var details=(TextBox)type.GetField("details",flags).GetValue(window);
 Action refresh=()=>type.GetMethod("RefreshActivity").Invoke(window,null);
 string path=Path.Combine(root,"Activity.json");Exception failure=null;
 window.Shown+=(o,e)=>{try{
 refresh();Check(grid.Rows.Count==0&&summary.Text.Contains("No recorded activity"),"Empty activity guidance missing");
 var items=new[]{"Waiting","Exporting","Completed","Failed"}.Select((s,i)=>new{Key=s,Source=Path.Combine(root,"RocketLeague-"+s+".mp4"),Status=s,Output=s=="Completed"?Path.Combine(root,"export.mp4"):"",Error=s=="Failed"?"Automatic retry scheduled. File is busy.":"",Progress=s=="Exporting"?47:0,Attempts=i,Updated=DateTime.UtcNow,Retry=s=="Failed"?DateTime.UtcNow.AddMinutes(1):default(DateTime)}).ToArray();
 Action<DateTime> save=time=>File.WriteAllText(path,new JavaScriptSerializer().Serialize(new{Status="Paused",Updated=time,Items=items}));
 save(DateTime.UtcNow);refresh();Check(grid.Rows.Count==4&&summary.Text.StartsWith("Paused"),"Activity rows or pause missing");
 Check((string)grid.Rows[0].Cells[1].Value=="Exporting"&&(string)grid.Rows[0].Cells[2].Value=="47%","Live progress missing");
 grid.Rows[2].Selected=true;Check(details.Text.Contains("File is busy")&&details.Text.Contains("Auto Export will retry at")&&details.Text.Contains("do not need to add it again"),"Failure details or automatic retry guidance missing");
 refresh();Check(grid.SelectedRows.Count==1&&(string)grid.SelectedRows[0].Cells[1].Value=="Failed","Refresh lost selection");
 using(var picture=new Bitmap(window.Width,window.Height)){window.DrawToBitmap(picture,new Rectangle(Point.Empty,picture.Size));picture.Save(Path.Combine(root,"activity.png"));}
 save(DateTime.UtcNow.AddMinutes(-2));refresh();Check(summary.Text.Contains("No recent update"),"Stopped/stale warning missing");
 File.WriteAllText(path,"invalid JSON");refresh();Check(summary.Text.StartsWith("Cannot refresh")&&grid.Rows.Count==4,"Read failure lost last known rows");
 save(DateTime.UtcNow);refresh();Check(summary.Text.StartsWith("Paused"),"Read failure did not recover");
 File.WriteAllText(path,new JavaScriptSerializer().Serialize(new{Status="Waiting for game to close: SyntheticGame.exe",Updated=DateTime.UtcNow,Items=new[]{new{Key="game-wait",Source="clip.mp4",Status="Waiting",Output="",Error="Waiting for game to close: SyntheticGame.exe",Progress=0,Attempts=0,Updated=DateTime.UtcNow,Retry=default(DateTime)}}}));refresh();grid.Rows[0].Selected=true;Check(summary.Text.Contains("Waiting for game")&&details.Text.Contains("SyntheticGame.exe")&&(string)grid.Rows[0].Cells[1].Value=="Waiting","Game-wait explanation missing");
 File.WriteAllText(path,new JavaScriptSerializer().Serialize(new{Status="Watching",Updated=DateTime.UtcNow,Items=Enumerable.Repeat(items[2],100).ToArray()}));
 refresh();grid.FirstDisplayedScrollingRowIndex=50;refresh();Check(grid.FirstDisplayedScrollingRowIndex==50,"Refresh reset history scrolling");
 Check(!File.Exists(Path.Combine(root,"Processed.txt")),"Viewer changed queue ledger");
 }catch(Exception ex){failure=ex;}finally{window.Close();}};
 Application.Run(window);if(failure!=null)throw failure;
 }
 Console.WriteLine("Activity UI checks passed");
 }
}
