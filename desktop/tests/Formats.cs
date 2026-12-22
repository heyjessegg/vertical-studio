using System;
using System.Reflection;
class Formats {
 static void Main(string[] a){
  var flags=BindingFlags.Static|BindingFlags.NonPublic;
  var t=Assembly.LoadFrom(a[0]).GetType("Publish");
  for(int n=0;n<3;n++){
   bool needs=(bool)t.GetMethod("NeedsCopy",flags).Invoke(null,new object[]{a[1],a[2],n});
   if(needs!=(n==1))throw new Exception("Routing failed for "+n);
   Console.WriteLine("Platform "+n+" / "+t.GetMethod("FormatFor",flags).Invoke(null,new object[]{n}));
  }
  t.GetMethod("PrepareCopy",flags).Invoke(null,new object[]{a[1],a[2],a[3],1});
 }
}
