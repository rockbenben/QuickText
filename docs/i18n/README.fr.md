<img align="right" src="../../assets/branding/quicktext-256.png" width="64" alt="QuickText">

# QuickText

<em>un gestionnaire d'extraits et expanseur de texte dans la barre d'état de Windows.</em>

[⬇ Télécharger la dernière version (Releases)](https://github.com/rockbenben/QuickText/releases/latest) · Windows · x64 installateur · x64/ARM64 Portable

<details>
<summary>Langues</summary>

[English](../../README.md) · [简体中文](../../README.zh.md) · [繁體中文](README.zh-Hant.md) · [日本語](README.ja.md) · [한국어](README.ko.md) · [Español](README.es.md) · [Português](README.pt.md) · **Français** · [Deutsch](README.de.md) · [Italiano](README.it.md) · [Русский](README.ru.md) · [Tiếng Việt](README.vi.md) · [ไทย](README.th.md) · [Bahasa Indonesia](README.id.md) · [हिन्दी](README.hi.md) · [বাংলা](README.bn.md) · [العربية](README.ar.md) · [Türkçe](README.tr.md)

</details>

![Appelez le panneau au-dessus de n’importe quelle fenêtre, tapez quelques lettres, le fragment atterrit au curseur](../images/quicktext-demo.webp)

**Ne tapez plus jamais deux fois la même chose.** QuickText réside dans la zone de notification de Windows : enregistrez une seule fois les textes que vous saisissez encore et encore — e-mail, adresses, signatures, modèles, réponses toutes faites, images — puis, dans **n'importe quel champ de saisie**, tapez quelques touches ou une abréviation et le texte se dépose juste à l'emplacement de votre curseur. Multiligne, caractères spéciaux et emoji préservés caractère par caractère.

- WPF / .NET 10, exe portable en un seul fichier, **sans compte, hors ligne par défaut** — seule la vérification des mises à jour facultative contacte GitHub.
- Les données sont du **JSON local** dans votre propre dossier — placez-le dans Dropbox / OneDrive / un NAS pour le synchroniser.
- Thèmes sombre et clair (ou suivre Windows), **18 langues d'interface** (avec miroir de droite à gauche pour l'arabe), les réglages s'appliquent instantanément.

## Le voir en 30 secondes

Dans **n'importe quel endroit où vous pouvez taper** — disons que vous avez besoin de votre e-mail dans une fenêtre de chat :

1. **Appeler** — appuyez sur `Ctrl+Shift+8` ; le panneau apparaît au-dessus de la fenêtre active. Relâchez les touches et appuyez à nouveau sur le raccourci pour masquer le panneau.
2. **Rechercher** — tapez quelques lettres ; les correspondances sont surlignées. La recherche porte sur le nom, le pinyin (complet + initiales), l'abréviation et le corps. Quand seul le corps correspond, la ligne de résultat affiche la ligne qui a correspondu.
3. **Entrée** — l'e-mail est collé **là où se trouvait votre curseur**. Terminé.

- Ne tapez rien pour parcourir par catégorie, avec `Récents` / `Favoris` épinglés en haut ; ceux que vous utilisez le plus **remontent automatiquement** en tête. Une catégorie vide affiche le message d’état vide et le bouton « Ajouter un extrait », qui range le nouvel extrait dedans ; les rappels de ligne en pied de page disparaissent.
- `↑↓` déplacer · `←→` changer de catégorie · `Alt+1–9` sélection rapide · double-clic sur un extrait pour l’envoyer · `Esc` pour fermer.
- Sélectionnez la requête avec `Ctrl+F` et ouvrez les catégories avec `Alt+↓`. La recherche se limite à la catégorie choisie, même si son nom contient des espaces. Sans résultat, recherchez les mêmes mots partout ou appuyez sur `Enter` pour créer un extrait dans cette catégorie.
- Dans les catégories, `Ctrl+1` affiche les 9 extraits les plus utilisés et `Ctrl+2` tous les favoris. Cliquez sur l’étoile à côté d’un extrait ou appuyez sur `Ctrl+D` pour l’ajouter aux favoris ou l’en retirer.
- Les résultats affichent le terme trouvé dans son contexte. Dépliez l’aperçu avec `Ctrl+Space`, parcourez les longs textes avec `Page Up` / `Page Down` ou ouvrez l’image en taille réelle depuis la barre d’aperçu.
- Chaque ligne indique l’action (copier, coller ou coller puis appuyer sur Entrée). Le pied du panneau reprend celle de la sélection. Sans cible, seul le texte ou l’image est copié. Le panneau épinglé affiche brièvement le résultat.
- Pendant la composition du texte, l’éditeur de méthode de saisie (IME) gère la touche `Enter`. Une fois le texte validé, appuyez sur `Enter` pour envoyer le résultat sélectionné.

## Téléchargement

[↓ QuickText](https://github.com/rockbenben/QuickText/releases/latest) · Windows x64 / ARM64

| Paquet | Exécution |
| --- | --- |
| `QuickText-<tag>-setup.exe` — Installateur (x64) | inclus |
| `QuickText-<tag>-win-x64.zip` — Portable | inclus |
| `QuickText-<tag>-win-arm64.zip` — Portable | inclus |
| `QuickText-<tag>-win-x64-needs-dotnet10.zip` — Compact | [.NET 10 Desktop Runtime](https://dotnet.microsoft.com/download/dotnet/10.0) (x64) |
| `QuickText-<tag>-win-arm64-needs-dotnet10.zip` — Compact | [.NET 10 Desktop Runtime](https://dotnet.microsoft.com/download/dotnet/10.0) (ARM64) |

Les nouvelles installations s’appliquent à l’utilisateur actuel par défaut. La mise à niveau conserve la portée de l’installation, pour l’utilisateur actuel ou pour tous les utilisateurs. [Supprimer l’ancienne copie si les versions 1.5.0 et 1.5.1 sont toutes deux installées (en anglais)](../duplicate-install.md#english)

La désinstallation conserve vos données et supprime les entrées de démarrage de QuickText qui pointent vers cette copie. Celles des profils des utilisateurs déconnectés peuvent nécessiter une suppression manuelle.

`SHA256SUMS.txt` · `certutil -hashfile <file> SHA256` · `gh attestation verify <file> -R rockbenben/QuickText`

Le fichier n'est pas signé, Windows SmartScreen avertit donc au premier lancement : cliquez sur **Informations complémentaires → Exécuter quand même**.


## Où l'utiliser

Partout où vous **tapez la même chose encore et encore sous Windows**. Il réside dans la zone de notification et fonctionne dans tous les champs de saisie (fenêtres de chat, formulaires de navigateur, éditeurs, clients de messagerie — sans être lié à une seule application). C'est un **gestionnaire de fragments et un expandeur de texte (text expander) en un**, avec en plus la recherche pinyin, les modèles à variables et les images.

| Qui                                     | Ce qu'ils enregistrent                                                                                                                            |
| --------------------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------- |
| **Support / e-commerce**                | Réponses toutes faites, réponses standard, textes promotionnels, QR codes ou photos de produits                                                   |
| **Ventes / affaires**                   | Modèles d'e-mail, phrases d'accroche, devis, formules de politesse                                                                                |
| **Développeurs / ops**                  | Commandes, config, JSON, code standard (`{...}` émis tel quel, jamais interprété)                                                                 |
| **Bureau / remplissage de formulaires** | E-mail, adresse, téléphone, numéros de pièce d'identité, modèles de comptes rendus (vous invitent à saisir, se souviennent de la dernière valeur) |
| **RH / administratif / juridique**      | Notifications d'intégration, notifications standard, clauses de non-responsabilité — local, hors ligne, adapté au contenu sensible                |

> **Avant d'y mettre quoi que ce soit de sensible.** Les extraits sont enregistrés en **JSON en clair**, sans chiffrement et volontairement : vous pouvez ainsi les lire, les comparer et les modifier vous-même. Pour des modèles et des formules toutes faites sur une machine que vous seul utilisez, c'est très bien. Cela veut aussi dire qu'un numéro de pièce d'identité ou un mot de passe placé là est lisible par tout ce qui peut lire le fichier — y compris les autres programmes lancés sous votre compte, et le service de synchronisation si vous mettez le dossier dans Dropbox / OneDrive. Pour de vrais secrets, utilisez un gestionnaire de mots de passe et réservez QuickText au texte que vous laisseriez volontiers en évidence.

## Trois façons d'y accéder — choisissez celle qui convient

Même bibliothèque, trois façons de l'exploiter ; mélangez-les librement :

| Façon                        | Comment déclencher                                                             | Idéal pour                                                      |
| ---------------------------- | ------------------------------------------------------------------------------ | --------------------------------------------------------------- |
| 🔍 **Recherche par panneau** | `Ctrl+Shift+8` → taper → Entrée                                                | Beaucoup de fragments, usage occasionnel, choisir en parcourant |
| ⌨️ **Abréviation en ligne**  | Tapez simplement `;sig` puis Espace / Tab / Entrée                             | Phrases fixes à haute fréquence, sans panneau                   |
| 🧩 **Modèle à variables**    | Récupérez un fragment avec `{variables}` par l'une des deux méthodes ci-dessus | E-mail / formulaires : un même modèle, quelques mots changés    |

- **Les images aussi** : ajoutez depuis le presse-papiers ou un fichier, collées comme image à l'envoi ; les images peuvent avoir des abréviations, tapez donc l'abréviation et obtenez l'image (QR codes, signatures avec logo).
- **Sortie par fragment** : les phrases de chat s'envoient automatiquement après le collage, les fragments de code jamais — ils ne se gênent pas.

Tous les détails sur les abréviations et les variables se trouvent dans **En détail** ci-dessous — les sections **Espaces réservés** et **Abréviations**.

---

**En détail**

## Fonctionne dès l'installation

Double-cliquez sur **`QuickText.exe`** ; il réside dans la **zone de notification** (pas de bouton dans la barre des tâches). Au **premier lancement**, il :

- dépose une petite **bibliothèque de démarrage** (deux catégories ; textes de démarrage en anglais, japonais ou chinois — les autres langues d’interface utilisent l’anglais) pour que vous puissiez l'essayer immédiatement ;
- affiche une bulle avec le raccourci d'appel — par défaut **`Ctrl+Shift+8`**.

- Les icônes en haut à droite du panneau : **＋ Nouveau** · **Gestionnaire** (ouvre l'éditeur) · **Réglages** · **📌 Épingler** (garde le panneau ouvert après un envoi, pour en enchaîner plusieurs). Accédez directement au Gestionnaire / aux Réglages sans repasser par la zone de notification.
- `Ctrl+P` épingle ou détache le panneau. Une fois le panneau épinglé, les résultats restent visibles après utilisation d’un extrait et le texte de recherche est sélectionné. Choisissez un autre résultat ou saisissez une nouvelle recherche. `F1` affiche ou masque les raccourcis disponibles.

## Ajouter / modifier vos textes

Dans la corbeille, `Ctrl+F` recherche le nom, le texte, l’abréviation ou la catégorie d’origine. Sélectionnez un extrait pour voir le texte ou l’image. Avec `Ctrl` ou `Shift`, restaurez plusieurs extraits dans leurs catégories d’origine. Le bouton pour vider la corbeille est masqué pendant le filtrage. `Esc` efface la recherche.

> Le remplacement et le retrait d’images nécessitent aussi un enregistrement. Les anciennes images sont supprimées après réussite ; abandonner conserve l’original.

![Gestionnaire : catégories et fragments à gauche, éditeur à droite](../images/quicktext-manager.webp)

> Si l’enregistrement échoue, le gestionnaire conserve le brouillon et reste sur l’extrait actuel. La recherche utilise le dernier contenu enregistré avec succès. Réessayez lorsque le fichier est accessible en écriture. L’annulation d’une suppression enregistre d’abord l’extrait, puis retire sa copie de la corbeille. En cas d’échec, réessayez avec Ctrl+Z lorsque le fichier est accessible en écriture.

- **Zone de notification → Ouvrir le Gestionnaire** — l'éditeur complet : catégories et fragments à gauche, éditeur à droite. Ajouter/renommer/supprimer des catégories (avec une **étiquette de couleur** : 6 couleurs ou aucune), modifier les fragments (nom, abréviation, corps, image). Glissez pour réordonner ou déplacer entre catégories ; `Ctrl+Z` annule une suppression. Le renommage conserve la position de la catégorie. Utilisez ↑ / ↓ pour réordonner les catégories ou les extraits un par un. Sélectionnez plusieurs extraits avec Ctrl ou Maj, puis choisissez ou créez une catégorie dans le menu de déplacement.
- **Zone de notification → Nouveau depuis le presse-papiers** — créez un nouveau fragment à partir du presse-papiers actuel et ouvrez-le dans le Gestionnaire pour le compléter (appuyez sur **Enregistrer** pour l'écrire sur le disque ; fermer le Gestionnaire demande s'il faut enregistrer ou abandonner).
- **Créer dans le panneau** — tapez le texte dans le champ de recherche et appuyez sur `Ctrl+N` pour l'enregistrer comme nouveau fragment (ce texte devient le corps ; `@catégorie …` le classe dans cette catégorie, même si elle est vide) et sauter au Gestionnaire pour le compléter (`Ctrl+E` modifie celui qui est sélectionné).

> **Texte long / code** : le bouton `⤢` au-dessus du corps l'ouvre dans un éditeur presque plein écran (ou appuyez sur `Ctrl+Shift+Enter` dans le corps) ; `Esc` ou « Terminé » met fin à l'édition ; si vous avez modifié quelque chose, il demande d'abord s'il faut enregistrer ou abandonner. Avec « Activer les espaces réservés {variable} » coché, les jetons sont **colorés selon leur type** — les variables en cyan, les jetons automatiques comme `{date}` en ambre, `{snippet:x}` en violet, `{cursor}` en cyan pointillé — tandis qu'un nom de fragment mal orthographié, un format de date invalide ou une accolade non fermée reçoit un **soulignement rouge ondulé** dont le survol révèle la raison. Tout cela se colle **tel quel** à l'envoi, ce qui n'était auparavant détectable qu'après avoir collé la mauvaise chose. Survoler un jeton de date affiche aussi un aperçu de sa valeur résolue. Pour du code, laissez la case décochée : la coloration est alors entièrement désactivée, si bien qu'un corps plein de `{}` reste silencieux, et la barre d'état indique juste combien de jetons seront produits tels quels. Également inclus : **Entrée conserve l'indentation** et **`Tab` indente toute une sélection multiligne**.
>
> Dans le texte du gestionnaire, utilisez `Ctrl+Shift+F` ou, dans l’éditeur agrandi, `Ctrl+F`. `Enter` et `Shift+Enter` parcourent les résultats. `Esc` ferme d’abord la recherche. Si les variables sont activées, la barre du bas permet d’insérer un champ ou de passer au suivant.
>
> Déposez une image dans l’éditeur ou utilisez un fichier ou le presse-papiers pour l’ajouter ou la remplacer. Cliquez dessus pour l’adapter à la fenêtre ou l’afficher à 100 %. Le retrait conserve le texte.
>
> La fenêtre agrandie **affiche toujours les numéros de ligne**, et son pied de page propose un sélecteur de **format de code** — JSON, YAML, XML, HTML, Markdown, SQL, Python, JavaScript/TypeScript, C#, Java, PowerShell, Shell et INI, 13 au total — qui colore la syntaxe du corps et s'en souvient par fragment. **Le texte stocké reste brut et ce qui est collé ne change pas.** La coloration des espaces réservés peint l'arrière-plan tandis que la coloration syntaxique teinte les caractères, si bien que les deux ne se contredisent jamais : un corps JSON contenant des `{variables}` montre à la fois sa structure et ses variables.

## Espaces réservés (un modèle, de nombreuses situations) · activation par fragment

La saisie commence au premier champ vide. `Tab` change de champ et « Champ vide suivant » ignore les champs remplis. La dernière valeur est prioritaire. La flèche ou `Ctrl+D` rétablit la valeur par défaut. Les listes acceptent du texte libre et les champs peuvent rester vides.

`Ctrl+K` recherche une catégorie dans le gestionnaire. Sélectionnez avec ↑ / ↓, changez avec `Enter` et effacez avec `Esc`. La recherche conserve le brouillon et la sélection. **Déplacer ici** déplace les extraits sélectionnés vers ce résultat. Utilisez **…** ou le clic droit pour renommer, recolorer, réordonner ou supprimer la catégorie.

Dans le gestionnaire, `Ctrl+3` recherche un extrait dans toutes les catégories par nom, abréviation, contenu ou nom de catégorie. Affinez les résultats avec les filtres avancés. Cliquez sur un résultat ou appuyez sur `Enter` pour le retrouver dans sa catégorie. Les boutons de la ligne permettent de mettre cet extrait en favori ou de le déplacer seul. `Ctrl+3` reprend la dernière recherche.

Dans toutes les catégories, regroupez les résultats par catégorie dans l’ordre de la bibliothèque. Tout sélectionner près d’un titre ne coche que les résultats du groupe. Cliquez sur le nombre d’utilisations ou la date de modification pour afficher d’abord les extraits fréquents ou récemment modifiés. Un second clic inverse l’ordre. Désactivez le regroupement pour trier tous les résultats ensemble sans modifier l’ordre enregistré.

Cliquez sur le titre pour réduire ou développer un groupe, ou utilisez le bouton du haut pour tous les groupes. Réduire un groupe décoche ses résultats. Tout sélectionner ne concerne que les groupes ouverts. Appuyez sur `Ctrl+G`, saisissez une partie du nom et choisissez avec ↑ / ↓. `Enter` ouvre la catégorie au premier résultat. `Esc` revient sans changer la recherche ni le tri.

Un clic droit sur un résultat permet de prévisualiser, modifier, localiser, ajouter aux favoris ou déplacer ce seul extrait, même si plusieurs sont cochés. Le crayon sous l’étoile ouvre la modification rapide.

Faites glisser le titre ou le texte vers la catégorie cible. Si le résultat est coché, tous les résultats cochés sont déplacés, sinon lui seul. La catégorie en surbrillance affiche le total avant et après. Appuyez sur `Esc` pour annuler.

La barre compte uniquement les extraits déplacés. Dépliez-la pour vérifier les catégories et positions d’origine. Utilisez **Annuler le déplacement** ou `Ctrl+Z` dans les résultats avant de fermer la barre, de déplacer à nouveau, de supprimer, de recharger ou de fermer le gestionnaire. La nouvelle catégorie est conservée.

`F1` affiche les raccourcis dans la recherche ou les résultats. `Ctrl+Shift+G` bascule le regroupement, `Ctrl+↑ / ↓` ouvre le groupe voisin et `Ctrl+Enter` coche ou décoche. `Ctrl+Shift+A` sélectionne les résultats dépliés, `Ctrl+Shift+D` modifie les favoris et `Ctrl+M` déplace la sélection. `F6` passe de la recherche à la liste. Dans la liste, `Space` coche, `Ctrl+A` sélectionne tout et `Delete` ouvre la confirmation de suppression. Dans la liste, `Shift+↑ / ↓` étend ou réduit la plage cochée.

Cliquez sur l’icône d’aperçu ou appuyez sur `Ctrl+Space` dans la recherche pour voir le texte intégral ou l’image. `F2` ouvre l’édition, `Ctrl+PageUp` / `Ctrl+PageDown` parcourt les résultats, `Ctrl+S` enregistre et `Esc` revient à la liste. Les extraits qui ne correspondent plus disparaissent des résultats.

Cochez des résultats ou sélectionnez tous les résultats actuels. Survolez le nombre de sélections pour voir les catégories d’origine. La barre du bas permet de déplacer les extraits, de les ajouter aux favoris ou de les en retirer si tous sont favoris. Les résultats masqués par un filtre sont décochés. Le déplacement ignore les extraits déjà à destination.

Avant la suppression, vérifiez les noms et le nombre par catégorie. Annuler la suppression remet tout le lot à sa place dans les catégories d’origine. Restaurer… affiche uniquement ce lot pour replacer les extraits choisis dans leurs catégories d’origine. Les autres restent dans la corbeille.

Dans le gestionnaire, cliquez sur l’étoile pour changer les favoris. Un clic droit ajoute la sélection ou la retire si tout est marqué. `Ctrl+1` affiche les neuf extraits les plus utilisés et `Ctrl+2` tous les favoris. Recherchez par catégorie, nom, abréviation ou texte et cliquez sur un résultat pour ouvrir sa catégorie. `Esc` efface la recherche puis revient aux catégories.

`Ctrl+Shift+L` ouvre les filtres avancés pour combiner type, favoris et utilisation avec la recherche. Vérifiez le nombre puis appuyez sur `Enter` pour afficher les résultats ou `Esc` pour annuler. Le × efface les filtres et conserve la recherche. Les catégories, les récents et les favoris ont des filtres distincts dans cette fenêtre. Le filtre d’inactivité de 30 jours exclut les extraits jamais utilisés.

Dans le gestionnaire, **Trier** s’applique aux catégories, aux extraits récents et aux favoris. Choisissez le nombre d’utilisations, la dernière utilisation ou la modification pour voir la valeur sur chaque ligne. Rouvrez le menu pour inverser le tri. Seul l’affichage de la fenêtre change. Le déplacement entre catégories reste possible. Revenez à l’ordre par défaut et effacez le filtre pour réorganiser manuellement.

Dans le gestionnaire, utilisez `Ctrl+N` pour créer, `Ctrl+D` pour dupliquer et `F2` pour renommer. La copie suit l’original et conserve le contenu et les paramètres de sortie, sans abréviation. Si le nom existe déjà, acceptez la suggestion ou gardez votre nom.

Cochez plusieurs extraits. Cliquez sur le compteur pour vérifier la sélection parmi les résultats et retirer des éléments. Choisissez une destination ou vérifiez la catégorie, le nombre et les noms avant de les mettre à la corbeille. La croix × de la barre ne garde que l’extrait en cours de modification.

Après la suppression, la catégorie et les noms apparaissent sous l’éditeur. Cliquez sur **Annuler** ou appuyez sur `Ctrl+Z` hors d’un champ de texte pour restaurer tout le dernier lot supprimé. Pour les suppressions plus anciennes, ouvrez la corbeille à côté. À sa fermeture, le premier extrait du dernier lot restauré est sélectionné.

Faites glisser la poignée à six points sur la moitié supérieure ou inférieure d’une ligne pour insérer avant ou après. La ligne marque l’emplacement et l’en-tête indique la position. Déposez une ligne sélectionnée sur une catégorie en surbrillance ou un résultat de catégorie pour déplacer la sélection dans l’ordre de la liste. Effacez le filtre des extraits pour réordonner.

Dans le gestionnaire, Ctrl+S enregistre et Ctrl+F sélectionne le texte du filtre. Le filtre ne cherche que dans la catégorie actuelle. L’effacer conserve la sélection multiple et le brouillon. L’indication des modifications non enregistrées reste visible jusqu’à leur enregistrement ou leur abandon, même après un échec d’enregistrement.

L’en-tête indique la catégorie, le nom et la position. Parcourez les résultats filtrés avec les flèches ou `Ctrl+PageUp` et `Ctrl+PageDown`. Les champs modifiés figurent à côté du bouton d’enregistrement. Au changement, vous pouvez enregistrer, ignorer les modifications ou annuler.

La liste du gestionnaire affiche la première ligne du texte et, le cas échéant, l’abréviation avec son préfixe. Cliquez sur × pour effacer la recherche du panneau ou le filtre du gestionnaire ; effacer le filtre conserve le brouillon en cours. Les listes se partagent la hauteur disponible et les actions d’image passent à la ligne dans les fenêtres étroites.

Limitez la recherche au nom, au texte ou à l’abréviation. L’aperçu montre le passage trouvé dans le texte. Vous pouvez sélectionner tous les résultats actuels ou n’en garder qu’un. Dans le champ de recherche, `Esc` efface la saisie.

Les espaces réservés sont un **interrupteur par fragment** : cochez « **Activer les espaces réservés {variable}** » dans l'éditeur du Gestionnaire et les jetons ci-dessous sont résolus à l'envoi ; **laissé décoché (par défaut), le corps est envoyé tel quel** — le code, les scripts et le JSON pleins de `{...}` littéraux ne sont jamais mal interprétés ni source d'invite.

> Mise à niveau : les espaces réservés étaient auparavant toujours actifs. Le premier lancement après la mise à niveau coche automatiquement l'interrupteur pour les **fragments existants** dont le corps contient `{...}`, de sorte que rien ne change dans le comportement ; décochez-le dans le Gestionnaire pour ceux qui sont réellement du code.

Une fois activés, ces espaces réservés sont résolus à l'envoi :

| Espace réservé                    | Ce qu'il fait                                                                                                                                                                                                                                                                                        |
| --------------------------------- | ---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| `{name}` (n'importe quel libellé) | **Vous invite à le remplir** avant le collage ; **se souvient de votre dernière valeur** pour ne pas redemander aux répétitions                                                                                                                                                                      |
| `{name:John}`                     | Variable avec une **valeur par défaut**, pré-remplie dans l'invite                                                                                                                                                                                                                                   |
| `{env\|dev\|test\|prod}`          | Variable avec des **options** — l'invite affiche une liste déroulante (la première option sert aussi de valeur par défaut ; la saisie libre reste autorisée)                                                                                                                                         |
| `{clipboard}`                     | Insère le contenu actuel du presse-papiers                                                                                                                                                                                                                                                           |
| `{cursor}`                        | Laisse le curseur à cet endroit après le collage (supprime aussi l'Entrée automatique)                                                                                                                                                                                                               |
| `{date}` `{time}` `{datetime}`    | Insère la date/l'heure actuelle ; prend en charge les décalages comme `{date+7}` (dans 7 jours) et des formats personnalisés comme `{date=yyyy-MM-dd}` / `{time=HH:mm:ss}`, combinables avec un décalage : `{date+7=MM-dd}`. Les alias chinois `{日期}` / `{时间}` / `{日期时间}` fonctionnent aussi |
| `{uuid}` `{random}`               | Valeurs aléatoires : un UUID / 6 chiffres, régénérées à chaque occurrence                                                                                                                                                                                                                            |
| `{snippet:name}`                  | **Insère le corps d'un autre fragment** (jusqu'à 3 niveaux de profondeur, sans risque de boucle) — gardez les signatures partagées à un seul endroit                                                                                                                                                 |

Exemple : une signature `Best regards,\n{name}` (avec espaces réservés activés) → demande le nom à l'envoi → colle la signature complète.

## Abréviations (développement au fil de la frappe, sans panneau) · optionnel

Donnez une **abréviation** à un fragment pour le développer directement dans n'importe quel champ de saisie. Le **préfixe de déclenchement** se définit une seule fois dans les Réglages (par défaut `;`) :

1. Dans le Gestionnaire, tapez uniquement l'**abréviation elle-même** — par ex. `sig` pour votre signature. Le préfixe est ajouté automatiquement (ne le retapez pas) ; le champ affiche le préfixe actuel `;` devant. Les paramètres affichent un aperçu du préfixe. Cliquez sur le nombre de conflits près du filtre pour trouver les doublons dans toutes les catégories. Enregistrez après avoir appliqué une suggestion.
2. Dans n'importe quel champ de saisie, tapez **`;sig`** (= préfixe + abréviation) puis **Espace / Tab / Entrée** → il supprime `;sig` et développe le corps (un `{placeholder}` invite d'abord lorsque ce fragment a les espaces réservés activés).
3. **Erreur de frappe ?** Appuyez sur **Retour arrière juste après** le développement pour le rétablir en `;sig` (même fenêtre, dans les 5 s).

Détails : la correspondance est **insensible à la casse** (`;SIG` se déclenche avec Verr. Maj activé) ; une faute corrigée avec Retour arrière se développe quand même ; deux fragments partageant une abréviation reçoivent un **avertissement en ligne** dans le Gestionnaire ; et le menu de la zone de notification propose une bascule en un clic **« Suspendre le développement »** (pour les démos/jeux).

> **À propos du préfixe :** le préfixe (par défaut `;`) empêche la frappe ordinaire / le pinyin de déclencher par erreur une abréviation nue. Modifiez-le sous **Réglages → Abréviations → Préfixe de déclenchement** (en `,`, `:`, …) ou **laissez-le vide**. Une abréviation préfixée est autodélimitée et se déclenche même collée au texte précédent (par ex. `thx;sig`) ; sans préfixe, elle ne se déclenche qu'en tant que mot à part entière (jamais comme la fin d'un mot plus long comme `graf`). Vous pouvez aussi désactiver les abréviations par application (une liste noire, par ex. `cmd.exe; putty.exe`) ou les désactiver complètement.

Lorsque les abréviations sont activées, les touches mortes permettent toujours de saisir normalement les caractères accentués, comme Š, Č et Ř en tchèque.

## Sortie et réglages courants (Zone de notification → Réglages)

La barre latérale indique les réglages courants sous chaque catégorie. Si la fenêtre est peu haute, survolez la catégorie pour les afficher. Les modifications non enregistrées sont conservées quand vous changez de catégorie. La fenêtre est redimensionnable ; sur un écran bas, le contenu défile et Enregistrer reste visible. Utilisez les flèches dans la barre latérale ou Ctrl+Tab pour changer de catégorie.

> La copie seule dans le presse-papiers s’applique aussi aux abréviations. Changer de fenêtre pendant la sortie annule les frappes en attente. Le démarrage élevé nécessite un compte administrateur. Une autorisation UAC du même compte peut être demandée. Même en mode portable, la tâche reste sur ce PC.

- **Sortie** Choisissez le collage direct (par défaut), la copie seule (collez avec `Ctrl+V`) ou le collage suivi d’Entrée. Le réglage global d’Entrée concerne uniquement le panneau de recherche. Activé pour un extrait dans le gestionnaire, il concerne aussi son abréviation. Un marqueur de curseur actif supprime cet appui. Le clic simple et la restauration du presse-papiers sont indépendants.
- **Position du panneau** — suivre la fenêtre active (par défaut) / suivre le curseur de texte / se souvenir de la dernière position.
- **Méthode d'appel (choisissez-en une)** — ① **combinaison de touches** : cliquez sur le champ et appuyez sur une nouvelle (les touches ordinaires nécessitent `Ctrl`/`Alt`/`Shift`/`Win` ; les touches de fonction **`F1`–`F24` fonctionnent seules**) ; ou ② **tapoter un modificateur** : **tapotez une ou deux fois un modificateur** (par ex. `Ctrl` droit, `Shift` droit) pour appeler (un modificateur seul ne peut pas être un raccourci normal, il est donc détecté au tapotement). Choisir le tapotement désactive la combinaison — les deux sont mutuellement exclusifs, on voit donc toujours clairement lequel est actif.
  Cliquez sur le champ pour saisir un raccourci, Échap pour annuler. Vous pouvez rétablir le raccourci d’ouverture ou effacer celui de capture rapide. En cas de conflit, essayez un autre raccourci ou modifiez l’attribution existante. Enregistrez pour appliquer.
- **Raccourci de capture** — deuxième combinaison optionnelle qui **enregistre silencieusement le presse-papiers comme nouveau fragment** (retour par bulle, sans fenêtre). Dans la zone de notification, choisissez **Enregistrer le texte du presse-papiers** pour enregistrer immédiatement ou **Nouveau depuis le presse-papiers…** pour modifier le texte avant de l’enregistrer.
- **Dossier de données** — pointez-le vers un lecteur de synchronisation ; **exporter / importer une sauvegarde** (zip, validée avec confirmation d'écrasement) ; **sauvegarde automatique** quotidienne sur cette machine (les 10 plus récentes conservées, accès au dossier en un clic).
- **Langue** — **18 langues** : English · 简体中文 · 繁體中文 · 日本語 · 한국어 · Español · Português · Français · Deutsch · Italiano · Русский · Tiếng Việt · ไทย · Bahasa Indonesia · हिन्दी · বাংলা · العربية (RTL) · Türkçe, changées instantanément. **Démarrer avec Windows** en option, y compris **en administrateur à la connexion** (approbation UAC unique à l’activation, puis plus aucune demande au démarrage).
- **Thème** — sombre (par défaut) / clair / suivre Windows, appliqué dès le clic, sans redémarrage.
- **Vérifier les mises à jour** — désactivé par défaut ; si activé, se connecte à GitHub au démarrage pour vérifier et télécharger une nouvelle version sur le disque local (ne remplace jamais le programme en cours d'exécution ; le seul moment où l'application accède à Internet). « Vérifier maintenant » l'exécute à la demande.

## Aide-mémoire clavier

Le menu de la zone de notification affiche les raccourcis configurés. Un clic droit sur un résultat permet de copier, de gérer les favoris, de modifier ou de créer un extrait. Dans le gestionnaire, un clic droit permet de dupliquer un extrait ou de déplacer ou supprimer la sélection.

| Action                                                 | Touches                                                                         |
| ------------------------------------------------------ | ------------------------------------------------------------------------------- |
| Appeler / fermer le panneau                            | `Ctrl+Shift+8` (configurable) / `Esc`                                           |
| Sélectionner / changer de catégorie / sélection rapide | `↑↓` / `←→` / `Alt+1–9`                                                         |
| Envoyer                                                | `Enter` ou double-clic sur un extrait (simple clic en option)                                  |
| Ajouter / retirer des favoris                          | `Ctrl+D`                                                                        |
| Créer / modifier dans le panneau                       | `Ctrl+N` / `Ctrl+E`                                                             |
| Aperçu : agrandir / réduire                            | `Ctrl+Space` (quand un aperçu s’affiche)                                        |
| Annuler la suppression (Gestionnaire)                  | `Ctrl+Z`                                                                        |
| Abréviation : déclencher / annuler                     | taper l'abréviation + Espace·Tab·Entrée / Retour arrière après le développement |

---

## Fonctionnalités en un coup d'œil

- **Appel** : raccourci global — une **combinaison de touches** (les touches de fonction fonctionnent comme une seule touche) ou **tapotement simple/double d'un modificateur** (par ex. Ctrl droit), **au choix** ; le panneau suit la fenêtre active / le curseur de texte / la position mémorisée ; les boutons de la rangée supérieure sautent vers **Nouveau / Gestionnaire / Réglages** ; épinglez-le pour en envoyer plusieurs à la suite ; déplaçable et redimensionnable avec taille mémorisée.
- **Recherche** : nom / pinyin / initiales / abréviation / corps, surlignés ; **ex æquo départagés par la fréquence d'usage (frecency)** ; `@catégorie mots-clés` restreint la recherche à une catégorie (`@catégorie` seul la parcourt).
- **Contenu** : texte brut (multiligne, caractères spéciaux, emoji sans perte), espaces réservés (valeurs par défaut / listes déroulantes d'options / imbrication de fragments / formats de date personnalisés / uuid / random — **activation par fragment**), **images** (depuis le presse-papiers ou un fichier, collées comme image à l'envoi ; **les images peuvent aussi avoir des abréviations** — tapez l'abréviation, obtenez l'image).
- **Abréviations** : déclenchées par une touche de fin, invite de variables, annulation en une frappe, correction de faute par Retour arrière, insensible à la casse, préservation des accents par touches mortes, un clic rompt le jeton, avertissement de doublon, liste noire par application, **suspension en un clic depuis la zone de notification**.
- **Sortie** : coller directement / copier uniquement ; en option Entrée automatique, restaurer le presse-papiers, envoi au simple clic ; **remplacement de sortie par fragment** ; raccourci de capture (presse-papiers → fragment en une frappe).
- **Gestionnaire** : **éditeur de corps spacieux** (`⤢ Agrandir` l'ouvre dans sa propre fenêtre ; les modifications non enregistrées sont toujours confirmées : à la fermeture, et au passage à un autre élément), **coloration des espaces réservés** (colorée selon le type ; les références de fragment mortes / formats de date invalides / accolades non fermées sont soulignées en rouge ondulé avec la raison au survol ; rien n'est coloré quand les espaces réservés sont désactivés — la barre d'état l'indique à la place), **adapté au code** (la fenêtre agrandie affiche toujours les numéros de ligne et propose 13 formats de code pour la coloration syntaxique ; Entrée conserve l'indentation, `Tab` indente une sélection multiligne, mode sans retour à la ligne), couleurs de catégorie (6, ou aucune), réorganisation / déplacement par glisser, **déplacement / suppression par lot en sélection multiple** (sélection Ctrl / Shift, puis clic droit), annulation de suppression, **corbeille (restauration sous 30 jours, avec aperçu du corps)**, avertissement de doublon d'abréviation, statistiques d'usage, retour après enregistrement.
- **Données** : JSON local, rechargement à chaud (fusionne automatiquement les modifications externes / la synchronisation), avis de conflit de synchronisation, exporter / importer une sauvegarde, **sauvegarde automatique quotidienne (10 conservées)**, démarrer avec Windows (en administrateur en option).
- **Localisation** : **18 langues d'interface** (chinois simplifié / traditionnel, English, 日本語, 한국어, Español, Français, Deutsch, Русский, العربية …) avec **miroir de droite à gauche pour l'arabe**, changées en direct dans les Réglages. Thèmes sombre et clair (ou suivre Windows), également en direct.
- **Robustesse** : instance unique (un second lancement appelle le panneau de recherche au lieu d'installer les hooks en double) ; la CI exécute les tests plus une vérification de fumée de fenêtre à chaque push et publie un installateur x64 et quatre ZIP portables (x64/ARM64, avec ou sans environnement d’exécution) sur les étiquettes `v*`.

## Données et synchronisation

Dans Paramètres → Données, choisissez une sauvegarde par date et taille. Pour migrer, exportez un ZIP hors de la bibliothèque, enregistrez le dossier cible puis importez. Vérifiez le contenu et la destination avant le remplacement.

> Un index illisible bloque les écritures. L’import vérifie les catégories et images ; un export échoué conserve la sauvegarde précédente. Si le changement de dossier échoue, le chemin précédent est conservé.

Dossier de données (par défaut `Documents\QuickText`, modifiable dans les Réglages, peut pointer vers un lecteur de synchronisation) :

```text
<dossier de données>/
  ├─ index.json        # ordre des catégories + nom de fichier et couleur de chaque catégorie
  ├─ <catégorie>.json   # les fragments de cette catégorie (Snippet[])
  ├─ trash.json        # fragments supprimés en douceur (purgés automatiquement après 30 jours)
  └─ images/           # fichiers image des fragments image
```

- `Snippet` : `{ Id, Name, Abbr, Body, UseVariables, OutputMode, ImagePath, CodeFormat?, UpdatedAt }` (`IsImage` est dérivé de `ImagePath` et écrit aussi ; les clés sont lues sans tenir compte de la casse).
- **Écritures atomiques** (`*.tmp` → `File.Replace`) pour qu'une synchronisation ne lise jamais un fichier écrit à moitié ; rechargement à chaud par `FileSystemWatcher` (fusionné), avec une garde contre les auto-écritures.
- L'état local à la machine reste **hors du dossier de synchronisation** : réglages dans `%APPDATA%\QuickText\settings.json`, compteurs d'usage / favoris dans `%APPDATA%\QuickText\usage.stats` (ils changent à chaque envoi et entreraient en conflit d'une machine à l'autre), sauvegardes automatiques quotidiennes dans `%APPDATA%\QuickText\backups\`.
- **Conserver les données à côté de l’application** — **Réglages → Conserver les données à côté de l’application** — il dépose un marqueur `QuickText.portable` à côté de `QuickText.exe` et **s'applique au prochain redémarrage** (le premier démarrage en mode portable transfère vos réglages et votre usage, vous n'avez donc pas à tout reconfigurer). Les réglages, l'usage, les sauvegardes et la bibliothèque par défaut résident alors sous **`<dossier de l'exe>\Data\`. L’édition installée utilise l’entrée Run de l’utilisateur actuel, et le ZIP portable utilise un raccourci dans le dossier Démarrage. Le démarrage administrateur utilise une tâche locale d’ouverture de session pour le même compte. Après un déplacement, réparez le démarrage dans les réglages.

## Marque

Les ressources se trouvent dans `assets/branding/` : `quicktext-mark.svg` (principal), `quicktext-mark-mono.svg` (monochrome), `quicktext.ico` (16–256, icône d'application / de zone de notification), `quicktext-256.png`, `quicktext-social.png` (og:image 1200×630), `quicktext-social-2x.png` (2400×1260 @2x), `brand.html` (charte de marque). Le logo est un **curseur d'insertion en I** sur une tuile menthe, à côté d'un bloc ambre de texte tout juste déposé — « text▮ », c'est-à-dire placer votre texte au curseur. Palette « terminal dusk » : menthe (l'accent de l'application `#3DC2A0`) + ambre `#F2B457` sur une encre tirant vers le sarcelle ; un logotype sans empattement associé à la police à chasse fixe Cascadia Code.

## Architecture

Un Core pur (sans Win32, testable unitairement) tenu à l'écart de Win32/UI.

| Projet                       | Contenu                                                                                                                                                                                                                       |
| ---------------------------- | ----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| `src/QuickText.Core`         | `Models`, `Persistence` (`Store`, `UsageStore`, `JsonConfig`), `Search` (`SearchIndex`), `Abbr` (`AbbrMatcher`), `Snippets` (`Placeholders`), `Pinyin`, `Settings`, `Localization` (.resx, 18 langues)                        |
| `src/QuickText.App`          | Interface WPF (`SearchPanel` / `ManagerWindow` / `SettingsWindow` / `AppDialog` / `VariablesDialog`), `Ui/Theme.xaml` (thème sombre), `Interop` (`GlobalHotkey`, `KeyboardHook`, `PasteEngine`, `Autostart`, `NativeMethods`) |
| `tests/QuickText.Core.Tests` | Tests unitaires du Core (xUnit)                                                                                                                                                                                               |

**`tests/QuickText.App.Tests`** — Tests Windows/WPF isolés pour l’enregistrement, la restauration, le changement de bibliothèque, la disposition, la traduction du clavier et les interactions système.

## Compiler et exécuter

```bash
dotnet build QuickText.sln -c Debug
dotnet test --project tests/QuickText.Core.Tests -c Release
dotnet test --project tests/QuickText.App.Tests -c Release
dotnet run  --project src/QuickText.App        # ou exécuter QuickText.exe sous bin
```

Publier une version portable en un seul fichier (win-x64 / win-arm64) :

```bash
dotnet publish src/QuickText.App -c Release -p:PublishProfile=win-x64
dotnet publish src/QuickText.App -c Release -p:PublishProfile=win-x64-needs-dotnet10
dotnet publish src/QuickText.App -c Release -p:PublishProfile=win-arm64
dotnet publish src/QuickText.App -c Release -p:PublishProfile=win-arm64-needs-dotnet10
```

Nécessite le SDK .NET 10. Windows uniquement (raccourci global Win32 / hook clavier / presse-papiers).

## À propos du 365 Open Source Plan

Projet **#023** du [365 Open Source Plan](https://github.com/rockbenben/365opensource) — une personne + l'IA, plus de 300 projets open source en un an.

[Proposez votre idée →](https://365.aishort.top/) · [Discord](https://discord.gg/PZTQfJ4GjX) · [Telegram](https://t.me/aishort_top)
