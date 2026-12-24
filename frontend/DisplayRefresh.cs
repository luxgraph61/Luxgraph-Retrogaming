using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

public class GameListView:ListView {
 readonly ImageList rowHeight=new ImageList{ImageSize=new Size(1,27)};
 [DllImport("user32.dll")]static extern IntPtr SendMessage(IntPtr window,int message,IntPtr mask,IntPtr value);
 public GameListView(){DoubleBuffered=true;OwnerDraw=true;SmallImageList=rowHeight;}
 protected override void OnDrawColumnHeader(DrawListViewColumnHeaderEventArgs e){using(var brush=new SolidBrush(Color.FromArgb(27,34,62)))e.Graphics.FillRectangle(brush,e.Bounds);using(var font=new Font("Consolas",8.5f,FontStyle.Bold))TextRenderer.DrawText(e.Graphics,e.Header.Text,font,new Rectangle(e.Bounds.X+4,e.Bounds.Y,Math.Max(1,e.Bounds.Width-4),e.Bounds.Height),e.Header.Text.Contains("▲")||e.Header.Text.Contains("▼")?RetroTheme.Cyan:RetroTheme.Muted,TextFormatFlags.NoPadding|TextFormatFlags.Left|TextFormatFlags.VerticalCenter|TextFormatFlags.EndEllipsis|TextFormatFlags.SingleLine);using(var pen=new Pen(RetroTheme.Line))e.Graphics.DrawLine(pen,e.Bounds.Left,e.Bounds.Bottom-1,e.Bounds.Right,e.Bounds.Bottom-1);}
 protected override void OnDrawItem(DrawListViewItemEventArgs e){if(View!=View.Details){e.DrawDefault=true;return;}int x=e.Bounds.Left;for(int i=0;i<Columns.Count&&i<e.Item.SubItems.Count;i++){var bounds=new Rectangle(x,e.Bounds.Top,Columns[i].Width,e.Bounds.Height);PaintCell(e.Graphics,e.Item,e.ItemIndex,i,bounds);x+=Columns[i].Width;}}
 protected override void OnDrawSubItem(DrawListViewSubItemEventArgs e){PaintCell(e.Graphics,e.Item,e.ItemIndex,e.ColumnIndex,e.Bounds);}
 void PaintCell(Graphics graphics,ListViewItem item,int index,int column,Rectangle bounds){if(bounds.Width<1)return;bool selected=item.Selected;Color background=selected?Color.FromArgb(28,65,85):index%2==0?RetroTheme.Surface:Color.FromArgb(21,28,54);using(var brush=new SolidBrush(background))graphics.FillRectangle(brush,bounds);Color foreground=column==1?RetroTheme.Text:column==4?Color.FromArgb(105,218,186):RetroTheme.Muted;if(selected)foreground=column==1?Color.White:RetroTheme.Cyan;if(column==0&&selected)using(var brush=new SolidBrush(RetroTheme.Pink))graphics.FillRectangle(brush,bounds.X,bounds.Y,3,bounds.Height);TextRenderer.DrawText(graphics,item.SubItems[column].Text,Font,new Rectangle(bounds.X+8,bounds.Y,Math.Max(1,bounds.Width-10),bounds.Height),foreground,TextFormatFlags.Left|TextFormatFlags.VerticalCenter|TextFormatFlags.EndEllipsis|TextFormatFlags.SingleLine|TextFormatFlags.NoPadding);if(selected)using(var pen=new Pen(Color.FromArgb(48,115,134)))graphics.DrawLine(pen,bounds.Left,bounds.Bottom-1,bounds.Right,bounds.Bottom-1);}
 protected override void Dispose(bool disposing){if(disposing)rowHeight.Dispose();base.Dispose(disposing);}
 protected override void OnHandleCreated(EventArgs e){base.OnHandleCreated(e);SendMessage(Handle,0x1036,new IntPtr(0x10000),new IntPtr(0x10000));}
 public void RefreshRows(){if(!IsHandleCreated||IsDisposed||!Visible)return;Invalidate(true);if(VirtualListSize>0){int first=TopItem==null?0:TopItem.Index;int count=Math.Max(1,ClientSize.Height/Math.Max(1,Font.Height)+3);RedrawItems(Math.Max(0,first),Math.Min(VirtualListSize-1,first+count),true);}Update();}
}
public partial class ArcadeDesk {
 [DllImport("user32.dll")]static extern bool RedrawWindow(IntPtr handle,IntPtr rectangle,IntPtr region,uint flags);
 readonly Timer redrawDelay=new Timer{Interval=120};
 readonly Timer recoveryDelay=new Timer{Interval=180};int recoveryPass;FormWindowState dashboardWindowState=FormWindowState.Normal;
 void InitializeRefresh(){redrawDelay.Tick+=(s,e)=>{redrawDelay.Stop();RefreshDashboard();};recoveryDelay.Tick+=(s,e)=>{if(IsDisposed||WindowState==FormWindowState.Minimized){recoveryDelay.Stop();return;}RefreshDashboard();if(++recoveryPass>=4)recoveryDelay.Stop();};Activated+=(s,e)=>{VideoLibrary.ClearLookup();ClearArtworkCache();if(Selected!=null){viewCache.Reset(visibleGames,Discovery.ChartFor(filter.Text),accent);RequestArtwork(Selected);RequestPreview();}RecoverDisplay();};ResizeEnd+=(s,e)=>QueueRefresh();VisibleChanged+=(s,e)=>RecoverDisplay();Resize+=(s,e)=>{if(WindowState!=FormWindowState.Minimized){dashboardWindowState=WindowState;RecoverDisplay();}};Shown+=(s,e)=>RecoverDisplay();FormClosed+=(s,e)=>{redrawDelay.Dispose();recoveryDelay.Dispose();};}
 void PrepareGameWindow(){dashboardWindowState=WindowState;redrawDelay.Stop();recoveryDelay.Stop();previewDelay.Stop();if(preview!=null)preview.Stop();WindowState=FormWindowState.Minimized;}
 void RestoreDashboard(){if(IsDisposed)return;WindowState=dashboardWindowState==FormWindowState.Minimized?FormWindowState.Normal:dashboardWindowState;Show();Activate();PerformLayout();ClearArtworkCache();if(Selected!=null){viewCache.Reset(visibleGames,Discovery.ChartFor(filter.Text),accent);RequestArtwork(Selected);}RequestPreview();RecoverDisplay();}
 void RecoverDisplay(){if(IsDisposed||Disposing||WindowState==FormWindowState.Minimized)return;QueueRefresh();recoveryPass=0;recoveryDelay.Stop();recoveryDelay.Start();}
 void QueueRefresh(){if(IsDisposed||Disposing||WindowState==FormWindowState.Minimized)return;redrawDelay.Stop();redrawDelay.Start();}
 void RefreshDashboard(){if(IsDisposed||Disposing||!IsHandleCreated||WindowState==FormWindowState.Minimized)return;Invalidate(true);RedrawWindow(Handle,IntPtr.Zero,IntPtr.Zero,0x1|0x4|0x80|0x100|0x400);((GameListView)list).RefreshRows();picture.Invalidate();Update();}
 protected override void WndProc(ref Message message){base.WndProc(ref message);if(message.Msg==0x7e||message.Msg==0x31e)RecoverDisplay();}
}
