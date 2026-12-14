using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

public static class MediaAssets {
 class ThumbnailTree {public bool truncated{get;set;}public List<ThumbnailFile> tree{get;set;}}
 class ThumbnailFile {public string path{get;set;}public string type{get;set;}public string sha{get;set;}}
 static readonly Dictionary<string,Dictionary<string,List<string>>> indexes=new Dictionary<string,Dictionary<string,List<string>>>();
 static async Task<Dictionary<string,List<string>>> Index(string system,string repository,CancellationToken cancel){string key=Store.Root+"|"+system;lock(indexes){Dictionary<string,List<string>> found;if(indexes.TryGetValue(key,out found))return found;}string cache=Store.PathIn("frontend/cache/media-index/names-"+system+".json");List<string> names=null;if(File.Exists(cache))try{names=await Task.Run(()=>Store.Json.Deserialize<List<string>>(File.ReadAllText(cache)));}catch{}if(names==null){string root=await MediaNetwork.Text("https://api.github.com/repos/libretro-thumbnails/"+repository+"/git/trees/master",cancel);var tree=await Task.Run(()=>Store.Json.Deserialize<ThumbnailTree>(root));var folder=tree.tree.FirstOrDefault(f=>f.type=="tree"&&f.path=="Named_Boxarts");if(folder==null)throw new Exception("Copertine non presenti per questo sistema.");string listing=await MediaNetwork.Text("https://api.github.com/repos/libretro-thumbnails/"+repository+"/git/trees/"+folder.sha,cancel,20*1024*1024);var files=await Task.Run(()=>Store.Json.Deserialize<ThumbnailTree>(listing));if(files.truncated)throw new Exception("Indice immagini incompleto.");names=files.tree.Where(f=>f.type=="blob"&&f.path.EndsWith(".png",StringComparison.OrdinalIgnoreCase)&&!f.path.Contains("/")&&!f.path.Contains("\\")).Select(f=>f.path).ToList();Directory.CreateDirectory(Path.GetDirectoryName(cache));File.WriteAllText(cache,Store.Json.Serialize(names));}var index=await Task.Run(()=>names.GroupBy(n=>Normalize(Path.GetFileNameWithoutExtension(n))).ToDictionary(g=>g.Key,g=>g.OrderBy(n=>n.Contains("Europe")?0:n.Contains("World")?1:2).ToList()),cancel);lock(indexes)indexes[key]=index;return index;}
 public static readonly string[] VideoExtensions={".mp4",".webm",".mkv",".wmv",".avi"};
 public static string Folder(Game game){if(!Regex.IsMatch(game.Id??"","^[a-zA-Z0-9_-]+$"))throw new ArgumentException("Identificatore gioco non valido");return Store.PathIn("frontend/media/games/"+game.Id);}
 public static string SourceId(Game game){return ArcadeSupport.IsArcade(ConsoleLibrary.Profile(game))?ArcadeSupport.SourceId(game):Discovery.Family(game);}
 public static IEnumerable<string> Images(Game game,bool cover){
  string own=Folder(game),family=SourceId(game);string[] ids=new[]{game.Id,family}.Distinct().ToArray();
  foreach(string stem in cover?new[]{"cover","screenshot","title"}:new[]{"screenshot","title","cover"})foreach(string ext in new[]{".png",".jpg",".jpeg"})yield return Path.Combine(own,stem+ext);
  foreach(string root in cover?new[]{"flyers","snap","titles"}:new[]{"snap","titles","flyers"})foreach(string id in ids)foreach(string ext in new[]{".png",".jpg",".jpeg"})yield return Store.PathIn(root+"/"+id+ext);
 }
 public static List<string> Gallery(Game game){var paths=Images(game,false).Where(File.Exists).ToList();string own=Folder(game);if(Directory.Exists(own))paths.AddRange(Directory.EnumerateFiles(own).Where(f=>new[]{".png",".jpg",".jpeg"}.Contains(Path.GetExtension(f).ToLowerInvariant())));string snaps=Store.PathIn("snap/"+SourceId(game));if(Directory.Exists(snaps))paths.AddRange(Directory.EnumerateFiles(snaps,"*.png").Take(24));return paths.Distinct(StringComparer.OrdinalIgnoreCase).Take(32).ToList();}
 public static Bitmap Fit(string path,int width,int height){using(var image=Image.FromFile(path)){double scale=Math.Min((double)width/image.Width,(double)height/image.Height);var result=new Bitmap(Math.Max(1,(int)(image.Width*scale)),Math.Max(1,(int)(image.Height*scale)));using(var g=Graphics.FromImage(result)){g.InterpolationMode=InterpolationMode.HighQualityBicubic;g.DrawImage(image,0,0,result.Width,result.Height);}return result;}}
 public static Bitmap Load(Game game,bool cover,int width,int height){foreach(string file in Images(game,cover))if(File.Exists(file))try{return Fit(file,width,height);}catch(IOException){}catch(ArgumentException){}return null;}
 public static void ImportImage(Game game,string source,string kind){string folder=Folder(game);Directory.CreateDirectory(folder);using(var image=Fit(source,1200,1200))image.Save(Path.Combine(folder,kind+".png"),ImageFormat.Png);}
 public static string CleanTitle(string text){return Regex.Replace(Regex.Replace(text??"",@"\([^)]*\)|\[[^]]*\]",""),@"\s+"," ").Trim();}
 public static string Normalize(string value){return Regex.Replace(CleanTitle(WebUtility.HtmlDecode(value)).ToLowerInvariant(),"[^a-z0-9]","");}
 static readonly Dictionary<string,string> Systems=new Dictionary<string,string>{{"nes","Nintendo - Nintendo Entertainment System"},{"snes","Nintendo - Super Nintendo Entertainment System"},{"megadrive","Sega - Mega Drive - Genesis"},{"ps1","Sony - PlayStation"},{"ps2","Sony - PlayStation 2"},{"gamecube","Nintendo - GameCube"},{"dreamcast","Sega - Dreamcast"},{"c64","Commodore - 64"},{"spectrum","Sinclair - ZX Spectrum"},{"amiga","Commodore - Amiga"},{"n64","Nintendo - Nintendo 64"},{"mastersystem","Sega - Master System - Mark III"},{"pce","NEC - PC Engine - TurboGrafx 16"},{"atari2600","Atari - 2600"}};
 public static bool CanFind(Game game){return game.System!=null&&Systems.ContainsKey(game.System);}
 public static async Task<int> FindOnline(Game game,CancellationToken cancel){
  string system;if(game.System==null||!Systems.TryGetValue(game.System,out system))throw new Exception("Per gli arcade sono usati i flyer e gli screenshot locali. Puoi importare altre immagini dalla scheda.");
  string repository=system.Replace(' ','_'),baseUrl="https://raw.githubusercontent.com/libretro-thumbnails/"+repository+"/master/";
  var index=await Index(game.System,repository,cancel);List<string> names;if(!index.TryGetValue(Normalize(game.Title),out names))names=new List<string>();
  if(names.Count==0)throw new Exception("Nessuna corrispondenza esatta trovata per questo titolo. Puoi importare una copertina locale; i nomi rinominati delle cassette richiedono la scheda Edicola.");
  string folder=Folder(game);Directory.CreateDirectory(folder);int found=0;
  foreach(var pair in new[]{Tuple.Create("Named_Boxarts/","cover"),Tuple.Create("Named_Snaps/","screenshot"),Tuple.Create("Named_Titles/","title")}){cancel.ThrowIfCancellationRequested();string target=Path.Combine(folder,pair.Item2+".png");if(File.Exists(target)){found++;continue;}try{await MediaNetwork.Image(baseUrl+pair.Item1+Uri.EscapeDataString(names[0]),target,cancel);found++;}catch(HttpRequestException){}catch(ArgumentException){}}
  File.WriteAllText(Path.Combine(folder,"sources.txt"),"Libretro thumbnails\r\n"+baseUrl+"\r\nAbbinamento: "+names[0]+"\r\n"+DateTime.UtcNow.ToString("yyyy-MM-dd"));return found;
 }
}
public static class MediaNetwork {
 static readonly HttpClient client=Create();
 static HttpClient Create(){var value=new HttpClient();value.Timeout=TimeSpan.FromSeconds(60);value.DefaultRequestHeaders.UserAgent.ParseAdd("Luxgraph-Retrogaming/1.1 (+local-media-library)");return value;}
 public static async Task<byte[]> Bytes(string url,int limit,CancellationToken cancel){var uri=new Uri(url);if(uri.Scheme!="https")throw new Exception("La fonte deve usare HTTPS.");using(var response=await client.GetAsync(uri,HttpCompletionOption.ResponseHeadersRead,cancel)){response.EnsureSuccessStatusCode();if(response.Content.Headers.ContentLength>limit)throw new Exception("File troppo grande per questa operazione.");using(var input=await response.Content.ReadAsStreamAsync(cancel))using(var output=new MemoryStream()){byte[] buffer=new byte[32768];int read;while((read=await input.ReadAsync(buffer,0,buffer.Length,cancel))>0){if(output.Length+read>limit)throw new Exception("Il download supera il limite previsto.");output.Write(buffer,0,read);}return output.ToArray();}}}
 public static async Task<string> Text(string url,CancellationToken cancel,int limit=6*1024*1024){return System.Text.Encoding.UTF8.GetString(await Bytes(url,limit,cancel));}
 public static async Task Image(string url,string target,CancellationToken cancel){byte[] data=await Bytes(url,12*1024*1024,cancel);using(var stream=new MemoryStream(data))using(var image=System.Drawing.Image.FromStream(stream)){if(image.Width>12000||image.Height>12000)throw new Exception("Dimensioni immagine eccessive.");using(var bitmap=new Bitmap(image))bitmap.Save(target,ImageFormat.Png);}}
}
