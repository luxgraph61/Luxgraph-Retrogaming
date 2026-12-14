# Componenti e sorgenti

La dashboard avvia emulatori indipendenti e usa librerie per immagini e video. Ogni componente conserva autori e licenze. Vedere LICENZE-E-SORGENTI.txt e i file originali in Licenses del setup.

L'asset **Luxgraph-Retrogaming-Sorgenti-Upstream-2.0.0.zip** accompagna la release con gli archivi sorgenti dei componenti terzi, l'indice URL/revisioni/SHA256 e i metadati dei core realmente installati. Per i core che espongono un commit, la revisione è stata letta tramite retro_get_system_info. Per Beetle PCE Fast, che espone solo una versione, viene conservata la cronologia Git del progetto in un bundle.

Questi archivi upstream non includono automaticamente tutte le dipendenze esterne o i sottomoduli. Per ricompilare un emulatore, seguire le sue istruzioni ufficiali, recuperare i sottomoduli della revisione e le dipendenze indicate. Gli avvisi/licenze di Qt, SDL, VLC, FFmpeg e delle altre librerie restano applicabili. Per Microsoft .NET e Visual C++ valgono le rispettive condizioni e avvisi inclusi.

I sorgenti del frontend sono in frontend. I sorgenti dei giochi, le patch e le ricette incluse sono conservati nel setup in Source/Games; una copia è anche nel pacchetto sorgenti della release. Le licenze GPL richiedono che vengano mantenuti disponibili i relativi sorgenti e avvisi durante la redistribuzione.

Il repository non dichiara una nuova licenza generale che sostituisca quelle dei componenti. Non è stata assegnata automaticamente una licenza open source al codice del frontend: una eventuale scelta del titolare dovrà essere indicata esplicitamente in un LICENSE separato.

L'interfaccia usa immagini generate per Luxgraph; i prompt e la provenienza sono nei file GRAFICA-FOTOGRAFICA.txt e GRAFICA-SPECTRUM.txt. Non sono fotografie storiche certificate dei dispositivi.
