using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

public class ConsoleProfile {public string Id,Name,Core,Backend,Engine,Label;public string[] Extensions;public int Buttons,Players=2;public bool Disc,Arcade;}
public class ConsoleInfo {public string File,Title,Description,Instructions,Genre,Source,License,Core,Year,Maker;public int Players;}
public static partial class ConsoleLibrary {
 public static readonly ConsoleProfile[] Profiles={
  new ConsoleProfile{Id="nes",Name="Nintendo NES",Label="NES",Core="fceumm_libretro.dll",Extensions=new[]{".nes"},Buttons=2},
  new ConsoleProfile{Id="snes",Name="Super Nintendo",Label="SUPER NES",Core="snes9x_libretro.dll",Extensions=new[]{".sfc",".smc"},Buttons=6},
  new ConsoleProfile{Id="megadrive",Name="Sega Mega Drive",Label="MEGA DRIVE",Core="genesis_plus_gx_libretro.dll",Extensions=new[]{".md",".gen",".bin",".smd"},Buttons=6},
  new ConsoleProfile{Id="ps1",Name="Sony PlayStation",Label="PLAYSTATION",Core="swanstation_libretro.dll",Extensions=new[]{".cue",".bin",".chd",".pbp",".m3u",".exe"},Buttons=10,Disc=true},
  new ConsoleProfile{Id="ps2",Name="Sony PlayStation 2",Label="PS2",Backend="pcsx2",Extensions=new[]{".iso",".bin",".chd",".cso",".gz",".elf"},Buttons=12,Disc=true},
  new ConsoleProfile{Id="dreamcast",Name="Sega Dreamcast",Label="DREAMCAST",Core="flycast_libretro.dll",Extensions=new[]{".cdi",".gdi",".chd",".cue",".bin",".m3u",".elf"},Buttons=6,Disc=true},
  new ConsoleProfile{Id="gamecube",Name="Nintendo GameCube",Label="GAMECUBE",Backend="dolphin",Extensions=new[]{".iso",".gcm",".rvz",".gcz",".wia",".dol",".elf"},Buttons=8,Disc=true},
  new ConsoleProfile{Id="c64",Name="Commodore 64",Label="C64",Core="vice_x64sc_libretro.dll",Extensions=new[]{".d64",".d71",".d81",".g64",".x64",".t64",".tap",".prg",".p00",".crt",".vsf",".m3u"},Buttons=1,Disc=true},
  new ConsoleProfile{Id="dos",Name="PC DOS",Label="PC DOS",Engine="DOSBox Pure",Core="dosbox_pure_libretro.dll",Extensions=new[]{".zip",".dosz",".iso",".chd",".img",".ima"},Buttons=2,Players=1},
  new ConsoleProfile{Id="spectrum",Name="Sinclair ZX Spectrum",Label="ZX SPECTRUM",Engine="Fuse",Core="fuse_libretro.dll",Extensions=new[]{".tap",".tzx",".z80",".sna",".szx",".rzx",".trd",".scl",".dsk",".dck",".ipf"},Buttons=1,Disc=true},
  new ConsoleProfile{Id="amiga",Name="Commodore Amiga",Label="AMIGA",Core="puae_libretro.dll",Extensions=new[]{".adf",".adz",".dms",".fdi",".hdf",".hdz",".lha",".m3u"},Buttons=2,Disc=true},
  new ConsoleProfile{Id="n64",Name="Nintendo 64",Label="NINTENDO 64",Engine="Mupen64Plus-Next",Core="mupen64plus_next_libretro.dll",Extensions=new[]{".z64",".n64",".v64"},Buttons=10,Players=4},
  new ConsoleProfile{Id="mastersystem",Name="Sega Master System",Label="MASTER SYS",Engine="Genesis Plus GX",Core="genesis_plus_gx_libretro.dll",Extensions=new[]{".sms",".sg"},Buttons=2},
  new ConsoleProfile{Id="pce",Name="NEC PC Engine",Label="PC ENGINE",Engine="Beetle PCE Fast",Core="mednafen_pce_fast_libretro.dll",Extensions=new[]{".pce"},Buttons=2},
  new ConsoleProfile{Id="atari2600",Name="Atari 2600",Label="ATARI 2600",Engine="Stella",Core="stella_libretro.dll",Extensions=new[]{".a26",".bin"},Buttons=1},
  new ConsoleProfile{Id="fbneo",Name="Arcade · FinalBurn Neo",Label="FINALBURN",Engine="FinalBurn Neo",Core="fbneo_libretro.dll",Extensions=new[]{".zip"},Buttons=6,Arcade=true},
  new ConsoleProfile{Id="model2",Name="Arcade · Sega Model 2",Label="MODEL 2",Engine="Supermodel · Model 2",Backend="supermodel",Extensions=new[]{".zip"},Buttons=4,Arcade=true},
  new ConsoleProfile{Id="model3",Name="Arcade · Sega Model 3",Label="MODEL 3",Engine="Supermodel · Model 3",Backend="supermodel",Extensions=new[]{".zip"},Buttons=4,Arcade=true},
  new ConsoleProfile{Id="naomi",Name="Arcade · Sega NAOMI",Label="NAOMI",Engine="Flycast",Core="flycast_libretro.dll",Extensions=new[]{".zip"},Buttons=6,Arcade=true},
  new ConsoleProfile{Id="naomi2",Name="Arcade · Sega NAOMI 2",Label="NAOMI 2",Engine="Flycast",Core="flycast_libretro.dll",Extensions=new[]{".zip"},Buttons=6,Arcade=true},
  new ConsoleProfile{Id="atomiswave",Name="Arcade · Sammy Atomiswave",Label="ATOMISWAVE",Engine="Flycast",Core="flycast_libretro.dll",Extensions=new[]{".zip"},Buttons=5,Arcade=true}
 };
 public static string EmulatorFolder{get{return Store.PathIn("emulators/RetroArch-Win64");}}
 public static string Emulator{get{return Path.Combine(EmulatorFolder,"retroarch.exe");}}
 public static bool IsConsole(Game g){return !String.IsNullOrEmpty(g.System);}
 public static string SystemName(Game g){var p=Profiles.FirstOrDefault(x=>x.Id==g.System);return p==null?"Arcade MAME":p.Name;}
 public static string RomFolder(ConsoleProfile p){return Store.PathIn((p.Arcade?"arcade-roms/":"console-roms/")+p.Id);}
 const string BeetlePsx="mednafen_psx_libretro.dll";
 public static string Core(ConsoleProfile p,Game game=null){
  string folder=Path.Combine(EmulatorFolder,"cores");
  if(p.Id=="ps1"&&game!=null&&game.ConsoleCore=="beetle-psx"){
   string beetle=Path.Combine(folder,BeetlePsx);
   if(File.Exists(beetle))return beetle;
  }
  return Path.Combine(folder,p.Core);
 }
 public static void WriteControls(){string file=Store.PathIn("frontend/retroarch.cfg");if(!File.Exists(file))return;string text=File.ReadAllText(file);var values=new Dictionary<string,string>{{"input_player1_select_btn",(Store.Pref.Coin-1).ToString()},{"input_player1_start_btn",(Store.Pref.Start-1).ToString()},{"input_enable_hotkey_btn",(Store.Pref.Coin-1).ToString()},{"input_exit_emulator_btn",(Store.Pref.Start-1).ToString()}};foreach(var value in values){string line=value.Key+" = \""+value.Value+"\"";string pattern="(?m)^"+value.Key+"[ \\t]*=[^\\r\\n]*";text=System.Text.RegularExpressions.Regex.IsMatch(text,pattern)?System.Text.RegularExpressions.Regex.Replace(text,pattern,line):text+"\r\n"+line+"\r\n";}File.WriteAllText(file,text);SyncStandaloneButtons();}
 public static List<Game> Scan(){var result=new List<Game>();var metadata=Store.Read("console-games.json",new List<ConsoleInfo>()).Concat(Store.Read("dos-games.json",new List<ConsoleInfo>())).Where(i=>!String.IsNullOrEmpty(i.File)).GroupBy(i=>i.File,StringComparer.OrdinalIgnoreCase).ToDictionary(g=>g.Key,g=>g.First(),StringComparer.OrdinalIgnoreCase);string root=Path.GetFullPath(Store.Root).TrimEnd('\\','/')+Path.DirectorySeparatorChar;
  using(var hash=SHA256.Create())foreach(var p in Profiles){string folder=RomFolder(p);Directory.CreateDirectory(folder);foreach(string file in ConsoleMedia.ScanFiles(p)){string identity=p.Id=="amiga"?AmigaDisks.Identity(file):file;string relative=(identity.StartsWith(root,StringComparison.OrdinalIgnoreCase)?identity.Substring(root.Length):Path.GetRelativePath(Store.Root,identity)).Replace('\\','/');ConsoleInfo info;metadata.TryGetValue(Path.GetRelativePath(Store.Root,file).Replace('\\','/'),out info);if(info==null)metadata.TryGetValue(relative,out info);string id="console_"+p.Id+"_"+BitConverter.ToString(hash.ComputeHash(Encoding.UTF8.GetBytes(relative.ToLowerInvariant()))).Replace("-","").Substring(0,12).ToLowerInvariant();
   var arcadeSet=p.Arcade?ArcadeSupport.Set(p,file):null;
   var original=p.Arcade?Store.Games.FirstOrDefault(g=>!IsConsole(g)&&g.Id==Path.GetFileNameWithoutExtension(file)):null;
   result.Add(new Game{Id=id,System=p.Id,FilePath=file,Title=info==null?(arcadeSet!=null?arcadeSet.Title:p.Id=="amiga"?AmigaDisks.Title(file):Path.GetFileNameWithoutExtension(file)):info.Title,Maker=info!=null&&!String.IsNullOrEmpty(info.Maker)?info.Maker:arcadeSet==null?p.Name:arcadeSet.Maker,Year=info!=null&&!String.IsNullOrEmpty(info.Year)?info.Year:arcadeSet==null?"":arcadeSet.Year,Controls=original==null?"joy":original.Controls,Buttons=p.Buttons,Players=info!=null&&info.Players>0?info.Players:p.Players,PlayersKnown=info!=null&&info.Players>0,Genre=info==null?(original!=null?Discovery.Genre(original):p.Arcade?"Arcade / non classificati":"Console / non classificati"):info.Genre,Description=info==null?null:info.Description,Instructions=info==null?null:info.Instructions,Source=info==null?null:info.Source,License=info==null?null:info.License,ConsoleCore=info==null?null:info.Core});
  }}GameMetadata.Enrich(result);return result;
 }
 public static void Refresh(){Store.Games=Store.Games.Where(g=>!IsConsole(g)).Concat(Scan()).OrderBy(g=>g.Title).ToList();Store.Save("catalog.json",Store.Games);Discovery.Load();}
 public static async Task<Tuple<int,string>> Launch(Game game){var p=Profiles.FirstOrDefault(x=>x.Id==game.System);if(p==null)throw new Exception("Console non riconosciuta.");if(!File.Exists(game.FilePath))throw new Exception("Il file ROM non è più presente nella cartella.");if(p.Id=="dos")ConsoleMedia.CheckDos(game.FilePath);else PlayStationDisc.Check(p,game.FilePath);EnsureReady(p);if(p.Arcade)ArcadeSupport.RequireReady(p,game.FilePath);Prepare(p);
  var args=LaunchArguments(p,game.FilePath,game);var info=new ProcessStartInfo(Executable(p)){WorkingDirectory=Path.GetDirectoryName(Executable(p)),UseShellExecute=false,CreateNoWindow=true,RedirectStandardOutput=true,RedirectStandardError=true};foreach(string a in args)info.ArgumentList.Add(a);
  using(var process=new Process{StartInfo=info})using(var cancel=new CancellationTokenSource()){
   process.Start();
   var stdout=process.StandardOutput.ReadToEndAsync();
   var stderr=process.StandardError.ReadToEndAsync();
   var exitWatch=p.Backend=="supermodel"?ArcadeSupport.WatchExit(process,cancel.Token):Task.CompletedTask;
   try{await process.WaitForExitAsync();}
   finally{cancel.Cancel();}
   await exitWatch;
   return Tuple.Create(process.ExitCode,(await stdout)+"\r\n"+(await stderr)+(p.Id=="amiga"?"\r\n"+AmigaSupport.Diagnosis(game):""));
  }
 }
 public static string Controls(Game game){if(game.System=="dos"&&IsGp2Name(game.FilePath))return "GRAND PRIX 2 · DOSBox Pure\r\nLevetta sinistra per sterzare, levetta destra per la visuale. Croce per i comandi digitali. Con la mappatura automatica e i comandi da tastiera originali, A del pad Xbox accelera e B frena.\r\nBlocc Scorr libera la tastiera, F11 apre il menu e F10 esce.";if(IsComputer(Profile(game)))return ComputerControls(Profile(game));if(ArcadeSupport.IsArcade(Profile(game)))return ArcadeSupport.Controls(Profile(game));if(!String.IsNullOrEmpty(Profile(game).Engine))return ExtraControls(Profile(game));if(game.System=="ps2"||game.System=="gamecube")return StandaloneControls(game);var sb=new StringBuilder();sb.AppendLine(SystemName(game));sb.AppendLine("\r\nAVVIO");sb.AppendLine("Le console non richiedono crediti. Premi Start sul joypad (pulsante "+Store.Pref.Start+") oppure Invio quando compare la schermata iniziale.");sb.AppendLine("\r\nMOVIMENTO");sb.AppendLine("Croce direzionale o levetta sinistra; in alternativa frecce della tastiera.");
  sb.AppendLine("\r\nPULSANTI");sb.AppendLine("B: pulsante joypad 1 / Z. A: pulsante 2 / X.");if(game.System!="nes")sb.AppendLine("Y: pulsante 3 / A. X: pulsante 4 / S. L: pulsante 5 / Q. R: pulsante 6 / W.");sb.AppendLine("Select: pulsante "+Store.Pref.Coin+" / Shift destro. Start: pulsante "+Store.Pref.Start+" / Invio.");
  if(game.System=="megadrive")sb.AppendLine("Il modulo Mega Drive associa i pulsanti RetroPad ai tasti A/B/C e, nei giochi che lo prevedono, X/Y/Z. Il menu F1 permette di vedere o modificare le associazioni.");if(game.System=="ps1")sb.AppendLine("PlayStation: Croce = 1/Z, Cerchio = 2/X, Quadrato = 3/A, Triangolo = 4/S. L2 = 7/E, R2 = 8/R. I vecchi giochi usano il controller digitale; puoi scegliere DualShock nel menu F1 > Controlli se richiesto dal gioco.");if(game.System=="dreamcast")sb.AppendLine("Dreamcast: A = 1/Z, B = 2/X, X = 3/A, Y = 4/S. Grilletti L/R = 7/E e 8/R. Usa la levetta sinistra per sterzare. La croce direzionale e le frecce della tastiera restano separate dalla levetta. Per i giochi solo digitali usa la croce.");sb.AppendLine("\r\nMENU E USCITA");sb.AppendLine("F1: menu rapido RetroArch. Esc: esci. Joypad: Select + Start per uscire.");sb.AppendLine("I salvataggi sono nella cartella console-saves; gli stati in console-states.");if(XboxConnected())sb.AppendLine("\r\nCONTROLLER XBOX RILEVATO\r\nStart del pad avvia; Back/Select + Start esce. I numeri Select/Start del profilo generico sono sostituiti dai pulsanti Xbox con lo stesso nome. LT/RT sono grilletti analogici; A/B/X/Y corrispondono alle azioni 1/2/3/4.");return sb.ToString();
 }
 public static int Import(ConsoleProfile profile,IEnumerable<string> sources){return ConsoleMedia.Import(profile,sources);}
 static string Unique(string folder,string name){string target=Path.Combine(folder,Path.GetFileName(name));int n=2;while(File.Exists(target)){target=Path.Combine(folder,Path.GetFileNameWithoutExtension(name)+" ("+(n++)+")"+Path.GetExtension(name));}return target;}
 public static System.Drawing.Bitmap Poster(Game game){return RetroArtwork.Create(game);}
}
