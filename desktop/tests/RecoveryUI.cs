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
class RecoveryUI {
 public static bool Approve;
 public static int Confirmations;
 public static List<string> Messages=new List<string>();
 public static bool Confirm(string text){Confirmations++;return Approve;}
 class Mock:HttpMessageHandler {
 public string State="IN_PROGRESS",User="test";public int Reads,Posts;public bool LoseResponse;
 protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request,CancellationToken cancel){
 string url=request.RequestUri.AbsoluteUri,result;
 if(request.Method==HttpMethod.Post){
 if(!url.EndsWith("/media_publish"))throw new Exception("Unexpected write request");
 Posts++;if(LoseResponse)throw new HttpRequestException("Simulated lost response");result="{\"id\":\"mock-post\"}";
 }else if(url.Contains("fields=id,username"))result="{\"id\":\"123456\",\"username\":\""+User+"\"}";
 else if(url.Contains("status_code")){Reads++;result="{\"status_code\":\""+State+"\"}";}
 else throw new Exception("Unexpected network request");
 return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK){Content=new StringContent(result)});
 }}
 static BindingFlags flags=BindingFlags.Instance|BindingFlags.NonPublic;
 static void Check(bool ok,string message){if(!ok)throw new Exception(message);}
 static PostDraft Pending(){var d=new PostDraft{pendingId="3333",pendingUser="@test (123456)",pendingCaption="Saved caption",pendingQuality="720p 30 fps / 1 MB",title="Synthetic test clip"};d.text[1]="Saved caption";d.selected[1]=true;d.status[1]="Not published. Use Check Instagram upload later. No need to resend.";return d;}
 [STAThread] static void Main(string[] args){
 string root=Path.Combine(args[0],"RecoveryUI");Directory.CreateDirectory(root);
 Social.Storage=Path.Combine(root,"Accounts");Social.Home=root;
 typeof(Publish).GetField("db",BindingFlags.Static|BindingFlags.NonPublic).SetValue(null,Path.Combine(root,"Posts"));
 var mock=new Mock();typeof(Social).GetField("http",BindingFlags.Static|BindingFlags.NonPublic).SetValue(null,new HttpClient(mock));
 Social.Store(1,new Dictionary<string,object>{{"token","synthetic-token"},{"user","@test (123456)"},{"igAccount","123456"}});
 string clips=Path.Combine(root,"Clips");Directory.CreateDirectory(clips);string clip=Path.Combine(clips,"Valorant-fixture.mp4");File.Copy(args[1],clip);
 Application.EnableVisualStyles();
 using(var window=new Publish(clips,args[2])){
 var type=typeof(Publish);Exception failure=null;
 Action refresh=()=>type.GetMethod("RefreshPage",flags).Invoke(window,null);
 Action<PostDraft> set=d=>{type.GetField("current",flags).SetValue(window,d);type.GetField("loading",flags).SetValue(window,true);((DataGridView)type.GetField("grid",flags).GetValue(window)).Rows[0].Cells[2].Value=d.selected[1];type.GetField("loading",flags).SetValue(window,false);((ComboBox)type.GetField("platform",flags).GetValue(window)).SelectedIndex=1;refresh();};
 Func<Task> resume=()=> (Task)type.GetMethod("ResumeReel",flags).Invoke(window,null);
 window.Shown+=async(o,e)=>{try{
 await Task.Delay(300);
 var preview=(PictureBox)type.GetField("preview",flags).GetValue(window);for(int wait=0;wait<100&&preview.Image==null;wait++)await Task.Delay(100);
 Check(preview.Image!=null,"Synthetic clip preview did not load");
 var d=Pending();set(d);Check(Publish.RecoveryFor(d,1).Name=="Processing","Pending state missing");
 await resume();Check(mock.Reads==1&&mock.Posts==0&&d.pendingId=="3333","Processing check resent or published");
 await resume();Check(mock.Reads==1,"Cooldown ignored");
 var button=(Button)type.GetField("recover",flags).GetValue(window);Check(!button.Enabled&&button.Text.Contains("available in"),"Cooldown guidance missing");
 d.nextCheckUtc=0;mock.State="FUTURE_STATE";await resume();Check(d.pendingId=="3333"&&Publish.RecoveryFor(d,1).Name=="Outcome unknown","Unknown state discarded saved upload");
 d.nextCheckUtc=0;mock.State="FINISHED";Approve=false;await resume();Check(mock.Posts==0&&d.pendingId=="3333"&&Publish.RecoveryFor(d,1).Name=="Ready for review"&&Confirmations==1,"Ready review did not preserve confirmation boundary");
 var loaded=(PostDraft)type.GetMethod("LoadPost",BindingFlags.Static|BindingFlags.NonPublic).Invoke(null,new object[]{clip});Check(Publish.RecoveryFor(loaded,1).Name=="Ready for review"&&loaded.pendingCaption=="Saved caption","Recovery state lost across reload");
 using(var picture=new Bitmap(window.Width,window.Height)){window.DrawToBitmap(picture,new Rectangle(Point.Empty,picture.Size));picture.Save(Path.Combine(root,"publisher-recovery.png"));}
 d.nextCheckUtc=0;Approve=true;await resume();Check(mock.Posts==1&&d.pendingId==""&&Publish.RecoveryFor(d,1).Name=="Published","Confirmed recovery failed");
 d=Pending();set(d);mock.LoseResponse=true;await resume();Check(mock.Posts==2&&d.pendingId==""&&Publish.RecoveryFor(d,1).Name=="Outcome unknown","Lost publication response looked successful");
 d=Pending();set(d);mock.User="other";int reads=mock.Reads;await resume();Check(mock.Reads==reads&&mock.Posts==2&&d.pendingId=="3333","Account mismatch reached recovery");mock.User="test";
 d=Pending();d.pendingTest=true;set(d);await resume();Check(mock.Reads==reads&&mock.Posts==2&&d.pendingId=="","Legacy test reached provider");
 d=Pending();set(d);mock.State="EXPIRED";await resume();Check(mock.Posts==2&&d.pendingId==""&&Publish.RecoveryFor(d,1).Name=="Needs attention","Expired state incorrect");
 d=new PostDraft();d.status[0]="Transfer started. Check the account before retrying.";Check(Publish.RecoveryFor(d,0).Name=="Outcome unknown","Interrupted legacy transfer not recognised");d.status[0]="YouTube upload accepted (private)";Check(Publish.RecoveryFor(d,0).Name=="Upload accepted","Private upload labelled published");d.status[2]="Draft sent. Finish in TikTok inbox.";Check(Publish.RecoveryFor(d,2).Name=="Finish on platform","Inbox draft labelled published");
 Check(Messages.Count==2,"Expected lost-response and account-mismatch notices");
 }catch(Exception ex){failure=ex;}finally{window.Close();}};
 Application.Run(window);if(failure!=null)throw failure;
 }
 Console.WriteLine("Publisher recovery UI and mocked status checks passed. No video uploads.");
 }
}
