# Installazione 2.2.3

Arcade Neon porta il cabinato LX sul desktop, nel menu Start e nella finestra di Luxgraph. Entrambi gli installer hanno una nuova schermata di benvenuto. Se manca il collegamento sul desktop, seleziona la casella durante l’aggiornamento.

## Prima installazione

1. Scarica il [setup completo dal README](../README.md#download-e-installazione) e confronta le [impronte SHA-256](../SHA256-2.2.3.txt).
2. Esegui Luxgraph-Retrogaming-Setup-2.2.3.exe su Windows 10/11 x64.
3. Scegli una cartella in cui hai accesso in scrittura, diversa dalla raccolta originale C:\mame.
4. Se mancano le librerie Microsoft Visual C++, il setup può proporre il componente originale Microsoft.
5. Avvia Luxgraph dal menu Start o dal desktop. I sette esempi e i loro media funzionano offline.

La configurazione del runtime e degli emulatori viene inizializzata rispetto alla cartella di installazione. Non occorre installare separatamente .NET per usare il setup.

## Aggiornamento

| Quale file serve? | Download per Windows 10/11 a 64 bit |
|---|---|
| Ho già installato una versione dalla 2.0 alla 2.2.2 con il setup | [Aggiornamento 2.2.3 · 8,9 MiB](https://drive.google.com/file/d/1DfAmxiI3wql07a5wKGWOb3FEXy_LIpG5/view) |
| Installo Luxgraph per la prima volta | [Setup completo 2.2.3 · 358 MiB](https://drive.google.com/file/d/1bgWsbe6AO2qjMdYOx3lc4jg7fXQRXnvH/view) |

Chiudi Luxgraph e gli emulatori. Per aggiornare una versione dalla 2.0 alla 2.2.2 scegli la stessa cartella. Giochi, BIOS, preferiti, salvataggi e impostazioni vengono conservati. Dalla 2.1 scegli **Aggiorna programma → Verifica aggiornamenti**. Il programma controlla dimensione e SHA-256 prima di avviare il pacchetto con il tuo consenso.

I download sono ospitati su Google Drive. [Controlla le impronte SHA-256 dei due file](../SHA256-2.2.3.txt).

Chiudi dashboard ed emulatori. Se la vecchia cartella è stata creata da un precedente setup Luxgraph, usa la stessa destinazione. Il setup conserva i file personali esistenti e aggiunge gli esempi mancanti. Non installare il setup sopra una raccolta MAME originale priva del marcatore di questa distribuzione: il setup rifiuta tale destinazione.

## Aggiungere i propri giochi

Il percorso base è la cartella che contiene frontend ed emulators. Le cartelle principali sono roms per MAME, console-roms per console/home computer e arcade-roms per gli altri profili arcade. È preferibile usare l'importazione della dashboard; se copi manualmente, premi Aggiorna libreria.

## Disinstallazione

La disinstallazione rimuove il programma e il runtime, mantenendo giochi, BIOS, salvataggi, impostazioni e media personali. La cartella residua può quindi occupare ancora spazio: controllala e conserva un backup prima di una rimozione manuale completa.

## Problemi comuni

- Avviso Windows sull'editore: il setup non ha una firma digitale.
- Un gioco non parte: consulta Verifica ROM/Diagnostica e le istruzioni della scheda; alcuni sistemi richiedono firmware propri e alcuni file non sono compatibili con l'emulatore selezionato.
- Libreria inizialmente vuota dopo una copia manuale: verifica la struttura delle cartelle e premi Aggiorna libreria.
- Scorrimento pesante: scegli Elenco testuale veloce e, se preferisci, disattiva Video automatici.
