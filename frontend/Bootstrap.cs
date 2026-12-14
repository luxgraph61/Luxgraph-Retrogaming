using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Windows.Forms;
class Bootstrap {
 [STAThread]static int Main(string[] args){try{string folder=AppDomain.CurrentDomain.BaseDirectory;string localRuntime=Path.GetFullPath(Path.Combine(folder,"..","runtime"));string dotnet=Path.Combine(localRuntime,"dotnet.exe");bool bundled=File.Exists(dotnet);if(!bundled)dotnet=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),"dotnet","dotnet.exe");if(!File.Exists(dotnet))throw new Exception("Runtime .NET mancante. Reinstalla Luxgraph Retrogaming.");var info=new ProcessStartInfo(dotnet,"\""+Path.Combine(folder,"ArcadeDesk.dll")+"\" "+String.Join(" ",args.Select(a=>"\""+a.Replace("\"","")+"\""))){WorkingDirectory=Path.GetFullPath(Path.Combine(folder,"..")),UseShellExecute=false,CreateNoWindow=true};if(bundled){info.EnvironmentVariables["DOTNET_ROOT"]=localRuntime;info.EnvironmentVariables["DOTNET_MULTILEVEL_LOOKUP"]="0";}using(var process=Process.Start(info)){process.WaitForExit();return process.ExitCode;}}catch(Exception ex){MessageBox.Show(ex.Message,"Luxgraph Retrogaming");return 1;}}
}
