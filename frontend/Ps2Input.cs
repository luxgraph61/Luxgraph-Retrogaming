using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;
public static class Ps2Input {
 [StructLayout(LayoutKind.Sequential)]public struct State{public uint Packet;public ushort Buttons;public byte LT,RT;public short LX,LY,RX,RY;}
 [DllImport("xinput1_4.dll")]static extern uint XInputGetState(uint slot,out State state);
 public static bool Read(int slot,out State state){state=new State();try{return slot>=0&&slot<4&&XInputGetState((uint)slot,out state)==0;}catch(DllNotFoundException){return false;}}
 public static List<int> Connected(){var result=new List<int>();for(int i=0;i<4;i++){State state;if(Read(i,out state))result.Add(i);}return result;}
 public static int Choose(IEnumerable<int> connected,int preferred){var slots=connected.Where(i=>i>=0&&i<4).Distinct().OrderBy(i=>i).ToList();return preferred>=0&&preferred<=3?preferred:slots.Count>0?slots[0]:0;}
 public static string Ini{get{return Store.PathIn("emulators/PCSX2/inis/PCSX2.ini");}}
 public static void Prepare(){if(!Store.Pref.Ps2AutoXInput||!File.Exists(Ini))return;var processes=Process.GetProcessesByName("pcsx2-qt");try{if(processes.Length>0)return;}finally{foreach(var p in processes)p.Dispose();}Apply(Ini,Choose(Connected(),Store.Pref.Ps2XInputSlot),true);}
 public static void Apply(string path,int slot,bool backup){if(slot<0||slot>3)throw new ArgumentException("Porta XInput non valida.");if(File.Exists(path)&&!GameRemoval.Safe(path))throw new IOException("Configurazione esterna o collegata: operazione annullata.");string before=File.Exists(path)?File.ReadAllText(path):"";if(backup&&before.Length>0){string folder=Store.PathIn("backup/ps2-input");Directory.CreateDirectory(folder);string name=Path.Combine(folder,"PCSX2-"+DateTime.Now.ToString("yyyyMMdd-HHmmss-ffff")+".ini");if(!Directory.GetFiles(folder,"*.ini").Any(f=>File.ReadAllText(f)==before))File.WriteAllText(name,before);}
  Directory.CreateDirectory(Path.GetDirectoryName(path));string x="XInput-"+slot+"/";
  ConsoleLibrary.SetIni(path,"InputSources","XInput","true");ConsoleLibrary.SetIni(path,"Pad1","Type","DualShock2");
  string[] keys={"Select","Start","Up","Right","Down","Left","Cross","Circle","Square","Triangle","L1","R1","L2","R2","L3","R3","LUp","LRight","LDown","LLeft","RUp","RRight","RDown","RLeft"};
  string[] keyboard={"Shift","Return","Up","Right","Down","Left","Z","X","A","S","Q","W","E","R","2","4","Up","Right","Down","Left","I","L","K","J"};
  string[] xbox={"Back","Start","DPadUp","DPadRight","DPadDown","DPadLeft","A","B","X","Y","LeftShoulder","RightShoulder","+LeftTrigger","+RightTrigger","LeftStick","RightStick","-LeftY","+LeftX","+LeftY","-LeftX","-RightY","+RightX","+RightY","-RightX"};
  for(int i=0;i<keys.Length;i++)ConsoleLibrary.SetIniList(path,"Pad1",keys[i],new[]{"Keyboard/"+keyboard[i],x+xbox[i]});
  ConsoleLibrary.SetIni(path,"Hotkeys","ShutdownVM",x+"Back & "+x+"Start");
  // Only controller 1 bindings and the managed exit shortcut are changed.
 }
 public static string Report(){var text=new StringBuilder("PS2 · Windows XInput\r\n");bool found=false;for(int i=0;i<4;i++){State state;if(!Read(i,out state))continue;found=true;text.AppendLine("XInput-"+i+" collegato · pulsanti 0x"+state.Buttons.ToString("X4"));text.AppendLine("LS "+state.LX+", "+state.LY+"   RS "+state.RX+", "+state.RY+"   LT/RT "+state.LT+"/"+state.RT);}if(!found)text.AppendLine("Nessun controller XInput collegato. Collega/accendi il joypad e riprova.");text.AppendLine("Porta PCSX2: Controller 1 · DualShock 2");text.AppendLine("Sorgente prevista: XInput-"+Choose(Connected(),Store.Pref.Ps2XInputSlot));text.AppendLine("A = Croce · B = Cerchio · X = Quadrato · Y = Triangolo");text.AppendLine("Start avvia · Back+Start esce");string folder=Store.PathIn("emulators/PCSX2/gamesettings");if(Directory.Exists(folder)){var overrides=Directory.GetFiles(folder,"*.ini").Where(f=>File.ReadLines(f).Any(l=>l.StartsWith("[Pad")||l.IndexOf("InputProfileName",StringComparison.OrdinalIgnoreCase)>=0)).Select(Path.GetFileName).ToList();if(overrides.Count>0)text.AppendLine("Profili specifici che possono sostituire i comandi globali: "+String.Join(", ",overrides));}return text.ToString();}
}
public partial class ArcadeDesk {
 void ShowPs2Input(){using(var dialog=new Form{Text="Joypad PS2 · Xbox 360 / XInput",Width=720,Height=590,StartPosition=FormStartPosition.CenterParent,BackColor=bg,ForeColor=System.Drawing.Color.White,Font=Font}){
  var layout=new FlowLayoutPanel{Dock=DockStyle.Fill,FlowDirection=FlowDirection.TopDown,WrapContents=false,Padding=new Padding(20)};dialog.Controls.Add(layout);var auto=new CheckBox{Width=650,Height=45,Checked=Store.Pref.Ps2AutoXInput,Text="Configura automaticamente Xbox / XInput sulla porta PS2 numero 1"};layout.Controls.Add(auto);var slot=new ComboBox{Width=400,DropDownStyle=ComboBoxStyle.DropDownList};slot.Items.AddRange(new object[]{"Automatico · primo controller collegato","XInput-0","XInput-1","XInput-2","XInput-3"});slot.SelectedIndex=Math.Max(0,Math.Min(4,Store.Pref.Ps2XInputSlot+1));layout.Controls.Add(slot);
  var live=new TextBox{Width=650,Height=290,Multiline=true,ReadOnly=true,ScrollBars=ScrollBars.Vertical,BackColor=panel,ForeColor=System.Drawing.Color.White};layout.Controls.Add(live);layout.Controls.Add(new Label{Width=650,Height=42,Text="Muovi entrambe le levette e premi i pulsanti: i valori devono cambiare. La tastiera resta disponibile insieme al joypad."});
  layout.Controls.Add(Btn("Salva e applica comandi PS2",(s,e)=>{var running=Process.GetProcessesByName("pcsx2-qt");bool active=running.Length>0;foreach(var p in running)p.Dispose();if(active){MessageBox.Show(dialog,"Chiudi PCSX2 prima di applicare i comandi.");return;}Store.Pref.Ps2AutoXInput=auto.Checked;Store.Pref.Ps2XInputSlot=slot.SelectedIndex-1;Store.Save("preferences.json",Store.Pref);try{Ps2Input.Prepare();File.WriteAllText(Store.PathIn("frontend/logs/ps2-input-diagnosi.txt"),Ps2Input.Report());MessageBox.Show(dialog,auto.Checked?"Comandi PS2 aggiornati. La configurazione precedente è conservata in backup/ps2-input.":"Configurazione automatica disattivata. Puoi personalizzare i comandi direttamente in PCSX2.");}catch(Exception ex){MessageBox.Show(dialog,ex.Message);}},300));
  using(var poll=new System.Windows.Forms.Timer{Interval=100}){poll.Tick+=(s,e)=>live.Text=Ps2Input.Report();poll.Start();dialog.ShowDialog(this);poll.Stop();}
 }}
}
