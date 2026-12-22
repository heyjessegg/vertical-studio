using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
class IntegratedBrowserQA {
 [STAThread] static void Main(string[] args){
 string root=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"IntegratedBrowser");Directory.CreateDirectory(root);Social.Storage=Path.Combine(root,"Accounts");Directory.CreateDirectory(Social.Storage);Environment.ExitCode=2;Application.EnableVisualStyles();
 using(var publisher=new Publish(root,args[1]))using(var timeout=new Timer{Interval=45000}){
 publisher.Opacity=0;publisher.ShowInTaskbar=false;bool opened=false;
 publisher.Shown+=(o,e)=>{
 publisher.Enabled=false;
 typeof(Publish).GetMethod("StartStudio",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(publisher,new object[]{args[0],"Example caption #sample"});
 var browser=Application.OpenForms.Cast<Form>().Single(f=>f.GetType().Name=="StudioWindow");opened=browser.GetType().Assembly==typeof(Publish).Assembly&&browser.Owner==publisher&&browser.Enabled;
 browser.FormClosed+=(s,a)=>publisher.BeginInvoke(new Action(()=>publisher.Close()));
 };
 timeout.Tick+=(o,e)=>{Environment.ExitCode=3;foreach(Form form in Application.OpenForms.Cast<Form>().Reverse().ToArray())form.Close();};timeout.Start();Application.Run(publisher);if(!opened)throw new Exception("TikTok did not open inside the publisher application");
 }
 if(Environment.ExitCode!=0)throw new Exception("Integrated local caption fixture failed");Console.WriteLine("TikTok browser integrated in-process; local fixture verified one selected file and zero posts.");
 }
}
