using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Windows.Forms;

// A bounded header check, not a substitute for chdman verify.
public static class ChdIntegrity {
 sealed class Entry { public long Length,Ticks; public string Error; }
 static readonly Dictionary<string,Entry> cache=new Dictionary<string,Entry>(StringComparer.OrdinalIgnoreCase);
 static readonly object gate=new object();
 static uint U32(byte[] b,int p){return ((uint)b[p]<<24)|((uint)b[p+1]<<16)|((uint)b[p+2]<<8)|b[p+3];}
 static ulong U64(byte[] b,int p){return ((ulong)U32(b,p)<<32)|U32(b,p+4);}
 public static void Clear(){lock(gate)cache.Clear();}
 public static string Error(Game game){return game!=null&&(game.System=="ps1"||game.System=="ps2")?Error(game.FilePath):null;}
 public static string Error(string file,bool fresh=false){
  if(String.IsNullOrEmpty(file)||!Path.GetExtension(file).Equals(".chd",StringComparison.OrdinalIgnoreCase))return null;
  try{
   var info=new FileInfo(file);if(!info.Exists)return null;
   Entry found;lock(gate)if(!fresh&&cache.TryGetValue(info.FullName,out found)&&found.Length==info.Length&&found.Ticks==info.LastWriteTimeUtc.Ticks)return found.Error;
   string problem=Inspect(file);
   string message=problem==null?null:Path.GetFileName(file)+"\r\n\r\n"+problem+"\r\n\r\nAttendi la fine di eventuali copie o trasferimenti, oppure ripristina una copia integra del disco. Poi premi Aggiorna libreria. Il controllo dell'intestazione non sostituisce una verifica completa dei dati.";
   lock(gate){if(cache.Count>=256)cache.Clear();cache[info.FullName]=new Entry{Length=info.Length,Ticks=info.LastWriteTimeUtc.Ticks,Error=message};}
   return message;
  }catch(IOException){return "Impossibile leggere il CHD: "+Path.GetFileName(file)+". Il file potrebbe essere ancora in copia o in uso esclusivo. Riprova a trasferimento terminato.";}
   catch(UnauthorizedAccessException){return "Accesso negato al CHD: "+Path.GetFileName(file)+". Verifica i permessi della cartella.";}
 }
 static string Inspect(string file){
  using(var input=new FileStream(file,FileMode.Open,FileAccess.Read,FileShare.ReadWrite|FileShare.Delete)){
   long size=input.Length;var b=new byte[124];int count=0;
   while(count<b.Length){int read=input.Read(b,count,b.Length-count);if(read==0)break;count+=read;}
   if(count<16)return "CHD incompleto: il file è troppo corto per contenere un'intestazione.";
   if(Encoding.ASCII.GetString(b,0,8)!="MComprHD")return b.Take(8).All(v=>v==0)?"Intestazione CHD assente: i primi byte sono azzerati. L'immagine è incompleta o danneggiata.":"Il file non contiene l'intestazione di un CHD: l'estensione .chd da sola non identifica un'immagine valida.";
   uint header=U32(b,8),version=U32(b,12);
   if(header<16||header>4096||header>(ulong)size||version==0)return "Intestazione CHD non coerente o troncata.";
   if(version==5){
    if(header!=124||count<124)return "Intestazione CHD versione 5 incompleta o danneggiata.";
    ulong logical=U64(b,32),map=U64(b,40),metadata=U64(b,48);
    if(map>=(ulong)size&&map!=0)return "CHD incompleto: la mappa dei blocchi indicata nell'intestazione è oltre la fine del file.";
    if(metadata>=(ulong)size&&metadata!=0)return "CHD incompleto: i metadati indicati nell'intestazione sono oltre la fine del file.";
    if(logical==0||U32(b,56)==0||U32(b,60)==0)return "Intestazione CHD non coerente: dimensioni del disco o dei blocchi non valide.";
   }
   return null;
  }
 }
}

public partial class ArcadeDesk {
 public void RunChdChecks(string fixture){
  string preferences=Store.PathIn("frontend/preferences.json"),original=File.ReadAllText(preferences);
  var report=new StringBuilder();
  try{
   string valid=Path.Combine(fixture,"valid.chd");if(ChdIntegrity.Error(valid,true)!=null)throw new Exception("CHD autentico rifiutato");
   string zero=Path.Combine(fixture,"zero.chd");File.WriteAllBytes(zero,new byte[4096]);
   if(ChdIntegrity.Error(zero,true)==null)throw new Exception("CHD azzerato accettato");
   string shortFile=Path.Combine(fixture,"short.chd");File.WriteAllBytes(shortFile,new byte[4]);
   if(ChdIntegrity.Error(shortFile,true)==null)throw new Exception("CHD troncato accettato");
   var broken=File.ReadAllBytes(valid);for(int i=40;i<48;i++)broken[i]=255;
   string map=Path.Combine(fixture,"map-outside.chd");File.WriteAllBytes(map,broken);
   if(ChdIntegrity.Error(map,true)==null)throw new Exception("Mappa CHD fuori file accettata");
   string replaced=Path.Combine(fixture,"replaced.chd");var content=File.ReadAllBytes(valid);File.WriteAllBytes(replaced,new byte[content.Length]);
   if(ChdIntegrity.Error(replaced)==null)throw new Exception("Cache iniziale errata");
   File.WriteAllBytes(replaced,content);File.SetLastWriteTimeUtc(replaced,DateTime.UtcNow.AddMinutes(-1));
   if(ChdIntegrity.Error(replaced)!=null)throw new Exception("Cache non aggiornata dopo sostituzione");
   report.AppendLine("CHD creato e verificato con chdman accettato; header azzerati, troncati e mappa fuori file bloccati: OK");
   report.AppendLine("Sostituzione del file: cache invalidata correttamente: OK");
   var ps2=ConsoleLibrary.Profiles.Single(p=>p.Id=="ps2");
   bool launchBlocked=false;try{ConsoleLibrary.Launch(new Game{System="ps2",Id="chd-fixture",FilePath=zero}).GetAwaiter().GetResult();}catch(InvalidDataException){launchBlocked=true;}
   if(!launchBlocked)throw new Exception("CHD non valido non bloccato prima dell'emulatore");
   bool importBlocked=false;try{ConsoleMedia.Import(ps2,new[]{zero});}catch(InvalidDataException){importBlocked=true;}
   if(!importBlocked)throw new Exception("Importazione CHD non valido non bloccata");
   report.AppendLine("Avvio e importazione bloccati prima di aprire PCSX2 o copiare il file: OK");
   var actual=Store.Games.FirstOrDefault(g=>g.System=="ps2"&&g.Title.StartsWith("FIFA World Cup"));
   if(actual!=null){
    if(ChdIntegrity.Error(actual)==null)throw new Exception("File reale FIFA non segnalato");
    Store.Pref.AutoVideo=false;timer.Stop();ShowInTaskbar=false;StartPosition=FormStartPosition.Manual;Location=new Point(-20000,-20000);Show();timer.Stop();Application.DoEvents();
    search.Clear();filter.SelectedIndex=genre.SelectedIndex=sort.SelectedIndex=0;systemPicker.SelectedItem=ps2.Name;RefreshList(actual.Id);WaitForThemeArtwork();
    if(viewCache.Status(actual)!="CHD non valido"||!rankInfo.Text.Contains("CHD non valido"))throw new Exception("Dashboard indica ancora Pronto");
    CaptureTheme("ps2-chd-invalid");report.AppendLine("FIFA reale: stato CHD non valido nella libreria e nel dettaglio: OK");
   }
   var iso=Store.Games.FirstOrDefault(g=>g.System=="ps2"&&Path.GetExtension(g.FilePath).Equals(".iso",StringComparison.OrdinalIgnoreCase));
   if(iso!=null){string identified=PlayStationDisc.Check(ps2,iso.FilePath);if(identified==null||!identified.StartsWith("PS2"))throw new Exception("ISO esistente non identificata");report.AppendLine("ISO esistente riconosciuta: "+identified);}
  }finally{Hide();File.WriteAllText(preferences,original);File.WriteAllText(Store.PathIn("frontend/logs/chd-checks.txt"),report.ToString());}
 }
}
