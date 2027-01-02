[English](README.md) | Français | [Deutsch](README.de.md) | [Nederlands](README.nl.md) | [Español](README.es.md)

# Persienne

<p align="center">
  <picture>
    <source media="(prefers-color-scheme: dark)" srcset="docs/images/persienne-fr-dark.png">
    <img alt="Persienne : censurez vos PDF pour de bon. Traitement local, logiciel libre." src="docs/images/persienne-fr-light.png" width="100%">
  </picture>
</p>

Persienne censure un fichier PDF sur votre ordinateur. Vous choisissez ce qui doit disparaître,
et Persienne écrit une **copie** dans laquelle ce qui se trouve sous les carrés noirs est retiré
pour de bon : ce n'est pas un simple dessin posé par-dessus. **Votre fichier d'origine n'est
jamais modifié.**

![Masquer n'est pas supprimer : sous un simple cache noir, le nom « Camille Verdelais » se retrouve encore ; dans la copie censurée, il n'y est plus.](docs/images/comparaison-fr.png)

## Télécharger Persienne

<p>
  <a href="https://apps.microsoft.com/detail/9nw4k8wnr379"><img src="https://get.microsoft.com/images/fr%20dark.svg" alt="Obtenir sur Microsoft Store" height="56"></a>
</p>

**Sous Windows, installez Persienne depuis le Microsoft Store (conseillé)**, sans écran
d'avertissement ; voyez [Depuis le Microsoft Store](#depuis-le-microsoft-store). Les
téléchargements directs ci-dessous restent proposés, pour Windows comme pour Linux.

Ouvrez la page des versions : <https://github.com/Alexis-VS-CSharp/Persienne/releases>.
Si la page est introuvable, connectez-vous à GitHub avec un compte qui a accès à ce dépôt. Si
elle ne propose encore aucune version, voyez [Publier une nouvelle version](#publier-une-nouvelle-version).

Sous la version la plus récente, cliquez sur **un seul** fichier, celui de votre ordinateur :

| Votre ordinateur | Fichier à télécharger |
|---|---|
| Windows, processeur x64 (AMD64 : Intel ou AMD) | **Persienne-windows-x64-setup.exe** (conseillé) ou **Persienne-windows-x64.zip** |
| Windows, processeur ARM64 | **Persienne-windows-arm64-setup.exe** (conseillé) ou **Persienne-windows-arm64.zip** |
| Linux, Debian ou Ubuntu (x64) | **Persienne-linux-x64.deb** |
| Linux, Fedora (x64) | **Persienne-linux-x64.rpm** |
| Autre distribution Linux (x64) | **Persienne-linux-x64.AppImage** |
| Linux, Debian ou Ubuntu (ARM64) | **Persienne-linux-arm64.deb** |
| Linux, Fedora (ARM64) | **Persienne-linux-arm64.rpm** |
| Autre distribution Linux (ARM64) | **Persienne-linux-arm64.AppImage** |

Aucun de ces fichiers n'est signé (Persienne n'a pas de certificat d'éditeur).

## Installer sur Windows

Il vous faut un PC sous Windows 64 bits. Pour savoir quel processeur il a, ouvrez
**Paramètres**, **Système**, **Informations système** (ou **À propos de**), et lisez la ligne
**Type du système** :

- « processeur x64 » (aussi appelé AMD64) : prenez un fichier **x64** ;
- « processeur ARM » (« basé sur ARM ») : prenez un fichier **arm64**.

### Depuis le Microsoft Store

Sous Windows, c'est la voie conseillée. Cliquez sur le bouton ci-dessus, ou cherchez Persienne
dans l'application **Microsoft Store** de Windows (Windows 10 version 1809 au minimum) :

- sans l'écran « Windows a protégé votre ordinateur », car Microsoft signe l'application ;
- le Store choisit la version adaptée à votre processeur et met Persienne à jour ;
- désinstaller cette version pourra **supprimer aussi le modèle d'IA** téléchargé, qu'il faudrait
  alors télécharger de nouveau après une réinstallation (ce comportement n'a pas été vérifié).

Les consignes qui suivent concernent les fichiers téléchargés depuis GitHub.

### Avec l'installeur

1. Téléchargez **Persienne-windows-x64-setup.exe** ou **Persienne-windows-arm64-setup.exe**.
2. Dans votre dossier « Téléchargements », double-cliquez sur le fichier. Si Windows affiche
   « Windows a protégé votre ordinateur », c'est attendu : cliquez sur
   **Informations complémentaires**, puis sur **Exécuter quand même**.
3. Si vous voulez un raccourci sur le Bureau, cochez **Créer une icône sur le Bureau**.
   Cliquez sur **Suivant**, puis sur **Installer**, puis sur **Terminer**.
4. Ouvrez **Persienne** depuis le menu Démarrer.

L'installation se fait pour votre compte seulement, sans droits d'administrateur.

**Mettre à jour.** Persienne peut le faire depuis ses [Réglages](#les-réglages). Vous pouvez
aussi le faire à la main : fermez-le, téléchargez le nouvel installeur et lancez-le. Il remplace
l'ancienne version, sans rien désinstaller avant.

**Désinstaller.** Fermez Persienne, ouvrez **Paramètres**, **Applications**, puis
**Applications installées** (ou **Applications et fonctionnalités**), et désinstallez
**Persienne** (affiché avec son numéro de version). Le modèle d'IA reste sur le PC : voir
[Supprimer le modèle d'IA sous Windows](#supprimer-le-modèle-dia-sous-windows).

### Sans installer, avec le zip

1. Téléchargez **Persienne-windows-x64.zip** ou **Persienne-windows-arm64.zip**.
2. Dans votre dossier « Téléchargements », faites un clic droit sur le fichier, puis
   **Extraire tout…**, et choisissez où ranger Persienne. N'ouvrez pas le programme depuis
   l'intérieur du zip : il a besoin de tous les fichiers extraits.
3. Ouvrez le dossier extrait et double-cliquez sur **Persienne.exe**. Il se trouve au milieu de
   nombreux autres fichiers, qui doivent rester avec lui. Windows peut masquer la fin du nom :
   cherchez alors « Persienne », de type « Application ».
4. Au premier lancement, si Windows affiche « Windows a protégé votre ordinateur », cliquez sur
   **Informations complémentaires**, puis sur **Exécuter quand même**.

Il n'y a rien d'autre à installer. Pour retrouver Persienne facilement, faites un clic droit sur
**Persienne.exe** et créez un raccourci sur le Bureau, ou épinglez-le au menu Démarrer.

**Mettre à jour.** Depuis les [Réglages](#les-réglages), la mise à jour lance l'installeur :
Persienne est alors installé sur l'ordinateur, et le dossier décompressé reste à supprimer à la
main (avec votre ancien raccourci). Pour rester sans installation, téléchargez le nouveau zip,
extrayez-le dans un nouveau dossier, puis supprimez l'ancien (et refaites votre raccourci). Dans
les deux cas, le modèle d'IA déjà téléchargé est rangé à part et reste en place.

**Désinstaller.** Supprimez le dossier où vous avez extrait Persienne, et votre raccourci. Le
modèle d'IA reste sur le PC.

### Supprimer le modèle d'IA sous Windows

Tant que Persienne est installé, le plus simple est le bouton **Désinstaller l'IA locale** des
[Réglages](#les-réglages). Sinon, collez `%LOCALAPPDATA%` dans la barre d'adresse de
l'Explorateur de fichiers, appuyez sur Entrée, puis supprimez le dossier `Persienne` (il contient
aussi vos réglages).

## Installer sur Linux

Il vous faut un ordinateur à processeur x64 (Intel ou AMD) ou ARM 64 bits (ARM64), avec un
bureau graphique et la bibliothèque système glibc en version 2.28 au minimum (la commande
`ldd --version` affiche la vôtre). Les distributions sans glibc, comme Alpine, ne conviennent
pas.

Pour savoir quel processeur vous avez, ouvrez un terminal et lancez `uname -m` :

- `x86_64` : prenez un fichier **x64** ;
- `aarch64` : prenez un fichier **arm64**.

Les processeurs ARM 32 bits (réponse `armv7l`, par exemple) ne sont pas pris en charge.

Les paquets ne sont pas signés, et il n'y a pas de dépôt en ligne : votre gestionnaire de mises
à jour ne proposera jamais de nouvelle version de Persienne. Persienne peut en revanche
rechercher et installer la nouvelle version depuis ses [Réglages](#les-réglages).

**Une limite propre à Linux : on ne peut pas glisser un PDF dans la fenêtre.** L'écran
d'accueil y affiche « Ouvrez un PDF » : utilisez le bouton **Ouvrir un PDF…** ou
**Ouvrir…**.

### Debian et Ubuntu (.deb)

Ouvrez un terminal dans le dossier où se trouve le fichier téléchargé, puis lancez :

```sh
sudo apt install ./Persienne-linux-x64.deb      # processeur x64
sudo apt install ./Persienne-linux-arm64.deb    # processeur ARM64
```

Lancez seulement la ligne qui correspond à votre processeur.

Ouvrez ensuite **Persienne** depuis le menu des applications.

- **Mettre à jour** : téléchargez le nouveau fichier et relancez la même commande.
- **Désinstaller** : `sudo apt remove persienne`

### Fedora (.rpm)

Ouvrez un terminal dans le dossier où se trouve le fichier téléchargé, puis lancez :

```sh
sudo dnf install ./Persienne-linux-x64.rpm      # processeur x64
sudo dnf install ./Persienne-linux-arm64.rpm    # processeur ARM64
```

Lancez seulement la ligne qui correspond à votre processeur.

Utilisez bien `dnf` : les Fedora récentes refusent ce paquet non signé avec `rpm -i`. Ouvrez
ensuite **Persienne** depuis le menu des applications.

- **Mettre à jour** : téléchargez le nouveau fichier et relancez la même commande.
- **Désinstaller** : `sudo dnf remove persienne`

### Autres distributions (.AppImage)

L'AppImage est un seul fichier, qui ne s'installe pas.

1. Rangez **Persienne-linux-x64.AppImage** (ou **Persienne-linux-arm64.AppImage**) où vous
   voulez.
2. Rendez-le exécutable : clic droit, **Propriétés**, puis l'option qui autorise à l'exécuter
   comme un programme (son nom varie selon le bureau). Ou, dans un terminal ouvert dans son
   dossier : `chmod +x Persienne-linux-x64.AppImage`, ou
   `chmod +x Persienne-linux-arm64.AppImage`
3. Double-cliquez dessus, ou lancez `./Persienne-linux-x64.AppImage`, ou
   `./Persienne-linux-arm64.AppImage`.

L'AppImage n'installe pas ce qui manque au système. Elle a besoin :

- des bibliothèques qu'un bureau Debian ou Ubuntu possède d'ordinaire (affichage X11, OpenGL,
  fontconfig, ICU, OpenSSL, certificats) ;
- de FUSE (la commande `fusermount` ou `fusermount3`). Sans lui, lancez
  `./Persienne-linux-x64.AppImage --appimage-extract-and-run`, ou
  `./Persienne-linux-arm64.AppImage --appimage-extract-and-run`.

Elle n'ajoute rien au menu des applications.

- **Mettre à jour** : remplacez le fichier par le nouveau, et rendez-le à son tour exécutable.
- **Désinstaller** : supprimez le fichier.

### Supprimer le modèle d'IA sous Linux

La désinstallation de Persienne laisse le modèle d'IA en place. Avant de désinstaller, le plus
simple est le bouton **Désinstaller l'IA locale** des [Réglages](#les-réglages). Sinon, effacez
le dossier `~/.local/share/Persienne` (dans votre dossier personnel ; `.local` est un dossier
caché, que Ctrl+H affiche dans la plupart des gestionnaires de fichiers) ; il contient aussi vos
réglages.

## Le modèle d'IA (à télécharger une fois)

Pour trouver les noms de personnes et les adresses, Persienne utilise un modèle d'IA qui n'est dans
aucun des fichiers à télécharger. L'application vous guide :

1. Ouvrez un PDF, puis cliquez sur **Détecter les noms et adresses**.
2. La première fois, une fenêtre demande votre accord. Cliquez sur **Télécharger (476 Mo)**
   (ou sur **Pas maintenant** pour renoncer).
3. Environ **476 Mo** sont téléchargés depuis le site huggingface.co, **une seule fois**. Une
   barre montre la progression. Le bouton **Interrompre** arrête tout ; un téléchargement
   interrompu repart de zéro la fois suivante.

**Vos documents ne sont jamais envoyés** : la détection se fait entièrement sur votre
ordinateur. En dehors de ce téléchargement, Persienne n'utilise Internet que pour les mises à
jour : chercher une nouvelle version (au lancement si vous l'avez accepté, ou quand vous le
demandez) et la télécharger quand vous cliquez. Voir [Les Réglages](#les-réglages). La
détection, elle, fonctionne hors ligne.

## Censurer un PDF

![Tout se passe sur votre ordinateur : PDF original, sélection et détection, relecture, copie censurée. L'original reste intact.](docs/images/fonctionnement-fr.png)

1. **Ouvrir** : cliquez sur **Ouvrir…** (ou **Ouvrir un PDF…** sur l'écran d'accueil). Sous
   Windows, vous pouvez aussi glisser le PDF dans la fenêtre ; sous Linux, cela ne fonctionne
   pas. Un PDF protégé par un mot de passe, ou dont les droits sont restreints, est refusé :
   enregistrez-en d'abord une copie sans protection.
2. **Marquer ce qui doit disparaître**, avec une ou plusieurs de ces méthodes :
   - **Texte** : faites glisser la souris sur le texte, comme dans un traitement
     de texte.
   - **Rectangle** : tracez un cadre sur n'importe quelle partie de la page (photo, signature,
     tampon, page scannée).
   - Chercher un mot : saisissez-le dans la case « Mot à censurer », puis cliquez sur
     **Chercher**. Toutes les occurrences en mots entiers sont trouvées, avec ou sans
     majuscules et accents.
   - **Repérer les données sensibles** : e-mails, téléphones, IBAN, cartes bancaires, numéros
     de sécurité sociale, SIREN et SIRET.
   - **Détecter les noms et adresses** : par l'IA (voir ci-dessus).
3. **Relire la liste**, à droite. Cliquez sur une ligne pour voir l'endroit dans la page. Une
   ligne cochée sera censurée ; décochez-la pour garder le passage. La corbeille (ou la touche
   Suppr) retire la ligne choisie. Les flèches **Annuler** (Ctrl+Z) et **Rétablir** (Ctrl+Y)
   reviennent sur vos actions. **Toutes**, **À censurer** et **Refusées** filtrent la liste sans
   rien changer à la censure. **Tout refuser** décoche tous
   les résultats trouvés automatiquement, **Tout rétablir** les coche de nouveau ; vos tracés à
   la main ne changent pas.
4. **Après une détection par IA, la relecture est obligatoire** : relisez la liste, ajoutez ce
   qui manque, puis cliquez sur **Valider la relecture**. L'export reste bloqué tant que ce
   n'est pas fait, et tout changement de la liste demande une nouvelle validation.
5. **Exporter** : cliquez sur **Exporter la copie censurée…** et choisissez où l'enregistrer. Le
   nom proposé est celui de l'original suivi de « -censure ». Persienne relit la copie avant de la
   garder ; s'il reste du contenu sous un carré noir, aucune copie n'est écrite.
6. **Vérifier** : ouvrez la copie et relisez-la en entier avant de la diffuser.

Sous la page, une barre flottante permet de changer de page et de taille d'affichage. À gauche,
les miniatures mènent à chaque page et montrent en noir ce qui sera censuré.

Persienne n'enregistre pas votre travail en cours : la liste des zones est perdue à la fermeture.
S'il reste des zones non exportées, il vous demande avant (**Abandonner les zones** ou
**Revenir au document**).

### Les Réglages

En haut à droite, le bouton rond **Réglages** ouvre l'écran des réglages. **Fermer** vous ramène
à votre document, tel que vous l'avez laissé.

- **Thème** : **Clair** ou **Sombre**, et six jeux de couleurs (**Bleu volet**, celui de départ,
  **Olivier**, **Glycine**, **Rouge basque**, **Ardoise** et **Contraste élevé**). Votre choix
  est retenu au prochain lancement. Les pages du document restent blanches.
- **Langue** : **English**, **Français**, **Deutsch**, **Nederlands** ou **Español**. Au départ,
  Persienne suit la langue de l'ordinateur. **La nouvelle langue s'applique au prochain
  lancement de Persienne.**
- **IA locale** : l'écran indique si le modèle d'IA est installé. **Désinstaller l'IA locale**
  supprime ses fichiers (476 Mo) après confirmation (**Désinstaller** ou **Conserver**). Le
  reste de Persienne ne change pas, et la prochaine détection proposera de télécharger de nouveau
  le modèle.
- **Version installée** : le numéro de votre Persienne.
- **Mises à jour** : voir ci-dessous.

**Chercher une nouvelle version.** La vérification au lancement est désactivée tant que vous ne
l'acceptez pas. Dès le premier lancement, un bandeau vous la propose : **Accepter** ou
**Refuser**. Il revient à chaque lancement tant que vous n'avez pas répondu. Vous pouvez changer d'avis avec l'interrupteur **Vérifier au lancement**. Le bouton
**Rechercher une mise à jour** fonctionne même si cette vérification est désactivée. Persienne
demande alors à GitHub quelle est la dernière version, sans envoyer ni document ni identifiant.
Quand la vérification au lancement trouve une version plus récente, un bandeau l'annonce, avec le
bouton **Voir la mise à jour**. Sans Internet, Persienne démarre comme d'habitude, sans message
d'erreur.

**Installer la nouvelle version.** Cliquez sur **Télécharger et installer** (la taille du fichier
est indiquée sur le bouton). Rien n'est téléchargé avant ce clic. La suite dépend de votre
installation :

- **Windows, avec l'installeur** : l'installeur démarre et Persienne se ferme. Suivez ses étapes,
  puis rouvrez Persienne depuis le menu Démarrer. S'il reste des zones non exportées, Persienne
  demande d'abord s'il faut les abandonner.
- **Windows, avec le zip** : même chose, mais l'installeur installe Persienne sur l'ordinateur.
  Le dossier décompressé reste en place : supprimez-le à la main.
- **AppImage** : le fichier est remplacé. Fermez puis relancez Persienne.
- **.deb et .rpm** : le système demande votre mot de passe. Fermez ensuite puis relancez
  Persienne.
- **Microsoft Store** : les mises à jour passent par le Store ; Persienne ne cherche et
  n'installe rien lui-même.

Si Persienne ne peut pas proposer de fichier adapté à votre installation, le bouton **Ouvrir la
page des versions** le remplace.

## Les limites à connaître

- **L'IA peut oublier des noms ou des adresses**, et en proposer à tort. Elle ne cherche rien
  d'autre (ni dates de naissance, ni numéros de dossier, par exemple).
- **Le repérage des données sensibles ne reconnaît que la liste ci-dessus**, d'après la forme
  des numéros, surtout français. Il peut en manquer.
- **Les images et les pages scannées ne sont pas analysées** : ni la recherche, ni le repérage,
  ni l'IA n'y voient rien s'il n'y a pas de texte. Censurez-les avec l'outil **Rectangle**.
- **Seul ce qui est marqué est censuré.** Un nom marqué à un endroit peut rester ailleurs :
  cherchez-le avec **Chercher**.
- **Le nom du fichier n'est pas censuré.** S'il contient un nom ou un numéro, changez-le à
  l'export.
- Persienne retire de la copie des informations cachées (auteur et autres propriétés du document,
  commentaires, pièces jointes). En revanche, **les calques masqués, les liens, les signets et
  les scripts du PDF peuvent rester**, avec leur contenu. Pour un document sensible, vérifiez-les
  dans votre lecteur PDF.
- Dans la copie, les champs de formulaire ne sont plus modifiables, et une signature
  électronique n'est plus valable.

## En cas de problème

- **« Le moteur d'IA (ONNX Runtime) ne se charge pas sur ce système »** : un composant de
  Windows manque peut-être. Vous pouvez essayer d'installer le « Microsoft Visual C++
  Redistributable » qui correspond à la version de Persienne installée, puis relancer Persienne :
  version x64 <https://aka.ms/vs/17/release/vc_redist.x64.exe>, version ARM64
  <https://aka.ms/vs/17/release/vc_redist.arm64.exe>. Le message affiché donne le bon lien.
- **« Le modèle n'a pas pu être installé »** : vérifiez votre connexion Internet et l'espace
  libre sur le disque, puis cliquez de nouveau sur **Détecter les noms et adresses**.
- **« Le modèle d'IA … ne se charge pas »** : supprimez le dossier indiqué dans le message,
  puis cliquez de nouveau sur **Détecter les noms et adresses** : Persienne proposera de le
  télécharger à nouveau.
- **« Une petite image … n'est couverte qu'en partie »** : agrandissez le rectangle pour
  couvrir toute l'image.

## La ligne de commande

Persienne existe aussi en ligne de commande, pour les personnes habituées au terminal (projet
`src/Persienne`, aide avec `persienne --help`). Elle **n'est ni dans les zips, ni dans les installeurs,
ni dans les paquets Linux** : il faut la construire à partir du code source. La commande `persienne`
installée par le .deb et le .rpm ouvre l'application graphique.

## Publier une nouvelle version

Les fichiers à télécharger sont fabriqués par GitHub, à la demande. **C'est nécessaire au moins
une fois pour que la toute première version existe.**

1. Sur la page GitHub du dépôt, ouvrez l'onglet **Actions**.
2. Dans la liste de gauche, choisissez **Publication**.
3. Cliquez sur **Run workflow**, indiquez un numéro de version jamais utilisé (par exemple
   `1.0.0`), puis confirmez avec le bouton **Run workflow**.
4. Quand l'exécution est terminée (coche verte), la version apparaît sur la page des versions,
   avec ses dix fichiers :
   - **Persienne-windows-x64-setup.exe** et **Persienne-windows-x64.zip** ;
   - **Persienne-windows-arm64-setup.exe** et **Persienne-windows-arm64.zip** ;
   - **Persienne-linux-x64.deb**, **Persienne-linux-x64.rpm** et **Persienne-linux-x64.AppImage** ;
   - **Persienne-linux-arm64.deb**, **Persienne-linux-arm64.rpm** et
     **Persienne-linux-arm64.AppImage**.

Avant de publier, GitHub installe et démarre les installeurs Windows et les paquets Linux
(Debian 12, Ubuntu 26.04, Fedora 45, et l'AppImage sur Ubuntu 24.04), ces derniers en x64 sur
une machine x64 et en arm64 sur une machine ARM64. Si un essai échoue, rien n'est publié.

La même exécution fabrique le paquet du Microsoft Store, **store-windows**, qui n'apparaît pas
sur la page des versions : il se télécharge au bas de la page de l'exécution, puis s'envoie à la
main au Store. Il est essayé à part (**essai-store**). **Son échec ne bloque pas la version
GitHub** : vérifiez cet essai avant tout envoi.

## Confidentialité

Persienne traite vos documents sur votre ordinateur. Le détail est dans la
[politique de confidentialité](CONFIDENTIALITE.fr.md).

## Licence

Persienne est distribué sous licence [GNU AGPL, version 3](LICENSE).
