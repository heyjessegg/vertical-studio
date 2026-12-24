using System;
using System.IO;
using System.Diagnostics;
using System.Linq;
using System.Drawing;
using System.Windows.Forms;
using System.Threading.Tasks;
using System.Globalization;
using System.Text;
partial class Studio:Form {
 static string home=AppDomain.CurrentDomain.BaseDirectory,bin=home;


 class FolderSettings {
 public string Clips=@"C:\Medal\Clips",Exports=Path.Combine(home,"Exports");
 public string GameProcesses="VALORANT-Win64-Shipping.exe; VALORANT.exe; RocketLeague.exe";
 public static string FilePath {get{return Path.Combine(home,"Folders.json");}}
 public static string Absolute(string path){
 if(String.IsNullOrWhiteSpace(path)||!Path.IsPathRooted(path)||(!path.StartsWith(@"\\")&&(path.Length<3||path[1]!=':'||path[2]!='\\')))throw new IOException("Choose a full folder path, such as C:\\Medal\\Clips.");
 return Path.GetFullPath(path).TrimEnd('\\','/')+Path.DirectorySeparatorChar;
 }
 public static void CheckSeparate(string clips,string exports){
 clips=Absolute(clips);exports=Absolute(exports);
 if(clips.StartsWith(exports,StringComparison.OrdinalIgnoreCase)||exports.StartsWith(clips,StringComparison.OrdinalIgnoreCase))throw new IOException("Choose separate clips and export folders. Neither folder can contain the other, because Auto Export could process its own videos.");
 }
 public static FolderSettings Load(){
 if(!File.Exists(FilePath))return new FolderSettings();
 try{var value=new System.Web.Script.Serialization.JavaScriptSerializer().Deserialize<FolderSettings>(File.ReadAllText(FilePath));
 if(value==null)throw new Exception("Empty settings.");value.Clips=Absolute(value.Clips);value.Exports=Absolute(value.Exports);CheckSeparate(value.Clips,value.Exports);ParseGameProcesses(value.GameProcesses);return value;
 }catch(Exception ex){throw new IOException("Cannot read folder settings. Open Settings to choose your folders again. "+ex.Message);}
 }
 public void Validate(){
 Clips=Absolute(Clips);Exports=Absolute(Exports);CheckSeparate(Clips,Exports);ParseGameProcesses(GameProcesses);
 if(!Directory.Exists(Clips))throw new IOException("Clips folder unavailable. Connect the drive or choose an existing recordings folder.");
 try{Directory.GetFiles(Clips);Directory.GetDirectories(Clips);}catch(Exception ex){throw new IOException("Cannot read the clips folder. Check its permissions. "+ex.Message);}
 try{Directory.CreateDirectory(Exports);string probe=Path.Combine(Exports,Guid.NewGuid()+".tmp");using(File.Create(probe)){}File.Delete(probe);}
 catch(Exception ex){throw new IOException("Cannot write to the export folder. Choose a writable folder or reconnect the drive. "+ex.Message);}
 }
 public void Save(){
 Validate();
 string temp=FilePath+".tmp";
 try{File.WriteAllText(temp,new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(this));if(File.Exists(FilePath))File.Replace(temp,FilePath,null);else File.Move(temp,FilePath);}
 finally{if(File.Exists(temp))File.Delete(temp);}
 }
 public string StateFolder(){
 if(String.Equals(Absolute(Clips),Absolute(@"C:\Medal\Clips"),StringComparison.OrdinalIgnoreCase))return Path.Combine(home,"Auto Export");
 using(var hash=System.Security.Cryptography.SHA256.Create()){
 string key=BitConverter.ToString(hash.ComputeHash(Encoding.UTF8.GetBytes(Absolute(Clips).ToUpperInvariant()))).Replace("-","");
 return Path.Combine(home,"Auto Export","Sources",key);
 }}
 }
 static string FindTools(string local,string medal){
 Func<string,bool> complete=d=>(File.Exists(Path.Combine(d,"ffmpeg7.exe"))||File.Exists(Path.Combine(d,"ffmpeg.exe")))&&File.Exists(Path.Combine(d,"ffprobe.exe"));
 if(complete(local))return local;
 string managed=Path.Combine(local,"Tools","ffmpeg-9.1","bin");if(complete(managed))return managed;
 if(Directory.Exists(medal)){
 var found=Directory.GetDirectories(medal,"recorder-*").Where(complete).OrderByDescending(Directory.GetLastWriteTime).FirstOrDefault();
 if(found!=null)return found;
 }
 throw new IOException("Video tools are missing. Open Welcome / setup to download FFmpeg, or place ffmpeg.exe and ffprobe.exe beside VerticalStudio.exe. Existing Medal tools are also supported.");
 }
 static string VideoTool(){return Path.Combine(bin,File.Exists(Path.Combine(bin,"ffmpeg7.exe"))?"ffmpeg7.exe":"ffmpeg.exe");}
 static void EnsureTools(){bin=FindTools(home,Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"Medal"));}
 static bool EditFolders(IWin32Window owner){
 using(var guard=new System.Threading.Mutex(false,watcherMutexName)){
 bool held=false;try{
 try{held=guard.WaitOne(0);}catch(System.Threading.AbandonedMutexException){held=true;}
 if(!held){MessageBox.Show(owner,"In the Auto Export tray menu, choose Quit after this clip. Once it closes, open Settings again. Restart Auto Export after saving.","Folder settings");return false;}
 FolderSettings settings;try{settings=FolderSettings.Load();}catch{settings=new FolderSettings();}
 using(var dialog=new Form(){Text="Vertical Studio settings",ClientSize=new Size(620,405),StartPosition=FormStartPosition.CenterParent,FormBorderStyle=FormBorderStyle.FixedDialog,MaximizeBox=false,MinimizeBox=false,Font=new Font("Segoe UI",10)}){
 var clips=new TextBox(){Text=settings.Clips,Left=18,Top=46,Width=480};
 var exports=new TextBox(){Text=settings.Exports,Left=18,Top=116,Width=480};
 dialog.Controls.Add(new Label(){Text="Clips folder",Left=18,Top=18,Width=400});
 dialog.Controls.Add(new Label(){Text="Export folder",Left=18,Top=88,Width=400});
 dialog.Controls.Add(clips);dialog.Controls.Add(exports);
 foreach(var box in new[]{clips,exports}){var target=box;var browse=new Button(){Text="Browse",Left=510,Top=box.Top-2,Width=90};browse.Click+=(o,e)=>{using(var picker=new FolderBrowserDialog(){SelectedPath=target.Text})if(picker.ShowDialog(dialog)==DialogResult.OK)target.Text=picker.SelectedPath;};dialog.Controls.Add(browse);}
 dialog.Controls.Add(new Label(){Text="Applies to this app folder's editor, publisher and Auto Export. Existing videos stay where they are. On first use of a new clips folder, Auto Export ignores existing recordings.",Left=18,Top=154,Width=580,Height=62});
 dialog.Controls.Add(new Label{Text="Auto Export waits for these games to close (.exe names separated by ;)",Left=18,Top=221,Width=580,Height=24});
 var games=new TextBox{Text=settings.GameProcesses,Left=18,Top=249,Width=580,Height=48,Multiline=true,ScrollBars=ScrollBars.Vertical,AccessibleName="Game executable names"};dialog.Controls.Add(games);
 dialog.Controls.Add(new Label{Text="Use the game names from Task Manager > Details. Minimized games still count. Add other games here; avoid launchers such as Steam or Riot Client.",Left=18,Top=306,Width=580,Height=44});
 var save=new Button(){Text="Save",Left=402,Top=360,Width=94};
 var cancel=new Button(){Text="Cancel",Left=506,Top=360,Width=94,DialogResult=DialogResult.Cancel};
 save.Click+=(o,e)=>{try{settings.Clips=clips.Text;settings.Exports=exports.Text;settings.GameProcesses=games.Text;settings.Save();dialog.DialogResult=DialogResult.OK;}catch(Exception ex){MessageBox.Show(dialog,ex.Message,"Check settings");}};
 dialog.Controls.Add(save);dialog.Controls.Add(cancel);dialog.AcceptButton=save;dialog.CancelButton=cancel;
 return dialog.ShowDialog(owner)==DialogResult.OK;
 }
 }finally{if(held)guard.ReleaseMutex();}
 }}

 static string[] ParseGameProcesses(string value){
 var names=(value??"").Split(new[]{';',',','\r','\n'},StringSplitOptions.RemoveEmptyEntries).Select(x=>x.Trim()).Where(x=>x.Length>0).Select(x=>x.EndsWith(".exe",StringComparison.OrdinalIgnoreCase)?x.Substring(0,x.Length-4):x).Distinct(StringComparer.OrdinalIgnoreCase).ToArray();
 if(names.Length==0||names.Length>64||names.Any(x=>x.Length==0||x.Length>150||x=="."||x==".."||x.Any(c=>!(Char.IsLetterOrDigit(c)||c==' '||c=='_'||c=='-'||c=='.'))))throw new IOException("Enter game executable names, such as RocketLeague.exe, separated by semicolons. Use names only, without paths or wildcards.");
 return names;
 }
 static Func<string,bool> gameProcessRunning=name=>{var processes=Process.GetProcessesByName(name);try{return processes.Length>0;}finally{foreach(var process in processes)process.Dispose();}};
 static string RunningGameReason(){foreach(string name in ParseGameProcesses(FolderSettings.Load().GameProcesses))if(gameProcessRunning(name))return "Waiting for game to close: "+name+".exe";return "";}
 [ThreadStatic] static AutoRenderGuard autoRenderGuard;
 // Thread-scoped ownership: watcher game deferral or explicit manual-export cancellation. Unrelated previews never register here.
 class AutoRenderGuard:IDisposable {
 readonly object gate=new object();readonly Func<string> check;readonly System.Collections.Generic.List<Process> children=new System.Collections.Generic.List<Process>();readonly System.Threading.Timer timer;bool disposed;string reason="";
 public string Reason{get{lock(gate)return reason;}}
 public AutoRenderGuard(Func<string> test){check=test;autoRenderGuard=this;timer=new System.Threading.Timer(o=>{lock(gate){if(!disposed)Inspect();}},null,1000,1000);}
 void Inspect(){if(reason.Length==0)try{reason=check();}catch{reason="Waiting: cannot check running games.";}if(reason.Length>0)foreach(var child in children)try{if(!child.HasExited)child.Kill();}catch(InvalidOperationException){}catch(System.ComponentModel.Win32Exception){}}
 void Check(){Inspect();if(reason.Length>0)throw new OperationCanceledException(reason);}
 public void Start(Process child){lock(gate){Check();child.Start();children.Add(child);}}
 public void Commit(Action commit){lock(gate){Check();commit();}}
 public void Dispose(){lock(gate){disposed=true;timer.Dispose();children.Clear();}autoRenderGuard=null;}
 }
 static void CommitRender(string source,string destination){if(autoRenderGuard==null)File.Move(source,destination);else autoRenderGuard.Commit(()=>File.Move(source,destination));}

 static string[] labels={"Valorant - Square","Rocket League - Boost (4x5)"};
 static string FriendlyName(string input,int n){
 DateTime when=File.GetLastWriteTime(input),stamp;
 var match=System.Text.RegularExpressions.Regex.Match(Path.GetFileNameWithoutExtension(input),@"(?<!\d)(20\d{12})(?:\d{3})?(?!\d)");
 if(match.Success&&DateTime.TryParseExact(match.Groups[1].Value,"yyyyMMddHHmmss",CultureInfo.InvariantCulture,DateTimeStyles.None,out stamp))when=stamp;
 string[] parts=labels[n].Split(new[]{" - "},StringSplitOptions.None);
 return parts[0]+" - "+when.ToString("d MMM yyyy - h.mm tt",CultureInfo.InvariantCulture)+" - "+parts[1];
 }
 public class ActivityItem {
 public string Key,Source,Status,Output="",Error="";
 public int Progress,Attempts;
 public DateTime Updated,Retry;
 }
 public class ActivitySnapshot {
 public string Status="Waiting for Auto Export to start";
 public DateTime Updated;
 public System.Collections.Generic.List<ActivityItem> Items=new System.Collections.Generic.List<ActivityItem>();
 public static ActivitySnapshot Load(string state){
 string path=Path.Combine(state,"Activity.json");
 if(!File.Exists(path))return new ActivitySnapshot();
 using(var stream=new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.ReadWrite|FileShare.Delete))
 using(var reader=new StreamReader(stream)){
 var value=new System.Web.Script.Serialization.JavaScriptSerializer(){MaxJsonLength=16777216}.Deserialize<ActivitySnapshot>(reader.ReadToEnd());
 if(value==null||value.Items==null||value.Items.Any(x=>x==null||x.Key==null||x.Source==null||x.Status==null||x.Output==null||x.Error==null))throw new IOException("Invalid activity history.");
 return value;
 }}
 }
 class ActivityWindow:Form {
 readonly string state;
 readonly Label summary=new Label(){Dock=DockStyle.Top,Height=80,Padding=new Padding(10)};
 readonly DataGridView grid=new DataGridView(){Dock=DockStyle.Fill,ReadOnly=true,AllowUserToAddRows=false,AllowUserToDeleteRows=false,RowHeadersVisible=false,SelectionMode=DataGridViewSelectionMode.FullRowSelect,MultiSelect=false,AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill};
 readonly TextBox details=new TextBox(){Dock=DockStyle.Bottom,Height=110,Multiline=true,ReadOnly=true,ScrollBars=ScrollBars.Vertical};
 readonly System.Windows.Forms.Timer timer=new System.Windows.Forms.Timer(){Interval=1500};
 public ActivityWindow(string store){
 state=store;Text="Auto Export activity";ClientSize=new Size(950,520);MinimumSize=new Size(750,400);Font=new Font("Segoe UI",10);StartPosition=FormStartPosition.CenterParent;Icon=StudioIcon(SystemInformation.IconSize);
 foreach(string name in new[]{"Clip","Status","Progress","Attempts","Next retry","Updated"})grid.Columns.Add(name,name);
 grid.Columns[0].FillWeight=230;grid.Columns[2].FillWeight=65;grid.Columns[3].FillWeight=65;
 var actions=new FlowLayoutPanel(){Dock=DockStyle.Bottom,Height=42,Padding=new Padding(6)};
 var open=new Button(){Text="Show export",AutoSize=true};actions.Controls.Add(open);
 open.Click+=(o,e)=>{var item=Selected();if(item==null||item.Output.Length==0||!File.Exists(item.Output)){MessageBox.Show(this,"Select a completed clip whose export still exists.",Text);return;}Process.Start("explorer.exe","/select,"+Q(item.Output));};
 var log=new Button(){Text="Open text log",AutoSize=true};actions.Controls.Add(log);
 log.Click+=(o,e)=>{string path=Path.Combine(state,"Activity.txt");if(File.Exists(path))Process.Start("notepad.exe",Q(path));else MessageBox.Show(this,"No text log yet.",Text);};
 Controls.Add(grid);Controls.Add(summary);Controls.Add(details);Controls.Add(actions);
 grid.SelectionChanged+=(o,e)=>ShowDetails();timer.Tick+=(o,e)=>RefreshActivity();Shown+=(o,e)=>{RefreshActivity();timer.Start();};FormClosed+=(o,e)=>timer.Dispose();
 }
 ActivityItem Selected(){return grid.SelectedRows.Count==0?null:grid.SelectedRows[0].Tag as ActivityItem;}
 void ShowDetails(){var item=Selected();details.Text=item==null?"Select a clip for its file location and failure details.":"Source: "+item.Source+Environment.NewLine+(item.Output.Length>0?"Export: "+item.Output+Environment.NewLine:"")+(item.Error.Length>0?item.Error: "Status: "+item.Status);}
 public void RefreshActivity(){
 try{
 var data=ActivitySnapshot.Load(state);string selected=Selected()==null?null:Selected().Key;
 int top=grid.FirstDisplayedScrollingRowIndex;
 summary.Text=data.Status+(data.Updated==default(DateTime)?"":"  |  Last update "+data.Updated.ToLocalTime().ToString("g"))+(data.Updated!=default(DateTime)&&DateTime.UtcNow.Subtract(data.Updated).TotalSeconds>30?"\nNo recent update. Auto Export may be stopped or busy.":"\nLocal exports only. Closing this window does not stop Auto Export.");
 grid.Rows.Clear();
 foreach(var item in data.Items.OrderBy(x=>x.Status=="Exporting"?0:x.Status=="Waiting"?1:x.Status=="Failed"?2:3).ThenByDescending(x=>x.Updated)){
 int row=grid.Rows.Add(Path.GetFileName(item.Source),item.Status,item.Status=="Exporting"?item.Progress+"%":item.Status=="Completed"?"100%":"",item.Attempts,item.Retry==default(DateTime)?"":item.Retry.ToLocalTime().ToString("G"),item.Updated.ToLocalTime().ToString("G"));grid.Rows[row].Tag=item;
 }
 grid.ClearSelection();foreach(DataGridViewRow row in grid.Rows)if(((ActivityItem)row.Tag).Key==selected)row.Selected=true;
 if(top>=0&&grid.Rows.Count>0)grid.FirstDisplayedScrollingRowIndex=Math.Min(top,grid.Rows.Count-1);
 if(data.Items.Count==0)summary.Text+="\nNo recorded activity yet. Existing clips ignored on first start are not listed.";
 ShowDetails();
 }catch(Exception ex){summary.Text="Cannot refresh activity. Retrying automatically. "+ex.Message;}
 }
 }
 class AutoQueue {
 readonly string sourceDir,destination,state,ledger;
 readonly System.Collections.Generic.List<GameRule> customRules;
 readonly System.Collections.Generic.HashSet<string> done=new System.Collections.Generic.HashSet<string>(StringComparer.OrdinalIgnoreCase);
 class Pending{public DateTime ready;public int attempts;public string retryError="";}
 readonly System.Collections.Generic.Dictionary<string,Pending> pending=new System.Collections.Generic.Dictionary<string,Pending>(StringComparer.OrdinalIgnoreCase);
 public volatile bool paused,quit;
 public Action<string,string> report=(s,d)=>{};
 public Func<string> gameWait=RunningGameReason;
 readonly object gameGate=new object();DateTime resumeAfter;string waitStatus="";
 string GameWait(){lock(gameGate){string reason;try{reason=gameWait();}catch(Exception ex){reason="Waiting: cannot check running games. Check Settings. "+ex.Message;}if(reason.Length>0){resumeAfter=DateTime.UtcNow.AddSeconds(10);return reason;}return DateTime.UtcNow<resumeAfter?"Waiting 10 seconds after the game closes":"";}}
 void WaitForGames(FileInfo[] clips,string reason){
 waitStatus=reason;
 foreach(var f in clips){string key=Key(f);Pending item;if(pending.TryGetValue(key,out item)&&!done.Contains(key))Track(key,f.FullName,"Waiting",0,"",reason,item.attempts>0?item.ready:default(DateTime),item.attempts);}
 SaveActivity(reason,true);report(reason,"");
 }
 readonly ActivitySnapshot activity;
 DateTime lastWrite;
 string activityError="";
 public AutoQueue(string src,string dir,string store){
 sourceDir=src;destination=dir;state=store;
 customRules=LayoutLibrary.Rules();
 Directory.CreateDirectory(state);ledger=Path.Combine(state,"Processed.txt");
 if(File.Exists(ledger))foreach(string k in File.ReadLines(ledger))done.Add(k);
 try{activity=ActivitySnapshot.Load(state);}catch(Exception ex){activity=new ActivitySnapshot();Log("Cannot load activity history: "+ex.Message);}
 activity.Items.RemoveAll(x=>x.Status!="Completed"&&!done.Contains(x.Key));
 foreach(var item in activity.Items.Where(x=>done.Contains(x.Key)&&x.Status!="Completed")){item.Status="Completed";item.Progress=100;item.Retry=default(DateTime);item.Error="Completion recorded in the ledger. Export location was not saved before shutdown.";}
 }
 void SaveActivity(string status,bool force){
 activity.Status=status;
 if(!force&&DateTime.UtcNow.Subtract(lastWrite).TotalSeconds<1)return;
 string temp=Path.Combine(state,"Activity.json.tmp"),path=Path.Combine(state,"Activity.json");
 try{
 activity.Updated=DateTime.UtcNow;
 var old=activity.Items.Where(x=>!pending.ContainsKey(x.Key)).OrderByDescending(x=>x.Updated).Skip(200).ToArray();foreach(var item in old)activity.Items.Remove(item);
 File.WriteAllText(temp,new System.Web.Script.Serialization.JavaScriptSerializer(){MaxJsonLength=16777216}.Serialize(activity));
 if(File.Exists(path))File.Replace(temp,path,null);else File.Move(temp,path);
 activityError="";lastWrite=DateTime.UtcNow;
 }catch(Exception ex){if(activityError!=ex.Message)Log("Cannot save activity: "+ex.Message);activityError=ex.Message;}
 }
 void Track(string key,string source,string status,int progress,string output,string error,DateTime retry,int attempts){
 var item=activity.Items.FirstOrDefault(x=>String.Equals(x.Key,key,StringComparison.OrdinalIgnoreCase));
 if(item==null){item=new ActivityItem(){Key=key,Source=source};activity.Items.Add(item);}
 bool changed=item.Status!=status;item.Status=status;item.Progress=progress;item.Output=output;item.Error=error;item.Retry=retry;item.Attempts=attempts;item.Updated=DateTime.UtcNow;
 SaveActivity(quit?"Stopping after current clip":paused?"Paused after current clip":"Watching for new clips",changed);
 }
 static string Key(FileInfo f){return f.FullName+"|"+f.Length+"|"+f.LastWriteTimeUtc.Ticks;}
 void Mark(string k){File.AppendAllText(ledger,k+Environment.NewLine);done.Add(k);}
 public void Log(string msg){try{File.AppendAllText(Path.Combine(state,"Activity.txt"),DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")+"  "+msg+Environment.NewLine);}catch{}}
 FileInfo[] Clips(){
 if(!Directory.Exists(sourceDir))throw new IOException("Clips folder unavailable. Reconnect the drive or open Vertical Studio Settings to choose the recordings folder.");
 var dirs=new DirectoryInfo(sourceDir).GetDirectories().Where(x=>(GameLayout(x.Name)>=0||LayoutLibrary.Match(x.Name,customRules)!=null)&&(x.Attributes&FileAttributes.ReparsePoint)==0);
 return dirs.SelectMany(x=>x.GetFiles("*",SearchOption.AllDirectories)).Concat(new DirectoryInfo(sourceDir).GetFiles())
 .Where(x=>new[]{".mp4",".mov",".mkv",".webm"}.Contains(x.Extension.ToLowerInvariant())&&(GameLayout(x.FullName)>=0||LayoutLibrary.Match(x.FullName,customRules)!=null))
 .OrderBy(x=>x.LastWriteTimeUtc).ToArray();
 }
 public void Seed(){
 if(!File.Exists(ledger)){
 var keys=Clips().Select(Key).ToArray();
 File.WriteAllLines(ledger,keys);done.UnionWith(keys);Log("Watching "+sourceDir+" | Existing clips ignored: "+keys.Length);
 }
 string gamesFile=Path.Combine(state,"CustomGamesSeeded.txt");
 var seeded=new System.Collections.Generic.HashSet<string>(File.Exists(gamesFile)?File.ReadAllLines(gamesFile):new string[0]);
 foreach(var rule in customRules.Where(r=>GameLayout(r.Game)<0&&!seeded.Contains(LayoutLibrary.Key(r.Game)))){
 foreach(var clip in Clips().Where(f=>LayoutLibrary.Match(f.FullName,new System.Collections.Generic.List<GameRule>{rule})!=null)){string key=Key(clip);if(!done.Contains(key))Mark(key);}
 File.AppendAllText(gamesFile,LayoutLibrary.Key(rule.Game)+Environment.NewLine);seeded.Add(LayoutLibrary.Key(rule.Game));Log("Enabled custom game "+rule.Game+". Existing recordings ignored.");
 }
 }
 public void Scan(){
 if(quit||paused)return;
 waitStatus="";
 var clips=Clips();
 var seen=new System.Collections.Generic.HashSet<string>(StringComparer.OrdinalIgnoreCase);
 foreach(var f in clips){
 string k=Key(f);seen.Add(k);
 if(done.Contains(k)||f.Length==0)continue;
 if(!pending.ContainsKey(k)){pending[k]=new Pending{ready=DateTime.UtcNow.AddSeconds(8)};Track(k,f.FullName,"Waiting",0,"","Waiting for the recording to finish.",default(DateTime),0);}
 }
 foreach(string stale in pending.Keys.Where(k=>!seen.Contains(k)).ToArray()){pending.Remove(stale);activity.Items.RemoveAll(x=>x.Key==stale);}
 SaveActivity(paused?"Paused":"Watching for new clips",true);
 string waiting=GameWait();if(waiting.Length>0){WaitForGames(clips,waiting);return;}
 foreach(var f in clips){
 if(quit||paused)return;
 string k=Key(f);Pending item;
 if(!pending.TryGetValue(k,out item)||done.Contains(k))continue;
 if(item.ready>DateTime.UtcNow){Track(k,f.FullName,item.attempts>0?"Failed":"Waiting",0,"",item.attempts>0?item.retryError:"Waiting for the recording to finish.",item.attempts>0?item.ready:default(DateTime),item.attempts);continue;}
 waiting=GameWait();if(waiting.Length>0){WaitForGames(clips,waiting);return;}
 string path=f.FullName;int n=GameLayout(path);
 AutoRenderGuard renderGuard=null;
 try{
 using(renderGuard=new AutoRenderGuard(GameWait)){
 Track(k,path,"Exporting",0,"","",default(DateTime),item.attempts+1);
 using(var hold=new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.Read)){
 if(Key(new FileInfo(path))!=k)continue;
 Directory.CreateDirectory(destination);
 double len=BatchDuration(path);
 var rule=LayoutLibrary.Match(path,customRules);var layout=rule==null?null:LayoutLibrary.Load(rule.PresetId);
 string display=rule==null?labels[n]:rule.Game+" / "+layout.Name;
 string output=rule==null?OutputName(destination,path,n):LayoutLibrary.Output(destination,path,layout,rule.Game);
 Log("Started "+f.Name+" | "+display);
 Action<int> progress=p=>{Track(k,path,"Exporting",p,"","",default(DateTime),item.attempts+1);report(display+"  "+p+"%","");};
 if(layout==null)Render(path,n,Read(n),0,len,output,false,true,progress);else RenderLayout(path,layout,0,len,output,false,true,progress);
 Mark(k);pending.Remove(k);
 Track(k,path,"Completed",100,output,"",default(DateTime),item.attempts+1);
 Log("Saved "+output);report("Saved",Path.GetFileName(output));
 }
 }
 }catch(Exception ex){
 if(renderGuard!=null&&renderGuard.Reason.Length>0){WaitForGames(clips,renderGuard.Reason);return;}
 item.attempts++;
 item.ready=DateTime.UtcNow.AddSeconds(Math.Min(900,10*Math.Pow(2,Math.Min(item.attempts-1,7))));
 item.retryError="Automatic retry scheduled. "+ex.Message;
 Track(k,path,"Failed",0,"",item.retryError,item.ready,item.attempts);
 if(item.attempts==1||item.attempts==4||item.attempts%12==0)Log("Will retry "+f.Name+" | "+ex.Message);
 if(item.attempts==4)report("Retrying later",f.Name);
 }
 }
 }
 public void Loop(){
 Log("Auto export started");
 while(!quit){
 try{Scan();string status=paused?"Paused":waitStatus.Length>0?waitStatus:pending.Count==0?"Watching for new clips":"Waiting for clips to finish or retry";SaveActivity(status,true);report(status+(pending.Count>0?" / "+pending.Count+" queued":""),"");}
 catch(Exception ex){Log(ex.Message);SaveActivity("Check clips folder: "+ex.Message,true);report("Check the clips folder","");System.Threading.Thread.Sleep(15000);}
 System.Threading.Thread.Sleep(2500);
 }
 SaveActivity("Auto Export stopped",true);
 }
 }
 static AppHost currentApp;
 static string watcherMutexName=@"Local\heyjesseVerticalStudioAutoExport",applicationMutexName=@"Local\heyjesseVerticalStudioApplication";
 class AppHost:ApplicationContext {
 readonly NotifyIcon icon=new NotifyIcon();readonly Control dispatch=new Control();readonly Timer signals=new Timer{Interval=200};
 readonly System.Threading.EventWaitHandle activate,publish,settings,shutdown;
 readonly ToolStripMenuItem header=new ToolStripMenuItem("Starting Vertical Studio"),pause=new ToolStripMenuItem("Pause Auto Export");
 readonly string startup=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Startup),"Vertical Studio - Auto Export.lnk");
 LayoutDesigner editor;AutoQueue worker;Task workerTask;System.Threading.Mutex workerMutex;bool ownsWorkerMutex,quitting,configuring,closingForms;ActivityWindow activityWindow;
 public AppHost(bool background,bool startWorker){
 currentApp=this;var handle=dispatch.Handle;
 activate=Signal("Activate");publish=Signal("Publish");settings=Signal("Settings");shutdown=Signal("Shutdown");
 var menu=new ContextMenuStrip();header.Enabled=false;menu.Items.Add(header);menu.Items.Add("Open Vertical Studio",null,(o,e)=>ShowEditor());
 menu.Items.Add("Open Valorant videos",null,(o,e)=>OpenExports(0));menu.Items.Add("Open Rocket League videos",null,(o,e)=>OpenExports(1));icon.BalloonTipClicked+=(o,e)=>OpenExports(-1);
 menu.Items.Add("Auto Export activity",null,(o,e)=>{try{if(activityWindow==null||activityWindow.IsDisposed){activityWindow=new ActivityWindow(FolderSettings.Load().StateFolder());activityWindow.Show();}else activityWindow.Activate();}catch(Exception ex){Status(ex.Message);}});
 pause.Click+=(o,e)=>ToggleWorker();menu.Items.Add(pause);
 var startupItem=new ToolStripMenuItem("Start when I sign in"){Checked=File.Exists(startup)};
 startupItem.Click+=(o,e)=>{try{if(File.Exists(startup))File.Delete(startup);else WriteStartupShortcut();startupItem.Checked=File.Exists(startup);}catch(Exception ex){MessageBox.Show(ex.Message,"Startup setting");}};menu.Items.Add(startupItem);
 menu.Items.Add("Exit Vertical Studio",null,async(o,e)=>await Quit(false));icon.Icon=StudioIcon(SystemInformation.SmallIconSize);icon.Text="Vertical Studio";icon.ContextMenuStrip=menu;icon.DoubleClick+=(o,e)=>ShowEditor();icon.Visible=true;
 signals.Tick+=async(o,e)=>{if(shutdown.WaitOne(0)){await Quit(false);return;}if(quitting||configuring)return;if(activate.WaitOne(0))ShowEditor();if(publish.WaitOne(0)){ShowEditor();OpenPublisher();}if(settings.WaitOne(0)){ShowEditor();if(editor.Enabled&&!editor.IsWorking)await Configure(editor,()=>EditFolders(editor));else Status("Close the open tool before changing Settings.");}};signals.Start();
 if(startWorker)StartWorker();else Status("Auto Export is stopped");if(!background)ShowEditor();
 }
 System.Threading.EventWaitHandle Signal(string name){return new System.Threading.EventWaitHandle(false,System.Threading.EventResetMode.AutoReset,applicationMutexName+name);}
 void OpenExports(int game){try{string folder=FolderSettings.Load().Exports;Process.Start("explorer.exe",Q(game<0?folder:GameFolder(folder,game)));}catch(Exception ex){Status(ex.Message);}}
 void WriteStartupShortcut(){
 object shell=null,link=null;try{shell=Activator.CreateInstance(Type.GetTypeFromProgID("WScript.Shell"));link=shell.GetType().InvokeMember("CreateShortcut",System.Reflection.BindingFlags.InvokeMethod,null,shell,new object[]{startup});foreach(var entry in new[]{new[]{"TargetPath",Path.Combine(home,"VerticalStudio.exe")},new[]{"Arguments","--background"},new[]{"WorkingDirectory",home}})link.GetType().InvokeMember(entry[0],System.Reflection.BindingFlags.SetProperty,null,link,new object[]{entry[1]});link.GetType().InvokeMember("Save",System.Reflection.BindingFlags.InvokeMethod,null,link,null);}finally{if(link!=null)System.Runtime.InteropServices.Marshal.ReleaseComObject(link);if(shell!=null)System.Runtime.InteropServices.Marshal.ReleaseComObject(shell);}
 }
 void Status(string text){header.Text=text;icon.Text=("Vertical Studio - "+text).Substring(0,Math.Min(63,18+text.Length));pause.Text=worker==null?"Start Auto Export":worker.paused?"Resume Auto Export":"Pause Auto Export";if(editor!=null&&!editor.IsDisposed)editor.AppStatus(text,pause.Text);}
 public void ShowEditor(){if(quitting)return;if(editor==null||editor.IsDisposed){editor=CreateWorkspace();editor.Navigate("Home");editor.ConnectApp(HideEditor,ToggleWorker);editor.FormClosing+=(o,e)=>{if(closingForms||e.Cancel)return;e.Cancel=true;dispatch.BeginInvoke(new Action(async()=>await Quit(true)));};}editor.Show();if(editor.WindowState==FormWindowState.Minimized)editor.WindowState=FormWindowState.Normal;editor.Activate();Status(header.Text);}
 void HideEditor(){if(editor!=null&&!editor.IsDisposed){editor.StopPreview();editor.Hide();}}
 void OpenPublisher(){if(editor==null||!editor.Enabled)return;editor.Navigate("Publishing");}
 bool highlightSuspended,highlightResume,highlightPaused;
 public async Task SuspendForHighlights(){if(highlightSuspended)return;highlightResume=worker!=null;highlightPaused=worker!=null&&worker.paused;highlightSuspended=true;configuring=true;try{Status("Finishing Auto Export before highlight review...");await StopWorker();Status("Auto Export paused while reviewing highlights");}finally{configuring=false;}}
 public void ResumeAfterHighlights(){if(!highlightSuspended)return;highlightSuspended=false;if(highlightResume){StartWorker();if(worker!=null)worker.paused=highlightPaused;}Status(worker==null?"Auto Export is stopped":highlightPaused?"Paused":"Watching for new clips");}
 void StartWorker(){
 if(worker!=null||quitting)return;try{
 workerMutex=new System.Threading.Mutex(false,watcherMutexName);bool held;try{held=workerMutex.WaitOne(0);}catch(System.Threading.AbandonedMutexException){held=true;}if(!held){workerMutex.Dispose();workerMutex=null;Status("Another Auto Export is running. Close the old watcher, then choose Start Auto Export.");return;}
 ownsWorkerMutex=true;EnsureTools();var config=FolderSettings.Load();config.Validate();worker=new AutoQueue(config.Clips,config.Exports,config.StateFolder());worker.Seed();worker.report=(s,d)=>{if(!dispatch.IsDisposed)dispatch.BeginInvoke(new Action(()=>{if(!quitting&&!configuring){Status(s);if(d.Length>0)icon.ShowBalloonTip(4000,s,d,ToolTipIcon.Info);}}));};var active=worker;workerTask=Task.Run(()=>active.Loop());Status("Watching for new clips");
 }catch(Exception ex){worker=null;ReleaseWorkerMutex();Status("Auto Export stopped. Check Settings. "+ex.Message);}
 }
 void ReleaseWorkerMutex(){if(workerMutex!=null){if(ownsWorkerMutex)workerMutex.ReleaseMutex();ownsWorkerMutex=false;workerMutex.Dispose();workerMutex=null;}}
 async Task StopWorker(){if(worker!=null){worker.quit=true;try{await workerTask;}finally{worker=null;workerTask=null;ReleaseWorkerMutex();}}}
 void ToggleWorker(){if(quitting||configuring)return;if(highlightSuspended){Status("Leave Highlights to resume Auto Export");return;}if(worker==null)StartWorker();else{worker.paused=!worker.paused;pause.Text=worker.paused?"Resume Auto Export":"Pause Auto Export";Status(worker.paused?"Pausing after current clip":"Watching for new clips");}}
 public async Task Configure(Form owner,Action action){
 if(quitting||configuring)return;configuring=true;bool resume=worker!=null,wasPaused=worker!=null&&worker.paused;
 try{owner.Enabled=false;Status("Finishing Auto Export before changing settings...");await StopWorker();owner.Enabled=true;action();}catch(Exception ex){MessageBox.Show(owner,ex.Message,"Settings");}finally{owner.Enabled=true;configuring=false;if(resume){StartWorker();if(worker!=null)worker.paused=wasPaused;}Status(highlightSuspended?"Auto Export paused while reviewing highlights":worker==null?"Auto Export is stopped":wasPaused?"Paused":"Watching for new clips");}
 }
 public async Task<bool> Quit(bool editorApproved){
 if(quitting||configuring)return false;if(editor!=null&&!editor.IsDisposed&&(editor.IsWorking||(!editorApproved&&!editor.CanExitApp()))){Status("Finish editing or exporting before exiting.");return false;}
 // Each tool can veto close (busy publication, sign-in or an unfinished TikTok upload).
 foreach(Form window in Application.OpenForms.Cast<Form>().Reverse().ToArray()){if(window==editor)continue;window.Close();if(!window.IsDisposed){Status("Finish or close the open tool before exiting.");return false;}}
 quitting=true;closingForms=true;if(editor!=null&&!editor.IsDisposed){editor.AppClosing=true;editor.Close();}
 Status("Finishing current automatic export, then exiting...");await StopWorker();signals.Stop();icon.Visible=false;icon.Dispose();dispatch.Dispose();activate.Dispose();publish.Dispose();settings.Dispose();shutdown.Dispose();signals.Dispose();currentApp=null;ExitThread();return true;
 }
 }
 static bool SendAppSignal(string name){try{using(var signal=System.Threading.EventWaitHandle.OpenExisting(applicationMutexName+name))return signal.Set();}catch(System.Threading.WaitHandleCannotBeOpenedException){return false;}}
 static string[] names={"MASTER - VALORANT - SQUARE","MASTER - ROCKET LEAGUE - 4x5"};
 static string Q(string s){return "\""+s+"\"";}
 static int[] Default(int n){return n==0?new[]{178,46,10,1320,92,592,200,490,831,314,1}:new[]{222,19,7,1576,778,228,228,256,540,1420,0};}
 static string Preset(int n){return Path.Combine(home,n==0?"Valorant":"Rocket League",names[n]+".txt");}
 static int[] Read(int n){return File.Exists(Preset(n))?File.ReadAllLines(Preset(n)).Select(l=>int.Parse(l.Split('=')[1])).ToArray():Default(n);}
 static Process Run(string exe,string args){
 EnsureTools();var p=new Process();p.StartInfo=new ProcessStartInfo(exe=="ffmpeg7"?VideoTool():Path.Combine(bin,exe+".exe"),args){UseShellExecute=false,CreateNoWindow=true,RedirectStandardOutput=true,RedirectStandardError=true};try{if(autoRenderGuard==null)p.Start();else autoRenderGuard.Start(p);return p;}catch{p.Dispose();throw;}}
 static string Probe(string f,string what){
 using(var p=Run("ffprobe","-v error "+what+" -of csv=p=0 "+Q(f))){string a=p.StandardOutput.ReadToEnd().Trim();p.WaitForExit();if(p.ExitCode!=0)throw new Exception("Cannot open video. "+p.StandardError.ReadToEnd());return a;}}
 static string Input(string f,double start,double duration){return "-hide_banner -nostdin -loglevel error -ss "+start.ToString("0.###",CultureInfo.InvariantCulture)+(duration>0?" -t "+duration.ToString("0.###",CultureInfo.InvariantCulture):"")+" -i "+Q(f)+" ";}
 static bool Accent(byte[] a,int k){int r=a[k],g=a[k+1],b=a[k+2];return (r>162&&r-g>65&&Math.Abs(g-b)<34)||(g>134&&g-r>45&&b-r>26&&Math.Abs(g-b)<56);}
 static bool FeedRow(byte[] pixels,int row){
 int count=0,edge=0,detail=0;
 for(int x=1;x<145;x++){int hits=0;for(int y=2;y<=7;y++)if(Accent(pixels,3*((row*10+y)*148+x)))hits++;if(hits>=3){if(x>=142)edge++;if(x<120)count++;}}
 // A flat accent bar is not a kill entry. Require bright neutral text/icon detail too.
 for(int y=2;y<=7;y++)for(int x=1;x<145;x++){int offset=3*((row*10+y)*148+x),r=pixels[offset],g=pixels[offset+1],b=pixels[offset+2];if(Math.Min(r,Math.Min(g,b))>170&&Math.Max(r,Math.Max(g,b))-Math.Min(r,Math.Min(g,b))<50)detail++;}
 return count>=12&&(edge>0||count>=36)&&detail>=6;
 }
 static void Feed(string input,string crop,string path,bool still,Action<int> progress,double length,int[] layout,int outputHeight=0,string target="feed"){
 using(var p=Run("ffmpeg7",input+"-vf "+Q(crop+",scale=148:50:flags=area,format=rgb24")+(still?" -frames:v 1":"")+" -an -f rawvideo pipe:1"))
 using(var stream=new BinaryReader(p.StandardOutput.BaseStream))
 using(var commands=new StreamWriter(path+".cmds",false,new UTF8Encoding(false))) using(var output=File.Create(path)){int last=-1;
 var err=p.StandardError.ReadToEndAsync();int frame=0;while(true){
 var a=stream.ReadBytes(22200);if(a.Length==0)break;if(a.Length!=22200)throw new Exception("Incomplete HUD frame");
 var mask=new byte[7400];int rows=0;
 for(int row=0;row<5;row++){
 if(!FeedRow(a,row)){if(layout==null)break;}else rows=row+1;
 int left=0,fade=layout==null?40:8;for(int y=0;y<10;y++)for(int x=left;x<146;x++)
 mask[(10*row+y)*148+x]=(byte)Math.Min(y==0||y==9?155:255,Math.Min((x-left)*fade,(146-x)*120));
 }
 if(layout!=null)Array.Clear(mask,1480*rows,1480*(5-rows));if(layout!=null&&last!=rows){int height=outputHeight>0?outputHeight:2*(int)Math.Round(layout[7]*layout[6]/(2.0*layout[5]));int top=layout[9]+height/2-(int)Math.Round(height*Math.Max(rows,1)/5.0);commands.WriteLine((frame/60.0).ToString("0.000000",CultureInfo.InvariantCulture)+" overlay@"+target+" y "+top+";");last=rows;}output.Write(mask,0,7400);if(++frame%30==0)progress((int)Math.Min(28,frame*28/(60*length)));
 }p.WaitForExit();if(frame==0||p.ExitCode!=0)throw new Exception("Feed scan failed. "+err.Result);
 }}
 // New built-in Rocket League exports use the same layout as the visual editor.
 static string Render(string f,int n,int[] a,double start,double duration,string dest,bool still,bool gpu,Action<int> progress){
 return n==1?RenderLayout(f,LayoutLibrary.FromLegacy(n,a),start,duration,dest,still,gpu,progress):RenderLegacy(f,n,a,start,duration,dest,still,gpu,progress);
 }
 // Projects retain their saved no-boost layout; selecting the current built-in opts into boost.
 static string RenderSavedBuiltIn(string f,int n,int[] a,CanvasPreset layout,double start,double duration,string dest,bool still,bool gpu,Action<int> progress){
 return n==1&&!layout.Elements.Any(e=>e.Name=="Rocket League boost meter")?RenderLegacy(f,n,a,start,duration,dest,still,gpu,progress):Render(f,n,a,start,duration,dest,still,gpu,progress);
 }
 static string RenderLegacy(string f,int n,int[] a,double start,double duration,string dest,bool still,bool gpu,Action<int> progress){
 bool val=n==0,auto=val&&a[10]>0;
 if(a[3]+a[5]>1920||a[4]+a[6]>1080)throw new Exception("Crop exceeds the 1920 x 1080 reference.");

 string input=Input(f,start,still?0:duration),norm="fps=60:start_time=0,scale=1920:1080:flags=lanczos,setsar=1",crop="crop="+a[5]+":"+a[6]+":"+a[3]+":"+a[4];
 string tmp=Path.Combine(Path.GetTempPath(),Guid.NewGuid()+".gray");
 try{
 if(auto){Feed(input,norm+","+crop,tmp,still,progress,duration,a);input+="-f rawvideo -pixel_format gray -video_size 148x50 -framerate 60 -i "+Q(tmp)+" ";}
 int w=a[0]==222?2400:a[0]==178?1920:2*(int)Math.Round(5.4*a[0]),h=2*(int)Math.Round(w*9.0/32),hw=a[7],hh=2*(int)Math.Round(hw*a[6]/(2.0*a[5]));
 if(a[8]*2<hw||(1080-a[8])*2<hw||a[9]*2<hh||(1920-a[9])*2<hh)throw new Exception("Move the HUD inside the frame.");
 string mask="[1:v]scale="+hw+":"+hh+":flags=bilinear,format=gray[alpha];";
string graph="[0:v]"+norm+",split=3[b][m][u];[b]crop=608:1080,scale=270:480,gblur=sigma="+(a[1]*.22).ToString("0.0",CultureInfo.InvariantCulture)+":steps=3,eq=saturation=0.8:contrast="+(1-a[2]/100.0).ToString("0.00",CultureInfo.InvariantCulture)+":brightness="+(-a[2]/200.0).ToString("0.000",CultureInfo.InvariantCulture)+",scale=1080:1920,setsar=1[bg];[m]scale="+w+":"+h+",setsar=1[main];[bg][main]overlay=(W-w)/2:(H-h)/2[base];[u]"+crop+",scale="+hw+":"+hh+":flags=lanczos,setsar=1[hud];";
 if(!val){graph=graph.Substring(0,graph.IndexOf("[base];")).Replace("split=3[b][m][u]","split=2[b][m]")+",format=yuv420p,setsar=1[out]";}else{if(auto)graph+=mask+"[hud][alpha]alphamerge[masked];";
 string place=auto?"sendcmd=f="+(tmp+".cmds").Replace("\\","/").Replace(":","\\\\:")+"[positioned];[positioned]":"[base]";graph+=(auto?"[base]":"")+place+"["+(val&&!auto?"hud":"masked")+"]"+(auto?"overlay@feed":"overlay")+"="+(a[8]-hw/2)+":"+(a[9]-hh/2)+",format=yuv420p,setsar=1[out]";
 }string args=input+"-filter_complex "+Q(graph)+" -map [out] -progress pipe:1 ";
 string error="";
 foreach(string codec in still?new[]{"png"}:gpu?new[]{"h264_amf -quality quality -rc vbr_peak","h264_nvenc","h264_qsv","libx264 -preset veryfast"}:new[]{"libx264 -preset veryfast"}){
 string output=still?"-frames:v 1 -an -update 1 ":"-t "+duration.ToString("0.######",CultureInfo.InvariantCulture)+" -map 0:a:0? -af volume=-2dB,alimiter=limit=0.84:level=false:latency=1 -c:a aac -ar 48000 -b:a 256k -c:v "+codec+" -b:v 18000k -maxrate 20000k -bufsize 36000k -g 120 -colorspace bt709 -color_primaries bt709 -color_trc bt709 -color_range tv -movflags +faststart ";
 string scratch=Path.Combine(Path.GetDirectoryName(dest),Guid.NewGuid()+Path.GetExtension(dest));
 try{using(var p=Run("ffmpeg7",args+output+Q(scratch))){
 var err=p.StandardError.ReadToEndAsync();string line;while((line=p.StandardOutput.ReadLine())!=null){long t;if(line.StartsWith("out_time_us=")&&long.TryParse(line.Substring(12),out t))progress((int)Math.Max(0,Math.Min(99,(auto?28:0)+(auto?72:100)*t/(1000000.0*duration))));}
 p.WaitForExit();if(p.ExitCode==0&&File.Exists(scratch)&&new FileInfo(scratch).Length>0){CommitRender(scratch,dest);progress(100);return codec;}
 error=err.Result;if(File.Exists(scratch))File.Delete(scratch);
 }}finally{if(File.Exists(scratch))File.Delete(scratch);}}
 throw new Exception(error);
 }finally{if(File.Exists(tmp))File.Delete(tmp);if(File.Exists(tmp+".cmds"))File.Delete(tmp+".cmds");}
 }

 string file="",folder=FolderSettings.Load().Exports;double length;
 ComboBox choice=new ComboBox();PictureBox pic=new PictureBox();Panel panel=new Panel();Label status,source,info,where;ProgressBar bar=new ProgressBar();
 NumericUpDown[] nums=new NumericUpDown[13];CheckBox gpuBox=new CheckBox(),detect=new CheckBox();
 string[] keys={"Zoom %","Blur","Darkness %","Left","Top","Width","Height","HUD width","Centre X","Centre Y","Auto rows","In (sec)","Out (0 = end)"};
 T Put<T>(T c,int x,int y,int w,int h,string title="") where T:Control{c.SetBounds(x,y,w,h);if(title.Length>0)c.Text=title;panel.Controls.Add(c);return c;}
 Label L(string text,int x,int y,int w){return Put(new Label(){AutoEllipsis=true,TextAlign=ContentAlignment.MiddleLeft},x,y,w,25,text);}
 Button B(string text,int x,int y,int w,Action action,bool accent=false){
 var c=Put(new Button(){FlatStyle=FlatStyle.Flat,BackColor=accent?Color.FromArgb(99,235,203):Color.FromArgb(47,56,70),ForeColor=accent?Color.Black:Color.White},x,y,w,34,text);c.FlatAppearance.BorderSize=0;c.Click+=(o,e)=>{try{action();}catch(Exception ex){MessageBox.Show(ex.Message);}};return c;}
 void Field(int i,int x,int y,int max,int min=0){
 L(keys[i],x,y,103);nums[i]=Put(new NumericUpDown(){Minimum=min,Maximum=max,DecimalPlaces=i>=10?2:0,BackColor=Color.FromArgb(38,45,56),ForeColor=Color.White,BorderStyle=BorderStyle.FixedSingle},x+105,y,90,26);}
 int[] Values(){return nums.Take(10).Select(k=>(int)k.Value).Concat(new[]{detect.Checked?1:0}).ToArray();}
 Label simpleHint; void ApplyValues(int[] a){bool basic=choice.SelectedIndex==1;foreach(Control c in panel.Controls)if(c.Top>=240&&c.Top<435)c.Visible=!basic;simpleHint.Visible=basic;for(int i=0;i<10;i++)nums[i].Value=a[i];detect.Checked=a[10]==1;detect.Visible=choice.SelectedIndex==0;}
 void Save(){if(SelectedCustom!=null){OpenDesigner();return;}var path=Preset(choice.SelectedIndex);Directory.CreateDirectory(Path.GetDirectoryName(path));File.WriteAllLines(path,Values().Select((x,i)=>keys[i]+"="+x));status.Text="Preset saved locally.";}
 static int GameLayout(string path){
 string[] parts=path.Split('\\','/');
 for(int i=parts.Length-1;i>=0;i--){
 string key=System.Text.RegularExpressions.Regex.Replace(parts[i].ToLowerInvariant(),"[^a-z0-9]","");
 bool val=key.Contains("valorant"),rl=key.Contains("rocketleague");
 if(val!=rl)return val?0:1;
 }
 return -1;
 }
 void LoadLayout(){
 StopMainPlayback(true);string previewGame=SelectedCustom==null?(choice.SelectedIndex==0?"Valorant":"Rocket League"):SelectedCustom.Game;if(mainReferenceGame!=previewGame){mainReference="";mainReferenceLength=0;}UpdateMainTimeline();
 bool custom=SelectedCustom!=null;
 if(!custom){try{ApplyValues(Read(choice.SelectedIndex));}catch{ApplyValues(Default(choice.SelectedIndex));}}
 foreach(Control control in panel.Controls)if(control.Top>=140&&control.Top<435&&control!=gpuBox&&control!=mainPlaybackPanel)control.Visible=false;
 customSummary.Visible=true;customSummary.Height=140;mainPlaybackPanel.Visible=true;gpuBox.Top=400;savePresetButton.Text="Edit";resetPresetButton.Text="Reload";
 if(custom){var preset=SelectedCustom;customSummary.Text="SAVED LAYOUT   /   "+preset.Name+Environment.NewLine+Environment.NewLine+preset.Game+"   /   "+preset.Elements.Count+" elements"+Environment.NewLine+"Play or scrub below. Open a clip to trim/export."+Environment.NewLine+"Layout designer edits crops and named presets.";}
 else customSummary.Text="BUILT-IN PRESET   /   "+(choice.SelectedIndex==0?"Valorant":"Rocket League")+Environment.NewLine+Environment.NewLine+"Play or scrub the reference below."+Environment.NewLine+"Open a clip to preview, trim and export."+Environment.NewLine+"Layout designer edits crops and named presets.";
 }
 void OpenClip(string path){
 StopMainPlayback(true);
 string[] data=Probe(path,"-select_streams v:0 -show_entries stream=width,height,avg_frame_rate").Split(',');
 if(data.Length<3||Math.Abs(double.Parse(data[0])/double.Parse(data[1])-16.0/9)>.005)throw new Exception("Choose a 16:9 landscape recording.");
 string[] rate=data[2].Split('/');double fps=double.Parse(rate[0])/double.Parse(rate[1]);
 double len=double.Parse(Probe(path,"-show_entries format=duration"),CultureInfo.InvariantCulture);
 file=path;length=len;source.Text=Path.GetFileName(file);
 info.Text=data[0]+" x "+data[1]+"   /   "+fps.ToString("0.00")+" fps   /   "+length.ToString("0.00")+" s"+(fps<59.995?"   /   below 60 fps":"");
 nums[11].Value=nums[12].Value=0;int preset=GameLayout(path);
 if(preset>=0&&SelectedCustom==null){
 if(choice.SelectedIndex==preset)LoadLayout();else choice.SelectedIndex=preset;
 }
nums[10].Value=(decimal)Math.Min(len*.5,preset==1?21:64.5);if(len>65&&file.Contains("212524526"))nums[10].Value=64.5M;if(len>23&&file.Contains("193847685"))nums[10].Value=22.5M;if(len>11&&file.Contains("215711867"))nums[10].Value=10.4M;
 Go(true);}
 static string ReferenceClip(int game){
 string dir=Path.Combine(home,"Source Clips");if(!Directory.Exists(dir))return null;
 return Directory.GetFiles(dir,"*",SearchOption.AllDirectories)
 .Where(f=>new[]{".mp4",".mov",".mkv",".webm"}.Contains(Path.GetExtension(f).ToLowerInvariant())&&GameLayout(f)==game)
 .OrderBy(f=>f,StringComparer.OrdinalIgnoreCase).FirstOrDefault();
 }
 async Task ShowReference(){
 if(!panel.Enabled||file!="")return;
 StopMainPlayback(true);mainReference="";mainReferenceLength=0;double referenceDuration=0;int game=choice.SelectedIndex;int[] layout=Values();var custom=SelectedCustom==null?null:LayoutLibrary.Copy(SelectedCustom);
 panel.Enabled=false;AllowDrop=false;queue.Visible=false;bar.Value=0;
 if(pic.Image!=null){pic.Image.Dispose();pic.Image=null;}
 string preview=Path.Combine(Path.GetTempPath(),Guid.NewGuid()+".png");
 try{
 string sample=custom==null?ReferenceClip(game):CustomReferenceClip(custom.Game);
 if(sample==null){status.Text="No reference clip for this preset. Open a clip to preview it.";return;}
 status.Text="Building preset reference...";
 await Task.Run(()=>{
 double duration=BatchDuration(sample),frame=Math.Min(duration*.5,21);referenceDuration=duration;
 Action<int> progress=p=>BeginInvoke(new Action(()=>bar.Value=p));
 if(custom==null)Render(sample,game,layout,frame,duration-frame,preview,true,false,progress);else RenderLayout(sample,custom,frame,duration-frame,preview,true,false,progress);
 });
 using(var image=Image.FromFile(preview)){pic.Image=new Bitmap(image);}
 mainReference=sample;mainReferenceGame=custom==null?(game==0?"Valorant":"Rocket League"):custom.Game;mainReferenceLength=referenceDuration;nums[10].Value=(decimal)Math.Min(referenceDuration*.5,21);status.Text="Preset reference. Open a clip to edit and export your footage.";
 }catch(Exception ex){status.Text="Reference preview unavailable. "+ex.Message;}
 finally{if(File.Exists(preview))File.Delete(preview);panel.Enabled=true;AllowDrop=true;UpdateMainTimeline();}
 }
 async void Go(bool still){if(!panel.Enabled)return;StopMainPlayback(true);queue.Visible=false;
 if(file==""){if(still)await ShowReference();else status.Text="Open a clip to export your footage.";return;}
 double start=(double)nums[still?10:11].Value,end=nums[12].Value==0||still?length:(double)nums[12].Value;
 if(start>=end||end>length+.01){status.Text="Check the frame time or trim range against the clip length.";return;}
 panel.Enabled=false;AllowDrop=false;bar.Value=0;status.Text=still?"Building preview...":"Rendering   /   1080 x 1920   /   60 fps";
 string dest="";try{
 Directory.CreateDirectory(folder);int n=choice.SelectedIndex;int[] a=Values();bool gpu=gpuBox.Checked;var custom=SelectedCustom==null?null:LayoutLibrary.Copy(SelectedCustom);
 dest=still?Path.Combine(Path.GetTempPath(),Guid.NewGuid()+".png"):custom==null?OutputName(folder,file,n):LayoutLibrary.Output(folder,file,custom,custom.Game);
 Action<int> progress=x=>BeginInvoke(new Action(()=>bar.Value=x));
 string codec=await Task.Run(()=>custom==null?Render(file,n,a,start,end-start,dest,still,gpu,progress):RenderLayout(file,custom,start,end-start,dest,still,gpu,progress));
 if(still){using(var image=Image.FromFile(dest)){if(pic.Image!=null)pic.Image.Dispose();pic.Image=new Bitmap(image);}status.Text="Preview at "+start.ToString("0.00")+" s   /   Refresh after changing settings.";}
 else status.Text="Saved   /   "+Path.GetFileName(dest)+"   /   "+codec.Split(' ')[0];
 }catch(Exception ex){status.Text="Could not render.";MessageBox.Show(ex.Message);}
 finally{if(still&&File.Exists(dest))File.Delete(dest);panel.Enabled=true;AllowDrop=true;UpdateMainTimeline();}}

 Panel queue=new Panel();
 Label batchTitle=new Label(),detail=new Label();
 ListBox jobs=new ListBox();
 Button stopButton=new Button();
 bool stopping,running;
 string[] notes;
 void SetupBatch(){
 queue.Bounds=pic.Bounds;queue.BackColor=Color.FromArgb(27,34,45);
 Controls.Add(queue);queue.BringToFront();queue.Visible=false;
 batchTitle.SetBounds(14,12,335,32);batchTitle.ForeColor=Color.Aquamarine;
 jobs.SetBounds(12,54,336,393);jobs.BackColor=queue.BackColor;jobs.ForeColor=Color.WhiteSmoke;
 jobs.BorderStyle=BorderStyle.None;jobs.HorizontalScrollbar=true;jobs.IntegralHeight=false;
 detail.SetBounds(14,458,332,118);detail.AutoEllipsis=true;
 jobs.SelectedIndexChanged+=(o,e)=>{int j=jobs.SelectedIndex;if(j>=0&&j<notes.Length)detail.Text=notes[j];};
 stopButton.SetBounds(14,590,332,36);stopButton.BackColor=Color.FromArgb(47,56,70);stopButton.FlatStyle=FlatStyle.Flat;
 stopButton.Click+=(o,e)=>{if(!running){queue.Visible=false;return;}stopping=true;stopButton.Text="Finishing current clip...";stopButton.Enabled=false;};
 queue.Controls.AddRange(new Control[]{batchTitle,jobs,detail,stopButton});
 }
 void Job(int i,string path,string state,string note){
 notes[i]=note;
 jobs.Items[i]=state+"   /   "+Path.GetFileName(path);
 if(jobs.SelectedIndex==i)detail.Text=note;
 }
 static double BatchDuration(string path){
 if(!File.Exists(path)||!new[]{".mp4",".mov",".mkv",".webm"}.Contains(Path.GetExtension(path).ToLowerInvariant()))throw new Exception("Choose an MP4, MOV, MKV or WebM file.");
 string[] data=Probe(path,"-select_streams v:0 -show_entries stream=width,height").Split(',');
 if(data.Length<2||double.Parse(data[1])<=0||Math.Abs(double.Parse(data[0])/double.Parse(data[1])-16.0/9)>.005)throw new Exception("Expected 16:9 landscape footage.");
 double duration=double.Parse(Probe(path,"-show_entries format=duration"),CultureInfo.InvariantCulture);
 if(!(duration>0)||double.IsInfinity(duration))throw new Exception("Cannot determine clip duration.");
 return duration;
 }
 static string GameFolder(string parent,int n){
 string game=n==0?"Valorant":"Rocket League";
 string dir=Path.Combine(parent,game);
 Directory.CreateDirectory(dir);
 return dir;
 }
 static string OutputName(string dir,string input,int n){
 dir=GameFolder(dir,n);
 string stem=Path.Combine(dir,FriendlyName(input,n));string output=stem+".mp4";
 for(int j=2;File.Exists(output)||Directory.Exists(output);j++)output=stem+" ("+j+").mp4";
 return output;
 }
 void ImportFiles(string[] paths){
 if(!panel.Enabled||paths==null||paths.Length==0)return;
 if(paths.Length==1){OpenClip(paths[0]);return;}
 Batch(paths);
 }
 async void Batch(string[] paths){
 StopMainPlayback(true);
 int total=paths.Length,saved=0,skipped=0,i=0;
 string dir=folder;bool gpu=gpuBox.Checked;var custom=SelectedCustom==null?null:LayoutLibrary.Copy(SelectedCustom);
 running=true;stopping=false;panel.Enabled=false;AllowDrop=false;bar.Value=0;
 queue.Visible=true;queue.BringToFront();stopButton.Text="Stop after current clip";stopButton.Enabled=true;
 jobs.Items.Clear();notes=new string[total];detail.Text="";
 for(int k=0;k<total;k++){notes[k]=paths[k];jobs.Items.Add("Waiting   /   "+Path.GetFileName(paths[k]));}
 try{
 for(;i<total&&!stopping;i++){
 int row=i;string path=paths[row];int n=GameLayout(path);
 string layout=custom!=null?custom.Name:n>=0?labels[n]:"Unknown game";
 batchTitle.Text="BATCH EXPORT    /    "+(row+1)+" of "+total;
 jobs.SelectedIndex=row;
 try{
 if(n<0&&custom==null)throw new Exception("Game unknown. Select a saved custom layout, or include Valorant or Rocket League in the file or folder name.");
 Job(row,path,"Encoding",layout+Environment.NewLine+Path.GetFileName(path));
 status.Text="Checking "+Path.GetFileName(path);
 await Task.Run(()=>{
 double len=BatchDuration(path);
 Directory.CreateDirectory(dir);
 string dest=custom==null?OutputName(dir,path,n):LayoutLibrary.Output(dir,path,custom,custom.Game);
 Action<int> progress=p=>BeginInvoke(new Action(()=>{
 bar.Value=(int)((row*100.0+p)/total);
 status.Text=(row+1)+" of "+total+"   /   "+layout+"   /   "+p+"%";
 }));
 if(custom==null)Render(path,n,Read(n),0,len,dest,false,gpu,progress);else RenderLayout(path,custom,0,len,dest,false,gpu,progress);
 BeginInvoke(new Action(()=>Job(row,path,"Saved",layout+Environment.NewLine+Path.GetFileName(dest))));
 });
 saved++;
 }catch(Exception ex){skipped++;Job(row,path,"Skipped",Path.GetFileName(path)+Environment.NewLine+ex.Message);}
 bar.Value=(int)((row+1)*100.0/total);
 }
 }finally{
 int left=total-i;
 for(int k=i;k<total;k++)Job(k,paths[k],"Not started","Stopped before this clip.");
 running=false;stopButton.Enabled=true;stopButton.Text="Back to preview";
 batchTitle.Text=left>0?"BATCH STOPPED":"BATCH COMPLETE";
 status.Text=saved+" saved   /   "+skipped+" skipped"+(left>0?"   /   "+left+" not started":"")+"   /   Show files to view exports";
 panel.Enabled=true;AllowDrop=true;
 }}

 [System.Runtime.InteropServices.DllImport("user32.dll",SetLastError=true,CharSet=System.Runtime.InteropServices.CharSet.Unicode)]
 static extern IntPtr LoadImage(IntPtr instance,string name,uint kind,int w,int h,uint flags);
 [System.Runtime.InteropServices.DllImport("user32.dll")]
 static extern bool DestroyIcon(IntPtr icon);
 static Icon StudioIcon(Size size){
 IntPtr h=LoadImage(IntPtr.Zero,Path.Combine(home,"VerticalStudio.ico"),1,size.Width,size.Height,16);
 if(h!=IntPtr.Zero){
 try{return (Icon)Icon.FromHandle(h).Clone();}finally{DestroyIcon(h);}
 }
 return Icon.ExtractAssociatedIcon(typeof(Studio).Assembly.Location);
 }
 public Studio(){
 Icon=StudioIcon(SystemInformation.IconSize);
 Text="heyjesse   /   Vertical Studio";BackColor=Color.FromArgb(20,25,33);ForeColor=Color.WhiteSmoke;Font=new Font("Segoe UI",10);ClientSize=new Size(884,686);AutoScroll=true;StartPosition=FormStartPosition.CenterScreen;
 panel.SetBounds(0,0,490,620);Controls.Add(panel);
 pic.SetBounds(500,18,360,640);pic.SizeMode=PictureBoxSizeMode.Zoom;pic.BackColor=Color.Black;Controls.Add(pic);SetupBatch();
 status=L("Drop a 16:9 Medal clip to begin.",20,650,470);Controls.Add(status);bar.SetBounds(20,632,454,7);Controls.Add(bar);
 L("Drop clips here",20,12,160).ForeColor=Color.Aquamarine;B("Layout designer",180,6,134,OpenDesigner,true);B("Publish clips",324,6,150,()=>{EnsureTools();using(var window=new Publish(folder,VideoTool()))window.ShowDialog(this);},true);
 B("Open clips",20,47,110,()=>{using(var dialog=new OpenFileDialog(){Multiselect=true,Title="One clip previews. Two or more export in full automatically.",Filter="Video|*.mp4;*.mov;*.mkv;*.webm",InitialDirectory=FolderSettings.Load().Clips,RestoreDirectory=true})if(dialog.ShowDialog()==DialogResult.OK)ImportFiles(dialog.FileNames);},true);
 source=L("or drop a video anywhere",145,40,333);info=L("16:9 Medal footage",145,63,333);
 Put(choice,20,100,305,30);choice.DropDownStyle=ComboBoxStyle.DropDownList;choice.Items.AddRange(new[]{"Valorant - Square (178%)","Rocket League w/ Boost (222%)"});
 savePresetButton=B("Edit",335,96,65,OpenDesigner);resetPresetButton=B("Reload",405,96,68,()=>{if(SelectedCustom==null)LoadLayout();else RefreshPresetChoices(SelectedCustom.Id);GoStill();});
 L("GAMEPLAY   /   BACKGROUND",20,142,412).ForeColor=Color.Aquamarine;
 Field(0,20,174,260,100);Field(1,255,174,100);Field(2,20,207,80);
 Put(gpuBox,255,205,223,28,"GPU with CPU fallback");gpuBox.Checked=true;
 L("SOURCE CROP   /   1920 x 1080",20,241,450).ForeColor=Color.Aquamarine;
 Field(3,20,272,1918);Field(4,255,272,1078);Field(5,20,304,1920,8);Field(6,255,304,1080,8);
 L("OUTPUT HUD   /   1080 x 1920",20,338,450).ForeColor=Color.Aquamarine;
 Field(7,20,371,1080,20);Put(detect,255,369,220,28,"Hide empty feed rows");
 Field(8,20,404,1080);Field(9,255,404,1920);
 L("TRIM   /   PREVIEW",20,437,440).ForeColor=Color.Aquamarine;
 Field(11,20,467,99999);Field(12,255,467,99999);keys[10]="Frame (sec)";Field(10,20,500,99999);keys[10]="Auto rows";
 B("Refresh preview",255,497,196,GoStill);
 B("Settings",20,539,99,()=>{if(EditFolders(this)){where.Text=folder=FolderSettings.Load().Exports;status.Text="Folders saved. Restart Auto Export to use them.";}});where=L(folder,132,543,185);
 B("Auto Export activity",324,539,150,()=>{using(var window=new ActivityWindow(FolderSettings.Load().StateFolder()))window.ShowDialog(this);});
 B("Export MP4     /     1080p60",20,583,305,()=>Go(false),true);
 B("Show files",335,583,138,()=>{string target=queue.Visible?folder:SelectedCustom==null?GameFolder(folder,choice.SelectedIndex):Path.Combine(folder,SelectedCustom.Game);Directory.CreateDirectory(target);Process.Start("explorer.exe",Q(target));});
 simpleHint=L("222% gives a tall 4:5 view. Lower Zoom to see more of the field.",20,267,430);simpleHint.Height=70;simpleHint.ForeColor=Color.Aquamarine;choice.DropDownWidth=370;customSummary=L("",20,145,454);customSummary.Height=240;customSummary.TextAlign=ContentAlignment.TopLeft;customSummary.ForeColor=Color.Aquamarine;customSummary.Visible=false;choice.SelectedIndexChanged+=(o,e)=>{if(refreshingPresets)return;LoadLayout();status.Text="Refresh preview to see the selected layout.";};choice.SelectionChangeCommitted+=(o,e)=>{if(panel.Enabled&&Visible)BeginInvoke(new Action(GoStill));};choice.SelectedIndex=1;RefreshPresetChoices(null);choice.DropDown+=(o,e)=>RefreshPresetChoices(null);
 AllowDrop=true;DragEnter+=(o,e)=>{if(e.Data.GetDataPresent(DataFormats.FileDrop))e.Effect=DragDropEffects.Copy;};DragDrop+=(o,e)=>{try{ImportFiles((string[])e.Data.GetData(DataFormats.FileDrop));}catch(Exception ex){MessageBox.Show(ex.Message);}};
 SetupMainPlayback();
 FormClosing+=(o,e)=>{if(!panel.Enabled)e.Cancel=true;else StopMainPlayback(true);};FormClosed+=(o,e)=>{StopMainPlayback(true);mainPlaybackTimer.Dispose();};
 Shown+=async(o,e)=>{if(file=="")await ShowReference();};
 }
 void GoStill(){Go(true);}

 [STAThread] static int Main(string[] args){
 try{
 if(args.Length==1&&args[0]=="--shutdown")return SendAppSignal("Shutdown")?0:1;
 if(args.Length>=5)EnsureTools();
 if(args.Length>=5){int n=int.Parse(args[0]);if(n==4)n=0;else if(n==6)n=1;else if(n!=0&&n!=1)throw new ArgumentException("Choose Valorant or Rocket League.");int[] a=Read(n);if(args.Length>5)a[0]=int.Parse(args[5]);Console.WriteLine(Render(args[1],n,a,double.Parse(args[2],CultureInfo.InvariantCulture),double.Parse(args[3],CultureInfo.InvariantCulture),args[4],args[4].EndsWith(".png"),args.Length<7,x=>{}));return 0;}
 bool first;using(var instance=new System.Threading.Mutex(true,applicationMutexName,out first)){
 if(!first){if(!args.Contains("--background"))SendAppSignal(args.Contains("--settings")?"Settings":args.Contains("--publish")?"Publish":"Activate");return 0;}
 Application.EnableVisualStyles();if(!File.Exists(FolderSettings.FilePath)&&!args.Contains("--background")){if(!Welcome(null))return 0;}try{FolderSettings.Load();}catch{if(!EditFolders(null))return 1;}
 using(var app=new AppHost(args.Contains("--background"),true)){if(args.Contains("--settings"))SendAppSignal("Settings");if(args.Contains("--publish"))SendAppSignal("Publish");Application.Run(app);}GC.KeepAlive(instance);return 0;}
 }catch(Exception ex){if(args.Length>=5)Console.Error.WriteLine(ex);else MessageBox.Show(ex.Message);return 1;}}
}

partial class Studio {
 const string ToolVersion="9.1";
 const string ToolHash="b9bbbb3acece000cbeec994f856649354e52c773807841e78908374b24d658fd";
 static async Task InstallVideoTools(){
  string root=Path.Combine(home,"Tools"),destination=Path.Combine(root,"ffmpeg-"+ToolVersion);if(Directory.Exists(destination))throw new IOException("Managed tools already exist. Keep them or move that version out of Tools before repairing it.");
  Directory.CreateDirectory(root);string staging=Path.Combine(root,"download-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(staging);
  try{string archive=Path.Combine(staging,"tools.zip");System.Net.ServicePointManager.SecurityProtocol|=System.Net.SecurityProtocolType.Tls12;
   using(var client=new System.Net.WebClient())await client.DownloadFileTaskAsync(new Uri("https://github.com/GyanD/codexffmpeg/releases/download/"+ToolVersion+"/ffmpeg-"+ToolVersion+"-essentials_build.zip"),archive);
   await Task.Run(()=>InstallToolArchive(archive,staging,destination));
  }finally{try{Directory.Delete(staging,true);}catch{}}
 }
 static void InstallToolArchive(string archive,string staging,string destination){
  using(var stream=File.OpenRead(archive))using(var sha=System.Security.Cryptography.SHA256.Create())if(BitConverter.ToString(sha.ComputeHash(stream)).Replace("-","").ToLowerInvariant()!=ToolHash)throw new IOException("Tool download did not match the pinned checksum. Nothing installed.");
  string unpack=Path.Combine(staging,"unpacked");var zip=System.Reflection.Assembly.LoadFrom(Path.Combine(System.Runtime.InteropServices.RuntimeEnvironment.GetRuntimeDirectory(),"System.IO.Compression.FileSystem.dll")).GetType("System.IO.Compression.ZipFile",true);zip.GetMethod("ExtractToDirectory",new[]{typeof(string),typeof(string)}).Invoke(null,new object[]{archive,unpack});
  string package=Path.Combine(unpack,"ffmpeg-"+ToolVersion+"-essentials_build");foreach(string file in new[]{"bin/ffmpeg.exe","bin/ffprobe.exe","LICENSE"})if(!File.Exists(Path.Combine(package,file)))throw new IOException("Tool package is incomplete. Nothing installed.");
  Directory.Move(package,destination);
 }
 static string ComponentStatus(){string video;try{EnsureTools();video="Video tools: ready";}catch{video="Video tools: needed for previews and exports";}
  string web="TikTok browser: WebView2 runtime not detected (editing still works)";try{var core=System.Reflection.Assembly.LoadFrom(Path.Combine(home,"Microsoft.Web.WebView2.Core.dll")).GetType("Microsoft.Web.WebView2.Core.CoreWebView2Environment");var version=core.GetMethod("GetAvailableBrowserVersionString",new[]{typeof(string)}).Invoke(null,new object[]{null});if(version!=null)web="TikTok browser: WebView2 runtime ready";}catch{}
  return video+"\n"+web+"\nWindows 10/11 x64 and .NET Framework 4.8 required. Install in a writable folder.";
 }
 static bool Welcome(IWin32Window owner){
  var settings=FolderSettings.Load();using(var f=new Form{Text="Welcome to Vertical Studio",ClientSize=new Size(760,580),StartPosition=FormStartPosition.CenterParent,BackColor=Color.FromArgb(20,26,35),ForeColor=Color.White,Font=new Font("Segoe UI",10),FormBorderStyle=FormBorderStyle.FixedDialog,MaximizeBox=false,MinimizeBox=false}){
   L(f,"Turn recordings into vertical clips. Edit locally, then choose whether to publish.",20,18,710);
   L(f,"Recordings folder",20,64,690);var clips=new TextBox{Bounds=new Rectangle(20,90,600,28),Text=settings.Clips};f.Controls.Add(clips);
   L(f,"Saved videos folder (separate from recordings)",20,132,690);var exports=new TextBox{Bounds=new Rectangle(20,158,600,28),Text=settings.Exports};f.Controls.Add(exports);
   Action<TextBox> browse=box=>{using(var picker=new FolderBrowserDialog{SelectedPath=box.Text})if(picker.ShowDialog(f)==DialogResult.OK)box.Text=picker.SelectedPath;};B(f,"Browse",632,88,106,()=>browse(clips));B(f,"Browse",632,156,106,()=>browse(exports));
   L(f,"Pause Auto Export while these games are running:",20,201,710);var valorant=new CheckBox{Text="Valorant",Checked=settings.GameProcesses.IndexOf("VALORANT",StringComparison.OrdinalIgnoreCase)>=0,Bounds=new Rectangle(20,230,180,28)};var rocket=new CheckBox{Text="Rocket League",Checked=settings.GameProcesses.IndexOf("RocketLeague",StringComparison.OrdinalIgnoreCase)>=0,Bounds=new Rectangle(210,230,180,28)};f.Controls.Add(valorant);f.Controls.Add(rocket);
   var state=new Label{Bounds=new Rectangle(20,272,716,80),Text=ComponentStatus()};f.Controls.Add(state);bool working=false;
   var download=B(f,"Download video tools",20,364,224,()=>{});download.Click+=async(o,e)=>{if(working)return;working=true;f.Enabled=false;state.Text="Downloading verified FFmpeg 9.1 from Gyan's GitHub release (about 113 MB). Please wait...";try{await InstallVideoTools();state.Text=ComponentStatus();}catch(Exception ex){state.Text="Download failed: "+ex.Message;}finally{working=false;f.Enabled=true;}};
   B(f,"WebView2 help",256,364,180,()=>Process.Start("https://learn.microsoft.com/en-us/microsoft-edge/webview2/concepts/distribution"));
   B(f,"FFmpeg licensing",448,364,190,()=>Process.Start("https://ffmpeg.org/legal.html"));
   L(f,"The optional tool download needs internet; editing has no ongoing service cost.\nSocial platforms require their own accounts and setup. No accounts connect here.\nTry the original demo from Clips > Open demo. It contains no gameplay or personal footage.",20,411,710).Height=76;
   var done=B(f,"Save and open Studio",420,520,318,()=>{try{settings.Clips=FolderSettings.Absolute(clips.Text);settings.Exports=FolderSettings.Absolute(exports.Text);FolderSettings.CheckSeparate(settings.Clips,settings.Exports);var names=ParseGameProcesses(settings.GameProcesses).Where(n=>!n.StartsWith("VALORANT",StringComparison.OrdinalIgnoreCase)&&!n.Equals("RocketLeague",StringComparison.OrdinalIgnoreCase)).ToList();if(valorant.Checked){names.Add("VALORANT-Win64-Shipping");names.Add("VALORANT");}if(rocket.Checked)names.Add("RocketLeague");settings.GameProcesses=String.Join("; ",names);Directory.CreateDirectory(settings.Clips);settings.Save();f.DialogResult=DialogResult.OK;}catch(Exception ex){state.Text=ex.Message;}});
   var cancel=B(f,"Cancel",20,520,180,()=>f.DialogResult=DialogResult.Cancel);f.CancelButton=cancel;f.FormClosing+=(o,e)=>{if(working)e.Cancel=true;};return f.ShowDialog(owner)==DialogResult.OK;
  }
 }
 static string CreateDemo(){
  EnsureTools();string folder=Path.Combine(home,"Demo");Directory.CreateDirectory(folder);string path=Path.Combine(folder,"Original demo.mp4");if(File.Exists(path))return path;string temp=Path.Combine(folder,Guid.NewGuid().ToString("N")+".mp4");
  try{using(var p=Run("ffmpeg7","-nostdin -loglevel error -f lavfi -i testsrc2=size=1280x720:rate=30 -f lavfi -i sine=frequency=440:sample_rate=48000 -t 8 -c:v libx264 -preset ultrafast -pix_fmt yuv420p -c:a aac -movflags +faststart "+Q(temp))){var error=p.StandardError.ReadToEnd();p.WaitForExit();if(p.ExitCode!=0)throw new IOException("Could not create demo. "+error);}File.Move(temp,path);return path;}finally{if(File.Exists(temp))File.Delete(temp);}
 }
}
partial class Studio {
 static Label L(Control parent,string text,int x,int y,int width){var label=new Label{Text=text,Bounds=new Rectangle(x,y,width,28)};parent.Controls.Add(label);return label;}
 static Button B(Control parent,string text,int x,int y,int width,Action action){var button=new Button{Text=text,Bounds=new Rectangle(x,y,width,34),BackColor=Color.FromArgb(45,58,74),ForeColor=Color.White,FlatStyle=FlatStyle.Flat};button.Click+=(o,e)=>action();parent.Controls.Add(button);return button;}
}
