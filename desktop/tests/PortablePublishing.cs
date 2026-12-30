using System;
using System.IO;
using System.Linq;
using System.Drawing;
using System.Reflection;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
// Exercise the shipped publisher with isolated synthetic state and mocked HTTP.
class PortablePublishingQA {
 static BindingFlags flags=BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Instance|BindingFlags.Static;
 static void Check(bool ok,string text){if(!ok)throw new Exception(text);}
 static object Field(object value,string name){return value.GetType().GetField(name,flags).GetValue(value);}
 class Mock:HttpMessageHandler {
  public bool Reject;public int Requests;
  protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request,CancellationToken token){
   Requests++;string body;var response=new HttpResponseMessage(HttpStatusCode.OK);
   if(request.RequestUri.AbsoluteUri=="https://oauth2.googleapis.com/token"){
    if(Reject){response.StatusCode=HttpStatusCode.BadRequest;body="{\"error\":\"invalid_grant\"}";}else body="{\"access_token\":\"fixture-access\"}";
   }else if(request.RequestUri.AbsoluteUri.StartsWith("https://www.googleapis.com/youtube/v3/channels?"))body="{\"items\":[{\"id\":\"fixture-channel\",\"snippet\":{\"title\":\"Fixture\"}}]}";
   else throw new Exception("Unexpected request: account check must not upload");
   response.Content=new StringContent(body);return Task.FromResult(response);
  }
 }
 [STAThread] static int Main(string[] args){try{
  string root=Path.GetFullPath(args[0]),work=Path.Combine(root,"PubQA"),clips=Path.Combine(work,"Clips");Directory.CreateDirectory(clips);File.Copy(Path.Combine(root,"Demo","Original demo.mp4"),Path.Combine(clips,"Valorant-fixture.mp4"));
  var assembly=Assembly.LoadFrom(Path.Combine(root,"VerticalStudio.exe"));Type social=assembly.GetType("Social"),publisher=assembly.GetType("Publish");social.GetField("Home",flags).SetValue(null,work);social.GetField("Storage",flags).SetValue(null,Path.Combine(work,"A"));publisher.GetField("db",flags).SetValue(null,Path.Combine(work,"P"));
  var mock=new Mock();social.GetField("http",flags).SetValue(null,new HttpClient(mock));social.GetMethod("Store",flags).Invoke(null,new object[]{0,new Dictionary<string,object>{{"client","fixture-client"},{"secret","fixture-secret"},{"refresh","fixture-refresh"},{"user","Fixture (fixture-channel)"}}});
  Application.SetUnhandledExceptionMode(UnhandledExceptionMode.ThrowException);Application.EnableVisualStyles();Exception failure=null;using(var form=(Form)Activator.CreateInstance(publisher,new object[]{clips,Path.Combine(root,"Tools","ffmpeg-9.1","bin","ffmpeg.exe")})){
   form.Shown+=async(o,e)=>{await Task.Yield();try{Console.WriteLine("Checking shipped account state...");
    Func<Task> check=()=> (Task)publisher.GetMethod("CheckConnection",flags).Invoke(form,null);
    await check();Check(((Label)Field(form,"connectionStatus")).Text.Contains("Connected")&&mock.Requests==2,"Shipped account check failed");
    mock.Reject=true;await check();Check(((Label)Field(form,"connectionStatus")).Text.Contains("Reconnect needed")&&mock.Requests==3,"Shipped rejected-login guidance failed");mock.Reject=false;
    await check();Console.WriteLine("Mocked connection checks complete.");Check(mock.Requests==5,"Unexpected request count");
    DateTime deadline=DateTime.UtcNow.AddSeconds(15);while(((PictureBox)Field(form,"preview")).Image==null&&DateTime.UtcNow<deadline)await Task.Delay(50);Check(((PictureBox)Field(form,"preview")).Image!=null,"Shipped clip preview unavailable");
    Check(((Button)Field(form,"publishAll")).Text.StartsWith("Review before publishing"),"Review boundary missing");var grid=(DataGridView)Field(form,"grid");Check(grid.Rows.Count==1&&Convert.ToString(grid.Rows[0].Cells[4].Value)=="Review","Clip action missing");
    Check(form.Controls.OfType<Button>().Any(b=>b.Text=="Trim video"),"Exported-video trim action missing");
    Console.WriteLine("Checking shipped layout...");foreach(int width in new[]{1020,1240,1500}){form.ClientSize=new Size(width,850);Application.DoEvents();Check(!form.HorizontalScroll.Visible&&form.Controls.Cast<Control>().Where(c=>c.Visible).All(c=>c.Right<=form.ClientSize.Width),"Shipped publisher overflow");using(var image=new Bitmap(form.Width,form.Height)){form.DrawToBitmap(image,new Rectangle(Point.Empty,form.Size));image.Save(Path.Combine(work,"publisher-"+width+".png"));}}
   }catch(Exception ex){failure=ex;}finally{Console.WriteLine("Closing fixture window.");form.BeginInvoke(new Action(()=>form.Close()));}};Application.Run(form);
  }if(failure!=null)throw failure;Console.WriteLine("Extracted publishing passed: mocked connection/reconnect checks, no uploads, explicit review, trim action, labelled rows, preview and three responsive widths. No Main/watcher or real account access.");return 0;
 }catch(Exception ex){Console.Error.WriteLine(ex);return 1;}}
}

