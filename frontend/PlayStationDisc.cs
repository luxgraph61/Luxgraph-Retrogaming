using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

public static class PlayStationDisc {
 public static string Identify(string file) {
  string extension=Path.GetExtension(file).ToLowerInvariant();
  if(extension==".cue") {
   file=ConsoleMedia.References(file).FirstOrDefault();
   if(file==null)return null;
   extension=Path.GetExtension(file).ToLowerInvariant();
  }
  if(extension!=".iso"&&extension!=".bin"&&extension!=".img")return null;
  using(var disc=File.OpenRead(file)) {
   var block=new byte[2048];
   return BootEntry(disc,block,2048,0)??BootEntry(disc,block,2352,24)??BootEntry(disc,block,2352,16);
  }
 }

 static bool ReadBlock(Stream disc,byte[] block,long lba,int sectorSize,int dataOffset) {
  long offset=lba*sectorSize+dataOffset;
  if(offset>disc.Length-block.Length)return false;
  disc.Position=offset;
  disc.ReadExactly(block,0,block.Length);
  return true;
 }

 static string BootEntry(Stream disc,byte[] block,int sectorSize,int dataOffset) {
  if(!ReadBlock(disc,block,16,sectorSize,dataOffset)||block[0]!=1||Encoding.ASCII.GetString(block,1,5)!="CD001")
   return null;
  long root=BitConverter.ToUInt32(block,158);
  long rootSize=BitConverter.ToUInt32(block,166);
  // The root directory is small on PlayStation discs. Bound reads for damaged images.
  for(int sector=0;sector<64&&sector*block.Length<rootSize;sector++) {
   if(!ReadBlock(disc,block,root+sector,sectorSize,dataOffset))return null;
   for(int offset=0;offset<block.Length&&block[offset]!=0;) {
    int length=block[offset];
    if(length<34||offset+length>block.Length)break;
    int nameLength=block[offset+32];
    if(nameLength<=length-33) {
     string name=Encoding.ASCII.GetString(block,offset+33,nameLength);
     if(name.Split(';')[0].Equals("SYSTEM.CNF",StringComparison.OrdinalIgnoreCase)) {
      long lba=BitConverter.ToUInt32(block,offset+2);
      int size=(int)Math.Min(BitConverter.ToUInt32(block,offset+10),(uint)block.Length);
      if(!ReadBlock(disc,block,lba,sectorSize,dataOffset))return null;
      var match=Regex.Match(Encoding.ASCII.GetString(block,0,size),@"^\s*(BOOT2?)\s*=\s*cdrom0?:[\\/]?([\w.\-]+)",RegexOptions.IgnoreCase|RegexOptions.Multiline);
      if(!match.Success)return null;
      string serial=match.Groups[2].Value.Replace('_','-').Replace(".","");
      return (match.Groups[1].Value.Equals("BOOT2",StringComparison.OrdinalIgnoreCase)?"PS2":"PS1")+" · "+serial;
     }
    }
    offset+=length;
   }
  }
  return null;
 }

 public static string Check(ConsoleProfile profile,string file) {
  ConsoleMedia.CheckReferences(file);
  if(profile.Id!="ps1"&&profile.Id!="ps2")return null;
  if(profile.Id=="ps2"&&ConsoleLibrary.IsPs2Bios(file))
   throw new InvalidDataException(Path.GetFileName(file)+" è un BIOS PS2. Usa Console > Importa BIOS.");
  string chdError=ChdIntegrity.Error(file,true);
  if(chdError!=null)throw new InvalidDataException(chdError);
  string disc=Identify(file);
  if(profile.Id=="ps2"&&disc!=null&&disc.StartsWith("PS1 ",StringComparison.Ordinal))
   throw new InvalidDataException("Disco "+disc+". Importalo in Sony PlayStation (PS1), scegliendo il file CUE se presente.");
  if(profile.Id=="ps1"&&disc!=null&&disc.StartsWith("PS2 ",StringComparison.Ordinal))
   throw new InvalidDataException("Disco "+disc+". Importalo in Sony PlayStation 2.");
  return disc;
 }
}
