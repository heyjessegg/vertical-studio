using System;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Drawing;
class GoogleReconnectQA {
 static BindingFlags flags=BindingFlags.NonPublic|BindingFlags.Static;
 static void Check(bool ok,string message){if(!ok)throw new Exception(message);}
 class Mock:HttpMessageHandler {
  public bool Reject=true,Transient;public int Requests,Channels;
  protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request,CancellationToken cancel){Requests++;string url=request.RequestUri.AbsoluteUri;var response=new HttpResponseMessage(HttpStatusCode.OK);string body;
   if(url=="https://oauth2.googleapis.com/token"){
    response.StatusCode=Transient?HttpStatusCode.ServiceUnavailable:Reject?HttpStatusCode.BadRequest:HttpStatusCode.OK;
    body=Transient?"{\"error\":\"temporarily_unavailable\"}":Reject?"{\"error\":\"invalid_grant\",\"error_description\":\"private-provider-detail\"}":"{\"access_token\":\"fixture-access\",\"refresh_token\":\"fixture-new-refresh\",\"scope\":\"https://www.googleapis.com/auth/youtube.readonly https://www.googleapis.com/auth/youtube.upload\"}";
   }else if(url.Contains("youtube/v3/channels")){Channels++;body="{\"items\":[{\"id\":\"fixture-channel\",\"snippet\":{\"title\":\"Fixture\"}}]}";}else throw new Exception("Unexpected provider/upload request");
   response.Content=new StringContent(body);return Task.FromResult(response);
  }
 }
 static async Task Run(string root){
  Social.Storage=Path.Combine(root,"GoogleReconnect","Accounts");Directory.CreateDirectory(Social.Storage);var mock=new Mock();typeof(Social).GetField("http",flags).SetValue(null,new HttpClient(mock));
  Social.Store(0,new Dictionary<string,object>{{"client","fixture-client"},{"secret","fixture-secret"},{"refresh","fixture-old-refresh"},{"user","Fixture (fixture-channel)"}});string account=Path.Combine(Social.Storage,"YouTube.dat");byte[] old=File.ReadAllBytes(account);
  Check(Social.CanReconnectGoogle,"Saved client unavailable for reconnect");
  bool blocked=false;try{await Social.Token(0);}catch(Social.YouTubeSignInRequired ex){blocked=ex.Message.Contains("Reconnect YouTube")&&!ex.Message.Contains("private-provider-detail");}Check(blocked&&mock.Requests==1&&mock.Channels==0&&File.ReadAllBytes(account).SequenceEqual(old),"Expired login was retried, leaked details or changed saved data");
  mock.Transient=true;blocked=false;try{await Social.Token(0);}catch(Social.YouTubeSignInRequired){throw new Exception("Transient failure incorrectly requires reconnect");}catch(Exception){blocked=true;}Check(blocked&&File.ReadAllBytes(account).SequenceEqual(old),"Transient failure changed credentials");mock.Transient=false;
  bool deny=true;Task callback=null;typeof(Social).GetField("googleBrowser",flags).SetValue(null,new Action<string>(url=>{
   var query=System.Web.HttpUtility.ParseQueryString(new Uri(url).Query);Check(query["client_id"]=="fixture-client"&&query["prompt"].Contains("consent"),"Reconnect did not reuse client or request consent");
   string address=query["redirect_uri"]+"?state="+Uri.EscapeDataString(query["state"])+(deny?"&error=access_denied":"&code=fixture-code");
   callback=Task.Run(async()=>{using(var http=new HttpClient()){var response=await http.GetAsync(address);Check(response.IsSuccessStatusCode,"Local callback failed");}});
  }));
  blocked=false;try{await Social.GoogleLogin(null);}catch(Exception ex){blocked=ex.Message.Contains("cancelled");}await callback;Check(blocked&&File.ReadAllBytes(account).SequenceEqual(old),"Cancelled reconnect removed existing login");
  deny=false;mock.Reject=false;await Social.GoogleLogin(null);await callback;Check(mock.Channels==1&&Social.SavedUser(0)=="Fixture (fixture-channel)"&&!File.ReadAllBytes(account).SequenceEqual(old),"Reconnect did not verify and save the channel");Check(await Social.Token(0)=="fixture-access","Reconnected login cannot refresh");
  Console.WriteLine("Google reconnect passed: invalid-grant guidance, no retry/upload, transient-error distinction, retained credentials on cancellation, saved-client reuse and verified successful reconnect. Mocked HTTP and loopback only.");
 }
 static void UI(string root){
  Application.EnableVisualStyles();Social.Home=root;typeof(Publish).GetField("db",flags).SetValue(null,Path.Combine(root,"Posts"));string clips=Path.Combine(root,"EmptyClips");Directory.CreateDirectory(clips);Exception failure=null;
  using(var form=new Publish(clips,"unused-fixture-tool"))using(var timer=new System.Windows.Forms.Timer{Interval=200}){
   timer.Tick+=(o,e)=>{var dialog=Application.OpenForms.Cast<Form>().FirstOrDefault(f=>f.Text.StartsWith("Accounts"));if(dialog==null)return;timer.Stop();try{Check(dialog.Controls.OfType<Button>().Any(b=>b.Text=="Reconnect YouTube"&&b.Visible),"Reconnect action missing");Check(dialog.Controls.OfType<Button>().Any(b=>b.Text=="Change client JSON"&&b.Visible),"Client replacement unavailable");using(var shot=new Bitmap(dialog.Width,dialog.Height)){dialog.DrawToBitmap(shot,new Rectangle(Point.Empty,shot.Size));shot.Save(Path.Combine(root,"reconnect-accounts.png"));}}catch(Exception ex){failure=ex;}finally{dialog.Close();}};
   form.Show();timer.Start();typeof(Publish).GetMethod("Accounts",BindingFlags.Instance|BindingFlags.NonPublic,null,new[]{typeof(int)},null).Invoke(form,new object[]{0});form.Close();
  }if(failure!=null)throw failure;
 }
 [STAThread] static int Main(string[] args){try{Run(args[0]).GetAwaiter().GetResult();UI(args[0]);return 0;}catch(Exception ex){Console.Error.WriteLine(ex);return 1;}}
}
