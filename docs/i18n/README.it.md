<img align="right" src="../../assets/branding/quicktext-256.png" width="64" alt="QuickText">

# QuickText

<em>un gestore di snippet ed espansore di testo nella barra di Windows.</em>

[⬇ Scarica l'ultima versione (Releases)](https://github.com/rockbenben/QuickText/releases/latest) · Windows · x64 programma di installazione · x64/ARM64 Portatile

<details>
<summary>Lingue</summary>

[English](../../README.md) · [简体中文](../../README.zh.md) · [繁體中文](README.zh-Hant.md) · [日本語](README.ja.md) · [한국어](README.ko.md) · [Español](README.es.md) · [Português](README.pt.md) · [Français](README.fr.md) · [Deutsch](README.de.md) · **Italiano** · [Русский](README.ru.md) · [Tiếng Việt](README.vi.md) · [ไทย](README.th.md) · [Bahasa Indonesia](README.id.md) · [हिन्दी](README.hi.md) · [বাংলা](README.bn.md) · [العربية](README.ar.md) · [Türkçe](README.tr.md)

</details>

![Richiama il pannello sopra qualsiasi finestra, digita poche lettere e lo snippet finisce al cursore](../images/quicktext-demo.webp)

**Basta digitare due volte la stessa cosa.** QuickText vive nella barra delle applicazioni di Windows: memorizza una volta il testo a cui ricorri di continuo — email, indirizzi, firme, modelli, risposte preconfezionate, immagini — e poi, in **qualsiasi casella di testo**, digiti pochi tasti o un'abbreviazione e il testo compare direttamente al cursore. Testo su più righe, caratteri speciali ed emoji conservati carattere per carattere.

- WPF / .NET 10, exe portatile a file singolo, **nessun account, offline per impostazione predefinita** — solo il controllo aggiornamenti opzionale contatta GitHub.
- I dati sono in **JSON locale** nella tua cartella — mettila su Dropbox / OneDrive / un NAS per sincronizzarli.
- Temi scuro e chiaro (o segui Windows), **18 lingue dell'interfaccia** (con rispecchiamento da destra a sinistra per l'arabo), le impostazioni si applicano all'istante.

## Guardalo in 30 secondi

In **qualsiasi punto in cui puoi digitare** — poniamo che ti serva la tua email in una casella di chat:

1. **Richiama** — premi `Ctrl+Shift+8`; il pannello appare sopra la finestra attiva. Rilascia i tasti e premi di nuovo la combinazione per nascondere il pannello.
2. **Cerca** — digita qualche lettera; le corrispondenze vengono evidenziate. Cerca nel nome, nel pinyin (completo + iniziali), nell'abbreviazione e nel corpo. Quando corrisponde solo il corpo, la riga del risultato mostra la riga che ha corrisposto.
3. **Invio** — l'email viene incollata **esattamente dove si trovava il cursore**. Fatto.

- Non digitare nulla per sfogliare per categoria, con `Recenti` / `Preferiti` fissati in alto; quelli che usi di più **salgono automaticamente** in cima. Una categoria vuota mostra il messaggio di stato vuoto e il pulsante «Aggiungi un frammento», che colloca lì il nuovo frammento; i suggerimenti di riga nel piè di pagina scompaiono.
- `↑↓` per spostarti · `←→` per cambiare categoria · `Alt+1–9` per la scelta rapida · doppio clic su un frammento per inviarlo · `Esc` per chiudere.
- Premi `Ctrl+F` per selezionare il testo e `Alt+↓` per aprire le categorie. La ricerca si limita alla categoria scelta, anche se il nome contiene spazi. Se non trovi nulla, cerca le stesse parole ovunque o premi `Enter` per creare un frammento nella categoria scelta.
- Nelle categorie, premi `Ctrl+1` per i 9 frammenti più usati o `Ctrl+2` per tutti i preferiti. Fai clic sulla stella accanto a un frammento o premi `Ctrl+D` per aggiungerlo ai preferiti o rimuoverlo.
- Le corrispondenze nel testo mostrano la parola nel suo contesto. Espandi l’anteprima con `Ctrl+Space`, scorri i testi lunghi con `Page Up` / `Page Down` o apri l’immagine originale dalla barra di anteprima.
- Ogni riga indica se copiare, incollare o incollare e premere Invio. In basso appare l’azione selezionata. Senza destinazione si copia soltanto. Il pannello fissato mostra brevemente il risultato.
- Durante la composizione del testo, il tasto `Enter` è gestito dall’IME. Una volta confermato il testo, premi `Enter` per inviare il risultato selezionato.

## Download

[↓ QuickText](https://github.com/rockbenben/QuickText/releases/latest) · Windows x64 / ARM64

| Pacchetto | Runtime |
| --- | --- |
| `QuickText-<tag>-setup.exe` — Programma di installazione (x64) | incluso |
| `QuickText-<tag>-win-x64.zip` — Portatile | incluso |
| `QuickText-<tag>-win-arm64.zip` — Portatile | incluso |
| `QuickText-<tag>-win-x64-needs-dotnet10.zip` — Compatto | [.NET 10 Desktop Runtime](https://dotnet.microsoft.com/download/dotnet/10.0) (x64) |
| `QuickText-<tag>-win-arm64-needs-dotnet10.zip` — Compatto | [.NET 10 Desktop Runtime](https://dotnet.microsoft.com/download/dotnet/10.0) (ARM64) |

Le nuove installazioni sono per l’utente corrente per impostazione predefinita. L’aggiornamento mantiene l’installazione per l’utente corrente o per tutti gli utenti. [Come rimuovere la vecchia copia se sono installate sia la 1.5.0 sia la 1.5.1 (in inglese)](../duplicate-install.md#english)

La disinstallazione conserva i tuoi dati e rimuove le voci di avvio di QuickText che puntano a questa copia. Nei profili degli utenti disconnessi potrebbe essere necessario rimuoverle manualmente.

`SHA256SUMS.txt` · `certutil -hashfile <file> SHA256` · `gh attestation verify <file> -R rockbenben/QuickText`

L'eseguibile non è firmato con codice, quindi al primo avvio Windows SmartScreen mostrerà un avviso: fai clic su **Maggiori informazioni → Esegui comunque**.


## Dove ti serve

Ovunque tu **digiti la stessa cosa più e più volte su Windows**. Vive nella barra delle applicazioni e funziona in ogni casella di testo (finestre di chat, moduli del browser, editor, client di posta — non è legato a una sola app). È un **gestore di snippet ed espansore di testo in uno**, più ricerca in pinyin, modelli con variabili e immagini.

| Chi                               | Cosa memorizza                                                                                                  |
| --------------------------------- | --------------------------------------------------------------------------------------------------------------- |
| **Assistenza / e-commerce**       | Risposte preconfezionate, risposte standard, testi promozionali, codici QR o foto di prodotto                   |
| **Vendite / business**            | Modelli di email, aperture, preventivi, saluti finali                                                           |
| **Sviluppatori / ops**            | Comandi, configurazioni, JSON, boilerplate (`{...}` emesso alla lettera, mai interpretato)                      |
| **Ufficio / compilazione moduli** | Email, indirizzo, telefono, numeri di documento, modelli di verbali (te lo chiedono, ricordano l'ultimo valore) |
| **HR / amministrazione / legale** | Comunicazioni di onboarding, notifiche standard, disclaimer — locale, offline, adatto a contenuti sensibili     |

> **Prima di metterci dentro qualcosa di sensibile.** Gli snippet sono salvati come **JSON in chiaro**, non cifrati e di proposito: così puoi leggerli, confrontarli e modificarli tu stesso. Per modelli e frasi standard su una macchina che usi solo tu va benissimo. Vuol dire però che un numero di documento o una password messi lì sono leggibili da qualsiasi cosa possa leggere il file — compresi gli altri programmi in esecuzione con il tuo account e il servizio di sincronizzazione, se metti la cartella su Dropbox / OneDrive. Per i segreti veri usa un gestore di password e lascia a QuickText il testo che non ti dispiacerebbe lasciare in vista.

## Tre modi per raggiungerlo — scegli quello che fa per te

Stessa libreria, tre modi per attingervi; combinali liberamente:

| Modo                         | Come attivarlo                                                      | Ideale per                                                |
| ---------------------------- | ------------------------------------------------------------------- | --------------------------------------------------------- |
| 🔍 **Ricerca nel pannello**  | `Ctrl+Shift+8` → digita → Invio                                     | Molti snippet, uso occasionale, sfogliare per scegliere   |
| ⌨️ **Abbreviazione inline**  | Digita semplicemente `;sig` poi Spazio / Tab / Invio                | Frasi fisse ad alta frequenza, senza bisogno del pannello |
| 🧩 **Modello con variabili** | Richiama uno snippet con `{variabili}` tramite uno dei metodi sopra | Email / moduli: un modello, poche parole cambiate         |

- **Anche immagini**: aggiungile dagli appunti o da file, incollate come immagine all'invio; le immagini possono avere abbreviazioni, quindi digiti l'abbreviazione e ottieni la figura (codici QR, firme con logo).
- **Output per singolo snippet**: le frasi di chat si inviano automaticamente dopo l'incolla, gli snippet di codice mai — così non interferiscono.

Tutti i dettagli su abbreviazioni e variabili sono in **Nel dettaglio** qui sotto — le sezioni **Segnaposto** e **Abbreviazioni**.

---

**Nel dettaglio**

## Funziona da subito

Fai doppio clic su **`QuickText.exe`**; vive nella **barra delle applicazioni** (nessun pulsante sulla barra delle applicazioni). Al **primo avvio**:

- inserisce una piccola **libreria iniziale** (due categorie; testi iniziali in inglese, giapponese o cinese — per le altre lingue dell'interfaccia si usa l'inglese) per provarlo subito;
- mostra un fumetto con la scorciatoia di richiamo — predefinita **`Ctrl+Shift+8`**.

- Le icone in alto a destra del pannello: **＋ Nuovo** · **Gestore** (apre l'editor) · **Impostazioni** · **📌 Fissa** (mantiene il pannello aperto dopo un invio, per lanciarne diversi di fila). Vai direttamente al Gestore / alle Impostazioni senza tornare alla barra delle applicazioni.
- Premi `Ctrl+P` per fissare o sganciare il pannello. Quando è fisso, dopo l’uso di un frammento i risultati restano visibili e il testo di ricerca viene selezionato. Scegli un altro risultato o digita una nuova ricerca. `F1` mostra o nasconde le scorciatoie disponibili.

## Aggiungi / modifica il tuo testo

Nel cestino, `Ctrl+F` cerca per nome, testo, abbreviazione o categoria originale. Seleziona per vedere il testo o l’immagine. Con `Ctrl` o `Shift` ripristina più elementi nelle categorie originali. Il pulsante per svuotare è nascosto durante la ricerca. `Esc` cancella la ricerca.

> Anche sostituire o rimuovere immagini richiede il salvataggio. Le vecchie immagini vengono eliminate dopo il salvataggio riuscito; annullare conserva l’originale.

![Gestore: categorie e snippet a sinistra, editor a destra](../images/quicktext-manager.webp)

> Se il salvataggio non riesce, il gestore conserva la bozza e resta sul frammento attuale. La ricerca usa l’ultimo contenuto salvato correttamente. Riprova quando il file è scrivibile. Annullando un’eliminazione, il frammento viene salvato prima di rimuovere la copia dal cestino. In caso di errore, riprova con Ctrl+Z quando il file è scrivibile.

- **Barra delle applicazioni → Apri Gestore** — l'editor completo: categorie e snippet a sinistra, editor a destra. Aggiungi/rinomina/elimina categorie (con un'**etichetta a colori**: 6 colori o nessuno), modifica gli snippet (nome, abbreviazione, corpo, immagine). Trascina per riordinare o spostare tra categorie; `Ctrl+Z` annulla un'eliminazione. Rinominare mantiene la posizione della categoria. Usa ↑ / ↓ per riordinare le categorie o i singoli frammenti. Seleziona più frammenti con Ctrl o Maiusc e scegli o crea una categoria nel menu di spostamento.
- **Barra delle applicazioni → Nuovo dagli appunti** — crea un nuovo snippet dal contenuto attuale degli appunti e lo apre nel Gestore per completarlo (premi **Salva** per scriverlo su disco; chiudendo il Gestore ti verrà chiesto se salvare o scartare).
- **Crea nel pannello** — digita il testo nella casella di ricerca e premi `Ctrl+N` per salvarlo come nuovo snippet (quel testo diventa il corpo; `@categoria …` lo archivia in quella categoria, anche se è vuota) e passare al Gestore per completarlo (`Ctrl+E` modifica quello selezionato).

> **Testo lungo / codice**: il pulsante `⤢` sopra il corpo lo apre in un editor quasi a schermo intero (oppure premi `Ctrl+Shift+Enter` nel corpo); `Esc` o «Fatto» termina la modifica; se hai cambiato qualcosa, chiede prima se salvare o scartare. Con «Abilita segnaposto {variabile}» spuntato, i token vengono **colorati in base al tipo** — le variabili in ciano, i token automatici come `{date}` in ambra, `{snippet:x}` in viola, `{cursor}` in ciano tratteggiato — mentre un nome di snippet scritto male, un formato di data non valido o una parentesi graffa non chiusa ricevono una **sottolineatura ondulata rossa** su cui puoi passare il mouse per vedere il motivo. Tutto questo viene incollato **alla lettera** all'invio, cosa che prima si scopriva solo dopo aver incollato la cosa sbagliata. Passando il mouse su un token di data se ne vede anche un'anteprima del valore risolto. Per il codice, lascia la casella non spuntata: l'evidenziazione è allora completamente disattivata, così un corpo pieno di `{}` resta silenzioso, e la barra di stato si limita a indicare quanti token verranno emessi così come sono. Incluso anche: **Invio mantiene l'indentazione** e **`Tab` indenta un'intera selezione multiriga**.
>
> Usa `Ctrl+Shift+F` nel testo del gestore o `Ctrl+F` nell’editor ingrandito. `Enter` e `Shift+Enter` scorrono i risultati. `Esc` chiude prima la ricerca. Con le variabili attive, la barra inferiore consente di inserire un segnaposto o passare al successivo.
>
> Trascina un’immagine nell’editor o usa un file o gli appunti per aggiungerla o sostituirla. Fai clic per adattarla alla finestra o vederla al 100%. La rimozione conserva il testo.
>
> La finestra ingrandita **mostra sempre i numeri di riga**, e il suo piè di pagina offre un selettore di **formato di codice** — JSON, YAML, XML, HTML, Markdown, SQL, Python, JavaScript/TypeScript, C#, Java, PowerShell, Shell e INI, 13 in totale — che evidenzia la sintassi del corpo e viene ricordato per singolo snippet. **Il testo salvato resta semplice e ciò che viene incollato non cambia.** L'evidenziazione dei segnaposto colora lo sfondo mentre l'evidenziazione della sintassi colora i caratteri, così le due non entrano mai in conflitto: un corpo JSON con `{variables}` al suo interno mostra contemporaneamente la sua struttura e le sue variabili.

## Segnaposto (un modello, molte situazioni) · attivabili per singolo snippet

Si parte dal primo campo vuoto. `Tab` cambia campo e «Prossimo vuoto» salta quelli compilati. L’ultimo valore ha la precedenza. La freccia o `Ctrl+D` ripristina il valore predefinito. Gli elenchi accettano testo libero e i campi possono restare vuoti.

Premi `Ctrl+K` per cercare una categoria nel gestore. Scegli con ↑ / ↓, passa con `Enter` e cancella la ricerca con `Esc`. La ricerca conserva bozza e selezione. **Sposta qui** sposta i frammenti selezionati nel risultato. Usa **…** o il clic destro per cambiare nome, colore o ordine o eliminare la categoria.

Nel gestore, premi `Ctrl+3` per cercare in tutte le categorie per nome, abbreviazione, testo o categoria. Puoi anche applicare i filtri avanzati. Fai clic sul risultato o premi `Enter` per aprirlo nella sua categoria. I pulsanti della riga permettono di aggiungere ai preferiti o spostare solo quel frammento. `Ctrl+3` ripristina la ricerca precedente.

In tutte le categorie, raggruppa per categoria per seguire l’ordine della raccolta. Seleziona tutto accanto all’intestazione spunta solo i risultati del gruppo. Fai clic sul numero di utilizzi o sulla data di modifica per vedere prima i frammenti più usati o appena modificati. Un altro clic inverte l’ordine. Disattiva il raggruppamento per ordinare tutti i risultati insieme senza modificare l’ordine salvato.

Fai clic sul titolo per comprimere o espandere un gruppo, oppure usa il pulsante in alto per tutti. Comprimere un gruppo ne deseleziona i risultati. Seleziona tutto vale solo per i gruppi aperti. Premi `Ctrl+G`, digita parte del nome e scegli con ↑ / ↓. `Enter` apre la categoria al primo risultato. `Esc` torna senza cambiare ricerca o ordine.

Fai clic destro su un risultato per visualizzare, modificare, individuare, aggiungere ai preferiti o spostare solo quel frammento, anche se ne hai selezionati altri. La matita sotto la stella apre la modifica rapida.

Trascina il titolo o il testo sulla categoria di destinazione. Se il risultato è spuntato si spostano tutti quelli spuntati, altrimenti solo quello trascinato. La categoria evidenziata mostra il totale prima e dopo. Premi `Esc` per annullare.

La barra conta solo i frammenti spostati. Espandila per vedere categorie e posizioni originali. Usa **Annulla spostamento** o `Ctrl+Z` nei risultati prima di chiudere la barra, spostare di nuovo, eliminare, ricaricare o chiudere il gestore. La nuova categoria viene mantenuta.

Premi `F1` nella ricerca o nei risultati per le scorciatoie. `Ctrl+Shift+G` attiva o disattiva i gruppi, `Ctrl+↑ / ↓` apre il gruppo vicino e `Ctrl+Enter` cambia la spunta. `Ctrl+Shift+A` seleziona i risultati espansi, `Ctrl+Shift+D` cambia i preferiti e `Ctrl+M` sposta la selezione. `F6` alterna ricerca ed elenco. Nell’elenco usa `Space` per spuntare, `Ctrl+A` per selezionare tutto e `Delete` per confermare l’eliminazione. Nell’elenco, `Shift+↑ / ↓` estende o riduce l’intervallo selezionato.

Fai clic sull’icona di anteprima o premi `Ctrl+Space` nella ricerca per vedere il testo completo o l’immagine. Usa `F2` per modificare, `Ctrl+PageUp` / `Ctrl+PageDown` per scorrere i risultati, `Ctrl+S` per salvare ed `Esc` per tornare. I frammenti che non corrispondono più scompaiono dai risultati.

Spunta singoli risultati o seleziona tutti quelli attuali. Passa il puntatore sul conteggio per vedere le categorie di origine. La barra in basso permette di spostarli, aggiungerli ai preferiti o rimuoverli se sono tutti preferiti. I risultati nascosti dai filtri vengono deselezionati. Lo spostamento ignora i frammenti già a destinazione.

Prima di eliminare, verifica nomi e quantità per categoria. Annullando l’eliminazione riporti tutto il gruppo nelle categorie e posizioni originali. Ripristina… mostra solo questo gruppo per riportare i frammenti scelti nelle categorie originali. Gli altri restano nel cestino.

Nel gestore fai clic sulla stella per cambiare i preferiti. Il clic destro aggiunge la selezione o la rimuove se è già tutta nei preferiti. `Ctrl+1` mostra i nove frammenti più usati e `Ctrl+2` tutti i preferiti. Cerca per categoria, nome, abbreviazione o testo e apri il risultato nella sua categoria. `Esc` cancella la ricerca e poi torna alle categorie.

Apri i filtri avanzati con `Ctrl+Shift+L` per combinare tipo, preferiti e utilizzo con la ricerca. Controlla il conteggio e premi `Enter` per mostrare i risultati o `Esc` per annullare. La × azzera i filtri mantenendo la ricerca. Categorie, recenti e preferiti hanno filtri separati nella finestra. Il filtro di inattività di 30 giorni esclude i frammenti mai usati.

Nel gestore, **Ordina** si applica a categorie, recenti e preferiti. Scegli utilizzi, ultimo utilizzo o modifica per vedere il valore su ogni riga. Riapri il menu per invertire l’ordine. Cambia solo la vista della finestra. Puoi ancora spostare frammenti tra categorie. Per riordinare a mano ripristina l’ordine predefinito e cancella il filtro.

Nel gestore, premi `Ctrl+N` per creare, `Ctrl+D` per duplicare e `F2` per rinominare. La copia segue l’originale e conserva contenuto e impostazioni di uscita senza abbreviazione. Se il nome esiste già, accetta il suggerimento o mantieni il tuo.

Spunta più frammenti. Fai clic sul conteggio per verificare la selezione e deselezionare singole righe. Scegli una destinazione oppure controlla categoria, numero e nomi prima di spostarli nel cestino. La × della barra mantiene selezionato solo il frammento in modifica.

Dopo l’eliminazione, categoria e nomi appaiono sotto l’editor. Fai clic su **Annulla** o premi `Ctrl+Z` fuori da una casella di testo per ripristinare tutto l’ultimo gruppo eliminato. Per gli elementi precedenti usa il cestino accanto. Alla chiusura viene selezionato il primo frammento dell’ultimo gruppo ripristinato.

Trascina la maniglia a sei punti sulla metà superiore o inferiore di una riga per inserire prima o dopo. La linea e l’intestazione indicano la posizione. Rilascia una riga selezionata su una categoria evidenziata o un risultato della ricerca di categorie per spostare la selezione in ordine. Cancella il filtro dei frammenti per riordinare.

Nel gestore, Ctrl+S salva e Ctrl+F seleziona il testo del filtro. Il filtro cerca solo nella categoria corrente. Cancellarlo mantiene la selezione multipla e la bozza. L’avviso delle modifiche non salvate resta fino al salvataggio o all’annullamento, anche se il salvataggio fallisce.

In alto trovi categoria, nome e posizione. Usa le frecce o `Ctrl+PageUp` e `Ctrl+PageDown` per scorrere i risultati filtrati. Accanto a Salva trovi i campi modificati. Quando cambi frammento puoi salvare, scartare le modifiche o annullare.

L’elenco del gestore mostra la prima riga del testo e, se impostata, l’abbreviazione con il prefisso. Usa × per cancellare la ricerca del pannello o il filtro del gestore; cancellare il filtro mantiene la bozza corrente. Gli elenchi condividono l’altezza disponibile e i comandi delle immagini vanno a capo nelle finestre strette.

Limita la ricerca a nome, testo o abbreviazione. L’anteprima mostra il passaggio trovato nel testo. Puoi selezionare tutti i risultati correnti o mantenerne uno solo. Premi `Esc` nella casella di ricerca per cancellare la query.

I segnaposto sono un **interruttore per singolo snippet**: spunta "**Abilita segnaposto {variabile}**" nell'editor del Gestore e i token qui sotto vengono risolti all'invio; **lasciato non spuntato (l'impostazione predefinita), il corpo viene inviato alla lettera** — codice, script e JSON pieni di `{...}` letterali non vengono mai interpretati per errore né generano richieste.

> In aggiornamento: i segnaposto erano sempre attivi. Il primo avvio dopo l'aggiornamento spunta automaticamente l'interruttore per gli **snippet esistenti** il cui corpo contiene `{...}`, così nulla cambia comportamento; togli la spunta nel Gestore per quelli che sono effettivamente codice.

Quando abilitati, questi segnaposto vengono risolti all'invio:

| Segnaposto                     | Cosa fa                                                                                                                                                                                                                                                                            |
| ------------------------------ | ---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| `{name}` (qualsiasi etichetta) | **Ti chiede di compilarlo** prima di incollare; **ricorda il tuo ultimo valore** così le ripetizioni non lo richiedono di nuovo                                                                                                                                                    |
| `{name:John}`                  | Variabile con un **valore predefinito**, precompilato nella richiesta                                                                                                                                                                                                              |
| `{env\|dev\|test\|prod}`       | Variabile con **opzioni** — la richiesta mostra un menu a discesa (la prima opzione funge anche da predefinita; la digitazione libera è comunque consentita)                                                                                                                       |
| `{clipboard}`                  | Inserisce il contenuto attuale degli appunti                                                                                                                                                                                                                                       |
| `{cursor}`                     | Lascia il cursore in questo punto dopo l'incolla (elimina anche l'Invio automatico)                                                                                                                                                                                                |
| `{date}` `{time}` `{datetime}` | Inserisce la data/ora attuale; supporta scostamenti come `{date+7}` (7 giorni dopo) e formati personalizzati come `{date=yyyy-MM-dd}` / `{time=HH:mm:ss}`, combinabili con gli scostamenti: `{date+7=MM-dd}`. Funzionano anche gli alias cinesi `{日期}` / `{时间}` / `{日期时间}` |
| `{uuid}` `{random}`            | Valori casuali: un UUID / 6 cifre, nuovi a ogni occorrenza                                                                                                                                                                                                                         |
| `{snippet:name}`               | **Incorpora inline il corpo di un altro snippet** (fino a 3 livelli di profondità, a prova di ciclo) — tieni le firme condivise in un unico posto                                                                                                                                  |

Esempio: una firma `Best regards,\n{name}` (con i segnaposto abilitati) → chiede il nome all'invio → incolla la firma completa.

## Abbreviazioni (si espandono mentre digiti, nessun pannello) · opzionale

Assegna a uno snippet un'**abbreviazione** per espanderlo direttamente in qualsiasi casella di testo. Il **prefisso di attivazione** si imposta una volta nelle Impostazioni (predefinito `;`):

1. Nel Gestore, digita solo l'**abbreviazione vera e propria** — ad es. `sig` per la tua firma. Il prefisso viene aggiunto automaticamente (non ridigitarlo); il campo mostra davanti il prefisso attuale `;`. Le impostazioni mostrano l’anteprima del prefisso. Fai clic sul numero di conflitti accanto al filtro per trovare i duplicati in tutte le categorie. Salva dopo aver applicato un suggerimento.
2. In qualsiasi casella di testo digita **`;sig`** (= prefisso + abbreviazione) poi **Spazio / Tab / Invio** → elimina `;sig` ed espande il corpo (un `{segnaposto}` chiede prima quando quello snippet ha i segnaposto abilitati).
3. **Errore di battitura?** Premi **Backspace subito dopo** l'espansione per riportarla a `;sig` (stessa finestra, entro 5 s).

Dettagli: la corrispondenza è **senza distinzione tra maiuscole e minuscole** (`;SIG` si attiva con BlocMaiusc attivo); un errore di battitura corretto con Backspace si espande comunque; due snippet che condividono un'abbreviazione ricevono un **avviso inline** nel Gestore; e il menu della barra delle applicazioni ha un interruttore a un clic **"Sospendi espansione"** (per demo/giochi).

> **A proposito del prefisso:** il prefisso (predefinito `;`) evita che la digitazione ordinaria / il pinyin attivino per errore un'abbreviazione nuda. Cambialo in **Impostazioni → Abbreviazioni → Prefisso di attivazione** (in `,`, `:`, …) oppure **lascialo vuoto**. Un'abbreviazione con prefisso è auto-delimitante e si attiva anche se attaccata al testo precedente (es. `thx;sig`); senza prefisso si attiva solo come parola a sé (mai come coda di una più lunga come `graf`). Puoi anche disabilitare le abbreviazioni per singola app (una lista di esclusione, es. `cmd.exe; putty.exe`) o disattivarle del tutto.

Con le abbreviazioni attive, puoi continuare a digitare normalmente i caratteri accentati tramite i tasti morti, come Š, Č e Ř in ceco.

## Output e impostazioni comuni (Barra delle applicazioni → Impostazioni)

La barra laterale mostra le impostazioni più usate sotto ogni categoria. Se la finestra è bassa, passa il puntatore sulla categoria per visualizzarle. Le modifiche non salvate vengono conservate quando cambi categoria. La finestra è ridimensionabile; sugli schermi bassi il contenuto scorre e Salva rimane visibile. Usa le frecce nella barra laterale o Ctrl+Tab per cambiare categoria.

> La sola copia negli appunti vale anche per le abbreviazioni. Cambiare finestra durante l’output annulla le pressioni dei tasti in attesa. L’avvio con privilegi elevati richiede un account amministratore. L’attivazione può richiedere l’approvazione UAC dello stesso account. Anche in modalità portatile, l’attività resta su questo PC.

- **Output** Scegli tra incolla direttamente (predefinito), copia soltanto (incolla con `Ctrl+V`) e incolla con Invio. Invio globale vale solo nel pannello di ricerca. Se impostato nel gestore per un frammento, vale anche per la sua abbreviazione. Un segnaposto del cursore attivo impedisce Invio. Clic singolo e ripristino degli appunti sono indipendenti.
- **Posizione del pannello** — segui la finestra attiva (predefinito) / segui il cursore di testo / ricorda l'ultima posizione.
- **Metodo di richiamo (scegline uno)** — ① **combinazione di tasti**: clicca la casella e premi una nuova combinazione (i tasti normali richiedono `Ctrl`/`Alt`/`Shift`/`Win`; i tasti funzione **`F1`–`F24` funzionano da soli**); oppure ② **tocca un modificatore**: **tocco singolo o doppio di un modificatore** (es. `Ctrl` destro, `Shift` destro) per richiamare (un modificatore da solo non può essere una normale scorciatoia, quindi viene rilevato tramite tocco). Scegliendo il tocco si disabilita la combinazione — le due si escludono a vicenda, così è sempre chiaro quale è attiva.
  Fai clic sul campo per registrare e premi `Esc` per annullare. Puoi ripristinare la scorciatoia di apertura o cancellare quella di acquisizione rapida. In caso di conflitto, prova un’altra scorciatoia o modifica l’assegnazione. Salva per applicare.
- **Scorciatoia di cattura** — seconda combinazione opzionale che **salva silenziosamente gli appunti come nuovo snippet** (riscontro tramite fumetto, nessuna finestra). Nel menu dell’area di notifica, scegli **Salva subito il testo degli appunti** per salvare direttamente o **Nuovo dagli appunti…** per modificare prima il testo.
- **Cartella dati** — puntala su un'unità di sincronizzazione; **esporta / importa backup** (zip, convalidato con conferma di sovrascrittura); **backup automatico** giornaliero su questo computer (mantenuti i 10 più recenti, accesso alla cartella con un clic).
- **Lingua** — **18 lingue**: English · 简体中文 · 繁體中文 · 日本語 · 한국어 · Español · Português · Français · Deutsch · Italiano · Русский · Tiếng Việt · ไทย · Bahasa Indonesia · हिन्दी · বাংলা · العربية (RTL) · Türkçe, cambiate all'istante. **Avvio con Windows** opzionale, anche **come amministratore all'accesso** (approvazione UAC una sola volta all'attivazione, poi non più).
- **Tema** — scuro (predefinito) / chiaro / segui Windows, si applica subito, senza riavvio.
- **Controlla aggiornamenti** — disattivato per impostazione predefinita; se attivo, si connette a GitHub all'avvio per verificare e scaricare una nuova versione sul disco locale (non sostituisce il programma in esecuzione; l'unica volta in cui va online). «Controlla ora» lo esegue su richiesta.

## Riepilogo scorciatoie da tastiera

Il menu dell’area di notifica mostra le scorciatoie configurate. Fai clic destro su un risultato per copiarlo, aggiungerlo ai preferiti, modificarlo o creare un frammento. Nel gestore puoi duplicare un frammento o spostare o eliminare una selezione con il clic destro.

| Azione                                       | Tasti                                                        |
| -------------------------------------------- | ------------------------------------------------------------ |
| Richiama / chiudi pannello                   | `Ctrl+Shift+8` (configurabile) / `Esc`                       |
| Seleziona / cambia categoria / scelta rapida | `↑↓` / `←→` / `Alt+1–9`                                      |
| Invia                                        | `Enter` o doppio clic su un frammento (singolo clic opzionale)               |
| Aggiungi / rimuovi dai preferiti             | `Ctrl+D`                                                     |
| Crea / modifica nel pannello                 | `Ctrl+N` / `Ctrl+E`                                          |
| Anteprima: espandi / comprim                 | `Ctrl+Space` (quando è presente un’anteprima)                |
| Annulla eliminazione (Gestore)               | `Ctrl+Z`                                                     |
| Abbreviazione: attiva / annulla              | digita abbr + Spazio·Tab·Invio / Backspace dopo l'espansione |

---

## Funzionalità in breve

- **Richiamo**: scorciatoia globale — una **combinazione di tasti** (i tasti funzione funzionano come singolo tasto) o **tocco singolo/doppio di un modificatore** (es. Ctrl destro), **scegline uno**; il pannello segue la finestra attiva / il cursore di testo / la posizione memorizzata; i pulsanti della riga superiore vanno a **Nuovo / Gestore / Impostazioni**; fissalo per inviarne diversi di fila; trascina e ridimensiona con dimensione memorizzata.
- **Ricerca**: nome / pinyin / iniziali / abbreviazione / corpo, evidenziati; **parità risolta dalla frequenza d'uso (frecency)**; `@categoria parole chiave` restringe la ricerca a una categoria (il solo `@categoria` la sfoglia).
- **Contenuto**: testo semplice (multiriga, caratteri speciali, emoji senza perdite), segnaposto (valori predefiniti / menu a discesa di opzioni / annidamento di snippet / formati data personalizzati / uuid / random — **attivabili per singolo snippet**), **immagini** (dagli appunti o da file, incollate come immagine all'invio; **anche le immagini possono avere abbreviazioni** — digita l'abbreviazione, ottieni l'immagine).
- **Abbreviazioni**: attivazione con terminatore, richiesta variabili, annullamento con una pressione, correzione errori con Backspace, senza distinzione maiuscole/minuscole, conservazione accenti con tasti morti, il clic interrompe il token, avviso di duplicati, lista di esclusione per app, **sospensione a un clic dalla barra delle applicazioni**.
- **Output**: incolla direttamente / solo copia; Invio automatico opzionale, ripristino appunti, invio con singolo clic; **sovrascrittura output per singolo snippet**; scorciatoia di cattura (appunti → snippet con una pressione).
- **Gestore**: **editor del corpo spazioso** (`⤢ Ingrandisci` lo apre in una finestra propria; le modifiche non salvate vengono sempre confermate: alla chiusura e passando a un altro elemento), **evidenziazione dei segnaposto** (colorata in base al tipo; riferimenti a snippet inesistenti / formati di data non validi / parentesi graffe non chiuse vengono sottolineati in rosso ondulato con il motivo al passaggio del mouse; nulla viene evidenziato quando i segnaposto sono disattivati — lo indica invece la barra di stato), **adatto al codice** (la finestra ingrandita mostra sempre i numeri di riga e offre 13 formati di codice per l'evidenziazione della sintassi; Invio mantiene l'indentazione, `Tab` indenta una selezione multiriga, modalità senza a capo), colori di categoria (6 o nessuno), trascinamento per riordinare / spostare, **spostamento / eliminazione in blocco multiselezione** (selezione con Ctrl / Shift, poi clic destro), annullamento eliminazione, **cestino (ripristino a 30 giorni, con anteprima del corpo)**, avviso di abbreviazioni duplicate, statistiche d'uso, riscontro al salvataggio.
- **Dati**: JSON locale, ricaricamento a caldo (unisce automaticamente le modifiche esterne / la sincronizzazione), avviso di conflitto di sincronizzazione, esporta / importa backup, **backup automatico giornaliero (10 conservati)**, avvio con Windows (facoltativamente come amministratore).
- **Localizzazione**: **18 lingue dell'interfaccia** (cinese semplificato / tradizionale, inglese, 日本語, 한국어, Español, Français, Deutsch, Русский, العربية …) con **rispecchiamento da destra a sinistra per l'arabo**, cambiate dal vivo nelle Impostazioni. Temi scuro e chiaro (o segui Windows), anche questi al volo.
- **Robustezza**: istanza singola (un secondo avvio richiama il pannello di ricerca invece di installare due volte gli hook); la CI esegue i test più un controllo rapido della finestra a ogni push e pubblica un programma di installazione x64 e quattro ZIP portabili (x64/ARM64, con o senza runtime) sui tag `v*`.

## Dati e sincronizzazione

In Impostazioni → Dati scegli il backup per data e dimensione. Per migrare, esporta lo ZIP fuori dalla libreria, salva la nuova cartella e importa. Verifica contenuto e destinazione prima di sovrascrivere.

> Un indice illeggibile blocca le scritture. L’importazione verifica categorie e immagini; un’esportazione fallita conserva il backup precedente. Se il cambio di cartella fallisce, il percorso precedente resta attivo.

Cartella dati (predefinita `Documents\QuickText`, modificabile nelle Impostazioni, può puntare a un'unità di sincronizzazione):

```text
<cartella dati>/
  ├─ index.json        # ordine delle categorie + nome file e colore di ciascuna categoria
  ├─ <category>.json   # gli snippet in quella categoria (Snippet[])
  ├─ trash.json        # snippet eliminati temporaneamente (rimossi automaticamente dopo 30 giorni)
  └─ images/           # file immagine per gli snippet con immagine
```

- `Snippet`: `{ Id, Name, Abbr, Body, UseVariables, OutputMode, ImagePath, CodeFormat?, UpdatedAt }` (`IsImage` è derivato da `ImagePath` e viene scritto anch'esso; le chiavi vengono lette senza distinzione tra maiuscole e minuscole).
- **Scritture atomiche** (`*.tmp` → `File.Replace`) così una sincronizzazione non legge mai un file scritto a metà; ricaricamento a caldo con `FileSystemWatcher` (raggruppato), con protezione dalle proprie scritture.
- Lo stato locale del computer resta **fuori dalla cartella di sincronizzazione**: le impostazioni in `%APPDATA%\QuickText\settings.json`, i conteggi d'uso / preferiti in `%APPDATA%\QuickText\usage.stats` (cambiano a ogni invio ed entrerebbero in conflitto tra computer), i backup automatici giornalieri in `%APPDATA%\QuickText\backups\`.
- **Salva i dati accanto all’app** — **Impostazioni → Salva i dati accanto all’app** — inserisce un marcatore `QuickText.portable` accanto a `QuickText.exe` e **si applica al riavvio successivo** (il primo avvio portatile porta con sé le tue impostazioni e i dati d'uso, così non devi riconfigurare). Impostazioni, dati d'uso, backup e la libreria predefinita vivono quindi sotto `<cartella exe>\Data\`. La versione installata usa la voce Run dell’utente corrente e lo ZIP portatile usa un collegamento nella cartella Esecuzione automatica. L’avvio come amministratore usa un’attività di accesso locale dello stesso account. Dopo uno spostamento, ripara l’avvio dalle impostazioni.

## Marchio

Le risorse si trovano in `assets/branding/`: `quicktext-mark.svg` (primario), `quicktext-mark-mono.svg` (monocromatico), `quicktext.ico` (16–256, icona app / barra delle applicazioni), `quicktext-256.png`, `quicktext-social.png` (og:image 1200×630), `quicktext-social-2x.png` (2400×1260 @2x), `brand.html` (scheda del marchio). Il marchio è un **cursore I-beam di testo** su una tessera color menta accanto a un blocco ambra di testo appena inserito — "text▮", ovvero mettere il tuo testo al cursore. Palette "terminal dusk": menta (l'accento dell'app `#3DC2A0`) + ambra `#F2B457` su inchiostro tendente al teal; un wordmark sans abbinato al monospazio Cascadia Code.

## Architettura

Core puro (nessun Win32, testabile a unità) tenuto separato da Win32/UI.

| Progetto                     | Contenuti                                                                                                                                                                                                            |
| ---------------------------- | -------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| `src/QuickText.Core`         | `Models`, `Persistence` (`Store`, `UsageStore`, `JsonConfig`), `Search` (`SearchIndex`), `Abbr` (`AbbrMatcher`), `Snippets` (`Placeholders`), `Pinyin`, `Settings`, `Localization` (.resx, 18 lingue)                |
| `src/QuickText.App`          | UI WPF (`SearchPanel` / `ManagerWindow` / `SettingsWindow` / `AppDialog` / `VariablesDialog`), `Ui/Theme.xaml` (tema scuro), `Interop` (`GlobalHotkey`, `KeyboardHook`, `PasteEngine`, `Autostart`, `NativeMethods`) |
| `tests/QuickText.Core.Tests` | Test unitari del Core (xUnit)                                                                                                                                                                                        |

**`tests/QuickText.App.Tests`** — Test Windows/WPF isolati per salvataggio, ripristino, cambio libreria, layout, traduzione della tastiera e interazione con il sistema.

## Compilazione ed esecuzione

```bash
dotnet build QuickText.sln -c Debug
dotnet test --project tests/QuickText.Core.Tests -c Release
dotnet test --project tests/QuickText.App.Tests -c Release
dotnet run  --project src/QuickText.App        # o esegui QuickText.exe sotto bin
```

Pubblica una build portatile a file singolo (win-x64 / win-arm64):

```bash
dotnet publish src/QuickText.App -c Release -p:PublishProfile=win-x64
dotnet publish src/QuickText.App -c Release -p:PublishProfile=win-x64-needs-dotnet10
dotnet publish src/QuickText.App -c Release -p:PublishProfile=win-arm64
dotnet publish src/QuickText.App -c Release -p:PublishProfile=win-arm64-needs-dotnet10
```

Richiede l'SDK .NET 10. Solo Windows (scorciatoia globale Win32 / hook della tastiera / appunti).

## Informazioni sul 365 Open Source Plan

Progetto **#023** del [365 Open Source Plan](https://github.com/rockbenben/365opensource) — una persona + l'IA, oltre 300 progetti open source in un anno.

[Proponi la tua idea →](https://365.aishort.top/) · [Discord](https://discord.gg/PZTQfJ4GjX) · [Telegram](https://t.me/aishort_top)
