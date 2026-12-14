using System;
using System.IO;
using System.Linq;
using System.Text;
class CheckDiscovery {
 static int Main(){var log=new StringBuilder();try{Store.Load();Discovery.Load();
  if(Store.Games.Count<7000)throw new Exception("Catalogo incompleto");
  foreach(var chart in Discovery.Charts){var matched=Store.Games.Where(g=>Discovery.Entry(chart,g)!=null).Select(Discovery.Family).Distinct().Count();log.AppendLine(chart.Name+": "+matched+" famiglie presenti");if(matched<15)throw new Exception("Associazione classifica incompleta");}
  int genres=Store.Games.Select(Discovery.Genre).Distinct().Count();log.AppendLine("Generi: "+genres);if(genres<10)throw new Exception("Generi mancanti");
  var diet=Store.Games.First(g=>g.Id=="dietgo");var dietClone=Store.Games.First(g=>g.Id=="dietgoe");log.AppendLine("Diet Go Go: "+Discovery.Genre(diet)+"; variante: "+Discovery.Genre(dietClone));if(Discovery.Genre(diet)!=Discovery.Genre(dietClone))throw new Exception("Genere non ereditato");
  foreach(var id in new[]{"dietgo"}){var g=Store.Games.First(x=>x.Id==id);var args=Store.Arguments(g,false,"Joypad + tastiera")+" -video gdi -nosound -seconds_to_run 3 -nothrottle";if(!args.Contains("-trackball_device joystick"))throw new Exception("Profilo joystick analogico errato");var r=Store.Run(false,args,30000).GetAwaiter().GetResult();File.WriteAllText(Store.PathIn("frontend/logs/"+id+"-input-v2.txt"),r.Item2);log.AppendLine(id+" avvio: "+r.Item1+"; joypad: "+r.Item2.Contains("Adding Joy #1"));if(r.Item1!=0||!r.Item2.Contains("Adding Joy #1"))throw new Exception("Diet Go Go non avviato con joypad");}
  log.AppendLine("Verifica completata");return 0;
 }catch(Exception ex){log.AppendLine(ex.ToString());return 1;}finally{File.WriteAllText(Store.PathIn("frontend/logs/verification-v2.txt"),log.ToString());Console.WriteLine(log);}}
}
