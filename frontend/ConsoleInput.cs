using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;

public static partial class ConsoleLibrary {
 [StructLayout(LayoutKind.Sequential)]struct XboxState{public uint Packet;public ushort Buttons;public byte LeftTrigger,RightTrigger;public short LX,LY,RX,RY;}
 [DllImport("xinput1_4.dll")]static extern uint XInputGetState(uint user,out XboxState state);
 public static bool XboxConnected(){try{XboxState state;return XInputGetState(0,out state)==0;}catch{return false;}}
 public static bool ArcadeExitPressed(){
  try{XboxState state;if(XInputGetState(0,out state)==0)return (state.Buttons&0x30)==0x30;}catch{}
  Joy.State generic;
  if(Store.Pref.Coin<1||Store.Pref.Coin>32||Store.Pref.Start<1||Store.Pref.Start>32||!Joy.Read(out generic))return false;
  uint buttons=(1u<<(Store.Pref.Coin-1))|(1u<<(Store.Pref.Start-1));
  return (generic.Buttons&buttons)==buttons;
 }
 public static string AppendConfigs(ConsoleProfile p,string recording=null){var files=new List<string>();if(XboxConnected())files.Add(Store.PathIn("frontend/console-xinput.cfg"));if(IsComputer(p))files.Add(Store.PathIn("frontend/computer-input.cfg"));if(p.Id=="dos")files.Add(Store.PathIn("frontend/dos-video.cfg"));if(p.Id=="spectrum")files.Add(Store.PathIn("frontend/spectrum-input.cfg"));if(p.Id=="amiga")files.Add(Store.PathIn("frontend/amiga-input.cfg"));if(p.Id=="c64")files.Add(Store.PathIn("frontend/c64-input.cfg"));if(p.Id=="n64"||p.Id=="psp")files.Add(Store.PathIn("frontend/analog-console-input.cfg"));if(p.Id=="nds")files.Add(Store.PathIn("frontend/ds-input.cfg"));if(p.Arcade&&p.Backend!="supermodel")files.Add(Store.PathIn("frontend/arcade-input.cfg"));if(p.Id=="naomi"||p.Id=="naomi2"||p.Id=="atomiswave")files.Add(Store.PathIn("frontend/flycast-arcade.cfg"));if(recording!=null)files.Add(recording);if(p.Id=="ps1"||p.Id=="dreamcast"||p.Id=="naomi"||p.Id=="naomi2"||p.Id=="atomiswave")files.Add(Store.PathIn("frontend/console-3d.cfg"));if(p.Id=="dreamcast")files.Add(Store.PathIn("frontend/dreamcast-input.cfg"));return String.Join("|",files);}
}
