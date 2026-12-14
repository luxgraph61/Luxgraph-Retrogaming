using System;
using System.IO;
using System.Text;

public static partial class ConsoleLibrary {
 public static string CoreName(ConsoleProfile p,Game game=null){
  if(!String.IsNullOrEmpty(p.Engine))return p.Engine;
  if(p.Id=="ps1")return Path.GetFileName(Core(p,game))==BeetlePsx?"Beetle PSX":"SwanStation";
  return p.Id=="c64"?"VICE x64sc":p.Id=="amiga"?"PUAE":p.Id=="dreamcast"?"Flycast":p.Id=="nes"?"FCEUmm":p.Id=="snes"?"Snes9x":"Genesis Plus GX";
 }
 public static bool PspAssetsPresent(){
  string folder=Path.Combine(EmulatorFolder,"system/PPSSPP");
  return File.Exists(Path.Combine(folder,"lang/it_IT.ini"))&&Directory.Exists(Path.Combine(folder,"flash0/font"));
 }
 public static string ExtraShortGuide(ConsoleProfile p){
  if(p.Id=="n64")return "Levetta sinistra / frecce · levetta destra / IJKL per i tasti C\r\nStart / Invio avvia · F1 menu · Esc esce";
  if(p.Id=="nds")return "Start / Invio · frecce o croce · mouse e clic sul touch screen\r\nF1 menu e disposizione schermi · Esc esce";
  if(p.Id=="psp")return "Levetta sinistra / frecce · D-pad anche su T/G/F/H\r\nStart / Invio · F1 menu · Esc esce";
  if(p.Id=="atari2600")return "Croce / frecce · Z / pulsante 1 per Fire\r\nStart / Invio per Reset · Select per scegliere · Esc esce";
  return "Start / Invio · croce o levetta / frecce\r\nZ/X per le azioni · F1 menu · Esc esce";
 }
 public static string ExtraControls(ConsoleProfile p){
  var text=new StringBuilder(p.Name+"\r\n\r\n");
  text.AppendLine(ExtraShortGuide(p));
  text.AppendLine("\r\nCOMANDI");
  switch(p.Id){
   case "n64":
    text.AppendLine("A N64 = pulsante 1 / Z. B N64 = pulsante 3 / A. Grilletto Z = LT o pulsante 7 / E. L/R = dorsali o Q/W. La levetta sinistra e le frecce muovono lo stick N64. La levetta destra o I/J/K/L controllano i quattro pulsanti C. Il D-pad resta sulla croce del joypad e sui tasti T/G/F/H. La demo Nintendo 64 · Test controller permette di verificare ogni pulsante.");
    break;
   case "psp":
    text.AppendLine("Croce PSP = pulsante 1 / Z; Cerchio = pulsante 2 / X; Quadrato = pulsante 3 / A; Triangolo = pulsante 4 / S. L/R = dorsali o Q/W. La levetta sinistra e le frecce muovono lo stick PSP. La croce del pad o T/G/F/H comandano il D-pad.");
    break;
   case "nds":
    text.AppendLine("B = pulsante 1 / Z; A = pulsante 2 / X; Y = pulsante 3 / A; X = pulsante 4 / S. L/R = dorsali o Q/W. Muovi il mouse e fai clic sullo schermo inferiore per usare lo stilo. Le opzioni del core in F1 consentono di cambiare la disposizione dei due schermi e il metodo di puntamento. Il profilo usa Nintendo DS. DSi richiede firmware e NAND originali separati.");
    break;
   case "atari2600":
    text.AppendLine("Fire = pulsante 1 / Z. Start / Invio corrisponde a Reset della console, Select cambia la modalità quando il gioco lo prevede. Paddle, difficoltà e interruttori si configurano nelle opzioni Stella.");
    break;
   case "gb":case "gbc":case "gba":
    text.AppendLine("B = pulsante 1 / Z; A = pulsante 2 / X. Start = Start / Invio; Select = Select / Shift destro. Su Game Boy Advance i dorsali L/R sono Q/W. Il BIOS è facoltativo.");
    break;
   default:
    text.AppendLine("Pulsanti I/II o 1/2 = pulsanti joypad 1/2 o Z/X. Croce o levetta e frecce per muoversi. Su PC Engine Start corrisponde a Run, Select resta disponibile. Master System usa Start per la pausa; Game Gear ha Start.");
    break;
  }
  text.AppendLine("\r\nMENU, SALVATAGGI E RIMOZIONE");
  text.AppendLine("F1 apre il menu RetroArch. Esc o Select + Start torna alla dashboard. I salvataggi sono in console-saves, gli stati in console-states. La scheda del gioco permette di eliminarlo e scegliere se rimuovere anche i dati personali.");
  if(p.Id=="psp")text.AppendLine("PSP conserva i salvataggi anche nella cartella PSP/SAVEDATA sotto console-saves. Alcuni dati sono identificati dal codice del gioco e vanno controllati nel menu di gestione salvataggi.");
  return text.ToString();
 }
}
