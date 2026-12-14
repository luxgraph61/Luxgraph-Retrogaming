using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Windows.Forms;

public static class RetroTheme {
 public static readonly Color Background=Color.FromArgb(9,11,28),Surface=Color.FromArgb(18,23,49),Raised=Color.FromArgb(27,34,65),Cyan=Color.FromArgb(64,235,244),Pink=Color.FromArgb(255,77,168),Gold=Color.FromArgb(255,213,87),Text=Color.FromArgb(235,241,255),Muted=Color.FromArgb(152,169,205),Line=Color.FromArgb(49,65,103);
 public static Point[] Outline(Rectangle r,int cut){return new[]{new Point(r.Left+cut,r.Top),new Point(r.Right,r.Top),new Point(r.Right,r.Bottom-cut),new Point(r.Right-cut,r.Bottom),new Point(r.Left,r.Bottom),new Point(r.Left,r.Top+cut)};}
 public static void Frame(Graphics g,Rectangle r,Color color,int cut){if(r.Width<1||r.Height<1)return;using(var pen=new Pen(color))g.DrawPolygon(pen,Outline(r,cut));}
 static readonly Dictionary<char,string> glyphs=new Dictionary<char,string>{
  {'A',"01110/10001/10001/11111/10001/10001/10001"},{'B',"11110/10001/10001/11110/10001/10001/11110"},{'C',"01111/10000/10000/10000/10000/10000/01111"},{'D',"11110/10001/10001/10001/10001/10001/11110"},{'E',"11111/10000/10000/11110/10000/10000/11111"},{'F',"11111/10000/10000/11110/10000/10000/10000"},{'G',"01111/10000/10000/10111/10001/10001/01111"},{'H',"10001/10001/10001/11111/10001/10001/10001"},{'I',"11111/00100/00100/00100/00100/00100/11111"},{'J',"00111/00010/00010/00010/10010/10010/01100"},{'K',"10001/10010/10100/11000/10100/10010/10001"},{'L',"10000/10000/10000/10000/10000/10000/11111"},{'M',"10001/11011/10101/10101/10001/10001/10001"},{'N',"10001/11001/10101/10011/10001/10001/10001"},{'O',"01110/10001/10001/10001/10001/10001/01110"},{'P',"11110/10001/10001/11110/10000/10000/10000"},{'Q',"01110/10001/10001/10001/10101/10010/01101"},{'R',"11110/10001/10001/11110/10100/10010/10001"},{'S',"01111/10000/10000/01110/00001/00001/11110"},{'T',"11111/00100/00100/00100/00100/00100/00100"},{'U',"10001/10001/10001/10001/10001/10001/01110"},{'V',"10001/10001/10001/10001/10001/01010/00100"},{'W',"10001/10001/10001/10101/10101/10101/01010"},{'X',"10001/10001/01010/00100/01010/10001/10001"},{'Y',"10001/10001/01010/00100/00100/00100/00100"},{'Z',"11111/00001/00010/00100/01000/10000/11111"}};
 public static void PixelText(Graphics g,string text,int x,int y,int scale,Color color){using(var brush=new SolidBrush(color)){foreach(char c in text.ToUpperInvariant()){string glyph;if(glyphs.TryGetValue(c,out glyph)){string[] rows=glyph.Split('/');for(int row=0;row<7;row++)for(int col=0;col<5;col++)if(rows[row][col]=='1')g.FillRectangle(brush,x+col*scale,y+row*scale,scale,scale);}x+=6*scale;}}}
 public static void Invader(Graphics g,int x,int y,int scale,Color color){string[] rows={"00100000100","00010001000","00111111100","01101110110","11111111111","10111111101","10100000101","00011011000"};using(var brush=new SolidBrush(color))for(int row=0;row<rows.Length;row++)for(int col=0;col<rows[row].Length;col++)if(rows[row][col]=='1')g.FillRectangle(brush,x+col*scale,y+row*scale,scale,scale);}
 [DllImport("user32.dll")]static extern bool DestroyIcon(IntPtr icon);
 public static Icon CreateIcon(){using(var bitmap=new Bitmap(48,48)){using(var g=Graphics.FromImage(bitmap)){g.Clear(Background);Invader(g,7,12,3,Cyan);using(var brush=new SolidBrush(Pink))g.FillRectangle(brush,5,42,38,3);}IntPtr handle=bitmap.GetHicon();try{return (Icon)Icon.FromHandle(handle).Clone();}finally{DestroyIcon(handle);}}}
}

public sealed class RetroBackdrop:TableLayoutPanel {
 Bitmap scene;
 public RetroBackdrop(){DoubleBuffered=true;BackColor=RetroTheme.Background;}
 public void DrawScene(Control control,Graphics graphics){if(Width<1||Height<1)return;if(scene==null||scene.Size!=ClientSize){if(scene!=null)scene.Dispose();scene=new Bitmap(Width,Height);using(var g=Graphics.FromImage(scene)){g.Clear(RetroTheme.Background);var image=ArcadeScene.Room;if(image!=null){double factor=Math.Max((double)Width/image.Width,(double)Height/image.Height);int width=(int)(image.Width*factor),height=(int)(image.Height*factor);g.InterpolationMode=InterpolationMode.HighQualityBicubic;g.DrawImage(image,(Width-width)/2,(Height-height)/2,width,height);}}}Point offset=control==this?Point.Empty:PointToClient(control.PointToScreen(Point.Empty));graphics.DrawImageUnscaled(scene,-offset.X,-offset.Y);}
 protected override void OnPaintBackground(PaintEventArgs e){DrawScene(this,e.Graphics);}
 protected override void Dispose(bool disposing){if(disposing&&scene!=null){scene.Dispose();scene=null;}base.Dispose(disposing);}
}

public sealed class RetroMarquee:Control {
 public RetroMarquee(){DoubleBuffered=true;BackColor=RetroTheme.Background;Dock=DockStyle.Fill;AccessibleName="Luxgraph Retrogaming";}
 protected override void OnPaintBackground(PaintEventArgs e){ArcadeScene.Paint(this,e.Graphics);}
 protected override void OnPaint(PaintEventArgs e){int width=Math.Min(650,Width-12);int x=Math.Max(6,(Width-width)/2);int height=Height-4;ArcadeScene.Logo(e.Graphics,"LUXGRAPH",new Rectangle(x,0,width,(int)(height*.60)),Color.FromArgb(177,255,255),Color.FromArgb(0,127,236));ArcadeScene.Logo(e.Graphics,"RETROGAMING",new Rectangle(x+12,(int)(height*.58),width-24,(int)(height*.38)),Color.FromArgb(255,242,138),Color.FromArgb(255,116,36));}
}

public sealed class RetroButton:Button {
 bool hover,down;
 public RetroButton(){FlatStyle=FlatStyle.Flat;FlatAppearance.BorderSize=0;BackColor=RetroTheme.Raised;ForeColor=RetroTheme.Text;DoubleBuffered=true;UseVisualStyleBackColor=false;}
 protected override void OnMouseEnter(EventArgs e){hover=true;Invalidate();base.OnMouseEnter(e);}
 protected override void OnMouseLeave(EventArgs e){hover=false;down=false;Invalidate();base.OnMouseLeave(e);}
 protected override void OnMouseDown(MouseEventArgs e){down=true;Invalidate();base.OnMouseDown(e);}
 protected override void OnMouseUp(MouseEventArgs e){down=false;Invalidate();base.OnMouseUp(e);}
 protected override void OnPaint(PaintEventArgs e){var g=e.Graphics;Color fill=BackColor;if(!Enabled)fill=RetroTheme.Surface;else if(down)fill=ControlPaint.Dark(fill,.15f);else if(hover)fill=ControlPaint.Light(fill,.13f);var rectangle=new Rectangle(1,1,Width-3,Height-3);using(var path=new GraphicsPath()){path.AddPolygon(RetroTheme.Outline(rectangle,7));using(var brush=new SolidBrush(fill))g.FillPath(brush,path);}RetroTheme.Frame(g,rectangle,Enabled?(hover||Focused?RetroTheme.Cyan:BackColor==RetroTheme.Gold?RetroTheme.Gold:RetroTheme.Line):RetroTheme.Line,7);var bounds=new Rectangle(10,1,Width-20,Height-2);TextFormatFlags flags=TextFormatFlags.VerticalCenter|TextFormatFlags.EndEllipsis|TextFormatFlags.SingleLine|TextFormatFlags.NoPadding;if(TextAlign==ContentAlignment.MiddleLeft)flags|=TextFormatFlags.Left;else flags|=TextFormatFlags.HorizontalCenter;TextRenderer.DrawText(g,Text,Font,bounds,Enabled?ForeColor:RetroTheme.Muted,flags);if(Focused)using(var pen=new Pen(RetroTheme.Cyan))g.DrawLine(pen,12,Height-6,Width-14,Height-6);}
}

public sealed class RetroCombo:ComboBox {
 public RetroCombo(){DrawMode=DrawMode.OwnerDrawFixed;ItemHeight=24;FlatStyle=FlatStyle.Flat;BackColor=RetroTheme.Raised;ForeColor=RetroTheme.Text;}
 protected override void OnDrawItem(DrawItemEventArgs e){bool selected=(e.State&DrawItemState.Selected)!=0;using(var brush=new SolidBrush(selected?Color.FromArgb(35,62,87):RetroTheme.Raised))e.Graphics.FillRectangle(brush,e.Bounds);string value=e.Index>=0?Convert.ToString(Items[e.Index]):Text;TextRenderer.DrawText(e.Graphics,value,Font,new Rectangle(e.Bounds.X+7,e.Bounds.Y,e.Bounds.Width-10,e.Bounds.Height),Enabled?(selected?RetroTheme.Cyan:RetroTheme.Text):RetroTheme.Muted,TextFormatFlags.Left|TextFormatFlags.VerticalCenter|TextFormatFlags.EndEllipsis|TextFormatFlags.SingleLine);}
 protected override void WndProc(ref Message message){base.WndProc(ref message);if(message.Msg!=0xF&&message.Msg!=0x317&&message.Msg!=0x318)return;if(!IsHandleCreated||Width<24||Height<8)return;using(var g=message.Msg==0xF||message.WParam==IntPtr.Zero?Graphics.FromHwnd(Handle):Graphics.FromHdc(message.WParam)){using(var brush=new SolidBrush(RetroTheme.Raised))g.FillRectangle(brush,Width-23,1,22,Height-2);using(var pen=new Pen(Focused?RetroTheme.Cyan:RetroTheme.Line,2))g.DrawRectangle(pen,1,1,Width-2,Height-2);using(var brush=new SolidBrush(Enabled?RetroTheme.Cyan:RetroTheme.Muted)){int x=Width-13,y=Height/2;g.FillPolygon(brush,new[]{new Point(x-4,y-2),new Point(x+4,y-2),new Point(x,y+2)});}}}
}

public class RetroFrame:Panel {
 public string Caption="",Badge="";public Color Highlight=RetroTheme.Cyan;
 public RetroFrame(){DoubleBuffered=true;BackColor=RetroTheme.Surface;Padding=new Padding(9,32,9,9);}
 protected override void OnPaint(PaintEventArgs e){base.OnPaint(e);var g=e.Graphics;RetroTheme.Frame(g,new Rectangle(0,0,Width-1,Height-1),RetroTheme.Line,12);using(var pen=new Pen(Highlight,2))g.DrawLine(pen,12,0,100,0);using(var font=new Font("Consolas",9,FontStyle.Bold)){TextRenderer.DrawText(g,Caption,font,new Rectangle(12,7,Width-24,18),Highlight,TextFormatFlags.NoPadding|TextFormatFlags.EndEllipsis);TextRenderer.DrawText(g,Badge,font,new Rectangle(12,7,Width-24,18),RetroTheme.Muted,TextFormatFlags.NoPadding|TextFormatFlags.Right|TextFormatFlags.EndEllipsis);}using(var pen=new Pen(Highlight))g.DrawLine(pen,Width-29,Height-1,Width-13,Height-1);}
}

public static class RetroArtwork {
 public static Bitmap Create(Game game){var image=new Bitmap(720,480);using(var g=Graphics.FromImage(image)){
  g.Clear(Color.FromArgb(9,15,28));
  ArcadeScene.DrawHardwarePhoto(g,new Rectangle(310,18,400,380),String.IsNullOrEmpty(game.System)?"mame":game.System);
  using(var brush=new LinearGradientBrush(new Rectangle(0,0,375,480),Color.FromArgb(255,9,15,28),Color.FromArgb(0,9,15,28),0f))g.FillRectangle(brush,0,0,375,480);
  using(var font=new Font("Consolas",11,FontStyle.Bold))TextRenderer.DrawText(g,"LUXGRAPH RETROGAMING",font,new Point(28,28),RetroTheme.Cyan,TextFormatFlags.NoPadding);
  using(var font=new Font("Segoe UI",15,FontStyle.Bold))TextRenderer.DrawText(g,ConsoleLibrary.IsConsole(game)?ConsoleLibrary.SystemName(game):"Arcade MAME",font,new Rectangle(28,74,320,70),RetroTheme.Gold,TextFormatFlags.WordBreak|TextFormatFlags.EndEllipsis|TextFormatFlags.NoPadding);
  using(var font=new Font("Segoe UI",25,FontStyle.Bold))using(var brush=new SolidBrush(RetroTheme.Text))using(var format=new StringFormat{Trimming=StringTrimming.EllipsisWord,FormatFlags=StringFormatFlags.LineLimit})g.DrawString(game.Title,font,brush,new RectangleF(24,155,300,225),format);
  using(var brush=new SolidBrush(RetroTheme.Line))g.FillRectangle(brush,28,408,664,1);
  using(var font=new Font("Segoe UI",11))TextRenderer.DrawText(g,"Immagine del sistema · anteprima del gioco non disponibile",font,new Rectangle(28,427,664,30),RetroTheme.Muted,TextFormatFlags.NoPadding|TextFormatFlags.EndEllipsis);
 }return image;}
}
