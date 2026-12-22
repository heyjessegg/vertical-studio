using System;
using System.IO;
using System.Linq;
using System.Drawing;
using System.Reflection;
using System.Diagnostics;
using System.Windows.Forms;
using System.Threading.Tasks;
using System.Collections.Generic;
class LayoutTests {
 static BindingFlags stat=BindingFlags.NonPublic|BindingFlags.Static,inst=BindingFlags.NonPublic|BindingFlags.Instance|BindingFlags.DeclaredOnly;
 static string root,engine,input;
 static void Check(bool value,string message){if(!value)throw new Exception(message);}
 static string Q(string value){return "\""+value+"\"";}
 static string Run(string file,string args){using(var process=Process.Start(new ProcessStartInfo(file,args){UseShellExecute=false,CreateNoWindow=true,RedirectStandardError=true,RedirectStandardOutput=true})){var error=process.StandardError.ReadToEndAsync();string result=process.StandardOutput.ReadToEnd();process.WaitForExit();if(process.ExitCode!=0)throw new Exception(error.Result);return result;}}
 static void Reject(Action action,string reason){try{action();}catch(Exception){return;}throw new Exception(reason);}
 static void Render(Studio.CanvasPreset preset,string output,bool still){typeof(Studio).GetMethod("RenderLayout",stat).Invoke(null,new object[]{input,preset,0.0,1.0,output,still,false,new Action<int>(p=>{})});}
 static bool Red(Color c){return c.R>180&&c.G<80&&c.B<80;}
 static bool Green(Color c){return c.G>170&&c.R<90;}
 static bool Blue(Color c){return c.B>170&&c.R<90;}
 static void CheckImage(string path){using(var image=new Bitmap(path)){Check(image.Width==1080&&image.Height==1920,"Wrong custom dimensions");Check(Red(image.GetPixel(450,500)),"Base crop changed");Check(Green(image.GetPixel(800,1200)),"Independent source crop changed");Check(Blue(image.GetPixel(150,150)),"Image overlay missing or wrong z-order");Check(Red(image.GetPixel(150,500)),"Hidden image appeared");bool text=false;for(int y=110;y<220;y+=3)for(int x=410;x<850;x+=3){var c=image.GetPixel(x,y);text|=c.R>180&&c.G>180&&c.B>180;}Check(text,"Text overlay missing");}}
 static Studio.CanvasPreset Fixture(){
 var p=new Studio.CanvasPreset{Name="Apex portrait",Game="Apex Legends"};
 p.Elements.Add(new Studio.LayoutElement{Name="Red crop",X=0,Y=0,Width=1080,Height=1920,CropX=0,CropY=0,CropWidth=960,CropHeight=1080});
 p.Elements.Add(new Studio.LayoutElement{Name="Green crop",X=600,Y=1000,Width=400,Height=600,CropX=960,CropY=0,CropWidth=960,CropHeight=1080});
 string asset=Path.Combine(root,"logo.png");using(var image=new Bitmap(200,200)){using(var g=Graphics.FromImage(image))g.Clear(Color.Blue);image.Save(asset);}
 string stored=Studio.LayoutLibrary.ImportImage(asset);File.Move(asset,Path.Combine(root,"original-logo-moved.png"));
 p.Elements.Add(new Studio.LayoutElement{Name="Logo",Kind="Image",Asset=stored,X=100,Y=100,Width=200,Height=200});
 p.Elements.Add(new Studio.LayoutElement{Name="Hidden logo",Kind="Image",Asset=stored,X=100,Y=400,Width=200,Height=200,Visible=false});
 p.Elements.Add(new Studio.LayoutElement{Name="Title",Kind="Text",Text="TITLE",X=400,Y=100,Width=500,Height=160,FontSize=72});return p;
 }
 static void StorageAndRendering(Studio.CanvasPreset preset){
 Studio.LayoutLibrary.Save(preset);var loaded=Studio.LayoutLibrary.Load(preset.Id);Check(loaded.Elements.Count==5&&loaded.Name==preset.Name,"Preset round-trip failed");
 var copy=Studio.LayoutLibrary.Copy(preset);copy.Id=Guid.NewGuid().ToString("N");copy.Name="Apex facecam";Studio.LayoutLibrary.Save(copy);copy.Elements[0].X=10;Check(Studio.LayoutLibrary.Load(preset.Id).Elements[0].X==0,"Save-as changed original");copy.Elements[0].X=0;
 var collision=Studio.LayoutLibrary.Copy(copy);collision.Id=Guid.NewGuid().ToString("N");Reject(()=>Studio.LayoutLibrary.Save(collision),"Duplicate name accepted");
 var invalid=Studio.LayoutLibrary.Copy(preset);invalid.Elements[0].CropWidth=2000;Reject(()=>Studio.LayoutLibrary.Save(invalid),"Overflowing source crop accepted");Check(Studio.LayoutLibrary.Load(preset.Id).Elements[0].CropWidth==960,"Failed save damaged preset");
 Reject(()=>Studio.LayoutLibrary.AssetPath("../logo.png"),"Asset traversal accepted");Reject(()=>Studio.LayoutLibrary.CheckGame(".."),"Unsafe game folder accepted");
 var rules=new List<Studio.GameRule>{new Studio.GameRule{Game="Apex Legends",PresetId=preset.Id}};Studio.LayoutLibrary.SaveRules(rules);Check(Studio.LayoutLibrary.Match(@"Clips\Apex-Legends\clip.mp4",rules)!=null,"Game match failed");Reject(()=>Studio.LayoutLibrary.Delete(preset.Id),"Assigned preset deleted");
 string preview=Path.Combine(root,"custom-preview.png");Render(preset,preview,true);CheckImage(preview);
 string master=Path.Combine(root,"custom-master.mp4");Render(preset,master,false);string frame=Path.Combine(root,"custom-export-frame.png");Run(engine,"-nostdin -loglevel error -i "+Q(master)+" -frames:v 1 "+Q(frame));CheckImage(frame);
 string probe=Path.Combine(Path.GetDirectoryName(engine),"ffprobe.exe"),shape=Run(probe,"-v error -select_streams v:0 -show_entries stream=width,height,r_frame_rate -of csv=p=0 "+Q(master)).Trim();Check(shape=="1080,1920,60/1","Custom master format changed");Check(Run(probe,"-v error -select_streams a -show_entries stream=codec_type -of csv=p=0 "+Q(master)).Trim()=="","Silent custom export acquired audio");
 string before=File.ReadAllText(Path.Combine(Studio.LayoutLibrary.Root,"Preset-"+preset.Id+".json"));Reject(()=>Render(preset,master,false),"Existing export overwritten");Check(File.ReadAllText(Path.Combine(Studio.LayoutLibrary.Root,"Preset-"+preset.Id+".json"))==before,"Rendering changed preset");
 var blank=Studio.LayoutLibrary.Starter("Blank");Render(blank,Path.Combine(root,"blank.png"),true);
 var effects=Studio.LayoutLibrary.Copy(preset);effects.Elements[0].Blur=20;effects.Elements[0].Darkness=50;string effectPath=Path.Combine(root,"effects.png");Render(effects,effectPath,true);using(var image=new Bitmap(effectPath)){Color c=image.GetPixel(450,500);Check(c.R>90&&c.R<160&&c.G<60,"Blur/darkness effect failed");}
 effects.Elements[0].Fit=true;string fitPath=Path.Combine(root,"fit.png");Render(effects,fitPath,true);using(var image=new Bitmap(fitPath)){Color c=image.GetPixel(450,300);Check(c.R<30&&c.G<30&&c.B<30,"Fit did not letterbox the selected crop");}
 Console.WriteLine("Custom preset storage, validation, independent crops, overlays, silent export and preservation passed.");
 }
 static void Queue(Studio.CanvasPreset preset){
 string clips=Path.Combine(root,"Clips"),game=Path.Combine(clips,"Apex Legends"),exports=Path.Combine(root,"Exports"),state=Path.Combine(root,"Auto Export");Directory.CreateDirectory(game);Directory.CreateDirectory(state);File.WriteAllText(Path.Combine(state,"Processed.txt"),"");
 File.Copy(input,Path.Combine(game,"old.mp4"));var queue=typeof(Studio).GetNestedType("AutoQueue",BindingFlags.NonPublic);object[] args={clips,exports,state};var worker=Activator.CreateInstance(queue,args);queue.GetMethod("Seed").Invoke(worker,null);Check(File.ReadAllLines(Path.Combine(state,"Processed.txt")).Length==1,"New game did not seed existing clip");
 string fresh=Path.Combine(game,"new.mp4");File.Copy(input,fresh);queue.GetMethod("Scan").Invoke(worker,null);System.Threading.Thread.Sleep(8500);queue.GetMethod("Scan").Invoke(worker,null);Check(Directory.GetFiles(exports,"*.mp4",SearchOption.AllDirectories).Length==1,"Custom game did not export exactly once");
 var restarted=Activator.CreateInstance(queue,args);queue.GetMethod("Seed").Invoke(restarted,null);queue.GetMethod("Scan").Invoke(restarted,null);Check(Directory.GetFiles(exports,"*.mp4",SearchOption.AllDirectories).Length==1,"Custom restart duplicated output");
 var rules=Studio.LayoutLibrary.Rules();rules[0].PresetId=Studio.LayoutLibrary.List().First(p=>p.Id!=preset.Id).Id;Studio.LayoutLibrary.SaveRules(rules);var changed=Activator.CreateInstance(queue,args);queue.GetMethod("Seed").Invoke(changed,null);queue.GetMethod("Scan").Invoke(changed,null);Check(Directory.GetFiles(exports,"*.mp4",SearchOption.AllDirectories).Length==1,"Preset reassignment re-exported old clips");
 Console.WriteLine("Custom game seeding, watcher routing and restart/reassignment deduplication passed.");
 }
 static void Mouse(Studio.LayoutCanvas canvas,string method,Point point){typeof(Studio.LayoutCanvas).GetMethod(method,inst).Invoke(canvas,new object[]{new MouseEventArgs(MouseButtons.Left,1,point.X,point.Y,0)});}
 static Point PointOn(Studio.LayoutCanvas canvas,float x,float y){var view=(RectangleF)typeof(Studio.LayoutCanvas).GetField("viewport",inst).GetValue(canvas);return new Point((int)(view.X+x*view.Width/(canvas.Source?1920:1080)),(int)(view.Y+y*view.Height/(canvas.Source?1080:1920)));}
 static void Paint(Control control){using(var bitmap=new Bitmap(control.Width,control.Height))control.DrawToBitmap(bitmap,new Rectangle(Point.Empty,bitmap.Size));}
 static void UI(Studio.CanvasPreset preset){
 var type=typeof(Studio).GetNestedType("LayoutDesigner",BindingFlags.NonPublic);var initial=Studio.LayoutLibrary.Copy(preset);initial.Id=Guid.NewGuid().ToString("N");initial.Name="Designer fixture";
 using(var form=(Form)Activator.CreateInstance(type,new object[]{initial,""})){
 Exception failure=null;
 Func<Studio.CanvasPreset> current=()=> (Studio.CanvasPreset)type.GetField("model",inst).GetValue(form);
 Action<string,object[]> call=(name,args)=>type.GetMethod(name,inst).Invoke(form,args);
 form.Shown+=async(o,e)=>{try{
 await (Task)type.GetMethod("LoadClip",inst).Invoke(form,new object[]{input});
 var canvas=(Studio.LayoutCanvas)type.GetField("canvas",inst).GetValue(form);var crop=(Studio.LayoutCanvas)type.GetField("crop",inst).GetValue(form);Paint(canvas);Paint(crop);
 call("Select",new object[]{2});Mouse(canvas,"OnMouseDown",PointOn(canvas,150,150));Mouse(canvas,"OnMouseMove",PointOn(canvas,250,200));Mouse(canvas,"OnMouseUp",PointOn(canvas,250,200));Check(Math.Abs(current().Elements[2].X-200)<=4&&Math.Abs(current().Elements[2].Y-150)<=4,"Canvas drag did not move the selected element");
 call("Undo",new object[]{false});Check(current().Elements[2].X==100,"Undo did not restore element");call("Undo",new object[]{true});Check(current().Elements[2].X>190,"Redo did not restore move");
 call("Select",new object[]{2});Paint(canvas);var logo=current().Elements[2];int right=logo.X+logo.Width,bottom=logo.Y+logo.Height;Mouse(canvas,"OnMouseDown",PointOn(canvas,right,bottom));Mouse(canvas,"OnMouseMove",PointOn(canvas,right+100,bottom+80));Mouse(canvas,"OnMouseUp",PointOn(canvas,right+100,bottom+80));Check(Math.Abs(current().Elements[2].Width-300)<12&&Math.Abs(current().Elements[2].Height-280)<12,"Resize handle failed");
 call("Select",new object[]{0});Paint(crop);Mouse(crop,"OnMouseDown",PointOn(crop,400,500));Mouse(crop,"OnMouseMove",PointOn(crop,500,500));Mouse(crop,"OnMouseUp",PointOn(crop,500,500));Check(current().Elements[0].CropX>90,"Source crop drag failed");
 call("Duplicate",new object[0]);Check(current().Elements.Count==6,"Duplicate failed");call("DeleteElement",new object[0]);Check(current().Elements.Count==5,"Delete failed");call("Undo",new object[]{false});Check(current().Elements.Count==6,"Undo delete failed");
 call("Add",new object[]{"Text"});Check(current().Elements.Last().Kind=="Text","Add text failed");call("Reorder",new object[]{-1});Check(current().Elements[current().Elements.Count-2].Name=="Text","Layer reorder failed");
 var locked=(CheckBox)type.GetField("locked",inst).GetValue(form);locked.Checked=true;int count=current().Elements.Count;call("DeleteElement",new object[0]);Check(current().Elements.Count==count,"Locked element deleted");locked.Checked=false;
 Check((bool)type.GetMethod("SavePreset",inst).Invoke(form,new object[]{false}),"Designer save failed");Check(Studio.LayoutLibrary.Load(current().Id).Elements.Count==7,"Designer changes did not persist");
 using(var image=new Bitmap(form.Width,form.Height)){form.DrawToBitmap(image,new Rectangle(Point.Empty,image.Size));image.Save(Path.Combine(root,"layout-designer.png"));}
 }catch(Exception ex){failure=ex;}finally{type.GetField("busy",inst).SetValue(form,false);type.GetField("saved",inst).SetValue(form,new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(current()));form.Close();}};
 Application.Run(form);if(failure!=null)throw failure;
 }
 Console.WriteLine("Designer canvas/source dragging, resizing, undo/redo, elements, layering, locks and save passed.");
 }
 [STAThread] static void Main(string[] args){
 root=Path.Combine(args[0],"Layouts");Directory.CreateDirectory(root);engine=args[1];typeof(Studio).GetField("home",stat).SetValue(null,root);
 string imagePath=Path.Combine(root,"source.png");using(var image=new Bitmap(1920,1080)){using(var g=Graphics.FromImage(image)){g.Clear(Color.Red);g.FillRectangle(Brushes.Lime,960,0,960,1080);}image.Save(imagePath);}
 input=Path.Combine(root,"source.mp4");Run(engine,"-nostdin -loglevel error -loop 1 -framerate 30 -i "+Q(imagePath)+" -t 1 -c:v libx264 -preset ultrafast -pix_fmt yuv420p "+Q(input));
 var preset=Fixture();StorageAndRendering(preset);Queue(preset);Application.EnableVisualStyles();UI(preset);
 }
}
