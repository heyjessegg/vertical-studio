using System;
using System.IO;
using System.Reflection;
class QA{
static void Main(string[] a){
var studio=Assembly.LoadFrom(a[0]).GetType("Studio");
var flags=BindingFlags.NonPublic|BindingFlags.Static;
studio.GetField("bin",flags).SetValue(null,a[1]);studio.GetField("home",flags).SetValue(null,a[2]);
var q=studio.GetNestedType("AutoQueue",BindingFlags.NonPublic);
object[] paths={a[3]+@"\Clips",a[3]+@"\Exports",a[3]+@"\Auto Export"};
var w=Activator.CreateInstance(q,paths);
q.GetMethod("Seed").Invoke(w,null);
string v=a[3]+@"\Clips\Valorant\MedalTVValorant20250101120000000.mp4",r=a[3]+@"\Clips\Rocket League\MedalTVRocketLeague20250101123000000.mp4";
File.Copy(a[4],v);File.Copy(a[5],r);
var scan=q.GetMethod("Scan");scan.Invoke(w,null);System.Threading.Thread.Sleep(8500);
using(var busy=new FileStream(v,FileMode.Open,FileAccess.ReadWrite,FileShare.None)){scan.Invoke(w,null);}
if(Directory.GetFiles((string)paths[1],"*.mp4",SearchOption.AllDirectories).Length!=1)throw new Exception("File lock check failed");
System.Threading.Thread.Sleep(10500);scan.Invoke(w,null);
var second=Activator.CreateInstance(q,paths);scan.Invoke(second,null);System.Threading.Thread.Sleep(8500);scan.Invoke(second,null);
if(Directory.GetFiles((string)paths[1],"*.mp4",SearchOption.AllDirectories).Length!=2)throw new Exception("Expected 2 exports");
Console.WriteLine("Passed");}}
