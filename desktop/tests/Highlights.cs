using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Drawing;
using System.Diagnostics;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
class HighlightQA {
 static BindingFlags stat=BindingFlags.Static|BindingFlags.NonPublic,inst=BindingFlags.Instance|BindingFlags.NonPublic;
 static string root,ff,probe,source;static int[] settings;static string identity;
 static void Check(bool ok,string message){if(!ok)throw new Exception(message);}
 static object Call(string method,params object[] args){try{return typeof(Studio).GetMethod(method,stat).Invoke(null,args);}catch(TargetInvocationException ex){throw ex.InnerException;}}
 static string Q(string value){return "\""+value+"\"";}
 static string Run(string exe,string args){using(var p=Process.Start(new ProcessStartInfo(exe,args){UseShellExecute=false,CreateNoWindow=true,RedirectStandardError=true,RedirectStandardOutput=true})){var error=p.StandardError.ReadToEndAsync();string text=p.StandardOutput.ReadToEnd();p.WaitForExit();if(p.ExitCode!=0)throw new Exception(error.Result);return text;}}
 static void Reject(Action action,string message){try{action();}catch{return;}throw new Exception(message);}
 static byte[] Feed(bool text){var frame=new byte[22200];for(int y=0;y<10;y++)for(int x=0;x<148;x++){int k=(y*148+x)*3;frame[k]=230;frame[k+1]=30;frame[k+2]=30;}if(text)for(int y=3;y<6;y++)for(int x=93;x<104;x++){int k=(y*148+x)*3;frame[k]=frame[k+1]=frame[k+2]=240;}return frame;}
 static void Fixture(){
 for(int n=0;n<3;n++)using(var image=new Bitmap(1920,1080))using(var g=Graphics.FromImage(image)){
 g.Clear(n==2?Color.DarkBlue:Color.FromArgb(20,30,40));g.FillRectangle(Brushes.Red,1320,92,592,40);if(n>0)g.FillRectangle(Brushes.White,1692,104,44,12);image.Save(Path.Combine(root,"hud"+n+".png"));
 }
 string list=Path.Combine(root,"frames.txt");File.WriteAllText(list,"file 'hud0.png'\nduration 2\nfile 'hud1.png'\nduration 2\nfile 'hud0.png'\nduration 4\nfile 'hud2.png'\nduration 2\nfile 'hud0.png'\nduration 2\nfile 'hud0.png'\n");
 source=Path.Combine(root,"Valorant-vod.mp4");Run(ff,"-nostdin -loglevel error -f concat -safe 1 -i "+Q(list)+" -f lavfi -i sine=frequency=440:sample_rate=48000 -t 12 -r 10 -c:v libx264 -preset ultrafast -crf 18 -pix_fmt yuv420p -c:a aac "+Q(source));
 }
 [STAThread] static void Main(string[] args){
 root=Path.Combine(args[0],"Highlights");Directory.CreateDirectory(root);ff=args[1];probe=Path.Combine(Path.GetDirectoryName(ff),"ffprobe.exe");typeof(Studio).GetField("home",stat).SetValue(null,root);typeof(Studio).GetField("bin",stat).SetValue(null,Path.GetDirectoryName(ff));typeof(Studio).GetField("gameProcessRunning",stat).SetValue(null,new Func<string,bool>(s=>false));
 settings=(int[])Call("Default",0);Fixture();identity=(string)Call("HighlightIdentity",source);
 var detector=new Studio.HighlightDetector();for(int i=0;i<8;i++)detector.Sample(Feed(false),i*.5);Check(detector.Events.Count==0,"Flat bar counted as highlight");for(int i=8;i<18;i++)detector.Sample(Feed(true),i*.5);Check(detector.Events.Count==1,"Persistent feed repeated events");
 detector.Sample(new byte[22200],10);detector.Sample(Feed(true),11);detector.Sample(Feed(true),11.5);Check(detector.Events.Count==2,"New feed after gap missed");
 var merged=Studio.HighlightWindows(new[]{1.0,3.0,50.0},60,8,4);Check(merged.Count==2&&merged[0].Start==0&&merged[0].End==7&&merged[0].Events==2&&!merged[0].Keep,"Padding/merge/review defaults incorrect");
 Check(Studio.HighlightWindows(Enumerable.Range(0,200).Select(x=>(double)x),200,8,4).All(m=>m.End-m.Start<=90),"Long activity did not split");
 var results=(List<Studio.HighlightMoment>)Call("ScanHighlights",source,identity,settings,1.0,1.0,CancellationToken.None,new Action<int>(p=>{}));Check(results.Count==2&&Math.Abs(results[0].Start-1)<.6&&Math.Abs(results[1].Start-7)<.6&&results.All(m=>!m.Keep),"Synthetic VOD candidates/timing wrong");
 Reject(()=>Call("SelectedHighlights",results,12.0),"Unreviewed candidates allowed export");
 var selected=new List<Studio.HighlightMoment>{new Studio.HighlightMoment(1,1.6,1){Keep=true},new Studio.HighlightMoment(7,7.6,1){Keep=true},new Studio.HighlightMoment(8,9,1)};
 var overlap=new[]{new Studio.HighlightMoment(1,3,1){Keep=true},new Studio.HighlightMoment(2,4,1){Keep=true}};Check(((List<Studio.HighlightMoment>)Call("SelectedHighlights",overlap,12.0)).Single().End==4,"Overlapping export duplicated footage");
 var cancelled=new CancellationToken(true);Reject(()=>Call("ScanHighlights",source,identity,settings,1.0,1.0,cancelled,new Action<int>(p=>{})),"Cancelled scan ran");
 typeof(Studio).GetField("gameProcessRunning",stat).SetValue(null,new Func<string,bool>(s=>true));Reject(()=>Call("ScanHighlights",source,identity,settings,1.0,1.0,CancellationToken.None,new Action<int>(p=>{})),"Scan ran during game");typeof(Studio).GetField("gameProcessRunning",stat).SetValue(null,new Func<string,bool>(s=>false));
 string exports=Path.Combine(root,"Exports");string output=(string)Call("ExportHighlights",source,identity,selected,null,settings,exports,CancellationToken.None,new Action<int>(p=>{}));
 string format=Run(probe,"-v error -select_streams v:0 -show_entries stream=width,height,r_frame_rate -of csv=p=0 "+Q(output));Check(format.Trim()=="1080,1920,60/1","Reel format wrong");Check(Run(probe,"-v error -select_streams a:0 -show_entries stream=codec_type -of csv=p=0 "+Q(output)).Trim()=="audio","Reel lost audio");double len=double.Parse(Run(probe,"-v error -show_entries format=duration -of csv=p=0 "+Q(output)),System.Globalization.CultureInfo.InvariantCulture);Check(len>=1.1&&len<1.5,"Reel included unkept footage or lost boundaries");
 // Cancel from actual scan progress, and during rendering; never save partial output.
using(var stop=new CancellationTokenSource()){Reject(()=>Call("ScanHighlights",source,identity,settings,1.0,1.0,stop.Token,new Action<int>(p=>stop.Cancel())),"Mid-scan cancellation ignored");}
using(var stop=new CancellationTokenSource()){Reject(()=>Call("ExportHighlights",source,identity,selected,null,settings,exports,stop.Token,new Action<int>(p=>stop.Cancel())),"Mid-export cancellation ignored");}
string silent=Path.Combine(root,"Valorant-silent.mp4");Run(ff,"-nostdin -loglevel error -i "+Q(source)+" -an -c:v copy "+Q(silent));string silentId=(string)Call("HighlightIdentity",silent);
var custom=Studio.LayoutLibrary.FromLegacy(0,settings);custom.Name="Synthetic custom";string silentOutput=(string)Call("ExportHighlights",silent,silentId,selected,custom,settings,exports,CancellationToken.None,new Action<int>(p=>{}));Check(Run(probe,"-v error -select_streams a:0 -show_entries stream=codec_type -of csv=p=0 "+Q(silentOutput)).Trim()=="","Silent custom reel invented audio");Check(File.Exists(output)&&output!=silentOutput,"Reel overwrote prior output");
int files=Directory.GetFiles(exports,"*.mp4",SearchOption.AllDirectories).Length;Reject(()=>Call("ExportHighlights",source,"changed",selected,null,settings,exports,CancellationToken.None,new Action<int>(p=>{})),"Changed VOD exported");Reject(()=>Call("ExportHighlights",source,identity,selected,null,settings,exports,cancelled,new Action<int>(p=>{})),"Cancelled reel exported");Check(Directory.GetFiles(exports,"*.mp4",SearchOption.AllDirectories).Length==files,"Failed export left a reel");
 UI(results);Console.WriteLine("Local highlight checks passed: feed persistence, flat-bar rejection, scan timing, review defaults, trim/merge, selected-only reel with audio, cancellation, game gate, changed-source guard and UI playback.");
 }
 static void UI(List<Studio.HighlightMoment> results){Application.EnableVisualStyles();var type=typeof(Studio).GetNestedType("HighlightWindow",BindingFlags.NonPublic);Exception failure=null;using(var window=(Form)Activator.CreateInstance(type,new object[]{null})){
 Func<string,object> get=n=>type.GetField(n,inst).GetValue(window);Action<string,object> set=(n,v)=>type.GetField(n,inst).SetValue(window,v);Action<string> invoke=n=>type.GetMethod(n,inst).Invoke(window,null);
 window.Shown+=async(o,e)=>{try{
 set("source",source);set("identity",identity);set("duration",12.0);set("loading",true);foreach(var item in results)type.GetMethod("Row",inst).Invoke(window,new object[]{item});set("loading",false);type.GetMethod("SetBusy",inst).Invoke(window,new object[]{false});invoke("SelectMoment");await Task.Delay(700);
 var grid=(DataGridView)get("grid");Check(grid.Width>=300,"Candidate list is cramped");Check(grid.Rows.Count==2&&!results[0].Keep,"Review started pre-approved");grid.Rows[0].Cells[0].Value=true;Check(results[0].Keep,"Keep checkbox did not update model");
 ((NumericUpDown)get("start")).Value=1.25m;((NumericUpDown)get("end")).Value=2.75m;invoke("ApplyTimes");Check(results[0].Start==1.25&&results[0].End==2.75,"Trim changes ignored");
 typeof(Studio).GetField("previewMuted",stat).SetValue(null,true);invoke("TogglePlay");await Task.Delay(1000);Check((double)get("position")>1.25,"Candidate playback did not advance");invoke("Stop");
 set("position",5.0);invoke("AddMoment");Check(grid.Rows.Count==3&&!((Studio.HighlightMoment)grid.Rows[2].Tag).Keep,"Manual candidate missing or auto-approved");invoke("RemoveMoment");Check(grid.Rows.Count==2,"Remove failed");
 using(var shot=new Bitmap(window.Width,window.Height)){window.DrawToBitmap(shot,new Rectangle(Point.Empty,window.Size));shot.Save(Path.Combine(root,"highlight-review.png"));}
 type.GetMethod("SetBusy",inst).Invoke(window,new object[]{true});window.Close();Check(!window.IsDisposed,"Busy review allowed shutdown");type.GetMethod("SetBusy",inst).Invoke(window,new object[]{false});
 }catch(Exception ex){failure=ex;}finally{set("dirty",false);window.Close();}};Application.Run(window);
 }if(failure!=null)throw failure;
 }
}
