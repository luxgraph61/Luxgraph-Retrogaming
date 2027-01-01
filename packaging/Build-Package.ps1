param([string]$Version='2.3.0',[string]$Root=(Split-Path $PSScriptRoot -Parent))
$ErrorActionPreference='Stop'
$ProgressPreference='SilentlyContinue'
$root=[IO.Path]::GetFullPath($Root)
$work=$PSScriptRoot
$stage=Join-Path $work ('stage-'+(Get-Date -Format 'yyyyMMdd-HHmmss'))
$out=Join-Path $root 'distribuzione'
$downloads=Join-Path $work 'downloads'
[void][IO.Directory]::CreateDirectory($stage)
function Put([string]$source,[string]$relative){
 $target=Join-Path $stage $relative
 [void][IO.Directory]::CreateDirectory([IO.Path]::GetDirectoryName($target))
 Copy-Item -LiteralPath $source -Destination $target -Force
}
function Tree([string]$relative,[string]$source){
 if(-not(Test-Path -LiteralPath $source)){throw "Cartella necessaria assente: $source"}
 $base=(Resolve-Path -LiteralPath $source).Path.TrimEnd('\')
 foreach($file in Get-ChildItem -LiteralPath $base -Recurse -File){
  if(($file.Attributes -band [IO.FileAttributes]::ReparsePoint) -ne 0){throw "Collegamento inatteso: $($file.FullName)"}
  Put $file.FullName (Join-Path $relative $file.FullName.Substring($base.Length+1))
 }
}
function Text([string]$relative,[string]$value){
 $target=Join-Path $stage $relative
 [void][IO.Directory]::CreateDirectory([IO.Path]::GetDirectoryName($target))
 [IO.File]::WriteAllText($target,$value,[Text.UTF8Encoding]::new($false))
}
function Json([string]$relative,$value){Text $relative ($value | ConvertTo-Json -Depth 15)}

foreach($name in @('ArcadeDesk.exe','ArcadeDesk.dll','ArcadeDesk.runtimeconfig.json','rankings.json','update-source.json','console-emulator-sources.json','retroarch.cfg','retroarch-core-options.cfg','console-xinput.cfg','console-3d.cfg','analog-console-input.cfg','computer-input.cfg','dos-video.cfg','dos-crt.cfg','dos-crt.slang','dos-crt-full.slangp','dos-crt-17.slangp','gp2-input.cfg','dreamcast-input.cfg','computer-core-options.cfg','amiga-input.cfg','c64-input.cfg','spectrum-input.cfg','arcade-input.cfg','flycast-arcade.cfg','flycast-arcade.opt','console-recording.cfg','console-recording-display.cfg','console-recording-snes.cfg')){Put (Join-Path $root ('frontend\'+$name)) ('frontend\'+$name)}
foreach($name in @('luxgraph-room-photo-v1.png','luxgraph-hardware-photo-v1.png','luxgraph-spectrum-photo-v1.png','GRAFICA-FOTOGRAFICA.txt','GRAFICA-SPECTRUM.txt')){Put (Join-Path $root ('frontend\assets\'+$name)) ('frontend\assets\'+$name)}
Put (Join-Path $root 'frontend\data\arcade-catalog.json') 'frontend\data\arcade-catalog.json'
foreach($name in @('game-details.json','edicola-c64-series.json')){Put (Join-Path $root ('frontend\data\'+$name)) ('frontend\data\'+$name)}
Put (Join-Path $root 'frontend\LIBRERIA-MEDIA-E-NASTRI-C64.txt') 'frontend\LIBRERIA-MEDIA-E-NASTRI-C64.txt'
Put (Join-Path $root 'frontend\SPECTRUM.txt') 'frontend\SPECTRUM.txt'
Put (Join-Path $root 'frontend\NOVITA-2.1.txt') 'NOVITA-2.1.txt'
Put (Join-Path $root 'folders\Genre.ini') 'folders\Genre.ini'
Put (Join-Path $root 'mame.exe') 'mame.exe'
# MAME's current engine is sufficient for new imports; obsolete tools and debug
# symbols do not form part of this clean distribution.
Tree 'bgfx' (Join-Path $root 'bgfx')
Tree 'language' (Join-Path $root 'language')
foreach($file in Get-ChildItem (Join-Path $root 'frontend') -Filter '*.cs' -File){Put $file.FullName ('Source\Frontend\'+$file.Name)}
Put (Join-Path $root 'frontend\ArcadeNeon.ico') 'Source\Frontend\ArcadeNeon.ico'
Put (Join-Path $root 'frontend\Build-Modern.ps1') 'Source\Frontend\Build-Modern.ps1'
& (Join-Path $root 'frontend\Build-Modern.ps1') -OutputDirectory (Join-Path $stage 'frontend')
Remove-Item -LiteralPath (Join-Path $stage 'frontend\modern-build.rsp')

$ra=Join-Path $root 'emulators\RetroArch-Win64'
foreach($file in Get-ChildItem -LiteralPath $ra -File | Where-Object {$_.Extension -eq '.dll' -or $_.Name -in @('retroarch.exe','qt.conf')}){Put $file.FullName ('emulators\RetroArch-Win64\'+$file.Name)}
$profiles=Get-Content (Join-Path $root 'frontend\ConsoleLibrary.cs') | Where-Object {$_ -match '^  new ConsoleProfile'}
$cores=@($profiles | ForEach-Object {if($_ -match 'Core="([^"]+)"'){$matches[1]}} | Sort-Object -Unique)
foreach($name in $cores){Put (Join-Path $ra ('cores\'+$name)) ('emulators\RetroArch-Win64\cores\'+$name);$info=$name.Replace('.dll','.info');if(Test-Path (Join-Path $ra ('info\'+$info))){Put (Join-Path $ra ('info\'+$info)) ('emulators\RetroArch-Win64\info\'+$info)}}
foreach($name in @('ozone','pkg')){Tree ('emulators\RetroArch-Win64\assets\'+$name) (Join-Path $ra ('assets\'+$name))}
Put (Join-Path $ra 'assets\COPYING') 'Licenses\RetroArch-assets-COPYING.txt'
Tree 'emulators\RetroArch-Win64\platforms' (Join-Path $ra 'platforms')

$ps2=Join-Path $root 'emulators\PCSX2'
foreach($file in Get-ChildItem -LiteralPath $ps2 -File | Where-Object {$_.Extension -eq '.dll' -or $_.Name -in @('pcsx2-qt.exe','qt.conf','portable.ini')}){Put $file.FullName ('emulators\PCSX2\'+$file.Name)}
foreach($name in @('QtPlugins','resources','D3D12')){Tree ('emulators\PCSX2\'+$name) (Join-Path $ps2 $name)}
Tree 'Licenses\PCSX2' (Join-Path $ps2 'docs')
$old=[IO.File]::ReadAllText((Join-Path $ps2 'inis\PCSX2.ini'))
$ini="[UI]`r`nLanguage = it_IT`r`nSetupWizardIncomplete = false`r`nConfirmShutdown = false`r`nPauseOnFocusLoss = false`r`nHideMouseCursor = false`r`n`r`n[Folders]`r`nBios = bios`r`nMemoryCards = memcards`r`nSavestates = sstates`r`nSnapshots = snaps`r`n`r`n[Filenames]`r`nBIOS = `r`n"
foreach($section in @('Pad1','Hotkeys')){$match=[regex]::Match($old,'(?ms)^\['+[regex]::Escape($section)+'\]\s*\r?\n.*?(?=^\[|\z)');if($match.Success){$ini+="`r`n"+$match.Value}}
$ini+="`r`n[InputSources]`r`nXInput = true`r`nSDL = false`r`nDInput = false`r`n"
Text 'emulators\PCSX2\inis\PCSX2.ini' $ini

$gc=Join-Path $root 'emulators\Dolphin-x64'
foreach($file in Get-ChildItem -LiteralPath $gc -File | Where-Object {$_.Extension -eq '.dll' -or $_.Name -in @('Dolphin.exe','qt.conf','portable.txt','COPYING','build_info.txt')}){Put $file.FullName ('emulators\Dolphin-x64\'+$file.Name)}
foreach($name in @('QtPlugins','Sys','Languages','Licenses')){Tree ('emulators\Dolphin-x64\'+$name) (Join-Path $gc $name)}
foreach($name in @('GCPadNew.ini','Hotkeys.ini')){Put (Join-Path $gc ('User\Config\'+$name)) ('emulators\Dolphin-x64\User\Config\'+$name)}
Text 'emulators\Dolphin-x64\User\Config\Dolphin.ini' "[Interface]`r`nConfirmStop = False`r`n[Core]`r`nSIDevice0 = 6`r`n[Display]`r`nFullscreen = True`r`n"

$sm=Join-Path $root 'emulators\Supermodel'
foreach($name in @('supermodel.exe','wnaspi32.dll','LICENSE.txt','README.txt','CHANGES.txt')){Put (Join-Path $sm $name) ('emulators\Supermodel\'+$name)}
Tree 'emulators\Supermodel\Config' (Join-Path $sm 'Config')
Tree 'emulators\Supermodel\Assets' (Join-Path $sm 'Assets')

$vlc=Join-Path $env:ProgramFiles 'VideoLAN\VLC'
foreach($name in @('libvlc.dll','libvlccore.dll')){Put (Join-Path $vlc $name) ('emulators\vlc\'+$name)}
Tree 'emulators\vlc\plugins' (Join-Path $vlc 'plugins')
Put (Join-Path $vlc 'COPYING.txt') 'Licenses\VLC-COPYING.txt'
Put (Join-Path $vlc 'AUTHORS.txt') 'Licenses\VLC-AUTHORS.txt'
$media=Get-Content (Join-Path $root 'frontend\media-tools.json') -Raw | ConvertFrom-Json
Put $media.FFmpeg 'emulators\ffmpeg\ffmpeg.exe'
$ffRoot=[IO.Path]::GetDirectoryName([IO.Path]::GetDirectoryName($media.FFmpeg))
Put (Join-Path $ffRoot 'LICENSE') 'Licenses\FFmpeg-LICENSE.txt'
Put (Join-Path $ffRoot 'README.txt') 'Licenses\FFmpeg-README.txt'
Json 'frontend\media-tools.json' @{FFmpeg='emulators/ffmpeg/ffmpeg.exe'}

[IO.Compression.ZipFile]::ExtractToDirectory((Join-Path $downloads 'dotnet-runtime.zip'),(Join-Path $stage 'runtime'),$true)
[IO.Compression.ZipFile]::ExtractToDirectory((Join-Path $downloads 'windowsdesktop-runtime.zip'),(Join-Path $stage 'runtime'),$true)

Put (Join-Path $root 'frontend\dos-games.json') 'frontend\dos-games.json'
Put (Join-Path $root 'frontend\assets\luxgraph-dos.png') 'frontend\assets\luxgraph-dos.png'
Put (Join-Path $root 'packaging\dos\arcade.asm') 'Source\Games\DOS\arcade.asm'
Put (Join-Path $root 'packaging\dos\LICENSE.txt') 'Source\Games\DOS\LICENSE.txt'
Put (Join-Path $root 'packaging\dos\COPYING.txt') 'Licenses\DOSBox-Pure\COPYING.txt'
Put (Join-Path $root 'packaging\dos\source.zip') 'Source\Cores\dosbox-pure-source.zip'
$games=@(
 @{File='console-roms/megadrive/Miniplanets Remix.bin';Title='Miniplanets Remix';Year='2022';Maker='Javier Degirolmo (Sik)';Players=1;Genre='Platform';Description='Esplora piccoli pianeti tridimensionali e salva i figli di Qisha. Gioco di Javier Degirolmo (Sik), versione REMIX REV04.';Source='https://github.com/sikthehedgehog/miniplanets';License='Zlib, copyright Javier Degirolmo. Licenza originale in Licenses.'},
 @{File='console-roms/megadrive/Project MD.bin';Title='Project MD';Year='2012';Maker='Javier Degirolmo (Sik)';Players=1;Genre='Platform / azione';Description='Un platform di azione per Mega Drive, di Javier Degirolmo (Sik). Versione del 29 aprile 2012.';Source='https://github.com/sikthehedgehog/projectmd';License='GPLv3. Licenza e sorgente completo del repository inclusi.'},
 @{File='console-roms/c64/Snake64.prg';Title='Snake64';Year='2025';Maker='David R. Van Wagner';Players=1;Genre='Azione / Snake';Description='Snake per Commodore 64 di David R. Van Wagner (2025), scritto in BASIC. Raccogli il cibo e fai crescere il serpente, evitando gli ostacoli e il tuo corpo.';Source='https://github.com/davervw/c-snake';License='MIT, copyright 2025 David R. Van Wagner. Licenza e sorgente BASIC inclusi.'}
)
$games+=@(Get-Content (Join-Path $work 'spectrum-games.json') -Raw | ConvertFrom-Json)
$examples=@()
$games+=@(Get-Content (Join-Path $root 'frontend/dos-games.json') -Raw | ConvertFrom-Json)
foreach($game in $games){
 Put (Join-Path $downloads ([IO.Path]::GetFileName($game.File))) $game.File
 if(-not $game.Instructions){$game.Instructions=if($game.Title -eq 'Snake64'){'Il gioco parte automaticamente. Usa il joystick sulla porta 2 oppure Z per girare a sinistra e / per girare a destra rispetto alla testa. Invio o Fire alterna pausa e ripresa. Blocc Scorr disattiva il focus; poi F11 apre il menu e F10 esce.'}else{'Invio o Start avvia. Frecce o levetta per muoversi; Z/X/A/S per le azioni. F1 apre il menu RetroArch, Esc o Select + Start torna alla dashboard.'}}
 $system=$game.File.Split('/')[1]
 $slug=switch($game.Title){'Orbit Gate'{'orbit'} 'Diamond Rain'{'rain'} 'Miniplanets Remix'{'miniplanets'} 'Project MD'{'projectmd'} 'Snake64'{'snake64'} 'Glulander'{'glulander'} 'Escape from Cnossus'{'cnossus'}}
 $hash=[Security.Cryptography.SHA256]::Create()
 try{$digest=$hash.ComputeHash([Text.Encoding]::UTF8.GetBytes($game.File.ToLowerInvariant()));$id='console_'+$system+'_'+([BitConverter]::ToString($digest).Replace('-','').Substring(0,12).ToLowerInvariant())}finally{$hash.Dispose()}
 $assetFolder=Join-Path $work ('demo-media\'+$slug)
 foreach($name in @('cover.png','screenshot.png','title.png','extra-1.png','provenance.json')){Put (Join-Path $assetFolder $name) ('frontend\media\games\'+$id+'\'+$name)}
 Put (Join-Path $assetFolder 'preview.mp4') ('frontend\media\videos\'+$id+'.mp4')
 $examples+=@{File=$game.File;Title=$game.Title;Id=$id;MediaFolder=('frontend/media/games/'+$id);Video=('frontend/media/videos/'+$id+'.mp4')}
}
foreach($name in @('Glulander-LICENSE.txt','Cnossus-LICENSE.txt')){Put (Join-Path $downloads $name) ('Licenses\Games\'+$name)}
foreach($name in @('glulander-51a8b30.tar.gz','build-glulander.sh','glulander-no-screen-rom.patch','cnossus-source.zip','build-escape-from-cnossus.sh','escape-from-cnossus-forward-declaration.patch')){Put (Join-Path $downloads $name) ('Source\Games\'+$name)}
Put (Join-Path $downloads 'fuse-source.zip') 'Source\Cores\fuse-source.zip'
Put (Join-Path $downloads 'Snake64-LICENSE.txt') 'Licenses\Games\Snake64-LICENSE.txt'
Put (Join-Path $downloads 'Snake64-source.bas') 'Source\Games\Snake64-source.bas'
Put (Join-Path $downloads 'Snake64-README.md') 'Source\Games\Snake64-README.md'
Put (Join-Path $downloads 'snake64-provenance.json') 'Source\Games\snake64-provenance.json'
Json 'frontend\bundled-games.json' $games
Put (Join-Path $downloads 'Miniplanets-LICENSE.txt') 'Licenses\Games\Miniplanets-LICENSE.txt'
Put (Join-Path $downloads 'ProjectMD-LICENSE.txt') 'Licenses\Games\ProjectMD-LICENSE.txt'
Put (Join-Path $downloads 'projectmd-source.zip') 'Source\Games\projectmd-source.zip'
Json 'frontend\console-games.json' $games
Json 'frontend\console-homebrew-sources.json' @($games | ForEach-Object {@{File=$_.File;Title=$_.Title;System=$_.File.Split('/')[1];Source=$_.Source;License=$_.License;Sha256=(Get-FileHash (Join-Path $stage $_.File) -Algorithm SHA256).Hash}})
Text 'frontend\catalog.json' '[]'
Text 'frontend\video-sources.json' '{}'
Text 'frontend\arcade-links.json' '{}'
Json 'frontend\preferences.json' @{Favorites=@();Provider='winhybrid';Coin=9;Start=10;Engines=@{};Profiles=@{};Fullscreen=$true;Collection='Tutti i giochi';Genre='Tutti i generi';Sort='Titolo A-Z';HideVariants=$true;AutoVideo=$true;AmigaFirmwareNoticeShown=$false;System='Tutti i sistemi';CoverView=$true}
Text 'Avvia Luxgraph Retrogaming.cmd' "@echo off`r`ncd /d `"%~dp0`"`r`nstart `"`" `"%~dp0frontend\ArcadeDesk.exe`"`r`n"

# The clean installer contains only free software resources. Empty system folders
# are created by the application; proprietary firmware is never copied.
$pathFiles=@()
foreach($file in Get-ChildItem -LiteralPath $stage -File -Recurse | Where-Object {$_.Extension -in @('.cfg','.ini','.opt')}){
 $text=[IO.File]::ReadAllText($file.FullName)
 $updated=$text.Replace('C:/mame','@LUXGRAPH_ROOT@').Replace('C:\mame','@LUXGRAPH_ROOT@')
 if($updated -ne $text){[IO.File]::WriteAllText($file.FullName,$updated,[Text.UTF8Encoding]::new($false));$pathFiles+=$file.FullName.Substring($stage.Length+1).Replace('\','/')}
}
Json 'frontend\package.json' @{Version=$Version;PathFiles=$pathFiles;Examples=$examples}
foreach($name in @('LEGGIMI.txt','LICENZE-E-SORGENTI.txt')){Put (Join-Path $work $name) $name}
Tree 'Licenses\Components' (Join-Path $downloads 'licenses')
Put (Join-Path $downloads 'vc_redist.x64.exe') 'prerequisites\vc_redist.x64.exe'
Text 'frontend\package-build.json' (@{Built=(Get-Date -Format o);Cores=$cores;Version=$Version;Games=@($games.Title);Examples=$examples} | ConvertTo-Json -Depth 5)
[IO.File]::WriteAllText((Join-Path $work 'stage-path.txt'),$stage)
$manifest=@(Get-ChildItem -LiteralPath $stage -File -Recurse | ForEach-Object {[pscustomobject]@{File=$_.FullName.Substring($stage.Length+1);Bytes=$_.Length;SHA256=(Get-FileHash $_.FullName -Algorithm SHA256).Hash}})
$manifest | ConvertTo-Json -Depth 4 | Set-Content (Join-Path $out ('manifest-installazione-'+$Version+'.json')) -Encoding utf8
'STAGE: '+$stage
'FILES: '+$manifest.Count
'SIZE MB: '+[Math]::Round((($manifest|Measure-Object Bytes -Sum).Sum/1MB),1)
