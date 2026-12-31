using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Security.Cryptography;

public static partial class ConsoleMedia {
 sealed class ImportIndex {
  readonly Dictionary<string,List<string>> files=new Dictionary<string,List<string>>(StringComparer.OrdinalIgnoreCase);
  readonly Dictionary<string,string> hashes=new Dictionary<string,string>(StringComparer.OrdinalIgnoreCase);
  static string Key(string name,long length){return Path.GetExtension(name)+":"+length;}
  public ImportIndex(string root){
   foreach(var f in new DirectoryInfo(root).EnumerateFiles("*",new EnumerationOptions{RecurseSubdirectories=true,AttributesToSkip=FileAttributes.ReparsePoint,IgnoreInaccessible=false}))Add(f.FullName,f.Length);
  }
  public void Add(string name,long size){string key=Key(name,size);List<string> group;if(!files.TryGetValue(key,out group))files[key]=group=new List<string>();group.Add(name);}
  static string Digest(Func<Stream> open,bool sample){
   using(var stream=open())using(var sha=SHA256.Create()){
    if(!sample)return Convert.ToHexString(sha.ComputeHash(stream));
    byte[] bytes=new byte[4096];int read=stream.ReadAtLeast(bytes,bytes.Length,false);
    return Convert.ToHexString(sha.ComputeHash(bytes,0,read));
   }
  }
  string Saved(string path,bool sample){
   string key=(sample?"s":"f")+path,hash;
   if(!hashes.TryGetValue(key,out hash))hashes[key]=hash=Digest(()=>File.OpenRead(path),sample);
   return hash;
  }
  public string Match(string name,long length,Func<Stream> open){
   List<string> group;if(!files.TryGetValue(Key(name,length),out group))return null;
   bool sample=length>4096;string first=Digest(open,sample),full=null;
   foreach(string path in group){
    if(Saved(path,sample)!=first)continue;
    if(!sample||Saved(path,false)==(full??(full=Digest(open,false))))return path;
   }
   return null;
  }
  public bool SameBundle(string root,IEnumerable<string> paths,string relative,Func<string,Stream> open,string sourceRoot){
   string folder=Path.Combine(root,Path.GetFileNameWithoutExtension(relative));
   foreach(string candidate in Directory.EnumerateDirectories(root)){
    if(!candidate.Equals(folder,StringComparison.OrdinalIgnoreCase)&&!candidate.StartsWith(folder+" (",StringComparison.OrdinalIgnoreCase))continue;
    if(paths.All(part=>{
     string dest=Inside(candidate,part);
     if(!File.Exists(dest)||!GameRemoval.Safe(dest))return false;
     if(sourceRoot!=null&&Descriptor.Contains(Path.GetExtension(part).ToLowerInvariant())){
      return RelocatedLines(Path.Combine(sourceRoot,part),dest,sourceRoot,candidate).SequenceEqual(File.ReadLines(dest));
     }
     return Saved(dest,false)==Digest(()=>open(part),false);
    }))return true;
   }
   return false;
  }
 }
 static readonly object importGate=new object();
 public static int Import(ConsoleProfile p,IEnumerable<string> sources,List<string> skipped=null,List<string> errors=null){
  lock(importGate)return ImportLocked(p,sources,skipped??new List<string>(),errors);
 }
 static int ImportZip(ConsoleProfile p,string file,string root,ImportIndex index,List<string> skipped){
  using(var zip=ZipFile.OpenRead(file)){
   var entries=zip.Entries.Where(e=>p.Extensions.Concat(Companion).Contains(Path.GetExtension(e.Name).ToLowerInvariant())).ToList();
   if(!entries.Any(e=>p.Extensions.Contains(Path.GetExtension(e.Name).ToLowerInvariant())))throw new Exception("Nessun gioco compatibile nello ZIP.");
   if(entries.Sum(e=>e.Length)>17179869184L)throw new Exception("Lo ZIP supera 16 GB: estrailo manualmente nella cartella ROM.");
   string probe=Path.Combine(root,"_zip");
   var parts=entries.ToDictionary(e=>Path.GetRelativePath(probe,Inside(probe,e.FullName.Replace('/','\\'))),StringComparer.OrdinalIgnoreCase);
   bool bundle=parts.Keys.Any(k=>Descriptor.Contains(Path.GetExtension(k).ToLowerInvariant()))||p.Id=="amiga"&&AmigaDisks.Groups(parts.Keys).Count>0;
   if(bundle&&index.SameBundle(root,parts.Keys,file,k=>parts[k].Open(),null)){skipped.Add(Path.GetFileName(file));return 0;}
   string folder=null;int count=0;
   foreach(var pair in parts.OrderByDescending(x=>p.Extensions.Contains(Path.GetExtension(x.Key).ToLowerInvariant()))){
    var entry=pair.Value;bool game=p.Extensions.Contains(Path.GetExtension(entry.Name).ToLowerInvariant());
    if(!bundle&&game&&index.Match(entry.Name,entry.Length,entry.Open)!=null){skipped.Add(entry.Name);continue;}
    if(!bundle&&!game&&folder==null)continue;
    if(folder==null)folder=FreshFolder(root,Path.GetFileName(file));
    string target=Inside(folder,pair.Key);Directory.CreateDirectory(Path.GetDirectoryName(target));entry.ExtractToFile(target);
    index.Add(target,entry.Length);count++;
   }
   return count;
  }
 }
 public static List<Game> ExtraCopies(IEnumerable<Game> games){
  var output=new List<Game>();
  var files=games.Where(g=>ConsoleLibrary.IsConsole(g)&&!ArcadeSupport.IsArcade(ConsoleLibrary.Profile(g))&&File.Exists(g.FilePath)&&GameRemoval.Safe(g.FilePath)&&!Descriptor.Contains(Path.GetExtension(g.FilePath).ToLowerInvariant()));
  foreach(var group in files.GroupBy(g=>g.System+":"+Path.GetExtension(g.FilePath).ToLowerInvariant()+":"+new FileInfo(g.FilePath).Length).Where(g=>g.Count()>1)){
   var seen=new HashSet<string>();
   foreach(var game in group.OrderBy(g=>g.FilePath.Length).ThenBy(g=>g.FilePath,StringComparer.OrdinalIgnoreCase)){
    using(var stream=File.OpenRead(game.FilePath))if(!seen.Add(Convert.ToHexString(SHA256.HashData(stream))))output.Add(game);
   }
  }
  return output;
 }
}
