using System;
using System.IO;
using System.Reflection;
using System.Windows.Forms;
using System.Diagnostics;
using System.Threading.Tasks;
class ReferenceQA {
 static BindingFlags instance=BindingFlags.NonPublic|BindingFlags.Instance;
 static void Check(bool condition,string message){if(!condition)throw new Exception(message);}
 static async Task Wait(Panel panel){
 var watch=Stopwatch.StartNew();
 do{await Task.Delay(20);if(watch.Elapsed.TotalSeconds>45)throw new Exception("Reference preview timed out");}while(!panel.Enabled);
 }
 [STAThread] static void Main(string[] args){
 var studio=Assembly.LoadFrom(args[0]).GetType("Studio");
 string root=Path.Combine(args[1],"References"),samples=Path.Combine(root,"Source Clips");Directory.CreateDirectory(samples);
 studio.GetField("home",BindingFlags.Static|BindingFlags.NonPublic).SetValue(null,root);
 File.Copy(args[2],Path.Combine(samples,"RocketLeague.mp4"));File.Copy(args[2],Path.Combine(samples,"Valorant.mp4"));
 Application.EnableVisualStyles();
 using(var editor=(Form)Activator.CreateInstance(studio)){
 var panel=(Panel)studio.GetField("panel",instance).GetValue(editor);
 var pic=(PictureBox)studio.GetField("pic",instance).GetValue(editor);
 var choice=(ComboBox)studio.GetField("choice",instance).GetValue(editor);
 var status=(Label)studio.GetField("status",instance).GetValue(editor);
 var file=studio.GetField("file",instance);
 Exception failure=null;
 editor.Shown+=async(o,e)=>{try{
 await Wait(panel);
 Check(pic.Image!=null,"Startup reference missing: "+status.Text);Check((string)file.GetValue(editor)=="","Reference became an imported clip");
 pic.Image.Save(Path.Combine(root,"rocket-reference.png"));
 choice.SelectedIndex=0;
 typeof(ComboBox).GetMethod("OnSelectionChangeCommitted",instance).Invoke(choice,new object[]{EventArgs.Empty});
 await Wait(panel);
 Check(pic.Image!=null&&status.Text.StartsWith("Preset reference"),"Selected preset reference missing: "+status.Text);
 pic.Image.Save(Path.Combine(root,"valorant-reference.png"));
 studio.GetMethod("Go",instance).Invoke(editor,new object[]{false});
 Check(!Directory.Exists(Path.Combine(root,"Exports")),"Reference was exported");
 File.Delete(Path.Combine(samples,"Valorant.mp4"));
 studio.GetMethod("GoStill",instance).Invoke(editor,null);await Wait(panel);
 Check(pic.Image==null&&status.Text.StartsWith("No reference clip"),"Missing reference retained wrong image");
 studio.GetMethod("OpenClip",instance).Invoke(editor,new object[]{Path.Combine(samples,"RocketLeague.mp4")});await Wait(panel);
 string imported=(string)file.GetValue(editor);var importedImage=pic.Image;
 studio.GetMethod("ShowReference",instance).Invoke(editor,null);await Wait(panel);
 Check(imported.Length>0&&(string)file.GetValue(editor)==imported&&Object.ReferenceEquals(importedImage,pic.Image),"Reference replaced imported clip");
 }catch(Exception ex){failure=ex;}finally{panel.Enabled=true;editor.Close();}};
 Application.Run(editor);if(failure!=null)throw failure;
 }
 Console.WriteLine("Preset startup, selection, missing sample, export guard and imported preview checks passed.");
 }
}
