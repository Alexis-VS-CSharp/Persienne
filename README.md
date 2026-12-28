# Caviar

Caviar censure un fichier PDF sur votre ordinateur. Vous choisissez ce qui doit disparaître,
et Caviar écrit une **copie** dans laquelle ce qui se trouve sous les carrés noirs est retiré
pour de bon : ce n'est pas un simple dessin posé par-dessus. **Votre fichier d'origine n'est
jamais modifié.**

## Installer sur Windows

Il vous faut un PC sous Windows 64 bits (processeur Intel ou AMD ; les PC à processeur ARM
ne sont pas prévus).

1. Ouvrez la page des versions :
   <https://github.com/Alexis-VS-CSharp/caviar/releases>.
   Si la page est introuvable, connectez-vous à GitHub avec un compte qui a accès à ce dépôt.
   Si elle ne propose encore aucune version, voyez
   [Publier une nouvelle version](#publier-une-nouvelle-version).
2. Sous la version la plus récente, cliquez sur **Caviar-windows-x64.zip** pour le télécharger.
3. Dans votre dossier « Téléchargements », faites un clic droit sur le fichier, puis
   **Extraire tout…**, et choisissez où ranger Caviar. N'ouvrez pas le programme depuis
   l'intérieur du zip : il a besoin de tous les fichiers extraits.
4. Ouvrez le dossier extrait et double-cliquez sur **Caviar.exe**. Il se trouve au milieu de
   nombreux autres fichiers, qui doivent rester avec lui. Windows peut masquer la fin du nom :
   cherchez alors « Caviar », de type « Application ».

Il n'y a rien d'autre à installer.

**Au premier lancement**, Windows peut afficher « Windows a protégé votre ordinateur ».
C'est attendu : le programme n'est pas signé (il n'a pas de certificat d'éditeur). Cliquez sur
**Informations complémentaires**, puis sur **Exécuter quand même**.

Pour retrouver Caviar facilement, faites un clic droit sur **Caviar.exe** et créez un raccourci
sur le Bureau, ou épinglez-le au menu Démarrer.

### Mettre à jour

Caviar ne se met pas à jour tout seul. Téléchargez le nouveau zip, extrayez-le dans un nouveau
dossier, puis supprimez l'ancien. Le modèle d'IA déjà téléchargé est rangé à part et reste en
place.

### Désinstaller

1. Supprimez le dossier où vous avez extrait Caviar.
2. Pour supprimer aussi le modèle d'IA : collez `%LOCALAPPDATA%` dans la barre d'adresse de
   l'Explorateur de fichiers, appuyez sur Entrée, puis supprimez le dossier `Caviar`.

## Le modèle d'IA (à télécharger une fois)

Pour trouver les noms de personnes et les adresses, Caviar utilise un modèle d'IA qui n'est pas
dans le zip. L'application vous guide :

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

1. **Ouvrir** : cliquez sur **Ouvrir…**, ou glissez le PDF dans la fenêtre. Un PDF protégé par
   un mot de passe, ou dont les droits sont restreints, est refusé : enregistrez-en d'abord une
   copie sans protection.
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
  Redistributable » (version x64) : <https://aka.ms/vs/17/release/vc_redist.x64.exe>, puis
  relancer Caviar.
- **« Le modèle n'a pas pu être installé »** : vérifiez votre connexion Internet et l'espace
  libre sur le disque, puis cliquez de nouveau sur **Détecter les noms et adresses**.
- **« Le modèle d'IA … ne se charge pas »** : supprimez le dossier indiqué dans le message,
  puis cliquez de nouveau sur **Détecter les noms et adresses** : Caviar proposera de le
  télécharger à nouveau.
- **« Une petite image … n'est couverte qu'en partie »** : agrandissez le rectangle pour
  couvrir toute l'image.

## La ligne de commande

Caviar existe aussi en ligne de commande, pour les personnes habituées au terminal (projet
`src/Caviar`, aide avec `caviar --help`). Elle **n'est pas dans le zip** : il faut la construire
à partir du code source.

## Publier une nouvelle version

Le fichier à télécharger est fabriqué par GitHub, à la demande. **C'est nécessaire au moins une
fois pour que la toute première version existe.**

1. Sur la page GitHub du dépôt, ouvrez l'onglet **Actions**.
2. Dans la liste de gauche, choisissez **Publication**.
3. Cliquez sur **Run workflow**, indiquez un numéro de version jamais utilisé (par exemple
   `1.0.0`), puis confirmez avec le bouton **Run workflow**.
4. Quand l'exécution est terminée (coche verte), la version et son fichier
   **Caviar-windows-x64.zip** apparaissent sur la page des versions.

## Licence

Caviar est distribué sous licence [GNU AGPL, version 3](LICENSE).
