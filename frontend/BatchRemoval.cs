using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

public class BatchRemovalPlan {
 public List<Game> Games=new List<Game>();public List<RemovalFile> Files=new List<RemovalFile>();public List<string> Preserved=new List<string>();public string Blocked;public bool IncludePersonal=true;
 public long Bytes{get{return Files.Sum(f=>f.SharedStorage?0:f.Bytes);}}
}
public static partial class GameRemoval {
 public static BatchRemovalPlan BuildBatch(IEnumerable<Game> selection,bool personal=true){walkCache=new Dictionary<string,List<string>>(Paths);bundleCache=new Dictionary<string,Tuple<HashSet<string>,List<string>>>(Paths);try{return BuildBatchCore(selection,personal);}finally{walkCache=null;bundleCache=null;}}
 static BatchRemovalPlan BuildBatchCore(IEnumerable<Game> selection,bool personal){
  var result=new BatchRemovalPlan{Games=selection.Where(g=>g!=null).GroupBy(g=>g.Id).Select(g=>g.First()).ToList(),IncludePersonal=personal};
  if(result.Games.Count==0){result.Blocked="Seleziona almeno un gioco.";return result;}
  var catalog=Store.Games.Where(g=>!ConsoleLibrary.IsConsole(g)).Concat(ConsoleLibrary.Scan()).ToList();
  var ids=new HashSet<string>(result.Games.Select(g=>g.Id));var remaining=catalog.Where(g=>!ids.Contains(g.Id)).ToList();
  var issues=new List<string>();
  foreach(var game in result.Games){
   var current=catalog.FirstOrDefault(g=>g.Id==game.Id);
   if(current==null||!String.Equals(current.FilePath,game.FilePath,StringComparison.OrdinalIgnoreCase)){issues.Add(game.Title+": la voce è cambiata. Aggiorna la libreria.");continue;}
   var plan=BuildWithCatalog(current,personal,remaining.Concat(new[]{current}).ToList());
   if(plan.Blocked!=null)issues.Add(game.Title+": "+plan.Blocked);else{result.Files.AddRange(plan.Files);result.Preserved.AddRange(plan.Preserved);}
  }
  if(issues.Count>0)result.Blocked=String.Join("\r\n",issues);
  result.Files=result.Files.GroupBy(f=>f.Path,Paths).Select(group=>{var f=group.First();f.Personal=group.All(x=>x.Personal);return f;}).OrderBy(f=>f.Kind).ThenBy(f=>f.Path,Paths).ToList();result.Preserved=result.Preserved.Distinct().ToList();return result;
 }
 public static BatchRemovalPlan WithoutPersonal(BatchRemovalPlan plan){return new BatchRemovalPlan{Games=plan.Games,IncludePersonal=false,Blocked=plan.Blocked,Files=plan.Files.Where(f=>!f.Personal).ToList(),Preserved=plan.Preserved.Concat(new[]{"Salvataggi e impostazioni personali conservati per tua scelta."}).Distinct().ToList()};}
 public static long ExecuteBatch(BatchRemovalPlan approved){
  var fresh=BuildBatch(approved.Games,approved.IncludePersonal);if(fresh.Blocked!=null)throw new IOException(fresh.Blocked);
  var before=approved.Files.ToDictionary(f=>f.Path,Paths);RemovalFile previous;
  if(fresh.Files.Count!=before.Count||fresh.Files.Any(f=>!before.TryGetValue(f.Path,out previous)||f.Bytes!=previous.Bytes||f.Modified!=previous.Modified))throw new IOException("I file o le dipendenze sono cambiati. Riapri la finestra e controlla il nuovo elenco.");
  var handles=new List<FileStream>();long removed=0;try{
   foreach(var file in fresh.Files){if(!Safe(file.Path)||(File.GetAttributes(file.Path)&FileAttributes.ReadOnly)!=0)throw new IOException("File protetto o collegamento: "+file.Path);handles.Add(new FileStream(file.Path,FileMode.Open,FileAccess.Read,FileShare.Delete));}
   foreach(var file in fresh.Files){if(!Safe(file.Path))throw new IOException("Percorso cambiato: "+file.Path);File.Delete(file.Path);removed+=file.SharedStorage?0:file.Bytes;}
  }catch(Exception ex){throw new IOException("Rimossi "+Size(removed)+". Operazione interrotta: "+ex.Message+"\r\nAggiorna la libreria per vedere le voci rimaste.",ex);}finally{foreach(var handle in handles)handle.Dispose();}
  RemoveBatchMetadata(fresh.Games,fresh.IncludePersonal);
  foreach(string folder in fresh.Files.Select(f=>Path.GetDirectoryName(f.Path)).Distinct(Paths).OrderByDescending(f=>f.Length)){string current=folder;while(current!=null&&Safe(Path.Combine(current,"__guard__"))&&!ProtectedRoot(current)&&Directory.Exists(current)&&!Directory.EnumerateFileSystemEntries(current).Any()){Directory.Delete(current);current=Path.GetDirectoryName(current);}}
  var ids=new HashSet<string>(fresh.Games.Select(g=>g.Id));Store.Games=Store.Games.Where(g=>!ids.Contains(g.Id)).ToList();Store.Save("catalog.json",Store.Games);Discovery.Load();return removed;
 }
 static void RemoveBatchMetadata(List<Game> games,bool personal){
  var ids=new HashSet<string>(games.Select(g=>g.Id));var files=new HashSet<string>(games.Where(ConsoleLibrary.IsConsole).Select(g=>Full(g.FilePath)),Paths);
  Store.Pref.Favorites.RemoveAll(ids.Contains);if(personal)foreach(string id in ids){Store.Pref.Engines.Remove(id);Store.Pref.Profiles.Remove(id);}Store.Save("preferences.json",Store.Pref);
  var info=Store.Read("console-games.json",new List<ConsoleInfo>());info.RemoveAll(i=>!String.IsNullOrEmpty(i.File)&&files.Contains(Full(Store.PathIn(i.File))));Store.Save("console-games.json",info);
  var sources=Store.Read("console-homebrew-sources.json",new List<Dictionary<string,object>>());sources.RemoveAll(i=>i.ContainsKey("File")&&files.Contains(Full(Store.PathIn(i["File"].ToString()))));Store.Save("console-homebrew-sources.json",sources);foreach(string id in ids)VideoLibrary.Forget(id);
 }
}
