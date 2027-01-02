[English](GUIDE-STORE.md) | [Français](GUIDE-STORE.fr.md) | [Deutsch](GUIDE-STORE.de.md) | Nederlands | [Español](GUIDE-STORE.es.md)

# Persienne publiceren in de Microsoft Store

Deze handleiding is bedoeld voor een particulier. Een toepassing die vanuit de Store wordt
geïnstalleerd, is door Microsoft ondertekend: ze roept het scherm “Uw pc is beveiligd door
Windows” (*Windows protected your PC*, *Unknown publisher*) niet op. De van GitHub gedownloade
`.exe`- en `.zip`-bestanden blijven het wel tonen.

Volg de zeven stappen in de juiste volgorde. Alles is gratis.

**Wat niet kon worden gecontroleerd.** De stappen zijn gebaseerd op de officiële documentatie,
geraadpleegd op 30 december 2026, maar niemand heeft dit traject al met een echt account
doorlopen. De exacte benamingen in Partner Center (de site waar u uw toepassingen beheert; hier
in het Engels, met de Nederlandse benaming tussen haakjes) kunnen afwijken. Microsoft kondigt
gratis registratie voor particulieren aan in “bijna 200 landen” zonder ze op die pagina te
noemen: Frankrijk wordt daar dus niet bevestigd.

## U hebt net “Publication” gestart: hoe staat het met de Store?

**Er is niets naar Microsoft gestuurd.** “Publication” maakt alleen het bestand dat u zelf zult
insturen.

### Het pakket controleren

Open op GitHub **Actions**, **Publication** en vervolgens uw laatste uitvoering.

1. Het vakje **store** moet een groen vinkje hebben: het pakket is gemaakt.
2. De twee tests **essai-store** (x64 en arm64) ook: het pakket wordt op een Windows-machine van
   GitHub geïnstalleerd, opent Persienne en wordt weer verwijderd.
3. Onderaan de pagina staat **store-windows** onder **Artifacts**.
4. Zoek in de waarschuwingen (**Annotations**) naar “**Paquet d'essai**” (“testpakket”). **Als u
   stap 4 hieronder nog niet hebt uitgevoerd, is die melding normaal**, maar dat bestand kan niet
   worden ingestuurd: u zult “Publication” opnieuw moeten starten.

Die vinkjes zeggen niet dat Microsoft de toepassing zal aanvaarden: dat beslist alleen
Microsoft, na de inzending.

### Het insturen

1. [De repository openbaar maken](#1-de-repository-openbaar-maken) (lees eerst de waarschuwing).
2. [Uw ontwikkelaarsaccount aanmaken](#2-het-ontwikkelaarsaccount-voor-particulieren-aanmaken).
3. [De naam reserveren](#3-de-naam-persienne-reserveren).
4. [De identiteit naar GitHub kopiëren](#4-de-identiteit-van-de-toepassing-naar-github-kopiëren).
5. [“Publication” opnieuw starten](#5-het-pakket-maken-en-downloaden) met een **nieuw** nummer
   (als u `1.0.0` had genomen, neem dan `1.0.1`) en daarna het pakket downloaden.
6. [De inzending invullen](#6-de-inzending-invullen) en op **Submit to the Store** klikken.
7. Na aanvaarding [ter controle installeren vanuit de Store](#7-na-de-aanvaarding).

## 1. De repository openbaar maken

**Weet dit voordat u klikt:** twee commits in de geschiedenis bevatten uw persoonlijke
e-mailadressen (de commits `8313d79` en `467fb05`). Die worden voor iedereen zichtbaar, en robots
kunnen ze verzamelen. Om ze te verwijderen moet de geschiedenis worden herschreven: als u dat
wenst, vraag het dan **voordat** u de repository openbaar maakt. De code, de gepubliceerde
versies en de logboeken van het tabblad **Actions** worden eveneens openbaar.

1. Open op de GitHub-pagina van de repository **Settings**.
2. Helemaal onderaan, in **Danger Zone**, klikt u op de regel **Change repository visibility** op
   **Change visibility**, kiest u ervoor de repository openbaar te maken en bevestigt u.
3. Controleer, nog steeds in **Settings**, op de pagina **General**, of het vakje **Issues**
   (rubriek **Features**) is aangevinkt: dat is het contact dat in het privacybeleid staat.

Documentatie: [zichtbaarheid van een GitHub-repository](https://docs.github.com/en/repositories/managing-your-repositorys-settings-and-features/managing-repository-settings/setting-repository-visibility).

## 2. Het ontwikkelaarsaccount voor particulieren aanmaken

U hebt een **persoonlijk** Microsoft-account nodig (geen werk- of schoolaccount), een officieel
identiteitsbewijs en een telefoon voor de foto's.

1. Begin **verplicht** op <https://storedeveloper.microsoft.com>: de andere ingangen leiden naar
   het oude, betalende traject.
2. Klik op **Get started for free** en kies vervolgens **Individual developer**.
3. Meld u aan met uw Microsoft-account, of maak er een aan.
4. Bevestig uw identiteit: een foto van het originele bewijs en een selfie, met goede
   belichting.
5. Lees het profiel na, dat vooraf is ingevuld op basis van het bewijs. **De naam van de uitgever
   zal voor iedereen zichtbaar zijn in de Store.**
6. Klik op **Go to Partner Center dashboard** en kies **hetzelfde** Microsoft-account. Het kan
   enkele minuten duren voordat de pagina met toepassingen verschijnt.

**Als er om een betaling wordt gevraagd, betaal dan niet**: u zit in het oude traject. Sluit de
pagina en begin opnieuw vanaf het bovenstaande adres.

Het account voor particulieren is voorbehouden aan verspreiding die niets te maken heeft met uw
beroep of een commerciële activiteit. Als u de vraag **trader / non-trader** (beroepsmatig of
niet, in de zin van het Europees recht) wordt gesteld, antwoord dan volgens uw werkelijke
situatie: dit punt is niet gecontroleerd.

Documentatie: [gratis registratie voor particulieren](https://learn.microsoft.com/en-us/windows/apps/publish/whats-new-individual-developer),
[een ontwikkelaarsaccount openen](https://learn.microsoft.com/en-us/windows/apps/publish/partner-center/open-a-developer-account).

## 3. De naam “Persienne” reserveren

1. Open de pagina met toepassingen van Partner Center: <https://aka.ms/submitwindowsapp>.
2. Klik op **New product** (Nieuw product) en vervolgens op **MSIX or PWA app** (MSIX- of
   PWA-app).
3. Voer **Persienne** in, klik op **Check availability** (Beschikbaarheid controleren) en daarna
   op **Reserve product name** (Productnaam reserveren).

Als de naam bezet is, kies dan een andere en noteer die **exact**: u vult hem bij stap 4 in bij
`STORE_NOM`. De reservering vervalt als er binnen **drie maanden** niets wordt gepubliceerd.

Documentatie: [de naam reserveren](https://learn.microsoft.com/nl-nl/windows/apps/publish/publish-your-app/msix/reserve-your-apps-name).

## 4. De identiteit van de toepassing naar GitHub kopiëren

1. Open in Partner Center uw toepassing, daarna **Product management** (Productbeheer) en
   **Product identity** (Productidentiteit).
2. In een ander tabblad, op de GitHub-pagina van de repository: **Settings**,
   **Secrets and variables**, **Actions**, tabblad **Variables**, knop
   **New repository variable**.
3. Maak deze variabelen een voor een aan:

| Naam van de GitHub-variabele | Uit Partner Center te kopiëren waarde |
|---|---|
| `STORE_IDENTITE` | **Package/Identity/Name** |
| `STORE_EDITEUR` | **Package/Identity/Publisher** (begint met `CN=`) |
| `STORE_EDITEUR_AFFICHE` | **Package/Properties/PublisherDisplayName** |
| `STORE_NOM` | Alleen als de gereserveerde naam niet “Persienne” is: die naam |

Kopieer en plak de waarden **zonder hoofdletters of spaties te wijzigen**, en zonder spatie toe
te voegen aan het begin of het einde. Maak wel degelijk **variabelen** aan, geen *secrets*.

Documentatie: [identiteit van de toepassing](https://learn.microsoft.com/nl-nl/windows/apps/publish/view-app-identity-details),
[GitHub Actions-variabelen](https://docs.github.com/en/actions/how-tos/write-workflows/choose-what-workflows-do/use-variables).

## 5. Het pakket maken en downloaden

“Publication” starten maakt **ook** een nieuwe versie aan op de GitHub-pagina met versies.

1. Open op de GitHub-pagina van de repository **Actions**, dan **Publication**, dan
   **Run workflow**.
2. Geef een **nooit eerder gebruikte** versie op, bestaande uit drie getallen, waarvan het eerste
   niet 0 is (bijvoorbeeld `1.0.0`). Voeg geen achtervoegsel zoals `-beta` toe. Elke inzending
   naar de Store vraagt een hoger nummer dan de vorige.
3. Wacht tot het klaar is en open dan de uitvoering.
4. **Controleer of de twee tests `essai-store` (x64 en arm64) een groen vinkje hebben.** Als ze
   mislukken, blokkeert dat de GitHub-versie niet: de versie kan worden gepubliceerd terwijl het
   Store-pakket niet werkt. Zijn ze mislukt, stuur dan niets in.
5. Controleer of er in de uitvoering geen waarschuwing “**Paquet d'essai**” verschijnt. Is die er
   wel, dan ontbreken de variabelen van stap 4 en zal Partner Center het pakket weigeren: maak ze
   aan en begin opnieuw met een nieuw nummer.
6. Klik onderaan de pagina, onder **Artifacts**, op **store-windows** (u moet bij GitHub zijn
   aangemeld; het bestand wordt standaard 90 dagen bewaard).
7. Pak het gedownloade zipbestand uit (rechtsklikken, **Alles uitpakken…**). U krijgt
   **Persienne-windows-store.msixbundle**. Het is niet ondertekend en opent niet met een
   dubbelklik: dat is normaal, de Store zal het ondertekenen.

Documentatie: [een artefact downloaden](https://docs.github.com/en/actions/how-tos/manage-workflow-runs/download-workflow-artifacts).

## 6. De inzending invullen

### Een schermafbeelding voorbereiden

U hebt er minstens één nodig, in **PNG**-formaat, van **1366 × 768 pixels of meer**.

1. Installeer de GitHub-versie van Persienne en open een **verzonnen** PDF, zonder echte
   persoonsgegevens: de schermafbeelding wordt openbaar.
   Vraagt Persienne of er naar nieuwe versies moet worden gezocht, klik dan eerst op
   **Weigeren**, zodat de vraag niet op de schermafbeelding staat.
2. Markeer enkele zones en vergroot het venster tot volledig scherm.
3. Druk tegelijk op de **Windows**-toets en de toets **Print Screen**. De afbeelding wordt
   opgeslagen in **Afbeeldingen**, **Schermopnamen**.
4. De afmetingen staan in **Eigenschappen**, tabblad **Details**. U hebt een scherm van minstens
   1366 × 768 nodig.

Voor een schermafbeelding in een andere taal kiest u die in de **Instellingen**, waarna u
Persienne sluit en opnieuw opent.

### Insturen

Klik op de pagina van de toepassing op **Start submission** (Start inzending) en vul daarna elk
onderdeel in.

**Pricing and availability** (Prijzen en beschikbaarheid): basisprijs **Free** (gratis).
Markten: laat alle markten staan, of beperk ze tot de markten die u wilt.

**Properties** (eigenschappen):

- categorie: **Productivity** (Productiviteit);
- op de vraag over persoonsgegevens antwoordt u **Yes**: de toepassing leest documenten die er
  kunnen bevatten, ook al verstuurt ze die niet;
- adres van het privacybeleid:
  `https://github.com/Alexis-VS-CSharp/Persienne/blob/main/CONFIDENTIALITE.md`
- website: `https://github.com/Alexis-VS-CSharp/Persienne`
- contact voor ondersteuning: `https://github.com/Alexis-VS-CSharp/Persienne/issues`

Open deze adressen in een privévenster van de browser: ze moeten zonder aanmelding worden
weergegeven.

**Age ratings** (Leeftijdsclassificaties): beantwoord de vragenlijst eerlijk. Persienne is een
hulpmiddel, zonder geweld, kansspelen, aankopen of uitwisseling tussen gebruikers. Microsoft
geeft uw uitgeversnaam en uw e-mailadres door aan de classificatie-instantie (IARC).

**Packages** (pakketten): upload **Persienne-windows-store.msixbundle** en wacht op de
validatie.

**Store listings** (Winkelvermeldingen). Het pakket declareert vijf talen: `en-US`, `fr-FR`,
`de-DE`, `nl-NL` en `es-ES`. **Vul de vermelding in voor elk van deze vijf talen.** Voeg in elke
vermelding uw schermafbeelding toe, plak de beschrijving van die taal in **Description**
(Beschrijving) en de voorwaarden ervan in het veld **Additional license terms**
(licentievoorwaarden):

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

**Submission options** (indieningsopties). De testers van Microsoft lezen Engels. Plak onder
**Restricted capabilities**, voor `runFullTrust`:

```text
Persienne is a classic .NET desktop application (Win32, Avalonia UI) packaged as MSIX. runFullTrust is required to run it as a desktop process: it opens the PDF files chosen by the user, writes the censored copy where the user chooses, and loads native libraries (PDF rendering, ONNX Runtime). It does not request administrator rights and installs no service or driver.
```

Plak in **Notes for certification** (Opmerkingen voor certificering):

```text
No account needed. The user interface follows the Windows display language (English, French, German, Dutch or Spanish) unless another language is chosen in Settings (applied at the next start); the button names below are the English ones.
1. Click "Open a PDF…" and open any PDF containing text.
2. Select text or draw a rectangle ("Rectangle"), then click "Export redacted copy…".
Optional: "Detect names and addresses" asks for consent, then downloads a 476 MB AI model from huggingface.co (click "Download (476 MB)"). After an AI detection, click "Confirm review" before exporting. The rest of the app works offline without the model, which can be uninstalled in Settings. This Store version does not check for updates: the model download is its only network access.
```

Lees alles na en klik dan op **Submit to the Store**. De certificering duurt doorgaans tot **drie
werkdagen**, soms langer. Bij een weigering staat in het certificeringsrapport wat er moet worden
verbeterd.

Documentatie: [lijst met onderdelen van een inzending](https://learn.microsoft.com/nl-nl/windows/apps/publish/publish-your-app/msix/create-app-submission),
[prijs](https://learn.microsoft.com/nl-nl/windows/apps/publish/publish-your-app/msix/price-and-availability),
[eigenschappen](https://learn.microsoft.com/nl-nl/windows/apps/publish/publish-your-app/msix/enter-app-properties),
[leeftijd](https://learn.microsoft.com/nl-nl/windows/apps/publish/publish-your-app/msix/age-ratings),
[schermafbeeldingen](https://learn.microsoft.com/nl-nl/windows/apps/publish/publish-your-app/msix/screenshots-and-images),
[opties en beperkte mogelijkheden](https://learn.microsoft.com/nl-nl/windows/apps/publish/publish-your-app/msix/manage-submission-options),
[certificering](https://learn.microsoft.com/nl-nl/windows/apps/publish/publish-your-app/msix/app-certification-process),
[beleid van de Store](https://learn.microsoft.com/nl-nl/windows/apps/publish/store-policies).

## 7. Na de aanvaarding

1. **Voeg de link naar de vermelding toe aan de README.** Die staat in Partner Center, op de
   pagina **Product identity** (in de vorm `https://apps.microsoft.com/detail/…`). Voeg hem toe
   aan de rubriek “Uit de Microsoft Store” van de [README](README.nl.md) en verwijder daar de
   vermelding “zodra Persienne is aanvaard”.
2. **Controleer dat er geen waarschuwing is**: installeer Persienne vanuit de Store en open het.
3. **Controleer wat er bij het verwijderen met het AI-model gebeurt**, bij voorkeur op een pc
   waar de GitHub-versie het model nooit heeft gedownload:
   - installeer vanuit de Store en download het model;
   - noteer waar het staat: volgens Microsoft onder `%LOCALAPPDATA%\Packages\`, in de map van
     Persienne, daarna `LocalCache\Local\Persienne`;
   - verwijder de toepassing en kijk of die map nog bestaat.

   De [documentatie van Microsoft](https://learn.microsoft.com/nl-nl/windows/msix/desktop/desktop-to-uwp-behind-the-scenes)
   geeft aan dat deze gegevens samen met de toepassing worden verwijderd, maar dat is niet
   uitgeprobeerd. Als de map `%LOCALAPPDATA%\Persienne` al bestond, kan de Store-toepassing die
   gebruiken, en dan blijft ze bestaan. Verbeter daarna de README volgens wat u vaststelt.
4. **Elke nieuwe versie wordt met de hand ingestuurd**: herhaal stap 5, maak dan in Partner
   Center een update van de inzending, vervang het pakket en stuur in. Publiceren op GitHub werkt
   de Store niet bij, en de Store-versie zoekt niet op GitHub naar updates.
