using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;
using System.Xml.Linq;

public class Game {
 public string Id, Title, Year, Maker, Controls, Status, Parent;
 public string System, FilePath, Genre, Description, Instructions, Source, License, ConsoleCore;
 public int Buttons, Players;
 public bool PlayersKnown;
 public bool Modern, Legacy;
 public string AuditModern, AuditLegacy;
}
public class Preferences {
 public int DosCrtMode;
 public List<string> Favorites = new List<string>{"crush","arkanoid","centiped","galaga","frogger","puckman"};
 public string Provider="winhybrid";
 public int Coin=9, Start=10;
 public Dictionary<string,string> Engines=new Dictionary<string,string>();
 public Dictionary<string,string> Profiles=new Dictionary<string,string>();
 public bool Fullscreen=false; public bool Ps2AutoXInput=true; public int Ps2XInputSlot=-1;
 public string Collection="Tutti i giochi", Genre="Tutti i generi", Sort="Titolo A-Z";
 public bool HideVariants=true;
 public bool AutoVideo=true; public bool AmigaFirmwareNoticeShown=false;public bool CoverView=true;
 public string System="Tutti i sistemi";
}
public static class Store {
 public static string Root=Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,".."));
 public static string Home{get{return Path.Combine(Root,"frontend");}}
 public static JsonCodec Json=new JsonCodec{MaxJsonLength=32000000};
 public static Preferences Pref;
 public static List<Game> Games;
 public static string PathIn(string p){return Path.Combine(Root,p);}
 public static void Save(string name,object value){string p=Path.Combine(Home,name); File.WriteAllText(p+".tmp",Json.Serialize(value),Encoding.UTF8); if(File.Exists(p)) File.Replace(p+".tmp",p,null); else File.Move(p+".tmp",p);}
 public static T Read<T>(string name,T fallback){try{return Json.Deserialize<T>(File.ReadAllText(Path.Combine(Home,name)));}catch{return fallback;}}
 public static void Load(){PackageSupport.Configure();Directory.CreateDirectory(Home); Directory.CreateDirectory(PathIn("frontend/logs")); Pref=Read("preferences.json",new Preferences()); Games=Read("catalog.json",new List<Game>());Discovery.Load();Games=Games.Where(g=>!ConsoleLibrary.IsConsole(g)).Concat(ConsoleLibrary.Scan()).ToList();WriteController();}
 public static ProcessStartInfo Info(bool modern,string args){return new ProcessStartInfo(PathIn(modern?"mame.exe":"mamep.exe"),args){WorkingDirectory=Root,UseShellExecute=false,CreateNoWindow=true,RedirectStandardOutput=true,RedirectStandardError=true};}
 public static async Task<Tuple<int,string>> Run(bool modern,string args,int timeoutMs=0){using(var p=new Process{StartInfo=Info(modern,args)}){p.Start(); Task<string> output=p.StandardOutput.ReadToEndAsync(), error=p.StandardError.ReadToEndAsync();bool ended=await Task.Run(()=>p.WaitForExit(timeoutMs>0?timeoutMs:System.Threading.Timeout.Infinite));if(!ended){p.Kill();throw new TimeoutException("MAME non ha completato la verifica entro il tempo previsto.");}return Tuple.Create(p.ExitCode,(await output)+"\r\n"+(await error));}}
 public static string Q(string s){return "\""+s.Replace("\"","")+"\"";}
 public static void Open(string target){Process.Start(new ProcessStartInfo(target){UseShellExecute=true});}
 public static void WriteController(){
  var input=new XElement("input");
  Action<string,string> port=(type,seq)=>input.Add(new XElement("port",new XAttribute("type",type),new XElement("newseq",new XAttribute("type","standard"),seq)));
  port("COIN1","KEYCODE_5 OR JOYCODE_1_BUTTON"+Pref.Coin); port("START1","KEYCODE_1 OR KEYCODE_ENTER OR JOYCODE_1_BUTTON"+Pref.Start);
  port("COIN2","KEYCODE_6 OR JOYCODE_2_BUTTON"+Pref.Coin); port("START2","KEYCODE_2 OR JOYCODE_2_BUTTON"+Pref.Start);
  // Lascia le direzioni native: ogni versione riconosce assi e POV del driver.
  // Codici di asse senza _SWITCH sono analogici e non vanno usati come direzioni.
  foreach(string control in new[]{"TRACKBALL_X","TRACKBALL_Y","DIAL","DIAL_V","PADDLE","PADDLE_V"}){
   bool vertical=control.EndsWith("Y")||control.EndsWith("_V");
   string axis=vertical?"YAXIS":"XAXIS";
   input.Add(new XElement("port",new XAttribute("type","P1_"+control),
    new XElement("newseq",new XAttribute("type","standard"),"MOUSECODE_1_"+axis+" OR JOYCODE_1_"+axis),
    new XElement("newseq",new XAttribute("type","increment"),vertical?"KEYCODE_DOWN":"KEYCODE_RIGHT"),
    new XElement("newseq",new XAttribute("type","decrement"),vertical?"KEYCODE_UP":"KEYCODE_LEFT")));
  }
  string[] keys={"LCONTROL","LALT","SPACE","LSHIFT","Z","X","C","V"};
  for(int i=0;i<8;i++) port("P1_BUTTON"+(i+1),"KEYCODE_"+keys[i]+" OR JOYCODE_1_BUTTON"+(i+1)+(i<3?" OR MOUSECODE_1_BUTTON"+(i+1):""));
  port("UI_SELECT","KEYCODE_ENTER OR JOYCODE_1_BUTTON1");
  port("UI_CANCEL","KEYCODE_ESC OR JOYCODE_1_BUTTON"+Pref.Coin+" JOYCODE_1_BUTTON"+Pref.Start);
  port("UI_PAUSE","KEYCODE_P OR JOYCODE_1_BUTTON11");
  new XDocument(new XElement("mameconfig",new XAttribute("version","10"),new XElement("system",new XAttribute("name","default"),input))).Save(PathIn("ctrlr/arcadedesk.cfg"));
  ConsoleLibrary.WriteControls();
 }
 public static List<Game> Scan(Action<string> progress){
  var installed=new HashSet<string>(Directory.GetFiles(PathIn("roms")).Where(p=>new[]{".zip",".7z"}.Contains(Path.GetExtension(p).ToLowerInvariant())).Select(Path.GetFileNameWithoutExtension),StringComparer.OrdinalIgnoreCase);
  var result=new Dictionary<string,Game>(StringComparer.OrdinalIgnoreCase);
  var previous=Games.ToDictionary(g=>g.Id,StringComparer.OrdinalIgnoreCase);
  foreach(bool modern in new[]{true,false}){
   if(!File.Exists(PathIn(modern?"mame.exe":"mamep.exe")))continue;
   progress("Lettura catalogo "+(modern?"MAME 0.289":"MAME 0.122u1")+"...");
   using(var proc=new Process{StartInfo=Info(modern,"-noreadconfig -listxml")}){
    proc.Start(); var error=proc.StandardError.ReadToEndAsync();
    using(var reader=XmlReader.Create(proc.StandardOutput,new XmlReaderSettings{DtdProcessing=DtdProcessing.Ignore,XmlResolver=null})){
     while(reader.Read()){
      if(reader.NodeType!=XmlNodeType.Element || (reader.Name!="machine"&&reader.Name!="game"))continue;
      string id=reader.GetAttribute("name");
      if(!installed.Contains(id)||reader.GetAttribute("isbios")=="yes"||reader.GetAttribute("isdevice")=="yes"||reader.GetAttribute("runnable")=="no")continue;
      XElement el; using(var subtree=reader.ReadSubtree())el=XElement.Load(subtree);
      Game g; if(!result.TryGetValue(id,out g)){g=new Game{Id=id,Title=(string)el.Element("description")??id,Year=(string)el.Element("year")??"",Maker=(string)el.Element("manufacturer")??"",Controls="",Status="Da verificare"};result[id]=g; Game old;if(previous.TryGetValue(id,out old)){g.AuditModern=old.AuditModern;g.AuditLegacy=old.AuditLegacy;}}
      if(modern)g.Modern=true;else g.Legacy=true;
      if(modern||String.IsNullOrEmpty(g.Parent))g.Parent=(string)el.Attribute("cloneof");
      var inp=el.Element("input"); if(inp!=null && (modern||String.IsNullOrEmpty(g.Controls))){
       var controls=inp.Elements("control").Select(c=>(string)c.Attribute("type")).Where(s=>s!=null).Distinct().ToArray();
       g.Controls=controls.Length>0?String.Join(", ",controls):((string)inp.Attribute("control")??"speciale");
       int.TryParse((string)inp.Attribute("players"),out g.Players);
       int b;int.TryParse((string)inp.Attribute("buttons"),out b);g.Buttons=Math.Max(b,inp.Elements("control").Select(c=>{int n;int.TryParse((string)c.Attribute("buttons"),out n);return n;}).DefaultIfEmpty(0).Max());
      }
     }
    }
    proc.WaitForExit(); error.Wait();if(proc.ExitCode!=0)throw new Exception("Catalogo MAME non disponibile: "+error.Result);
   }
  }
  foreach(string id in installed)if(!result.ContainsKey(id))result[id]=new Game{Id=id,Title=id,Year="",Maker="",Controls="sconosciuto",Status="Set non riconosciuto / BIOS"};
  return result.Values.Concat(ConsoleLibrary.Scan()).OrderBy(g=>g.Title,StringComparer.CurrentCultureIgnoreCase).ToList();
 }
 public static string Recommended(Game g){string c=g.Controls??"";return c.Contains("trackball")||c.Contains("dial")||c.Contains("paddle")||c.Contains("lightgun")||c.Contains("mouse")?"Mouse":"Joypad + tastiera";}
 public static string Arguments(Game g,bool modern,string profile){
  string p=profile=="Automatico"?Recommended(g):profile;
  string args=g.Id+" -noreadconfig -rompath roms -samplepath samples -artpath artwork -ctrlrpath ctrlr -ctrlr arcadedesk -cfg_directory frontend/config-"+(modern?"modern":"legacy")+" -nvram_directory nvram -state_directory sta -snapshot_directory snap -joystick -mouse -joystick_deadzone 0.18 -joystick_saturation 0.85 -skip_gameinfo -noconfirm_quit -keepaspect -noswitchres -throttle -"+(Pref.Fullscreen?"nowindow":"window")+" -maximize -video "+(modern?"d3d":"gdi");
  string analog=p=="Solo tastiera"?"keyboard":p=="Joypad + tastiera"?"joystick":"mouse";
  args+=" -paddle_device "+analog+" -dial_device "+analog+" -trackball_device "+analog+" -adstick_device "+(p=="Solo tastiera"?"keyboard":"joystick")+" -pedal_device "+(p=="Solo tastiera"?"keyboard":"joystick")+" -lightgun_device "+analog;
  if(p=="Solo tastiera")args+=" -nojoystick -nomouse";
  if(modern)args+=" -keyboardprovider win32 -mouseprovider win32 -joystickprovider "+Pref.Provider+" -noplugins";
  return args+" -verbose";
 }
}
public static class Joy {
 [StructLayout(LayoutKind.Sequential)]public struct State{public uint Size,Flags,X,Y,Z,R,U,V,Buttons,ButtonNumber,Pov,Reserved1,Reserved2;}
 [DllImport("winmm.dll")]static extern uint joyGetPosEx(uint id,ref State state);
 static readonly object Sync=new object();static State latest;static bool connected;
 static Joy(){Task.Run(()=>{while(true){State found=new State();bool ok=false;for(uint id=0;id<16;id++){var current=new State{Size=52,Flags=255};if(joyGetPosEx(id,ref current)==0){found=current;ok=true;break;}}lock(Sync){latest=found;connected=ok;}System.Threading.Thread.Sleep(100);}});}
 public static bool Read(out State state){lock(Sync){state=latest;return connected;}}
}
public partial class ArcadeDesk:Form {
 Color bg=RetroTheme.Background, panel=RetroTheme.Raised, muted=RetroTheme.Muted, accent=RetroTheme.Cyan;
 ListView list=new GameListView(); TextBox search=new TextBox(); ComboBox filter=new RetroCombo(),engine=new RetroCombo(),profile=new RetroCombo();
 Label status=new SceneLabel(),title=new SceneLabel(),meta=new SceneLabel(),guide=new SceneLabel(),verification=new SceneLabel(); PictureBox picture=new PictureBox(); Button play,verify,favorite,controlsOptions;
 CheckBox full=new CheckBox(); bool loading=true,busy=false; uint lastButtons; DateTime lastMove=DateTime.MinValue; System.Windows.Forms.Timer timer=new System.Windows.Forms.Timer();
 Game Selected { get{return list.SelectedIndices.Count>0&&list.SelectedIndices[0]<visibleGames.Count?visibleGames[list.SelectedIndices[0]]:null;} }
 Button Btn(string text,EventHandler action,int width){var b=new RetroButton{Text=text,Width=width,Height=33,BackColor=panel,ForeColor=RetroTheme.Text,Cursor=Cursors.Hand,Margin=new Padding(3,2,3,3)};b.Click+=action;return b;}
 void SetupCombo(ComboBox c,string[] values,int width){c.DropDownStyle=ComboBoxStyle.DropDownList;c.Width=width;c.BackColor=panel;c.ForeColor=Color.White;c.FlatStyle=FlatStyle.Flat;c.Items.AddRange(values);c.SelectedIndex=0;}
 static bool CanVerify(Game game){return game!=null&&(!ConsoleLibrary.IsConsole(game)||game.System=="amiga"||game.System=="ps1"||game.System=="ps2"||ArcadeSupport.IsArcade(ConsoleLibrary.Profile(game)));}
 void SetBusy(bool value,string text){busy=value;if(removeGame!=null)removeGame.Enabled=!value&&Selected!=null;play.Enabled=!value&&(Selected!=null||systemPicker.SelectedIndex>1);verify.Enabled=!value&&CanVerify(Selected);status.Text=text;UseWaitCursor=value;}
 async Task Scan(){if(busy)return;SetBusy(true,"Analisi dei file ROM...");try{var games=await Task.Run(()=>Store.Scan(t=>BeginInvoke((Action)(()=>status.Text=t))));Store.Games=games;ClearArtworkCache();VideoLibrary.ClearLookup();Discovery.Load();Store.Save("catalog.json",games);RefreshList("crush");}catch(Exception ex){MessageBox.Show(this,ex.Message,"Lettura libreria");}finally{SetBusy(false,Store.Games.Count+" archivi catalogati · Ctrl+F cerca · doppio clic per giocare");}}
 string AuditLabel(Game g){return viewCache.Status(g);}
 void RefreshList(string selected=null){RefreshLibrary(selected);}
 void ShowGame(){ShowDetail();}
 void ShowGuide(){ShowControlGuide();}
 void SaveChoice(){if(loading||Selected==null)return;Store.Pref.Engines[Selected.Id]=engine.Text;Store.Pref.Profiles[Selected.Id]=profile.Text;Store.Save("preferences.json",Store.Pref);}
 void ToggleFavorite(){var g=Selected;if(g==null)return;if(Store.Pref.Favorites.Contains(g.Id))Store.Pref.Favorites.Remove(g.Id);else Store.Pref.Favorites.Add(g.Id);Store.Save("preferences.json",Store.Pref);RefreshList(g.Id);}
 async Task<Tuple<int,string>> Audit(Game g,bool modern){var result=await Store.Run(modern,g.Id+" -noreadconfig -rompath roms -samplepath samples -verifyroms");if(modern)g.AuditModern=result.Item1==0?"OK":"Errore";else g.AuditLegacy=result.Item1==0?"OK":"Errore";File.WriteAllText(Store.PathIn("frontend/logs/"+g.Id+(modern?"-modern":"-legacy")+"-audit.txt"),result.Item2);Store.Save("catalog.json",Store.Games);return result;}
 void VerifyPlayStation(Game game){
  var profile=ConsoleLibrary.Profile(game);
  try{
   string disc=PlayStationDisc.Check(profile,game.FilePath);
   string result=(disc==null?"Tipo di disco da verificare con l'emulatore.":"Disco identificato · "+disc)+"\r\nFile presenti · "+Path.GetFileName(game.FilePath);
   MessageBox.Show(this,result+"\r\n"+ConsoleLibrary.BiosStatus(profile),"Verifica PlayStation");
  }catch(Exception ex){MessageBox.Show(this,ex.Message,"Verifica PlayStation");}
 }
 async Task AuditSelected(){var g=Selected;if(g==null||busy)return;if(ArcadeSupport.IsArcade(ConsoleLibrary.Profile(g))){ShowArcadeSettings(g);return;}if(g.System=="amiga"){ShowAmigaSettings(g);return;}if(g.System=="ps1"||g.System=="ps2"){VerifyPlayStation(g);return;}SetBusy(true,"Verifica ROM di "+g.Title+"...");try{var sb=new StringBuilder();if(g.Modern){var r=await Audit(g,true);sb.AppendLine("MAME 0.289\r\n"+r.Item2);}if(g.Legacy){var r=await Audit(g,false);sb.AppendLine("MAME 0.122u1\r\n"+r.Item2);}MessageBox.Show(this,sb.Length>0?sb.ToString():"Archivio non riconosciuto dagli emulatori installati.","Risultato verifica ROM");RefreshList(g.Id);}catch(Exception ex){MessageBox.Show(this,ex.Message);}finally{SetBusy(false,"Verifica completata. I dettagli sono salvati in frontend\\logs.");}}
 async Task Launch(){var g=Selected;if(busy)return;if(g==null){if(systemPicker.SelectedIndex>1){var computer=ConsoleLibrary.Profiles[systemPicker.SelectedIndex-2];if(ConsoleLibrary.IsComputer(computer)){try{if(computer.Id=="amiga")AmigaSupport.OpenComputer();else ConsoleLibrary.OpenEmulator(computer);}catch(Exception ex){MessageBox.Show(this,ex.Message,"Avvio computer");}}else ShowConsoleManager();}return;}if(ConsoleLibrary.IsConsole(g)){await LaunchConsole(g);return;}string choice=engine.Text, chosenProfile=profile.Text;SetBusy(true,"Controllo ROM prima dell'avvio...");try{
   bool modern=true;Tuple<int,string> result=null;
   if(choice.StartsWith("MAME recente")){if(!g.Modern)throw new Exception("Set non riconosciuto dal MAME recente. Prova Automatico o MAME classico.");result=await Audit(g,true);}
   else if(choice.StartsWith("MAME classico")){modern=false;if(!g.Legacy)throw new Exception("Set non riconosciuto dal MAME classico.");result=await Audit(g,false);}
   else{if(g.Modern)result=await Audit(g,true);if((result==null||result.Item1!=0)&&g.Legacy){modern=false;result=await Audit(g,false);}}
   if(result==null||result.Item1!=0){MessageBox.Show(this,"La ROM non supera la verifica. Potrebbero mancare file, BIOS o CHD oppure il set appartiene a una versione diversa di MAME.\r\n\r\n"+(result==null?"Nessun emulatore riconosce questo archivio.":result.Item2),"ROM da controllare");return;}
   Store.WriteController();string args=Store.Arguments(g,modern,chosenProfile);File.WriteAllText(Store.PathIn("frontend/logs/last-launch.txt"),(modern?"mame.exe ":"mamep.exe ")+args);status.Text="In gioco: "+g.Title+" · Esc per tornare al pannello";PrepareGameWindow();
   var launched=await Store.Run(modern,args);WindowState=dashboardWindowState;Activate();File.WriteAllText(Store.PathIn("frontend/logs/last-game.txt"),launched.Item2);if(launched.Item1!=0)MessageBox.Show(this,launched.Item2,"MAME ha segnalato un errore");RefreshList(g.Id);
  }catch(Exception ex){WindowState=FormWindowState.Normal;MessageBox.Show(this,ex.Message,"Avvio gioco");}finally{SetBusy(false,"Pronto · 5 credito · 1 o Invio Start · Esc esci");RestoreDashboard();}}
 async Task LaunchConsole(Game game){var console=ConsoleLibrary.Profile(game);if(ConsoleLibrary.NeedsBios(console)&&ConsoleLibrary.FindBios(console)==null){systemPicker.SelectedItem=console.Name;ShowConsoleManager();return;}if(game.System=="amiga"&&!Store.Pref.AmigaFirmwareNoticeShown&&ConsoleLibrary.FindBios(console)==null){if(MessageBox.Show(this,"Amiga utilizza AROS: manca un Kickstart originale. Alcuni giochi possono fermarsi su una schermata iniziale o non avviarsi.\r\n\r\nPuoi controllare modello, dischi e log con Impostazioni Amiga. F11 apre il menu e F10 esce; il mouse parte libero.\r\n\r\nContinuare con AROS?","Avvio Amiga · compatibilita limitata",MessageBoxButtons.OKCancel,MessageBoxIcon.Information)!=DialogResult.OK)return;Store.Pref.AmigaFirmwareNoticeShown=true;Store.Save("preferences.json",Store.Pref);}SetBusy(true,"Avvio "+game.Title+"...");preview.Suspend();try{PrepareGameWindow();var result=await ConsoleLibrary.Launch(game);WindowState=dashboardWindowState;Activate();File.WriteAllText(Store.PathIn("frontend/logs/last-console.txt"),result.Item2);if(result.Item1!=0)MessageBox.Show(this,result.Item2,"Emulatore console");}catch(Exception ex){WindowState=FormWindowState.Normal;MessageBox.Show(this,ex.Message,"Avvio console");}finally{SetBusy(false,"Pronto · Start per giocare · Esc per uscire");RestoreDashboard();}}
 async Task NavigatePad(){Joy.State s;bool connected=Joy.Read(out s);if(!connected){lastButtons=0;padScrollDirection=0;return;}uint pressed=s.Buttons&~lastButtons;lastButtons=s.Buttons;if(busy||!ContainsFocus||OwnedForms.Length>0||search.Focused||engine.Focused||profile.Focused||filter.Focused||genre.Focused||sort.Focused||systemPicker.Focused){padScrollDirection=0;return;}NavigateLibraryPad(s);if((pressed&1)!=0)await Launch();else if((pressed&2)!=0)ToggleFavorite();}
 void TestJoy(){
  using(var f=new Form{Text="Test joypad e comandi",Size=new Size(650,640),StartPosition=FormStartPosition.CenterParent,BackColor=bg,ForeColor=Color.White,Font=Font,FormBorderStyle=FormBorderStyle.FixedDialog,MaximizeBox=false,MinimizeBox=false}){
   var layout=new FlowLayoutPanel{Dock=DockStyle.Fill,Padding=new Padding(23),FlowDirection=FlowDirection.TopDown,WrapContents=false,AutoScroll=true};f.Controls.Add(layout);
   layout.Controls.Add(new Label{Text="Muovi la levetta e premi i pulsanti",Font=new Font("Segoe UI",16,FontStyle.Bold),AutoSize=true});
   var live=new Label{Width=555,Height=110,ForeColor=accent,Font=new Font("Consolas",12)};layout.Controls.Add(live);
   layout.Controls.Add(new Label{Text="Pulsante per inserire un credito",AutoSize=true});var coin=new NumericUpDown{Minimum=1,Maximum=32,Value=Store.Pref.Coin,Width=130};layout.Controls.Add(coin);
   layout.Controls.Add(new Label{Text="Pulsante per Start",AutoSize=true});var start=new NumericUpDown{Minimum=1,Maximum=32,Value=Store.Pref.Start,Width=130};layout.Controls.Add(start);
   layout.Controls.Add(new Label{Text="Rilevamento joypad in MAME recente",AutoSize=true});var provider=new ComboBox();SetupCombo(provider,new[]{"winhybrid","dinput","xinput"},270);provider.SelectedItem=Store.Pref.Provider;layout.Controls.Add(provider);
   layout.Controls.Add(new Label{Text="Il joypad USB rilevato usa normalmente 9 per Select e 10 per Start.\r\nUsa i numeri mostrati nel test se sono differenti.\r\n\r\nTastiera: 5 credito · 1 o Invio Start · frecce movimento\r\nMouse: si usa nei giochi con paddle, trackball o mirino.\r\n\r\nIn gioco: Tab > Input Settings per i controlli specifici.\r\nNel pannello: croce/levetta sceglie, pulsante 1 gioca, 2 preferito.",Width=555,Height=160,ForeColor=muted});
   layout.Controls.Add(Btn("Salva comandi",(s,e)=>{if(coin.Value==start.Value){MessageBox.Show(f,"Scegli due pulsanti diversi per credito e Start.");return;}Store.Pref.Coin=(int)coin.Value;Store.Pref.Start=(int)start.Value;Store.Pref.Provider=provider.Text;Store.Save("preferences.json",Store.Pref);Store.WriteController();ShowGuide();f.Close();},270));
   using(var poll=new System.Windows.Forms.Timer{Interval=80}){poll.Tick+=(s,e)=>{Joy.State j;if(!Joy.Read(out j)){live.Text="Nessun joypad rilevato.\r\nCollegalo in USB e riprova.";return;}var buttons=Enumerable.Range(1,32).Where(i=>(j.Buttons&(1u<<(i-1)))!=0);live.Text="Joypad collegato\r\nAssi X "+j.X+"    Y "+j.Y+"\r\nCroce POV "+(j.Pov==65535?"centro":j.Pov.ToString())+"\r\nPulsanti: "+String.Join(", ",buttons);};poll.Start();f.ShowDialog(this);poll.Stop();}
  }
 }
 [STAThread]public static void Main(string[] args){try{Store.Load();if(args.Contains("--import-edicola-samples")){ImportEdicolaSamples();return;}if(args.Contains("--enrich-media")){EnrichLibraryMedia();return;}if(args.Contains("--refresh-consoles")){ConsoleLibrary.Refresh();return;}if(args.Contains("--generate-preview")){Discovery.Load();int index=Array.IndexOf(args,"--generate-preview");var game=Store.Games.First(g=>g.Id==args[index+1]);Console.WriteLine(VideoLibrary.Generate(game,new Progress<string>(Console.WriteLine),System.Threading.CancellationToken.None).GetAwaiter().GetResult());return;}if(args.Contains("--information-check")){Discovery.Load();Console.WriteLine("Schede locali: "+GameInformation.Load().GetAwaiter().GetResult().Count);return;}if(args.Contains("--scan")){Store.Games=Store.Scan(Console.WriteLine);Store.Save("catalog.json",Store.Games);File.WriteAllText(Store.PathIn("frontend/logs/catalog-summary.txt"),"Archivi: "+Store.Games.Count+"\r\nModerni: "+Store.Games.Count(g=>g.Modern)+"\r\nClassici: "+Store.Games.Count(g=>g.Legacy)+"\r\nMouse: "+Store.Games.Count(g=>Store.Recommended(g)=="Mouse"));return;}Application.EnableVisualStyles();Application.SetCompatibleTextRenderingDefault(false);if(args.Contains("--features21-test")){using(var form=new ArcadeDesk())form.RunFeature21Checks();return;}if(args.Contains("--download-update-test")){var release=ProgramUpdates.Check(System.Threading.CancellationToken.None).GetAwaiter().GetResult();string download=ProgramUpdates.Download(release,null,System.Threading.CancellationToken.None).GetAwaiter().GetResult();File.WriteAllText(Store.PathIn("frontend/logs/update-download-check.txt"),download+"\r\nSHA256 e dimensione: verificati. Installer non eseguito dal test.");return;}if(args.Contains("--check-update")){var release=ProgramUpdates.Check(System.Threading.CancellationToken.None).GetAwaiter().GetResult();File.WriteAllText(Store.PathIn("frontend/logs/update-online-check.json"),Store.Json.Serialize(release));return;}if(args.Contains("--ps2-input-prepare")){Ps2Input.Prepare();File.WriteAllText(Store.PathIn("frontend/logs/ps2-input-diagnosi.txt"),Ps2Input.Report());return;}if(args.Contains("--chd-test")){using(var form=new ArcadeDesk())form.RunChdChecks(args[Array.IndexOf(args,"--chd-test")+1]);return;}if(args.Contains("--spectrum-test")){using(var form=new ArcadeDesk())form.RunSpectrumChecks();return;}if(args.Contains("--rich-media-test")){using(var form=new ArcadeDesk())form.RunRichMediaChecks();return;}if(args.Contains("--arcade-test")){using(var form=new ArcadeDesk())form.RunArcadeChecks();return;}if(args.Contains("--package-test")){using(var form=new ArcadeDesk())form.RunPackageChecks();return;}if(args.Contains("--refresh-test")){using(var form=new ArcadeDesk())form.RunRefreshChecks();return;}if(args.Contains("--amiga-support-test")){using(var form=new ArcadeDesk())form.RunAmigaSupportChecks();return;}if(args.Contains("--theme-test")){using(var form=new ArcadeDesk())form.RunThemeChecks();return;}if(args.Contains("--library-view-test")){using(var form=new ArcadeDesk())form.RunLibraryViewChecks();return;}if(args.Contains("--performance-test")){using(var form=new ArcadeDesk())form.RunPerformanceChecks();return;}if(args.Contains("--commodore-ui-test")){using(var form=new ArcadeDesk())form.RunCommodoreUiChecks();return;}if(args.Contains("--removal-ui-test")){using(var form=new ArcadeDesk())form.RunRemovalUiChecks();return;}if(args.Contains("--media-test")){using(var form=new ArcadeDesk())form.RunMediaChecks();return;}if(args.Contains("--ui-test")){using(var form=new ArcadeDesk())form.RunChecks();return;}Application.Run(new ArcadeDesk());}catch(Exception ex){File.WriteAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"fatal-error.txt"),ex.ToString());if(args.Length>0){Console.Error.WriteLine(ex.ToString());Environment.ExitCode=1;}else MessageBox.Show(ex.ToString(),"Arcade Desk");}}
}
