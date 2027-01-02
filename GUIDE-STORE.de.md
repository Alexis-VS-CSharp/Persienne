[English](GUIDE-STORE.md) | [Français](GUIDE-STORE.fr.md) | Deutsch | [Nederlands](GUIDE-STORE.nl.md) | [Español](GUIDE-STORE.es.md)

# Persienne im Microsoft Store veröffentlichen

Diese Anleitung richtet sich an eine Privatperson. Eine aus dem Store installierte Anwendung ist
von Microsoft signiert: Sie löst den Bildschirm „Der Computer wurde durch Windows geschützt“
(*Windows protected your PC*, *Unknown publisher*) nicht aus. Die von GitHub heruntergeladenen
`.exe`- und `.zip`-Dateien zeigen ihn dagegen weiterhin an.

Folgen Sie den sieben Schritten in der angegebenen Reihenfolge. Alles ist kostenlos.

**Was nicht überprüft werden konnte.** Die Schritte stützen sich auf die offizielle
Dokumentation, abgerufen am 30. Dezember 2026, aber noch niemand hat diesen Weg mit einem echten
Konto durchlaufen. Die genauen Bezeichnungen im Partner Center (der Website, auf der man seine
Anwendungen verwaltet; hier auf Englisch, die deutsche Bezeichnung in Klammern) können abweichen.
Microsoft kündigt die kostenlose Registrierung für Privatpersonen in „fast 200 Ländern“ an, ohne
sie auf dieser Seite zu nennen: Frankreich ist dort also nicht bestätigt.

## Sie haben gerade „Publication“ gestartet: Wie steht es um den Store?

**Es wurde nichts an Microsoft gesendet.** „Publication“ erstellt nur die Datei, die Sie selbst
einsenden werden.

### Das Paket prüfen

Öffnen Sie auf GitHub **Actions**, **Publication** und dann Ihre letzte Ausführung.

1. Das Kästchen **store** muss einen grünen Haken haben: Das Paket ist erstellt.
2. Die beiden Tests **essai-store** (x64 und arm64) ebenfalls: Das Paket lässt sich auf einem
   Windows-Rechner von GitHub installieren, öffnet Persienne und lässt sich deinstallieren.
3. Unten auf der Seite steht **store-windows** unter **Artifacts**.
4. Suchen Sie in den Warnungen (**Annotations**) nach „**Paquet d'essai**“ („Testpaket“). **Wenn
   Sie Schritt 4 weiter unten noch nicht ausgeführt haben, ist diese Meldung normal**, aber diese
   Datei kann nicht eingesendet werden: Sie müssen „Publication“ erneut starten.

Diese Haken besagen nicht, dass Microsoft die Anwendung annimmt: Das entscheidet allein
Microsoft, nach der Einsendung.

### Es einsenden

1. [Das Repository öffentlich machen](#1-das-repository-öffentlich-machen) (lesen Sie zuerst die
   Warnung).
2. [Ihr Entwicklerkonto erstellen](#2-das-entwicklerkonto-für-privatpersonen-erstellen).
3. [Den Namen reservieren](#3-den-namen-persienne-reservieren).
4. [Die Identität nach GitHub kopieren](#4-die-identität-der-anwendung-nach-github-kopieren).
5. [„Publication“ erneut starten](#5-das-paket-erstellen-und-herunterladen) mit einer **neuen**
   Nummer (wenn Sie `1.0.0` genommen hatten, nehmen Sie `1.0.1`) und dann das Paket
   herunterladen.
6. [Die Übermittlung ausfüllen](#6-die-übermittlung-ausfüllen) und auf **Submit to the Store**
   klicken.
7. Nach der Annahme [zur Kontrolle aus dem Store installieren](#7-nach-der-annahme).

## 1. Das Repository öffentlich machen

**Bevor Sie klicken, sollten Sie Folgendes wissen:** Zwei Commits des Verlaufs tragen Ihre
persönlichen E-Mail-Adressen (die Commits `8313d79` und `467fb05`). Diese werden für alle
sichtbar, und Bots können sie einsammeln. Um sie zu entfernen, muss der Verlauf neu geschrieben
werden: Wenn Sie das wünschen, verlangen Sie es, **bevor** Sie das Repository öffentlich machen.
Der Code, die veröffentlichten Versionen und die Protokolle im Reiter **Actions** werden
ebenfalls öffentlich.

1. Öffnen Sie auf der GitHub-Seite des Repositorys **Settings**.
2. Ganz unten, unter **Danger Zone**, klicken Sie in der Zeile **Change repository visibility**
   auf **Change visibility**, wählen Sie, das Repository öffentlich zu machen, und bestätigen Sie.
3. Prüfen Sie weiterhin unter **Settings**, Seite **General**, ob das Kästchen **Issues**
   (Rubrik **Features**) angehakt ist: Das ist der in der Datenschutzerklärung angegebene Kontakt.

Dokumentation: [Sichtbarkeit eines GitHub-Repositorys](https://docs.github.com/en/repositories/managing-your-repositorys-settings-and-features/managing-repository-settings/setting-repository-visibility).

## 2. Das Entwicklerkonto für Privatpersonen erstellen

Sie benötigen ein **persönliches** Microsoft-Konto (kein Geschäfts- oder Schulkonto), einen
amtlichen Ausweis und ein Telefon für die Fotos.

1. Beginnen Sie **unbedingt** unter <https://storedeveloper.microsoft.com>: Die anderen Einstiege
   führen zum alten, kostenpflichtigen Verfahren.
2. Klicken Sie auf **Get started for free** und wählen Sie dann **Individual developer**.
3. Melden Sie sich mit Ihrem Microsoft-Konto an oder erstellen Sie eines.
4. Bestätigen Sie Ihre Identität: Foto des Originalausweises und Selfie, bei guter Beleuchtung.
5. Prüfen Sie das anhand des Ausweises vorausgefüllte Profil. **Der Herausgebername ist im Store
   für alle sichtbar.**
6. Klicken Sie auf **Go to Partner Center dashboard** und wählen Sie **dasselbe**
   Microsoft-Konto. Es kann einige Minuten dauern, bis die Seite der Anwendungen erscheint.

**Wenn eine Zahlung verlangt wird, bezahlen Sie nicht**: Sie befinden sich im alten Verfahren.
Schließen Sie die Seite und beginnen Sie erneut bei der obigen Adresse.

Das Konto für Privatpersonen ist einer Verbreitung vorbehalten, die nichts mit Ihrem Beruf oder
einer gewerblichen Tätigkeit zu tun hat. Wird Ihnen die Frage **trader / non-trader**
(gewerblich oder nicht, im Sinne des europäischen Rechts) gestellt, antworten Sie entsprechend
Ihrer tatsächlichen Lage: Dieser Punkt wurde nicht überprüft.

Dokumentation: [kostenlose Registrierung für Privatpersonen](https://learn.microsoft.com/en-us/windows/apps/publish/whats-new-individual-developer),
[ein Entwicklerkonto eröffnen](https://learn.microsoft.com/en-us/windows/apps/publish/partner-center/open-a-developer-account).

## 3. Den Namen „Persienne“ reservieren

1. Öffnen Sie die Seite der Anwendungen im Partner Center: <https://aka.ms/submitwindowsapp>.
2. Klicken Sie auf **New product** (Neues Produkt) und dann auf **MSIX or PWA app** (MSIX- oder
   PWA-App).
3. Geben Sie **Persienne** ein, klicken Sie auf **Check availability** (Verfügbarkeit
   überprüfen) und dann auf **Reserve product name** (Produktnamen reservieren).

Ist der Name vergeben, wählen Sie einen anderen und notieren Sie ihn **genau**: Sie tragen ihn in
Schritt 4 in `STORE_NOM` ein. Die Reservierung verfällt, wenn innerhalb von **drei Monaten**
nichts veröffentlicht wird.

Dokumentation: [den Namen reservieren](https://learn.microsoft.com/de-de/windows/apps/publish/publish-your-app/msix/reserve-your-apps-name).

## 4. Die Identität der Anwendung nach GitHub kopieren

1. Öffnen Sie im Partner Center Ihre Anwendung, dann **Product management** (Produktverwaltung)
   und **Product identity** (Produktidentität).
2. In einem anderen Tab, auf der GitHub-Seite des Repositorys: **Settings**,
   **Secrets and variables**, **Actions**, Reiter **Variables**, Schaltfläche
   **New repository variable**.
3. Erstellen Sie diese Variablen, eine nach der anderen:

| Name der GitHub-Variablen | Aus dem Partner Center zu kopierender Wert |
|---|---|
| `STORE_IDENTITE` | **Package/Identity/Name** |
| `STORE_EDITEUR` | **Package/Identity/Publisher** (beginnt mit `CN=`) |
| `STORE_EDITEUR_AFFICHE` | **Package/Properties/PublisherDisplayName** |
| `STORE_NOM` | Nur wenn der reservierte Name nicht „Persienne“ ist: dieser Name |

Kopieren Sie die Werte, **ohne Groß- und Kleinschreibung oder Leerzeichen zu ändern** und ohne
ein Leerzeichen am Anfang oder Ende hinzuzufügen. Erstellen Sie wirklich **Variablen**, keine
*Secrets*.

Dokumentation: [Identität der Anwendung](https://learn.microsoft.com/de-de/windows/apps/publish/view-app-identity-details),
[GitHub-Actions-Variablen](https://docs.github.com/en/actions/how-tos/write-workflows/choose-what-workflows-do/use-variables).

## 5. Das Paket erstellen und herunterladen

Das Starten von „Publication“ erstellt **auch** eine neue Version auf der GitHub-Seite der
Versionen.

1. Öffnen Sie auf der GitHub-Seite des Repositorys **Actions**, dann **Publication**, dann
   **Run workflow**.
2. Geben Sie eine **noch nie verwendete** Version aus drei Zahlen an, deren erste nicht 0 ist
   (zum Beispiel `1.0.0`). Fügen Sie kein Suffix wie `-beta` hinzu. Jede Einsendung an den Store
   verlangt eine höhere Nummer als die vorherige.
3. Warten Sie, bis der Lauf beendet ist, und öffnen Sie dann die Ausführung.
4. **Prüfen Sie, ob die beiden Tests `essai-store` (x64 und arm64) einen grünen Haken haben.**
   Ihr Fehlschlag blockiert die GitHub-Version nicht: Die Version kann veröffentlicht werden,
   obwohl das Store-Paket nicht funktioniert. Sind sie fehlgeschlagen, senden Sie nichts ein.
5. Prüfen Sie, dass in der Ausführung keine Warnung „**Paquet d'essai**“ erscheint. Gibt es eine,
   fehlen die Variablen aus Schritt 4 und das Partner Center wird das Paket ablehnen: Erstellen
   Sie sie und beginnen Sie mit einer neuen Nummer erneut.
6. Klicken Sie unten auf der Seite unter **Artifacts** auf **store-windows** (Sie müssen bei
   GitHub angemeldet sein; die Datei wird standardmäßig 90 Tage aufbewahrt).
7. Entpacken Sie die heruntergeladene Zip-Datei (Rechtsklick, **Alle extrahieren…**). Sie
   erhalten **Persienne-windows-store.msixbundle**. Die Datei ist nicht signiert und lässt sich
   nicht per Doppelklick öffnen: Das ist normal, der Store wird sie signieren.

Dokumentation: [ein Artefakt herunterladen](https://docs.github.com/en/actions/how-tos/manage-workflow-runs/download-workflow-artifacts).

## 6. Die Übermittlung ausfüllen

### Einen Screenshot vorbereiten

Sie benötigen mindestens einen, im Format **PNG**, mit **1366 × 768 Pixeln oder mehr**.

1. Installieren Sie die GitHub-Version von Persienne und öffnen Sie eine **erfundene** PDF-Datei
   ohne echte personenbezogene Daten: Der Screenshot wird öffentlich sein.
   Fragt Persienne, ob nach neuen Versionen gesucht werden soll, klicken Sie zuerst auf
   **Ablehnen**, damit die Frage nicht auf dem Screenshot erscheint.
2. Markieren Sie einige Bereiche und vergrößern Sie das Fenster auf den ganzen Bildschirm.
3. Drücken Sie gleichzeitig die **Windows**-Taste und die Taste **Druck**. Das Bild wird unter
   **Bilder**, **Bildschirmfotos** abgelegt.
4. Seine Abmessungen stehen unter **Eigenschaften**, Reiter **Details**. Sie benötigen einen
   Bildschirm mit mindestens 1366 × 768.

Für einen Screenshot in einer anderen Sprache wählen Sie diese in den **Einstellungen**,
schließen Persienne und öffnen es erneut.

### Einsenden

Klicken Sie auf der Seite der Anwendung auf **Start submission** (Übermittlung starten) und
füllen Sie dann jeden Teil aus.

**Pricing and availability** (Preise und Verfügbarkeit): Basispreis **Free** (kostenlos). Märkte:
Lassen Sie alle Märkte ausgewählt oder beschränken Sie sie auf die gewünschten.

**Properties** (Eigenschaften):

- Kategorie: **Productivity** (Produktivität);
- auf die Frage nach personenbezogenen Daten antworten Sie **Yes**: Die Anwendung liest
  Dokumente, die solche enthalten können, auch wenn sie sie nicht versendet;
- Adresse der Datenschutzerklärung:
  `https://github.com/Alexis-VS-CSharp/Persienne/blob/main/CONFIDENTIALITE.md`
- Website: `https://github.com/Alexis-VS-CSharp/Persienne`
- Supportkontakt: `https://github.com/Alexis-VS-CSharp/Persienne/issues`

Öffnen Sie diese Adressen in einem privaten Browserfenster: Sie müssen ohne Anmeldung angezeigt
werden.

**Age ratings** (Altersfreigaben): Beantworten Sie den Fragebogen ehrlich. Persienne ist ein
Werkzeug, ohne Gewalt, Glücksspiel, Käufe oder Austausch zwischen Benutzern. Microsoft
übermittelt Ihren Herausgebernamen und Ihre E-Mail-Adresse an die Einstufungsstelle (IARC).

**Packages** (Pakete): Laden Sie **Persienne-windows-store.msixbundle** hoch und warten Sie auf
die Überprüfung.

**Store listings** (Store-Einträge). Das Paket deklariert fünf Sprachen: `en-US`, `fr-FR`,
`de-DE`, `nl-NL` und `es-ES`. **Füllen Sie den Eintrag für jede dieser fünf Sprachen aus.** Fügen
Sie in jedem Ihren Screenshot hinzu, setzen Sie die Beschreibung der jeweiligen Sprache in
**Description** (Beschreibung) ein und ihre Bedingungen in das Feld **Additional license terms**
(Lizenzbedingungen):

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

**Submission options** (Übermittlungsoptionen). Die Tester von Microsoft lesen Englisch. Fügen
Sie unter **Restricted capabilities** für `runFullTrust` ein:

```text
Persienne is a classic .NET desktop application (Win32, Avalonia UI) packaged as MSIX. runFullTrust is required to run it as a desktop process: it opens the PDF files chosen by the user, writes the censored copy where the user chooses, and loads native libraries (PDF rendering, ONNX Runtime). It does not request administrator rights and installs no service or driver.
```

Fügen Sie in **Notes for certification** (Hinweise für Zertifizierung) ein:

```text
No account needed. The user interface follows the Windows display language (English, French, German, Dutch or Spanish) unless another language is chosen in Settings (applied at the next start); the button names below are the English ones.
1. Click "Open a PDF…" and open any PDF containing text.
2. Select text or draw a rectangle ("Rectangle"), then click "Export redacted copy…".
Optional: "Detect names and addresses" asks for consent, then downloads a 476 MB AI model from huggingface.co (click "Download (476 MB)"). After an AI detection, click "Confirm review" before exporting. The rest of the app works offline without the model, which can be uninstalled in Settings. This Store version does not check for updates: the model download is its only network access.
```

Lesen Sie alles noch einmal durch und klicken Sie dann auf **Submit to the Store**. Die
Zertifizierung dauert in der Regel bis zu **drei Werktage**, manchmal länger. Bei einer Ablehnung
sagt der Zertifizierungsbericht, was zu korrigieren ist.

Dokumentation: [Liste der Bestandteile einer Übermittlung](https://learn.microsoft.com/de-de/windows/apps/publish/publish-your-app/msix/create-app-submission),
[Preis](https://learn.microsoft.com/de-de/windows/apps/publish/publish-your-app/msix/price-and-availability),
[Eigenschaften](https://learn.microsoft.com/de-de/windows/apps/publish/publish-your-app/msix/enter-app-properties),
[Alter](https://learn.microsoft.com/de-de/windows/apps/publish/publish-your-app/msix/age-ratings),
[Screenshots](https://learn.microsoft.com/de-de/windows/apps/publish/publish-your-app/msix/screenshots-and-images),
[Optionen und eingeschränkte Funktionen](https://learn.microsoft.com/de-de/windows/apps/publish/publish-your-app/msix/manage-submission-options),
[Zertifizierung](https://learn.microsoft.com/de-de/windows/apps/publish/publish-your-app/msix/app-certification-process),
[Store-Richtlinien](https://learn.microsoft.com/de-de/windows/apps/publish/store-policies).

## 7. Nach der Annahme

1. **Fügen Sie den Link zum Store-Eintrag in die README ein.** Er steht im Partner Center auf der
   Seite **Product identity** (in der Form `https://apps.microsoft.com/detail/…`). Fügen Sie ihn
   im Abschnitt „Aus dem Microsoft Store“ der [README](README.de.md) ein und entfernen Sie dort
   den Vermerk „sobald Persienne angenommen ist“.
2. **Prüfen Sie, dass keine Warnung erscheint**: Installieren Sie Persienne aus dem Store und
   öffnen Sie es.
3. **Prüfen Sie, was bei der Deinstallation mit dem KI-Modell geschieht**, vorzugsweise auf einem
   PC, auf dem die GitHub-Version das Modell nie heruntergeladen hat:
   - installieren Sie aus dem Store und laden Sie das Modell herunter;
   - notieren Sie, wo es liegt: laut Microsoft unter `%LOCALAPPDATA%\Packages\`, im Ordner von
     Persienne, dann `LocalCache\Local\Persienne`;
   - deinstallieren Sie und sehen Sie nach, ob dieser Ordner noch existiert.

   Die [Dokumentation von Microsoft](https://learn.microsoft.com/de-de/windows/msix/desktop/desktop-to-uwp-behind-the-scenes)
   gibt an, dass diese Daten mit der Anwendung gelöscht werden, aber das wurde nicht ausprobiert.
   Wenn der Ordner `%LOCALAPPDATA%\Persienne` bereits vorhanden war, kann die Store-Anwendung ihn
   verwenden, und er bleibt bestehen. Korrigieren Sie danach die README entsprechend Ihren
   Beobachtungen.
4. **Jede neue Version wird von Hand übermittelt**: Wiederholen Sie Schritt 5, erstellen Sie dann
   im Partner Center eine Aktualisierung der Übermittlung, ersetzen Sie das Paket und senden Sie
   sie ein. Eine Veröffentlichung auf GitHub aktualisiert den Store nicht, und die Store-Version sucht nicht
   auf GitHub nach Updates.
