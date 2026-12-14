using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

public static class AmigaDisks {
 const string Marker="# Luxgraph Amiga multidisk v1";
 static readonly StringComparer Paths=StringComparer.OrdinalIgnoreCase;
 static readonly string[] Floppy={".adf",".adz",".dms",".fdi"};
 sealed class Part {public string File,Key;public int Number;}
 public static List<List<string>> Groups(IEnumerable<string> input){var result=new List<List<string>>();foreach(var folder in input.Where(f=>Floppy.Contains(Path.GetExtension(f).ToLowerInvariant())).GroupBy(Path.GetDirectoryName,Paths)){
  var parts=new List<Part>();foreach(string file in folder){string stem=Path.GetFileNameWithoutExtension(file);var named=Regex.Match(stem,@"^(.*?)[ _.-]*[\(\[]?(?:disk|disc|disco|diskette|dischetto)[ _.-]*(\d{1,2})(?:\s*(?:of|di)\s*\d+)?[\)\]]?(.*)$",RegexOptions.IgnoreCase);if(named.Success){parts.Add(new Part{File=file,Key=named.Groups[1].Value.TrimEnd(' ','_','-','.')+"|"+named.Groups[3].Value.Trim(),Number=Int32.Parse(named.Groups[2].Value)});continue;}
   var bare=Regex.Match(stem,@"^(.*?)(\d{1,3})$");if(!bare.Success)continue;string digits=bare.Groups[2].Value;for(int split=0;split<digits.Length;split++)parts.Add(new Part{File=file,Key=(bare.Groups[1].Value+digits.Substring(0,split)).TrimEnd(' ','_','-','.')+"|",Number=Int32.Parse(digits.Substring(split))});
  }
  var used=new HashSet<string>(Paths);foreach(var group in parts.GroupBy(p=>p.Key,Paths).OrderByDescending(g=>g.Count()).ThenBy(g=>g.Key,Paths)){var ordered=group.OrderBy(p=>p.Number).ToList();if(ordered.Count<1||ordered.Any(p=>used.Contains(p.File)))continue;string prefix=group.Key.EndsWith("|")?group.Key.Substring(0,group.Key.Length-1):null;if(prefix!=null){string plain=folder.FirstOrDefault(f=>Paths.Equals(Path.GetFileNameWithoutExtension(f),prefix));if(plain!=null&&!used.Contains(plain))ordered.Insert(0,new Part{File=plain,Number=0});}if(ordered.Count<2||ordered[0].Number>1||ordered.Select(p=>p.Number).Distinct().Count()!=ordered.Count)continue;int first=ordered[0].Number;if(ordered.Where((p,i)=>p.Number!=first+i).Any())continue;var files=ordered.Select(p=>p.File).ToList();result.Add(files);foreach(string file in files)used.Add(file);}
 }return result;}
 public static bool Managed(string file){if(!Path.GetExtension(file).Equals(".m3u",StringComparison.OrdinalIgnoreCase)||!File.Exists(file))return false;try{return File.ReadLines(file).Take(2).Any(line=>line==Marker);}catch(IOException){return false;}}
 public static List<string> IncludePlaylists(ConsoleProfile profile,List<string> files){if(profile.Id!="amiga")return files;var held=new HashSet<string>(Paths);foreach(string playlist in files.Where(f=>Path.GetExtension(f).Equals(".m3u",StringComparison.OrdinalIgnoreCase)&&!Managed(f)))try{foreach(string part in ConsoleMedia.References(playlist))held.Add(part);}catch(IOException){}catch(ArgumentException){}
  string root=Path.GetFullPath(ConsoleLibrary.RomFolder(profile));var candidates=files.Where(f=>!held.Contains(f)&&!Paths.Equals(Path.GetDirectoryName(f),root)&&GameRemoval.Safe(f));foreach(var group in Groups(candidates)){
   string first=group[0],playlist=Path.ChangeExtension(first,".m3u");if(File.Exists(playlist)&&!Managed(playlist))continue;string text="#EXTM3U\n"+Marker+"\n"+String.Join("\n",group.Select(f=>Path.GetRelativePath(Path.GetDirectoryName(playlist),f).Replace('\\','/')))+"\n";if(!File.Exists(playlist)||File.ReadAllText(playlist)!=text)File.WriteAllText(playlist,text,new UTF8Encoding(false));if(!files.Contains(playlist,Paths))files.Add(playlist);
  }return files;
 }
 public static string Identity(string file){if(!Managed(file))return file;return ConsoleMedia.References(file).FirstOrDefault()??file;}
 public static string Title(string file){return Managed(file)?Path.GetFileName(Path.GetDirectoryName(file)):Path.GetFileNameWithoutExtension(file);}
}
