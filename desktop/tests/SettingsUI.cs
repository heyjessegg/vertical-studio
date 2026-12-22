using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Drawing;
using System.Windows.Forms;
class SettingsUI {
 [STAThread] static void Main(string[] args){
 var type=typeof(Studio);var flags=BindingFlags.Static|BindingFlags.NonPublic;
 string root=Path.Combine(args[0],"SettingsUI");Directory.CreateDirectory(root);
 type.GetField("home",flags).SetValue(null,root);
 string clips=Path.Combine(root,"Clips"),exports=Path.Combine(root,"Exports");Directory.CreateDirectory(clips);
 string settings=Path.Combine(root,"Folders.json");
 Application.EnableVisualStyles();
 Action<bool> visit=save=>{
 using(var timer=new Timer(){Interval=200}){
 timer.Tick+=(o,e)=>{
 var dialog=Application.OpenForms.Cast<Form>().FirstOrDefault(f=>f.Text=="Vertical Studio settings");
 if(dialog==null)return;timer.Stop();
 var boxes=dialog.Controls.OfType<TextBox>().OrderBy(b=>b.Top).ToArray();
 boxes[0].Text=clips;boxes[1].Text=exports;
 boxes[2].Text="VALORANT-Win64-Shipping.exe; RocketLeague.exe; SyntheticGame.exe";
 using(var bitmap=new Bitmap(dialog.Width,dialog.Height)){dialog.DrawToBitmap(bitmap,new Rectangle(0,0,bitmap.Width,bitmap.Height));bitmap.Save(Path.Combine(root,"settings.png"));}
 dialog.Controls.OfType<Button>().First(b=>b.Text==(save?"Save":"Cancel")).PerformClick();
 };
 timer.Start();bool saved=(bool)type.GetMethod("EditFolders",flags).Invoke(null,new object[]{null});
 if(saved!=save)throw new Exception("Unexpected dialog result");
 }};
 visit(false);if(File.Exists(settings))throw new Exception("Cancel wrote settings");
 visit(true);if(!File.Exists(settings))throw new Exception("Save did not persist");
 if(!File.ReadAllText(settings).Contains("SyntheticGame.exe"))throw new Exception("Game process settings did not persist");
 using(var editor=new Studio()){
 var field=type.GetField("folder",BindingFlags.Instance|BindingFlags.NonPublic);
 if(((string)field.GetValue(editor)).TrimEnd('\\')!=exports)throw new Exception("Editor ignored exports");
 }
 File.WriteAllText(settings,"invalid");visit(false);
 if(File.ReadAllText(settings)!="invalid")throw new Exception("Recovery cancel overwrote settings");
 Console.WriteLine("Settings dialog save, cancel, recovery and editor destination passed.");
 }
}
