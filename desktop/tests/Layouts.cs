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
 static void Render(Studio.CanvasPreset preset,string output,bool still,double duration=1,double start=0){typeof(Studio).GetMethod("RenderLayout",stat).Invoke(null,new object[]{input,preset,start,duration,output,still,false,new Action<int>(p=>{})});}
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
 call("AddCropPreset",new object[]{"Valorant automatic kill feed"});Check(current().Elements.Last().AutoFeed,"Kill-feed crop preset did not enable detection");var autoFeed=(CheckBox)type.GetField("autoFeed",inst).GetValue(form);Check(autoFeed.Checked,"Auto-feed inspector did not reflect preset");autoFeed.Checked=false;Check(!current().Elements.Last().AutoFeed,"Auto-feed inspector toggle failed");call("Undo",new object[]{false});call("Undo",new object[]{false});
 call("AddCropPreset",new object[]{"Rocket League boost meter"});Check(current().Elements.Last().CropX==1576&&!current().Elements.Last().AutoFeed,"Boost crop preset used wrong source or detection");call("Undo",new object[]{false});
 Check((bool)type.GetMethod("SavePreset",inst).Invoke(form,new object[]{false}),"Designer save failed");Check(Studio.LayoutLibrary.Load(current().Id).Elements.Count==7,"Designer changes did not persist");
 using(var image=new Bitmap(form.Width,form.Height)){form.DrawToBitmap(image,new Rectangle(Point.Empty,image.Size));image.Save(Path.Combine(root,"layout-designer.png"));}
 }catch(Exception ex){Console.WriteLine(ex.ToString());failure=ex;}finally{type.GetField("busy",inst).SetValue(form,false);type.GetField("saved",inst).SetValue(form,new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(current()));form.Close();}};
 Application.Run(form);if(failure!=null)throw failure;
 }
 Console.WriteLine("Designer canvas/source dragging, resizing, undo/redo, elements, layering, locks and save passed.");
 }
 static async Task WaitEditor(Panel panel){var watch=Stopwatch.StartNew();do{await Task.Delay(25);if(watch.Elapsed.TotalSeconds>60)throw new Exception("Main editor render timed out");}while(!panel.Enabled);}
 static void MainEditor(Studio.CanvasPreset preset){
 string samples=Path.Combine(root,"Source Clips");Directory.CreateDirectory(samples);File.Copy(input,Path.Combine(samples,"Apex Legends.mp4"));
 using(var editor=new Studio()){
 var type=typeof(Studio);Func<string,object> field=name=>type.GetField(name,inst).GetValue(editor);Action<string,object[]> call=(name,args)=>type.GetMethod(name,inst).Invoke(editor,args);
 var panel=(Panel)field("panel");var choices=(ComboBox)field("choice");var pic=(PictureBox)field("pic");var status=(Label)field("status");var nums=(NumericUpDown[])field("nums");Exception failure=null;
 editor.Shown+=async(o,e)=>{try{
 await WaitEditor(panel);Check(choices.Items.Count>=4,"Saved layouts missing from main dropdown");
 choices.SelectedItem=choices.Items.Cast<object>().OfType<Studio.CanvasPreset>().First(p=>p.Id==preset.Id);call("GoStill",new object[0]);await WaitEditor(panel);
 Check(pic.Image!=null&&status.Text.StartsWith("Preset reference"),"Custom reference missing");Check((string)field("file")=="","Custom reference became an imported clip");
 Check(!nums[0].Visible&&!nums[3].Visible&&!nums[7].Visible,"Detailed controls remain on front screen");
 string exports=Path.Combine(root,"Exports");int before=Directory.GetFiles(exports,"*.mp4",SearchOption.AllDirectories).Length;call("Go",new object[]{false});Check(Directory.GetFiles(exports,"*.mp4",SearchOption.AllDirectories).Length==before,"Custom reference was exported");
 Exception dialogFailure=null;using(var timer=new Timer{Interval=100}){
 timer.Tick+=(sender,args)=>{var designer=Application.OpenForms.Cast<Form>().FirstOrDefault(f=>f.GetType().Name=="LayoutDesigner");if(designer==null||!designer.Enabled)return;timer.Stop();try{
 var dt=designer.GetType();var current=(Studio.CanvasPreset)dt.GetField("model",inst).GetValue(designer);Check(current.Id==preset.Id,"Designer opened a different preset");
 using(var nameTimer=new Timer{Interval=100}){nameTimer.Tick+=(a,b)=>{var nameForm=Application.OpenForms.Cast<Form>().FirstOrDefault(f=>f.Text=="Save a new preset");if(nameForm==null)return;nameTimer.Stop();nameForm.Controls.OfType<TextBox>().Single().Text="Main screen copy";((Button)nameForm.AcceptButton).PerformClick();};nameTimer.Start();Check((bool)dt.GetMethod("SavePreset",inst).Invoke(designer,new object[]{true}),"Designer Save as failed");}
 designer.Close();
 }catch(Exception ex){dialogFailure=ex;designer.Close();}};timer.Start();call("OpenDesigner",new object[0]);}
 if(dialogFailure!=null)throw dialogFailure;await WaitEditor(panel);
 var selected=choices.SelectedItem as Studio.CanvasPreset;Check(selected!=null&&selected.Name=="Main screen copy"&&selected.Id!=preset.Id,"Save as did not refresh/select main dropdown");Check(Studio.LayoutLibrary.Load(preset.Id).Name==preset.Name,"Save as changed original preset");
 string known=Path.Combine(root,"RocketLeague.mp4");File.Copy(input,known);call("OpenClip",new object[]{known});await WaitEditor(panel);Check(((Studio.CanvasPreset)choices.SelectedItem).Id==selected.Id,"Import replaced explicitly selected custom layout");
 nums[11].Value=.2M;nums[12].Value=.8M;call("Go",new object[]{false});await WaitEditor(panel);string exported=Directory.GetFiles(Path.Combine(exports,preset.Game),"*Main screen copy*.mp4").Single();
 double duration=double.Parse(Run(Path.Combine(Path.GetDirectoryName(engine),"ffprobe.exe"),"-v error -show_entries format=duration -of csv=p=0 "+Q(exported)),System.Globalization.CultureInfo.InvariantCulture);Check(Math.Abs(duration-.6)<.06,"Main custom export ignored trim");
 string frame=Path.Combine(root,"main-custom.png");Run(engine,"-nostdin -loglevel error -i "+Q(exported)+" -frames:v 1 "+Q(frame));CheckImage(frame);
 call("Batch",new object[]{new[]{input,known}});await WaitEditor(panel);Check(status.Text.StartsWith("2 saved"),"Selected custom batch failed: "+status.Text);
 call("GoStill",new object[0]);await WaitEditor(panel);
 using(var shot=new Bitmap(editor.Width,editor.Height)){editor.DrawToBitmap(shot,new Rectangle(Point.Empty,shot.Size));shot.Save(Path.Combine(root,"main-preset-library.png"));}
 Studio.LayoutLibrary.Delete(selected.Id);call("RefreshPresetChoices",new object[]{selected.Id});Check(choices.SelectedIndex==1,"Deleted layout remained selected");Check(!nums[0].Visible,"Built-in detailed controls returned to front screen");
 call("Batch",new object[]{new[]{input,input}});await WaitEditor(panel);Check(status.Text.StartsWith("0 saved   /   2 skipped"),"Unknown built-in batch did not skip cleanly");
 int original=(int)nums[0].Value;using(var timer=new Timer{Interval=100}){timer.Tick+=(a,b)=>{var dialog=Application.OpenForms.Cast<Form>().FirstOrDefault(f=>f.Text.StartsWith("Quick preset settings /"));if(dialog==null)return;timer.Stop();nums[0].Value=200;((Button)dialog.CancelButton).PerformClick();};timer.Start();call("EditQuickSettings",new object[]{1});}Check((int)nums[0].Value==original&&!nums[0].Visible,"Quick settings cancel changed preset or main controls");
 using(var timer=new Timer{Interval=100}){timer.Tick+=(a,b)=>{var dialog=Application.OpenForms.Cast<Form>().FirstOrDefault(f=>f.Text.StartsWith("Quick preset settings /"));if(dialog==null)return;timer.Stop();nums[0].Value=200;dialog.Controls.OfType<Button>().Single(button=>button.Text=="Save").PerformClick();};timer.Start();call("EditQuickSettings",new object[]{1});}Check((int)nums[0].Value==200&&!nums[0].Visible,"Quick settings save failed");

 }catch(Exception ex){failure=ex;}finally{panel.Enabled=true;editor.Close();}};
 Application.Run(editor);if(failure!=null)throw failure;
 }
 Console.WriteLine("Shared main preset library, designer Save as, custom references, trim/export, batch, deletion and quick-settings cancel passed.");
 }
 static void BuiltInLibrary(){
 var type=typeof(Studio).GetNestedType("LayoutDesigner",BindingFlags.NonPublic);
 using(var form=(Form)Activator.CreateInstance(type,new object[]{Studio.LayoutLibrary.Starter("Blank"),""})){
 Exception failure=null;form.Shown+=(o,e)=>{try{
 var choices=(ComboBox)type.GetField("presets",inst).GetValue(form);Func<Studio.CanvasPreset> current=()=> (Studio.CanvasPreset)type.GetField("model",inst).GetValue(form);
 Action<int> select=game=>{Check((string)type.GetField("saved",inst).GetValue(form)==(string)type.GetMethod("Snapshot",inst).Invoke(form,null),"Built-in fixture unexpectedly has unsaved edits: "+type.GetMethod("Snapshot",inst).Invoke(form,null)+" saved: "+type.GetField("saved",inst).GetValue(form));choices.SelectedIndex=game;type.GetMethod("ChoosePreset",inst).Invoke(form,null);};
 Check(choices.Items[0].ToString().StartsWith("Valorant")&&choices.Items[1].ToString().StartsWith("Rocket League"),"Built-ins missing from designer library");
 select(0);Check(current().Game=="Valorant"&&current().Elements.Last().AutoFeed,"Valorant library copy lost automatic feed");string first=current().Id;
 select(1);Check(current().Game=="Rocket League"&&current().Elements.Count==3&&current().Elements.Last().Name=="Rocket League boost meter"&&current().Elements[1].Height==1350,"Rocket League library copy changed geometry");
 select(0);Check(current().Id!=first,"Built-in selection reused a saved-copy identity");
 var name=(TextBox)type.GetField("presetName",inst).GetValue(form);name.Text="Library Valorant copy";Check((bool)type.GetMethod("SavePreset",inst).Invoke(form,new object[]{false}),"Cannot save built-in as an independent layout");
 Check(choices.Items[0].ToString().StartsWith("Valorant")&&choices.Items[1].ToString().StartsWith("Rocket League")&&choices.SelectedItem is Studio.CanvasPreset,"Saving removed built-ins or selected the wrong entry");
 Check(!Directory.Exists(Path.Combine(root,"Valorant"))&&!Directory.Exists(Path.Combine(root,"Rocket League")),"Designer save modified original preset files");
 select(1);Check(current().Elements.Count==3,"Saved edits contaminated built-in template");
 }catch(Exception ex){failure=ex;}finally{type.GetField("saved",inst).SetValue(form,type.GetMethod("Snapshot",inst).Invoke(form,null));form.Close();}};Application.Run(form);if(failure!=null)throw failure;
 }
 Console.WriteLine("Designer built-in library, switching, fresh copy IDs, independent save and original preservation passed.");
 }
 static async Task WaitDesigner(Form form){var watch=Stopwatch.StartNew();while(!form.Enabled||(bool)form.GetType().GetField("busy",inst).GetValue(form)){await Task.Delay(25);if(watch.Elapsed.TotalSeconds>60)throw new Exception("Designer reference timed out");}}
 static void DesignerReferences(){
 string samples=Path.Combine(root,"Source Clips");Directory.CreateDirectory(samples);string valorant=Path.Combine(samples,"Valorant.mp4"),rocket=Path.Combine(samples,"RocketLeague.mp4");File.Copy(input,valorant);
 Run(engine,"-nostdin -loglevel error -f lavfi -i color=blue:s=1920x1080:r=30 -t 1 -c:v libx264 -preset ultrafast "+Q(rocket));
 var type=typeof(Studio).GetNestedType("LayoutDesigner",BindingFlags.NonPublic);
 using(var form=(Form)Activator.CreateInstance(type,new object[]{Studio.LayoutLibrary.FromLegacy(0,new[]{178,46,10,1320,92,592,200,490,831,314,1}),""})){
 Func<string,object> field=name=>type.GetField(name,inst).GetValue(form);Action<string,object[]> call=(name,args)=>{if(name=="ChoosePreset")Check((string)field("saved")== (string)type.GetMethod("Snapshot",inst).Invoke(form,null),"Reference loading unexpectedly edited the layout: "+type.GetMethod("Snapshot",inst).Invoke(form,null)+" saved: "+field("saved"));type.GetMethod(name,inst).Invoke(form,args);};
 Exception failure=null;form.Shown+=async(o,e)=>{try{
 await WaitDesigner(form);Check((string)field("reference")==valorant&&(string)field("clip")==""&&field("frame")!=null,"Initial designer reference missing or imported");
 var referenceSeek=(NumericUpDown)field("seek");referenceSeek.Value=0;call("TogglePlayback",new object[0]);await WaitUntil(()=>referenceSeek.Value>.15M,"Reference playback did not advance");call("PausePlayback",new object[0]);Check((string)field("clip")=="","Playing a reference imported it");
 var choices=(ComboBox)field("presets");choices.SelectedIndex=1;call("ChoosePreset",new object[0]);await WaitDesigner(form);
 Check((string)field("reference")==rocket&&((Bitmap)field("frame")).GetPixel(10,10).B>200,"Preset selection did not replace source reference");
 var trim=(NumericUpDown)field("trimIn");Check(!trim.Enabled,"Reference trim enabled");string exports=Path.Combine(root,"Exports");int count=Directory.GetFiles(exports,"*.mp4",SearchOption.AllDirectories).Length;call("Export",new object[]{false});Check(!((bool)field("busy"))&&Directory.GetFiles(exports,"*.mp4",SearchOption.AllDirectories).Length==count,"Reference footage exported");
 call("Export",new object[]{true});await WaitDesigner(form);var exact=(PictureBox)field("exactPreview");Check(exact.Visible&&exact.Image!=null&&Application.OpenForms.Count==1&&(string)field("clip")=="","Inline exact reference preview failed or opened another window");
 var custom=Studio.LayoutLibrary.Starter("Blank");custom.Name="Reference fixture";custom.Game="Rocket League";Studio.LayoutLibrary.Save(custom);call("RefreshPresets",new object[0]);choices.SelectedItem=choices.Items.Cast<object>().OfType<Studio.CanvasPreset>().First(p=>p.Id==custom.Id);call("ChoosePreset",new object[0]);await WaitDesigner(form);Check((string)field("reference")==rocket,"Custom game reference missing");
 File.Move(rocket,rocket+".fixture");choices.SelectedIndex=1;call("ChoosePreset",new object[0]);await WaitDesigner(form);Check(field("frame")==null&&(string)field("reference")==""&&((Label)field("message")).Text.StartsWith("No reference"),"Missing sample retained stale frame");
 File.WriteAllText(rocket,"invalid synthetic video");choices.SelectedIndex=1;call("ChoosePreset",new object[0]);await WaitDesigner(form);Check(field("frame")==null&&(string)field("reference")==""&&((Label)field("message")).Text.StartsWith("Reference preview unavailable"),"Corrupt sample did not recover safely");File.Delete(rocket);File.Move(rocket+".fixture",rocket);
 await (Task)type.GetMethod("LoadClip",inst).Invoke(form,new object[]{input});trim.Value=.2M;((NumericUpDown)field("trimOut")).Value=.8M;var image=field("frame");choices.SelectedIndex=0;call("ChoosePreset",new object[0]);await WaitDesigner(form);Check((string)field("clip")==input&&(string)field("reference")==""&&Object.ReferenceEquals(image,field("frame"))&&trim.Value==.2M&&trim.Enabled,"Preset switch replaced imported clip or trim");
 }catch(Exception ex){Console.WriteLine(ex.ToString());failure=ex;}finally{type.GetField("busy",inst).SetValue(form,false);type.GetField("saved",inst).SetValue(form,type.GetMethod("Snapshot",inst).Invoke(form,null));form.Close();}};Application.Run(form);if(failure!=null)throw failure;
 }
 Console.WriteLine("Designer references passed: startup, built-in/custom switch, missing/corrupt samples, export guard and imported trim preservation.");
 }
 static bool Black(Color color){return color.R<12&&color.G<12&&color.B<12;}
 static bool Cyan(Color color){return color.R<100&&color.G>150&&color.B>120;}
 static void HudCrops(){
 string directory=Path.Combine(root,"CropPresets");Directory.CreateDirectory(directory);
 for(int i=0;i<3;i++)using(var frame=new Bitmap(1920,1080))using(var graphics=Graphics.FromImage(frame)){
 graphics.Clear(Color.FromArgb(20,30,40));int rows=i==0?0:i==1?2:5;
 for(int row=0;row<rows;row++){using(var brush=new SolidBrush(row%2==0?Color.FromArgb(230,30,30):Color.FromArgb(30,220,190)))graphics.FillRectangle(brush,1320,92+row*40,592,40);graphics.FillRectangle(Brushes.White,1700,104+row*40,32,8);}
 if(rows==0)graphics.FillRectangle(Brushes.Red,1320,92,592,40);
 graphics.FillEllipse(Brushes.Yellow,1596,798,188,188);frame.Save(Path.Combine(directory,"feed-"+i+".png"));
 }
 string original=input;input=Path.Combine(directory,"source.mp4");Run(engine,"-nostdin -loglevel error -framerate 1 -i "+Q(Path.Combine(directory,"feed-%d.png"))+" -t 3 -r 30 -c:v libx264 -preset ultrafast -crf 12 -pix_fmt yuv420p "+Q(input));
 try{
 var preset=Studio.LayoutLibrary.Starter("Blank");preset.Name="HUD crop presets";preset.Game="Valorant";
 var feed=Studio.LayoutLibrary.CropPreset("Valorant automatic kill feed");feed.X=100;feed.Y=100;feed.Width=592;feed.Height=200;preset.Elements.Add(feed);
 var second=Studio.LayoutLibrary.Copy(feed);second.Id=Guid.NewGuid().ToString("N");second.X=600;second.Y=600;second.Width=296;second.Height=100;preset.Elements.Add(second);
 var boost=Studio.LayoutLibrary.CropPreset("Rocket League boost meter");boost.X=700;boost.Y=1500;boost.Width=boost.Height=228;preset.Elements.Add(boost);
 Studio.LayoutLibrary.Save(preset);Check(Studio.LayoutLibrary.Load(preset.Id).Elements[0].AutoFeed,"Automatic feed setting did not persist");
 string movie=Path.Combine(directory,"hud.mp4");Render(preset,movie,false,3);
 for(int i=0;i<3;i++){
 string path=Path.Combine(directory,"result-"+i+".png");Run(engine,"-nostdin -loglevel error -ss "+(i+.5).ToString(System.Globalization.CultureInfo.InvariantCulture)+" -i "+Q(movie)+" -frames:v 1 "+Q(path));
 using(var frame=new Bitmap(path)){
 if(i==0)Check(Black(frame.GetPixel(300,240))&&Black(frame.GetPixel(700,670)),"Empty custom kill feed remained visible");
 if(i==1)Check(Red(frame.GetPixel(300,240))&&Cyan(frame.GetPixel(300,280))&&Black(frame.GetPixel(300,120))&&Red(frame.GetPixel(700,670))&&Cyan(frame.GetPixel(700,690)),"Moved/resized two-row feed or independent command target failed");
 if(i==2)Check(Red(frame.GetPixel(300,120))&&Cyan(frame.GetPixel(300,160))&&Red(frame.GetPixel(700,610)),"Five-row custom feed misplaced");
 var meter=frame.GetPixel(814,1614);Check(meter.R>180&&meter.G>180&&meter.B<80,"Boost meter source crop missing");
 }
 }
 string still=Path.Combine(directory,"exact-still.png");Render(preset,still,true,1.5,1.5);using(var frame=new Bitmap(still))Check(Red(frame.GetPixel(300,240))&&Black(frame.GetPixel(300,120)),"Exact still ignored automatic rows or seek");
 using(var frame=new Bitmap(Path.Combine(directory,"feed-1.png")))using(var canvas=new Studio.LayoutCanvas{Model=preset,Frame=frame,Width=400,Height=700})using(var shot=new Bitmap(400,700)){
 canvas.DrawToBitmap(shot,new Rectangle(0,0,400,700));var point=PointOn(canvas,300,240);Check(Red(shot.GetPixel(point.X,point.Y)),"Editing preview did not show detected rows");point=PointOn(canvas,300,120);Check(Black(shot.GetPixel(point.X,point.Y)),"Editing preview retained empty rows");shot.Save(Path.Combine(directory,"editing-preview.png"));
 }
 var legacy=Studio.LayoutLibrary.FromLegacy(0,new[]{178,46,10,1320,92,592,200,490,831,314,1});Check(legacy.Elements.Last().AutoFeed,"New Valorant copy lost automatic feed detection");
 preset.Elements[0].AutoFeed=false;string fixedCrop=Path.Combine(directory,"disabled.png");Render(preset,fixedCrop,true);using(var frame=new Bitmap(fixedCrop))Check(frame.GetPixel(300,150).B>20,"Disabling auto feed did not restore full crop");
 }finally{input=original;}
 Console.WriteLine("Crop presets passed: empty/two/five rows, independent moved/resized feeds, exact/editing preview, toggle, persistence and boost source crop.");
 }
 static async Task WaitUntil(Func<bool> ready,string failure){var watch=Stopwatch.StartNew();while(!ready()){await Task.Delay(25);if(watch.Elapsed.TotalSeconds>15)throw new Exception(failure);}}
 static void Playback(){
 string source=Path.Combine(root,"CropPresets","source.mp4");var type=typeof(Studio).GetNestedType("LayoutDesigner",BindingFlags.NonPublic);
 var preset=Studio.LayoutLibrary.FromLegacy(0,new[]{178,46,10,1320,92,592,200,490,831,314,1});
 using(var form=(Form)Activator.CreateInstance(type,new object[]{preset,""})){
 Func<string,object> field=name=>type.GetField(name,inst).GetValue(form);Action<string,object[]> call=(name,args)=>type.GetMethod(name,inst).Invoke(form,args);Func<object,Task> completion=player=>(Task)player.GetType().GetField("Completion").GetValue(player);
 Exception failure=null;form.Shown+=async(o,e)=>{try{
 await WaitDesigner(form);await (Task)type.GetMethod("LoadClip",inst).Invoke(form,new object[]{source});var seek=(NumericUpDown)field("seek");var timeline=(TrackBar)field("timeline");seek.Value=0;
 Check(timeline.Right<=timeline.Parent.ClientSize.Width&&((Label)field("playbackTime")).Right<=timeline.Parent.ClientSize.Width,"Timeline outside footer");
 call("TogglePlayback",new object[0]);var first=field("playback");await WaitUntil(()=>seek.Value>1.2M,"Playback time did not advance");call("TogglePlayback",new object[0]);decimal paused=seek.Value;await Task.Delay(200);Check(field("playback")==null&&seek.Value==paused,"Pause did not hold the displayed frame");await WaitUntil(()=>completion(first).IsCompleted,"Paused decoder did not stop");
 var bitmap=(Bitmap)field("frame");int rows=(int)typeof(Studio.LayoutCanvas).GetMethod("PreviewFeedRows",stat).Invoke(null,new object[]{bitmap,new RectangleF(660,46,296,100)});Check(rows==2,"Moving preview did not update automatic kill feed");
 // Numeric time updates coalesce and refresh without the manual Refresh action.
 var prior=field("frame");seek.Value=.1M;seek.Value=2.5M;await WaitUntil(()=>!Object.ReferenceEquals(prior,field("frame")),"Numeric time did not auto-refresh");
 bitmap=(Bitmap)field("frame");rows=(int)typeof(Studio.LayoutCanvas).GetMethod("PreviewFeedRows",stat).Invoke(null,new object[]{bitmap,new RectangleF(660,46,296,100)});Check(rows==5,"Auto-refresh showed a stale frame");
 type.GetField("scrubbing",inst).SetValue(form,true);prior=field("frame");timeline.Value=500;call("SeekTimeline",new object[0]);await WaitUntil(()=>!Object.ReferenceEquals(prior,field("frame")),"Dragging timeline did not refresh until release");type.GetField("scrubbing",inst).SetValue(form,false);
 timeline.Value=8500;call("SeekTimeline",new object[0]);await WaitDesigner(form);Check(seek.Value>2.4M&&seek.Value<2.6M,"Timeline seek chose wrong time");bitmap=(Bitmap)field("frame");rows=(int)typeof(Studio.LayoutCanvas).GetMethod("PreviewFeedRows",stat).Invoke(null,new object[]{bitmap,new RectangleF(660,46,296,100)});Check(rows==5,"Scrubbed frame did not show later feed state");
 call("TogglePlayback",new object[0]);await WaitUntil(()=>field("playback")==null,"Playback did not stop at clip end");Check(seek.Value>=2.9M,"End position incorrect");call("TogglePlayback",new object[0]);Check(seek.Value==0,"Replay did not restart at beginning");
 var active=field("playback");var choices=(ComboBox)field("presets");choices.SelectedIndex=1;call("ChoosePreset",new object[0]);Check(field("playback")==null&&(string)field("clip")==source,"Preset switch did not stop decoder/preserve imported clip");await WaitUntil(()=>completion(active).IsCompleted,"Switched decoder did not exit");
 call("TogglePlayback",new object[0]);active=field("playback");form.Close();Check(completion(active).Wait(5000),"Closing designer left decoder running");
 }catch(Exception ex){failure=ex;}finally{call("PausePlayback",new object[0]);type.GetField("busy",inst).SetValue(form,false);type.GetField("saved",inst).SetValue(form,type.GetMethod("Snapshot",inst).Invoke(form,null));if(!form.IsDisposed)form.Close();}};Application.Run(form);if(failure!=null)throw failure;
 }
  string broken=Path.Combine(root,"broken-preview.mp4");File.WriteAllText(broken,"invalid synthetic video");var playerType=typeof(Studio).GetNestedType("LayoutPlayback",BindingFlags.NonPublic);
 using(var failed=(IDisposable)Activator.CreateInstance(playerType,new object[]{broken,0.0})){var complete=(Task)playerType.GetField("Completion").GetValue(failed);Check(complete.Wait(5000),"Failed decoder did not finish");object[] values={0.0,false,""};var image=(Bitmap)playerType.GetMethod("Take").Invoke(failed,values);if(image!=null)image.Dispose();Check((bool)values[1]&&!String.IsNullOrEmpty((string)values[2]),"Decode error was not reported");}
 Console.WriteLine("Playback passed: advancing frames/feed, pause, timeline seek, end/replay, preset switch and decoder cleanup.");
 }
 static void AudioPlayback(){
 string source=Path.Combine(root,"audio-preview.mp4");Run(engine,"-nostdin -loglevel error -i "+Q(Path.Combine(root,"CropPresets","source.mp4"))+" -f lavfi -i sine=frequency=440:sample_rate=48000 -t 3 -map 0:v -map 1:a -c:v copy -c:a aac "+Q(source));
 var type=typeof(Studio).GetNestedType("LayoutPlayback",BindingFlags.NonPublic);
 using(var player=(IDisposable)Activator.CreateInstance(type,new object[]{source,.5,0,true})){
 var watch=Stopwatch.StartNew();object audio=null;double displayed=0;bool synced=false;
 while(watch.Elapsed.TotalSeconds<8){object[] values={0.0,false,""};using(var frame=(Bitmap)type.GetMethod("Take").Invoke(player,values)){if(frame!=null)displayed=(double)values[0];}
 audio=type.GetField("audio",inst).GetValue(player);if(audio!=null&&(bool)audio.GetType().GetProperty("Ready").GetValue(audio,null)){double elapsed=(double)audio.GetType().GetProperty("Seconds").GetValue(audio,null);if(elapsed>.7&&displayed>.9){Check(Math.Abs(displayed-(.5+elapsed))<.2,"Audio/video clocks drifted");synced=true;break;}}
 System.Threading.Thread.Sleep(20);
 }
 Check(synced,"Audio clock unavailable: "+type.GetField("AudioStatus").GetValue(player));type.GetMethod("SetVolume").Invoke(player,new object[]{0,false});player.Dispose();Check(((Task)type.GetField("Completion").GetValue(player)).Wait(5000),"Audio/video decoder cleanup timed out");
 }
 Console.WriteLine("Muted audio fixture passed: audio device, shared playback clock, seek offset, volume change and stop cleanup.");
 }
 static void MainPlayback(){
 string samples=Path.Combine(root,"Source Clips");Directory.CreateDirectory(samples);string sample=Path.Combine(samples,"RocketLeague.mp4");File.Copy(Path.Combine(root,"audio-preview.mp4"),sample,true);
 using(var form=new Studio()){
 Func<string,object> field=name=>typeof(Studio).GetField(name,inst).GetValue(form);Action<string,object[]> call=(name,args)=>typeof(Studio).GetMethod(name,inst).Invoke(form,args);Exception failure=null;
 form.Shown+=async(o,e)=>{try{var panel=(Panel)field("panel");await WaitEditor(panel);var nums=(NumericUpDown[])field("nums");nums[10].Value=0;call("ToggleMainPlayback",new object[0]);await WaitUntil(()=>nums[10].Value>.5M,"Main playback did not advance");var view=(Studio.LayoutCanvas)field("mainCanvas");Check(view.Visible&&view.Frame!=null&&!view.Interactive,"Main moving preview missing or editable");call("ToggleMainPlayback",new object[0]);decimal paused=nums[10].Value;await Task.Delay(150);Check(field("mainPlayback")==null&&nums[10].Value==paused,"Main pause did not hold time");
 var timeline=(TrackBar)field("mainTimeline");timeline.Value=7000;call("SeekMainTimeline",new object[0]);await WaitEditor(panel);Check(nums[10].Value>2&&nums[10].Value<2.2M,"Main timeline seek incorrect");Check((string)field("file")=="","Playing/seeking reference imported it");call("Go",new object[]{false});Check((string)field("file")==""&&((Label)field("status")).Text.StartsWith("Open a clip"),"Reference MP4 guard lost");
 var sound=(Control)field("mainSound");var volume=sound.Controls.OfType<TrackBar>().Single();volume.Value=0;sound.Controls.OfType<Button>().Single().PerformClick();Check((int)typeof(Studio).GetField("previewVolume",stat).GetValue(null)==0&&!(bool)typeof(Studio).GetField("previewMuted",stat).GetValue(null),"Preview sound controls did not update session settings");sound.Controls.OfType<Button>().Single().PerformClick();
 call("OpenClip",new object[]{sample});await WaitEditor(panel);nums[11].Value=.2M;nums[12].Value=2.5M;nums[10].Value=0;call("ToggleMainPlayback",new object[0]);await WaitUntil(()=>nums[10].Value>.2M,"Imported main playback did not advance");var choices=(ComboBox)field("choice");choices.SelectedIndex=0;Check(field("mainPlayback")==null&&nums[11].Value==.2M&&nums[12].Value==2.5M&&(string)field("file")==sample,"Preset switch failed to stop playback/preserve trim");
 call("ToggleMainPlayback",new object[0]);var active=field("mainPlayback");form.Close();Check(((Task)active.GetType().GetField("Completion").GetValue(active)).Wait(5000),"Main close left decoder running");
 }catch(Exception ex){failure=ex;}finally{call("StopMainPlayback",new object[]{true});if(!form.IsDisposed)form.Close();}};Application.Run(form);if(failure!=null)throw failure;
 }
 Console.WriteLine("Main playback passed: reference/imported play, pause, seek, mute/volume, preset switch, trim/export guard and close cleanup.");
 }
 static void UnifiedWorkspace(){
 var factory=typeof(Studio).GetMethod("CreateWorkspace",stat);
 using(var form=(Form)factory.Invoke(null,null)){
 var type=form.GetType();Func<string,object> field=name=>type.GetField(name,inst).GetValue(form);Func<string,object[],object> call=(name,values)=>type.GetMethod(name,inst).Invoke(form,values);Exception failure=null;
 form.Shown+=async(o,e)=>{try{
 await WaitDesigner(form);Check(Application.OpenForms.Count==1&&form.Text.StartsWith("Vertical Studio / Editor"),"Startup did not open one editor workspace");
 Check(((ComboBox)field("presets")).SelectedIndex==1&&!((Control)field("quickSettingsButton")).Visible,"Simple startup or default built-in missing");
 Check(!((Control)field("inspectorPanel")).Visible&&!(bool)field("toolsExpanded")&&((Control)field("workflowHint")).Visible,"Default screen exposed advanced controls or hid the editing guide");
 using(var screenshot=new Bitmap(form.Width,form.Height)){form.DrawToBitmap(screenshot,new Rectangle(Point.Empty,form.Size));screenshot.Save(Path.Combine(root,"simple-workspace.png"));}
 string beforeView=(string)call("Snapshot",new object[0]);((Button)field("layoutToggle")).PerformClick();((Button)field("toolsToggle")).PerformClick();Check(((Control)field("inspectorPanel")).Visible&&(string)call("Snapshot",new object[0])==beforeView,"Editing view changed the preset or failed to reveal controls");
 var toolbar=(Panel)field("toolbar");foreach(string name in new[]{"Open clips","Export video (MP4)"})Check(toolbar.Controls.OfType<Button>().Any(b=>b.Text==name&&b.Visible),"Workspace action missing: "+name);
 var nav=(Dictionary<string,Button>)field("navigation");Check(new[]{"Clips","Editor","Highlights","Publishing"}.All(n=>nav[n].Visible),"Navigation section missing");
 Check(((Control)field("shell")).Left==132,"Editor covered the sidebar");
 var cards=(FlowLayoutPanel)field("presetCards");Check(cards.Controls.OfType<Button>().Count()>=2,"Visual preset cards missing");call("ToggleFavourite",new object[0]);Check(Studio.PresetFavourites.Load().Contains("builtin-1"),"Favourite not persisted");var filter=(ComboBox)field("presetFilter");filter.SelectedIndex=3;Check(cards.Controls.OfType<Button>().Count()==1,"Favourite filter failed");filter.SelectedIndex=0;var search=(TextBox)field("presetSearch");search.Text="no such preset";Check(cards.Controls.OfType<Button>().Count()==0,"Search failed");search.Text="";
 form.Size=form.MinimumSize;Application.DoEvents();Check(((Control)field("canvas")).Width>250,"Minimum window hides portrait");Check(toolbar.Controls.OfType<Button>().Where(b=>b.Visible).All(b=>toolbar.ClientRectangle.Contains(b.Bounds)),"Minimum window clips toolbar actions");form.ClientSize=new Size(1240,860);
 string selected=(string)call("Snapshot",new object[0]);await (Task)call("ImportClips",new object[]{new[]{input}});Check((string)field("clip")==input&&(string)call("Snapshot",new object[0])==selected,"Import replaced layout");
 ((CheckBox)field("gpu")).Checked=false;var trim=(NumericUpDown)field("trimIn");var end=(NumericUpDown)field("trimOut");trim.Value=.2M;end.Value=.8M;
 string navSnapshot=(string)call("Snapshot",new object[0]);await (Task)call("NavigateSection",new object[]{"Clips"});await (Task)call("NavigateSection",new object[]{"Highlights"});var highlights=(Form)field("highlightSection");Check(highlights!=null,((Label)field("message")).Text);Check(!highlights.TopLevel&&highlights.Visible,"Highlights opened a separate window");await (Task)call("NavigateSection",new object[]{"Editor"});await (Task)call("NavigateSection",new object[]{"Highlights"});Check(Object.ReferenceEquals(highlights,field("highlightSection")),"Highlight session was discarded");await (Task)call("NavigateSection",new object[]{"Publishing"});var publisher=(Form)field("publishSection");Check(publisher!=null,((Label)field("message")).Text);Check(!publisher.TopLevel&&publisher.Visible,"Publisher opened a separate window");publisher.GetType().GetField("busy",inst).SetValue(publisher,true);await (Task)call("NavigateSection",new object[]{"Editor"});Check((string)field("section")=="Publishing","Navigation escaped busy publication");publisher.GetType().GetField("busy",inst).SetValue(publisher,false);await (Task)call("NavigateSection",new object[]{"Editor"});Check((string)call("Snapshot",new object[0])==navSnapshot&&(string)field("clip")==input&&trim.Value==.2M&&end.Value==.8M,"Navigation changed editing session");
 publisher.Close();await (Task)call("NavigateSection",new object[]{"Publishing"});Check(!Object.ReferenceEquals(publisher,field("publishSection")),"Closed publisher session could not reopen");await (Task)call("NavigateSection",new object[]{"Editor"});
 float gx,gy;var snapped=Studio.LayoutCanvas.SnapPosition(new RectangleF(492,400,100,100),new RectangleF[0],10,out gx,out gy);Check(snapped.X==490&&gx==540,"Centre snapping failed");
 call("Add",new object[]{"Text"});Check(((Control)field("textProperties")).Visible&&!((Control)field("videoProperties")).Visible&&!((Control)field("preciseProperties")).Visible,"Inspector did not follow element type");call("Undo",new object[]{false});
 string reviewSnapshot=(string)call("Snapshot",new object[0]);((Button)field("layoutToggle")).PerformClick();var reviewCanvas=(Control)field("canvas");typeof(Control).GetMethod("OnKeyDown",inst).Invoke(reviewCanvas,new object[]{new KeyEventArgs(Keys.Delete)});Check((string)call("Snapshot",new object[0])==reviewSnapshot&&trim.Value==.2M&&end.Value==.8M&&(string)field("clip")==input,"Review toggle/keyboard changed layout, clip or trim");((Button)field("layoutToggle")).PerformClick();
 var gameName=(TextBox)field("gameName");string gameBefore=gameName.Text;gameName.Text="..";await (Task)call("ImportClips",new object[]{new[]{input,input}});Check(!((bool)field("busy"))&&((Label)field("message")).Text.StartsWith("Cannot start import"),"Invalid batch layout escaped error recovery");call("Undo",new object[]{false});Check(gameName.Text==gameBefore,"Invalid batch changed layout recovery");
 // Invalid imports preserve the valid source, frame and trim rather than leaving partial state.
 var frame=field("frame");await (Task)call("LoadClip",new object[]{Path.Combine(root,"missing-video.mp4")});Check((string)field("clip")==input&&Object.ReferenceEquals(frame,field("frame"))&&trim.Value==.2M&&end.Value==.8M,"Invalid import changed editor state");
 call("AddCropPreset",new object[]{"Rocket League boost meter"});((TextBox)field("presetName")).Text="Unified workspace fixture";Check(((Studio.CanvasPreset)field("model")).Name=="Unified workspace fixture","Preset name edit ignored; loading="+field("loading")+" busy="+field("busy"));Check((bool)call("SavePreset",new object[]{false}),"Workspace save failed");
 var model=(Studio.CanvasPreset)field("model");Check(((ComboBox)field("presets")).SelectedItem is Studio.CanvasPreset&&Studio.LayoutLibrary.Load(model.Id).Elements.Any(x=>x.Name.Contains("boost")),"Saved preset not selected in shared library");
 call("Export",new object[]{true});await WaitDesigner(form);Check(((PictureBox)field("exactPreview")).Visible&&Application.OpenForms.Cast<Form>().Count(f=>f.TopLevel)==1,"Exact preview opened separate window");
 call("AddCropPreset",new object[]{"Rocket League boost meter"});Check(!((PictureBox)field("exactPreview")).Visible,"Editing left stale exact preview visible");call("Undo",new object[]{false});
 call("Export",new object[]{false});await WaitDesigner(form);string output=(string)field("lastOutput");Check(File.Exists(output),"Unified export missing");string probe=Path.Combine(Path.GetDirectoryName(engine),"ffprobe.exe");double duration=Double.Parse(Run(probe,"-v error -show_entries format=duration -of csv=p=0 "+Q(output)),System.Globalization.CultureInfo.InvariantCulture);Check(Math.Abs(duration-.6)<.06,"Unified export ignored trim");
 // A custom batch uses the selected layout even for files with no known game name.
 await (Task)call("ImportClips",new object[]{new[]{input,input}});var jobs=(ListBox)field("batchJobs");Check(jobs.Items.Cast<string>().All(x=>x.StartsWith("Completed")),"Custom batch failed on unknown game");Check((string)field("clip")==input&&trim.Value==.2M&&end.Value==.8M,"Batch changed editing source/trim");((Button)field("batchStop")).PerformClick();
 var choices=(ComboBox)field("presets");choices.SelectedIndex=1;call("ChoosePreset",new object[0]);await WaitDesigner(form);
 Check((int)field("builtIn")==1,"Built-in selection ignored; loading="+field("loading")+" busy="+field("busy"));Check((string)call("Snapshot",new object[0])==(string)field("saved"),"Preset changed while loading. Saved: "+field("saved")+" Current: "+call("Snapshot",new object[0]));
 string rocket=Path.Combine(root,"RocketLeague-batch.mp4");File.Copy(input,rocket,true);
 await (Task)call("ImportClips",new object[]{new[]{rocket,input}});Check(jobs.Items[0].ToString().StartsWith("Completed")&&jobs.Items[1].ToString().Contains("Unknown game"),"Built-in batch lost game detection: "+String.Join(" | ",jobs.Items.Cast<string>()));((Button)field("batchStop")).PerformClick();
 Task pending=(Task)call("ImportClips",new object[]{new[]{rocket,rocket}});((Button)field("batchStop")).PerformClick();await pending;Check(jobs.Items[0].ToString().StartsWith("Completed")&&jobs.Items[1].ToString().StartsWith("Not started"),"Stop after current clip did not preserve current export");((Button)field("batchStop")).PerformClick();
 using(var screenshot=new Bitmap(form.Width,form.Height)){form.DrawToBitmap(screenshot,new Rectangle(Point.Empty,form.Size));screenshot.Save(Path.Combine(root,"unified-workspace.png"));}
 Check(Application.OpenForms.Cast<Form>().Count(f=>f.TopLevel)==1&&trim.Value==.2M&&end.Value==.8M,"Unified workflow opened a second editor or changed trim");
 }catch(Exception ex){Console.WriteLine(ex.ToString());failure=ex;}finally{type.GetField("busy",inst).SetValue(form,false);type.GetField("saved",inst).SetValue(form,call("Snapshot",new object[0]));form.Close();}};
 Application.Run(form);if(failure!=null)throw failure;
 }
 Console.WriteLine("Unified workspace passed: single-window startup, controls, sizing, import recovery, save, inline exact preview, trimmed export, batch routing/cancellation and preserved editing state.");
 }
 [STAThread] static void Main(string[] args){
 typeof(Studio).GetField("gameProcessRunning",stat).SetValue(null,new Func<string,bool>(name=>false));
 typeof(Studio).GetField("previewMuted",stat).SetValue(null,true);
 root=Path.Combine(args[0],"Layouts");Directory.CreateDirectory(root);engine=args[1];typeof(Studio).GetField("home",stat).SetValue(null,root);Social.Home=root;Social.Storage=Path.Combine(root,"Accounts");typeof(Publish).GetField("db",stat).SetValue(null,Path.Combine(root,"Posts"));File.WriteAllText(Path.Combine(root,"Folders.json"),new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(new{Clips=Path.Combine(root,"Clips"),Exports=Path.Combine(root,"Exports")}));
 string imagePath=Path.Combine(root,"source.png");using(var image=new Bitmap(1920,1080)){using(var g=Graphics.FromImage(image)){g.Clear(Color.Red);g.FillRectangle(Brushes.Lime,960,0,960,1080);}image.Save(imagePath);}
 input=Path.Combine(root,"source.mp4");Run(engine,"-nostdin -loglevel error -loop 1 -framerate 30 -i "+Q(imagePath)+" -t 1 -c:v libx264 -preset ultrafast -pix_fmt yuv420p "+Q(input));
 if(args.Length>2){Directory.CreateDirectory(Path.Combine(root,"Exports"));Application.EnableVisualStyles();if(args[2]=="workspace"){DesignerReferences();UnifiedWorkspace();}else if(args[2]=="playback"){HudCrops();Playback();AudioPlayback();MainPlayback();}else DesignerReferences();return;}
 var preset=Fixture();StorageAndRendering(preset);Queue(preset);Application.EnableVisualStyles();UI(preset);BuiltInLibrary();MainEditor(preset);DesignerReferences();HudCrops();Playback();AudioPlayback();MainPlayback();UnifiedWorkspace();
 }
}
