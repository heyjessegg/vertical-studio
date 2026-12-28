using System;
using System.IO;
using System.Linq;
using System.Drawing;
using System.Reflection;
using System.Windows.Forms;
using System.Web.Script.Serialization;
class TwitchOverlayQA {
 static BindingFlags stat=BindingFlags.Static|BindingFlags.Public|BindingFlags.NonPublic,inst=BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.DeclaredOnly;
 static void Check(bool ok,string message){if(!ok)throw new Exception(message);}
 static void Reject(Action action){try{action();}catch(IOException){return;}throw new Exception("Invalid overlay accepted");}
 [STAThread] static int Main(string[] args){try{
 Application.EnableVisualStyles();string root=Path.Combine(Path.GetFullPath(args[0]),"TwitchOverlays");Directory.CreateDirectory(root);typeof(Studio).GetField("home",stat).SetValue(null,root);
 Check(Studio.LayoutLibrary.TwitchChannel("https://www.twitch.tv/example_creator/")=="example_creator","Channel URL normalisation");
 foreach(string bad in new[]{"", "https://example.com/user", "name/other", "bad name", "https://twitch.tv/name?foo=bar"})Reject(()=>Studio.LayoutLibrary.TwitchChannel(bad));
 var old=new JavaScriptSerializer().Deserialize<Studio.CanvasPreset>("{\"Name\":\"Legacy\",\"Game\":\"Custom game\",\"Elements\":[{\"Kind\":\"Text\",\"Text\":\"Old text\"}]}");old.Validate();Check(String.IsNullOrEmpty(old.Elements[0].Promotion),"Legacy text changed");
 foreach(string style in new[]{"Twitch banner","Twitch tag"}){
 var p=Studio.LayoutLibrary.Starter("Gameplay");p.Name=style;p.Game="Custom game";var layer=Studio.LayoutLibrary.TwitchOverlay(style,"example_creator");p.Elements.Add(layer);p.Validate();Studio.LayoutLibrary.Save(p);var saved=Studio.LayoutLibrary.Load(p.Id);Check(saved.Elements.Last().Promotion==style&&saved.Elements.Last().Text=="example_creator","Preset round trip");
 using(var bitmap=(Bitmap)typeof(Studio).GetMethod("LayoutText",stat).Invoke(null,new object[]{layer})){Check(bitmap.GetPixel(1,20).B>180&&bitmap.GetPixel(1,20).R>100,"Purple accent missing");bitmap.Save(Path.Combine(root,style+".png"));}
 string output=Path.Combine(root,style+"-export.png");typeof(Studio).GetMethod("RenderLayout",stat).Invoke(null,new object[]{Path.GetFullPath(args[1]),saved,0.0,.5,output,true,false,new Action<int>(x=>{})});using(var image=new Bitmap(output)){var c=image.GetPixel(layer.X+4,layer.Y+30);Check(c.B>150&&c.R>70&&c.G<130,"Export missing overlay");}
 layer.Text=new string('a',25);layer.Width=400;layer.Height=64;p.Validate();using(var small=(Bitmap)typeof(Studio).GetMethod("LayoutText",stat).Invoke(null,new object[]{layer}))small.Save(Path.Combine(root,style+"-long.png"));
 }
 var initial=Studio.LayoutLibrary.Starter("Gameplay");using(var editor=(Form)Activator.CreateInstance(typeof(Studio).GetNestedType("LayoutDesigner",BindingFlags.NonPublic),new object[]{initial,""})){
 Action<string,object[]> call=(name,values)=>editor.GetType().GetMethod(name,inst).Invoke(editor,values);
 call("AddTwitchOverlay",new object[]{"Twitch banner","example_creator"});var model=(Studio.CanvasPreset)editor.GetType().GetField("model",inst).GetValue(editor);Check(model.Elements.Count==initial.Elements.Count+1,"UI add failed");call("Undo",new object[]{false});model=(Studio.CanvasPreset)editor.GetType().GetField("model",inst).GetValue(editor);Check(model.Elements.Count==initial.Elements.Count,"Undo failed");call("Undo",new object[]{true});call("Select",new object[]{initial.Elements.Count});call("Duplicate",new object[0]);model=(Studio.CanvasPreset)editor.GetType().GetField("model",inst).GetValue(editor);Check(model.Elements.Count==initial.Elements.Count+2&&model.Elements.Last().Promotion=="Twitch banner","Duplicate failed");call("DeleteElement",new object[0]);Check(model.Elements.Count==initial.Elements.Count+1,"Delete failed");
 }
 Console.WriteLine("Twitch overlays passed: channel validation, legacy text, preset round trip, preview/exact export, long channel resizing, add/undo/redo/duplicate/delete. Synthetic media only.");return 0;
 }catch(Exception ex){Console.Error.WriteLine(ex);return 1;}}
}
