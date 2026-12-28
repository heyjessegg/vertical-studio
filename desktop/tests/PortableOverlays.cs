using System;
using System.IO;
using System.Drawing;
using System.Reflection;
using System.Collections;
using System.Diagnostics;
// Exercise the shipped assembly without entering Main or starting a watcher.
class PortableOverlaysQA {
 static BindingFlags stat=BindingFlags.Static|BindingFlags.Public|BindingFlags.NonPublic;
 static object Get(object o,string name){return o.GetType().GetField(name).GetValue(o);}
 static void Set(object o,string name,object value){o.GetType().GetField(name).SetValue(o,value);}
 static void Check(bool ok,string message){if(!ok)throw new Exception(message);}
 static int Main(string[] args){try{
 string root=Path.GetFullPath(args[0]),output=Path.Combine(root,"OverlayChecks");Directory.CreateDirectory(output);
 var assembly=Assembly.LoadFrom(Path.Combine(root,"VerticalStudio.exe"));var studio=assembly.GetType("Studio");var library=assembly.GetType("Studio+LayoutLibrary");studio.GetField("home",stat).SetValue(null,root);
 foreach(string style in new[]{"Twitch banner","Twitch tag"}){
  var preset=library.GetMethod("Starter").Invoke(null,new object[]{"Gameplay"});Set(preset,"Name",style+" fixture");
  var overlay=library.GetMethod("TwitchOverlay").Invoke(null,new object[]{style,"https://www.twitch.tv/example_creator"});((IList)Get(preset,"Elements")).Add(overlay);
  library.GetMethod("Save").Invoke(null,new[]{preset});var saved=library.GetMethod("Load").Invoke(null,new[]{Get(preset,"Id")});var restored=((IList)Get(saved,"Elements"));Check((string)Get(restored[restored.Count-1],"Text")=="example_creator","Saved channel changed");
  string video=Path.Combine(output,style+".mp4");studio.GetMethod("RenderLayout",stat).Invoke(null,new object[]{Path.Combine(root,"Demo","Original demo.mp4"),saved,0.0,.5,video,false,false,new Action<int>(p=>{})});
  string picture=Path.Combine(output,style+".png");using(var process=Process.Start(new ProcessStartInfo(Path.Combine(root,"Tools","ffmpeg-9.1","bin","ffmpeg.exe"),"-nostdin -loglevel error -ss 0.2 -i \""+video+"\" -frames:v 1 \""+picture+"\""){UseShellExecute=false,CreateNoWindow=true,RedirectStandardError=true})){string error=process.StandardError.ReadToEnd();process.WaitForExit();Check(process.ExitCode==0,error);}using(var frame=new Bitmap(picture)){var c=frame.GetPixel((int)Get(overlay,"X")+4,(int)Get(overlay,"Y")+30);Check(c.B>150&&c.R>70&&c.G<130,"Encoded video lost Twitch accent");Check(frame.Width==1080&&frame.Height==1920,"Unexpected encoded size");}
 }
 Console.WriteLine("Extracted Twitch overlays passed: shipped preset storage and both styles in encoded MP4 frames. Synthetic demo only; no watcher or accounts.");return 0;
 }catch(Exception ex){Console.Error.WriteLine(ex);return 1;}}
}
