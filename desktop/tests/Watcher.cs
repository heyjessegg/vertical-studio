using System;
using System.IO;
using System.Reflection;
class QA{
static string activity;
static System.Collections.Generic.Dictionary<string,object>[] Rows(){
var data=new System.Web.Script.Serialization.JavaScriptSerializer().DeserializeObject(File.ReadAllText(activity)) as System.Collections.Generic.Dictionary<string,object>;
return System.Linq.Enumerable.ToArray(System.Linq.Enumerable.Cast<System.Collections.Generic.Dictionary<string,object>>((object[])data["Items"]));
}
static bool Has(string status){return System.Linq.Enumerable.Any(Rows(),x=>(string)x["Status"]==status);}
static void Check(bool condition,string message){if(!condition)throw new Exception(message);}
static void Main(string[] a){
var studio=Assembly.LoadFrom(a[0]).GetType("Studio");
var flags=BindingFlags.NonPublic|BindingFlags.Static;
studio.GetField("gameProcessRunning",flags).SetValue(null,new Func<string,bool>(name=>false));
studio.GetField("bin",flags).SetValue(null,a[1]);studio.GetField("home",flags).SetValue(null,a[2]);
var q=studio.GetNestedType("AutoQueue",BindingFlags.NonPublic);
object[] paths={a[3]+@"\Clips",a[3]+@"\Exports",a[3]+@"\Auto Export"};
var w=Activator.CreateInstance(q,paths);
activity=Path.Combine((string)paths[2],"Activity.json");
bool exporting=false;
q.GetField("report").SetValue(w,new Action<string,string>((s,d)=>{if(s.Contains("%"))exporting|=Has("Exporting");}));
q.GetMethod("Seed").Invoke(w,null);
string v=a[3]+@"\Clips\Valorant\MedalTVValorant20250101120000000.mp4",r=a[3]+@"\Clips\Rocket League\MedalTVRocketLeague20250101123000000.mp4";
File.Copy(a[4],v);File.Copy(a[5],r);
var scan=q.GetMethod("Scan");scan.Invoke(w,null);Check(Rows().Length==2&&Has("Waiting"),"Waiting clips missing");System.Threading.Thread.Sleep(8500);
using(var busy=new FileStream(v,FileMode.Open,FileAccess.ReadWrite,FileShare.None)){scan.Invoke(w,null);}
Check(Has("Failed")&&Has("Completed"),"Failed retry and completion missing");
var failed=System.Linq.Enumerable.First(Rows(),x=>(string)x["Status"]=="Failed");
Check((int)failed["Attempts"]==1&&((string)failed["Error"]).Contains("retry")&&failed["Retry"]!=null,"Failure details missing");
if(Directory.GetFiles((string)paths[1],"*.mp4",SearchOption.AllDirectories).Length!=1)throw new Exception("File lock check failed");
System.Threading.Thread.Sleep(10500);scan.Invoke(w,null);
Check(exporting&&!Has("Failed")&&System.Linq.Enumerable.All(Rows(),x=>(string)x["Status"]=="Completed"&&File.Exists((string)x["Output"])),"Successful retry or live progress missing");
var second=Activator.CreateInstance(q,paths);scan.Invoke(second,null);System.Threading.Thread.Sleep(8500);scan.Invoke(second,null);
if(Directory.GetFiles((string)paths[1],"*.mp4",SearchOption.AllDirectories).Length!=2)throw new Exception("Expected 2 exports");
Check(Rows().Length==2&&Has("Completed"),"History lost on restart");
// Status persistence must not control duplicate protection or stop exports.
File.WriteAllText(activity,"broken JSON");var recovered=Activator.CreateInstance(q,paths);scan.Invoke(recovered,null);
Check(Rows().Length==0&&Directory.GetFiles((string)paths[1],"*.mp4",SearchOption.AllDirectories).Length==2,"Corrupt activity affected ledger");
// A writer lock leaves the last readable snapshot intact and scan remains safe.
using(var busy=new FileStream(activity,FileMode.Open,FileAccess.Read,FileShare.Read)){scan.Invoke(recovered,null);}
scan.Invoke(recovered,null);Check(Rows().Length==0,"Activity did not recover after write lock");
// Bound historical rows without limiting the processing ledger.
var track=q.GetMethod("Track",BindingFlags.Instance|BindingFlags.NonPublic);
for(int i=0;i<205;i++)track.Invoke(recovered,new object[]{"historical-"+i,r,"Completed",100,"","",default(DateTime),1});
Check(Rows().Length==200,"Activity history was not bounded");
q.GetField("quit").SetValue(recovered,true);q.GetMethod("Loop").Invoke(recovered,null);
Check(File.ReadAllText(activity).Contains("Auto Export stopped"),"Clean shutdown status missing");
Console.WriteLine("Passed");}}
