using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

public partial class ArcadeDesk {
 ComboBox systemPicker=new RetroCombo();
 void ChoosePs2Bios(IWin32Window owner,ConsoleProfile profile){
  var files=ConsoleLibrary.Ps2BiosFiles(profile).ToArray();
  if(files.Length==0){MessageBox.Show(owner,"Importa il BIOS della tua PS2 prima di selezionarlo.","BIOS PCSX2");return;}
  using(var dialog=new Form{Text="Scegli BIOS PS2",ClientSize=new Size(620,345),StartPosition=FormStartPosition.CenterParent,BackColor=bg,ForeColor=Color.White,Font=Font,FormBorderStyle=FormBorderStyle.FixedDialog,MinimizeBox=false,MaximizeBox=false}){
   var current=ConsoleLibrary.SelectedPs2Bios(profile);
   var label=new Label{Left=20,Top=15,Width=580,Height=54,Text=files.Length+" BIOS PS2 riconosciuti\r\n"+(current==null?"Scegli il BIOS da usare.":"Attivo in PCSX2: "+Path.GetFileName(current)),ForeColor=accent};
   var list=new ListBox{Left=20,Top=72,Width=580,Height=205,BackColor=panel,ForeColor=Color.White};
   list.Items.AddRange(files.Select(Path.GetFileName).ToArray());
   list.SelectedIndex=Math.Max(0,Array.FindIndex(files,f=>String.Equals(f,current,StringComparison.OrdinalIgnoreCase)));
   var apply=Btn("Usa questo BIOS",(s,e)=>{try{ConsoleLibrary.SelectPs2Bios(profile,files[list.SelectedIndex]);dialog.Close();}catch(Exception ex){MessageBox.Show(dialog,ex.Message,"BIOS PCSX2");}},180);
   apply.Location=new Point(20,292);
   dialog.Controls.AddRange(new Control[]{label,list,apply});
   dialog.AcceptButton=apply;
   dialog.ShowDialog(owner);
  }
 }
 void ShowConsoleManager(){previewDelay.Stop();preview.Suspend();using(var dialog=new Form{Text="Arcade e console · giochi, BIOS e controlli",Size=new Size(850,800),MinimumSize=new Size(760,680),StartPosition=FormStartPosition.CenterParent,BackColor=bg,ForeColor=Color.White,Font=Font}){
  var layout=new FlowLayoutPanel{Dock=DockStyle.Fill,FlowDirection=FlowDirection.TopDown,WrapContents=false,AutoScroll=true,Padding=new Padding(25)};dialog.Controls.Add(layout);layout.Controls.Add(new Label{Text="ARCADE, CONSOLE E COMPUTER",ForeColor=accent,Font=new Font("Segoe UI",20,FontStyle.Bold),Width=710,Height=55});
  var pick=new ComboBox();SetupCombo(pick,ConsoleLibrary.Profiles.Select(p=>p.Name).ToArray(),450);if(systemPicker.SelectedIndex>1)pick.SelectedIndex=systemPicker.SelectedIndex-2;layout.Controls.Add(pick);var detail=new Label{Width=710,Height=160,ForeColor=muted};layout.Controls.Add(detail);
  Button bios=null,openBios=null;Action update=()=>{var p=ConsoleLibrary.Profiles[pick.SelectedIndex];int count=Store.Games.Count(g=>g.System==p.Id);detail.Text=ConsoleLibrary.EngineName(p)+" · "+ConsoleLibrary.Readiness(p)+"\r\n"+ConsoleLibrary.BiosStatus(p)+"\r\n"+count+" giochi nella libreria\r\n\r\nCartella giochi: "+ConsoleLibrary.RomFolder(p)+"\r\nFormati: "+String.Join(", ",p.Extensions);if(bios!=null)bios.Enabled=ConsoleLibrary.NeedsBios(p)||p.Id=="dreamcast"||p.Id=="amiga"||(p.Arcade&&p.Backend!="supermodel");if(openBios!=null)openBios.Enabled=bios.Enabled;};pick.SelectedIndexChanged+=(s,e)=>update();
  layout.Controls.Add(Btn("Mostra questi giochi nella dashboard",(s,e)=>{string name=pick.Text;dialog.Close();search.Text="";genre.SelectedIndex=0;systemPicker.SelectedItem=name;filter.SelectedIndex=0;RefreshList();},450));
  var row=new FlowLayoutPanel{Width=710,Height=48};layout.Controls.Add(row);row.Controls.Add(Btn("Apri cartella giochi",(s,e)=>Store.Open(ConsoleLibrary.RomFolder(ConsoleLibrary.Profiles[pick.SelectedIndex])),215));row.Controls.Add(Btn("Apri emulatore / impostazioni",(s,e)=>{try{var selected=ConsoleLibrary.Profiles[pick.SelectedIndex];if(selected.Arcade)ShowArcadeSettings(null,selected);else if(selected.Id=="amiga")ShowAmigaSettings(null);else ConsoleLibrary.OpenEmulator(selected);}catch(Exception ex){MessageBox.Show(dialog,ex.Message);}},310));
  layout.Controls.Add(Btn("Importa giochi o immagini disco...",async(s,e)=>{var p=ConsoleLibrary.Profiles[pick.SelectedIndex];string extensions=String.Join(";",p.Extensions.Select(x=>"*"+x))+(p.Extensions.Contains(".zip")?"":";*.zip");using(var picker=new OpenFileDialog{Title=p.Id=="dos"?"PC DOS · un solo ZIP per gioco, con programma e dati insieme":"Importa per "+p.Name+" · scegli CUE/GDI/M3U per i dischi a più file",Filter="Giochi e archivi ZIP|"+extensions,Multiselect=true})if(picker.ShowDialog(dialog)==DialogResult.OK){var button=(Button)s;button.Enabled=false;pick.Enabled=false;string oldText=button.Text;button.Text="Verifica doppioni e importazione…";try{var skipped=new System.Collections.Generic.List<string>();var selectedFiles=picker.FileNames;int count=await System.Threading.Tasks.Task.Run(()=>ConsoleMedia.Import(p,selectedFiles,skipped));ConsoleLibrary.Refresh();foreach(string name in Store.Games.Select(Discovery.Genre).Distinct())if(!genre.Items.Contains(name))genre.Items.Add(name);RefreshList();update();int existing=picker.FileNames.Count(f=>ConsoleMedia.AlreadyManaged(p,f));string message=count+" file copiati nella libreria.\r\n\r\n";if(skipped.Count>0)message+="Già presenti, copie evitate: "+skipped.Count+"\r\n"+String.Join("\r\n",skipped.Take(8))+"\r\n\r\n";if(count>0&&skipped.Count==0&&existing==0)message+="Gli emulatori usano le nuove copie: dopo aver provato il gioco puoi cancellare gli originali esterni alla libreria per recuperare spazio.\r\nPer CUE/GDI/M3U sono state copiate anche le tracce collegate.\r\n\r\n";if(existing>0)message+=existing+" file selezionati erano già nella libreria: non sono stati duplicati. Questi file vengono usati direttamente e non vanno cancellati se vuoi conservarli nella dashboard.\r\n\r\n";message+="Cartella della libreria: "+ConsoleLibrary.RomFolder(p);MessageBox.Show(dialog,message,"Importazione completata");}catch(Exception ex){MessageBox.Show(dialog,ex.Message,"Importazione giochi");}finally{button.Text=oldText;button.Enabled=true;pick.Enabled=true;}}},450));
  bios=Btn("Importa BIOS dalla propria console...",(s,e)=>{var p=ConsoleLibrary.Profiles[pick.SelectedIndex];using(var picker=new OpenFileDialog{Title="BIOS originale · "+p.Name,Filter="BIOS e file di sistema|*.zip;*.bin;*.rom;*.a500;*.a600;*.a1200;*.a4000;*.nvm;*.mec;*.erom;*.rom1;*.rom2|Tutti i file|*.*",Multiselect=true})if(picker.ShowDialog(dialog)==DialogResult.OK){try{int count=ConsoleLibrary.ImportBios(p,picker.FileNames);update();RefreshList();MessageBox.Show(dialog,count+" file importati.\r\n"+ConsoleLibrary.BiosStatus(p),"BIOS");}catch(Exception ex){update();MessageBox.Show(dialog,ex.Message,"Importazione BIOS");}}},450);layout.Controls.Add(bios);
  var biosRow=new FlowLayoutPanel{Width=710,Height=48};
  layout.Controls.Add(biosRow);
  openBios=Btn("Apri cartella BIOS",(s,e)=>{string folder=ConsoleLibrary.BiosFolder(ConsoleLibrary.Profiles[pick.SelectedIndex]);Directory.CreateDirectory(folder);Store.Open(folder);},215);
  biosRow.Controls.Add(openBios);
  var chooseBios=Btn("Scegli BIOS PS2...",(s,e)=>{try{ChoosePs2Bios(dialog,ConsoleLibrary.Profiles[pick.SelectedIndex]);update();}catch(Exception ex){MessageBox.Show(dialog,ex.Message,"BIOS PCSX2");}},225);
  biosRow.Controls.Add(chooseBios);
  chooseBios.Visible=ConsoleLibrary.Profiles[pick.SelectedIndex].Id=="ps2";
  pick.SelectedIndexChanged+=(s,e)=>chooseBios.Visible=ConsoleLibrary.Profiles[pick.SelectedIndex].Id=="ps2";
  var commands=new FlowLayoutPanel{Width=710,Height=48};layout.Controls.Add(commands);commands.Controls.Add(Btn("Comandi console",(s,e)=>{var p=ConsoleLibrary.Profiles[pick.SelectedIndex];MessageBox.Show(dialog,ConsoleLibrary.Controls(new Game{System=p.Id}),p.Name);},215));commands.Controls.Add(Btn("Guida BIOS e formati disco",(s,e)=>{var p=ConsoleLibrary.Profiles[pick.SelectedIndex];MessageBox.Show(dialog,ConsoleLibrary.BiosHelp(p)+"\r\n\r\nPer CUE/GDI seleziona il descrittore: vengono copiate anche le tracce collegate. Per PS1, Dreamcast, C64 e Amiga con più dischi crea un file M3U con un disco per riga, nella stessa cartella o nelle sue sottocartelle. I dischi elencati non vengono duplicati nella dashboard. Le cartelle e i nomi interni degli ZIP vengono conservati.",p.Name);},310));
  layout.Controls.Add(new Label{Text="Start avvia le console; i computer storici usano i tasti del singolo gioco.\r\nI pulsanti dipendono dalla console: consulta Comandi console.\r\n\r\nPS1 e PS2 richiedono il BIOS della propria console.\r\nDreamcast usa un BIOS HLE; GameCube non richiede BIOS esterni.\r\nC64: firmware integrato. Amiga: AROS integrato o Kickstart originale.\r\nC64, Amiga e ZX Spectrum sono pronti per importare i tuoi giochi.",Width=710,Height=140,ForeColor=muted});update();dialog.ShowDialog(this);
 }RequestPreview();QueueRefresh();}
}
