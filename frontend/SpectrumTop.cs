using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;

public static class SpectrumTop {
 public const string Name="Top 50 · ZX Spectrum";
 public const string Source="https://worldofspectrum.net/archive/top-100/";
 public const string Second="https://www.gamesradar.com/best-spectrum-games/";
 public static readonly string[] Titles={
  "Head Over Heels","Manic Miner","Elite","Knight Lore","Jet Set Willy",
  "R-Type","Rainbow Islands","Back to Skool","Chase H.Q.","The Lords of Midnight",
  "Deathchase|3D Deathchase","Chaos|Chaos The Battle of Wizards|Chaos Battle of Wizards","Rebelstar|Rebel Star 1","Atic Atac","The Great Escape",
  "Jetpac","Sabre Wulf","Skool Daze","Ant Attack|3D Ant Attack","Laser Squad",
  "Quazatron","Chuckie Egg","The Sentinel","SimCity","RoboCop",
  "Target Renegade","Boulder Dash","Starquake","The Hobbit","Doomdark's Revenge",
  "Mercenary|Mercenary Escape from Targ","Carrier Command","Renegade","Fantasy World Dizzy|Dizzy 3 Fantasy World Dizzy","The Way of the Exploding Fist",
  "Gauntlet","Operation Wolf","Midnight Resistance","The New Zealand Story","Underwurlde",
  "Turrican","Bomb Jack","Bubble Bobble","Lemmings","Where Time Stood Still",
  "Saboteur!","Highway Encounter","Nebulus","Football Manager","Stop the Express"
 };
 static readonly Dictionary<string,int> keys=Build();
 static Dictionary<string,int> Build(){
  var d=new Dictionary<string,int>();
  for(int i=0;i<Titles.Length;i++)foreach(string alias in Titles[i].Split('|'))d[Key(alias)]=i+1;
  return d;
 }
 static string Key(string value){
  string s=Regex.Replace(value??"",@"\([^)]*\)|\[[^\]]*\]"," ").Trim();
  s=Regex.Replace(s,@"(?i)^(?:\d{3,6}\s*[-_. ]+|the\s+)|,\s*the$|[\s._-]+(?:48k|128k|side [ab]|part 1)$","").ToLowerInvariant();
  return Regex.Replace(s,"[^a-z0-9]","");
 }
 public static int Rank(Game game){
  if(game.System!="spectrum")return 0;
  int rank;
  if(keys.TryGetValue(Key(Path.GetFileNameWithoutExtension(game.FilePath)),out rank))return rank;
  return keys.TryGetValue(Key(game.Title),out rank)?rank:0;
 }
 static Dictionary<string,ChartEntry> byId;
 public static Chart Make(){
  var chart=new Chart{Name=Name,Ranked=true,Url=Source,Note="Selezione editoriale Luxgraph basata sulle due classifiche di Your Sinclair e su GamesRadar+. Posizioni fisse, anche se mancano giochi."};
  byId=new Dictionary<string,ChartEntry>();
  foreach(var g in Store.Games.Where(x=>x.System=="spectrum")){
   int n=Rank(g);if(n==0)continue;
   byId[g.Id]=new ChartEntry{Id=g.Id,Rank=n};chart.Entries.Add(byId[g.Id]);
  }
  return chart;
 }
 public static ChartEntry Entry(Game game){ChartEntry e;return byId.TryGetValue(game.Id,out e)?e:null;}
}
public partial class ArcadeDesk {
 void SpectrumSelection(string id){
  search.Clear();genre.SelectedIndex=0;systemPicker.SelectedItem="Sinclair ZX Spectrum";
  filter.SelectedItem=SpectrumTop.Name;sort.SelectedIndex=1;RefreshList(id);
 }
 void ShowSpectrumTop(){
  var found=Store.Games.Where(g=>g.System=="spectrum"&&SpectrumTop.Entry(g)!=null).ToLookup(g=>SpectrumTop.Entry(g).Rank);
  using(var f=new Form{Text="Luxgraph  ·  ZX Spectrum",ClientSize=new Size(810,650),MinimumSize=new Size(740,480),StartPosition=FormStartPosition.CenterParent,BackColor=bg,ForeColor=Color.White,Font=Font}){
   var layout=new TableLayoutPanel{Dock=DockStyle.Fill,RowCount=5,ColumnCount=1,Padding=new Padding(16)};
   foreach(int h in new[]{46,48,0,45,46})layout.RowStyles.Add(h==0?new RowStyle(SizeType.Percent,100):new RowStyle(SizeType.Absolute,h));
   f.Controls.Add(layout);
   layout.Controls.Add(new Label{Dock=DockStyle.Fill,Text="ZX SPECTRUM   /   TOP 50      ·      "+found.Count+" su 50 in libreria",ForeColor=RetroTheme.Gold,Font=new Font("Segoe UI",16,FontStyle.Bold)});
   layout.Controls.Add(new Label{Dock=DockStyle.Fill,Text="Classifica editoriale Luxgraph. Doppio clic per ritrovare il gioco in libreria.\r\nIl riconoscimento usa il nome del file o il titolo. Le varianti condividono la posizione."});
   var rows=new ListView{View=View.Details,FullRowSelect=true,MultiSelect=false,HideSelection=false,Dock=DockStyle.Fill,BackColor=panel,ForeColor=Color.White,HeaderStyle=ColumnHeaderStyle.Nonclickable,Font=new Font("Segoe UI",11)};
   rows.Columns.Add("#",54);rows.Columns.Add("GIOCO",340);rows.Columns.Add("GENERE",165);rows.Columns.Add("LIBRERIA",165);
   var genres="Puzzle|Platform|Spazio|Avventura|Platform|Sparatutto|Platform|Simulazione|Guida|Strategia|Corse|Strategia|Strategia|Avventura|Avventura|Arcade|Avventura|Simulazione|Avventura|Strategia|Azione|Platform|Puzzle|Gestionale|Azione|Picchiaduro|Puzzle|Avventura|Testuale|Strategia|Esplorazione|Strategia|Picchiaduro|Avventura|Picchiaduro|Azione|Sparatutto|Azione|Platform|Platform|Azione|Arcade|Platform|Puzzle|Avventura|Azione|Puzzle|Platform|Gestionale|Azione".Split('|');
   for(int i=1;i<=50;i++){
    int n=found[i].Count();
    rows.Items.Add(new ListViewItem(new[]{i.ToString("00"),SpectrumTop.Titles[i-1].Split('|')[0],genres[i-1],n==0?"Non trovato":n==1?"Disponibile":n+" versioni"}){Tag=found[i].FirstOrDefault(),ForeColor=n>0?RetroTheme.Cyan:RetroTheme.Muted});
   }
   layout.Controls.Add(rows);
   var actions=new FlowLayoutPanel{Dock=DockStyle.Fill};layout.Controls.Add(actions);
   Game chosen=null;bool apply=false,showAll=false;
   Action choose=()=>{chosen=rows.SelectedItems.Count==0?null:rows.SelectedItems[0].Tag as Game;if(chosen==null){MessageBox.Show(f,"Importa la ROM da Arcade, console e BIOS oppure verifica il nome del file.","Gioco non riconosciuto");return;}apply=true;f.Close();};
   rows.ItemActivate+=(s,e)=>choose();
   actions.Controls.Add(Btn("Vai al gioco",(s,e)=>choose(),155));
   var only=Btn("Mostra i presenti",(s,e)=>{apply=true;f.Close();},175);only.Enabled=found.Count>0;actions.Controls.Add(only);
   actions.Controls.Add(Btn("Tutto lo Spectrum",(s,e)=>{apply=true;showAll=true;f.Close();},185));
   actions.Controls.Add(Btn("Chiudi",(s,e)=>f.Close(),110));
   var links=new FlowLayoutPanel{Dock=DockStyle.Fill};layout.Controls.Add(links);
   links.Controls.Add(Btn("Fonte · Your Sinclair",(s,e)=>Store.Open(SpectrumTop.Source),220));
   links.Controls.Add(Btn("Fonte · GamesRadar+",(s,e)=>Store.Open(SpectrumTop.Second),220));
   f.ShowDialog(this);
   if(apply){if(showAll){systemPicker.SelectedItem="Sinclair ZX Spectrum";filter.SelectedIndex=genre.SelectedIndex=sort.SelectedIndex=0;search.Clear();RefreshList();}else SpectrumSelection(chosen==null?null:chosen.Id);}
  }
 }
}
