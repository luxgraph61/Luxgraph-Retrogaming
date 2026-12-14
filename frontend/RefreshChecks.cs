using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Text;
using System.Threading;
using System.Windows.Forms;
public partial class ArcadeDesk {
 void PumpDisplay(int milliseconds){var watch=Stopwatch.StartNew();while(watch.ElapsedMilliseconds<milliseconds){Application.DoEvents();Thread.Sleep(15);}}
 public void RunRefreshChecks(){string path=Store.PathIn("frontend/preferences.json"),original=File.ReadAllText(path);var report=new StringBuilder();try{Store.Pref.AutoVideo=false;timer.Stop();ShowInTaskbar=false;StartPosition=FormStartPosition.Manual;Location=new Point(-20000,-20000);Show();timer.Stop();systemPicker.SelectedIndex=1;filter.SelectedIndex=genre.SelectedIndex=sort.SelectedIndex=0;search.Clear();RefreshList("dietgo");PumpDisplay(900);string id=Selected.Id;for(int i=0;i<3;i++){PrepareGameWindow();PumpDisplay(120);RestoreDashboard();PumpDisplay(1100);if(Selected==null||Selected.Id!=id||displayedArtwork!=id||picture.Image==null||list.VirtualListSize==0)throw new Exception("Rientro incompleto: "+i);report.AppendLine("Rientro "+(i+1)+": lista, titolo, immagine e selezione ripristinati");}using(var image=new Bitmap(Width,Height)){DrawToBitmap(image,new Rectangle(Point.Empty,Size));image.Save(Store.PathIn("frontend/logs/luxgraph-return.png"));}Console.WriteLine(report.ToString());}finally{Hide();File.WriteAllText(path,original);File.WriteAllText(Store.PathIn("frontend/logs/refresh-checks.txt"),report.ToString());}}
}
