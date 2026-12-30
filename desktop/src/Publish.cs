using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Drawing;
using System.Diagnostics;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Security.Cryptography;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Sockets;
using System.Web;
using System.Web.Script.Serialization;
using System.Threading;
using Map=System.Collections.Generic.Dictionary<string,object>;

static class Social {
 static Social(){ServicePointManager.SecurityProtocol=SecurityProtocolType.Tls12;}
 public static string[] Names={"YouTube","Instagram","TikTok"};
 public static string[] Sites={"https://www.youtube.com/upload","https://www.instagram.com/","https://www.tiktok.com/tiktokstudio/upload"};
 public static string[] Setup={"https://console.cloud.google.com/apis/credentials","https://developers.facebook.com/apps/","https://developers.tiktok.com/portal/apps"};
 public static string Home=AppDomain.CurrentDomain.BaseDirectory;
 public static string Storage=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"heyjesse","Vertical Studio");
 static HttpClient http=new HttpClient(new HttpClientHandler{AllowAutoRedirect=false}){Timeout=TimeSpan.FromMinutes(20)};
 public static string Json(object o){return new JavaScriptSerializer().Serialize(o);}
 public static Map Parse(string s){return new JavaScriptSerializer().Deserialize<Map>(s);}
 public static string Get(Map m,string k){return m!=null&&m.ContainsKey(k)?Convert.ToString(m[k]):"";}
 static string Need(Map m,string k){string v=Get(m,k);if(String.IsNullOrEmpty(v))throw new Exception("Missing "+k+". Check your account permissions.");return v;}
 static string Key(int i){return Path.Combine(Storage,Names[i]+".dat");}
 public static bool Configured(int i){return File.Exists(Key(i));}
 public static void Forget(int i){if(Configured(i))File.Delete(Key(i));}
 public static void Store(int i,Map m){
 Directory.CreateDirectory(Storage);
 File.WriteAllBytes(Key(i),ProtectedData.Protect(Encoding.UTF8.GetBytes(Json(m)),null,DataProtectionScope.CurrentUser));}
 static Map Read(int i){return Parse(Encoding.UTF8.GetString(ProtectedData.Unprotect(File.ReadAllBytes(Key(i)),null,DataProtectionScope.CurrentUser)));}
 static HttpContent Body(object o){return new StringContent(Json(o),Encoding.UTF8,"application/json");}
 static FormUrlEncodedContent Form(params string[] kv){var d=new Dictionary<string,string>();for(int i=0;i<kv.Length;i+=2)d.Add(kv[i],kv[i+1]);return new FormUrlEncodedContent(d);}
 static string Safe(string address,string domain){
 Uri u;if(!Uri.TryCreate(address,UriKind.Absolute,out u)||u.Scheme!="https"||!u.IsDefaultPort||u.UserInfo!=""||!(u.Host==domain||u.Host.EndsWith("."+domain,StringComparison.OrdinalIgnoreCase)))throw new Exception("Unexpected upload destination. Transfer stopped.");return address;}
 static string ReelAddress(Map container,string id){
 string address=Need(container,"uri");
 Uri u;
 if(!Uri.TryCreate(address,UriKind.Absolute,out u)||u.Scheme!="https"||u.Host!="rupload.facebook.com"||!u.IsDefaultPort||u.UserInfo!=""||u.Fragment!=""||
 !System.Text.RegularExpressions.Regex.IsMatch(id,@"^[0-9]+$")||!System.Text.RegularExpressions.Regex.IsMatch(u.AbsolutePath,@"^/ig-api-upload/v[0-9]+\.[0-9]+/"+id+"$"))
 throw new Exception("Unexpected Instagram upload address. Transfer stopped.");
 return u.AbsoluteUri;
 }
 public sealed class AccessBlocked:Exception{
 public AccessBlocked():base("Meta blocked Vertical Studio API access (200/5258005). Check Facebook sign-in and the Meta app dashboard for alerts. Use Open website to upload manually."){}
 }
 sealed class GoogleGrantRejected:Exception {public GoogleGrantRejected():base("invalid_grant"){} }
 public sealed class YouTubeSignInRequired:Exception {
  public YouTubeSignInRequired():base("Google rejected the saved YouTube sign-in. Open Accounts > YouTube > Reconnect YouTube, sign in again, then review this clip again. No YouTube upload was started."){}
 }
 public static bool CanReconnectGoogle{get{try{var saved=Read(0);return Get(saved,"client")!=""&&Get(saved,"secret")!="";}catch{return false;}}}
 static Map GoogleClient(string path){
  if(path==null){var saved=Read(0);return new Map{{"client_id",Need(saved,"client")},{"client_secret",Need(saved,"secret")}};}
  var cfg=Parse(File.ReadAllText(path));if(cfg==null||!cfg.ContainsKey("installed")||!(cfg["installed"] is Map))throw new Exception("Choose a Google Desktop app client JSON file.");return (Map)cfg["installed"];
 }
 public sealed class WaitingReel:Exception{
 public bool Blocked;
 public string Container;
 public WaitingReel(string cid){Container=cid;}
 }
 public static async Task<string> CheckReel(string token,string cid){
 if(!System.Text.RegularExpressions.Regex.IsMatch(cid,@"^[0-9]{1,30}$"))throw new Exception("Invalid saved Reel ID.");
 string host=AccountId(token)!=""?"https://graph.facebook.com/v27.0/":ig;
 using(var wait=new CancellationTokenSource(TimeSpan.FromSeconds(12))){
 return Need(await Send("GET",host+cid+"?fields=status_code",token,null,null,wait.Token),"status_code");
 }}
 public static async Task<string> PublishReady(string token,string cid){
 // ResumeReel just checked FINISHED and obtained explicit confirmation.
 if(!System.Text.RegularExpressions.Regex.IsMatch(cid,@"^[0-9]{1,30}$"))throw new Exception("Invalid saved Reel ID.");
 string id=AccountId(token),host=id!=""?"https://graph.facebook.com/v27.0/":ig;
 if(id=="")id=Need(await Send("GET",ig+"me?fields=user_id,username",token),"user_id");
 return "Reel published  "+Need(await Send("POST",host+id+"/media_publish",token,Form("creation_id",cid)),"id");
 }
 sealed class UnconfirmedReelUpload:Exception{}
 static string ReelError(Map data,int code){
 Map err=data!=null&&data.ContainsKey("debug_info")?data["debug_info"] as Map:null;
 if(err==null&&data!=null&&data.ContainsKey("error"))err=data["error"] as Map;
 string kind=Get(err,"type"),num=Get(err,"code"),sub=Get(err,"error_subcode");
 string detail=Get(err,"error_user_msg");if(detail=="")detail=Get(err,"message");
 if(!System.Text.RegularExpressions.Regex.IsMatch(kind,@"^[a-zA-Z0-9_]{1,60}$"))kind="";
 if(!num.All(char.IsDigit)||num.Length>12)num="";
 if(!sub.All(char.IsDigit)||sub.Length>12)sub="";
 if(detail.Length>350||System.Text.RegularExpressions.Regex.IsMatch(detail,@"(?i)token|secret|https?://|[a-z0-9_-]{35,}"))detail="";
 if(kind=="ProcessingFailedError")return "HTTP "+code+" ProcessingFailedError. Instagram could not process this file. Use Open website for a manual upload.";
 return "HTTP "+code+" "+kind+(num==""?"":" #"+num)+(sub==""?"":"/"+sub)+(detail==""?"":" - "+detail);
 }
 static async Task<Map> Send(string method,string url,string token,HttpContent body=null,Action<HttpRequestMessage> more=null,CancellationToken cancel=default(CancellationToken)){
 using(var request=new HttpRequestMessage(new HttpMethod(method),url)){
 if(token!="")request.Headers.Authorization=new AuthenticationHeaderValue("Bearer",token);
 request.Content=body;if(more!=null)more(request);
 using(var response=await http.SendAsync(request,cancel)){
 string raw=await response.Content.ReadAsStringAsync();
 Map m=null;try{m=Parse(raw);}catch{}
 if(!response.IsSuccessStatusCode){
 if(url==google&&Get(m,"error")=="invalid_grant")throw new GoogleGrantRejected();
 if((request.RequestUri.Host=="graph.facebook.com"||request.RequestUri.Host=="graph.instagram.com"||request.RequestUri.Host=="rupload.facebook.com")&&m!=null&&m.ContainsKey("error")){
 var meta=m["error"] as Map;
 if(Get(meta,"code")=="200"&&Get(meta,"error_subcode")=="5258005")throw new AccessBlocked();
 }
 if(request.RequestUri.Host=="rupload.facebook.com"&&response.StatusCode==HttpStatusCode.BadRequest&&m!=null&&m.ContainsKey("debug_info")&&Get(m["debug_info"] as Map,"type")=="ProcessingFailedError")throw new UnconfirmedReelUpload();
 if(request.RequestUri.Host=="rupload.facebook.com"||request.RequestUri.Host=="graph.facebook.com")throw new Exception(ReelError(m,(int)response.StatusCode));
 string error="";if(m!=null&&m.ContainsKey("error")){error=Get(m["error"] as Map,"message");if(url==google)error=Get(m,"error");else if(url.Contains("/youtube/v3/channels")){foreach(string code in new[]{"insufficientPermissions","accessNotConfigured","SERVICE_DISABLED","ACCESS_TOKEN_SCOPE_INSUFFICIENT"})if(raw.Contains(code))error=code;}}
 if(error.Length>200||error.IndexOf("token",StringComparison.OrdinalIgnoreCase)>=0)error="";
 throw new Exception("Service returned HTTP "+(int)response.StatusCode+". "+(error==""?"Check account access, permissions and clip requirements.":error));}
 if(m==null)m=new Map();if(m.ContainsKey("success")&&Get(m,"success")=="False")throw new Exception("The service did not accept the upload.");
 if(response.Headers.Location!=null)m["_session"]=response.Headers.Location.AbsoluteUri;
 if(m.ContainsKey("error")&&m["error"] is Map){var e=(Map)m["error"];if(Get(e,"code")!="ok")throw new Exception("Platform error: "+Get(e,"code"));}
 return m;
 }}}
 static string RandomKey(){byte[] data=new byte[32];using(var rng=RandomNumberGenerator.Create())rng.GetBytes(data);return Url64(data);}
 static string Url64(byte[] b){return Convert.ToBase64String(b).TrimEnd('=').Replace('+','-').Replace('/','_');}
 const string google="https://oauth2.googleapis.com/token",ig="https://graph.instagram.com/v25.0/",tt="https://open.tiktokapis.com/v2/";
 static string StageFile{get{return Path.Combine(Storage,"YouTube status.txt");}}
 static void Stage(string text){
 try{Directory.CreateDirectory(Storage);File.WriteAllText(StageFile,DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")+"  "+text);}catch{}
 }
 public static string LastLogin(){try{return File.ReadAllText(StageFile);}catch{return "";}}
 static string LoginProblem(Exception ex,string step){
 string s=ex.Message;
 if(s.Contains("insufficientPermissions")||s.Contains("insufficient authentication scopes")||s.Contains("ACCESS_TOKEN_SCOPE_INSUFFICIENT"))return "Allow both YouTube permissions, including viewing the channel, then reconnect.";
 if(s.Contains("accessNotConfigured")||s.Contains("SERVICE_DISABLED")||s.Contains("has not been used"))return "Enable YouTube Data API v3 in the project that created this client file.";
 if(s.Contains("invalid_grant"))return "Google rejected the sign-in code. Start a fresh sign-in.";
 if(s.Contains("invalid_client"))return "Google rejected this client. Choose the current Desktop client JSON.";
 if(s.Contains("refresh_token"))return "Google did not issue offline access. Sign in again with consent.";
 if(s.Contains("Choose one YouTube channel"))return "No single channel was returned. Choose the Google profile with your YouTube channel.";
 if(s.Contains("cancelled"))return "Google sign-in was cancelled or access was denied.";
 if(ex is TaskCanceledException||ex is TimeoutException)return "Sign-in timed out. Keep Vertical Studio open while signing in.";
 if(ex is HttpRequestException)return "Could not contact Google. Check your internet connection.";
 var code=System.Text.RegularExpressions.Regex.Match(s,@"HTTP \d{3}");
 return step+" failed ("+(code.Success?code.Value:ex.GetType().Name)+").";
 }
 static async Task Reply(NetworkStream stream,string message,string provider="YouTube"){
 try{
 var body=Encoding.UTF8.GetBytes("<!doctype html><meta charset=utf-8><title>Vertical Studio | "+provider+"</title><style>body{background:#141922;color:white;font:20px system-ui;max-width:640px;margin:12vh auto;padding:26px}h1{color:#72ead1;font-size:28px}</style><h1>Vertical Studio &nbsp; / &nbsp; "+provider+"</h1><p>"+HttpUtility.HtmlEncode(message)+"</p><p>You can close this tab.</p>");
 var header=Encoding.ASCII.GetBytes("HTTP/1.1 200 OK\r\nCache-Control: no-store\r\nReferrer-Policy: no-referrer\r\nContent-Type: text/html; charset=utf-8\r\nContent-Length: "+body.Length+"\r\nConnection: close\r\n\r\n");
 await stream.WriteAsync(header,0,header.Length);await stream.WriteAsync(body,0,body.Length);
 }catch(IOException){}catch(ObjectDisposedException){}
 }
 static Action<string> googleBrowser=url=>Process.Start(url);
 public static async Task GoogleLogin(string path){
 string step="Reading the Google Desktop client";Stage(step);
 try{
 var settings=GoogleClient(path);string client=Need(settings,"client_id"),secret=Need(settings,"client_secret");
 string state=RandomKey(),verifier=RandomKey(),challenge;
 using(var sha=SHA256.Create())challenge=Url64(sha.ComputeHash(Encoding.ASCII.GetBytes(verifier)));
 step="Starting the local sign-in window";Stage(step);
 var listener=new TcpListener(IPAddress.Loopback,0);listener.Start();
 try{
 string redirect="http://127.0.0.1:"+((IPEndPoint)listener.LocalEndpoint).Port+"/";
 string url="https://accounts.google.com/o/oauth2/v2/auth?response_type=code&access_type=offline&prompt=select_account%20consent&client_id="+Uri.EscapeDataString(client)+"&redirect_uri="+Uri.EscapeDataString(redirect)+"&scope="+Uri.EscapeDataString("https://www.googleapis.com/auth/youtube.upload https://www.googleapis.com/auth/youtube.readonly")+"&state="+state+"&code_challenge="+challenge+"&code_challenge_method=S256";
 googleBrowser(url);
 step="Waiting for Google to return to this PC";Stage(step);
 Task limit=Task.Delay(600000);
 while(true){
 var accept=listener.AcceptTcpClientAsync();if(await Task.WhenAny(accept,limit)!=accept)throw new TimeoutException();
 using(var c=await accept)using(var stream=c.GetStream())using(var reader=new StreamReader(stream)){
 string line;
 try{
 var lineTask=reader.ReadLineAsync();if(await Task.WhenAny(lineTask,Task.Delay(1500))!=lineTask)continue;
 line=await lineTask;if(line==null||!line.StartsWith("GET /?"))continue;
 for(int k=0;k<100;k++){var ht=reader.ReadLineAsync();if(await Task.WhenAny(ht,Task.Delay(2000))!=ht)break;if(String.IsNullOrEmpty(await ht))break;}
 }catch(IOException){continue;}
 var q=HttpUtility.ParseQueryString(line.Split(' ')[1].Substring(2));if(q["state"]!=state)continue;
 Exception failed=null;try{
 step="Google sign-in response";Stage(step);
 if(String.IsNullOrEmpty(q["code"]))throw new Exception("Sign-in cancelled.");
 step="Exchanging the Google sign-in code";Stage(step);
 var result=await Send("POST",google,"",Form("client_id",client,"client_secret",secret,"code",q["code"],"code_verifier",verifier,"redirect_uri",redirect,"grant_type","authorization_code"));
 string tok=Need(result,"access_token"),refresh=Need(result,"refresh_token");
 step="Checking YouTube permissions";Stage(step);
 var scopes=Get(result,"scope").Split(' ');
 if(scopes.Length>0&&scopes[0]!=""&&(!scopes.Contains("https://www.googleapis.com/auth/youtube.readonly")||!scopes.Contains("https://www.googleapis.com/auth/youtube.upload")))throw new Exception("insufficientPermissions");
 step="Verifying the YouTube channel";Stage(step);
 string user=await Identity(0,tok);
 step="Saving the account in Windows";Stage(step);
 Store(0,new Map{{"client",client},{"secret",secret},{"refresh",refresh},{"user",user}});
 if(SavedUser(0)!=user)throw new IOException();
 Stage("Channel verified and saved");await Reply(stream,"Connected and saved: "+user+". No videos were uploaded.");return;
 }catch(Exception ex){failed=ex;}await Reply(stream,"Not connected. "+LoginProblem(failed,step));throw failed;
 }}
 }finally{listener.Stop();}
 }catch(Exception ex){
 string reason=LoginProblem(ex,step);Stage(step+" | "+reason);throw new Exception(reason);}
 }


 public const string Callback="http://127.0.0.1:3455/callback/";
 static async Task<Map> Exchange(HttpContent body){
 using(var request=new HttpRequestMessage(HttpMethod.Post,tt+"oauth/token/"))
 using(var timeout=new CancellationTokenSource(30000)){
 request.Content=body;
 using(var response=await http.SendAsync(request,timeout.Token)){
 if(!response.IsSuccessStatusCode)throw new Exception("TikTok declined authorization. Check the sandbox key, secret and redirect URI, then reconnect.");
 var data=Parse(await response.Content.ReadAsStringAsync());
 Need(data,"access_token");return data;
 }}}
 static void SaveTikTok(Map saved,Map data){
 saved["token"]=Need(data,"access_token");
 if(Get(data,"refresh_token")!="")saved["refresh"]=Get(data,"refresh_token");
 saved["expiry"]=DateTime.UtcNow.AddSeconds(Convert.ToInt32(Need(data,"expires_in"))).Ticks;
 saved["scope"]=Need(data,"scope");Store(2,saved);}
 static bool Allowed(Map data,string scope){return Get(data,"scope").Split(',',' ').Contains(scope);}
 public static async Task<string> TikTokLogin(string client,string secret,bool upload,CancellationToken cancel){
 if(client.Length<4||secret.Length<4)throw new Exception("Enter both sandbox credentials.");
 var listener=new TcpListener(IPAddress.Loopback,3455);
 listener.ExclusiveAddressUse=true;
 try{listener.Start();}catch(SocketException){throw new Exception("Port 3455 is busy. Close any other sign-in attempt and try again.");}
 try{
 string verifier=RandomKey(),state=RandomKey(),challenge;
 using(var sha=SHA256.Create())challenge=BitConverter.ToString(sha.ComputeHash(Encoding.ASCII.GetBytes(verifier))).Replace("-","").ToLowerInvariant();
 string url="https://www.tiktok.com/v2/auth/authorize/?response_type=code&client_key="+Uri.EscapeDataString(client)+"&redirect_uri="+Uri.EscapeDataString(Callback)+"&scope="+Uri.EscapeDataString(upload?"user.info.basic,video.upload":"user.info.basic")+"&state="+state+"&code_challenge="+challenge+"&code_challenge_method=S256";
 Process.Start(url);
 Task limit=Task.Delay(300000,cancel);
 while(true){
 var accept=listener.AcceptTcpClientAsync();
 if(await Task.WhenAny(accept,limit)!=accept)throw new Exception(cancel.IsCancellationRequested?"Sign-in cancelled.":"Sign-in timed out. Try again.");
 using(var c=await accept)using(var stream=c.GetStream())using(var reader=new StreamReader(stream)){
 string line;bool valid=false;
 try{
 var read=reader.ReadLineAsync();var delay=Task.Delay(3000,cancel);
 if(await Task.WhenAny(read,delay)!=read)continue;line=await read;
 if(line==null||!line.StartsWith("GET /callback/?",StringComparison.Ordinal)||line.Length>16000)continue;
 for(int i=0;i<100;i++){var h=reader.ReadLineAsync();if(await Task.WhenAny(h,delay)!=h)break;string header=await h;if(String.IsNullOrEmpty(header))break;
 if(header.Equals("Host: 127.0.0.1:3455",StringComparison.OrdinalIgnoreCase))valid=true;}
 }catch(IOException){continue;}
 if(!valid)continue;
 var q=HttpUtility.ParseQueryString(line.Split(' ')[1].Substring("/callback/?".Length));
 if(q["state"]!=state)continue;
 Exception error;try{
 if(String.IsNullOrEmpty(q["code"])||q["error"]!=null)throw new Exception("TikTok did not grant access. Check the target account and scopes.");
 var result=await Exchange(Form("client_key",client,"client_secret",secret,"code",q["code"],"code_verifier",verifier,"grant_type","authorization_code","redirect_uri",Callback));
 if(!Allowed(result,"user.info.basic"))throw new Exception("Allow basic profile access to verify your TikTok account.");
 var user=await Identity(2,Need(result,"access_token"));
 cancel.ThrowIfCancellationRequested();
 SaveTikTok(new Map{{"client",client},{"secret",secret},{"user",user}},result);
 var message=Allowed(result,"video.upload")?"Connected. Draft permission granted.":"Connected for profile access only. Draft uploads are disabled.";
 await Reply(stream,message+" No videos were uploaded.","TikTok");return message;
 }catch(Exception ex){error=ex;}await Reply(stream,"Sign-in failed. Check Vertical Studio for details.","TikTok");throw error;
 }}
 }finally{listener.Stop();}
 }
 public static async Task<string> Token(int n){
 Map saved=Read(n);
 if(n==2&&saved.ContainsKey("expiry")){
 if(!Allowed(saved,"video.upload"))throw new Exception("Reconnect with draft uploads enabled after TikTok allows video.upload.");
 if(Convert.ToInt64(saved["expiry"])<=DateTime.UtcNow.AddMinutes(3).Ticks){
 var fresh=await Exchange(Form("client_key",Need(saved,"client"),"client_secret",Need(saved,"secret"),"grant_type","refresh_token","refresh_token",Need(saved,"refresh")));
 SaveTikTok(saved,fresh);if(!Allowed(saved,"video.upload"))throw new Exception("Draft permission is missing.");
 }}
 if(n!=0)return Need(saved,"token");
 try{return Need(await Send("POST",google,"",Form("client_id",Need(saved,"client"),"client_secret",Need(saved,"secret"),"refresh_token",Need(saved,"refresh"),"grant_type","refresh_token")),"access_token");}catch(GoogleGrantRejected){throw new YouTubeSignInRequired();}}
 public static string SavedUser(int n){try{return Get(Read(n),"user");}catch{return "";}}
 const string Unified="https://graph.facebook.com/v25.0/";
 static string AccountId(string token){
 if(!Configured(1))return "";
 var m=Read(1);return Get(m,"token")==token?Get(m,"igAccount"):"";
 }
 static async Task<string> UnifiedProfile(string id,string token){
 if(id.Length<5||id.Length>30||id.Any(c=>c<'0'||c>'9'))throw new Exception("Use the numeric Instagram account ID shown under your username.");
 var result=await Send("GET",Unified+id+"?fields=id,username",token);
 if(Need(result,"id")!=id)throw new Exception("Instagram account ID mismatch.");
 return "@"+Need(result,"username")+" ("+id+")";
 }
 public static async Task SetInstagram(string id,string token){
 if(id==""){await SetToken(1,token);return;}
 if(token.Length<10)throw new Exception("Paste the Instagram access token in the masked field.");
 var user=await UnifiedProfile(id,token);
 Store(1,new Map{{"token",token},{"user",user},{"igAccount",id}});
 }
 public static async Task<string> Identity(int n,string token){
 if(n==1){var account=AccountId(token);if(account!="")return await UnifiedProfile(account,token);}
 if(n==0){
 var response=await Send("GET","https://www.googleapis.com/youtube/v3/channels?mine=true&part=snippet",token);
 var items=response.ContainsKey("items")?response["items"] as System.Collections.IList:null;if(items==null||items.Count!=1)throw new Exception("Choose one YouTube channel.");
 var item=(Map)items[0];return Need((Map)item["snippet"],"title")+" ("+Need(item,"id")+")";}
 if(n==1){var r=await Send("GET",ig+"me?fields=user_id,username",token);return "@"+Need(r,"username")+" ("+Need(r,"user_id")+")";}
 var data=(Map)(await Send("GET",tt+"user/info/?fields=open_id,display_name",token))["data"];
 return Need((Map)data["user"],"display_name")+" ("+Need((Map)data["user"],"open_id")+")";
 }
 public static async Task SetToken(int n,string token){if(token.Length<10)throw new Exception("Enter an authorised user token.");string user=await Identity(n,token);Store(n,new Map{{"token",token},{"user",user}});}
 public static async Task<string> Transfer(int n,string token,FileStream file,string title,string caption,string privacy,bool kids,DateTime? publishAt,Action<string> report){
 long size=file.Length;
 if(n==0){
 report("Starting YouTube upload...");
 var visibility=new Map{{"privacyStatus",privacy},{"selfDeclaredMadeForKids",kids}};if(publishAt.HasValue){if(privacy!="private"||publishAt.Value.ToUniversalTime()<=DateTime.UtcNow.AddMinutes(10))throw new Exception("Choose a time more than ten minutes ahead.");visibility["publishAt"]=publishAt.Value.ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ssZ");}var session=await Send("POST","https://www.googleapis.com/upload/youtube/v3/videos?uploadType=resumable&part=snippet,status",token,
 Body(new{snippet=new{title=title,description=caption,categoryId="20"},status=visibility}),
 req=>{req.Headers.Add("X-Upload-Content-Length",size.ToString());req.Headers.Add("X-Upload-Content-Type","video/mp4");});
 string uri=Safe(Need(session,"_session"),"googleapis.com");
 var content=new StreamContent(file);content.Headers.ContentType=new MediaTypeHeaderValue("video/mp4");content.Headers.ContentLength=size;
 report("Sending video to YouTube...");
 return "YouTube upload accepted ("+(publishAt.HasValue?"scheduled "+publishAt.Value.ToString("g"):privacy)+")  "+Need(await Send("PUT",uri,token,content),"id");
 }
 if(n==1){
 report("Preparing Instagram Reel...");
  string id=AccountId(token),host=id!=""?"https://graph.facebook.com/v27.0/":ig;
 if(id=="")id=Need(await Send("GET",ig+"me?fields=user_id,username",token),"user_id");
 var container=await Send("POST",host+id+"/media",token,Form("media_type","REELS","upload_type","resumable","caption",caption));
 string cid=Need(container,"id");string uploadAddress=ReelAddress(container,cid);
 HttpContent content;
 if(size<=96000000){
 var bytes=new byte[(int)size];int pos=0;
 while(pos<bytes.Length){int read=await file.ReadAsync(bytes,pos,bytes.Length-pos);if(read==0)throw new EndOfStreamException();pos+=read;}
 content=new ByteArrayContent(bytes);
 }else content=new StreamContent(file);
 content.Headers.ContentType=new MediaTypeHeaderValue("video/mp4");content.Headers.ContentLength=size;
 report("Uploading Reel...");
 bool unconfirmed=false;
 try{
 var receipt=await Send("POST",uploadAddress,"",content,r=>{r.Headers.ExpectContinue=false;r.Headers.Authorization=new AuthenticationHeaderValue("OAuth",token);r.Headers.Add("offset","0");r.Headers.Add("file_size",size.ToString());});
 if(receipt.ContainsKey("success")&&!String.Equals(Get(receipt,"success"),"true",StringComparison.OrdinalIgnoreCase))throw new Exception("Instagram declined the file upload.");
 }catch(UnconfirmedReelUpload){unconfirmed=true;}
 // Publication requires an explicit individual or combined review confirmation.
 const int checks=5;
 const int intervalMs=60000;
 int readFailures=0;
 var waiting=Stopwatch.StartNew();
 long next=intervalMs;
 for(int k=0;k<checks;k++){
 string progress=unconfirmed?"Waiting for Instagram confirmation":"Instagram processing";
 while(waiting.ElapsedMilliseconds<next){
 long remaining=next-waiting.ElapsedMilliseconds;
 if(remaining<=0)break;
 report(progress+"   Check "+(k+1)+"/"+checks+" in "+((remaining+999)/1000)+"s. Will publish when ready.");
 await Task.Delay((int)Math.Min(1000,remaining));
 }
 // Do not resume automatic publication after a long sleep.
 if(waiting.ElapsedMilliseconds>checks*intervalMs+1000)throw new WaitingReel(cid);
 next=waiting.ElapsedMilliseconds+intervalMs;
 string state;
 try{state=await CheckReel(token,cid);readFailures=0;}
 catch(AccessBlocked){throw new WaitingReel(cid){Blocked=true};}
 catch(HttpRequestException){if(++readFailures<3)continue;throw new WaitingReel(cid);}
 catch(OperationCanceledException){if(++readFailures<3)continue;throw new WaitingReel(cid);}
 catch(Exception){throw new WaitingReel(cid);}
 if(state=="FINISHED"){report("Publishing Instagram Reel...");return "Reel published  "+Need(await Send("POST",host+id+"/media_publish",token,Form("creation_id",cid)),"id");}
 if(state!="IN_PROGRESS")throw new Exception("Instagram did not confirm this Reel is ready. Check your profile before retrying.");
 }throw new WaitingReel(cid);
 }
 long chunk=Math.Min(size,10000000L),count=size/chunk;
 report("Starting TikTok draft...");
 var init=await Send("POST",tt+"post/publish/inbox/video/init/",token,Body(new{source_info=new{source="FILE_UPLOAD",video_size=size,chunk_size=chunk,total_chunk_count=count}}));
 var upload=(Map)init["data"];string url=Safe(Need(upload,"upload_url"),"tiktokapis.com");
 for(long i=0;i<count;i++){
 report("TikTok draft   "+(i+1)+" / "+count);long start=file.Position;
 int len=(int)(i==count-1?size-start:chunk);var bytes=new byte[len];int off=0;
 while(off<len){int read=await file.ReadAsync(bytes,off,len-off);if(read==0)throw new EndOfStreamException();off+=read;}
 var piece=new ByteArrayContent(bytes);piece.Headers.ContentType=new MediaTypeHeaderValue("video/mp4");piece.Headers.ContentRange=new ContentRangeHeaderValue(start,start+len-1,size);
 await Send("PUT",url,"",piece);
 }
 return "Draft sent. Finish in TikTok inbox. "+Need(upload,"publish_id");
 }
}


public class PostDraft {
 public string pendingId="",pendingUser="",pendingCaption="",pendingQuality="";
 public bool pendingTest; // Read old drafts only. Never publish a previously saved test.
 public long nextCheckUtc;
 public bool[] selected=new bool[3];
 public string[] text=new string[3],status=new string[3];
 public string title="",game="";
 public int variant;
 public string suggestedTitle="";
 public List<int> captionIdeas=new List<int>();
 public List<string> captionHooks=new List<string>();
 public List<string> history=new List<string>();
}
static class CaptionSuggestions {
 static readonly Random random=new Random();
 static readonly Queue<string> recent=new Queue<string>();
 static readonly string[] common={
 "This one made the clip folder.","A little something from today's session.","Keeping this one for the replay.","One more from the highlight folder.",
 "The reason I keep the record button ready.","A few seconds from my side of the lobby.","Today's contribution to the group chat.","Another moment from the grind.",
 "My POV, your verdict.","Leaving this one here.","A quick break from the queue.","Fresh from the clip folder.",
 "This is what my session looked like.","Adding this to the collection.","The replay is ready.","One clip before the next game.",
 "A small piece of today's gameplay.","Straight from the session.","The game from my point of view.","Another page in the highlight reel.",
 "Posting this before I queue again.","A moment worth sharing.","Back in the game, back in the clips.","The clip folder keeps growing.",
 "From my screen to yours.","Today's gaming check-in.","A quick look at the latest session.","Saving a little of the session for later.",
 "Between one queue and the next.","Here's what I've been playing.","A replay from the latest games.","Passing this one to the timeline."
 };
 static readonly string[] valorant={"A slice of the Valorant session.","One round, my perspective.","Back on the Valorant grind.","A few seconds on the server.","Another entry in the Valorant folder.","From the buy phase to the replay folder.","Checking in from the Valorant lobby.","My side of the round."};
 static readonly string[] rocket={"A little time on the Rocket League pitch.","Another replay from the arena.","Back behind the wheel.","A few seconds of car football.","From the pitch to the clip folder.","Rocket League from my driver's seat.","Another session in the arena.","Checking in from the Rocket League lobby."};
 static readonly string[] endings={"","What's your take?","What would you try differently?","Which part would you replay?","How does this compare to your games?","What caught your eye?","Your perspective is welcome.","What would your next move be?","Anything you'd change here?","How would you approach this?","What would you tell a teammate here?","What are you working on in your own games?","What's your read on this moment?","Got a tip for the next session?","What do you notice on a second watch?","Would you save this clip?"};
 public static void Next(PostDraft d,int platform){
 if(platform<0||platform>2)throw new ArgumentOutOfRangeException("platform");
 if(d.captionIdeas==null)d.captionIdeas=new List<int>();if(d.captionHooks==null)d.captionHooks=new List<string>();
 string[] hooks=common.Concat(d.game=="Valorant"?valorant:d.game=="Rocket League"?rocket:new string[0]).ToArray();
 int count=hooks.Length*endings.Length;var used=new HashSet<int>(d.captionIdeas);
 var available=Enumerable.Range(0,count).Where(i=>!used.Contains(i)).ToArray();
 if(available.Length==0){d.captionIdeas.Clear();available=Enumerable.Range(0,count).ToArray();}
 var fresh=available.Where(i=>!d.captionHooks.Contains(hooks[i/endings.Length])&&!recent.Contains(hooks[i/endings.Length])).ToArray();
 if(fresh.Length==0)fresh=available.Where(i=>d.captionHooks.Count==0||hooks[i/endings.Length]!=d.captionHooks.Last()).ToArray();
 int pick=(fresh.Length>0?fresh:available)[random.Next(fresh.Length>0?fresh.Length:available.Length)];
 string hook=hooks[pick/endings.Length],ending=endings[pick%endings.Length];
 d.captionIdeas.Add(pick);d.captionHooks.Add(hook);while(d.captionHooks.Count>12)d.captionHooks.RemoveAt(0);
 recent.Enqueue(hook);while(recent.Count>20)recent.Dequeue();
 string[] tags=d.game=="Valorant"?new[]{"#ValorantClips","#ValorantHighlights","#ValorantGameplay","#PCGaming","#GamingClips"}:d.game=="Rocket League"?new[]{"#RocketLeagueClips","#RLClips","#RocketLeagueHighlights","#RocketLeagueGameplay","#GamingClips"}:new[]{"#GameClips","#GamingClips","#Gameplay","#GamingCommunity","#VideoGames"};
 int first=random.Next(tags.Length),second=(first+1+random.Next(tags.Length-1))%tags.Length;
 string anchor=d.game=="Valorant"?"#Valorant":d.game=="Rocket League"?"#RocketLeague":"#Gaming";
 d.text[platform]=hook+(ending.Length>0?" "+ending:"")+"\r\n\r\n"+anchor+" "+tags[first]+" "+tags[second]+" #heyjesse "+(platform==0?"#Shorts":platform==1?"#GamingReels":"#GamingTikTok");
 if(platform==0&&(String.IsNullOrEmpty(d.title)||d.title==d.suggestedTitle)){d.title=d.game+" | "+hook;d.suggestedTitle=d.title;}
 }
}
class Publish:Form{
 public bool Working{get{return busy;}}
 public string LibraryFolder{get{return root;}}
 static Color ink=Color.FromArgb(19,24,34),surface=Color.FromArgb(30,38,51),accent=Color.FromArgb(108,238,208);
 static string db=Path.Combine(Social.Storage,"Posts");
 string root,ff,file="",key="";PostDraft current;bool loading,busy;
 DataGridView grid=new DataGridView();
 PictureBox preview=new PictureBox();
 ComboBox platform=new ComboBox(),privacy=new ComboBox(),audience=new ComboBox();
 TextBox body=new TextBox(),title=new TextBox();
 Label status,clipInfo,summary,titleLabel,postState,how;
 Button send,web,mark,recover,publishAll,checkConnection;
 Label connectionStatus;
 readonly Dictionary<int,string> connectionStates=new Dictionary<int,string>();
 readonly Dictionary<Control,Rectangle> publishingBounds=new Dictionary<Control,Rectangle>();
 bool arrangingPublishing;
 string ConnectionState(int n){if(!Social.Configured(n))return "Not configured";string value;if(connectionStates.TryGetValue(n,out value))return value;return Social.Configured(n)?"Saved sign-in / not checked":"Not configured";}
 void RefreshConnectionUI(){if(connectionStatus==null)return;connectionStatus.Text=platforms[page]+": "+ConnectionState(page)+(page==2?" / TikTok Studio uses its own browser account":"");checkConnection.Text=page==2?"Check inbox account":"Check connection";checkConnection.Enabled=!busy;connectionStatus.ForeColor=ConnectionState(page).Contains("needed")||ConnectionState(page).Contains("failed")?Color.FromArgb(255,194,110):accent;}
 async Task CheckConnection(){
  if(busy)return;int n=page;busy=true;Enabled=false;connectionStates[n]="Checking...";RefreshConnectionUI();
  try{if(!Social.Configured(n)){connectionStates[n]="Not configured";status.Text="Open Accounts to connect "+platforms[n]+". No video was sent.";return;}
   string token=await Social.Token(n),user=await Social.Identity(n,token);if(user!=Social.SavedUser(n)){connectionStates[n]="Reconnect needed";status.Text="Account changed. Open Accounts and reconnect the intended account. No video was sent.";return;}
   connectionStates[n]="Connected";status.Text="Connection verified: "+user+". No video was sent.";
  }catch(Social.YouTubeSignInRequired ex){connectionStates[n]="Reconnect needed";status.Text=ex.Message;}
  catch(Exception ex){connectionStates[n]="Check failed / try again";status.Text="Could not verify "+platforms[n]+". "+ex.Message;}
  finally{busy=false;Enabled=true;ShowState();RefreshConnectionUI();}
 }
 void ArrangePublishing(){
  if(arrangingPublishing||publishingBounds.Count==0)return;arrangingPublishing=true;SuspendLayout();
  try{int w=Math.Max(680,ClientSize.Width-22);bool stacked=w<1100;int left=stacked?w-32:Math.Max(350,(w-32)*38/100),previewWidth=stacked?230:Math.Max(180,(w-32)*20/100);int previewX=stacked?16:32+left,editX=previewX+previewWidth+16,editWidth=w-editX-16;
   int contentY=stacked?430:104;AutoScrollMinSize=new Size(0,contentY+664);
   foreach(var pair in publishingBounds){Control c=pair.Key;Rectangle r=pair.Value;int x,y,width,height=r.Height;
    if(c==connectionStatus){c.SetBounds(16,55,w-225,40);continue;}if(c==checkConnection){c.SetBounds(w-200,58,184,34);continue;}
    if(c==status){c.SetBounds(16,contentY+606,w-32,50);continue;}
    if(r.Top<60){if(c is Label){c.SetBounds(16,10,Math.Max(160,w-450),36);continue;}x=w-((1255-r.Left));c.SetBounds(x,14,r.Width,r.Height);continue;}
    if(r.Left<587){x=16+(int)((r.Left-18)*left/550.0);width=(int)(r.Width*left/550.0);y=104+r.Top-66;if(stacked){if(c==grid){y=140;height=190;}else if(c==summary)y=334;else if(c==publishAll)y=386;else if(r.Top==582){y=363;height=22;}}}
    else if(r.Left<856){x=previewX+(int)((r.Left-587)*previewWidth/249.0);width=(int)(r.Width*previewWidth/249.0);y=contentY+r.Top-66;}
    else{x=editX+(int)((r.Left-856)*editWidth/399.0);width=(int)(r.Width*editWidth/399.0);y=contentY+r.Top-66;}
    c.SetBounds(x,y,Math.Max(1,width),height);
   }
   grid.Columns[0].MinimumWidth=110;
  }finally{ResumeLayout();arrangingPublishing=false;}
 }
 readonly System.Windows.Forms.Timer recoveryTimer=new System.Windows.Forms.Timer(){Interval=1000};
 public class RecoveryState {
 public string Name,Action,Guide;
 public bool Pending;
 public RecoveryState(string name,string action,string guide,bool pending=false){Name=name;Action=action;Guide=guide;Pending=pending;}
 }
 public static RecoveryState RecoveryFor(PostDraft draft,int n){
 string text=draft.status[n]??"";
 if(n==1&&!String.IsNullOrEmpty(draft.pendingId)){
 if(draft.pendingTest)return new RecoveryState("Previous test","Close old test","This old test cannot be published. Close it before reviewing a new upload.",true);
 if(text.Contains("blocked"))return new RecoveryState("Access blocked","Check saved upload","Restore access with the original Instagram account, then check the saved upload. No need to resend.",true);
 if(text.StartsWith("Ready."))return new RecoveryState("Ready for review","Review saved Reel","Review the saved caption and original account. Publication still requires your confirmation.",true);
 if(text.StartsWith("Outcome unknown"))return new RecoveryState("Outcome unknown","Check saved upload","The last status was not recognised. Check the saved upload and your profile before starting over.",true);
 return new RecoveryState("Processing","Check saved upload","Check the existing upload without resending. Nothing posts from a recovery check without confirmation.",true);
 }
 if(text.Contains("Result uncertain")||text.Contains("Publication requested")||text.Contains("Transfer started"))return new RecoveryState("Outcome unknown","Open platform to verify","Check the original account for this clip before another upload. Use Mark posted only after you verify it.");
 if(text.Contains("Reel published")||text.StartsWith("Already published"))return new RecoveryState("Published","","Publication was confirmed by Instagram. Review history before uploading again.");
 if(text.StartsWith("YouTube upload accepted"))return new RecoveryState("Upload accepted","Open platform to verify","YouTube accepted the upload. Check its processing, visibility and any scheduled release on YouTube.");
 if(text.StartsWith("Marked posted"))return new RecoveryState("Marked posted","","You recorded this as posted. This is a local record, not a provider status check.");
 if(text.StartsWith("Draft sent")||text.StartsWith("Opened TikTok Studio")||text.StartsWith("Opened website"))return new RecoveryState("Finish on platform","Open platform to verify","Finish or verify the post on the original account. The app cannot confirm a browser post.");
 if(text.Contains("failed")||text.StartsWith("Reel unavailable")||text.StartsWith("Earlier upload"))return new RecoveryState("Needs attention","Open platform to verify","Review the last result in History and check your profile before starting another upload.");
 return new RecoveryState(text.Length==0?"Not uploaded":"Review history","",text.Length==0?"Choose a destination, review the account and caption, then confirm the upload.":"Open History for the previous result before starting another upload.");
 }
 static int RecoveryPage(PostDraft draft){
 for(int n=0;n<3;n++)if(RecoveryFor(draft,n).Name=="Outcome unknown")return n;
 if(!String.IsNullOrEmpty(draft.pendingId))return 1;
 for(int n=0;n<3;n++)if(RecoveryFor(draft,n).Action.Length>0)return n;
 return -1;
 }
 void DescribeRow(DataGridViewRow row,PostDraft draft){
 var states=Enumerable.Range(0,3).Where(n=>!String.IsNullOrEmpty(draft.status[n])||(n==1&&!String.IsNullOrEmpty(draft.pendingId))).Select(n=>platforms[n]+": "+RecoveryFor(draft,n).Name);
 row.Cells[0].Value=Path.GetFileNameWithoutExtension((string)row.Tag)+(states.Any()?"\n"+String.Join("\n",states):"");
 row.Cells[4].Value=RecoveryPage(draft)<0?"Review":"Recovery";
 }
 void ShowRecovery(){
 if(current==null){postState.Text=how.Text="";recover.Visible=false;return;}
 var state=RecoveryFor(current,page);postState.Text=busy&&(current.status[page]??"").Contains("Transfer started")?"Uploading / "+platforms[page]:state.Name;
 postState.ForeColor=state.Name=="Outcome unknown"||state.Name=="Access blocked"||state.Name=="Needs attention"?Color.FromArgb(255,194,110):accent;
 how.Text=state.Guide;
 recover.Visible=state.Action.Length>0;recover.Text=state.Action;recover.Enabled=current.selected[page]&&!busy;
 if(state.Pending&&!current.pendingTest&&current.nextCheckUtc>DateTime.UtcNow.Ticks){
 long seconds=(long)Math.Ceiling((current.nextCheckUtc-DateTime.UtcNow.Ticks)/(double)TimeSpan.TicksPerSecond);
 recover.Text="Check available in "+seconds+"s";recover.Enabled=false;
 }
 if(!current.selected[page])how.Text="Tick "+platforms[page]+" on the left to enable its next action. "+state.Guide;
 }
 async void Recover(){
 if(busy||current==null||!current.selected[page])return;
 try{
 var state=RecoveryFor(current,page);
 if(state.Pending){if(!current.pendingTest&&!Social.Configured(1)){Accounts();return;}await ResumeReel();}
 else if(state.Action.Length>0)Process.Start(page==0?"https://studio.youtube.com/":page==1?"https://www.instagram.com/":"https://www.tiktok.com/");
 }catch(Exception ex){status.Text="Could not open recovery. "+ex.Message;MessageBox.Show(this,status.Text,"Recovery action");}
 }
 int page,seq;
 static string[] platforms=Social.Names;
 static string Q(string path){return "\""+path+"\"";}
 static void Style(Form f){
 f.Font=new Font("Segoe UI",10);f.BackColor=ink;f.ForeColor=Color.WhiteSmoke;f.StartPosition=FormStartPosition.CenterScreen;f.AutoScroll=true;
 string icon=Path.Combine(Social.Home,"VerticalStudio.ico");if(File.Exists(icon))f.Icon=new Icon(icon,32,32);
 }
 static T Add<T>(Control f,T c,string text,int x,int y,int w,int h)where T:Control{
 c.SetBounds(x,y,w,h);c.Text=text;f.Controls.Add(c);return c;}
 static Label L(Control f,string s,int x,int y,int w,int h=24,bool mint=false){return Add(f,new Label{ForeColor=mint?accent:Color.WhiteSmoke,TextAlign=ContentAlignment.MiddleLeft,AutoEllipsis=true},s,x,y,w,h);}
 static Button B(Control f,string s,int x,int y,int w,Action action,bool mint=false){
 var b=Add(f,new StudioButton{FlatStyle=FlatStyle.Flat,BackColor=mint?accent:Color.FromArgb(45,58,74),ForeColor=mint?ink:Color.WhiteSmoke},s,x,y,w,34);
 b.Click+=(o,e)=>{try{action();}catch(Exception ex){MessageBox.Show(ex.Message);}};return b;}
 static void Field(Control f,TextBox t,int x,int y,int w,int h){
 t.Multiline=h>35;t.BackColor=surface;t.ForeColor=Color.White;t.BorderStyle=BorderStyle.FixedSingle;
 if(t.Multiline)t.ScrollBars=ScrollBars.Vertical;Add(f,t,"",x,y,w,h);}
 static void Options(Control f,ComboBox c,string[] items,int x,int y,int w){
 c.DropDownStyle=ComboBoxStyle.DropDownList;Add(f,c,"",x,y,w,30);c.Items.AddRange(items);c.SelectedIndex=0;}
 static string Id(string path){var f=new FileInfo(path);return f.Name+"|"+f.Length+"|"+f.LastWriteTimeUtc.Ticks;}
 static string DraftFile(string id){using(var hash=SHA256.Create())return Path.Combine(db,BitConverter.ToString(hash.ComputeHash(Encoding.UTF8.GetBytes(id))).Replace("-","")+".json");}
 static PostDraft LoadPost(string path){
 string id=Id(path),fp=DraftFile(id);
 if(File.Exists(fp))return new JavaScriptSerializer().Deserialize<PostDraft>(File.ReadAllText(fp));
 var d=new PostDraft();string test=path.ToLowerInvariant().Replace(" ","");
 d.game=test.Contains("rocketleague")?"Rocket League":test.Contains("valorant")?"Valorant":"Gaming";
 for(int i=0;i<3;i++)CaptionSuggestions.Next(d,i);return d;}
 static string Hook(PostDraft d){
 string[] hooks=d.game=="Valorant"?new[]{"What would you do on this peek?","Would you swing or hold here?","Rate this play out of 10","How would you play this round?","Watch the crosshair 👀"}:d.game=="Rocket League"?new[]{"Would you go for this ball?","Rate my car control out of 10","Where would you take this touch?","What’s your next move here?","Ball cam on or off for this play?"}:new[]{"How would you play this?","Rate this clip out of 10","What would you do here?","Watch this one back 👀","Your move. What happens next?"};
 return hooks[d.variant%hooks.Length];}
 static void Persist(PostDraft d,string id){
 Directory.CreateDirectory(db);string path=DraftFile(id),tmp=path+"."+Guid.NewGuid()+".tmp";
 File.WriteAllText(tmp,Social.Json(d));if(File.Exists(path))File.Replace(tmp,path,null);else File.Move(tmp,path);}
 void SaveDraft(){if(loading||current==null)return;current.text[page]=body.Text;current.title=title.Text;Persist(current,key);}
 void Note(int i,string msg){string line=DateTime.Now.ToString("dd MMM yyyy HH:mm")+"   "+platforms[i]+"   "+msg;current.history.Add(line);if(grid.CurrentRow!=null){var cell=grid.CurrentRow.Cells[i+1];cell.ToolTipText=msg;cell.Style.BackColor=Color.FromArgb(29,85,81);}current.status[i]=msg;SaveDraft();if(grid.CurrentRow!=null)DescribeRow(grid.CurrentRow,current);ShowState();}
 void ShowState(){
 RefreshConnectionUI();
 if(current==null){if(publishAll!=null)publishAll.Enabled=false;ShowRecovery();return;}
 int n=current.selected.Count(v=>v);if(publishAll!=null){publishAll.Enabled=n>0&&!busy;publishAll.Text="Review before publishing ("+n+")";}summary.Text=n==0?"Tick a destination next to your clip.":n+" selected   /   "+String.Join(", ",platforms.Where((v,i)=>current.selected[i]));
 titleLabel.Text="YouTube title    "+title.Text.Length+"/100";
 postState.Text=current.status[page]??"No upload recorded";
 bool yt=page==0,enabled=current.selected[page];
 title.Enabled=privacy.Enabled=audience.Enabled=yt;
 web.Enabled=enabled&&!busy;send.Enabled=enabled&&!busy;mark.Enabled=enabled&&!busy;
 web.Text=page==2?"Inbox draft":"Open website";
 send.Text=page==2?"Upload to TikTok Studio":!Social.Configured(page)?"Set up "+platforms[page]:page==1&&!String.IsNullOrEmpty(current.pendingId)?"Check Instagram upload":"Review "+platforms[page];
 how.Text=!enabled?"Tick "+platforms[page]+" on the left to enable sharing.":page==2?"Studio sends the selected video and fills your caption. Check the signed-in TikTok account before clicking Post. Inbox draft uses your connected account.":Social.Configured(page)?"Account: "+Social.SavedUser(page):"Browser upload works without an API connection.";
 if(RecoveryFor(current,page).Action.Length>0)ShowRecovery();else{recover.Visible=false;postState.Text=String.IsNullOrEmpty(current.status[page])?"Ready for review / not uploaded":RecoveryFor(current,page).Name;postState.ForeColor=accent;}
 }
 void RefreshPage(){
 loading=true;page=platform.SelectedIndex;title.Text=current==null?"":current.title;body.Text=current==null?"":current.text[page];loading=false;ShowState();}
 void UpdateChecks(){
 if(loading||grid.CurrentRow==null)return;
 var row=grid.CurrentRow;
 if(file!=(string)row.Tag||current==null)return;
 for(int i=0;i<3;i++)current.selected[i]=Convert.ToBoolean(row.Cells[i+1].Value);
 SaveDraft();ShowState();}
 public void ReviewFile(string path){
 if(busy||!File.Exists(path))return;var files=grid.Rows.Cast<DataGridViewRow>().Select(r=>(string)r.Tag).Concat(Library()).Concat(new[]{path}).ToArray();Fill(files);loading=true;foreach(DataGridViewRow row in grid.Rows)if(String.Equals((string)row.Tag,path,StringComparison.OrdinalIgnoreCase)){grid.CurrentCell=row.Cells[0];break;}loading=false;SelectClip();
 }
 void Fill(IEnumerable<string> files){
 if(busy)return;SaveDraft();loading=true;grid.Rows.Clear();
 foreach(string path in files.Distinct(StringComparer.OrdinalIgnoreCase).Where(File.Exists).OrderByDescending(x=>File.GetLastWriteTimeUtc(x))){
 try{var d=LoadPost(path);
 int index=grid.Rows.Add(Path.GetFileNameWithoutExtension(path),d.selected[0],d.selected[1],d.selected[2]);
 var row=grid.Rows[index];row.Tag=path;row.Cells[0].ToolTipText=path;
 DescribeRow(row,d);
 for(int j=0;j<3;j++){row.Cells[j+1].ToolTipText=d.status[j]??platforms[j];if(!String.IsNullOrEmpty(d.status[j]))row.Cells[j+1].Style.BackColor=Color.FromArgb(29,85,81);}
 }catch(Exception e){status.Text="Could not read a draft: "+e.Message;}}
 loading=false;
 if(grid.Rows.Count>0){loading=true;grid.CurrentCell=grid.Rows[0].Cells[0];loading=false;SelectClip();}
 else{seq++;current=null;file="";if(preview.Image!=null)preview.Image.Dispose();preview.Image=null;summary.Text="No clips yet. Choose Add clips.";clipInfo.Text="";web.Enabled=send.Enabled=mark.Enabled=false;RefreshPage();}
 }
 IEnumerable<string> Library(){
 return Directory.Exists(root)?Directory.EnumerateFiles(root,"*.mp4",SearchOption.AllDirectories).Where(p=>{Guid g;return !Guid.TryParse(Path.GetFileNameWithoutExtension(p),out g)&&new FileInfo(p).Length>0;}):new string[0];}
 void TrimSaved(){
 if(busy)return;CheckClip();
 if(current.status.Any(x=>!String.IsNullOrEmpty(x))||!String.IsNullOrEmpty(current.pendingId)){MessageBox.Show(this,"This clip already has upload or publication history. Finish its recovery first; trim an unpublished copy to keep duplicate protection intact.","Trim saved video");return;}
 SaveDraft();busy=true;try{if(Studio.TrimFinishedDialog(this,file)){key=Id(file);SaveDraft();webCopies.Clear();status.Text="Trim saved to the same video. Original backup kept beside it. Review before posting.";}}finally{busy=false;}SelectClip();
 }
 public void TrimReviewedFile(string path){if(busy||current==null||!String.Equals(file,path,StringComparison.OrdinalIgnoreCase))return;TrimSaved();}
 void Pick(){using(var d=new OpenFileDialog{InitialDirectory=root,Multiselect=true,Filter="Finished videos|*.mp4"})if(d.ShowDialog()==DialogResult.OK)Fill(d.FileNames.Concat(grid.Rows.Cast<DataGridViewRow>().Select(r=>(string)r.Tag)).ToArray());}
 async void SelectClip(){
 if(loading||grid.CurrentRow==null||busy)return;int version=++seq;
 try{
 SaveDraft();file=(string)grid.CurrentRow.Tag;key=Id(file);current=LoadPost(file);
 int first=Array.IndexOf(current.selected,true);loading=true;platform.SelectedIndex=first<0?0:first;privacy.SelectedIndex=2;audience.SelectedIndex=1;loading=false;RefreshPage();
 if(preview.Image!=null){preview.Image.Dispose();preview.Image=null;}
 clipInfo.Text=current.game+"   /   "+Math.Round(new FileInfo(file).Length/1048576.0)+" MB";
 status.Text="Saved locally. Only a confirmed upload sends a video.";
 string path=file;
 var img=await Task.Run(()=>Thumb(path));if(!IsDisposed&&version==seq)preview.Image=img;else img.Dispose();
 }catch(Exception e){if(!IsDisposed&&version==seq)status.Text="Preview unavailable. "+e.Message;}
 }
 Bitmap Thumb(string path){
 string temp=Path.Combine(Path.GetTempPath(),Guid.NewGuid()+".jpg");
 try{
 foreach(string at in new[]{"2","0"}){
 using(var p=Process.Start(new ProcessStartInfo(ff,"-v error -nostdin -ss "+at+" -i "+Q(path)+" -vf scale=360:-2 -frames:v 1 -y "+Q(temp)){CreateNoWindow=true,UseShellExecute=false})){
 p.WaitForExit();if(p.ExitCode==0&&File.Exists(temp))using(var img=Image.FromFile(temp))return new Bitmap(img);}}
 throw new Exception("Play the clip to check it.");}finally{if(File.Exists(temp))File.Delete(temp);}}
 bool Confirm(string s){return MessageBox.Show(this,s,"Vertical Studio",MessageBoxButtons.YesNo,MessageBoxIcon.Question,MessageBoxDefaultButton.Button2)==DialogResult.Yes;}
 void CheckClip(){if(current==null||!File.Exists(file)||Id(file)!=key)throw new Exception("Refresh your library and select a finished video.");}
 void CopyText(string s){if(s.Length>0){Clipboard.SetText(s);status.Text="Copied to the clipboard.";}}
 readonly Dictionary<string,string> webCopies=new Dictionary<string,string>();
 void MainAction(){if(page==2)Browser();else Direct();}
 void SecondaryAction(){if(page==2)Direct();else Browser();}
 void StartStudio(string selected,string caption){
 if(!File.Exists(selected)||!String.Equals(Path.GetExtension(selected),".mp4",StringComparison.OrdinalIgnoreCase))throw new IOException("Choose an existing MP4.");
 var type=System.Reflection.Assembly.GetExecutingAssembly().GetType("StudioWindow",true);
 var window=(Form)Activator.CreateInstance(type,new object[]{selected,caption});window.Show(TopLevelControl??this);
 }
 async void Browser(){
 if(busy)return;try{
 CheckClip();SaveDraft();if(!current.selected[page])return;
 if(!String.IsNullOrEmpty(current.status[page])&&!Confirm(current.status[page]+"\n\nOpen the uploader again?"))return;
 int n=page;string selected=file;
 if(n==2&&!ReviewSelected(new List<PublishTarget>{new PublishTarget{Platform=2,User="Confirm the signed-in account in TikTok Studio",Caption=body.Text.Trim()}})){status.Text="Review cancelled. No video sent.";return;}
 busy=true;Enabled=false;status.Text="Preparing "+FormatFor(n)+"...";
 using(var source=File.OpenRead(file)){
 CheckClip();
 if(await Task.Run(()=>NeedsCopy(ff,source.Name,n))){
 string folder=Path.Combine(Path.GetTempPath(),"VerticalStudio-Web");
 Directory.CreateDirectory(folder);
 string cacheKey=source.Name+"|"+key+"|"+FormatFor(n);
 if(!webCopies.TryGetValue(cacheKey,out selected)||!File.Exists(selected)){
 foreach(string old in Directory.GetFiles(folder,"*.mp4")){
 if(System.Text.RegularExpressions.Regex.IsMatch(Path.GetFileName(old),@"^(YouTube|Instagram|TikTok) - (720p 30|1080p 30|1080p 60) fps - [a-f0-9]{32}\.mp4$")&&File.GetLastWriteTimeUtc(old)<DateTime.UtcNow.AddDays(-1)){
 try{File.Delete(old);}catch(IOException){}catch(UnauthorizedAccessException){}
 }}
 selected=Path.Combine(folder,platforms[n]+" - "+FormatFor(n)+" - "+Guid.NewGuid().ToString("N")+".mp4");
 await Task.Run(()=>PrepareCopy(ff,source.Name,selected,n));
 webCopies[cacheKey]=selected;
 }
 }
 }
 if(n==2){
 CheckClip();
 try{
 StartStudio(selected,body.Text.Trim());
 Note(n,"Opened TikTok Studio. Finish and verify on TikTok.");
 status.Text="Finish in TikTok Studio. Review the account and caption, then click Post yourself.";return;
 }catch{MessageBox.Show(this,"Studio could not start. The browser will open for manual upload.","TikTok Studio");}
 }
 CopyText(body.Text);Process.Start("explorer.exe","/select,"+Q(selected));Process.Start(Social.Sites[n]);
 Note(n,"Opened website for manual upload. Verify on "+platforms[n]+".");
 status.Text="Drag the selected MP4 into "+platforms[page]+", paste the caption and finish there. No upload was sent by the app.";}
 catch(Exception ex){MessageBox.Show(this,ex.Message,"Could not prepare upload");}
 finally{busy=false;Enabled=true;}}
 void Mark(){
 CheckClip();if(!current.selected[page])return;
 if(Confirm("Did you already post "+Path.GetFileName(file)+" to "+platforms[page]+"?\nThis updates your local history only."))Note(page,"Marked posted by you");}
 void NextCaption(){
 if(current==null||busy)return;SaveDraft();
 if(String.IsNullOrEmpty(current.suggestedTitle)&&title.Text==current.game+" | "+Hook(current))current.suggestedTitle=title.Text;
 CaptionSuggestions.Next(current,page);loading=true;body.Text=current.text[page];title.Text=current.title;loading=false;SaveDraft();ShowState();}
 void History(){
 if(current==null)return;MessageBox.Show(this,current.history.Count==0?"No posts recorded for this clip.":String.Join("\n",current.history.AsEnumerable().Reverse()),"History for "+Path.GetFileName(file));}


 void Accounts(){Accounts(page);}
 void Accounts(int preferred){
 using(var dialog=new Form()){
 Style(dialog);dialog.Text="Accounts   /   Vertical Studio";dialog.ClientSize=new Size(594,460);
 var p=new ComboBox();Options(dialog,p,platforms,20,20,240);p.SelectedIndex=preferred;
 var account=L(dialog,"",20,65,550,38,true);
 var help=L(dialog,"",20,110,549,94);
 var idLabel=L(dialog,"Instagram account ID",20,159,189,28);
 var igID=new TextBox();Field(dialog,igID,215,156,355,28);
 var accessLabel=L(dialog,"Access token",20,209,185,30);
 var token=new TextBox{UseSystemPasswordChar=true};Field(dialog,token,20,207,550,27);
 var state=L(dialog,"",20,302,550,80);
 bool connecting=false;
 var connect=B(dialog,"Connect",20,252,174,()=>{},true);
 bool chooseGoogleClient=false;var changeClient=B(dialog,"Change client JSON",20,207,190,()=>{chooseGoogleClient=true;connect.PerformClick();});
 Action refresh=null;var forget=B(dialog,"Disconnect",204,252,149,()=>{if(Confirm("Remove the saved "+platforms[p.SelectedIndex]+" login from this PC?")){Social.Forget(p.SelectedIndex);connectionStates.Remove(p.SelectedIndex);refresh();account.Text="Disconnected";state.Text="Local login removed. Revoke app access separately in your account settings.";}});
 B(dialog,"Developer site",363,252,207,()=>Process.Start(Social.Setup[p.SelectedIndex]));
 B(dialog,"Open setup guide",20,395,220,()=>Process.Start("notepad.exe",Q(Path.Combine(Social.Home,"Instructions","Publishing.txt"))));
 B(dialog,"Done",420,395,150,()=>dialog.Close());
 refresh=()=>{
 int n=p.SelectedIndex;account.Text=ConnectionState(n)+(Social.Configured(n)?" / "+Social.SavedUser(n):" / Browser mode available");
 token.Clear();token.Visible=n!=0;
 help.Height=n==1?45:94;igID.Visible=idLabel.Visible=accessLabel.Visible=n==1;
 token.Left=n==1?215:20;token.Width=n==1?355:550;
 if(n==1){string who=Social.SavedUser(1);int idx=who.LastIndexOf(" (");igID.Text=idx>=0?who.Substring(idx+2).TrimEnd(')'):"";}
 changeClient.Visible=n==0&&Social.CanReconnectGoogle;
 connect.Text=n==0?(Social.CanReconnectGoogle?"Reconnect YouTube":"Choose client JSON"):n==2?"Connect TikTok":"Verify and save";
 help.Text=n==0?(Social.CanReconnectGoogle?"Reconnect uses your saved client configuration. Sign in with Google again and choose the intended YouTube channel. Your clips, captions and upload history stay intact; reconnecting never uploads a video.":"Enable YouTube Data API v3 in Google Cloud. Choose an OAuth Desktop client JSON file here, then sign in with Google in your browser."):n==1?"Unified Login: enter your numeric Instagram ID and token. Legacy Instagram Login: leave the ID blank.":"Choose Connect TikTok to sign in with Login Kit. Leave the field below blank unless you already have a user access token.";
 state.Text=n==0&&Social.LastLogin()!=""&&!Social.Configured(0)?Social.LastLogin():"Use your own developer credentials only. Never enter a password here. Windows protects saved credentials for your user account.";};
 p.SelectedIndexChanged+=(o,e)=>refresh();refresh();
 dialog.FormClosing+=(o,e)=>{if(connecting)e.Cancel=true;};
 connect.Click+=async(o,e)=>{
 int n=p.SelectedIndex;bool reuseGoogle=n==0&&Social.CanReconnectGoogle&&!chooseGoogleClient;chooseGoogleClient=false;try{
 if(n==2&&token.Text.Trim()==""){var result=ConnectTikTok(dialog);refresh();state.Text=result;return;}
 connecting=true;dialog.Enabled=false;state.Text="Connecting...";if(n==0){
 if(reuseGoogle){state.Text="Finish signing in through Google. Keep this window open. You have ten minutes.";await Social.GoogleLogin(null);}else
 using(var picker=new OpenFileDialog{Filter="Desktop OAuth client|*.json"}){if(picker.ShowDialog(dialog)!=DialogResult.OK){refresh();return;}state.Text="Finish signing in through Google. Keep this window open. You have ten minutes.";await Social.GoogleLogin(picker.FileName);}
 }else if(n==1)await Social.SetInstagram(igID.Text.Trim(),token.Text.Trim());else await Social.SetToken(n,token.Text.Trim());connectionStates[n]="Connected";refresh();state.Text="Account verified and saved.";
 }catch(Exception ex){state.Text="Connection failed. "+ex.Message;if(n==0)MessageBox.Show(dialog,state.Text,"YouTube connection");}finally{token.Clear();dialog.Enabled=true;connecting=false;RefreshConnectionUI();}};
 dialog.ShowDialog(this);ShowState();
 }}
 string ConnectTikTok(Form parent){
 using(var d=new Form())using(var cancel=new CancellationTokenSource()){
 Style(d);d.Text="TikTok sandbox   /   Vertical Studio";d.ClientSize=new Size(580,475);
 L(d,"Login Kit   /   Desktop redirect URI",20,14,530,26,true);
 var uri=new TextBox{ReadOnly=true};Field(d,uri,20,44,540,26);uri.Text=Social.Callback;
 L(d,"Sandbox client key",20,82,540);var key=new TextBox{UseSystemPasswordChar=true};Field(d,key,20,108,540,26);
 L(d,"Sandbox client secret",20,146,540);var secret=new TextBox{UseSystemPasswordChar=true};Field(d,secret,20,172,540,26);
 var upload=Add(d,new CheckBox(),"Request draft uploads (only if video.upload is enabled)",20,213,540,32);
 var msg=L(d,"Sign in with a sandbox target account. Windows protects your saved credentials on this PC. No clips are sent during sign-in.",20,258,540,126);
 string result=null;bool busy=false;
 var go=B(d,"Sign in with TikTok",20,410,245,()=>{},true);
 B(d,"Cancel",355,410,205,()=>d.Close());
 d.FormClosing+=(o,e)=>{if(busy){e.Cancel=true;cancel.Cancel();msg.Text="Cancelling sign-in...";}};
 go.Click+=async(o,e)=>{
 busy=true;go.Enabled=key.Enabled=secret.Enabled=upload.Enabled=false;
 msg.Text="Finish sign-in in your browser within five minutes. If TikTok reports a configuration error, cancel and check Login Kit.";
 try{result=await Social.TikTokLogin(key.Text.Trim(),secret.Text.Trim(),upload.Checked,cancel.Token);}
 catch(Exception ex){msg.Text=ex.Message;}
 finally{busy=false;go.Enabled=key.Enabled=secret.Enabled=upload.Enabled=true;}
 if(result!=null||cancel.IsCancellationRequested)d.Close();};
 d.ShowDialog(parent);return result??"Sign-in cancelled.";}
 }
 static string FormatFor(int n){return n==1?"720p 30 fps":"1080p 60 fps";}
 static bool NeedsCopy(string engine,string input,int n){
 if(n==1)return true;
 string probe=Path.Combine(Path.GetDirectoryName(engine),"ffprobe.exe");
 if(!File.Exists(probe))return true;
 var options=new ProcessStartInfo(probe,"-v error -select_streams v:0 -show_entries stream=width,height,r_frame_rate,avg_frame_rate:stream_side_data=rotation -of default=nw=1 "+Q(input)){UseShellExecute=false,CreateNoWindow=true,RedirectStandardOutput=true};
 using(var p=Process.Start(options)){
 var lines=p.StandardOutput.ReadToEnd().Split(new[]{'\r','\n'},StringSplitOptions.RemoveEmptyEntries);p.WaitForExit();
 return p.ExitCode!=0||!lines.Contains("width=1080")||!lines.Contains("height=1920")||!lines.Contains("r_frame_rate=60/1")||!lines.Contains("avg_frame_rate=60/1")||lines.Any(l=>l.StartsWith("rotation=")&&l!="rotation=0");
 }}
 static void PrepareCopy(string engine,string input,string output,int platform){
 bool instagram=platform==1;
 string dims=instagram?"720:1280":"1080:1920";
 string rate=instagram?"-crf 23 -maxrate 3M -bufsize 6M":"-crf 18 -maxrate 18M -bufsize 36M";
 string args="-nostdin -loglevel error -i "+Q(input)+" -map 0:v:0 -map 0:a:0? -vf \"scale="+dims+":flags=lanczos:force_original_aspect_ratio=decrease:force_divisible_by=2,pad="+dims+":(ow-iw)/2:(oh-ih)/2,setsar=1,fps="+(instagram?"30":"60")+"\" -c:v libx264 -preset veryfast "+rate+" -pix_fmt yuv420p -profile:v high -level "+(instagram?"4.1 -g 60":"4.2 -g 120")+" -bf 0 -flags +cgop -c:a aac -ar 48000 -ac 2 -b:a 128k -movflags +faststart "+(instagram?"-use_editlist 0 ":"")+"-n "+Q(output);
 using(var p=Process.Start(new ProcessStartInfo(engine,args){CreateNoWindow=true,UseShellExecute=false})){
 p.WaitForExit();if(p.ExitCode!=0||!File.Exists(output)||new FileInfo(output).Length==0)throw new Exception("Could not prepare the video copy. Check free disk space and the clip.");
 }}
 bool Review(int n,string who,string description,out DateTime? planned){
 planned=null;
 using(var f=new Form()){
 Style(f);f.Text="Review upload";f.ClientSize=new Size(840,560);
 f.Controls.Add(new Studio.ReviewPreview(file){Left=580,Top=18});
 L(f,platforms[n]+"   /   "+who,20,12,520,42,true);
 L(f,Path.GetFileName(file),20,54,520,24);
 L(f,"Upload format   /   "+FormatFor(n),20,79,520,24,true);
 var read=new TextBox{ReadOnly=true};Field(f,read,20,106,520,186);read.Text=description;
 var schedule=Add(f,new CheckBox{Enabled=n==0&&privacy.SelectedIndex==0},"Schedule public release on YouTube (choose Private first)",20,304,520,32);
 var when=Add(f,new DateTimePicker{Format=DateTimePickerFormat.Custom,CustomFormat="ddd dd MMM yyyy   HH:mm",Enabled=false},"",20,342,265,28);when.Value=DateTime.Now.AddDays(1);
 L(f,"Local computer time",301,342,228);
 if(n!=0){schedule.Visible=false;when.Visible=false;foreach(Control c in f.Controls)if(c.Top==342)c.Visible=false;}
 if(n==1){
 L(f,"Keep Vertical Studio open while Instagram processes your Reel.",20,299,520,32);
 L(f,"Checks once per minute for up to five minutes.",20,335,520,32);
 }
 var ok=B(f,n==1?"Publish Reel now":n==2?"Send to TikTok inbox":"Upload to YouTube",274,426,266,()=>{if(schedule.Checked&&when.Value<=DateTime.Now.AddMinutes(10)){MessageBox.Show("Choose a time more than ten minutes ahead.");return;}f.DialogResult=DialogResult.OK;},true);
 schedule.CheckedChanged+=(o,e)=>{when.Enabled=schedule.Checked;ok.Text=schedule.Checked?"Upload and schedule":"Upload to YouTube";};
 L(f,n==2?"Only the video is sent. Your caption will be copied.":"Confirm the account, audience and content before sharing.",20,374,520,36);
 var cancel=B(f,"Cancel",20,426,200,()=>f.DialogResult=DialogResult.Cancel);f.CancelButton=cancel;f.ActiveControl=cancel;
 if(f.ShowDialog(this)!=DialogResult.OK)return false;
 if(schedule.Checked)planned=when.Value;return true;
 }}
 void ClearReel(){
 current.pendingId=current.pendingUser=current.pendingCaption=current.pendingQuality="";
 current.pendingTest=false;current.nextCheckUtc=0;SaveDraft();
 }
 async Task ResumeReel(){
 if(current.pendingTest){ClearReel();Note(1,"Previous test closed. Nothing published.");return;}
 long left=current.nextCheckUtc-DateTime.UtcNow.Ticks;
 if(left>0){status.Text="Check again in "+Math.Ceiling(left/(double)TimeSpan.TicksPerSecond)+" seconds.";return;}
 busy=true;Enabled=false;
 try{
 string token=await Social.Token(1),who=await Social.Identity(1,token);
 if(who!=current.pendingUser||who!=Social.SavedUser(1))throw new Exception("Reconnect the original Instagram account to check this Reel.");
 string cid=current.pendingId;
 current.nextCheckUtc=DateTime.UtcNow.AddMinutes(1).Ticks;SaveDraft();
 string state=await Social.CheckReel(token,cid);
 if(state=="IN_PROGRESS"){Note(1,"Still processing. Check again later. Nothing published.");return;}
 if(state!="FINISHED"){
 if(state=="PUBLISHED"||state=="ERROR"||state=="EXPIRED"){ClearReel();Note(1,state=="PUBLISHED"?"Already published. Check your profile.":"Reel unavailable. Check your profile before starting over.");}
 else Note(1,"Outcome unknown. Saved upload retained. Check your profile before starting over.");
 return;}

 if(!(current.pendingQuality??"").StartsWith(FormatFor(1)+" / ")){ClearReel();Note(1,"Earlier upload used a different format. Review again for 720p 30 fps.");return;}
 Enabled=true;
 Note(1,"Ready. Nothing published. Review the saved Reel to continue.");
 string warning=current.history.Any(h=>h.Contains("Instagram   Reel published"))?"This clip was previously published. Check for duplicates.\n\n":"";
 if(!Confirm(warning+"Publish this saved Reel now using your Instagram account visibility?\n\n"+who+"\n"+Path.GetFileName(file)+"\n"+current.pendingQuality+"\n\nSaved caption\n"+current.pendingCaption)){Note(1,"Ready. Nothing published. Check Instagram upload to review again.");return;}
 Enabled=false;
 CheckClip();
 ClearReel();Note(1,"Publication requested. Check Instagram before retrying.");
 Note(1,await Social.PublishReady(token,cid));
 }catch(Exception ex){if(ex is Social.AccessBlocked&&!String.IsNullOrEmpty(current.pendingId))Note(1,"Meta blocked access during status check. Saved upload retained.");MessageBox.Show(this,ex.Message+"\nCheck Instagram before retrying.","Instagram");}
 finally{busy=false;Enabled=true;ShowState();}
 }
 class PublishTarget {
 public int Platform;public string Caption,Title,Privacy,User="",Token="",Blocked="",Result="";public bool Kids,Reconnect;
 }
 static string CombinedBlock(PostDraft draft,int n){
 if(n==1&&!String.IsNullOrEmpty(draft.pendingId))return "An Instagram upload is saved. Use Check saved upload; do not resend.";
 if(!String.IsNullOrEmpty(draft.status[n])||draft.history.Any(h=>h.Contains("   "+platforms[n]+"   ")))return "An earlier action is recorded. Check History / recovery before another upload.";
 return "";
 }
 async Task<List<PublishTarget>> PrepareSelected(){
 CheckClip();SaveDraft();var targets=new List<PublishTarget>();
 for(int n=0;n<3;n++){
 if(!current.selected[n])continue;
 var t=new PublishTarget{Platform=n,Caption=(current.text[n]??"").Trim(),Title=current.title.Trim(),Privacy=privacy.Text.ToLowerInvariant(),Kids=audience.SelectedIndex==2,Blocked=CombinedBlock(current,n)};targets.Add(t);
 if(t.Blocked!="")continue;
 if(n==0&&(t.Title.Length<1||t.Title.Length>100||t.Title.IndexOfAny(new[]{'<','>'})>=0||Encoding.UTF8.GetByteCount(t.Caption)>5000)){t.Blocked="Check the YouTube title (1–100 characters) and description (under 5,000 bytes).";continue;}
 if(n==0&&audience.SelectedIndex==0){t.Blocked="Choose the YouTube audience in the publisher first.";continue;}
 if(n==1&&t.Caption.Length>2200){t.Blocked="Shorten the Instagram caption to 2,200 characters.";continue;}
 if(n==2){t.User="Account signed into TikTok Studio — check it before Post";continue;}
 if(!Social.Configured(n)){t.Blocked="Connect "+platforms[n]+" in Accounts first. The individual browser workflow remains available.";continue;}
 try{t.Token=await Social.Token(n);t.User=await Social.Identity(n,t.Token);if(t.User!=Social.SavedUser(n))throw new IOException("Account changed. Reconnect before uploading.");connectionStates[n]="Connected";}catch(Exception ex){connectionStates[n]=ex is Social.YouTubeSignInRequired?"Reconnect needed":"Check failed / try again";t.Reconnect=ex is Social.YouTubeSignInRequired;t.Blocked="Account check failed: "+ex.Message;}
 }
 return targets;
 }
 bool ReviewSelected(List<PublishTarget> targets){
 using(var dialog=new Form()){Style(dialog);dialog.Text="Review selected platforms";dialog.ClientSize=new Size(1040,650);
 dialog.Controls.Add(new Studio.ReviewPreview(file){Left=780,Top=90});
 L(dialog,Path.GetFileName(file),20,14,720,30,true);
 L(dialog,"One clip. Only the ready destinations below will run after confirmation.",20,48,720,32);
 var details=new TextBox{ReadOnly=true};Field(dialog,details,20,90,720,420);
 details.Text=String.Join("\r\n\r\n--------------------\r\n\r\n",targets.Select(t=>platforms[t.Platform]+" / "+(t.Blocked!=""?"SKIPPED — "+t.Blocked:t.User+"\r\n"+FormatFor(t.Platform)+"\r\n"+(t.Platform==0?"Upload now: "+t.Privacy+" / "+(t.Kids?"Made for kids":"Not made for kids")+"\r\nTitle: "+t.Title:t.Platform==1?"Publish Reel when processing finishes, using this account's visibility.":"Upload to TikTok Studio. You must click Post there; this does not publish automatically.")+"\r\n\r\nCaption:\r\n"+t.Caption)));
 L(dialog,"Uploads run independently. A failure does not undo another platform's result.\nExisting uploads are skipped to prevent duplicates. Scheduling remains in the individual YouTube review.",20,520,720,68);
 var cancel=B(dialog,"Cancel",20,600,180,()=>dialog.DialogResult=DialogResult.Cancel);dialog.CancelButton=cancel;dialog.ActiveControl=cancel;
 int ready=targets.Count(t=>t.Blocked=="");var go=B(dialog,"Confirm "+ready+" uploads / publications",270,600,470,()=>dialog.DialogResult=DialogResult.OK,true);go.Enabled=ready>0;
 if(targets.Any(t=>t.Reconnect))B(dialog,"Reconnect YouTube",780,600,240,()=>{dialog.DialogResult=DialogResult.Cancel;BeginInvoke(new Action(()=>{if(!IsDisposed)Accounts(0);}));});
 return dialog.ShowDialog(this)==DialogResult.OK;
 }}
 async Task<string> PrepareStudioVideo(string originalPath,string identity){
 using(var original=new FileStream(originalPath,FileMode.Open,FileAccess.Read,FileShare.Read)){
 if(Id(originalPath)!=identity)throw new IOException("Clip changed. Review it again.");
 if(!await Task.Run(()=>NeedsCopy(ff,original.Name,2)))return originalPath;
 string folder=Path.Combine(Path.GetTempPath(),"VerticalStudio-Web");Directory.CreateDirectory(folder);string cacheKey=originalPath+"|"+identity+"|"+FormatFor(2),selected;
 if(webCopies.TryGetValue(cacheKey,out selected)&&File.Exists(selected))return selected;
 selected=Path.Combine(folder,"TikTok - "+FormatFor(2)+" - "+Guid.NewGuid().ToString("N")+".mp4");await Task.Run(()=>PrepareCopy(ff,original.Name,selected,2));webCopies[cacheKey]=selected;return selected;
 }}
 async Task RunSelected(PublishTarget t,string originalPath,string identity){
 int n=t.Platform;bool attempted=false;string temp=null;
 try{
 if(Id(originalPath)!=identity)throw new IOException("Clip changed. Review it again.");
 if(CombinedBlock(current,n)!="")throw new IOException("This destination now has a recorded action. Check recovery.");
 if(n==2){
 string selected=await PrepareStudioVideo(originalPath,identity);CheckClip();attempted=true;Note(n,"Transfer started. Check TikTok Studio before retrying.");StartStudio(selected,t.Caption);Note(n,"Opened TikTok Studio. Finish and verify on TikTok.");t.Result="Finish in TikTok Studio";return;
 }
 // Recheck the reviewed identity immediately before sending, without accepting a changed account.
 t.Token=await Social.Token(n);string user=await Social.Identity(n,t.Token);if(user!=t.User||user!=Social.SavedUser(n))throw new IOException("Account changed after review. Reconnect and review again.");
 using(var original=new FileStream(originalPath,FileMode.Open,FileAccess.Read,FileShare.Read)){
 if(Id(originalPath)!=identity)throw new IOException("Clip changed. Review it again.");
 if(await Task.Run(()=>NeedsCopy(ff,original.Name,n))){temp=Path.Combine(Path.GetTempPath(),"VerticalStudio-"+Guid.NewGuid().ToString("N")+".mp4");await Task.Run(()=>PrepareCopy(ff,original.Name,temp,n));}
 using(var stream=temp!=null?File.OpenRead(temp):original){
 string info=FormatFor(n)+" / "+(stream.Length/1000000.0).ToString("0.0")+" MB";
 Note(n,info+" / Transfer started. Check the account before retrying.");attempted=true;
 try{string result=await Social.Transfer(n,t.Token,stream,t.Title,t.Caption,t.Privacy,t.Kids,null,msg=>status.Text=platforms[n]+" / "+msg);Note(n,result);t.Result=RecoveryFor(current,n).Name;}
 catch(Social.WaitingReel pending){current.pendingId=pending.Container;current.pendingCaption=t.Caption;current.pendingUser=t.User;current.pendingQuality=info;current.pendingTest=false;current.nextCheckUtc=DateTime.UtcNow.AddMinutes(1).Ticks;Note(n,pending.Blocked?"Meta blocked access during processing. Upload ID saved. Check again after access is restored.":"Not published. Use Check Instagram upload later. No need to resend.");t.Result="Saved upload — check recovery";}
 }
 }
 }catch(Exception ex){t.Result=attempted?"Outcome unknown — check platform":"Not sent — "+ex.Message;Note(n,attempted?"Result uncertain. Check "+platforms[n]+" before retrying.":"Preparation failed. No upload started. "+ex.Message);}
 finally{if(temp!=null)try{File.Delete(temp);}catch{}}
 }
 async void PublishSelected(){await PublishSelectedAsync();}
 async Task PublishSelectedAsync(){
 if(busy||current==null||!current.selected.Any(x=>x))return;busy=true;Enabled=false;
 try{
 status.Text="Checking selected destinations. No video sent yet.";var targets=await PrepareSelected();Enabled=true;
 if(!ReviewSelected(targets)){status.Text="Review cancelled. No video sent.";return;}
 Enabled=false;CheckClip();string originalPath=file,identity=key;
 var ready=targets.Where(t=>t.Blocked=="").ToArray();
 await Task.WhenAll(ready.Select(t=>RunSelected(t,originalPath,identity)));
 status.Text=String.Join(" / ",targets.Select(t=>platforms[t.Platform]+": "+(t.Blocked!=""?"Skipped":t.Result)));
 }catch(Exception ex){status.Text="Could not finish selected platforms: "+ex.Message;MessageBox.Show(this,status.Text,"Publish selected platforms");}
 finally{busy=false;Enabled=true;ShowState();}
 }
 async void Direct(){
 if(busy||current==null||!current.selected[page])return;
 if(!Social.Configured(page)){Accounts();return;}
 if(page==1&&!String.IsNullOrEmpty(current.pendingId)){
 var choice=MessageBox.Show(this,"Check the earlier "+current.pendingQuality+" upload without resending it?\n\nYes checks its status. Nothing posts without confirmation.\nNo opens a new review. Starting a new upload replaces this saved check.","Instagram",MessageBoxButtons.YesNoCancel,MessageBoxIcon.Question,MessageBoxDefaultButton.Button1);
 if(choice==DialogResult.Yes){await ResumeReel();return;}if(choice!=DialogResult.No)return;
 }
 int n=page;bool attempted=false;string stage="Preparing Instagram Reel...";
 try{
 CheckClip();SaveDraft();string cap=body.Text.Trim(),name=title.Text.Trim();
 if(n==0&&(name.Length<1||name.Length>100||name.IndexOfAny(new[]{'<','>'})>=0||Encoding.UTF8.GetByteCount(cap)>5000))throw new Exception("Use a YouTube title of 1–100 characters without angle brackets and a description under 5,000 bytes.");
 if(n==0&&audience.SelectedIndex==0)throw new Exception("Choose the YouTube audience first.");
 if(n==1&&cap.Length>2200)throw new Exception("Shorten the Instagram caption to 2,200 characters.");
 string previous=current.status[n];
 if(n==1&&current.history.Any(h=>h.Contains("Instagram   Reel published"))&&(previous??"").IndexOf("Reel published")<0)previous="This clip was already published on Instagram. Check for duplicates before posting again.\n"+previous;
 if(!String.IsNullOrEmpty(previous)&&!Confirm("Already recorded for "+platforms[n]+":\n"+previous+"\n\nReview another upload of this clip?"))return;
 busy=true;Enabled=false;status.Text="Verifying your "+platforms[n]+" account...";
 string token=await Social.Token(n),who=await Social.Identity(n,token);
 if(who!=Social.SavedUser(n))throw new Exception("Account changed. Reconnect before uploading.");
 string access=privacy.Text.ToLowerInvariant();
 string detailLine=n==0?privacy.Text+"   /   "+audience.Text+"\n"+name+"\n"+cap:n==1?"Publish automatically when ready using your Instagram account visibility.\n"+cap:"Send to your TikTok inbox only. Paste your caption and finish in TikTok.";
 Enabled=true;
 DateTime? planned;if(!Review(n,who,detailLine,out planned)){status.Text="Review cancelled. No video sent.";return;}
 Enabled=false;
 string temp=null;
 try{
 using(var original=new FileStream(file,FileMode.Open,FileAccess.Read,FileShare.Read)){
 CheckClip();
 if(await Task.Run(()=>NeedsCopy(ff,original.Name,n))){
 status.Text="Preparing "+FormatFor(n)+"...";
 temp=Path.Combine(Path.GetTempPath(),"VerticalStudio-"+Guid.NewGuid().ToString("N")+".mp4");
 await Task.Run(()=>PrepareCopy(ff,original.Name,temp,n));
 }
 using(var fs=temp!=null?File.OpenRead(temp):original){
 CheckClip();attempted=true;
 string info=FormatFor(n)+" / "+(fs.Length/1000000.0).ToString("0.0")+" MB / ";
 if(n==1&&!String.IsNullOrEmpty(current.pendingId))ClearReel();
 Note(n,info+"Transfer started. Check the account before retrying.");
 string result;
 try{result=await Social.Transfer(n,token,fs,name,cap,access,audience.SelectedIndex==2,planned,msg=>{stage=msg;status.Text=msg;});}
 catch(Social.WaitingReel pending){
 current.pendingId=pending.Container;current.pendingCaption=cap;current.pendingUser=who;
 current.pendingQuality=info.TrimEnd(' ','/');current.pendingTest=false;current.nextCheckUtc=DateTime.UtcNow.AddMinutes(1).Ticks;
 if(pending.Blocked){
 Note(1,"Meta blocked access during processing. Upload ID saved. Check again after access is restored.");
 MessageBox.Show(this,new Social.AccessBlocked().Message+"\nThe upload ID was saved. Nothing was published by this attempt.","Instagram access blocked");return;}
 Note(1,"Not published. Use Check Instagram upload later. No need to resend.");
 status.Text="Instagram has not confirmed processing. The upload ID is saved.";return;
 }
 Note(n,result);status.Text=result;if(n==2&&cap.Length>0)try{Clipboard.SetText(cap);}catch{status.Text="Draft sent. Use Copy caption before finishing in TikTok."; }
 }
 }
 }finally{if(temp!=null)try{File.Delete(temp);}catch{}}
 }catch(Exception ex){Enabled=true;if(ex is Social.YouTubeSignInRequired)connectionStates[n]="Reconnect needed";
 if(n==1&&!attempted&&ex is Social.AccessBlocked){
 status.Text="Meta blocked Instagram access before upload. Open website is available.";
 MessageBox.Show(this,"No video was sent.\n\n"+ex.Message,"Instagram access blocked");return;}
 if(attempted&&n==1&&stage!="Publishing Instagram Reel..."){
 string failed=stage.TrimEnd('.')+" failed. "+ex.Message+"\nThis attempt stopped before publication.";
 Note(n,failed);status.Text=failed;MessageBox.Show(this,failed,"Reel not published");return;
 }
 if(attempted)Note(n,"Result uncertain. Check "+platforms[n]+" before retrying.");
 status.Text=ex.Message;MessageBox.Show(this,ex.Message+(attempted?"\nCheck the platform before retrying.":""),"Upload not confirmed");
 }finally{Enabled=true;busy=false;ShowState();}
 }
 public Publish(string folder,string engine){
 root=folder;ff=engine;Style(this);Text="Vertical Studio   /   Publish";ClientSize=new Size(1273,741);
 L(this,"Publishing",18,12,410,34,true).Font=new Font("Segoe UI Semibold",14);
 B(this,"Add clips",708,14,120,Pick);B(this,"Refresh",838,14,110,()=>Fill(Library().ToArray()));
 B(this,"Accounts",958,14,184,Accounts,true);
 L(this,"1    Choose a clip and destinations",18,66,438,26,true);
 grid.SetBounds(18,102,437,443);Controls.Add(grid);
 grid.AllowUserToAddRows=false;grid.AllowUserToDeleteRows=false;grid.AllowUserToResizeRows=false;grid.RowHeadersVisible=false;grid.MultiSelect=false;
 grid.SelectionMode=DataGridViewSelectionMode.FullRowSelect;grid.BackgroundColor=surface;grid.BorderStyle=BorderStyle.None;
 grid.EnableHeadersVisualStyles=false;grid.ColumnHeadersHeight=36;
 grid.ColumnHeadersDefaultCellStyle.BackColor=Color.FromArgb(40,50,66);grid.ColumnHeadersDefaultCellStyle.ForeColor=Color.White;
 grid.ColumnHeadersDefaultCellStyle.Font=new Font("Segoe UI Semibold",9);
 grid.GridColor=Color.FromArgb(58,67,79);grid.DefaultCellStyle.BackColor=surface;grid.DefaultCellStyle.ForeColor=Color.White;
 grid.DefaultCellStyle.SelectionBackColor=Color.FromArgb(40,79,83);grid.DefaultCellStyle.SelectionForeColor=Color.White;
 grid.DefaultCellStyle.WrapMode=DataGridViewTriState.True;grid.DefaultCellStyle.Font=new Font("Segoe UI",9);
 grid.RowTemplate.Height=112;grid.Columns.Add(new DataGridViewTextBoxColumn{HeaderText="Video and status",ReadOnly=true,AutoSizeMode=DataGridViewAutoSizeColumnMode.Fill,SortMode=DataGridViewColumnSortMode.NotSortable});
 for(int k=0;k<3;k++)grid.Columns.Add(new DataGridViewCheckBoxColumn{HeaderText=platforms[k],Width=k==1?72:63,SortMode=DataGridViewColumnSortMode.NotSortable});
 grid.Columns.Add(new DataGridViewButtonColumn{HeaderText="Action",Width=85,ReadOnly=true,FlatStyle=FlatStyle.Flat,DefaultCellStyle=new DataGridViewCellStyle{Padding=new Padding(3,30,3,30),BackColor=surface,ForeColor=accent,SelectionBackColor=surface,SelectionForeColor=accent},SortMode=DataGridViewColumnSortMode.NotSortable});
 grid.CurrentCellDirtyStateChanged+=(o,e)=>{if(grid.IsCurrentCellDirty)grid.CommitEdit(DataGridViewDataErrorContexts.Commit);};
 grid.CurrentCellChanged+=(o,e)=>{if(!loading&&grid.CurrentRow!=null&&(string)grid.CurrentRow.Tag!=file)SelectClip();};
 grid.CellValueChanged+=(o,e)=>{if(e.RowIndex>=0&&e.ColumnIndex>0&&e.ColumnIndex<=3&&!loading){UpdateChecks();if(Convert.ToBoolean(grid.Rows[e.RowIndex].Cells[e.ColumnIndex].Value))platform.SelectedIndex=e.ColumnIndex-1;}};
 grid.CellClick+=(o,e)=>{if(e.RowIndex>=0&&e.ColumnIndex>0&&e.ColumnIndex<=3)platform.SelectedIndex=e.ColumnIndex-1;};
 grid.CellContentClick+=(o,e)=>{if(e.RowIndex>=0&&e.ColumnIndex==4&&!busy&&current!=null){int next=RecoveryPage(current);if(next>=0){platform.SelectedIndex=next;ShowState();status.Text="Review the recovery guidance on the right. No request has been sent.";}else if(current.selected.Any(x=>x))PublishSelected();else{status.Text="Choose a destination for this clip, then review before publishing. Nothing has been sent.";}}};
 summary=L(this,"",18,551,437,30,true);
 L(this,"Choose destinations, then review. Nothing uploads yet.",18,582,550,38);publishAll=B(this,"Review before publishing",18,625,550,()=>PublishSelected(),true);publishAll.Enabled=false;
 L(this,"2    Preview",474,66,247,26,true);preview.SetBounds(474,102,249,443);preview.BackColor=Color.Black;preview.SizeMode=PictureBoxSizeMode.Zoom;Controls.Add(preview);
 clipInfo=L(this,"",474,551,249,30);
 B(this,"Play clip",474,591,119,()=>{CheckClip();Process.Start(file);});B(this,"Trim video",603,591,120,TrimSaved);B(this,"Show file",603,635,120,()=>{CheckClip();Process.Start("explorer.exe","/select,"+Q(file));});
 L(this,"3    Caption and settings",743,66,390,26,true);Options(this,platform,platforms,743,102,205);
 B(this,"History",959,99,183,History);
 titleLabel=L(this,"YouTube title",743,141,380);
 Field(this,title,743,168,399,27);title.MaxLength=100;
 L(this,"Post text and hashtags",743,204,210);
 B(this,"New suggestion",966,199,176,NextCaption);
 Field(this,body,743,240,399,117);
 B(this,"Copy title",743,367,121,()=>CopyText(title.Text));B(this,"Copy caption",871,367,129,()=>CopyText(body.Text));mark=B(this,"Mark posted",1007,367,135,Mark);
 Options(this,privacy,new[]{"Private","Unlisted","Public"},743,417,126);
 Options(this,audience,new[]{"YouTube audience","Not made for kids","Made for kids"},879,417,263);
 privacy.SelectedIndex=2;audience.SelectedIndex=1;
 postState=L(this,"",743,453,399,47,true);how=L(this,"",743,503,399,68);
 recover=B(this,"Check saved upload",743,583,399,Recover);recover.Visible=false;
 web=B(this,"Open website",743,625,166,SecondaryAction);send=B(this,"Review",919,625,223,MainAction,true);
 status=L(this,"",18,690,1237,40,true);
 foreach(Control control in Controls)if(control.Left>=474)control.Left+=113;
 grid.Width=550;summary.Width=550;
 connectionStatus=L(this,"",18,52,950,40,true);checkConnection=B(this,"Check connection",1060,54,184,()=>{var check=CheckConnection();});
 foreach(Control c in Controls)publishingBounds[c]=c.Bounds;
 ClientSizeChanged+=(o,e)=>ArrangePublishing();ArrangePublishing();RefreshConnectionUI();
 recoveryTimer.Tick+=(o,e)=>{if(!busy&&current!=null&&RecoveryFor(current,page).Action.Length>0)ShowRecovery();};
 recoveryTimer.Start();FormClosed+=(o,e)=>recoveryTimer.Dispose();
 platform.SelectedIndexChanged+=(o,e)=>{if(!loading)RefreshPage();};
 body.TextChanged+=(o,e)=>{if(!loading&&current!=null){SaveDraft();ShowState();}};
 title.TextChanged+=(o,e)=>{if(!loading&&current!=null){SaveDraft();ShowState();}};
 FormClosing+=(o,e)=>{if(busy)e.Cancel=true;else SaveDraft();};
 Shown+=(o,e)=>Fill(Library().ToArray());
 AllowDrop=true;DragEnter+=(o,e)=>{if(!busy&&e.Data.GetDataPresent(DataFormats.FileDrop))e.Effect=DragDropEffects.Copy;};
 DragDrop+=(o,e)=>{if(!busy)Fill(((string[])e.Data.GetData(DataFormats.FileDrop)).Concat(grid.Rows.Cast<DataGridViewRow>().Select(r=>(string)r.Tag)).ToArray());};
 }
}
