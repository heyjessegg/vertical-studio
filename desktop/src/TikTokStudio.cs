using System;
using System.IO;
using System.Drawing;
using System.Windows.Forms;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;
using Map=System.Collections.Generic.Dictionary<string,object>;
class StudioWindow:Form {
 const string Upload="https://www.tiktok.com/tiktokstudio/upload";
 readonly WebView2 view=new WebView2{Dock=DockStyle.Fill};
 readonly Label msg=new Label{ForeColor=Color.White,Dock=DockStyle.Fill,TextAlign=ContentAlignment.MiddleLeft,AutoEllipsis=true};
 readonly JavaScriptSerializer json=new JavaScriptSerializer();
 readonly string video,caption;
 readonly Button open=new Button();
 bool assigned,stopped,loading;
 int generation;
 CoreWebView2 core{get{return view.CoreWebView2;}}
 static bool Trusted(string address){
#if LOCAL_TEST
 return address=="about:blank";
#else
 Uri u;return Uri.TryCreate(address,UriKind.Absolute,out u)&&u.Scheme=="https"&&u.Host=="www.tiktok.com"&&u.IsDefaultPort&&u.UserInfo==""&&u.AbsolutePath.TrimEnd('/')=="/tiktokstudio/upload";
#endif
 }
 void Say(string text){if(!IsDisposed)msg.Text=text;}
 void AddButton(Panel panel,Button b,string name,int width,Action action){
 b.Dock=DockStyle.Right;b.Width=width;b.Text=name;b.FlatStyle=FlatStyle.Flat;b.FlatAppearance.BorderSize=0;
 b.ForeColor=Color.White;b.BackColor=Color.FromArgb(48,60,78);
 b.Click+=(s,e)=>{try{action();}catch{Say("Could not complete that action. Use the original file and caption in Vertical Studio.");}};panel.Controls.Add(b);
 }
 public StudioWindow(string path,string text){
 video=path;caption=text;Text="Vertical Studio   /   TikTok Studio   /   "+Path.GetFileName(path);
 Width=1350;Height=900;MinimumSize=new Size(880,570);StartPosition=FormStartPosition.CenterScreen;
 Font=new Font("Segoe UI",10);BackColor=Color.FromArgb(19,24,34);
 var bar=new Panel{Dock=DockStyle.Top,Height=72,Padding=new Padding(12,12,12,12)};
 Controls.Add(view);Controls.Add(bar);bar.Controls.Add(msg);
 AddButton(bar,open,"Open upload",126,()=>{if(!assigned&&core!=null&&!loading)core.Navigate(Upload);});
 AddButton(bar,new Button(),"Copy caption",119,()=>{if(caption.Length>0)Clipboard.SetText(caption);});
 AddButton(bar,new Button(),"Show file",94,()=>System.Diagnostics.Process.Start("explorer.exe","/select,\""+video+"\""));
 AddButton(bar,new Button(),"Use browser",114,()=>{
 stopped=true;open.Enabled=false;generation++;
 if(caption.Length>0)Clipboard.SetText(caption);
 System.Diagnostics.Process.Start("explorer.exe","/select,\""+video+"\"");
 System.Diagnostics.Process.Start(Upload);Say("Automatic filling stopped. Drag the selected file into the browser and paste your caption.");
 });
 open.Enabled=false;Shown+=async(s,e)=>await Start();FormClosing+=(s,e)=>{
#if !LOCAL_TEST
 if(assigned&&!stopped&&MessageBox.Show(this,"Close TikTok Studio? An unfinished upload will stop. Check that you have finished on TikTok before closing.","Close TikTok Studio",MessageBoxButtons.YesNo,MessageBoxIcon.Question,MessageBoxDefaultButton.Button2)!=DialogResult.Yes){e.Cancel=true;return;}
#endif
 stopped=true;generation++;};FormClosed+=(s,e)=>view.Dispose();
 }
 async Task Start(){
 try{
 Say("Opening TikTok Studio. Check your account and audience before posting.");
 string profile=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"heyjesse","Vertical Studio","StudioBrowser");
#if LOCAL_TEST
 profile=Path.Combine(Path.GetTempPath(),"StudioFixtureProfile");
#endif
 var env=await CoreWebView2Environment.CreateAsync(null,profile);
 await view.EnsureCoreWebView2Async(env);
 core.Settings.AreHostObjectsAllowed=false;core.Settings.IsWebMessageEnabled=false;
 core.SourceChanged+=(s,e)=>{Uri u;if(Uri.TryCreate(core.Source,UriKind.Absolute,out u))Text=u.GetLeftPart(UriPartial.Authority)+"   /   Vertical Studio   /   "+Path.GetFileName(video);};
 core.NavigationStarting+=(s,e)=>{generation++;loading=true;open.Enabled=false;};
 core.NavigationCompleted+=async(s,e)=>{
 loading=false;open.Enabled=!assigned&&!stopped;
 if(stopped||assigned)return;
 if(!e.IsSuccess||!Trusted(core.Source)){Say("Sign in to TikTok, then choose Open upload. Use browser if sign-in is unavailable.");return;}
 try{await Prepare(generation);}catch{if(!stopped)Say("Could not finish automatically. Check the page before using Show file or Copy caption.");}
 };
#if LOCAL_TEST
 core.NavigateToString(File.ReadAllText("work/fixture.html"));
#else
 core.Navigate(Upload);
#endif
 }catch{Say("Studio could not open. Choose Use browser to continue manually.");}
 }
 bool Active(int id){return !stopped&&!IsDisposed&&generation==id&&Trusted(core.Source);}
 async Task<string> Find(string expression){
 string raw=await core.CallDevToolsProtocolMethodAsync("Runtime.evaluate",json.Serialize(new{expression=expression,returnByValue=false}));
 var obj=(Map)json.Deserialize<Map>(raw)["result"];
 return obj.ContainsKey("objectId")&&obj.ContainsKey("subtype")&&(string)obj["subtype"]=="node"?(string)obj["objectId"]:null;
 }
 async Task Prepare(int id){
 Say("Waiting for the TikTok uploader. Sign in if prompted. Only you can click Post.");
 string finder=@"(()=>{const a=Array.from(document.querySelectorAll('input[type=file]:not(:disabled)')).filter(x=>!x.accept||/video|mp4/i.test(x.accept));return a.length===1&&!a[0].files.length?a[0]:null})()";
 for(int i=0;i<180&&Active(id)&&!assigned;i++){
 string node=await Find(finder);
 if(node!=null&&Active(id)&&!assigned){
 assigned=true;open.Enabled=false;
 Say("Sending the selected video to TikTok Studio. Check the account before posting.");
 await core.CallDevToolsProtocolMethodAsync("DOM.setFileInputFiles",json.Serialize(new{objectId=node,files=new[]{video}}));
 if(!Active(id))return;
 await FillCaption(id);return;
 }
 await Task.Delay(1000);
 }
 if(Active(id)&&!assigned)Say("Upload field unavailable. Try Open upload again or Use browser.");
 }
 async Task FillCaption(int id){
 Say("Waiting for the caption editor. Review the video before clicking Post.");
 var js=@"(function(text,filename,apply){
 const list=Array.from(document.querySelectorAll('[data-e2e*=caption] [contenteditable=true], [class*=caption] [contenteditable=true], [data-e2e*=caption] textarea, textarea[placeholder*=caption i], [contenteditable=true][data-placeholder*=caption i], .public-DraftEditor-content[contenteditable=true]')).filter(e=>e.getClientRects().length);
 if(list.length!==1)return 'wait';
 const e=list[0],area=e.tagName==='TEXTAREA';
 const norm=s=>s.replace(/\r/g,'').replace(/\u00a0/g,' ').replace(/[\u200b\ufeff]/g,'').replace(/\n+/g,'\n').trim();
 const old=norm(area?e.value:e.innerText),wanted=norm(text);
 if(old===wanted)return 'ok';
 const defaults=[filename,filename.replace(/\.mp4$/i,'')].map(norm);
 const generated=defaults.some(f=>old===f||old===f+wanted||old===f+' '+wanted||old===f+'\n'+wanted);
 if(!apply||(old&&!generated))return 'manual';
 if(!e.dataset.vsWatching){
 e.dataset.vsWatching='yes';
 const stop=ev=>{if(ev.isTrusted)e.dataset.vsEdited='yes'};
 for(const name of ['pointerdown','paste','drop','cut','compositionstart'])e.addEventListener(name,stop,true);
 e.addEventListener('keydown',ev=>{if(ev.key!=='Backspace'&&ev.key!=='Control'&&!(ev.ctrlKey&&ev.key.toLowerCase()==='a'))stop(ev)},true);
 }
 if(e.dataset.vsEdited)return 'manual';
 e.focus();
 if(document.activeElement!==e)return 'manual';
 if(area){
 Object.getOwnPropertyDescriptor(HTMLTextAreaElement.prototype,'value').set.call(e,text);
 e.dispatchEvent(new Event('input',{bubbles:true}));
 }else{
 if(old){
 const sel=window.getSelection();
 if(e.dataset.vsSelect===old&&sel.rangeCount&&e.contains(sel.anchorNode)&&e.contains(sel.focusNode)&&norm(sel.toString())===old){
 delete e.dataset.vsSelect;
 return 'clear';
 }
 e.dataset.vsSelect=old;
 return 'selected';
 }
 return 'insert';
 }
 return 'sent';
 })("+json.Serialize(caption)+","+json.Serialize(Path.GetFileName(video))+",";
 int clears=0,insertions=0,matches=0,selections=0;
 for(int i=0;i<150&&Active(id);i++){
 await Task.Delay(selections>0&&clears<selections?250:1000);if(!Active(id))return;
 string result=json.Deserialize<string>(await core.ExecuteScriptAsync(js+(insertions<2&&clears<=2?"true":"false")+")"));
 if(!Active(id))return;
 if(result!="ok")matches=0;
 if(result=="wait")continue;
 if(result=="selected"){
 if(++selections>4)break;
 // Native Select All updates controlled editors' selection state; a DOM Range can be lost on Backspace.
 await core.CallDevToolsProtocolMethodAsync("Input.dispatchKeyEvent","{\"type\":\"rawKeyDown\",\"key\":\"a\",\"code\":\"KeyA\",\"windowsVirtualKeyCode\":65,\"modifiers\":2}");
 await core.CallDevToolsProtocolMethodAsync("Input.dispatchKeyEvent","{\"type\":\"keyUp\",\"key\":\"a\",\"code\":\"KeyA\",\"windowsVirtualKeyCode\":65,\"modifiers\":2}");
 continue;
 }
 if(result=="insert"){
 await core.CallDevToolsProtocolMethodAsync("Input.insertText",json.Serialize(new{text=caption}));insertions++;continue;
 }
 if(result=="clear"){
 if(++clears>2)break;
 await core.CallDevToolsProtocolMethodAsync("Input.dispatchKeyEvent","{\"type\":\"rawKeyDown\",\"key\":\"Backspace\",\"code\":\"Backspace\",\"windowsVirtualKeyCode\":8}");
 await core.CallDevToolsProtocolMethodAsync("Input.dispatchKeyEvent","{\"type\":\"keyUp\",\"key\":\"Backspace\",\"code\":\"Backspace\",\"windowsVirtualKeyCode\":8}");
 continue;
 }
 if(result=="sent"){insertions++;continue;}
 if(result=="ok"){
 if(++matches<2)continue;

 Say("Caption matched. Review the account, video, audience and caption, then click Post on TikTok.");
#if LOCAL_TEST
 string check=await core.ExecuteScriptAsync("document.querySelector('input').files.length===1 && window.sent===0 && window.nativeSelection && window.nativeInsert");
 Console.WriteLine("Local caption verified. One file and zero posts: "+check);Environment.ExitCode=check=="true"?0:1;Close();
#endif
 return;}
 break;
 }
 if(Active(id))Say("Check the video and caption. Use Copy caption, select all text in Description and paste to replace it. Nothing posted automatically.");
 }
 [STAThread]static void Main(){
 Application.EnableVisualStyles();
 try{
 var data=new JavaScriptSerializer().Deserialize<Map>(System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(Console.ReadLine())));
 string path=(string)data["video"];
 if(!File.Exists(path)||!String.Equals(Path.GetExtension(path),".mp4",StringComparison.OrdinalIgnoreCase))return;
#if LOCAL_TEST
 Environment.ExitCode=2;
#endif
 Application.Run(new StudioWindow(path,(string)data["caption"]));
 }catch{Environment.ExitCode=1;}
 }
}
