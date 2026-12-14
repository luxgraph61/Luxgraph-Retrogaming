using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Linq;

public static class GameInformation {
 static readonly object sync=new object();static Task<Dictionary<string,string>> history;
 public const string Credits="History.dat © Arcade-History.com · Traduzione italiana di Guy, ArcadeItalia.net · Distribuzione progetto-SNAPS, versione 0.279 (2025). La traduzione è parziale: alcune schede sono in inglese.";
 public static Task<Dictionary<string,string>> Load(){lock(sync){if(history==null)history=Task.Run(()=>{
  var result=new Dictionary<string,string>(StringComparer.OrdinalIgnoreCase);string path=Store.PathIn("frontend/data/history/xml/history.xml");if(!File.Exists(path))return result;
  var wanted=new HashSet<string>(Store.Games.Where(g=>!ConsoleLibrary.IsConsole(g)||ArcadeSupport.IsArcade(ConsoleLibrary.Profile(g))).Select(ArcadeSupport.SourceId),StringComparer.OrdinalIgnoreCase);
  using(var reader=XmlReader.Create(path,new XmlReaderSettings{DtdProcessing=DtdProcessing.Ignore,XmlResolver=null}))while(reader.Read()){
   if(reader.NodeType!=XmlNodeType.Element||reader.Name!="entry")continue;XElement entry;using(var subtree=reader.ReadSubtree())entry=XElement.Load(subtree);
   var ids=entry.Descendants("system").Select(x=>(string)x.Attribute("name")).Where(id=>id!=null&&wanted.Contains(id)).ToList();if(ids.Count==0)continue;
   string text=(string)entry.Element("text");if(String.IsNullOrWhiteSpace(text))continue;foreach(string id in ids)result[id]=text.Trim();
  }return result;});return history;}}
 public static async Task<string> Description(Game game){if(ArcadeSupport.IsArcade(ConsoleLibrary.Profile(game))){var arcadeHistory=await Load();string arcadeText;if(arcadeHistory.TryGetValue(ArcadeSupport.SourceId(game),out arcadeText))return arcadeText;}if(ConsoleLibrary.IsConsole(game))return game.Description??"Gioco per "+game.System+" importato dalla libreria locale.";var data=await Load();string text;if(data.TryGetValue(game.Id,out text)||data.TryGetValue(Discovery.Family(game),out text))return text;return game.Title+"\r\n\r\n"+game.Year+" · "+game.Maker+"\r\nGenere: "+Discovery.Genre(game)+"\r\n\r\nNon è presente una descrizione nell'archivio locale per questo set. Puoi consultare la scheda online o provare una variante del gioco.";}
 public static string Controls(Game game){
  if(ConsoleLibrary.IsConsole(game))return ConsoleLibrary.Controls(game);
  var sb=new StringBuilder();sb.AppendLine("PRIMA DI GIOCARE");sb.AppendLine("Inserisci un credito: tasto 5 oppure pulsante joypad "+Store.Pref.Coin+".");sb.AppendLine("Avvia il giocatore 1: 1 / Invio oppure pulsante "+Store.Pref.Start+".");sb.AppendLine("Giocatore 2: 6 per credito, 2 per Start, secondo joypad se collegato.\r\n");
  sb.AppendLine("MOVIMENTO E AZIONI");sb.AppendLine(Store.Recommended(game)=="Mouse"?"Questo gioco usa controlli analogici: prova il mouse. Nel profilo automatico paddle, rotelle e trackball accettano anche la levetta del joypad.":"Muovi il personaggio con frecce, levetta sinistra o croce direzionale.");
  string[] keys={"Ctrl sinistro","Alt sinistro","Spazio","Shift sinistro","Z","X","C","V"};int count=Math.Min(8,Math.Max(0,game.Buttons));for(int i=0;i<count;i++)sb.AppendLine("Azione "+(i+1)+": "+keys[i]+" / pulsante joypad "+(i+1)+".");if(count==0)sb.AppendLine("MAME non dichiara pulsanti di azione per questo set.");
  sb.AppendLine("\r\nPAUSA E USCITA");sb.AppendLine("P: pausa. Esc: torna alla dashboard.");sb.AppendLine("Joypad: pulsanti "+Store.Pref.Coin+" + "+Store.Pref.Start+" insieme per uscire.");sb.AppendLine("Tab: impostazioni MAME e assegnazioni specifiche del gioco.");sb.AppendLine("\r\nLe azioni qui seguono il profilo base della dashboard. Eventuali rimappature salvate nel menu Tab hanno precedenza.");return sb.ToString();
 }
 public static string HowTo(Game game,string historyText){if(ConsoleLibrary.IsComputer(ConsoleLibrary.Profile(game))&&String.IsNullOrWhiteSpace(game.Instructions))return ConsoleLibrary.ComputerHowTo(ConsoleLibrary.Profile(game));if(!String.IsNullOrWhiteSpace(game.Instructions))return game.Instructions;string family=ArcadeSupport.IsArcade(ConsoleLibrary.Profile(game))?ArcadeSupport.SourceId(game):Discovery.Family(game);
  var guides=new Dictionary<string,string>{
   {"crush","Dipingi tutte le strade del labirinto muovendo il pennello. Evita i nemici e usa i rulli del percorso per schiacciarli quando li attiri dietro di te. Completa i tratti rimasti per passare al quadro successivo."},
   {"dietgo","Muoviti fra le piattaforme, salta e colpisci i nemici con i proiettili che li fanno gonfiare. Quando sono abbastanza gonfi puoi spingerli contro gli altri avversari. Raccogli i bonus e libera il quadro prima dello scadere del tempo."},
   {"puckman","Mangia tutti i puntini del labirinto evitando i fantasmi. Le pillole grandi ti permettono per breve tempo di mangiare i fantasmi. I tunnel ai lati collegano le due estremità."},
   {"pacman","Mangia tutti i puntini del labirinto evitando i fantasmi. Le pillole grandi ti permettono per breve tempo di mangiare i fantasmi. Usa i tunnel per cambiare lato."},
   {"galaga","Muovi l'astronave a destra e a sinistra e spara alle formazioni nemiche. Evita sia i proiettili sia i nemici in picchiata. Nei livelli bonus cerca di colpire tutti i bersagli."},
   {"frogger","Attraversa strada e fiume fino a una delle tane in alto. Evita i veicoli; nel fiume usa tronchi e tartarughe come appoggio. Raggiungi tutte le tane prima di perdere le vite."},
   {"arkanoid","Muovi la racchetta con mouse o levetta e rimanda la pallina contro i mattoni. Premi l'azione 1 per lanciare. Raccogli le capsule per ottenere potenziamenti e non lasciare cadere la pallina."},
   {"centiped","Muovi il cursore con mouse o levetta e spara al millepiedi che scende fra i funghi. Evita i nemici nella parte bassa dello schermo e libera il campo per controllare il percorso."}
  };string guide;if(guides.TryGetValue(family,out guide))return guide;
  foreach(string marker in new[]{"- COME GIOCARE -","- COME SI GIOCA -","- HOW TO PLAY -","- GAMEPLAY -"}){int start=historyText.IndexOf(marker,StringComparison.OrdinalIgnoreCase);if(start<0)continue;start+=marker.Length;int end=historyText.IndexOf("\n- ",start,StringComparison.Ordinal);string section=(end<0?historyText.Substring(start):historyText.Substring(start,end-start)).Trim();if(section.Length>0)return section;}
  return "Leggi la descrizione e le sezioni di gioco o strategie nella scheda qui sotto. I comandi di avvio e le azioni disponibili sono riportati nella scheda Comandi. Per i giochi con periferiche particolari può servire una taratura dal menu Tab di MAME.";
 }
}
