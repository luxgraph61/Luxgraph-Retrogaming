using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Windows.Forms;

public static class ArcadeScene {
 static Image room,hardware,spectrum,dos;static bool loaded;static readonly object imageLock=new object();
 static readonly string[] photoIds={"mame","nes","snes","megadrive","ps1","ps2","dreamcast","gamecube","c64","amiga","n64","mastersystem","pce","atari2600","fbneo","model2","model3","naomi","naomi2","atomiswave"};
 public static Image Room{get{Load();return room;}}
 public static Image Hardware{get{Load();return hardware;}}
 static void Load(){lock(imageLock){if(loaded)return;room=Read("luxgraph-room-photo-v1.png");hardware=Read("luxgraph-hardware-photo-v1.png");dos=Read("luxgraph-dos.png");spectrum=Read("luxgraph-spectrum-photo-v1.png");loaded=true;}}
 public static bool HasPhotograph(string system){Load();return system=="dos"?dos!=null:system=="spectrum"?spectrum!=null:hardware!=null&&Array.IndexOf(photoIds,system)>=0;}
 public static bool DrawHardwarePhoto(Graphics graphics,Rectangle bounds,string system){
  Load();var special=system=="dos"?dos:system=="spectrum"?spectrum:null;if(special!=null){lock(imageLock){double fit=Math.Min((double)bounds.Width/special.Width,(double)bounds.Height/special.Height);int w=Math.Max(1,(int)(special.Width*fit)),h=Math.Max(1,(int)(special.Height*fit));graphics.InterpolationMode=InterpolationMode.HighQualityBicubic;graphics.DrawImage(special,new Rectangle(bounds.X+(bounds.Width-w)/2,bounds.Y+(bounds.Height-h)/2,w,h));}return true;}int index=Array.IndexOf(photoIds,system);if(hardware==null||index<0)return false;
  lock(imageLock){
   int left=(index%5)*hardware.Width/5,right=(index%5+1)*hardware.Width/5;
   int top=(index/5)*hardware.Height/4,bottom=(index/5+1)*hardware.Height/4;
   var source=new Rectangle(left+2,top+2,right-left-4,bottom-top-4);
   double scale=Math.Min((double)bounds.Width/source.Width,(double)bounds.Height/source.Height);
   int width=Math.Max(1,(int)(source.Width*scale)),height=Math.Max(1,(int)(source.Height*scale));
   graphics.InterpolationMode=InterpolationMode.HighQualityBicubic;
   graphics.DrawImage(hardware,new Rectangle(bounds.X+(bounds.Width-width)/2,bounds.Y+(bounds.Height-height)/2,width,height),source,GraphicsUnit.Pixel);
  }return true;
 }
 static Image Read(string name){string path=Store.PathIn("frontend/assets/"+name);if(!File.Exists(path))return null;using(var source=Image.FromFile(path))return new Bitmap(source);}
 public static void Paint(Control control,Graphics graphics){for(Control ancestor=control.Parent;ancestor!=null&&!(ancestor is Form);ancestor=ancestor.Parent)if(ancestor.GetType()==typeof(TableLayoutPanel)){graphics.Clear(ancestor.BackColor);return;}var form=control.FindForm();RetroBackdrop root=null;if(form!=null)foreach(Control child in form.Controls){root=child as RetroBackdrop;if(root!=null)break;}if(root!=null)root.DrawScene(control,graphics);else graphics.Clear(RetroTheme.Background);}
 public static void LabelBackground(Control control,Graphics graphics){if(control.Parent is SceneLayout||control.Parent is SceneFlow||control.Parent is RetroBackdrop)Paint(control,graphics);else graphics.Clear(control.Parent==null?RetroTheme.Background:control.Parent.BackColor);}
 public static void Logo(Graphics graphics,string text,Rectangle bounds,Color top,Color bottom){if(bounds.Width<20||bounds.Height<10)return;using(var family=new FontFamily("Impact"))using(var path=new GraphicsPath()){path.AddString(text,family,(int)FontStyle.Regular,80,Point.Empty,StringFormat.GenericTypographic);RectangleF source=path.GetBounds();float scale=Math.Min((bounds.Width-20)/source.Width,(bounds.Height-15)/source.Height);using(var matrix=new Matrix()){matrix.Translate(bounds.X+(bounds.Width-source.Width*scale)/2-source.X*scale,bounds.Y+(bounds.Height-source.Height*scale)/2-source.Y*scale);matrix.Scale(scale,scale);path.Transform(matrix);}var old=graphics.SmoothingMode;graphics.SmoothingMode=SmoothingMode.AntiAlias;for(int width=19;width>=9;width-=2)using(var glow=new Pen(Color.FromArgb(15,RetroTheme.Cyan),width)){glow.LineJoin=LineJoin.Round;graphics.DrawPath(glow,path);}using(var pen=new Pen(Color.FromArgb(4,7,24),9)){pen.LineJoin=LineJoin.Round;graphics.DrawPath(pen,path);}using(var pen=new Pen(RetroTheme.Cyan,5)){pen.LineJoin=LineJoin.Round;graphics.DrawPath(pen,path);}using(var pen=new Pen(Color.FromArgb(4,9,30),2))graphics.DrawPath(pen,path);using(var brush=new LinearGradientBrush(bounds,top,bottom,90f))graphics.FillPath(brush,path);graphics.SmoothingMode=old;}}
}
public class SceneLayout:TableLayoutPanel {
 public SceneLayout(){DoubleBuffered=true;BackColor=RetroTheme.Background;}
 protected override void OnPaintBackground(PaintEventArgs e){ArcadeScene.Paint(this,e.Graphics);}
}
public class SceneFlow:FlowLayoutPanel {
 public SceneFlow(){DoubleBuffered=true;BackColor=RetroTheme.Background;}
 protected override void OnPaintBackground(PaintEventArgs e){ArcadeScene.Paint(this,e.Graphics);}
}
public class SceneLabel:Label {
 public bool Solid;
 protected override void OnPaintBackground(PaintEventArgs e){if(Solid)e.Graphics.Clear(BackColor);else ArcadeScene.LabelBackground(this,e.Graphics);}
}
public class SceneLink:LinkLabel {
 protected override void OnPaintBackground(PaintEventArgs e){ArcadeScene.LabelBackground(this,e.Graphics);}
}
public sealed class ConsoleRibbon:Control {
 const int PerPage=7,ArrowWidth=28;
 readonly string[] names=new[]{"ARCADE"}.Concat(ConsoleLibrary.Profiles.Select(p=>p.Label??p.Name)).ToArray();
 int selected=-1,hover=-1,page;
 public event Action<int> SystemSelected;
 public ConsoleRibbon(){
  DoubleBuffered=true;TabStop=true;Cursor=Cursors.Hand;Dock=DockStyle.Fill;
  AccessibleName="Scegli console. Frecce laterali per cambiare pagina.";
  AccessibleRole=AccessibleRole.ToolBar;
 }
 public void SetSelection(int system){selected=system-1;if(selected>=0)page=selected/PerPage;Invalidate();}
 Rectangle Tile(int index){
  int column=index-page*PerPage,space=Math.Max(1,Width-ArrowWidth*2);
  int left=ArrowWidth+column*space/PerPage,right=ArrowWidth+(column+1)*space/PerPage;
  return new Rectangle(left+3,2,Math.Max(1,right-left-6),Math.Max(1,Height-5));
 }
 int Hit(int x){
  if(x<ArrowWidth)return -2;
  if(x>=Width-ArrowWidth)return -3;
  int index=page*PerPage+(x-ArrowWidth)*PerPage/Math.Max(1,Width-ArrowWidth*2);
  return index<names.Length?index:-1;
 }
 void ChangePage(int direction){page=Math.Max(0,Math.Min((names.Length-1)/PerPage,page+direction));hover=-1;Invalidate();}
 protected override void OnMouseMove(MouseEventArgs e){int next=Hit(e.X);if(next!=hover){hover=next;Invalidate();}base.OnMouseMove(e);}
 protected override void OnMouseLeave(EventArgs e){hover=-1;Invalidate();base.OnMouseLeave(e);}
 protected override void OnMouseClick(MouseEventArgs e){
  base.OnMouseClick(e);Focus();int next=Hit(e.X);
  if(next==-2)ChangePage(-1);else if(next==-3)ChangePage(1);else if(next>=0&&SystemSelected!=null)SystemSelected(next+1);
 }
 protected override bool IsInputKey(Keys key){return key==Keys.Left||key==Keys.Right||key==Keys.PageUp||key==Keys.PageDown||base.IsInputKey(key);}
 protected override void OnKeyDown(KeyEventArgs e){
  if(e.KeyCode==Keys.PageUp||e.KeyCode==Keys.PageDown){ChangePage(e.KeyCode==Keys.PageUp?-1:1);e.Handled=true;}
  if(e.KeyCode==Keys.Left||e.KeyCode==Keys.Right){
   int next=Math.Max(0,Math.Min(names.Length-1,selected+(e.KeyCode==Keys.Left?-1:1)));
   if(SystemSelected!=null)SystemSelected(next+1);e.Handled=true;
  }
  base.OnKeyDown(e);
 }
 protected override void OnPaintBackground(PaintEventArgs e){ArcadeScene.Paint(this,e.Graphics);}
 protected override void OnPaint(PaintEventArgs e){
  var g=e.Graphics;
  using(var font=new Font("Consolas",9.5f,FontStyle.Bold)){
   for(int i=page*PerPage;i<Math.Min(names.Length,(page+1)*PerPage);i++){
    var r=Tile(i);if(r.Width<14||r.Height<24)continue;
    bool active=i==selected;Color color=active?RetroTheme.Gold:i%3==0?RetroTheme.Pink:RetroTheme.Cyan;
    using(var brush=new LinearGradientBrush(r,active?Color.FromArgb(39,44,75):Color.FromArgb(15,20,45),Color.FromArgb(13,14,31),90f))g.FillRectangle(brush,r);
    using(var glow=new Pen(Color.FromArgb(active?110:hover==i?90:45,color),active?5:3))g.DrawRectangle(glow,r.X+2,r.Y+2,r.Width-4,r.Height-4);
    RetroTheme.Frame(g,new Rectangle(r.X+1,r.Y+1,r.Width-2,r.Height-2),color,7);
    var target=new Rectangle(r.X+5,r.Y+4,r.Width-10,Math.Max(1,r.Height-25));
    ArcadeScene.DrawHardwarePhoto(g,target,i==0?"mame":ConsoleLibrary.Profiles[i-1].Id);
    TextRenderer.DrawText(g,names[i],font,new Rectangle(r.X+2,r.Bottom-21,r.Width-4,18),active?RetroTheme.Gold:RetroTheme.Text,TextFormatFlags.HorizontalCenter|TextFormatFlags.VerticalCenter|TextFormatFlags.EndEllipsis|TextFormatFlags.NoPadding);
   }
   TextRenderer.DrawText(g,"‹",font,new Rectangle(0,0,ArrowWidth,Height),page>0?RetroTheme.Gold:RetroTheme.Muted,TextFormatFlags.HorizontalCenter|TextFormatFlags.VerticalCenter);
   TextRenderer.DrawText(g,"›",font,new Rectangle(Width-ArrowWidth,0,ArrowWidth,Height),page<(names.Length-1)/PerPage?RetroTheme.Gold:RetroTheme.Muted,TextFormatFlags.HorizontalCenter|TextFormatFlags.VerticalCenter);
  }
 }
}
