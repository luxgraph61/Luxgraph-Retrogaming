using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

public static partial class ConsoleMedia {
 public static bool DreamcastRar(ConsoleProfile p,string path){
  return p.Id=="dreamcast"&&Path.GetExtension(path).Equals(".rar",StringComparison.OrdinalIgnoreCase);
 }
 static int ImportDreamcastRar(ConsoleProfile p,string source,string root,ImportIndex index,List<string> skipped){
  string stage=Path.Combine(Path.GetDirectoryName(root),".lux-dc-"+Guid.NewGuid().ToString("N"));
  string stem=Path.GetFileNameWithoutExtension(source).TrimEnd(' ','.');
  if(stem.Length==0)throw new InvalidDataException("Nome RAR non valido.");
  var parts=new List<string>();
  bool alcohol=false;
  Directory.CreateDirectory(stage);
  try{
   ReadPacked(source,true,(entry,path,directory)=>{
    if(directory)return;
    string ext=Path.GetExtension(path).ToLowerInvariant();
    if(ext==".mdf"||ext==".mds")alcohol=true;
    if(!p.Extensions.Contains(ext)&&!new[]{".raw",".wav",".ogg",".mp3",".img",".sub",".flac"}.Contains(ext))return;
    if(entry.Length==0)throw new InvalidDataException("File vuoto: "+path);
    if(Descriptor.Contains(ext)&&entry.Length>4194304)throw new InvalidDataException("Descrittore troppo grande.");
    string dest=Inside(stage,path);
    Directory.CreateDirectory(Path.GetDirectoryName(dest));
    using(var file=new FileStream(dest,FileMode.CreateNew,FileAccess.Write,FileShare.None)){
     entry.DataStream.CopyTo(file);
     if(file.Length!=entry.Length)throw new InvalidDataException("Traccia incompleta: "+path);
    }
    parts.Add(Path.GetRelativePath(stage,dest));
   });
   var games=parts.Where(k=>p.Extensions.Contains(Path.GetExtension(k).ToLowerInvariant())).ToList();
   if(games.Count==0)throw new InvalidDataException(alcohol?"MDF/MDS non supportato da questo profilo.":"Nessun disco Dreamcast supportato.");
   var descriptors=games.Where(k=>Descriptor.Contains(Path.GetExtension(k).ToLowerInvariant())).ToArray();
   var members=new HashSet<string>(parts,StringComparer.OrdinalIgnoreCase);
   foreach(string key in descriptors){
    var refs=References(Inside(stage,key)).ToList();
    if(refs.Count==0)throw new InvalidDataException("Descrittore senza tracce: "+key);
    foreach(string part in refs){
     string rel=Path.GetRelativePath(stage,part);
     if(!members.Contains(rel)||!File.Exists(Inside(stage,rel)))throw new InvalidDataException("Traccia assente o esterna al RAR: "+rel);
    }
   }
   if(descriptors.Length>0){
    if(index.SameBundle(root,parts,source,k=>File.OpenRead(Inside(stage,k)),null)){
     skipped.Add(Path.GetFileName(source));return 0;
    }
   }else{
    foreach(string key in games){
     string file=Inside(stage,key);
     if(index.Match(key,new FileInfo(file).Length,()=>File.OpenRead(file))!=null){
      skipped.Add(Path.GetFileName(source)+" / "+key);File.Delete(file);parts.Remove(key);
     }
    }
    if(!parts.Any(k=>games.Contains(k)))return 0;
   }
   string target=Inside(root,stem);
   for(int n=2;Directory.Exists(target)||File.Exists(target);n++)target=Inside(root,stem+" ("+n+")");
   Directory.Move(stage,target);
   foreach(string key in parts){
    string file=Inside(target,key);index.Add(file,new FileInfo(file).Length);
   }
   return parts.Count;
  }finally{if(Directory.Exists(stage))Directory.Delete(stage,true);}
 }
}
