using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

public partial class ArcadeDesk {
 readonly LibraryViewCache viewCache=new LibraryViewCache();
 readonly System.Windows.Forms.Timer artworkDelay=new System.Windows.Forms.Timer{Interval=150};
 readonly System.Windows.Forms.Timer selectionClearDelay=new System.Windows.Forms.Timer{Interval=35};
 readonly SemaphoreSlim artworkGate=new SemaphoreSlim(1,1);
 readonly Dictionary<string,Bitmap> artworkCache=new Dictionary<string,Bitmap>();
 readonly LinkedList<string> artworkOrder=new LinkedList<string>();
 string displayedArtwork,pendingArtwork;int artworkRevision;
 public int ArtworkLoads{get;private set;}
 public int ArtworkApplied{get;private set;}
 public bool ArtworkPending{get{return artworkDelay.Enabled||pendingArtwork!=null;}}
 void InitializeArtwork(){selectionClearDelay.Tick+=(s,e)=>{selectionClearDelay.Stop();if(!refreshing&&Selected==null)ShowGame();};artworkDelay.Tick+=async(s,e)=>{artworkDelay.Stop();var game=Selected;if(game==null||busy)return;int revision=artworkRevision;Bitmap loaded=null;bool present=true;await artworkGate.WaitAsync();try{if(IsDisposed||revision!=artworkRevision)return;Bitmap cached;if(artworkCache.TryGetValue(game.Id,out cached))loaded=new Bitmap(cached);else{ArtworkLoads++;loaded=await Task.Run(()=>LoadArtwork(game));}if(ConsoleLibrary.IsConsole(game))present=await Task.Run(()=>File.Exists(game.FilePath));await Task.Run(()=>VideoLibrary.Find(game));if(IsDisposed||revision!=artworkRevision||Selected==null||Selected.Id!=game.Id)return;
   RememberArtwork(game.Id,loaded);if(picture.Image!=null)picture.Image.Dispose();picture.Image=loaded;loaded=null;displayedArtwork=game.Id;pendingArtwork=null;ArtworkApplied++;viewCache.MarkPresent(game,present);UpdateRankInfo(game);picture.Invalidate();if(list.SelectedIndices.Count>0)list.RedrawItems(list.SelectedIndices[0],list.SelectedIndices[0],false);
  }catch(Exception){if(!IsDisposed&&revision==artworkRevision)pendingArtwork=null;}finally{if(loaded!=null)loaded.Dispose();artworkGate.Release();}};
  FormClosed+=(s,e)=>{artworkRevision++;artworkDelay.Dispose();selectionClearDelay.Dispose();foreach(var bitmap in artworkCache.Values)bitmap.Dispose();artworkCache.Clear();};}
 void SelectionChanged(){if(refreshing||selectingBatch)return;SyncBatchSelection();if(Selected==null){selectionClearDelay.Stop();selectionClearDelay.Start();return;}selectionClearDelay.Stop();if(covers!=null)covers.SelectIndex(list.SelectedIndices[0],true);ShowGame();}
 void RequestArtwork(Game game){artworkDelay.Stop();artworkRevision++;if(game==null){pendingArtwork=null;displayedArtwork=null;if(picture.Image!=null){picture.Image.Dispose();picture.Image=null;}return;}if(displayedArtwork==game.Id&&picture.Image!=null){pendingArtwork=null;return;}pendingArtwork=game.Id;artworkDelay.Start();}
 void RememberArtwork(string id,Bitmap image){Bitmap old;if(artworkCache.TryGetValue(id,out old)){artworkOrder.Remove(id);old.Dispose();}artworkCache[id]=new Bitmap(image);artworkOrder.AddLast(id);while(artworkOrder.Count>24){string first=artworkOrder.First.Value;artworkOrder.RemoveFirst();artworkCache[first].Dispose();artworkCache.Remove(first);}}
 void ClearArtworkCache(){artworkRevision++;artworkDelay.Stop();pendingArtwork=null;displayedArtwork=null;foreach(var bitmap in artworkCache.Values)bitmap.Dispose();artworkCache.Clear();artworkOrder.Clear();}
 Bitmap ArtworkForCard(Game game){if(displayedArtwork==game.Id&&picture.Image!=null)return new Bitmap(picture.Image);Bitmap cached;if(artworkCache.TryGetValue(game.Id,out cached))return new Bitmap(cached);return LoadArtwork(game);}
 static Bitmap LoadArtwork(Game game){var custom=MediaAssets.Load(game,false,960,640);if(custom!=null)return custom;string family=ArcadeSupport.IsArcade(ConsoleLibrary.Profile(game))?ArcadeSupport.SourceId(game):Discovery.Family(game);string file=new[]{"snap/"+game.Id+".png","snap/"+family+".png","titles/"+game.Id+".png","titles/"+family+".png"}.Distinct().Select(Store.PathIn).FirstOrDefault(File.Exists);try{if(file!=null){using(var source=Image.FromFile(file)){double scale=Math.Min(1,Math.Min(720.0/source.Width,480.0/source.Height));var result=new Bitmap(Math.Max(1,(int)(source.Width*scale)),Math.Max(1,(int)(source.Height*scale)));using(var graphics=Graphics.FromImage(result)){graphics.InterpolationMode=InterpolationMode.HighQualityBicubic;graphics.DrawImage(source,0,0,result.Width,result.Height);}return result;}}}catch(IOException){}catch(ArgumentException){}return RetroArtwork.Create(game);}
 void UpdateRankInfo(Game g){var chart=Discovery.ChartFor(filter.Text);var entry=Discovery.Entry(chart,g);rankInfo.Text=(entry!=null?(chart.Ranked?"#"+entry.Rank+" nella classifica selezionata":"Nella selezione TechRadar")+(entry.Score>0?"  ·  "+entry.Score.ToString("0.00")+"/5  ·  "+entry.Votes+" voti":""):(ConsoleLibrary.IsConsole(g)?ConsoleLibrary.SystemName(g):g.Id)+"  ·  "+g.Buttons+" pulsanti")+"\r\n"+(ChdIntegrity.Error(g)!=null?"ROM: CHD non valido":VideoLibrary.Known(g)!=null?"Anteprima video disponibile":"ROM: "+AuditLabel(g))+"  ·  clic per scheda e istruzioni";}
}
