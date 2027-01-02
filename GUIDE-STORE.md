English | [Français](GUIDE-STORE.fr.md) | [Deutsch](GUIDE-STORE.de.md) | [Nederlands](GUIDE-STORE.nl.md) | [Español](GUIDE-STORE.es.md)

# Publishing Persienne on the Microsoft Store

This guide is for a private individual. An application installed from the Store is signed by
Microsoft: it does not trigger the “Windows protected your PC” screen (*Unknown publisher*). The
`.exe` and `.zip` files downloaded from GitHub will keep showing it.

Follow the seven steps in order. Everything is free.

**What could not be verified.** The steps rely on the official documentation, consulted on
30 December 2026, but nobody has yet gone through them with a real account. The exact labels in
Partner Center (the site where you manage your applications) may differ. Microsoft announces free
registration for individuals in “nearly 200 markets” without listing them on that page: France is
therefore not confirmed there.

## You have just run “Publication”: where does the Store stand?

**Nothing has been sent to Microsoft.** “Publication” only builds the file that you will send
yourself.

### Check the package

On GitHub, open **Actions**, **Publication**, then your latest run.

1. The **store** box must have a green tick: the package is built.
2. So must both **essai-store** trials (x64 and arm64): the package installs, opens Persienne and
   uninstalls on a GitHub Windows machine.
3. At the bottom of the page, **store-windows** is listed under **Artifacts**.
4. Look for “**Paquet d'essai**” (“test package”) in the warnings (**Annotations**). **If you have
   not yet done step 4 below, this message is normal**, but that file cannot be sent: you will have
   to run “Publication” again.

These ticks do not say that Microsoft will accept the application: only Microsoft decides that,
after submission.

### Send it

1. [Make the repository public](#1-make-the-repository-public) (read the warning first).
2. [Create your developer account](#2-create-the-individual-developer-account).
3. [Reserve the name](#3-reserve-the-name-persienne).
4. [Copy the identity into GitHub](#4-copy-the-applications-identity-into-github).
5. [Run “Publication” again](#5-build-the-package-and-download-it) with a **new** number (if you
   used `1.0.0`, use `1.0.1`), then download the package.
6. [Fill in the submission](#6-fill-in-the-submission) and click **Submit to the Store**.
7. Once accepted, [install from the Store to check](#7-after-acceptance).

## 1. Make the repository public

**Before you click, know this:** two commits in the history carry your personal email addresses
(commits `8313d79` and `467fb05`). They will become visible to everyone, and bots can collect
them. Removing them requires rewriting the history: if you want that, ask for it **before** making
the repository public. The code, the published releases and the logs in the **Actions** tab also
become public.

1. On the repository's GitHub page, open **Settings**.
2. At the very bottom, in **Danger Zone**, on the **Change repository visibility** line, click
   **Change visibility**, then choose to make the repository public and confirm.
3. Still in **Settings**, on the **General** page, check that the **Issues** box (**Features**
   section) is ticked: it is the contact given in the privacy policy.

Documentation: [setting repository visibility](https://docs.github.com/en/repositories/managing-your-repositorys-settings-and-features/managing-repository-settings/setting-repository-visibility).

## 2. Create the “individual” developer account

You need a **personal** Microsoft account (not a work or school account), an official identity
document and a phone for the photos.

1. You **must** start at <https://storedeveloper.microsoft.com>: the other entry points lead to
   the old, paid process.
2. Click **Get started for free**, then choose **Individual developer**.
3. Sign in with your Microsoft account, or create one.
4. Verify your identity: a photo of the original document and a selfie, with good lighting.
5. Review the profile, pre-filled from the document. **The publisher name will be visible to
   everyone on the Store.**
6. Click **Go to Partner Center dashboard** and choose the **same** Microsoft account. The
   applications page may take a few minutes to appear.

**If you are asked to pay, do not pay**: you are in the old process. Close the page and start
again from the address above.

The “individual” account is reserved for distribution unrelated to your trade or to a commercial
activity. If you are asked a **trader / non-trader** question (professional or not, within the
meaning of European law), answer according to your actual situation: this point has not been
verified.

Documentation: [free registration for individuals](https://learn.microsoft.com/en-us/windows/apps/publish/whats-new-individual-developer),
[opening a developer account](https://learn.microsoft.com/en-us/windows/apps/publish/partner-center/open-a-developer-account).

## 3. Reserve the name “Persienne”

1. Open the Partner Center applications page: <https://aka.ms/submitwindowsapp>.
2. Click **New product**, then **MSIX or PWA app**.
3. Enter **Persienne**, click **Check availability**, then **Reserve product name**.

If the name is taken, choose another one and write it down **exactly**: you will put it in
`STORE_NOM` at step 4. The reservation expires if nothing is published within **three months**.

Documentation: [reserving the name](https://learn.microsoft.com/en-us/windows/apps/publish/publish-your-app/msix/reserve-your-apps-name).

## 4. Copy the application's identity into GitHub

1. In Partner Center, open your application, then **Product management** and
   **Product identity**.
2. In another tab, on the repository's GitHub page: **Settings**, **Secrets and variables**,
   **Actions**, **Variables** tab, **New repository variable** button.
3. Create these variables, one by one:

| GitHub variable name | Value to copy from Partner Center |
|---|---|
| `STORE_IDENTITE` | **Package/Identity/Name** |
| `STORE_EDITEUR` | **Package/Identity/Publisher** (starts with `CN=`) |
| `STORE_EDITEUR_AFFICHE` | **Package/Properties/PublisherDisplayName** |
| `STORE_NOM` | Only if the reserved name is not “Persienne”: that name |

Copy and paste the values **without changing case or spacing**, and with no space added at the
beginning or the end. Be sure to create **variables**, not *secrets*.

Documentation: [application identity](https://learn.microsoft.com/en-us/windows/apps/publish/view-app-identity-details),
[GitHub Actions variables](https://docs.github.com/en/actions/how-tos/write-workflows/choose-what-workflows-do/use-variables).

## 5. Build the package and download it

Running “Publication” **also** creates a new release on the GitHub releases page.

1. On the repository's GitHub page, open **Actions**, then **Publication**, then
   **Run workflow**.
2. Enter a version **never used before**, made of three numbers, the first of which is not 0 (for
   example `1.0.0`). Do not add a suffix such as `-beta`. Each submission to the Store requires a
   higher number than the previous one.
3. Wait for it to finish, then open the run.
4. **Check that both `essai-store` trials (x64 and arm64) have a green tick.** Their failure does
   not block the GitHub release: the release may be published while the Store package does not
   work. If they failed, send nothing.
5. Check that no “**Paquet d'essai**” warning appears in the run. If there is one, the variables
   from step 4 are missing and Partner Center will reject the package: create them, then start
   again with a new number.
6. At the bottom of the page, under **Artifacts**, click **store-windows** (you must be signed in
   to GitHub; the file is kept for 90 days by default).
7. Unzip the downloaded file (right-click, **Extract All…**). You get
   **Persienne-windows-store.msixbundle**. It is not signed and does not open with a
   double-click: that is normal, the Store will sign it.

Documentation: [downloading an artifact](https://docs.github.com/en/actions/how-tos/manage-workflow-runs/download-workflow-artifacts).

## 6. Fill in the submission

### Prepare a screenshot

You need at least one, in **PNG** format, **1366 × 768 pixels or larger**.

1. Install the GitHub version of Persienne and open a **made-up** PDF, with no real personal data:
   the screenshot will be public.
   If Persienne asks whether to check for new versions, click **Decline** first, so that the
   question is not in the screenshot.
2. Mark a few areas, and maximise the window to full screen.
3. Press the **Windows** key and the **Print Screen** key at the same time. The image is saved in
   **Pictures**, **Screenshots**.
4. Its dimensions are shown in **Properties**, **Details** tab. You need a screen of at least
   1366 × 768.

To take a screenshot in another language, choose it in **Settings**, then close Persienne and
open it again.

### Submit

On the application's page, click **Start submission**, then fill in each part.

**Pricing and availability**: base price **Free**. Markets: leave all markets, or limit them to
those you want.

**Properties**:

- category: **Productivity**;
- to the question about personal information, answer **Yes**: the application reads documents
  that may contain some, even though it does not send them;
- privacy policy address:
  `https://github.com/Alexis-VS-CSharp/Persienne/blob/main/CONFIDENTIALITE.md`
- website: `https://github.com/Alexis-VS-CSharp/Persienne`
- support contact: `https://github.com/Alexis-VS-CSharp/Persienne/issues`

Open these addresses in a private browser window: they must display without signing in.

**Age ratings**: answer the questionnaire honestly. Persienne is a tool, with no violence,
gambling, purchases or exchanges between users. Microsoft passes your publisher name and email
address to the rating body (IARC).

**Packages**: upload **Persienne-windows-store.msixbundle** and wait for validation.

**Store listings**. The package declares five languages: `en-US`, `fr-FR`, `de-DE`, `nl-NL` and
`es-ES`. **Fill in the listing for each of these five languages.** In each one, add your
screenshot, paste that language's description into **Description** and its terms into the
**Additional license terms** field:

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

**Submission options**. Microsoft's testers read English. Under **Restricted capabilities**, for
`runFullTrust`, paste:

```text
Persienne is a classic .NET desktop application (Win32, Avalonia UI) packaged as MSIX. runFullTrust is required to run it as a desktop process: it opens the PDF files chosen by the user, writes the censored copy where the user chooses, and loads native libraries (PDF rendering, ONNX Runtime). It does not request administrator rights and installs no service or driver.
```

In **Notes for certification** (notes to the tester), paste:

```text
No account needed. The user interface follows the Windows display language (English, French, German, Dutch or Spanish) unless another language is chosen in Settings (applied at the next start); the button names below are the English ones.
1. Click "Open a PDF…" and open any PDF containing text.
2. Select text or draw a rectangle ("Rectangle"), then click "Export redacted copy…".
Optional: "Detect names and addresses" asks for consent, then downloads a 476 MB AI model from huggingface.co (click "Download (476 MB)"). After an AI detection, click "Confirm review" before exporting. The rest of the app works offline without the model, which can be uninstalled in Settings. This Store version does not check for updates: the model download is its only network access.
```

Proofread, then click **Submit to the Store**. Certification generally takes up to **three
business days**, sometimes more. If it is rejected, the certification report says what to fix.

Documentation: [list of submission items](https://learn.microsoft.com/en-us/windows/apps/publish/publish-your-app/msix/create-app-submission),
[price](https://learn.microsoft.com/en-us/windows/apps/publish/publish-your-app/msix/price-and-availability),
[properties](https://learn.microsoft.com/en-us/windows/apps/publish/publish-your-app/msix/enter-app-properties),
[age](https://learn.microsoft.com/en-us/windows/apps/publish/publish-your-app/msix/age-ratings),
[screenshots](https://learn.microsoft.com/en-us/windows/apps/publish/publish-your-app/msix/screenshots-and-images),
[options and restricted capabilities](https://learn.microsoft.com/en-us/windows/apps/publish/publish-your-app/msix/manage-submission-options),
[certification](https://learn.microsoft.com/en-us/windows/apps/publish/publish-your-app/msix/app-certification-process),
[Store policies](https://learn.microsoft.com/en-us/windows/apps/publish/store-policies).

## 7. After acceptance

1. **Add the listing link to the README.** It is in Partner Center, on the **Product identity**
   page (of the form `https://apps.microsoft.com/detail/…`). Add it to the “From the Microsoft
   Store” section of the [README](README.md), and remove the words “once Persienne is accepted”.
2. **Check there is no warning**: install Persienne from the Store and open it.
3. **Check what happens to the AI model on uninstall**, preferably on a PC where the GitHub
   version has never downloaded the model:
   - install from the Store and download the model;
   - note where it is: according to Microsoft, under `%LOCALAPPDATA%\Packages\`, in Persienne's
     folder, then `LocalCache\Local\Persienne`;
   - uninstall, then see whether that folder still exists.

   [Microsoft's documentation](https://learn.microsoft.com/en-us/windows/msix/desktop/desktop-to-uwp-behind-the-scenes)
   says this data is deleted with the application, but that has not been tried. If the folder
   `%LOCALAPPDATA%\Persienne` already existed, the Store application may use it, and it will
   remain. Then correct the README according to what you observe.
4. **Each new version is submitted by hand**: redo step 5, then, in Partner Center, create an
   update of the submission, replace the package and submit. Publishing on GitHub does not update
   the Store, and the Store version does not look for updates on GitHub.
