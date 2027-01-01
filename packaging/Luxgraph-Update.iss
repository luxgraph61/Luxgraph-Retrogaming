#ifndef AppRelease
 #define AppRelease "2.2.6"
#endif
#ifndef RootDir
 #error "Passare /DRootDir con la cartella del progetto"
#endif
[Setup]
AppId={{70A16E5D-C7EC-4738-A944-11953F23E9D6}
AppName=Luxgraph Retrogaming
AppVersion={#AppRelease}
AppPublisher=Luxgraph
DefaultDirName={localappdata}\Programs\Luxgraph Retrogaming
UsePreviousAppDir=yes
DisableProgramGroupPage=yes
PrivilegesRequired=lowest
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
MinVersion=10.0.19041
OutputDir={#RootDir}\distribuzione
OutputBaseFilename=Luxgraph-Retrogaming-Aggiornamento-{#AppRelease}
Compression=lzma2/normal
SolidCompression=yes
WizardStyle=modern
DisableWelcomePage=no
SetupIconFile=..\frontend\ArcadeNeon.ico
WizardImageFile=NeonWizard.bmp
WizardSmallImageFile=NeonSmall.bmp
ChangesAssociations=yes
SetupLogging=yes
CloseApplications=yes
RestartApplications=no
Uninstallable=no
InfoBeforeFile={#RootDir}\frontend\NOVITA-2.1.txt

[Languages]
Name: "italian"; MessagesFile: "compiler:Languages\Italian.isl"

[Files]
Source: "{#RootDir}\frontend\dos-crt.cfg"; DestDir: "{app}\frontend"; Flags: ignoreversion
Source: "{#RootDir}\frontend\dos-crt.slang"; DestDir: "{app}\frontend"; Flags: ignoreversion
Source: "{#RootDir}\frontend\dos-crt-full.slangp"; DestDir: "{app}\frontend"; Flags: ignoreversion
Source: "{#RootDir}\frontend\dos-crt-17.slangp"; DestDir: "{app}\frontend"; Flags: ignoreversion
Source: "{#RootDir}\frontend\gp2-input.cfg"; DestDir: "{app}\frontend"; Flags: ignoreversion
Source: "{#RootDir}\frontend\dreamcast-input.cfg"; DestDir: "{app}\frontend"; Flags: ignoreversion
Source: "{#RootDir}\frontend\dos-video.cfg"; DestDir: "{app}\frontend"; Flags: ignoreversion
Source: "{#RootDir}\packaging\downloads\Orbit Gate.zip"; DestDir: "{app}\console-roms\dos"; DestName: "Orbit Gate.zip"; Flags: onlyifdoesntexist
Source: "{#RootDir}\packaging\demo-media\orbit\cover.png"; DestDir: "{app}\frontend\media\games\console_dos_eaf94312e0bd"; DestName: "cover.png"; Flags: onlyifdoesntexist
Source: "{#RootDir}\packaging\demo-media\orbit\screenshot.png"; DestDir: "{app}\frontend\media\games\console_dos_eaf94312e0bd"; DestName: "screenshot.png"; Flags: onlyifdoesntexist
Source: "{#RootDir}\packaging\demo-media\orbit\title.png"; DestDir: "{app}\frontend\media\games\console_dos_eaf94312e0bd"; DestName: "title.png"; Flags: onlyifdoesntexist
Source: "{#RootDir}\packaging\demo-media\orbit\extra-1.png"; DestDir: "{app}\frontend\media\games\console_dos_eaf94312e0bd"; DestName: "extra-1.png"; Flags: onlyifdoesntexist
Source: "{#RootDir}\packaging\demo-media\orbit\provenance.json"; DestDir: "{app}\frontend\media\games\console_dos_eaf94312e0bd"; DestName: "provenance.json"; Flags: onlyifdoesntexist
Source: "{#RootDir}\packaging\demo-media\orbit\preview.mp4"; DestDir: "{app}\frontend\media\videos"; DestName: "console_dos_eaf94312e0bd.mp4"; Flags: onlyifdoesntexist
Source: "{#RootDir}\packaging\downloads\Diamond Rain.zip"; DestDir: "{app}\console-roms\dos"; DestName: "Diamond Rain.zip"; Flags: onlyifdoesntexist
Source: "{#RootDir}\packaging\demo-media\rain\cover.png"; DestDir: "{app}\frontend\media\games\console_dos_9380f31cdc78"; DestName: "cover.png"; Flags: onlyifdoesntexist
Source: "{#RootDir}\packaging\demo-media\rain\screenshot.png"; DestDir: "{app}\frontend\media\games\console_dos_9380f31cdc78"; DestName: "screenshot.png"; Flags: onlyifdoesntexist
Source: "{#RootDir}\packaging\demo-media\rain\title.png"; DestDir: "{app}\frontend\media\games\console_dos_9380f31cdc78"; DestName: "title.png"; Flags: onlyifdoesntexist
Source: "{#RootDir}\packaging\demo-media\rain\extra-1.png"; DestDir: "{app}\frontend\media\games\console_dos_9380f31cdc78"; DestName: "extra-1.png"; Flags: onlyifdoesntexist
Source: "{#RootDir}\packaging\demo-media\rain\provenance.json"; DestDir: "{app}\frontend\media\games\console_dos_9380f31cdc78"; DestName: "provenance.json"; Flags: onlyifdoesntexist
Source: "{#RootDir}\packaging\demo-media\rain\preview.mp4"; DestDir: "{app}\frontend\media\videos"; DestName: "console_dos_9380f31cdc78.mp4"; Flags: onlyifdoesntexist
Source: "{#RootDir}\frontend\dos-games.json"; DestDir: "{app}\frontend"; DestName: "dos-games.json"; Flags: ignoreversion
Source: "{#RootDir}\frontend\assets\luxgraph-dos.png"; DestDir: "{app}\frontend\assets"; DestName: "luxgraph-dos.png"; Flags: ignoreversion
Source: "{#RootDir}\emulators\RetroArch-Win64\cores\dosbox_pure_libretro.dll"; DestDir: "{app}\emulators\RetroArch-Win64\cores"; DestName: "dosbox_pure_libretro.dll"; Flags: ignoreversion
Source: "{#RootDir}\emulators\RetroArch-Win64\info\dosbox_pure_libretro.info"; DestDir: "{app}\emulators\RetroArch-Win64\info"; DestName: "dosbox_pure_libretro.info"; Flags: ignoreversion
Source: "{#RootDir}\packaging\dos\arcade.asm"; DestDir: "{app}\Source\Games\DOS"; DestName: "arcade.asm"; Flags: ignoreversion
Source: "{#RootDir}\packaging\dos\LICENSE.txt"; DestDir: "{app}\Source\Games\DOS"; DestName: "LICENSE.txt"; Flags: ignoreversion
Source: "{#RootDir}\packaging\dos\COPYING.txt"; DestDir: "{app}\Licenses\DOSBox-Pure"; DestName: "COPYING.txt"; Flags: ignoreversion
Source: "{#RootDir}\packaging\dos\source.zip"; DestDir: "{app}\Source\Cores"; DestName: "dosbox-pure-source.zip"; Flags: ignoreversion
Source: "{#RootDir}\frontend\ArcadeDesk.exe"; DestDir: "{app}\frontend"; Flags: ignoreversion
Source: "{#RootDir}\frontend\ArcadeDesk.dll"; DestDir: "{app}\frontend"; Flags: ignoreversion
Source: "{#RootDir}\frontend\ArcadeDesk.runtimeconfig.json"; DestDir: "{app}\frontend"; Flags: ignoreversion
Source: "{#RootDir}\frontend\update-source.json"; DestDir: "{app}\frontend"; Flags: onlyifdoesntexist
Source: "{#RootDir}\frontend\*.cs"; DestDir: "{app}\Source\Frontend"; Flags: ignoreversion
Source: "{#RootDir}\frontend\Build-Modern.ps1"; DestDir: "{app}\Source\Frontend"; Flags: ignoreversion
Source: "{#RootDir}\frontend\NOVITA-2.1.txt"; DestDir: "{app}"; Flags: ignoreversion

Source: "{#RootDir}\frontend\ArcadeNeon.ico"; DestDir: "{app}\Source\Frontend"; Flags: ignoreversion

[Tasks]
Name: "desktopicon"; Description: "Crea o aggiorna il collegamento sul desktop"; Flags: unchecked

[Icons]
Name: "{userprograms}\Luxgraph Retrogaming\Luxgraph Retrogaming"; Filename: "{app}\frontend\ArcadeDesk.exe"; WorkingDir: "{app}"; IconFilename: "{app}\frontend\ArcadeDesk.exe"; Check: MatchesRegisteredDirectory
Name: "{userdesktop}\Luxgraph Retrogaming"; Filename: "{app}\frontend\ArcadeDesk.exe"; WorkingDir: "{app}"; IconFilename: "{app}\frontend\ArcadeDesk.exe"; Tasks: desktopicon

[Registry]
Root: HKCU; Subkey: "Software\Microsoft\Windows\CurrentVersion\Uninstall\{{70A16E5D-C7EC-4738-A944-11953F23E9D6}_is1"; ValueType: string; ValueName: "DisplayVersion"; ValueData: "{#AppRelease}"; Flags: dontcreatekey; Check: MatchesRegisteredDirectory

[Run]
Filename: "{app}\frontend\ArcadeDesk.exe"; Parameters: "--refresh-consoles"; StatusMsg: "Aggiornamento della libreria..."; Flags: waituntilterminated runhidden
Filename: "{app}\frontend\ArcadeDesk.exe"; Description: "Avvia Luxgraph Retrogaming"; Flags: nowait postinstall skipifsilent

[Code]
function ValidInstallation: Boolean;
var MS, LS: Cardinal;
begin
  Result := FileExists(ExpandConstant('{app}\frontend\package.json')) and
            FileExists(ExpandConstant('{app}\runtime\dotnet.exe')) and
            FileExists(ExpandConstant('{app}\emulators\PCSX2\pcsx2-qt.exe')) and
            GetVersionNumbers(ExpandConstant('{app}\frontend\ArcadeDesk.exe'), MS, LS);
  if Result then Result := (MS >= $00020000) and (MS <= $00020002) and ((MS <> $00020002) or (LS <= $00060000));
end;

function MatchesRegisteredDirectory: Boolean;
var Installed: String;
begin
  Result := RegQueryStringValue(HKCU,
    'Software\Microsoft\Windows\CurrentVersion\Uninstall\{70A16E5D-C7EC-4738-A944-11953F23E9D6}_is1',
    'InstallLocation', Installed) and
    (CompareText(RemoveBackslash(Installed), RemoveBackslash(ExpandConstant('{app}'))) = 0);
end;

function NextButtonClick(CurPageID: Integer): Boolean;
begin
  Result := True;
  if CurPageID = wpSelectDir then
    if not ValidInstallation then begin
      MsgBox('Seleziona la cartella di Luxgraph installata con il setup 2.0 o successivo. Per una nuova installazione usa il setup completo. La raccolta originale non viene aggiornata da questo pacchetto.', mbError, MB_OK);
      Result := False;
    end;
end;

function PrepareToInstall(var NeedsRestart: Boolean): String;
begin
  Result := '';
  if not ValidInstallation then
    Result := 'Serve una installazione completa di Luxgraph 2.0 o successiva. Usa il setup completo per una nuova installazione.';
end;
