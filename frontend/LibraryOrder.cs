using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using System.Threading.Tasks;

public partial class ArcadeDesk {
 static readonly int[] ascending={1,0,2,4,8},descending={6,5,3,7,9};
 static readonly string[] headings={"#","GIOCO","ANNO","GENERE","ROM"};
 void ClickOrder(int column){
  if(busy||column<0||column>=headings.Length)return;
  sort.SelectedIndex=sort.SelectedIndex==ascending[column]?descending[column]:ascending[column];
 }
 void SortChanged(){
  var ids=new HashSet<string>(list.SelectedIndices.Cast<int>().Where(i=>i<visibleGames.Count).Select(i=>visibleGames[i].Id));
  SaveBrowsing();RefreshLibrary(null,ids);
 }
 List<Game> OrderedLibrary(List<Game> items,Chart chart){
  int mode=Math.Max(0,sort.SelectedIndex);
  for(int i=0;i<headings.Length;i++){
   string label=headings[i]+(ascending[i]==mode?" ▲":descending[i]==mode?" ▼":"");
   if(list.Columns[i].Text!=label)list.Columns[i].Text=label;
  }
  bool rank=mode==1||mode==6;
  var ranking=chart??(systemPicker.Text=="Sinclair ZX Spectrum"?Discovery.ChartFor(SpectrumTop.Name):rank?Discovery.Charts.FirstOrDefault(c=>c.Ranked):null);
  viewCache.Reset(items,ranking,accent);
  var strings=StringComparer.CurrentCultureIgnoreCase;
  IOrderedEnumerable<Game> result;
  if(rank){
   Func<Game,int> key=g=>{var e=Discovery.Entry(ranking,g);return e==null||e.Rank<=0?Int32.MaxValue:(mode==6?-e.Rank:e.Rank);};
   result=items.OrderBy(key);
  }else if(mode==2||mode==3){
   result=items.OrderBy(g=>{int y;return Int32.TryParse(g.Year,out y)?(mode==3?-y:y):Int32.MaxValue;});
  }else{
   Func<Game,string> key=g=>g.Title;
   if(mode==4||mode==7)key=Discovery.Genre;
   if(mode==8||mode==9)key=viewCache.Status;
   result=descending.Contains(mode)?items.OrderByDescending(key,strings):items.OrderBy(key,strings);
  }
  var ordered=result.ThenBy(g=>g.Title,strings).ThenBy(g=>g.FilePath,StringComparer.OrdinalIgnoreCase).ThenBy(g=>g.Id).ToList();
  items.Clear();items.AddRange(ordered);return items;
 }
 async Task FindCopies(){
  if(busy)return;
  var snapshot=visibleGames;
  SetBusy(true,"Confronto dei file console visibili in corso…");
  try{
   var extras=await Task.Run(()=>ConsoleMedia.ExtraCopies(snapshot));
   if(snapshot!=visibleGames){MessageBox.Show(this,"La lista è cambiata. Ripeti la ricerca dei doppioni.");return;}
   if(extras.Count==0){MessageBox.Show(this,"Nessun doppione tra le ROM singole visibili della stessa console e formato. Playlist e set arcade sono esclusi.","Ricerca doppioni");return;}
   var ids=new HashSet<string>(extras.Select(g=>g.Id));
   SetCoverView(false);
   RefreshLibrary(null,ids);
   MessageBox.Show(this,"Copie identiche selezionate: "+extras.Count+". Per ogni gruppo è rimasto deselezionato il percorso più corto. Nessun file è stato eliminato.\r\n\r\n"+String.Join("\r\n",extras.Take(8).Select(g=>g.FilePath))+"\r\n\r\nControlla i percorsi prima di usare Elimina. Per cambiare scelta usa Ctrl + clic.","Doppioni tra le ROM singole visibili");
  }catch(Exception ex){MessageBox.Show(this,ex.Message,"Ricerca doppioni interrotta");}
  finally{SetBusy(false,"Pronto");}
 }
}
