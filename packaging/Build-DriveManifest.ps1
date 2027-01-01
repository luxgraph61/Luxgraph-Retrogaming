param(
 [Parameter(Mandatory=$true)][string]$Installer,
 [Parameter(Mandatory=$true)][string]$InstallerFileId,
 [string]$Version='2.3.0',
 [string]$Notes='Nuova sezione Classifiche per Console, Computer e Arcade. Cerca per titolo e genere, filtra i giochi presenti o da cercare e apri la gestione delle importazioni.',
 [string]$Output=(Join-Path $PSScriptRoot '..\distribuzione\Aggiornamenti-Drive\luxgraph-update.json')
)
$ErrorActionPreference='Stop'
if($InstallerFileId -notmatch '^[a-zA-Z0-9_-]{10,150}$'){throw 'Indicare il solo ID del file installer caricato su Google Drive.'}
if($Version -notmatch '^\d+\.\d+\.\d+(\.\d+)?$'){throw 'Versione non valida.'}
$file=Get-Item -LiteralPath $Installer
if($file.Extension -ne '.exe'){throw 'Serve il setup EXE.'}
$manifest=[ordered]@{Available=$true;Version=$Version;InstallerFileId=$InstallerFileId;Sha256=(Get-FileHash -LiteralPath $file.FullName -Algorithm SHA256).Hash;Size=$file.Length;Notes=$Notes}
$destination=[IO.Path]::GetFullPath($Output)
[IO.Directory]::CreateDirectory([IO.Path]::GetDirectoryName($destination)) | Out-Null
[IO.File]::WriteAllText($destination,($manifest|ConvertTo-Json),[Text.UTF8Encoding]::new($false))
Write-Output $destination
