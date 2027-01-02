[English](README.md) | [Français](README.fr.md) | Deutsch | [Nederlands](README.nl.md) | [Español](README.es.md)

# Persienne

<p align="center">
  <picture>
    <source media="(prefers-color-scheme: dark)" srcset="docs/images/persienne-en-dark.png">
    <img alt="Persienne: Schwärzen Sie Ihre PDFs endgültig. Lokale Verarbeitung, freie Software." src="docs/images/persienne-en-light.png" width="100%">
  </picture>
</p>

Persienne schwärzt eine PDF-Datei auf Ihrem Computer. Sie wählen aus, was verschwinden soll, und
Persienne schreibt eine **Kopie**, in der das, was unter den schwarzen Kästen liegt, endgültig
entfernt ist: Es ist nicht bloß eine darübergelegte Zeichnung. **Ihre Originaldatei wird nie
verändert.**

![Verdecken ist nicht Löschen: Unter einer einfachen schwarzen Abdeckung ist der Name „Camille Verdelais“ noch auffindbar; in der geschwärzten Kopie ist er nicht mehr da.](docs/images/comparaison-en.png)

## Persienne herunterladen

<p>
  <a href="https://apps.microsoft.com/detail/9nw4k8wnr379"><img src="https://get.microsoft.com/images/de%20dark.svg" alt="Im Microsoft Store herunterladen" height="56"></a>
</p>

**Unter Windows installieren Sie Persienne am besten aus dem Microsoft Store (empfohlen)**, ohne
Warnbildschirm; siehe [Aus dem Microsoft Store](#aus-dem-microsoft-store). Die folgenden
direkten Downloads werden weiterhin angeboten, für Windows wie für Linux.

Öffnen Sie die Seite mit den Versionen: <https://github.com/Alexis-VS-CSharp/Persienne/releases>.
Wird die Seite nicht gefunden, melden Sie sich bei GitHub mit einem Konto an, das Zugriff auf
dieses Repository hat. Bietet sie noch keine Version an, siehe [Eine neue Version veröffentlichen](#eine-neue-version-veröffentlichen).

Klicken Sie unter der neuesten Version auf **eine einzige** Datei, die für Ihren Computer:

| Ihr Computer | Herunterzuladende Datei |
|---|---|
| Windows, x64-Prozessor (AMD64: Intel oder AMD) | **Persienne-windows-x64-setup.exe** (empfohlen) oder **Persienne-windows-x64.zip** |
| Windows, ARM64-Prozessor | **Persienne-windows-arm64-setup.exe** (empfohlen) oder **Persienne-windows-arm64.zip** |
| Linux, Debian oder Ubuntu (x64) | **Persienne-linux-x64.deb** |
| Linux, Fedora (x64) | **Persienne-linux-x64.rpm** |
| Andere Linux-Distribution (x64) | **Persienne-linux-x64.AppImage** |
| Linux, Debian oder Ubuntu (ARM64) | **Persienne-linux-arm64.deb** |
| Linux, Fedora (ARM64) | **Persienne-linux-arm64.rpm** |
| Andere Linux-Distribution (ARM64) | **Persienne-linux-arm64.AppImage** |

Keine dieser Dateien ist signiert (Persienne hat kein Herausgeberzertifikat).

## Unter Windows installieren

Sie benötigen einen PC mit 64-Bit-Windows. Um herauszufinden, welchen Prozessor er hat, öffnen
Sie **Einstellungen**, **System**, **Info**, und lesen Sie die Zeile **Systemtyp**:

- „x64-basierter Prozessor“ (auch AMD64 genannt): Nehmen Sie eine **x64**-Datei;
- „ARM-basierter Prozessor“: Nehmen Sie eine **arm64**-Datei.

### Aus dem Microsoft Store

Unter Windows ist dies der empfohlene Weg. Klicken Sie auf die Schaltfläche oben, oder suchen
Sie Persienne in der App **Microsoft Store** von Windows (mindestens Windows 10 Version 1809):

- ohne den Bildschirm „Der Computer wurde durch Windows geschützt“, weil Microsoft die Anwendung
  signiert;
- der Store wählt die zu Ihrem Prozessor passende Version und aktualisiert Persienne;
- beim Deinstallieren dieser Version kann **auch das heruntergeladene KI-Modell gelöscht
  werden**, das Sie dann nach einer Neuinstallation erneut herunterladen müssten (dieses
  Verhalten wurde nicht geprüft).

Die folgenden Anweisungen betreffen die von GitHub heruntergeladenen Dateien.

### Mit dem Installationsprogramm

1. Laden Sie **Persienne-windows-x64-setup.exe** oder **Persienne-windows-arm64-setup.exe**
   herunter.
2. Doppelklicken Sie in Ihrem Ordner „Downloads“ auf die Datei. Zeigt Windows
   „Der Computer wurde durch Windows geschützt“ an, ist das zu erwarten: Klicken Sie auf
   **Weitere Informationen** und dann auf **Trotzdem ausführen**.
3. Wenn Sie eine Verknüpfung auf dem Desktop möchten, aktivieren Sie **Desktop-Symbol erstellen**.
   Klicken Sie auf **Weiter**, dann auf **Installieren** und dann auf **Fertigstellen**.
4. Öffnen Sie **Persienne** über das Startmenü.

Die Installation erfolgt nur für Ihr Konto, ohne Administratorrechte.

**Aktualisieren.** Persienne kann das in seinen [Einstellungen](#die-einstellungen) erledigen.
Sie können es auch von Hand tun: Schließen Sie Persienne, laden Sie das neue
Installationsprogramm herunter und starten Sie es. Es ersetzt die alte Version, ohne dass vorher
etwas deinstalliert werden muss.

**Deinstallieren.** Schließen Sie Persienne, öffnen Sie **Einstellungen**, **Apps** und dann
**Installierte Apps** (oder **Apps & Features**), und deinstallieren Sie
**Persienne** (mit seiner Versionsnummer angezeigt). Das KI-Modell bleibt auf dem PC: siehe
[Das KI-Modell unter Windows löschen](#das-ki-modell-unter-windows-löschen).

### Ohne Installation, mit der Zip-Datei

1. Laden Sie **Persienne-windows-x64.zip** oder **Persienne-windows-arm64.zip** herunter.
2. Klicken Sie in Ihrem Ordner „Downloads“ mit der rechten Maustaste auf die Datei, dann auf
   **Alle extrahieren…**, und wählen Sie, wo Persienne abgelegt werden soll. Öffnen Sie das
   Programm nicht aus der Zip-Datei heraus: Es benötigt alle extrahierten Dateien.
3. Öffnen Sie den extrahierten Ordner und doppelklicken Sie auf **Persienne.exe**. Die Datei liegt
   zwischen vielen anderen Dateien, die bei ihr bleiben müssen. Windows blendet möglicherweise
   das Ende des Namens aus: Suchen Sie dann nach „Persienne“ vom Typ „Anwendung“.
4. Zeigt Windows beim ersten Start „Der Computer wurde durch Windows geschützt“ an, klicken Sie
   auf **Weitere Informationen** und dann auf **Trotzdem ausführen**.

Es muss nichts weiter installiert werden. Um Persienne leicht wiederzufinden, klicken Sie mit der
rechten Maustaste auf **Persienne.exe** und erstellen Sie eine Verknüpfung auf dem Desktop, oder
heften Sie es an das Startmenü an.

**Aktualisieren.** Aus den [Einstellungen](#die-einstellungen) heraus startet die Aktualisierung
das Installationsprogramm: Persienne wird dann auf dem Computer installiert, und den entpackten
Ordner (samt Ihrer alten Verknüpfung) müssen Sie selbst löschen. Wenn Sie weiter ohne
Installation arbeiten möchten, laden Sie die neue Zip-Datei herunter, extrahieren Sie sie in
einen neuen Ordner und löschen Sie dann den alten (und erstellen Sie Ihre Verknüpfung neu). In
beiden Fällen ist das bereits heruntergeladene KI-Modell getrennt gespeichert und bleibt
erhalten.

**Deinstallieren.** Löschen Sie den Ordner, in den Sie Persienne extrahiert haben, und Ihre
Verknüpfung. Das KI-Modell bleibt auf dem PC.

### Das KI-Modell unter Windows löschen

Solange Persienne installiert ist, geht es am einfachsten mit der Schaltfläche **Lokale KI
deinstallieren** in den [Einstellungen](#die-einstellungen). Sonst fügen Sie `%LOCALAPPDATA%` in
die Adressleiste des Datei-Explorers ein, drücken Sie die Eingabetaste und löschen Sie dann den
Ordner `Persienne` (er enthält auch Ihre Einstellungen).

## Unter Linux installieren

Sie benötigen einen Computer mit x64-Prozessor (Intel oder AMD) oder 64-Bit-ARM-Prozessor
(ARM64), mit einer grafischen Oberfläche und der Systembibliothek glibc mindestens in Version
2.28 (der Befehl `ldd --version` zeigt Ihre an). Distributionen ohne glibc, wie Alpine, sind nicht
geeignet.

Um herauszufinden, welchen Prozessor Sie haben, öffnen Sie ein Terminal und führen Sie
`uname -m` aus:

- `x86_64`: Nehmen Sie eine **x64**-Datei;
- `aarch64`: Nehmen Sie eine **arm64**-Datei.

32-Bit-ARM-Prozessoren (Antwort `armv7l`, zum Beispiel) werden nicht unterstützt.

Die Pakete sind nicht signiert, und es gibt kein Online-Repository: Ihre Aktualisierungsverwaltung
wird nie eine neue Version von Persienne anbieten. Persienne selbst kann jedoch in seinen
[Einstellungen](#die-einstellungen) nach der neuen Version suchen und sie installieren.

**Eine Einschränkung nur unter Linux: Man kann kein PDF in das Fenster ziehen.** Der
Startbildschirm zeigt dort „PDF öffnen“: Verwenden Sie die Schaltfläche **PDF öffnen…** oder
**Öffnen…**.

### Debian und Ubuntu (.deb)

Öffnen Sie ein Terminal in dem Ordner, in dem die heruntergeladene Datei liegt, und führen Sie
dann aus:

```sh
sudo apt install ./Persienne-linux-x64.deb      # x64-Prozessor
sudo apt install ./Persienne-linux-arm64.deb    # ARM64-Prozessor
```

Führen Sie nur die Zeile aus, die zu Ihrem Prozessor passt.

Öffnen Sie dann **Persienne** über das Anwendungsmenü.

- **Aktualisieren**: Laden Sie die neue Datei herunter und führen Sie denselben Befehl erneut aus.
- **Deinstallieren**: `sudo apt remove persienne`

### Fedora (.rpm)

Öffnen Sie ein Terminal in dem Ordner, in dem die heruntergeladene Datei liegt, und führen Sie
dann aus:

```sh
sudo dnf install ./Persienne-linux-x64.rpm      # x64-Prozessor
sudo dnf install ./Persienne-linux-arm64.rpm    # ARM64-Prozessor
```

Führen Sie nur die Zeile aus, die zu Ihrem Prozessor passt.

Verwenden Sie unbedingt `dnf`: Neuere Fedora-Versionen lehnen dieses unsignierte Paket mit
`rpm -i` ab. Öffnen Sie dann **Persienne** über das Anwendungsmenü.

- **Aktualisieren**: Laden Sie die neue Datei herunter und führen Sie denselben Befehl erneut aus.
- **Deinstallieren**: `sudo dnf remove persienne`

### Andere Distributionen (.AppImage)

Das AppImage ist eine einzige Datei, die nicht installiert wird.

1. Legen Sie **Persienne-linux-x64.AppImage** (oder **Persienne-linux-arm64.AppImage**) ab, wo Sie
   möchten.
2. Machen Sie die Datei ausführbar: Rechtsklick, **Eigenschaften**, dann die Option, die das
   Ausführen als Programm erlaubt (ihr Name hängt von der Oberfläche ab). Oder in einem Terminal,
   das in ihrem Ordner geöffnet ist: `chmod +x Persienne-linux-x64.AppImage` oder
   `chmod +x Persienne-linux-arm64.AppImage`
3. Doppelklicken Sie darauf oder führen Sie `./Persienne-linux-x64.AppImage` oder
   `./Persienne-linux-arm64.AppImage` aus.

Das AppImage installiert nicht, was dem System fehlt. Es benötigt:

- die Bibliotheken, die eine Debian- oder Ubuntu-Oberfläche üblicherweise besitzt (X11-Anzeige,
  OpenGL, fontconfig, ICU, OpenSSL, Zertifikate);
- FUSE (den Befehl `fusermount` oder `fusermount3`). Ohne ihn führen Sie
  `./Persienne-linux-x64.AppImage --appimage-extract-and-run` oder
  `./Persienne-linux-arm64.AppImage --appimage-extract-and-run` aus.

Es fügt dem Anwendungsmenü nichts hinzu.

- **Aktualisieren**: Ersetzen Sie die Datei durch die neue und machen Sie diese ebenfalls
  ausführbar.
- **Deinstallieren**: Löschen Sie die Datei.

### Das KI-Modell unter Linux löschen

Die Deinstallation von Persienne lässt das KI-Modell an Ort und Stelle. Vor der Deinstallation
geht es am einfachsten mit der Schaltfläche **Lokale KI deinstallieren** in den
[Einstellungen](#die-einstellungen). Sonst entfernen Sie den Ordner `~/.local/share/Persienne`
(in Ihrem persönlichen Ordner; `.local` ist ein versteckter Ordner, den Strg+H in den meisten
Dateimanagern anzeigt); er enthält auch Ihre Einstellungen.

## Das KI-Modell (einmal herunterzuladen)

Um Personennamen und Adressen zu finden, verwendet Persienne ein KI-Modell, das in keiner der
herunterzuladenden Dateien enthalten ist. Die Anwendung führt Sie:

1. Öffnen Sie ein PDF und klicken Sie dann auf **Namen und Adressen erkennen**.
2. Beim ersten Mal fragt ein Fenster nach Ihrer Zustimmung. Klicken Sie auf
   **Herunterladen (476 MB)** (oder auf **Nicht jetzt**, um zu verzichten).
3. Etwa **476 MB** werden von der Website huggingface.co heruntergeladen, **nur ein einziges
   Mal**. Ein Balken zeigt den Fortschritt. Die Schaltfläche **Abbrechen** stoppt alles; ein
   unterbrochener Download beginnt beim nächsten Mal wieder von vorn.

**Ihre Dokumente werden nie versendet**: Die Erkennung erfolgt vollständig auf Ihrem Computer.
Außer für diesen Download nutzt Persienne das Internet nur für Updates: um nach einer neuen
Version zu suchen (beim Start, wenn Sie zugestimmt haben, oder wenn Sie danach fragen) und um
sie herunterzuladen, wenn Sie darauf klicken. Siehe [Die Einstellungen](#die-einstellungen).
Die Erkennung selbst funktioniert offline.

## Ein PDF schwärzen

![Alles geschieht auf Ihrem Computer: Original-PDF, Auswahl und Erkennung, Prüfung, geschwärzte Kopie. Das Original bleibt unverändert.](docs/images/fonctionnement-en.png)

1. **Öffnen**: Klicken Sie auf **Öffnen…** (oder auf **PDF öffnen…** auf dem Startbildschirm).
   Unter Windows können Sie das PDF auch in das Fenster ziehen; unter Linux funktioniert das
   nicht. Ein PDF, das mit einem Passwort geschützt oder dessen Rechte eingeschränkt sind, wird
   abgelehnt: Speichern Sie davon zuerst eine Kopie ohne Schutz.
2. **Markieren, was verschwinden soll**, mit einer oder mehreren dieser Methoden:
   - **Text**: Ziehen Sie mit der Maus über den Text, wie in einer Textverarbeitung.
   - **Rechteck**: Ziehen Sie einen Rahmen um einen beliebigen Teil der Seite (Foto,
     Unterschrift, Stempel, gescannte Seite).
   - Ein Wort suchen: Geben Sie es in das Feld „Zu schwärzendes Wort“ ein und klicken Sie auf
     **Suchen**. Alle Vorkommen als ganzes Wort werden gefunden, mit oder ohne Großbuchstaben und
     Akzente.
   - **Sensible Daten finden**: E-Mail-Adressen, Telefonnummern, IBAN, Bankkarten, Sozialversicherungsnummern,
     SIREN und SIRET.
   - **Namen und Adressen erkennen**: durch die KI (siehe oben).
3. **Die Liste prüfen**, rechts. Klicken Sie auf eine Zeile, um die Stelle auf der Seite zu sehen.
   Eine angehakte Zeile wird geschwärzt; entfernen Sie den Haken, um die Stelle zu behalten. Der
   Papierkorb (oder die Taste Entf) entfernt die ausgewählte Zeile. Die Pfeile **Rückgängig**
   (Strg+Z) und **Wiederholen** (Strg+Y) gehen Ihre Aktionen zurück und vor. **Alle**,
   **Schwärzen** und **Abgelehnt** filtern die Liste, ohne etwas an der Schwärzung zu ändern.
   **Alle ablehnen** entfernt den Haken bei allen automatisch gefundenen Ergebnissen, **Alle
   übernehmen** hakt sie wieder an; die von Hand gezeichneten Bereiche ändern sich nicht.
4. **Nach einer Erkennung durch die KI ist die Prüfung Pflicht**: Lesen Sie die Liste durch,
   ergänzen Sie, was fehlt, und klicken Sie dann auf **Prüfung bestätigen**. Der Export bleibt
   gesperrt, bis das geschehen ist, und jede Änderung der Liste erfordert eine neue Bestätigung.
5. **Exportieren**: Klicken Sie auf **Geschwärzte Kopie exportieren…** und wählen Sie den
   Speicherort. Der vorgeschlagene Name ist der des Originals, gefolgt von „-geschwaerzt“.
   Persienne liest die Kopie erneut, bevor es sie behält; bleibt Inhalt unter einem schwarzen
   Kasten zurück, wird keine Kopie geschrieben.
6. **Kontrollieren**: Öffnen Sie die Kopie und lesen Sie sie vollständig, bevor Sie sie
   weitergeben.

Unter der Seite kann man mit einer schwebenden Leiste die Seite und die Anzeigegröße wechseln.
Links führen die Miniaturansichten zu jeder Seite und zeigen in Schwarz, was geschwärzt wird.

Persienne speichert Ihre laufende Arbeit nicht: Die Liste der Bereiche geht beim Schließen
verloren. Sind noch nicht exportierte Bereiche vorhanden, fragt es vorher nach (**Bereiche
verwerfen** oder **Zurück zum Dokument**).

### Die Einstellungen

Oben rechts öffnet die runde Schaltfläche **Einstellungen** den Einstellungsbildschirm.
**Schließen** bringt Sie zu Ihrem Dokument zurück, so wie Sie es verlassen haben.

- **Design**: **Hell** oder **Dunkel**, und sechs Farbsätze (**Fensterladenblau**, der
  anfängliche, **Olive**, **Glyzinie**, **Baskisch Rot**, **Schiefer** und **Hoher Kontrast**).
  Ihre Wahl wird beim nächsten Start beibehalten. Die Seiten des Dokuments bleiben weiß.
- **Sprache**: **English**, **Français**, **Deutsch**, **Nederlands** oder **Español**. Anfangs
  folgt Persienne der Sprache des Computers. **Die neue Sprache gilt ab dem nächsten Start von
  Persienne.**
- **Lokale KI**: Der Bildschirm zeigt an, ob das KI-Modell installiert ist. **Lokale KI
  deinstallieren** löscht nach einer Bestätigung (**Deinstallieren** oder **Behalten**) seine
  Dateien (476 MB). Der Rest von Persienne bleibt unverändert, und die nächste Erkennung bietet
  an, das Modell erneut herunterzuladen.
- **Installierte Version**: die Nummer Ihres Persienne.
- **Updates**: siehe unten.

**Nach einer neuen Version suchen.** Die Prüfung beim Start ist ausgeschaltet, solange Sie ihr
nicht zustimmen. Ab dem ersten Start bietet ein Hinweisbalken sie an: **Annehmen** oder
**Ablehnen**. Er erscheint bei jedem Start erneut, bis Sie geantwortet haben. Mit dem Schalter **Beim Start prüfen** können Sie Ihre Wahl ändern. Die
Schaltfläche **Nach Updates suchen** funktioniert auch, wenn diese Prüfung ausgeschaltet ist.
Persienne fragt dann bei GitHub nach der neuesten Version, ohne Dokumente oder Kennungen zu
senden. Findet die Prüfung beim Start eine neuere Version, meldet ein Hinweisbalken sie, mit der
Schaltfläche **Update ansehen**. Ohne Internet startet Persienne wie gewohnt, ohne
Fehlermeldung.

**Die neue Version installieren.** Klicken Sie auf **Herunterladen und installieren** (die Größe
der Datei steht auf der Schaltfläche). Vor diesem Klick wird nichts heruntergeladen. Wie es
weitergeht, hängt von Ihrer Installation ab:

- **Windows, mit dem Installationsprogramm**: Das Installationsprogramm startet und Persienne
  wird geschlossen. Folgen Sie seinen Schritten und öffnen Sie Persienne dann wieder über das
  Startmenü. Sind noch nicht exportierte Bereiche vorhanden, fragt Persienne zuerst, ob sie
  verworfen werden sollen.
- **Windows, mit der Zip-Datei**: ebenso, aber das Installationsprogramm installiert Persienne
  auf diesem Computer. Der entpackte Ordner bleibt erhalten: Löschen Sie ihn selbst.
- **AppImage**: Die Datei wird ersetzt. Schließen Sie Persienne und öffnen Sie es erneut.
- **.deb und .rpm**: Das System fragt nach Ihrem Passwort. Schließen Sie Persienne danach und
  öffnen Sie es erneut.
- **Microsoft Store**: Updates kommen über den Store; Persienne sucht und installiert selbst
  nichts.

Kann Persienne keine zu Ihrer Installation passende Datei anbieten, erscheint stattdessen die
Schaltfläche **Versionsseite öffnen**.

## Die Grenzen, die man kennen sollte

- **Die KI kann Namen oder Adressen übersehen** und fälschlich welche vorschlagen. Sie sucht
  nichts anderes (zum Beispiel weder Geburtsdaten noch Aktenzeichen).
- **Die Suche nach sensiblen Daten erkennt nur die obige Liste**, anhand der Form der Nummern,
  vor allem französischer. Ihr können welche entgehen.
- **Bilder und gescannte Seiten werden nicht analysiert**: Weder die Suche noch die Erkennung
  sensibler Daten noch die KI sehen darin etwas, wenn es keinen Text gibt. Schwärzen Sie sie mit
  dem Werkzeug **Rechteck**.
- **Nur das Markierte wird geschwärzt.** Ein an einer Stelle markierter Name kann anderswo stehen
  bleiben: Suchen Sie ihn mit **Suchen**.
- **Der Dateiname wird nicht geschwärzt.** Enthält er einen Namen oder eine Nummer, ändern Sie ihn
  beim Exportieren.
- Persienne entfernt aus der Kopie versteckte Informationen (Autor und andere
  Dokumenteigenschaften, Kommentare, Anhänge). Dagegen **können ausgeblendete Ebenen, Links,
  Lesezeichen und Skripte des PDFs samt ihrem Inhalt erhalten bleiben**. Prüfen Sie sie bei einem
  sensiblen Dokument in Ihrem PDF-Programm.
- In der Kopie lassen sich Formularfelder nicht mehr bearbeiten, und eine elektronische Signatur
  ist nicht mehr gültig.

## Bei Problemen

- **„Die KI-Engine (ONNX Runtime) lässt sich auf diesem System nicht laden“**: Möglicherweise
  fehlt eine Windows-Komponente. Sie können versuchen, das „Microsoft Visual C++ Redistributable“
  zu installieren, das zur installierten Version von Persienne passt, und Persienne dann neu
  starten: x64-Version <https://aka.ms/vs/17/release/vc_redist.x64.exe>, ARM64-Version
  <https://aka.ms/vs/17/release/vc_redist.arm64.exe>. Die angezeigte Meldung nennt den richtigen
  Link.
- **„Das Modell konnte nicht in … installiert werden“**: Prüfen Sie Ihre Internetverbindung und
  den freien Speicherplatz auf der Festplatte und klicken Sie dann erneut auf **Namen und
  Adressen erkennen**.
- **„Das KI-Modell in … lässt sich nicht laden“**: Löschen Sie den in der Meldung genannten
  Ordner und klicken Sie dann erneut auf **Namen und Adressen erkennen**: Persienne bietet an, es
  erneut herunterzuladen.
- **„Ein kleines, direkt in die Seite eingebettetes Bild ist nur teilweise abgedeckt“**:
  Vergrößern Sie das Rechteck, sodass es das ganze Bild abdeckt.

## Die Befehlszeile

Persienne gibt es auch als Befehlszeilenprogramm, für Personen, die an das Terminal gewöhnt sind
(Projekt `src/Persienne`, Hilfe mit `persienne --help`). Es ist **weder in den Zip-Dateien noch in
den Installationsprogrammen noch in den Linux-Paketen** enthalten: Man muss es aus dem Quellcode
bauen. Der vom .deb und vom .rpm installierte Befehl `persienne` öffnet die grafische Anwendung.

## Eine neue Version veröffentlichen

Die herunterzuladenden Dateien werden von GitHub auf Anforderung erzeugt. **Das ist mindestens
einmal nötig, damit die allererste Version existiert.**

1. Öffnen Sie auf der GitHub-Seite des Repositorys den Reiter **Actions**.
2. Wählen Sie in der linken Liste **Publication**.
3. Klicken Sie auf **Run workflow**, geben Sie eine noch nie verwendete Versionsnummer an (zum
   Beispiel `1.0.0`) und bestätigen Sie dann mit der Schaltfläche **Run workflow**.
4. Ist der Lauf beendet (grüner Haken), erscheint die Version auf der Seite mit den Versionen,
   mit ihren zehn Dateien:
   - **Persienne-windows-x64-setup.exe** und **Persienne-windows-x64.zip**;
   - **Persienne-windows-arm64-setup.exe** und **Persienne-windows-arm64.zip**;
   - **Persienne-linux-x64.deb**, **Persienne-linux-x64.rpm** und **Persienne-linux-x64.AppImage**;
   - **Persienne-linux-arm64.deb**, **Persienne-linux-arm64.rpm** und
     **Persienne-linux-arm64.AppImage**.

Vor der Veröffentlichung installiert und startet GitHub die Windows-Installationsprogramme und die
Linux-Pakete (Debian 12, Ubuntu 26.04, Fedora 45 und das AppImage unter Ubuntu 24.04), letztere in
x64 auf einem x64-Rechner und in arm64 auf einem ARM64-Rechner. Schlägt ein Test fehl, wird nichts
veröffentlicht.

Derselbe Lauf erzeugt das Paket für den Microsoft Store, **store-windows**, das nicht auf der
Seite mit den Versionen erscheint: Es wird unten auf der Seite des Laufs heruntergeladen und dann
von Hand an den Store geschickt. Es wird gesondert getestet (**essai-store**). **Sein Scheitern
blockiert die GitHub-Version nicht**: Prüfen Sie diesen Test vor jedem Versand.

## Datenschutz

Persienne verarbeitet Ihre Dokumente auf Ihrem Computer. Die Einzelheiten stehen in der
[Datenschutzerklärung](CONFIDENTIALITE.de.md).

## Lizenz

Persienne wird unter der Lizenz [GNU AGPL, Version 3](LICENSE) vertrieben.
