param([string]$Version='2.1.0')
$ErrorActionPreference='Stop'
$workspace='C:\mame'
$setup=Join-Path $workspace ('distribuzione\Luxgraph-Retrogaming-Setup-'+$Version+'.exe')
$testRoot=Join-Path $workspace ('packaging\Installazione prova '+$Version+' con spazi '+(Get-Date -Format 'yyyyMMdd-HHmmss'))
$logRoot=Join-Path $workspace ('packaging\tests-'+$Version)
[void][IO.Directory]::CreateDirectory($logRoot)
$registry='HKCU:\Software\Microsoft\Windows\CurrentVersion\Uninstall\{70A16E5D-C7EC-4738-A944-11953F23E9D6}_is1'
if(Test-Path -LiteralPath $registry){throw 'Esiste una installazione registrata. Prova interrotta per conservarne la registrazione.'}
if(-not $testRoot.StartsWith('C:\mame\packaging\Installazione prova ',[StringComparison]::OrdinalIgnoreCase)){throw 'Destinazione di prova non valida'}
[IO.File]::WriteAllText((Join-Path $logRoot 'installation-path.txt'),$testRoot)
$report=[ordered]@{Version=$Version;TestRoot=$testRoot;SetupSHA256=(Get-FileHash -LiteralPath $setup -Algorithm SHA256).Hash}
function Run([string]$file,[string[]]$arguments,[int]$timeout=300000){
 $info=[Diagnostics.ProcessStartInfo]::new($file)
 $info.WorkingDirectory=[IO.Path]::GetDirectoryName($file)
 $info.UseShellExecute=$false
 $info.CreateNoWindow=$true
 foreach($arg in $arguments){$info.ArgumentList.Add($arg)}
 $process=[Diagnostics.Process]::Start($info)
 if(-not $process.WaitForExit($timeout)){$process.Kill();throw "Tempo scaduto: $file"}
 return $process.ExitCode
}
function Install([string]$log){Run $setup @('/VERYSILENT','/SUPPRESSMSGBOXES','/NORESTART','/SP-',('/DIR='+$testRoot),'/GROUP=Luxgraph Retrogaming - verifica 2.0','/TASKS=',('/LOG='+$log))}
try{
 $report.FreshInstallExit=Install (Join-Path $logRoot 'install.log')
 if($report.FreshInstallExit -ne 0){throw 'Installazione non riuscita'}
 $report.PackageTestExit=Run (Join-Path $testRoot 'frontend\ArcadeDesk.exe') @('--package-test')
 if($report.PackageTestExit -ne 0){throw 'Verifica del pacchetto non riuscita'}
 Copy-Item -LiteralPath (Join-Path $testRoot 'frontend\logs\package-checks.txt') -Destination (Join-Path $logRoot 'package-checks.txt')
 Copy-Item -LiteralPath (Join-Path $testRoot 'frontend\logs\package-dashboard.png') -Destination (Join-Path $logRoot 'package-dashboard.png')

 $report.LibraryViewTestExit=Run (Join-Path $testRoot 'frontend\ArcadeDesk.exe') @('--library-view-test')
 if($report.LibraryViewTestExit -ne 0){throw 'Selettore visualizzazione non riuscito'}
 Copy-Item -LiteralPath (Join-Path $testRoot 'frontend\logs\library-view-checks.txt') -Destination (Join-Path $logRoot 'library-view-checks.txt')

 $report.SpectrumTestExit=Run (Join-Path $testRoot 'frontend\ArcadeDesk.exe') @('--spectrum-test')
 if($report.SpectrumTestExit -ne 0){throw 'Verifica Spectrum nel setup non riuscita'}
 Copy-Item -LiteralPath (Join-Path $testRoot 'frontend\logs\spectrum-checks.txt') -Destination (Join-Path $logRoot 'spectrum-checks.txt')

 $report.Features21TestExit=Run (Join-Path $testRoot 'frontend\ArcadeDesk.exe') @('--features21-test')
 if($report.Features21TestExit -ne 0){throw 'Verifica nuove funzioni 2.1 non riuscita'}
 Copy-Item -LiteralPath (Join-Path $testRoot 'frontend\logs\features21-checks.txt') -Destination (Join-Path $logRoot 'features21-checks.txt')
 $source=Get-Content (Join-Path $testRoot 'frontend\update-source.json') -Raw | ConvertFrom-Json
 $report.UpdateSourcePresent=($source.ManifestFileId -eq '1TL5MeKMC1gZJMuVxcNu1DsoscNXnqUji')
 $pcsx=Get-Content (Join-Path $testRoot 'emulators\PCSX2\inis\PCSX2.ini') -Raw
 $report.Ps2XInputEnabled=($pcsx -match '(?ms)^\[InputSources\].*?XInput = true')
 if(-not $report.UpdateSourcePresent -or -not $report.Ps2XInputEnabled){throw 'Sorgente aggiornamenti o input PS2 non incluso'}
 # Simulate the data of a 1.1 installation. Upgrade must merge new bundled
 # metadata and initialize new path tokens even when the root stays the same.
 $settings=Get-Content (Join-Path $testRoot 'frontend\package.json') -Raw | ConvertFrom-Json
 $newExamples=@($settings.Examples | Where-Object {$_.File -like 'console-roms/spectrum/*'})
 $planet=$settings.Examples | Where-Object Title -eq 'Miniplanets Remix'
 $prefsPath=Join-Path $testRoot 'frontend\preferences.json'
 $prefs=Get-Content $prefsPath -Raw | ConvertFrom-Json
 $prefs.AutoVideo=$false;$prefs.CoverView=$false
 $prefs | ConvertTo-Json -Depth 10 | Set-Content -LiteralPath $prefsPath -Encoding utf8
 $prefHash=(Get-FileHash $prefsPath -Algorithm SHA256).Hash
 $metadataPath=Join-Path $testRoot 'frontend\console-games.json'
 $metadata=@(Get-Content $metadataPath -Raw | ConvertFrom-Json | Where-Object {$_.File -notlike 'console-roms/spectrum/*'})
 ($metadata | Where-Object Title -eq 'Project MD').Title='Project MD - scheda personale'
 $metadata | ConvertTo-Json -Depth 10 | Set-Content -LiteralPath $metadataPath -Encoding utf8
 foreach($example in $newExamples){$examplePath=[IO.Path]::GetFullPath((Join-Path $testRoot $example.File));if(-not $examplePath.StartsWith($testRoot+'\',[StringComparison]::OrdinalIgnoreCase)){throw 'Percorso esempio inatteso'};Remove-Item -LiteralPath $examplePath}
 [IO.File]::WriteAllText((Join-Path $testRoot 'frontend\data\package-version.txt'),'1.1.0')
 $customCover=Join-Path $testRoot ($planet.MediaFolder+'/cover.png')
 Copy-Item -LiteralPath (Join-Path $testRoot ($planet.MediaFolder+'/screenshot.png')) -Destination $customCover -Force
 $coverHash=(Get-FileHash $customCover -Algorithm SHA256).Hash
 $upgradeSentinels=@('console-roms\c64\Mio-gioco.prg','emulators\PCSX2\bios\personale.bin','emulators\PCSX2\memcards\personale.ps2')
 foreach($relative in $upgradeSentinels){$target=Join-Path $testRoot $relative;[IO.Directory]::CreateDirectory([IO.Path]::GetDirectoryName($target)) | Out-Null;[IO.File]::WriteAllText($target,'dato-personale-da-conservare')}
 $report.UpgradeInstallExit=Install (Join-Path $logRoot 'upgrade.log')
 if($report.UpgradeInstallExit -ne 0){throw 'Aggiornamento non riuscito'}
 $report.UpgradeUserDataPreserved=(@($upgradeSentinels | Where-Object { -not(Test-Path -LiteralPath (Join-Path $testRoot $_)) -or [IO.File]::ReadAllText((Join-Path $testRoot $_)) -ne 'dato-personale-da-conservare'}).Count -eq 0)
 if(-not $report.UpgradeUserDataPreserved){throw 'Dati personali modificati durante aggiornamento'}
 $after=Get-Content $metadataPath -Raw | ConvertFrom-Json
 $report.NewExampleMerged=(@($after | Where-Object {$_.File -like 'console-roms/spectrum/*'}).Count -eq 2)
 $report.PersonalDescriptionPreserved=(@($after | Where-Object Title -eq 'Project MD - scheda personale').Count -eq 1)
 $report.PreferencesPreserved=((Get-FileHash $prefsPath -Algorithm SHA256).Hash -eq $prefHash)
 $report.CustomCoverPreserved=((Get-FileHash $customCover -Algorithm SHA256).Hash -eq $coverHash)
 # Package checks expect exactly the bundled examples. The extra personal-game
 # fixture has already been verified after upgrade; remove only that fixture.
 $extraGame=[IO.Path]::GetFullPath((Join-Path $testRoot 'console-roms\c64\Mio-gioco.prg'))
 if(-not $extraGame.StartsWith($testRoot+'\',[StringComparison]::OrdinalIgnoreCase)){throw 'Fixture fuori destinazione'}
 if([IO.File]::ReadAllText($extraGame) -ne 'dato-personale-da-conservare'){throw 'Contenuto fixture inatteso'}
 Remove-Item -LiteralPath $extraGame
 $report.UpgradePackageTestExit=Run (Join-Path $testRoot 'frontend\ArcadeDesk.exe') @('--package-test')
 if(-not $report.NewExampleMerged -or -not $report.PersonalDescriptionPreserved -or -not $report.PreferencesPreserved -or -not $report.CustomCoverPreserved -or $report.UpgradePackageTestExit -ne 0){throw 'Un controllo di conservazione dei dati non è riuscito'}

 # Test the collection guard exclusively against a disposable fixture.
 $guard=Join-Path $logRoot 'Raccolta fittizia'
 [void][IO.Directory]::CreateDirectory((Join-Path $guard 'frontend'))
 $guardFile=Join-Path $guard 'frontend\ArcadeDesk.dll'
 [IO.File]::WriteAllText($guardFile,'fixture-protezione-1.1')
 $guardHash=(Get-FileHash $guardFile -Algorithm SHA256).Hash
 $report.CollectionGuardExit=Run $setup @('/VERYSILENT','/SUPPRESSMSGBOXES','/NORESTART','/SP-',('/DIR='+$guard),('/LOG='+(Join-Path $logRoot 'guard.log')))
 $report.CollectionGuardPreserved=((Get-FileHash $guardFile -Algorithm SHA256).Hash -eq $guardHash)
 if($report.CollectionGuardExit -ne 7 -or -not $report.CollectionGuardPreserved){throw 'Protezione raccolta non confermata'}

 $sentinels=@('console-roms\c64\Personale.prg','emulators\RetroArch-Win64\system\personale-bios.bin','console-saves\personale.sav')
 foreach($relative in $sentinels){$target=Join-Path $testRoot $relative;[void][IO.Directory]::CreateDirectory([IO.Path]::GetDirectoryName($target));[IO.File]::WriteAllText($target,'dato-personale-fixture')}
 $report.UninstallExit=Run (Join-Path $testRoot 'unins000.exe') @('/VERYSILENT','/SUPPRESSMSGBOXES','/NORESTART',('/LOG='+(Join-Path $logRoot 'uninstall.log')))
 $report.UserFilesPreserved=(@($sentinels | Where-Object {-not(Test-Path -LiteralPath (Join-Path $testRoot $_))}).Count -eq 0)
 $report.MediaPreserved=(Test-Path -LiteralPath $customCover) -and (@($settings.Examples | Where-Object {-not(Test-Path -LiteralPath (Join-Path $testRoot $_.Video))}).Count -eq 0)
 $report.RuntimeRemoved=(-not(Test-Path -LiteralPath (Join-Path $testRoot 'runtime\dotnet.exe')))
 $report.FinalPreferencesPreserved=((Get-FileHash $prefsPath -Algorithm SHA256).Hash -eq $prefHash)
 if($report.UninstallExit -ne 0 -or -not $report.UserFilesPreserved -or -not $report.MediaPreserved -or -not $report.RuntimeRemoved -or -not $report.FinalPreferencesPreserved){throw 'Conservazione dei dati in disinstallazione non confermata'}
 $report.Success=$true
 $report | ConvertTo-Json -Depth 6
}finally{$report | ConvertTo-Json -Depth 6 | Set-Content -LiteralPath (Join-Path $logRoot 'results.json') -Encoding utf8}
