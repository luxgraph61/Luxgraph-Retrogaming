param(
 [Parameter(Mandatory=$true)][string]$Installer,
 [Parameter(Mandatory=$true)][string]$InstallerFileId,
 [string]$Version='2.2.6',
 [string]$Notes='PC DOS: effetto CRT VGA facoltativo. In Arcade, console e BIOS scegli PC DOS e poi Monitor PC DOS. Originale disattiva il filtro. Le modalità CRT mostrano il formato 4:3 a tutta altezza o circa 17 pollici su un monitor 27 pollici 16:9 a schermo intero.',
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
