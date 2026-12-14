# Luxgraph Retrogaming 2.0

Una sala giochi per Windows con un'unica interfaccia per MAME, console e home computer. Grafica fotografica in stile arcade, comandi da joypad, tastiera e mouse, copertine grandi, anteprime video e schede dei giochi.

**Versione 2.0.0 — 12/12/2026.** Il programma integra MAME e 20 profili di sistema. Il setup include cinque esempi gratuiti con immagini, video e istruzioni; la raccolta personale di ROM e i BIOS proprietari esterni non sono inclusi.

![Luxgraph Retrogaming 2.0](docs/images/dashboard-2.0.0.png)

## Download e installazione

Scarica **Luxgraph-Retrogaming-Setup-2.0.0.exe** dalla [Release v2.0.0](https://github.com/luxgraph61/Luxgraph-Retrogaming/releases/tag/v2.0.0). Il collegamento sarà disponibile dopo la pubblicazione della release.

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
- [Note di rilascio 2.0](RELEASE-NOTES-2.0.0.md)
- [Changelog](CHANGELOG.md)
- [Compilazione del frontend](docs/SVILUPPO.md)
- [Componenti e sorgenti](docs/COMPONENTI.md)

Il repository contiene i sorgenti del frontend e la documentazione. L'installer, i sorgenti upstream e gli hash si allegano alla Release; i grandi file binari non vanno caricati con Add file nel repository.
