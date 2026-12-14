using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
public partial class ArcadeDesk {
 public void RunCommodoreUiChecks(){string path=Store.PathIn("frontend/preferences.json"),preferences=File.ReadAllText(path);var report=new StringBuilder();try{Store.Pref.AutoVideo=false;timer.Stop();ShowInTaskbar=false;StartPosition=FormStartPosition.Manual;Location=new Point(-20000,-20000);Show();timer.Stop();Application.DoEvents();search.Text="";filter.SelectedIndex=genre.SelectedIndex=sort.SelectedIndex=0;
  foreach(string name in new[]{"Commodore 64","Commodore Amiga"}){systemPicker.SelectedItem=name;RefreshList();Application.DoEvents();if(visibleGames.Count!=0||!play.Enabled||play.Text!="AVVIA COMPUTER"||picture.Image==null)throw new Exception("Pagina vuota non pronta: "+name);SetBusy(true,"Verifica");SetBusy(false,"Pronto");if(!play.Enabled)throw new Exception("Avvio computer disabilitato dopo aggiornamento");if(!engine.Text.Contains(name=="Commodore 64"?"VICE":"PUAE"))throw new Exception("Emulatore errato: "+name);using(var image=new Bitmap(Width,Height)){DrawToBitmap(image,new Rectangle(Point.Empty,Size));image.Save(Store.PathIn("frontend/logs/"+(name=="Commodore 64"?"c64":"amiga")+"-dashboard.png"));}report.AppendLine(name+": sezione vuota, emulatore e pulsante Avvia computer verificati");}
  if(!meta.Text.Contains("AROS"))throw new Exception("Firmware Amiga non descritto");using(var capture=new System.Windows.Forms.Timer{Interval=400}){capture.Tick+=(s,e)=>{var dialog=OwnedForms.FirstOrDefault(f=>f.Text.StartsWith("Console ·"));if(dialog==null)return;capture.Stop();using(var image=new Bitmap(dialog.Width,dialog.Height)){dialog.DrawToBitmap(image,new Rectangle(Point.Empty,dialog.Size));image.Save(Store.PathIn("frontend/logs/amiga-manager.png"));}dialog.Close();};capture.Start();ShowConsoleManager();capture.Stop();}report.AppendLine("Gestione Kickstart e formati Amiga: pagina acquisita");File.WriteAllText(Store.PathIn("frontend/logs/commodore-ui-checks.txt"),report.ToString());}finally{Hide();File.WriteAllText(path,preferences);}}
}
