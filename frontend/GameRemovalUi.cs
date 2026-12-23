using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

public partial class ArcadeDesk {
 Button removeGame;
 void InitializeRemoval(){covers.ToggleRequested+=index=>ChooseBatchIndex(index,true);covers.SelectAllRequested+=(s,e)=>SelectAllLibrary();var menu=new ContextMenuStrip();menu.Items.Add("Scheda del gioco",null,(s,e)=>ShowGameDetails());menu.Items.Add("Elimina gioco e ripulisci...",null,async(s,e)=>await RemoveSelectedGame());menu.Opening+=(s,e)=>{e.Cancel=Selected==null||busy;};list.ContextMenuStrip=menu;list.MouseDown+=(s,e)=>{if(e.Button!=MouseButtons.Right)return;var row=list.GetItemAt(e.X,e.Y);if(row!=null){if(!row.Selected){list.SelectedIndices.Clear();row.Selected=true;}}};}
 async Task RemoveSelectedGame(){if(busy||Selected==null)return;if(list.SelectedIndices.Count>1)await ShowBatchRemoval();else await ShowGameRemoval(Selected,this);}
 async Task<bool> ShowGameRemoval(Game game,Form owner){if(busy||generatePreviewBusy)return false;previewDelay.Stop();preview.Stop();RemovalPlan all;
  SetBusy(true,"Calcolo dei file e dello spazio occupato da "+game.Title+"...");try{all=await Task.Run(()=>GameRemoval.Build(game));}catch(Exception ex){MessageBox.Show(owner,ex.Message,"Pulizia gioco");RequestPreview();return false;}finally{SetBusy(false,"Pronto");}
  if(all.Blocked!=null){MessageBox.Show(owner,all.Blocked,"Gioco conservato",MessageBoxButtons.OK,MessageBoxIcon.Information);RequestPreview();return false;}
  bool deleted=false;using(var dialog=CreateRemovalDialog(all,()=>deleted=true))dialog.ShowDialog(owner);if(deleted){RefreshList();QueueRefresh();}RequestPreview();return deleted;
 }
 Form CreateRemovalDialog(RemovalPlan all,Action completed,Func<bool,long> worker=null,string selectedTitles=null){var dialog=new Form{Text="Elimina gioco e ripulisci",Size=new Size(1060,790),MinimumSize=new Size(880,650),StartPosition=FormStartPosition.CenterParent,BackColor=bg,ForeColor=Color.White,Font=Font};
  var layout=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=1,RowCount=6,Padding=new Padding(22)};foreach(int h in new[]{70,40,42})layout.RowStyles.Add(new RowStyle(SizeType.Absolute,h));layout.RowStyles.Add(new RowStyle(SizeType.Percent,100));layout.RowStyles.Add(new RowStyle(SizeType.Absolute,115));layout.RowStyles.Add(new RowStyle(SizeType.Absolute,48));dialog.Controls.Add(layout);
  layout.Controls.Add(new Label{Dock=DockStyle.Fill,Text=all.Game.Title+"\r\nRimozione definitiva: i file elencati non passeranno dal Cestino.",ForeColor=Color.FromArgb(255,166,155),Font=new Font("Segoe UI",12,FontStyle.Bold)},0,0);
  var personal=new CheckBox{Text="Elimina anche salvataggi, stati e impostazioni specifici del gioco",Checked=true,Dock=DockStyle.Fill};layout.Controls.Add(personal,0,1);
  var size=new Label{Dock=DockStyle.Fill,ForeColor=accent,Font=new Font("Segoe UI",12,FontStyle.Bold)};layout.Controls.Add(size,0,2);
  var files=new ListView{Dock=DockStyle.Fill,View=View.Details,FullRowSelect=true,BackColor=panel,ForeColor=Color.White,BorderStyle=BorderStyle.FixedSingle};files.Columns.Add("Tipo",200);files.Columns.Add("File",650);files.Columns.Add("Spazio",105);layout.Controls.Add(files,0,3);files.Resize+=(s,e)=>{if(files.ClientSize.Width>370)files.Columns[1].Width=files.ClientSize.Width-320;};
  var kept=ReadableText("");kept.Font=new Font("Segoe UI",9);layout.Controls.Add(kept,0,4);
  var footer=new FlowLayoutPanel{Dock=DockStyle.Fill,FlowDirection=FlowDirection.RightToLeft,WrapContents=false};var cancel=Btn("Annulla",(s,e)=>dialog.Close(),120);cancel.DialogResult=DialogResult.Cancel;footer.Controls.Add(cancel);var erase=Btn("ELIMINA DEFINITIVAMENTE",async(s,e)=>{var approved=personal.Checked?all:GameRemoval.WithoutPersonal(all);erasePending=true;personal.Enabled=cancel.Enabled=false;((Button)s).Enabled=false;dialog.UseWaitCursor=true;try{bool includePersonal=personal.Checked;long bytes=await Task.Run(()=>worker==null?GameRemoval.Execute(approved):worker(includePersonal));completed();erasePending=false;dialog.DialogResult=DialogResult.OK;dialog.Close();MessageBox.Show(this,"Rimozione completata. Dimensione dei file rimossi: "+GameRemoval.Size(bytes)+".\r\nI file condivisi, i BIOS e le copie di origine esterne alla libreria sono stati conservati.","Pulizia completata");}catch(Exception ex){MessageBox.Show(dialog,ex.Message,"Pulizia interrotta");erasePending=false;dialog.Close();}finally{erasePending=false;if(!dialog.IsDisposed)dialog.UseWaitCursor=false;}},285);erase.BackColor=Color.FromArgb(155,48,48);footer.Controls.Add(erase);layout.Controls.Add(footer,0,5);dialog.CancelButton=cancel;dialog.AcceptButton=cancel;
  Action update=()=>{var plan=personal.Checked?all:GameRemoval.WithoutPersonal(all);size.Text=plan.Files.Count+" file · spazio recuperabile stimato: "+GameRemoval.Size(plan.Bytes);files.BeginUpdate();files.Items.Clear();foreach(var file in plan.Files){var row=new ListViewItem(file.Kind);row.SubItems.Add(Path.GetRelativePath(Store.Root,file.Path));row.SubItems.Add(file.SharedStorage?"Condiviso":GameRemoval.Size(file.Bytes));files.Items.Add(row);}files.EndUpdate();kept.Text=(selectedTitles==null?"":"GIOCHI SELEZIONATI\r\n"+selectedTitles+"\r\n\r\n")+"VIENE CONSERVATO\r\n"+String.Join("\r\n",plan.Preserved.Concat(new[]{"I file di altri giochi, gli emulatori e i BIOS non vengono rimossi."}));};personal.CheckedChanged+=(s,e)=>update();dialog.FormClosing+=(s,e)=>{if(erasePending&&e.CloseReason==CloseReason.UserClosing)e.Cancel=true;};update();return dialog;
 }
 bool erasePending;
}
