<img align="right" src="../../assets/branding/quicktext-256.png" width="64" alt="QuickText">

# QuickText

<em>ein Snippet-Manager und Textexpander im Windows-Infobereich.</em>

[⬇ Neueste Version herunterladen (Releases)](https://github.com/rockbenben/QuickText/releases/latest) · Windows · x64 Installer · x64/ARM64 Portable

<details>
<summary>Sprachen</summary>

[English](../../README.md) · [简体中文](../../README.zh.md) · [繁體中文](README.zh-Hant.md) · [日本語](README.ja.md) · [한국어](README.ko.md) · [Español](README.es.md) · [Português](README.pt.md) · [Français](README.fr.md) · **Deutsch** · [Italiano](README.it.md) · [Русский](README.ru.md) · [Tiếng Việt](README.vi.md) · [ไทย](README.th.md) · [Bahasa Indonesia](README.id.md) · [हिन्दी](README.hi.md) · [বাংলা](README.bn.md) · [العربية](README.ar.md) · [Türkçe](README.tr.md)

</details>

![Panel über jedem Fenster aufrufen, ein paar Buchstaben tippen — das Snippet landet an der Cursorposition](../images/quicktext-demo.webp)

**Schluss damit, dasselbe zweimal zu tippen.** QuickText sitzt im Windows-Infobereich: Speichere den Text, den du immer wieder brauchst — E-Mail, Adressen, Signaturen, Vorlagen, Standardantworten, Bilder — einmal ab, und tippe dann in **jedem beliebigen Eingabefeld** ein paar Tasten oder ein Kürzel, und er landet genau an deiner Cursorposition. Mehrzeilig, Sonderzeichen und Emojis bleiben Zeichen für Zeichen erhalten.

- WPF / .NET 10, portable Einzeldatei-Exe, **kein Konto, standardmäßig offline** — nur die optionale Update-Prüfung kontaktiert GitHub.
- Die Daten liegen als **lokales JSON** in deinem eigenen Ordner — leg ihn in Dropbox / OneDrive / ein NAS, um zu synchronisieren.
- Dunkles und helles Design (oder Windows folgen), **18 Oberflächensprachen** (mit Rechts-nach-links-Spiegelung für Arabisch), Einstellungen greifen sofort.

## In 30 Sekunden erklärt

An **jedem Ort, an dem du tippen kannst** — sagen wir, du brauchst deine E-Mail-Adresse in einem Chat-Fenster:

1. **Aufrufen** — drücke `Ctrl+Shift+8`; das Panel erscheint über dem aktiven Fenster. Lass die Tasten los und drücke die Kombination erneut, um das Panel auszublenden.
2. **Suchen** — tippe ein paar Buchstaben; Treffer werden hervorgehoben. Es durchsucht Name, Pinyin (voll + Initialen), Kürzel und Text. Passt nur der Text, zeigt die Ergebniszeile die passende Zeile an.
3. **Enter** — die E-Mail wird **genau dort eingefügt, wo dein Cursor war**. Fertig.

- Tippe nichts, um nach Kategorie zu blättern, mit `Zuletzt` / `Favoriten` oben angeheftet; die am häufigsten genutzten **wandern automatisch nach oben**. Eine leere Kategorie zeigt die Leermeldung und die Schaltfläche „Baustein anlegen“, die den neuen Baustein dort ablegt; Zeilen-Hinweise in der Fußzeile entfallen.
- `↑↓` bewegen · `←→` Kategorie wechseln · `Alt+1–9` Schnellauswahl · Doppelklick auf einen Textbaustein zum Senden · `Esc` zum Schließen.
- Mit `Ctrl+F` den Suchtext markieren und mit `Alt+↓` die Kategorien öffnen. Die Auswahl beschränkt die Suche auf eine Kategorie, auch bei Namen mit Leerzeichen. Bei keinem Treffer mit denselben Begriffen überall suchen oder mit `Enter` einen Textbaustein in der gewählten Kategorie anlegen.
- Beim Durchsuchen der Kategorien zeigt `Ctrl+1` die 9 meistgenutzten Textbausteine und `Ctrl+2` alle Favoriten. Klicke auf den Stern neben einem Eintrag oder drücke `Ctrl+D`, um ihn zu den Favoriten hinzuzufügen oder daraus zu entfernen.
- Treffer im Text zeigen das Suchwort im Kontext. Mit `Ctrl+Space` die Vorschau aufklappen, mit `Page Up` / `Page Down` durch lange Texte blättern oder das Bild über die Vorschauleiste in voller Größe öffnen.
- Jede Zeile zeigt die Aktion an (Kopieren, Einfügen oder Einfügen mit Enter), die Fußzeile die der Auswahl. Ohne Ziel wird nur kopiert. Im angehefteten Fenster erscheint kurz das Ergebnis.
- Während der Texteingabe mit einem IME verarbeitet dieser die Taste `Enter`. Drücke nach Abschluss der Eingabe `Enter`, um den ausgewählten Treffer zu senden.

## Download

[↓ QuickText](https://github.com/rockbenben/QuickText/releases/latest) · Windows x64 / ARM64

| Paket | Laufzeit |
| --- | --- |
| `QuickText-<tag>-setup.exe` — Installationspaket (x64) | enthalten |
| `QuickText-<tag>-win-x64.zip` — Portabel | enthalten |
| `QuickText-<tag>-win-arm64.zip` — Portabel | enthalten |
| `QuickText-<tag>-win-x64-needs-dotnet10.zip` — Kompakt | [.NET 10 Desktop Runtime](https://dotnet.microsoft.com/download/dotnet/10.0) (x64) |
| `QuickText-<tag>-win-arm64-needs-dotnet10.zip` — Kompakt | [.NET 10 Desktop Runtime](https://dotnet.microsoft.com/download/dotnet/10.0) (ARM64) |

Neue Installationen gelten standardmäßig für den aktuellen Benutzer. Beim Upgrade bleibt die Installation für den aktuellen Benutzer oder für alle Benutzer erhalten. [Alte Installation entfernen, wenn 1.5.0 und 1.5.1 gleichzeitig installiert sind (Englisch)](../duplicate-install.md#english)

Bei der Deinstallation bleiben deine Daten erhalten. QuickText-Autostarteinträge für diese Kopie werden entfernt. In Profilen abgemeldeter Benutzer müssen Autostarteinträge gegebenenfalls manuell entfernt werden.

`SHA256SUMS.txt` · `certutil -hashfile <file> SHA256` · `gh attestation verify <file> -R rockbenben/QuickText`

Die EXE ist nicht signiert, daher warnt Windows SmartScreen beim ersten Start: Klicke auf **Weitere Informationen → Trotzdem ausführen**.


## Wo du es einsetzt

Überall, wo du **unter Windows immer wieder dasselbe tippst**. Es lebt im Infobereich und funktioniert in jedem Eingabefeld (Chat-Fenster, Browser-Formulare, Editoren, Mail-Programme — nicht an eine App gebunden). Es ist **Snippet-Manager und Textbaustein-Tool in einem**, dazu Pinyin-Suche, Variablenvorlagen und Bilder.

| Wer                            | Was sie speichern                                                                                                      |
| ------------------------------ | ---------------------------------------------------------------------------------------------------------------------- |
| **Support / E-Commerce**       | Standardantworten, Musterantworten, Werbetexte, QR-Codes oder Produktfotos                                             |
| **Vertrieb / Business**        | E-Mail-Vorlagen, Gesprächseinstiege, Angebote, Grußformeln                                                             |
| **Entwickler / Ops**           | Befehle, Konfiguration, JSON, Boilerplate (`{...}` wird wortwörtlich ausgegeben, nie interpretiert)                    |
| **Büro / Formulare ausfüllen** | E-Mail, Adresse, Telefon, Ausweisnummern, Vorlagen für Besprechungsnotizen (fragen dich, merken sich den letzten Wert) |
| **HR / Verwaltung / Recht**    | Onboarding-Hinweise, Standardbenachrichtigungen, Haftungsausschlüsse — lokal, offline, geeignet für sensible Inhalte   |

> **Bevor Sie Sensibles hineinschreiben.** Snippets werden als **Klartext-JSON** gespeichert, bewusst unverschlüsselt — so können Sie die Datei selbst lesen, diffen und bearbeiten. Für Vorlagen und Textbausteine auf einem Rechner, den nur Sie nutzen, ist das in Ordnung. Es heißt aber auch: Eine Ausweisnummer oder ein Passwort darin ist für alles lesbar, was die Datei lesen kann — auch für jedes andere Programm unter Ihrem Konto und für den Sync-Anbieter, wenn der Ordner in Dropbox / OneDrive liegt. Für echte Geheimnisse nehmen Sie einen Passwortmanager und lassen QuickText den Text, der ruhig offen herumliegen darf.

## Drei Wege, es zu erreichen — nimm den passenden

Dieselbe Bibliothek, drei Wege, daraus abzurufen; kombiniere sie frei:

| Weg                     | Wie ausgelöst                                                    | Am besten für                                                 |
| ----------------------- | ---------------------------------------------------------------- | ------------------------------------------------------------- |
| 🔍 **Panel-Suche**      | `Ctrl+Shift+8` → tippen → Enter                                  | Viele Snippets, gelegentliche Nutzung, Auswahl durch Blättern |
| ⌨️ **Inline-Kürzel**    | Tippe einfach `;sig`, dann Leertaste / Tab / Enter               | Häufige feste Textbausteine, kein Panel nötig                 |
| 🧩 **Variablenvorlage** | Rufe ein Snippet mit `{variables}` über einen der beiden Wege ab | E-Mail / Formulare: eine Vorlage, ein paar Wörter geändert    |

- **Auch Bilder**: aus Zwischenablage oder Datei hinzufügen, beim Senden als Bild eingefügt; Bilder können Kürzel haben, also tippe das Kürzel und erhalte das Bild (QR-Codes, Logo-Signaturen).
- **Ausgabe pro Snippet**: Chat-Textbausteine werden nach dem Einfügen automatisch abgeschickt, Code-Snippets niemals — sie stören nicht.

Alle Details zu Kürzeln und Variablen findest du weiter unten unter **Im Detail** — in den Abschnitten **Platzhalter** und **Kürzel**.

---

**Im Detail**

## Funktioniert sofort

Doppelklicke **`QuickText.exe`**; es lebt im **System-Infobereich** (keine Taskleisten-Schaltfläche). Beim **ersten Start**:

- legt es eine kleine **Starter-Bibliothek** an (zwei Kategorien; Starttexte auf Englisch, Japanisch oder Chinesisch — andere Oberflächensprachen erhalten Englisch), damit du es sofort ausprobieren kannst;
- zeigt es eine Sprechblase mit dem Aufruf-Hotkey — Standard **`Ctrl+Shift+8`**.

- Die Symbole oben rechts im Panel: **＋ Neu** · **Manager** (den Editor öffnen) · **Einstellungen** · **📌 Anheften** (das Panel nach dem Senden offen halten, um mehrere hintereinander abzufeuern). Spring direkt zum Manager / zu den Einstellungen, ohne über den Infobereich zu gehen.
- Mit `Ctrl+P` kannst du das Fenster anheften oder lösen. Bei angeheftetem Fenster bleiben die Treffer nach dem Einfügen sichtbar und der Suchtext wird markiert. Wähle den nächsten Treffer oder tippe eine neue Suche ein. `F1` blendet die verfügbaren Tastenkürzel ein oder aus.

## Deinen Text hinzufügen / bearbeiten

Im Papierkorb sucht `Ctrl+F` nach Name, Inhalt, Kürzel oder ursprünglicher Kategorie. Einträge zeigen eine Text- oder Bildvorschau. Mit `Ctrl` oder `Shift` mehrere Einträge in ihre ursprünglichen Kategorien zurückholen. Beim Filtern ist „Leeren“ ausgeblendet. `Esc` löscht die Suche.

> Auch das Ersetzen und Entfernen von Bildern muss gespeichert werden. Alte Bilder werden erst nach erfolgreichem Speichern entfernt; Verwerfen behält das Original.

![Manager: Kategorien und Snippets links, Editor rechts](../images/quicktext-manager.webp)

> Wenn das Speichern fehlschlägt, behält der Manager den Entwurf und bleibt beim aktuellen Eintrag. Die Suche verwendet den zuletzt erfolgreich gespeicherten Inhalt. Sobald die Datei wieder beschreibbar ist, können Sie erneut speichern. Beim Rückgängigmachen wird der Eintrag zuerst gespeichert und danach die Papierkorbkopie entfernt. Bei einem Fehler können Sie Strg+Z erneut drücken, sobald die Datei beschreibbar ist.

- **Infobereich → Manager öffnen** — der vollständige Editor: Kategorien und Snippets links, Editor rechts. Kategorien hinzufügen/umbenennen/löschen (mit einer **Farbmarkierung**: 6 Farben oder keine), Snippets bearbeiten (Name, Kürzel, Text, Bild). Zum Umsortieren oder Verschieben zwischen Kategorien ziehen; `Ctrl+Z` macht ein Löschen rückgängig. Umbenennen lässt die Kategorie an ihrer Stelle. Mit ↑ / ↓ lassen sich Kategorien oder einzelne Textbausteine verschieben. Mit Strg oder Umschalt mehrere auswählen und im Verschiebemenü eine Kategorie wählen oder anlegen.
- **Infobereich → Neu aus Zwischenablage** — erstellt ein neues Snippet aus dem aktuellen Inhalt der Zwischenablage und öffnet es im Manager zum Fertigstellen (auf **Speichern** klicken, um es auf den Datenträger zu schreiben; beim Schließen des Managers wirst du gefragt, ob gespeichert oder verworfen werden soll).
- **Im Panel erstellen** — tippe den Text ins Suchfeld und drücke `Ctrl+N`, um ihn als neuen Baustein zu speichern (dieser Text wird der Inhalt; `@Kategorie …` legt ihn in dieser Kategorie ab, auch wenn sie leer ist) und zum Fertigstellen in den Manager zu springen (`Ctrl+E` bearbeitet das ausgewählte).

> **Langer Text / Code**: Die Schaltfläche `⤢` über dem Text öffnet ihn in einem nahezu bildschirmfüllenden Editor (oder drücke `Ctrl+Shift+Enter` im Text); `Esc` oder „Fertig“ beendet die Bearbeitung; bei Änderungen wird vorher gefragt, ob gespeichert oder verworfen werden soll. Ist „{variable}-Platzhalter aktivieren“ angehakt, werden die Tokens **je nach Art eingefärbt** — Variablen cyan, automatische Tokens wie `{date}` bernstein, `{snippet:x}` violett, `{cursor}` cyan gestrichelt — während ein falsch geschriebener Snippet-Name, ein ungültiges Datumsformat oder eine nicht geschlossene geschweifte Klammer eine **rote Wellenlinie** erhält, die beim Hovern den Grund zeigt. All das wird beim Senden **wortwörtlich** eingefügt, was früher erst nach dem Einfügen des Falschen auffiel. Beim Hovern über ein Datums-Token wird zudem sein aufgelöster Wert als Vorschau angezeigt. Für Code lässt du den Haken weg: Die Hervorhebung ist dann vollständig deaktiviert, sodass ein Text voller `{}` ruhig bleibt, und die Statusleiste vermerkt nur, wie viele Tokens unverändert ausgegeben werden. Ebenfalls enthalten: **Enter behält die Einrückung bei** und **`Tab` rückt eine ganze mehrzeilige Auswahl ein**.
>
> Im Textfeld des Managers sucht `Ctrl+Shift+F`, im großen Editor auch `Ctrl+F`. `Enter` und `Shift+Enter` wechseln zwischen Treffern. `Esc` schließt zuerst die Suche. Bei aktivierten Variablen lassen sich unten Platzhalter einfügen oder der nächste anspringen.
>
> Ein Bild zum Hinzufügen oder Ersetzen in den Editor ziehen oder Datei bzw. Zwischenablage verwenden. Per Klick an das Fenster anpassen oder mit 100 % anzeigen. Beim Entfernen bleibt der Text erhalten.
>
> Das vergrößerte Fenster **zeigt immer Zeilennummern**, und seine Fußzeile bietet eine Auswahl des **Code-Formats** — JSON, YAML, XML, HTML, Markdown, SQL, Python, JavaScript/TypeScript, C#, Java, PowerShell, Shell und INI, 13 insgesamt —, die den Text mit Syntaxhervorhebung versieht und pro Snippet gemerkt wird. **Der gespeicherte Text bleibt unverändert, und was eingefügt wird, ändert sich nicht.** Die Platzhalter-Hervorhebung färbt den Hintergrund, während die Syntaxhervorhebung die Zeichen einfärbt, sodass sich beide nie in die Quere kommen: Ein JSON-Text mit `{variables}` darin zeigt gleichzeitig seine Struktur und seine Variablen.

## Platzhalter (eine Vorlage, viele Situationen) · pro Snippet aktivierbar

Der Dialog startet im ersten leeren Feld. `Tab` wechselt das Feld, „Nächstes leeres Feld“ überspringt ausgefüllte Felder. Der letzte Wert hat Vorrang. Mit dem Pfeil oder `Ctrl+D` wird der Standardwert wiederhergestellt. Freitext und leere Felder sind erlaubt.

Mit `Ctrl+K` suchen Sie im Manager nach Kategorien. Mit ↑ / ↓ wählen Sie einen Treffer, `Enter` wechselt die Kategorie und `Esc` leert die Suche. Entwurf und Auswahl bleiben beim Suchen erhalten. **Hierher verschieben** verschiebt die Auswahl zum Treffer. Über **…** oder Rechtsklick ändern Sie Name, Farbe oder Reihenfolge oder löschen die Kategorie.

Im Manager durchsucht `Ctrl+3` alle Kategorien nach Name, Kürzel, Inhalt oder Kategoriename. Erweiterte Filter grenzen die Treffer ein. Ein Klick oder `Enter` öffnet den Treffer in seiner Kategorie. Über die Schaltflächen in der Zeile können Sie nur diesen Eintrag als Favoriten markieren oder verschieben. `Ctrl+3` stellt die letzte Suche wieder her.

Unter „Alle Kategorien“ können Sie Treffer in der Reihenfolge der Kategorien gruppieren. „Alle auswählen“ neben einer Überschrift markiert nur die Treffer dieser Gruppe. Klicken Sie auf Nutzungshäufigkeit oder Änderungszeit, um häufig genutzte oder zuletzt bearbeitete Einträge zuerst zu sehen. Ein weiterer Klick kehrt die Reihenfolge um. Ohne Gruppierung werden alle Treffer gemeinsam sortiert. Die gespeicherte Reihenfolge bleibt erhalten.

Klicken Sie auf eine Überschrift, um die Gruppe ein- oder auszuklappen. Die Schaltfläche darüber gilt für alle Gruppen. Einklappen hebt die Auswahl der Gruppe auf. Alle auswählen gilt nur für offene Gruppen. Mit `Ctrl+G` nach einem Teil des Kategorienamens suchen, mit ↑ / ↓ wählen und mit `Enter` zum ersten Treffer springen. `Esc` kehrt ohne Änderung der Suche oder Sortierung zurück.

Per Rechtsklick auf einen Treffer kannst du nur diesen Textbaustein ansehen, bearbeiten, finden, als Favorit markieren oder verschieben, auch bei Mehrfachauswahl. Der Stift unter dem Stern öffnet die Schnellbearbeitung.

Ziehe einen Treffer am Titel oder Text in eine Zielkategorie. Ziehst du einen angehakten Treffer, werden alle angehakten verschoben, sonst nur dieser eine. Die hervorgehobene Kategorie zeigt die Anzahl vorher und nachher. Mit `Esc` brichst du ab.

Die Leiste zählt nur verschobene Einträge. Aufgeklappt zeigt sie ursprüngliche Kategorien und Positionen. **Verschieben rückgängig** oder `Ctrl+Z` in der Trefferliste macht den letzten Vorgang rückgängig, bis du die Leiste schließt, erneut verschiebst, löschst, neu lädst oder den Manager schließt. Neue Zielkategorien bleiben erhalten.

`F1` zeigt in Suche und Trefferliste die Tastenkürzel. `Ctrl+Shift+G` schaltet die Gruppierung um, `Ctrl+↑ / ↓` öffnet die Nachbargruppe und `Ctrl+Enter` markiert oder demarkiert den Treffer. `Ctrl+Shift+A` markiert alle offenen Treffer, `Ctrl+Shift+D` ändert den Favoritenstatus und `Ctrl+M` verschiebt die Auswahl. `F6` wechselt zwischen Suche und Liste. In der Liste markieren Sie mit `Space`, wählen mit `Ctrl+A` alles aus und öffnen mit `Delete` die Löschbestätigung. In der Liste vergrößert oder verkleinert `Shift+↑ / ↓` den markierten Bereich.

Das Vorschausymbol am Treffer oder `Ctrl+Space` im Suchfeld zeigt den ganzen Text oder das Bild. Mit `F2` bearbeiten Sie rechts, mit `Ctrl+PageUp` / `Ctrl+PageDown` wechseln Sie den Treffer, mit `Ctrl+S` speichern Sie und mit `Esc` kehren Sie zurück. Nicht mehr passende Einträge verschwinden aus den Ergebnissen.

Markieren Sie einzelne oder alle aktuellen Treffer. Zeigen Sie auf die Anzahl, um die Quellkategorien zu sehen. Unten können Sie die Auswahl verschieben, als Favoriten markieren oder bei durchgehend markierten Favoriten die Sterne entfernen. Ausgefilterte Treffer verlieren die Auswahl. Einträge im Ziel werden übersprungen.

Prüfen Sie vor dem Löschen Namen und Anzahl pro Kategorie. Wenn Sie das Löschen rückgängig machen, kehren alle Einträge an ihre ursprünglichen Positionen in den jeweiligen Kategorien zurück. Über „Wiederherstellen…“ können Sie einzelne Einträge dieses Vorgangs in die ursprünglichen Kategorien zurückholen. Der Rest bleibt im Papierkorb.

Im Manager schaltet der Stern den Favoritenstatus um. Ein Rechtsklick fügt die Auswahl hinzu oder entfernt sie, wenn alle markiert sind. `Ctrl+1` zeigt die neun meistgenutzten Einträge, `Ctrl+2` alle Favoriten. Suche nach Kategorie, Name, Kürzel oder Text und öffne einen Treffer in seiner Kategorie. `Esc` leert die Suche und führt dann zurück zu den Kategorien.

Mit `Ctrl+Shift+L` kombinierst du Typ, Favoritenstatus und Nutzung mit dem Suchbegriff. Prüfe die Trefferzahl und drücke `Enter` für die Ergebnisse oder `Esc` zum Abbrechen. Das × entfernt die Filter und behält den Suchbegriff. Kategorien, letzte Einträge und Favoriten haben separate Filter pro Fenster. Der 30-Tage-Filter schließt nie verwendete Einträge aus.

Im Manager gilt **Sortieren** für Kategorien, zuletzt verwendete Einträge und Favoriten. Wähle Nutzungshäufigkeit, letzte Nutzung oder Änderung, um den Wert pro Zeile zu sehen. Öffne das Menü erneut, um die Richtung zu wechseln. Nur die Ansicht im Fenster ändert sich. Verschieben zwischen Kategorien bleibt möglich. Für die manuelle Reihenfolge wähle die Standardreihenfolge und lösche den Filter.

Im Manager erstellt `Ctrl+N` einen Eintrag, `Ctrl+D` dupliziert ihn und `F2` markiert den Namen zum Umbenennen. Die Kopie steht direkt nach dem Original und übernimmt Inhalt und Ausgabeeinstellungen ohne Kürzel. Bei gleichen Namen kannst du den Vorschlag übernehmen oder deinen Namen behalten.

Markieren Sie mehrere Snippets per Kontrollkästchen. Klicken Sie auf die Anzahl der ausgewählten Treffer, um die Liste zu prüfen und einzelne Einträge abzuwählen. Wählen Sie ein Ziel zum Verschieben oder prüfen Sie Kategorie, Anzahl und Namen vor dem Löschen. Das × in der Leiste behält nur das aktuelle Snippet ausgewählt.

Nach dem Löschen stehen Kategorie und Namen unter dem Editor. **Rückgängig** oder `Ctrl+Z` außerhalb eines Textfelds stellt alle zuletzt zusammen gelöschten Einträge wieder her. Für ältere Einträge öffne den Papierkorb daneben. Beim Schließen wird der erste Eintrag der letzten Wiederherstellung ausgewählt.

Ziehen Sie den Griff mit sechs Punkten auf die obere oder untere Hälfte einer Zeile, um davor oder danach einzufügen. Die Linie markiert die Lücke, die Kopfzeile zeigt die Position. Ziehen Sie eine ausgewählte Zeile auf eine hervorgehobene Kategorie oder einen Kategorietreffer, um die Auswahl in Listenreihenfolge zu verschieben. Zum Sortieren den Snippet-Filter löschen.

Im Manager speichert Ctrl+S; Ctrl+F markiert den Filtertext. Der Filter durchsucht nur die aktuelle Kategorie. Beim Leeren bleiben Mehrfachauswahl und Entwurf erhalten. Der Hinweis auf ungespeicherte Änderungen bleibt bis zum Speichern oder Verwerfen sichtbar, auch nach einem fehlgeschlagenen Speichern.

Oben stehen Kategorie, Name und Position. Mit den Pfeiltasten im Kopfbereich oder `Ctrl+PageUp` und `Ctrl+PageDown` wechseln Sie zwischen den Treffern. Neben der Speicherschaltfläche stehen die geänderten Felder. Beim Wechsel können Sie speichern, Änderungen verwerfen oder abbrechen.

Die Snippet-Liste im Manager zeigt die erste Textzeile und, falls vergeben, das Kürzel mit Präfix. Mit × leerst du die Panelsuche oder den Manager-Filter; beim Leeren des Filters bleibt der aktuelle Entwurf erhalten. Kategorien und Snippets teilen sich die verfügbare Höhe, Bildaktionen werden in schmalen Fenstern umgebrochen.

Die Suche lässt sich auf Name, Text oder Kürzel beschränken. Bei Texttreffern zeigt die Vorschau die Fundstelle. **Alle** wählt nur die aktuellen Treffer aus, **Nur eines** lässt einen ausgewählt. `Esc` im Suchfeld löscht die Eingabe.

Platzhalter sind ein **Schalter pro Snippet**: Setze im Manager-Editor den Haken bei „**{variable}-Platzhalter aktivieren**“, und die Tokens unten werden beim Senden aufgelöst; **bleibt der Haken deaktiviert (der Standard), wird der Text wortwörtlich gesendet** — Code, Skripte und JSON voller wörtlicher `{...}` werden nie falsch interpretiert oder abgefragt.

> Beim Upgrade: Platzhalter waren früher immer aktiv. Der erste Start nach dem Upgrade setzt den Haken automatisch für **vorhandene Snippets**, deren Text `{...}` enthält, sodass sich am Verhalten nichts ändert; entferne den Haken im Manager für die, die tatsächlich Code sind.

Wenn aktiviert, werden diese Platzhalter beim Senden aufgelöst:

| Platzhalter                       | Was er tut                                                                                                                                                                                                                                                                                                    |
| --------------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| `{name}` (beliebige Beschriftung) | **Fordert dich vor dem Einfügen zum Ausfüllen auf**; **merkt sich deinen letzten Wert**, damit Wiederholungen nicht erneut fragen                                                                                                                                                                             |
| `{name:John}`                     | Variable mit einem **Standardwert**, im Dialog vorausgefüllt                                                                                                                                                                                                                                                  |
| `{env\|dev\|test\|prod}`          | Variable mit **Optionen** — der Dialog zeigt ein Dropdown (die erste Option dient zugleich als Standard; freies Tippen bleibt möglich)                                                                                                                                                                        |
| `{clipboard}`                     | Fügt den aktuellen Inhalt der Zwischenablage ein                                                                                                                                                                                                                                                              |
| `{cursor}`                        | Lässt den Cursor nach dem Einfügen an dieser Stelle (unterdrückt außerdem das automatische Enter)                                                                                                                                                                                                             |
| `{date}` `{time}` `{datetime}`    | Fügt das aktuelle Datum/die Uhrzeit ein; unterstützt Verschiebungen wie `{date+7}` (7 Tage in der Zukunft) sowie eigene Formate wie `{date=yyyy-MM-dd}` / `{time=HH:mm:ss}`, kombinierbar mit Verschiebungen: `{date+7=MM-dd}`. Chinesische Aliase `{日期}` / `{时间}` / `{日期时间}` funktionieren ebenfalls |
| `{uuid}` `{random}`               | Zufallswerte: eine UUID / 6 Ziffern, pro Vorkommen neu                                                                                                                                                                                                                                                        |
| `{snippet:name}`                  | **Bindet den Text eines anderen Snippets ein** (3 Ebenen tief, zyklussicher) — halte gemeinsame Signaturen an einem Ort                                                                                                                                                                                       |

Beispiel: eine Signatur `Best regards,\n{name}` (mit aktivierten Platzhaltern) → fragt beim Senden nach dem Namen → fügt die fertige Signatur ein.

## Kürzel (beim Tippen expandieren, kein Panel) · optional

Gib einem Snippet ein **Kürzel**, um es direkt in jedem Eingabefeld zu expandieren. Das **Auslöse-Präfix** wird einmal in den Einstellungen festgelegt (Standard `;`):

1. Tippe im Manager nur das **Kürzel selbst** — z. B. `sig` für deine Signatur. Das Präfix wird automatisch ergänzt (nicht erneut eingeben); das Feld zeigt das aktuelle Präfix `;` davor. Die Einstellungen zeigen eine Vorschau des Präfixes. Die Konfliktzahl neben dem Filter führt zu doppelten Kürzeln aller Kategorien. Nach Übernahme eines Vorschlags speichern.
2. Tippe in einem beliebigen Eingabefeld **`;sig`** (= Präfix + Kürzel), dann **Leertaste / Tab / Enter** → es löscht `;sig` und expandiert den Text (ein `{placeholder}` fragt zuerst nach, wenn bei diesem Snippet Platzhalter aktiviert sind).
3. **Vertippt?** Drücke **direkt danach Rücktaste**, um die Expansion wieder zu `;sig` zurückzusetzen (gleiches Fenster, innerhalb von 5 s).

Details: Der Abgleich ist **ohne Berücksichtigung der Groß-/Kleinschreibung** (`;SIG` löst mit aktivierter Feststelltaste aus); ein mit Rücktaste korrigierter Tippfehler expandiert trotzdem; zwei Snippets mit demselben Kürzel erhalten im Manager eine **Inline-Warnung**; und das Infobereich-Menü hat einen Ein-Klick-Umschalter **„Expansion pausieren“** (für Demos/Spiele).

> **Zum Präfix:** Das Präfix (Standard `;`) verhindert, dass normales Tippen / Pinyin ein bloßes Kürzel fälschlich auslöst. Ändere es unter **Einstellungen → Kürzel → Auslöse-Präfix** (auf `,`, `:`, …) oder **lass es leer**. Ein Kürzel mit Präfix begrenzt sich selbst und löst auch dann aus, wenn es direkt am vorangehenden Text klebt (z. B. `thx;sig`); ohne Präfix löst es nur als eigenständiges Wort aus (nie als Ende eines längeren wie `graf`). Du kannst Kürzel auch pro App deaktivieren (eine Sperrliste, z. B. `cmd.exe; putty.exe`) oder ganz ausschalten.

Auch bei aktivierten Kürzeln lassen sich Akzentzeichen mit Tottasten normal eingeben, etwa die tschechischen Buchstaben Š, Č und Ř.

## Ausgabe & gängige Einstellungen (Infobereich → Einstellungen)

Die Seitenleiste zeigt häufig genutzte Einstellungen unter jeder Kategorie. Bei geringer Fensterhöhe siehst du sie, wenn du den Mauszeiger über die Kategorie bewegst. Nicht gespeicherte Änderungen bleiben beim Wechsel erhalten. Das Fenster lässt sich vergrößern und verkleinern; auf niedrigen Bildschirmen scrollt der Inhalt, während Speichern sichtbar bleibt. Mit den Pfeiltasten in der Seitenleiste oder Ctrl+Tab wechselst du die Kategorie.

> Nur in die Zwischenablage kopieren gilt auch für Kürzel. Ein Fensterwechsel während der Ausgabe bricht ausstehende Tasteneingaben ab. Der erhöhte Autostart erfordert ein Administratorkonto. Beim Aktivieren kann eine UAC-Bestätigung desselben Kontos nötig sein. Auch im portablen Modus bleibt die Aufgabe auf diesem PC.

- **Ausgabe** Direkt einfügen (Standard), nur kopieren (mit `Ctrl+V` einfügen) oder einfügen und Enter drücken. Global gilt Enter nur im Suchfenster. Im Manager für einen Baustein eingestellt, gilt es auch für dessen Kürzel. Ein aktiver Cursorplatzhalter verhindert Enter. Ein-Klick-Ausgabe und Wiederherstellung der Zwischenablage nach dem Einfügen sind unabhängig.
- **Panel-Position** — dem aktiven Fenster folgen (Standard) / dem Textcursor folgen / letzte Position merken.
- **Aufruf-Methode (eine wählen)** — ① **Tastenkombination**: klicke ins Feld und drücke eine neue (normale Tasten brauchen `Ctrl`/`Alt`/`Shift`/`Win`; Funktionstasten **`F1`–`F24` funktionieren allein**); oder ② **Modifikatortaste tippen**: **einfaches oder doppeltes Tippen einer Modifikatortaste** (z. B. rechte `Ctrl`, rechte `Shift`) zum Aufrufen (eine einzelne Modifikatortaste kann kein normaler Hotkey sein, wird also per Tippen erkannt). Die Wahl des Tippens deaktiviert die Kombination — beide schließen sich gegenseitig aus, sodass immer klar ist, welche aktiv ist.
  Zum Aufzeichnen ins Feld klicken, mit `Esc` abbrechen. Die Aufruftaste lässt sich zurücksetzen, die Schnellerfassung löschen. Bei Konflikten eine andere Kombination wählen oder die Belegung ändern. Zum Übernehmen speichern.
- **Erfassungs-Hotkey** — optionale zweite Kombination, die **die Zwischenablage still als neues Snippet speichert** (Sprechblasen-Rückmeldung, kein Fenster). Im Infobereich speichert **Zwischenablagetext sofort speichern** den Text direkt. Mit **Neu aus Zwischenablage…** kannst du ihn vorher bearbeiten.
- **Datenordner** — richte ihn auf ein Synchronisierungslaufwerk; **Backup exportieren / importieren** (Zip, mit Überschreib-Bestätigung geprüft); tägliches **Auto-Backup** auf diesem Rechner (die neuesten 10 bleiben, Ein-Klick-Ordnerzugriff).
- **Sprache** — **18 Sprachen**: English · 简体中文 · 繁體中文 · 日本語 · 한국어 · Español · Português · Français · Deutsch · Italiano · Русский · Tiếng Việt · ไทย · Bahasa Indonesia · हिन्दी · বাংলা · العربية (RTL) · Türkçe, sofort umgeschaltet. **Mit Windows starten** optional, auch **als Administrator bei der Anmeldung** (einmalige UAC-Freigabe beim Aktivieren, danach ohne Rückfrage beim Start).
- **Design** — dunkel (Standard) / hell / Windows folgen, greift sofort, kein Neustart.
- **Nach Updates suchen** — standardmäßig aus; wenn aktiviert, verbindet sich die App beim Start mit GitHub, um eine neuere Version zu prüfen und lokal herunterzuladen (das laufende Programm wird nicht ersetzt; das einzige Mal online). „Jetzt suchen“ führt es bei Bedarf aus.

## Tastatur-Spickzettel

Das Tray-Menü zeigt die eingestellten Tastenkürzel. Per Rechtsklick auf einen Treffer kannst du ihn kopieren, als Favorit markieren, bearbeiten oder einen Baustein anlegen. Im Manager kannst du per Rechtsklick einen Baustein duplizieren oder mehrere verschieben oder löschen.

| Aktion                                          | Tasten                                                               |
| ----------------------------------------------- | -------------------------------------------------------------------- |
| Panel aufrufen / schließen                      | `Ctrl+Shift+8` (konfigurierbar) / `Esc`                              |
| Auswählen / Kategorie wechseln / Schnellauswahl | `↑↓` / `←→` / `Alt+1–9`                                              |
| Senden                                          | `Enter` oder Doppelklick auf einen Textbaustein (Einfachklick optional)                     |
| Favorit / kein Favorit                          | `Ctrl+D`                                                             |
| Im Panel erstellen / bearbeiten                 | `Ctrl+N` / `Ctrl+E`                                                  |
| Vorschau: ein-/ausklappen                       | `Ctrl+Space` (wenn eine Vorschau angezeigt wird)                     |
| Löschen rückgängig (Manager)                    | `Ctrl+Z`                                                             |
| Kürzel: auslösen / rückgängig                   | Kürzel + Leertaste·Tab·Enter tippen / Rücktaste nach dem Expandieren |

---

## Funktionen auf einen Blick

- **Aufrufen**: globaler Hotkey — eine **Tastenkombination** (Funktionstasten funktionieren als Einzeltaste) oder **einfaches/doppeltes Tippen einer Modifikatortaste** (z. B. rechte Ctrl), **eine wählen**; das Panel folgt dem aktiven Fenster / dem Textcursor / der gemerkten Position; die Schaltflächen oben springen zu **Neu / Manager / Einstellungen**; anheften, um mehrere hintereinander zu senden; ziehen & Größe ändern mit gemerkter Größe.
- **Suche**: Name / Pinyin / Initialen / Kürzel / Text, hervorgehoben; **Gleichstände nach Nutzungshäufigkeit (Frecency) aufgelöst**; `@category keywords` grenzt die Suche auf eine Kategorie ein (bloßes `@category` durchblättert sie).
- **Inhalt**: Klartext (mehrzeilig, Sonderzeichen, Emojis verlustfrei), Platzhalter (Standardwerte / Options-Dropdowns / Snippet-Verschachtelung / eigene Datumsformate / uuid / random — **pro Snippet aktivierbar**), **Bilder** (aus Zwischenablage oder Datei, beim Senden als Bild eingefügt; **Bilder können ebenfalls Kürzel haben** — tippe das Kürzel, erhalte das Bild).
- **Kürzel**: durch Abschlusszeichen ausgelöst, Variablen-Abfrage, Rückgängig mit einem Tastendruck, Tippfehlerkorrektur per Rücktaste, ohne Groß-/Kleinschreibung, Erhalt von Tottasten-Akzenten, Klick trennt das Token, Duplikat-Warnung, App-Sperrliste, **Ein-Klick-Pause im Infobereich**.
- **Ausgabe**: direkt einfügen / nur kopieren; optional automatisches Enter, Zwischenablage wiederherstellen, Senden per Einfachklick; **Ausgabe-Überschreibung pro Snippet**; Erfassungs-Hotkey (Zwischenablage → Snippet mit einem Tastendruck).
- **Manager**: **geräumiger Text-Editor** (`⤢ Vergrößern` öffnet ihn in einem eigenen Fenster; ungespeicherte Änderungen werden immer abgefragt — beim Schließen und beim Wechsel zu einem anderen Eintrag), **Platzhalter-Hervorhebung** (je nach Art eingefärbt; ungültige Snippet-Verweise / ungültige Datumsformate / nicht geschlossene geschweifte Klammern erhalten eine rote Wellenlinie mit Grund beim Hovern; sind Platzhalter deaktiviert, wird nichts hervorgehoben — das steht dann stattdessen in der Statusleiste), **codefreundlich** (das vergrößerte Fenster zeigt immer Zeilennummern und bietet 13 Code-Formate zur Syntaxhervorhebung; Enter behält die Einrückung bei, `Tab` rückt eine mehrzeilige Auswahl komplett ein, Zeilenumbruch-aus-Modus), Kategoriefarben (6 Farben oder keine), Ziehen zum Umsortieren / Verschieben, **Mehrfachauswahl für Stapel-Verschieben / -Löschen** (Ctrl / Shift auswählen, dann Rechtsklick), Löschen rückgängig, **Papierkorb (30-Tage-Wiederherstellung, mit Textvorschau)**, Duplikat-Kürzel-Warnung, Nutzungsstatistik, Speicher-Rückmeldung.
- **Daten**: lokales JSON, Hot-Reload (führt externe Änderungen / Synchronisierung automatisch zusammen), Hinweis bei Synchronisierungskonflikten, Backup exportieren / importieren, **tägliches Auto-Backup (10 aufbewahrt)**, mit Windows starten (optional als Administrator).
- **Lokalisierung**: **18 Oberflächensprachen** (vereinfachtes / traditionelles Chinesisch, English, 日本語, 한국어, Español, Français, Deutsch, Русский, العربية …) mit **Rechts-nach-links-Spiegelung für Arabisch**, live in den Einstellungen umgeschaltet. Dunkles und helles Design (oder Windows folgen), ebenfalls sofort umschaltbar.
- **Robustheit**: einzelne Instanz (ein zweiter Start ruft das Suchpanel auf, statt Hooks doppelt zu installieren); CI führt bei jedem Push Tests plus einen Fenster-Smoke-Check aus und veröffentlicht bei `v*`-Tags ein x64-Installationsprogramm und vier portable ZIPs (x64/ARM64, mit oder ohne Laufzeit).

## Daten & Synchronisierung

Unter Einstellungen → Daten eine Sicherung nach Datum und Größe wählen. Für einen Umzug die ZIP außerhalb der Bibliothek speichern, den neuen Ordner übernehmen und dann importieren. Vor dem Überschreiben Inhalt und Ziel prüfen.

> Ein unlesbarer Index verhindert Schreibvorgänge. Importe prüfen Kategorien und Bilder; ein fehlgeschlagener Export behält das bisherige Backup. Ein fehlgeschlagener Ordnerwechsel behält den bisherigen Pfad.

Datenordner (Standard `Documents\QuickText`, in den Einstellungen änderbar, kann auf ein Synchronisierungslaufwerk zeigen):

```text
<data folder>/
  ├─ index.json        # category order + each category's file name and color
  ├─ <category>.json   # the snippets in that category (Snippet[])
  ├─ trash.json        # soft-deleted snippets (auto-purged after 30 days)
  └─ images/           # image files for image snippets
```

- `Snippet`: `{ Id, Name, Abbr, Body, UseVariables, OutputMode, ImagePath, CodeFormat?, UpdatedAt }` (`IsImage` wird aus `ImagePath` abgeleitet und ebenfalls geschrieben; Schlüssel werden unabhängig von der Groß-/Kleinschreibung gelesen).
- **Atomare Schreibvorgänge** (`*.tmp` → `File.Replace`), damit eine Synchronisierung nie eine halb geschriebene Datei liest; `FileSystemWatcher`-Hot-Reload (gebündelt), mit einem Schutz gegen Selbst-Schreibvorgänge.
- Maschinenlokaler Zustand bleibt **außerhalb des Synchronisierungsordners**: Einstellungen in `%APPDATA%\QuickText\settings.json`, Nutzungszähler / Favoriten in `%APPDATA%\QuickText\usage.stats` (sie ändern sich bei jedem Senden und würden zwischen Rechnern kollidieren), tägliche Auto-Backups in `%APPDATA%\QuickText\backups\`.
- **Daten neben der App speichern** — **Einstellungen → Daten neben der App speichern** — er legt eine `QuickText.portable`-Markierung neben `QuickText.exe` ab und **greift beim nächsten Neustart** (der erste portable Start überträgt deine Einstellungen und Nutzung mit, sodass du nicht neu konfigurieren musst). Einstellungen, Nutzung, Backups und die Standardbibliothek liegen dann unter `<exe folder>\Data\`. Die installierte Ausgabe verwendet den Run-Eintrag des aktuellen Benutzers, das portable ZIP eine Verknüpfung im Autostart-Ordner. Der Administrator-Autostart verwendet eine lokale Anmeldeaufgabe desselben Kontos. Repariere den Autostart nach einem Verschieben in den Einstellungen.

## Marke

Die Assets liegen in `assets/branding/`: `quicktext-mark.svg` (primär), `quicktext-mark-mono.svg` (monochrom), `quicktext.ico` (16–256, App-/Infobereich-Symbol), `quicktext-256.png`, `quicktext-social.png` (1200×630 og:image), `quicktext-social-2x.png` (2400×1260 @2x), `brand.html` (Markenblatt). Das Zeichen ist ein **Text-Cursor (I-Beam)** auf einer mintfarbenen Kachel neben einem bernsteinfarbenen Block gerade gelandeten Textes — „text▮“, also dein Text an der Cursorposition. Palette „terminal dusk“: Mint (die App-Akzentfarbe `#3DC2A0`) + Bernstein `#F2B457` auf teal-lastigem Tintenton; eine Sans-Wortmarke gepaart mit der Monospace-Schrift Cascadia Code.

## Architektur

Reiner Core (kein Win32, unit-testbar) getrennt von Win32/UI gehalten.

| Projekt                      | Inhalt                                                                                                                                                                                                                   |
| ---------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------ |
| `src/QuickText.Core`         | `Models`, `Persistence` (`Store`, `UsageStore`, `JsonConfig`), `Search` (`SearchIndex`), `Abbr` (`AbbrMatcher`), `Snippets` (`Placeholders`), `Pinyin`, `Settings`, `Localization` (.resx, 18 Sprachen)                  |
| `src/QuickText.App`          | WPF-UI (`SearchPanel` / `ManagerWindow` / `SettingsWindow` / `AppDialog` / `VariablesDialog`), `Ui/Theme.xaml` (dunkles Design), `Interop` (`GlobalHotkey`, `KeyboardHook`, `PasteEngine`, `Autostart`, `NativeMethods`) |
| `tests/QuickText.Core.Tests` | Core-Unit-Tests (xUnit)                                                                                                                                                                                                  |

**`tests/QuickText.App.Tests`** — Isolierte Windows/WPF-Regressionstests für Speichern, Wiederherstellen, Bibliothekswechsel, Layout, Tastaturübersetzung und Systeminteraktion.

## Build & Ausführung

```bash
dotnet build QuickText.sln -c Debug
dotnet test --project tests/QuickText.Core.Tests -c Release
dotnet test --project tests/QuickText.App.Tests -c Release
dotnet run  --project src/QuickText.App        # or run QuickText.exe under bin
```

Einen portablen Einzeldatei-Build veröffentlichen (win-x64 / win-arm64):

```bash
dotnet publish src/QuickText.App -c Release -p:PublishProfile=win-x64
dotnet publish src/QuickText.App -c Release -p:PublishProfile=win-x64-needs-dotnet10
dotnet publish src/QuickText.App -c Release -p:PublishProfile=win-arm64
dotnet publish src/QuickText.App -c Release -p:PublishProfile=win-arm64-needs-dotnet10
```

Erfordert das .NET 10 SDK. Nur Windows (Win32-Globaler-Hotkey / Tastatur-Hook / Zwischenablage).

## Über den 365 Open Source Plan

Projekt **#023** des [365 Open Source Plan](https://github.com/rockbenben/365opensource) — eine Person + KI, über 300 Open-Source-Projekte in einem Jahr.

[Reiche deine Idee ein →](https://365.aishort.top/) · [Discord](https://discord.gg/PZTQfJ4GjX) · [Telegram](https://t.me/aishort_top)
