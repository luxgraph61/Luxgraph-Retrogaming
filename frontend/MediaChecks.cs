using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
public partial class ArcadeDesk {
 static IEnumerable<Control> Descendants(Control control){foreach(Control child in control.Controls){yield return child;foreach(var nested in Descendants(child))yield return nested;}}
 public void RunMediaChecks(){string path=Store.PathIn("frontend/preferences.json");string original=File.Exists(path)?File.ReadAllText(path):null;var report=new List<string>();
  try{Store.Pref.AutoVideo=false;timer.Stop();ShowInTaskbar=false;StartPosition=FormStartPosition.Manual;Location=new Point(-20000,-20000);Show();timer.Stop();systemPicker.SelectedIndex=0;filter.SelectedIndex=0;genre.SelectedIndex=0;search.Text="diet go";RefreshList();Application.DoEvents();
   var game=Selected;if(game==null||!game.Id.StartsWith("dietgo"))throw new Exception("Diet Go Go non selezionato");
   string text=Task.Run(()=>GameInformation.Description(game)).GetAwaiter().GetResult();if(text.Length<500)throw new Exception("Descrizione di Diet Go Go incompleta");report.Add("Descrizione locale Diet Go Go: "+text.Length+" caratteri");if(GameInformation.Controls(game).IndexOf("pulsante joypad "+Store.Pref.Coin)<0)throw new Exception("Istruzioni non allineate ai controlli");report.Add("Comandi allineati alle preferenze: OK");
   searchDelay.Stop();previewDelay.Stop();redrawDelay.Stop();Application.DoEvents();searchDelay.Stop();previewDelay.Stop();string video=VideoLibrary.Find(game);if(video==null)throw new Exception("Anteprima Diet Go Go mancante");preview.SetVideo(video);var watch=Stopwatch.StartNew();while(!preview.VideoLoaded&&preview.LastError==null&&watch.ElapsedMilliseconds<15000){Application.DoEvents();Thread.Sleep(30);}if(!preview.VideoLoaded)throw new Exception("Lettore video: "+(preview.LastError??"tempo di apertura scaduto"));report.Add("Lettore video integrato: apertura e decodifica confermate");preview.Stop();
   bool captured=false;using(var capture=new System.Windows.Forms.Timer{Interval=600}){capture.Tick+=(s,e)=>{var card=OwnedForms.FirstOrDefault(f=>f.Text.EndsWith("| Scheda del gioco"));if(card==null)return;var descriptions=Descendants(card).OfType<RichTextBox>().Select(box=>box.Text).ToList();if(descriptions.Any(value=>value.StartsWith("Caricamento")))return;foreach(var surface in Descendants(card).OfType<PreviewSurface>())surface.Stop();using(var image=new Bitmap(card.Width,card.Height)){card.DrawToBitmap(image,new Rectangle(Point.Empty,card.Size));image.Save(Store.PathIn("frontend/logs/game-details-v3.png"));}captured=true;capture.Stop();card.Close();};capture.Start();ShowGameDetails();}if(!captured)throw new Exception("Scheda non acquisita");report.Add("Pagina descrizione / comandi / anteprima: verificata");
  }finally{Hide();if(original!=null)File.WriteAllText(path,original);File.WriteAllLines(Store.PathIn("frontend/logs/media-checks.txt"),report);}
 }
}
