using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Collections;
using System.Threading;
// Load the shipped executable without starting Main, a watcher, or any account workflow.
class PortableTrimsQA {
 static BindingFlags flags=BindingFlags.Static|BindingFlags.Public|BindingFlags.NonPublic;
 static Type studio;
 static object Call(string name,params object[] args){return studio.GetMethod(name,flags).Invoke(null,args);}
 static void Check(bool value,string reason){if(!value)throw new Exception(reason);}
 static double Field(object value,string name){return (double)value.GetType().GetField(name).GetValue(value);}
 static int Main(string[] args){try{
  string root=Path.GetFullPath(args[0]),work=Path.Combine(root,"TrimChecks");Directory.CreateDirectory(work);
  var assembly=Assembly.LoadFrom(Path.Combine(root,"VerticalStudio.exe"));studio=assembly.GetType("Studio");studio.GetField("home",flags).SetValue(null,root);
  var settings=assembly.GetType("Studio+FolderSettings");var defaults=Activator.CreateInstance(settings,true);Check(!(bool)settings.GetField("AutoTrimValorant").GetValue(defaults),"Fresh install must opt in to automatic trimming");
  var windows=(IList)Call("HighlightWindows",new double[]{1,6,20,29},30.0,5.0,3.0);Check(windows.Count==3&&Field(windows[0],"Start")==0&&Field(windows[0],"End")==9&&Field(windows[2],"End")==30,"Shipped highlight timing changed");
  var library=assembly.GetType("Studio+LayoutLibrary");var layout=library.GetMethod("Starter").Invoke(null,new object[]{"Gameplay"});
  string video=Path.Combine(work,"Finished.mp4");Call("RenderLayout",Path.GetFullPath(args[1]),layout,0.0,2.0,video,false,false,new Action<int>(p=>{}));
  string identity=(string)Call("HighlightIdentity",video);byte[] original=File.ReadAllBytes(video);
  string backup=(string)Call("TrimFinishedVideo",video,identity,.25,1.25,CancellationToken.None);
  Check(File.ReadAllBytes(backup).SequenceEqual(original),"Backup changed original bytes");Check(Math.Abs((double)Call("FinishedDuration",video)-1)<.15,"Incorrect trimmed duration");
  Check((string)Call("Probe",video,"-select_streams v:0 -show_entries stream=width,height")=="1080,1920","Portrait dimensions changed");Check(!String.IsNullOrEmpty((string)Call("Probe",video,"-select_streams a:0 -show_entries stream=codec_name")),"Audio missing");
  byte[] trimmed=File.ReadAllBytes(video);bool rejected=false;try{Call("TrimFinishedVideo",video,identity,0.0,.5,CancellationToken.None);}catch(TargetInvocationException ex){rejected=ex.InnerException is IOException;}Check(rejected&&File.ReadAllBytes(video).SequenceEqual(trimmed),"Stale trim changed video");
  rejected=false;try{Call("TrimFinishedVideo",video,Call("HighlightIdentity",video),0.0,.5,new CancellationToken(true));}catch(TargetInvocationException ex){rejected=ex.InnerException is OperationCanceledException;}Check(rejected&&File.ReadAllBytes(video).SequenceEqual(trimmed),"Cancelled trim changed video");
  Check(Directory.GetFiles(work,"*.mp4").Length==1,"Scratch video leaked");
  Console.WriteLine("Extracted trim checks passed: opt-in default, 5/3 timing/overlap, same-file trim, exact original backup, portrait/audio retention, stale-source/cancel preservation. Synthetic footage; no watcher or accounts.");return 0;
 }catch(Exception ex){Console.Error.WriteLine(ex);return 1;}}
}
