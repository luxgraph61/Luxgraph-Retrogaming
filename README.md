<img src='frontend/ArcadeNeon-preview.png' width='104' align='right' alt='Cabinato LX' />

# Luxgraph Retrogaming 2.1.1 · Arcade Neon

Arcade Neon porta il cabinato LX sul desktop, nel menu Start e nella finestra di Luxgraph. Entrambi gli installer hanno una nuova schermata di benvenuto. Se manca il collegamento sul desktop, seleziona la casella durante l’aggiornamento.

Una sala giochi per Windows con un'unica interfaccia per MAME, console e home computer. Grafica fotografica in stile arcade, comandi da joypad, tastiera e mouse, copertine grandi, anteprime video e schede dei giochi.

**Versione 2.1.1.** Il programma integra MAME e 20 profili di sistema. Il setup include cinque esempi gratuiti con immagini, video e istruzioni; la raccolta personale di ROM e i BIOS proprietari esterni non sono inclusi.

![Luxgraph Retrogaming 2.0](docs/images/dashboard-2.0.0.png)

## Download e installazione

| Quale file serve? | Download per Windows 10/11 a 64 bit |
|---|---|
| Ho già installato la 2.0 o 2.1 con il setup | [Aggiornamento 2.1.1 · 3,0 MiB](https://drive.google.com/file/d/1KYoF2GjZVgvha8hUlplX-l9efF_0M9a2/view) |
| Installo Luxgraph per la prima volta | [Setup completo 2.1.1 · 352 MiB](https://drive.google.com/file/d/1gt8PgRK9rufYXiuT8_kn3svbdiJY_tIi/view) |

Chiudi Luxgraph e gli emulatori. Per aggiornare la 2.0 o 2.1 scegli la stessa cartella. Giochi, BIOS, preferiti, salvataggi e impostazioni vengono conservati. Dalla 2.1 scegli **Aggiorna programma → Verifica aggiornamenti**. Il programma controlla dimensione e SHA-256 prima di avviare il pacchetto con il tuo consenso.

I download sono ospitati su Google Drive. [Controlla le impronte SHA-256 dei due file](SHA256-2.1.1.txt).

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

MAME; NES; Super Nintendo; Mega Drive; PlayStation; PlayStation 2; Dreamcast; GameCube; Commodore 64; **ZX Spectrum**; Amiga; Nintendo 64; Master System; PC Engine; Atari 2600; profili arcade FinalBurn Neo, Sega Model 2/Model 3, NAOMI/NAOMI 2 e Atomiswave.

Il supporto dipende dal singolo gioco, dal formato, dall'emulatore e dai firmware disponibili. Le console portatili non sono visualizzate. Amiga può usare AROS in assenza di Kickstart, con compatibilità limitata.

## Cinque esempi inclusi

| Gioco | Sistema | Autore | Licenza |
| --- | --- | --- | --- |
| Miniplanets Remix REV04 | Mega Drive | Javier Degirolmo (Sik) | zlib |
| Project MD (2012-04-29) | Mega Drive | Javier Degirolmo (Sik) | GPLv3 |
| Snake64 | Commodore 64 | David R. Van Wagner | MIT |
| Glulander | ZX Spectrum | Vasco Costa | GPLv3 |
| Escape from Cnossus | ZX Spectrum | Felix Pleșoianu / No Time To Play | codice MIT, grafica CC0 |

Ogni esempio ha una scheda con comandi, una galleria e un MP4 registrato localmente. Crediti, licenze e sorgenti disponibili nel setup; dettagli in [LICENZE-E-SORGENTI.txt](LICENZE-E-SORGENTI.txt). Gli autori dei giochi non sono gli autori della dashboard.

## Comandi essenziali

Frecce o joypad per scegliere; Invio/Start per avviare. Nei giochi arcade, credito e Start possono essere distinti. **Test joypad** aiuta a identificare i pulsanti.

Per C64 e Spectrum: Blocc Scorr alterna il focus della tastiera; con focus disattivato F11 apre il menu e F10 esce. Le schede dei giochi indicano i comandi specifici. Su Spectrum il tipo di joystick va scelto anche nel menu del gioco, se richiesto. [Manuale d'uso](docs/USO.md).

## Giochi propri, importazione e spazio

Usa **Arcade, console e BIOS → Importa giochi** oppure copia i file nelle cartelle previste e premi **Aggiorna libreria**. L'importazione di file esterni crea una copia gestita: prova la copia prima di eliminare l'originale. I file già dentro la libreria vengono usati direttamente. Per CUE/GDI/M3U conserva anche le tracce o i dischi collegati. **Elimina gioco** mostra cosa verrà rimosso; controlla la proposta prima di confermare.

Il catalogo **Nastri edicola C64** permette di consultare collana e numero e accedere ai programmi disponibili dalla fonte. Richiede Internet; nastri commerciali e relativi media non sono nel setup.

## Documentazione e sviluppo

- [Installazione, aggiornamento e disinstallazione](docs/INSTALLAZIONE.md)
- [Uso, controlli, importazione e problemi comuni](docs/USO.md)
- [Note di rilascio 2.1.1](RELEASE-NOTES-2.1.1.md)
- [Changelog](CHANGELOG.md)
- [Compilazione del frontend](docs/SVILUPPO.md)
- [Componenti e sorgenti](docs/COMPONENTI.md)

Il repository contiene i sorgenti del frontend e la documentazione. I sorgenti dei componenti terzi sono disponibili nella [release 2.0](https://github.com/luxgraph61/Luxgraph-Retrogaming/releases/tag/v2.0.0).
