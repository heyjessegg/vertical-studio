using System;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Reflection;
class Mock:HttpMessageHandler{
 public long total;public int calls;
 protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage r,CancellationToken ct){
 string url=r.RequestUri.AbsoluteUri;
 byte[] data=r.Content==null?new byte[0]:await r.Content.ReadAsByteArrayAsync();
 string response="{}";var res=new HttpResponseMessage(HttpStatusCode.OK);
 calls++;
 if(url.Contains("graph.instagram.com"))throw new Exception("Wrong service");
 if(url.Contains("graph.facebook.com/v25.0/123456?fields=id,username"))response="{\"id\":\"123456\",\"username\":\"test\"}";
 else if(url.Contains("/upload/youtube/")){res.Headers.Location=new Uri("https://www.googleapis.com/test");if(!System.Text.Encoding.UTF8.GetString(data).Contains("publishAt"))throw new Exception("No schedule");}
 else if(url.Contains("googleapis.com/test")){response="{\"id\":\"mockVideo\"}";total+=data.Length;}
 else if(url.Contains("/me?"))response="{\"user_id\":\"0123\"}";
 else if(url.EndsWith("/media"))response="{\"id\":\"3333\",\"uri\":\"https://rupload.facebook.com/ig-api-upload/v27.0/3333\"}";
 else if(url=="https://rupload.facebook.com/ig-api-upload/v27.0/3333"){if(r.Headers.ExpectContinue!=false||r.Content.Headers.ContentType.MediaType!="video/mp4")throw new Exception("Bad headers");total+=data.Length;response="{\"success\":true}";}
 else if(url.Contains("status_code"))response="{\"status_code\":\"FINISHED\"}";
 else if(url.EndsWith("media_publish"))response="{\"id\":\"mockReel\"}";
 else if(url.Contains("inbox/video/init"))response="{\"data\":{\"upload_url\":\"https://open-upload.tiktokapis.com/test\",\"publish_id\":\"mockDraft\"},\"error\":{\"code\":\"ok\"}}";
 else if(url.Contains("open-upload.tiktokapis.com/test")){if(r.Content.Headers.ContentRange.From!=total)throw new Exception("Bad offset");total+=data.Length;}
 else throw new Exception("Unexpected request");
 res.Content=new StringContent(response);return res;
 }
 static void Main(string[] args){
 var asm=Assembly.LoadFrom(args[0]);var t=asm.GetType("Social");
 var mock=new Mock();t.GetField("http",BindingFlags.NonPublic|BindingFlags.Static).SetValue(null,new HttpClient(mock));
 t.GetField("Storage").SetValue(null,Path.GetFullPath(args[1]+".profile"));
 ((Task)t.GetMethod("SetInstagram").Invoke(null,new object[]{"123456","fake-account"})).GetAwaiter().GetResult();
 var who=((Task<string>)t.GetMethod("Identity").Invoke(null,new object[]{1,"fake-account"})).GetAwaiter().GetResult();
 if(who!="@test (123456)")throw new Exception("Invalid identity");Console.WriteLine("Unified ID verified on mock");
 string path=args[1];
 using(var f=File.Create(path))f.SetLength(22100000);
 for(int n=0;n<3;n++){
 mock.total=0;mock.calls=0;
 using(var stream=File.OpenRead(path)){
 var task=(Task<string>)t.GetMethod("Transfer").Invoke(null,new object[]{n,"fake-account",stream,"title","test","private",false,DateTime.Now.AddDays(1),new Action<string>(x=>{})});
 Console.WriteLine(task.GetAwaiter().GetResult()+" bytes "+mock.total+" requests "+mock.calls);
 if(mock.total!=22100000)throw new Exception("Missing bytes");
 }}
 }}
