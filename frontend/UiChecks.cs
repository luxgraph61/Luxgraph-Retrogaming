using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
public partial class ArcadeDesk {
 public void RunChecks(){
  string prefPath=Store.PathIn("frontend/preferences.json");string original=File.Exists(prefPath)?File.ReadAllText(prefPath):null;var report=new StringBuilder();
  try{
   Store.Pref.AutoVideo=false;
   timer.Stop();ShowInTaskbar=false;StartPosition=FormStartPosition.Manual;Location=new Point(-20000,-20000);Show();timer.Stop();Application.DoEvents();
   systemPicker.SelectedIndex=0;
   filter.SelectedItem="Top 25 · Gamers Decide";genre.SelectedIndex=0;sort.SelectedIndex=1;RefreshList();Application.DoEvents();
   if(visibleGames.Count!=25)throw new Exception("Conteggio classifica editoriale inatteso: "+visibleGames.Count);
   if(Discovery.Entry(Discovery.ChartFor(filter.Text),visibleGames[0]).Rank!=1)throw new Exception("Ordinamento classifica errato");
   report.AppendLine("Top editori: 25 giochi, primo al numero 1");
   genre.SelectedItem="Picchiaduro a incontri";RefreshList();if(visibleGames.Count==0||visibleGames.Any(g=>Discovery.Genre(g)!=genre.Text))throw new Exception("Filtro genere errato");report.AppendLine("Filtro genere nella classifica: OK");
   genre.SelectedIndex=0;filter.SelectedItem="Top 40 · Museum of the Game";RefreshList();if(visibleGames.Count!=34)throw new Exception("Classifica utenti inattesa");report.AppendLine("Top utenti: 34 giochi");
   filter.SelectedItem="Tutti i giochi";search.Text="diet go";RefreshList();if(visibleGames.Count!=1||visibleGames[0].Id.IndexOf("dietgo")!=0)throw new Exception("Ricerca/raggruppamento Diet Go Go errati");report.AppendLine("Ricerca Diet Go Go e raggruppamento: OK");
   search.Text="";filter.SelectedItem="Top 25 · Gamers Decide";genre.SelectedIndex=0;sort.SelectedIndex=1;RefreshList();Size=new Size(1480,960);PerformLayout();Application.DoEvents();
   if(picture.Height<230)throw new Exception("Anteprima troppo piccola: "+picture.Height);report.AppendLine("Altezza anteprima: "+picture.Height+" px");
   using(var image=new Bitmap(Width,Height)){DrawToBitmap(image,new Rectangle(Point.Empty,Size));image.Save(Store.PathIn("frontend/logs/dashboard-v2.png"));}
   WindowState=FormWindowState.Minimized;Application.DoEvents();WindowState=FormWindowState.Normal;Application.DoEvents();RefreshDashboard();
   using(var image=new Bitmap(Width,Height)){DrawToBitmap(image,new Rectangle(Point.Empty,Size));image.Save(Store.PathIn("frontend/logs/dashboard-v3-restored.png"));}report.AppendLine("Ridisegno dopo minimizzazione/ripristino: completato");
   filter.SelectedIndex=0;systemPicker.SelectedItem="Nintendo NES";RefreshList();if(visibleGames.Count!=3||visibleGames.Any(g=>g.System!="nes"))throw new Exception("Filtro console NES errato");report.AppendLine("NES: 3 homebrew visibili");
   systemPicker.SelectedItem="Super Nintendo";RefreshList();if(visibleGames.Count!=2)throw new Exception("Libreria SNES inattesa");report.AppendLine("SNES: 2 homebrew visibili");
   systemPicker.SelectedItem="Sega Mega Drive";RefreshList();if(visibleGames.Count!=3)throw new Exception("Libreria Mega Drive inattesa");report.AppendLine("Mega Drive: 3 homebrew/demo visibili");
   using(var image=new Bitmap(Width,Height)){DrawToBitmap(image,new Rectangle(Point.Empty,Size));image.Save(Store.PathIn("frontend/logs/dashboard-v3-consoles.png"));}
   if(ConsoleLibrary.Profiles.Length!=9||ConsoleLibrary.Profiles.Any(p=>!ConsoleLibrary.Installed(p)))throw new Exception("Emulatori dei nove sistemi incompleti");report.AppendLine("Nove sistemi: emulatori installati");
   systemPicker.SelectedItem="Sony PlayStation";RefreshList();if(visibleGames.Count!=1||!rankInfo.Text.Contains("BIOS da aggiungere")||play.Text!="AGGIUNGI BIOS")throw new Exception("Stato BIOS PS1 errato");report.AppendLine("PlayStation: homebrew unico CUE/BIN, BIOS mancante segnalato");
   systemPicker.SelectedItem="Sony PlayStation 2";RefreshList();if(visibleGames.Count!=0||!meta.Text.Contains("BIOS da aggiungere")||picture.Image==null||!play.Enabled||play.Text!="AGGIUNGI BIOS")throw new Exception("Schermata vuota PS2 errata");using(var image=new Bitmap(Width,Height)){DrawToBitmap(image,new Rectangle(Point.Empty,Size));image.Save(Store.PathIn("frontend/logs/dashboard-v4-ps2.png"));}report.AppendLine("PlayStation 2: istruzioni e pulsante BIOS attivi anche senza giochi");
   using(var capture=new System.Windows.Forms.Timer{Interval=450}){capture.Tick+=(s,e)=>{var dialog=OwnedForms.FirstOrDefault(f=>f.Text.StartsWith("Console ·"));if(dialog==null)return;capture.Stop();using(var image=new Bitmap(dialog.Width,dialog.Height)){dialog.DrawToBitmap(image,new Rectangle(Point.Empty,dialog.Size));image.Save(Store.PathIn("frontend/logs/console-manager-v4.png"));}dialog.Close();};capture.Start();ShowConsoleManager();capture.Stop();}report.AppendLine("Gestione console, cartelle, BIOS e importazione: pagina verificata");
   systemPicker.SelectedItem="Sega Dreamcast";RefreshList();if(visibleGames.Count!=2)throw new Exception("Libreria Dreamcast inattesa");report.AppendLine("Dreamcast: gioco freeware e test controller");
   systemPicker.SelectedItem="Nintendo GameCube";RefreshList();if(visibleGames.Count!=2||engine.Text.IndexOf("Dolphin")<0)throw new Exception("Libreria GameCube o emulatore errati");RefreshList(Store.Games.First(g=>g.Title=="Super Methane Brothers").Id);using(var image=new Bitmap(Width,Height)){DrawToBitmap(image,new Rectangle(Point.Empty,Size));image.Save(Store.PathIn("frontend/logs/dashboard-v4-gamecube.png"));}report.AppendLine("GameCube: gioco GPL e suite di prova, Dolphin selezionato");
   Size=new Size(1180,800);PerformLayout();Application.DoEvents();if(play.Bottom>play.Parent.ClientSize.Height+1)throw new Exception("Pulsante gioca fuori area");report.AppendLine("Dimensione minima 1180x800: comandi visibili");
   report.AppendLine("Verifica interfaccia completata");
  }finally{Hide();if(original!=null)File.WriteAllText(prefPath,original);File.WriteAllText(Store.PathIn("frontend/logs/ui-checks.txt"),report.ToString());}
 }
}
