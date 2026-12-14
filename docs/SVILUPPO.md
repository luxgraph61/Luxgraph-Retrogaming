# Sviluppo del frontend

Il frontend è scritto in C# e Windows Forms. Il setup è il modo consigliato per ottenere una cartella funzionante con emulatori, runtime e media.

## Compilazione

1. Installa il setup in una cartella di sviluppo separata, ad esempio C:\Luxgraph-dev.
2. Procurati i riferimenti .NET 8 Desktop e il compilatore Framework64 csc usati da frontend/Build-Modern.ps1. Lo script corrente usa i riferimenti 8.0.8 sotto Program Files; adegua i percorsi a un'altra installazione .NET 8 se necessario.
3. Dalla copia del repository esegui:

    powershell -ExecutionPolicy Bypass -File .\frontend\Build-Modern.ps1 -OutputDirectory C:\Luxgraph-dev\frontend

4. Avvia C:\Luxgraph-dev\frontend\ArcadeDesk.exe.

Lo script compila il frontend e il bootstrap. Gli emulatori e gli altri file non sono scaricati automaticamente da questo comando.

## Installer

packaging/Build-Package.ps1 crea uno staging pulito tramite una lista esplicita di componenti. Richiede una cartella completa di lavoro, i pacchetti ufficiali e gli esempi nei percorsi attesi dallo script. Non copia l'intera raccolta personale. packaging/Luxgraph.iss viene compilato con Inno Setup 6 e la variabile StageDir. La copia del repository non contiene da sola tutti i pacchetti binari necessari per ricostruire il setup offline.

Versione in frontend/Version.cs, packaging/Build-Package.ps1 e packaging/Luxgraph.iss. Non eseguire le prove di sovrascrittura sulla raccolta originale.

## Verifiche

Il frontend offre --library-view-test, --package-test, --spectrum-test, --theme-test e --performance-test. Alcune prove richiedono la raccolta locale o gli esempi previsti. packaging/Test-Installer.ps1 prova installazione, aggiornamento, protezione di una raccolta fittizia e disinstallazione in una cartella separata. Il rapporto pubblicato descrive l'ambiente e i limiti delle prove.
