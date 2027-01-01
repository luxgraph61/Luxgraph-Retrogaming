# Uso della dashboard

## Visualizzazioni

Nel pannello sinistro, VISUALIZZAZIONE offre Icone e copertine ed Elenco testuale veloce. Puoi cambiare in qualsiasi momento: la scelta è salvata e il gioco selezionato viene mantenuto. La griglia carica solo le immagini visibili, con cache limitata. L'elenco non carica le copertine della griglia; il pannello di anteprima continua a mostrare il gioco selezionato. Video automatici è un comando indipendente.

## Giochi e schede

Scegli il sistema, cerca un titolo e usa filtri, generi o classifiche disponibili. Invio/Start o GIOCA avvia. Scheda gioco apre descrizione, dati disponibili, istruzioni, galleria e video. La quantità di informazioni dipende dal gioco e dai media presenti. Completa immagini ricerca nuove immagini solo su richiesta.

## Comandi

- Arcade: inserire credito e poi Start; nei profili predefiniti 5/Select e Invio/1/Start.
- Console: generalmente Start/Invio, con comandi specifici nella scheda.
- RetroArch standard: F1 menu; Esc oppure Select+Start per uscire.
- C64 e Spectrum: Blocc Scorr alterna il focus; disattivarlo prima di F11 (menu) o F10 (uscita).
- Spectrum: Select apre la tastiera virtuale. Impostazioni Spectrum cambia modello e joystick per il singolo gioco. Seleziona nel gioco lo stesso tipo di joystick, se richiesto.
- Glulander: S/Start due volte, O/P per muovere, Spazio per spinta, N per continuare.
- Escape from Cnossus: N/Start, poi 1/2/3 per il bonus o 0; movimento 5/6/7/8, G raccoglie, D scale, I inventario, H aiuto.

## Importazione e file originali

I file esterni importati vengono copiati nella libreria. Dopo aver verificato il gioco puoi rimuovere l'originale esterno se non ti serve. Un file già nella cartella gestita viene usato direttamente: cancellandolo rimuovi il gioco. Un'immagine CUE/GDI/M3U può riferirsi ad altri file: mantieni l'insieme completo. Conserva gli ZIP dei set arcade senza scompattarli.

## Eliminazione e recupero spazio

Elimina gioco prepara un elenco dei file da rimuovere. Controlla prima di confermare; dischi, tracce, media e dati personali possono avere dimensioni importanti. I file condivisi e le dipendenze vengono valutati dalla procedura. Conserva un backup dei salvataggi importanti.

## Nastri edicola C64

Apri Nastri edicola C64, scegli collana e numero e consulta i programmi disponibili dalla fonte. Il catalogo richiede Internet. Gli eventuali file importati e i loro media sono dati personali; non vengono aggiunti al setup pubblico.


## Funzioni della versione 2.1

- Aggiornamenti su richiesta da Google Drive, con controllo del file e possibilità di interrompere il download.
- Selezione multipla tramite spunte, Ctrl, Maiusc o tutti i risultati della ricerca. **La cancellazione è definitiva.** Controlla l’elenco dei file e lo spazio occupato prima di confermare. I salvataggi personali sono facoltativi e i file condivisi con giochi rimasti vengono protetti.
- PS2 e Xbox 360. Corregge l’attivazione di XInput nelle installazioni da setup. In **Joypad PS2 / Xbox** puoi scegliere la porta e controllare la risposta dei comandi. La configurazione è stata verificata via software. La prova con il joypad fisico resta da completare.
- Diagnostica PS2 per immagini CHD con intestazione non valida.


## Versione 2.1.2

### Libreria e doppioni

- **Importa giochi** confronta i file per console e formato. Una ROM singola identica viene saltata anche se ha un nome diverso. Due varianti con lo stesso nome e contenuti diversi restano distinte.
- **Trova doppioni** confronta le ROM singole nei risultati visibili. Per ogni gruppo lascia deselezionato il percorso più corto e seleziona le altre copie. Playlist, descrittori e set arcade sono esclusi. La ricerca non cancella nulla.
- **Elenco testuale** permette di ordinare per posizione in classifica (#), gioco, anno, genere e stato della ROM. Un secondo clic inverte il verso. La selezione segue i giochi anche quando cambiano riga.

Controlla i percorsi prima di confermare una cancellazione definitiva. Per togliere un gioco dalla selezione usa Ctrl + clic.


## Versione 2.2.0

### PC DOS

Scegli **PC DOS** nella barra dei sistemi. DOSBox Pure funziona senza BIOS esterno. **Orbit Gate** e **Diamond Rain** sono due giochi originali inclusi con codice sorgente, immagini e anteprime. Usa le frecce sinistra e destra e premi Invio per ricominciare. Blocc Scorr libera la tastiera, poi F11 apre il menu e F10 esce.

Per aggiungere un gioco importa un singolo ZIP con programma e dati insieme oppure copialo in `console-roms/dos`. Puoi usare anche DOSZ, ISO, CHD, IMG e IMA. Se appare il menu di DOSBox Pure scegli il programma di avvio e premi Invio. Alcuni dischi richiedono installazione.

### Top 50 ZX Spectrum

Il pulsante **Top 50 ZX Spectrum** mostra tutti i titoli, il genere e le versioni trovate. Doppio clic per ritrovare un gioco in libreria. **Mostra i presenti** filtra la raccolta mantenendo i numeri originali. Se un titolo manca verifica il nome del file o della scheda.

Classifica editoriale Luxgraph ispirata alle due liste di [Your Sinclair](https://worldofspectrum.net/archive/top-100/) e a [GamesRadar+](https://www.gamesradar.com/best-spectrum-games/). Le ROM della classifica non sono incluse.


## Video PC DOS dalla 2.2.1

La versione 2.2.1 corregge il taglio del bordo inferiore nei giochi PC DOS. La navetta di Orbit Gate, il raccoglitore di Diamond Rain e le istruzioni restano visibili. Il profilo video è dedicato a DOSBox Pure. Non è necessario reimportare i giochi. Su un monitor 1920 × 1080 i due giochi occupano 1728 × 1080 pixel a schermo intero. Le bande ai lati mantengono le proporzioni. In finestra la dimensione massima impostata è 1280 × 800.


## Archivi DOS 7Z dalla 2.2.2

La versione 2.2.2 importa archivi 7Z per PC DOS. Luxgraph crea uno ZIP per DOSBox Pure, conserva cartelle e dati e lascia intatto il file originale.

In **Arcade, console e BIOS → PC DOS → Importa giochi o immagini disco** seleziona uno o più file .7z, un gioco per archivio. Usa questo comando anche se il 7Z è già nella cartella DOS. La conversione utilizza tar.exe di Windows con supporto 7Z. Sono esclusi gli archivi protetti da password o contenenti collegamenti. Limiti per archivio di 16 GiB decompressi e 100.000 elementi.


## Archivi Dreamcast RAR dalla 2.2.3

La versione 2.2.3 importa i RAR Dreamcast. Luxgraph estrae i dischi nella libreria, verifica le tracce e conserva gli archivi originali.

Apri **Arcade, console e BIOS → Sega Dreamcast → Importa giochi o immagini disco** e seleziona uno o più RAR singoli senza password. Flycast userà i dischi estratti in `console-roms/dreamcast`. Verifica di avere spazio sufficiente. Per GDI, CUE e M3U includi le tracce nello stesso archivio. Il profilo non supporta MDF/MDS. Un RAR non leggibile viene segnalato e gli altri vengono elaborati. È necessario tar.exe di Windows con supporto RAR.


## Joypad Dreamcast dalla 2.2.4

La versione 2.2.4 separa la levetta analogica sinistra dalla croce direzionale del primo joypad Dreamcast. Lo sterzo analogico non invia anche il comando digitale che può cambiare la visuale.

Chiudi il gioco, riapri Luxgraph e avvia il titolo Dreamcast. Usa la levetta sinistra per sterzare e la croce per le funzioni digitali. Per i titoli solo digitali usa la croce. Il profilo non cambia le impostazioni di Windows o degli altri sistemi.


## Grand Prix 2 dalla 2.2.5

La versione 2.2.5 separa lo sterzo dalla croce direzionale del primo joypad in Grand Prix 2 per DOS. Gli altri giochi DOS mantengono le impostazioni precedenti.

Riapri Luxgraph e avvia Grand Prix 2. Con la mappatura automatica di DOSBox Pure e i comandi da tastiera originali usa la levetta sinistra per sterzare e quella destra per la visuale. Sul pad Xbox, A accelera e B frena.


## Monitor PC DOS dalla 2.2.6

La versione 2.2.6 aggiunge un filtro CRT VGA opzionale ai giochi PC DOS. La modalità Originale è attiva per impostazione predefinita.

Apri **Arcade, console e BIOS → PC DOS → Monitor PC DOS**. La scelta si salva subito e si applica al prossimo avvio del gioco.

- **Originale** disattiva il filtro e ripristina le proporzioni precedenti.
- **CRT VGA 4:3 · tutta altezza** ricrea una leggera trama dei fosfori e linee di scansione sottili.
- **CRT VGA 4:3 · circa 17″ su monitor 27″** centra l’immagine con un bordo nero. La diagonale è stimata a schermo intero su un pannello 16:9 da 27″. In finestra la misura varia.

Il filtro usa uno shader Slang con il driver D3D11 incluso e non modifica gli altri sistemi.


## Classifiche dalla 2.3.0

La versione 2.3.0 aggiunge **Classifiche** con 24 liste per 22 sistemi, suddivise in Console, Computer e Arcade.

Apri **Classifiche** nella barra laterale e scegli la categoria e il sistema. Puoi filtrare per genere e cercare per titolo o nome alternativo.

- **In libreria** mostra i giochi riconosciuti. Con un doppio clic o **Vai al gioco** selezioni il titolo nella dashboard.
- **Da cercare** mostra cosa manca. Usa **Copia titolo** per la ricerca o **Importa** per scegliere un file locale. Per MAME, **Nome set** indica il nome del set da cercare.
- **Tutti i presenti** porta in libreria i risultati della classifica già disponibili.

Le nuove Top sono selezioni editoriali Luxgraph. Restano disponibili la Top 50 Spectrum e le tre raccolte MAME, anche con elenchi parziali o senza ordine di merito. Il riconoscimento confronta nomi dei file, titoli e varianti. Ogni gioco conta una volta anche se presente in più edizioni. Nomi diversi possono sfuggire alla ricerca e la presenza in elenco non garantisce che il gioco si avvii.
