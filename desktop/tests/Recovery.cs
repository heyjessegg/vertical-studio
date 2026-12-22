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
 else if(url=="https://rupload.facebook.com/ig-api-upload/v27.0/3333"){if(r.Headers.ExpectContinue!=false||r.Content.Headers.ContentType.MediaType!="video/mp4")throw new Exception("Bad headers");total+=data.Length;res.StatusCode=HttpStatusCode.BadRequest;response="{\"debug_info\":{\"type\":\"ProcessingFailedError\"}}";}
 else if(url.Contains("status_code"))response=calls<=7?"{\"status_code\":\"IN_PROGRESS\"}":"{\"status_code\":\"FINISHED\"}";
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
 int n=1;{
 mock.total=0;mock.calls=0;
 using(var stream=File.OpenRead(path)){
 var task=(Task<string>)t.GetMethod("Transfer").Invoke(null,new object[]{n,"fake-account",stream,"title","test","private",false,DateTime.Now.AddDays(1),new Action<string>(x=>{})});
 try{task.GetAwaiter().GetResult();throw new Exception("no pending");}
 catch(Exception e){
 if(e.GetType().Name!="WaitingReel"||mock.calls!=7||mock.total!=22100000)throw;
 string id=(string)e.GetType().GetField("Container").GetValue(e);
 if(id!="3333")throw new Exception();
 string state=((Task<string>)t.GetMethod("CheckReel").Invoke(null,new object[]{"fake-account",id})).GetAwaiter().GetResult();
 if(state!="FINISHED"||mock.calls!=8)throw new Exception();
 Console.WriteLine("5 checks, one upload, resumed without posting");
 var done=((Task<string>)t.GetMethod("PublishReady").Invoke(null,new object[]{"fake-account",id})).GetAwaiter().GetResult();
 if(!done.Contains("mockReel")||mock.calls!=9)throw new Exception();Console.WriteLine("Mock confirmed publish passed");
 }
 }}}}
