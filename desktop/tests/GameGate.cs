using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Diagnostics;
using System.Threading;
using System.Collections;
using System.Collections.Generic;
using System.Web.Script.Serialization;
class GameGateQA {
 static BindingFlags stat=BindingFlags.Static|BindingFlags.NonPublic,inst=BindingFlags.Instance|BindingFlags.NonPublic;
 static Type studio,queue;static string root,source,exports,state;static object worker;
 static void Check(bool ok,string message){if(!ok)throw new Exception(message);}
 static Dictionary<string,object>[] Rows(){var data=(Dictionary<string,object>)new JavaScriptSerializer().DeserializeObject(File.ReadAllText(Path.Combine(state,"Activity.json")));return ((object[])data["Items"]).Cast<Dictionary<string,object>>().ToArray();}
 static object NewQueue(){return Activator.CreateInstance(queue,new object[]{source,exports,state});}
 static void Scan(){queue.GetMethod("Scan").Invoke(worker,null);}
 static void Ready(){var pending=(IDictionary)queue.GetField("pending",inst).GetValue(worker);foreach(object value in pending.Values)value.GetType().GetField("ready").SetValue(value,DateTime.UtcNow.AddSeconds(-1));}
 static void Cooled(){queue.GetField("resumeAfter",inst).SetValue(worker,DateTime.UtcNow.AddSeconds(-1));}
 static void Processes(Func<string,bool> check){studio.GetField("gameProcessRunning",stat).SetValue(null,check);}
 static int Exports(){return Directory.GetFiles(exports,"*.mp4",SearchOption.AllDirectories).Length;}
 static Process Hold(string path){var p=new Process{StartInfo=new ProcessStartInfo(path,"--hold"){UseShellExecute=false,CreateNoWindow=true}};p.Start();return p;}
 static void Stop(Process p){if(p!=null){if(!p.HasExited)p.Kill();p.WaitForExit();p.Dispose();}}
 static void Main(string[] args){
 if(args.Length==1&&args[0]=="--hold"){Thread.Sleep(60000);return;}
 studio=Assembly.LoadFrom(args[0]).GetType("Studio");queue=studio.GetNestedType("AutoQueue",BindingFlags.NonPublic);root=Path.Combine(args[1],"GameGate");source=Path.Combine(root,"Clips");exports=Path.Combine(root,"Exports");state=Path.Combine(root,"State");Directory.CreateDirectory(source);Directory.CreateDirectory(exports);studio.GetField("home",stat).SetValue(null,root);
 var settings=studio.GetNestedType("FolderSettings",BindingFlags.NonPublic);string settingsPath=Path.Combine(root,"Folders.json");
 // An existing folder-only settings file inherits protection without being rewritten.
 File.WriteAllText(settingsPath,new JavaScriptSerializer().Serialize(new{Clips=source,Exports=exports}));string original=File.ReadAllText(settingsPath);var old=settings.GetMethod("Load").Invoke(null,null);Check(((string)settings.GetField("GameProcesses").GetValue(old)).Contains("VALORANT-Win64-Shipping.exe")&&File.ReadAllText(settingsPath)==original,"Existing settings lost default protection or were rewritten");
 var parse=studio.GetMethod("ParseGameProcesses",stat);var parsed=(string[])parse.Invoke(null,new object[]{"RocketLeague.exe; rocketleague; VALORANT-Win64-Shipping.EXE"});Check(parsed.Length==2&&parsed[1]=="VALORANT-Win64-Shipping","Executable names were not normalized");
 foreach(string invalid in new[]{"",".exe","C:\\Game\\Game.exe","Game*"}){bool rejected=false;try{parse.Invoke(null,new object[]{invalid});}catch(TargetInvocationException){rejected=true;}Check(rejected,"Invalid game process accepted");}
 string syntheticName="SyntheticGame-"+Guid.NewGuid().ToString("N"),holdPath=Path.Combine(root,syntheticName+".exe");File.Copy(Assembly.GetExecutingAssembly().Location,holdPath);settings.GetField("GameProcesses").SetValue(old,syntheticName+".exe");settings.GetMethod("Save").Invoke(old,null);
 string ignored=Path.Combine(source,"Valorant-old.mp4");File.Copy(args[2],ignored);worker=NewQueue();queue.GetMethod("Seed").Invoke(worker,null);string ledger=Path.Combine(state,"Processed.txt");Check(File.ReadAllLines(ledger).Length==1,"First-start seeding changed");
 string clip=Path.Combine(source,"Valorant-new.mp4");File.Copy(args[2],clip);
 Process game=null;
 try{game=Hold(holdPath);Scan();Ready();Scan();Check(Exports()==0&&Rows().Single()["Status"].ToString()=="Waiting"&&Rows().Single()["Error"].ToString().Contains(syntheticName)&&(int)Rows().Single()["Attempts"]==0,"Running game did not defer export without failure");
 worker=NewQueue();Scan();Ready();Scan();Check(Exports()==0&&File.ReadAllLines(ledger).Length==1,"Restart exported or marked a waiting clip");
 }finally{Stop(game);}
 Scan();Check(Exports()==0&&File.ReadAllText(Path.Combine(state,"Activity.json")).Contains("10 seconds"),"Game-exit cooldown was skipped");Cooled();
 int running=0;Processes(name=>Interlocked.CompareExchange(ref running,0,0)!=0);
 queue.GetField("report").SetValue(worker,new Action<string,string>((s,d)=>{if(s.Contains("%"))Interlocked.Exchange(ref running,1);}));
 Scan();Check(Exports()==0&&Rows().Single()["Status"].ToString()=="Waiting"&&(int)Rows().Single()["Attempts"]==0&&File.ReadAllLines(ledger).Length==1,"Game reopening published a partial export or counted as failure");
 Interlocked.Exchange(ref running,0);Cooled();queue.GetField("report").SetValue(worker,new Action<string,string>((s,d)=>{}));Scan();Check(Exports()==1&&Rows().Single()["Status"].ToString()=="Completed","Queued export did not resume after game exit");worker=NewQueue();Scan();Ready();Scan();Check(Exports()==1,"Game wait/restart duplicated output");
 var library=studio.GetNestedType("LayoutLibrary",BindingFlags.Public|BindingFlags.NonPublic);var preset=library.GetMethod("Starter").Invoke(null,new object[]{"Blurred gameplay"});preset.GetType().GetField("Game").SetValue(preset,"Rocket League");preset.GetType().GetField("Name").SetValue(preset,"Game gate custom fixture");library.GetMethod("Save").Invoke(null,new[]{preset});string presetId=(string)preset.GetType().GetField("Id").GetValue(preset);File.WriteAllText(Path.Combine(root,"Layouts","AutoExport.json"),new JavaScriptSerializer().Serialize(new[]{new{Game="Rocket League",PresetId=presetId}}));worker=NewQueue();
 File.Copy(args[2],Path.Combine(source,"RocketLeague-new.mp4"));Processes(name=>{throw new IOException("Synthetic enumeration failure");});Scan();Ready();Scan();Check(Exports()==1&&Rows().Any(x=>x["Error"].ToString().Contains("cannot check running games")),"Process-check failure started an export");
 Processes(name=>false);Cooled();queue.GetField("paused").SetValue(worker,true);Scan();Check(Exports()==1,"Manual pause was ignored");queue.GetField("paused").SetValue(worker,false);queue.GetField("quit").SetValue(worker,true);Scan();Check(Exports()==1,"Quit started queued work");queue.GetField("quit").SetValue(worker,false);
 Processes(name=>Interlocked.CompareExchange(ref running,0,0)!=0);queue.GetField("report").SetValue(worker,new Action<string,string>((s,d)=>{if(s.Contains("%"))Interlocked.Exchange(ref running,1);}));Scan();Check(Exports()==1&&Rows().Any(x=>x["Status"].ToString()=="Waiting"&&(int)x["Attempts"]==0),"Custom layout was not deferred during encoding");Interlocked.Exchange(ref running,0);Cooled();queue.GetField("report").SetValue(worker,new Action<string,string>((s,d)=>{}));Scan();Check(Exports()==2&&Directory.GetFiles(exports,"*Game gate custom fixture*.mp4",SearchOption.AllDirectories).Length==1,"Deferred custom queue did not recover");
 // The monitor can interrupt a blocked decoder without progress callbacks, and never kills unowned processes.
 var guardType=studio.GetNestedType("AutoRenderGuard",BindingFlags.NonPublic);int block=0;Process owned=new Process{StartInfo=new ProcessStartInfo(holdPath,"--hold"){UseShellExecute=false,CreateNoWindow=true}},unowned=null;
 try{unowned=Hold(holdPath);using(var guard=(IDisposable)Activator.CreateInstance(guardType,new object[]{new Func<string>(()=>Interlocked.CompareExchange(ref block,0,0)==0?"":"Waiting for synthetic game")})){
 guardType.GetMethod("Start").Invoke(guard,new object[]{owned});Interlocked.Exchange(ref block,1);Check(owned.WaitForExit(5000)&&!unowned.HasExited,"Monitor failed to stop only its owned decoder");
 }Check(studio.GetField("autoRenderGuard",stat).GetValue(null)==null,"Guard leaked into manual rendering");}finally{Stop(owned);Stop(unowned);}
 Console.WriteLine("Game-aware Auto Export passed: default settings, exact process names, live synthetic detection, waiting/restart, cooldown, mid-export deferral, cleanup, resume/deduplication, fail-closed checks, pause/quit and owned-process monitoring.");
 }
}
