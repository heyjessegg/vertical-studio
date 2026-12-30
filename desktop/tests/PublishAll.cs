using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Drawing;
using System.Windows.Forms;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Collections.Generic;
class AllPublishQA {
 static BindingFlags flags=BindingFlags.Instance|BindingFlags.NonPublic;
 static string shots;static bool approve;static Action onReview;static int reviews,browser;static string reviewText="";public static List<string> Messages=new List<string>();
 static void Check(bool ok,string message){if(!ok)throw new Exception(message);}
 public static bool Review(Form dialog){reviews++;reviewText=dialog.Controls.OfType<TextBox>().Single().Text;dialog.Shown+=(o,e)=>{if(reviews==2){using(var shot=new Bitmap(dialog.Width,dialog.Height)){dialog.DrawToBitmap(shot,new Rectangle(Point.Empty,dialog.Size));shot.Save(Path.Combine(shots,"combined-review.png"));}}if(reviewText.Contains("Google rejected the saved YouTube sign-in")){Check(dialog.Controls.OfType<Button>().Any(b=>b.Text=="Reconnect YouTube"),"Reconnect shortcut missing");Check(!dialog.Controls.OfType<Button>().Single(b=>b.Text.StartsWith("Confirm ")).Enabled,"Rejected account could confirm an upload");using(var shot=new Bitmap(dialog.Width,dialog.Height)){dialog.DrawToBitmap(shot,new Rectangle(Point.Empty,dialog.Size));shot.Save(Path.Combine(shots,"reconnect-review.png"));}}if(onReview!=null)onReview();dialog.Controls.OfType<Button>().Single(b=>approve?b.Text.StartsWith("Confirm "):b.Text=="Cancel").PerformClick();};return dialog.ShowDialog()==DialogResult.OK;}
 public static void Studio(string file,string caption){Check(File.Exists(file)&&caption=="TikTok caption","TikTok handoff lost its file or caption");browser++;}
 class Mock:HttpMessageHandler {
 public int Youtube,Instagram,Published;public bool FailYoutube,WaitInstagram,Mismatch,RejectLogin;public string YoutubeBody="",InstagramBody="";
 protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request,CancellationToken cancel){
 string url=request.RequestUri.AbsoluteUri,body=request.Content==null?"":await request.Content.ReadAsStringAsync(),result="{}";var response=new HttpResponseMessage(HttpStatusCode.OK);
 if(url=="https://oauth2.googleapis.com/token"){if(RejectLogin){response.StatusCode=HttpStatusCode.BadRequest;result="{\"error\":\"invalid_grant\"}";}else result="{\"access_token\":\"synthetic-access\"}";}
 else if(url.Contains("youtube/v3/channels"))result="{\"items\":[{\"id\":\"channel\",\"snippet\":{\"title\":\""+(Mismatch?"other":"test")+"\"}}]}";
 else if(url.Contains("fields=id,username"))result="{\"id\":\"123456\",\"username\":\"test\"}";
 else if(url.Contains("upload/youtube")){Youtube++;YoutubeBody=body;if(FailYoutube)throw new HttpRequestException("Simulated lost upload response");response.Headers.Location=new Uri("https://www.googleapis.com/test-upload");}
 else if(url.EndsWith("test-upload"))result="{\"id\":\"mock-video\"}";
 else if(url.EndsWith("/media")){Instagram++;InstagramBody=body;result="{\"id\":\"3333\",\"uri\":\"https://rupload.facebook.com/ig-api-upload/v27.0/3333\"}";}
 else if(url.Contains("rupload.facebook.com"))result="{\"success\":true}";
 else if(url.Contains("status_code"))result="{\"status_code\":\""+(WaitInstagram?"IN_PROGRESS":"FINISHED")+"\"}";
 else if(url.EndsWith("media_publish")){Published++;result="{\"id\":\"mock-reel\"}";}
 else throw new Exception("Unexpected network request in combined fixture");
 response.Content=new StringContent(result);return response;
 }}
 static PostDraft Draft(){return new PostDraft{title="Combined test",text=new[]{"YouTube caption","Instagram caption","TikTok caption"},selected=new[]{true,true,true}};}
 [STAThread] static void Main(string[] args){
 string root=Path.Combine(args[0],"PublishAll"),clips=Path.Combine(root,"Clips");Directory.CreateDirectory(clips);shots=root;Social.Home=root;Social.Storage=Path.Combine(root,"Accounts");typeof(Publish).GetField("db",BindingFlags.Static|BindingFlags.NonPublic).SetValue(null,Path.Combine(root,"Posts"));
 Social.Store(0,new Dictionary<string,object>{{"client","synthetic-client"},{"secret","synthetic-secret"},{"refresh","synthetic-refresh"},{"user","test (channel)"}});Social.Store(1,new Dictionary<string,object>{{"token","synthetic-token"},{"user","@test (123456)"},{"igAccount","123456"}});
 var mock=new Mock();typeof(Social).GetField("http",BindingFlags.Static|BindingFlags.NonPublic).SetValue(null,new HttpClient(mock));string clip=Path.Combine(clips,"Valorant-combined.mp4");File.Copy(args[1],clip,true);Application.EnableVisualStyles();Exception failure=null;
 using(var form=new Publish(clips,args[2])){
 Func<string,object> field=name=>typeof(Publish).GetField(name,flags).GetValue(form);Action<PostDraft> set=d=>{typeof(Publish).GetField("current",flags).SetValue(form,d);typeof(Publish).GetField("loading",flags).SetValue(form,true);var grid=(DataGridView)field("grid");for(int n=0;n<3;n++)grid.Rows[0].Cells[n+1].Value=d.selected[n];typeof(Publish).GetField("loading",flags).SetValue(form,false);((ComboBox)field("platform")).SelectedIndex=2;typeof(Publish).GetMethod("RefreshPage",flags).Invoke(form,null);};Func<Task> run=()=> (Task)typeof(Publish).GetMethod("PublishSelectedAsync",flags).Invoke(form,null);
 form.Shown+=async(o,e)=>{try{
 for(int i=0;i<150&&((PictureBox)field("preview")).Image==null;i++)await Task.Delay(50);Check(((PictureBox)field("preview")).Image!=null,"Combined fixture did not load source");
 ((ComboBox)field("platform")).SelectedIndex=0;
 Func<Task> checkAccount=()=> (Task)typeof(Publish).GetMethod("CheckConnection",flags).Invoke(form,null);
 await checkAccount();Check(((Label)field("connectionStatus")).Text.Contains("Connected")&&mock.Youtube==0&&mock.Instagram==0,"Connection check uploaded or did not verify");
 mock.RejectLogin=true;await checkAccount();Check(((Label)field("connectionStatus")).Text.Contains("Reconnect needed")&&mock.Youtube==0,"Rejected login was not actionable");mock.RejectLogin=false;
 mock.Mismatch=true;await checkAccount();Check(((Label)field("connectionStatus")).Text.Contains("Reconnect needed"),"Changed account trusted");mock.Mismatch=false;await checkAccount();
 Check(((Button)field("publishAll")).Text.StartsWith("Review before publishing"),"Primary action implies immediate posting");
 foreach(int width in new[]{1020,1240,1500}){form.ClientSize=new Size(width,850);Application.DoEvents();Check(!form.HorizontalScroll.Visible,"Publishing requires horizontal scrolling");Check(form.Controls.Cast<Control>().Where(c=>c.Visible).All(c=>c.Right<=form.ClientSize.Width),"Publishing controls clipped horizontally");Check(((DataGridView)field("grid")).Rows.Cast<DataGridViewRow>().All(r=>!String.IsNullOrEmpty(Convert.ToString(r.Cells[4].Value))),"Blank row action");using(var image=new Bitmap(form.Width,form.Height)){form.DrawToBitmap(image,new Rectangle(Point.Empty,form.Size));image.Save(Path.Combine(root,"publishing-"+width+".png"));}}
 form.ClientSize=new Size(1273,850);
 Check(((ComboBox)field("privacy")).Text=="Public"&&((ComboBox)field("audience")).Text=="Not made for kids","Selected clip lost YouTube defaults"); ((ComboBox)field("privacy")).SelectedIndex=0;((ComboBox)field("audience")).SelectedIndex=2;typeof(Publish).GetMethod("SelectClip",flags).Invoke(form,null);Check(((ComboBox)field("privacy")).Text=="Public"&&((ComboBox)field("audience")).Text=="Not made for kids","Selecting a clip did not restore defaults"); ((TextBox)field("title")).Text="My edited title";((ComboBox)field("platform")).SelectedIndex=2;string oldBody=((TextBox)field("body")).Text;typeof(Publish).GetMethod("NextCaption",flags).Invoke(form,null);Check(((TextBox)field("body")).Text!=oldBody&&((TextBox)field("title")).Text=="My edited title","New suggestion did not change text or lost edited title");var saved=(PostDraft)typeof(Publish).GetMethod("LoadPost",BindingFlags.Static|BindingFlags.NonPublic).Invoke(null,new object[]{clip});Check(saved.text[2]==((TextBox)field("body")).Text&&saved.captionIdeas.Count>0,"Suggestion/history not saved"); set(Draft());approve=false;await run();Check(reviews==1&&mock.Youtube==0&&mock.Instagram==0&&browser==0,"Cancel sent a file");Check(reviewText.Contains("YouTube caption")&&reviewText.Contains("Instagram caption")&&reviewText.Contains("TikTok caption")&&reviewText.Contains("public")&&reviewText.Contains("click Post"),"Combined review omitted caption, privacy or TikTok boundary");
 approve=true;var d=Draft();set(d);Task work=run();form.Close();Check(!form.IsDisposed,"Busy combined publishing allowed close");await work;Check(mock.Youtube==1&&mock.Instagram==1&&mock.Published==1&&browser==1,"Confirmed destinations did not each run once");Check(mock.YoutubeBody.Contains("YouTube caption")&&System.Web.HttpUtility.UrlDecode(mock.InstagramBody).Contains("Instagram caption"),"Destinations received the wrong captions");Check(Publish.RecoveryFor(d,0).Name=="Upload accepted"&&Publish.RecoveryFor(d,1).Name=="Published"&&Publish.RecoveryFor(d,2).Name=="Finish on platform","Combined results misrepresented publication");
 Check(mock.YoutubeBody.Contains("\"privacyStatus\":\"public\"")&&mock.YoutubeBody.Contains("\"selfDeclaredMadeForKids\":false"),"YouTube request lost default visibility or audience");
 using(var shot=new Bitmap(form.Width,form.Height)){form.DrawToBitmap(shot,new Rectangle(Point.Empty,form.Size));shot.Save(Path.Combine(root,"publish-selected.png"));}
 approve=false;await run();Check(mock.Youtube==1&&mock.Instagram==1&&browser==1&&reviewText.Contains("SKIPPED"),"Repeat sent duplicate uploads");
 d=Draft();d.pendingId="saved-container";set(d);await run();Check(reviewText.Contains("An Instagram upload is saved"),"Pending Reel was not protected");
 approve=true;mock.FailYoutube=true;d=Draft();set(d);await run();Check(mock.Youtube==2&&mock.Published==2&&browser==2&&Publish.RecoveryFor(d,0).Name=="Outcome unknown","Partial failure retried or prevented another destination");mock.FailYoutube=false;
 d=Draft();d.selected=new[]{true,false,false};set(d);onReview=()=>mock.Mismatch=true;await run();Check(mock.Youtube==2&&d.status[0].Contains("No upload started"),"Changed account sent video");mock.Mismatch=false;onReview=null;
 d=Draft();d.selected=new[]{false,true,false};mock.WaitInstagram=true;set(d);await run();Check(d.pendingId=="3333"&&d.pendingCaption=="Instagram caption"&&mock.Published==2,"Pending processing lost recovery state");mock.WaitInstagram=false;
 Social.Forget(1);((ComboBox)field("platform")).SelectedIndex=1;await checkAccount();Check(((Label)field("connectionStatus")).Text.Contains("Not configured")&&mock.Youtube==2,"Missing connection check sent data or trusted cached state");approve=false;d=Draft();set(d);await run();Check(reviewText.Contains("Connect Instagram in Accounts"),"Missing connection was not explained");
 approve=false;set(Draft());((ComboBox)field("privacy")).SelectedIndex=0;((ComboBox)field("audience")).SelectedIndex=2;await run();Check(reviewText.Contains("private")&&reviewText.Contains("Made for kids")&&mock.Youtube==2,"Explicit YouTube overrides were ignored");
 mock.RejectLogin=true;d=Draft();d.selected=new[]{true,false,false};set(d);approve=false;await run();Check(reviewText.Contains("Reconnect YouTube")&&mock.Youtube==2&&String.IsNullOrEmpty(d.status[0]),"Expired sign-in lacked guidance or started an upload");mock.RejectLogin=false;
 d=Draft();d.selected=new[]{true,false,false};set(d);approve=true;onReview=()=>File.SetLastWriteTimeUtc(clip,DateTime.UtcNow.AddMinutes(-5));await run();Check(mock.Youtube==2&&Messages.Count==1,"Changed clip reached upload");onReview=null;
 }catch(Exception ex){failure=ex;}finally{form.Close();}};Application.Run(form);
 }
 if(failure!=null)throw failure;Console.WriteLine("Combined publishing passed: one review, cancel, per-platform captions, partial results, account/clip rechecks, duplicate skips, pending recovery and no live uploads.");
 }
}
