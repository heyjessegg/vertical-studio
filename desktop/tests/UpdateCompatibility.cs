using System;
using System.IO;
using System.Reflection;
using System.Linq;
using System.Security.Cryptography;
class UpdateCompatibilityQA {
 static string Hash(string file){using(var stream=File.OpenRead(file))using(var sha=SHA256.Create())return BitConverter.ToString(sha.ComputeHash(stream));}
 static void Check(bool value,string message){if(!value)throw new Exception(message);}
 static int Main(string[] args){try{
  // Load the previous public updater without entering Main or starting a watcher.
  var updates=Assembly.LoadFrom(Path.GetFullPath(args[0])).GetType("Studio+Updates");
  string root=Path.GetFullPath(args[3]),package=Path.Combine(root,"verified-package"),target=Path.Combine(root,"synthetic-install");Directory.CreateDirectory(target);
  updates.GetMethod("Verify").Invoke(null,new object[]{Path.GetFullPath(args[1]),args[2],package});
  File.Copy(args[0],Path.Combine(target,"VerticalStudio.exe"));
  string[] personal={"Folders.json","Layouts/My preset.json","Projects/My project.vstudio.json","Projects/Recovery.vstudio.json","Reviews/Inbox/fixture.json","Videos/Recording.mp4","Demo/Original demo.mp4"};
  foreach(string name in personal){string path=Path.Combine(target,name);Directory.CreateDirectory(Path.GetDirectoryName(path));File.WriteAllText(path,"Synthetic preservation fixture: "+name);}
  var hashes=personal.Select(name=>Hash(Path.Combine(target,name))).ToArray();
  var plan=Activator.CreateInstance(updates.GetNestedType("Plan"));plan.GetType().GetField("Target").SetValue(plan,target);
  updates.GetMethod("Apply").Invoke(null,new[]{(object)package,plan});
  Check(personal.Select(name=>Hash(Path.Combine(target,name))).SequenceEqual(hashes),"Upgrade changed personal fixtures");
  Check(Hash(Path.Combine(target,"VerticalStudio.exe"))==Hash(Path.Combine(package,"VerticalStudio.exe")),"New program was not installed");
  string backup=(string)plan.GetType().GetField("Backup").GetValue(plan);Check(Hash(Path.Combine(backup,"VerticalStudio.exe"))==Hash(args[0]),"Old executable backup missing");
  Console.WriteLine("Previous public updater accepted and installed the new clean package, preserving synthetic presets/projects/review inbox/video/demo and backing up the old program. Neither application was launched.");return 0;
 }catch(Exception ex){Console.Error.WriteLine(ex);return 1;}}
}
