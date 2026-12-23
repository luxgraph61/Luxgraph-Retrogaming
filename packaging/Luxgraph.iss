#ifndef StageDir
 #error "Passare /DStageDir con la cartella preparata da Build-Package.ps1"
#endif
#ifndef AppRelease
 #define AppRelease "2.1.1"
#endif
[Setup]
AppId={{70A16E5D-C7EC-4738-A944-11953F23E9D6}
AppName=Luxgraph Retrogaming
AppVersion={#AppRelease}
AppPublisher=Luxgraph
DefaultDirName={localappdata}\Programs\Luxgraph Retrogaming
DefaultGroupName=Luxgraph Retrogaming
DisableProgramGroupPage=yes
PrivilegesRequired=lowest
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
MinVersion=10.0.19041
OutputDir=C:\mame\distribuzione
OutputBaseFilename=Luxgraph-Retrogaming-Setup-{#AppRelease}
Compression=lzma2/normal
SolidCompression=yes
DiskSpanning=no
WizardStyle=modern
DisableWelcomePage=no
SetupIconFile=..\frontend\ArcadeNeon.ico
WizardImageFile=NeonWizard.bmp
WizardSmallImageFile=NeonSmall.bmp
ChangesAssociations=yes
WizardSizePercent=110
SetupLogging=yes
UninstallDisplayIcon={app}\frontend\ArcadeDesk.exe
InfoBeforeFile=LEGGIMI.txt
CloseApplications=yes
RestartApplications=no
Uninstallable=yes

[Languages]
Name: "italian"; MessagesFile: "compiler:Languages\Italian.isl"

[Tasks]
Name: "desktopicon"; Description: "Crea un collegamento sul desktop"; GroupDescription: "Collegamenti:"; Flags: checkedonce

[Files]
Source: "{#StageDir}\*"; DestDir: "{app}"; Excludes: "frontend\media\games\*,frontend\media\videos\*,frontend\catalog.json,frontend\preferences.json,frontend\console-games.json,frontend\console-homebrew-sources.json,frontend\video-sources.json,frontend\arcade-links.json,console-roms\*,emulators\PCSX2\inis\*,emulators\Dolphin-x64\User\Config\*,emulators\Supermodel\Config\Supermodel.ini,frontend\retroarch.cfg,frontend\computer-core-options.cfg,frontend\retroarch-core-options.cfg,frontend\flycast-arcade.opt"; Flags: ignoreversion recursesubdirs createallsubdirs
Source: "{#StageDir}\frontend\catalog.json"; DestDir: "{app}\frontend"; Flags: onlyifdoesntexist uninsneveruninstall
Source: "{#StageDir}\frontend\preferences.json"; DestDir: "{app}\frontend"; Flags: onlyifdoesntexist uninsneveruninstall
Source: "{#StageDir}\frontend\console-games.json"; DestDir: "{app}\frontend"; Flags: onlyifdoesntexist uninsneveruninstall
Source: "{#StageDir}\frontend\console-homebrew-sources.json"; DestDir: "{app}\frontend"; Flags: onlyifdoesntexist uninsneveruninstall
Source: "{#StageDir}\frontend\video-sources.json"; DestDir: "{app}\frontend"; Flags: onlyifdoesntexist uninsneveruninstall
Source: "{#StageDir}\frontend\media\games\*"; DestDir: "{app}\frontend\media\games"; Flags: onlyifdoesntexist uninsneveruninstall recursesubdirs
Source: "{#StageDir}\frontend\media\videos\*"; DestDir: "{app}\frontend\media\videos"; Flags: onlyifdoesntexist uninsneveruninstall recursesubdirs
Source: "{#StageDir}\frontend\arcade-links.json"; DestDir: "{app}\frontend"; Flags: onlyifdoesntexist uninsneveruninstall
Source: "{#StageDir}\frontend\retroarch.cfg"; DestDir: "{app}\frontend"; Flags: onlyifdoesntexist uninsneveruninstall
Source: "{#StageDir}\frontend\computer-core-options.cfg"; DestDir: "{app}\frontend"; Flags: onlyifdoesntexist uninsneveruninstall
Source: "{#StageDir}\frontend\retroarch-core-options.cfg"; DestDir: "{app}\frontend"; Flags: onlyifdoesntexist uninsneveruninstall
Source: "{#StageDir}\frontend\flycast-arcade.opt"; DestDir: "{app}\frontend"; Flags: onlyifdoesntexist uninsneveruninstall
Source: "{#StageDir}\console-roms\*"; DestDir: "{app}\console-roms"; Flags: onlyifdoesntexist uninsneveruninstall recursesubdirs
Source: "{#StageDir}\emulators\PCSX2\inis\*"; DestDir: "{app}\emulators\PCSX2\inis"; Flags: onlyifdoesntexist uninsneveruninstall
Source: "{#StageDir}\emulators\Dolphin-x64\User\Config\*"; DestDir: "{app}\emulators\Dolphin-x64\User\Config"; Flags: onlyifdoesntexist uninsneveruninstall
Source: "{#StageDir}\emulators\Supermodel\Config\Supermodel.ini"; DestDir: "{app}\emulators\Supermodel\Config"; Flags: onlyifdoesntexist uninsneveruninstall

[Icons]
Name: "{group}\Luxgraph Retrogaming"; Filename: "{app}\frontend\ArcadeDesk.exe"; WorkingDir: "{app}"; IconFilename: "{app}\frontend\ArcadeDesk.exe"; IconIndex: 0
Name: "{userdesktop}\Luxgraph Retrogaming"; Filename: "{app}\frontend\ArcadeDesk.exe"; WorkingDir: "{app}"; IconFilename: "{app}\frontend\ArcadeDesk.exe"; IconIndex: 0; Tasks: desktopicon
Name: "{group}\Istruzioni"; Filename: "{app}\LEGGIMI.txt"

[Run]
Filename: "{app}\prerequisites\vc_redist.x64.exe"; Parameters: "/install /quiet /norestart"; Verb: "runas"; StatusMsg: "Installazione delle librerie Microsoft Visual C++..."; Flags: shellexec waituntilterminated; Check: NeedsVisualCpp
Filename: "{app}\frontend\ArcadeDesk.exe"; Parameters: "--refresh-consoles"; StatusMsg: "Preparazione dei percorsi e della libreria..."; Flags: waituntilterminated runhidden
Filename: "{app}\frontend\ArcadeDesk.exe"; Description: "Avvia Luxgraph Retrogaming"; Flags: nowait postinstall skipifsilent

[Code]
function NeedsVisualCpp: Boolean;
var Installed, Major, Minor: Cardinal;
begin
  Result := not (RegQueryDWordValue(HKLM64,
    'SOFTWARE\Microsoft\VisualStudio\14.0\VC\Runtimes\x64', 'Installed', Installed) and (Installed = 1) and
    RegQueryDWordValue(HKLM64, 'SOFTWARE\Microsoft\VisualStudio\14.0\VC\Runtimes\x64', 'Major', Major) and
    RegQueryDWordValue(HKLM64, 'SOFTWARE\Microsoft\VisualStudio\14.0\VC\Runtimes\x64', 'Minor', Minor) and
    ((Major > 14) or ((Major = 14) and (Minor >= 44))));
end;

function NextButtonClick(CurPageID: Integer): Boolean;
begin
  Result := True;
  if CurPageID = wpSelectDir then
    if FileExists(ExpandConstant('{app}\frontend\ArcadeDesk.dll')) and
       not FileExists(ExpandConstant('{app}\frontend\package.json')) then begin
      MsgBox('Questa cartella contiene una raccolta Luxgraph esistente. Scegli una cartella nuova per conservare la raccolta originale.', mbError, MB_OK);
      Result := False;
    end;
end;

function PrepareToInstall(var NeedsRestart: Boolean): String;
begin
  Result := '';
  if FileExists(ExpandConstant('{app}\frontend\ArcadeDesk.dll')) and
     not FileExists(ExpandConstant('{app}\frontend\package.json')) then
    Result := 'La cartella contiene una raccolta Luxgraph esistente. Seleziona una nuova cartella.';
end;
