using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.Diagnostics;
using System.Globalization;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Web.Script.Serialization;

partial class Studio {
 static LayoutDesigner CreateWorkspace(){
 var editor=new LayoutDesigner(LayoutLibrary.FromLegacy(1,Read(1)),"",game=>{using(var controls=new Studio())return controls.EditQuickSettings(game);},1);editor.SetupSimpleUI();return editor;
 }
 LayoutPlayback mainPlayback;readonly Timer mainPlaybackTimer=new Timer{Interval=33};
 readonly LayoutCanvas mainCanvas=new LayoutCanvas{Interactive=false,Visible=false};
 readonly Panel mainPlaybackPanel=new Panel();readonly PreviewSoundControls mainSound=new PreviewSoundControls();
 readonly TrackBar mainTimeline=new TrackBar{Minimum=0,Maximum=10000,TickStyle=TickStyle.None,AutoSize=false,AccessibleName="Preview timeline"};
 readonly Label mainTime=new Label{TextAlign=ContentAlignment.MiddleRight};Button mainPlay;bool mainScrubbing;
 string mainReference="",mainReferenceGame="";double mainReferenceLength;
 string MainPreviewSource {get{return file!=""?file:mainReference;}}
 double MainPreviewLength {get{return file!=""?length:mainReferenceLength;}}
 void SetupMainPlayback(){
 mainPlaybackPanel.SetBounds(20,295,454,102);panel.Controls.Add(mainPlaybackPanel);
 mainPlay=new Button{Text="Play",Bounds=new Rectangle(0,0,80,32),FlatStyle=FlatStyle.Flat,BackColor=Color.FromArgb(47,56,70),ForeColor=Color.White};mainPlaybackPanel.Controls.Add(mainPlay);mainPlay.Click+=(o,e)=>ToggleMainPlayback();
 mainSound.Location=new Point(88,0);mainPlaybackPanel.Controls.Add(mainSound);mainSound.Apply=(v,m)=>{if(mainPlayback!=null)mainPlayback.SetVolume(v,m);};
 mainTimeline.SetBounds(0,45,330,30);mainPlaybackPanel.Controls.Add(mainTimeline);mainTime.SetBounds(335,45,119,30);mainPlaybackPanel.Controls.Add(mainTime);
 mainTimeline.MouseDown+=(o,e)=>{if(!panel.Enabled)return;StopMainPlayback(false);mainScrubbing=true;};mainTimeline.Scroll+=(o,e)=>SeekMainTimeline();mainTimeline.MouseUp+=(o,e)=>{mainScrubbing=false;SeekMainTimeline();};
 mainCanvas.Bounds=pic.Bounds;Controls.Add(mainCanvas);mainPlaybackTimer.Tick+=(o,e)=>MainPlaybackTick();nums[10].Enter+=(o,e)=>StopMainPlayback(false);nums[10].ValueChanged+=(o,e)=>UpdateMainTimeline();UpdateMainTimeline();
 }
 void UpdateMainTimeline(){if(mainPlay==null)return;double duration=MainPreviewLength,at=(double)nums[10].Value;mainPlay.Enabled=mainTimeline.Enabled=MainPreviewSource!=""&&duration>0;mainTimeline.Value=duration>0?Math.Max(0,Math.Min(10000,(int)Math.Round(at/duration*10000))):0;mainTime.Text=TimeSpan.FromSeconds(Math.Max(0,at)).ToString(@"m\:ss")+" / "+TimeSpan.FromSeconds(Math.Max(0,duration)).ToString(@"m\:ss");}
 void StopMainPlayback(bool clear){mainPlaybackTimer.Stop();if(mainPlayback!=null){mainPlayback.Dispose();mainPlayback=null;}if(mainPlay!=null)mainPlay.Text="Play";if(clear){mainCanvas.Visible=false;if(mainCanvas.Frame!=null){mainCanvas.Frame.Dispose();mainCanvas.Frame=null;}}}
 void ToggleMainPlayback(){if(!panel.Enabled)return;if(mainPlayback!=null){StopMainPlayback(false);status.Text="Paused. Use the timeline to seek.";return;}if(MainPreviewSource==""){status.Text="Choose a reference preset or open a clip to play.";return;}
 try{double at=(double)nums[10].Value;if(at>=MainPreviewLength-.05){at=0;nums[10].Value=0;}mainCanvas.Model=SelectedCustom==null?LayoutLibrary.FromLegacy(choice.SelectedIndex,Values()):LayoutLibrary.Copy(SelectedCustom);mainCanvas.Selected=-1;mainPlayback=new LayoutPlayback(MainPreviewSource,at);mainCanvas.Visible=true;mainCanvas.BringToFront();mainPlay.Text="Pause";mainPlaybackTimer.Start();status.Text=(file==""?"Playing reference preview with audio. ":"Playing clip with audio. ")+"Refresh preview checks the exact layout.";}catch(Exception ex){StopMainPlayback(false);status.Text="Playback unavailable. "+ex.Message;}}
 void MainPlaybackTick(){if(mainPlayback==null)return;double at;bool done;string error;var image=mainPlayback.Take(out at,out done,out error);if(image!=null){if(mainCanvas.Frame!=null)mainCanvas.Frame.Dispose();mainCanvas.Frame=image;nums[10].Value=(decimal)Math.Min(Math.Max(0,MainPreviewLength-.001),at);mainCanvas.Invalidate();}if(mainPlayback.AudioStatus!="")status.Text=mainPlayback.AudioStatus+" Video preview continues.";if(done){StopMainPlayback(false);if(error=="")nums[10].Value=(decimal)Math.Min(MainPreviewLength,(double)nums[10].Maximum);status.Text=error!=""?error:"End of preview. Press Play to replay.";}}
 async void SeekMainTimeline(){if(!panel.Enabled)return;StopMainPlayback(false);nums[10].Value=(decimal)(mainTimeline.Value/10000.0*Math.Max(0,MainPreviewLength-.05));if(mainScrubbing||MainPreviewSource=="")return;panel.Enabled=false;AllowDrop=false;string source=MainPreviewSource;double at=(double)nums[10].Value;
 try{var layout=SelectedCustom==null?LayoutLibrary.FromLegacy(choice.SelectedIndex,Values()):LayoutLibrary.Copy(SelectedCustom);var image=await ReadPreviewBitmap(source,at);if(mainCanvas.Frame!=null)mainCanvas.Frame.Dispose();mainCanvas.Frame=image;mainCanvas.Model=layout;mainCanvas.Visible=true;mainCanvas.BringToFront();mainCanvas.Invalidate();status.Text=file==""?"Paused reference. Open a clip to export; Refresh preview checks exact rendering.":"Paused preview. Refresh preview checks exact rendering.";}catch(Exception ex){status.Text=ex.Message;}finally{panel.Enabled=true;AllowDrop=true;UpdateMainTimeline();}}
 static async Task<Bitmap> ReadPreviewBitmap(string path,double at){return await Task.Run(()=>{string temp=Path.Combine(Path.GetTempPath(),Guid.NewGuid().ToString("N")+".png");try{using(var process=Run("ffmpeg7","-nostdin -loglevel error -ss "+at.ToString("0.###",CultureInfo.InvariantCulture)+" -i "+Q(path)+" -vf scale=960:540 -frames:v 1 "+Q(temp))){var err=process.StandardError.ReadToEndAsync();process.StandardOutput.ReadToEnd();process.WaitForExit();if(process.ExitCode!=0||!File.Exists(temp))throw new IOException("Cannot preview this frame. "+err.Result);}using(var loaded=Image.FromFile(temp))return new Bitmap(loaded);}finally{if(File.Exists(temp))File.Delete(temp);}});}
 CanvasPreset SelectedCustom {get{return choice.SelectedItem as CanvasPreset;}}
 Label customSummary;
 Button savePresetButton,resetPresetButton;
 bool refreshingPresets;
 void RefreshPresetChoices(string preferredId){
 string previousId=SelectedCustom==null?null:SelectedCustom.Id;int previousIndex=choice.SelectedIndex;
 try{
 var savedPresets=LayoutLibrary.List();string id=preferredId??previousId;
 refreshingPresets=true;choice.Items.Clear();choice.Items.AddRange(new[]{"Valorant - Square (178%)","Rocket League w/ Boost (222%)"});
 foreach(var preset in savedPresets)choice.Items.Add(preset);
 var selected=savedPresets.FirstOrDefault(p=>p.Id==id);
 if(selected!=null)choice.SelectedItem=selected;else choice.SelectedIndex=previousIndex==0?0:1;
 refreshingPresets=false;
 if(SelectedCustom!=null||previousId!=null||choice.SelectedIndex!=previousIndex)LoadLayout();
 }catch(Exception ex){refreshingPresets=false;status.Text="Cannot refresh saved layouts. "+ex.Message;}
 }
 void OpenDesigner(){
 StopMainPlayback(false);
 string id=SelectedCustom==null?null:SelectedCustom.Id;
 var starting=id==null?LayoutLibrary.FromLegacy(choice.SelectedIndex,Values()):LayoutLibrary.Load(id);
 using(var designer=new LayoutDesigner(starting,file,new Func<int,CanvasPreset>(EditQuickSettings),id==null?choice.SelectedIndex:-1)){
 designer.ShowDialog(this);mainSound.Sync();RefreshPresetChoices(designer.SavedPresetId??id);
 }
 GoStill();
 }
 CanvasPreset EditQuickSettings(int game){
 object previous=choice.SelectedItem;choice.SelectedIndex=game;LoadLayout();int[] before=Values();bool accepted=false;
 var controls=panel.Controls.Cast<Control>().Where(c=>c.Top>=140&&c.Top<435&&c!=gpuBox&&c!=customSummary&&c!=mainPlaybackPanel).ToArray();
 var positions=controls.ToDictionary(c=>c,c=>c.Location);
 using(var dialog=new Form{Text="Quick preset settings / "+(game==0?"Valorant":"Rocket League"),ClientSize=new Size(490,365),StartPosition=FormStartPosition.CenterParent,BackColor=BackColor,ForeColor=ForeColor,Font=Font,FormBorderStyle=FormBorderStyle.FixedDialog,MaximizeBox=false,MinimizeBox=false}){
 try{
 foreach(var control in controls){dialog.Controls.Add(control);control.Top=positions[control].Y-132;control.Visible=control==simpleHint?game==1:game==0||positions[control].Y<240;}
 var save=new Button{Text="Save",Bounds=new Rectangle(20,315,135,34)};
 var reset=new Button{Text="Reset defaults",Bounds=new Rectangle(170,315,135,34)};
 var cancel=new Button{Text="Cancel",Bounds=new Rectangle(320,315,135,34),DialogResult=DialogResult.Cancel};
 save.Click+=(o,e)=>{try{Save();accepted=true;dialog.DialogResult=DialogResult.OK;}catch(Exception ex){MessageBox.Show(dialog,ex.Message,"Cannot save quick preset");}};
 reset.Click+=(o,e)=>{var defaults=Default(game);for(int i=0;i<10;i++)nums[i].Value=defaults[i];detect.Checked=defaults[10]==1;};
 dialog.Controls.AddRange(new Control[]{save,reset,cancel});dialog.CancelButton=cancel;dialog.ShowDialog();
 }finally{
 foreach(var control in controls){panel.Controls.Add(control);control.Location=positions[control];}
 if(!accepted){for(int i=0;i<10;i++)nums[i].Value=before[i];detect.Checked=before[10]==1;}
 choice.SelectedItem=previous;LoadLayout();
 }
 }
 return accepted?LayoutLibrary.FromLegacy(game,Read(game)):null;
 }
 static string CustomReferenceClip(string game){
 string dir=Path.Combine(home,"Source Clips");if(!Directory.Exists(dir))return null;
 var rule=new List<GameRule>{new GameRule{Game=game}};
 return Directory.GetFiles(dir,"*",SearchOption.AllDirectories).Where(f=>new[]{".mp4",".mov",".mkv",".webm"}.Contains(Path.GetExtension(f).ToLowerInvariant())&&LayoutLibrary.Match(f,rule)!=null).OrderBy(f=>f,StringComparer.OrdinalIgnoreCase).FirstOrDefault();
 }
 // Reflection member order can change after GC on .NET Framework. It is not editing state.
 public static class SnapshotJson {
  static object Ordered(object value){
   var map=value as IDictionary<string,object>;
   if(map!=null){var result=new SortedDictionary<string,object>(StringComparer.Ordinal);foreach(var pair in map)result[pair.Key]=Ordered(pair.Value);return result;}
   var list=value as System.Collections.IList;
   return list==null?value:list.Cast<object>().Select(Ordered).ToArray();
  }
  public static string Normalize(string json){var serializer=new JavaScriptSerializer{MaxJsonLength=2097152};return serializer.Serialize(Ordered(serializer.DeserializeObject(json)));}
  public static string Encode(object value){return Normalize(new JavaScriptSerializer{MaxJsonLength=2097152}.Serialize(value));}
  public static bool Equivalent(string left,string right){
   if(left==right)return true;if(String.IsNullOrEmpty(left)||String.IsNullOrEmpty(right))return false;
   try{return Normalize(left)==Normalize(right);}catch(ArgumentException){return false;}catch(InvalidOperationException){return false;}
  }
 }
 public class LayoutElement {
 public string Id=Guid.NewGuid().ToString("N"),Name="Gameplay",Kind="Video",Text="Your text",Asset="";
 public string Promotion="";
 public int X=0,Y=420,Width=1080,Height=1080,CropX=420,CropY=0,CropWidth=1080,CropHeight=1080;
 public int Blur,Darkness,FontSize=72,Color=System.Drawing.Color.White.ToArgb();
 public bool Visible=true,Locked,Fit,AutoFeed;
 public override string ToString(){return (Visible?"":"[Hidden] ")+(Locked?"[Locked] ":"")+Name;}
 }
 public class CanvasPreset {
 public int Version=1;
 public string Id=Guid.NewGuid().ToString("N"),Name="My layout",Game="Custom game";
 public List<LayoutElement> Elements=new List<LayoutElement>();
 public override string ToString(){return Name+"  /  "+Game;}
 public void Validate(){
 if(Version!=1)throw new IOException("This preset uses a newer layout format.");
 LayoutLibrary.CheckId(Id);LayoutLibrary.CheckName(Name);LayoutLibrary.CheckGame(Game);
 if(Elements==null||Elements.Count>12)throw new IOException("Use up to 12 elements per layout.");
 var ids=new HashSet<string>();
 foreach(var e in Elements){
 if(e==null)throw new IOException("A layout element is missing.");LayoutLibrary.CheckId(e.Id);
 if(!ids.Add(e.Id)||String.IsNullOrWhiteSpace(e.Name)||e.Name.Length>60||!new[]{"Video","Text","Image"}.Contains(e.Kind))throw new IOException("Invalid element name or type.");
 if(e.Width<16||e.Height<16||e.X<0||e.Y<0||e.X+e.Width>1080||e.Y+e.Height>1920)throw new IOException("Keep every element inside the portrait canvas.");
 if(e.CropX<0||e.CropY<0||e.CropWidth<2||e.CropHeight<2||e.CropX+e.CropWidth>1920||e.CropY+e.CropHeight>1080)throw new IOException("Keep the crop inside the source frame.");
 if(e.Blur<0||e.Blur>50||e.Darkness<0||e.Darkness>90||e.FontSize<12||e.FontSize>300||e.Text==null||e.Text.Length>1000)throw new IOException("An element setting is outside its allowed range.");
 if(e.AutoFeed&&(e.Kind!="Video"||e.Fit))throw new IOException("Automatic kill-feed detection requires a video crop with Fit turned off.");
 if(!String.IsNullOrEmpty(e.Promotion)){if(e.Kind!="Text"||!new[]{"Twitch banner","Twitch tag"}.Contains(e.Promotion))throw new IOException("Unknown promotion overlay.");LayoutLibrary.TwitchChannel(e.Text);}
 if(e.Kind=="Image")LayoutLibrary.AssetPath(e.Asset);
 }
 }
 }
 public class GameRule {public string Game="",PresetId="";public override string ToString(){return Game;}}
 public static class LayoutLibrary {
 public static string Root {get{return Path.Combine(home,"Layouts");}}
 public static string RulesFile {get{return Path.Combine(Root,"AutoExport.json");}}
 public static T Copy<T>(T value){return new JavaScriptSerializer().Deserialize<T>(new JavaScriptSerializer().Serialize(value));}
 public static void CheckId(string id){Guid parsed;if(id==null||id.Length!=32||!Guid.TryParseExact(id,"N",out parsed))throw new IOException("Invalid preset or element ID.");}
 public static void CheckName(string name){if(String.IsNullOrWhiteSpace(name)||name.Trim()!=name||name.Length>60)throw new IOException("Use a name of 1 to 60 characters without surrounding spaces.");}
 public static void CheckGame(string game){CheckName(game);if(game.IndexOfAny(Path.GetInvalidFileNameChars())>=0||game.EndsWith(".")||Key(game).Length<2||System.Text.RegularExpressions.Regex.IsMatch(game,@"(?i)^(CON|PRN|AUX|NUL|COM[1-9]|LPT[1-9])(?:\.|$)"))throw new IOException("Use a game name that can also be a Windows folder name.");}
 public static string Key(string name){return System.Text.RegularExpressions.Regex.Replace((name??"").ToLowerInvariant(),"[^a-z0-9]","");}
 static string FileFor(string id){CheckId(id);return Path.Combine(Root,"Preset-"+id+".json");}
 public static string AssetPath(string asset){if(asset==null||Path.GetFileName(asset)!=asset||!asset.EndsWith(".png",StringComparison.OrdinalIgnoreCase))throw new IOException("Invalid local image reference.");CheckId(Path.GetFileNameWithoutExtension(asset));return Path.Combine(Root,"Images",asset);}
 static void Atomic(string path,object value){Directory.CreateDirectory(Path.GetDirectoryName(path));string temp=path+"."+Guid.NewGuid().ToString("N")+".tmp";try{File.WriteAllText(temp,new JavaScriptSerializer().Serialize(value),Encoding.UTF8);if(File.Exists(path))File.Replace(temp,path,null);else File.Move(temp,path);}finally{if(File.Exists(temp))File.Delete(temp);}}
 public static CanvasPreset Load(string id){var preset=new JavaScriptSerializer().Deserialize<CanvasPreset>(File.ReadAllText(FileFor(id)));if(preset==null||preset.Id!=id)throw new IOException("Preset ID does not match its file.");preset.Validate();return preset;}
 public static List<CanvasPreset> List(){
 var result=new List<CanvasPreset>();if(!Directory.Exists(Root))return result;
 foreach(string file in Directory.GetFiles(Root,"Preset-*.json"))result.Add(Load(Path.GetFileNameWithoutExtension(file).Substring(7)));
 return result.OrderBy(p=>p.Game).ThenBy(p=>p.Name).ToList();
 }
 public static void Save(CanvasPreset preset){preset.Validate();if(List().Any(p=>p.Id!=preset.Id&&String.Equals(p.Name,preset.Name,StringComparison.OrdinalIgnoreCase)))throw new IOException("That preset name already exists. Choose another name or open it to edit.");Atomic(FileFor(preset.Id),preset);}
 public static void Delete(string id){if(Rules().Any(r=>r.PresetId==id))throw new IOException("Remove this preset's Auto Export assignment before deleting it.");File.Delete(FileFor(id));}
 public static List<GameRule> Rules(){
 if(!File.Exists(RulesFile))return new List<GameRule>();var rules=new JavaScriptSerializer().Deserialize<List<GameRule>>(File.ReadAllText(RulesFile));if(rules==null)throw new IOException("Cannot read custom Auto Export assignments.");
 var names=new HashSet<string>();foreach(var rule in rules){if(rule==null)throw new IOException("Invalid game assignment.");CheckGame(rule.Game);CheckId(rule.PresetId);if(!names.Add(Key(rule.Game)))throw new IOException("A game has more than one Auto Export assignment.");Load(rule.PresetId);}
 return rules;
 }
 public static void SaveRules(List<GameRule> rules){
 var names=new HashSet<string>();foreach(var rule in rules){CheckGame(rule.Game);Load(rule.PresetId);if(!names.Add(Key(rule.Game)))throw new IOException("Choose one preset for each game.");}
 using(var guard=new System.Threading.Mutex(false,@"Local\heyjesseVerticalStudioAutoExport")){
 bool held=false;try{try{held=guard.WaitOne(0);}catch(System.Threading.AbandonedMutexException){held=true;}if(!held)throw new IOException("Choose Quit after this clip in Auto Export, then save assignments and restart it.");Atomic(RulesFile,rules);}finally{if(held)guard.ReleaseMutex();}}
 }
 public static GameRule Match(string path,List<GameRule> rules){
 foreach(string component in path.Split('\\','/').Reverse()){
 string key=Key(component);var matches=rules.Where(r=>key.Contains(Key(r.Game))).OrderByDescending(r=>Key(r.Game).Length).ToArray();
 if(matches.Length>0)return matches[0];
 }return null;
 }
 public static string ImportImage(string path){using(var image=Image.FromFile(path)){if(image.Width>8192||image.Height>8192)throw new IOException("Choose an image no larger than 8192 pixels on either side.");string asset=Guid.NewGuid().ToString("N")+".png",target=AssetPath(asset);Directory.CreateDirectory(Path.GetDirectoryName(target));image.Save(target,System.Drawing.Imaging.ImageFormat.Png);return asset;}}
 public static CanvasPreset Starter(string name){
 var preset=new CanvasPreset{Name=name};
 if(name=="Blank")return preset;
 preset.Elements.Add(new LayoutElement{Name="Background",X=0,Y=0,Width=1080,Height=1920,CropX=0,CropY=0,CropWidth=1920,CropHeight=1080,Blur=20,Darkness=20,Locked=true});
 preset.Elements.Add(new LayoutElement());
 if(name=="Facecam + gameplay"){
 preset.Elements[1].Y=600;preset.Elements[1].Height=1320;
 preset.Elements.Add(new LayoutElement{Name="Facecam",X=210,Y=40,Width=660,Height=500,CropX=0,CropY=0,CropWidth=480,CropHeight=360});
 }return preset;
 }
 public static CanvasPreset FromLegacy(int game,int[] values){
 var p=Starter(game==0?"Valorant copy":"Rocket League copy");p.Game=game==0?"Valorant":"Rocket League";
 p.Elements[0].Blur=Math.Min(50,values[1]);p.Elements[0].Darkness=values[2];
 var main=p.Elements[1];int scaledWidth=values[0]==222?2400:values[0]==178?1920:2*(int)Math.Round(5.4*values[0]);
 double scale=scaledWidth/1920.0;int height=Math.Min(1920,(int)Math.Round(1080*scale));main.Y=(1920-height)/2;main.Height=height;main.CropWidth=Math.Min(1920,(int)Math.Round(1080/scale));main.CropX=(1920-main.CropWidth)/2;main.CropHeight=Math.Min(1080,(int)Math.Round(height/scale));main.CropY=(1080-main.CropHeight)/2;
 if(game==1)p.Elements.Add(CropPreset("Rocket League boost meter"));
 if(game==0){int heightHud=2*(int)Math.Round(values[7]*values[6]/(2.0*values[5]));p.Elements.Add(new LayoutElement{Name="Valorant kill feed",AutoFeed=values[10]>0,X=values[8]-values[7]/2,Y=values[9]-heightHud/2,Width=values[7],Height=heightHud,CropX=values[3],CropY=values[4],CropWidth=values[5],CropHeight=values[6]});}
 return p;
 }
 public static LayoutElement CropPreset(string name){
 if(name=="Valorant automatic kill feed")return new LayoutElement{Name=name,AutoFeed=true,X=586,Y=231,Width=490,Height=166,CropX=1320,CropY=92,CropWidth=592,CropHeight=200};
 if(name=="Rocket League boost meter")return new LayoutElement{Name=name,X=764,Y=1540,Width=256,Height=256,CropX=1576,CropY=778,CropWidth=228,CropHeight=228};
 throw new IOException("Unknown crop preset.");
 }
 public static string TwitchChannel(string value){
 string channel=(value??"").Trim();Uri uri;if(channel.IndexOf("://",StringComparison.Ordinal)>=0){if(!Uri.TryCreate(channel,UriKind.Absolute,out uri)||(uri.Scheme!="https"&&uri.Scheme!="http")||!(uri.Host.Equals("twitch.tv",StringComparison.OrdinalIgnoreCase)||uri.Host.Equals("www.twitch.tv",StringComparison.OrdinalIgnoreCase))||uri.Query!=""||uri.Fragment!=""||uri.UserInfo!="")throw new IOException("Enter your Twitch channel name or its twitch.tv channel URL.");channel=uri.AbsolutePath.Trim('/');}else if(channel.StartsWith("twitch.tv/",StringComparison.OrdinalIgnoreCase))channel=channel.Substring(10).TrimEnd('/');
 channel=channel.TrimStart('@');if(!System.Text.RegularExpressions.Regex.IsMatch(channel,@"\A[A-Za-z0-9_]{1,25}\z"))throw new IOException("Enter a Twitch channel name using up to 25 letters, numbers or underscores.");return channel;
 }
 public static LayoutElement TwitchOverlay(string style,string channel){if(style!="Twitch banner"&&style!="Twitch tag")throw new IOException("Choose a Twitch overlay style.");return new LayoutElement{Kind="Text",Name=style,Promotion=style,Text=TwitchChannel(channel),X=90,Y=130,Width=820,Height=style=="Twitch banner"?160:96,FontSize=48};}
 public static string Output(string folder,string input,CanvasPreset preset,string game){
 CheckGame(game);string dir=Path.Combine(folder,game);Directory.CreateDirectory(dir);
 string safe=new string(preset.Name.Select(c=>Path.GetInvalidFileNameChars().Contains(c)?'_':c).ToArray()).TrimEnd(' ','.');
 string stem=Path.Combine(dir,game+" - "+File.GetLastWriteTime(input).ToString("yyyy-MM-dd HH.mm.ss")+" - "+safe),path=stem+".mp4";
 for(int i=2;File.Exists(path)||Directory.Exists(path);i++)path=stem+" ("+i+").mp4";return path;
 }
 }
 static Bitmap LayoutText(LayoutElement element){
 if(!String.IsNullOrEmpty(element.Promotion))return TwitchGraphic(element);
 var image=new Bitmap(element.Width,element.Height,System.Drawing.Imaging.PixelFormat.Format32bppArgb);
 using(var g=Graphics.FromImage(image))using(var font=new Font("Segoe UI",element.FontSize,FontStyle.Bold,GraphicsUnit.Pixel))using(var ink=new SolidBrush(Color.FromArgb(element.Color))){
 g.Clear(Color.Transparent);g.TextRenderingHint=System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;g.DrawString(element.Text,font,ink,new RectangleF(4,4,element.Width-8,element.Height-8));
 }return image;
 }
 static Bitmap TwitchGraphic(LayoutElement element){
 var image=new Bitmap(element.Width,element.Height,System.Drawing.Imaging.PixelFormat.Format32bppArgb);
 using(var g=Graphics.FromImage(image))using(var background=new SolidBrush(Color.FromArgb(235,25,18,39)))using(var purple=new SolidBrush(Color.FromArgb(145,70,255)))using(var ink=new SolidBrush(Color.FromArgb(element.Color)))using(var format=new StringFormat{LineAlignment=StringAlignment.Center,Trimming=StringTrimming.EllipsisCharacter,FormatFlags=StringFormatFlags.NoWrap}){
 g.Clear(Color.Transparent);g.TextRenderingHint=System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;g.FillRectangle(background,0,0,image.Width,image.Height);g.FillRectangle(purple,0,0,Math.Max(4,image.Width*.014f),image.Height);
 bool banner=element.Promotion=="Twitch banner";float pad=Math.Max(4,image.Width*.04f),width=Math.Max(1,image.Width-pad*2),top=banner?image.Height*.40f:0,height=banner?image.Height*.53f:image.Height;
 if(banner)using(var title=new Font("Segoe UI",Math.Max(6,Math.Min(28,image.Height*.20f)),FontStyle.Bold,GraphicsUnit.Pixel))g.DrawString("FOLLOW ON TWITCH",title,Brushes.White,new RectangleF(pad,0,width,image.Height*.4f),format);
 string channel;try{channel=LayoutLibrary.TwitchChannel(element.Text);}catch{channel="your_channel";}
 string text="twitch.tv/"+channel;float size=Math.Max(4,Math.Min(element.FontSize,height*.8f));while(size>4){using(var measure=new Font("Segoe UI",size,FontStyle.Bold,GraphicsUnit.Pixel))if(g.MeasureString(text,measure).Width<=width)break;size-=1;}
 using(var font=new Font("Segoe UI",size,FontStyle.Bold,GraphicsUnit.Pixel))g.DrawString(text,font,ink,new RectangleF(pad,top,width,height),format);
 }return image;
 }
 static int Even(int value){return Math.Max(2,value/2*2);}
 static string RenderLayout(string input,CanvasPreset preset,double start,double duration,string destination,bool still,bool gpu,Action<int> progress){
 preset.Validate();EnsureTools();if(start<0||duration<=0||Double.IsNaN(duration)||Double.IsInfinity(duration))throw new IOException("Choose a valid clip range.");
 var layers=preset.Elements.Where(e=>e.Visible).ToArray();var videos=layers.Where(e=>e.Kind=="Video").ToArray();int feedCount=videos.Count(e=>e.AutoFeed),scanned=0;
 var tempFiles=new List<string>();string scratch=Path.Combine(Path.GetDirectoryName(destination),Guid.NewGuid().ToString("N")+Path.GetExtension(destination));
 try{
 var args=new StringBuilder(Input(input,start,still?0:duration));var graph=new StringBuilder();
 graph.Append("color=c=black:s=1080x1920:r=60:d="+(still?1:duration).ToString("0.######",CultureInfo.InvariantCulture)+"[base];");
 if(videos.Length>0){graph.Append("[0:v]fps=60:start_time=0,scale=1920:1080,setsar=1");if(still)graph.Append(",trim=end_frame=1,setpts=PTS-STARTPTS");if(videos.Length>1)graph.Append(",split="+videos.Length);for(int v=0;v<videos.Length;v++)graph.Append("[video"+v+"]");graph.Append(';');}
 int videoIndex=0,imageIndex=1;string composite="base";
 for(int i=0;i<layers.Length;i++){
 var layer=layers[i];int w=Even(layer.Width),h=Even(layer.Height);string label="layer"+i,commands=null;
 if(layer.Kind=="Video"){
 graph.Append("[video"+(videoIndex++)+"]crop="+Even(layer.CropWidth)+":"+Even(layer.CropHeight)+":"+(layer.CropX/2*2)+":"+(layer.CropY/2*2));
 graph.Append(",scale="+w+":"+h+(layer.AutoFeed?":flags=lanczos":":force_original_aspect_ratio="+(layer.Fit?"decrease":"increase")+":flags=lanczos"));
 if(!layer.AutoFeed)graph.Append(layer.Fit?",pad="+w+":"+h+":(ow-iw)/2:(oh-ih)/2:color=black":",crop="+w+":"+h);
 if(layer.Blur>0)graph.Append(",gblur=sigma="+layer.Blur+":steps=2");
 graph.Append(",setsar=1,format=rgba");
 if(layer.Darkness>0){string level=(1-layer.Darkness/100.0).ToString("0.00",CultureInfo.InvariantCulture);graph.Append(",colorchannelmixer=rr="+level+":gg="+level+":bb="+level);}
 if(layer.AutoFeed){
 string mask=Path.Combine(Path.GetTempPath(),Guid.NewGuid().ToString("N")+".gray");commands=mask+".cmds";tempFiles.Add(mask);tempFiles.Add(commands);
 var settings=new int[11];settings[5]=Even(layer.CropWidth);settings[6]=Even(layer.CropHeight);settings[7]=w;settings[9]=layer.Y+h/2;
 string scan="fps=60:start_time=0,scale=1920:1080:flags=lanczos,setsar=1,crop="+Even(layer.CropWidth)+":"+Even(layer.CropHeight)+":"+(layer.CropX/2*2)+":"+(layer.CropY/2*2);
 Feed(Input(input,start,still?0:duration),scan,mask,still,p=>progress((scanned*28+p)/feedCount),duration,settings,h,"crop"+i);scanned++;
 args.Append("-f rawvideo -pixel_format gray -video_size 148x50 -framerate 60 -i "+Q(mask)+" ");
 graph.Append("[raw"+i+"];["+(imageIndex++)+":v]scale="+w+":"+h+":flags=bilinear,format=gray[alpha"+i+"];[raw"+i+"][alpha"+i+"]alphamerge["+label+"];");
 }else graph.Append("["+label+"];");
 }else{
 string imagePath;
 if(layer.Kind=="Text"){imagePath=Path.Combine(Path.GetTempPath(),Guid.NewGuid().ToString("N")+".png");tempFiles.Add(imagePath);using(var bitmap=LayoutText(layer))bitmap.Save(imagePath,System.Drawing.Imaging.ImageFormat.Png);}
 else{imagePath=LayoutLibrary.AssetPath(layer.Asset);if(!File.Exists(imagePath))throw new IOException("Image missing for "+layer.Name+". Replace it in the designer.");}
 args.Append("-loop 1 -framerate 60 -i "+Q(imagePath)+" ");graph.Append("["+(imageIndex++)+":v]scale="+w+":"+h+",format=rgba["+label+"];");
 }
 if(commands!=null){graph.Append("["+composite+"]sendcmd=f="+commands.Replace("\\","/").Replace(":","\\\\:")+"[positioned"+i+"];");composite="positioned"+i;}
 string next="mix"+i;graph.Append("["+composite+"]["+label+"]"+(commands==null?"overlay":"overlay@crop"+i)+"="+layer.X+":"+layer.Y+":shortest=1:format=auto["+next+"];");composite=next;
 }
 graph.Append("["+composite+"]format=yuv420p[out]");
 string common=args+"-filter_complex "+Q(graph.ToString())+" -map [out] -progress pipe:1 ";string error="";
 foreach(string codec in still?new[]{"png"}:gpu?new[]{"h264_amf -quality quality -rc vbr_peak","h264_nvenc","h264_qsv","libx264 -preset veryfast"}:new[]{"libx264 -preset veryfast"}){
 string tail=still?"-frames:v 1 -an -update 1 ":"-t "+duration.ToString("0.######",CultureInfo.InvariantCulture)+" -map 0:a:0? -af volume=-2dB,alimiter=limit=0.84:level=false:latency=1 -c:a aac -ar 48000 -b:a 256k -c:v "+codec+" -b:v 18000k -maxrate 20000k -bufsize 36000k -g 120 -movflags +faststart ";
 using(var process=Run("ffmpeg7",common+tail+Q(scratch))){var errors=process.StandardError.ReadToEndAsync();string line;while((line=process.StandardOutput.ReadLine())!=null){long us;if(line.StartsWith("out_time_us=")&&long.TryParse(line.Substring(12),out us))progress((int)Math.Max(0,Math.Min(99,(feedCount>0?28:0)+(feedCount>0?72:100)*us/(duration*1000000))));}process.WaitForExit();error=errors.Result;if(process.ExitCode==0&&File.Exists(scratch)&&new FileInfo(scratch).Length>0){CommitRender(scratch,destination);progress(100);return codec;}}
 if(File.Exists(scratch))File.Delete(scratch);
 }throw new IOException("Could not render this layout. "+error);
 }finally{if(File.Exists(scratch))File.Delete(scratch);foreach(string path in tempFiles)if(File.Exists(path))File.Delete(path);}
 }
 public class LayoutCanvas:Control {
 public string SafeArea="";
 public CanvasPreset Model;
 public int Selected=-1;
 public Bitmap Frame;
 public bool Source;public bool Interactive=true;
 public bool Snap;float guideX=-1,guideY=-1;
 public static RectangleF SnapPosition(RectangleF box,IEnumerable<RectangleF> others,float tolerance,out float gx,out float gy){
 gx=gy=-1;float bestX=tolerance,bestY=tolerance,moveX=0,moveY=0;var xs=new List<float>{0,540,1080};var ys=new List<float>{0,960,1920};foreach(var r in others){xs.AddRange(new[]{r.Left,r.Left+r.Width/2,r.Right});ys.AddRange(new[]{r.Top,r.Top+r.Height/2,r.Bottom});}
 foreach(float target in xs)foreach(float edge in new[]{box.Left,box.Left+box.Width/2,box.Right})if(Math.Abs(target-edge)<bestX){bestX=Math.Abs(target-edge);moveX=target-edge;gx=target;}
 foreach(float target in ys)foreach(float edge in new[]{box.Top,box.Top+box.Height/2,box.Bottom})if(Math.Abs(target-edge)<bestY){bestY=Math.Abs(target-edge);moveY=target-edge;gy=target;}box.Offset(moveX,moveY);return box;
 }
 public Action<int> SelectElement=i=>{};
 public Action BeginEdit=()=>{},Edited=()=>{};
 RectangleF viewport,original;
 PointF origin;
 int handle=-1;
 bool dragging,started,drawNew;
 readonly Dictionary<string,Image> images=new Dictionary<string,Image>();
 public LayoutCanvas(){DoubleBuffered=true;TabStop=true;BackColor=Color.FromArgb(12,16,23);SetStyle(ControlStyles.ResizeRedraw,true);}
 RectangleF BoundsFor(LayoutElement e){return Source?new RectangleF(e.CropX,e.CropY,e.CropWidth,e.CropHeight):new RectangleF(e.X,e.Y,e.Width,e.Height);}
 RectangleF Screen(RectangleF r){float sx=viewport.Width/(Source?1920:1080),sy=viewport.Height/(Source?1080:1920);return new RectangleF(viewport.X+r.X*sx,viewport.Y+r.Y*sy,r.Width*sx,r.Height*sy);}
 PointF Logical(Point p){return new PointF((p.X-viewport.X)*(Source?1920:1080)/viewport.Width,(p.Y-viewport.Y)*(Source?1080:1920)/viewport.Height);}
 static PointF[] Handles(RectangleF r){return new[]{new PointF(r.Left,r.Top),new PointF(r.Left+r.Width/2,r.Top),new PointF(r.Right,r.Top),new PointF(r.Right,r.Top+r.Height/2),new PointF(r.Right,r.Bottom),new PointF(r.Left+r.Width/2,r.Bottom),new PointF(r.Left,r.Bottom),new PointF(r.Left,r.Top+r.Height/2)};}
 static int PreviewFeedRows(Image frame,RectangleF crop){
 using(var sample=new Bitmap(148,50)){
 using(var graphics=Graphics.FromImage(sample)){graphics.InterpolationMode=InterpolationMode.HighQualityBilinear;graphics.DrawImage(frame,new RectangleF(0,0,148,50),crop,GraphicsUnit.Pixel);}
 var pixels=new byte[22200];for(int y=0;y<50;y++)for(int x=0;x<148;x++){var color=sample.GetPixel(x,y);int offset=3*(y*148+x);pixels[offset]=color.R;pixels[offset+1]=color.G;pixels[offset+2]=color.B;}
 int rows=0;for(int row=0;row<5;row++)if(FeedRow(pixels,row))rows=row+1;return rows;
 }
 }
 static void DrawVideo(Graphics g,Image frame,RectangleF box,LayoutElement e){
 if(frame==null){using(var fill=new SolidBrush(Color.FromArgb(37,53,67)))g.FillRectangle(fill,box);using(var ink=new SolidBrush(Color.LightGray))g.DrawString(e.Name,SystemFonts.MessageBoxFont,ink,box);return;}
 RectangleF crop=new RectangleF(e.CropX*frame.Width/1920f,e.CropY*frame.Height/1080f,e.CropWidth*frame.Width/1920f,e.CropHeight*frame.Height/1080f);
 if(e.AutoFeed){int rows=PreviewFeedRows(frame,crop);if(rows==0)return;float active=rows/5f;crop.Height*=active;box.Y+=box.Height*(1-active);box.Height*=active;g.DrawImage(frame,box,crop,GraphicsUnit.Pixel);if(e.Darkness>0)using(var ink=new SolidBrush(Color.FromArgb(e.Darkness*255/100,0,0,0)))g.FillRectangle(ink,box);return;}
 float sourceRatio=crop.Width/crop.Height,targetRatio=box.Width/box.Height;
 if(e.Fit)g.FillRectangle(Brushes.Black,box);
 if(e.Fit){if(sourceRatio>targetRatio){float h=box.Width/sourceRatio;box=new RectangleF(box.X,box.Y+(box.Height-h)/2,box.Width,h);}else{float w=box.Height*sourceRatio;box=new RectangleF(box.X+(box.Width-w)/2,box.Y,w,box.Height);}}
 else if(sourceRatio>targetRatio){float w=crop.Height*targetRatio;crop=new RectangleF(crop.X+(crop.Width-w)/2,crop.Y,w,crop.Height);}else{float h=crop.Width/targetRatio;crop=new RectangleF(crop.X,crop.Y+(crop.Height-h)/2,crop.Width,h);}
 if(e.Blur>0){int w=Math.Max(4,64-e.Blur),h=Math.Max(4,(int)(w/targetRatio));using(var small=new Bitmap(w,h)){using(var sg=Graphics.FromImage(small))sg.DrawImage(frame,new RectangleF(0,0,w,h),crop,GraphicsUnit.Pixel);g.InterpolationMode=InterpolationMode.HighQualityBilinear;g.DrawImage(small,box);}}
 else g.DrawImage(frame,box,crop,GraphicsUnit.Pixel);
 if(e.Darkness>0)using(var dark=new SolidBrush(Color.FromArgb(e.Darkness*255/100,0,0,0)))g.FillRectangle(dark,box);
 }
 protected override void OnPaint(PaintEventArgs args){
 base.OnPaint(args);var g=args.Graphics;float ratio=Source?1920f/1080:1080f/1920;float w=Math.Max(1,Width-28),h=Math.Max(1,Height-28);if(w/h>ratio)w=h*ratio;else h=w/ratio;viewport=new RectangleF((Width-w)/2,(Height-h)/2,w,h);g.FillRectangle(Brushes.Black,viewport);
 if(Model==null)return;
 if(Source){if(Frame!=null)g.DrawImage(Frame,viewport);else g.DrawString("Open a clip to choose its source crop.",Font,Brushes.LightGray,viewport);}
 else foreach(var e in Model.Elements.Where(e=>e.Visible)){
 var box=Screen(BoundsFor(e));
 if(e.Kind=="Video")DrawVideo(g,Frame,box,e);
 else if(e.Kind=="Text"){using(var bitmap=LayoutText(e))g.DrawImage(bitmap,box);}
 else try{Image image;string path=LayoutLibrary.AssetPath(e.Asset);if(!images.TryGetValue(path,out image)){using(var original=Image.FromFile(path))image=new Bitmap(original);images[path]=image;}g.DrawImage(image,box);}catch{g.DrawString("Missing image",Font,Brushes.Orange,box);}
 }
 if(!Source)PaintSafeArea(g,viewport,SafeArea,Font);
 if(!Interactive||Selected<0||Selected>=Model.Elements.Count)return;var selected=Model.Elements[Selected];if(Source&&selected.Kind!="Video")return;
 RectangleF rect=Screen(BoundsFor(selected));
 if(Source)using(var shade=new SolidBrush(Color.FromArgb(115,0,0,0))){g.FillRectangle(shade,viewport.Left,viewport.Top,viewport.Width,Math.Max(0,rect.Top-viewport.Top));g.FillRectangle(shade,viewport.Left,rect.Bottom,viewport.Width,Math.Max(0,viewport.Bottom-rect.Bottom));g.FillRectangle(shade,viewport.Left,rect.Top,Math.Max(0,rect.Left-viewport.Left),rect.Height);g.FillRectangle(shade,rect.Right,rect.Top,Math.Max(0,viewport.Right-rect.Right),rect.Height);}
 using(var pen=new Pen(selected.Locked?Color.Gray:Color.Aquamarine,2))g.DrawRectangle(pen,rect.X,rect.Y,rect.Width,rect.Height);
 if(!selected.Locked)foreach(var point in Handles(rect))g.FillRectangle(Brushes.Aquamarine,point.X-4,point.Y-4,8,8);
 if(dragging&&!Source)using(var pen=new Pen(Color.Gold,1)){pen.DashStyle=DashStyle.Dash;if(guideX>=0){float x=Screen(new RectangleF(guideX,0,0,0)).X;g.DrawLine(pen,x,viewport.Top,x,viewport.Bottom);}if(guideY>=0){float y=Screen(new RectangleF(0,guideY,0,0)).Y;g.DrawLine(pen,viewport.Left,y,viewport.Right,y);}}
 }
 protected override void OnMouseDown(MouseEventArgs e){
 base.OnMouseDown(e);if(!Interactive||e.Button!=MouseButtons.Left||Model==null||viewport.Width<=0)return;Focus();handle=-1;drawNew=false;
 if(Selected>=0&&Selected<Model.Elements.Count){var points=Handles(Screen(BoundsFor(Model.Elements[Selected])));for(int i=0;i<points.Length;i++)if(Math.Abs(points[i].X-e.X)<10&&Math.Abs(points[i].Y-e.Y)<10)handle=i;}
 if(!Source&&handle<0){int found=-1;for(int i=Model.Elements.Count-1;i>=0;i--)if(Model.Elements[i].Visible&&!Model.Elements[i].Locked&&Screen(BoundsFor(Model.Elements[i])).Contains(e.Location)){found=i;break;}if(found<0)return;SelectElement(found);Selected=found;}
 if(Selected<0||Selected>=Model.Elements.Count)return;var selected=Model.Elements[Selected];if(selected.Locked||(Source&&selected.Kind!="Video"))return;
 original=BoundsFor(selected);origin=Logical(e.Location);drawNew=Source&&handle<0&&!original.Contains(origin);dragging=true;started=false;Capture=true;
 }
 protected override void OnMouseMove(MouseEventArgs e){
 base.OnMouseMove(e);if(!dragging)return;PointF point=Logical(e.Location);float dx=point.X-origin.X,dy=point.Y-origin.Y;if(!started&&Math.Abs(dx)+Math.Abs(dy)<2)return;if(!started){BeginEdit();started=true;}
 float maxW=Source?1920:1080,maxH=Source?1080:1920;var rect=original;
 if(drawNew){rect=RectangleF.FromLTRB(Math.Min(origin.X,point.X),Math.Min(origin.Y,point.Y),Math.Max(origin.X,point.X),Math.Max(origin.Y,point.Y));}
 else if(handle<0){rect.X=Math.Max(0,Math.Min(maxW-rect.Width,rect.X+dx));rect.Y=Math.Max(0,Math.Min(maxH-rect.Height,rect.Y+dy));}
 else{
 float left=rect.Left,right=rect.Right,top=rect.Top,bottom=rect.Bottom;
 if(handle==0||handle==6||handle==7)left=Math.Max(0,Math.Min(right-16,left+dx));
 if(handle==2||handle==3||handle==4)right=Math.Min(maxW,Math.Max(left+16,right+dx));
 if(handle==0||handle==1||handle==2)top=Math.Max(0,Math.Min(bottom-16,top+dy));
 if(handle==4||handle==5||handle==6)bottom=Math.Min(maxH,Math.Max(top+16,bottom+dy));
 rect=RectangleF.FromLTRB(left,top,right,bottom);
 }
 guideX=guideY=-1;if(Snap&&!Source&&handle<0&&(ModifierKeys&Keys.Alt)==0){rect=SnapPosition(rect,Model.Elements.Where((item,index)=>index!=Selected&&item.Visible).Select(item=>new RectangleF(item.X,item.Y,item.Width,item.Height)),8*1080/viewport.Width,out guideX,out guideY);rect.X=Math.Max(0,Math.Min(maxW-rect.Width,rect.X));rect.Y=Math.Max(0,Math.Min(maxH-rect.Height,rect.Y));}
 rect.X=Math.Max(0,Math.Min(maxW-16,rect.X));rect.Y=Math.Max(0,Math.Min(maxH-16,rect.Y));rect.Width=Math.Max(16,Math.Min(maxW-rect.X,rect.Width));rect.Height=Math.Max(16,Math.Min(maxH-rect.Y,rect.Height));
 var layer=Model.Elements[Selected];if(Source){layer.CropX=(int)rect.X;layer.CropY=(int)rect.Y;layer.CropWidth=(int)rect.Width;layer.CropHeight=(int)rect.Height;}else{layer.X=(int)rect.X;layer.Y=(int)rect.Y;layer.Width=(int)rect.Width;layer.Height=(int)rect.Height;}Edited();Invalidate();
 }
 protected override void OnMouseUp(MouseEventArgs e){base.OnMouseUp(e);dragging=false;guideX=guideY=-1;Capture=false;Invalidate();}
 protected override void Dispose(bool disposing){if(disposing)foreach(var image in images.Values)image.Dispose();base.Dispose(disposing);}
 }

 class BuiltInLayout {public int Game;public override string ToString(){return Game==0?"Valorant - Square (178%) [built-in]":"Rocket League w/ Boost (222%) [built-in]";}}
 static int previewVolume=50;
 static bool previewMuted;
 class PreviewSoundControls:FlowLayoutPanel {
 readonly Button mute=new Button{Width=78,Height=30,FlatStyle=FlatStyle.Flat,BackColor=Color.FromArgb(47,56,70),ForeColor=Color.White};
 readonly TrackBar volume=new TrackBar{Minimum=0,Maximum=100,Width=160,Height=30,AutoSize=false,TickStyle=TickStyle.None,AccessibleName="Preview volume"};
 readonly Label label=new Label{Width=84,Height=30,TextAlign=ContentAlignment.MiddleLeft};
 bool syncing;public Action<int,bool> Apply=(v,m)=>{};
 public PreviewSoundControls(){Height=36;Width=350;WrapContents=false;Controls.AddRange(new Control[]{mute,volume,label});mute.Click+=(o,e)=>{previewMuted=!previewMuted;Sync();Apply(previewVolume,previewMuted);};volume.ValueChanged+=(o,e)=>{if(syncing)return;previewVolume=volume.Value;Sync();Apply(previewVolume,previewMuted);};Sync();}
 public void Sync(){syncing=true;volume.Value=previewVolume;mute.Text=previewMuted?"Unmute":"Mute";label.Text=previewVolume+"%"+(previewMuted?" muted":"");syncing=false;}
 }
 class PreviewAudio:IDisposable {
 [System.Runtime.InteropServices.StructLayout(System.Runtime.InteropServices.LayoutKind.Sequential,Pack=2)]
 struct Format {public ushort Tag,Channels;public uint Rate,Bytes;public ushort Align,Bits,Extra;}
 [System.Runtime.InteropServices.StructLayout(System.Runtime.InteropServices.LayoutKind.Sequential)]
 struct Header {public IntPtr Data;public uint Length,Recorded;public IntPtr User;public uint Flags,Loops;public IntPtr Next,Reserved;}
 [System.Runtime.InteropServices.StructLayout(System.Runtime.InteropServices.LayoutKind.Sequential)]
 struct Position {public uint Type,Value,Unused;}
 [System.Runtime.InteropServices.DllImport("winmm.dll")] static extern uint waveOutOpen(out IntPtr handle,uint device,ref Format format,IntPtr callback,IntPtr instance,uint flags);
 [System.Runtime.InteropServices.DllImport("winmm.dll")] static extern uint waveOutPrepareHeader(IntPtr handle,IntPtr header,uint size);
 [System.Runtime.InteropServices.DllImport("winmm.dll")] static extern uint waveOutUnprepareHeader(IntPtr handle,IntPtr header,uint size);
 [System.Runtime.InteropServices.DllImport("winmm.dll")] static extern uint waveOutWrite(IntPtr handle,IntPtr header,uint size);
 [System.Runtime.InteropServices.DllImport("winmm.dll")] static extern uint waveOutReset(IntPtr handle);
 [System.Runtime.InteropServices.DllImport("winmm.dll")] static extern uint waveOutClose(IntPtr handle);
 [System.Runtime.InteropServices.DllImport("winmm.dll")] static extern uint waveOutSetVolume(IntPtr handle,uint volume);
 [System.Runtime.InteropServices.DllImport("winmm.dll")] static extern uint waveOutGetPosition(IntPtr handle,ref Position position,uint size);
 readonly object gate=new object();readonly List<IntPtr> buffers=new List<IntPtr>();
 readonly uint headerSize=(uint)System.Runtime.InteropServices.Marshal.SizeOf(typeof(Header));
 IntPtr device;Process process;bool stopped,started,finished;double lastPosition;Stopwatch tail=new Stopwatch();
 public readonly Task Completion;public string Error="";
 static void Check(uint result){if(result!=0)throw new IOException("Preview audio device error "+result+".");}
 public PreviewAudio(string source,double start,int volume,bool muted):this(source,start,volume,muted,0){}
 public PreviewAudio(string source,double start,int volume,bool muted,double duration){
 var format=new Format{Tag=1,Channels=2,Rate=48000,Bytes=192000,Align=4,Bits=16};Check(waveOutOpen(out device,UInt32.MaxValue,ref format,IntPtr.Zero,IntPtr.Zero,0));
 try{SetVolume(volume,muted);process=Run("ffmpeg7",Input(source,start,duration)+" -map 0:a:0 -vn -af aresample=48000:async=1:first_pts=0 -ac 2 -ar 48000 -f s16le pipe:1");Completion=Task.Run((Action)Decode);}catch{waveOutClose(device);device=IntPtr.Zero;throw;}
 }
 public void SetVolume(int volume,bool muted){lock(gate){if(device==IntPtr.Zero)return;uint value=(uint)(Math.Max(0,Math.Min(100,muted?0:volume))*65535/100);Check(waveOutSetVolume(device,value|(value<<16)));}}
 double ReadPosition(){var value=new Position{Type=4};Check(waveOutGetPosition(device,ref value,12));return value.Type==4?value.Value/192000.0:value.Type==2?value.Value/48000.0:value.Type==1?value.Value/1000.0:lastPosition;}
 public double Seconds {get{lock(gate){if(finished)return lastPosition+tail.Elapsed.TotalSeconds;if(!started)return 0;lastPosition=ReadPosition();return lastPosition;}}}
 public bool Ready {get{lock(gate)return started||finished;}}
 void Reap(){for(int i=buffers.Count-1;i>=0;i--){var header=(Header)System.Runtime.InteropServices.Marshal.PtrToStructure(buffers[i],typeof(Header));if((header.Flags&1)==0)continue;Check(waveOutUnprepareHeader(device,buffers[i],headerSize));System.Runtime.InteropServices.Marshal.FreeHGlobal(header.Data);System.Runtime.InteropServices.Marshal.FreeHGlobal(buffers[i]);buffers.RemoveAt(i);}}
 void Decode(){var current=process;var errors=current.StandardError.ReadToEndAsync();
 try{byte[] bytes=new byte[7680];while(true){lock(gate){if(stopped)break;Reap();}while(true){lock(gate){if(stopped)return;if(buffers.Count<3)break;Reap();}System.Threading.Thread.Sleep(5);}
 int used=0;while(used<bytes.Length){int count=current.StandardOutput.BaseStream.Read(bytes,used,bytes.Length-used);if(count==0)break;used+=count;}if(used==0)break;used-=used%4;
 lock(gate){if(stopped)break;IntPtr data=System.Runtime.InteropServices.Marshal.AllocHGlobal(used),pointer=System.Runtime.InteropServices.Marshal.AllocHGlobal((int)headerSize);bool prepared=false;try{System.Runtime.InteropServices.Marshal.Copy(bytes,0,data,used);System.Runtime.InteropServices.Marshal.StructureToPtr(new Header{Data=data,Length=(uint)used},pointer,false);Check(waveOutPrepareHeader(device,pointer,headerSize));prepared=true;Check(waveOutWrite(device,pointer,headerSize));buffers.Add(pointer);started=true;}catch{if(prepared)waveOutUnprepareHeader(device,pointer,headerSize);System.Runtime.InteropServices.Marshal.FreeHGlobal(data);System.Runtime.InteropServices.Marshal.FreeHGlobal(pointer);throw;}}
 }
 current.WaitForExit();if(current.ExitCode!=0)throw new IOException(errors.Result);
 while(true){lock(gate){if(stopped)break;Reap();lastPosition=ReadPosition();if(buffers.Count==0)break;}System.Threading.Thread.Sleep(5);}
 }catch(Exception ex){lock(gate){if(!stopped)Error="Audio unavailable. "+ex.Message;}}
 finally{lock(gate){try{if(device!=IntPtr.Zero){try{lastPosition=Math.Max(lastPosition,ReadPosition());}catch{}waveOutReset(device);Reap();Check(waveOutClose(device));device=IntPtr.Zero;}}catch(Exception ex){Error="Audio cleanup unavailable. "+ex.Message;}finally{finished=true;tail.Start();process=null;}}if(!current.HasExited)try{current.Kill();}catch{}current.Dispose();}
 }
 public void Dispose(){lock(gate){stopped=true;if(device!=IntPtr.Zero)waveOutReset(device);if(process!=null)try{if(!process.HasExited)process.Kill();}catch(InvalidOperationException){}catch(System.ComponentModel.Win32Exception){}}}
 }
 class LayoutPlayback:IDisposable {
 readonly object gate=new object();
 Process process;Bitmap pending;double pendingTime;bool stopped,finished;string error="";PreviewAudio audio;int volume;bool muted;public string AudioStatus="";
 public readonly Task Completion;
 public LayoutPlayback(string source,double start):this(source,start,previewVolume,previewMuted){}
 readonly double duration;
 public LayoutPlayback(string source,double start,int initialVolume,bool initialMuted):this(source,start,initialVolume,initialMuted,0){}
 public LayoutPlayback(string source,double start,double length):this(source,start,previewVolume,previewMuted,length){}
 public LayoutPlayback(string source,double start,int initialVolume,bool initialMuted,double length){duration=length;volume=initialVolume;muted=initialMuted;
 process=Run("ffmpeg7",Input(source,start,duration)+" -an -vf fps=30,scale=960:540 -pix_fmt bgr24 -f rawvideo pipe:1");
 Completion=Task.Run(()=>Decode(source,start));
 }
 public void SetVolume(int value,bool mute){lock(gate){volume=value;muted=mute;if(audio!=null)try{audio.SetVolume(value,mute);}catch(Exception ex){AudioStatus="Preview volume unavailable. "+ex.Message;}}}
 void Decode(string source,double start){
 var current=process;var errors=current.StandardError.ReadToEndAsync();
 try{
  try{bool hasAudio=Probe(source,"-select_streams a:0 -show_entries stream=index").Trim()!="";lock(gate){if(!stopped&&hasAudio)audio=new PreviewAudio(source,start,volume,muted,duration);else AudioStatus="No audio track.";}}catch(Exception ex){AudioStatus="Audio unavailable. "+ex.Message;}
 var clock=Stopwatch.StartNew();byte[] pixels=new byte[960*540*3];int index=0;
 while(true){int used=0;while(used<pixels.Length){int count=current.StandardOutput.BaseStream.Read(pixels,used,pixels.Length-used);if(count==0)break;used+=count;}if(used==0)break;if(used!=pixels.Length)throw new IOException("Incomplete preview frame.");
  while(true){lock(gate){if(stopped)return;double position=audio==null?clock.Elapsed.TotalSeconds:audio.Ready?audio.Seconds:-1;if(position>=index/30.0)break;}System.Threading.Thread.Sleep(3);}
 var image=new Bitmap(960,540,System.Drawing.Imaging.PixelFormat.Format24bppRgb);
 var data=image.LockBits(new Rectangle(0,0,960,540),System.Drawing.Imaging.ImageLockMode.WriteOnly,System.Drawing.Imaging.PixelFormat.Format24bppRgb);
 try{System.Runtime.InteropServices.Marshal.Copy(pixels,0,data.Scan0,pixels.Length);}finally{image.UnlockBits(data);}
 lock(gate){if(stopped){image.Dispose();break;}if(pending!=null)pending.Dispose();pending=image;pendingTime=start+index/30.0;}index++;
 }
 while(true){lock(gate){if(stopped)break;double position=audio==null?clock.Elapsed.TotalSeconds:audio.Ready?audio.Seconds:-1;if(position>=index/30.0)break;}System.Threading.Thread.Sleep(3);}
 current.WaitForExit();string detail=errors.Result;if(current.ExitCode!=0)throw new IOException("Cannot play this clip. "+detail);
 }catch(Exception ex){lock(gate){if(!stopped)error=ex.Message;}}
 finally{PreviewAudio ending;lock(gate){ending=audio;audio=null;}if(ending!=null){ending.Dispose();try{ending.Completion.Wait();}catch(Exception ex){AudioStatus="Audio stopped. "+ex.Message;}if(ending.Error!="")AudioStatus=ending.Error;}lock(gate){finished=true;process=null;}if(!current.HasExited)try{current.Kill();}catch{}current.Dispose();}
 }
 public Bitmap Take(out double time,out bool done,out string failure){lock(gate){var image=pending;pending=null;time=pendingTime;done=finished;failure=error;return image;}}
 public void Dispose(){lock(gate){stopped=true;if(audio!=null)audio.Dispose();if(pending!=null){pending.Dispose();pending=null;}if(process!=null)try{if(!process.HasExited)process.Kill();}catch(InvalidOperationException){}catch(System.ComponentModel.Win32Exception){}}}
 }
 partial class LayoutDesigner:Form {
 public bool AppClosing;
 Action hideToTray;
 public bool IsWorking{get{return busy||sectionChanging||(highlightSection!=null&&highlightSection.Working)||(publishSection!=null&&publishSection.Working);}}
 bool simpleUI,editingLayout,toolsExpanded;Button layoutToggle,toolsToggle;Panel libraryPanel,inspectorPanel;Label simpleHelp;
 Button appPause;readonly Label appState=new Label{AutoEllipsis=true};
 public void StopPreview(){PausePlayback();if(reviewInbox!=null&&!reviewInbox.IsDisposed)reviewInbox.PausePreview();if(highlightSection!=null&&!highlightSection.IsDisposed)highlightSection.PausePreview();}
 public bool CanExitApp(){if(IsWorking)return false;StopPreview();return PreserveProjectOnExit()&&CloseSections();}
 public void AppStatus(string state,string action){lastAutoState=state;lastAutoAction=action;appState.Text=(modernUI?"Auto Export\n":"")+FriendlyAutoState(state);if(appPause!=null)appPause.Text=action;RefreshAutoSummary();}
 string lastAutoState="Starting Auto Export",lastAutoAction="Pause Auto Export";Label homeAutoStatus,homeAutoDetail,workflowHint;Button homeAutoAction;
 static string FriendlyAutoState(string state){return (state.Contains("%")?"Exporting / ":"")+state.Replace("VALORANT-Win64-Shipping.exe","Valorant").Replace("VALORANT.exe","Valorant").Replace("RocketLeague.exe","Rocket League");}
 void RefreshAutoSummary(){if(homeAutoStatus==null)return;string state=FriendlyAutoState(lastAutoState);homeAutoStatus.Text="Auto Export / "+state;homeAutoAction.Text=lastAutoAction;homeAutoAction.Enabled=appPause!=null;homeAutoDetail.Text=state.StartsWith("Waiting for game")||state.StartsWith("Waiting 10 seconds")?"Your clips stay queued. Exporting resumes after the game closes to protect your FPS.":state.IndexOf("paused",StringComparison.OrdinalIgnoreCase)>=0||state.StartsWith("Pausing")?"Automatic exports are paused. Manual editing and export are still available.":state.Contains("%")?"Saving a video on this PC. Nothing is uploaded or published.":state.Contains("No games selected")?"Choose games in Settings to enable automatic exports. You can still export manually.":state.StartsWith("Watching")?"New clips from your selected games will export locally. Existing recordings are not backfilled.":"Open Activity for queue details. Check Settings if Auto Export needs attention.";}
 public void ConnectApp(Action hide,Action toggle){hideToTray=hide;var hint=toolbar.Controls.Cast<Control>().FirstOrDefault(c=>c is Label&&c.Left==490);if(hint!=null)hint.Visible=false;appPause=ButtonAt(toolbar,"Pause Auto Export",490,52,180,toggle);ButtonAt(toolbar,"Hide to tray",680,52,140,hide);Place(footer,appState,380,111,820,32);appState.Anchor=AnchorStyles.Left|AnchorStyles.Right|AnchorStyles.Top;if(simpleUI){appPause.Location=new Point(12,94);toolbar.Controls.OfType<Button>().Single(b=>b.Text=="Hide to tray").Location=new Point(202,94);ApplySimpleUI();}}
 async void ConfigureApp(Action action){StopPreview();if(currentApp==null)action();else await currentApp.Configure(this,action);if(modernUI&&section=="Publishing")Navigate(section);}
 readonly PictureBox exactPreview=new PictureBox{Dock=DockStyle.Fill,SizeMode=PictureBoxSizeMode.Zoom,BackColor=Color.Black,Visible=false};
 readonly Panel batchPanel=new Panel{Dock=DockStyle.Fill,Visible=false};
 readonly ListBox batchJobs=new ListBox{Dock=DockStyle.Fill,HorizontalScrollbar=true};
 Button batchStop;bool batchStopping;
 Panel toolbar,footer;TableLayoutPanel workspace;
 int builtIn=-1;
 Button quickSettingsButton;
 public string SavedPresetId {get{return File.Exists(Path.Combine(LayoutLibrary.Root,"Preset-"+model.Id+".json"))?model.Id:null;}}
 CanvasPreset model;
 readonly CanvasPreset legacy;
 string selectedId="",saved="",clip="",reference="",lastOutput="";
 string PreviewSource {get{return clip!=""?clip:reference;}}
 double clipLength;
 bool loading,busy;
 Bitmap frame;
 LayoutPlayback playback;
 readonly Timer playbackTimer=new Timer{Interval=33};
 readonly Timer frameRefreshTimer=new Timer{Interval=180};int frameRevision;bool frameReading,playbackPosition,refreshRequested;
 readonly TrackBar timeline=new TrackBar{Minimum=0,Maximum=10000,TickStyle=TickStyle.None,AutoSize=false,Height=30};
 readonly Label playbackTime=new Label{Text="0:00 / 0:00",TextAlign=ContentAlignment.MiddleRight};
 Button playButton;
 bool scrubbing;readonly PreviewSoundControls sound=new PreviewSoundControls();
 readonly List<string> undo=new List<string>(),redo=new List<string>();
 readonly LayoutCanvas canvas=new LayoutCanvas(),crop=new LayoutCanvas{Source=true};
 readonly ListBox elements=new ListBox();
 readonly ComboBox presets=new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList};
 readonly TextBox presetName=new TextBox(),gameName=new TextBox(),elementName=new TextBox(),words=new TextBox{Multiline=true,ScrollBars=ScrollBars.Vertical};
 readonly CheckBox autoFeed=new CheckBox{Text="Hide empty Valorant kill-feed rows"};
 readonly CheckBox visible=new CheckBox{Text="Visible"},locked=new CheckBox{Text="Lock position"},fit=new CheckBox{Text="Fit whole crop (adds black bars)"},gpu=new CheckBox{Text="GPU with CPU fallback",Checked=true};
 readonly NumericUpDown[] dimensions=new NumericUpDown[4];
 readonly NumericUpDown blur=new NumericUpDown{Maximum=50},dark=new NumericUpDown{Maximum=90},fontSize=new NumericUpDown{Minimum=12,Maximum=300,Value=72};
 readonly NumericUpDown seek=new NumericUpDown{DecimalPlaces=2,Maximum=99999},trimIn=new NumericUpDown{DecimalPlaces=2,Maximum=99999},trimOut=new NumericUpDown{DecimalPlaces=2,Maximum=99999};
 readonly Label message=new Label{Dock=DockStyle.Bottom,Height=44,ForeColor=Color.Aquamarine,Padding=new Padding(12,5,8,0)},fileLabel=new Label{AutoEllipsis=true};
 readonly ProgressBar progress=new ProgressBar{Dock=DockStyle.Bottom,Height=5};
 static readonly Color surface=Color.FromArgb(28,35,47);
 string Snapshot(){return SnapshotJson.Encode(model);}
 bool MatchesSnapshot(string baseline){return SnapshotJson.Equivalent(Snapshot(),baseline);}
 LayoutElement Selected {get{return model.Elements.FirstOrDefault(e=>e.Id==selectedId);}}
 void Checkpoint(){undo.Add(Snapshot());if(undo.Count>60)undo.RemoveAt(0);redo.Clear();}
 void Changed(bool refreshList){HideExactPreview();canvas.Model=crop.Model=model;canvas.Selected=simpleUI&&!editingLayout?-1:model.Elements.FindIndex(e=>e.Id==selectedId);crop.Selected=model.Elements.FindIndex(e=>e.Id==selectedId);canvas.Invalidate();crop.Invalidate();if(refreshList)RefreshElements();Text="Vertical Studio / Editor"+(!MatchesSnapshot(saved)?" *":"");}
 void HideExactPreview(){exactPreview.Visible=false;if(exactPreview.Image!=null){exactPreview.Image.Dispose();exactPreview.Image=null;}}
 void Edit(Action change,bool list=false){if(loading||Selected==null)return;if(exportPanel!=null&&!busy)exportPanel.Visible=false;Checkpoint();change();Changed(list);}
 Button ButtonAt(Control host,string text,int x,int y,int w,Action click){var button=new StudioButton{Text=text,Left=x,Top=y,Width=w,Height=32,FlatStyle=FlatStyle.Flat,BackColor=Color.FromArgb(45,58,74),ForeColor=Color.WhiteSmoke};button.Click+=(o,e)=>{try{click();}catch(Exception ex){message.Text=ex.Message;MessageBox.Show(this,ex.Message,"Layout designer");}};host.Controls.Add(button);return button;}
 void LabelAt(Control host,string text,int x,int y,int w){host.Controls.Add(new Label{Text=text,Left=x,Top=y,Width=w,Height=24,ForeColor=Color.Silver});}
 void Place(Control host,Control control,int x,int y,int w,int h=28){control.SetBounds(x,y,w,h);host.Controls.Add(control);if(control is TextBox||control is ListBox){control.BackColor=surface;control.ForeColor=Color.WhiteSmoke;}}
 void RefreshPresets(){
 loading=true;presets.Items.Clear();presets.Items.Add(new BuiltInLayout{Game=0});presets.Items.Add(new BuiltInLayout{Game=1});foreach(var p in LayoutLibrary.List())presets.Items.Add(p);
 object selected=presets.Items.Cast<object>().OfType<CanvasPreset>().FirstOrDefault(p=>p.Id==model.Id);
 if(selected==null&&builtIn>=0)selected=presets.Items.Cast<object>().OfType<BuiltInLayout>().First(p=>p.Game==builtIn);
 presets.SelectedItem=selected;presetName.Text=model.Name;gameName.Text=model.Game;if(quickSettingsButton!=null)quickSettingsButton.Visible=builtIn>=0;loading=false;if(simpleUI)ApplySimpleUI();if(modernUI)RefreshCards();
 }
 void ChoosePreset(){
 object selected=presets.SelectedItem;if(selected==null||loading||busy)return;
 try{
 if(!LeaveLayout()){RefreshPresets();return;}PausePlayback();
 var original=selected as BuiltInLayout;
 if(original!=null){model=LayoutLibrary.FromLegacy(original.Game,Read(original.Game));builtIn=original.Game;}
 else{model=LayoutLibrary.Load(((CanvasPreset)selected).Id);builtIn=-1;}projectLegacy=null;
 selectedId=model.Elements.Count>0?model.Elements.Last().Id:"";saved=Snapshot();undo.Clear();redo.Clear();RefreshPresets();Changed(true);
 message.Text=builtIn>=0?"Built-in preset loaded as an editable copy. Save gives it its own entry; the original stays unchanged.":"Saved preset loaded. Save preset updates it; Duplicate creates another version. Save project keeps your clip edits.";
 UpdateReference();
 }catch(Exception ex){RefreshPresets();message.Text="Cannot open preset. "+ex.Message;MessageBox.Show(this,message.Text,"Preset library");}
 }
 void RefreshElements(){loading=true;elements.Items.Clear();foreach(var e in model.Elements.AsEnumerable().Reverse())elements.Items.Add(e);elements.SelectedItem=Selected;loading=false;Inspect();}
 void Select(int index){if(index<0||index>=model.Elements.Count)return;selectedId=model.Elements[index].Id;RefreshElements();Changed(false);}
 void Inspect(){
 loading=true;var layer=Selected;bool present=layer!=null;
 foreach(var c in new Control[]{elementName,visible,locked,fit,blur,dark,fontSize,words,autoFeed})c.Enabled=present;
 foreach(var control in dimensions)control.Enabled=present&&!layer.Locked;
 if(present){elementName.Text=layer.Name;visible.Checked=layer.Visible;locked.Checked=layer.Locked;fit.Checked=layer.Fit;autoFeed.Checked=layer.AutoFeed;dimensions[0].Value=layer.X;dimensions[1].Value=layer.Y;dimensions[2].Value=layer.Width;dimensions[3].Value=layer.Height;blur.Value=layer.Blur;dark.Value=layer.Darkness;fontSize.Value=layer.FontSize;words.Text=layer.Text;words.Enabled=fontSize.Enabled=layer.Kind=="Text";blur.Enabled=dark.Enabled=autoFeed.Enabled=layer.Kind=="Video";fit.Enabled=layer.Kind=="Video"&&!layer.AutoFeed;}
 else{elementName.Text="Select an element";words.Text="";}
 loading=false;if(modernUI){if(textProperties!=null){bool promotion=present&&!String.IsNullOrEmpty(layer.Promotion);textProperties.Controls.OfType<Label>().First(c=>c.Top==0).Text=promotion?"Twitch channel name or URL":"Text";words.AccessibleName=promotion?"Twitch channel name or URL":"Overlay text";}ArrangeInspector();}
 }
 bool LeaveLayout(){if(MatchesSnapshot(saved))return true;if(projectPath!=""&&MatchesSnapshot(projectPresetSnapshot))return true;var answer=MessageBox.Show(this,"Save changes to this preset before continuing?","Unsaved layout",MessageBoxButtons.YesNoCancel,MessageBoxIcon.Question);return answer==DialogResult.No||(answer==DialogResult.Yes&&SavePreset(false));}
 string AskName(string title,string value){using(var dialog=new Form{Text=title,ClientSize=new Size(420,125),StartPosition=FormStartPosition.CenterParent,Font=Font,BackColor=BackColor,ForeColor=ForeColor,FormBorderStyle=FormBorderStyle.FixedDialog,MaximizeBox=false,MinimizeBox=false}){var text=new TextBox{Text=value,Left=16,Top=18,Width=385,MaxLength=60};dialog.Controls.Add(text);var ok=ButtonAt(dialog,"Save",208,72,92,()=>dialog.DialogResult=DialogResult.OK);var cancel=ButtonAt(dialog,"Cancel",310,72,92,()=>dialog.DialogResult=DialogResult.Cancel);dialog.AcceptButton=ok;dialog.CancelButton=cancel;dialog.Shown+=(o,e)=>text.SelectAll();return dialog.ShowDialog(this)==DialogResult.OK?text.Text.Trim():null;}}
 bool SavePreset(bool copy){
 var value=LayoutLibrary.Copy(model);if(copy){string name=AskName("Save a new preset",builtIn>=0?model.Name:model.Name+" copy");if(name==null)return false;value.Id=Guid.NewGuid().ToString("N");value.Name=name;}
 try{LayoutLibrary.Save(value);model=value;builtIn=-1;saved=Snapshot();RefreshPresets();Changed(true);message.Text="Preset saved locally. Use Auto Export games to assign it to a game.";return true;}catch(Exception ex){MessageBox.Show(this,ex.Message,"Cannot save preset");return false;}
 }
 void NewLayout(CanvasPreset next){if(!LeaveLayout())return;PausePlayback();projectLegacy=null;builtIn=-1;model=LayoutLibrary.Copy(next);selectedId=model.Elements.Count>0?model.Elements.Last().Id:"";saved=Snapshot();undo.Clear();redo.Clear();RefreshPresets();Changed(true);message.Text="New layout. Name it, choose a game, and save when ready.";UpdateReference();}
 void Undo(bool forward){var from=forward?redo:undo;var to=forward?undo:redo;if(from.Count==0)return;to.Add(Snapshot());model=new JavaScriptSerializer().Deserialize<CanvasPreset>(from.Last());from.RemoveAt(from.Count-1);if(!model.Elements.Any(e=>e.Id==selectedId))selectedId=model.Elements.Count>0?model.Elements.Last().Id:"";RefreshPresets();Changed(true);}
 void Add(string kind){if(model.Elements.Count>=12)throw new IOException("Use up to 12 elements per layout.");var layer=new LayoutElement{Kind=kind,Name=kind=="Video"?"New crop":kind};if(kind=="Text"){layer.X=80;layer.Y=120;layer.Width=920;layer.Height=180;}if(kind=="Image"){using(var picker=new OpenFileDialog{Filter="Images|*.png;*.jpg;*.jpeg;*.bmp",Title="Add a local image"}){if(picker.ShowDialog(this)!=DialogResult.OK)return;layer.Asset=LayoutLibrary.ImportImage(picker.FileName);}layer.X=60;layer.Y=60;layer.Width=300;layer.Height=300;}Checkpoint();model.Elements.Add(layer);selectedId=layer.Id;Changed(true);}
 void CropMenu(){var menu=new ContextMenuStrip();menu.Items.Add("Free crop",null,(o,e)=>{try{Add("Video");}catch(Exception ex){MessageBox.Show(this,ex.Message,"Crop preset");}});menu.Items.Add(new ToolStripSeparator());foreach(string name in new[]{"Valorant automatic kill feed","Rocket League boost meter"}){string value=name;menu.Items.Add(value,null,(o,e)=>{try{AddCropPreset(value);}catch(Exception ex){MessageBox.Show(this,ex.Message,"Crop preset");}});}menu.Show(Cursor.Position);}
 void AddCropPreset(string name){if(model.Elements.Count>=12)throw new IOException("Use up to 12 elements per layout.");var layer=LayoutLibrary.CropPreset(name);Checkpoint();model.Elements.Add(layer);selectedId=layer.Id;Changed(true);message.Text="Crop preset added. Adjust its source for your HUD scale, then move or resize it on the portrait.";}
 void AddTwitch(string style){if(model.Elements.Count>=12)throw new IOException("Use up to 12 elements per layout.");string value=AskName("Twitch channel name or URL",model.Elements.Where(e=>!String.IsNullOrEmpty(e.Promotion)).Select(e=>e.Text).FirstOrDefault()??"");if(value==null)return;AddTwitchOverlay(style,value);}
 void AddTwitchOverlay(string style,string channel){if(model.Elements.Count>=12)throw new IOException("Use up to 12 elements per layout.");var layer=LayoutLibrary.TwitchOverlay(style,channel);Checkpoint();model.Elements.Add(layer);selectedId=layer.Id;Changed(true);message.Text="Twitch overlay added. Drag or resize it; edit the channel in Text. Save a preset copy to reuse it, or assign that copy in Auto Export games.";}
 void DeleteElement(){if(Selected==null)return;if(Selected.Locked){message.Text="Unlock this element before deleting it.";return;}Checkpoint();model.Elements.Remove(Selected);selectedId=model.Elements.Count>0?model.Elements.Last().Id:"";Changed(true);}
 void Duplicate(){if(Selected==null)return;if(model.Elements.Count>=12)throw new IOException("Use up to 12 elements per layout.");Checkpoint();var copy=LayoutLibrary.Copy(Selected);copy.Id=Guid.NewGuid().ToString("N");copy.Name=(copy.Name.Length>52?copy.Name.Substring(0,52):copy.Name)+" copy";copy.Locked=false;model.Elements.Add(copy);selectedId=copy.Id;Changed(true);}
 void Reorder(int direction){if(Selected==null)return;int index=model.Elements.IndexOf(Selected),next=index+direction;if(next<0||next>=model.Elements.Count)return;Checkpoint();var value=Selected;model.Elements.RemoveAt(index);model.Elements.Insert(next,value);Changed(true);}
 static string ClockText(double seconds){var span=TimeSpan.FromSeconds(Math.Max(0,seconds));return ((int)span.TotalMinutes).ToString()+":"+span.Seconds.ToString("00");}
 void UpdateTimeline(){double at=(double)seek.Value;timeline.Enabled=playButton.Enabled=PreviewSource!=""&&clipLength>0;timeline.Value=clipLength>0?Math.Max(0,Math.Min(10000,(int)Math.Round(at/clipLength*10000))):0;playbackTime.Text=ClockText(at)+" / "+ClockText(clipLength);UpdateVisualTimeline();}
 void CancelFrameRefresh(){refreshRequested=false;frameRevision++;frameRefreshTimer.Stop();}
 void RequestFrameRefresh(){if(busy||playback!=null||playbackPosition||PreviewSource==""||IsDisposed)return;refreshRequested=true;if(!frameRefreshTimer.Enabled&&!frameReading)frameRefreshTimer.Start();}
 async Task AutoRefreshFrame(){
 frameRefreshTimer.Stop();if(IsDisposed||busy||playback!=null||PreviewSource=="")return;if(frameReading){frameRefreshTimer.Start();return;}frameReading=true;refreshRequested=false;int revision=frameRevision;string path=PreviewSource;double at=PreviewFrameTime;
 try{var image=await ReadPreviewBitmap(path,at);if(IsDisposed||revision!=frameRevision||busy||playback!=null||path!=PreviewSource){image.Dispose();return;}HideExactPreview();if(frame!=null)frame.Dispose();frame=image;canvas.Frame=crop.Frame=frame;canvas.Invalidate();crop.Invalidate();}
 catch(Exception ex){if(!IsDisposed&&revision==frameRevision)message.Text="Preview could not refresh. "+ex.Message;}finally{frameReading=false;if(!IsDisposed&&refreshRequested&&!busy&&playback==null&&PreviewSource!="")frameRefreshTimer.Start();}
 }
 void PausePlayback(){playingSections=null;CancelFrameRefresh();playbackTimer.Stop();if(playback!=null){playback.Dispose();playback=null;}if(playButton!=null)playButton.Text="Play";}
 void TogglePlayback(){
 if(busy)return;if(playback!=null){PausePlayback();message.Text="Paused. Drag the timeline to seek, or edit the layout.";return;}
 batchPanel.Visible=false;
 if(PreviewSource==""||clipLength<=0){message.Text="Choose a preset reference or open a clip to play.";return;}
 HideExactPreview();CancelFrameRefresh();
 try{if(StartCutPlayback())return;}catch(Exception ex){PausePlayback();message.Text=ex.Message;return;}
 double at=(double)seek.Value;if(at>=Math.Max(0,clipLength-.05)){seek.Value=0;at=0;}
 try{playback=new LayoutPlayback(PreviewSource,at);playButton.Text="Pause";playbackTimer.Start();message.Text="Playing preview with audio. Blur and feed edges are approximate; Preview export checks the exact result.";}catch(Exception ex){PausePlayback();message.Text="Playback unavailable. "+ex.Message;}
 }
 void PlaybackTick(){
 if(playback==null)return;if(playback.AudioStatus!="")message.Text=playback.AudioStatus+" Video preview continues.";double at;bool done;string error;var image=playback.Take(out at,out done,out error);
 if(image!=null){if(frame!=null)frame.Dispose();frame=image;canvas.Frame=crop.Frame=frame;playbackPosition=true;seek.Value=(decimal)Math.Min(Math.Max(0,clipLength-.001),at);playbackPosition=false;UpdateTimeline();canvas.Invalidate();crop.Invalidate();}
 if(done&&error==""&&playingSections!=null){NextCutSegment();return;}
 if(done){PausePlayback();message.Text=error!=""?error:"End of preview. Press Play to replay.";if(error==""){playbackPosition=true;seek.Value=(decimal)Math.Min(clipLength,(double)seek.Maximum);playbackPosition=false;UpdateTimeline();}}
 }
 void SeekTimeline(){if(busy)return;PausePlayback();seek.Value=(decimal)(timeline.Value/10000.0*Math.Max(0,clipLength-.05));UpdateTimeline();if(!scrubbing)RefreshFrame();else RequestFrameRefresh();}
 void ClearFrame(){HideExactPreview();if(frame!=null)frame.Dispose();frame=null;canvas.Frame=crop.Frame=null;canvas.Invalidate();crop.Invalidate();}
 async void UpdateReference(){await ShowReference();}
 async Task ShowReference(){
 if(busy||clip!="")return;PausePlayback();busy=true;Enabled=false;reference="";clipLength=0;ClearFrame();trimIn.Enabled=trimOut.Enabled=false;fileLabel.Text="Preset reference / "+model.Game;
 try{
 string sample=CustomReferenceClip(model.Game);
 if(sample==null){message.Text="No reference clip for this preset. Open a clip to preview it.";return;}
 message.Text="Loading preset reference...";
 double length=await Task.Run(()=>BatchDuration(sample));reference=sample;clipLength=length;seek.Value=(decimal)Math.Min(length*.5,21);await ReadFrame();
 message.Text="Preset reference. Edit the layout or preview the result. Open a clip before exporting MP4.";
 }catch(Exception ex){reference="";clipLength=0;ClearFrame();message.Text="Reference preview unavailable. "+ex.Message;}
 finally{busy=false;Enabled=true;UpdateTimeline();}
 }
 async void OpenClip(){try{using(var picker=new OpenFileDialog{Multiselect=true,Filter="Video|*.mp4;*.mov;*.mkv;*.webm",InitialDirectory=FolderSettings.Load().Clips,Title="One clip opens for editing. Two or more export in full."})if(picker.ShowDialog(this)==DialogResult.OK)await ImportClips(picker.FileNames);}catch(Exception ex){message.Text="Cannot open clips. "+ex.Message;}}
 async Task ImportClips(string[] paths){if(busy||paths==null||paths.Length==0)return;try{if(paths.Length==1){batchPanel.Visible=false;await LoadClip(paths[0]);}else await ExportBatch(paths);}catch(Exception ex){message.Text="Cannot start import. "+ex.Message;}}
 async Task ExportBatch(string[] paths){
 if(busy)return;PausePlayback();HideExactPreview();
 // Unedited built-ins keep per-file game detection. Edited or saved layouts apply one snapshot to the batch.
 bool detectGames=builtIn>=0&&MatchesSnapshot(saved),useGpu=gpu.Checked;var copy=LayoutLibrary.Copy(model);copy.Validate();string destination=FolderSettings.Load().Exports;
 busy=true;batchStopping=false;toolbar.Enabled=footer.Enabled=workspace.Enabled=false;AllowDrop=false;batchPanel.Visible=true;batchPanel.BringToFront();batchJobs.Items.Clear();batchStop.Text="Stop after current clip";
 foreach(string path in paths)batchJobs.Items.Add("Waiting / "+Path.GetFileName(path));int completed=0,failed=0,index=0;
 try{for(;index<paths.Length&&!batchStopping;index++){
 int row=index;string path=paths[row];batchJobs.SelectedIndex=row;batchJobs.Items[row]="Exporting / "+Path.GetFileName(path);progress.Value=0;
 try{int game=GameLayout(path);if(detectGames&&game<0)throw new IOException("Unknown game. Select a custom preset or include Valorant or Rocket League in the path.");
 string output=await Task.Run(()=>{double duration=BatchDuration(path);string result=detectGames?OutputName(destination,path,game):LayoutLibrary.Output(destination,path,copy,copy.Game);Action<int> report=p=>BeginInvoke(new Action(()=>{progress.Value=p;message.Text=(row+1)+" of "+paths.Length+" / "+p+"%";}));if(detectGames)Render(path,game,Read(game),0,duration,result,false,useGpu,report);else RenderLayout(path,copy,0,duration,result,false,useGpu,report);return result;});
 lastOutput=output;completed++;batchJobs.Items[row]="Completed / "+Path.GetFileName(output);
 }catch(Exception ex){failed++;batchJobs.Items[row]="Failed / "+Path.GetFileName(path)+" / "+ex.Message;}
 }}finally{for(int left=index;left<paths.Length;left++)batchJobs.Items[left]="Not started / "+Path.GetFileName(paths[left]);busy=false;toolbar.Enabled=footer.Enabled=workspace.Enabled=true;AllowDrop=true;batchStop.Text="Back to editing";message.Text=completed+" completed / "+failed+" failed / "+(paths.Length-index)+" not started. Open exports to find saved clips.";}
 }
 async Task LoadClip(string path){
 if(busy)return;if(exportPanel!=null)exportPanel.Visible=false;PausePlayback();busy=true;Enabled=false;message.Text="Opening clip and preparing its preview... Your current edit stays in place if this fails.";try{double length=await Task.Run(()=>BatchDuration(path));double at=Math.Min(1,length/2);var image=await ReadPreviewBitmap(path,at);ClearCuts();clip=Path.GetFullPath(path);sourceIdentity=HighlightIdentity(clip);thumbSource="";reference="";clipLength=length;ClearFrame();frame=image;canvas.Frame=crop.Frame=frame;trimIn.Enabled=trimOut.Enabled=true;seek.Value=(decimal)at;trimIn.Value=trimOut.Value=0;fileLabel.Text=Path.GetFileName(path);message.Text="Clip ready. Choose a preset, play and trim, then Export video. Edit layout opens crop controls.";}catch(Exception ex){message.Text="Could not open this clip. Check the file is available and finished recording, then try Open clips again. "+ex.Message;}finally{busy=false;Enabled=true;UpdateTimeline();}
 }
 async Task ReadFrame(){
 if(PreviewSource=="")return;double at=PreviewFrameTime;string path=PreviewSource;
 var image=await ReadPreviewBitmap(path,at);
 HideExactPreview();if(frame!=null)frame.Dispose();frame=image;canvas.Frame=crop.Frame=frame;canvas.Invalidate();crop.Invalidate();
 }
 async void RefreshFrame(){if(busy)return;PausePlayback();if(PreviewSource==""){await ShowReference();return;}busy=true;Enabled=false;try{await ReadFrame();}catch(Exception ex){message.Text=ex.Message;}finally{busy=false;Enabled=true;UpdateTimeline();}}
 async void Export(bool still){
 if(busy)return;if((!still&&clip=="")||PreviewSource==""){message.Text="Open a clip first. Reference footage is for preview only.";return;}
 batchPanel.Visible=false;if(modernUI)SaveRecovery();
 PausePlayback();string output=null;busy=true;Enabled=false;if(modernUI&&!still){manualExportCancel=new System.Threading.CancellationTokenSource();ShowExportPanel();SetManualExportBusy(true);}try{
 if(clip!=""&&sourceIdentity!="")ProjectStore.CheckSource(clip,sourceIdentity);
 var sections=ClipCuts.Copy(cutSections);var copy=LayoutLibrary.Copy(model);copy.Validate();double start=still?Math.Min((double)seek.Value,Math.Max(0,clipLength-.05)):(double)trimIn.Value,end=still?clipLength:trimOut.Value==0?clipLength:(double)trimOut.Value;if(start>=end||end>clipLength)throw new IOException("Choose In and Out times inside this recording.");
 int originalGame=builtIn>=0&&MatchesSnapshot(saved)?builtIn:-1;
 output=still?Path.Combine(Path.GetTempPath(),Guid.NewGuid().ToString("N")+".png"):originalGame>=0?OutputName(FolderSettings.Load().Exports,clip,originalGame):LayoutLibrary.Output(FolderSettings.Load().Exports,clip,copy,copy.Game);
 if(modernUI&&!still){double kept=ClipCuts.Kept(sections,clipLength,start,end).Sum(r=>r.End-r.Start);exportDuration=kept;exportDetails.Text="1080 x 1920 / 60 fps / "+kept.ToString("0.00")+" seconds / roughly "+(kept*18.256/8).ToString("0.0")+" MB (size varies)\n"+output;}
 progress.Value=0;message.Text=still?"Rendering an exact preview...":sections.Count>0?"Exporting kept sections into one 1080p60 video...":"Exporting 1080p60...";string source=PreviewSource;bool useGpu=gpu.Checked;
 var token=manualExportCancel==null?System.Threading.CancellationToken.None:manualExportCancel.Token;
 if(modernUI&&!still){exportRendering=true;exportStatus.Text="2 of 3 / Exporting video";}await Task.Run(()=>{Action<int> report=p=>BeginInvoke(new Action(()=>{progress.Value=Math.Max(0,Math.Min(100,p));if(modernUI&&!still&&exportRendering&&!token.IsCancellationRequested){exportProgress.Style=ProgressBarStyle.Blocks;exportProgress.Value=Math.Max(0,Math.Min(100,p));exportStatus.Text=p>=100?"3 of 3 / Finalising video":"2 of 3 / Exporting video / "+p+"%";}}));Action render=()=>{if(!still&&sections.Count>0)RenderCuts(source,sourceIdentity,sections,clipLength,start,end,copy,originalGame,originalGame<0?null:projectLegacy??Read(originalGame),output,useGpu,report);else if(originalGame>=0)RenderSavedBuiltIn(source,originalGame,projectLegacy??Read(originalGame),copy,start,end-start,output,still,useGpu,report);else RenderLayout(source,copy,start,end-start,output,still,useGpu,report);};if(modernUI&&!still){using(var guard=new AutoRenderGuard(()=>token.IsCancellationRequested?"Export cancelled.":""))render();}else render();});
 if(still){HideExactPreview();using(var image=Image.FromFile(output))exactPreview.Image=new Bitmap(image);exactPreview.Visible=true;exactPreview.BringToFront();message.Text="Exact export preview. Click the portrait, edit an element or press Play to return to editing.";}
 else{lastOutput=output;message.Text="Saved "+Path.GetFileName(output)+". Open exports to find it.";if(modernUI)await ShowExportSuccess(output);}
 }catch(Exception ex){message.Text=manualExportCancel!=null&&manualExportCancel.IsCancellationRequested?"Export cancelled. No unfinished video was saved.":ex.Message;if(modernUI&&!still)ShowExportFailure(ex,manualExportCancel!=null&&manualExportCancel.IsCancellationRequested);else MessageBox.Show(this,ex.Message,"Layout export");}finally{if(still&&output!=null&&File.Exists(output))File.Delete(output);busy=false;Enabled=true;if(modernUI&&!still){exportRendering=false;exportTimer.Stop();exportClock.Stop();manualExportCancel.Dispose();manualExportCancel=null;SetManualExportBusy(false);exportCancel.Text="Back to editing";}}
 }
 void AssignGames(){
 PausePlayback();
 using(var dialog=new Form{Text="Auto Export / Game presets",ClientSize=new Size(650,430),StartPosition=FormStartPosition.CenterParent,Font=Font,BackColor=BackColor,ForeColor=ForeColor}){
 var rules=LayoutLibrary.Rules();var list=new ListBox();Place(dialog,list,16,75,618,190);var game=new TextBox();Place(dialog,game,16,280,220);var choices=new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList};Place(dialog,choices,246,280,388);foreach(var preset in LayoutLibrary.List())choices.Items.Add(preset);if(choices.Items.Count>0)choices.SelectedIndex=0;
 LabelAt(dialog,"One preset per game. Choose which games export in Settings.",16,12,620);LabelAt(dialog,currentApp==null?"Quit Auto Export before saving assignments, then restart it.":"Auto Export restarts automatically after you close this window.",16,38,620);
 Action refresh=()=>{list.Items.Clear();foreach(var rule in rules)list.Items.Add(rule.Game+"  /  "+LayoutLibrary.Load(rule.PresetId).Name);};refresh();
 ButtonAt(dialog,"Assign / replace",16,320,180,()=>{if(choices.SelectedItem==null)throw new IOException("Save a preset first.");string name=game.Text.Trim();LayoutLibrary.CheckGame(name);rules.RemoveAll(r=>LayoutLibrary.Key(r.Game)==LayoutLibrary.Key(name));rules.Add(new GameRule{Game=name,PresetId=((CanvasPreset)choices.SelectedItem).Id});refresh();});
 ButtonAt(dialog,"Remove selected",210,320,180,()=>{if(list.SelectedIndex>=0){rules.RemoveAt(list.SelectedIndex);refresh();}});
 ButtonAt(dialog,"Save assignments",420,370,214,()=>{LayoutLibrary.SaveRules(rules);dialog.DialogResult=DialogResult.OK;});
 LabelAt(dialog,"New games ignore existing recordings on first watcher start.",16,370,405);
 list.SelectedIndexChanged+=(o,e)=>{if(list.SelectedIndex>=0){var rule=rules[list.SelectedIndex];game.Text=rule.Game;choices.SelectedItem=choices.Items.Cast<CanvasPreset>().FirstOrDefault(p=>p.Id==rule.PresetId);}};
 dialog.ShowDialog(this);
 }
 }
 public void SetupSimpleUI(){
 simpleUI=true;
 toolbar.Controls.OfType<Button>().Single(b=>b.Text=="Create highlight reel").SetBounds(850,10,170,32);
 var primary=new[]{"Open clips","Export MP4","Open exports","Publish clips"};int[] positions={12,284,426,566};int[] widths={120,132,130,136};
 for(int i=0;i<primary.Length;i++){var b=toolbar.Controls.OfType<Button>().Single(x=>x.Text==primary[i]);b.SetBounds(positions[i],10,widths[i],32);}
 int next=12;foreach(string name in new[]{"Undo","Redo","Preview export","Settings","Auto Export games","Auto Export activity"}){var b=toolbar.Controls.OfType<Button>().Single(x=>x.Text==name);b.Location=new Point(next,52);next+=b.Width+8;}
 foreach(var label in toolbar.Controls.OfType<Label>())label.Visible=false;
 layoutToggle=ButtonAt(toolbar,"Edit layout",142,10,132,()=>{editingLayout=!editingLayout;if(modernUI)showPresetLibrary=!editingLayout;ApplySimpleUI();});toolsToggle=ButtonAt(toolbar,"More tools",712,10,132,()=>{toolsExpanded=!toolsExpanded;ApplySimpleUI();});
 simpleHelp=new Label{Text="1  Choose a preset above.\n\n2  Open a clip, then Play or trim.\n\n3  Export MP4 to save your video.\n\nWant to change the crop or add text? Choose Edit layout.",Bounds=new Rectangle(12,88,232,220),ForeColor=Color.WhiteSmoke};libraryPanel.Controls.Add(simpleHelp);
 foreach(var label in footer.Controls.OfType<Label>()){if(label.Text=="Frame")label.Text="Time";if(label.Text=="In (s)"){label.Text="Start";}if(label.Text=="Out (0 = end)")label.Text="End (0 = full)";}
 footer.Controls.OfType<Button>().Single(b=>b.Text=="Refresh frame").Visible=false;
 LabelAt(footer,"Auto-updates",158,37,145);gpu.Visible=false;timeline.AccessibleName="Preview timeline";seek.AccessibleName="Preview time in seconds";trimIn.AccessibleName="Export start in seconds";trimOut.AccessibleName="Export end in seconds, zero for full clip";
 SetupModernUI();ApplySimpleUI();
 }
 void ApplySimpleUI(){
 if(modernUI){ApplyModernUI();return;}
 if(!simpleUI)return;SuspendLayout();toolbar.Height=toolsExpanded?(appPause==null?96:138):54;
 foreach(var b in toolbar.Controls.OfType<Button>())if(b.Top>=52)b.Visible=toolsExpanded;
 toolsToggle.Text=toolsExpanded?"Fewer tools":"More tools";layoutToggle.Text=editingLayout?"Done editing":"Edit layout";
 libraryPanel.AutoScrollPosition=Point.Empty;foreach(Control c in libraryPanel.Controls)if(c.Top>=82&&c!=simpleHelp)c.Visible=editingLayout;
 if(quickSettingsButton!=null)quickSettingsButton.Visible=editingLayout&&builtIn>=0;
 simpleHelp.Visible=!editingLayout;inspectorPanel.Visible=editingLayout;workspace.ColumnStyles[2].Width=editingLayout?416:0;canvas.Interactive=canvas.TabStop=editingLayout;canvas.Selected=editingLayout?model.Elements.FindIndex(e=>e.Id==selectedId):-1;gpu.Visible=toolsExpanded;canvas.Invalidate();ResumeLayout(true);
 }
 public LayoutDesigner(CanvasPreset starting,string source):this(starting,source,null,-1){}
 public LayoutDesigner(CanvasPreset starting,string source,Func<int,CanvasPreset> quickSettings,int startingGame){
 builtIn=startingGame;
 legacy=LayoutLibrary.Copy(starting);model=LayoutLibrary.Copy(starting);selectedId=model.Elements.Count>0?model.Elements.Last().Id:"";saved=Snapshot();
 Text="Vertical Studio / Editor";ClientSize=new Size(1240,860);MinimumSize=new Size(1040,700);BackColor=Color.FromArgb(18,23,32);ForeColor=Color.WhiteSmoke;Font=new Font("Segoe UI",10);StartPosition=FormStartPosition.CenterScreen;Icon=StudioIcon(SystemInformation.IconSize);KeyPreview=true;
 toolbar=new Panel{Dock=DockStyle.Top,Height=96};Controls.Add(toolbar);
 ButtonAt(toolbar,"Open clips",12,10,110,OpenClip);ButtonAt(toolbar,"Undo",132,10,72,()=>Undo(false));ButtonAt(toolbar,"Redo",212,10,72,()=>Undo(true));ButtonAt(toolbar,"Preview export",296,10,146,()=>Export(true));var export=ButtonAt(toolbar,"Export MP4",452,10,140,()=>Export(false));export.BackColor=Color.FromArgb(65,195,170);export.ForeColor=Color.Black;
 ButtonAt(toolbar,"Open exports",602,10,136,()=>{string folder=FolderSettings.Load().Exports;Directory.CreateDirectory(folder);Process.Start("explorer.exe",lastOutput!=""&&File.Exists(lastOutput)?"/select,"+Q(lastOutput):Q(folder));});ButtonAt(toolbar,"Auto Export games",748,10,190,()=>ConfigureApp(AssignGames));
 ButtonAt(toolbar,"Create highlight reel",946,10,194,()=>ConfigureApp(()=>{using(var reel=new HighlightWindow(model.Game=="Valorant"&&(builtIn<0||!MatchesSnapshot(saved))?LayoutLibrary.Copy(model):null))reel.ShowDialog(this);}));
 ButtonAt(toolbar,"Publish clips",12,52,138,()=>{if(modernUI){Navigate("Publishing");return;}PausePlayback();EnsureTools();using(var window=new Publish(FolderSettings.Load().Exports,VideoTool()))window.ShowDialog(this);});
 ButtonAt(toolbar,"Settings",160,52,110,()=>ConfigureApp(()=>{if(EditFolders(this))message.Text="Settings saved.";}));
 ButtonAt(toolbar,"Auto Export activity",280,52,190,()=>{PausePlayback();using(var window=new ActivityWindow(FolderSettings.Load().StateFolder()))window.ShowDialog(this);});
 LabelAt(toolbar,"Drop one clip to edit / several to export in full",490,57,500);
 footer=new Panel{Dock=DockStyle.Bottom,Height=154,Width=ClientSize.Width};Place(footer,fileLabel,12,4,600,22);LabelAt(footer,"Frame",12,35,52);Place(footer,seek,65,34,83);ButtonAt(footer,"Refresh frame",158,32,135,RefreshFrame);LabelAt(footer,"In (s)",310,35,52);Place(footer,trimIn,365,34,83);LabelAt(footer,"Out (0 = end)",464,35,108);Place(footer,trimOut,578,34,83);Place(footer,gpu,690,34,230);fileLabel.Text="Open a 16:9 recording from any game. Layouts stay local.";
 playButton=ButtonAt(footer,"Play",12,76,90,TogglePlayback);Place(footer,timeline,112,76,880,30);timeline.Anchor=AnchorStyles.Left|AnchorStyles.Right|AnchorStyles.Top;Place(footer,playbackTime,1000,76,224,30);playbackTime.Anchor=AnchorStyles.Right|AnchorStyles.Top;
 timeline.MouseDown+=(o,e)=>{if(busy)return;PausePlayback();scrubbing=true;};timeline.Scroll+=(o,e)=>SeekTimeline();timeline.MouseUp+=(o,e)=>{scrubbing=false;SeekTimeline();};
 Place(footer,sound,12,111,350,36);sound.Apply=(v,m)=>{if(playback!=null)playback.SetVolume(v,m);};
 playbackTimer.Tick+=(o,e)=>PlaybackTick();frameRefreshTimer.Tick+=async(o,e)=>await AutoRefreshFrame();seek.Enter+=(o,e)=>PausePlayback();seek.ValueChanged+=(o,e)=>{UpdateTimeline();RequestFrameRefresh();};
 Controls.Add(footer);Controls.Add(message);Controls.Add(progress);
 workspace=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=3,RowCount=1};workspace.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute,280));workspace.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));workspace.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute,416));
 var library=libraryPanel=new Panel{Dock=DockStyle.Fill,AutoScroll=true};var inspector=inspectorPanel=new Panel{Dock=DockStyle.Fill,AutoScroll=true};workspace.Controls.Add(library,0,0);workspace.Controls.Add(canvas,1,0);workspace.Controls.Add(inspector,2,0);canvas.Dock=DockStyle.Fill;Controls.Add(workspace);workspace.BringToFront();
 canvas.Controls.Add(exactPreview);exactPreview.Click+=(o,e)=>HideExactPreview();
 batchPanel.BackColor=BackColor;batchJobs.BackColor=surface;batchJobs.ForeColor=ForeColor;batchPanel.Controls.Add(batchJobs);batchStop=ButtonAt(batchPanel,"Back to editing",12,0,260,()=>{if(busy){batchStopping=true;batchStop.Text="Stopping after current clip...";}else batchPanel.Visible=false;});batchStop.Dock=DockStyle.Bottom;Controls.Add(batchPanel);batchPanel.BringToFront();
 LabelAt(library,"PRESET LIBRARY",12,12,232);Place(library,presets,12,42,232);LabelAt(library,"Preset name",12,82,232);Place(library,presetName,12,108,232);LabelAt(library,"Game / export folder",12,146,232);Place(library,gameName,12,172,232);
 ButtonAt(library,"Save",12,212,108,()=>SavePreset(false));ButtonAt(library,"Save as...",130,212,114,()=>SavePreset(true));
 ButtonAt(library,"New",12,254,108,()=>{var menu=new ContextMenuStrip();foreach(string name in new[]{"Blank","Blurred gameplay","Facecam + gameplay"}){string value=name;menu.Items.Add(value,null,(o,e)=>NewLayout(LayoutLibrary.Starter(value)));}menu.Items.Add("Copy quick preset",null,(o,e)=>{var copy=LayoutLibrary.Copy(legacy);copy.Id=Guid.NewGuid().ToString("N");NewLayout(copy);});menu.Show(Cursor.Position);});
 ButtonAt(library,"Delete preset",130,254,114,()=>{if(builtIn>=0){message.Text="Built-in presets stay available. Save a named copy to create or delete your own version.";return;}if(MessageBox.Show(this,"Delete this saved preset? Your clips and exports stay in place.","Delete preset",MessageBoxButtons.YesNo,MessageBoxIcon.Question)!=DialogResult.Yes)return;LayoutLibrary.Delete(model.Id);saved=Snapshot();NewLayout(LayoutLibrary.Starter("Blurred gameplay"));});
 LabelAt(library,"ELEMENTS / TOP LAYER FIRST",12,306,232);Place(library,elements,12,336,232,174);
 ButtonAt(library,"Add crop...",12,520,108,CropMenu);ButtonAt(library,"Add text",130,520,114,()=>Add("Text"));ButtonAt(library,"Add image",12,560,108,()=>Add("Image"));ButtonAt(library,"Duplicate",130,560,114,Duplicate);ButtonAt(library,"Move up",12,600,108,()=>Reorder(1));ButtonAt(library,"Move down",130,600,114,()=>Reorder(-1));ButtonAt(library,"Delete element",12,640,232,DeleteElement);
 if(quickSettings!=null)quickSettingsButton=ButtonAt(library,"Quick preset settings",12,686,232,()=>{if(builtIn<0||!LeaveLayout())return;PausePlayback();int game=builtIn;var updated=quickSettings(game);if(updated!=null){saved=Snapshot();NewLayout(updated);builtIn=game;RefreshPresets();}});
 LabelAt(inspector,"ELEMENT / DRAG HANDLES TO RESIZE",12,12,370);Place(inspector,elementName,12,42,364);Place(inspector,visible,12,82,120);Place(inspector,locked,150,82,200);Place(inspector,fit,12,116,364);
 LabelAt(inspector,"SOURCE CROP / DRAG TO REFRAME",12,186,364);Place(inspector,crop,12,214,364,205);ButtonAt(inspector,"Reset source crop",12,426,364,()=>{if(Selected==null||Selected.Kind!="Video"||Selected.Locked)return;Edit(()=>{Selected.CropX=Selected.CropY=0;Selected.CropWidth=1920;Selected.CropHeight=1080;});});
 LabelAt(inspector,"POSITION AND SIZE",12,472,364);string[] names={"Left","Top","Width","Height"};for(int i=0;i<4;i++){int index=i,x=12+(i%2)*185,y=504+(i/2)*44;LabelAt(inspector,names[i],x,y,65);dimensions[i]=new NumericUpDown{Maximum=i%2==0?1080:1920,Minimum=i<2?0:16};Place(inspector,dimensions[i],x+66,y,106);dimensions[i].ValueChanged+=(o,e)=>{if(loading)return;Edit(()=>{var layer=Selected;int value=(int)dimensions[index].Value;if(index==0)layer.X=Math.Min(1080-layer.Width,value);if(index==1)layer.Y=Math.Min(1920-layer.Height,value);if(index==2)layer.Width=Math.Min(1080-layer.X,value);if(index==3)layer.Height=Math.Min(1920-layer.Y,value);});Inspect();};}
 LabelAt(inspector,"Blur",12,598,60);Place(inspector,blur,80,598,90);LabelAt(inspector,"Darkness %",196,598,100);Place(inspector,dark,300,598,76);LabelAt(inspector,"Text size",12,644,100);Place(inspector,fontSize,114,644,90);ButtonAt(inspector,"Text colour",218,642,158,()=>{if(Selected==null||Selected.Kind!="Text")return;using(var picker=new ColorDialog{Color=Color.FromArgb(Selected.Color)})if(picker.ShowDialog(this)==DialogResult.OK)Edit(()=>Selected.Color=picker.Color.ToArgb());});Place(inspector,words,12,686,364,92);
 ButtonAt(inspector,"Replace image",12,788,364,()=>{if(Selected==null||Selected.Kind!="Image")return;using(var picker=new OpenFileDialog{Filter="Images|*.png;*.jpg;*.jpeg;*.bmp"})if(picker.ShowDialog(this)==DialogResult.OK){string asset=LayoutLibrary.ImportImage(picker.FileName);Edit(()=>Selected.Asset=asset);}});
 Place(inspector,autoFeed,12,146,364,28);autoFeed.CheckedChanged+=(o,e)=>{if(loading)return;Edit(()=>{Selected.AutoFeed=autoFeed.Checked;if(Selected.AutoFeed)Selected.Fit=false;});Inspect();};
 presets.SelectionChangeCommitted+=(o,e)=>ChoosePreset();
 presetName.MaxLength=gameName.MaxLength=elementName.MaxLength=60;
 presetName.TextChanged+=(o,e)=>{if(!loading){Checkpoint();model.Name=presetName.Text;Changed(false);}};gameName.TextChanged+=(o,e)=>{if(!loading){Checkpoint();model.Game=gameName.Text;Changed(false);}};
 elements.SelectedIndexChanged+=(o,e)=>{if(!loading&&elements.SelectedItem!=null){selectedId=((LayoutElement)elements.SelectedItem).Id;Inspect();Changed(false);}};
 elementName.TextChanged+=(o,e)=>Edit(()=>Selected.Name=elementName.Text,true);words.TextChanged+=(o,e)=>Edit(()=>Selected.Text=words.Text);visible.CheckedChanged+=(o,e)=>Edit(()=>Selected.Visible=visible.Checked,true);locked.CheckedChanged+=(o,e)=>Edit(()=>Selected.Locked=locked.Checked,true);fit.CheckedChanged+=(o,e)=>Edit(()=>Selected.Fit=fit.Checked);blur.ValueChanged+=(o,e)=>Edit(()=>Selected.Blur=(int)blur.Value);dark.ValueChanged+=(o,e)=>Edit(()=>Selected.Darkness=(int)dark.Value);fontSize.ValueChanged+=(o,e)=>Edit(()=>Selected.FontSize=(int)fontSize.Value);
 foreach(var view in new[]{canvas,crop}){view.SelectElement=Select;view.BeginEdit=Checkpoint;view.Edited=()=>{Changed(false);Inspect();};}
 canvas.KeyDown+=(o,e)=>{if(simpleUI&&!editingLayout)return;if(e.KeyCode==Keys.Delete){DeleteElement();e.Handled=true;}else if(Selected!=null&&!Selected.Locked&&new[]{Keys.Left,Keys.Right,Keys.Up,Keys.Down}.Contains(e.KeyCode)){int step=e.Shift?10:1;Edit(()=>{Selected.X=Math.Max(0,Math.Min(1080-Selected.Width,Selected.X+(e.KeyCode==Keys.Left?-step:e.KeyCode==Keys.Right?step:0)));Selected.Y=Math.Max(0,Math.Min(1920-Selected.Height,Selected.Y+(e.KeyCode==Keys.Up?-step:e.KeyCode==Keys.Down?step:0)));});Inspect();e.Handled=true;}};
 KeyDown+=(o,e)=>{if(IsWorking){e.SuppressKeyPress=true;return;}if(modernUI&&section!="Editor"&&!(e.Control&&e.KeyCode==Keys.S))return;if(visualTimeline!=null&&visualTimeline.Focused&&e.Control&&(e.KeyCode==Keys.Z||e.KeyCode==Keys.Y)){UndoCut(e.KeyCode==Keys.Y);e.SuppressKeyPress=true;return;}if(e.Control&&e.KeyCode==Keys.S){if(modernUI)SaveProject(e.Shift);else SavePreset(e.Shift);e.SuppressKeyPress=true;}else if(e.Control&&(e.KeyCode==Keys.Z||e.KeyCode==Keys.Y)&&!(ActiveControl is TextBox)){Undo(e.KeyCode==Keys.Y);e.SuppressKeyPress=true;}};
 AllowDrop=true;DragEnter+=(o,e)=>{if(!IsWorking&&e.Data.GetDataPresent(DataFormats.FileDrop))e.Effect=DragDropEffects.Copy;};DragDrop+=async(o,e)=>{try{if(IsWorking)return;if(modernUI)await NavigateSection("Editor");await ImportClips((string[])e.Data.GetData(DataFormats.FileDrop));}catch(Exception ex){message.Text=ex.Message;}};
 FormClosing+=(o,e)=>{if(!AppClosing&&hideToTray!=null&&e.CloseReason==CloseReason.UserClosing){e.Cancel=true;hideToTray();return;}if(IsWorking){e.Cancel=true;return;}StopPreview();if(!AppClosing)e.Cancel=!PreserveProjectOnExit()||!CloseSections();};FormClosed+=(o,e)=>{PausePlayback();HideExactPreview();frameRefreshTimer.Dispose();playbackTimer.Dispose();if(frame!=null)frame.Dispose();};
 RefreshPresets();Changed(true);UpdateTimeline();message.Text="Drag to arrange. Use source handles to crop. Save as makes an independent preset.";
 if(starting.Game=="Valorant")message.Text="Valorant kill-feed crops can hide empty rows automatically. Adjust the source crop for your HUD scale.";
 Shown+=async(o,e)=>{if(!String.IsNullOrEmpty(source))await LoadClip(source);else await ShowReference();};
 }
 }
}

partial class Studio {
 // Normalized 1080p personal-kill HUD region; never a skin-specific image template.
 public static int[] HighlightBannerCrop(){return new[]{840,740,240,240};}
 public class KillBannerDetector {
 const int Size=96;
 readonly int sensitivity;readonly Queue<byte[]> history=new Queue<byte[]>();
 byte[] active;int absent;double pending=-1,lastEvent=-10;
 public readonly List<double> Events=new List<double>();
 public KillBannerDetector(int sensitivity){if(sensitivity<0||sensitivity>2)throw new ArgumentOutOfRangeException("sensitivity");this.sensitivity=sensitivity;}
 static bool Near(byte[] map,int x,int y){for(int dy=-1;dy<=1;dy++)for(int dx=-1;dx<=1;dx++)if(map[(y+dy)*Size+x+dx]!=0)return true;return false;}
 public void Sample(byte[] rgb,double at){
 if(rgb.Length!=Size*Size*3)throw new IOException("Incomplete kill-banner sample.");
 // RGB contrast preserves equally bright coloured edges. No skull, hue, skin name or OCR dependency.
 var edges=new byte[Size*Size];int contrast=new[]{24,36,48}[sensitivity];
 for(int y=2;y<Size-2;y++)for(int x=2;x<Size-2;x++){int k=(y*Size+x)*3,difference=0;for(int c=0;c<3;c++)difference=Math.Max(difference,Math.Max(Math.Abs(rgb[k+c-3]-rgb[k+c+3]),Math.Abs(rgb[k+c-Size*3]-rgb[k+c+Size*3])));if(difference>=contrast)edges[y*Size+x]=1;}
 history.Enqueue(edges);int needed=sensitivity+2;while(history.Count>needed)history.Dequeue();if(history.Count<needed)return;
 var stable=new byte[Size*Size];var sectors=new int[8];int inside=0,outside=0,centre=0,matched=0;
 for(int y=2;y<Size-2;y++)for(int x=2;x<Size-2;x++){
 int k=y*Size+x;if(edges[k]==0||!history.All(h=>Near(h,x,y)))continue;
 double dx=x-47.5,dy=y-47.5,r2=dx*dx+dy*dy;
 if(r2<=36*36){stable[k]=1;inside++;if(r2<18*18)centre++;else sectors[Math.Min(7,(int)((Math.Atan2(dy,dx)+Math.PI)*4/Math.PI))]++;if(active!=null&&Near(active,x,y))matched++;}else if(r2>=42*42)outside++;
 }
 // Persistent, centrally concentrated detail rejects flashes, flat bars and diffuse scene texture.
 bool present=inside>=new[]{40,65,90}[sensitivity]&&inside<2300&&centre>=6&&sectors.Count(n=>n>=4)>=new[]{4,5,6}[sensitivity]&&inside/4072.0>outside/2922.0*new[]{1.1,1.35,1.8}[sensitivity]+.004;
 if(!present){pending=-1;if(++absent>=2)active=null;return;}absent=0;
 bool changed=active==null||matched/(double)Math.Max(1,inside)<.62;
 if(changed){if(pending<0)pending=Math.Max(0,at-(needed-1)*.25);if(at-pending>=.5){if(pending-lastEvent>=2){Events.Add(pending);lastEvent=pending;}active=stable;pending=-1;}}
 else pending=-1;
 }
 }

 // Windows OCR runs in one local helper per scan; only a reusable cropped frame is written.
 public static string RocketEvent(string text){
  foreach(string line in (text??"").ToUpperInvariant().Split('\n')){
   string value=System.Text.RegularExpressions.Regex.Replace(line,@"[^A-Z ]"," ");value=System.Text.RegularExpressions.Regex.Replace(value,@"\s+"," ").Trim();
   if(value=="GOAL"||value=="AERIAL GOAL"||value=="BACKWARDS GOAL"||value=="LONG GOAL")return "Goals";
   if(value=="SAVE"||value=="EPIC SAVE")return "Saves";
   if(value=="ASSIST")return "Assists";
  }return "";
 }
 class RocketOcr:IDisposable {
  Process process;Task<string> errors;
  const string Script=@"$ErrorActionPreference='Stop'
Add-Type -AssemblyName System.Runtime.WindowsRuntime
[Windows.Globalization.Language,Windows.Globalization,ContentType=WindowsRuntime] | Out-Null
[Windows.Storage.Streams.IRandomAccessStream,Windows.Storage.Streams,ContentType=WindowsRuntime] | Out-Null
[Windows.Graphics.Imaging.SoftwareBitmap,Windows.Foundation,ContentType=WindowsRuntime] | Out-Null
[Windows.Media.Ocr.OcrResult,Windows.Foundation,ContentType=WindowsRuntime] | Out-Null
[Windows.Media.Ocr.OcrEngine,Windows.Foundation,ContentType=WindowsRuntime] | Out-Null
[Windows.Graphics.Imaging.BitmapDecoder,Windows.Foundation,ContentType=WindowsRuntime] | Out-Null
[Windows.Storage.StorageFile,Windows.Storage,ContentType=WindowsRuntime] | Out-Null
$taskMethod=[System.WindowsRuntimeSystemExtensions].GetMethods() | Where-Object {$_.Name -eq 'AsTask' -and $_.IsGenericMethod -and $_.GetParameters().Count -eq 1 -and $_.GetParameters()[0].ParameterType.Name -eq 'IAsyncOperation`1'} | Select-Object -First 1
function Await($operation,$type){$task=$taskMethod.MakeGenericMethod($type).Invoke($null,@($operation));$task.GetAwaiter().GetResult()}
try {
$engine=[Windows.Media.Ocr.OcrEngine]::TryCreateFromLanguage([Windows.Globalization.Language]::new('en-US'))
if(!$engine){throw 'English Windows OCR is unavailable. Install English language OCR in Windows language settings.'}
[Console]::WriteLine('READY')
while($path=[Console]::ReadLine()){
 $stream=$null;$bitmap=$null
 try{
 $file=Await ([Windows.Storage.StorageFile]::GetFileFromPathAsync($path)) ([Windows.Storage.StorageFile])
 $stream=Await ($file.OpenAsync([Windows.Storage.FileAccessMode]::Read)) ([Windows.Storage.Streams.IRandomAccessStream])
 $decoder=Await ([Windows.Graphics.Imaging.BitmapDecoder]::CreateAsync($stream)) ([Windows.Graphics.Imaging.BitmapDecoder])
 $bitmap=Await ($decoder.GetSoftwareBitmapAsync()) ([Windows.Graphics.Imaging.SoftwareBitmap])
 $result=Await ($engine.RecognizeAsync($bitmap)) ([Windows.Media.Ocr.OcrResult])
 [Console]::WriteLine([Convert]::ToBase64String([Text.Encoding]::UTF8.GetBytes(($result.Lines | ForEach-Object {$_.Text}) -join ""`n"")))
 }finally{if($bitmap){$bitmap.Dispose()};if($stream){$stream.Dispose()}}
}
}catch{[Console]::WriteLine('ERROR: '+$_.Exception.Message);exit 1}
";
  public RocketOcr(){
   process=new Process{StartInfo=new ProcessStartInfo(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.System),@"WindowsPowerShell\v1.0\powershell.exe"),"-NoProfile -NonInteractive -EncodedCommand "+Convert.ToBase64String(Encoding.Unicode.GetBytes(Script))){UseShellExecute=false,CreateNoWindow=true,RedirectStandardInput=true,RedirectStandardOutput=true,RedirectStandardError=true}};
   try{if(autoRenderGuard==null)process.Start();else autoRenderGuard.Start(process);errors=process.StandardError.ReadToEndAsync();if(Response()!="READY")throw new IOException("Windows OCR could not start.");}catch{Dispose();throw;}
  }
  string Response(){var read=process.StandardOutput.ReadLineAsync();if(!read.Wait(30000))throw new IOException("Windows OCR timed out. Full source retained; Auto Export will retry.");string line=read.Result;if(line==null||line.StartsWith("ERROR:"))throw new IOException(line??"Windows OCR stopped. Check English OCR availability in Windows Settings.");return line;}
  public string Read(string path){process.StandardInput.WriteLine(path);process.StandardInput.Flush();return Encoding.UTF8.GetString(Convert.FromBase64String(Response()));}
  public void Dispose(){if(process==null)return;try{if(!process.HasExited)process.Kill();}catch(InvalidOperationException){}process.Dispose();process=null;}
 }
 static List<HighlightMoment> ScanRocketEvents(string path,string[] selected,Action<int> progress){
  string identity=HighlightIdentity(path),work=Path.Combine(Path.GetTempPath(),"VerticalStudio-Rocket-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(work);
  try{using(var hold=new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.Read))using(var guard=new AutoRenderGuard(RunningGameReason))using(var ocr=new RocketOcr()){
   double length=BatchDuration(path);var events=new List<double>();var cues=new List<EventCue>();string previous="";double last=-10;
   // Upper-centre personal stat notification area, normalized from 16:9 footage.
   using(var process=Run("ffmpeg7","-threads 2 "+Input(path,0,0)+"-filter_threads 1 -vf "+Q("fps=2:start_time=0,scale=1920:1080:flags=fast_bilinear,crop=960:360:480:100,scale=640:240,format=bgr24")+" -an -f rawvideo pipe:1")){
    var error=process.StandardError.ReadToEndAsync();try{using(var reader=new BinaryReader(process.StandardOutput.BaseStream)){int frame=0;while(true){byte[] bytes=reader.ReadBytes(640*240*3);if(bytes.Length==0)break;if(bytes.Length!=640*240*3)throw new IOException("Incomplete Rocket League scan frame.");string image=Path.Combine(work,"frame.png");using(var bitmap=new Bitmap(640,240,System.Drawing.Imaging.PixelFormat.Format24bppRgb)){var data=bitmap.LockBits(new Rectangle(0,0,640,240),System.Drawing.Imaging.ImageLockMode.WriteOnly,bitmap.PixelFormat);try{System.Runtime.InteropServices.Marshal.Copy(bytes,0,data.Scan0,bytes.Length);}finally{bitmap.UnlockBits(data);}bitmap.Save(image,System.Drawing.Imaging.ImageFormat.Png);}
     string kind=RocketEvent(ocr.Read(image));double at=frame++/2.0;if(kind!=""&&kind!=previous&&at-last>=2&&selected.Contains(kind)){events.Add(at);cues.Add(new EventCue{Time=at,Kind=kind});last=at;}previous=kind;progress((int)Math.Min(99,at*100/length));if(events.Count>20000)throw new IOException("Too many Rocket League events; split the recording.");}
     if(frame==0)throw new IOException("No readable Rocket League frames.");}
     process.WaitForExit();if(guard.Reason!="")throw new OperationCanceledException(guard.Reason);if(process.ExitCode!=0)throw new IOException("Rocket League scan failed. "+error.Result);
    }finally{if(!process.HasExited)try{process.Kill();}catch{}}
   }ProjectStore.CheckSource(path,identity);progress(100);var windows=HighlightWindows(events,length,5,3);foreach(var window in windows)window.Cues=cues.Where(c=>c.Time>=window.Start&&c.Time<window.End).ToList();return windows;
  }}finally{Directory.Delete(work,true);}
 }
 public class HighlightMoment {
 public List<EventCue> Cues=new List<EventCue>();
 public double Start,End;public int Events;public bool Keep;
 public HighlightMoment(){}public HighlightMoment(double start,double end,int events){Start=start;End=end;Events=events;}
 }
 // One streaming, low-resolution HUD sample twice a second; no frame files or cloud service.
 public class HighlightDetector {
 List<byte[]> previous=new List<byte[]>();double pending=-1,lastEvent=-10;int stable;
 public readonly List<double> Events=new List<double>();
 static byte[] Signature(byte[] frame,int row){var result=new byte[1480];for(int i=0;i<1480;i++){int k=(row*1480+i)*3;int low=Math.Min(frame[k],Math.Min(frame[k+1],frame[k+2])),high=Math.Max(frame[k],Math.Max(frame[k+1],frame[k+2]));result[i]=(byte)(low>170&&high-low<50?1:0);}return result;}
 static bool Same(byte[] a,byte[] b){int union=0,different=0;for(int i=0;i<a.Length;i++){if(a[i]!=0||b[i]!=0)union++;if(a[i]!=b[i])different++;}return union>0&&different/(double)union<.45;}
 public void Sample(byte[] frame,double at){
 if(frame.Length!=22200)throw new IOException("Incomplete kill-feed sample.");var rows=new List<byte[]>();for(int r=0;r<5;r++)if(FeedRow(frame,r))rows.Add(Signature(frame,r));
 bool changed=rows.Count>previous.Count||rows.Any(r=>!previous.Any(p=>Same(r,p)));
 if(rows.Count==0){pending=-1;stable=0;}else if(changed){if(pending<0){pending=at;stable=1;}}else if(pending>=0){stable++;}
 if(pending>=0&&stable>=2){if(pending-lastEvent>=2){Events.Add(pending);lastEvent=pending;}pending=-1;stable=0;}
 previous=rows;
 }
 }
 public static List<HighlightMoment> HighlightWindows(IEnumerable<double> events,double length,double before,double after){
 if(length<=0||Double.IsNaN(length)||Double.IsInfinity(length)||before<0||after<=0)throw new IOException("Invalid highlight timing.");
 var merged=new List<HighlightMoment>();foreach(double at in events.OrderBy(x=>x)){if(at<0||at>=length)continue;double start=Math.Max(0,at-before),end=Math.Min(length,at+after);var last=merged.LastOrDefault();if(last!=null&&start<=last.End){last.End=Math.Max(last.End,end);last.Events++;}else merged.Add(new HighlightMoment(start,end,1));}
 var result=new List<HighlightMoment>();foreach(var item in merged)for(double start=item.Start;start<item.End;start+=90){var window=new HighlightMoment(start,Math.Min(item.End,start+90),item.Events);window.Cues=events.Where(at=>at>=window.Start&&at<window.End).Select(at=>new EventCue{Time=at,Kind="Kill"}).ToList();result.Add(window);}return result;
 }
 static string HighlightIdentity(string path){var info=new FileInfo(path);return info.Length+"|"+info.LastWriteTimeUtc.Ticks;}
 static string HighlightGuard(System.Threading.CancellationToken token){return token.IsCancellationRequested?"Highlight task cancelled.":RunningGameReason();}
 static List<HighlightMoment> ScanHighlights(string path,string identity,int[] settings,double before,double after,System.Threading.CancellationToken token,Action<int> progress){
 return ScanHighlightCues(path,identity,new[]{settings[3],settings[4],settings[5],settings[6]},false,1,before,after,token,progress);
 }
 static List<HighlightMoment> ScanHighlightCues(string path,string identity,int[] crop,bool banner,int sensitivity,double before,double after,System.Threading.CancellationToken token,Action<int> progress){
 using(var hold=new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.Read))using(var guard=new AutoRenderGuard(()=>HighlightGuard(token))){
 if(HighlightIdentity(path)!=identity)throw new IOException("The VOD changed. Open the finished recording again.");double length=BatchDuration(path);
 if(crop==null||crop.Length!=4||crop[0]<0||crop[1]<0||crop[2]<=0||crop[3]<=0||(long)crop[0]+crop[2]>1920||(long)crop[1]+crop[3]>1080)throw new IOException("Keep the detection crop inside 1920 x 1080.");
 var detector=new HighlightDetector();var badge=new KillBannerDetector(sensitivity);var events=banner?badge.Events:detector.Events;int fps=banner?4:2,bytes=banner?27648:22200;
 string filter="fps="+fps+":start_time=0,scale=1920:1080:flags=fast_bilinear,crop="+crop[2]+":"+crop[3]+":"+crop[0]+":"+crop[1]+",scale="+(banner?"96:96":"148:50")+":flags=area,format=rgb24";
 using(var process=Run("ffmpeg7","-threads 2 "+Input(path,0,0)+"-filter_threads 1 -vf "+Q(filter)+" -an -f rawvideo pipe:1")){
 try{process.PriorityClass=ProcessPriorityClass.BelowNormal;}catch{}var error=process.StandardError.ReadToEndAsync();
 try{using(var reader=new BinaryReader(process.StandardOutput.BaseStream)){int frame=0;while(true){token.ThrowIfCancellationRequested();var pixels=reader.ReadBytes(bytes);if(pixels.Length==0)break;if(banner)badge.Sample(pixels,frame/(double)fps);else detector.Sample(pixels,frame/(double)fps);frame++;if(frame%(fps*5)==0)progress((int)Math.Min(99,frame*100.0/fps/length));if(events.Count>20000)throw new IOException("Too much HUD activity. Split the VOD into shorter recordings or adjust the detection crop.");}if(frame==0)throw new IOException("The recording has no readable video frames.");}
 process.WaitForExit();token.ThrowIfCancellationRequested();if(guard.Reason!="")throw new OperationCanceledException(guard.Reason);if(process.ExitCode!=0)throw new IOException("VOD scan failed. "+error.Result);
 }finally{if(!process.HasExited)try{process.Kill();}catch{} }
 }
 if(HighlightIdentity(path)!=identity)throw new IOException("The VOD changed during scanning.");progress(100);var windows=HighlightWindows(events,length,before,after);if(!banner)foreach(var window in windows)foreach(var cue in window.Cues)cue.Kind="Kill-feed activity";return windows;
 }}
 static List<HighlightMoment> SelectedHighlights(IEnumerable<HighlightMoment> moments,double length){
 var result=new List<HighlightMoment>();foreach(var item in moments.Where(m=>m.Keep).OrderBy(m=>m.Start)){
 if(Double.IsNaN(item.Start)||Double.IsNaN(item.End)||Double.IsInfinity(item.Start)||Double.IsInfinity(item.End)||item.Start<0||item.End>length||item.End-item.Start<.1)throw new IOException("Each kept moment needs valid start/end times inside the VOD (at least 0.1 seconds).");
 var last=result.LastOrDefault();if(last!=null&&item.Start<=last.End)last.End=Math.Max(last.End,item.End);else result.Add(new HighlightMoment(item.Start,item.End,item.Events));}
 if(result.Count==0)throw new IOException("Review a moment and tick Keep before exporting.");return result;
 }
 static string ExportHighlights(string path,string identity,IEnumerable<HighlightMoment> moments,CanvasPreset preset,int[] legacy,string exports,System.Threading.CancellationToken token,Action<int> progress){
 using(var hold=new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.Read))using(var guard=new AutoRenderGuard(()=>HighlightGuard(token))){
 if(HighlightIdentity(path)!=identity)throw new IOException("The VOD changed. Scan the finished recording again.");var selected=SelectedHighlights(moments,BatchDuration(path));
 string work=Path.Combine(Path.GetTempPath(),"VerticalStudio-Reel-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(work);
 try{
 double total=selected.Sum(m=>m.End-m.Start),finished=0;var parts=new List<string>();
 foreach(var item in selected){token.ThrowIfCancellationRequested();string part=Path.Combine(work,"part-"+parts.Count+".mp4");double offset=finished;
 Action<int> report=p=>progress((int)Math.Min(94,95*(offset+(item.End-item.Start)*p/100.0)/total));
 if(preset==null)Render(path,0,legacy,item.Start,item.End-item.Start,part,false,false,report);else RenderLayout(path,preset,item.Start,item.End-item.Start,part,false,false,report);
 parts.Add(part);finished+=item.End-item.Start;
 }
 string list=Path.Combine(work,"parts.txt"),joined=Path.Combine(work,"reel.mp4");File.WriteAllLines(list,parts.Select(p=>"file '"+Path.GetFileName(p)+"'"),new UTF8Encoding(false));
 // All segments use the same layout and software encoder. Re-encode audio to normalize AAC joins.
 using(var process=Run("ffmpeg7","-nostdin -loglevel error -f concat -safe 1 -i "+Q(list)+" -map 0:v:0 -map 0:a:0? -c:v copy -c:a aac -b:a 256k -movflags +faststart "+Q(joined))){var error=process.StandardError.ReadToEndAsync();process.StandardOutput.ReadToEnd();process.WaitForExit();token.ThrowIfCancellationRequested();if(guard.Reason!="")throw new OperationCanceledException(guard.Reason);if(process.ExitCode!=0)throw new IOException("Could not join the reel. "+error.Result);}
 if(!File.Exists(joined)||new FileInfo(joined).Length==0)throw new IOException("No reel was produced.");
 string folder=Path.Combine(exports,"Valorant");Directory.CreateDirectory(folder);string name="Valorant - Highlights - "+DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss"),destination=Path.Combine(folder,name+".mp4");int suffix=2;while(File.Exists(destination))destination=Path.Combine(folder,name+" ("+(suffix++)+").mp4");
 // Copy to a private scratch file on the destination volume before the guarded, non-overwriting move.
 string scratch=Path.Combine(folder,Guid.NewGuid().ToString("N")+".tmp");try{File.Copy(joined,scratch);guard.Commit(()=>File.Move(scratch,destination));}finally{if(File.Exists(scratch))File.Delete(scratch);}progress(100);return destination;
 }finally{Directory.Delete(work,true);}
 }}
 partial class HighlightWindow:Form {
 public bool Working{get{return busy;}}
 public void PausePreview(){Stop();}
 readonly DataGridView grid=new DataGridView{Dock=DockStyle.Fill,AllowUserToAddRows=false,AllowUserToDeleteRows=false,RowHeadersVisible=false,MultiSelect=false,SelectionMode=DataGridViewSelectionMode.FullRowSelect,AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill};
 readonly PictureBox picture=new PictureBox{Dock=DockStyle.Fill,SizeMode=PictureBoxSizeMode.Zoom,BackColor=Color.Black};
 readonly LayoutCanvas portrait=new LayoutCanvas{Dock=DockStyle.Fill,Interactive=false};
 readonly Panel controls=new Panel{Dock=DockStyle.Top,Height=152},review=new Panel{Dock=DockStyle.Bottom,Height=116};
 readonly Label status=new Label{Dock=DockStyle.Bottom,Height=50,Padding=new Padding(10),ForeColor=Color.Aquamarine};
 readonly ProgressBar progress=new ProgressBar{Dock=DockStyle.Bottom,Height=6};
 readonly NumericUpDown before=new NumericUpDown{Minimum=0,Maximum=60,Value=8},after=new NumericUpDown{Minimum=1,Maximum=60,Value=4};
 readonly NumericUpDown start=new NumericUpDown{DecimalPlaces=2,Maximum=999999},end=new NumericUpDown{DecimalPlaces=2,Maximum=999999};
 readonly ComboBox presets=new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList};
 readonly ComboBox cue=new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList},sensitivity=new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList};
 readonly int[][] crops={HighlightBannerCrop(),new int[4]};int cropMode;
 readonly TrackBar timeline=new TrackBar{Minimum=0,Maximum=10000,TickStyle=TickStyle.None,AutoSize=false};
 readonly CheckBox showCrop=new CheckBox{Text="Show scan area",Checked=true};
 readonly Label clock=new Label{AutoSize=false};readonly PreviewSoundControls sound=new PreviewSoundControls();
 readonly Timer timer=new Timer{Interval=33},seekTimer=new Timer{Interval=200};
 readonly NumericUpDown[] detection=new NumericUpDown[4];
 readonly Button open,scan,cancel,play,export,add,remove,apply;readonly int[] settings;
 string source="",identity="",output="";double duration,position;bool busy,loading,dirty,reading;int revision;Bitmap frame;LayoutPlayback playback;System.Threading.CancellationTokenSource cancellation;
 HighlightMoment Selected{get{return grid.CurrentRow==null?null:grid.CurrentRow.Tag as HighlightMoment;}}
 List<HighlightMoment> Moments{get{return grid.Rows.Cast<DataGridViewRow>().Select(r=>(HighlightMoment)r.Tag).ToList();}}
 Button B(Control host,string text,int x,int y,int w,Action action){var b=new Button{Text=text,Bounds=new Rectangle(x,y,w,30),FlatStyle=FlatStyle.Flat,BackColor=Color.FromArgb(45,58,74),ForeColor=Color.White};host.Controls.Add(b);b.Click+=(o,e)=>{try{action();}catch(Exception ex){status.Text=ex.Message;}};return b;}
 void L(Control host,string text,int x,int y,int w){host.Controls.Add(new Label{Text=text,Bounds=new Rectangle(x,y,w,24)});}
 void N(Control host,NumericUpDown n,int x,int y,int w){n.SetBounds(x,y,w,28);host.Controls.Add(n);}
 public HighlightWindow(CanvasPreset current){
 Text="Create highlight reel / Valorant";ClientSize=new Size(1120,780);MinimumSize=new Size(1040,720);StartPosition=FormStartPosition.CenterParent;Font=new Font("Segoe UI",10);BackColor=Color.FromArgb(18,23,32);ForeColor=Color.WhiteSmoke;Icon=StudioIcon(SystemInformation.IconSize);settings=Read(0);
 Controls.Add(status);Controls.Add(progress);Controls.Add(review);Controls.Add(controls);
 var split=new SplitContainer{Width=ClientSize.Width,Dock=DockStyle.Fill,SplitterDistance=350,FixedPanel=FixedPanel.Panel1};Controls.Add(split);split.BringToFront();split.Panel1.Controls.Add(grid);
 var tabs=new TabControl{Dock=DockStyle.Fill};var original=new TabPage("VOD preview");original.Controls.Add(picture);var layout=new TabPage("Reel layout (preview)");layout.Controls.Add(portrait);tabs.TabPages.AddRange(new[]{original,layout});split.Panel2.Controls.Add(tabs);
 grid.BackgroundColor=BackColor;grid.DefaultCellStyle.BackColor=Color.FromArgb(35,43,56);grid.DefaultCellStyle.ForeColor=ForeColor;grid.Columns.Add(new DataGridViewCheckBoxColumn{Name="Keep",HeaderText="Keep",FillWeight=55});grid.Columns.Add("Start","Start (s)");grid.Columns.Add("End","End (s)");grid.Columns.Add("Events","Cues");for(int i=1;i<4;i++)grid.Columns[i].ReadOnly=true;
 grid.CurrentCellDirtyStateChanged+=(o,e)=>{if(grid.IsCurrentCellDirty)grid.CommitEdit(DataGridViewDataErrorContexts.Commit);};grid.CellValueChanged+=(o,e)=>{if(!loading&&e.RowIndex>=0&&e.ColumnIndex==0){((HighlightMoment)grid.Rows[e.RowIndex].Tag).Keep=Convert.ToBoolean(grid.Rows[e.RowIndex].Cells[0].Value);dirty=true;Summary();}};grid.SelectionChanged+=(o,e)=>SelectMoment();
 open=B(controls,"Open Valorant VOD",10,8,174,()=>Open());scan=B(controls,"Scan again",194,8,110,()=>Scan());cancel=B(controls,"Cancel task",314,8,110,()=>{if(cancellation!=null)cancellation.Cancel();});cancel.Enabled=false;
 L(controls,"Before (s)",440,12,82);N(controls,before,522,8,62);L(controls,"After (s)",595,12,75);N(controls,after,670,8,62);L(controls,"Output preset",750,12,100);presets.SetBounds(852,8,170,28);controls.Controls.Add(presets);presets.Items.Add("Valorant (built-in)");if(current!=null){current.Name="Current layout (copy)";presets.Items.Add(current);}foreach(var p in LayoutLibrary.List().Where(p=>p.Game=="Valorant"))presets.Items.Add(p);presets.SelectedIndex=current==null?0:1;presets.SelectedIndexChanged+=(o,e)=>UpdateLayout();
 L(controls,"Scan area (1920 x 1080):",10,48,240);string[] names={"Left","Top","Width","Height"};for(int i=0;i<4;i++){crops[1][i]=settings[i+3];L(controls,names[i],255+i*155,48,62);detection[i]=new NumericUpDown{Maximum=i%2==0?1920:1080,Value=crops[0][i]};N(controls,detection[i],318+i*155,44,82);detection[i].ValueChanged+=(o,e)=>picture.Invalidate();}
 showCrop.SetBounds(875,44,145,30);controls.Controls.Add(showCrop);showCrop.CheckedChanged+=(o,e)=>picture.Invalidate();picture.Paint+=(o,e)=>{if(frame==null||!showCrop.Checked)return;float scale=Math.Min(picture.ClientSize.Width/1920f,picture.ClientSize.Height/1080f),x=(picture.ClientSize.Width-1920*scale)/2,y=(picture.ClientSize.Height-1080*scale)/2;using(var pen=new Pen(Color.Orange,2))e.Graphics.DrawRectangle(pen,x+(float)detection[0].Value*scale,y+(float)detection[1].Value*scale,(float)detection[2].Value*scale,(float)detection[3].Value*scale);};
 L(controls,"Find using",10,87,88);cue.SetBounds(100,82,230,28);cue.Items.AddRange(new object[]{"Personal kill banner","Kill feed (fallback)"});cue.SelectedIndex=0;controls.Controls.Add(cue);cue.SelectedIndexChanged+=(o,e)=>{for(int i=0;i<4;i++){crops[cropMode][i]=(int)detection[i].Value;detection[i].Value=crops[cue.SelectedIndex][i];}cropMode=cue.SelectedIndex;sensitivity.Enabled=cropMode==0;picture.Invalidate();};
 L(controls,"Sensitivity",345,87,90);sensitivity.SetBounds(435,82,145,28);sensitivity.Items.AddRange(new object[]{"More candidates","Balanced","Fewer candidates"});sensitivity.SelectedIndex=1;controls.Controls.Add(sensitivity);
 B(controls,"Reset scan area",595,81,145,()=>{var area=cue.SelectedIndex==0?HighlightBannerCrop():new[]{settings[3],settings[4],settings[5],settings[6]};for(int i=0;i<4;i++)detection[i].Value=area[i];});
 L(controls,"Banner scan uses shape/contrast over time, not skin artwork. Candidates can be wrong or missed: review and choose Keep.",10,122,1090);
 L(review,"Start (s)",10,9,70);N(review,start,84,6,94);L(review,"End (s)",190,9,64);N(review,end,255,6,94);apply=B(review,"Apply times",361,6,110,ApplyTimes);add=B(review,"Add moment",483,6,120,AddMoment);remove=B(review,"Remove",615,6,90,RemoveMoment);export=B(review,"Export kept moments",718,6,190,()=>Export());B(review,"Show files",920,6,90,()=>{if(output!=""&&File.Exists(output))Process.Start("explorer.exe","/select,"+Q(output));});
 play=B(review,"Play",10,45,90,TogglePlay);sound.SetBounds(110,45,350,36);review.Controls.Add(sound);sound.Apply=(v,m)=>{if(playback!=null)playback.SetVolume(v,m);};timeline.SetBounds(470,46,540,30);timeline.Anchor=AnchorStyles.Top|AnchorStyles.Left|AnchorStyles.Right;review.Controls.Add(timeline);clock.SetBounds(10,84,1050,26);review.Controls.Add(clock);
 timeline.Scroll+=(o,e)=>{if(loading||busy)return;Stop();position=timeline.Value/10000.0*duration;UpdateClock();seekTimer.Stop();seekTimer.Start();};seekTimer.Tick+=(o,e)=>{seekTimer.Stop();ShowFrame();};timer.Tick+=(o,e)=>Tick();
 FormClosing+=(o,e)=>{if(busy){e.Cancel=true;status.Text="Cancel the current task and wait before closing.";return;}if(dirty&&MessageBox.Show(this,"Discard this review? Your VOD and exported files stay unchanged.","Unsaved highlight review",MessageBoxButtons.YesNo,MessageBoxIcon.Question)!=DialogResult.Yes){e.Cancel=true;return;}Stop();};FormClosed+=(o,e)=>{Stop();timer.Dispose();seekTimer.Dispose();if(frame!=null)frame.Dispose();};SetupReviewCards();UpdateLayout();SetBusy(false);status.Text="Open a finished Valorant VOD to find potential highlights. Scans run only while configured games are closed.";
 }
 void UpdateLayout(){portrait.Model=presets.SelectedItem as CanvasPreset??LayoutLibrary.FromLegacy(0,projectLegacy??Read(0));portrait.Invalidate();}
 void SetBusy(bool value){busy=value;controls.Enabled=true;foreach(Control c in controls.Controls)c.Enabled=!value;sensitivity.Enabled=!value&&cue.SelectedIndex==0;cancel.Enabled=value;review.Enabled=grid.Enabled=!value;scan.Enabled=!value&&source!="";export.Enabled=!value&&source!="";play.Enabled=!value&&source!="";if(!value){if(grid.Rows.Count>0&&grid.CurrentRow==null)grid.CurrentCell=grid.Rows[0].Cells[0];SaveReview();}RefreshCards();}
 void Stop(){revision++;seekTimer.Stop();timer.Stop();if(playback!=null){playback.Dispose();playback=null;}play.Text="Play";}
 void Adopt(Bitmap image){var old=frame;frame=image;picture.Image=frame;portrait.Frame=frame;portrait.Invalidate();if(old!=null)old.Dispose();}
 void UpdateClock(){loading=true;timeline.Value=duration>0?Math.Min(10000,Math.Max(0,(int)(position*10000/duration))):0;loading=false;clock.Text=TimeSpan.FromSeconds(position).ToString(@"hh\:mm\:ss")+" / "+TimeSpan.FromSeconds(duration).ToString(@"hh\:mm\:ss")+"  |  Timeline covers the whole VOD. Play stops at the selected moment's end.";}
 async void ShowFrame(){if(source==""||busy||reading||playback!=null)return;reading=true;int version=revision;double at=position;try{var image=await ReadPreviewBitmap(source,Math.Min(at,Math.Max(0,duration-.05)));if(IsDisposed||version!=revision||playback!=null||busy)image.Dispose();else Adopt(image);}catch(Exception ex){if(!IsDisposed)status.Text=ex.Message;}finally{reading=false;if(!IsDisposed&&version!=revision&&!busy&&playback==null){seekTimer.Stop();seekTimer.Start();}}}
 void SelectMoment(){if(loading||busy||Selected==null)return;Stop();start.Value=(decimal)Selected.Start;end.Value=(decimal)Selected.End;position=Selected.Start;UpdateClock();ShowFrame();}
 void TogglePlay(){if(busy||source=="")return;if(playback!=null){Stop();return;}try{if(Selected!=null&&(position<Selected.Start||position>=Selected.End-.05))position=Selected.Start;else if(position>=duration-.05)position=0;revision++;seekTimer.Stop();playback=new LayoutPlayback(source,position);play.Text="Pause";timer.Start();}catch(Exception ex){status.Text=ex.Message;}}
 void Tick(){if(playback==null)return;double at;bool done;string error;var image=playback.Take(out at,out done,out error);if(image!=null){position=Math.Min(duration,at);Adopt(image);UpdateClock();}if(done||(Selected!=null&&position>=Selected.End)){Stop();if(error!="")status.Text=error;}}
 void Summary(){var kept=Moments.Where(m=>m.Keep).ToList();status.Text=grid.Rows.Count+" potential moments / "+kept.Count+" kept. Review and adjust before export. Overlapping kept ranges are joined once in reels. K Keep / S Skip / R Replay / arrows select.";SaveReview();RefreshCards();}
 void Row(HighlightMoment item){int n=grid.Rows.Add(item.Keep,item.Start.ToString("0.00"),item.End.ToString("0.00"),item.Events);grid.Rows[n].Tag=item;}
 void ApplyTimes(){if(Selected==null)return;double a=(double)start.Value,b=(double)end.Value;if(a<0||b>duration||b-a<.1)throw new IOException("Choose start/end inside the VOD, at least 0.1 seconds apart.");Selected.Start=a;Selected.End=b;grid.CurrentRow.Cells[1].Value=a.ToString("0.00");grid.CurrentRow.Cells[2].Value=b.ToString("0.00");dirty=true;SelectMoment();SaveReview();RefreshCards();}
 void AddMoment(){if(source=="")return;Stop();var item=new HighlightMoment(Math.Max(0,position-(double)before.Value),Math.Min(duration,position+(double)after.Value),0);loading=true;Row(item);grid.CurrentCell=grid.Rows[grid.Rows.Count-1].Cells[0];loading=false;dirty=true;SelectMoment();Summary();}
 void RemoveMoment(){if(Selected==null)return;Stop();grid.Rows.Remove(grid.CurrentRow);dirty=true;Summary();}
 bool Discard(){return !dirty||MessageBox.Show(this,"Replace the current review? Exported files and the VOD are preserved.","Highlight review",MessageBoxButtons.YesNo,MessageBoxIcon.Question)==DialogResult.Yes;}
 async void Open(){if(busy||!Discard())return;bool restoredReview=false;using(var picker=new OpenFileDialog{Filter="Video recordings|*.mp4;*.mov;*.mkv;*.webm",InitialDirectory=FolderSettings.Load().Clips}){if(picker.ShowDialog(this)!=DialogResult.OK)return;Stop();SetBusy(true);try{string path=picker.FileName;double length=await Task.Run(()=>BatchDuration(path));source=path;identity=HighlightIdentity(path);duration=length;position=0;Adopt(null);loading=true;grid.Rows.Clear();loading=false;dirty=false;Text="Create highlight reel / "+Path.GetFileName(path);UpdateClock();try{var cached=ReviewCache.Load(source,identity);if(cached!=null){RestoreProject(cached);restoredReview=true;}}catch(Exception ex){status.Text="Saved review unavailable: "+ex.Message;} }catch(Exception ex){status.Text=ex.Message;return;}finally{SetBusy(false);}if(!restoredReview)Scan();else status.Text="Saved review restored. No rescan needed. K Keep / S Skip / R Replay.";}}
 async void Scan(){if(busy||source==""||!Discard())return;Stop();var crop=detection.Select(n=>(int)n.Value).ToArray();bool banner=cue.SelectedIndex==0;int level=sensitivity.SelectedIndex;double lead=(double)before.Value,tail=(double)after.Value;SetBusy(true);cancellation=new System.Threading.CancellationTokenSource();progress.Value=0;status.Text="Scanning "+(banner?"personal kill banners":"kill-feed activity")+" locally... Cancel leaves the existing review intact.";var report=new Progress<int>(p=>{if(!IsDisposed)progress.Value=Math.Max(0,Math.Min(100,p));});
 try{var results=await Task.Run(()=>ScanHighlightCues(source,identity,crop,banner,level,lead,tail,cancellation.Token,p=>((IProgress<int>)report).Report(p)));loading=true;grid.Rows.Clear();foreach(var item in results)Row(item);loading=false;dirty=results.Count>0;status.Text=results.Count==0?"No candidates found. Check the scan area/sensitivity, try the feed fallback or add moments manually.":results.Count+" potential moments found. Nothing is kept until you choose Keep.";}catch(Exception ex){status.Text=cancellation.IsCancellationRequested?"Scan cancelled. Existing review retained.":ex.Message;}finally{cancellation.Dispose();cancellation=null;SetBusy(false);SelectMoment();if(grid.Rows.Count==0)ShowFrame();}
 }
 async void Export(){if(busy||source=="")return;try{ApplyTimes();SelectedHighlights(Moments,duration);}catch(Exception ex){status.Text=ex.Message;return;}Stop();var moments=Moments.Select(m=>new HighlightMoment(m.Start,m.End,m.Events){Keep=m.Keep,Cues=(m.Cues??new List<EventCue>()).Select(c=>new EventCue{Time=c.Time,Kind=c.Kind}).ToList()}).ToList();var preset=presets.SelectedItem as CanvasPreset;if(preset!=null)preset=LayoutLibrary.Copy(preset);int[] builtIn=projectLegacy??Read(0);string exports=FolderSettings.Load().Exports;bool separate=exportMode.SelectedIndex==1;SetBusy(true);cancellation=new System.Threading.CancellationTokenSource();progress.Value=0;status.Text="Exporting kept moments locally. Cancel stops and removes unfinished output.";var report=new Progress<int>(p=>{if(!IsDisposed)progress.Value=Math.Max(0,Math.Min(100,p));});
 try{output=await Task.Run(()=>separate?ExportHighlightClips(source,identity,moments,preset,builtIn,exports,cancellation.Token,p=>((IProgress<int>)report).Report(p)):ExportHighlights(source,identity,moments,preset,builtIn,exports,cancellation.Token,p=>((IProgress<int>)report).Report(p)));dirty=false;status.Text="Saved "+Path.GetFileName(output)+". Use Show files to find it. Nothing was published.";}catch(Exception ex){status.Text=cancellation.IsCancellationRequested?"Export cancelled. Completed separate clips are kept; unfinished output is removed. "+ex.Message:ex.Message;}finally{cancellation.Dispose();cancellation=null;SetBusy(false);}
 }
 }
}

partial class Studio {
 public class PresetPreferences {public List<string> Favourites=new List<string>();}
 public static class PresetFavourites {
  public static List<string> Load(){string path=Path.Combine(LayoutLibrary.Root,"Library.json");if(!File.Exists(path))return new List<string>();var data=new JavaScriptSerializer().Deserialize<PresetPreferences>(File.ReadAllText(path));if(data==null||data.Favourites==null)throw new IOException("Cannot read preset favourites.");return data.Favourites.Distinct().ToList();}
  public static void Save(IEnumerable<string> values){Directory.CreateDirectory(LayoutLibrary.Root);string path=Path.Combine(LayoutLibrary.Root,"Library.json"),temp=path+".tmp";try{File.WriteAllText(temp,new JavaScriptSerializer().Serialize(new PresetPreferences{Favourites=values.Distinct().ToList()}),Encoding.UTF8);if(File.Exists(path))File.Replace(temp,path,null);else File.Move(temp,path);}finally{if(File.Exists(temp))File.Delete(temp);}}
 }
 class PresetCard:Button {
  public CanvasPreset Preset;public string Key;public bool Current,Favourite,BuiltIn;
  public PresetCard(){Size=new Size(276,174);FlatStyle=FlatStyle.Flat;FlatAppearance.BorderSize=0;BackColor=Color.FromArgb(28,35,47);ForeColor=Color.WhiteSmoke;Cursor=Cursors.Hand;Margin=new Padding(2,3,2,7);}
  protected override void OnPaint(PaintEventArgs e){var g=e.Graphics;g.Clear(Current?Color.FromArgb(35,66,67):BackColor);var box=new Rectangle(12,12,84,149);g.FillRectangle(Brushes.Black,box);int i=0;foreach(var layer in Preset.Elements.Where(x=>x.Visible)){var rect=new RectangleF(box.X+layer.X*box.Width/1080f,box.Y+layer.Y*box.Height/1920f,Math.Max(2,layer.Width*box.Width/1080f),Math.Max(2,layer.Height*box.Height/1920f));var colour=layer.Kind=="Text"?Color.FromArgb(226,187,105):layer.AutoFeed?Color.FromArgb(230,140,133):layer.Kind=="Image"?Color.FromArgb(177,150,218):layer.Locked?Color.FromArgb(38,49,67):i%2==0?Color.FromArgb(73,139,149):Color.FromArgb(71,180,161);using(var brush=new SolidBrush(colour))g.FillRectangle(brush,rect);using(var pen=new Pen(Color.FromArgb(160,210,215)))g.DrawRectangle(pen,rect.X,rect.Y,rect.Width,rect.Height);i++;}
   TextRenderer.DrawText(g,Preset.Name,Font,new Rectangle(108,14,156,62),ForeColor,TextFormatFlags.WordBreak|TextFormatFlags.EndEllipsis);TextRenderer.DrawText(g,(BuiltIn?"Built-in / protected":"My preset")+(Favourite?" / Starred":""),Font,new Rectangle(108,82,156,40),Color.Silver,TextFormatFlags.WordBreak);TextRenderer.DrawText(g,Current?"Selected":"Use preset",Font,new Rectangle(108,138,156,24),Color.Aquamarine);if(Current||Focused)using(var pen=new Pen(Color.Aquamarine,2))g.DrawRectangle(pen,1,1,Width-3,Height-3);
  }
 }
 partial class LayoutDesigner {
  bool modernUI,advancedProperties,sectionChanging;bool showPresetLibrary=true,managePresets;Panel presetDetails,presetHeader,homeSection;Label presetAssignment,homeResumeHint;Button presetToggle,managePresetButton,homeContinue,renamePresetButton,deletePresetButton;string section="Editor";
  Panel shell,sectionHost,sidebar,navBottom;readonly Dictionary<string,Button> navigation=new Dictionary<string,Button>();
  FlowLayoutPanel presetCards;ComboBox presetFilter;TextBox presetSearch;List<string> favourites=new List<string>();Button favouriteButton;
  Panel commonProperties,videoProperties,textProperties,imageProperties,preciseProperties;Button advancedButton;
  Publish publishSection;HighlightWindow highlightSection;ReviewInbox reviewInbox;Panel clipsSection;ListView clipsList;Label clipsHint;bool clipsReading;
  readonly Dictionary<string,Button> editorActions=new Dictionary<string,Button>();
  Button Existing(Control parent,string name){return parent.Controls.OfType<Button>().First(b=>b.Text==name);}
  void SetupModernUI(){
   modernUI=true;MinimumSize=new Size(1180,760);ClientSize=new Size(1380,900);
   foreach(var b in toolbar.Controls.OfType<Button>())editorActions[b.Text]=b;
   var old=Controls.Cast<Control>().ToArray();shell=new Panel{Dock=DockStyle.Fill};sidebar=new Panel{Dock=DockStyle.Left,Width=132,BackColor=Color.FromArgb(21,28,38)};Controls.Add(shell);Controls.Add(sidebar);shell.BringToFront();foreach(var c in old)shell.Controls.Add(c);
   sectionHost=new Panel{Dock=DockStyle.Fill,Visible=false,AutoScroll=true,BackColor=BackColor};shell.Controls.Add(sectionHost);
   LabelAt(sidebar,"VERTICAL\nSTUDIO",14,18,116);sidebar.Controls.OfType<Label>().First().Height=55;
   int y=82;foreach(string name in new[]{"Home","Clips","Editor","Highlights","Publishing","Ready to review"}){string target=name;navigation[name]=ButtonAt(sidebar,name,8,y,116,()=>Navigate(target));navigation[name].Height=40;y+=46;}
   navBottom=new Panel{Dock=DockStyle.Bottom,Height=234};sidebar.Controls.Add(navBottom);
   ButtonAt(navBottom,"Settings",8,190,116,()=>{if(!IsWorking)ConfigureApp(()=>{if(EditFolders(this))message.Text="Settings saved.";});});
   ButtonAt(navBottom,"Activity",8,148,116,()=>{StopPreview();using(var window=new ActivityWindow(FolderSettings.Load().StateFolder()))window.ShowDialog(this);});
   var hide=ButtonAt(navBottom,"Hide to tray",8,106,116,()=>{if(hideToTray!=null)hideToTray();});hide.Enabled=false;
   BuildCards();BuildInspector();SetupProjects();SetupGuides();presetToggle=ButtonAt(toolbar,"Presets",0,0,100,()=>{showPresetLibrary=!showPresetLibrary;ApplyModernUI();});editorActions["Presets"]=presetToggle;editorActions["Save project"]=ButtonAt(toolbar,"Save project",0,0,110,()=>SaveProject(false));ButtonAt(sidebar,"Welcome / setup",8,414,116,()=>{if(!IsWorking)ConfigureApp(()=>Welcome(this));});canvas.Snap=true;Resize+=(o,e)=>ArrangeModern();
   FormClosed+=(o,e)=>{if(publishSection!=null)publishSection.Dispose();if(highlightSection!=null)highlightSection.Dispose();};
   editorActions["Trim clip"]=ButtonAt(toolbar,"Trim clip",0,0,118,()=>{if(clip==""){message.Text="Open a clip first, then drag the timeline handles to choose what to keep.";return;}StopPreview();if(visualTimeline!=null)visualTimeline.Focus();message.Text="Drag the start and end handles below. Split and Delete section remove unwanted parts; your original stays unchanged.";});
   navigation["Editor"].BackColor=Color.FromArgb(39,91,85);RefreshCards();ArrangeModern();
  }
  void BuildCards(){
   var save=Existing(libraryPanel,"Save");var copy=Existing(libraryPanel,"Save as...");var create=Existing(libraryPanel,"New");var delete=Existing(libraryPanel,"Delete preset");
   libraryPanel.Controls.Clear();libraryPanel.AutoScroll=false;libraryPanel.BackColor=Color.FromArgb(22,29,40);
   var top=new Panel{Dock=DockStyle.Top,Height=166};presetHeader=top;LabelAt(top,"PRESETS",12,10,220);presetSearch=new TextBox{AccessibleName="Search presets"};LabelAt(top,"Search",12,42,54);Place(top,presetSearch,68,38,168);presetFilter=new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList,AccessibleName="Preset category"};presetFilter.Items.AddRange(new object[]{"All presets","Built-in","My presets","Favourites"});presetFilter.SelectedIndex=0;Place(top,presetFilter,12,75,276);presetSearch.Width=220;presetAssignment=new Label{Bounds=new Rectangle(12,110,276,52),ForeColor=Color.Aquamarine};top.Controls.Add(presetAssignment);
   var bottom=new Panel{Dock=DockStyle.Bottom,Height=114};presetDetails=new Panel{Dock=DockStyle.Fill,AutoScroll=true,AutoScrollMinSize=new Size(0,208),Visible=false};LabelAt(presetDetails,"Preset name",12,4,90);Place(presetDetails,presetName,104,2,184);LabelAt(presetDetails,"Game",12,38,80);Place(presetDetails,gameName,104,36,184);
   save.Dispose();save=ButtonAt(bottom,"Save preset",12,8,132,()=>SavePreset(builtIn>=0));copy.Text="Duplicate...";Place(bottom,copy,152,8,136,32);Place(presetDetails,create,12,76,132,32);
   renamePresetButton=ButtonAt(presetDetails,"Rename...",152,76,136,()=>{if(builtIn>=0){message.Text="Duplicate this built-in to give your own version a name.";return;}string name=AskName("Rename preset",model.Name);if(name==null)return;string previous=model.Name;model.Name=name;if(!SavePreset(false))model.Name=previous;RefreshPresets();});
   favouriteButton=ButtonAt(presetDetails,"Favourite",12,116,132,ToggleFavourite);delete.Text="Delete preset";deletePresetButton=delete;Place(presetDetails,delete,152,116,136,32);
   ButtonAt(presetDetails,"Auto Export presets",12,160,276,()=>ConfigureApp(()=>{AssignGames();RefreshCards();}));
   managePresetButton=ButtonAt(bottom,"Manage presets",12,48,276,()=>{managePresets=!managePresets;presetHeader.Visible=presetCards.Visible=!managePresets;presetDetails.Visible=managePresets;if(managePresets)presetDetails.BringToFront();else presetCards.BringToFront();managePresetButton.Text=managePresets?"Hide preset details":"Manage presets";});
   LabelAt(bottom,"Presets save layouts, not your video edits.",12,88,280);
   presetCards=new FlowLayoutPanel{Dock=DockStyle.Fill,AutoScroll=true,WrapContents=false,FlowDirection=FlowDirection.TopDown,Padding=new Padding(8,0,0,0)};
   libraryPanel.Controls.Add(presetCards);libraryPanel.Controls.Add(presetDetails);libraryPanel.Controls.Add(bottom);libraryPanel.Controls.Add(top);presetCards.BringToFront();presetSearch.TextChanged+=(o,e)=>RefreshCards();presetFilter.SelectedIndexChanged+=(o,e)=>RefreshCards();
   try{favourites=PresetFavourites.Load();}catch(Exception ex){message.Text=ex.Message;favouriteButton.Enabled=false;}
  }
  string CurrentPresetKey{get{return builtIn>=0?"builtin-"+builtIn:model.Id;}}
  string AutoPresetSummary(){
   try{if(!FolderSettings.Load().ExportsGame(model.Game))return "Auto Export / "+model.Game+": off in Settings";var rules=LayoutLibrary.Rules();var rule=rules.FirstOrDefault(r=>LayoutLibrary.Key(r.Game)==LayoutLibrary.Key(model.Game));
    if(rule!=null)return "Auto Export / "+model.Game+": "+LayoutLibrary.Load(rule.PresetId).Name;
    if(LayoutLibrary.Key(model.Game)==LayoutLibrary.Key("Valorant")||LayoutLibrary.Key(model.Game)==LayoutLibrary.Key("Rocket League"))return "Auto Export / "+model.Game+": built-in preset";
    return "Auto Export / "+model.Game+": not assigned";
   }catch{return "Auto Export assignments unavailable. Open Manage presets to check.";}
  }
  void BuildHome(){
   homeSection=new Panel{Dock=DockStyle.Fill,AutoScroll=true,Padding=new Padding(28),BackColor=BackColor};sectionHost.Controls.Add(homeSection);
   var heading=new Label{Text="Make your next clip",Font=new Font("Segoe UI",24,FontStyle.Bold),ForeColor=Color.WhiteSmoke,Bounds=new Rectangle(28,30,850,52)};homeSection.Controls.Add(heading);
   LabelAt(homeSection,"Open a recording, choose a layout, then export a video. Your originals stay unchanged.",30,94,880);
   var actions=new FlowLayoutPanel{Bounds=new Rectangle(24,280,900,190),AutoSize=true,WrapContents=true};homeSection.Controls.Add(actions);
   Action<string,string,Action> card=(title,detail,action)=>{var panel=new Panel{Size=new Size(280,176),Margin=new Padding(6),BackColor=surface};var button=ButtonAt(panel,title,14,16,252,action);button.Height=48;button.BackColor=Color.FromArgb(39,91,85);var label=new Label{Text=detail,Bounds=new Rectangle(16,78,248,82),ForeColor=Color.Silver};panel.Controls.Add(label);actions.Controls.Add(panel);};
   card("Open a clip","Start with a recording. Trim it, choose a preset and export when you are ready.",OpenClipFromLibrary);
   card("Create highlights from a VOD","Find possible Valorant moments locally, then review and keep the ones you want.",()=>Navigate("Highlights"));
   card("Continue a project","Return to this session, recover your last edits or open a saved project.",ContinueFromHome);
   homeContinue=actions.Controls[2].Controls.OfType<Button>().First();homeResumeHint=new Label{Bounds=new Rectangle(30,481,880,48),ForeColor=Color.Aquamarine};homeSection.Controls.Add(homeResumeHint);
   LabelAt(homeSection,"TRY YOUR FIRST EXPORT",30,525,850);
   LabelAt(homeSection,"1. Open a clip or the demo     2. Choose a preset and trim     3. Export video (MP4)",30,561,880);
   ButtonAt(homeSection,"Check for updates",646,609,190,()=>ShowUpdates(this));ButtonAt(homeSection,"Try the demo",30,609,190,OpenDemo);ButtonAt(homeSection,"Ready to review",30,224,280,()=>Navigate("Ready to review")).Height=40;ButtonAt(homeSection,"Welcome / setup",444,609,190,()=>ConfigureApp(()=>Welcome(this)));
   homeAutoStatus=new Label{Bounds=new Rectangle(30,132,650,32),ForeColor=Color.Aquamarine,AutoEllipsis=true};homeSection.Controls.Add(homeAutoStatus);homeAutoDetail=new Label{Bounds=new Rectangle(30,170,650,52),ForeColor=Color.Silver};homeSection.Controls.Add(homeAutoDetail);homeAutoAction=ButtonAt(homeSection,"Pause Auto Export",696,132,190,()=>{if(appPause!=null)appPause.PerformClick();});
   var help=new Label{Text="Closing this window keeps Auto Export running in the system tray. To fully quit, use Exit Vertical Studio in the tray menu.\nSave project keeps your edits; Export video creates an MP4. Publishing is a separate step.",Bounds=new Rectangle(30,674,880,76),ForeColor=Color.Silver};homeSection.Controls.Add(help);RefreshAutoSummary();
  }
  bool HasCurrentSession{get{return clip!=""||projectPath!=""||!MatchesSnapshot(saved)||(highlightSection!=null&&!highlightSection.IsDisposed&&highlightSection.ProjectSource!="");}}
  void RefreshHome(){if(homeResumeHint==null)return;var inboxButton=homeSection.Controls.OfType<Button>().FirstOrDefault(b=>b.Text.StartsWith("Ready to review"));if(inboxButton!=null){try{inboxButton.Text="Ready to review ("+ReviewInboxStore.Load().Count(x=>!x.Dismissed)+")";}catch{inboxButton.Text="Ready to review / check inbox";}}bool current=HasCurrentSession;homeContinue.Text=current?"Continue editing":recoveryPending?"Recover last session":"Open saved project";homeResumeHint.Text=current?"Your current editing session is still open. Continue where you left off.":recoveryPending?"A recovery copy is available. Continue to restore it; nothing exports automatically.":"New here? Try the demo to learn the editor without using a personal recording.";}
  async void ContinueFromHome(){if(IsWorking)return;if(HasCurrentSession)await NavigateSection(clip==""&&highlightSection!=null&&!highlightSection.IsDisposed&&highlightSection.ProjectSource!=""?"Highlights":"Editor");else OpenProject(recoveryPending);}
  void ToggleFavourite(){var next=new List<string>(favourites);string key=CurrentPresetKey;if(builtIn<0&&SavedPresetId==null){message.Text="Save this preset before adding it to favourites.";return;}if(next.Contains(key))next.Remove(key);else next.Add(key);PresetFavourites.Save(next);favourites=next;RefreshCards();}
  void RefreshCards(){
   if(!modernUI||presetCards==null)return;if(presetAssignment!=null)presetAssignment.Text=AutoPresetSummary();if(renamePresetButton!=null)renamePresetButton.Enabled=builtIn<0;if(deletePresetButton!=null)deletePresetButton.Enabled=builtIn<0;presetCards.SuspendLayout();foreach(Control c in presetCards.Controls.Cast<Control>().ToArray())c.Dispose();string lastGame="";int count=0;Control currentCard=null;
   foreach(object item in presets.Items.Cast<object>().OrderBy(value=>value is BuiltInLayout?(((BuiltInLayout)value).Game==0?"Valorant":"Rocket League"):((CanvasPreset)value).Game).ThenBy(value=>value is BuiltInLayout?0:1)){var builtin=item as BuiltInLayout;var p=builtin!=null?LayoutLibrary.FromLegacy(builtin.Game,Read(builtin.Game)):LayoutLibrary.Copy((CanvasPreset)item);if(builtin!=null)p.Name=builtin.Game==0?"Valorant / Square":"Rocket League w/ Boost";string key=builtin!=null?"builtin-"+builtin.Game:p.Id;bool star=favourites.Contains(key);int filter=presetFilter.SelectedIndex;
    if((filter==1&&builtin==null)||(filter==2&&builtin!=null)||(filter==3&&!star)||(p.Name+" "+p.Game).IndexOf(presetSearch.Text,StringComparison.OrdinalIgnoreCase)<0)continue;
    if(lastGame!=p.Game){presetCards.Controls.Add(new Label{Text=p.Game,Width=276,Height=28,Margin=new Padding(0),ForeColor=Color.Silver,Padding=new Padding(3,6,0,0)});lastGame=p.Game;}
    var card=new PresetCard{Preset=p,Key=key,Current=key==CurrentPresetKey,Favourite=star,BuiltIn=builtin!=null,AccessibleName="Use preset: "+p.Name+" / "+p.Game};object choice=item;card.Click+=(o,e)=>{if(IsWorking)return;presets.SelectedItem=choice;ChoosePreset();};presetCards.Controls.Add(card);if(card.Current)currentCard=card;count++;
   }
   if(count==0)presetCards.Controls.Add(new Label{Text="No matching presets. Try another search or create a new preset.",Width=220,Height=90,ForeColor=Color.Silver});favouriteButton.Text=favourites.Contains(CurrentPresetKey)?"Unfavourite":"Favourite";presetCards.ResumeLayout();if(currentCard!=null)presetCards.ScrollControlIntoView(currentCard);
  }
  Panel PropertyPanel(int height){return new Panel{Width=308,Height=height};}
  void BuildInspector(){
   var reset=Existing(inspectorPanel,"Reset source crop");var colour=Existing(inspectorPanel,"Text colour");var replace=Existing(inspectorPanel,"Replace image");inspectorPanel.Controls.Clear();inspectorPanel.AutoScroll=true;inspectorPanel.BackColor=Color.FromArgb(22,29,40);
   LabelAt(inspectorPanel,"ELEMENTS",12,8,300);Place(inspectorPanel,elements,12,34,296,98);
   ButtonAt(inspectorPanel,"Add element",12,140,144,ElementMenu);ButtonAt(inspectorPanel,"Duplicate",164,140,144,Duplicate);
   ButtonAt(inspectorPanel,"Move up",12,180,92,()=>Reorder(1));ButtonAt(inspectorPanel,"Move down",112,180,94,()=>Reorder(-1));ButtonAt(inspectorPanel,"Delete",214,180,94,DeleteElement);
   commonProperties=PropertyPanel(110);LabelAt(commonProperties,"Selected element",12,4,296);Place(commonProperties,elementName,12,30,296);Place(commonProperties,visible,12,70,110);Place(commonProperties,locked,134,70,174);inspectorPanel.Controls.Add(commonProperties);
   videoProperties=PropertyPanel(330);LabelAt(videoProperties,"Drag the source crop to reframe",12,2,296);Place(videoProperties,crop,12,28,296,166);Place(videoProperties,reset,12,200,296,30);Place(videoProperties,fit,12,238,296);Place(videoProperties,autoFeed,12,273,296,46);inspectorPanel.Controls.Add(videoProperties);
   textProperties=PropertyPanel(180);LabelAt(textProperties,"Text",12,0,296);Place(textProperties,words,12,28,296,84);LabelAt(textProperties,"Size",12,126,50);Place(textProperties,fontSize,60,124,70);Place(textProperties,colour,142,122,166,32);inspectorPanel.Controls.Add(textProperties);
   imageProperties=PropertyPanel(44);Place(imageProperties,replace,12,2,296,32);inspectorPanel.Controls.Add(imageProperties);
   advancedButton=ButtonAt(inspectorPanel,"Advanced positioning",12,0,296,()=>{advancedProperties=!advancedProperties;ArrangeInspector();});
   preciseProperties=PropertyPanel(190);string[] labels={"Left","Top","Width","Height"};for(int i=0;i<4;i++){int x=12+i%2*150,y=8+i/2*40;LabelAt(preciseProperties,labels[i],x,y,56);Place(preciseProperties,dimensions[i],x+58,y,82);}
   LabelAt(preciseProperties,"Blur",12,96,58);Place(preciseProperties,blur,70,94,70);LabelAt(preciseProperties,"Dark %",162,96,62);Place(preciseProperties,dark,226,94,70);var snap=new CheckBox{Text="Snap to edges and centre",Checked=true};Place(preciseProperties,snap,12,138,296);snap.CheckedChanged+=(o,e)=>canvas.Snap=snap.Checked;inspectorPanel.Controls.Add(preciseProperties);
  }
  void ArrangeInspector(){if(!modernUI||commonProperties==null)return;var p=Selected;int scroll=-inspectorPanel.AutoScrollPosition.Y;inspectorPanel.SuspendLayout();inspectorPanel.AutoScrollPosition=Point.Empty;int y=224;foreach(var panel in new[]{commonProperties,videoProperties,textProperties,imageProperties}){bool show=p!=null&&(panel==commonProperties||(panel==videoProperties&&p.Kind=="Video")||(panel==textProperties&&p.Kind=="Text")||(panel==imageProperties&&p.Kind=="Image"));panel.Visible=show;if(show){panel.Location=new Point(0,y);y+=panel.Height;}}advancedButton.Visible=p!=null;advancedButton.Top=y+4;advancedButton.Text=advancedProperties?"Hide advanced":"Advanced positioning";bool showPrecise=p!=null&&advancedProperties;preciseProperties.Visible=showPrecise;preciseProperties.Top=y+44;foreach(Control c in preciseProperties.Controls)if(c.Top>=90&&c.Top<130)c.Visible=p!=null&&p.Kind=="Video";inspectorPanel.AutoScrollMinSize=new Size(0,y+44+(showPrecise?preciseProperties.Height:0));inspectorPanel.ResumeLayout();inspectorPanel.AutoScrollPosition=new Point(0,scroll);}
  void ElementMenu(){var menu=new ContextMenuStrip();foreach(string role in new[]{"Gameplay","Facecam","Text","Image","Twitch banner","Twitch tag","Valorant automatic kill feed","Rocket League boost meter"}){string name=role;menu.Items.Add(name,null,(o,e)=>{try{if(name.StartsWith("Twitch"))AddTwitch(name);else if(name.StartsWith("Valorant")||name.StartsWith("Rocket"))AddCropPreset(name);else {Add(name=="Text"||name=="Image"?name:"Video");if(Selected!=null&&(name=="Gameplay"||name=="Facecam")){Selected.Name=name;Changed(true);}}}catch(Exception ex){message.Text=ex.Message;}});}menu.Closed+=(o,e)=>menu.Dispose();menu.Show(Cursor.Position);}
  void ApplyModernUI(){
   if(shell==null)return;toolbar.Height=toolsExpanded?170:86;foreach(var b in toolbar.Controls.OfType<Button>())b.Visible=false;
   if(workflowHint==null){workflowHint=new Label{ForeColor=Color.Aquamarine,AccessibleName="Editing steps"};toolbar.Controls.Add(workflowHint);}workflowHint.SetBounds(12,toolsExpanded?138:54,950,28);workflowHint.Text="1  Open a clip    >    2  Choose a preset    >    3  Play and trim below    >    4  Export video";
   int x=12;foreach(string name in new[]{"Open clips","Presets","Trim clip","Export MP4","Edit layout","Save project","More tools"}){var b=editorActions[name];b.Visible=true;b.SetBounds(x,10,name=="Export MP4"?144:118,32);x+=b.Width+8;}
   editorActions["Export MP4"].Text="Export video (MP4)";presetToggle.Text=showPresetLibrary?"Hide presets":"Presets";layoutToggle.Text=editingLayout?"Done editing":"Edit layout";toolsToggle.Text=toolsExpanded?"Fewer tools":"More tools";
   if(toolsExpanded){x=12;foreach(string name in new[]{"Undo","Redo","Preview export","Open exports","Auto Export games"}){var b=editorActions[name];b.Visible=true;b.SetBounds(x,52,name=="Auto Export games"?166:110,32);x+=b.Width+8;}if(quickSettingsButton!=null){toolbar.Controls.Add(quickSettingsButton);quickSettingsButton.SetBounds(x,52,170,32);quickSettingsButton.Visible=builtIn>=0;}}
   else if(quickSettingsButton!=null)quickSettingsButton.Visible=false;
   libraryPanel.Visible=showPresetLibrary;workspace.ColumnStyles[0].Width=showPresetLibrary?312:0;workspace.ColumnStyles[2].Width=editingLayout?336:0;inspectorPanel.Visible=editingLayout;canvas.Interactive=canvas.TabStop=editingLayout;canvas.Selected=editingLayout?model.Elements.FindIndex(e=>e.Id==selectedId):-1;gpu.Visible=toolsExpanded;
   if(appPause!=null){navBottom.Controls.Add(appPause);appPause.SetBounds(8,64,116,36);appPause.Visible=true;navBottom.Controls.Add(appState);appState.SetBounds(10,0,112,58);appState.Anchor=AnchorStyles.Top|AnchorStyles.Left;if(appState.Font.Size!=8)appState.Font=new Font("Segoe UI",8);var tray=navBottom.Controls.OfType<Button>().First(b=>b.Text=="Hide to tray");tray.Enabled=true;}
   editorActions["Keyboard help"].Visible=toolsExpanded;foreach(var guide in toolbar.Controls.OfType<ComboBox>()){guide.Visible=toolsExpanded;guide.SetBounds(12,98,220,28);}canvas.Invalidate();ArrangeInspector();ArrangeModern();
  }
  void ArrangeModern(){if(!modernUI||shell==null)return;int w=shell.ClientSize.Width;ArrangeExportPanel();if(visualTimeline!=null){visualTimeline.SetBounds(112,104,Math.Max(100,w-124),92);if(timelinePan!=null)timelinePan.SetBounds(590,74,Math.Max(80,w-602),20);playbackTime.SetBounds(Math.Max(380,w-220),0,208,30);fileLabel.Width=Math.Max(100,w-250);}timeline.SetBounds(112,76,Math.Max(100,w-264),30);if(visualTimeline==null)playbackTime.SetBounds(Math.Max(230,w-145),76,133,30);if(publishSection!=null&&!publishSection.IsDisposed)publishSection.Size=new Size(sectionHost.ClientSize.Width,sectionHost.ClientSize.Height);if(highlightSection!=null&&!highlightSection.IsDisposed)highlightSection.Size=new Size(Math.Max(1040,sectionHost.ClientSize.Width),Math.Max(720,sectionHost.ClientSize.Height));}
  public async void Navigate(string target){await NavigateSection(target);}
  async void OpenInboxPublishing(ReviewEntry item,bool trim){try{if(!File.Exists(item.Output))throw new IOException("Video unavailable. Reconnect its folder first.");await NavigateSection("Publishing");if(section=="Publishing"&&publishSection!=null&&!publishSection.IsDisposed){publishSection.ReviewFile(item.Output);if(trim)publishSection.TrimReviewedFile(item.Output);}}catch(Exception ex){message.Visible=true;message.Text="Cannot open review: "+ex.Message;}}
  async Task NavigateSection(string target){
   if(!modernUI||IsWorking)return;if(exportPanel!=null)exportPanel.Visible=false;if(!navigation.ContainsKey(target))return;StopPreview();sectionChanging=true;sidebar.Enabled=false;shell.Enabled=false;
   try{
    if(publishSection!=null&&publishSection.IsDisposed)publishSection=null;if(highlightSection!=null&&highlightSection.IsDisposed)highlightSection=null;
    if(target=="Publishing"&&publishSection!=null&&!String.Equals(publishSection.LibraryFolder,FolderSettings.Load().Exports,StringComparison.OrdinalIgnoreCase)){publishSection.Close();if(!publishSection.IsDisposed)return;publishSection=null;}
    if(target=="Publishing"&&publishSection==null){EnsureTools();publishSection=new Publish(FolderSettings.Load().Exports,VideoTool());Embed(publishSection);}
    if(target=="Highlights"&&highlightSection==null){highlightSection=new HighlightWindow(model.Game=="Valorant"&&(builtIn<0||!MatchesSnapshot(saved))?LayoutLibrary.Copy(model):null);Embed(highlightSection);}
    if(target=="Highlights"&&section!="Highlights"&&currentApp!=null)await currentApp.SuspendForHighlights();
    if(section=="Highlights"&&target!="Highlights"&&currentApp!=null)currentApp.ResumeAfterHighlights();
    section=target;bool editor=target=="Editor";toolbar.Visible=footer.Visible=workspace.Visible=message.Visible=progress.Visible=editor;batchPanel.Visible=false;sectionHost.Visible=!editor;if(!editor){sectionHost.BringToFront();foreach(Control c in sectionHost.Controls)c.Hide();if(target=="Ready to review"){if(reviewInbox==null){reviewInbox=new ReviewInbox(OpenInboxPublishing);sectionHost.Controls.Add(reviewInbox);}reviewInbox.Show();reviewInbox.RefreshInbox();}else if(target=="Publishing")publishSection.Show();else if(target=="Highlights")highlightSection.Show();else if(target=="Home"){if(homeSection==null)BuildHome();RefreshHome();homeSection.Show();}else{if(clipsSection==null)BuildClips();clipsSection.Show();RefreshClips();}}else workspace.BringToFront();
    foreach(var entry in navigation)entry.Value.BackColor=entry.Key==target?Color.FromArgb(39,91,85):Color.FromArgb(45,58,74);Text="Vertical Studio / "+target+(!MatchesSnapshot(saved)?" *":"");ArrangeModern();
   }catch(Exception ex){message.Visible=true;message.Text=ex.Message;}finally{sectionChanging=false;sidebar.Enabled=true;shell.Enabled=true;}
  }
  void Embed(Form form){form.TopLevel=false;form.FormBorderStyle=FormBorderStyle.None;form.MinimumSize=Size.Empty;form.StartPosition=FormStartPosition.Manual;form.Location=Point.Empty;sectionHost.Controls.Add(form);}
  bool CloseSections(){if(publishSection!=null&&!publishSection.IsDisposed){publishSection.Close();if(!publishSection.IsDisposed)return false;}publishSection=null;if(highlightSection!=null&&!highlightSection.IsDisposed){highlightSection.Close();if(!highlightSection.IsDisposed)return false;}highlightSection=null;return true;}
  void BuildClips(){clipsSection=new Panel{Dock=DockStyle.Fill};var header=new Panel{Dock=DockStyle.Top,Height=116};LabelAt(header,"YOUR CLIPS",18,12,400);ButtonAt(header,"Browse files",18,48,140,OpenClipFromLibrary);ButtonAt(header,"Open selected",168,48,150,OpenSelectedClip);ButtonAt(header,"Refresh",328,48,110,()=>RefreshClips());ButtonAt(header,"Open demo",448,48,150,OpenDemo);clipsHint=new Label{Left=18,Top=86,Width=900,Height=28,ForeColor=Color.Silver};header.Controls.Add(clipsHint);clipsList=new ListView{Dock=DockStyle.Fill,View=View.Details,FullRowSelect=true,MultiSelect=false,BackColor=surface,ForeColor=Color.WhiteSmoke,BorderStyle=BorderStyle.None};clipsList.Columns.Add("Recording",480);clipsList.Columns.Add("Folder",240);clipsList.Columns.Add("Modified",170);clipsList.DoubleClick+=(o,e)=>OpenSelectedClip();clipsSection.Controls.Add(clipsList);clipsSection.Controls.Add(header);sectionHost.Controls.Add(clipsSection);}
  async void OpenClipFromLibrary(){await NavigateSection("Editor");OpenClip();}
  async void OpenSelectedClip(){if(clipsList.SelectedItems.Count==0)return;string path=(string)clipsList.SelectedItems[0].Tag;await NavigateSection("Editor");await LoadClip(path);}
  async void RefreshClips(){if(clipsReading||clipsList==null)return;clipsReading=true;clipsHint.Text="Reading your clips folder...";try{string root=FolderSettings.Load().Clips;var files=await Task.Run(()=>{var result=new List<FileInfo>();var folders=new Queue<string>();folders.Enqueue(root);int visited=0;while(folders.Count>0&&visited++<500&&result.Count<5000){string folder=folders.Dequeue();if(!Directory.Exists(folder))continue;foreach(string path in Directory.EnumerateFiles(folder)){if(new[]{".mp4",".mov",".mkv",".webm"}.Contains(Path.GetExtension(path).ToLowerInvariant()))result.Add(new FileInfo(path));if(result.Count>=5000)break;}foreach(string dir in Directory.EnumerateDirectories(folder))if((File.GetAttributes(dir)&FileAttributes.ReparsePoint)==0)folders.Enqueue(dir);}return result.OrderByDescending(f=>f.LastWriteTimeUtc).Take(200).ToArray();});if(IsDisposed)return;clipsList.Items.Clear();foreach(var file in files){var item=new ListViewItem(file.Name){Tag=file.FullName};item.SubItems.Add(file.Directory.Name);item.SubItems.Add(file.LastWriteTime.ToString("g"));clipsList.Items.Add(item);}clipsHint.Text=files.Length==0?"No recordings found. Browse files to open a clip, or choose a clips folder in Settings.":"Recent recordings (up to 200). Double-click a recording to edit it. Originals stay unchanged.";}catch(Exception ex){if(!IsDisposed)clipsHint.Text="Cannot read clips. "+ex.Message;}finally{clipsReading=false;}}
 }
}

partial class Studio {
 // Projects contain editing decisions, never account state, media bytes or publication jobs.
 public class EditProject {
  public int Version=2,BuiltIn=-1;public string Source="",Identity="",PresetBaseline="",Selected="",ProjectFile="";
  public CanvasPreset Layout;public int[] Legacy;public double Duration,Start,End,Position;public bool Gpu=true;
  public HighlightProject Highlights;public List<ClipSection> Sections=new List<ClipSection>();
  public void Validate(){
   if(Version!=1&&Version!=2)throw new IOException("This project version is not supported. Update Vertical Studio before opening it.");
   if(Layout==null)throw new IOException("Project layout is missing.");Layout.Validate();
   if(BuiltIn< -1||BuiltIn>1)throw new IOException("Invalid project preset.");
   ProjectStore.CheckTimes(Source,Identity,Duration,Start,End,Position);ClipCuts.Validate(Sections,Duration);if(Version==1&&Sections.Count>0||Source==""&&Sections.Count>0)throw new IOException("Timeline cuts require a version 2 project with an imported recording.");
   if(BuiltIn>=0)ProjectStore.CheckLegacy(BuiltIn,Legacy);
   if(PresetBaseline==null||PresetBaseline.Length>200000||Selected==null||ProjectFile==null)throw new IOException("Invalid project metadata.");
   if(Highlights!=null)Highlights.Validate();
  }
 }
 public class HighlightProject {
  public bool SeparateClips;public string Source="",Identity="";public double Duration,Position;public int Cue,Sensitivity=1,Before=8,After=4,Selection=-1;
  public int[][] Crops;public List<HighlightMoment> Moments=new List<HighlightMoment>();public CanvasPreset Layout;public int[] Legacy;
  public void Validate(){
   ProjectStore.CheckTimes(Source,Identity,Duration,0,0,Position);if(Source=="")throw new IOException("Missing highlight source.");
   if(Cue<0||Cue>1||Sensitivity<0||Sensitivity>2||Before<0||Before>60||After<1||After>60||Crops==null||Crops.Length!=2)throw new IOException("Invalid highlight scan options.");
   foreach(var c in Crops)if(c==null||c.Length!=4||c[0]<0||c[1]<0||c[2]<1||c[3]<1||(long)c[0]+c[2]>1920||(long)c[1]+c[3]>1080)throw new IOException("Invalid highlight scan area.");
   if(Layout!=null)Layout.Validate();else ProjectStore.CheckLegacy(0,Legacy);
   if(Moments==null||Moments.Count>20000||Selection< -1||Selection>=Moments.Count)throw new IOException("Invalid highlight review.");
   foreach(var m in Moments)if(m==null||!ProjectStore.Finite(m.Start)||!ProjectStore.Finite(m.End)||m.Start<0||m.End>Duration||m.End-m.Start<.1-0.000001||m.Events<0||(m.Cues!=null&&m.Cues.Any(c=>c==null||!ProjectStore.Finite(c.Time)||c.Time<0||c.Time>=Duration||c.Kind==null)))throw new IOException("Invalid highlight moment.");
  }
 }
 public static class ProjectStore {
  public static string Root{get{return Path.Combine(home,"Projects");}}
  public static string Recovery{get{return Path.Combine(Root,"Recovery.vstudio.json");}}
  static public async Task<Bitmap> ReadTimelineBitmap(string path,double at,System.Threading.CancellationToken token){return await Task.Run(()=>{token.ThrowIfCancellationRequested();using(var process=Run("ffmpeg7","-threads 1 "+Input(path,at,0)+"-filter_threads 1 -vf scale=160:90 -frames:v 1 -an -f image2pipe -vcodec png pipe:1"))using(token.Register(()=>{try{if(!process.HasExited)process.Kill();}catch(InvalidOperationException){}catch(System.ComponentModel.Win32Exception){}})){try{process.PriorityClass=ProcessPriorityClass.BelowNormal;}catch{}var errors=process.StandardError.ReadToEndAsync();using(var data=new MemoryStream()){process.StandardOutput.BaseStream.CopyTo(data);process.WaitForExit();token.ThrowIfCancellationRequested();if(process.ExitCode!=0)throw new IOException("Thumbnail unavailable. "+errors.Result);data.Position=0;using(var image=Image.FromStream(data))return new Bitmap(image);}}});}
  public static bool Finite(double n){return !Double.IsNaN(n)&&!Double.IsInfinity(n);}
  public static void CheckTimes(string source,string identity,double duration,double start,double end,double position){
   if(source==null||identity==null||!Finite(duration)||!Finite(start)||!Finite(end)||!Finite(position)||duration<0||duration>99999||start<0||end<0||position<0||position>duration)throw new IOException("Invalid project timing.");
   if(source==""){if(duration!=0||start!=0||end!=0||position!=0)throw new IOException("A reference is not an imported clip.");return;}
   if(!Path.IsPathRooted(source)||source.StartsWith(@"\\")||identity==""||duration<=0||start>duration||end>duration||(end==0?duration:end)-start<.1-0.000001)throw new IOException("Keep project trims inside a local recording (at least 0.1 seconds).");
  }
  public static void CheckLegacy(int game,int[] values){if(values==null||values.Length!=11||values.Any(v=>v<0||v>10000)||values[0]<100||values[0]>400||values[1]>50||values[2]>90||values[10]>1)throw new IOException("Invalid built-in preset settings.");LayoutLibrary.FromLegacy(game,values).Validate();}
  public static string Encode(EditProject project){project.Validate();return SnapshotJson.Encode(project);}
  public static EditProject Load(string path){if(!File.Exists(path)||new FileInfo(path).Length>2097152)throw new IOException("Project is missing or too large.");var value=new JavaScriptSerializer{MaxJsonLength=2097152}.Deserialize<EditProject>(File.ReadAllText(path));if(value==null)throw new IOException("Project is empty.");value.Validate();return value;}
  public static EditProject Recover(){try{return Load(Recovery);}catch{if(File.Exists(Recovery+".bak"))return Load(Recovery+".bak");throw;}}
  public static void Save(string path,EditProject project){
   if(!path.EndsWith(".vstudio.json",StringComparison.OrdinalIgnoreCase))throw new IOException("Use a .vstudio.json project filename.");
   string json=Encode(project),folder=Path.GetDirectoryName(Path.GetFullPath(path));Directory.CreateDirectory(folder);string temp=Path.Combine(folder,Guid.NewGuid().ToString("N")+".tmp");
   try{using(var stream=new FileStream(temp,FileMode.CreateNew,FileAccess.Write,FileShare.None)){var bytes=Encoding.UTF8.GetBytes(json);stream.Write(bytes,0,bytes.Length);stream.Flush(true);}if(File.Exists(path)){bool valid=true;try{Load(path);}catch{valid=false;}File.Replace(temp,path,valid?path+".bak":null);}else File.Move(temp,path);}finally{if(File.Exists(temp))File.Delete(temp);}
  }
  public static void CheckAssets(CanvasPreset layout){foreach(var e in layout.Elements.Where(e=>e.Kind=="Image"))if(!File.Exists(LayoutLibrary.AssetPath(e.Asset)))throw new IOException("A project overlay image is missing. Restore the installation's Layouts/Images backup before opening this project.");}
  public static void CheckSource(string path,string identity){if(!File.Exists(path)||HighlightIdentity(path)!=identity)throw new IOException("A source recording is missing or changed: "+Path.GetFileName(path)+". Relink it before continuing.");}
 }
 partial class LayoutDesigner {
  ComboBox previewChoice,timelineZoom;HScrollBar timelinePan;bool syncingTimeline;string frameRateSource="";double frameRate=60;
  Panel exportPanel;Label exportStatus,exportDetails,exportHint,exportTiming;Button exportCancel,exportRetry,exportSettings,exportErrorButton;Button[] exportActions;PictureBox exportThumbnail;ProgressBar exportProgress;string exportError="";double exportDuration;bool exportRendering;readonly Stopwatch exportClock=new Stopwatch();readonly Timer exportTimer=new Timer{Interval=500};System.Threading.CancellationTokenSource manualExportCancel;
  readonly ToolTip workflowTips=new ToolTip{AutoPopDelay=12000,InitialDelay=400,ReshowDelay=100};
  void SetupTimelineTools(){
   footer.Height=244;sound.Top=204;foreach(var b in footer.Controls.OfType<Button>().Where(b=>b.Top==170))b.Top=204;playButton.Top=110;seek.DecimalPlaces=6;
   var previous=ButtonAt(footer,"< frame",12,72,94,()=>StepFrame(-1));var next=ButtonAt(footer,"frame >",12,150,94,()=>StepFrame(1));
   previewChoice=new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList,AccessibleName="Playback range"};previewChoice.Items.AddRange(new object[]{"Preview finished edit","Preview whole source"});previewChoice.SelectedIndex=0;Place(footer,previewChoice,112,72,192);previewChoice.SelectedIndexChanged+=(o,e)=>{PausePlayback();message.Text=previewChoice.SelectedIndex==0?"Play follows trims and kept sections. Seeking still shows the original source.":"Play includes the whole original, including removed sections. Your export still uses the edit.";};
   LabelAt(footer,"Zoom",316,76,48);timelineZoom=new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList,AccessibleName="Timeline zoom"};timelineZoom.Items.AddRange(new object[]{"1x","2x","4x","8x","16x","32x","64x"});timelineZoom.SelectedIndex=0;Place(footer,timelineZoom,366,72,74);timelineZoom.SelectedIndexChanged+=(o,e)=>{if(!syncingTimeline)visualTimeline.ZoomAt(Math.Pow(2,timelineZoom.SelectedIndex),(double)seek.Value);};
   ButtonAt(footer,"Fit timeline",450,70,124,()=>visualTimeline.SetView(1,0));timelinePan=new HScrollBar{Minimum=0,Maximum=10499,LargeChange=500,SmallChange=100,AccessibleName="Pan zoomed timeline"};footer.Controls.Add(timelinePan);timelinePan.Scroll+=(o,e)=>{if(!syncingTimeline)visualTimeline.SetView(visualTimeline.Zoom,e.NewValue/10000.0*Math.Max(0,clipLength-visualTimeline.ViewDuration));};visualTimeline.ViewChanged=SyncTimelineTools;
   var help=ButtonAt(toolbar,"Keyboard help",250,98,148,()=>MessageBox.Show(this,"Space: play/pause (outside fields and buttons)\nComma / period: previous / next source frame\nMouse wheel over timeline: zoom around pointer\nPan bar: move the zoomed view; Fit timeline: show all\nTimeline Left/Right: seek 0.1s; Shift: trim start; Ctrl: trim end\nS: split; Delete: remove/restore section\nCtrl+Z / Ctrl+Y: undo/redo cuts when timeline is focused\nCtrl+O: open clips; Ctrl+S: save project; Ctrl+Shift+S: save as\nCanvas arrows: move selected element; Shift: move 10 pixels","Editing shortcuts"));editorActions["Keyboard help"]=help;
   workflowTips.SetToolTip(previous,"Previous source frame (,). Variable-frame-rate sources use nominal frame timing.");workflowTips.SetToolTip(next,"Next source frame (.). Pauses playback first.");workflowTips.SetToolTip(timelineZoom,"Zoom changes only the view, never trims or cuts. Use the pan bar to move.");workflowTips.SetToolTip(previewChoice,"Choose whether Play follows your finished edit or the whole source. Export always uses trims and kept sections.");workflowTips.SetToolTip(editorActions["Export MP4"],"Export the kept sections to one 1080p60 MP4. See destination, progress and Cancel while it runs.");
   KeyDown+=(o,e)=>{if(e.Handled||IsWorking||section!="Editor")return;if(e.Control&&e.KeyCode==Keys.O){OpenClip();e.SuppressKeyPress=true;return;}if(HasInputFocus(this))return;if(e.KeyCode==Keys.Space){TogglePlayback();e.SuppressKeyPress=true;}else if(e.KeyCode==Keys.Oemcomma||e.KeyCode==Keys.OemPeriod){StepFrame(e.KeyCode==Keys.Oemcomma?-1:1);e.SuppressKeyPress=true;}};
   FormClosed+=(o,e)=>workflowTips.Dispose();SyncTimelineTools();
  }
  static bool HasInputFocus(Control root){if((root is TextBoxBase||root is NumericUpDown||root is ComboBox||root is ButtonBase)&&root.ContainsFocus)return true;return root.Controls.Cast<Control>().Any(HasInputFocus);}
  void SyncTimelineTools(){if(timelinePan==null||timelineZoom==null)return;syncingTimeline=true;timelineZoom.SelectedIndex=Math.Max(0,Math.Min(6,(int)Math.Round(Math.Log(visualTimeline.Zoom,2))));double range=Math.Max(0,clipLength-visualTimeline.ViewDuration);timelinePan.Enabled=range>0&&!IsWorking;timelinePan.Value=range>0?(int)ClipTimeline.Clamp(visualTimeline.ViewStart/range*10000,0,10000):0;syncingTimeline=false;}
  double PreviewFrameTime{get{return Math.Min((double)seek.Value,Math.Max(0,clipLength-(frameRateSource==PreviewSource?1/frameRate:.05)));}}
  void StepFrame(int direction){if(IsWorking||PreviewSource==""||clipLength<=0)return;PausePlayback();try{if(frameRateSource!=PreviewSource){string[] rate=Probe(PreviewSource,"-select_streams v:0 -show_entries stream=avg_frame_rate").Trim().Split('/');double a,b=1;frameRate=Double.TryParse(rate[0],NumberStyles.Float,CultureInfo.InvariantCulture,out a)&&(rate.Length<2||Double.TryParse(rate[1],NumberStyles.Float,CultureInfo.InvariantCulture,out b))&&b>0&&a/b>=1&&a/b<=240?a/b:60;frameRateSource=PreviewSource;}double index=Math.Round((double)seek.Value*frameRate)+direction;seek.Value=(decimal)ClipTimeline.Clamp(index/frameRate,0,Math.Max(0,clipLength-1/frameRate));visualTimeline.Follow((double)seek.Value);RequestFrameRefresh();}catch(Exception ex){message.Text="Cannot step this clip: "+ex.Message;}}
  async void ReviewSavedExport(){string path=lastOutput;if(!File.Exists(path)){exportHint.Text="This saved video was moved or removed. Export again to create a new copy.";return;}try{await NavigateSection("Publishing");if(section=="Publishing"&&publishSection!=null&&!publishSection.IsDisposed)publishSection.ReviewFile(path);}catch(Exception ex){message.Text="Could not open Edit & share. Your saved video is still on this PC. "+ex.Message;}}
  void ShowExportPanel(){
   if(exportPanel==null){
    exportPanel=new Panel{BackColor=surface,BorderStyle=BorderStyle.FixedSingle};shell.Controls.Add(exportPanel);
    exportThumbnail=new PictureBox{Bounds=new Rectangle(16,16,126,224),SizeMode=PictureBoxSizeMode.Zoom,BackColor=Color.FromArgb(12,17,24),AccessibleName="Saved video preview"};exportPanel.Controls.Add(exportThumbnail);
    exportStatus=new Label{Bounds=new Rectangle(160,16,700,36),ForeColor=Color.Aquamarine,Font=new Font("Segoe UI",16,FontStyle.Bold),AutoEllipsis=true};exportPanel.Controls.Add(exportStatus);
    exportDetails=new Label{Bounds=new Rectangle(160,60,700,70),AutoEllipsis=true,UseMnemonic=false,AccessibleName="Export details and saved location"};exportPanel.Controls.Add(exportDetails);
    exportProgress=new ProgressBar{Bounds=new Rectangle(160,140,700,12)};exportPanel.Controls.Add(exportProgress);
    exportTiming=new Label{Bounds=new Rectangle(160,162,700,24),ForeColor=Color.Silver};exportPanel.Controls.Add(exportTiming);
    exportHint=new Label{Bounds=new Rectangle(160,194,700,48),ForeColor=Color.WhiteSmoke,UseMnemonic=false};exportPanel.Controls.Add(exportHint);
    exportCancel=ButtonAt(exportPanel,"Cancel export",16,264,150,()=>{if(manualExportCancel!=null){manualExportCancel.Cancel();exportCancel.Enabled=false;exportStatus.Text="Cancelling export...";exportHint.Text="Finishing cleanup. Your original clip and previous exports stay unchanged.";}else exportPanel.Hide();});
    exportActions=new[]{ButtonAt(exportPanel,"Play video",178,264,130,()=>OpenExportResult(false)),ButtonAt(exportPanel,"Open folder",320,264,130,()=>OpenExportResult(true)),ButtonAt(exportPanel,"Edit & share",462,264,154,ReviewSavedExport)};
    exportActions[0].BackColor=Color.FromArgb(65,195,170);exportActions[0].ForeColor=Color.Black;exportActions[2].UseMnemonic=false;
    exportRetry=ButtonAt(exportPanel,"Retry export",178,264,130,()=>Export(false));
    exportSettings=ButtonAt(exportPanel,"Choose folder",320,264,142,()=>ConfigureApp(()=>{if(EditFolders(this))exportHint.Text="Folder settings saved. Choose Retry export when you are ready.";}));
    exportErrorButton=ButtonAt(exportPanel,"Show details",474,264,142,ShowExportError);
    exportTimer.Tick+=(o,e)=>exportTiming.Text="Elapsed "+exportClock.Elapsed.ToString(@"hh\:mm\:ss")+" / "+(exportRendering?"Rendering your edit":"Preparing or finishing");
    FormClosed+=(o,e)=>{exportTimer.Dispose();if(exportThumbnail.Image!=null)exportThumbnail.Image.Dispose();};
   }
   if(exportThumbnail.Image!=null){exportThumbnail.Image.Dispose();exportThumbnail.Image=null;}
   exportError="";exportDuration=0;exportThumbnail.Visible=false;exportRendering=false;exportStatus.Text="1 of 3 / Preparing export";exportStatus.ForeColor=Color.Aquamarine;exportDetails.Text="Checking your clip, edit and destination.";exportHint.Text="Your original stays unchanged. Nothing will be posted online.";
   exportProgress.Style=ProgressBarStyle.Marquee;exportProgress.Value=0;exportTiming.Text="Elapsed 00:00:00";exportClock.Restart();exportTimer.Start();
   exportCancel.Text="Cancel export";exportCancel.Enabled=true;foreach(var action in exportActions)action.Visible=false;exportRetry.Visible=exportSettings.Visible=exportErrorButton.Visible=false;exportPanel.Visible=true;ArrangeModern();exportPanel.BringToFront();
  }
  void ArrangeExportPanel(){if(exportPanel==null)return;exportPanel.SetBounds(12,toolbar.Height+8,Math.Max(700,shell.ClientSize.Width-24),316);int left=exportThumbnail.Visible?160:16;foreach(var label in new[]{exportStatus,exportDetails,exportTiming,exportHint}){label.Left=left;label.Width=exportPanel.Width-left-20;}exportProgress.Left=left;exportProgress.Width=exportPanel.Width-left-20;}
  void OpenExportResult(bool folder){if(!File.Exists(lastOutput)){exportHint.Text="This saved video was moved or removed. Export again to create a new copy.";return;}if(folder)Process.Start("explorer.exe","/select,"+Q(lastOutput));else Process.Start(lastOutput);}
  void ShowExportError(){using(var dialog=new Form{Text="Export details",ClientSize=new Size(700,380),MinimumSize=new Size(480,260),Font=Font,BackColor=BackColor,ForeColor=ForeColor,StartPosition=FormStartPosition.CenterParent}){var text=new TextBox{Dock=DockStyle.Fill,Multiline=true,ReadOnly=true,ScrollBars=ScrollBars.Both,WordWrap=false,Text=exportError,BackColor=surface,ForeColor=Color.WhiteSmoke};dialog.Controls.Add(text);var close=ButtonAt(dialog,"Close",0,0,100,()=>dialog.Close());close.Dock=DockStyle.Bottom;dialog.CancelButton=close;dialog.ShowDialog(this);}}
  static string ExportAdvice(Exception ex){string detail=ex.Message.ToLowerInvariant();if(ex is UnauthorizedAccessException||detail.Contains("access")||detail.Contains("permission"))return "Choose a writable export folder, then retry. Close any app using the destination file.";if(detail.Contains("in and out")||detail.Contains("kept")||detail.Contains("range"))return "Back to editing: check Start, End and kept sections, then export again.";if(detail.Contains("changed")||detail.Contains("source")||ex is FileNotFoundException)return "Check that the original recording is available and unchanged. Reopen the clip before retrying.";if(detail.Contains("tools")||detail.Contains("ffmpeg.exe"))return "Open Welcome / setup to check video tools, then retry.";return "Check your recording and available disk space. Choose another export folder or retry. Show details has the technical error.";}
  void ShowExportFailure(Exception ex,bool cancelled){exportTimer.Stop();exportClock.Stop();exportTiming.Text="Stopped after "+exportClock.Elapsed.ToString(@"hh\:mm\:ss");exportThumbnail.Visible=false;ArrangeExportPanel();exportDetails.Text="This attempt did not finish. Your original clip and previous exports are unchanged.";exportRendering=false;exportError=cancelled?"":ex.Message;exportStatus.Text=cancelled?"Export cancelled":"Export needs attention";exportStatus.ForeColor=cancelled?Color.WhiteSmoke:Color.Salmon;exportHint.Text=cancelled?"No unfinished video was saved. Your original and previous exports are unchanged.":ExportAdvice(ex);exportProgress.Style=ProgressBarStyle.Blocks;exportProgress.Value=0;exportRetry.Visible=true;exportSettings.Visible=!cancelled;exportErrorButton.Visible=!cancelled;foreach(var action in exportActions)action.Visible=false;}
  async Task ShowExportSuccess(string path){
   exportRendering=false;exportTimer.Stop();exportClock.Stop();exportCancel.Enabled=false;exportProgress.Style=ProgressBarStyle.Blocks;exportProgress.Value=100;
   exportThumbnail.Visible=true;ArrangeExportPanel();exportStatus.Text="Video ready";exportDetails.Text=Path.GetFileName(path)+"\n1080 x 1920 / 60 fps / "+exportDuration.ToString("0.00")+" seconds / "+(new FileInfo(path).Length/1000000.0).ToString("0.0")+" MB\n"+path;
   exportTiming.Text="Saved on this PC / Completed in "+exportClock.Elapsed.ToString(@"hh\:mm\:ss");exportHint.Text="Export complete. Play to review it, or Edit & share to prepare a post. Nothing has been uploaded.";
   try{exportThumbnail.Image=await ReadPreviewBitmap(path,0);}catch{exportHint.Text="Video saved. Thumbnail unavailable; use Play video to review. Nothing has been uploaded.";}
   foreach(var action in exportActions)action.Visible=true;
  }
  void SetManualExportBusy(bool working){Enabled=true;toolbar.Enabled=footer.Enabled=workspace.Enabled=sidebar.Enabled=!working;AllowDrop=!working;exportCancel.Enabled=true;}
 }
 public class ClipTimeline:Control {
  public double Duration,Start,End,Position;public bool CanTrim;public double Zoom=1,ViewStart;public Action ViewChanged;
  public double ViewDuration{get{return Duration/Math.Max(1,Zoom);}}
  public void SetView(double zoom,double start){Zoom=Clamp(zoom,1,64);ViewStart=Clamp(start,0,Math.Max(0,Duration-ViewDuration));Invalidate();if(ViewChanged!=null)ViewChanged();}
  public void ZoomAt(double zoom,double anchor){double ratio=(anchor-ViewStart)/Math.Max(.001,ViewDuration);SetView(zoom,anchor-Clamp(ratio,0,1)*Duration/Clamp(zoom,1,64));}
  public void Follow(double time){if(time<ViewStart||time>ViewStart+ViewDuration)SetView(Zoom,time-ViewDuration/2);}
  public List<ClipSection> Sections=new List<ClipSection>();public int SectionSelected=-1;
  readonly ToolTip eventTip=new ToolTip();string eventHint="";
  public List<EventCue> EventMarkers=new List<EventCue>();public Action<double,double,double> Change;public Bitmap[] Frames=new Bitmap[0];public List<HighlightMoment> Markers=new List<HighlightMoment>();int drag;
  public ClipTimeline(){SetStyle(ControlStyles.AllPaintingInWmPaint|ControlStyles.OptimizedDoubleBuffer|ControlStyles.UserPaint|ControlStyles.Selectable,true);TabStop=true;BackColor=Color.FromArgb(22,29,40);ForeColor=Color.Aquamarine;AccessibleName="Clip timeline. Drag turquoise start and end handles. Gold event markers seek without changing trims. Hover for event names; N/P seeks the next/previous event. Left and right seek; Shift adjusts start; Control adjusts end. S splits; Delete removes or restores the selected section; Ctrl Z/Y undo or redo cuts.";Cursor=Cursors.Hand;}
  public static double Clamp(double value,double lo,double hi){return Math.Max(lo,Math.Min(hi,value));}
  public int Pixel(double time){return 12+(int)(Math.Max(1,Width-24)*(time-ViewStart)/Math.Max(.001,ViewDuration));}
  public double TimeAt(int x){return Clamp(ViewStart+(x-12)/(double)Math.Max(1,Width-24)*ViewDuration,0,Duration);}
  public void MoveTo(int kind,double time){if(Duration<=0)return;double min=Math.Min(.1,Duration),end=Clamp(End==0?Duration:End,min,Duration);Start=Clamp(Start,0,end-min);if(kind==1&&CanTrim){Start=Clamp(time,0,end-min);Position=Start;}else if(kind==2&&CanTrim){End=Clamp(time,Start+min,Duration);Position=End;}else Position=Clamp(time,0,Duration);if(Change!=null)Change(Start,End,Position);Invalidate();}
  protected override void OnMouseDown(MouseEventArgs e){base.OnMouseDown(e);if(e.Button!=MouseButtons.Left||Duration<=0)return;Focus();if(e.Y<19){var cue=EventMarkers.Where(c=>Math.Abs(Pixel(c.Time)-e.X)<=9).OrderBy(c=>Math.Abs(Pixel(c.Time)-e.X)).FirstOrDefault();if(cue!=null){MoveTo(3,cue.Time);return;}}double end=End==0?Duration:End;int a=Math.Abs(e.X-Pixel(Start)),b=Math.Abs(e.X-Pixel(end));drag=CanTrim&&Math.Min(a,b)<=12?(a<=b?1:2):3;Capture=true;MoveTo(drag,TimeAt(e.X));}
  protected override void OnMouseMove(MouseEventArgs e){base.OnMouseMove(e);if(drag!=0)MoveTo(drag,TimeAt(e.X));var cue=e.Y<19?EventMarkers.Where(c=>Math.Abs(Pixel(c.Time)-e.X)<=9).OrderBy(c=>Math.Abs(Pixel(c.Time)-e.X)).FirstOrDefault():null;string hint=cue==null?"":cue.Kind+" at "+TimeSpan.FromSeconds(cue.Time).ToString(@"m\:ss\.ff")+" — click to review";if(hint!=eventHint){eventHint=hint;eventTip.SetToolTip(this,hint);}}
  protected override void OnMouseWheel(MouseEventArgs e){base.OnMouseWheel(e);ZoomAt(Zoom*(e.Delta>0?2:.5),TimeAt(e.X));}
  protected override void OnMouseUp(MouseEventArgs e){base.OnMouseUp(e);drag=0;Capture=false;}
  protected override void OnMouseCaptureChanged(EventArgs e){base.OnMouseCaptureChanged(e);if(!Capture)drag=0;}
  protected override bool IsInputKey(Keys key){return (key&Keys.KeyCode)==Keys.Left||(key&Keys.KeyCode)==Keys.Right||base.IsInputKey(key);}
  protected override void OnKeyDown(KeyEventArgs e){base.OnKeyDown(e);if(e.KeyCode==Keys.N||e.KeyCode==Keys.P){var cue=e.KeyCode==Keys.N?EventMarkers.Where(c=>c.Time>Position+.001).OrderBy(c=>c.Time).FirstOrDefault():EventMarkers.Where(c=>c.Time<Position-.001).OrderByDescending(c=>c.Time).FirstOrDefault();if(cue!=null){MoveTo(3,cue.Time);Follow(cue.Time);}e.Handled=true;return;}if(e.KeyCode!=Keys.Left&&e.KeyCode!=Keys.Right)return;int kind=e.Shift?1:e.Control?2:3;double value=kind==1?Start:kind==2?(End==0?Duration:End):Position;MoveTo(kind,value+(e.KeyCode==Keys.Left?-.1:.1));e.Handled=true;}
  protected override void OnPaint(PaintEventArgs e){base.OnPaint(e);var g=e.Graphics;int y=19,h=Math.Max(8,Height-37),a=Pixel(Start),b=Pixel(End==0?Duration:End);g.Clear(BackColor);
   g.SetClip(new Rectangle(12,y-3,Math.Max(1,Width-24),h+6));for(int i=0;i<Frames.Length;i++){int left=Pixel(i*Duration/Frames.Length),right=Pixel((i+1)*Duration/Frames.Length);g.DrawImage(Frames[i],new Rectangle(left,y,Math.Max(1,right-left+1),h));}
   using(var shade=new SolidBrush(Color.FromArgb(185,10,14,20))){g.FillRectangle(shade,12,y,Math.Max(0,a-12),h);g.FillRectangle(shade,b,y,Math.Max(0,Width-12-b),h);}
   for(int i=0;i<Sections.Count;i++){var section=Sections[i];int left=Pixel(section.Start),right=Pixel(section.End);if(!section.Keep)using(var brush=new SolidBrush(Color.FromArgb(210,65,20,28)))g.FillRectangle(brush,left,y,Math.Max(1,right-left),h);using(var pen=new Pen(i==SectionSelected?Color.Gold:Color.White, i==SectionSelected?2:1))g.DrawRectangle(pen,left,y,Math.Max(1,right-left),h);if(right-left>32)TextRenderer.DrawText(g,(i+1)+(section.Keep?" Keep":" Removed"),Font,new Rectangle(left+3,y+3,right-left-6,18),section.Keep?Color.White:Color.Salmon,TextFormatFlags.Left|TextFormatFlags.PreserveGraphicsClipping);}
   foreach(var m in Markers)using(var pen=new Pen(m.Keep?Color.Gold:Color.Gray,3))g.DrawLine(pen,Pixel(m.Start),y+h-3,Pixel(m.End),y+h-3);
   if(CanTrim){using(var pen=new Pen(Color.Aquamarine,2))g.DrawRectangle(pen,a,y,Math.Max(1,b-a),h);g.FillRectangle(Brushes.Aquamarine,a-4,y,8,h);g.FillRectangle(Brushes.Aquamarine,b-4,y,8,h);}
   using(var pen=new Pen(Color.White,2))g.DrawLine(pen,Pixel(Position),y-3,Pixel(Position),y+h+3);
   g.ResetClip();foreach(var cue in EventMarkers.Where(c=>c.Time>=ViewStart&&c.Time<=ViewStart+ViewDuration)){int x=Pixel(cue.Time);g.FillPolygon(Brushes.Gold,new[]{new Point(x-5,2),new Point(x+5,2),new Point(x,12)});}TextRenderer.DrawText(g,Duration<=0?"Open a clip to trim":EventMarkers.Count>0?"":CanTrim?"Drag handles to trim / Gold: selected / Red: removed":"Reference preview / open a clip to trim",Font,new Rectangle(10,0,Width-20,19),Color.Silver);
   TextRenderer.DrawText(g,TimeSpan.FromSeconds(ViewStart).ToString(@"hh\:mm\:ss\.ff"),Font,new Rectangle(10,Height-18,180,18),ForeColor);
   TextRenderer.DrawText(g,TimeSpan.FromSeconds(Math.Min(Duration,ViewStart+ViewDuration)).ToString(@"hh\:mm\:ss\.ff"),Font,new Rectangle(Width-190,Height-18,180,18),ForeColor,TextFormatFlags.Right);if(Focused)ControlPaint.DrawFocusRectangle(g,ClientRectangle);
  }
  public void ClearFrames(){foreach(var image in Frames)image.Dispose();Frames=new Bitmap[0];Invalidate();}
  protected override void Dispose(bool disposing){if(disposing){eventTip.Dispose();ClearFrames();}base.Dispose(disposing);}
 }
 partial class LayoutDesigner {
  ClipTimeline visualTimeline;Button projectButton;readonly Timer recoveryTimer=new Timer{Interval=10000};
  bool projectReady,recoveryPending,projectRestoring,thumbReading;string projectPath="",projectSaved="",projectPresetSnapshot="",recoverySaved="",sourceIdentity="",thumbSource="";int thumbRevision;System.Threading.CancellationTokenSource thumbnailCancel;int[] projectLegacy;
  void SetupProjects(){
   visualTimeline=new ClipTimeline{Font=new Font("Segoe UI",8)};footer.Controls.Add(visualTimeline);timeline.Visible=false;footer.Height=210;sound.Top=170;playbackTime.Top=170;
   visualTimeline.Change=(a,b,p)=>{if(IsWorking)return;if(playback!=null)PausePlayback();trimIn.Value=(decimal)a;trimOut.Value=(decimal)b;seek.Value=(decimal)p;UpdateTimeline();RequestFrameRefresh();};
   trimIn.ValueChanged+=(o,e)=>UpdateTimeline();trimOut.ValueChanged+=(o,e)=>UpdateTimeline();
   projectButton=ButtonAt(sidebar,"Project",8,364,116,ProjectMenu);projectButton.Height=42;
   recoveryPending=File.Exists(ProjectStore.Recovery)||File.Exists(ProjectStore.Recovery+".bak");projectButton.Text=recoveryPending?"Continue editing":"Project";
   recoveryTimer.Tick+=(o,e)=>SaveRecovery();recoveryTimer.Start();projectReady=true;SetupCuts();SetupTimelineTools();
   FormClosed+=(o,e)=>{recoveryTimer.Dispose();thumbRevision++;if(thumbnailCancel!=null)thumbnailCancel.Cancel();};
  }
  void UpdateVisualTimeline(){if(visualTimeline==null)return;UpdateCutControls();visualTimeline.Duration=clipLength;visualTimeline.Start=clip==""?0:(double)trimIn.Value;visualTimeline.End=clip==""?0:(double)trimOut.Value;visualTimeline.Position=(double)seek.Value;visualTimeline.CanTrim=clip!=""&&clipLength>=.1;visualTimeline.Markers=highlightSection!=null&&!highlightSection.IsDisposed&&highlightSection.ProjectSource==clip?highlightSection.ProjectMarkers:new List<HighlightMoment>();if(visualTimeline.Markers.Count>0)visualTimeline.EventMarkers=visualTimeline.Markers.SelectMany(m=>m.Cues??new List<EventCue>()).ToList();visualTimeline.Enabled=!IsWorking&&clipLength>0;visualTimeline.Invalidate();if(playback!=null)visualTimeline.Follow((double)seek.Value);SyncTimelineTools();if(thumbSource!=PreviewSource){visualTimeline.SetView(1,0);thumbSource=PreviewSource;try{visualTimeline.EventMarkers=visualTimeline.Markers.Count>0?visualTimeline.Markers.SelectMany(m=>m.Cues??new List<EventCue>()).ToList():ReviewInboxStore.ForSource(clip);}catch{visualTimeline.EventMarkers=new List<EventCue>();}thumbRevision++;if(thumbnailCancel!=null)thumbnailCancel.Cancel();visualTimeline.ClearFrames();LoadThumbnails();}}
  async void LoadThumbnails(){if(thumbReading||visualTimeline==null||IsDisposed)return;thumbReading=true;thumbnailCancel=new System.Threading.CancellationTokenSource();var cancel=thumbnailCancel;int version=thumbRevision;string path=thumbSource;double length=clipLength;var images=new List<Bitmap>();try{if(path!="")for(int i=0;i<8;i++){using(var image=await ProjectStore.ReadTimelineBitmap(path,Math.Min(Math.Max(0,length-.05),(i+.5)*length/8),cancel.Token))images.Add(new Bitmap(image,160,90));if(IsDisposed||version!=thumbRevision)return;}if(!IsDisposed&&version==thumbRevision){visualTimeline.ClearFrames();visualTimeline.Frames=images.ToArray();images.Clear();visualTimeline.Invalidate();}}catch{ /* Seeking and trimming remain usable if thumbnails cannot be decoded. */ }finally{foreach(var image in images)image.Dispose();cancel.Dispose();thumbnailCancel=null;thumbReading=false;if(!IsDisposed&&version!=thumbRevision)LoadThumbnails();}}
  EditProject CaptureProject(){return new EditProject{Sections=ClipCuts.Copy(cutSections),Source=clip,Identity=sourceIdentity,Duration=clip==""?0:clipLength,Start=clip==""?0:(double)trimIn.Value,End=clip==""?0:(double)trimOut.Value,Position=clip==""?0:(double)seek.Value,Layout=LayoutLibrary.Copy(model),BuiltIn=builtIn,Legacy=builtIn<0?null:(projectLegacy??Read(builtIn)).ToArray(),PresetBaseline=saved,Selected=selectedId,Gpu=gpu.Checked,ProjectFile=projectPath,Highlights=highlightSection==null||highlightSection.IsDisposed?null:highlightSection.CaptureProject()};}
  bool SaveRecovery(){if(!projectReady||projectRestoring||recoveryPending||IsWorking)return false;try{var project=CaptureProject();string json=ProjectStore.Encode(project);if(json!=recoverySaved){ProjectStore.Save(ProjectStore.Recovery,project);recoverySaved=json;}return true;}catch(Exception ex){message.Text="Recovery could not save: "+ex.Message+" Use Project > Save project after correcting the settings.";return false;}}
  bool PreserveProjectOnExit(){if(!modernUI)return LeaveLayout();if(recoveryPending)return LeaveProject();if(!SaveRecovery())return LeaveProject();if(highlightSection!=null)highlightSection.ProjectStored();return true;}
  void ProjectMenu(){if(IsWorking)return;StopPreview();var menu=new ContextMenuStrip();menu.Items.Add("Save project (Ctrl+S)",null,(o,e)=>SaveProject(false));menu.Items.Add("Save project as...",null,(o,e)=>SaveProject(true));menu.Items.Add("Open project...",null,(o,e)=>OpenProject(false));if(recoveryPending)menu.Items.Add("Continue recovered session",null,(o,e)=>OpenProject(true));menu.Items.Add("Start new project",null,(o,e)=>NewProject());menu.Closed+=(o,e)=>menu.Dispose();menu.Show(projectButton,new Point(0,projectButton.Height));}
  bool SaveProject(bool copy){if(IsWorking)return false;try{string path=projectPath;if(copy||path==""){Directory.CreateDirectory(ProjectStore.Root);using(var dialog=new SaveFileDialog{Filter="Vertical Studio project|*.vstudio.json",DefaultExt="vstudio.json",AddExtension=true,InitialDirectory=ProjectStore.Root,FileName=path==""?"My project.vstudio.json":Path.GetFileName(path)}){if(dialog.ShowDialog(this)!=DialogResult.OK)return false;path=dialog.FileName;}}if(String.Equals(Path.GetFullPath(path),Path.GetFullPath(ProjectStore.Recovery),StringComparison.OrdinalIgnoreCase))throw new IOException("Choose another name; Recovery is reserved for automatic saves.");var project=CaptureProject();project.ProjectFile=path;ProjectStore.Save(path,project);projectPath=path;projectSaved=ProjectStore.Encode(project);projectPresetSnapshot=Snapshot();recoveryPending=false;projectButton.Text="Project";SaveRecovery();message.Text="Project saved: "+Path.GetFileName(path)+". Original recordings stay in place.";return true;}catch(Exception ex){MessageBox.Show(this,ex.Message,"Cannot save project");return false;}}
  bool LeaveProject(){if(!projectReady)return true;try{if(CaptureProject().Source==""&&MatchesSnapshot(saved)&&(highlightSection==null||highlightSection.CaptureProject()==null))return true;if(ProjectStore.Encode(CaptureProject())==projectSaved)return true;}catch{}var result=MessageBox.Show(this,"Save this editing session as a project before replacing it?","Current project",MessageBoxButtons.YesNoCancel,MessageBoxIcon.Question);return result==DialogResult.No||result==DialogResult.Yes&&SaveProject(false);}
  async void OpenProject(bool recovery){if(IsWorking)return;StopPreview();try{EditProject project;string path="";if(recovery){project=ProjectStore.Recover();path=project.ProjectFile;}else{using(var picker=new OpenFileDialog{Filter="Vertical Studio projects|*.vstudio.json",InitialDirectory=ProjectStore.Root}){if(picker.ShowDialog(this)!=DialogResult.OK)return;path=picker.FileName;}project=ProjectStore.Load(path);}if(!LeaveProject())return;
    if(project.Source!="")project.Source=RelinkSource(project.Source,project.Identity);
    if(project.Highlights!=null)project.Highlights.Source=RelinkSource(project.Highlights.Source,project.Highlights.Identity);
    await RestoreProject(project,path);message.Text=recovery?"Recovered your editing session. Playback and exports stay stopped.":"Project opened. Continue editing or export when ready.";
   }catch(OperationCanceledException){}catch(Exception ex){MessageBox.Show(this,ex.Message,"Cannot open project");}}
  string RelinkSource(string path,string identity){try{ProjectStore.CheckSource(path,identity);return path;}catch(IOException){using(var picker=new OpenFileDialog{Title="Locate the original recording: "+Path.GetFileName(path),Filter="Video|*.mp4;*.mov;*.mkv;*.webm"}){if(picker.ShowDialog(this)!=DialogResult.OK)throw new OperationCanceledException();ProjectStore.CheckSource(picker.FileName,identity);return picker.FileName;}}}
  async Task RestoreProject(EditProject project,string path){
   project.Validate();LayoutLibrary.List();ProjectStore.CheckAssets(project.Layout);if(project.Highlights!=null&&project.Highlights.Layout!=null)ProjectStore.CheckAssets(project.Highlights.Layout);StopPreview();projectRestoring=true;busy=true;Enabled=false;Bitmap image=null;HighlightWindow restored=null;
   try{
    if(project.Source!=""){ProjectStore.CheckSource(project.Source,project.Identity);double length=await Task.Run(()=>BatchDuration(project.Source));if(Math.Abs(length-project.Duration)>.1)throw new IOException("Project source duration changed.");image=await ReadPreviewBitmap(project.Source,Math.Min(project.Position,Math.Max(0,length-.05)));}
    if(project.Highlights!=null){ProjectStore.CheckSource(project.Highlights.Source,project.Highlights.Identity);double length=await Task.Run(()=>BatchDuration(project.Highlights.Source));if(Math.Abs(length-project.Highlights.Duration)>.1)throw new IOException("Highlight source duration changed.");restored=new HighlightWindow(null);restored.RestoreProject(project.Highlights);}
    // All validation and decoding finish before replacing the current session.
    if(highlightSection!=null){highlightSection.ProjectStored();highlightSection.Close();highlightSection.Dispose();highlightSection=null;}highlightSection=restored;restored=null;if(highlightSection!=null)Embed(highlightSection);
    ClearCuts();cutSections=ClipCuts.Copy(project.Sections);model=LayoutLibrary.Copy(project.Layout);builtIn=project.BuiltIn;projectLegacy=project.Legacy;selectedId=project.Selected;saved=project.PresetBaseline;clip=project.Source;sourceIdentity=project.Identity;reference="";clipLength=project.Duration;projectPath=path;ClearFrame();frame=image;image=null;canvas.Frame=crop.Frame=frame;seek.Value=(decimal)project.Position;trimIn.Value=(decimal)project.Start;trimOut.Value=(decimal)project.End;trimIn.Enabled=trimOut.Enabled=clip!="";gpu.Checked=project.Gpu;undo.Clear();redo.Clear();RefreshPresets();Changed(true);fileLabel.Text=clip==""?"Project layout / open a clip to export":Path.GetFileName(clip);recoveryPending=false;projectButton.Text="Project";projectSaved=ProjectStore.Encode(CaptureProject());projectPresetSnapshot=Snapshot();recoverySaved="";
   }finally{if(image!=null)image.Dispose();if(restored!=null)restored.Dispose();busy=false;projectRestoring=false;Enabled=true;UpdateTimeline();}
   await NavigateSection("Editor");SaveRecovery();if(clip=="")await ShowReference();
  }
  async void NewProject(){if(IsWorking||!LeaveProject())return;try{var p=new EditProject{Layout=LayoutLibrary.FromLegacy(1,Read(1)),BuiltIn=1,Legacy=Read(1)};p.PresetBaseline=new JavaScriptSerializer().Serialize(p.Layout);await RestoreProject(p,"");message.Text="New project. Choose a preset and open a clip.";}catch(Exception ex){message.Text=ex.Message;}}
 }
 partial class HighlightWindow {
  int[] projectLegacy;
  public string ProjectSource{get{return source;}}public List<HighlightMoment> ProjectMarkers{get{return Moments;}}
  public HighlightProject CaptureProject(){if(source=="")return null;for(int i=0;i<4;i++)crops[cropMode][i]=(int)detection[i].Value;return new HighlightProject{SeparateClips=exportMode.SelectedIndex==1,Source=source,Identity=identity,Duration=duration,Position=position,Selection=grid.CurrentRow==null?-1:grid.CurrentRow.Index,Cue=cue.SelectedIndex,Sensitivity=sensitivity.SelectedIndex,Before=(int)before.Value,After=(int)after.Value,Crops=crops.Select(c=>c.ToArray()).ToArray(),Moments=Moments.Select(m=>new HighlightMoment(m.Start,m.End,m.Events){Keep=m.Keep,Cues=(m.Cues??new List<EventCue>()).Select(c=>new EventCue{Time=c.Time,Kind=c.Kind}).ToList()}).ToList(),Layout=presets.SelectedItem is CanvasPreset?LayoutLibrary.Copy((CanvasPreset)presets.SelectedItem):null,Legacy=(projectLegacy??Read(0)).ToArray()};}
  public void ProjectStored(){dirty=false;}
  public void RestoreProject(HighlightProject p){p.Validate();ProjectStore.CheckSource(p.Source,p.Identity);Stop();loading=true;try{exportMode.SelectedIndex=p.SeparateClips?1:0;source=p.Source;identity=p.Identity;duration=p.Duration;position=p.Position;projectLegacy=p.Legacy;before.Value=p.Before;after.Value=p.After;sensitivity.SelectedIndex=p.Sensitivity;cue.SelectedIndex=p.Cue;cropMode=p.Cue;for(int k=0;k<2;k++)for(int i=0;i<4;i++)crops[k][i]=p.Crops[k][i];for(int i=0;i<4;i++)detection[i].Value=crops[cropMode][i];if(p.Layout!=null){var layout=LayoutLibrary.Copy(p.Layout);presets.Items.Add(layout);presets.SelectedItem=layout;}else presets.SelectedIndex=0;grid.Rows.Clear();foreach(var m in p.Moments)Row(new HighlightMoment(m.Start,m.End,m.Events){Keep=m.Keep,Cues=(m.Cues??new List<EventCue>()).Select(c=>new EventCue{Time=c.Time,Kind=c.Kind}).ToList()});if(p.Selection>=0)grid.CurrentCell=grid.Rows[p.Selection].Cells[0];if(Selected!=null){start.Value=(decimal)Selected.Start;end.Value=(decimal)Selected.End;}dirty=false;}finally{loading=false;}UpdateLayout();UpdateClock();SetBusy(false);Summary();ShowFrame();}
 }
}

partial class Studio {
 public class ClipSection {
  public double Start,End;public bool Keep=true;
  public ClipSection(){}public ClipSection(double start,double end,bool keep=true){Start=start;End=end;Keep=keep;}
 }
 public static class ClipCuts {
  public static List<ClipSection> Copy(IEnumerable<ClipSection> sections){return sections.Select(s=>new ClipSection(s.Start,s.End,s.Keep)).ToList();}
  public static void Validate(List<ClipSection> sections,double duration){
   if(!ProjectStore.Finite(duration)||duration<0)throw new IOException("Invalid recording duration.");if(sections==null||sections.Count>200)throw new IOException("Use up to 200 timeline sections.");if(sections.Count==0)return;
   double end=0;foreach(var s in sections){if(s==null||!ProjectStore.Finite(s.Start)||!ProjectStore.Finite(s.End)||s.Start<0||s.End>duration+.000001||Math.Abs(s.Start-end)>.000001||s.End-s.Start<.1-.000001)throw new IOException("Timeline sections must cover the recording in order, without gaps or overlaps, and be at least 0.1 seconds long.");end=s.End;}
   if(Math.Abs(end-duration)>.000001)throw new IOException("Timeline sections do not match the recording length.");
  }
  public static int At(List<ClipSection> sections,double position){int index=sections.FindIndex(s=>position>=s.Start&&position<s.End);return index<0&&sections.Count>0&&Math.Abs(position-sections.Last().End)<.000001?sections.Count-1:index;}
  public static List<ClipSection> Split(List<ClipSection> sections,double duration,double at){
   Validate(sections,duration);var result=sections.Count==0?new List<ClipSection>{new ClipSection(0,duration)}:Copy(sections);if(result.Count>=200)throw new IOException("This clip already has 200 sections.");
   int index=At(result,at);if(index<0||at-result[index].Start<.1-.000001||result[index].End-at<.1-.000001)throw new IOException("Move the playhead at least 0.1 seconds from a section edge before splitting.");var current=result[index];double end=current.End;current.End=at;result.Insert(index+1,new ClipSection(at,end,current.Keep));return result;
  }
  public static List<ClipSection> Kept(List<ClipSection> sections,double duration,double start,double end){
   Validate(sections,duration);end=end==0?duration:end;if(!ProjectStore.Finite(start)||!ProjectStore.Finite(end)||start<0||end>duration||end-start<.1-.000001)throw new IOException("Choose Start and End inside the recording, at least 0.1 seconds apart.");
   var result=new List<ClipSection>();foreach(var s in sections.Count==0?new List<ClipSection>{new ClipSection(0,duration)}:sections){double a=Math.Max(start,s.Start),b=Math.Min(end,s.End);if(!s.Keep||b-a<.000001)continue;var last=result.LastOrDefault();if(last!=null&&Math.Abs(last.End-a)<.000001)last.End=b;else result.Add(new ClipSection(a,b));}return result;
  }
 }
 // Render each retained source interval with the existing compositor. Only the completed join is committed.
 static void RenderCuts(string source,string identity,List<ClipSection> sections,double duration,double start,double end,CanvasPreset layout,int game,int[] settings,string destination,bool gpu,Action<int> progress){
  var ranges=ClipCuts.Kept(sections,duration,start,end);if(ranges.Count==0)throw new IOException("No sections remain inside the trim range. Restore a section or reset cuts before exporting.");
  using(var hold=new FileStream(source,FileMode.Open,FileAccess.Read,FileShare.Read)){
   ProjectStore.CheckSource(source,identity);if(Math.Abs(BatchDuration(source)-duration)>.1)throw new IOException("The recording duration changed. Reopen the clip.");
   string folder=Path.GetDirectoryName(Path.GetFullPath(destination));Directory.CreateDirectory(folder);string work=Path.Combine(Path.GetTempPath(),"VerticalStudio-Cuts-"+Guid.NewGuid().ToString("N")),scratch=Path.Combine(folder,Guid.NewGuid().ToString("N")+".tmp");Directory.CreateDirectory(work);
   try{
    double total=ranges.Sum(r=>r.End-r.Start),finished=0;var parts=new List<string>();var concat=new List<string>();
    foreach(var range in ranges){string part=Path.Combine(work,"part-"+parts.Count+".mp4");double offset=finished;Action<int> report=p=>progress((int)Math.Min(94,95*(offset+(range.End-range.Start)*p/100)/total));
     bool hardware=ranges.Count==1&&gpu;if(game>=0)RenderSavedBuiltIn(source,game,settings,layout,range.Start,range.End-range.Start,part,false,hardware,report);else RenderLayout(source,layout,range.Start,range.End-range.Start,part,false,hardware,report);
     parts.Add(part);concat.Add("file '"+Path.GetFileName(part)+"'");concat.Add("duration "+Probe(part,"-select_streams v:0 -show_entries stream=duration"));finished+=range.End-range.Start;
    }
    string joined=parts[0];if(parts.Count>1){string list=Path.Combine(work,"parts.txt");File.WriteAllLines(list,concat,new UTF8Encoding(false));joined=Path.Combine(work,"joined.mp4");
     using(var process=Run("ffmpeg7","-nostdin -loglevel error -f concat -safe 1 -i "+Q(list)+" -map 0:v:0 -map 0:a:0? -c:v copy -c:a aac -ar 48000 -b:a 256k -movflags +faststart "+Q(joined))){var error=process.StandardError.ReadToEndAsync();process.StandardOutput.ReadToEnd();process.WaitForExit();if(process.ExitCode!=0)throw new IOException("Could not join the kept sections. "+error.Result);}
    }
    if(!File.Exists(joined)||new FileInfo(joined).Length==0)throw new IOException("The joined video is empty.");ProjectStore.CheckSource(source,identity);File.Copy(joined,scratch);CommitRender(scratch,destination);progress(100);
   }finally{if(File.Exists(scratch))File.Delete(scratch);Directory.Delete(work,true);}
  }
 }
 partial class LayoutDesigner {
  List<ClipSection> cutSections=new List<ClipSection>();readonly List<List<ClipSection>> cutUndo=new List<List<ClipSection>>(),cutRedo=new List<List<ClipSection>>();
  Button splitSection,deleteSection,undoCut,redoCut,resetCuts;List<ClipSection> playingSections;int playingSection;
  void SetupCuts(){
   splitSection=ButtonAt(footer,"Split",380,170,82,SplitSection);deleteSection=ButtonAt(footer,"Delete section",470,170,116,ToggleSection);undoCut=ButtonAt(footer,"Undo cut",594,170,82,()=>UndoCut(false));redoCut=ButtonAt(footer,"Redo cut",684,170,82,()=>UndoCut(true));resetCuts=ButtonAt(footer,"Reset cuts",774,170,92,ResetCuts);
   visualTimeline.KeyDown+=(o,e)=>{if(e.KeyCode==Keys.Delete){ToggleSection();e.Handled=true;}else if(e.KeyCode==Keys.S&&!e.Control&&!e.Alt){SplitSection();e.Handled=true;}};
   trimIn.ValueChanged+=(o,e)=>{if(cutSections.Count>0)PausePlayback();};trimOut.ValueChanged+=(o,e)=>{if(cutSections.Count>0)PausePlayback();};UpdateCutControls();
  }
  void UpdateCutControls(){if(splitSection==null)return;bool ready=clip!=""&&!IsWorking;int selected=ClipCuts.At(cutSections,(double)seek.Value);splitSection.Enabled=deleteSection.Enabled=ready;deleteSection.Text=selected>=0&&!cutSections[selected].Keep?"Restore section":"Delete section";undoCut.Enabled=ready&&cutUndo.Count>0;redoCut.Enabled=ready&&cutRedo.Count>0;resetCuts.Enabled=ready&&cutSections.Count>0;visualTimeline.Sections=cutSections;visualTimeline.SectionSelected=selected;}
  void CutCheckpoint(){cutUndo.Add(ClipCuts.Copy(cutSections));if(cutUndo.Count>60)cutUndo.RemoveAt(0);cutRedo.Clear();}
  void CutsChanged(){HideExactPreview();UpdateTimeline();SaveRecovery();try{var kept=ClipCuts.Kept(cutSections,clipLength,(double)trimIn.Value,(double)trimOut.Value);message.Text="Timeline: "+cutSections.Count+" sections / "+kept.Sum(s=>s.End-s.Start).ToString("0.00")+" seconds to export. Click a section to select; Split (S), Delete or Restore. Originals stay unchanged.";}catch(Exception ex){message.Text=ex.Message;}}
  void SplitSection(){if(IsWorking||clip=="")return;PausePlayback();try{var next=ClipCuts.Split(cutSections,clipLength,(double)seek.Value);CutCheckpoint();cutSections=next;CutsChanged();}catch(Exception ex){message.Text=ex.Message;}}
  void ToggleSection(){if(IsWorking||clip=="")return;PausePlayback();if(cutSections.Count==0){CutCheckpoint();cutSections.Add(new ClipSection(0,clipLength,false));}else{int index=ClipCuts.At(cutSections,(double)seek.Value);if(index<0)return;CutCheckpoint();cutSections[index].Keep=!cutSections[index].Keep;}CutsChanged();}
  void UndoCut(bool forward){if(IsWorking||clip=="")return;var from=forward?cutRedo:cutUndo;var to=forward?cutUndo:cutRedo;if(from.Count==0)return;PausePlayback();to.Add(ClipCuts.Copy(cutSections));cutSections=from.Last();from.RemoveAt(from.Count-1);CutsChanged();}
  void ResetCuts(){if(IsWorking||clip==""||cutSections.Count==0)return;PausePlayback();CutCheckpoint();cutSections.Clear();CutsChanged();}
  void ClearCuts(){cutSections=new List<ClipSection>();cutUndo.Clear();cutRedo.Clear();}
  bool StartCutPlayback(){if(clip==""||(previewChoice==null&&cutSections.Count==0)||(previewChoice!=null&&previewChoice.SelectedIndex==1))return false;playingSections=ClipCuts.Kept(cutSections,clipLength,(double)trimIn.Value,(double)trimOut.Value);if(playingSections.Count==0)throw new IOException("Nothing remains to preview. Restore a section or reset cuts.");double at=(double)seek.Value;playingSection=playingSections.FindIndex(s=>s.End>at+.001);if(playingSection<0){playingSection=0;at=playingSections[0].Start;}StartCutSegment(Math.Max(at,playingSections[playingSection].Start));message.Text="Playing kept sections. Removed footage is skipped; joins may briefly pause in the editing preview.";return true;}
  void StartCutSegment(double at){playbackPosition=true;seek.Value=(decimal)at;playbackPosition=false;UpdateTimeline();playback=new LayoutPlayback(clip,at,playingSections[playingSection].End-at);playButton.Text="Pause";playbackTimer.Start();}
  void NextCutSegment(){double end=playingSections[playingSection].End;playback.Dispose();playback=null;playingSection++;if(playingSection<playingSections.Count){try{StartCutSegment(playingSections[playingSection].Start);}catch(Exception ex){PausePlayback();message.Text=ex.Message;}}else{PausePlayback();playbackPosition=true;seek.Value=(decimal)end;playbackPosition=false;UpdateTimeline();message.Text="End of kept sections. Play to replay the edit.";}}
 }
}

partial class Studio {
 public static class ReviewCache {
  public static string Root{get{return Path.Combine(home,"Reviews");}}
  static string FileFor(string source){using(var hash=System.Security.Cryptography.SHA256.Create()){string key=BitConverter.ToString(hash.ComputeHash(Encoding.UTF8.GetBytes(Path.GetFullPath(source).ToUpperInvariant()))).Replace("-","");return Path.Combine(Root,key+".vstudio.json");}}
  public static void Save(HighlightProject review){review.Validate();ProjectStore.Save(FileFor(review.Source),new EditProject{Layout=review.Layout??LayoutLibrary.FromLegacy(0,review.Legacy),Highlights=review});}
  public static HighlightProject Load(string source,string identity){string path=FileFor(source);if(!File.Exists(path))return null;var p=ProjectStore.Load(path).Highlights;if(p==null||!String.Equals(Path.GetFullPath(p.Source),Path.GetFullPath(source),StringComparison.OrdinalIgnoreCase)||p.Identity!=identity)return null;ProjectStore.CheckSource(source,identity);return p;}
 }
 partial class HighlightWindow {
  FlowLayoutPanel reviewCards;Label cardPageLabel;Button previousCards,nextCards;int cardPage,cardGeneration;bool cardsLoading;
  readonly ComboBox exportMode=new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList};
  void SetupReviewCards(){
   Control host=grid.Parent;grid.Visible=false;reviewCards=new FlowLayoutPanel{Dock=DockStyle.Fill,AutoScroll=true,FlowDirection=FlowDirection.TopDown,WrapContents=false,BackColor=BackColor};host.Controls.Add(reviewCards);reviewCards.BringToFront();var paging=new Panel{Dock=DockStyle.Bottom,Height=38};host.Controls.Add(paging);reviewCards.BringToFront();previousCards=B(paging,"Previous",4,3,88,()=>{if(cardPage>0){cardPage--;RefreshCards();}});nextCards=B(paging,"Next",252,3,88,()=>{cardPage++;RefreshCards();});cardPageLabel=new Label{Bounds=new Rectangle(96,8,150,26),TextAlign=ContentAlignment.MiddleCenter};paging.Controls.Add(cardPageLabel);
   exportMode.Items.AddRange(new object[]{"One reel","Separate clips"});exportMode.SelectedIndex=0;exportMode.SetBounds(750,82,270,28);controls.Controls.Add(exportMode);exportMode.SelectedIndexChanged+=(o,e)=>SaveReview();
   KeyPreview=true;KeyDown+=(o,e)=>{if(busy||ActiveControl is TextBoxBase||ActiveControl is NumericUpDown||ActiveControl is ComboBox)return;int index=grid.CurrentRow==null?-1:grid.CurrentRow.Index;if(e.KeyCode==Keys.K&&index>=0)KeepCard(index,true);else if(e.KeyCode==Keys.S&&index>=0)KeepCard(index,false);else if(e.KeyCode==Keys.R&&index>=0)ReplayCard(index);else if(e.KeyCode==Keys.Down&&grid.Rows.Count>0)SelectCard(Math.Min(grid.Rows.Count-1,index+1));else if(e.KeyCode==Keys.Up&&index>0)SelectCard(index-1);else return;e.SuppressKeyPress=true;};
   FormClosed+=(o,e)=>cardGeneration++;RefreshCards();
  }
  void SelectCard(int index){if(busy||index<0||index>=grid.Rows.Count)return;grid.CurrentCell=grid.Rows[index].Cells[0];SelectMoment();if(cardPage!=index/12){cardPage=index/12;RefreshCards();}else foreach(Control card in reviewCards.Controls)card.Invalidate();}
  void KeepCard(int index,bool keep){if(busy)return;SelectCard(index);grid.Rows[index].Cells[0].Value=keep;SaveReview();RefreshCards();}
  void ReplayCard(int index){if(busy)return;Stop();SelectCard(index);position=Selected.Start;TogglePlay();}
  void SaveReview(){if(loading||busy||source=="")return;try{ReviewCache.Save(CaptureProject());dirty=false;}catch(Exception ex){status.Text="Review is not saved yet. "+ex.Message;}}
  void RefreshCards(){if(reviewCards==null)return;cardGeneration++;foreach(Control c in reviewCards.Controls.Cast<Control>().ToArray()){var pic=c.Controls.OfType<PictureBox>().FirstOrDefault();if(pic!=null&&pic.Image!=null)pic.Image.Dispose();c.Dispose();}reviewCards.Controls.Clear();int count=grid.Rows.Count;cardPage=Math.Max(0,Math.Min(cardPage,Math.Max(0,(count-1)/12)));previousCards.Enabled=!busy&&cardPage>0;nextCards.Enabled=!busy&&(cardPage+1)*12<count;cardPageLabel.Text=count==0?"No candidates":(cardPage+1)+" / "+((count+11)/12)+" pages";
   for(int i=cardPage*12;i<Math.Min(count,(cardPage+1)*12);i++){int index=i;var item=(HighlightMoment)grid.Rows[i].Tag;var card=new Panel{Width=310,Height=155,BackColor=item.Keep?Color.FromArgb(28,66,59):Color.FromArgb(30,39,52),Margin=new Padding(6)};var picture=new PictureBox{Bounds=new Rectangle(8,8,144,81),SizeMode=PictureBoxSizeMode.Zoom,BackColor=Color.Black,Tag=index};card.Controls.Add(picture);L(card,"Moment "+(i+1)+(item.Keep?" / Kept":" / Not kept"),160,8,145);var detail=new Label{Bounds=new Rectangle(160,33,145,72),Text=item.Start.ToString("0.0")+"–"+item.End.ToString("0.0")+" sec\n"+item.Events+" cues"};card.Controls.Add(detail);picture.Click+=(o,e)=>SelectCard(index);B(card,"Keep (K)",8,112,92,()=>KeepCard(index,true));B(card,"Skip (S)",108,112,92,()=>KeepCard(index,false));B(card,"Replay (R)",208,112,94,()=>ReplayCard(index));card.Enabled=!busy;card.Paint+=(o,e)=>{if(grid.CurrentRow!=null&&grid.CurrentRow.Index==index)using(var pen=new Pen(Color.Aquamarine,2))e.Graphics.DrawRectangle(pen,1,1,card.Width-3,card.Height-3);};reviewCards.Controls.Add(card);}
   LoadCardImages();
  }
  async void LoadCardImages(){if(cardsLoading||source==""||IsDisposed||busy)return;cardsLoading=true;int generation=cardGeneration;string path=source;var cards=reviewCards.Controls.Cast<Control>().Select(c=>c.Controls.OfType<PictureBox>().First()).ToArray();try{foreach(var pic in cards){int index=(int)pic.Tag;double at=((HighlightMoment)grid.Rows[index].Tag).Start;var image=await ProjectStore.ReadTimelineBitmap(path,at,System.Threading.CancellationToken.None);if(IsDisposed||generation!=cardGeneration||pic.IsDisposed){image.Dispose();return;}pic.Image=image;}}catch(Exception){/* Cards and review controls remain usable without a thumbnail. */}finally{cardsLoading=false;if(!IsDisposed&&generation!=cardGeneration)LoadCardImages();}}
 }
 static string ExportHighlightClips(string source,string identity,List<HighlightMoment> moments,CanvasPreset preset,int[] settings,string exports,System.Threading.CancellationToken token,Action<int> report){
  var selected=moments.Where(m=>m.Keep).OrderBy(m=>m.Start).ToList();if(selected.Count==0)throw new IOException("Keep at least one moment first.");string last="";int completed=0;try{foreach(var item in selected){token.ThrowIfCancellationRequested();int offset=completed;last=ExportHighlights(source,identity,new[]{item},preset,settings,exports,token,p=>report((offset*100+p)/selected.Count));completed++;}return last;}catch(Exception ex){throw new IOException(completed+" separate clips completed and kept. Remaining clips were not completed. "+ex.Message,ex);}
 }
}

partial class Studio {
 public static RectangleF SafeBounds(RectangleF viewport,string platform){float right=platform=="YouTube Shorts"?.18f:.20f;float bottom=platform=="Instagram Reels"?.26f:.30f;return new RectangleF(viewport.X+viewport.Width*.07f,viewport.Y+viewport.Height*.12f,viewport.Width*(1-.07f-right),viewport.Height*(1-.12f-bottom));}
 static void PaintSafeArea(Graphics g,RectangleF viewport,string platform,Font font){if(String.IsNullOrEmpty(platform))return;var safe=SafeBounds(viewport,platform);using(var shade=new SolidBrush(Color.FromArgb(90,0,0,0))){g.FillRectangle(shade,viewport.X,viewport.Y,viewport.Width,safe.Top-viewport.Top);g.FillRectangle(shade,viewport.X,safe.Bottom,viewport.Width,viewport.Bottom-safe.Bottom);g.FillRectangle(shade,viewport.X,safe.Top,safe.Left-viewport.Left,safe.Height);g.FillRectangle(shade,safe.Right,safe.Top,viewport.Right-safe.Right,safe.Height);}using(var pen=new Pen(Color.Gold,2)){pen.DashStyle=DashStyle.Dash;g.DrawRectangle(pen,safe.X,safe.Y,safe.Width,safe.Height);}g.DrawString("Approximate safe area",font,Brushes.Gold,safe.X+4,safe.Y+4);}
 partial class LayoutDesigner {
  void SetupGuides(){var guides=new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList,Bounds=new Rectangle(692,12,202,28),AccessibleName="Platform safe area guides"};guides.Items.AddRange(new object[]{"Safe-area guides off","TikTok","Instagram Reels","YouTube Shorts"});guides.SelectedIndex=0;toolbar.Controls.Add(guides);guides.SelectedIndexChanged+=(o,e)=>{canvas.SafeArea=guides.SelectedIndex==0?"":(string)guides.SelectedItem;canvas.Invalidate();exactPreview.Invalidate();message.Text="Safe-area guides are approximate: platform controls vary by device. Guides never appear in saved videos.";};exactPreview.Paint+=(o,e)=>{if(exactPreview.Image==null)return;float w=exactPreview.ClientSize.Width,h=exactPreview.ClientSize.Height;float ratio=(float)exactPreview.Image.Width/exactPreview.Image.Height;if(w/h>ratio)w=h*ratio;else h=w/ratio;PaintSafeArea(e.Graphics,new RectangleF((exactPreview.Width-w)/2,(exactPreview.Height-h)/2,w,h),canvas.SafeArea,Font);};}
  async void OpenDemo(){if(IsWorking)return;try{await NavigateSection("Editor");busy=true;message.Text="Preparing the original demo...";string demo=await Task.Run(()=>CreateDemo());busy=false;await ImportClips(new[]{demo});}catch(Exception ex){message.Text="Cannot open demo. "+ex.Message;}finally{busy=false;}}
 }
 // Trim a finished portrait video without applying a second game crop or overlay.
 static double FinishedDuration(string path){double value=Double.Parse(Probe(path,"-show_entries format=duration"),CultureInfo.InvariantCulture);if(!ProjectStore.Finite(value)||value<=0)throw new IOException("Video duration is unavailable.");return value;}
 public static string TrimFinishedVideo(string path,string identity,double start,double end,System.Threading.CancellationToken token){
  EnsureTools();double duration=FinishedDuration(path);
  if(!ProjectStore.Finite(start)||!ProjectStore.Finite(end)||start<0||end>duration||end-start<.1)throw new IOException("Choose a range of at least 0.1 seconds inside the video.");
  string scratch=Path.Combine(Path.GetDirectoryName(path),Guid.NewGuid().ToString("N")+".mp4"),backup=path+"."+Guid.NewGuid().ToString("N")+".before-trim.bak";
  try{
   using(var hold=new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.Read))using(var guard=new AutoRenderGuard(()=>token.IsCancellationRequested?"Trim cancelled.":"")){
    ProjectStore.CheckSource(path,identity);
    using(var process=Run("ffmpeg7",Input(path,start,0)+"-t "+(end-start).ToString("0.###",CultureInfo.InvariantCulture)+" -map 0:v:0 -map 0:a:0? -c:v libx264 -preset fast -crf 18 -c:a aac -b:a 256k -movflags +faststart "+Q(scratch))){var error=process.StandardError.ReadToEndAsync();process.StandardOutput.ReadToEnd();process.WaitForExit();token.ThrowIfCancellationRequested();if(process.ExitCode!=0)throw new IOException("Could not trim the video. "+error.Result);}
    double result=FinishedDuration(scratch);if(Math.Abs(result-(end-start))>.25)throw new IOException("Trim duration verification failed. Original video retained.");
   }
   token.ThrowIfCancellationRequested();ProjectStore.CheckSource(path,identity);File.Replace(scratch,path,backup);try{ReviewInboxStore.AfterTrim(path,identity,start,end);}catch{/* Changed identity hides stale markers if metadata cannot be updated. */}return backup;
  }finally{if(File.Exists(scratch))File.Delete(scratch);}
 }
 public static bool TrimFinishedDialog(IWin32Window owner,string path){
  EnsureTools();double length=FinishedDuration(path);string identity=HighlightIdentity(path);bool working=false;var cancel=new System.Threading.CancellationTokenSource();
  using(var dialog=new Form{Text="Trim saved video",ClientSize=new Size(690,570),StartPosition=FormStartPosition.CenterParent,BackColor=Color.FromArgb(20,26,35),ForeColor=Color.WhiteSmoke,Font=new Font("Segoe UI",10),FormBorderStyle=FormBorderStyle.FixedDialog,MaximizeBox=false})
  using(var preview=new ReviewPreview(path){Left=16,Top=16}){
   dialog.Controls.Add(preview);
   var help=new Label{Left=278,Top=18,Width=392,Height=92,Text="Keep a range from your finished video. Your layout and overlays stay intact. Save replaces this video and keeps a .before-trim.bak backup beside it. Review again before posting."};dialog.Controls.Add(help);
   var start=new NumericUpDown{Left=278,Top=145,Width=160,DecimalPlaces=2,Maximum=(decimal)length};var end=new NumericUpDown{Left=485,Top=145,Width=160,DecimalPlaces=2,Maximum=(decimal)length,Value=(decimal)length};
   dialog.Controls.Add(new Label{Text="Start (seconds)",Left=278,Top=115,Width=160});dialog.Controls.Add(new Label{Text="End (seconds)",Left=485,Top=115,Width=160});dialog.Controls.Add(start);dialog.Controls.Add(end);
   var timeline=new TrackBar{Left=278,Top=200,Width=370,Maximum=10000,TickStyle=TickStyle.None,AccessibleName="Review position"};dialog.Controls.Add(timeline);
   var note=new Label{Left=278,Top=275,Width=385,Height=150,Text="Use the timeline to review, then set Start and End. Play includes the original footage so you can check your boundaries."};dialog.Controls.Add(note);
   var setStart=new StudioButton{Text="Start here",Left=278,Top=235,Width=165};var setEnd=new StudioButton{Text="End here",Left=478,Top=235,Width=165};dialog.Controls.Add(setStart);dialog.Controls.Add(setEnd);
   timeline.Scroll+=(o,e)=>preview.Seek(length*timeline.Value/10000);setStart.Click+=(o,e)=>start.Value=(decimal)(length*timeline.Value/10000);setEnd.Click+=(o,e)=>end.Value=(decimal)(length*timeline.Value/10000);start.ValueChanged+=(o,e)=>{timeline.Value=(int)(10000*(double)start.Value/length);preview.Seek((double)start.Value);};end.ValueChanged+=(o,e)=>{timeline.Value=(int)(10000*(double)end.Value/length);preview.Seek(Math.Max(0,(double)end.Value-.05));};
   var save=new StudioButton{Text="Save trim to this video",Left=278,Top=455,Width=365,Height=36};dialog.Controls.Add(save);
   var close=new StudioButton{Text="Cancel",Left=278,Top=505,Width=365,Height=32};dialog.Controls.Add(close);close.Click+=(o,e)=>{if(working){cancel.Cancel();note.Text="Cancelling. Your original video will stay intact.";}else dialog.Close();};
   dialog.FormClosing+=(o,e)=>{if(working){e.Cancel=true;cancel.Cancel();}};
   save.Click+=async(o,e)=>{if(working)return;if(end.Value-start.Value<.1m){note.Text="End must be at least 0.1 seconds after Start.";return;}working=true;save.Enabled=start.Enabled=end.Enabled=timeline.Enabled=setStart.Enabled=setEnd.Enabled=preview.Enabled=false;preview.Pause();note.Text="Trimming locally. Please wait; nothing is uploaded.";double a=(double)start.Value,b=(double)end.Value;
    try{await Task.Run(()=>TrimFinishedVideo(path,identity,a,b,cancel.Token));working=false;dialog.DialogResult=DialogResult.OK;}catch(Exception ex){note.Text=ex is OperationCanceledException?"Cancelled. Original video retained.":ex.Message;cancel.Dispose();cancel=new System.Threading.CancellationTokenSource();}finally{working=false;save.Enabled=start.Enabled=end.Enabled=timeline.Enabled=setStart.Enabled=setEnd.Enabled=preview.Enabled=true;}};
   try{return dialog.ShowDialog(owner)==DialogResult.OK;}finally{cancel.Dispose();}
  }
 }
 public class EventCue {public double Time;public string Kind="Event";}
 public class ReviewEntry {
  public string Id="",Source="",SourceIdentity="",Output="",OutputIdentity="",Game="",Note="";
  public double Duration;public DateTime Created;public bool Dismissed;
  public List<EventCue> Events=new List<EventCue>(),SourceEvents=new List<EventCue>();
 }
 public static class ReviewInboxStore {
  public static string Root{get{return Path.Combine(ReviewCache.Root,"Inbox");}}
  static readonly object gate=new object();
  static string EntryPath(string id){Guid value;if(!Guid.TryParseExact(id,"N",out value))throw new IOException("Invalid review entry.");return Path.Combine(Root,id+".json");}
  public static void Save(ReviewEntry item){lock(gate){Directory.CreateDirectory(Root);string path=EntryPath(item.Id),temp=path+".tmp";File.WriteAllText(temp,new JavaScriptSerializer{MaxJsonLength=16777216}.Serialize(item));if(File.Exists(path))File.Replace(temp,path,null);else File.Move(temp,path);}}
  public static List<ReviewEntry> Load(){lock(gate){var result=new List<ReviewEntry>();if(!Directory.Exists(Root))return result;foreach(string path in Directory.GetFiles(Root,"*.json")){var item=new JavaScriptSerializer{MaxJsonLength=16777216}.Deserialize<ReviewEntry>(File.ReadAllText(path));if(item==null||item.Events==null||item.SourceEvents==null||item.Output==null||item.Source==null||item.Note==null||item.Game==null||!ProjectStore.Finite(item.Duration)||item.Duration<0||item.Events.Concat(item.SourceEvents).Any(c=>c==null||c.Kind==null||!ProjectStore.Finite(c.Time)||c.Time<0))throw new IOException("Cannot read an inbox record. Your videos are unchanged.");EntryPath(item.Id);result.Add(item);}return result.OrderByDescending(x=>x.Created).ToList();}}
  public static List<EventCue> MapEvents(IEnumerable<HighlightMoment> moments){var result=new List<EventCue>();double offset=0;foreach(var m in moments.OrderBy(m=>m.Start)){foreach(var cue in (m.Cues??new List<EventCue>()).Where(c=>c.Time>=m.Start&&c.Time<m.End))result.Add(new EventCue{Time=offset+cue.Time-m.Start,Kind=cue.Kind});offset+=m.End-m.Start;}return result;}
  public static void Record(string source,string output,string game,double length,List<HighlightMoment> moments,string note){
   var item=new ReviewEntry{Id=Guid.NewGuid().ToString("N"),Source=source,SourceIdentity=HighlightIdentity(source),Output=output,OutputIdentity=HighlightIdentity(output),Game=game,Created=DateTime.UtcNow,Duration=moments.Count==0?length:moments.Sum(m=>m.End-m.Start),Note=note,Events=MapEvents(moments),SourceEvents=moments.SelectMany(m=>m.Cues??new List<EventCue>()).Select(c=>new EventCue{Time=c.Time,Kind=c.Kind}).ToList()};Save(item);
  }
  public static bool Current(ReviewEntry item){return File.Exists(item.Output)&&HighlightIdentity(item.Output)==item.OutputIdentity;}
  public static void Dismiss(ReviewEntry item,bool dismiss){lock(gate){var current=Load().First(x=>x.Id==item.Id);current.Dismissed=dismiss;Save(current);}}
  public static List<EventCue> ForSource(string path){if(path==""||!File.Exists(path))return new List<EventCue>();string identity=HighlightIdentity(path);var item=Load().FirstOrDefault(x=>String.Equals(x.Source,path,StringComparison.OrdinalIgnoreCase)&&x.SourceIdentity==identity);return item==null?new List<EventCue>():item.SourceEvents;}
  public static void AfterTrim(string path,string identity,double start,double end){lock(gate){foreach(var item in Load().Where(x=>String.Equals(x.Output,path,StringComparison.OrdinalIgnoreCase)&&x.OutputIdentity==identity)){item.Events=item.Events.Where(c=>c.Time>=start&&c.Time<end).Select(c=>new EventCue{Time=c.Time-start,Kind=c.Kind}).ToList();item.Duration=end-start;item.OutputIdentity=HighlightIdentity(path);item.Note="Trim adjusted. Original backup kept beside the video. Review before sharing.";Save(item);}}}
  public static void ImportHistory(string state){lock(gate){var known=Load();foreach(var item in ActivitySnapshot.Load(state).Items.Where(x=>x.Status=="Completed"&&File.Exists(x.Output))){if(known.Any(x=>String.Equals(x.Output,item.Output,StringComparison.OrdinalIgnoreCase)))continue;var entry=new ReviewEntry{Id=Guid.NewGuid().ToString("N"),Source=item.Source,SourceIdentity=File.Exists(item.Source)?HighlightIdentity(item.Source):"",Output=item.Output,OutputIdentity=HighlightIdentity(item.Output),Game=GameLayout(item.Source)==0?"Valorant":GameLayout(item.Source)==1?"Rocket League":"Other game",Created=item.Updated,Note="Earlier export: event markers were not recorded. "+item.Error};Save(entry);known.Add(entry);}}}
 }
 class ReviewInbox:Panel {
  readonly ListView list=new ListView{Dock=DockStyle.Fill,View=View.Details,FullRowSelect=true,MultiSelect=false,HideSelection=false,BackColor=Color.FromArgb(28,35,47),ForeColor=Color.WhiteSmoke};
  readonly ImageList images=new ImageList{ImageSize=new Size(96,72),ColorDepth=ColorDepth.Depth32Bit};
  readonly Panel detail=new Panel{Dock=DockStyle.Right,Width=360,BackColor=Color.FromArgb(24,31,42)};readonly Label hint=new Label{Dock=DockStyle.Top,Height=62,Padding=new Padding(12)};
  readonly Label inboxTitle=new Label{Text="Ready to review",Width=270,Height=32,ForeColor=Color.Aquamarine,Font=new Font("Segoe UI Semibold",12),TextAlign=ContentAlignment.MiddleLeft};
  readonly CheckBox dismissed=new CheckBox{Text="Show dismissed",AutoSize=true};readonly Timer timer=new Timer{Interval=4000};readonly Action<ReviewEntry,bool> share;
  ReviewPreview preview;ClipTimeline timeline;bool reading;string signature=null;int selectionVersion;List<ReviewEntry> entries=new List<ReviewEntry>();
  public ReviewInbox(Action<ReviewEntry,bool> open){share=open;Dock=DockStyle.Fill;BackColor=Color.FromArgb(20,26,35);ForeColor=Color.WhiteSmoke;Font=new Font("Segoe UI",10);var header=new FlowLayoutPanel{Dock=DockStyle.Top,Height=46,Padding=new Padding(8)};var refresh=new StudioButton{Text="Refresh",Width=100};header.Controls.Add(inboxTitle);header.Controls.Add(refresh);header.Controls.Add(dismissed);Controls.Add(list);Controls.Add(detail);Controls.Add(hint);Controls.Add(header);list.SmallImageList=images;list.Columns.Add("Video",270);list.Columns.Add("Game / length",150);list.Columns.Add("Detected events",180);list.SizeChanged+=(o,e)=>{int available=Math.Max(320,list.ClientSize.Width-22);list.Columns[0].Width=available*45/100;list.Columns[1].Width=available*24/100;list.Columns[2].Width=available-list.Columns[0].Width-list.Columns[1].Width;};list.SelectedIndexChanged+=(o,e)=>SelectEntry();list.DoubleClick+=(o,e)=>SelectEntry();refresh.Click+=(o,e)=>{signature=null;RefreshInbox();};dismissed.CheckedChanged+=(o,e)=>{signature=null;RefreshInbox();};timer.Tick+=(o,e)=>{if(Visible)RefreshInbox();};VisibleChanged+=(o,e)=>{if(Visible)RefreshInbox();else if(preview!=null)preview.Pause();};timer.Start();}
  public void PausePreview(){if(preview!=null)preview.Pause();}
  ReviewEntry Selected{get{return list.SelectedItems.Count==0?null:list.SelectedItems[0].Tag as ReviewEntry;}}
  public async void RefreshInbox(){if(reading||IsDisposed)return;reading=true;try{ReviewInboxStore.ImportHistory(FolderSettings.Load().StateFolder());var all=ReviewInboxStore.Load();var visible=all.Where(x=>x.Dismissed==dismissed.Checked).ToList();string stamp=String.Join("|",visible.Select(x=>x.Id+":"+x.OutputIdentity+":"+File.Exists(x.Output)));if(stamp==signature)return;string selected=Selected==null?"":Selected.Id;selectionVersion++;signature=stamp;entries=visible;inboxTitle.Text=(dismissed.Checked?"Dismissed":"Ready to review")+" / "+entries.Count;list.BeginUpdate();list.Items.Clear();images.Images.Clear();using(var empty=new Bitmap(96,72))images.Images.Add(empty);foreach(var item in entries){string events=item.Events.Count==0?"No recorded events":String.Join(", ",item.Events.GroupBy(c=>c.Kind).Select(g=>g.Count()+" "+g.Key));var row=new ListViewItem(Path.GetFileName(item.Output),0){Tag=item};row.SubItems.Add(item.Game+" / "+(item.Duration>0?TimeSpan.FromSeconds(item.Duration).ToString(@"m\:ss"):"Earlier export"));row.SubItems.Add(File.Exists(item.Output)?events:"Video unavailable — reconnect its folder");list.Items.Add(row);if(item.Id==selected)row.Selected=true;}if(list.SelectedItems.Count==0&&list.Items.Count>0)list.Items[0].Selected=true;list.EndUpdate();hint.Text=entries.Count==0?"Nothing waiting here. New automatic exports appear here for review. Nothing posts automatically.":entries.Count+" "+(dismissed.Checked?"dismissed videos":"videos ready to review")+". Select a video to preview its detected events.";
   foreach(ListViewItem row in list.Items.Cast<ListViewItem>().ToArray()){var item=(ReviewEntry)row.Tag;if(!File.Exists(item.Output))continue;try{using(var bitmap=await ReadPreviewBitmap(item.Output,0)){if(IsDisposed)return;images.Images.Add(bitmap);row.ImageIndex=images.Images.Count-1;}}catch{/* Missing decoder never hides the review actions. */}if(IsDisposed)return;}
  }catch(Exception ex){signature=null;hint.Text="Cannot refresh Ready to review. "+ex.Message;}finally{reading=false;}}
  async void SelectEntry(){int version=++selectionVersion;foreach(Control control in detail.Controls.Cast<Control>().ToArray())control.Dispose();preview=null;timeline=null;var item=Selected;if(item==null)return;var title=new Label{AutoEllipsis=true,Text=item.Game+" / "+Path.GetFileName(item.Output),Bounds=new Rectangle(12,8,316,48)};detail.Controls.Add(title);
   var actions=new FlowLayoutPanel{Bounds=new Rectangle(4,524,344,118),Padding=new Padding(8),WrapContents=true};detail.Controls.Add(actions);Action<string,Action> button=(text,action)=>{var b=new StudioButton{Text=text,Width=150,Height=32};if(text=="Review"){b.BackColor=Color.FromArgb(108,238,208);b.ForeColor=Color.FromArgb(19,24,34);}b.Enabled=text=="Next clip"?list.Items.Count>1:(text=="Review"||text=="Edit trim"||text=="Show file")?File.Exists(item.Output):true;actions.Controls.Add(b);b.Click+=(o,e)=>{try{action();}catch(Exception ex){hint.Text=ex.Message;}};};
   button("Review",()=>{if(preview!=null)preview.Pause();share(item,false);});button("Edit trim",()=>{if(preview!=null)preview.Pause();share(item,true);});button("Next clip",()=>{if(list.Items.Count<2)return;int index=list.SelectedIndices.Count==0?0:list.SelectedIndices[0];list.Items[(index+1)%list.Items.Count].Selected=true;list.Items[(index+1)%list.Items.Count].EnsureVisible();});button(item.Dismissed?"Restore":"Dismiss",()=>{ReviewInboxStore.Dismiss(item,!item.Dismissed);signature=null;RefreshInbox();});button("Show file",()=>{if(!File.Exists(item.Output))throw new IOException("Video unavailable. Reconnect its folder.");Process.Start("explorer.exe","/select,"+Q(item.Output));});
   detail.AutoScroll=true;detail.AutoScrollMinSize=new Size(0,650);
   if(!File.Exists(item.Output)){hint.Text="This video is unavailable. Reconnect its folder, or dismiss it. Dismiss never deletes a video.";return;}
   try{EnsureTools();bool current=ReviewInboxStore.Current(item);double length=await Task.Run(()=>FinishedDuration(item.Output));if(IsDisposed||version!=selectionVersion)return;
    preview=new ReviewPreview(item.Output){Left=60,Top=58};preview.CompactView();detail.Controls.Add(preview);timeline=new ClipTimeline{Bounds=new Rectangle(8,470,324,44),Duration=length,CanTrim=false,EventMarkers=current?item.Events:new List<EventCue>()};detail.Controls.Add(timeline);timeline.Change=(a,b,p)=>preview.Seek(Math.Min(p,Math.Max(0,length-.05)));preview.PositionChanged=p=>{if(timeline==null||timeline.IsDisposed)return;timeline.Position=p;timeline.Invalidate();};
    var picker=new ComboBox{Left=8,Top=432,Width=324,DropDownStyle=ComboBoxStyle.DropDownList,AccessibleName="Detected events: choose to jump"};detail.Controls.Add(picker);picker.Items.Add("Jump to a detected event...");foreach(var cue in timeline.EventMarkers)picker.Items.Add(TimeSpan.FromSeconds(cue.Time).ToString(@"m\:ss\.ff")+" / "+cue.Kind);picker.SelectedIndex=0;picker.SelectedIndexChanged+=(o,e)=>{if(picker.SelectedIndex>0)timeline.MoveTo(3,timeline.EventMarkers[picker.SelectedIndex-1].Time);};hint.Text=current?(item.Note==""?"Review opens publishing without uploading. Edit trim adjusts this video. Dismiss keeps the file.":item.Note):"Video changed since export. Old markers are hidden; review the current video before sharing.";
   }catch(Exception ex){if(!IsDisposed&&version==selectionVersion)hint.Text="Preview unavailable. "+ex.Message;}
  }
  protected override void Dispose(bool disposing){if(disposing){selectionVersion++;timer.Dispose();images.Dispose();}base.Dispose(disposing);}
 }
 public class ReviewPreview:Panel {
  public Action<double> PositionChanged;
  readonly PictureBox picture=new PictureBox{BackColor=Color.Black,SizeMode=PictureBoxSizeMode.StretchImage};readonly Button play=new Button{Text="Play",Width=110,Height=32};readonly CheckBox mute=new CheckBox{Text="Mute",Checked=true,Width=100,Height=32};readonly Label hint=new Label{Height=44};readonly Timer timer=new Timer{Interval=33};readonly string file;LayoutPlayback playback;double position;bool loading;
  public ReviewPreview(string path){file=path;Width=240;Height=522;picture.SetBounds(0,0,240,426);play.Location=new Point(0,434);mute.Location=new Point(126,434);hint.SetBounds(0,472,240,48);Controls.AddRange(new Control[]{picture,play,mute,hint});play.Click+=(o,e)=>{if(playback!=null){Stop();return;}try{playback=new LayoutPlayback(file,position,70,mute.Checked);play.Text="Pause";timer.Start();}catch(Exception ex){hint.Text=ex.Message;}};mute.CheckedChanged+=(o,e)=>{if(playback!=null)playback.SetVolume(70,mute.Checked);};timer.Tick+=(o,e)=>{double at;bool done;string error;var image=playback.Take(out at,out done,out error);if(image!=null){var old=picture.Image;picture.Image=image;if(old!=null)old.Dispose();position=at;if(PositionChanged!=null)PositionChanged(at);}if(done){Stop();position=0;hint.Text=error==""?"End of video. Play to replay.":error;}};HandleCreated+=(o,e)=>FirstFrame();}
  public void CompactView(){Width=216;Height=370;picture.SetBounds(28,0,160,284);play.Location=new Point(0,290);mute.Location=new Point(116,290);hint.SetBounds(0,328,216,40);}
  public void Pause(){Stop();}
  public void Seek(double at){Stop();position=at;if(PositionChanged!=null)PositionChanged(at);FirstFrame();}
  async void FirstFrame(){if(loading)return;loading=true;double requested=position;try{var image=await ReadPreviewBitmap(file,requested);if(IsDisposed){image.Dispose();return;}if(playback==null){var old=picture.Image;picture.Image=image;if(old!=null)old.Dispose();}else image.Dispose();}catch(Exception ex){if(!IsDisposed)hint.Text="Preview unavailable: "+ex.Message;}finally{loading=false;if(!IsDisposed&&position!=requested&&playback==null)FirstFrame();}}
  void Stop(){timer.Stop();if(playback!=null){playback.Dispose();playback=null;}play.Text="Play";}
  protected override void Dispose(bool disposing){if(disposing){Stop();timer.Dispose();if(picture.Image!=null){picture.Image.Dispose();picture.Image=null;}}base.Dispose(disposing);}
 }
}
