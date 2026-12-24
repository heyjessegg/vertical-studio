using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Web.Script.Serialization;
class FinishingQA {
 static BindingFlags stat=BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Static,inst=BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Instance;
 static object Get(object o,string n){return o.GetType().GetField(n,inst).GetValue(o);}
 static object Call(object o,string n,params object[] a){return o.GetType().GetMethod(n,inst).Invoke(o,a);}
 static void Check(bool ok,string m){if(!ok)throw new Exception(m);}
 static async Task Wait(Form f){DateTime end=DateTime.UtcNow.AddSeconds(90);while((bool)Get(f,"busy")&&DateTime.UtcNow<end)await Task.Delay(20);Check(!(bool)Get(f,"busy"),"Export timeout");}
 [STAThread] static int Main(string[] a){try{
 Application.EnableVisualStyles();Application.SetUnhandledExceptionMode(UnhandledExceptionMode.ThrowException);
 string root=Path.GetFullPath(Path.Combine(a[1],"Finishing"));Directory.CreateDirectory(root);Directory.CreateDirectory(Path.Combine(root,"Clips"));
 var asm=Assembly.LoadFrom(Path.GetFullPath(a[0]));var studio=asm.GetType("Studio");studio.GetField("home",stat).SetValue(null,root);studio.GetField("previewMuted",stat).SetValue(null,true);var social=asm.GetType("Social");social.GetField("Home",stat).SetValue(null,root);social.GetField("Storage",stat).SetValue(null,Path.Combine(root,"Accounts"));asm.GetType("Publish").GetField("db",stat).SetValue(null,Path.Combine(root,"Posts"));File.WriteAllText(Path.Combine(root,"Folders.json"),new JavaScriptSerializer().Serialize(new{Clips=Path.Combine(root,"Clips"),Exports=Path.Combine(root,"Exports"),GameProcesses="FixtureNeverRunning.exe"}));
 Exception error=null;using(var f=(Form)studio.GetMethod("CreateWorkspace",stat).Invoke(null,null)){f.Shown+=async(o,e)=>{try{
 await (Task)Call(f,"NavigateSection","Editor");await (Task)Call(f,"LoadClip",Path.GetFullPath(a[2]));
 var seek=(NumericUpDown)Get(f,"seek");var start=(NumericUpDown)Get(f,"trimIn");var end=(NumericUpDown)Get(f,"trimOut");var timeline=Get(f,"visualTimeline");start.Value=.2m;end.Value=.8m;seek.Value=.5m;
 Call(timeline,"SetView",4.0,.25);Check(Math.Abs((double)Call(timeline,"TimeAt",(int)Call(timeline,"Pixel",.5))-.5)<.003,"Zoom mapping changed source time");Check(start.Value==.2m&&end.Value==.8m,"Zoom changed trims");Call(timeline,"SetView",4.0,999.0);Check(Math.Abs((double)Get(timeline,"ViewStart")-1.5)<.01,"Pan escaped source");Call(timeline,"SetView",1.0,0.0);
 Call(f,"StepFrame",1);Check(Math.Abs((double)seek.Value-.516667)<.000002,"Next frame timing");Call(f,"StepFrame",-1);Check(Math.Abs((double)seek.Value-.5)<.000002,"Previous frame timing");seek.Value=0;Call(f,"StepFrame",-1);Check(seek.Value==0,"Frame before start");seek.Value=2;Call(f,"StepFrame",-1);Check((double)f.GetType().GetProperty("PreviewFrameTime",inst).GetValue(f,null)>1.98,"Last frame clamped to old preview margin");
 seek.Value=0;Call(f,"TogglePlayback");await Task.Delay(180);Check(seek.Value>=.2m&&seek.Value<.81m,"Finished preview ignored trims");Call(f,"PausePlayback");((ComboBox)Get(f,"previewChoice")).SelectedIndex=1;seek.Value=0;Call(f,"TogglePlayback");await Task.Delay(60);Check(seek.Value<.2m,"Whole source preview retained trim start");Call(f,"PausePlayback");((ComboBox)Get(f,"previewChoice")).SelectedIndex=0;
 f.Size=f.MinimumSize;((Button)Get(f,"toolsToggle")).PerformClick();var toolbar=(Control)Get(f,"toolbar");Check(toolbar.Controls.OfType<Button>().Any(b=>b.Visible&&b.Text=="Keyboard help"),"Help missing");Check(toolbar.Controls.OfType<Button>().Where(b=>b.Visible).All(b=>toolbar.ClientRectangle.Contains(b.Bounds)),"Small-window tools clipped");
 ((CheckBox)Get(f,"gpu")).Checked=false;Call(f,"Export",false);Check(((Control)Get(f,"exportCancel")).Enabled&&f.Enabled&&!toolbar.Enabled,"Cancel unreachable or editing unlocked: "+((Label)Get(f,"message")).Text+" / "+((Label)Get(f,"exportStatus")).Text+" / enabled "+f.Enabled+" toolbar "+toolbar.Enabled+" cancel "+((Control)Get(f,"exportCancel")).Enabled);((Button)Get(f,"exportCancel")).PerformClick();await Wait(f);Check(((Label)Get(f,"exportStatus")).Text.Contains("cancelled"),"Cancel not acknowledged");Check(!Directory.Exists(Path.Combine(root,"Exports"))||Directory.GetFiles(Path.Combine(root,"Exports"),"*.mp4",SearchOption.AllDirectories).Length==0,"Cancelled export left video");
 Call(f,"Export",false);await Wait(f);string output=(string)Get(f,"lastOutput");Check(File.Exists(output),"Export after cancellation failed");Check(((Label)Get(f,"exportDetails")).Text.Contains(output)&&((Label)Get(f,"exportStatus")).Text.Contains("Video ready"),"Completion/destination missing");Check(((Button[])Get(f,"exportActions")).All(b=>b.Visible),"Completion actions missing");var panel=(Control)Get(f,"exportPanel");Check(panel.Parent.Controls.GetChildIndex(panel)==0,"Export panel is behind the editor");using(var image=new Bitmap(panel.Width,panel.Height)){panel.DrawToBitmap(image,new Rectangle(Point.Empty,panel.Size));image.Save(Path.Combine(root,"export.png"));}
 ((Button[])Get(f,"exportActions"))[2].PerformClick();await Task.Delay(300);Check((string)Get(f,"section")=="Publishing","Share did not navigate");Check((string)Get(Get(f,"publishSection"),"file")==output,"Share selected wrong video");await (Task)Call(f,"NavigateSection","Editor");Check(!((Control)Get(f,"exportPanel")).Visible,"Completion overlay remained");using(var image=new Bitmap(f.Width,f.Height)){f.DrawToBitmap(image,new Rectangle(Point.Empty,f.Size));image.Save(Path.Combine(root,"timeline.png"));}
 }catch(Exception ex){error=ex;}finally{Call(f,"PausePlayback");f.GetType().GetField("AppClosing",inst).SetValue(f,true);f.Close();}};Application.Run(f);}if(error!=null)throw error;
 Console.WriteLine("Finishing checks passed: zoom/pan preserve trims, nominal frame steps, preview modes, minimum-size help, cancellation/retry, export destination and review handoff. Synthetic footage; no uploads.");return 0;
 }catch(Exception ex){Console.Error.WriteLine(ex);return 1;}}
}
