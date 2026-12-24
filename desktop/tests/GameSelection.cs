using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Collections;
using System.Windows.Forms;
using System.Web.Script.Serialization;
class GameSelectionQA {
 static BindingFlags stat=BindingFlags.Static|BindingFlags.NonPublic,inst=BindingFlags.Instance|BindingFlags.NonPublic;
 static JavaScriptSerializer json=new JavaScriptSerializer();static string root,clips,exports,state;static Type studio,queue;
 static void Check(bool value,string message){if(!value)throw new Exception(message);}
 static void Configure(string[] games){File.WriteAllText(Path.Combine(root,"Folders.json"),json.Serialize(new{Clips=clips,Exports=exports,AutoExportGames=games}));}
 static object NewQueue(){return Activator.CreateInstance(queue,new object[]{clips,exports,state});}
 static void Scan(object worker){queue.GetMethod("Scan").Invoke(worker,null);}
 static int Pending(object worker){return ((IDictionary)queue.GetField("pending",inst).GetValue(worker)).Count;}
 static void Clip(string game,string name){string folder=Path.Combine(clips,game);Directory.CreateDirectory(folder);File.WriteAllText(Path.Combine(folder,name+".mp4"),"Synthetic queue fixture; never rendered");}
 [STAThread] static int Main(string[] args){try{
  studio=(args.Length>1?Assembly.LoadFrom(args[1]):typeof(GameSelectionQA).Assembly).GetType("Studio");queue=studio.GetNestedType("AutoQueue",BindingFlags.NonPublic);
  root=Path.Combine(args[0],"GameSelection");clips=Path.Combine(root,"Clips");exports=Path.Combine(root,"Exports");state=Path.Combine(root,"State");Directory.CreateDirectory(clips);Directory.CreateDirectory(exports);
  studio.GetField("home",stat).SetValue(null,root);studio.GetField("watcherMutexName",stat).SetValue(null,@"Local\GameSelectionQA-"+Guid.NewGuid());studio.GetField("gameProcessRunning",stat).SetValue(null,new Func<string,bool>(name=>false));
  var library=studio.GetNestedType("LayoutLibrary",BindingFlags.Public);var preset=library.GetMethod("Starter").Invoke(null,new object[]{"Apex fixture"});preset.GetType().GetField("Game").SetValue(preset,"Apex Legends");library.GetMethod("Save").Invoke(null,new[]{preset});File.WriteAllText((string)library.GetProperty("RulesFile").GetValue(null,null),json.Serialize(new[]{new {Game="Apex Legends",PresetId=(string)preset.GetType().GetField("Id").GetValue(preset)}}));
  // Omitted field retains existing built-in and custom-game behavior.
  File.WriteAllText(Path.Combine(root,"Folders.json"),json.Serialize(new{Clips=clips,Exports=exports}));var worker=NewQueue();queue.GetMethod("Seed").Invoke(worker,null);Clip("Valorant","v");Clip("Rocket League","r");Clip("Apex Legends","a");Scan(worker);Check(Pending(worker)==3,"Legacy defaults changed");
  Configure(new[]{"Valorant"});worker=NewQueue();Scan(worker);Check(Pending(worker)==1,"Unchecked built-in/custom game entered queue");string ledger=File.ReadAllText(Path.Combine(state,"Processed.txt"));Check(ledger.Contains("r.mp4")&&ledger.Contains("a.mp4")&&!ledger.Contains("v.mp4"),"Disabled clips not ignored");
  Configure(new string[0]);worker=NewQueue();Scan(worker);Check(Pending(worker)==0,"Empty selection still queued clips");Check(File.ReadAllText(Path.Combine(state,"Activity.json")).Contains("No games selected"),"All-off status missing");
  Configure(new[]{"rocketleague"});worker=NewQueue();Scan(worker);Check(Pending(worker)==0,"Re-enabling backfilled skipped clips");Clip("Rocket League","r2");Clip("Valorant","v2");Scan(worker);Check(Pending(worker)==1,"New selected-game clip missing or disabled game queued");
  Configure(new[]{"Apex Legends"});worker=NewQueue();Clip("Apex Legends","a2");Scan(worker);Check(Pending(worker)==1,"Custom-only selection failed");Check(Directory.GetFiles(exports,"*",SearchOption.AllDirectories).Length==0,"Queue test unexpectedly exported");
  var settings=studio.GetNestedType("FolderSettings",BindingFlags.NonPublic);Configure(new[]{"Rocket League","rocketleague"});bool rejected=false;try{settings.GetMethod("Load").Invoke(null,null);}catch{rejected=true;}Check(rejected,"Duplicate normalized selection accepted");Configure(null);
  Application.EnableVisualStyles();foreach(bool save in new[]{true,false}){Exception failure=null;using(var timer=new Timer{Interval=100}){timer.Tick+=(o,e)=>{var dialog=Application.OpenForms.Cast<Form>().FirstOrDefault(f=>f.Text=="Vertical Studio settings");if(dialog==null)return;timer.Stop();try{var list=dialog.Controls.OfType<CheckedListBox>().Single();Check(list.Items.Count==3,"Checklist missing built-ins or custom game");if(save)Check(list.CheckedItems.Count==3,"Legacy checklist defaults changed");for(int i=0;i<list.Items.Count;i++)list.SetItemChecked(i,save&&(string)list.Items[i]=="Rocket League");using(var image=new System.Drawing.Bitmap(dialog.Width,dialog.Height)){dialog.DrawToBitmap(image,new System.Drawing.Rectangle(System.Drawing.Point.Empty,image.Size));image.Save(Path.Combine(root,"game-settings.png"));}((Button)(save?dialog.AcceptButton:dialog.CancelButton)).PerformClick();}catch(Exception ex){failure=ex;dialog.DialogResult=DialogResult.Cancel;}};timer.Start();bool result=(bool)studio.GetMethod("EditFolders",stat).Invoke(null,new object[]{null});if(failure!=null)throw failure;Check(result==save,"Settings result incorrect");var loaded=settings.GetMethod("Load").Invoke(null,null);Check(((string[])settings.GetField("AutoExportGames").GetValue(loaded)).SequenceEqual(new[]{"Rocket League"}),"Checklist save/cancel changed choices");}}
  Console.WriteLine("Game selection passed: legacy defaults, built-in/custom/none selection, skipped-clip ledger, restart/re-enable without backfill, new eligible clips, validation and checklist save/cancel. Synthetic queue files only.");return 0;
 }catch(Exception ex){Console.Error.WriteLine(ex);return 1;}}
}
