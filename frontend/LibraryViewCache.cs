using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

public sealed class LibraryViewCache {
 readonly Dictionary<int,ListViewItem> rows=new Dictionary<int,ListViewItem>();
 readonly Queue<int> order=new Queue<int>();
 readonly Dictionary<string,string> systems=new Dictionary<string,string>();
 readonly HashSet<string> missing=new HashSet<string>();
 HashSet<string> favorites=new HashSet<string>();IList<Game> games=new List<Game>();object sourceLibrary;Chart chart;Color accent;
 public static bool Audited(Game game){return !ConsoleLibrary.IsConsole(game)&&(game.AuditModern=="OK"||game.AuditLegacy=="OK");}
 public void Reset(IList<Game> items,Chart ranking,Color highlight){rows.Clear();order.Clear();systems.Clear();if(!Object.ReferenceEquals(sourceLibrary,Store.Games)){sourceLibrary=Store.Games;missing.Clear();ChdIntegrity.Clear();}favorites=new HashSet<string>(Store.Pref.Favorites);games=items;chart=ranking;accent=highlight;foreach(string id in items.Where(ConsoleLibrary.IsConsole).Select(g=>g.System).Distinct()){var profile=ConsoleLibrary.Profiles.FirstOrDefault(p=>p.Id==id);systems[id]=profile==null?"Sistema sconosciuto":ConsoleLibrary.Readiness(profile);}}
 public string Status(Game game){if(ConsoleLibrary.IsConsole(game)){if(ArcadeSupport.IsArcade(ConsoleLibrary.Profile(game)))return ArcadeSupport.Status(game);if(missing.Contains(game.Id)||String.IsNullOrEmpty(game.FilePath))return "File mancante";if(ChdIntegrity.Error(game)!=null)return "CHD non valido";string ready;return systems.TryGetValue(game.System,out ready)?ready:"Locale";}if(Audited(game))return "OK";if(game.AuditModern=="Errore"||game.AuditLegacy=="Errore")return "Da controllare";return "Da verificare";}
 public void MarkPresent(Game game,bool present){if(present)missing.Remove(game.Id);else missing.Add(game.Id);for(int i=0;i<games.Count;i++)if(games[i].Id==game.Id){rows.Remove(i);break;}}
 public ListViewItem Get(int index){if(index<0||index>=games.Count)return new ListViewItem("");ListViewItem item;if(rows.TryGetValue(index,out item))return item;var game=games[index];var entry=Discovery.Entry(chart,game);item=new ListViewItem(entry!=null&&entry.Rank>0?entry.Rank.ToString("00"):"—"){Tag=game};item.ToolTipText=game.Title+"\r\n"+(game.FilePath??game.Id);var suffix=System.Text.RegularExpressions.Regex.Match(System.IO.Path.GetDirectoryName(game.FilePath??"")??"",@" \((\d+)\)$");item.SubItems.Add((suffix.Success?"["+suffix.Groups[1].Value+"] ":"")+(favorites.Contains(game.Id)?"★  ":"")+game.Title);item.SubItems.Add(game.Year);item.SubItems.Add(Discovery.Genre(game));item.SubItems.Add(Status(game));if(entry!=null)item.ForeColor=accent;rows[index]=item;order.Enqueue(index);while(order.Count>512){int old=order.Dequeue();rows.Remove(old);}return item;}
 public void Warm(int first,int last){for(int i=Math.Max(0,first);i<=Math.Min(last,Math.Min(games.Count-1,first+128));i++)Get(i);}
}
