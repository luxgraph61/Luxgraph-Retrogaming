using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Formats.Tar;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Threading;

public static partial class ConsoleMedia {
 public static bool DosSeven(ConsoleProfile profile,string path){
  return profile.Id=="dos"&&Path.GetExtension(path).Equals(".7z",StringComparison.OrdinalIgnoreCase);
 }
 // Stream the archive into a ZIP. Never extract or execute a member on Windows.
 static void ReadPacked(string file,bool rar,Action<TarEntry,string,bool> consume){
  var start=new ProcessStartInfo(Path.Combine(Environment.SystemDirectory,"tar.exe")){
   UseShellExecute=false,CreateNoWindow=true,RedirectStandardOutput=true,
   RedirectStandardError=true,RedirectStandardInput=true,WorkingDirectory=Environment.SystemDirectory
  };
  using(var src=File.OpenRead(file)){
   byte[] magic=rar?new byte[]{82,97,114,33,26,7}:new byte[]{55,122,188,175,39,28};
   if(magic.Any(b=>src.ReadByte()!=b))throw new InvalidDataException("Intestazione archivio non valida.");
  }
  foreach(var arg in new[]{"-c","--format","pax","-f","-","@"+Path.GetFullPath(file)})start.ArgumentList.Add(arg);
  using(var process=Process.Start(start)){
   process.StandardInput.Close();
   var errors=process.StandardError.ReadToEndAsync();
   using(var timeout=new Timer(_=>{try{process.Kill();}catch(InvalidOperationException){}},null,600000,Timeout.Infinite)){
    try{
     using(var reader=new TarReader(process.StandardOutput.BaseStream,true))
     {
      var names=new HashSet<string>(StringComparer.OrdinalIgnoreCase);
      long remaining=16L*1024*1024*1024;

      TarEntry item;
      while((item=reader.GetNextEntry())!=null){
       bool directory=item.EntryType==TarEntryType.Directory;
       if(!directory&&item.EntryType!=TarEntryType.RegularFile&&item.EntryType!=TarEntryType.V7RegularFile)
        throw new InvalidDataException("Collegamenti e file speciali non supportati.");
       string path=item.Name.Replace('\\','/');
       while(path.StartsWith("./",StringComparison.Ordinal))path=path.Substring(2);
       if(directory&&(path==""||path=="."))continue;
       if(directory)path=path.TrimEnd('/');
       if(path.Split('/').Any(n=>n.Length==0||n.TrimEnd(' ','.')!=n||n.IndexOfAny(Path.GetInvalidFileNameChars())>=0)||!names.Add(path))
        throw new InvalidDataException("Percorso non valido o duplicato: "+item.Name);
       if(names.Count>100000||item.Length>remaining)throw new InvalidDataException("Limite di 16 GiB o 100.000 elementi superato.");
       remaining-=item.Length;
       consume(item,path,directory);
      }
     }
     process.StandardOutput.BaseStream.CopyTo(Stream.Null);
     process.WaitForExit();
     string error=errors.GetAwaiter().GetResult();
     if(process.ExitCode!=0||!String.IsNullOrWhiteSpace(error))throw new InvalidDataException("Archivio danneggiato, protetto da password o non leggibile da tar di Windows. "+error.Trim());
    }finally{if(!process.HasExited)process.Kill();}
   }
  }
 }
 static int ImportDosSeven(string source,string root,ImportIndex index,List<string> skipped){
  string temp=Path.Combine(root,".lux-"+Guid.NewGuid().ToString("N")+".tmp");
  string stem=Path.GetFileNameWithoutExtension(source),name=stem+".zip";
  try{
   byte[] buffer=new byte[65536];
   using(var zip=ZipFile.Open(temp,ZipArchiveMode.Create))ReadPacked(source,false,(item,path,directory)=>{
       var entry=zip.CreateEntry(path+(directory?"/":""),CompressionLevel.Fastest);
       // Stable timestamps keep byte-based duplicate detection effective.
       entry.LastWriteTime=new DateTimeOffset(2000,1,1,0,0,0,TimeSpan.Zero);
       // Fixed blocks keep deflate output independent of pipe read boundaries.
       if(!directory&&item.Length>0)using(var dest=entry.Open()){
        long left=item.Length;
        while(left>0){
         int bytes=(int)Math.Min(buffer.Length,left);
         item.DataStream.ReadExactly(buffer,0,bytes);
         dest.Write(buffer,0,bytes);
         left-=bytes;
        }
       }
   });
   CheckDos(temp,true);
   long size=new FileInfo(temp).Length;
   if(index.Match(name,size,()=>File.OpenRead(temp))!=null){skipped.Add(Path.GetFileName(source));return 0;}
   string target=Path.Combine(root,name);
   for(int n=2;File.Exists(target);n++)target=Path.Combine(root,stem+" ("+n+").zip");
   File.Move(temp,target);
   index.Add(target,size);
   return 1;
  }catch(Exception ex){throw new InvalidDataException(Path.GetFileName(source)+": "+ex.Message.Replace(Path.GetFileName(temp),name),ex);}
  finally{if(File.Exists(temp))File.Delete(temp);}
 }
}
