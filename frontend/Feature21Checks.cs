using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Windows.Forms;
public partial class ArcadeDesk {
 static void Check21(bool value,string message){if(!value)throw new Exception(message);}
 static string Put21(string file,string content){string path=Path.GetFullPath(Store.PathIn(file));Directory.CreateDirectory(Path.GetDirectoryName(path));File.WriteAllText(path,content);return path;}
 public void RunFeature21Checks(){string actual=Store.Root,fixture=Store.PathIn("frontend/logs/features21-fixture-"+Guid.NewGuid().ToString("N")),preferences=File.ReadAllText(Store.PathIn("frontend/preferences.json"));var games=Store.Games;var pref=Store.Pref;var report=new StringBuilder();try{
  Store.Pref.AutoVideo=false;timer.Stop();ShowInTaskbar=false;StartPosition=FormStartPosition.Manual;Location=new Point(-20000,-20000);Show();timer.Stop();Application.DoEvents();search.Clear();genre.SelectedIndex=filter.SelectedIndex=sort.SelectedIndex=0;systemPicker.SelectedItem="Commodore 64";RefreshList();if(visibleGames.Count<2){systemPicker.SelectedIndex=0;RefreshList();}SetCoverView(true);ChooseLibraryIndex(0);ChooseBatchIndex(1,true);Check21(list.SelectedIndices.Count==2,"Selezione multipla copertine");SetCoverView(false);Check21(list.SelectedIndices.Count==2,"Cambio vista perde selezione");using(var dialog=CreateRemovalDialog(new RemovalPlan{Game=new Game{Title="Due giochi dimostrativi"}},()=>{throw new Exception("Test non deve cancellare giochi reali");},null,"Gioco uno\r\nGioco due")){Check21(dialog.AcceptButton==dialog.CancelButton,"Invio non deve eliminare");}CaptureTheme("features21-selection");
  var watch=Stopwatch.StartNew();SelectAllLibrary();watch.Stop();Check21(list.SelectedIndices.Count==visibleGames.Count,"Selezione tutti incompleta");report.AppendLine("Selezione tutti: "+visibleGames.Count+" titoli, "+watch.ElapsedMilliseconds+" ms; cambio icone/testo conserva la selezione; Invio annulla: OK");
  ChooseLibraryIndex(0);ChooseBatchIndex(visibleGames.Count-1,true);
  var savedIds=new HashSet<string>(list.SelectedIndices.Cast<int>().Select(i=>visibleGames[i].Id));
  Check21(list.HeaderStyle==ColumnHeaderStyle.Clickable,"Colonne non cliccabili");
  foreach(int col in new[]{2,0,3,4,1}){
   for(int direction=0;direction<2;direction++){
    ClickOrder(col);
    Check21(sort.SelectedIndex==(direction==0?ascending[col]:descending[col]),"Direzione errata");
    Check21(savedIds.SetEquals(list.SelectedIndices.Cast<int>().Select(i=>visibleGames[i].Id)),"Selezione cambiata dopo ordinamento");
    if(col==1)Check21(visibleGames.SequenceEqual(direction==0?visibleGames.OrderBy(g=>g.Title,StringComparer.CurrentCultureIgnoreCase):visibleGames.OrderByDescending(g=>g.Title,StringComparer.CurrentCultureIgnoreCase)),"Ordine titoli errato");
   }
  }
  report.AppendLine("5 colonne, 2 direzioni, selezione per ID: OK");
  foreach(string sys in new[]{"dos","dreamcast"})foreach(int mode in new[]{0,1,2}){
   var argsCrt=new List<string>();string appendCrt="base";
   ConsoleLibrary.ApplyDosCrt(ConsoleLibrary.Profiles.First(q=>q.Id==sys),mode,argsCrt,ref appendCrt);
   bool active=sys=="dos"&&mode>0;
   Check21(active?argsCrt.Count==2&&argsCrt[0]=="--set-shader"&&argsCrt[1].EndsWith(mode==1?"full.slangp":"17.slangp")&&appendCrt.EndsWith("dos-crt.cfg"):argsCrt.Count==0&&appendCrt=="base","Scelta CRT");
  }
  Check21(new JsonCodec().Deserialize<Preferences>("{}").DosCrtMode==0,"CRT predefinito");
  report.AppendLine("CRT opzionale PC DOS, due dimensioni, disattivazione e isolamento: OK");
  Check21(Ranking.All.Select(r=>r.SystemId).Distinct().Count()==22,"Sistemi nelle classifiche");
  foreach(var board in Ranking.All){board.Ensure();Check21(board.Titles.Count>0&&board.Titles.All(t=>!String.IsNullOrWhiteSpace(t.Title)),"Classifica vuota");}
  var dosRank=Ranking.All.Single(r=>r.SystemId=="dos");ApplyRanking(dosRank,null);Check21(filter.Text==dosRank.Chart.Name&&systemPicker.Text=="PC DOS","Filtro classifica PC DOS");
  report.AppendLine("Classifiche: "+Ranking.All.Count+" elenchi su 22 sistemi e filtro PC DOS OK");
  Hide();Store.Root=fixture;Store.Pref=new Preferences();Store.Games=new List<Game>();Directory.CreateDirectory(Store.Home);
  var testProfile=ConsoleLibrary.Profiles.First(p=>p.Id=="c64");
  string sample=new string('a',10000),rom=Put21("in/a/Test.d64",sample),renamed=Put21("in/b/Renamed.d64",sample),variant=Put21("in/c/Test.d64",sample.Substring(0,9999)+"b");
  Check21(ConsoleLibrary.Import(testProfile,new[]{rom,renamed,variant})==2,"Stesso contenuto o variante con nome e dimensioni uguali");
  Check21(ConsoleLibrary.Import(testProfile,new[]{rom,variant})==0,"Reimportazione ROM");
  var archivePath=Store.PathIn("in/test.zip");
  using(var zip=System.IO.Compression.ZipFile.Open(archivePath,System.IO.Compression.ZipArchiveMode.Create)){
   using(var sw=new StreamWriter(zip.CreateEntry("game.d64").Open()))sw.Write(sample);
   using(var sw=new StreamWriter(zip.CreateEntry("game2.d64").Open()))sw.Write("unique");
  }
  Check21(ConsoleLibrary.Import(testProfile,new[]{archivePath})==1&&ConsoleLibrary.Import(testProfile,new[]{archivePath})==0,"ZIP misto");
  var dcRar=ConsoleLibrary.Profiles.First(p=>p.Id=="dreamcast");
  string dcConfig=ConsoleLibrary.AppendConfigs(dcRar).Split('|').Last();
  Check21(Path.GetFileName(dcConfig)=="dreamcast-input.cfg"&&ConsoleLibrary.Profiles.Where(q=>q.Id!="dreamcast").All(q=>!ConsoleLibrary.AppendConfigs(q).Contains("dreamcast-input.cfg")),"Profilo Dreamcast separato");
  var dcLines=File.ReadAllLines(Path.Combine(actual,"frontend","dreamcast-input.cfg"));
  Check21(new[]{"up","down","left","right"}.All(dir=>dcLines.Contains("input_player1_"+dir+"_axis = \"nul\""))&&dcLines.Contains("input_player1_analog_dpad_mode = \"0\""),"Assi digitali Dreamcast");
  report.AppendLine("Dreamcast P1, profilo separato e assi digitali disattivati: OK");
  string goodRar=Store.PathIn("in/test DC.RAR"),badRar=Store.PathIn("in/partial.rar");
  File.WriteAllBytes(goodRar,Convert.FromBase64String("UmFyIRoHAM+QcwAADQAAAAAAAAB3D3QAgC0AIQAAACEAAAACQRe6oQAAIVQUMA0AIAAAAGRhdGEvZGlzYy5nZGkxDQoxIDAgNCAyMzUyICJ0cmFjayBvbmUuYmluIiAwDQr4KnQAgDIACQAAAAkAAAACA2qYKwAAIVQUMBIAIAAAAGRhdGEvdHJhY2sgb25lLmJpbnRlc3QtZGF0YcQ9ewBABwA="));
  File.WriteAllBytes(badRar,Convert.FromBase64String("UmFyIRoHAM+QcwAADQAAAAAAAAB3D3QAgC0AIQAAACEAAAACQRe6oQAAIVQUMA0AIAAAAGRhdGEvZGlzYy5nZGkxDQoxIDAgNCAyMzUyICJ0cmFjayBvbmUuYmluIiAwDQrEPXsAQAcA"));
  var rarErrors=new List<string>();
  Check21(ConsoleMedia.Import(dcRar,new[]{badRar,goodRar,goodRar},null,rarErrors)==2&&rarErrors.Count==1&&ConsoleMedia.Import(dcRar,new[]{goodRar})==0&&ConsoleMedia.ScanFiles(dcRar).Count()==1&&File.Exists(goodRar),"Dreamcast RAR");
  report.AppendLine("Dreamcast RAR, GDI, traccia mancante, doppioni e originale: OK");
  var dos7=ConsoleLibrary.Profiles.First(p=>p.Id=="dos");
  var gp2cfg=File.ReadAllLines(Path.Combine(actual,"frontend","gp2-input.cfg"));
  Check21(ConsoleLibrary.IsDosGp2(dos7,"Grand Prix 2 (1996).zip")&&!ConsoleLibrary.IsDosGp2(dcRar,"GP2.zip")&&!ConsoleLibrary.IsDosGp2(dos7,"Grand Prix 20.zip")&&new[]{"left","right","up","down"}.All(dir=>gp2cfg.Contains("input_player1_"+dir+"_axis = \"nul\"")),"GP2: isolamento sterzo");
  report.AppendLine("GP2 DOS, sterzo e croce separati: OK");
  string seven=Store.PathIn("in/prova DOS.7Z");
  File.WriteAllBytes(seven,Convert.FromBase64String("N3q8ryccAAQgv+ct8AIAAAAAAAAhAAAAAAAAADwO94HgBMoCkV0AXAC8DINuwMub2wqpROR2GqrCjiduIEbD67AS3jSL23e4cp+Lv/TDL9eMw6R5OUTEjDU7/YdlHKVPcDd4udcwxunMFad7Vou4f57rGfSgRRUlzN8paCC1yowRKc5mDzgroHwJw8DWqqsKgn9RjDth36uvJ7GZYb9nU7cZryVvH8Z78FV+o0uY6NINmEQ/Lfc7rWo/rzdck6F+9DTbc5xsmgAKz6fWwSG4s1zObU46Pxrx43VWu4sW1r9ZCCmEHc8VPGXdWyTsQv9Qnfnb3hRQb9FOQ6uLu+dj9bpAu2MHBTqHS/8mc/evrijkCHeFubIvGY3tJLmX9x1QFMU/+r1hw1ZApS7hcqEGxt5UuxHShBgjKF22IsDP6rGSeXC+cPxuTWae+Va0tvgnwxvtoNpMa2MuHyxld7txIzdjc15aD7U8sWRDDndJDDQcPCHCHaJGAlEw8GyKW38tXIdCkvrB8nQvBcAfflHuTAflu9SLRxpmjJbxM427Fw0PqPApM8SizZz2KHmDXCbeOG2E6kmdCLIIiSMP8vG3YJOhNKNHueKCI0IFlvY/t6kx+SrK3LmOLcmIPEWfzsowRbHiLLpVeuJ78F5wyzPHbLbnyGRKP0Z9j8JgxmYHWAH2tg26XsQaBBtQIxWGlEieoR0w3hUIgy8hY10onTQA3IVfa1hLgFD+2B8X+dZ1r//wBlMfKVoayo8cSYYurxq6t7bRrYY8yEtxCuVCweUu7cth4jZqVRMVyJkjNf8ZZYIkG1vIWZ49DSMUyKqbKfVL2iBkwa1SqxpiCiKe4TUdTl5RESqpm7JbiTkgNoGGsq2W/x4yTwyPe4PvAK1RgQFsqFVM9s4QvfDN3YzPAWAKFLppreWcBTwAAAAAgTMHrg/VRjZDVmwpH0gdmrW3YsQwDtRVBEb6IxvSiqqWNUcyRM+VnXI0J+Xt3C4uGnkJif9BGnHeuX5SjO4MMHWkLHNCxvkFLhsGMSeG4+8CZ5NJthcGgpkBCVcABwsBAAEjAwEBBV0AEAAADGYKASznfRIAAA=="));
  Check21(ConsoleLibrary.Import(dos7,new[]{seven})==1&&ConsoleLibrary.Import(dos7,new[]{seven})==0,"Conversione DOS 7Z e doppioni");
  using(var z=System.IO.Compression.ZipFile.OpenRead(Path.Combine(ConsoleLibrary.RomFolder(dos7),"prova DOS.zip")))
   Check21(z.Entries.Count==2&&z.GetEntry("ORBIT.COM")!=null&&z.GetEntry("RAIN.COM")!=null&&File.Exists(seven),"Contenuto 7Z");
  report.AppendLine("DOS 7Z, archivio originale, contenuto e reimportazione: OK");
  var ps=ConsoleLibrary.Profiles.First(p=>p.Id=="ps1");
  string cue=Put21("in/Disc.cue","FILE \"Track.bin\" BINARY\n");Put21("in/Track.bin","track");
  Check21(ConsoleLibrary.Import(ps,new[]{cue})==2&&ConsoleLibrary.Import(ps,new[]{cue})==0,"Tracce CUE");
  string copy=Put21("console-roms/c64/Test (3)/Test.d64",sample);
  var copies=ConsoleMedia.ExtraCopies(ConsoleLibrary.Scan().Where(g=>g.System=="c64"));
  Check21(copies.Count==1&&String.Equals(copies[0].FilePath,copy,StringComparison.OrdinalIgnoreCase),"Ricerca copie esistenti");  report.AppendLine("Importazione ripetuta, file rinominato, variante della stessa dimensione, ZIP, CUE e ricerca copie: OK");
  string a=Put21("console-roms/ps1/Pack/A.m3u","Disc 1.cue\nDisc 2.cue"),b=Put21("console-roms/ps1/Pack/B.m3u","Disc 2.cue");string c1=Put21("console-roms/ps1/Pack/Disc 1.cue","FILE \"Track 1.bin\" BINARY\n"),t1=Put21("console-roms/ps1/Pack/Track 1.bin","one"),c2=Put21("console-roms/ps1/Pack/Disc 2.cue","FILE \"Track 2.bin\" BINARY\n"),t2=Put21("console-roms/ps1/Pack/Track 2.bin","two");string outside=Put21("originals/source.iso","original"),bios=Put21("emulators/RetroArch-Win64/system/scph5502.bin","bios"),card=Put21("emulators/PCSX2/memcards/shared.ps2","saves");Store.Games=ConsoleLibrary.Scan();var first=Store.Games.First(g=>g.FilePath==a);var second=Store.Games.First(g=>g.FilePath==b);string save=Put21("console-saves/SwanStation/A.srm","save");
  var one=GameRemoval.BuildBatch(new[]{first});Check21(one.Blocked==null&&!one.Files.Any(f=>f.Path==t2),"Disco condiviso con gioco non selezionato esposto");var both=GameRemoval.BuildBatch(new[]{first,second});Check21(both.Blocked==null&&both.Files.Count(f=>f.Path==t2)==1,"Condivisione selezionati non deduplicata");File.AppendAllText(t1,"changed");bool stale=false;try{GameRemoval.ExecuteBatch(both);}catch(IOException){stale=true;}Check21(stale&&File.Exists(a)&&File.Exists(b)&&File.Exists(t2),"Piano modificato deve bloccare prima della prima cancellazione");both=GameRemoval.BuildBatch(new[]{first,second});bool locked=false;using(var handle=new FileStream(t1,FileMode.Open,FileAccess.Read,FileShare.Read)){try{GameRemoval.ExecuteBatch(both);}catch(IOException){locked=true;}}Check21(locked&&File.Exists(a)&&File.Exists(t2),"File bloccato causa cancellazione parziale");both=GameRemoval.BuildBatch(new[]{first,second});long removed=GameRemoval.ExecuteBatch(GameRemoval.WithoutPersonal(both));Check21(removed>0&&!File.Exists(a)&&!File.Exists(b)&&!File.Exists(c1)&&!File.Exists(t1)&&!File.Exists(c2)&&!File.Exists(t2)&&File.Exists(save)&&File.Exists(outside)&&File.Exists(bios)&&File.Exists(card),"Rimozione in blocco o conservazione dati errata");report.AppendLine("Rimozione M3U/CUE/BIN: dipendenze esterne protette, file duplicati rimossi una volta; piani obsoleti e file bloccati fermati prima della cancellazione; BIOS, originali e salvataggi conservati: OK");
  string parent=Put21("roms/parent.zip","parent"),clone=Put21("roms/clone.zip","clone");var pg=new Game{Id="parent",Title="Parent",Modern=true};var cg=new Game{Id="clone",Title="Clone",Parent="parent",Modern=true};Store.Games.AddRange(new[]{pg,cg});Check21(GameRemoval.BuildBatch(new[]{pg}).Blocked!=null,"Parent richiesto da gioco non selezionato eliminabile");var pair=GameRemoval.BuildBatch(new[]{pg,cg});Check21(pair.Blocked==null,"Parent e clone selezionati non rimovibili insieme");GameRemoval.ExecuteBatch(pair);Check21(!File.Exists(parent)&&!File.Exists(clone),"Parent e clone rimasti");report.AppendLine("MAME parent e clone: dipendenza conservata fuori selezione; rimossi insieme quando selezionati entrambi: OK");
  string ini=Put21("emulators/PCSX2/inis/PCSX2.ini","[InputSources]\r\nSDL = false\r\n[Pad1]\r\nType = None\r\n[EmuCore/GS]\r\nRenderer = 12\r\n");Ps2Input.Apply(ini,2,false);string config=File.ReadAllText(ini);Check21(config.Contains("Cross = XInput-2/A")&&config.Contains("Cross = Keyboard/Z")&&config.Contains("XInput = true")&&config.Contains("Type = DualShock2")&&config.Contains("Renderer = 12")&&!config.Contains("XInput-0/"),"Mapping Xbox360 porta2 o impostazioni estranee errati");Check21(Ps2Input.Choose(new[]{2},-1)==2&&Ps2Input.Choose(new[]{0,3},3)==3&&Ps2Input.Choose(new int[0],-1)==0,"Selezione slot XInput");report.AppendLine("PS2: configurazione controller 1 completa su XInput-2, tastiera e renderer conservati; selezione automatica/manuale della porta: OK. Prova fisica da fare con joypad collegato.");
  var release=new UpdateRelease{Available=true,Version="2.1.0",InstallerFileId="abcdefghijklmnop",Sha256=new string('a',64),Size=2048};ProgramUpdates.Validate(release);Check21(ProgramUpdates.Newer("2.1.0","2.0.0")&&!ProgramUpdates.Newer("2.0.0","2.1.0"),"Confronto versioni");bool mismatch=false;try{ProgramUpdates.Verify(2048,new string('b',64),release);}catch(Exception){mismatch=true;}Check21(mismatch,"Hash errato accettato");bool external=false;try{ProgramUpdates.FileId("https://evil.example/file/d/abcdefghijklmnop");}catch(Exception){external=true;}Check21(external&&!ProgramUpdates.Installed,"Sorgente esterna o raccolta originale accettata");report.AppendLine("Aggiornamenti: versioni precedenti ignorate, sorgenti esterne rifiutate, SHA256 difforme rifiutato, raccolta originale esclusa dall'installazione automatica: OK");
 }finally{Hide();Store.Root=actual;Store.Games=games;Store.Pref=pref;File.WriteAllText(Store.PathIn("frontend/preferences.json"),preferences);File.WriteAllText(Store.PathIn("frontend/logs/features21-checks.txt"),report.ToString());if(Directory.Exists(fixture)&&Path.GetFullPath(fixture).StartsWith(Path.Combine(actual,"frontend","logs","features21-fixture-"),StringComparison.OrdinalIgnoreCase))Directory.Delete(fixture,true);}}
}
