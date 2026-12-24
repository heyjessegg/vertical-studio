using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Web.Script.Serialization;
class BatchStateQA {
 static BindingFlags stat=BindingFlags.NonPublic|BindingFlags.Static,inst=BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Instance;
 static object Get(object obj,string name){return obj.GetType().GetField(name,inst).GetValue(obj);}
 static void Set(object obj,string name,object value){obj.GetType().GetField(name,inst).SetValue(obj,value);}
 static object Call(object obj,string name,params object[] args){return obj.GetType().GetMethod(name,inst).Invoke(obj,args);}
 static void Check(bool ok,string message){if(!ok)throw new Exception(message);}
 // Valid JSON with identical values, deliberately different member order at every depth.
 static object ReverseKeys(object value){var map=value as IDictionary<string,object>;if(map!=null){var sorted=new SortedDictionary<string,object>(Comparer<string>.Create((a,b)=>StringComparer.Ordinal.Compare(b,a)));foreach(var pair in map)sorted[pair.Key]=ReverseKeys(pair.Value);return sorted;}var list=value as IList;if(list!=null)return list.Cast<object>().Select(ReverseKeys).ToArray();return value;}
 static string Reordered(object value){var json=new JavaScriptSerializer();return " \n"+json.Serialize(ReverseKeys(json.DeserializeObject(json.Serialize(value))))+"\n ";}
 static void ValueChecks(Studio.CanvasPreset model,string baseline){
  Check(Studio.SnapshotJson.Equivalent(new JavaScriptSerializer().Serialize(model),baseline),"Member order or whitespace counted as an edit");
  Check(!Studio.SnapshotJson.Equivalent("{broken",baseline)&&!Studio.SnapshotJson.Equivalent("",baseline),"Invalid baseline treated as pristine");
  Action<Action<Studio.CanvasPreset>> changed=edit=>{var copy=Studio.LayoutLibrary.Copy(model);edit(copy);Check(!Studio.SnapshotJson.Equivalent(new JavaScriptSerializer().Serialize(copy),baseline),"A real preset change was ignored");};
  changed(p=>p.Elements.Reverse());changed(p=>p.Elements.RemoveAt(0));changed(p=>p.Elements[0].Visible=!p.Elements[0].Visible);changed(p=>p.Elements[0].Id=Guid.NewGuid().ToString("N"));changed(p=>p.Elements[1].CropX++);changed(p=>p.Name=p.Name.ToUpperInvariant());changed(p=>p.Elements[0].Text="{\"b\":2,\"a\":1} / \\ / \n");
 }
 static void CollectAndReflect(string field){GC.Collect();GC.WaitForPendingFinalizers();GC.Collect();var info=typeof(Studio.LayoutElement).GetField(field);GC.KeepAlive(info);}
 [STAThread] static int Main(string[] args){try{
  Application.SetUnhandledExceptionMode(UnhandledExceptionMode.ThrowException);Application.EnableVisualStyles();string root=Path.Combine(args[0],"BatchState");Directory.CreateDirectory(root);typeof(Studio).GetField("home",stat).SetValue(null,root);Social.Home=root;Social.Storage=Path.Combine(root,"Accounts");typeof(Publish).GetField("db",stat).SetValue(null,Path.Combine(root,"Posts"));
  string clips=Path.Combine(root,"Clips"),exports=Path.Combine(root,"Exports");Directory.CreateDirectory(clips);Directory.CreateDirectory(exports);File.WriteAllText(Path.Combine(root,"Folders.json"),new JavaScriptSerializer().Serialize(new{Clips=clips,Exports=exports,GameProcesses="FixtureNeverRunning.exe"}));
  string rocket=Path.Combine(clips,"RocketLeague.mp4"),unknown=Path.Combine(clips,"Unknown.mp4");File.Copy(args[1],rocket);File.Copy(args[1],unknown);
  using(var form=(Form)typeof(Studio).GetMethod("CreateWorkspace",stat).Invoke(null,null)){Exception failure=null;form.Shown+=async(o,e)=>{try{
   await (Task)Call(form,"LoadClip",rocket);((CheckBox)Get(form,"gpu")).Checked=false;var model=(Studio.CanvasPreset)Get(form,"model");string baseline=Reordered(model);Set(form,"saved",baseline);
   await (Task)Call(form,"ImportClips",new object[]{new[]{rocket,unknown}});var jobs=(ListBox)Get(form,"batchJobs");Check(jobs.Items[0].ToString().StartsWith("Completed")&&jobs.Items[1].ToString().Contains("Unknown game"),"Equivalent reordered baseline lost built-in routing: "+String.Join(" | ",jobs.Items.Cast<string>()));((Button)Get(form,"batchStop")).PerformClick();
   ValueChecks(model,baseline);string stable=(string)Call(form,"Snapshot");for(int i=0;i<12;i++){CollectAndReflect(new[]{"Name","Color","Height","Id"}[i%4]);Check((string)Call(form,"Snapshot")==stable,"Snapshot changed after reflection cache rebuild");}
   Check((bool)Call(form,"MatchesSnapshot",baseline),"Equivalent baseline marked changed");Check((bool)Call(form,"LeaveLayout"),"Equivalent baseline prompted to discard edits");Call(form,"Changed",false);Check(!form.Text.EndsWith(" *"),"Equivalent baseline marked dirty");
   var project=(Studio.EditProject)Call(form,"CaptureProject");project.PresetBaseline=baseline;string path=Path.Combine(Studio.ProjectStore.Root,"Old baseline.vstudio.json");Studio.ProjectStore.Save(path,project);await (Task)Call(form,"RestoreProject",Studio.ProjectStore.Load(path),path);Check((bool)Call(form,"MatchesSnapshot",baseline),"Old project baseline marked changed");Check((bool)Call(form,"LeaveLayout"),"Old project baseline not recognized");
   string encoded=Studio.ProjectStore.Encode(project);CollectAndReflect("Kind");Check(Studio.ProjectStore.Encode(project)==encoded,"Project encoding depends on reflection cache");
   // Single-file export must also retain the built-in renderer/naming.
   ((NumericUpDown)Get(form,"trimIn")).Value=.1m;((NumericUpDown)Get(form,"trimOut")).Value=.5m;
   string expected=(string)typeof(Studio).GetMethod("OutputName",stat).Invoke(null,new object[]{exports,rocket,1});Call(form,"Export",false);DateTime deadline=DateTime.UtcNow.AddSeconds(60);while((bool)Get(form,"busy")&&DateTime.UtcNow<deadline)await Task.Delay(25);Check(!(bool)Get(form,"busy")&&(string)Get(form,"lastOutput")==expected&&File.Exists(expected),"Single export lost built-in rendering");
   // Genuine edits must still apply the selected layout to unknown games.
   model=(Studio.CanvasPreset)Get(form,"model");Call(form,"Edit",new Action(()=>{model.Elements[1].CropX+=2;model.Elements[1].CropWidth-=4;}),false);Check((string)Call(form,"Snapshot")!=stable,"Real crop edit vanished");
   await (Task)Call(form,"ImportClips",new object[]{new[]{unknown,unknown}});Check(jobs.Items.Cast<string>().All(x=>x.StartsWith("Completed")),"Edited built-in incorrectly rejected unknown game");((Button)Get(form,"batchStop")).PerformClick();Call(form,"Undo",false);Check((bool)Call(form,"MatchesSnapshot",baseline),"Undo remained dirty");Check((bool)Call(form,"LeaveLayout"),"Undo did not restore pristine layout");
   model=(Studio.CanvasPreset)Get(form,"model");Check((bool)Call(form,"SavePreset",false),"Cannot save independent preset");Check((int)Get(form,"builtIn")==-1,"Saved copy remained built-in");await (Task)Call(form,"ImportClips",new object[]{new[]{unknown,unknown}});Check(jobs.Items.Cast<string>().All(x=>x.StartsWith("Completed")),"Saved custom preset incorrectly used game detection");((Button)Get(form,"batchStop")).PerformClick();
  }catch(Exception ex){failure=ex;}finally{Set(form,"saved",Call(form,"Snapshot"));Set(form,"AppClosing",true);form.Close();}};Application.Run(form);if(failure!=null)throw failure;}
  Console.WriteLine("Batch state passed: reordered legacy baselines, GC/reflection rebuilds, actual built-in/edited/custom routing, project restore and undo. Synthetic clips only.");return 0;
 }catch(Exception ex){Console.Error.WriteLine(ex);return 1;}}
}
