<img src='frontend/ArcadeNeon-preview.png' width='104' align='right' alt='Cabinato LX' />

# Luxgraph Retrogaming 2.3.0 · Arcade Neon

La versione 2.3.0 aggiunge **Classifiche** con 24 liste per 22 sistemi, suddivise in Console, Computer e Arcade.

Una sala giochi per Windows con un'unica interfaccia per MAME, console e home computer. Grafica fotografica in stile arcade, comandi da joypad, tastiera e mouse, copertine grandi, anteprime video e schede dei giochi.

**Versione 2.3.0.** Il programma integra MAME e 21 profili di sistema. Il setup include sette esempi gratuiti con immagini, video e istruzioni; la raccolta personale di ROM e i BIOS proprietari esterni non sono inclusi.

![Luxgraph Retrogaming 2.0](docs/images/dashboard-2.0.0.png)

## Download e installazione

| Quale file serve? | Download per Windows 10/11 a 64 bit |
|---|---|
| Ho già installato una versione dalla 2.0 alla 2.2.6 con il setup | [Aggiornamento 2.3.0 · 8,9 MiB](https://drive.google.com/file/d/1nd6DLx87AbY17vtGpX7t8jWb_DMFToIU/view) |
| Installo Luxgraph per la prima volta | [Setup completo 2.3.0 · 358 MiB](https://drive.google.com/file/d/1WBu8ZZumdRG1EieO2NSp-dC88sYsLYec/view) |

Chiudi Luxgraph e gli emulatori. Per aggiornare una versione dalla 2.0 alla 2.2.6 scegli la stessa cartella. Giochi, BIOS, preferiti, salvataggi e impostazioni vengono conservati. Dalla 2.1 scegli **Aggiorna programma → Verifica aggiornamenti**. Il programma controlla dimensione e SHA-256 prima di avviare il pacchetto con il tuo consenso.

I download sono ospitati su Google Drive. [Controlla le impronte SHA-256 dei due file](SHA256-2.3.0.txt).

### Joypad Dreamcast

Chiudi il gioco, riapri Luxgraph e avvia il titolo Dreamcast. Usa la levetta sinistra per sterzare e la croce per le funzioni digitali. Per i titoli solo digitali usa la croce. Il profilo non cambia le impostazioni di Windows o degli altri sistemi.

### Dreamcast e archivi RAR

Apri **Arcade, console e BIOS → Sega Dreamcast → Importa giochi o immagini disco** e seleziona uno o più RAR singoli senza password. Flycast userà i dischi estratti in `console-roms/dreamcast`. Verifica di avere spazio sufficiente. Per GDI, CUE e M3U includi le tracce nello stesso archivio. Il profilo non supporta MDF/MDS. Un RAR non leggibile viene segnalato e gli altri vengono elaborati. È necessario tar.exe di Windows con supporto RAR.

### Classifiche

Apri **Classifiche** nella barra laterale e scegli la categoria e il sistema. Puoi filtrare per genere e cercare per titolo o nome alternativo.

- **In libreria** mostra i giochi riconosciuti. Con un doppio clic o **Vai al gioco** selezioni il titolo nella dashboard.
- **Da cercare** mostra cosa manca. Usa **Copia titolo** per la ricerca o **Importa** per scegliere un file locale. Per MAME, **Nome set** indica il nome del set da cercare.
- **Tutti i presenti** porta in libreria i risultati della classifica già disponibili.

Le nuove Top sono selezioni editoriali Luxgraph. Restano disponibili la Top 50 Spectrum e le tre raccolte MAME, anche con elenchi parziali o senza ordine di merito. Il riconoscimento confronta nomi dei file, titoli e varianti. Ogni gioco conta una volta anche se presente in più edizioni. Nomi diversi possono sfuggire alla ricerca e la presenza in elenco non garantisce che il gioco si avvii.

### PC DOS

Apri **Arcade, console e BIOS → PC DOS → Monitor PC DOS**. La scelta si salva subito e si applica al prossimo avvio del gioco.

- **Originale** disattiva il filtro e ripristina le proporzioni precedenti.
- **CRT VGA 4:3 · tutta altezza** ricrea una leggera trama dei fosfori e linee di scansione sottili.
- **CRT VGA 4:3 · circa 17″ su monitor 27″** centra l’immagine con un bordo nero. La diagonale è stimata a schermo intero su un pannello 16:9 da 27″. In finestra la misura varia.

Il filtro usa uno shader Slang con il driver D3D11 incluso e non modifica gli altri sistemi.

Riapri Luxgraph e avvia Grand Prix 2. Con la mappatura automatica di DOSBox Pure e i comandi da tastiera originali usa la levetta sinistra per sterzare e quella destra per la visuale. Sul pad Xbox, A accelera e B frena.

Scegli **PC DOS** nella barra dei sistemi. DOSBox Pure funziona senza BIOS esterno. **Orbit Gate** e **Diamond Rain** sono due giochi originali inclusi con codice sorgente, immagini e anteprime. Usa le frecce sinistra e destra e premi Invio per ricominciare. Blocc Scorr libera la tastiera, poi F11 apre il menu e F10 esce.

In **Arcade, console e BIOS → PC DOS → Importa giochi o immagini disco** seleziona uno o più file .7z, un gioco per archivio. Usa questo comando anche se il 7Z è già nella cartella DOS. La conversione utilizza tar.exe di Windows con supporto 7Z. Sono esclusi gli archivi protetti da password o contenenti collegamenti. Limiti per archivio di 16 GiB decompressi e 100.000 elementi.

Per aggiungere un gioco importa un singolo ZIP con programma e dati insieme oppure copialo in `console-roms/dos`. Puoi usare anche DOSZ, ISO, CHD, IMG e IMA. Se appare il menu di DOSBox Pure scegli il programma di avvio e premi Invio. Alcuni dischi richiedono installazione.

### Top 50 ZX Spectrum

Il pulsante **Top 50 ZX Spectrum** mostra tutti i titoli, il genere e le versioni trovate. Doppio clic per ritrovare un gioco in libreria. **Mostra i presenti** filtra la raccolta mantenendo i numeri originali. Se un titolo manca verifica il nome del file o della scheda.

Classifica editoriale Luxgraph ispirata alle due liste di [Your Sinclair](https://worldofspectrum.net/archive/top-100/) e a [GamesRadar+](https://www.gamesradar.com/best-spectrum-games/). Le ROM della classifica non sono incluse.

### Libreria e doppioni

- **Importa giochi** confronta i file per console e formato. Una ROM singola identica viene saltata anche se ha un nome diverso. Due varianti con lo stesso nome e contenuti diversi restano distinte.
- **Trova doppioni** confronta le ROM singole nei risultati visibili. Per ogni gruppo lascia deselezionato il percorso più corto e seleziona le altre copie. Playlist, descrittori e set arcade sono esclusi. La ricerca non cancella nulla.
- **Elenco testuale** permette di ordinare per posizione in classifica (#), gioco, anno, genere e stato della ROM. Un secondo clic inverte il verso. La selezione segue i giochi anche quando cambiano riga.

Controlla i percorsi prima di confermare una cancellazione definitiva. Per togliere un gioco dalla selezione usa Ctrl + clic.

### Novità della 2.1

- Aggiornamenti su richiesta da Google Drive, con controllo del file e possibilità di interrompere il download.
- Selezione multipla tramite spunte, Ctrl, Maiusc o tutti i risultati della ricerca. **La cancellazione è definitiva.** Controlla l’elenco dei file e lo spazio occupato prima di confermare. I salvataggi personali sono facoltativi e i file condivisi con giochi rimasti vengono protetti.
- PS2 e Xbox 360. Corregge l’attivazione di XInput nelle installazioni da setup. In **Joypad PS2 / Xbox** puoi scegliere la porta e controllare la risposta dei comandi. La configurazione è stata verificata via software. La prova con il joypad fisico resta da completare.
- Diagnostica PS2 per immagini CHD con intestazione non valida.

Richiede Windows 10/11 a 64 bit. Il runtime .NET privato e i componenti per immagini/video sono inclusi. Il setup può richiedere l'installazione delle librerie Microsoft Visual C++ ufficiali se mancanti.

Scegli una cartella separata dalla raccolta originale C:\mame. Avvia il programma dal menu Start o dal desktop. Per un aggiornamento di una precedente installazione creata dal setup, scegli la stessa cartella: le preferenze e i dati personali vengono conservati. [Guida completa](docs/INSTALLAZIONE.md).

## Due modi di esplorare la libreria

Nel menu **VISUALIZZAZIONE** puoi scegliere **Icone e copertine** oppure **Elenco testuale veloce**. La scelta viene salvata e il gioco selezionato rimane lo stesso. L'elenco usa righe virtuali e non carica le copertine della griglia. Le immagini della griglia vengono richieste solo per gli elementi visibili; la cache è limitata a 128 elementi.

![Vista testuale veloce](docs/images/elenco-testuale.png)

Le anteprime a destra e le schede rimangono disponibili in entrambe le viste. Disattiva **Video automatici** se preferisci le sole immagini. La ricerca di nuove immagini avviene su richiesta; lo scorrimento non richiede Internet.

## Sistemi

MAME; NES; Super Nintendo; Mega Drive; PlayStation; PlayStation 2; Dreamcast; GameCube; Commodore 64; **ZX Spectrum**; **PC DOS**; Amiga; Nintendo 64; Master System; PC Engine; Atari 2600; profili arcade FinalBurn Neo, Sega Model 2/Model 3, NAOMI/NAOMI 2 e Atomiswave.

Il supporto dipende dal singolo gioco, dal formato, dall'emulatore e dai firmware disponibili. Le console portatili non sono visualizzate. Amiga può usare AROS in assenza di Kickstart, con compatibilità limitata.

## Sette esempi inclusi

| Gioco | Sistema | Autore | Licenza |
| --- | --- | --- | --- |
| Miniplanets Remix REV04 | Mega Drive | Javier Degirolmo (Sik) | zlib |
| Project MD (2012-04-29) | Mega Drive | Javier Degirolmo (Sik) | GPLv3 |
| Snake64 | Commodore 64 | David R. Van Wagner | MIT |
| Orbit Gate | PC DOS | Luxgraph | MIT |
| Diamond Rain | PC DOS | Luxgraph | MIT |
| Glulander | ZX Spectrum | Vasco Costa | GPLv3 |
| Escape from Cnossus | ZX Spectrum | Felix Pleșoianu / No Time To Play | codice MIT, grafica CC0 |

Ogni esempio ha una scheda con comandi, una galleria e un MP4 registrato localmente. Crediti, licenze e sorgenti disponibili nel setup; dettagli in [LICENZE-E-SORGENTI.txt](LICENZE-E-SORGENTI.txt). Gli autori dei giochi non sono gli autori della dashboard.

## Comandi essenziali

Frecce o joypad per scegliere; Invio/Start per avviare. Nei giochi arcade, credito e Start possono essere distinti. **Test joypad** aiuta a identificare i pulsanti.

Per DOS, C64 e Spectrum: Blocc Scorr alterna il focus della tastiera; con focus disattivato F11 apre il menu e F10 esce. Le schede dei giochi indicano i comandi specifici. Su Spectrum il tipo di joystick va scelto anche nel menu del gioco, se richiesto. [Manuale d'uso](docs/USO.md).

## Giochi propri, importazione e spazio

Usa **Arcade, console e BIOS → Importa giochi** oppure copia i file nelle cartelle previste e premi **Aggiorna libreria**. L'importazione di file esterni crea una copia gestita: prova la copia prima di eliminare l'originale. I file già dentro la libreria vengono usati direttamente. Per CUE/GDI/M3U conserva anche le tracce o i dischi collegati. **Elimina gioco** mostra cosa verrà rimosso; controlla la proposta prima di confermare.

Il catalogo **Nastri edicola C64** permette di consultare collana e numero e accedere ai programmi disponibili dalla fonte. Richiede Internet; nastri commerciali e relativi media non sono nel setup.

## Documentazione e sviluppo

- [Installazione, aggiornamento e disinstallazione](docs/INSTALLAZIONE.md)
- [Uso, controlli, importazione e problemi comuni](docs/USO.md)
- [Note di rilascio 2.3.0](RELEASE-NOTES-2.3.0.md)
- [Changelog](CHANGELOG.md)
- [Compilazione del frontend](docs/SVILUPPO.md)
- [Componenti e sorgenti](docs/COMPONENTI.md)

Il repository contiene i sorgenti del frontend e la documentazione. I sorgenti dei componenti terzi sono disponibili nella [release 2.0](https://github.com/luxgraph61/Luxgraph-Retrogaming/releases/tag/v2.0.0).
