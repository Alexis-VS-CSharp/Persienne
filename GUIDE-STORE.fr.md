[English](GUIDE-STORE.md) | Français | [Deutsch](GUIDE-STORE.de.md) | [Nederlands](GUIDE-STORE.nl.md) | [Español](GUIDE-STORE.es.md)

# Publier Persienne sur le Microsoft Store

Ce guide s'adresse à un particulier. Une application installée depuis le Store est signée par
Microsoft : elle ne déclenche pas l'écran « Windows a protégé votre ordinateur »
(*Windows protected your PC*, *Unknown publisher*). Les fichiers `.exe` et `.zip` téléchargés
depuis GitHub, eux, continueront de l'afficher.

Suivez les sept étapes dans l'ordre. Tout est gratuit.

**Ce qui n'a pas pu être vérifié.** Les étapes s'appuient sur la documentation officielle,
consultée le 30 décembre 2026, mais personne n'a encore fait ce parcours avec un compte réel.
Les libellés exacts de Partner Center (le site où l'on gère ses applications, en anglais ici)
peuvent différer. Microsoft annonce l'inscription gratuite des particuliers dans « près de
200 pays » sans les citer sur cette page : la France n'y est donc pas confirmée.

## Vous venez de lancer « Publication » : où en est le Store ?

**Rien n'a été envoyé à Microsoft.** « Publication » fabrique seulement le fichier que vous
enverrez vous-même.

### Vérifier le paquet

Sur GitHub, ouvrez **Actions**, **Publication**, puis votre dernière exécution.

1. La case **store** doit avoir une coche verte : le paquet est fabriqué.
2. Les deux essais **essai-store** (x64 et arm64) aussi : le paquet s'installe, ouvre Persienne
   et se désinstalle sur une machine Windows de GitHub.
3. En bas de la page, **store-windows** figure dans **Artifacts**.
4. Cherchez « **Paquet d'essai** » dans les avertissements (**Annotations**). **Si vous n'avez
   pas encore fait l'étape 4 ci-dessous, ce message est normal**, mais ce fichier-là ne peut pas
   être envoyé : il faudra relancer « Publication ».

Ces coches ne disent pas que Microsoft acceptera l'application : lui seul le décide, après
l'envoi.

### L'envoyer

1. [Rendre le dépôt public](#1-rendre-le-dépôt-public) (lisez d'abord l'avertissement).
2. [Créer votre compte développeur](#2-créer-le-compte-développeur--particulier-).
3. [Réserver le nom](#3-réserver-le-nom--persienne-).
4. [Copier l'identité dans GitHub](#4-copier-lidentité-de-lapplication-dans-github).
5. [Relancer « Publication »](#5-fabriquer-le-paquet-et-le-télécharger) avec un **nouveau**
   numéro (si vous aviez pris `1.0.0`, prenez `1.0.1`), puis télécharger le paquet.
6. [Remplir la soumission](#6-remplir-la-soumission) et cliquer sur **Submit to the Store**.
7. Une fois accepté, [installer depuis le Store pour vérifier](#7-après-lacceptation).

## 1. Rendre le dépôt public

**Avant de cliquer, sachez ceci :** deux commits de l'historique portent vos adresses e-mail
personnelles (les commits `8313d79` et `467fb05`). Elles deviendront visibles de tous, et des
robots peuvent les collecter. Les retirer demande de réécrire l'historique : si vous le
souhaitez, demandez-le **avant** de rendre le dépôt public. Le code, les versions publiées et
les journaux de l'onglet **Actions** deviennent eux aussi publics.

1. Sur la page GitHub du dépôt, ouvrez **Settings**.
2. Tout en bas, dans **Danger Zone**, à la ligne **Change repository visibility**, cliquez sur
   **Change visibility**, puis choisissez de rendre le dépôt public et confirmez.
3. Toujours dans **Settings**, page **General**, vérifiez que la case **Issues** (rubrique
   **Features**) est cochée : c'est le contact indiqué dans la politique de confidentialité.

Documentation : [visibilité d'un dépôt GitHub](https://docs.github.com/en/repositories/managing-your-repositorys-settings-and-features/managing-repository-settings/setting-repository-visibility).

## 2. Créer le compte développeur « particulier »

Il vous faut un compte Microsoft **personnel** (pas un compte professionnel ou scolaire), une
pièce d'identité officielle et un téléphone pour les photos.

1. Commencez **obligatoirement** par <https://storedeveloper.microsoft.com> : les autres
   entrées mènent à l'ancien parcours, payant.
2. Cliquez sur **Get started for free**, puis choisissez **Individual developer**.
3. Connectez-vous avec votre compte Microsoft, ou créez-en un.
4. Vérifiez votre identité : photo de la pièce originale et selfie, avec un bon éclairage.
5. Relisez le profil, prérempli d'après la pièce. **Le nom d'éditeur sera visible de tous sur
   le Store.**
6. Cliquez sur **Go to Partner Center dashboard** et choisissez le **même** compte Microsoft.
   La page des applications peut mettre quelques minutes à apparaître.

**Si un paiement est demandé, ne payez pas** : vous êtes dans l'ancien parcours. Fermez la page
et repartez de l'adresse ci-dessus.

Le compte « particulier » est réservé à une diffusion sans lien avec votre métier ou une
activité commerciale. Si une question **trader / non-trader** (professionnel ou non, au sens du
droit européen) vous est posée, répondez selon votre situation réelle : ce point n'a pas été
vérifié.

Documentation : [inscription gratuite des particuliers](https://learn.microsoft.com/en-us/windows/apps/publish/whats-new-individual-developer),
[ouvrir un compte développeur](https://learn.microsoft.com/en-us/windows/apps/publish/partner-center/open-a-developer-account).

## 3. Réserver le nom « Persienne »

1. Ouvrez la page des applications de Partner Center : <https://aka.ms/submitwindowsapp>.
2. Cliquez sur **New product**, puis sur **MSIX or PWA app**.
3. Saisissez **Persienne**, cliquez sur **Check availability**, puis sur
   **Reserve product name**.

Si le nom est pris, choisissez-en un autre et notez-le **exactement** : vous le mettrez dans
`STORE_NOM` à l'étape 4. La réservation expire si rien n'est publié dans les **trois mois**.

Documentation : [réserver le nom](https://learn.microsoft.com/en-us/windows/apps/publish/publish-your-app/msix/reserve-your-apps-name).

## 4. Copier l'identité de l'application dans GitHub

1. Dans Partner Center, ouvrez votre application, puis **Product management** et
   **Product identity**.
2. Dans un autre onglet, sur la page GitHub du dépôt : **Settings**, **Secrets and variables**,
   **Actions**, onglet **Variables**, bouton **New repository variable**.
3. Créez ces variables, une par une :

| Nom de la variable GitHub | Valeur à copier depuis Partner Center |
|---|---|
| `STORE_IDENTITE` | **Package/Identity/Name** |
| `STORE_EDITEUR` | **Package/Identity/Publisher** (commence par `CN=`) |
| `STORE_EDITEUR_AFFICHE` | **Package/Properties/PublisherDisplayName** |
| `STORE_NOM` | Seulement si le nom réservé n'est pas « Persienne » : ce nom |

Copiez-collez les valeurs **sans changer la casse ni les espaces**, et sans espace ajoutée au
début ou à la fin. Créez bien des **variables**, pas des *secrets*.

Documentation : [identité de l'application](https://learn.microsoft.com/en-us/windows/apps/publish/view-app-identity-details),
[variables GitHub Actions](https://docs.github.com/en/actions/how-tos/write-workflows/choose-what-workflows-do/use-variables).

## 5. Fabriquer le paquet et le télécharger

Lancer « Publication » crée **aussi** une nouvelle version sur la page des versions GitHub.

1. Sur la page GitHub du dépôt, ouvrez **Actions**, puis **Publication**, puis
   **Run workflow**.
2. Indiquez une version **jamais utilisée**, de trois nombres, dont le premier n'est pas 0 (par
   exemple `1.0.0`). N'ajoutez pas de suffixe comme `-beta`. Chaque envoi au Store demande un
   numéro plus grand que le précédent.
3. Attendez la fin, puis ouvrez l'exécution.
4. **Vérifiez que les deux essais `essai-store` (x64 et arm64) ont une coche verte.** Leur échec
   ne bloque pas la version GitHub : la version peut être publiée alors que le paquet du Store
   ne fonctionne pas. S'ils ont échoué, n'envoyez rien.
5. Vérifiez qu'aucun avertissement « **Paquet d'essai** » n'apparaît dans l'exécution. S'il y en
   a un, les variables de l'étape 4 manquent et Partner Center refusera le paquet : créez-les,
   puis recommencez avec un nouveau numéro.
6. En bas de la page, dans **Artifacts**, cliquez sur **store-windows** (il faut être connecté à
   GitHub ; le fichier est gardé 90 jours par défaut).
7. Décompressez le zip téléchargé (clic droit, **Extraire tout…**). Vous obtenez
   **Persienne-windows-store.msixbundle**. Il n'est pas signé et ne s'ouvre pas par
   double-clic : c'est normal, le Store le signera.

Documentation : [télécharger un artefact](https://docs.github.com/en/actions/how-tos/manage-workflow-runs/download-workflow-artifacts).

## 6. Remplir la soumission

### Préparer une capture d'écran

Il en faut au moins une, au format **PNG**, de **1366 × 768 pixels ou plus**.

1. Installez la version GitHub de Persienne et ouvrez un PDF **inventé**, sans vraie donnée
   personnelle : la capture sera publique.
   Si Persienne demande s'il faut vérifier les nouvelles versions, cliquez d'abord sur
   **Refuser**, pour que la question ne soit pas sur la capture.
2. Marquez quelques zones, et agrandissez la fenêtre en plein écran.
3. Appuyez sur la touche **Windows** et la touche **Impr. écran** en même temps. L'image est
   rangée dans **Images**, **Captures d'écran**.
4. Ses dimensions s'affichent dans **Propriétés**, onglet **Détails**. Il faut un écran d'au
   moins 1366 × 768.

Pour une capture dans une autre langue, choisissez-la dans les **Réglages**, puis fermez
Persienne et rouvrez-le.

### Envoyer

Sur la page de l'application, cliquez sur **Start submission**, puis remplissez chaque partie.

**Pricing and availability** (prix et disponibilité) : prix de base **Free** (gratuit). Marchés :
laissez tous les marchés, ou limitez-les à ceux que vous voulez.

**Properties** (propriétés) :

- catégorie : **Productivity** (Productivité) ;
- à la question sur les informations personnelles, répondez **Yes** : l'application lit des
  documents qui peuvent en contenir, même si elle ne les envoie pas ;
- adresse de la politique de confidentialité :
  `https://github.com/Alexis-VS-CSharp/Persienne/blob/main/CONFIDENTIALITE.md`
- site web : `https://github.com/Alexis-VS-CSharp/Persienne`
- contact d'assistance : `https://github.com/Alexis-VS-CSharp/Persienne/issues`

Ouvrez ces adresses dans une fenêtre privée du navigateur : elles doivent s'afficher sans
connexion.

**Age ratings** (classification par âge) : répondez honnêtement au questionnaire. Persienne est
un outil, sans violence, jeu d'argent, achat ni échange entre utilisateurs. Microsoft
transmet votre nom d'éditeur et votre adresse e-mail à l'organisme de classification (IARC).

**Packages** : déposez **Persienne-windows-store.msixbundle** et attendez la validation.

**Store listings** (la fiche). Le paquet déclare cinq langues : `en-US`, `fr-FR`, `de-DE`,
`nl-NL` et `es-ES`. **Renseignez la fiche pour chacune de ces cinq langues.** Dans chacune,
ajoutez votre capture d'écran, collez la description de la langue dans **Description** et ses
conditions dans le champ **Additional license terms** (conditions de licence) :

**English (en-US)** — **Description**:

```text
Persienne redacts a PDF file directly on your computer.

Detecting names and addresses uses an optional AI model of about 476 MB, downloaded from huggingface.co only if you agree. Everything else works without it.

Whatever lies under the black boxes is removed for good from the copy: it is not just a drawing placed on top. Your original file is never modified.

- Mark text with the mouse, or draw a rectangle over a photo, a signature or a stamp.
- Find every occurrence of a word.
- Spot email addresses, phone numbers, IBANs, bank cards, French social security numbers, SIREN and SIRET numbers.
- Review the list before exporting the redacted copy.

Your documents are never sent anywhere. No account, no advertising, no telemetry.

Limits: detection may miss items or suggest wrong ones; images and scanned pages are not analysed (redact them with the Rectangle tool); some hidden content in a PDF (hidden layers, links, bookmarks, scripts) may remain. Always review the copy before sharing it.

Free software under the GNU AGPL version 3 licence.
```

**English (en-US)** — **Additional license terms**:

```text
Persienne is free software distributed under the GNU Affero General Public License, version 3 (AGPL v3): https://www.gnu.org/licenses/agpl-3.0.html
Source code: https://github.com/Alexis-VS-CSharp/Persienne
The rights granted by this licence are not restricted by any other condition. The software is provided without any warranty, to the extent permitted by law.
```

**Français (fr-FR)** — **Description**:

```text
Persienne censure un fichier PDF directement sur votre ordinateur.

La détection des noms et des adresses utilise un modèle d'IA facultatif d'environ 476 Mo, téléchargé depuis huggingface.co seulement si vous l'acceptez. Le reste fonctionne sans lui.

Ce qui se trouve sous les carrés noirs est retiré pour de bon de la copie : ce n'est pas un simple dessin posé par-dessus. Votre fichier d'origine n'est jamais modifié.

- Marquez le texte à la souris, ou tracez un rectangle sur une photo, une signature, un tampon.
- Cherchez toutes les occurrences d'un mot.
- Repérez les e-mails, téléphones, IBAN, cartes bancaires, numéros de sécurité sociale, SIREN et SIRET.
- Relisez la liste avant d'exporter la copie censurée.

Vos documents ne sont jamais envoyés. Pas de compte, pas de publicité, pas de télémétrie.

Limites : la détection peut oublier ou proposer à tort des éléments ; les images et les pages scannées ne sont pas analysées (censurez-les avec l'outil Rectangle) ; certains contenus cachés d'un PDF (calques masqués, liens, signets, scripts) peuvent rester. Relisez toujours la copie avant de la diffuser.

Logiciel libre sous licence GNU AGPL version 3.
```

**Français (fr-FR)** — **Additional license terms**:

```text
Persienne est un logiciel libre distribué sous la licence GNU Affero General Public License, version 3 (AGPL v3) : https://www.gnu.org/licenses/agpl-3.0.html
Code source : https://github.com/Alexis-VS-CSharp/Persienne
Les droits accordés par cette licence ne sont restreints par aucune autre condition. Le logiciel est fourni sans aucune garantie, dans les limites permises par la loi.
```

**Deutsch (de-DE)** — **Description**:

```text
Persienne schwärzt eine PDF-Datei direkt auf Ihrem Computer.

Die Erkennung von Namen und Adressen nutzt ein optionales KI-Modell von etwa 476 MB, das nur mit Ihrer Zustimmung von huggingface.co heruntergeladen wird. Alles andere funktioniert ohne das Modell.

Was unter den schwarzen Kästen liegt, wird endgültig aus der Kopie entfernt: Es ist nicht bloß eine darübergelegte Zeichnung. Ihre Originaldatei wird nie verändert.

- Markieren Sie Text mit der Maus oder ziehen Sie ein Rechteck über ein Foto, eine Unterschrift oder einen Stempel.
- Suchen Sie alle Vorkommen eines Wortes.
- Finden Sie E-Mail-Adressen, Telefonnummern, IBANs, Bankkarten, französische Sozialversicherungsnummern sowie SIREN- und SIRET-Nummern.
- Prüfen Sie die Liste, bevor Sie die geschwärzte Kopie exportieren.

Ihre Dokumente werden nie verschickt. Kein Konto, keine Werbung, keine Telemetrie.

Grenzen: Die Erkennung kann Elemente übersehen oder fälschlich vorschlagen; Bilder und gescannte Seiten werden nicht analysiert (schwärzen Sie diese mit dem Werkzeug „Rechteck“); manche verborgenen Inhalte einer PDF-Datei (ausgeblendete Ebenen, Links, Lesezeichen, Skripte) können erhalten bleiben. Prüfen Sie die Kopie immer, bevor Sie sie weitergeben.

Freie Software unter der GNU-AGPL-Lizenz, Version 3.
```

**Deutsch (de-DE)** — **Additional license terms**:

```text
Persienne ist freie Software und wird unter der GNU Affero General Public License, Version 3 (AGPL v3), verbreitet: https://www.gnu.org/licenses/agpl-3.0.html
Quellcode: https://github.com/Alexis-VS-CSharp/Persienne
Die durch diese Lizenz gewährten Rechte werden durch keine weitere Bedingung eingeschränkt. Die Software wird ohne jede Gewährleistung bereitgestellt, soweit gesetzlich zulässig.
```

**Nederlands (nl-NL)** — **Description**:

```text
Persienne lakt een PDF-bestand rechtstreeks op uw computer.

Voor het herkennen van namen en adressen wordt een optioneel AI-model van ongeveer 476 MB gebruikt, dat alleen met uw toestemming van huggingface.co wordt gedownload. De rest werkt ook zonder.

Wat onder de zwarte vlakken zit, wordt definitief uit de kopie verwijderd: het is niet zomaar een tekening die eroverheen is gelegd. Uw oorspronkelijke bestand wordt nooit gewijzigd.

- Markeer tekst met de muis, of trek een rechthoek over een foto, een handtekening of een stempel.
- Zoek alle plaatsen waar een woord voorkomt.
- Spoor e-mailadressen, telefoonnummers, IBAN's, bankkaarten, Franse burgerservicenummers, SIREN- en SIRET-nummers op.
- Controleer de lijst voordat u de gelakte kopie exporteert.

Uw documenten worden nooit verzonden. Geen account, geen reclame, geen telemetrie.

Beperkingen: de detectie kan gegevens missen of ten onrechte voorstellen; afbeeldingen en gescande pagina's worden niet geanalyseerd (lak ze met het gereedschap Rechthoek); sommige verborgen inhoud van een PDF (verborgen lagen, links, bladwijzers, scripts) kan achterblijven. Controleer de kopie altijd voordat u ze verspreidt.

Vrije software onder de GNU AGPL-licentie, versie 3.
```

**Nederlands (nl-NL)** — **Additional license terms**:

```text
Persienne is vrije software die wordt verspreid onder de GNU Affero General Public License, versie 3 (AGPL v3): https://www.gnu.org/licenses/agpl-3.0.html
Broncode: https://github.com/Alexis-VS-CSharp/Persienne
De rechten die deze licentie verleent, worden door geen enkele andere voorwaarde beperkt. De software wordt zonder enige garantie geleverd, voor zover de wet dat toestaat.
```

**Español (es-ES)** — **Description**:

```text
Persienne censura un archivo PDF directamente en su ordenador.

La detección de nombres y direcciones utiliza un modelo de IA opcional de unos 476 MB, que solo se descarga de huggingface.co si usted lo acepta. El resto funciona sin él.

Lo que hay debajo de los recuadros negros se elimina definitivamente de la copia: no es un simple dibujo colocado encima. Su archivo original nunca se modifica.

- Marque texto con el ratón o dibuje un rectángulo sobre una foto, una firma o un sello.
- Busque todas las apariciones de una palabra.
- Localice correos electrónicos, teléfonos, IBAN, tarjetas bancarias, números de la seguridad social franceses, SIREN y SIRET.
- Revise la lista antes de exportar la copia censurada.

Sus documentos nunca se envían. Sin cuenta, sin publicidad y sin telemetría.

Límites: la detección puede pasar por alto elementos o proponerlos por error; las imágenes y las páginas escaneadas no se analizan (censúrelas con la herramienta Rectángulo); parte del contenido oculto de un PDF (capas ocultas, enlaces, marcadores, scripts) puede permanecer. Revise siempre la copia antes de difundirla.

Software libre con licencia GNU AGPL versión 3.
```

**Español (es-ES)** — **Additional license terms**:

```text
Persienne es software libre distribuido bajo la licencia GNU Affero General Public License, versión 3 (AGPL v3): https://www.gnu.org/licenses/agpl-3.0.html
Código fuente: https://github.com/Alexis-VS-CSharp/Persienne
Los derechos que concede esta licencia no están restringidos por ninguna otra condición. El software se proporciona sin ninguna garantía, en la medida en que la ley lo permita.
```

**Submission options** (options d'envoi). Les testeurs de Microsoft lisent l'anglais. Sous
**Restricted capabilities**, pour `runFullTrust`, collez :

```text
Persienne is a classic .NET desktop application (Win32, Avalonia UI) packaged as MSIX. runFullTrust is required to run it as a desktop process: it opens the PDF files chosen by the user, writes the censored copy where the user chooses, and loads native libraries (PDF rendering, ONNX Runtime). It does not request administrator rights and installs no service or driver.
```

Dans **Notes for certification** (notes au testeur), collez :

```text
No account needed. The user interface follows the Windows display language (English, French, German, Dutch or Spanish) unless another language is chosen in Settings (applied at the next start); the button names below are the English ones.
1. Click "Open a PDF…" and open any PDF containing text.
2. Select text or draw a rectangle ("Rectangle"), then click "Export redacted copy…".
Optional: "Detect names and addresses" asks for consent, then downloads a 476 MB AI model from huggingface.co (click "Download (476 MB)"). After an AI detection, click "Confirm review" before exporting. The rest of the app works offline without the model, which can be uninstalled in Settings. This Store version does not check for updates: the model download is its only network access.
```

Relisez, puis cliquez sur **Submit to the Store**. La certification prend en général jusqu'à
**trois jours ouvrés**, parfois plus. En cas de refus, le rapport de certification dit quoi
corriger.

Documentation : [liste des éléments d'une soumission](https://learn.microsoft.com/en-us/windows/apps/publish/publish-your-app/msix/create-app-submission),
[prix](https://learn.microsoft.com/en-us/windows/apps/publish/publish-your-app/msix/price-and-availability),
[propriétés](https://learn.microsoft.com/en-us/windows/apps/publish/publish-your-app/msix/enter-app-properties),
[âge](https://learn.microsoft.com/en-us/windows/apps/publish/publish-your-app/msix/age-ratings),
[captures d'écran](https://learn.microsoft.com/en-us/windows/apps/publish/publish-your-app/msix/screenshots-and-images),
[options et capacités restreintes](https://learn.microsoft.com/en-us/windows/apps/publish/publish-your-app/msix/manage-submission-options),
[certification](https://learn.microsoft.com/en-us/windows/apps/publish/publish-your-app/msix/app-certification-process),
[règles du Store](https://learn.microsoft.com/en-us/windows/apps/publish/store-policies).

## 7. Après l'acceptation

1. **Ajoutez le lien de la fiche au README.** Il figure dans Partner Center, page
   **Product identity** (de la forme `https://apps.microsoft.com/detail/…`). Ajoutez-le à la
   rubrique « Depuis le Microsoft Store » du [README](README.fr.md), et retirez-en la mention
   « une fois Persienne accepté ».
2. **Vérifiez l'absence d'avertissement** : installez Persienne depuis le Store et ouvrez-le.
3. **Vérifiez ce que devient le modèle d'IA à la désinstallation**, de préférence sur un PC où
   la version GitHub n'a jamais téléchargé le modèle :
   - installez depuis le Store et téléchargez le modèle ;
   - notez où il se trouve : d'après Microsoft, sous
     `%LOCALAPPDATA%\Packages\`, dans le dossier de Persienne, puis
     `LocalCache\Local\Persienne` ;
   - désinstallez, puis regardez si ce dossier existe encore.

   La [documentation Microsoft](https://learn.microsoft.com/en-us/windows/msix/desktop/desktop-to-uwp-behind-the-scenes)
   indique que ces données sont supprimées avec l'application, mais cela n'a pas été essayé.
   Si le dossier `%LOCALAPPDATA%\Persienne` existait déjà, l'application du Store peut l'utiliser,
   et il restera. Corrigez ensuite le README selon ce que vous constatez.
4. **Chaque nouvelle version se soumet à la main** : refaites l'étape 5, puis, dans Partner
   Center, créez une mise à jour de la soumission, remplacez le paquet et envoyez. Publier sur
   GitHub ne met pas le Store à jour, et la version du Store ne cherche pas de mise à jour sur
   GitHub.
