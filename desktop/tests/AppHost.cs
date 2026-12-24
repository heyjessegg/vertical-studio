using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Web.Script.Serialization;
class AppHostQA {
 static BindingFlags stat=BindingFlags.Static|BindingFlags.NonPublic,inst=BindingFlags.Instance|BindingFlags.NonPublic;
 static void Check(bool value,string message){if(!value)throw new Exception(message);}
 [STAThread] static void Main(string[] args){
 var studio=Assembly.LoadFrom(args[0]).GetType("Studio");string root=Path.Combine(args[1],"AppHost"),clips=Path.Combine(root,"Clips"),exports=Path.Combine(root,"Exports");Directory.CreateDirectory(clips);Directory.CreateDirectory(exports);
 studio.GetField("home",stat).SetValue(null,root);studio.GetField("applicationMutexName",stat).SetValue(null,@"Local\StudioHostFixture-"+Guid.NewGuid().ToString("N"));string watcherKey=@"Local\StudioWorkerFixture-"+Guid.NewGuid().ToString("N");studio.GetField("watcherMutexName",stat).SetValue(null,watcherKey);studio.GetField("gameProcessRunning",stat).SetValue(null,new Func<string,bool>(name=>false));
 File.WriteAllText(Path.Combine(root,"Folders.json"),new JavaScriptSerializer().Serialize(new{Clips=clips,Exports=exports}));
 Application.EnableVisualStyles();var type=studio.GetNestedType("AppHost",BindingFlags.NonPublic);Exception failure=null;var finishJob=new TaskCompletionSource<bool>();
 using(var instance=new System.Threading.Mutex(true,(string)studio.GetField("applicationMutexName",stat).GetValue(null)))
 using(var host=(ApplicationContext)Activator.CreateInstance(type,new object[]{true,true}))
 using(var timer=new Timer{Interval=100}){
 Func<string,object> field=name=>type.GetField(name,inst).GetValue(host);Func<string,object[],object> call=(name,values)=>type.GetMethod(name,BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic).Invoke(host,values);
 timer.Tick+=async(o,e)=>{timer.Stop();try{
 Check(Application.OpenForms.Count==0&&field("worker")!=null,"Background startup opened an editor or missed the worker");
 call("ShowEditor",new object[0]);var editor=(Form)field("editor");await Task.Delay(250);Check((string)editor.GetType().GetField("section",inst).GetValue(editor)=="Home","First foreground window did not open Home");call("ShowEditor",new object[0]);Check(Application.OpenForms.Count==1&&Object.ReferenceEquals(editor,field("editor")),"Repeated launch created a second workspace");
 call("HideEditor",new object[0]);Check(!editor.Visible&&field("worker")!=null,"Hide to tray stopped Auto Export");
 int code=(int)studio.GetMethod("Main",stat).Invoke(null,new object[]{new string[0]});await Task.Delay(350);Check(code==0&&editor.Visible&&Application.OpenForms.Count==1,"Second launch did not activate existing editor");
 var editorType=editor.GetType();var name=(TextBox)editorType.GetField("presetName",inst).GetValue(editor);string originalName=name.Text;name.Text="Unsaved tray fixture";string draft=(string)editorType.GetMethod("Snapshot",inst).Invoke(editor,null);var workerBefore=field("worker");editor.Close();await Task.Delay(200);Check(!editor.IsDisposed&&!editor.Visible&&Object.ReferenceEquals(workerBefore,field("worker")),"X disposed the editor or stopped Auto Export");call("ShowEditor",new object[0]);Check((string)editorType.GetMethod("Snapshot",inst).Invoke(editor,null)==draft&&name.Text=="Unsaved tray fixture","X lost unsaved layout changes");name.Text=originalName;editorType.GetField("saved",inst).SetValue(editor,editorType.GetMethod("Snapshot",inst).Invoke(editor,null));
 var toolbar=(Panel)editorType.GetField("toolbar",inst).GetValue(editor);Check(!toolbar.Controls.OfType<Button>().Any(b=>b.Text=="Exit app"),"Desktop editor still exposes a full-exit button");
 var first=field("worker");bool unlocked=false;
 await (Task)call("Configure",new object[]{editor,new Action(()=>{Check(field("worker")==null,"Settings ran with watcher active");unlocked=Task.Run(()=>{using(var guard=new System.Threading.Mutex(false,watcherKey)){bool held=guard.WaitOne(0);if(held)guard.ReleaseMutex();return held;}}).Result;})});
 Check(unlocked&&field("worker")!=null&&!Object.ReferenceEquals(first,field("worker")),"Settings did not stop, release and restart the internal watcher");
 call("ToggleWorker",new object[0]);await (Task)call("Configure",new object[]{editor,new Action(()=>{})});Check((bool)field("worker").GetType().GetField("paused").GetValue(field("worker")),"Settings lost manual pause");call("ToggleWorker",new object[0]);
 call("ToggleWorker",new object[0]);var transitionHold=new TaskCompletionSource<bool>();type.GetField("workerTask",inst).SetValue(host,Task.WhenAll((Task)field("workerTask"),transitionHold.Task));var transition=(Task)editorType.GetMethod("NavigateSection",inst).Invoke(editor,new object[]{"Highlights"});await Task.Delay(100);bool transitionLocked=!((Control)editorType.GetField("shell",inst).GetValue(editor)).Enabled&&!transition.IsCompleted;transitionHold.SetResult(true);await transition;Check(transitionLocked,"Editor remained interactive while finishing the watcher for navigation");Check(field("worker")==null,"Embedded highlights did not stop watcher");var review=(Form)editorType.GetField("highlightSection",inst).GetValue(editor);review.GetType().GetField("busy",inst).SetValue(review,true);await (Task)editorType.GetMethod("NavigateSection",inst).Invoke(editor,new object[]{"Editor"});Check(field("worker")==null&&review.Visible,"Busy highlight scan allowed navigation/resume");Check(!await (Task<bool>)call("Quit",new object[]{false}),"Busy highlight scan allowed exit");review.GetType().GetField("busy",inst).SetValue(review,false);await (Task)editorType.GetMethod("NavigateSection",inst).Invoke(editor,new object[]{"Editor"});Check(field("worker")!=null&&(bool)field("worker").GetType().GetField("paused").GetValue(field("worker")),"Leaving highlights lost worker/manual pause");call("ToggleWorker",new object[0]);Check(!review.IsDisposed,"Navigation discarded highlight review");
 editorType.GetField("busy",inst).SetValue(editor,true);editor.Close();Check(!editor.Visible&&!editor.IsDisposed&&field("worker")!=null,"X interrupted busy editing");call("ShowEditor",new object[0]);bool closed=await (Task<bool>)call("Quit",new object[]{false});Check(!closed&&editor.Visible&&field("worker")!=null,"Exit ignored a busy editor");studio.GetMethod("Main",stat).Invoke(null,new object[]{new[]{"--shutdown"}});await Task.Delay(350);Check(studio.GetField("currentApp",stat).GetValue(null)!=null&&editor.Visible,"Shutdown signal bypassed busy editor");editorType.GetField("busy",inst).SetValue(editor,false);
 using(var tool=new Form{Text="Synthetic busy publisher"}){bool veto=true;tool.FormClosing+=(s,a)=>a.Cancel=veto;tool.Show();closed=await (Task<bool>)call("Quit",new object[]{false});Check(!closed&&tool.Visible&&field("worker")!=null,"Exit ignored a busy tool");veto=false;tool.Close();}
 var oldTask=(Task)field("workerTask");type.GetField("workerTask",inst).SetValue(host,Task.WhenAll(oldTask,finishJob.Task));var quitting=(Task<bool>)call("Quit",new object[]{false});await Task.Delay(100);Check(!quitting.IsCompleted&&studio.GetField("currentApp",stat).GetValue(null)!=null,"Exit abandoned an unfinished automatic job");finishJob.SetResult(true);Check(await quitting,"Coordinated exit failed");Check(studio.GetField("currentApp",stat).GetValue(null)==null&&Application.OpenForms.Count==0,"Exit left app windows or runtime alive");
 }catch(Exception ex){failure=ex;}if(failure!=null){finishJob.TrySetResult(true);var editor=field("editor") as Form;if(editor!=null&&!editor.IsDisposed){editor.GetType().GetField("busy",inst).SetValue(editor,false);editor.GetType().GetField("saved",inst).SetValue(editor,editor.GetType().GetMethod("Snapshot",inst).Invoke(editor,null));}await (Task)call("Quit",new object[]{true});}};
 timer.Start();Application.Run(host);
 }
 if(failure!=null)throw failure;
 Console.WriteLine("Unified app passed: background worker, one editor, second-launch activation, hide/reopen, X with unsaved/busy state, tray-only full exit, coordinated settings, pause preservation, busy-window protection and graceful worker shutdown.");
 }
}
