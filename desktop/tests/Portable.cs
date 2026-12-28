using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

// Loads the actual extracted release assembly. Never enters Main or starts a watcher.
class PortableQA {
 static BindingFlags stat=BindingFlags.Static|BindingFlags.Public|BindingFlags.NonPublic,inst=BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic;
 static Type studio; static string root; static Exception failure;
 static object Call(string name,params object[] args){return studio.GetMethod(name,stat).Invoke(null,args);}
 static object Get(object obj,string name){return obj.GetType().GetField(name,inst).GetValue(obj);}
 static object Invoke(object obj,string name,params object[] args){return obj.GetType().GetMethod(name,inst).Invoke(obj,args);}
 static void Check(bool ok,string message){if(!ok)throw new Exception(message);}
 [STAThread] static int Main(string[] args){try{
  Application.SetUnhandledExceptionMode(UnhandledExceptionMode.ThrowException);Application.EnableVisualStyles();
  root=Path.GetFullPath(args[0]);var assembly=Assembly.LoadFrom(Path.Combine(root,"VerticalStudio.exe"));studio=assembly.GetType("Studio",true);studio.GetField("home",stat).SetValue(null,root);
  var social=assembly.GetType("Social",true);social.GetField("Home",stat).SetValue(null,root);social.GetField("Storage",stat).SetValue(null,Path.Combine(root,"FixtureAccounts"));assembly.GetType("Publish",true).GetField("db",stat).SetValue(null,Path.Combine(root,"FixturePosts"));
  Check(!File.Exists(Path.Combine(root,"Folders.json")),"Requires a fresh extracted package");
  bool missing=false;try{Call("FindTools",root,Path.Combine(root,"NoMedal"));}catch(TargetInvocationException ex){missing=ex.InnerException is IOException&&ex.InnerException.Message.Contains("Welcome");}Check(missing,"Missing-tool recovery guidance failed");
  string staging=Path.Combine(root,"FixtureDownload"),tools=Path.Combine(root,"Tools","ffmpeg-9.1");Directory.CreateDirectory(staging);Directory.CreateDirectory(Path.GetDirectoryName(tools));
  Call("InstallToolArchive",Path.GetFullPath(args[1]),staging,tools);Check(File.Exists(Path.Combine(tools,"LICENSE")),"Downloaded tool licence missing");
  string bin=(string)Call("FindTools",root,Path.Combine(root,"NoMedal"));Check(bin==Path.Combine(tools,"bin"),"App requires Medal despite managed tools");studio.GetField("bin",stat).SetValue(null,bin);
  using(var timer=new Timer{Interval=150}){timer.Tick+=(o,e)=>{var form=Application.OpenForms.Cast<Form>().FirstOrDefault(f=>f.Text=="Welcome to Vertical Studio");if(form==null)return;timer.Stop();try{var fields=form.Controls.OfType<Panel>().SelectMany(c=>c.Controls.OfType<TextBox>()).OrderBy(c=>c.Top).ToArray();fields[0].Text=Path.Combine(root,"FixtureClips");fields[1].Text=Path.Combine(root,"FixtureExports");Directory.CreateDirectory(fields[0].Text);for(int step=0;step<2;step++)form.Controls.OfType<Button>().Single(b=>b.Text=="Next").PerformClick();form.Controls.OfType<Button>().Single(b=>b.Text=="Check setup").PerformClick();form.Controls.OfType<Button>().Single(b=>b.Text=="Save and open Studio").PerformClick();}catch(Exception ex){failure=ex;form.DialogResult=DialogResult.Cancel;}};timer.Start();Check((bool)Call("Welcome",new object[]{null}),"Fresh setup did not save");}if(failure!=null)throw failure;
  using(var form=(Form)Call("CreateWorkspace")){form.Shown+=async(o,e)=>{try{
   string demo=Path.Combine(root,"Demo","Original demo.mp4");await (Task)Invoke(form,"LoadClip",demo);((CheckBox)Get(form,"gpu")).Checked=false;
   foreach(var size in new[]{new Size(1100,740),new Size(1280,860),new Size(1920,1080)}){form.ClientSize=size;Application.DoEvents();var bar=(Control)Get(form,"toolbar");Check(bar.Controls.OfType<Button>().Where(b=>b.Visible).All(b=>bar.ClientRectangle.Contains(b.Bounds)),"Toolbar action clipped at "+size);}
   form.ClientSize=new Size(1280,860);using(var image=new Bitmap(form.Width,form.Height)){form.DrawToBitmap(image,new Rectangle(Point.Empty,form.Size));image.Save(Path.Combine(root,"portable-editor.png"));}
   ((NumericUpDown)Get(form,"trimOut")).Value=.5m;Invoke(form,"Export",false);DateTime deadline=DateTime.UtcNow.AddSeconds(90);while((bool)Get(form,"busy")&&DateTime.UtcNow<deadline)await Task.Delay(50);Check(!(bool)Get(form,"busy"),"Export timed out");string output=(string)Get(form,"lastOutput");Check(File.Exists(output),"Packaged export missing");
   double duration=double.Parse((string)Call("Probe",output,"-show_entries format=duration"),System.Globalization.CultureInfo.InvariantCulture);Check(Math.Abs(duration-.5)<.12,"Packaged export duration incorrect");
   Check(((string)Call("Probe",output,"-select_streams v:0 -show_entries stream=width")).Trim()=="1080"&&((string)Call("Probe",output,"-select_streams v:0 -show_entries stream=height")).Trim()=="1920","Packaged export is not portrait 1080p");
  }catch(Exception ex){failure=ex;}finally{form.GetType().GetField("AppClosing",inst).SetValue(form,true);form.Close();}};Application.Run(form);}if(failure!=null)throw failure;
  Console.WriteLine("Extracted release passed: missing-tool guidance, verified managed tools without Medal, fresh setup, demo import, three window sizes and software export. Same host OS; not clean-VM or high-DPI certification. No watcher, account or provider access.");return 0;
 }catch(Exception ex){Console.Error.WriteLine(ex);return 1;}}
}
