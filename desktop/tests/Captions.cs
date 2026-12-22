using System;
using System.Linq;
using System.Collections.Generic;
using System.Web.Script.Serialization;
class CaptionQA {
 static void Check(bool ok,string message){if(!ok)throw new Exception(message);}
 static void Main(){
 foreach(string game in new[]{"Valorant","Rocket League","Gaming"}){
 var draft=new PostDraft{game=game};var seen=new HashSet<string>();var json=new JavaScriptSerializer();
 int count=game=="Gaming"?512:640;
 for(int i=0;i<count;i++){
 int platform=i%3;string[] before=(string[])draft.text.Clone();CaptionSuggestions.Next(draft,platform);
 string caption=draft.text[platform],wording=caption.Split(new[]{"\r\n"},StringSplitOptions.None)[0];
 Check(seen.Add(wording),"Caption wording repeated before exhaustion");
 Check(caption.Length<2200&&draft.title.Length<=100,"Caption or title too long");
 Check(caption.Contains(platform==0?"#Shorts":platform==1?"#GamingReels":"#GamingTikTok"),"Wrong platform tag");
 Check(!caption.Contains(game=="Valorant"?"#RocketLeague":"#Valorant"),"Unrelated game tag");
 var tags=caption.Split((char[])null,StringSplitOptions.RemoveEmptyEntries).Where(s=>s.StartsWith("#")).ToArray();Check(tags.Length==5&&tags.Distinct().Count()==5,"Tag count/duplicates");
 for(int p=0;p<3;p++)if(p!=platform)Check(before[p]==draft.text[p],"Another platform caption changed");
 if(i%20==0)draft=json.Deserialize<PostDraft>(json.Serialize(draft));
 }
 CaptionSuggestions.Next(draft,0);Check(draft.captionIdeas.Count==1,"Exhausted pool did not reset");
 draft.title="My custom title";CaptionSuggestions.Next(draft,0);Check(draft.title=="My custom title","Custom title overwritten");
 draft.title=draft.suggestedTitle;CaptionSuggestions.Next(draft,2);CaptionSuggestions.Next(draft,0);Check(draft.title==draft.suggestedTitle,"Generated title lost tracking across platforms");
 }
 var legacy=new JavaScriptSerializer().Deserialize<PostDraft>("{\"game\":\"Valorant\",\"variant\":4,\"title\":\"Old custom title\",\"text\":[\"old youtube\",\"old instagram\",\"old tiktok\"],\"captionIdeas\":null,\"captionHooks\":null}");
 CaptionSuggestions.Next(legacy,2);Check(legacy.title=="Old custom title"&&legacy.text[0]=="old youtube"&&legacy.text[1]=="old instagram","Legacy draft changed unrelated text");
 Console.WriteLine("Caption checks passed: full pools without repeated wording, persisted history, platform/game tags, exhaustion, legacy drafts and custom titles.");
 }
}
