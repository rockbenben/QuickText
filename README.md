<img align="right" src="assets/branding/quicktext-256.png" width="64" alt="QuickText">

# QuickText

<em>Windows text expander: find snippets by pinyin or abbreviation, paste at the cursor.</em>

[⬇ Download latest (Releases)](https://github.com/rockbenben/QuickText/releases/latest) · Windows · x64 installer · x64/ARM64 Portable Single-File

[![License: MIT](https://img.shields.io/badge/license-MIT-green.svg)](LICENSE) [![365 Open Source Plan #023](https://img.shields.io/badge/365%20Open%20Source%20Plan-%23023-1f6feb)](https://github.com/rockbenben/365opensource)

<details>
<summary>Languages</summary>

**English** · [简体中文](README.zh.md) · [繁體中文](docs/i18n/README.zh-Hant.md) · [日本語](docs/i18n/README.ja.md) · [한국어](docs/i18n/README.ko.md) · [Español](docs/i18n/README.es.md) · [Português](docs/i18n/README.pt.md) · [Français](docs/i18n/README.fr.md) · [Deutsch](docs/i18n/README.de.md) · [Italiano](docs/i18n/README.it.md) · [Русский](docs/i18n/README.ru.md) · [Tiếng Việt](docs/i18n/README.vi.md) · [ไทย](docs/i18n/README.th.md) · [Bahasa Indonesia](docs/i18n/README.id.md) · [हिन्दी](docs/i18n/README.hi.md) · [বাংলা](docs/i18n/README.bn.md) · [العربية](docs/i18n/README.ar.md) · [Türkçe](docs/i18n/README.tr.md)

</details>

![Summon the panel over any window, type a few letters, and the snippet lands at your cursor](docs/images/quicktext-demo.webp)

**Stop typing the same thing twice.** QuickText lives in the Windows tray: store the text you reach for again and again — email, addresses, signatures, templates, canned replies, images — once, then in a compatible **text field** type a few keystrokes or an abbreviation and it lands right at your cursor. Multi-line, special characters and emoji preserved character-for-character.

- A single portable exe — **no account, offline by default**; only the optional update check ever contacts GitHub.
- Data is **local JSON** in your own folder — put it in Dropbox / OneDrive / a NAS to sync.
- Dark and light themes (or follow Windows), **18 UI languages** (with right-to-left mirroring for Arabic), settings apply instantly.

## See it in 30 seconds

In **any place you can type** — say you need your email in a chat box:

1. **Summon** — press `Ctrl+Shift+8`; the panel appears over the active window. Release it and press again to hide the panel.
2. **Search** — type a few letters; matches are highlighted. It matches the name, pinyin (full + initials), abbreviation, and body. When only the body matches, the result row previews the line that matched.
3. **Enter** — the email is pasted **right where your cursor was**. Done.

- Type nothing to browse by category, with `Recent` / `Favorites` pinned on top; the ones you use most **float to the top** automatically. An empty category shows the empty-state message and an Add a snippet button that files the new snippet there; row hints disappear from the footer.
- `↑↓` move · `←→` switch category · `Alt+1–9` quick-pick · double-click a snippet to send · `Esc` to close.
- Press `Ctrl+F` to select the query and `Alt+↓` to open the category list. Picking a category searches only that category, including names with spaces. If nothing matches, keep your keywords and search all categories or press `Enter` to create a snippet in the selected category.
- While browsing, press `Ctrl+1` for your 9 most used snippets or `Ctrl+2` for all favorites. Click the star beside a snippet or press `Ctrl+D` to add or remove it from favorites.
- Body matches show the keyword in context. Press `Ctrl+Space` to expand the preview, use `Page Up` / `Page Down` to read long text, or open the full-size image from the preview bar.
- Each row shows whether QuickText will copy, paste, or paste and press Enter. The footer follows the selection. With no paste target, QuickText only copies. A pinned panel briefly shows the result.
- While an IME is composing text, it handles `Enter`. Once the text is committed, press `Enter` to send the selected result.

## Download

[↓ QuickText](https://github.com/rockbenben/QuickText/releases/latest) · Windows x64 / ARM64

| Package | Requires |
| --- | --- |
| `QuickText-<tag>-setup.exe` — Installer (x64) | included |
| `QuickText-<tag>-win-x64.zip` — Portable | included |
| `QuickText-<tag>-win-arm64.zip` — Portable | included |
| `QuickText-<tag>-win-x64-needs-dotnet10.zip` — Compact | [.NET 10 Desktop Runtime](https://dotnet.microsoft.com/download/dotnet/10.0) (x64) |
| `QuickText-<tag>-win-arm64-needs-dotnet10.zip` — Compact | [.NET 10 Desktop Runtime](https://dotnet.microsoft.com/download/dotnet/10.0) (ARM64) |

New installations default to the current user. Upgrades keep the existing per-user or all-users scope. [Remove a duplicate 1.5.0 installation after upgrading to 1.5.1](docs/duplicate-install.md#english)

Uninstalling keeps your data and removes QuickText startup entries that point to this copy. Startup entries in signed-out users’ profiles may need manual removal.

`SHA256SUMS.txt` · `certutil -hashfile <file> SHA256` · `gh attestation verify <file> -R rockbenben/QuickText`

The exe isn't code-signed, so Windows SmartScreen warns on first run: click **More info → Run anyway**.


## Where you'd use it

Wherever you **type the same thing over and over on Windows**. It lives in the tray and works in every input box (chat windows, browser forms, editors, mail clients — not tied to one app). It's a **snippet manager and text expander in one**, plus pinyin search, variable templates, and images.

| Who                       | What they store                                                                                     |
| ------------------------- | --------------------------------------------------------------------------------------------------- |
| **Support / e-commerce**  | Canned replies, standard answers, promo blurbs, QR codes or product shots                           |
| **Sales / business**      | Email templates, openers, quotes, sign-offs                                                         |
| **Developers / ops**      | Commands, config, JSON, boilerplate (`{...}` emitted verbatim, never parsed)                        |
| **Office / form-filling** | Email, address, phone, ID numbers, meeting-note templates (prompt you, remember the last value)     |
| **HR / admin / legal**    | Onboarding notices, standard notifications, disclaimers — stays local, nothing uploaded             |

> **On storing anything sensitive.** Snippets are saved as **plain JSON** — nothing is encrypted, by design, so you can read, diff, and edit the file yourself. That's fine for templates and boilerplate on a machine only you use. It also means an ID number or a password put in there is readable by anything that can read the file — including whatever else runs under your account, and the sync provider if you put the folder in Dropbox / OneDrive. For genuinely secret values, use a password manager and leave QuickText for the text you'd be comfortable having on your desktop.

## Three ways to reach it — pick what fits

Same library, three ways to pull from it; mix them freely:

| Way                        | How to trigger                                            | Best for                                         |
| -------------------------- | --------------------------------------------------------- | ------------------------------------------------ |
| 🔍 **Panel search**        | `Ctrl+Shift+8` → type → Enter                             | Many snippets, occasional use, browsing to pick  |
| ⌨️ **Inline abbreviation** | Just type `;sig` then Space / Tab / Enter                 | High-frequency fixed phrases, no panel needed    |
| 🧩 **Variable template**   | Pull a snippet with `{variables}` via either of the above | Email / forms: one template, a few words changed |

- **Images too**: add from clipboard or file, pasted as an image on send; images can have abbreviations, so type the abbr and get the picture (QR codes, logo signatures).
- **Per-snippet output**: chat phrases auto-send after paste, code snippets never do — they don't interfere.

Full detail on abbreviations and variables is in **In detail** below — the **Placeholders** and **Abbreviations** sections.

---

**In detail.** Everything above is what most people need. What follows is the full reference.

## Works out of the box

Double-click **`QuickText.exe`**; it lives in the **system tray** (no taskbar button). On **first run** it:

- drops in a small **starter library** (two categories; starter text in English, Japanese or Chinese — other UI languages get English) so you can try it immediately;
- shows a balloon with the summon hotkey — default **`Ctrl+Shift+8`**.

- The top-right toolbar includes **＋ New**, **Manager**, **Settings** and **📌 Pin**.
- Press `Ctrl+P` to pin or unpin the panel. While pinned, using a snippet keeps the results and selects the search text so you can pick another result or type a new query. Press `F1` to show or hide available shortcuts.

## Add / edit your text

In the trash, press `Ctrl+F` to search by name, body, abbreviation or original category. Select an entry to preview text or images. Use `Ctrl` or `Shift` to restore multiple entries to their original categories. Empty trash is hidden while filtering. `Esc` clears the search.

> Image replacements and removals also require saving. Old images are cleaned up after a successful save; discarding keeps the original image.

![Manager: categories and snippets on the left, the editor on the right](docs/images/quicktext-manager.webp)

> If saving fails, the Manager keeps your draft and stays on the current snippet. Search continues to use the last successfully saved content. Retry after the file becomes writable. Undo writes the snippet back before removing its trash copy. If undo fails, retry Ctrl+Z once the file is writable.

- **Tray → Open Manager** — the full editor: categories and snippets on the left, the editor on the right. Add/rename/delete categories (with a **color tag** — six colors or none), edit snippets (name, abbreviation, body, image). Drag to reorder or move between categories; `Ctrl+Z` undoes a delete. Renaming keeps the category in place. Use ↑ / ↓ to reorder categories or individual snippets. Select multiple snippets with Ctrl or Shift, then choose Move to category to pick an existing category or create one.
- **Tray → New from clipboard** — create a new snippet from the current clipboard and open it in the Manager to finish (press **Save** to write it to disk; nothing is written until you do, and anything unsaved is confirmed before it can be lost — on closing the Manager, on closing the enlarged editor, and on switching to another snippet).
- **Create in the panel** — type the text in the search box and press `Ctrl+N` to save it as a new snippet (that text becomes the body; `@category …` files it in the named category, even when it is empty) and jump to the Manager to finish (`Ctrl+E` edits the selected one).

> **Long text / code**: the `⤢ Enlarge` button above the body opens it in a near-full-screen editor (or press `Ctrl+Shift+Enter` in the body); `Esc` or "Done" ends the session; if you changed anything it asks whether to save or discard first. With "enable {variable} placeholders" checked, tokens are **tinted by kind** — variables cyan, auto tokens like `{date}` amber, `{snippet:x}` purple, `{cursor}` cyan dashed — while a misspelled snippet name, an invalid date format or an unclosed brace gets a **red squiggle** you can hover for the reason. All of those paste **verbatim** at send time, which used to be discoverable only after pasting the wrong thing. Hovering a date token also previews its resolved value. For code, leave the checkbox off: highlighting is fully disabled so a body full of `{}` stays quiet, and the status bar just notes how many tokens will be output as-is. Also included: **Enter keeps indentation** and **`Tab` indents a whole multi-line selection**.
>
> Press `Ctrl+Shift+F` in the manager body or `Ctrl+F` in the enlarged editor. `Enter` and `Shift+Enter` cycle through matches. `Esc` closes search first. With variables enabled, use the bottom bar to insert a placeholder or jump to the next one.
>
> Drop one image onto the manager editor to add or replace it, or use a file or the clipboard. Click the image to fit it to the window or view at 100%. Removing it keeps the body text.
>
> The enlarged window **always shows line numbers**, and its footer offers a **code format** picker — JSON, YAML, XML, HTML, Markdown, SQL, Python, JavaScript/TypeScript, C#, Java, PowerShell, Shell and INI, 13 in all — which syntax-highlights the body and is remembered per snippet. **The stored text stays plain and what gets pasted is unchanged.** Placeholder highlighting paints the background while syntax highlighting tints the glyphs, so the two never fight: a JSON body with `{variables}` in it shows both its structure and its variables at once.

## Placeholders (one template, many situations) · opt-in per snippet

The prompt starts at the first blank. Use `Tab` to move between fields or Next blank to skip filled ones. The last value takes priority. Click the reset arrow or press `Ctrl+D` to restore the template default. Dropdowns accept custom text and blanks are allowed.

Press `Ctrl+K` to find a category in the Manager. Use ↑ / ↓ to choose, `Enter` to switch and `Esc` to clear. Searching keeps your draft and snippet selection. **Move here** moves the selected snippets to that result. Use **…** or right-click a category to rename, recolor, reorder or delete it.

In the manager, press `Ctrl+3` to search all categories by snippet name, abbreviation, body or category name. Combine the search with advanced filters. Click a result or press `Enter` to find it in its category, or use the row buttons to favorite or move just that snippet. `Ctrl+3` restores the last query.

In All Categories, group results by category to browse in library order. Select all beside a group heading checks only that category’s matches. Click the use count or modification time to see frequent or recently edited snippets first. Click again to reverse the order. Turn grouping off to rank all matches together without changing the stored order.

Click a category heading to collapse or expand it, or use the button above the list for all groups. Collapsing clears that group’s checks. Select all covers expanded results only. Press `Ctrl+G`, type part of a matching category’s name and use ↑ / ↓ to choose. `Enter` expands it and jumps to its first result. `Esc` returns without changing the search or sort.

Right-click a result to preview, edit, locate, favorite or move just that snippet, even when others are checked. The pencil below the star opens quick edit.

Drag a result by its title or text onto a category in the destination panel. Dragging a checked row moves all checked results, while an unchecked row moves alone. The highlighted category shows its count before and after the move. Press `Esc` to cancel.

The move bar shows only snippets actually moved. Expand it to review their original categories and positions. Use **Undo move** or `Ctrl+Z` in the results list to restore the latest move before closing the bar, moving again, deleting, reloading or closing the manager. A newly created destination is kept.

Press `F1` in the cross-category search box or result list for shortcuts. `Ctrl+Shift+G` toggles grouping, `Ctrl+↑ / ↓` opens the adjacent group and `Ctrl+Enter` toggles a check. `Ctrl+Shift+A` selects expanded results, `Ctrl+Shift+D` toggles favorites for the selection and `Ctrl+M` moves it. `F6` switches between search and results. In the list, use `Space` to check, `Ctrl+A` to select all and `Delete` to review and confirm deletion. In the list, `Shift+↑ / ↓` extends or shrinks a range of checks.

Click the preview icon beside a result or press `Ctrl+Space` in the search box to see the full text or image. Press `F2` to edit on the right. Use `Ctrl+PageUp` / `Ctrl+PageDown` to step through results, `Ctrl+S` to save and `Esc` to return. Edited snippets that no longer match drop out of the results.

Check individual results or select all current matches. Hover over the selection count to see the source categories. Use the bottom toolbar to favorite or move the selection, or remove favorites when all are starred. Filtering clears hidden selections. Moving skips snippets already in the destination.

Before deleting, review the names and counts by category. Undo Delete puts the entire batch back in its original categories and positions. Restore… shows just this batch so you can return selected snippets to their original categories. The rest stay in the trash.

Click a star in the Manager to toggle a favorite. Right-click a selection to add favorites or remove them if all are starred. Use `Ctrl+1` for the nine most used snippets and `Ctrl+2` for all favorites. Search by category, name, abbreviation or body and click a result to open its category. `Esc` clears the search, then returns to categories.

Open **Advanced filters** with `Ctrl+Shift+L` to combine type, favorite status and usage with your search. Check the count, press `Enter` to show results or `Esc` to cancel. The × beside the filters clears them while keeping your search. Categories, Recent and Favorites keep separate filters in this window. The 30-day inactivity filter excludes snippets never used.

In the Manager, **Sort** applies to categories, recent snippets and favorites. Choose uses, last use or modification time to see that value on each row. Reopen the menu to switch direction. Sorting only changes the view in this window. You can still move snippets between categories. Return to **Default order** and clear the filter to reorder manually.

In the Manager, press `Ctrl+N` to create a snippet, `Ctrl+D` to duplicate the selected snippet or `F2` to select its name for editing. The copy follows the original and keeps its content and output settings with a blank abbreviation. If a name is already in use, choose the suggested name or keep your own.

Check rows to select multiple snippets. Click the selected count in the batch bar to review the selection against the current results and remove individual rows. Choose a destination to move them, or confirm the source category, count and names before sending them to the trash. The × on the bar keeps only the snippet being edited.

After deletion, check the category and names below the editor. Click **Undo delete** or press `Ctrl+Z` outside a text box to restore the whole last batch. Use the trash icon next to it for older deletions. Closing Trash takes you to the first snippet of the last batch restored.

Drag the six-dot handle to the upper or lower half of a row to insert before or after it. The line marks the gap and the editor header previews the position. Drop on a highlighted category or category search result to move. Drag a selected row to move the selection in list order. You can move between categories while filtering snippets. Clear the snippet filter to reorder.

In the Manager, Ctrl+S saves and Ctrl+F selects the filter text. The filter searches only the current category; clearing it preserves the selected snippets and editor draft. “Unsaved changes” stays visible until changes are saved or discarded, including after a failed save.

The editor header shows the category, snippet name and position. Use the arrow buttons or `Ctrl+PageUp` and `Ctrl+PageDown` to step through filtered results. Review changed fields beside Save. When switching, save the draft, discard it or cancel the switch.

The Manager’s snippet list shows the first line of each snippet and any abbreviation with its prefix. Use × to clear the panel search or the Manager’s filter; clearing the filter keeps the current editor draft. The category and snippet lists share the available height, and image actions wrap in narrow windows.

Narrow the search to names, bodies or abbreviations. For body matches the preview jumps to the matching text. **Select all** selects only the current results. **Keep one** returns to a single selection. Press `Esc` in the filter box to clear the query.

Placeholders are a **per-snippet switch**: tick "**Enable {variable} placeholders**" in the Manager editor and the tokens below are resolved on send; **left unticked (the default), the body is sent verbatim** — code, scripts and JSON full of literal `{...}` are never misparsed or prompted on.

> Upgrading: placeholders used to be always-on. The first launch after upgrading automatically ticks the switch for **existing snippets** whose body contains `{...}`, so nothing changes behavior; untick it in the Manager for the ones that are actually code.

When enabled, these placeholders are resolved on send:

| Placeholder                    | What it does                                                                                                                                                                                                                                                                                                                                                                           |
| ------------------------------ | -------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| `{name}` (any label)           | **Prompts you to fill it in** before pasting; **remembers your last value** so repeats don’t re-ask                                                                                                                                                                                                                                                                                    |
| `{name:John}`                  | Variable with a **default**, prefilled in the prompt                                                                                                                                                                                                                                                                                                                                   |
| `{env\|dev\|test\|prod}`       | Variable with **options** — the prompt shows a dropdown (first option doubles as the default; free typing still allowed)                                                                                                                                                                                                                                                               |
| `{clipboard}`                  | Inserts the current clipboard contents                                                                                                                                                                                                                                                                                                                                                 |
| `{cursor}`                     | Leaves the caret at this spot after pasting (also suppresses auto-Enter)                                                                                                                                                                                                                                                                                                               |
| `{date}` `{time}` `{datetime}` | Inserts the current date/time; supports offsets like `{date+7}` (7 days out) and custom formats like `{date=MMM d, yyyy}` / `{time=HH:mm:ss}`, combinable with offsets: `{date+7=MM-dd}`. Formats are WYSIWYG (`:` `/` output verbatim, always Gregorian), and `{date=dddd}` names the weekday in the interface language. Chinese aliases `{日期}` / `{时间}` / `{日期时间}` also work |
| `{uuid}` `{random}`            | Random values: a UUID / 6 digits, fresh per occurrence                                                                                                                                                                                                                                                                                                                                 |
| `{snippet:name}`               | **Inlines another snippet's body** (3 levels deep, cycle-safe) — keep shared signatures in one place                                                                                                                                                                                                                                                                                   |

Example: a signature `Best regards,\n{name}` (with placeholders enabled) → asks for the name on send → pastes the finished signature.

## Abbreviations (expand as you type, no panel) · optional

Give a snippet an **abbreviation** to expand it directly in any input box. The **trigger prefix** is set once in Settings (default `;`):

1. In the Manager, type just the **abbreviation itself** — e.g. `sig` for your signature. The prefix is added automatically (don't retype it); the field shows the current prefix `;` in front. Preview the prefix in Settings. Click the conflict count beside the Manager filter to find duplicates across categories. Save after applying a suggestion.
2. In any input box type **`;sig`** (= prefix + abbreviation) then **Space / Tab / Enter** → it deletes `;sig` and expands the body (a `{placeholder}` prompts first when that snippet has placeholders enabled).
3. **Mistyped?** Press **Backspace right after** the expansion to revert it back to `;sig` (same window, within 5 s).

Details: matching is **case-insensitive** (`;SIG` fires with CapsLock on); a typo corrected with Backspace still expands; two snippets sharing an abbreviation get an **inline warning** in the Manager; and the tray menu has a one-click **“Pause expansion”** toggle (for demos/games).

> **About the prefix:** the prefix (default `;`) keeps ordinary typing / pinyin from false-triggering a bare abbreviation. Change it under **Settings → Abbreviations → Trigger prefix** (to `,`, `:`, …) or **leave it empty**. A prefixed abbreviation is self-delimiting and fires even glued to the preceding text (e.g. `thx;sig`); with no prefix it only fires as its own word (never as the tail of a longer one like `graf`). You can also disable abbreviations per app (a blacklist, e.g. `cmd.exe; putty.exe`) or turn them off entirely.

Dead-key accents remain available during normal typing with abbreviations enabled, including Czech Š, Č and Ř.

## Output & common settings (Tray → Settings)

The sidebar lists common settings under each category. In a short window, hover over a category to see its list. Switching categories keeps unsaved edits. You can resize the window. Save stays visible as you scroll. Use the arrow keys in the sidebar or Ctrl+Tab to switch categories.

> Copy to clipboard only also applies to abbreviations. Switching windows during output cancels pending keystrokes. Elevated autostart requires an administrator account. Enabling it may ask for UAC approval from the same account. A portable copy still creates a task on this machine.

- **Output** Choose direct paste (default), copy only (paste with `Ctrl+V`), or paste with Enter. Global Enter applies only to the search panel. Choosing Paste + Enter for a snippet in the Manager also enables Enter for its abbreviation. An active cursor placeholder always suppresses Enter. Single-click activation and clipboard restoration after pasting are independent options.
- **Panel position** — follow the active window (default) / follow the text caret / remember last position.
- **Summon method (pick one)** — ① **key combo**: click the box and press a new one (ordinary keys need `Ctrl`/`Alt`/`Shift`/`Win`; function keys **`F1`–`F24` work on their own**); or ② **tap a modifier**: **single- or double-tap one modifier** (e.g. right `Ctrl`, right `Shift`) to summon (a lone modifier can't be a normal hotkey, so it's detected by tap). Choosing tap disables the combo — the two are mutually exclusive, so it's always clear which one is live.
  Click a shortcut field to record and press `Esc` to cancel. Restore the default summon key or clear quick capture. If a shortcut conflicts, try another or edit its existing assignment. Save to apply.
- **Capture hotkey** — optional second combo that **silently saves the clipboard as a new snippet** (balloon feedback, no window). In the tray menu, choose **Save clipboard text now** to save immediately or **New from clipboard…** to edit first.
- **Data folder** — point it at a sync drive ([the snippets stay plain JSON](#where-youd-use-it), so the sync provider can read them); **export / import backup** (zip, validated with an overwrite confirm); daily **auto-backup** to this machine (newest 10 kept, one-click folder access).
- **Language** — **18 languages**: English · 简体中文 · 繁體中文 · 日本語 · 한국어 · Español · Português · Français · Deutsch · Italiano · Русский · Tiếng Việt · ไทย · Bahasa Indonesia · हिन्दी · বাংলা · العربية (RTL) · Türkçe, switched instantly. **Start with Windows** optional, including **start as administrator at login** (a one-time UAC approval when you enable it, so pasting into elevated windows keeps working after a reboot).
- **Theme** — dark (default) / light / follow Windows, applied the moment you pick it, no restart.
- **Check for updates** — off by default; when on, the app contacts GitHub at startup to check for and download a newer build to local disk. It never replaces the running program; this is the app's only network access. "Check now" runs it on demand.

## Keyboard cheat-sheet

The tray menu shows configured shortcuts. Right-click a search result to copy, favorite, edit or create a snippet. In the Manager, right-click one snippet to duplicate it or a selection to move or delete it.

| Action                                | Keys                                                    |
| ------------------------------------- | ------------------------------------------------------- |
| Summon / close panel                  | `Ctrl+Shift+8` (configurable) / `Esc`                   |
| Select / switch category / quick-pick | `↑↓` / `←→` / `Alt+1–9`                                 |
| Send                                  | `Enter` or double-click a snippet (single-click optional)         |
| Favorite / unfavorite                 | `Ctrl+D`                                                |
| Create / edit in panel                | `Ctrl+N` / `Ctrl+E`                                     |
| Preview: expand / collapse            | `Ctrl+Space` (when a preview shows)                     |
| Undo delete (Manager)                 | `Ctrl+Z`                                                |
| Abbreviation: trigger / undo          | type abbr + Space·Tab·Enter / Backspace after expanding |

---

## Features at a glance

- **Summon**: global hotkey — a **key combo** (function keys work as a single key) or **single/double-tap a modifier** (e.g. right Ctrl), **pick one**; panel follows active window / text caret / remembered position; top-row buttons jump to **New / Manager / Settings**; pin it to send several in a row; drag & resize with remembered size.
- **Search**: name / pinyin / initials / abbreviation / body. The **matched characters are accented** — including for a pinyin hit, where the query appears nowhere in the name — and when the abbreviation is what matched, its key lights up instead, so no result is ever unexplained; **ties broken by usage frequency (frecency)**; `@category keywords` scopes the search to one category (bare `@category` browses it).
- **Content**: plain text (multi-line, special chars, emoji lossless), placeholders (defaults / option dropdowns / snippet nesting / custom date formats / uuid / random — **opt-in per snippet**), **images** (from clipboard or file, pasted as an image on send; **images can have abbreviations too** — type the abbr, get the image).
- **Abbreviations**: terminator-triggered, variable prompt, one-press undo, Backspace typo-correction, case-insensitive, dead-key accent preservation, click breaks the token, duplicate warning, per-app blacklist, **one-click tray pause**.
- **Output**: paste directly / copy only; optional auto-Enter, “Keep my clipboard intact”, single-click send; **per-snippet output override**; capture hotkey (clipboard → snippet in one press).
- **Manager**: **roomy body editor** (`⤢ Enlarge` opens it in its own window; unsaved changes are always confirmed — on closing it, and on switching to another snippet), **placeholder highlighting** (tinted by kind; dead snippet refs / invalid date formats / unclosed braces are squiggled red with a reason on hover; nothing is highlighted when placeholders are off — the status bar says so instead), **code-friendly** (the enlarged window always shows line numbers and offers 13 code formats for syntax highlighting; Enter keeps indentation, `Tab` indents a multi-line selection, no-wrap mode), category colors (six, or none), drag reorder / move, **multi-select batch move / delete** (Ctrl / Shift select, then right-click), undo delete, **trash (30-day restore, with body preview)**, duplicate-abbr warning, usage stats, save feedback.
- **Data**: local JSON, hot-reload (auto-merges external edits / sync), sync-conflict notice, export / import backup, **daily auto-backup (10 kept)**, start with Windows (optionally elevated).
- **Localization**: **18 UI languages** (Simplified / Traditional Chinese, English, 日本語, 한국어, Español, Français, Deutsch, Русский, العربية …) with **right-to-left mirroring for Arabic**, switched live in Settings. Dark and light themes (or follow Windows), switched live too.
- **Robustness**: single instance (a second launch summons the search panel instead of double-installing hooks); CI runs tests plus a window smoke-check on every push and publishes an x64 installer and four portable ZIPs (x64/ARM64, with or without the runtime) on `v*` tags.

## Data & sync

In Settings → Data, select a local backup by date and size. To migrate, export a ZIP outside the library, save the new folder selection, then import. Check the contents and target path before confirming the overwrite.

> An unreadable index stops writes. Imports validate categories and images; a failed export keeps the previous backup. A failed data-folder switch keeps the previous path.

Data folder (default `Documents\QuickText`, changeable in Settings, can point at a sync drive):

```text
<data folder>/
  ├─ index.json        # category order + each category's file name and color
  ├─ <category>.json   # the snippets in that category (Snippet[])
  ├─ trash.json        # soft-deleted snippets (auto-purged after 30 days)
  └─ images/           # image files for image snippets
```

- `Snippet`: `{ Id, Name, Abbr, Body, UseVariables, OutputMode, ImagePath, CodeFormat?, UpdatedAt }` (`IsImage` is derived from `ImagePath` and written too; keys are read case-insensitively).
- **Atomic writes** (`*.tmp` → `File.Replace`) so a sync never reads a half-written file; `FileSystemWatcher` hot-reload (coalesced), with a self-write guard.
- Machine-local state stays **out of the sync folder**: settings in `%APPDATA%\QuickText\settings.json`, usage counts / favorites in `%APPDATA%\QuickText\usage.stats` (they change on every send and would conflict across machines), daily auto-backups in `%APPDATA%\QuickText\backups\`.
- **Keep data with the app**: turn it on under **Settings → Keep data with the app** — it drops a `QuickText.portable` marker next to `QuickText.exe` and **applies on the next restart** (the first portable start carries your settings and usage across, so you don't reconfigure). Settings, usage, backups, downloaded updates and the default library then live under `<exe folder>\Data\` instead of `%APPDATA%` / Documents. Reopen Settings before restarting to review or reverse the choice. The app must sit in a writable location (a USB stick, not `Program Files`); the **text library moves via Export / Import backup**. The installer uses the current user’s Run entry, and portable ZIPs use a Startup-folder shortcut. Administrator startup uses a local, per-user Task Scheduler task and may ask for same-account UAC consent. Use **Repair startup** after moving the executable. Leave it off for the installed layout above (the right choice when the data folder is a sync drive).<br>_(It has to be a marker file, not a plain setting — it decides where `settings.json` itself lives; the switch only takes effect next start, never disturbing the current session.)_

## Brand

Assets live in `assets/branding/`: `quicktext-mark.svg` (primary), `quicktext-mark-mono.svg` (monochrome), `quicktext.ico` (16–256, app / tray icon), `quicktext-256.png`, `quicktext-social.png` (1200×630 og:image), `quicktext-social-2x.png` (2400×1260 @2x), `brand.html` (brand sheet). The mark is a **text I-beam caret** on a mint tile beside an amber block of just-landed text — “text▮”, i.e. putting your text at the cursor. Palette “terminal dusk”: mint (the app accent `#3DC2A0`) + amber `#F2B457` on teal-biased ink; a sans wordmark paired with Cascadia Code mono.

## Architecture

Pure Core (no Win32, unit-testable) kept separate from Win32/UI.

**`src/QuickText.Core`** — everything testable without a window:

- `Models`, `Persistence` (`Store`, `UsageStore`, `JsonConfig`)
- `Search` (`SearchIndex`), `Abbr` (`AbbrMatcher`), `Pinyin`
- `Snippets` (`Placeholders`, `PlaceholderScanner`, `CodeLanguages`)
- `Settings`, `Localization` (.resx, 18 languages)

**`src/QuickText.App`** — the WPF layer:

- Windows: `SearchPanel` / `ManagerWindow` / `SettingsWindow` / `BodyEditorWindow` / `AppDialog` / `VariablesDialog`
- Body editors: `BodyEditor` (native TextBox with the custom-drawn `PlaceholderLayer` and `LineNumberGutter`) and `CodeEditor` (AvalonEdit)
- `Ui/Syntax` (bundled YAML/INI/Shell highlighting plus the dark and light token palettes), `Ui/Theme.xaml` + `Ui/Theme.Light.xaml`
- `Interop`: `GlobalHotkey`, `KeyboardHook`, `PasteEngine`, `Autostart`, `NativeMethods`

**`tests/QuickText.Core.Tests`** — Core unit tests (xUnit).

**`tests/QuickText.App.Tests`** — Isolated Windows/WPF regression tests for saves, restores, library switching, layout, keyboard translation, and system interaction policies.

## Build & run

```bash
dotnet build QuickText.sln -c Debug
dotnet test --project tests/QuickText.Core.Tests -c Release
dotnet test --project tests/QuickText.App.Tests -c Release
dotnet run  --project src/QuickText.App        # or run QuickText.exe under bin
```

Publish a single-file portable build (win-x64 / win-arm64), with or without the .NET runtime bundled:

```bash
dotnet publish src/QuickText.App -c Release -p:PublishProfile=win-x64                 # standalone, no runtime needed
dotnet publish src/QuickText.App -c Release -p:PublishProfile=win-x64-needs-dotnet10  # much smaller, needs the .NET 10 desktop runtime
dotnet publish src/QuickText.App -c Release -p:PublishProfile=win-arm64
dotnet publish src/QuickText.App -c Release -p:PublishProfile=win-arm64-needs-dotnet10
```

Requires the .NET 10 SDK. Windows only (Win32 global hotkey / keyboard hook / clipboard).

## About the 365 Open Source Plan

Project **#023** of the [365 Open Source Plan](https://github.com/rockbenben/365opensource) — one person + AI, 300+ open-source projects in a year.

[Submit your idea →](https://365.aishort.top/) · [Discord](https://discord.gg/PZTQfJ4GjX) · [Telegram](https://t.me/aishort_top)
