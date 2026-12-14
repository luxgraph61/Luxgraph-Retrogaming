using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;

public class ArcadeRom {
 public string Name,Crc;
 public long Size;
}
public class ArcadeSet {
 public string Name,Title,Year,Maker,Parent;
 public bool Bios;
 public List<string> Dependencies=new List<string>();
 public List<ArcadeRom> Roms=new List<ArcadeRom>();
 public List<string> Disks=new List<string>();
}
public class ArcadeCatalog {
 public Dictionary<string,Dictionary<string,ArcadeSet>> Systems=new Dictionary<string,Dictionary<string,ArcadeSet>>();
}
public static class ArcadeSupport {
 static ArcadeCatalog catalog;
 static readonly object catalogLock=new object();
 sealed class ZipContents {
  public long Size,Modified;
  public HashSet<string> Crcs;
 }
 static readonly ConcurrentDictionary<string,ZipContents> archives=new ConcurrentDictionary<string,ZipContents>(StringComparer.OrdinalIgnoreCase);
 public static bool IsArcade(ConsoleProfile profile){return profile!=null&&profile.Arcade;}
 public static string SourceId(Game game){return IsArcade(ConsoleLibrary.Profile(game))?Path.GetFileNameWithoutExtension(game.FilePath):game.Id;}
 static Dictionary<string,ArcadeSet> Sets(ConsoleProfile profile){
  ArcadeCatalog snapshot;
  lock(catalogLock){
   if(catalog==null){
    string file=Store.PathIn("frontend/data/arcade-catalog.json");
    catalog=File.Exists(file)?Store.Json.Deserialize<ArcadeCatalog>(File.ReadAllText(file)):new ArcadeCatalog();
   }
   snapshot=catalog;
  }
  Dictionary<string,ArcadeSet> sets;
  return snapshot.Systems.TryGetValue(profile.Id,out sets)?sets:new Dictionary<string,ArcadeSet>();
 }
 public static void Reload(){lock(catalogLock)catalog=null;archives.Clear();}
 public static ArcadeSet Set(ConsoleProfile profile,string file){
  ArcadeSet set;
  return Sets(profile).TryGetValue(Path.GetFileNameWithoutExtension(file).ToLowerInvariant(),out set)?set:null;
 }
 public static IEnumerable<string> ScanFiles(ConsoleProfile profile){
  var files=Directory.EnumerateFiles(ConsoleLibrary.RomFolder(profile),"*.zip",SearchOption.AllDirectories)
   .Where(file=>{var set=Set(profile,file);return set==null||!set.Bios;}).ToList();
  // Incomplete parent archives remain available to complete child sets, without
  // appearing as a second, unusable game in the dashboard.
  var dependencies=new HashSet<string>(files.SelectMany(file=>{
   var set=Set(profile,file);return set==null?Enumerable.Empty<string>():set.Dependencies;
  }),StringComparer.OrdinalIgnoreCase);
  return files.Where(file=>!dependencies.Contains(Path.GetFileNameWithoutExtension(file))||Problems(profile,file).Count==0).ToList();
 }
 public static ConsoleProfile FileProfile(string file){
  string full=Path.GetFullPath(file);
  return ConsoleLibrary.Profiles.FirstOrDefault(p=>p.Arcade&&full.StartsWith(Path.GetFullPath(ConsoleLibrary.RomFolder(p)).TrimEnd('\\')+"\\",StringComparison.OrdinalIgnoreCase));
 }
 static IEnumerable<ArcadeSet> RequiredSets(ConsoleProfile profile,ArcadeSet set,HashSet<string> visited){
  if(set==null||!visited.Add(set.Name))yield break;
  yield return set;
  foreach(string dependency in set.Dependencies){
   ArcadeSet child;
   if(Sets(profile).TryGetValue(dependency,out child))
    foreach(var entry in RequiredSets(profile,child,visited))yield return entry;
  }
 }
 static string ArchivePath(ConsoleProfile profile,string file,ArcadeSet set){
  if(set.Name.Equals(Path.GetFileNameWithoutExtension(file),StringComparison.OrdinalIgnoreCase))return file;
  string nearby=Path.Combine(Path.GetDirectoryName(file),set.Name+".zip");
  if(File.Exists(nearby))return nearby;
  string managed=Path.Combine(ConsoleLibrary.RomFolder(profile),set.Name+".zip");
  if(File.Exists(managed))return managed;
  return set.Bios?Path.Combine(ConsoleLibrary.BiosFolder(profile),set.Name+".zip"):nearby;
 }
 public static IEnumerable<string> References(ConsoleProfile profile,string file){
  var set=Set(profile,file);
  if(set==null)yield break;
  foreach(var required in RequiredSets(profile,set,new HashSet<string>(StringComparer.OrdinalIgnoreCase))){
   string archive=ArchivePath(profile,file,required);
   if(required!=set&&File.Exists(archive))yield return archive;
   foreach(string disk in required.Disks)yield return Path.Combine(Path.GetDirectoryName(file),disk+".chd");
  }
 }
 static HashSet<string> Crcs(string file){
  var info=new FileInfo(file);
  ZipContents previous;
  if(archives.TryGetValue(file,out previous)&&previous.Size==info.Length&&previous.Modified==info.LastWriteTimeUtc.Ticks)return previous.Crcs;
  var result=new HashSet<string>(StringComparer.OrdinalIgnoreCase);
  using(var zip=ZipFile.OpenRead(file))foreach(var entry in zip.Entries)
   if(!entry.FullName.EndsWith("/")){
    string crc=entry.Crc32.ToString("x8");result.Add(crc);result.Add(crc+":"+entry.Length);
   }
  archives[file]=new ZipContents{Size=info.Length,Modified=info.LastWriteTimeUtc.Ticks,Crcs=result};
  return result;
 }
 static bool Matches(HashSet<string> contents,ArcadeRom rom){return contents.Contains(rom.Size>0?rom.Crc+":"+rom.Size:rom.Crc);}
 static bool CommonBiosRom(ArcadeSet set,ArcadeRom rom){
  return set.Name=="neogeo"&&(rom.Name=="sm1.sm1"||rom.Name=="sfix.sfix"||rom.Name=="000-lo.lo");
 }
 static IEnumerable<string> BiosProblems(ArcadeSet set,HashSet<string> contents){
  foreach(var rom in set.Roms.Where(r=>CommonBiosRom(set,r)))
   if(!Matches(contents,rom))yield return "BIOS "+set.Name+" incompleto o obsoleto: "+rom.Name+" · CRC "+rom.Crc;
  if(!set.Roms.Where(r=>!CommonBiosRom(set,r)).Any(rom=>Matches(contents,rom)))
   yield return "BIOS mancante o incompatibile: "+set.Name+".zip";
 }
 public static List<string> Problems(ConsoleProfile profile,string file){
  var issues=new List<string>();
  var set=Set(profile,file);
  if(!File.Exists(file)){issues.Add("Archivio del gioco mancante.");return issues;}
  if(set==null){issues.Add("Set non riconosciuto per "+profile.Name+": "+Path.GetFileName(file)+". Conserva il nome originale del set ZIP.");return issues;}
  if(set.Bios){issues.Add("Questo archivio contiene un BIOS. Importalo dal comando Importa BIOS.");return issues;}
  var available=new HashSet<string>(StringComparer.OrdinalIgnoreCase);
  var requiredSets=RequiredSets(profile,set,new HashSet<string>(StringComparer.OrdinalIgnoreCase)).ToList();
  foreach(var required in requiredSets){
   string path=ArchivePath(profile,file,required);
   if(!File.Exists(path))continue;
   try{available.UnionWith(Crcs(path));}
   catch(InvalidDataException){issues.Add("ZIP non leggibile: "+Path.GetFileName(path));}
   catch(IOException ex){issues.Add("Archivio occupato o non leggibile: "+ex.Message);}
  }
  foreach(var required in requiredSets){
   if(required.Bios){
    // Regional alternatives do not replace the Neo Geo common system ROMs.
    issues.AddRange(BiosProblems(required,available));
   }else if(required==set)foreach(var rom in required.Roms)
    if(!Matches(available,rom))issues.Add("ROM mancante o diversa: "+rom.Name+" · CRC "+rom.Crc);
   if(required!=set)continue;
   foreach(string disk in required.Disks){
    string path=Path.Combine(Path.GetDirectoryName(file),disk+".chd");
    if(!File.Exists(path))issues.Add("Disco mancante: "+disk+".chd");
   }
  }
  return issues.Distinct().ToList();
 }
 public static void RequireReady(ConsoleProfile profile,string file){
  var issues=Problems(profile,file);
  if(issues.Count>0)throw new InvalidDataException(String.Join("\r\n",issues.Take(18))+
   (issues.Count>18?"\r\nAltri "+(issues.Count-18)+" elementi da controllare.":"")+
   "\r\n\r\nApri Diagnostica per l'elenco e i percorsi. Servono ROM compatibili con la versione dell'emulatore.");
 }
 public static string Status(Game game){
  try{return Problems(ConsoleLibrary.Profile(game),game.FilePath).Count==0?"ROM controllate":"File da verificare";}
  catch(IOException){return "Archivio non leggibile";}
 }
 public static string Diagnosis(ConsoleProfile profile,Game game){
  var text=new StringBuilder();
  text.AppendLine(profile.Name);
  text.AppendLine(ConsoleLibrary.EngineName(profile));
  text.AppendLine("\r\nCartella giochi: "+ConsoleLibrary.RomFolder(profile));
  text.AppendLine(profile.Backend=="supermodel"?"Firmware: incluso negli archivi del gioco e dei set parent.":"Cartella BIOS: "+ConsoleLibrary.BiosFolder(profile));
  if(game!=null){
   text.AppendLine("\r\n"+game.Title+"\r\n"+game.FilePath);
   var issues=Problems(profile,game.FilePath);
   text.AppendLine(issues.Count==0?"\r\nNomi dei set, CRC dichiarati negli ZIP e presenza dei CHD controllati. La verifica dell'avvio conferma anche la compatibilità effettiva.":"\r\n"+String.Join("\r\n",issues));
   string original=Original(game.FilePath);
   if(original!=null)text.AppendLine("\r\nArchivio condiviso con MAME: "+original+"\r\nLa rimozione da questa sezione conserva l'originale MAME e non libera lo spazio del suo archivio.");
  }
  text.AppendLine("\r\n"+Controls(profile));
  return text.ToString();
 }
 public static string Controls(ConsoleProfile profile){
  string menu=profile.Backend=="supermodel"?"F2 apre il menu di servizio; Esc o Select + Start torna alla dashboard.":"F1 apre il menu RetroArch; Esc o Select + Start torna alla dashboard.";
  return "CREDITO E AVVIO\r\n5 o Select/Back inserisce il credito. 1, Invio o Start avvia.\r\n\r\nCOMANDI\r\nCroce o levetta sinistra e frecce per muoversi. Z/X/A/S sono i primi quattro pulsanti.\r\n"+
   (profile.Backend=="supermodel"?"Guida: levetta sinistra per sterzare, RT accelera e LT frena; da tastiera frecce e Q/W per cambiare. Nei giochi al mirino usa il mouse. Le associazioni sono in emulators/Supermodel/Config/Supermodel.ini.\r\n":"I comandi analogici e il mouse dipendono dal gioco. Dal menu Controlli puoi selezionare joypad o pistola e calibrare il puntatore nel menu di servizio del gioco.\r\n")+
   "\r\nMENU E USCITA\r\n"+menu;
 }
 public static string ShortGuide(ConsoleProfile profile){
  return "5 / Select = credito · 1 / Invio / Start = avvio\r\n"+
   (profile.Backend=="supermodel"?"F2 servizio · Esc o Select + Start esce":"F1 menu · Esc o Select + Start esce");
 }
 public static string BiosFolder(ConsoleProfile profile){
  return Store.PathIn("emulators/RetroArch-Win64/system/"+(profile.Id=="fbneo"?"fbneo":"dc"));
 }
 public static string BiosStatus(ConsoleProfile profile){
  if(profile.Backend=="supermodel")return "Firmware incluso nei set del gioco · diagnostica per i file richiesti";
  if(profile.Id=="fbneo")return "BIOS e set parent dipendono dal gioco · diagnostica per i dettagli";
  string name=profile.Id=="atomiswave"?"awbios":profile.Id;
  return (File.Exists(Path.Combine(BiosFolder(profile),name+".zip"))?"BIOS presente: ":"BIOS da importare: ")+name+".zip";
 }
 public static int ImportBios(ConsoleProfile profile,IEnumerable<string> files){
  var sources=files.Select(Path.GetFullPath).ToList();
  foreach(string file in sources){
   var set=Set(profile,file);
   if(set==null||!set.Bios)throw new InvalidDataException("BIOS non riconosciuto: "+Path.GetFileName(file));
   var contents=Crcs(file);
   var issues=BiosProblems(set,contents).ToList();
   if(issues.Count>0)throw new InvalidDataException(String.Join("\r\n",issues));
  }
  string folder=BiosFolder(profile);Directory.CreateDirectory(folder);
  foreach(string file in sources)CopyUnique(file,Path.Combine(folder,Path.GetFileName(file)));
  archives.Clear();return sources.Count;
 }
 static void CopyUnique(string source,string destination){
  if(Path.GetFullPath(source).Equals(Path.GetFullPath(destination),StringComparison.OrdinalIgnoreCase))return;
  if(File.Exists(destination)){
   using(var one=File.OpenRead(source))using(var two=File.OpenRead(destination))
    if(!System.Security.Cryptography.SHA256.HashData(one).SequenceEqual(System.Security.Cryptography.SHA256.HashData(two)))
     throw new IOException("Un file diverso è già presente: "+destination+". Conservalo o rinominalo prima di importare.");
   return;
  }
  Directory.CreateDirectory(Path.GetDirectoryName(destination));
  string pending=destination+".import-"+Guid.NewGuid().ToString("N");
  try{File.Copy(source,pending);File.Move(pending,destination);}
  finally{if(File.Exists(pending))File.Delete(pending);}
 }
 public static int Import(ConsoleProfile profile,IEnumerable<string> sources){
  int count=0;
  foreach(string source in sources.Select(Path.GetFullPath).Distinct(StringComparer.OrdinalIgnoreCase)){
   var set=Set(profile,source);
   if(set==null||set.Bios)throw new InvalidDataException("Seleziona lo ZIP originale di un gioco supportato. Per i BIOS usa Importa BIOS.");
   string destination=Path.Combine(ConsoleLibrary.RomFolder(profile),Path.GetFileName(source));
   var bundle=RequiredSets(profile,set,new HashSet<string>(StringComparer.OrdinalIgnoreCase)).ToList();
   foreach(var required in bundle){
    string nearby=Path.Combine(Path.GetDirectoryName(source),required.Name+".zip");
    if(File.Exists(nearby)){
     string target=required.Bios?Path.Combine(BiosFolder(profile),required.Name+".zip"):Path.Combine(ConsoleLibrary.RomFolder(profile),required.Name+".zip");
     bool existed=File.Exists(target);CopyUnique(nearby,target);if(!existed)count++;
    }
    foreach(string disk in required.Disks){
     string relative=disk+".chd";
     string original=Path.Combine(Path.GetDirectoryName(source),relative);
     if(File.Exists(original)){string target=Path.Combine(ConsoleLibrary.RomFolder(profile),relative);bool existed=File.Exists(target);CopyUnique(original,target);if(!existed)count++;}
    }
   }
   if(!File.Exists(destination)){CopyUnique(source,destination);count++;}
  }
  archives.Clear();return count;
 }
 public static string Original(string file){
  var links=Store.Read("arcade-links.json",new Dictionary<string,string>());
  string original;
  return links.TryGetValue(Path.GetRelativePath(Store.Root,file).Replace('\\','/'),out original)&&File.Exists(Store.PathIn(original))?Store.PathIn(original):null;
 }
 public static bool SharedStorage(string file){
  if(Original(file)!=null)return true;
  string relative=Path.GetRelativePath(Store.Root,file).Replace('\\','/');
  return Store.Read("arcade-links.json",new Dictionary<string,string>()).Any(link=>
   String.Equals(link.Value,relative,StringComparison.OrdinalIgnoreCase)&&File.Exists(Store.PathIn(link.Key)));
 }
 public static void Prepare(ConsoleProfile profile){
  if(profile.Backend!="supermodel")return;
  string config=Store.PathIn("emulators/Supermodel/Config/Supermodel.ini");
  bool xbox=ConsoleLibrary.XboxConnected();
  var values=new Dictionary<string,string>{
   {"InputStart1","KEY_RETURN,KEY_1,JOY1_BUTTON"+(xbox?8:Store.Pref.Start)},
   {"InputCoin1","KEY_5,JOY1_BUTTON"+(xbox?7:Store.Pref.Coin)},
   {"InputTestA","KEY_F2"},{"InputServiceA","KEY_F3"},
   {"InputPunch","KEY_Z,JOY1_BUTTON1"},{"InputKick","KEY_X,JOY1_BUTTON2"},
   {"InputGuard","KEY_A,JOY1_BUTTON3"},{"InputEscape","KEY_S,JOY1_BUTTON4"},
   {"InputBeat","KEY_Z,JOY1_BUTTON1"},{"InputCharge","KEY_X,JOY1_BUTTON2"},
   {"InputJump","KEY_A,JOY1_BUTTON3"},{"InputShift","KEY_S,JOY1_BUTTON4"},
   {"InputShortPass","KEY_Z,JOY1_BUTTON1"},{"InputLongPass","KEY_X,JOY1_BUTTON2"},{"InputShoot","KEY_A,JOY1_BUTTON3"},
   {"InputSteering","JOY1_XAXIS"},{"InputSteeringLeft","KEY_LEFT"},{"InputSteeringRight","KEY_RIGHT"},
   {"InputAccelerator","KEY_UP,JOY1_RZAXIS_POS"},{"InputBrake","KEY_DOWN,JOY1_ZAXIS_POS"},
   {"InputGearShiftUp","KEY_W,JOY1_BUTTON6"},{"InputGearShiftDown","KEY_Q,JOY1_BUTTON5"}
  };
  // Credit and Start follow the dashboard's controller selection on each launch.
  // Other input edits in the INI remain effective after the initial baseline.
  string marker=Store.PathIn("frontend/data/supermodel-input-configured.txt");
  if(File.Exists(config)&&File.Exists(marker)){
   ConsoleLibrary.SetIni(config,"Global","InputStart1","\""+values["InputStart1"]+"\"");
   ConsoleLibrary.SetIni(config,"Global","InputCoin1","\""+values["InputCoin1"]+"\"");
   return;
  }
  // The distributed INI spells its section [ Global ]. Normalize that header
  // before updating keys, so the input parser sees one global section.
  if(File.Exists(config))File.WriteAllText(config,System.Text.RegularExpressions.Regex.Replace(File.ReadAllText(config),@"(?m)^\[\s*Global\s*\]\s*$","[Global]"));
  foreach(var value in values)ConsoleLibrary.SetIni(config,"Global",value.Key,"\""+value.Value+"\"");
  File.WriteAllText(marker,"Configurazione iniziale Luxgraph. Le modifiche successive al file INI vengono conservate.");
 }
 public static List<string> LaunchArguments(ConsoleProfile profile,string file){
  return new List<string>{file,"-input-system="+(ConsoleLibrary.XboxConnected()?"xinput":"dinput"),"-res=1280,960",Store.Pref.Fullscreen?"-fullscreen":"-window"};
 }
 public static async System.Threading.Tasks.Task WatchExit(Process process,System.Threading.CancellationToken cancel){
  try{
   while(!process.HasExited){
    if(ConsoleLibrary.ArcadeExitPressed()&&process.CloseMainWindow())return;
    await System.Threading.Tasks.Task.Delay(100,cancel);
   }
  }catch(OperationCanceledException){}catch(InvalidOperationException){}
 }
}
