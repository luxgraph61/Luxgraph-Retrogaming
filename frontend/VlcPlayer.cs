using System;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;

public static class VlcPlayer {
 public static readonly IntPtr Instance;
 static VlcPlayer(){
  string folder=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),"VideoLAN","VLC");string local=Store.PathIn("emulators/vlc");if(File.Exists(Path.Combine(local,"libvlc.dll")))folder=local;if(!File.Exists(Path.Combine(folder,"libvlc.dll")))return;
  Environment.SetEnvironmentVariable("VLC_PLUGIN_PATH",Path.Combine(folder,"plugins"));
  NativeLibrary.SetDllImportResolver(typeof(VlcPlayer).Assembly,(name,assembly,search)=>name=="arcadedesk_libvlc"?NativeLibrary.Load(Path.Combine(folder,"libvlc.dll"),assembly,DllImportSearchPath.UseDllDirectoryForDependencies|DllImportSearchPath.SafeDirectories):IntPtr.Zero);
  string[] options={"--ignore-config","--quiet","--no-audio","--no-osd","--no-video-title-show","--avcodec-hw=none"};IntPtr[] text=Array.ConvertAll(options,Marshal.StringToCoTaskMemUTF8);IntPtr argv=Marshal.AllocHGlobal(IntPtr.Size*text.Length);try{Marshal.Copy(text,0,argv,text.Length);Instance=New(text.Length,argv);}finally{foreach(IntPtr p in text)Marshal.FreeCoTaskMem(p);Marshal.FreeHGlobal(argv);}
 }
 [DllImport("arcadedesk_libvlc",CallingConvention=CallingConvention.Cdecl,EntryPoint="libvlc_new")]static extern IntPtr New(int count,IntPtr arguments);
 [DllImport("arcadedesk_libvlc",CallingConvention=CallingConvention.Cdecl,EntryPoint="libvlc_media_new_path")]public static extern IntPtr Media(IntPtr instance,[MarshalAs(UnmanagedType.LPUTF8Str)]string path);
 [DllImport("arcadedesk_libvlc",CallingConvention=CallingConvention.Cdecl,EntryPoint="libvlc_media_release")]public static extern void ReleaseMedia(IntPtr media);
 [DllImport("arcadedesk_libvlc",CallingConvention=CallingConvention.Cdecl,EntryPoint="libvlc_media_player_new_from_media")]public static extern IntPtr Player(IntPtr media);
 [DllImport("arcadedesk_libvlc",CallingConvention=CallingConvention.Cdecl,EntryPoint="libvlc_media_player_release")]public static extern void Release(IntPtr player);
 [DllImport("arcadedesk_libvlc",CallingConvention=CallingConvention.Cdecl,EntryPoint="libvlc_media_player_set_hwnd")]public static extern void SetWindow(IntPtr player,IntPtr window);
 [DllImport("arcadedesk_libvlc",CallingConvention=CallingConvention.Cdecl,EntryPoint="libvlc_video_set_mouse_input")]public static extern void MouseInput(IntPtr player,int enabled);
 [DllImport("arcadedesk_libvlc",CallingConvention=CallingConvention.Cdecl,EntryPoint="libvlc_video_set_key_input")]public static extern void KeyInput(IntPtr player,int enabled);
 [DllImport("arcadedesk_libvlc",CallingConvention=CallingConvention.Cdecl,EntryPoint="libvlc_media_player_play")]public static extern int Play(IntPtr player);
 [DllImport("arcadedesk_libvlc",CallingConvention=CallingConvention.Cdecl,EntryPoint="libvlc_media_player_stop")]public static extern void Stop(IntPtr player);
 [DllImport("arcadedesk_libvlc",CallingConvention=CallingConvention.Cdecl,EntryPoint="libvlc_media_player_set_pause")]public static extern void Pause(IntPtr player,int paused);
 [DllImport("arcadedesk_libvlc",CallingConvention=CallingConvention.Cdecl,EntryPoint="libvlc_media_player_get_state")]public static extern int State(IntPtr player);
 [DllImport("arcadedesk_libvlc",CallingConvention=CallingConvention.Cdecl,EntryPoint="libvlc_media_player_get_time")]public static extern long Time(IntPtr player);
 [DllImport("arcadedesk_libvlc",CallingConvention=CallingConvention.Cdecl,EntryPoint="libvlc_media_player_set_time")]public static extern void Seek(IntPtr player,long time);
}
