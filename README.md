# Caviar

Caviar censure un fichier PDF sur votre ordinateur. Vous choisissez ce qui doit disparaître,
et Caviar écrit une **copie** dans laquelle ce qui se trouve sous les carrés noirs est retiré
pour de bon : ce n'est pas un simple dessin posé par-dessus. **Votre fichier d'origine n'est
jamais modifié.**

## Télécharger Caviar

Ouvrez la page des versions : <https://github.com/Alexis-VS-CSharp/caviar/releases>.
Si la page est introuvable, connectez-vous à GitHub avec un compte qui a accès à ce dépôt. Si
elle ne propose encore aucune version, voyez [Publier une nouvelle version](#publier-une-nouvelle-version).

Sous la version la plus récente, cliquez sur **un seul** fichier, celui de votre ordinateur :

| Votre ordinateur | Fichier à télécharger |
|---|---|
| Windows, processeur x64 (AMD64 : Intel ou AMD) | **Caviar-windows-x64-setup.exe** (conseillé) ou **Caviar-windows-x64.zip** |
| Windows, processeur ARM64 | **Caviar-windows-arm64-setup.exe** (conseillé) ou **Caviar-windows-arm64.zip** |
| Linux, Debian ou Ubuntu (x64) | **Caviar-linux-x64.deb** |
| Linux, Fedora (x64) | **Caviar-linux-x64.rpm** |
| Autre distribution Linux (x64) | **Caviar-linux-x64.AppImage** |

Aucun de ces fichiers n'est signé (Caviar n'a pas de certificat d'éditeur).

## Installer sur Windows

Il vous faut un PC sous Windows 64 bits. Pour savoir quel processeur il a, ouvrez
**Paramètres**, **Système**, **Informations système** (ou **À propos de**), et lisez la ligne
**Type du système** :

- « processeur x64 » (aussi appelé AMD64) : prenez un fichier **x64** ;
- « processeur ARM » (« basé sur ARM ») : prenez un fichier **arm64**.

### Avec l'installeur (conseillé)

1. Téléchargez **Caviar-windows-x64-setup.exe** ou **Caviar-windows-arm64-setup.exe**.
2. Dans votre dossier « Téléchargements », double-cliquez sur le fichier. Si Windows affiche
   « Windows a protégé votre ordinateur », c'est attendu : cliquez sur
   **Informations complémentaires**, puis sur **Exécuter quand même**.
3. Si vous voulez un raccourci sur le Bureau, cochez **Créer une icône sur le Bureau**.
   Cliquez sur **Suivant**, puis sur **Installer**, puis sur **Terminer**.
4. Ouvrez **Caviar** depuis le menu Démarrer.

L'installation se fait pour votre compte seulement, sans droits d'administrateur.

**Mettre à jour.** Caviar ne se met pas à jour tout seul. Fermez-le, téléchargez le nouvel
installeur et lancez-le : il remplace l'ancienne version, sans rien désinstaller avant.

**Désinstaller.** Fermez Caviar, ouvrez **Paramètres**, **Applications**, puis
**Applications installées** (ou **Applications et fonctionnalités**), et désinstallez
**Caviar** (affiché avec son numéro de version). Le modèle d'IA reste sur le PC : voir
[Supprimer le modèle d'IA sous Windows](#supprimer-le-modèle-dia-sous-windows).

### Sans installer, avec le zip

1. Téléchargez **Caviar-windows-x64.zip** ou **Caviar-windows-arm64.zip**.
2. Dans votre dossier « Téléchargements », faites un clic droit sur le fichier, puis
   **Extraire tout…**, et choisissez où ranger Caviar. N'ouvrez pas le programme depuis
   l'intérieur du zip : il a besoin de tous les fichiers extraits.
3. Ouvrez le dossier extrait et double-cliquez sur **Caviar.exe**. Il se trouve au milieu de
   nombreux autres fichiers, qui doivent rester avec lui. Windows peut masquer la fin du nom :
   cherchez alors « Caviar », de type « Application ».
4. Au premier lancement, si Windows affiche « Windows a protégé votre ordinateur », cliquez sur
   **Informations complémentaires**, puis sur **Exécuter quand même**.

Il n'y a rien d'autre à installer. Pour retrouver Caviar facilement, faites un clic droit sur
**Caviar.exe** et créez un raccourci sur le Bureau, ou épinglez-le au menu Démarrer.

**Mettre à jour.** Téléchargez le nouveau zip, extrayez-le dans un nouveau dossier, puis
supprimez l'ancien (et refaites votre raccourci). Le modèle d'IA déjà téléchargé est rangé à
part et reste en place.

**Désinstaller.** Supprimez le dossier où vous avez extrait Caviar, et votre raccourci. Le
modèle d'IA reste sur le PC.

### Supprimer le modèle d'IA sous Windows

Collez `%LOCALAPPDATA%` dans la barre d'adresse de l'Explorateur de fichiers, appuyez sur
Entrée, puis supprimez le dossier `Caviar`.

## Installer sur Linux

Il vous faut un PC à processeur x64 (Intel ou AMD ; les processeurs ARM ne sont pas pris en
charge sous Linux), avec un bureau graphique et la bibliothèque système glibc en version 2.28
au minimum (la commande `ldd --version` affiche la vôtre). Les distributions sans glibc, comme
Alpine, ne conviennent pas.

Les paquets ne sont pas signés, et il n'y a pas de dépôt en ligne : votre gestionnaire de mises
à jour ne proposera jamais de nouvelle version de Caviar.

**Une limite propre à Linux : on ne peut pas glisser un PDF dans la fenêtre.** L'écran
d'accueil y affiche « Ouvrez un PDF » : utilisez le bouton **Ouvrir un PDF…** ou
**Ouvrir…**.

### Debian et Ubuntu (.deb)

Ouvrez un terminal dans le dossier où se trouve le fichier téléchargé, puis lancez :

```sh
sudo apt install ./Caviar-linux-x64.deb
```

Ouvrez ensuite **Caviar** depuis le menu des applications.

- **Mettre à jour** : téléchargez le nouveau fichier et relancez la même commande.
- **Désinstaller** : `sudo apt remove caviar`

### Fedora (.rpm)

Ouvrez un terminal dans le dossier où se trouve le fichier téléchargé, puis lancez :

```sh
sudo dnf install ./Caviar-linux-x64.rpm
```

Utilisez bien `dnf` : les Fedora récentes refusent ce paquet non signé avec `rpm -i`. Ouvrez
ensuite **Caviar** depuis le menu des applications.

- **Mettre à jour** : téléchargez le nouveau fichier et relancez la même commande.
- **Désinstaller** : `sudo dnf remove caviar`

### Autres distributions (.AppImage)

L'AppImage est un seul fichier, qui ne s'installe pas.

1. Rangez **Caviar-linux-x64.AppImage** où vous voulez.
2. Rendez-le exécutable : clic droit, **Propriétés**, puis l'option qui autorise à l'exécuter
   comme un programme (son nom varie selon le bureau). Ou, dans un terminal ouvert dans son
   dossier : `chmod +x Caviar-linux-x64.AppImage`
3. Double-cliquez dessus, ou lancez `./Caviar-linux-x64.AppImage`.

L'AppImage n'installe pas ce qui manque au système. Elle a besoin :

- des bibliothèques qu'un bureau Debian ou Ubuntu possède d'ordinaire (affichage X11, OpenGL,
  fontconfig, ICU, OpenSSL, certificats) ;
- de FUSE (la commande `fusermount` ou `fusermount3`). Sans lui, lancez
  `./Caviar-linux-x64.AppImage --appimage-extract-and-run`.

Elle n'ajoute rien au menu des applications.

- **Mettre à jour** : remplacez le fichier par le nouveau, et rendez-le à son tour exécutable.
- **Désinstaller** : supprimez le fichier.

### Supprimer le modèle d'IA sous Linux

La désinstallation laisse le modèle d'IA en place. Pour le supprimer, effacez le dossier
`~/.local/share/Caviar` (dans votre dossier personnel ; `.local` est un dossier caché, que
Ctrl+H affiche dans la plupart des gestionnaires de fichiers).

## Le modèle d'IA (à télécharger une fois)

Pour trouver les noms de personnes et les adresses, Caviar utilise un modèle d'IA qui n'est dans
aucun des fichiers à télécharger. L'application vous guide :

1. Ouvrez un PDF, puis cliquez sur **Détecter les noms et adresses**.
2. La première fois, une fenêtre demande votre accord. Cliquez sur **Télécharger**
   (ou sur **Pas maintenant** pour renoncer).
3. Environ **476 Mo** sont téléchargés depuis le site huggingface.co, **une seule fois**. Une
   barre montre la progression. Le bouton **Interrompre** arrête tout ; un téléchargement
   interrompu repart de zéro la fois suivante.

**Vos documents ne sont jamais envoyés** : la détection se fait entièrement sur votre
ordinateur. Ce téléchargement est le seul moment où Caviar utilise Internet ; ensuite, tout
fonctionne hors ligne.

## Censurer un PDF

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
   nom proposé est celui de l'original suivi de « -censure ». Caviar relit la copie avant de la
   garder ; s'il reste du contenu sous un carré noir, aucune copie n'est écrite.
6. **Vérifier** : ouvrez la copie et relisez-la en entier avant de la diffuser.

Sous la page, une barre flottante permet de changer de page et de taille d'affichage. À gauche,
les miniatures mènent à chaque page et montrent en noir ce qui sera censuré.

En haut à droite, le bouton rond **Thème** change les couleurs de la fenêtre : **Clair** ou
**Sombre**, et six jeux de couleurs (**Bleu volet**, celui de départ, **Olivier**, **Glycine**,
**Rouge basque**, **Ardoise** et **Contraste élevé**). Votre choix est retenu au prochain
lancement. Les pages du document restent blanches.

Caviar n'enregistre pas votre travail en cours : la liste des zones est perdue à la fermeture.
S'il reste des zones non exportées, il vous demande avant (**Abandonner les zones** ou
**Revenir au document**).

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
- Caviar retire de la copie des informations cachées (auteur et autres propriétés du document,
  commentaires, pièces jointes). En revanche, **les calques masqués, les liens, les signets et
  les scripts du PDF peuvent rester**, avec leur contenu. Pour un document sensible, vérifiez-les
  dans votre lecteur PDF.
- Dans la copie, les champs de formulaire ne sont plus modifiables, et une signature
  électronique n'est plus valable.

## En cas de problème

- **« Le moteur d'IA (ONNX Runtime) ne se charge pas sur ce système »** : un composant de
  Windows manque peut-être. Vous pouvez essayer d'installer le « Microsoft Visual C++
  Redistributable » qui correspond à la version de Caviar installée, puis relancer Caviar :
  version x64 <https://aka.ms/vs/17/release/vc_redist.x64.exe>, version ARM64
  <https://aka.ms/vs/17/release/vc_redist.arm64.exe>. Le message affiché donne le bon lien.
- **« Le modèle n'a pas pu être installé »** : vérifiez votre connexion Internet et l'espace
  libre sur le disque, puis cliquez de nouveau sur **Détecter les noms et adresses**.
- **« Le modèle d'IA … ne se charge pas »** : supprimez le dossier indiqué dans le message,
  puis cliquez de nouveau sur **Détecter les noms et adresses** : Caviar proposera de le
  télécharger à nouveau.
- **« Une petite image … n'est couverte qu'en partie »** : agrandissez le rectangle pour
  couvrir toute l'image.

## La ligne de commande

Caviar existe aussi en ligne de commande, pour les personnes habituées au terminal (projet
`src/Caviar`, aide avec `caviar --help`). Elle **n'est ni dans les zips, ni dans les installeurs,
ni dans les paquets Linux** : il faut la construire à partir du code source. La commande `caviar`
installée par le .deb et le .rpm ouvre l'application graphique.

## Publier une nouvelle version

Les fichiers à télécharger sont fabriqués par GitHub, à la demande. **C'est nécessaire au moins
une fois pour que la toute première version existe.**

1. Sur la page GitHub du dépôt, ouvrez l'onglet **Actions**.
2. Dans la liste de gauche, choisissez **Publication**.
3. Cliquez sur **Run workflow**, indiquez un numéro de version jamais utilisé (par exemple
   `1.0.0`), puis confirmez avec le bouton **Run workflow**.
4. Quand l'exécution est terminée (coche verte), la version apparaît sur la page des versions,
   avec ses sept fichiers :
   - **Caviar-windows-x64-setup.exe** et **Caviar-windows-x64.zip** ;
   - **Caviar-windows-arm64-setup.exe** et **Caviar-windows-arm64.zip** ;
   - **Caviar-linux-x64.deb**, **Caviar-linux-x64.rpm** et **Caviar-linux-x64.AppImage**.

Avant de publier, GitHub installe et démarre les installeurs Windows et les paquets Linux
(Debian 12, Ubuntu 26.04, Fedora 45, et l'AppImage sur Ubuntu 24.04). Si un essai échoue, rien
n'est publié.

## Licence

Caviar est distribué sous licence [GNU AGPL, version 3](LICENSE).
