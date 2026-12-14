using System;
using System.Drawing;
using System.Windows.Forms;
public class PreviewSurface:UserControl {
 readonly PictureBox poster;readonly Panel host;readonly Button detailsButton;readonly Timer poll=new Timer{Interval=120};IntPtr player;string current;bool suspended;
 public bool ShowDetailsButton{get{return detailsButton.Visible;}set{detailsButton.Visible=value;if(value)detailsButton.BringToFront();}}
 public string LastError{get;private set;}
 public event EventHandler OpenRequested;
 public bool VideoLoaded{get{return player!=IntPtr.Zero&&(VlcPlayer.State(player)==3||VlcPlayer.State(player)==4)&&VlcPlayer.Time(player)>0;}}
 public PreviewSurface(PictureBox image){BackColor=Color.FromArgb(5,8,19);poster=image;poster.Dock=DockStyle.Fill;poster.SizeMode=PictureBoxSizeMode.Zoom;Controls.Add(poster);host=new Panel{Dock=DockStyle.Fill,BackColor=Color.Black,Visible=false};Controls.Add(host);detailsButton=new RetroButton{Text="Scheda e comandi",Width=155,Height=29,BackColor=RetroTheme.Raised,ForeColor=RetroTheme.Cyan,Anchor=AnchorStyles.Top|AnchorStyles.Right,Visible=false};detailsButton.Click+=(s,e)=>{if(OpenRequested!=null)OpenRequested(this,EventArgs.Empty);};Controls.Add(detailsButton);Resize+=(s,e)=>detailsButton.Location=new Point(Math.Max(0,ClientSize.Width-detailsButton.Width-8),8);host.Click+=(s,e)=>{if(OpenRequested!=null)OpenRequested(this,EventArgs.Empty);};poll.Tick+=(s,e)=>{if(player==IntPtr.Zero)return;int state=VlcPlayer.State(player);if(state==3){host.Visible=true;host.BringToFront();if(detailsButton.Visible)detailsButton.BringToFront();}else if(state==6&&!suspended){VlcPlayer.Stop(player);VlcPlayer.Play(player);}else if(state==7){LastError="VLC non riesce a riprodurre il video.";Stop();}};}
 public void SetVideo(string path){if(path==current)return;Stop();LastError=null;if(String.IsNullOrEmpty(path))return;try{if(VlcPlayer.Instance==IntPtr.Zero)throw new Exception("VLC non è disponibile per le anteprime.");current=path;suspended=false;host.Visible=true;host.SendToBack();IntPtr media=VlcPlayer.Media(VlcPlayer.Instance,path);if(media==IntPtr.Zero)throw new Exception("Video non riconosciuto.");try{player=VlcPlayer.Player(media);}finally{VlcPlayer.ReleaseMedia(media);}if(player==IntPtr.Zero)throw new Exception("Lettore video non disponibile.");VlcPlayer.SetWindow(player,host.Handle);VlcPlayer.MouseInput(player,0);VlcPlayer.KeyInput(player,0);if(VlcPlayer.Play(player)<0)throw new Exception("Riproduzione video non riuscita.");poll.Start();}catch(Exception ex){LastError=ex.Message;Stop();}}
 public void Suspend(){suspended=true;if(player!=IntPtr.Zero)VlcPlayer.Pause(player,1);}
 public void Resume(){suspended=false;if(player!=IntPtr.Zero)VlcPlayer.Pause(player,0);}
 public void Stop(){poll.Stop();current=null;if(player!=IntPtr.Zero){try{VlcPlayer.Stop(player);VlcPlayer.Release(player);}finally{player=IntPtr.Zero;}}if(!host.IsDisposed)host.Visible=false;if(!poster.IsDisposed){poster.Visible=true;poster.BringToFront();}if(!detailsButton.IsDisposed&&detailsButton.Visible)detailsButton.BringToFront();}
 protected override void Dispose(bool disposing){if(disposing){Stop();poll.Dispose();}base.Dispose(disposing);}
}
