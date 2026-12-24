using System;
using System.IO;
using System.Reflection;
class SettingsQA {
 static BindingFlags flags=BindingFlags.NonPublic|BindingFlags.Static;
 static void Check(bool value,string message){if(!value)throw new Exception(message);}
 static void Fails(Action action,string expected){try{action();}catch(Exception ex){while(ex.InnerException!=null)ex=ex.InnerException;Check(ex.Message.Contains(expected),"Unexpected error: "+ex.Message);return;}throw new Exception("Expected failure: "+expected);}
 static void Main(string[] args){
 var studio=Assembly.LoadFrom(args[0]).GetType("Studio");
 string root=Path.Combine(args[1],"Settings");Directory.CreateDirectory(root);
 studio.GetField("home",flags).SetValue(null,root);
 var type=studio.GetNestedType("FolderSettings",BindingFlags.NonPublic);
 var load=type.GetMethod("Load");var save=type.GetMethod("Save");var state=type.GetMethod("StateFolder");
 var clips=type.GetField("Clips");var exports=type.GetField("Exports");
 var value=load.Invoke(null,null);
 Check((string)clips.GetValue(value)==@"C:\Medal\Clips","Default clips");
 Check((string)exports.GetValue(value)==Path.Combine(root,"Exports"),"Default exports");
 Check((string)state.Invoke(value,null)==Path.Combine(root,"Auto Export"),"Legacy ledger retained");
 Check(((string)type.GetField("GameProcesses").GetValue(value)).Contains("RocketLeague.exe"),"Default game processes missing");
 string source=Path.Combine(root,"Recordings"),output=Path.Combine(root,"Finished");
 Directory.CreateDirectory(source);clips.SetValue(value,source);exports.SetValue(value,output);
 save.Invoke(value,null);value=load.Invoke(null,null);
 Check(Path.GetFullPath((string)exports.GetValue(value)).TrimEnd('\\')==output,"Saved exports restored");
 string sourceState=(string)state.Invoke(value,null);
 Check(sourceState.StartsWith(Path.Combine(root,"Auto Export","Sources")),"Separate source ledger");
 clips.SetValue(value,source.ToUpperInvariant()+"\\");Check((string)state.Invoke(value,null)==sourceState,"Path normalization");
 exports.SetValue(value,Path.Combine(output,"New"));save.Invoke(value,null);
 Check((string)state.Invoke(value,null)==sourceState,"Export change preserves ledger");
 Fails(()=>type.GetMethod("CheckSeparate").Invoke(null,new object[]{source,Path.Combine(source,"Exports")}),"separate");
 Fails(()=>type.GetMethod("CheckSeparate").Invoke(null,new object[]{output,root}),"separate");
 Fails(()=>type.GetMethod("CheckSeparate").Invoke(null,new object[]{source,source}),"separate");
 Fails(()=>type.GetMethod("Absolute").Invoke(null,new object[]{"relative"}),"full folder");
 clips.SetValue(value,Path.Combine(root,"Absent"));Fails(()=>save.Invoke(value,null),"Clips folder unavailable");
 clips.SetValue(value,source);string blocked=Path.Combine(root,"File");File.WriteAllText(blocked,"fixture");exports.SetValue(value,blocked);
 Fails(()=>save.Invoke(value,null),"Cannot write");
 Check((string)exports.GetValue(load.Invoke(null,null))!=blocked,"Failed save preserves settings");
 File.WriteAllText(Path.Combine(root,"Folders.json"),"{broken");Fails(()=>load.Invoke(null,null),"Cannot read folder settings");
 var find=studio.GetMethod("FindTools",flags);string local=Path.Combine(root,"Tools"),medal=Path.Combine(root,"Medal");
 Directory.CreateDirectory(local);
 Fails(()=>find.Invoke(null,new object[]{local,medal}),"Welcome / setup");
 File.WriteAllText(Path.Combine(local,"ffmpeg7.exe"),"");
 Fails(()=>find.Invoke(null,new object[]{local,medal}),"Welcome / setup");
 string complete=Path.Combine(medal,"recorder-complete"),incomplete=Path.Combine(medal,"recorder-incomplete");
 Directory.CreateDirectory(complete);Directory.CreateDirectory(incomplete);
 foreach(string tool in new[]{"ffmpeg7.exe","ffprobe.exe"})File.WriteAllText(Path.Combine(complete,tool),"");
 File.WriteAllText(Path.Combine(incomplete,"ffmpeg7.exe"),"");Directory.SetLastWriteTime(incomplete,DateTime.Now.AddMinutes(1));
 Check((string)find.Invoke(null,new object[]{local,medal})==complete,"Skip incomplete recorder");
 File.WriteAllText(Path.Combine(local,"ffprobe.exe"),"");
 Check((string)find.Invoke(null,new object[]{local,medal})==local,"Prefer complete local tools");
 exports.SetValue(value,output);save.Invoke(value,null);
 var queue=studio.GetNestedType("AutoQueue",BindingFlags.NonPublic);
 string game=Path.Combine(source,"Valorant");Directory.CreateDirectory(game);File.WriteAllText(Path.Combine(game,"old.mp4"),"fixture");
 var first=Activator.CreateInstance(queue,new object[]{source,output,sourceState});queue.GetMethod("Seed").Invoke(first,null);
 string ledger=Path.Combine(sourceState,"Processed.txt"),saved=File.ReadAllText(ledger);
 Check(saved.Contains("old.mp4"),"Existing clips seeded");
 File.WriteAllText(Path.Combine(game,"new.mp4"),"fixture");
 var again=Activator.CreateInstance(queue,new object[]{source,output,sourceState});queue.GetMethod("Seed").Invoke(again,null);
 Check(File.ReadAllText(ledger)==saved,"Restart retains ledger and new clips remain eligible");
 Console.WriteLine("Folder settings, tool discovery and source ledger checks passed.");
 }
}
