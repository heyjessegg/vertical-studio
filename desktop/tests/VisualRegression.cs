using System;
using System.IO;
using System.Linq;
using System.Drawing;
using System.Diagnostics;
using System.Reflection;
class VisualRegression {
 static Type studio;static string root,ff,probe;
 static BindingFlags flags=BindingFlags.Static|BindingFlags.NonPublic;
 static string Q(string s){return "\""+s+"\"";}
 static void Check(bool ok,string message){if(!ok)throw new Exception(message);}
 static string Run(string exe,string args){
 using(var process=Process.Start(new ProcessStartInfo(exe,args){UseShellExecute=false,CreateNoWindow=true,RedirectStandardOutput=true,RedirectStandardError=true})){
 var error=process.StandardError.ReadToEndAsync();string text=process.StandardOutput.ReadToEnd();process.WaitForExit();
 if(process.ExitCode!=0)throw new Exception("Fixture tool failed: "+error.Result);return text.Trim();
 }}
 static void Fixture(string path,int rows){
 using(var image=new Bitmap(1920,1080))using(var graphics=Graphics.FromImage(image)){
 graphics.Clear(Color.FromArgb(20,30,40));
 graphics.FillRectangle(Brushes.Lime,0,0,1920,30);graphics.FillRectangle(Brushes.Yellow,0,1050,1920,30);
 graphics.FillRectangle(Brushes.Lime,430,400,40,280);graphics.FillRectangle(Brushes.Red,1450,400,40,280);
 graphics.FillRectangle(Brushes.Blue,900,500,120,80);
 graphics.FillRectangle(Brushes.Magenta,1576,778,228,228);
 for(int row=0;row<rows;row++){using(var brush=new SolidBrush(row%2==0?Color.FromArgb(230,30,30):Color.FromArgb(30,220,190)))graphics.FillRectangle(brush,1320,92+row*40,592,40);graphics.FillRectangle(Brushes.White,1700,104+row*40,32,8);}
 if(rows==0)graphics.FillRectangle(Brushes.Red,1320,92,592,40);
 image.Save(path);
 }}
 static string Render(string source,int game,double duration,string name,bool still=false,int[] preset=null){
 string path=Path.Combine(root,name);
 if(preset==null)preset=(int[])studio.GetMethod("Default",flags).Invoke(null,new object[]{game});
 try{studio.GetMethod("Render",flags).Invoke(null,new object[]{source,game,preset,0.0,duration,path,still,false,new Action<int>(p=>{})});}
 catch(TargetInvocationException ex){throw ex.InnerException;}
 return path;
 }
 static Bitmap Frame(string input,double seconds,string name){
 string path=Path.Combine(root,name+".png");
 Run(ff,"-nostdin -loglevel error -ss "+seconds.ToString(System.Globalization.CultureInfo.InvariantCulture)+" -i "+Q(input)+" -frames:v 1 "+Q(path));return new Bitmap(path);
 }
 static bool Red(Color p){return p.R>150&&p.G<100&&p.B<100;}
 static bool Cyan(Color p){return p.R<100&&p.G>150&&p.B>120;}
 static bool Dark(Color p){return p.R<100&&p.G<100&&p.B<100;}
 static void Geometry(Bitmap image,bool rocket){
 Check(image.Width==1080&&image.Height==1920,"Portrait dimensions changed");
 Color centre=image.GetPixel(540,960);Check(centre.B>180&&centre.R<80,"Gameplay centre moved");
 Color top=image.GetPixel(540,rocket?300:430),above=image.GetPixel(540,rocket?270:400),bottom=image.GetPixel(540,rocket?1620:1490);
 Check(top.G>170&&top.R<100&&Dark(above),"Gameplay top boundary moved");
 Check(bottom.R>170&&bottom.G>170&&bottom.B<100,"Gameplay bottom boundary moved");
 Color left=image.GetPixel(30,960),right=image.GetPixel(1050,960);
 Check(rocket?Dark(left)&&Dark(right):left.G>180&&left.R<100&&Red(right),"Horizontal crop boundaries changed");
 }
 static void Format(string path,int expected){
 string result=Run(probe,"-v error -select_streams v:0 -count_frames -show_entries stream=width,height,r_frame_rate,nb_read_frames -of default=nw=1 "+Q(path));
 Check(result.Contains("width=1080")&&result.Contains("height=1920")&&result.Contains("r_frame_rate=60/1"),"Master format changed");
 int frames=int.Parse(result.Split('\n').First(l=>l.StartsWith("nb_read_frames=")).Split('=')[1]);
 Check(Math.Abs(frames-expected)<=1,"Unexpected output frame count: "+frames);
 Check(Run(probe,"-v error -select_streams a -show_entries stream=codec_type -of csv=p=0 "+Q(path))=="","Silent clip acquired audio");
 }
 static void Reject(string source,int[] preset,string expected,string name){
 try{Render(source,0,1,name,true,preset);throw new Exception("Invalid layout was accepted");}
 catch(Exception ex){Check(ex.Message.Contains(expected),"Wrong layout rejection: "+ex.Message);}
 Check(!File.Exists(Path.Combine(root,name)),"Invalid layout left an export");
 }
 static void Main(string[] args){
 studio=Assembly.LoadFrom(args[0]).GetType("Studio");root=Path.Combine(args[1],"VisualRegression");Directory.CreateDirectory(root);
 ff=args[2];probe=Path.Combine(Path.GetDirectoryName(ff),"ffprobe.exe");
 studio.GetField("home",flags).SetValue(null,root);
 Fixture(Path.Combine(root,"feed-0.png"),0);Fixture(Path.Combine(root,"feed-1.png"),2);Fixture(Path.Combine(root,"feed-2.png"),5);
 string input=Path.Combine(root,"Valorant-30fps-silent.mp4");
 Run(ff,"-nostdin -loglevel error -framerate 1 -i "+Q(Path.Combine(root,"feed-%d.png"))+" -t 3 -r 30 -c:v libx264 -preset ultrafast -crf 12 -pix_fmt yuv420p "+Q(input));
 string output=Render(input,0,3,"valorant-master.mp4");Format(output,180);
 using(var empty=Frame(output,.5,"valorant-empty"))using(var two=Frame(output,1.5,"valorant-two"))using(var five=Frame(output,2.5,"valorant-five")){
 Geometry(empty,false);
 Check(Dark(empty.GetPixel(750,345))&&Dark(empty.GetPixel(750,380)),"Empty kill-feed rows remained visible");
 Check(Red(two.GetPixel(750,345))&&Cyan(two.GetPixel(750,380))&&Dark(two.GetPixel(750,250)),"Two-row kill feed is misplaced or empty rows are visible");
 Check(Red(five.GetPixel(750,247))&&Cyan(five.GetPixel(750,281))&&Red(five.GetPixel(750,380)),"Five-row kill feed is misplaced");
 using(var sheet=new Bitmap(810,480))using(var graphics=Graphics.FromImage(sheet)){
 graphics.DrawImage(empty,0,0,270,480);graphics.DrawImage(two,270,0,270,480);graphics.DrawImage(five,540,0,270,480);sheet.Save(Path.Combine(root,"kill-feed-contact-sheet.png"));
 }}
 foreach(string rate in new[]{"24","60000/1001"}){
 string suffix=rate.Replace("/","-"),source=Path.Combine(root,"RocketLeague-"+suffix+".mp4");
 Run(ff,"-nostdin -loglevel error -loop 1 -framerate "+rate+" -i "+Q(Path.Combine(root,"feed-0.png"))+" -t 1 -c:v libx264 -preset ultrafast -crf 12 -pix_fmt yuv420p "+Q(source));
 string master=Render(source,1,1,"rocket-"+suffix+"-master.mp4");Format(master,60);using(var frame=Frame(master,.4,"rocket-"+suffix)){Geometry(frame,true);var boost=frame.GetPixel(892,1668);Check(boost.R>180&&boost.B>180&&boost.G<80,"Built-in Rocket League boost crop missing or misplaced");Check(Dark(frame.GetPixel(1040,1668)),"Boost crop extends outside its intended box");}
 }
 var rocketSettings=(int[])studio.GetMethod("Default",flags).Invoke(null,new object[]{1});var library=studio.GetNestedType("LayoutLibrary",BindingFlags.Public);var savedRocket=library.GetMethod("FromLegacy").Invoke(null,new object[]{1,rocketSettings});var elements=(System.Collections.IList)savedRocket.GetType().GetField("Elements").GetValue(savedRocket);Check(elements.Count==3,"New built-in must contain gameplay, background and boost");elements.RemoveAt(2);
 string legacy=Path.Combine(root,"saved-no-boost.png");studio.GetMethod("RenderSavedBuiltIn",flags).Invoke(null,new object[]{input,1,rocketSettings,savedRocket,0.0,1.0,legacy,true,false,new Action<int>(p=>{})});using(var frame=new Bitmap(legacy))Check(Dark(frame.GetPixel(892,1668)),"Old saved no-boost project gained an overlay");
 var preset=(int[])studio.GetMethod("Default",flags).Invoke(null,new object[]{0});preset[3]=1328;preset[4]=880;preset[10]=0;
 Render(input,0,1,"crop-exact-edge.png",true,preset);
 preset[3]=1329;Reject(input,preset,"Crop exceeds","crop-invalid.png");
 preset=(int[])studio.GetMethod("Default",flags).Invoke(null,new object[]{0});preset[8]=100;Reject(input,preset,"Move the HUD","hud-invalid.png");
 Console.WriteLine("Visual regressions passed: empty/two/five feed rows, game geometry, crop limits, silent 24/30/59.94 fps inputs to 60 fps.");
 }
}
