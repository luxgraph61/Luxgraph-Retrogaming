using System;
using System.Collections.Generic;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Linq;

public class MediaTools {public string FFmpeg;}
public static class VideoLibrary {
 static readonly SemaphoreSlim gate=new SemaphoreSlim(1,1);
 static readonly Dictionary<string,string> preferred=Store.Read("video-sources.json",new Dictionary<string,string>());
 static readonly ConcurrentDictionary<string,string> located=new ConcurrentDictionary<string,string>();
 static readonly object preferredLock=new object();static long lookupRevision;
 public static string Folder{get{return Store.PathIn("frontend/media/videos");}}
 public static string Known(Game game){string value;return located.TryGetValue(Store.Root+"|"+game.Id,out value)&&value.Length>0?value:null;}
 public static void ClearLookup(){Interlocked.Increment(ref lookupRevision);located.Clear();}
 public static string Find(Game g){string key=Store.Root+"|"+g.Id,value;if(located.TryGetValue(key,out value))return value.Length==0?null:value;long version=Interlocked.Read(ref lookupRevision);string family=ArcadeSupport.IsArcade(ConsoleLibrary.Profile(g))?ArcadeSupport.SourceId(g):Discovery.Family(g),found=null;foreach(string id in new[]{g.Id,family}.Distinct()){string name;lock(preferredLock){preferred.TryGetValue(id,out name);}if(name!=null){string file=Path.Combine(Folder,Path.GetFileName(name));if(File.Exists(file)&&new FileInfo(file).Length>1024){found=file;break;}}}if(found==null)found=new[]{g.Id,family}.Distinct().SelectMany(id=>MediaAssets.VideoExtensions.Select(ext=>Path.Combine(Folder,id+ext))).FirstOrDefault(p=>File.Exists(p)&&new FileInfo(p).Length>1024);if(version==Interlocked.Read(ref lookupRevision))located.TryAdd(key,found??"");return found;}
 public static void Prefer(Game game,string file){lock(preferredLock){preferred[game.Id]=Path.GetFileName(file);Store.Save("video-sources.json",preferred);}ClearLookup();located[Store.Root+"|"+game.Id]=file;}
 public static void Forget(string gameId){lock(preferredLock){preferred.Remove(gameId);Store.Save("video-sources.json",preferred);}ClearLookup();}
 static string Encoder(){var settings=Store.Read("media-tools.json",new MediaTools());string file=settings.FFmpeg==null?null:Path.IsPathRooted(settings.FFmpeg)?settings.FFmpeg:Store.PathIn(settings.FFmpeg);if(file!=null&&File.Exists(file))return file;throw new Exception("FFmpeg non è disponibile. Puoi importare un video MP4 già pronto.");}
 public static async Task<string> Exec(string executable,IEnumerable<string> args,string directory,int timeout,CancellationToken cancel,Action<Stream> writeInput=null){
  var info=new ProcessStartInfo(executable){WorkingDirectory=directory,UseShellExecute=false,CreateNoWindow=true,RedirectStandardOutput=true,RedirectStandardError=true,RedirectStandardInput=writeInput!=null};foreach(string arg in args)info.ArgumentList.Add(arg);
  using(var p=new Process{StartInfo=info}){p.Start();var stdout=p.StandardOutput.ReadToEndAsync();var stderr=p.StandardError.ReadToEndAsync();var input=writeInput==null?Task.FromResult(0):Task.Run(()=>{try{writeInput(p.StandardInput.BaseStream);}finally{p.StandardInput.Close();}});
   using(cancel.Register(()=>{try{if(!p.HasExited)p.Kill();}catch{}})){var wait=p.WaitForExitAsync();if(await Task.WhenAny(wait,Task.Delay(timeout,cancel))!=wait){try{p.Kill();await p.WaitForExitAsync();}catch{}cancel.ThrowIfCancellationRequested();throw new TimeoutException("Il programma non ha completato l'operazione entro il tempo previsto.");}await wait;await input;string output=(await stdout)+"\r\n"+(await stderr);cancel.ThrowIfCancellationRequested();if(p.ExitCode!=0)throw new Exception(Path.GetFileName(executable)+": "+output.Substring(Math.Max(0,output.Length-2500)));return output;}
  }
 }
 public static async Task<string> Generate(Game g,IProgress<string> progress,CancellationToken cancel){
  if(ConsoleLibrary.IsConsole(g))return await GenerateConsole(g,progress,cancel);await gate.WaitAsync(cancel);string raw=null,temp=null;
  try{Directory.CreateDirectory(Folder);string encoder=Encoder();progress.Report("Verifica ROM di "+g.Title+"...");bool modern=g.Modern;var check=modern?await Store.Run(true,g.Id+" -noreadconfig -rompath roms -verifyroms",30000):Tuple.Create(1,"");if(check.Item1!=0){if(!g.Legacy)throw new Exception("Non è possibile avviare questo set per registrare una demo.");modern=false;check=await Store.Run(false,g.Id+" -noreadconfig -rompath roms -verifyroms",30000);if(check.Item1!=0)throw new Exception("Il set ROM non supera la verifica.");}
   string rawFolder=Store.PathIn("frontend/media/raw");Directory.CreateDirectory(rawFolder);Directory.CreateDirectory(Store.PathIn("frontend/recording-config"));Directory.CreateDirectory(Store.PathIn("frontend/recording-nvram"));
   progress.Report("Registrazione della demo di "+g.Title+"...");var args=new List<string>{g.Id,"-noreadconfig","-rompath",Store.PathIn("roms"),"-samplepath",Store.PathIn("samples"),"-artpath",Store.PathIn("frontend/no-artwork"),"-video","none","-nothrottle","-nojoystick","-nomouse","-skip_gameinfo","-seconds_to_run","32","-snapshot_directory",rawFolder,"-cfg_directory",Store.PathIn("frontend/recording-config"),"-nvram_directory",Store.PathIn("frontend/recording-nvram")};
   if(modern)args.AddRange(new[]{"-sound","none","-noplugins","-joystickprovider","none","-snapsize",await Canvas(g),"-snapview","native","-aviwrite",g.Id});else args.AddRange(new[]{"-nosound","-mngwrite",g.Id});
   string log=await Exec(Store.PathIn(modern?"mame.exe":"mamep.exe"),args,Store.Root,120000,cancel);File.WriteAllText(Store.PathIn("frontend/logs/preview-"+g.Id+".txt"),log);
   raw=new[]{Path.Combine(rawFolder,g.Id+(modern?".avi":".mng")),Path.Combine(rawFolder,g.Id+(modern?".avi.avi":".mng.mng")),Path.Combine(rawFolder,g.Id)}.FirstOrDefault(File.Exists);if(raw==null)throw new Exception("MAME non ha prodotto una registrazione utilizzabile.");
   progress.Report("Preparazione del video...");temp=Path.Combine(Folder,g.Id+".pending.mp4");var encode=new List<string>{"-hide_banner","-loglevel","error","-y"};Action<Stream> writer=null;
   if(modern)encode.AddRange(new[]{"-ss","8","-i",raw,"-t","20"});else{string mng=raw;double rate=ReadRate(mng);encode.AddRange(new[]{"-f","image2pipe","-vcodec","png","-framerate",(rate/2).ToString("0.###",CultureInfo.InvariantCulture),"-i","pipe:0"});writer=stream=>WriteMngFrames(mng,stream,rate,8,20,cancel);}
   encode.AddRange(new[]{"-vf","scale=640:480:force_original_aspect_ratio=decrease:force_divisible_by=2:flags=neighbor,fps=30","-c:v","libx264","-crf","26","-pix_fmt","yuv420p","-an","-movflags","+faststart",temp});await Exec(encoder,encode,Store.Root,120000,cancel,writer);
   string output=Path.Combine(Folder,g.Id+".mp4");File.Move(temp,output,true);temp=null;Prefer(g,output);File.WriteAllText(Path.Combine(Folder,g.Id+".txt"),"Demo automatica registrata localmente da MAME. Può includere avvio, schermate introduttive e attract mode.\r\nROM: "+g.Id+"\r\n");progress.Report("Anteprima pronta");return output;
  }finally{DeleteTemporary(raw);DeleteTemporary(temp);gate.Release();}
 }
 static async Task<string> GenerateConsole(Game game,IProgress<string> progress,CancellationToken cancel){await gate.WaitAsync(cancel);string raw=null,temp=null;try{
  var profile=ConsoleLibrary.Profiles.First(p=>p.Id==game.System);if(!ConsoleLibrary.CanRecord(game))throw new Exception("Per questa console importa un video locale dalla scheda del gioco.");ConsoleLibrary.EnsureReady(profile);if(profile.Arcade)ArcadeSupport.RequireReady(profile,game.FilePath);ConsoleMedia.CheckReferences(game.FilePath);if(!File.Exists(game.FilePath)||!File.Exists(ConsoleLibrary.Core(profile,game)))throw new Exception("ROM o modulo console non disponibile.");string encoder=Encoder();Directory.CreateDirectory(Folder);Directory.CreateDirectory(Store.PathIn("frontend/media/raw"));raw=Store.PathIn("frontend/media/raw/"+game.Id+".mkv");temp=Path.Combine(Folder,game.Id+".pending.mp4");progress.Report("Registrazione della demo di "+game.Title+"...");
  if(profile.Id!="nes")progress.Report("Registrazione console: si apre una breve demo, poi la finestra si chiude automaticamente.");
  var args=new[]{"--config",Store.PathIn("frontend/retroarch.cfg"),"--appendconfig",ConsoleLibrary.AppendConfigs(profile,Store.PathIn("frontend/console-recording"+(profile.Id!="nes"?"-display":"")+".cfg"))+(profile.Id=="spectrum"?"|"+SpectrumSupport.RuntimeConfig(game):""),"-L",ConsoleLibrary.Core(profile,game),game.FilePath,"--record",raw,"--max-frames=1500","--max-frames-ss","--max-frames-ss-path="+Store.PathIn("snap/"+game.Id+".png")};string log=await Exec(ConsoleLibrary.Emulator,args,ConsoleLibrary.EmulatorFolder,120000,cancel);File.WriteAllText(Store.PathIn("frontend/logs/preview-"+game.Id+".txt"),log);progress.Report("Preparazione del video...");
  await Exec(encoder,new[]{"-hide_banner","-loglevel","error","-y","-ss","3","-i",raw,"-t","20","-vf","scale=640:480:force_original_aspect_ratio=decrease:force_divisible_by=2:flags=neighbor,fps=30","-c:v","libx264","-crf","26","-pix_fmt","yuv420p","-an","-movflags","+faststart",temp},Store.Root,120000,cancel);string output=Path.Combine(Folder,game.Id+".mp4");File.Move(temp,output,true);temp=null;Prefer(game,output);File.WriteAllText(Path.Combine(Folder,game.Id+".txt"),"Demo automatica registrata localmente con RetroArch. Può includere avvio e schermate introduttive.\r\n"+game.Title+"\r\n");progress.Report("Anteprima pronta");return output;
 }finally{DeleteTemporary(raw);DeleteTemporary(temp);gate.Release();}}
 static void DeleteTemporary(string file){if(file==null)return;try{if(File.Exists(file))File.Delete(file);}catch(IOException){}catch(UnauthorizedAccessException){}}
 static async Task<string> Canvas(Game game){try{var result=await Store.Run(true,game.Id+" -noreadconfig -listxml",30000);using(var reader=XmlReader.Create(new StringReader(result.Item2),new XmlReaderSettings{DtdProcessing=DtdProcessing.Ignore,XmlResolver=null})){var display=XDocument.Load(reader).Descendants("display").FirstOrDefault();string rotation=display==null?"":(string)display.Attribute("rotate");return rotation=="90"||rotation=="270"?"240x320":"320x240";}}catch{return "320x240";}}
 static uint BigEndian(byte[] data,int offset){return ((uint)data[offset]<<24)|((uint)data[offset+1]<<16)|((uint)data[offset+2]<<8)|data[offset+3];}
 static double ReadRate(string file){using(var stream=File.OpenRead(file)){byte[] header=new byte[28];stream.ReadExactly(header,0,header.Length);if(Encoding.ASCII.GetString(header,12,4)!="MHDR")throw new Exception("Registrazione MNG non valida.");uint rate=BigEndian(header,24);return rate>0&&rate<1000?rate:60;}}
 static void WriteMngFrames(string file,Stream output,double rate,int skip,int seconds,CancellationToken cancel){
  byte[] signature={137,80,78,71,13,10,26,10};int frame=0,first=(int)(rate*skip),last=(int)(rate*(skip+seconds));MemoryStream image=null;
  try{using(var input=File.OpenRead(file)){input.Position=8;while(input.Position<input.Length){cancel.ThrowIfCancellationRequested();byte[] header=new byte[8];input.ReadExactly(header,0,header.Length);int length=checked((int)BigEndian(header,0));if(length<0||length>33554432)throw new Exception("Blocco MNG non valido.");string type=Encoding.ASCII.GetString(header,4,4);byte[] body=new byte[length+4];input.ReadExactly(body,0,body.Length);
    if(type=="IHDR"){if(image!=null)image.Dispose();image=new MemoryStream();image.Write(signature,0,signature.Length);}if(image!=null){image.Write(header,0,header.Length);image.Write(body,0,body.Length);}if(type=="IEND"){if(frame>=first&&frame<last&&(frame-first)%2==0){image.Position=0;image.CopyTo(output);}frame++;image.Dispose();image=null;if(frame>=last)break;}
   }}
  }finally{if(image!=null)image.Dispose();}
 }
}
