using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Windows.Forms;

public partial class ArcadeDesk {
 void WaitForThemeArtwork(){var watch=Stopwatch.StartNew();do{Application.DoEvents();Thread.Sleep(15);}while(ArtworkPending&&watch.ElapsedMilliseconds<3500);if(Selected!=null&&(displayedArtwork!=Selected.Id||picture.Image==null))throw new Exception("Anteprima non pronta: "+Selected.Title);RefreshDashboard();}
 void CaptureTheme(string name){PerformLayout();WaitForThemeArtwork();using(var image=new Bitmap(Width,Height)){DrawToBitmap(image,new Rectangle(Point.Empty,Size));image.Save(Store.PathIn("frontend/logs/"+name+".png"));}}
 public void RunThemeChecks(){string path=Store.PathIn("frontend/preferences.json"),original=File.ReadAllText(path);var report=new StringBuilder();try{
  Store.Pref.AutoVideo=false;timer.Stop();ShowInTaskbar=false;StartPosition=FormStartPosition.Manual;Location=new Point(-20000,-20000);Show();timer.Stop();Application.DoEvents();
  if(Descendants(this).OfType<RetroMarquee>().Single().ClientSize.Height<80)throw new Exception("Logo fuori area");if(!Text.StartsWith("Luxgraph Retrogaming"))throw new Exception("Nome della console errato");
  search.Clear();genre.SelectedIndex=filter.SelectedIndex=sort.SelectedIndex=0;
  foreach(var console in ConsoleLibrary.Profiles){systemPicker.SelectedItem=console.Name;RefreshList();int expected=Store.Games.Count(g=>g.System==console.Id);if(visibleGames.Count!=expected)throw new Exception("Giochi mancanti: "+console.Name);}
  if(ConsoleLibrary.Profiles.Any(p=>new[]{"gb","gbc","gba","nds","psp","gamegear"}.Contains(p.Id)))throw new Exception("Sistema portatile ancora presente");
  if(ConsoleLibrary.Profiles.Length!=20||ConsoleLibrary.Profiles.Any(p=>!ArcadeScene.HasPhotograph(p.Id))||!ArcadeScene.HasPhotograph("mame"))throw new Exception("Fotografie dei sistemi incomplete");
  report.AppendLine("20 sistemi più MAME, portatili rimossi e immagine fotografica per ogni sistema: OK");
  systemPicker.SelectedItem="Arcade MAME";filter.SelectedItem="Top 25 · Gamers Decide";sort.SelectedIndex=1;RefreshList("pacman");if(visibleGames.Count!=25)throw new Exception("Classifica alterata");CaptureTheme("luxgraph-retrogaming");if(picture.Height<250)throw new Exception("Anteprima troppo piccola: "+picture.Height);report.AppendLine("Tema neon, classifica e anteprima "+picture.Width+"x"+picture.Height+": acquisiti");
  systemPicker.SelectedItem="Commodore 64";sort.SelectedIndex=0;RefreshList();CaptureTheme("luxgraph-c64");report.AppendLine("Libreria C64: "+visibleGames.Count+" giochi, anteprima e selezione allineate");
  systemPicker.SelectedItem="Arcade · Sega NAOMI 2";RefreshList();CaptureTheme("luxgraph-photo-arcade");
  Size=new Size(1180,800);CaptureTheme("luxgraph-minimum");var bounds=RectangleToClient(play.RectangleToScreen(play.ClientRectangle));if(!ClientRectangle.Contains(bounds)||picture.Width<200||picture.Height<130)throw new Exception("Comandi o anteprima fuori area alla dimensione minima");report.AppendLine("Dimensione minima 1180x800: Gioca e anteprima visibili");
  WindowState=FormWindowState.Minimized;Application.DoEvents();WindowState=FormWindowState.Normal;Application.DoEvents();WaitForThemeArtwork();if(picture.Image==null)throw new Exception("Anteprima persa al ripristino");report.AppendLine("Minimizzazione e ripristino: OK");
  Console.WriteLine(report.ToString());
 }finally{Hide();File.WriteAllText(path,original);File.WriteAllText(Store.PathIn("frontend/logs/theme-checks.txt"),report.ToString());}}
}
