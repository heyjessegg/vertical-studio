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
 public string[] AutoExportGames=null;
 public bool AutoTrimValorant=false;
 public string[] RocketTrimEvents=new string[0];
 public bool ExportsGame(string game){return AutoExportGames==null||AutoExportGames.Any(name=>LayoutLibrary.Key(name)==LayoutLibrary.Key(game));}
 public void CheckAutoGames(){if(RocketTrimEvents==null)RocketTrimEvents=new string[0];if(RocketTrimEvents.Distinct().Count()!=RocketTrimEvents.Length||RocketTrimEvents.Any(x=>!new[]{"Goals","Saves","Assists"}.Contains(x)))throw new IOException("Choose Goals, Saves and/or Assists for Rocket League trimming.");if(AutoExportGames==null)return;if(AutoExportGames.Length>64)throw new IOException("Choose at most 64 Auto Export games.");foreach(string game in AutoExportGames)LayoutLibrary.CheckGame(game);if(AutoExportGames.Select(LayoutLibrary.Key).Distinct().Count()!=AutoExportGames.Length)throw new IOException("Each Auto Export game can only be selected once.");}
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
 if(value==null)throw new Exception("Empty settings.");value.Clips=Absolute(value.Clips);value.Exports=Absolute(value.Exports);CheckSeparate(value.Clips,value.Exports);ParseGameProcesses(value.GameProcesses);value.CheckAutoGames();return value;
 }catch(Exception ex){throw new IOException("Cannot read folder settings. Open Settings to choose your folders again. "+ex.Message);}
 }
 public void Validate(){
 Clips=Absolute(Clips);Exports=Absolute(Exports);CheckSeparate(Clips,Exports);ParseGameProcesses(GameProcesses);CheckAutoGames();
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
 using(var dialog=new Form(){Text="Vertical Studio settings",ClientSize=new Size(620,Math.Min(740,Screen.PrimaryScreen.WorkingArea.Height-80)),AutoScroll=true,StartPosition=FormStartPosition.CenterParent,FormBorderStyle=FormBorderStyle.FixedDialog,MaximizeBox=false,MinimizeBox=false,Font=new Font("Segoe UI",10),BackColor=Color.FromArgb(20,26,35),ForeColor=Color.WhiteSmoke}){
 var clips=new TextBox(){Text=settings.Clips,Left=18,Top=46,Width=480};
 var exports=new TextBox(){Text=settings.Exports,Left=18,Top=116,Width=480};
 dialog.Controls.Add(new Label(){Text="Clips folder",Left=18,Top=18,Width=400});
 dialog.Controls.Add(new Label(){Text="Export folder",Left=18,Top=88,Width=400});
 dialog.Controls.Add(clips);dialog.Controls.Add(exports);
 foreach(var box in new[]{clips,exports}){var target=box;var browse=new StudioButton(){Text="Browse",Left=510,Top=box.Top-2,Width=90};browse.Click+=(o,e)=>{using(var picker=new FolderBrowserDialog(){SelectedPath=target.Text})if(picker.ShowDialog(dialog)==DialogResult.OK)target.Text=picker.SelectedPath;};dialog.Controls.Add(browse);}
 dialog.Controls.Add(new Label(){Text="Applies to this app folder's editor, publisher and Auto Export. Existing videos stay where they are. On first use of a new clips folder, Auto Export ignores existing recordings.",Left=18,Top=154,Width=580,Height=62});
 dialog.Controls.Add(new Label{Text="Auto Export waits for these games to close (.exe names separated by ;)",Left=18,Top=221,Width=580,Height=24});
 var games=new TextBox{Text=settings.GameProcesses,Left=18,Top=249,Width=580,Height=48,Multiline=true,ScrollBars=ScrollBars.Vertical,AccessibleName="Game executable names"};dialog.Controls.Add(games);
 dialog.Controls.Add(new Label{Text="Use the game names from Task Manager > Details. Minimized games still count. Add other games here; avoid launchers such as Steam or Riot Client.",Left=18,Top=306,Width=580,Height=44});
 dialog.Controls.Add(new Label{Text="Auto Export games - only checked games export automatically",Left=18,Top=356,Width=580,Height=24});
 var exportGames=new CheckedListBox{Left=18,Top=384,Width=580,Height=108,CheckOnClick=true,AccessibleName="Auto Export games"};
 var knownGames=new[]{"Valorant","Rocket League"}.Concat(LayoutLibrary.Rules().Select(r=>r.Game)).Concat(settings.AutoExportGames??new string[0]).GroupBy(LayoutLibrary.Key).Select(g=>g.First()).ToArray();foreach(string game in knownGames)exportGames.Items.Add(game,settings.ExportsGame(game));dialog.Controls.Add(exportGames);
 dialog.Controls.Add(new Label{Text="Unchecked games are ignored, including clips already waiting. Check none to stop all automatic exports. Custom games need a preset assignment in Manage presets.",Left=18,Top=500,Width=580,Height=55});
 var autoTrim=new CheckBox{Text="Trim new Valorant clips: 5s before / 3s after kills (review before posting)",Checked=settings.AutoTrimValorant,Left=18,Top=552,Width=580,Height=32};dialog.Controls.Add(autoTrim);
 dialog.Controls.Add(new Label{Text="Rocket League auto-trim (5s before / 3s after). Uncheck all for full clips.",Left=18,Top=590,Width=580,Height=25});
 var rocketChoices=new System.Collections.Generic.List<CheckBox>();int rx=18;foreach(string kind in new[]{"Goals","Saves","Assists"}){var option=new CheckBox{Text=kind,Checked=settings.RocketTrimEvents.Contains(kind),Left=rx,Top=620,Width=170,Height=28};rx+=190;rocketChoices.Add(option);dialog.Controls.Add(option);}dialog.Controls.Add(new Label{Text="Requires visible English stat notifications and Windows English OCR. Review results.",Left=18,Top=657,Width=580,Height=28});
 var save=new StudioButton(){Text="Save",Left=402,Top=695,Width=94};
 var cancel=new StudioButton(){Text="Cancel",Left=506,Top=695,Width=94,DialogResult=DialogResult.Cancel};
 save.Click+=(o,e)=>{try{settings.RocketTrimEvents=rocketChoices.Where(x=>x.Checked).Select(x=>x.Text).ToArray();settings.AutoTrimValorant=autoTrim.Checked;settings.Clips=clips.Text;settings.Exports=exports.Text;settings.GameProcesses=games.Text;settings.AutoExportGames=exportGames.CheckedItems.Cast<string>().ToArray();settings.Save();dialog.DialogResult=DialogResult.OK;}catch(Exception ex){MessageBox.Show(dialog,ex.Message,"Check settings");}};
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
 readonly AutoRenderGuard parent;readonly object gate=new object();readonly Func<string> check;readonly System.Collections.Generic.List<Process> children=new System.Collections.Generic.List<Process>();readonly System.Threading.Timer timer;bool disposed;string reason="";
 public string Reason{get{lock(gate)return reason;}}
 public AutoRenderGuard(Func<string> test){check=test;parent=autoRenderGuard;autoRenderGuard=this;timer=new System.Threading.Timer(o=>{lock(gate){if(!disposed)Inspect();}},null,1000,1000);}
 void Inspect(){if(reason.Length==0)try{reason=check();}catch{reason="Waiting: cannot check running games.";}if(reason.Length>0)foreach(var child in children)try{if(!child.HasExited)child.Kill();}catch(InvalidOperationException){}catch(System.ComponentModel.Win32Exception){}}
 void Check(){Inspect();if(reason.Length>0)throw new OperationCanceledException(reason);}
 public void Start(Process child){lock(gate){Check();child.Start();children.Add(child);}}
 public void Commit(Action commit){lock(gate){Check();commit();}}
 public void Dispose(){lock(gate){disposed=true;timer.Dispose();children.Clear();}autoRenderGuard=parent;}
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
 BackColor=Color.FromArgb(20,26,35);ForeColor=Color.WhiteSmoke;grid.BackgroundColor=Color.FromArgb(28,35,47);grid.EnableHeadersVisualStyles=false;grid.ColumnHeadersDefaultCellStyle.BackColor=Color.FromArgb(45,58,74);grid.ColumnHeadersDefaultCellStyle.ForeColor=Color.WhiteSmoke;grid.DefaultCellStyle.BackColor=Color.FromArgb(28,35,47);grid.DefaultCellStyle.ForeColor=Color.WhiteSmoke;grid.DefaultCellStyle.SelectionBackColor=Color.FromArgb(39,91,85);grid.DefaultCellStyle.SelectionForeColor=Color.White;details.BackColor=Color.FromArgb(28,35,47);details.ForeColor=Color.WhiteSmoke;
 foreach(string name in new[]{"Clip","Status","Progress","Attempts","Next retry","Updated"})grid.Columns.Add(name,name);
 grid.Columns[0].FillWeight=230;grid.Columns[2].FillWeight=65;grid.Columns[3].FillWeight=65;
 var actions=new FlowLayoutPanel(){Dock=DockStyle.Bottom,Height=42,Padding=new Padding(6)};
 var open=new StudioButton(){Text="Show export",AutoSize=true};actions.Controls.Add(open);
 open.Click+=(o,e)=>{var item=Selected();if(item==null||item.Output.Length==0||!File.Exists(item.Output)){MessageBox.Show(this,"Select a completed clip whose export still exists.",Text);return;}Process.Start("explorer.exe","/select,"+Q(item.Output));};
 var log=new StudioButton(){Text="Open text log",AutoSize=true};actions.Controls.Add(log);
 log.Click+=(o,e)=>{string path=Path.Combine(state,"Activity.txt");if(File.Exists(path))Process.Start("notepad.exe",Q(path));else MessageBox.Show(this,"No text log yet.",Text);};
 Controls.Add(grid);Controls.Add(summary);Controls.Add(details);Controls.Add(actions);
 grid.SelectionChanged+=(o,e)=>ShowDetails();timer.Tick+=(o,e)=>RefreshActivity();Shown+=(o,e)=>{RefreshActivity();timer.Start();};FormClosed+=(o,e)=>timer.Dispose();
 }
 ActivityItem Selected(){return grid.SelectedRows.Count==0?null:grid.SelectedRows[0].Tag as ActivityItem;}
 void ShowDetails(){var item=Selected();details.Text=item==null?"Select a clip for its file location and failure details.":(item.Status=="Failed"?"This clip could not export. "+(item.Retry==default(DateTime)?"Check the details below.":"Auto Export will retry at "+item.Retry.ToLocalTime().ToString("g")+". You do not need to add it again.")+Environment.NewLine:"")+"Source: "+item.Source+Environment.NewLine+(item.Output.Length>0?"Export: "+item.Output+Environment.NewLine:"")+(item.Error.Length>0?item.Error: "Status: "+item.Status);}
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
 static Func<string,Action<int>,System.Collections.Generic.List<HighlightMoment>> autoHighlightScan=(path,progress)=>ScanHighlightCues(path,HighlightIdentity(path),HighlightBannerCrop(),true,1,5,3,System.Threading.CancellationToken.None,progress);
 class AutoQueue {
 readonly string sourceDir,destination,state,ledger;
 readonly System.Collections.Generic.List<GameRule> customRules;
 readonly FolderSettings autoSettings;
 bool ExportsClip(string path){var rule=LayoutLibrary.Match(path,customRules);int game=GameLayout(path);return autoSettings.ExportsGame(rule!=null?rule.Game:game==0?"Valorant":game==1?"Rocket League":"");}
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
 customRules=LayoutLibrary.Rules();autoSettings=FolderSettings.Load();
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
 if(!ExportsClip(f.FullName)){Mark(k);pending.Remove(k);activity.Items.RemoveAll(x=>x.Key==k&&x.Status!="Completed");continue;}
 if(!pending.ContainsKey(k)){pending[k]=new Pending{ready=DateTime.UtcNow.AddSeconds(8)};Track(k,f.FullName,"Waiting",0,"","Waiting for the recording to finish.",default(DateTime),0);}
 }
 foreach(string stale in pending.Keys.Where(k=>!seen.Contains(k)).ToArray()){pending.Remove(stale);activity.Items.RemoveAll(x=>x.Key==stale);}
 if(autoSettings.AutoExportGames!=null&&autoSettings.AutoExportGames.Length==0){SaveActivity("No games selected for Auto Export",true);report("No games selected for Auto Export","");return;}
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
 string trimNote="";var detected=new System.Collections.Generic.List<HighlightMoment>();
 if(LayoutLibrary.Key(rule==null?(n==0?"Valorant":"Rocket League"):rule.Game)==LayoutLibrary.Key("Rocket League")&&autoSettings.RocketTrimEvents.Length>0){
 var moments=ScanRocketEvents(path,autoSettings.RocketTrimEvents,p=>{Track(k,path,"Exporting",p/4,"","Scanning selected Rocket League notifications locally.",default(DateTime),item.attempts+1);});
 detected=moments;
 if(moments.Count>0){var sections=new System.Collections.Generic.List<ClipSection>();double position=0;foreach(var moment in moments){if(moment.Start>position)sections.Add(new ClipSection(position,moment.Start,false));sections.Add(new ClipSection(moment.Start,moment.End));position=moment.End;}if(position<len)sections.Add(new ClipSection(position,len,false));RenderCuts(path,HighlightIdentity(path),sections,len,0,len,layout??LayoutLibrary.FromLegacy(1,Read(1)),layout==null?1:-1,Read(1),output,true,p=>progress(25+p*3/4));trimNote="Automatically trimmed selected Rocket League events (5s before / 3s after). Review before posting.";}
 else{if(layout==null)Render(path,n,Read(n),0,len,output,false,true,progress);else RenderLayout(path,layout,0,len,output,false,true,progress);trimNote="No selected Rocket League events detected. Full clip preserved for review.";}
 }else if(autoSettings.AutoTrimValorant&&LayoutLibrary.Key(rule==null?(n==0?"Valorant":"Rocket League"):rule.Game)==LayoutLibrary.Key("Valorant")){
 report("Finding Valorant kill moments","");
 var moments=autoHighlightScan(path,p=>{Track(k,path,"Exporting",p/4,"","Scanning kill banners locally; review the result before posting.",default(DateTime),item.attempts+1);});
 detected=moments;
 if(moments.Count>0){foreach(var moment in moments)moment.Keep=true;output=ExportHighlights(path,HighlightIdentity(path),moments,layout,Read(0),destination,System.Threading.CancellationToken.None,p=>progress(25+p*3/4));trimNote="Automatically trimmed around potential kills (5s before / 3s after). Review before posting; detection can miss or misidentify events.";}
 else {trimNote="No kill moments detected. Full clip preserved for review.";if(layout==null)Render(path,n,Read(n),0,len,output,false,true,progress);else RenderLayout(path,layout,0,len,output,false,true,progress);}
 }else {if(layout==null)Render(path,n,Read(n),0,len,output,false,true,progress);else RenderLayout(path,layout,0,len,output,false,true,progress);}
 Mark(k);pending.Remove(k);
 try{ReviewInboxStore.Record(path,output,rule==null?(n==0?"Valorant":"Rocket League"):rule.Game,len,detected,trimNote);}catch(Exception ex){trimNote+=" Review details could not be saved: "+ex.Message;Log("Review metadata unavailable: "+ex.Message);}
 Track(k,path,"Completed",100,output,trimNote,default(DateTime),item.attempts+1);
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
 try{Scan();string status=paused?"Paused":autoSettings.AutoExportGames!=null&&autoSettings.AutoExportGames.Length==0?"No games selected for Auto Export":waitStatus.Length>0?waitStatus:pending.Count==0?"Watching for new clips":"Waiting for clips to finish or retry";SaveActivity(status,true);report(status+(pending.Count>0?" / "+pending.Count+" queued":""),"");}
 catch(Exception ex){Log(ex.Message);SaveActivity("Check clips folder: "+ex.Message,true);report("Check the clips folder","");System.Threading.Thread.Sleep(15000);}
 System.Threading.Thread.Sleep(2500);
 }
 SaveActivity("Auto Export stopped",true);
 }
 }
 static AppHost currentApp;
 static string watcherMutexName=@"Local\heyjesseVerticalStudioAutoExport",applicationMutexName=@"Local\heyjesseVerticalStudioApplication";
 class AppHost:ApplicationContext {
 public Action UpdateExitReady;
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
 Status("Finishing current automatic export, then exiting...");await StopWorker();if(UpdateExitReady!=null){try{UpdateExitReady();}catch(Exception ex){MessageBox.Show("The update could not be handed over. Nothing will be installed. Reopen the app and try again.\n"+ex.Message,"Update postponed");}}signals.Stop();icon.Visible=false;icon.Dispose();dispatch.Dispose();activate.Dispose();publish.Dispose();settings.Dispose();shutdown.Dispose();signals.Dispose();currentApp=null;ExitThread();return true;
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
 var c=Put(new StudioButton(){FlatStyle=FlatStyle.Flat,BackColor=accent?Color.FromArgb(99,235,203):Color.FromArgb(47,56,70),ForeColor=accent?Color.Black:Color.White},x,y,w,34,text);c.FlatAppearance.BorderSize=0;c.Click+=(o,e)=>{try{action();}catch(Exception ex){MessageBox.Show(ex.Message);}};return c;}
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
 Button stopButton=new StudioButton();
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
 if(args.Length==2&&args[0]=="--apply-update")return RunUpdateHelper(args[1]);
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
   var heading=L(f,"1 of 3 / Choose your folders",20,18,710);heading.Font=new Font("Segoe UI",18,FontStyle.Bold);heading.Height=45;
   var pages=new[]{new Panel(),new Panel(),new Panel()};foreach(var page in pages){page.SetBounds(20,78,718,360);f.Controls.Add(page);}
   L(pages[0],"Choose where recordings live and where finished videos will be saved.",0,0,710);
   L(pages[0],"Recordings folder",0,48,690);var clips=new TextBox{Bounds=new Rectangle(0,76,590,28),Text=settings.Clips,AccessibleName="Recordings folder"};pages[0].Controls.Add(clips);
   L(pages[0],"Saved videos folder (separate from recordings)",0,124,690);var exports=new TextBox{Bounds=new Rectangle(0,152,590,28),Text=settings.Exports,AccessibleName="Saved videos folder"};pages[0].Controls.Add(exports);
   Action<TextBox> browse=box=>{using(var picker=new FolderBrowserDialog{SelectedPath=box.Text})if(picker.ShowDialog(f)==DialogResult.OK)box.Text=picker.SelectedPath;};B(pages[0],"Browse",600,74,106,()=>browse(clips));B(pages[0],"Browse",600,150,106,()=>browse(exports));
   L(pages[0],"Your original recordings stay in place. Existing clips are not automatically exported when you first choose a new folder. You can still open them manually.",0,212,700).Height=80;
   L(pages[1],"Which games should export automatically?",0,0,700);
   var games=new CheckedListBox{Bounds=new Rectangle(0,38,700,126),CheckOnClick=true,AccessibleName="Auto Export games"};
   foreach(string game in new[]{"Valorant","Rocket League"}.Concat(LayoutLibrary.Rules().Select(r=>r.Game)).Concat(settings.AutoExportGames??new string[0]).GroupBy(LayoutLibrary.Key).Select(g=>g.First()))games.Items.Add(game,settings.ExportsGame(game));pages[1].Controls.Add(games);
   L(pages[1],"Choose none for manual editing only. Unchecked games are ignored, including waiting clips; enabling them later does not export those clips. Custom games need an assigned preset.",0,184,700).Height=76;
   L(pages[1],"Your FPS protection stays enabled: Auto Export waits for configured games to close. Change the game process list later in Settings. Auto Export never publishes online.",0,272,700).Height=76;
   var tools=L(pages[2],ComponentStatus(),0,0,700);tools.Height=110;bool working=false,ready=false;int step=0;
   var state=L(f,"",20,446,718);state.Height=62;state.ForeColor=Color.Aquamarine;
   var download=B(pages[2],"Download video tools",0,124,224,()=>{});download.Click+=async(o,e)=>{if(working)return;working=true;f.Enabled=false;state.Text="Downloading verified video tools (about 113 MB)...";try{await InstallVideoTools();tools.Text=ComponentStatus();state.Text="Video tools are ready. Choose Check setup.";}catch(Exception ex){state.Text="Download failed. Check your connection and retry. "+ex.Message;}finally{working=false;f.Enabled=true;}};
   B(pages[2],"WebView2 help",236,124,180,()=>Process.Start("https://learn.microsoft.com/en-us/microsoft-edge/webview2/concepts/distribution"));B(pages[2],"FFmpeg licensing",428,124,190,()=>Process.Start("https://ffmpeg.org/legal.html"));
   L(pages[2],"Video tools are needed to preview and export. WebView2 is only needed for TikTok Studio. No account is needed to edit. After setup, Home > Try the demo walks you through your first export.",0,186,700).Height=76;
   L(pages[2],"Closing the main window keeps Auto Export running in the tray. To fully quit, right-click its tray icon and choose Exit Vertical Studio.",0,280,700).Height=65;
   var back=B(f,"Back",220,520,120,()=>{});var next=B(f,"Next",420,520,318,()=>{});var cancel=B(f,"Cancel",20,520,180,()=>f.DialogResult=DialogResult.Cancel);f.CancelButton=cancel;
   Action show=()=>{for(int i=0;i<pages.Length;i++)pages[i].Visible=i==step;heading.Text=(step+1)+" of 3 / "+new[]{"Choose your folders","Choose Auto Export games","Check and finish"}[step];back.Enabled=step>0;next.Text=step<2?"Next":ready?"Save and open Studio":"Check setup";state.Text="";};
   back.Click+=(o,e)=>{if(step>0){step--;ready=false;show();}};
   next.Click+=(o,e)=>{try{
    if(step==0){settings.Clips=FolderSettings.Absolute(clips.Text);settings.Exports=FolderSettings.Absolute(exports.Text);settings.Validate();}
    if(step<2){step++;show();return;}
    settings.AutoExportGames=games.CheckedItems.Cast<string>().ToArray();settings.Validate();EnsureTools();
    if(!ready){ready=true;next.Text="Save and open Studio";state.Text="Ready to use. Your folders and video tools work. Auto Export: "+(settings.AutoExportGames.Length==0?"off (manual editing only)":String.Join(", ",settings.AutoExportGames))+". Nothing is saved until you finish.";return;}
    settings.Save();f.DialogResult=DialogResult.OK;
   }catch(Exception ex){ready=false;next.Text=step<2?"Next":"Check setup";state.Text="Setup needs attention: "+ex.Message;}};
   show();f.FormClosing+=(o,e)=>{if(working)e.Cancel=true;};return f.ShowDialog(owner)==DialogResult.OK;
  }
 }
 static string CreateDemo(){
  EnsureTools();string folder=Path.Combine(home,"Demo");Directory.CreateDirectory(folder);string path=Path.Combine(folder,"Original demo.mp4");if(File.Exists(path))return path;string temp=Path.Combine(folder,Guid.NewGuid().ToString("N")+".mp4");
  try{using(var p=Run("ffmpeg7","-nostdin -loglevel error -f lavfi -i testsrc2=size=1280x720:rate=30 -f lavfi -i sine=frequency=440:sample_rate=48000 -t 8 -c:v libx264 -preset ultrafast -pix_fmt yuv420p -c:a aac -movflags +faststart "+Q(temp))){var error=p.StandardError.ReadToEnd();p.WaitForExit();if(p.ExitCode!=0)throw new IOException("Could not create demo. "+error);}File.Move(temp,path);return path;}finally{if(File.Exists(temp))File.Delete(temp);}
 }
}
partial class Studio {
 // Only these bundled files may be replaced. User data is never enumerated.
 public static class Updates {
  public const string Version="0.1.0-preview.12",Repository="https://github.com/heyjessegg/vertical-studio",ArchiveName="Vertical-Studio-Windows-x64.zip";
  public static readonly string[] Files={"VerticalStudio.exe","VerticalStudio.ico","Share Clips.html","Microsoft.Web.WebView2.Core.dll","Microsoft.Web.WebView2.WinForms.dll","WebView2Loader.dll","WebView2-LICENSE.txt","WebView2-NOTICE.txt","Instructions/Studio.cs","Instructions/Layouts.cs","Instructions/Publish.cs","Instructions/TikTokStudio.cs","Instructions/Quick Start.txt","Instructions/Auto Export Guide.txt","Instructions/Publishing.txt","Demo/Original demo.mp4","Read me first.md","LICENSE.txt","Build manifest.json"};
  public class Asset {public string name {get;set;} public string browser_download_url {get;set;} public string digest {get;set;} public long size {get;set;}}
  public class Release {public string tag_name {get;set;} public string body {get;set;} public bool draft {get;set;} public bool prerelease {get;set;} public Asset[] assets {get;set;}}
  public class Entry {public string Path {get;set;} public string SHA256 {get;set;} public long Bytes {get;set;}}
  public class Manifest {public int Format {get;set;} public string SourceRevision {get;set;} public bool WorkingTreeChanges {get;set;} public Entry[] Files {get;set;}}
  public class Plan {public string Target,Archive,Hash,Tag,Backup;public int Parent;public long Started;}
  static System.Web.Script.Serialization.JavaScriptSerializer Json(){return new System.Web.Script.Serialization.JavaScriptSerializer{MaxJsonLength=8388608};}
  public static long Rank(string tag){var m=System.Text.RegularExpressions.Regex.Match(tag??"",@"\Av?(\d{1,3})\.(\d{1,3})\.(\d{1,3})(?:-preview\.(\d{1,4}))?\z");if(!m.Success)return -1;return ((long)Int32.Parse(m.Groups[1].Value)*1000000+Int32.Parse(m.Groups[2].Value)*1000+Int32.Parse(m.Groups[3].Value))*100000+(m.Groups[4].Success?Int32.Parse(m.Groups[4].Value):99999);}
  public static Asset Package(Release r,string name){return (r.assets??new Asset[0]).SingleOrDefault(a=>a.name==name);}
  public static Release Latest(string json){return (Json().Deserialize<Release[]>(json)??new Release[0]).Where(r=>!r.draft&&Rank(r.tag_name)>Rank(Version)&&Package(r,ArchiveName)!=null&&Package(r,ArchiveName+".sha256")!=null).OrderByDescending(r=>Rank(r.tag_name)).FirstOrDefault();}
  public static Uri AssetUri(Release r,string name){var a=Package(r,name);string expected=Repository+"/releases/download/"+r.tag_name+"/"+name;if(Rank(r.tag_name)<0||a==null||a.browser_download_url!=expected||a.size<=0||a.size>(name.EndsWith(".sha256")?4096:134217728))throw new IOException("Unsupported download. Use the official GitHub release page.");return new Uri(expected);}
  public static string Hash(string file){using(var stream=File.OpenRead(file))using(var hash=System.Security.Cryptography.SHA256.Create())return BitConverter.ToString(hash.ComputeHash(stream)).Replace("-","").ToLowerInvariant();}
  public static string Checksum(string text){var m=System.Text.RegularExpressions.Regex.Match(text??"",@"\A([0-9a-fA-F]{64})  Vertical-Studio-Windows-x64\.zip\s*\z");if(!m.Success)throw new IOException("The release checksum is missing or invalid.");return m.Groups[1].Value.ToLowerInvariant();}
  internal static Func<System.Net.Http.HttpMessageHandler> Transport=null;
  static System.Net.Http.HttpClient Client(){System.Net.ServicePointManager.SecurityProtocol|=System.Net.SecurityProtocolType.Tls12;var c=Transport==null?new System.Net.Http.HttpClient():new System.Net.Http.HttpClient(Transport());c.Timeout=TimeSpan.FromMinutes(5);c.DefaultRequestHeaders.UserAgent.ParseAdd("VerticalStudio/"+Version);return c;}
  public static async Task<string> ReadUrl(Uri uri,int limit,System.Threading.CancellationToken token){using(var deadline=System.Threading.CancellationTokenSource.CreateLinkedTokenSource(token)){deadline.CancelAfter(TimeSpan.FromMinutes(5));token=deadline.Token;using(var c=Client())using(var response=await c.GetAsync(uri,System.Net.Http.HttpCompletionOption.ResponseHeadersRead,token)){response.EnsureSuccessStatusCode();using(var source=await response.Content.ReadAsStreamAsync())using(var output=new MemoryStream()){await CopyBounded(source,output,limit,token);return Encoding.UTF8.GetString(output.ToArray());}}}}
  static async Task CopyBounded(Stream input,Stream output,long limit,System.Threading.CancellationToken token){using(token.Register(()=>input.Dispose())){byte[] buffer=new byte[65536];long total=0;int n;while((n=await input.ReadAsync(buffer,0,buffer.Length,token))>0){total+=n;if(total>limit)throw new IOException("Download exceeds the supported package size.");await output.WriteAsync(buffer,0,n,token);}}}
  public static async Task Download(Release r,string folder,System.Threading.CancellationToken token){using(var deadline=System.Threading.CancellationTokenSource.CreateLinkedTokenSource(token)){deadline.CancelAfter(TimeSpan.FromMinutes(5));token=deadline.Token;var uri=AssetUri(r,ArchiveName);string sum=Checksum(await ReadUrl(AssetUri(r,ArchiveName+".sha256"),4096,token));var asset=Package(r,ArchiveName);if(!String.IsNullOrEmpty(asset.digest)&&asset.digest!="sha256:"+sum)throw new IOException("The release checksums disagree.");Directory.CreateDirectory(folder);string archive=Path.Combine(folder,ArchiveName);using(var c=Client())using(var response=await c.GetAsync(uri,System.Net.Http.HttpCompletionOption.ResponseHeadersRead,token)){response.EnsureSuccessStatusCode();using(var source=await response.Content.ReadAsStreamAsync())using(var output=File.Create(archive))await CopyBounded(source,output,134217728,token);}if(new FileInfo(archive).Length!=asset.size)throw new IOException("Incomplete download. Please try again.");await Task.Run(()=>Verify(archive,sum,Path.Combine(folder,"package")),token);File.WriteAllText(Path.Combine(folder,"checksum"),sum);}}
  public static void SafePath(string path){for(var part=new DirectoryInfo(Path.GetFullPath(path));part!=null;part=part.Parent)if((Directory.Exists(part.FullName)||File.Exists(part.FullName))&&(File.GetAttributes(part.FullName)&FileAttributes.ReparsePoint)!=0)throw new IOException("Updates cannot replace files through a linked folder. Move the app to a regular writable folder first.");}
  public static void Verify(string archive,string expected,string destination){if(!System.Text.RegularExpressions.Regex.IsMatch(expected??"",@"\A[0-9a-f]{64}\z")||Hash(archive)!=expected)throw new IOException("ZIP checksum mismatch. Nothing was installed.");if(Directory.Exists(destination))throw new IOException("Staging folder already exists.");SafePath(destination);Directory.CreateDirectory(destination);
   var type=System.Reflection.Assembly.LoadFrom(Path.Combine(System.Runtime.InteropServices.RuntimeEnvironment.GetRuntimeDirectory(),"System.IO.Compression.FileSystem.dll")).GetType("System.IO.Compression.ZipFile",true);var zip=type.GetMethod("OpenRead",new[]{typeof(string)}).Invoke(null,new object[]{archive});
   try{var seen=new System.Collections.Generic.HashSet<string>(StringComparer.OrdinalIgnoreCase);long total=0;foreach(var item in (System.Collections.IEnumerable)zip.GetType().GetProperty("Entries").GetValue(zip,null)){var t=item.GetType();string name=(string)t.GetProperty("FullName").GetValue(item,null);long size=(long)t.GetProperty("Length").GetValue(item,null);if(name.EndsWith("/")&&size==0&&(name=="Vertical Studio/"||name=="Vertical Studio/Instructions/"||name=="Vertical Studio/Demo/"))continue;if(!name.StartsWith("Vertical Studio/",StringComparison.Ordinal))throw new IOException("Unexpected ZIP path.");string relative=name.Substring(16);if(!Files.Contains(relative)||!seen.Add(relative)||size<0||size>134217728||(total+=size)>268435456)throw new IOException("Unexpected or duplicate ZIP file.");string target=Path.Combine(destination,relative);Directory.CreateDirectory(Path.GetDirectoryName(target));using(var input=(Stream)t.GetMethod("Open",Type.EmptyTypes).Invoke(item,null))using(var output=File.Create(target)){byte[] buffer=new byte[65536];long read=0;int n;while((n=input.Read(buffer,0,buffer.Length))>0){read+=n;if(read>size)throw new IOException("Invalid ZIP entry size.");output.Write(buffer,0,n);}if(read!=size)throw new IOException("Incomplete ZIP entry.");}}
    if(seen.Count!=Files.Length)throw new IOException("Incomplete update ZIP.");
   }finally{((IDisposable)zip).Dispose();}ValidatePackage(destination);
  }
  public static void ValidatePackage(string folder){var manifest=Json().Deserialize<Manifest>(File.ReadAllText(Path.Combine(folder,"Build manifest.json")));if(manifest==null||manifest.Format!=1||manifest.WorkingTreeChanges||!System.Text.RegularExpressions.Regex.IsMatch(manifest.SourceRevision??"",@"\A[0-9a-f]{40}\z")||manifest.Files==null||manifest.Files.Length!=Files.Length-1)throw new IOException("This package is not a clean official build.");var seen=new System.Collections.Generic.HashSet<string>(StringComparer.OrdinalIgnoreCase);foreach(var entry in manifest.Files){if(entry.Path=="Build manifest.json"||!Files.Contains(entry.Path)||!seen.Add(entry.Path))throw new IOException("Invalid package manifest.");string file=Path.Combine(folder,entry.Path);SafePath(file);if(new FileInfo(file).Length!=entry.Bytes||Hash(file)!=entry.SHA256)throw new IOException("Package verification failed: "+entry.Path);}}
  public static void Apply(string package,Plan plan){ValidatePackage(package);string target=Path.GetFullPath(plan.Target);SafePath(target);if(!File.Exists(Path.Combine(target,"VerticalStudio.exe")))throw new IOException("Original installation not found.");string backup=Path.Combine(target,"Update Backups",Guid.NewGuid().ToString("N"));SafePath(backup);plan.Backup=backup;Directory.CreateDirectory(backup);var changed=new System.Collections.Generic.List<string>();var existing=new System.Collections.Generic.HashSet<string>();
   foreach(string relative in Files){string dest=Path.Combine(target,relative);SafePath(dest);if(relative.StartsWith("Demo/")&&File.Exists(dest))continue;if(File.Exists(dest)){string copy=Path.Combine(backup,relative);Directory.CreateDirectory(Path.GetDirectoryName(copy));File.Copy(dest,copy);if(Hash(dest)!=Hash(copy))throw new IOException("Could not verify update backup.");existing.Add(relative);}}
   try{foreach(string relative in Files){string dest=Path.Combine(target,relative);if(relative.StartsWith("Demo/")&&File.Exists(dest))continue;SafePath(dest);Directory.CreateDirectory(Path.GetDirectoryName(dest));changed.Add(relative);File.Copy(Path.Combine(package,relative),dest,true);if(Hash(dest)!=Hash(Path.Combine(package,relative)))throw new IOException("Could not verify installed update.");}}
   catch(Exception error){bool restored=true;foreach(string relative in changed.AsEnumerable().Reverse()){try{string dest=Path.Combine(target,relative);if(existing.Contains(relative))File.Copy(Path.Combine(backup,relative),dest,true);else File.Delete(dest);}catch{restored=false;}}throw new IOException((restored?"Update failed; previous program files restored. ":"Update failed; some program files could not be restored. ")+"Personal files were not replaced. Backup: "+backup,error);}
  }
  public static void SavePlan(string file,Plan plan){File.WriteAllText(file,Json().Serialize(plan));}
  public static Plan LoadPlan(string file){return Json().Deserialize<Plan>(File.ReadAllText(file));}
 }
 static async void ShowUpdates(Form owner){
  string folder=null;Updates.Release release=null;bool downloading=false,install=false;var cancel=new System.Threading.CancellationTokenSource();
  using(var dialog=new Form{Text="Vertical Studio / Check for updates",Font=new Font("Segoe UI",10),StartPosition=FormStartPosition.CenterParent,ClientSize=new Size(620,410),MinimumSize=new Size(560,400),BackColor=Color.FromArgb(20,26,35),ForeColor=Color.WhiteSmoke}){
   var status=new Label{Text="Checking official GitHub releases...",Dock=DockStyle.Top,Height=80,Padding=new Padding(16)};var notes=new TextBox{Multiline=true,ReadOnly=true,ScrollBars=ScrollBars.Vertical,Dock=DockStyle.Fill,BackColor=Color.FromArgb(30,38,50),ForeColor=Color.WhiteSmoke};var bar=new FlowLayoutPanel{Dock=DockStyle.Bottom,Height=54,Padding=new Padding(10)};var button=new StudioButton{Text="Download and restart",Width=190,Height=32,Enabled=false,BackColor=Color.FromArgb(45,58,74),ForeColor=Color.White,FlatStyle=FlatStyle.Flat};var close=new StudioButton{Text="Close",Width=110,Height=32,BackColor=Color.FromArgb(45,58,74),ForeColor=Color.White,FlatStyle=FlatStyle.Flat};bar.Controls.Add(button);bar.Controls.Add(close);dialog.Controls.Add(notes);dialog.Controls.Add(status);dialog.Controls.Add(bar);
   close.Click+=(o,e)=>{if(downloading){cancel.Cancel();status.Text="Cancelling download...";}else dialog.Close();};dialog.FormClosing+=(o,e)=>{if(downloading){cancel.Cancel();e.Cancel=true;status.Text="Cancelling download...";}else cancel.Cancel();};
   dialog.Shown+=async(o,e)=>{try{string json=await Updates.ReadUrl(new Uri("https://api.github.com/repos/heyjessegg/vertical-studio/releases?per_page=100"),8388608,cancel.Token);if(dialog.IsDisposed)return;release=Updates.Latest(json);status.Text=release==null?"You have the latest supported version ("+Updates.Version+").":"Installed: "+Updates.Version+"     Available: "+release.tag_name+(release.prerelease?" (preview)":"");notes.Text=release==null?"No newer portable Windows release is available on GitHub.":"Updates preserve your presets, projects, videos, accounts and settings.\r\nThe app will finish its current automatic export before restarting.\r\n\r\n"+(release.body??"");button.Enabled=release!=null;}catch(Exception ex){if(!dialog.IsDisposed)status.Text="Could not check for updates. Try again later. "+ex.Message;}};
   button.Click+=async(o,e)=>{button.Enabled=false;downloading=true;close.Text="Cancel";status.Text="Downloading and verifying the update. Your files stay in place.";folder=Path.Combine(Path.GetTempPath(),"VerticalStudio-update-"+Guid.NewGuid().ToString("N"));try{await Updates.Download(release,folder,cancel.Token);cancel.Token.ThrowIfCancellationRequested();downloading=false;install=true;dialog.Close();}catch(Exception ex){downloading=false;close.Text="Close";status.Text=cancel.IsCancellationRequested||ex is OperationCanceledException?"Download cancelled. Nothing installed.":"Update not installed. "+ex.Message;}};
   dialog.ShowDialog(owner);
  }cancel.Dispose();if(!install)return;
  try{if(currentApp==null)throw new IOException("Open the installed application normally to install an update.");var parent=Process.GetCurrentProcess();var plan=new Updates.Plan{Target=home,Archive=Path.Combine(folder,Updates.ArchiveName),Hash=File.ReadAllText(Path.Combine(folder,"checksum")),Tag=release.tag_name,Parent=parent.Id,Started=parent.StartTime.ToUniversalTime().Ticks};string planFile=Path.Combine(folder,"plan.json");Updates.SavePlan(planFile,plan);
   // Launch the current executable from temporary storage, never downloaded code.
   foreach(string name in new[]{"VerticalStudio.exe","Microsoft.Web.WebView2.Core.dll","Microsoft.Web.WebView2.WinForms.dll","WebView2Loader.dll"})File.Copy(Path.Combine(home,name),Path.Combine(folder,name));
   Process.Start(new ProcessStartInfo(Path.Combine(folder,"VerticalStudio.exe"),"--apply-update \""+planFile+"\""){UseShellExecute=false,CreateNoWindow=true,WorkingDirectory=folder});
   var host=currentApp;host.UpdateExitReady=()=>File.WriteAllText(planFile+".ready","");bool quit=await host.Quit(false);if(!quit){host.UpdateExitReady=null;File.WriteAllText(planFile+".cancel","");MessageBox.Show(owner,"Finish editing or publishing, then check for updates again. Nothing has been installed.","Update postponed");}
  }catch(Exception ex){MessageBox.Show(ex.Message,"Update could not start");}
 }
 static int RunUpdateHelper(string planFile){Application.EnableVisualStyles();try{string folder=Path.GetDirectoryName(Path.GetFullPath(planFile));if(!String.Equals(folder.TrimEnd('\\'),home.TrimEnd('\\'),StringComparison.OrdinalIgnoreCase))throw new IOException("Invalid update staging location.");var plan=Updates.LoadPlan(planFile);if(Updates.Rank(plan.Tag)<=Updates.Rank(Updates.Version)||Path.GetFullPath(plan.Archive)!=Path.Combine(folder,Updates.ArchiveName))throw new IOException("Invalid update plan.");Process parent=null;try{parent=Process.GetProcessById(plan.Parent);if(parent.StartTime.ToUniversalTime().Ticks!=plan.Started||!String.Equals(parent.MainModule.FileName,Path.Combine(plan.Target,"VerticalStudio.exe"),StringComparison.OrdinalIgnoreCase))throw new IOException("Update parent did not match this installation.");}catch(ArgumentException){if(!File.Exists(planFile+".ready"))return 1;}
   DateTime until=DateTime.UtcNow.AddHours(12);while(!File.Exists(planFile+".ready")){if(File.Exists(planFile+".cancel")||parent==null||parent.HasExited||DateTime.UtcNow>until)return 1;System.Threading.Thread.Sleep(200);}if(parent!=null){parent.WaitForExit();parent.Dispose();}
   bool first;using(var gate=new System.Threading.Mutex(true,applicationMutexName,out first)){if(!first)throw new IOException("Vertical Studio was reopened before the update. Close it and try again.");string package=Path.Combine(folder,"verified-install");Updates.Verify(plan.Archive,plan.Hash,package);Updates.Apply(package,plan);gate.ReleaseMutex();}
   Process.Start(new ProcessStartInfo(Path.Combine(plan.Target,"VerticalStudio.exe")){WorkingDirectory=plan.Target,UseShellExecute=true});return 0;
  }catch(Exception ex){MessageBox.Show(ex.Message+"\nYou can reopen Vertical Studio from its usual folder. Keep any Update Backups folder if recovery is needed.","Vertical Studio update stopped",MessageBoxButtons.OK,MessageBoxIcon.Error);return 1;}}
 static Label L(Control parent,string text,int x,int y,int width){var label=new Label{Text=text,Bounds=new Rectangle(x,y,width,28)};parent.Controls.Add(label);return label;}
 static Button B(Control parent,string text,int x,int y,int width,Action action){var button=new StudioButton{Text=text,Bounds=new Rectangle(x,y,width,34),BackColor=Color.FromArgb(45,58,74),ForeColor=Color.White,FlatStyle=FlatStyle.Flat};button.Click+=(o,e)=>action();parent.Controls.Add(button);return button;}
}

// Shared button treatment: readable disabled text and an explicit keyboard focus ring.
class StudioButton:Button {
 public StudioButton(){Height=32;FlatStyle=FlatStyle.Flat;BackColor=Color.FromArgb(45,58,74);ForeColor=Color.WhiteSmoke;FlatAppearance.BorderSize=1;FlatAppearance.BorderColor=Color.FromArgb(72,88,106);}
 protected override void OnBackColorChanged(EventArgs e){base.OnBackColorChanged(e);bool bright=BackColor.GetBrightness()>.45f;FlatAppearance.MouseOverBackColor=bright?ControlPaint.Light(BackColor):Color.FromArgb(57,78,94);FlatAppearance.MouseDownBackColor=bright?BackColor:Color.FromArgb(39,91,85);}
 protected override void OnPaint(PaintEventArgs e){if(Enabled)base.OnPaint(e);else{e.Graphics.Clear(Color.FromArgb(31,40,52));using(var pen=new Pen(Color.FromArgb(55,65,79)))e.Graphics.DrawRectangle(pen,0,0,Width-1,Height-1);TextRenderer.DrawText(e.Graphics,Text,Font,new Rectangle(4,2,Math.Max(0,Width-8),Math.Max(0,Height-4)),Color.FromArgb(165,176,188),TextFormatFlags.HorizontalCenter|TextFormatFlags.VerticalCenter|TextFormatFlags.EndEllipsis);}if(Focused&&ShowFocusCues)ControlPaint.DrawFocusRectangle(e.Graphics,new Rectangle(3,3,Width-6,Height-6),Color.Aquamarine,BackColor);}
}
