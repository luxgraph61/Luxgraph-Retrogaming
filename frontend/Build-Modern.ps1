param([string]$OutputDirectory = $PSScriptRoot)
$ErrorActionPreference = 'Stop'
[void][IO.Directory]::CreateDirectory($OutputDirectory)
$compiler = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
$runtime = Join-Path $env:ProgramFiles 'dotnet\shared\Microsoft.NETCore.App\8.0.8'
$desktop = Join-Path $env:ProgramFiles 'dotnet\shared\Microsoft.WindowsDesktop.App\8.0.8'
$assemblies = @{}
foreach ($folder in @($runtime,$desktop)) {
    foreach ($file in (Get-ChildItem -LiteralPath $folder -Filter '*.dll')) {
        try { [void][Reflection.AssemblyName]::GetAssemblyName($file.FullName); $assemblies[$file.Name] = $file.FullName } catch { }
    }
}
$arguments = @('/nologo','/nostdlib+','/target:winexe',('/resource:"'+$PSScriptRoot+'\ArcadeNeon.ico",ArcadeNeon.ico'),'/optimize+',('/out:' + $OutputDirectory + '\ArcadeDesk.dll'))
$arguments += @($assemblies.Values | ForEach-Object { '/reference:"' + $_ + '"' })
$arguments += @('Version.cs','RomCopies.cs','LibraryOrder.cs','ArcadeDesk.cs','PackageSupport.cs','Dashboard.cs','Discovery.cs','JsonCodec.cs','UiChecks.cs','DisplayRefresh.cs','GameInformation.cs','GameMetadata.cs','PreviewSurface.cs','VideoLibrary.cs','ConsoleLibrary.cs','ConsoleSupport.cs','ArcadeSupport.cs','ArcadeSettingsUi.cs','ArcadeChecks.cs','ExtraSystems.cs','SpectrumTop.cs','RankingData.cs','Rankings.cs','RankingWindow.cs','SpectrumSupport.cs','SpectrumChecks.cs','ConsoleInput.cs','ConsoleMedia.cs','DosSevenZip.cs','DreamcastRar.cs','PlayStationDisc.cs','ChdIntegrity.cs','ConsoleManager.cs','GameDetails.cs','RichGameDetails.cs','MediaChecks.cs','VlcPlayer.cs','GameRemoval.cs','BatchRemoval.cs','BatchRemovalUi.cs','ProgramUpdates.cs','Ps2Input.cs','Feature21Checks.cs','GameRemovalUi.cs','RemovalUiChecks.cs','CommodoreSystems.cs','CommodoreUiChecks.cs','PerformanceChecks.cs','LibraryViewCache.cs','ArtworkCache.cs','MediaAssets.cs','CoverLibrary.cs','EdicolaC64.cs','RichMediaChecks.cs','LibraryNavigation.cs','RetroTheme.cs','ThemeChecks.cs','IllustratedTheme.cs','RefreshChecks.cs','AmigaDisks.cs','AmigaSupport.cs','AmigaSettingsUi.cs','AmigaSupportChecks.cs') | ForEach-Object { '"' + (Join-Path $PSScriptRoot $_) + '"' }
[IO.File]::WriteAllLines((Join-Path $OutputDirectory 'modern-build.rsp'),$arguments)
& $compiler /noconfig ('@' + (Join-Path $OutputDirectory 'modern-build.rsp'))
if ($LASTEXITCODE -ne 0) { throw 'Compilazione runtime moderno non riuscita' }
$runtimeConfig = '{"runtimeOptions":{"tfm":"net8.0","framework":{"name":"Microsoft.WindowsDesktop.App","version":"8.0.8"}}}'
[IO.File]::WriteAllText((Join-Path $OutputDirectory 'ArcadeDesk.runtimeconfig.json'), $runtimeConfig)
& $compiler /nologo /target:winexe /win32icon:"$PSScriptRoot\ArcadeNeon.ico" /optimize+ /out:"$OutputDirectory\ArcadeDesk.exe" /reference:System.Windows.Forms.dll "$PSScriptRoot\Bootstrap.cs" "$PSScriptRoot\Version.cs"
if ($LASTEXITCODE -ne 0) { throw 'Compilazione avvio non riuscita' }
