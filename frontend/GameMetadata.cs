using System;
using System.Collections.Generic;
using System.Linq;

public class DetailedGameInfo {public string System,Title,Year,Maker,Genre,Description,Instructions,Source;public int Players;}
public static class GameMetadata {
 static string root;static Dictionary<string,DetailedGameInfo> catalog;
 static void Load(){if(root==Store.Root&&catalog!=null)return;root=Store.Root;catalog=Store.Read("data/game-details.json",new List<DetailedGameInfo>()).GroupBy(g=>g.System+"|"+MediaAssets.Normalize(g.Title)).ToDictionary(g=>g.Key,g=>g.First());}
 public static DetailedGameInfo Find(Game game){Load();DetailedGameInfo info;return catalog.TryGetValue(game.System+"|"+MediaAssets.Normalize(game.Title),out info)?info:null;}
 public static void Enrich(IEnumerable<Game> games){Load();foreach(var game in games){var info=Find(game);if(info==null)continue;if(String.IsNullOrEmpty(game.Year))game.Year=info.Year;if(game.Maker==ConsoleLibrary.SystemName(game)||String.IsNullOrEmpty(game.Maker))game.Maker=info.Maker;if(String.IsNullOrEmpty(game.Genre)||game.Genre.Contains("non classificati"))game.Genre=info.Genre;if(String.IsNullOrWhiteSpace(game.Description))game.Description=info.Description+"\r\n\r\nFonte: "+info.Source;if(String.IsNullOrWhiteSpace(game.Instructions))game.Instructions=info.Instructions;if(String.IsNullOrWhiteSpace(game.Source))game.Source=info.Source;if(info.Players>0)game.Players=info.Players;}}
}
