using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

public class ChartEntry {public string Id;public int Rank,Votes;public double Score;}
public class Chart {public string Name,Url,Date,Note;public bool Ranked;public List<ChartEntry> Entries=new List<ChartEntry>();}
public static class Discovery {
 public static List<Chart> Charts;
 static Dictionary<string,string> genres=new Dictionary<string,string>(StringComparer.OrdinalIgnoreCase);
 static Dictionary<string,Game> games;
 public static void Load(){
  Charts=Store.Read("rankings.json",new List<Chart>());Charts.Add(SpectrumTop.Make());games=Store.Games.ToDictionary(g=>g.Id,StringComparer.OrdinalIgnoreCase);genres.Clear();
  string path=Store.PathIn("folders/Genre.ini");if(!File.Exists(path)){Ranking.Load();return;}string current="";
  foreach(string raw in File.ReadLines(path)){string s=raw.Trim();if(s.StartsWith("[")&&s.EndsWith("]")){current=s.Substring(1,s.Length-2);continue;}if(s.Length>0&&!s.Contains(" ")&&!s.StartsWith(";")&&!s.StartsWith("#")&&current!="ROOT_FOLDER"&&current!="FOLDER_SETTINGS")genres[s]=Translate(current);}
  foreach(var g in Store.Games){string value;string family=Family(g);if(genres.TryGetValue(g.Id,out value)&&!genres.ContainsKey(family))genres[family]=value;}
  foreach(string id in new[]{"mslug","mslug2","mslug3","mslug4","mslug5","mslugx","contra","scontra","ssriders","gberet","commando","mercs"})genres[id]="Run & gun";Ranking.Load();
 }
 public static Game Lookup(string id){Game g;games.TryGetValue(id,out g);return g;}
 public static string Family(Game g){var seen=new HashSet<string>();while(!String.IsNullOrEmpty(g.Parent)&&seen.Add(g.Id)){Game p;if(!games.TryGetValue(g.Parent,out p))return g.Parent;g=p;}return g.Id;}
 public static string Genre(Game g){if(!String.IsNullOrWhiteSpace(g.Genre))return g.Genre;string s;if(genres.TryGetValue(g.Id,out s)||genres.TryGetValue(Family(g),out s))return s;string c=g.Controls??"";if(c.Contains("mahjong"))return "Mahjong e carte";if(c.Contains("lightgun"))return "Tiro con mirino";if(!g.Modern&&!g.Legacy)return "BIOS / altri archivi";return "Altri / non classificati";}
 static string Translate(string s){
  if(s.StartsWith("Fighter"))return "Picchiaduro a incontri";if(s=="Brawl")return "Picchiaduro a scorrimento";
  if(s.StartsWith("Platform"))return "Platform";if(s=="Maze")return "Labirinti";if(s=="Breakout"||s=="Deflect")return "Rompimattoni";
  if(s.StartsWith("Shootr.vert"))return "Sparatutto verticali";if(s.StartsWith("Shootr.hor"))return "Sparatutto orizzontali";if(s.StartsWith("Shootr"))return "Sparatutto e azione";
  if(s.StartsWith("Driving")||s.StartsWith("Riding"))return "Corse e guida";if(s=="Tetris"||s=="Matching"||s=="Puzzle"||s=="Tile"||s=="Shanghai")return "Puzzle";
  if(s=="Mahjong"||s=="Hanafuda")return "Mahjong e carte";if(s=="Soccer"||s=="Football")return "Calcio e football";
  if(s=="Baseball"||s=="Basketball"||s=="Bowling"||s=="Boxing"||s=="Golf"||s=="Hockey"||s=="Pool"||s=="Sports"||s=="Tennis"||s=="Track"||s=="Wrestling")return "Sport";
  if(s=="Pinball")return "Flipper";if(s=="Music")return "Musicali";if(s=="Quiz")return "Quiz";if(s=="Gambling")return "Casino";if(s=="Expose")return "Puzzle / scopri immagine";return "Altri / non classificati";
 }
 public static Chart ChartFor(string name){return Charts.FirstOrDefault(c=>c.Name==name);}
 public static ChartEntry Entry(Chart c,Game g){if(c==null)return null;if(c.Name==SpectrumTop.Name)return SpectrumTop.Entry(g);var list=Ranking.Find(c.Name);if(list!=null&&list.Editorial)return list.Entry(g);string family=Family(g);return c.Entries.FirstOrDefault(e=>e.Id==g.Id||e.Id==family);}
}
