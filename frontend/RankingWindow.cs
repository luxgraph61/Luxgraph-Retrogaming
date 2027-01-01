using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

public partial class ArcadeDesk {
 void ApplyRanking(Ranking r,Game game){
  search.Clear();genre.SelectedIndex=0;systemPicker.SelectedItem=r.SystemName;
  filter.SelectedItem=r.Chart.Name;sort.SelectedIndex=r.Chart.Ranked?1:0;
  RefreshList(game==null?null:game.Id);
 }
 void ShowRankings(){
  if(busy)return;
  var active=Ranking.Find(filter.Text)??Ranking.All.FirstOrDefault(b=>b.SystemName==systemPicker.Text)??Ranking.All.First(b=>b.Group=="Console");
  using(var f=new Form{Text="Luxgraph Retrogaming   /   Classifiche",ClientSize=new Size(1060,670),MinimumSize=new Size(945,580),StartPosition=FormStartPosition.CenterParent,BackColor=bg,ForeColor=Color.White,Font=Font,KeyPreview=true}){
   var layout=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=2,RowCount=4,Padding=new Padding(16)};
   layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute,258));layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));
   foreach(int h in new[]{85,44,0,100})layout.RowStyles.Add(h==0?new RowStyle(SizeType.Percent,100):new RowStyle(SizeType.Absolute,h));
   f.Controls.Add(layout);
   var brand=new Label{Text="CLASSIFICHE",Font=new Font("Segoe UI",21,FontStyle.Bold),ForeColor=RetroTheme.Gold,Dock=DockStyle.Fill,TextAlign=ContentAlignment.MiddleLeft};
   layout.Controls.Add(brand,0,0);
   var header=new Panel{Dock=DockStyle.Fill,BackColor=panel};
   var photo=new Panel{Dock=DockStyle.Right,Width=135};
   photo.Paint+=(s,e)=>ArcadeScene.DrawHardwarePhoto(e.Graphics,photo.ClientRectangle,active.SystemId);
   var titleBar=new Label{Dock=DockStyle.Fill,Font=new Font("Segoe UI",15,FontStyle.Bold),ForeColor=accent,TextAlign=ContentAlignment.MiddleLeft,Padding=new Padding(12,0,0,0),AutoEllipsis=true};
   header.Controls.Add(titleBar);header.Controls.Add(photo);layout.Controls.Add(header,1,0);
   var groups=new ComboBox{AccessibleName="Tipo di sistema"};SetupCombo(groups,new[]{"Console","Computer","Arcade"},240);layout.Controls.Add(groups,0,1);
   var systems=new ListBox{Dock=DockStyle.Fill,BackColor=panel,ForeColor=Color.White,BorderStyle=BorderStyle.None,Font=new Font("Segoe UI",11),IntegralHeight=false,HorizontalScrollbar=true,AccessibleName="Classifica per sistema"};
   layout.Controls.Add(systems,0,2);
   var filters=new FlowLayoutPanel{Dock=DockStyle.Fill,WrapContents=false};layout.Controls.Add(filters,1,1);
   var query=new TextBox{Width=217,PlaceholderText="Cerca titolo o nome ROM",AccessibleName="Cerca nella classifica",BackColor=panel,ForeColor=Color.White};
   var state=new ComboBox{AccessibleName="Presenza in libreria"};SetupCombo(state,new[]{"Tutti i titoli","In libreria","Da cercare"},160);
   var kinds=new ComboBox{AccessibleName="Genere",DropDownWidth=300};SetupCombo(kinds,new[]{"Tutti i generi"},210);
   filters.Controls.AddRange(new Control[]{query,state,kinds});
   var rows=new ListView{View=View.Details,FullRowSelect=true,MultiSelect=false,HideSelection=false,Dock=DockStyle.Fill,BackColor=panel,ForeColor=Color.White,HeaderStyle=ColumnHeaderStyle.Nonclickable,Font=new Font("Segoe UI",11),AccessibleName="Giochi della classifica",ShowItemToolTips=true};
   rows.Columns.Add("#",50);rows.Columns.Add("GIOCO",305);rows.Columns.Add("GENERE",157);rows.Columns.Add("LIBRERIA",142);
   rows.Resize+=(s,e)=>rows.Columns[1].Width=Math.Max(230,rows.ClientSize.Width-378);
   layout.Controls.Add(rows,1,2);
   var left=new FlowLayoutPanel{Dock=DockStyle.Fill};layout.Controls.Add(left,0,3);
   var actions=new FlowLayoutPanel{Dock=DockStyle.Fill};layout.Controls.Add(actions,1,3);
   var info=new Label{ForeColor=muted,Height=46,Width=605,AutoEllipsis=true};
   actions.Controls.Add(info);
   Func<RankedTitle> selected=()=>rows.SelectedItems.Count==0?null:rows.SelectedItems[0].Tag as RankedTitle;
   int action=0;Game focus=null;string wanted=null;
   Action choose=()=>{
    var row=selected();if(row==null)return;
    wanted=row.Title;focus=row.Games.FirstOrDefault();
    if(focus==null&&active.SystemId=="mame"){MessageBox.Show(f,"Cerca nella tua raccolta il set "+row.Aliases.Replace("|"," / ")+". Copialo nella cartella ROM di MAME e aggiorna la libreria.",row.Title);return;}
    action=focus==null?2:1;f.Close();
   };
   var go=Btn("Vai al gioco",(s,e)=>choose(),161);
   var copy=Btn("Copia titolo",(s,e)=>{var row=selected();if(row==null)return;try{Clipboard.SetText(row.Title);info.Text="Titolo copiato   ·   "+row.Title;}catch(System.Runtime.InteropServices.ExternalException){MessageBox.Show(f,"Appunti occupati. Riprova.");}},140);
   var present=Btn("Tutti i presenti",(s,e)=>{action=1;f.Close();},162);
   actions.Controls.AddRange(new Control[]{go,copy,present,Btn("Chiudi",(s,e)=>f.Close(),100)});
   var sourceBtn=Btn("Fonte e criteri",(s,e)=>{
    if(active.SystemId=="spectrum"){Store.Open(SpectrumTop.Source);return;}
    if(!String.IsNullOrEmpty(active.Chart.Url))Store.Open(active.Chart.Url);
    else MessageBox.Show(f,active.Chart.Note+"\r\n\r\nLa ricerca confronta titolo, nome del file e nomi alternativi. Le diverse versioni contano una volta. Un titolo presente potrebbe richiedere BIOS o altri file.","Classifiche Luxgraph");
   },226);
   left.Controls.Add(sourceBtn);var secondary=Btn("GamesRadar+",(s,e)=>Store.Open(SpectrumTop.Second),126);left.Controls.Add(secondary);
   left.Controls.Add(Btn("Tutto il sistema",(s,e)=>{action=3;f.Close();},226));
   Action detail=()=>{
    var row=selected();go.Enabled=copy.Enabled=row!=null;
    go.Text=row==null||row.Games.Count>0?"Vai al gioco":active.SystemId=="mame"?"Nome set":"Importa…";
    string hint=row==null?"Nessun risultato. Modifica i filtri.":row.Games.Count>0?"Doppio clic per selezionare il gioco in libreria.":"Copia il titolo per cercarlo nella tua raccolta.";
    if(row!=null&&(active.Group=="Arcade"))hint+="   Set: "+String.Join(", ",row.Aliases.Split('|').Skip(active.SystemId=="mame"?0:1));
    info.Text=(active.SystemId=="mame"?active.Chart.Name+" · "+active.Titles.Count+" titoli catalogati":"Selezione editoriale Luxgraph · riconoscimento per nome o titolo")+"\r\n"+hint;
   };
   bool changing=false;
   Action render=()=>{
    if(changing)return;
    int count=active.Titles.Count(t=>t.Games.Count>0);
    present.Enabled=count!=0;
    rows.BeginUpdate();try{
     rows.Items.Clear();
     foreach(var t in active.Titles){
      int n=t.Games.Count;
      if((state.SelectedIndex==1&&n==0)||(state.SelectedIndex==2&&n!=0)||(kinds.SelectedIndex>0&&kinds.Text!=t.Genre)||t.Aliases.IndexOf(query.Text.Trim(),StringComparison.CurrentCultureIgnoreCase)<0)continue;
      var item=new ListViewItem(new[]{active.Chart.Ranked?t.Rank.ToString("00"):"—",t.Title,t.Genre,n==0?"Da cercare":n==1?"Presente":n+" versioni"}){Tag=t,ToolTipText=t.Aliases.Replace("|"," · "),ForeColor=n>0?RetroTheme.Cyan:RetroTheme.Text,BackColor=rows.Items.Count%2==0?panel:RetroTheme.Raised};
      rows.Items.Add(item);
     }
     if(rows.Items.Count>0){rows.Items[0].Selected=true;rows.Items[0].Focused=true;}
    }finally{rows.EndUpdate();}
    titleBar.Text=active.SystemName.Replace("Arcade · ","")+"   /   "+(active.SystemId=="mame"?active.Chart.Name.Split('·')[0].Trim():active.Chart.Ranked?"TOP "+active.Titles.Count:"CLASSICI")+"\r\n"+count+" in libreria   ·   "+(active.Titles.Count-count)+" da cercare   ·   "+rows.Items.Count+" mostrati";
    detail();
   };
   Action change=()=>{
    if(systems.SelectedItem==null)return;
    active=(Ranking)systems.SelectedItem;active.Ensure();changing=true;
    query.Clear();kinds.Items.Clear();kinds.Items.Add("Tutti i generi");
    kinds.Items.AddRange(active.Titles.Select(x=>x.Genre).Distinct().OrderBy(x=>x).ToArray());kinds.SelectedIndex=0;
    secondary.Visible=active.SystemId=="spectrum";sourceBtn.Width=secondary.Visible?106:226;sourceBtn.Text=active.SystemId=="mame"?"Apri fonte":active.SystemId=="spectrum"?"Sinclair":"Criteri della classifica";
    photo.Invalidate();changing=false;render();
   };
   Action group=()=>{
    var a=Ranking.All.Where(r=>r.Group==groups.Text).ToArray();
    systems.Items.Clear();systems.Items.AddRange(a);systems.SelectedIndex=Math.Max(0,Array.IndexOf(a,active));
   };
   rows.SelectedIndexChanged+=(s,e)=>detail();rows.ItemActivate+=(s,e)=>choose();
   systems.SelectedIndexChanged+=(s,e)=>change();groups.SelectedIndexChanged+=(s,e)=>group();
   state.SelectedIndexChanged+=(s,e)=>render();kinds.SelectedIndexChanged+=(s,e)=>render();query.TextChanged+=(s,e)=>render();
   f.KeyDown+=(s,e)=>{if(e.KeyCode==Keys.Escape){e.SuppressKeyPress=true;f.Close();}else if(e.Control&&e.KeyCode==Keys.F){e.SuppressKeyPress=true;query.Focus();query.SelectAll();}};
   groups.SelectedItem=active.Group;if(systems.Items.Count==0)group();
   previewDelay.Stop();preview.Suspend();
   try{f.ShowDialog(this);}finally{RequestPreview();QueueRefresh();}
   if(action==1)ApplyRanking(active,focus);
   if(action==2||action==3){search.Clear();genre.SelectedIndex=filter.SelectedIndex=sort.SelectedIndex=0;systemPicker.SelectedItem=active.SystemName;RefreshList();if(action==2)ShowConsoleManager(wanted);}
  }
 }
}
