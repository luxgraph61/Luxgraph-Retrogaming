using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

public partial class ArcadeDesk {
 void ShowArcadeSettings(Game game,ConsoleProfile selected=null){
  var system=selected??ConsoleLibrary.Profile(game);
  previewDelay.Stop();preview.Suspend();
  using(var dialog=new Form{Text="Arcade · diagnostica e comandi",Size=new Size(920,730),MinimumSize=new Size(760,580),StartPosition=FormStartPosition.CenterParent,BackColor=bg,ForeColor=Color.White,Font=Font}){
   var layout=new TableLayoutPanel{Dock=DockStyle.Fill,Padding=new Padding(22),ColumnCount=1,RowCount=3};
   layout.RowStyles.Add(new RowStyle(SizeType.Absolute,42));layout.RowStyles.Add(new RowStyle(SizeType.Percent,100));layout.RowStyles.Add(new RowStyle(SizeType.Absolute,80));
   dialog.Controls.Add(layout);
   layout.Controls.Add(new Label{Text=system.Name,Dock=DockStyle.Fill,ForeColor=accent,Font=new Font("Segoe UI",17,FontStyle.Bold)},0,0);
   var report=new TextBox{Dock=DockStyle.Fill,Multiline=true,ReadOnly=true,ScrollBars=ScrollBars.Vertical,BackColor=panel,ForeColor=Color.White,Font=new Font("Consolas",10),Text=ArcadeSupport.Diagnosis(system,game)};
   layout.Controls.Add(report,0,1);
   dialog.Shown+=(s,e)=>{report.SelectionStart=0;report.SelectionLength=0;};
   var actions=new FlowLayoutPanel{Dock=DockStyle.Fill,WrapContents=true};layout.Controls.Add(actions,0,2);
   actions.Controls.Add(Btn("Ricontrolla i file",(s,e)=>{try{ArcadeSupport.Reload();report.Text=ArcadeSupport.Diagnosis(system,game);RefreshList(game==null?null:game.Id);}catch(Exception ex){MessageBox.Show(dialog,ex.Message);}},180));
   actions.Controls.Add(Btn("Apri cartella giochi",(s,e)=>Store.Open(ConsoleLibrary.RomFolder(system)),185));
   actions.Controls.Add(Btn("Apri impostazioni",(s,e)=>{try{ConsoleLibrary.OpenEmulator(system);}catch(Exception ex){MessageBox.Show(dialog,ex.Message);}},185));
   actions.Controls.Add(Btn("Chiudi",(s,e)=>dialog.Close(),110));
   dialog.ShowDialog(this);
  }
  RequestPreview();QueueRefresh();
 }
}
