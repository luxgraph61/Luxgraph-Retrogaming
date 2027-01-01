using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;

public sealed class RankedTitle {
 public string Title,Genre,Aliases;
 public int Rank;
 public List<Game> Games=new List<Game>();
}
public sealed class Ranking {
 public string SystemId,SystemName,Group;
 public Chart Chart;
 public List<RankedTitle> Titles=new List<RankedTitle>();
 public override string ToString(){return SystemId=="mame"?"MAME · "+Chart.Name:SystemName.Replace("Arcade · ","");}
 public bool Editorial {get{return SystemId!="mame"&&SystemId!="spectrum";}}
 static readonly Dictionary<string,string> genres=new Dictionary<string,string>{
  {"P","Platform"},{"A","Avventura"},{"S","Sparatutto"},{"B","Combattimento"},{"Q","Puzzle / arcade"},
  {"G","Corse"},{"R","Gioco di ruolo"},{"T","Sport"},{"L","Strategia / gestione"},{"X","Azione"}
 };
 static readonly Regex tags=new Regex(@"\([^)]*\)|\[[^\]]*\]",RegexOptions.Compiled);
 static readonly Regex trim=new Regex(@"(?i)^(?:\d{3,6}\s*[-_. ]+|the\s+)|,\s*the$|[\s._-]+(?:48k|128k|side [ab]|part 1|disk \d+|disc \d+)$",RegexOptions.Compiled);
 static string Key(string value){
  string s=trim.Replace(tags.Replace(value??""," ").Trim(),"").Normalize(NormalizationForm.FormD);
  var b=new StringBuilder();foreach(char c in s)if(Char.IsLetterOrDigit(c))b.Append(Char.ToLowerInvariant(c));else if(c=='+')b.Append("plus");
  return b.ToString();
 }
 Dictionary<string,ChartEntry> byId;
 public ChartEntry Entry(Game game){
  if(game.System!=SystemId)return null;
  Ensure();ChartEntry entry;return byId.TryGetValue(game.Id,out entry)?entry:null;
 }
 public void Ensure(){
  if(byId!=null)return;
  var index=new Dictionary<string,ChartEntry>();
  if(SystemId=="mame"||SystemId=="spectrum"){
   var byRank=Titles.ToDictionary(x=>x.Rank);
   var ids=new Dictionary<string,RankedTitle>();
   foreach(var row in Titles)foreach(var key in row.Aliases.Split('|'))ids[key]=row;
   foreach(var game in Store.Games){
    RankedTitle row;
    if(SystemId=="spectrum"){
     if(game.System!="spectrum")continue;
     var entry=SpectrumTop.Entry(game);
     if(entry==null||!byRank.TryGetValue(entry.Rank,out row))continue;
    }else if(ConsoleLibrary.IsConsole(game)||(!ids.TryGetValue(game.Id,out row)&&!ids.TryGetValue(Discovery.Family(game),out row)))continue;
    row.Games.Add(game);
   }
  }else{
   var keys=new Dictionary<string,RankedTitle>();
   foreach(var row in Titles)foreach(string name in row.Aliases.Split('|'))keys[Key(name)]=row;
   var profile=ConsoleLibrary.Profiles.Single(p=>p.Id==SystemId);
   foreach(var g in Store.Games.Where(x=>x.System==SystemId)){
    RankedTitle row;string file=Path.GetFileNameWithoutExtension(g.FilePath);
    if(!keys.TryGetValue(Key(file),out row)&&!keys.TryGetValue(Key(g.Title),out row)){
     if(!profile.Arcade||String.IsNullOrEmpty(file))continue;
     var set=ArcadeSupport.Set(profile,g.FilePath);
     if(set==null||!keys.TryGetValue(Key(set.Parent),out row))continue;
    }
    var entry=new ChartEntry{Id=g.Id,Rank=row.Rank};
    index[g.Id]=entry;Chart.Entries.Add(entry);row.Games.Add(g);
   }
  }
  byId=index;
 }
 public static List<Ranking> All=new List<Ranking>();
 static Dictionary<string,Ranking> chartMap=new Dictionary<string,Ranking>();
 public static Ranking Find(string name){Ranking r;return name!=null&&chartMap.TryGetValue(name,out r)?r:null;}
 public static Chart DefaultChart(string system){
  var r=All.FirstOrDefault(b=>b.SystemName==system);return r==null?null:r.Chart;
 }
 public static void Load(){
  var lists=new List<Ranking>();
  foreach(var chart in Discovery.Charts.Where(c=>c.Name!=SpectrumTop.Name)){
   var r=new Ranking{SystemId="mame",SystemName="Arcade MAME",Group="Arcade",Chart=chart};
   int pos=0;
   foreach(var group in chart.Entries.GroupBy(e=>e.Rank>0?e.Rank:10000+(++pos))){
    var entry=group.First();string title;Game g=Discovery.Lookup(entry.Id);
    if(!arcadeNames.TryGetValue(entry.Id,out title))title=g==null?entry.Id:g.Title;
    r.Titles.Add(new RankedTitle{Title=title,Genre=g==null?"Arcade":Discovery.Genre(g),Rank=group.Key,Aliases=String.Join("|",group.Select(e=>e.Id))});
   }
   lists.Add(r);
  }
  foreach(var profile in ConsoleLibrary.Profiles){
   var r=new Ranking{SystemId=profile.Id,SystemName=profile.Name,Group=profile.Arcade?"Arcade":ConsoleLibrary.IsComputer(profile)?"Computer":"Console"};
   if(profile.Id=="spectrum"){
    r.Chart=Discovery.ChartFor(SpectrumTop.Name);
    foreach(var item in SpectrumTop.Titles)r.Titles.Add(new RankedTitle{Rank=r.Titles.Count+1,Title=item.Split('|')[0],Aliases=item,Genre=SpectrumGenres[r.Titles.Count]});
   }else{
    foreach(string line in RankingData.Lists[profile.Id].Split('\n')){
     string aliases=line.Substring(2).Trim();
     r.Titles.Add(new RankedTitle{Rank=r.Titles.Count+1,Title=aliases.Split('|')[0],Aliases=aliases,Genre=genres[line.Substring(0,1)]});
    }
    r.Chart=new Chart{Name="Top "+r.Titles.Count+" · "+r.ToString(),Ranked=true,Note="Selezione Luxgraph per importanza storica, giocabilità e varietà di generi."};
    Discovery.Charts.Add(r.Chart);
   }
   lists.Add(r);
  }
  All=lists;chartMap=lists.ToDictionary(r=>r.Chart.Name);
 }
 static readonly string[] SpectrumGenres="Puzzle|Platform|Spazio|Avventura|Platform|Sparatutto|Platform|Simulazione|Guida|Strategia|Corse|Strategia|Strategia|Avventura|Avventura|Arcade|Avventura|Simulazione|Avventura|Strategia|Azione|Platform|Puzzle|Gestionale|Azione|Picchiaduro|Puzzle|Avventura|Testuale|Strategia|Esplorazione|Strategia|Picchiaduro|Avventura|Picchiaduro|Azione|Sparatutto|Azione|Platform|Platform|Azione|Arcade|Platform|Puzzle|Avventura|Azione|Puzzle|Platform|Gestionale|Azione".Split('|');
 static readonly Dictionary<string,string> arcadeNames=(
 "puckman=Pac-Man|pacman=Pac-Man|invaders=Space Invaders|xmvsf=X-Men vs. Street Fighter|ssf2t=Super Street Fighter II Turbo|daytona=Daytona USA|vcop2=Virtua Cop 2|hotd=The House of the Dead|rampage=Rampage|tmnt=Teenage Mutant Ninja Turtles|captcomm=Captain Commando|goldnaxe=Golden Axe|kof96=The King of Fighters '96|timecrs2=Time Crisis II|galaga=Galaga|ddragon=Double Dragon|simpsons=The Simpsons|dino=Cadillacs and Dinosaurs|mslug=Metal Slug|aof=Art of Fighting|raiden=Raiden|dkong=Donkey Kong|sf2hf=Street Fighter II Hyper Fighting|ffight=Final Fight|contra=Contra|gng=Ghosts 'n Goblins|"+
 "punchout=Punch-Out!!|tempest=Tempest|scobra=Super Cobra|starwars=Star Wars|hydrthnd=Hydro Thunder|fantasy=Fantasy|frontlin=Front Line|nbbatman=Ninja Baseball Bat Man|tapper=Tapper|mslug3=Metal Slug 3|mk=Mortal Kombat|robotron=Robotron: 2084|missile=Missile Command|ssriders=Sunset Riders|wow=Wizard of Wor|qbert=Q*bert|paperboy=Paperboy|sf2=Street Fighter II|spacfury=Space Fury|defender=Defender|panicprk=Panic Park|snowbros=Snow Bros.|centiped=Centipede|punisher=The Punisher|kick=Kick|gaplus=Gaplus|spnchout=Super Punch-Out!!|trackfld=Track & Field|joust=Joust|warpwarp=Warp & Warp|asteroid=Asteroids|tektagt=Tekken Tag Tournament|marble=Marble Madness|"+
 "galaxian=Galaxian|xmen=X-Men|mspacman=Ms. Pac-Man|pong=Pong|srallyc=Sega Rally Championship|rtype=R-Type|720=720°|aburner=After Burner|hotd2=The House of the Dead 2|gauntlet=Gauntlet|frogger=Frogger|gtg=Golden Tee Golf|outrun=OutRun").Split('|').ToDictionary(x=>x.Split('=')[0],x=>x.Split('=')[1]);
}
