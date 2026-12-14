using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Diagnostics;
using System.Threading;
using System.Windows.Forms;

public class PackageExample {public string File,Title,Id,MediaFolder,Video;}
public class PackageSettings {public string Version;public List<string> PathFiles=new List<string>();public List<PackageExample> Examples=new List<PackageExample>();}
public static class PackageSupport {
 static void MergeExamples(){var bundled=Store.Read("bundled-games.json",new List<ConsoleInfo>());if(bundled.Count==0)return;var current=Store.Read("console-games.json",new List<ConsoleInfo>());bool changed=false;foreach(var info in bundled){if(String.IsNullOrEmpty(info.File)||current.Any(g=>String.Equals((g.File??"").Replace('\\','/'),info.File.Replace('\\','/'),StringComparison.OrdinalIgnoreCase)))continue;current.Add(info);changed=true;}if(changed)Store.Save("console-games.json",current);}
 public static void Configure(){
  foreach(string relative in new[]{"roms","ctrlr","samples","cfg","nvram","sta","snap","titles","console-saves","console-states","frontend/data","frontend/logs","frontend/media/videos","frontend/media/raw","frontend/console-remaps"})Directory.CreateDirectory(Store.PathIn(relative));
  if(!File.Exists(Store.PathIn("frontend/package.json")))return;
  string root=Path.GetFullPath(Store.Root).TrimEnd('\\'),marker=Store.PathIn("frontend/data/package-root.txt");
  var settings=Store.Read("package.json",new PackageSettings());
  string previous=File.Exists(marker)?File.ReadAllText(marker):null,versionMarker=Store.PathIn("frontend/data/package-version.txt");
  if(String.Equals(previous,root,StringComparison.OrdinalIgnoreCase)&&File.Exists(versionMarker)&&File.ReadAllText(versionMarker)==settings.Version)return;
  MergeExamples();
  foreach(string relative in settings.PathFiles){
   string path=Path.GetFullPath(Store.PathIn(relative));
   if(!GameRemoval.Safe(path)||!File.Exists(path))continue;
   string text=File.ReadAllText(path),updated=text.Replace("@LUXGRAPH_ROOT@",root.Replace('\\','/'));
   if(!String.IsNullOrEmpty(previous))updated=updated.Replace(previous.Replace('\\','/'),root.Replace('\\','/')).Replace(previous,root);
   if(text!=updated)File.WriteAllText(path,updated,new System.Text.UTF8Encoding(false));
  }
  File.WriteAllText(marker,root);
  File.WriteAllText(versionMarker,settings.Version??"");
 }
 public static void Check(){
  var errors=new List<string>();
  if(!File.Exists(Store.PathIn("runtime/dotnet.exe")))errors.Add("Runtime privato mancante");
  if(!File.Exists(Store.PathIn("mame.exe")))errors.Add("MAME mancante");
  foreach(var p in ConsoleLibrary.Profiles)if(!ConsoleLibrary.Installed(p))errors.Add("Emulatore mancante: "+p.Name);
  foreach(var g in Store.Games){if(!ConsoleLibrary.IsConsole(g))errors.Add("ROM arcade inattesa nella distribuzione");else if(!File.Exists(g.FilePath)||!GameRemoval.Safe(g.FilePath))errors.Add("Percorso gioco non locale: "+g.Title);}
  var settings=Store.Read("package.json",new PackageSettings());
  foreach(string path in settings.PathFiles)if(File.Exists(Store.PathIn(path))&&File.ReadAllText(Store.PathIn(path)).Contains("@LUXGRAPH_ROOT@"))errors.Add("Percorso non inizializzato: "+path);
  if(errors.Count>0)throw new Exception(String.Join("\r\n",errors));
  File.WriteAllText(Store.PathIn("frontend/logs/package-checks.txt"),"Installazione: "+Store.Root+"\r\nRuntime privato: presente\r\nMAME e "+ConsoleLibrary.Profiles.Length+" profili: presenti\r\nGiochi inclusi: "+Store.Games.Count+"\r\nTutti i percorsi dei giochi sono interni all'installazione.\r\n");
 }
}
public partial class ArcadeDesk {
 public void RunPackageChecks(){
  string pref=Store.PathIn("frontend/preferences.json"),original=File.ReadAllText(pref);try{
   PackageSupport.Check();Store.Pref.AutoVideo=false;timer.Stop();ShowInTaskbar=false;StartPosition=FormStartPosition.Manual;Location=new Point(-20000,-20000);Show();timer.Stop();Application.DoEvents();
   search.Clear();filter.SelectedIndex=genre.SelectedIndex=sort.SelectedIndex=0;systemPicker.SelectedIndex=0;RefreshList();SetCoverView(true);
   var settings=Store.Read("package.json",new PackageSettings());if(settings.Examples.Count>0){if(visibleGames.Count!=settings.Examples.Count)throw new Exception("Numero di esempi diverso dal manifest");foreach(var example in settings.Examples){var game=Store.Games.Single(g=>g.Id==example.Id);using(var cover=MediaAssets.Load(game,true,220,220)){if(cover==null)throw new Exception("Copertina mancante: "+game.Title);}if(MediaAssets.Gallery(game).Count<3)throw new Exception("Galleria incompleta: "+game.Title);string file=VideoLibrary.Find(game);if(file==null)throw new Exception("Video mancante: "+game.Title);previewDelay.Stop();preview.SetVideo(file);var watch=Stopwatch.StartNew();while(!preview.VideoLoaded&&preview.LastError==null&&watch.ElapsedMilliseconds<12000){Application.DoEvents();Thread.Sleep(30);}if(!preview.VideoLoaded)throw new Exception("Decodifica video: "+game.Title+" · "+preview.LastError);preview.Stop();File.AppendAllText(Store.PathIn("frontend/logs/package-checks.txt"),game.Title+": copertina, galleria e decodifica video offline OK\r\n");}}
   else if(visibleGames.Count!=2)throw new Exception("La distribuzione deve contenere due giochi dimostrativi Mega Drive");
   var settle=Stopwatch.StartNew();while(settle.ElapsedMilliseconds<500){Application.DoEvents();Thread.Sleep(10);}CaptureTheme("package-dashboard");
   File.AppendAllText(Store.PathIn("frontend/logs/package-checks.txt"),"Interfaccia fotografica e libreria dimostrativa: OK\r\n");
  }finally{Hide();File.WriteAllText(pref,original);}
 }
}
