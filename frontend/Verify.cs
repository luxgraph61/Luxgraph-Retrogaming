using System;
using System.IO;
using System.Linq;
using System.Text;
class Verify {
 static int Main(){var report=new StringBuilder();try{
  Store.Load();if(Store.Games.Count==0)throw new Exception("Catalogo vuoto");
  report.AppendLine("Archivi in catalogo: "+Store.Games.Count);
  foreach(string id in new[]{"crush","arkanoid","centiped","galaga","frogger","1941"}){
   var g=Store.Games.FirstOrDefault(x=>x.Id==id);if(g==null)continue;
   foreach(bool modern in new[]{true,false}){
    if(modern?!g.Modern:!g.Legacy)continue;
    string name=modern?"modern":"legacy";
    var r=Store.Run(modern,id+" -noreadconfig -rompath roms -samplepath samples -verifyroms").GetAwaiter().GetResult();
    string value=r.Item1==0?"OK":"Errore";if(modern)g.AuditModern=value;else g.AuditLegacy=value;
    File.WriteAllText(Store.PathIn("frontend/logs/"+id+"-"+name+"-audit.txt"),r.Item2);report.AppendLine(id+" / "+name+" ROM: "+value);
   }
  }
  Store.Save("catalog.json",Store.Games);
  var crush=Store.Games.First(g=>g.Id=="crush");
  foreach(bool modern in new[]{true,false}){
   string name=modern?"modern":"legacy";
   string arguments=Store.Arguments(crush,modern,"Automatico")+" -video none -seconds_to_run 2 -verbose"+(modern?" -sound none":" -nosound");
   var r=Store.Run(modern,arguments).GetAwaiter().GetResult();
   File.WriteAllText(Store.PathIn("frontend/logs/integration-"+name+".txt"),r.Item2);
   report.AppendLine("Crush avvio profilo "+name+" - exit code: "+r.Item1);
   report.AppendLine(name+" joypad rilevato: "+(r.Item2.Contains("Adding joystick")||r.Item2.Contains("Adding Joy #")));
   if(r.Item1!=0||r.Item2.Contains("Unknown option")||r.Item2.Contains("Invalid input"))throw new Exception("Errore avvio "+name);
  }
  return 0;
 }catch(Exception ex){report.AppendLine(ex.ToString());return 1;}
 finally{File.WriteAllText(Store.PathIn("frontend/logs/verification.txt"),report.ToString());Console.WriteLine(report);}}
}
