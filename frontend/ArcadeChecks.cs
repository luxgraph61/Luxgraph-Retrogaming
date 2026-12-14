using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;

public partial class ArcadeDesk {
 [DllImport("kernel32.dll",CharSet=CharSet.Unicode,SetLastError=true)]static extern bool CreateHardLink(string target,string source,IntPtr unused);
 static void ArcadeAssert(bool condition,string message){if(!condition)throw new Exception(message);}
 static ArcadeRom TestZip(string file,string name,byte[] data){
  Directory.CreateDirectory(Path.GetDirectoryName(file));
  using(var zip=ZipFile.Open(file,ZipArchiveMode.Create))using(var stream=zip.CreateEntry(name).Open())stream.Write(data,0,data.Length);
  using(var zip=ZipFile.OpenRead(file))return new ArcadeRom{Name=name,Crc=zip.Entries[0].Crc32.ToString("x8"),Size=data.Length};
 }
 static void ArcadeFileChecks(StringBuilder report){
  string originalRoot=Store.Root;var originalGames=Store.Games;var originalPref=Store.Pref;
  try{
   Store.Root=Path.Combine(originalRoot,"frontend/logs/arcade-setup/fixture-"+Guid.NewGuid().ToString("N"));
   Directory.CreateDirectory(Store.Home);Directory.CreateDirectory(Store.PathIn("frontend/data"));
   Store.Pref=new Preferences();Store.Games=new List<Game>();
   var profile=ConsoleLibrary.Profiles.Single(p=>p.Id=="fbneo");
   string source=Store.PathIn("sources");
   var parentRom=TestZip(Path.Combine(source,"parent.zip"),"parent.bin",new byte[]{1,2,3});
   var childRom=TestZip(Path.Combine(source,"child.zip"),"child.bin",new byte[]{4,5,6});
   var biosRom=TestZip(Path.Combine(source,"neogeo.zip"),"region.bin",new byte[]{7,8,9});
   var common=new List<ArcadeRom>();
   using(var zip=ZipFile.Open(Path.Combine(source,"neogeo.zip"),ZipArchiveMode.Update)){
    byte value=42;foreach(string name in new[]{"sm1.sm1","sfix.sfix","000-lo.lo"})using(var stream=zip.CreateEntry(name).Open())stream.WriteByte(value++);
   }
   using(var zip=ZipFile.OpenRead(Path.Combine(source,"neogeo.zip")))common=zip.Entries.Skip(1).Select(e=>new ArcadeRom{Name=e.Name,Crc=e.Crc32.ToString("x8"),Size=e.Length}).ToList();
   var sets=new Dictionary<string,ArcadeSet>{
    {"parent",new ArcadeSet{Name="parent",Title="Parent",Roms=new List<ArcadeRom>{parentRom}}},
    {"child",new ArcadeSet{Name="child",Title="Child",Dependencies=new List<string>{"parent","neogeo"},Roms=new List<ArcadeRom>{childRom},Disks=new List<string>{"child/disc"}}},
    {"neogeo",new ArcadeSet{Name="neogeo",Bios=true,Roms=common.Concat(new[]{biosRom}).ToList()}}
   };
   var catalog=new ArcadeCatalog();catalog.Systems[profile.Id]=sets;
   File.WriteAllText(Store.PathIn("frontend/data/arcade-catalog.json"),Store.Json.Serialize(catalog));ArcadeSupport.Reload();
   Directory.CreateDirectory(Path.Combine(source,"child"));File.WriteAllText(Path.Combine(source,"child/disc.chd"),"test disc");
   ArcadeSupport.Import(profile,new[]{Path.Combine(source,"child.zip")});
   string child=Path.Combine(ConsoleLibrary.RomFolder(profile),"child.zip");
   ArcadeAssert(ArcadeSupport.Problems(profile,child).Count==0,"Importazione bundle incompleta");
   ArcadeAssert(File.Exists(Path.Combine(ConsoleLibrary.RomFolder(profile),"child/disc.chd")),"CHD non copiato nella sottocartella");
   ArcadeAssert(ArcadeSupport.ScanFiles(profile).Count()==2,"BIOS esposto come gioco");
   string conflicting=Store.PathIn("conflicting/child.zip");TestZip(conflicting,"wrong.bin",new byte[]{99});
   bool refused=false;try{ArcadeSupport.Import(profile,new[]{conflicting});}catch(IOException){refused=true;}
   ArcadeAssert(refused&&ArcadeSupport.Problems(profile,child).Count==0,"Sovrascrittura di archivio diverso");
   string bios=Path.Combine(ConsoleLibrary.BiosFolder(profile),"neogeo.zip");
   using(var zip=ZipFile.Open(bios,ZipArchiveMode.Update))zip.GetEntry("sm1.sm1").Delete();
   ArcadeSupport.Reload();ArcadeAssert(ArcadeSupport.Problems(profile,child).Any(s=>s.Contains("sm1.sm1")),"BIOS comune mancante non rilevato");
   bool biosRefused=false;try{ArcadeSupport.ImportBios(profile,new[]{bios});}catch(InvalidDataException){biosRefused=true;}
   ArcadeAssert(biosRefused,"Import BIOS incompleto accettato");
   string linked=Path.Combine(ConsoleLibrary.RomFolder(profile),"linked.zip");
   ArcadeAssert(GameRemoval.Safe(linked)&&CreateHardLink(linked,Path.Combine(source,"parent.zip"),IntPtr.Zero),"Creazione link di prova non riuscita");
   sets["linked"]=new ArcadeSet{Name="linked",Title="Shared",Roms=new List<ArcadeRom>{parentRom}};
   File.WriteAllText(Store.PathIn("frontend/data/arcade-catalog.json"),Store.Json.Serialize(catalog));ArcadeSupport.Reload();
   Store.Save("arcade-links.json",new Dictionary<string,string>{{"arcade-roms/fbneo/linked.zip","sources/parent.zip"}});
   Store.Games=ConsoleLibrary.Scan();
   var sharedGame=Store.Games.Single(g=>g.FilePath==linked);var plan=GameRemoval.Build(sharedGame,false);
   ArcadeAssert(plan.Blocked==null&&plan.Bytes==0&&plan.Files.Any(f=>f.SharedStorage),"Stima spazio condiviso errata");
   GameRemoval.Execute(plan);
   ArcadeAssert(!File.Exists(linked)&&File.Exists(Path.Combine(source,"parent.zip")),"Rimozione link ha intaccato l'originale");
   var childGame=ConsoleLibrary.Scan().Single(g=>g.FilePath==child);var childPlan=GameRemoval.Build(childGame,false);
   ArcadeAssert(childPlan.Blocked==null&&!childPlan.Files.Any(f=>f.Path==bios),"BIOS incluso nella rimozione");
   GameRemoval.Execute(childPlan);ArcadeAssert(File.Exists(bios)&&File.Exists(Path.Combine(ConsoleLibrary.RomFolder(profile),"parent.zip")),"Dipendenze condivise rimosse");
   report.AppendLine("Bundle ZIP/parent/BIOS/CHD, conflitti, BIOS obsoleto, rimozione link e dipendenze: OK");
  }finally{Store.Root=originalRoot;Store.Games=originalGames;Store.Pref=originalPref;ArcadeSupport.Reload();Discovery.Load();}
 }
 public void RunArcadeChecks(){
  string pref=Store.PathIn("frontend/preferences.json"),saved=File.ReadAllText(pref);var report=new StringBuilder();
  try{
   ArcadeFileChecks(report);Store.Pref.AutoVideo=false;timer.Stop();ShowInTaskbar=false;StartPosition=FormStartPosition.Manual;Location=new Point(-20000,-20000);Show();timer.Stop();Application.DoEvents();
   search.Clear();filter.SelectedIndex=genre.SelectedIndex=sort.SelectedIndex=0;
   foreach(var profile in ConsoleLibrary.Profiles.Where(p=>p.Arcade)){
    ArcadeAssert(ConsoleLibrary.Installed(profile),"Emulatore mancante: "+profile.Name);
    systemPicker.SelectedItem=profile.Name;RefreshList();Application.DoEvents();
    ArcadeAssert(visibleGames.Count==Store.Games.Count(g=>g.System==profile.Id),"Filtro arcade errato: "+profile.Name);
    report.AppendLine(profile.Name+": "+visibleGames.Count+" giochi, "+visibleGames.Count(g=>ArcadeSupport.Problems(profile,g.FilePath).Count==0)+" con file compatibili");
   }
   systemPicker.SelectedItem=ConsoleLibrary.Profiles.Single(p=>p.Id=="model3").Name;RefreshList();CaptureTheme("arcade-setup/dashboard-model3");
   ArcadeAssert(Selected!=null&&verify.Text=="Diagnostica","Diagnostica arcade non disponibile");
   using(var capture=new Timer{Interval=400}){
    capture.Tick+=(s,e)=>{var dialog=OwnedForms.FirstOrDefault(f=>f.Text=="Arcade · diagnostica e comandi");if(dialog==null)return;capture.Stop();using(var bitmap=new Bitmap(dialog.Width,dialog.Height)){dialog.DrawToBitmap(bitmap,new Rectangle(Point.Empty,dialog.Size));bitmap.Save(Store.PathIn("frontend/logs/arcade-setup/diagnostics.png"));}dialog.Close();};
    capture.Start();ShowArcadeSettings(Selected);
   }
   report.AppendLine("Dashboard, anteprima e dialogo diagnostica: acquisiti");
  }finally{Hide();File.WriteAllText(pref,saved);File.WriteAllText(Store.PathIn("frontend/logs/arcade-setup/checks.txt"),report.ToString());}
 }
}
