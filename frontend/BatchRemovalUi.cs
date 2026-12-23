using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
public partial class ArcadeDesk {
 bool selectingBatch;int batchAnchor=-1;
 void SyncBatchSelection(){if(covers!=null)covers.Mark(list.SelectedIndices.Cast<int>().Where(i=>i<visibleGames.Count).Select(i=>visibleGames[i].Id));if(removeGame!=null)removeGame.Text=list.SelectedIndices.Count>1?"Elimina ("+list.SelectedIndices.Count+")…":"Elimina gioco…";}
 void ChooseBatchIndex(int index,bool toggle){if(index<0||index>=visibleGames.Count)return;int anchor=batchAnchor;selectingBatch=true;try{if(!toggle&&(ModifierKeys&Keys.Shift)!=0&&anchor>=0&&anchor<visibleGames.Count){if((ModifierKeys&Keys.Control)==0)list.SelectedIndices.Clear();for(int i=Math.Min(anchor,index);i<=Math.Max(anchor,index);i++)list.Items[i].Selected=true;}else if(toggle||(ModifierKeys&Keys.Control)!=0){list.Items[index].Selected=!list.Items[index].Selected;batchAnchor=index;}else{list.SelectedIndices.Clear();list.Items[index].Selected=true;batchAnchor=index;}if(list.Items[index].Selected)list.Items[index].Focused=true;}finally{selectingBatch=false;}SyncBatchSelection();if(list.Visible)list.EnsureVisible(index);if(covers!=null)covers.SelectIndex(index,true);SelectionChanged();}
 void SelectAllLibrary(){if(busy)return;selectingBatch=true;list.BeginUpdate();try{for(int i=0;i<visibleGames.Count;i++)list.Items[i].Selected=true;}finally{list.EndUpdate();selectingBatch=false;}SyncBatchSelection();SelectionChanged();}
 async Task ShowBatchRemoval(){var games=list.SelectedIndices.Cast<int>().Where(i=>i<visibleGames.Count).Select(i=>visibleGames[i]).ToList();if(games.Count==0)return;previewDelay.Stop();preview.Stop();BatchRemovalPlan all;SetBusy(true,"Analisi di "+games.Count+" giochi e dei file condivisi…");try{all=await Task.Run(()=>GameRemoval.BuildBatch(games));}catch(Exception ex){MessageBox.Show(this,ex.Message,"Pulizia multipla");return;}finally{SetBusy(false,"Pronto");RequestPreview();}if(all.Blocked!=null){MessageBox.Show(this,all.Blocked,"Selezione conservata",MessageBoxButtons.OK,MessageBoxIcon.Information);return;}
  var display=new RemovalPlan{Game=new Game{Title=games.Count+" giochi selezionati"},Files=all.Files,Preserved=all.Preserved};bool deleted=false;using(var dialog=CreateRemovalDialog(display,()=>deleted=true,personal=>GameRemoval.ExecuteBatch(personal?all:GameRemoval.WithoutPersonal(all)),String.Join("\r\n",games.Select(g=>ConsoleLibrary.SystemName(g)+" · "+g.Title))))dialog.ShowDialog(this);if(deleted){RefreshList();SyncBatchSelection();QueueRefresh();}RequestPreview();
 }
}
