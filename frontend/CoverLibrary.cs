using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

// One control for the entire collection. Only the visible cards are drawn and loaded.
public sealed class CoverLibrary:ScrollableControl {
 readonly Dictionary<string,Bitmap> images=new Dictionary<string,Bitmap>();readonly LinkedList<string> order=new LinkedList<string>();readonly Timer loader=new Timer{Interval=100};
 IList<Game> games=new List<Game>();int selected=-1,revision;bool loadingImages;const int TileHeight=306,Gap=10;Font heading=new Font("Segoe UI",10,FontStyle.Bold),small=new Font("Segoe UI",8.5f);
 public event Action<int> SelectionRequested;public event EventHandler OpenRequested;
 public int Columns{get{return Math.Max(1,(ClientSize.Width-SystemInformation.VerticalScrollBarWidth-12)/174);}}
 int TileWidth{get{return Math.Max(140,(ClientSize.Width-SystemInformation.VerticalScrollBarWidth-12)/Columns);}}
 public int CachedImages{get{return images.Count;}} public int Loads{get;private set;}
 public CoverLibrary(){DoubleBuffered=true;AutoScroll=true;BackColor=RetroTheme.Surface;TabStop=true;AccessibleName="Libreria a copertine. Frecce per scegliere, Invio per giocare, Spazio per la scheda.";AccessibleRole=AccessibleRole.List;loader.Tick+=async(s,e)=>await LoadVisible();VisibleChanged+=(s,e)=>{if(Visible)loader.Start();else loader.Stop();};Scroll+=(s,e)=>{revision++;Invalidate();};}
 public void SetGames(IList<Game> value){games=value;selected=-1;revision++;AutoScrollPosition=Point.Empty;Measure();Invalidate();}
 public void ClearImages(){revision++;foreach(var value in images.Values)if(value!=null)value.Dispose();images.Clear();order.Clear();Invalidate();}
 public void SelectIndex(int index,bool reveal){selected=index;int previousScroll=AutoScrollPosition.Y;if(reveal&&index>=0){int top=(index/Columns)*TileHeight,bottom=top+TileHeight,position=-AutoScrollPosition.Y;if(top<position)AutoScrollPosition=new Point(0,top);else if(bottom>position+ClientSize.Height)AutoScrollPosition=new Point(0,Math.Max(0,bottom-ClientSize.Height));}if(previousScroll!=AutoScrollPosition.Y)revision++;Invalidate();}
 void Measure(){AutoScrollMinSize=new Size(0,((games.Count+Columns-1)/Columns)*TileHeight+8);}
 protected override void OnResize(EventArgs e){base.OnResize(e);Measure();if(selected>=0)SelectIndex(selected,true);Invalidate();}
 Rectangle Tile(int i){return new Rectangle(8+(i%Columns)*TileWidth,8+(i/Columns)*TileHeight+AutoScrollPosition.Y,TileWidth-Gap,TileHeight-Gap);}
 IEnumerable<int> VisibleIndices(){int start=Math.Max(0,(-AutoScrollPosition.Y/TileHeight)*Columns),end=Math.Min(games.Count,start+(ClientSize.Height/TileHeight+2)*Columns);for(int i=start;i<end;i++)yield return i;}
 async Task LoadVisible(){if(loadingImages||!Visible||IsDisposed)return;loadingImages=true;int version=revision;try{foreach(int index in VisibleIndices().ToArray()){if(index>=games.Count)continue;var game=games[index];if(images.ContainsKey(game.Id))continue;Loads++;Bitmap image=null;try{image=await Task.Run(()=>MediaAssets.Load(game,true,220,220));}catch(Exception){}if(IsDisposed||version!=revision||!Visible){if(image!=null)image.Dispose();break;}images[game.Id]=image;order.AddLast(game.Id);while(order.Count>128){string id=order.First.Value;order.RemoveFirst();var old=images[id];if(old!=null)old.Dispose();images.Remove(id);}Invalidate(Tile(index));if(version!=revision)break;}}finally{loadingImages=false;}}
 protected override void OnPaint(PaintEventArgs e){base.OnPaint(e);foreach(int i in VisibleIndices()){var game=games[i];var r=Tile(i);if(!e.ClipRectangle.IntersectsWith(r))continue;bool active=i==selected;using(var brush=new SolidBrush(active?Color.FromArgb(30,52,75):Color.FromArgb(15,21,39)))e.Graphics.FillRectangle(brush,r);var art=new Rectangle(r.X+8,r.Y+8,r.Width-16,205);Bitmap image;if(images.TryGetValue(game.Id,out image)&&image!=null){double scale=Math.Min((double)art.Width/image.Width,(double)art.Height/image.Height);int w=(int)(image.Width*scale),h=(int)(image.Height*scale);e.Graphics.InterpolationMode=InterpolationMode.HighQualityBicubic;e.Graphics.DrawImage(image,art.X+(art.Width-w)/2,art.Y+(art.Height-h)/2,w,h);}else{ArcadeScene.DrawHardwarePhoto(e.Graphics,art,game.System??"mame");using(var shade=new SolidBrush(Color.FromArgb(140,5,8,19)))e.Graphics.FillRectangle(shade,art);TextRenderer.DrawText(e.Graphics,images.ContainsKey(game.Id)?"IMMAGINE DA AGGIUNGERE":"CARICAMENTO…",small,art,RetroTheme.Muted,TextFormatFlags.HorizontalCenter|TextFormatFlags.Bottom|TextFormatFlags.WordBreak);}
  TextRenderer.DrawText(e.Graphics,game.Title,heading,new Rectangle(r.X+9,r.Y+219,r.Width-18,48),active?RetroTheme.Gold:RetroTheme.Text,TextFormatFlags.WordBreak|TextFormatFlags.EndEllipsis|TextFormatFlags.NoPadding);TextRenderer.DrawText(e.Graphics,ConsoleLibrary.SystemName(game),small,new Rectangle(r.X+9,r.Bottom-24,r.Width-18,18),RetroTheme.Muted,TextFormatFlags.EndEllipsis|TextFormatFlags.NoPadding);using(var pen=new Pen(active?RetroTheme.Cyan:RetroTheme.Line,active?2:1))e.Graphics.DrawRectangle(pen,r.X+1,r.Y+1,r.Width-2,r.Height-2);}}
 protected override void OnMouseDown(MouseEventArgs e){base.OnMouseDown(e);Focus();int row=(e.Y-AutoScrollPosition.Y-8)/TileHeight,col=(e.X-8)/TileWidth,index=row*Columns+col;if(e.Y>=8+AutoScrollPosition.Y&&e.X>=8&&col>=0&&col<Columns&&index>=0&&index<games.Count&&Tile(index).Contains(e.Location)&&SelectionRequested!=null)SelectionRequested(index);}
 protected override void OnMouseDoubleClick(MouseEventArgs e){base.OnMouseDoubleClick(e);if(selected>=0&&Tile(selected).Contains(e.Location)&&OpenRequested!=null)OpenRequested(this,EventArgs.Empty);}
 protected override bool IsInputKey(Keys key){return new[]{Keys.Left,Keys.Right,Keys.Up,Keys.Down,Keys.Home,Keys.End,Keys.PageUp,Keys.PageDown}.Contains(key&Keys.KeyCode)||base.IsInputKey(key);}
 protected override void OnKeyDown(KeyEventArgs e){base.OnKeyDown(e);int next=selected<0?0:selected;switch(e.KeyCode){case Keys.Left:next--;break;case Keys.Right:next++;break;case Keys.Up:next-=Columns;break;case Keys.Down:next+=Columns;break;case Keys.PageUp:next-=Columns*Math.Max(1,ClientSize.Height/TileHeight);break;case Keys.PageDown:next+=Columns*Math.Max(1,ClientSize.Height/TileHeight);break;case Keys.Home:next=0;break;case Keys.End:next=games.Count-1;break;case Keys.Space:if(OpenRequested!=null)OpenRequested(this,EventArgs.Empty);e.Handled=true;return;default:return;}if(games.Count>0&&SelectionRequested!=null)SelectionRequested(Math.Max(0,Math.Min(games.Count-1,next)));e.Handled=true;}
 protected override void Dispose(bool disposing){if(disposing){revision++;loader.Stop();loader.Dispose();foreach(var image in images.Values)if(image!=null)image.Dispose();images.Clear();heading.Dispose();small.Dispose();}base.Dispose(disposing);}
}
public partial class ArcadeDesk {
 CoverLibrary covers;ComboBox libraryViewPicker;bool changingLibraryView;
 bool CoversActive{get{return covers!=null&&covers.Visible;}}
 void SetCoverView(bool enabled){if(covers==null)return;IntPtr selectionHandle=list.Handle;int index=list.SelectedIndices.Count>0?list.SelectedIndices[0]:-1;covers.Visible=enabled;list.Visible=!enabled;if(enabled){covers.BringToFront();covers.SelectIndex(index,true);}else{list.BringToFront();if(index>=0&&index<list.VirtualListSize)list.EnsureVisible(index);}if(libraryViewPicker!=null){changingLibraryView=true;try{libraryViewPicker.SelectedIndex=enabled?0:1;}finally{changingLibraryView=false;}}}
 void ChooseLibraryIndex(int index){if(index<0||index>=visibleGames.Count)return;list.SelectedIndices.Clear();list.Items[index].Selected=true;if(list.Visible)list.EnsureVisible(index);if(covers!=null)covers.SelectIndex(index,true);}
 void RefreshMedia(){ClearArtworkCache();VideoLibrary.ClearLookup();if(covers!=null)covers.ClearImages();if(Selected!=null){RequestArtwork(Selected);RequestPreview();}QueueRefresh();}
}
