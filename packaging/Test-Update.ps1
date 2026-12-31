$ErrorActionPreference='Stop'
$workspace='C:\mame';$version='2.2.4'
$testRoot=Join-Path $workspace ('packaging\Aggiornamento prova '+(Get-Date -Format 'yyyyMMdd-HHmmss'))
if(-not [IO.Path]::GetFullPath($testRoot).StartsWith('C:\mame\packaging\Aggiornamento prova ',[StringComparison]::OrdinalIgnoreCase)){throw 'Percorso di prova non valido'}
$logs=Join-Path $workspace 'packaging\tests-update-2.2.4';[IO.Directory]::CreateDirectory($logs)|Out-Null
$key='HKCU:\Software\Microsoft\Windows\CurrentVersion\Uninstall\{70A16E5D-C7EC-4738-A944-11953F23E9D6}_is1'
if(Test-Path -LiteralPath $key){throw 'Esiste già una installazione registrata: prova interrotta per conservarla.'}
function Run([string]$exe,[string[]]$arguments){$info=[Diagnostics.ProcessStartInfo]::new($exe);$info.UseShellExecute=$false;$info.CreateNoWindow=$true;$info.WorkingDirectory=[IO.Path]::GetDirectoryName($exe);foreach($arg in $arguments){$info.ArgumentList.Add($arg)};$p=[Diagnostics.Process]::Start($info);if(-not $p.WaitForExit(300000)){$p.Kill();throw 'Tempo di prova scaduto'};return $p.ExitCode}
$report=[ordered]@{Version=$version;TestRoot=$testRoot}
try{
 $report.Base20Install=Run (Join-Path $workspace 'distribuzione\Luxgraph-Retrogaming-Setup-2.0.0.exe') @('/VERYSILENT','/SUPPRESSMSGBOXES','/NORESTART','/SP-',('/DIR='+$testRoot),'/TASKS=',('/LOG='+(Join-Path $logs 'base.log')))
 if($report.Base20Install -ne 0){throw 'Installazione base 2.0 non riuscita'}
 $app=Join-Path $testRoot 'frontend\ArcadeDesk.exe';$ini=Join-Path $testRoot 'emulators\PCSX2\inis\PCSX2.ini'
 $report.BaseVersion=(Get-Item -LiteralPath $app).VersionInfo.FileVersion
 $report.BaseMissingXInputSection=([IO.File]::ReadAllText($ini) -notmatch '\[InputSources\]')
 $sentinels=@('console-roms\c64\Gioco-personale.prg','emulators\PCSX2\bios\bios-personale.bin','emulators\PCSX2\memcards\memory-personale.ps2')
 foreach($relative in $sentinels){$file=Join-Path $testRoot $relative;[IO.Directory]::CreateDirectory([IO.Path]::GetDirectoryName($file))|Out-Null;[IO.File]::WriteAllText($file,'fixture-dati-personali')}
 $preferences=Join-Path $testRoot 'frontend\preferences.json';$prefs=Get-Content $preferences -Raw|ConvertFrom-Json;$prefs.CoverView=$false;$prefs.AutoVideo=$false;$prefs|ConvertTo-Json -Depth 10|Set-Content -LiteralPath $preferences -Encoding utf8
 $prefHash=(Get-FileHash $preferences -Algorithm SHA256).Hash;$uninstaller=Join-Path $testRoot 'unins000.exe';$uninstallHash=(Get-FileHash $uninstaller -Algorithm SHA256).Hash
 $report.PatchInstall=Run (Join-Path $workspace 'distribuzione\Luxgraph-Retrogaming-Aggiornamento-2.2.4.exe') @('/VERYSILENT','/SUPPRESSMSGBOXES','/NORESTART','/SP-',('/DIR='+$testRoot),('/LOG='+(Join-Path $logs 'patch.log')))
 if($report.PatchInstall -ne 0){throw 'Aggiornamento leggero non riuscito'}
 $report.ProgramVersion=(Get-Item -LiteralPath $app).VersionInfo.FileVersion
 $report.RegisteredVersion=(Get-ItemProperty -LiteralPath $key).DisplayVersion
 $report.PreferencesPreserved=((Get-FileHash $preferences -Algorithm SHA256).Hash -eq $prefHash)
 $report.UserDataPreserved=(@($sentinels|Where-Object {[IO.File]::ReadAllText((Join-Path $testRoot $_)) -ne 'fixture-dati-personali'}).Count -eq 0)
 $report.OriginalUninstallerPreserved=((Get-FileHash $uninstaller -Algorithm SHA256).Hash -eq $uninstallHash)
 $report.ControllerPrepare=Run $app @('--ps2-input-prepare')
 $report.ControllerFixed=([IO.File]::ReadAllText($ini) -match '(?ms)^\[InputSources\].*?XInput = true')
 $source=Get-Content (Join-Path $testRoot 'frontend\update-source.json') -Raw|ConvertFrom-Json;$report.UpdateSourceConfigured=($source.ManifestFileId -eq '1TL5MeKMC1gZJMuVxcNu1DsoscNXnqUji')
 $report.NewFeaturesTest=Run $app @('--features21-test')
 if(!(Test-Path (Join-Path $testRoot "frontend/dos-video.cfg"))){throw "Profilo DOS assente"}
 if($report.ProgramVersion -ne '2.2.4.0' -or $report.RegisteredVersion -ne '2.2.4' -or -not $report.PreferencesPreserved -or -not $report.UserDataPreserved -or -not $report.OriginalUninstallerPreserved -or $report.ControllerPrepare -ne 0 -or -not $report.ControllerFixed -or -not $report.UpdateSourceConfigured -or $report.NewFeaturesTest -ne 0){throw 'Verifica aggiornamento 2.0 -> 2.2.4 fallita'}
 $guard=Join-Path $logs 'Cartella non installata';[IO.Directory]::CreateDirectory($guard)|Out-Null
 $report.OriginalCollectionGuard=Run (Join-Path $workspace 'distribuzione\Luxgraph-Retrogaming-Aggiornamento-2.2.4.exe') @('/VERYSILENT','/SUPPRESSMSGBOXES','/NORESTART','/SP-',('/DIR='+$guard),('/LOG='+(Join-Path $logs 'guard.log')))
 if($report.OriginalCollectionGuard -ne 7){throw 'Protezione raccolta originale fallita'}
 $report.Uninstall=Run $uninstaller @('/VERYSILENT','/SUPPRESSMSGBOXES','/NORESTART')
 $report.UserDataAfterUninstall=(@($sentinels|Where-Object {-not(Test-Path -LiteralPath (Join-Path $testRoot $_))}).Count -eq 0)
 if($report.Uninstall -ne 0 -or -not $report.UserDataAfterUninstall -or (Test-Path -LiteralPath $app)){throw 'Disinstallazione base dopo aggiornamento non riuscita'}
 $report.Success=$true;$report|ConvertTo-Json -Depth 8
}finally{$report|ConvertTo-Json -Depth 8|Set-Content -LiteralPath (Join-Path $logs 'results.json') -Encoding utf8}
