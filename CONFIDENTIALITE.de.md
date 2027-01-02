[English](CONFIDENTIALITE.md) | [Français](CONFIDENTIALITE.fr.md) | Deutsch | [Nederlands](CONFIDENTIALITE.nl.md) | [Español](CONFIDENTIALITE.es.md)

# Datenschutzerklärung von Persienne

Letzte Aktualisierung: 2. Januar 2027.

Diese Erklärung wird vom Herausgeber von Persienne veröffentlicht (GitHub-Konto
[Alexis-VS-CSharp](https://github.com/Alexis-VS-CSharp)). Sie gilt für die Anwendung Persienne,
unabhängig von der Art der Installation, und für deren Befehlszeile.

## Kurz gefasst

- Ihre Dokumente werden auf Ihrem Computer verarbeitet. Persienne sendet sie nirgendwohin.
- Die Anwendung nutzt das Internet nur für zwei Dinge: um ihr KI-Modell herunterzuladen und um bei
  GitHub nach einem Update zu suchen und es herunterzuladen. Beim Start geschieht Letzteres erst,
  wenn Sie zugestimmt haben.
- Persienne hat weder Benutzerkonto noch Telemetrie, Nutzungsstatistiken oder Werbung.
- Der Herausgeber von Persienne erhält keine Daten aus der Anwendung.

## Ihre Dokumente

Eine PDF-Datei kann personenbezogene Angaben enthalten (Namen, Adressen, Nummern). Persienne liest
sie auf Ihrem Computer, um Ihnen vorzuschlagen, was geschwärzt werden sollte, auch mit seinem
KI-Modell, und schreibt dann die geschwärzte Kopie an den von Ihnen gewählten Ort. Ihre
Originaldatei wird nicht verändert.

Die Anwendung bewahrt weder einen Verlauf noch eine Kopie Ihrer Dokumente auf. Die Befehlszeile
kann auf Ihren Wunsch eine Datei mit den gefundenen Textstellen schreiben: Sie enthält diese
Stellen im Klartext. Sie bleibt auf Ihrem Computer, und es ist an Ihnen, sie zu löschen.

## Die zwei Internetzugriffe

### Das KI-Modell

Um Namen und Adressen zu finden, benötigt Persienne ein KI-Modell (etwa 476 MB). Es wird nur
heruntergeladen, wenn Sie es verlangen: in der Anwendung, nachdem Sie auf **Herunterladen**
geklickt haben; in der Befehlszeile mit dem Befehl zur Installation des Modells. Es stammt von der
Website [huggingface.co](https://huggingface.co) und von den Servern, auf die diese Website
weiterleitet.

Wie bei jedem Download sehen diese Server dabei Ihre **IP-Adresse** und die technischen Angaben
zur Verbindung. Persienne sendet ihnen weder ein Dokument noch einen Auszug aus einem Dokument.
Wie Hugging Face diese Angaben verarbeitet, steht in seiner
[Datenschutzerklärung](https://huggingface.co/privacy).

### Die Updates

Die Anwendung kann bei GitHub nachfragen, ob es eine neuere Version von Persienne gibt. Die
Befehlszeile tut das nie.

- **Beim Start** nur, wenn Sie zustimmen. Bis dahin ist die Prüfung ausgeschaltet: Persienne fragt
  Sie einmal, und Sie können Ihre Antwort jederzeit in den **Einstellungen** mit **Beim Start
  prüfen** ändern.
- **Auf Wunsch** mit der Schaltfläche **Nach Updates suchen** in den Einstellungen. Auch sie fragt
  bei GitHub nach, selbst wenn die Prüfung beim Start ausgeschaltet ist.
- **Download**: Eine neuere Version wird erst heruntergeladen, nachdem Sie auf **Herunterladen und
  installieren** geklickt haben, und zwar von der Adresse, die ihre Veröffentlichung auf GitHub
  angibt (GitHub leitet auf seine Dateiserver weiter).

GitHub sieht dabei Ihre **IP-Adresse** und die Verbindungsdaten, darunter den Namen der Anwendung,
Persienne. Es wird weder ein Dokument noch ein Auszug aus einem Dokument noch eine Kennung gesendet.
Wie GitHub diese Angaben verarbeitet, steht in seiner [Datenschutzerklärung](https://docs.github.com/en/site-policy/privacy-policies/github-general-privacy-statement).
Die Schaltfläche **Versionsseite öffnen** öffnet, wenn sie angezeigt wird, GitHub in Ihrem
Browser.

Die Version aus dem Microsoft Store sucht nicht nach Updates und lädt keine herunter: Darum kümmert
sich der Store.

Abgesehen von diesen zwei Zugriffen funktioniert die Anwendung offline.

## Was auf Ihrem Computer gespeichert wird

In einem Ordner `Persienne` in Ihren Anwendungsdaten:

- das KI-Modell, falls Sie es heruntergeladen haben. Sie können es in den Einstellungen unter
  **Lokale KI** mit **Deinstallieren** deinstallieren;
- das Farbschema, das Sie gewählt haben;
- die Sprache, die Sie in den Einstellungen gewählt haben;
- Ihre Entscheidung zur Suche nach Updates beim Start;
- die heruntergeladene Update-Datei im Unterordner `telechargements`. Unter Linux wird sie nach der
  Installation des Updates gelöscht; unter Windows, oder wenn die Installation nicht gelingt, bleibt
  sie dort.

Sie können diesen Ordner jederzeit löschen. Die [README](README.de.md) erklärt, wo er zu finden
ist.

## Was nicht von Persienne abhängt

Der Microsoft Store, Windows und GitHub können eigene Informationen erheben (zum Beispiel bei
einem Download, einer Installation oder einem Absturz), nach ihren Regeln und Ihren
Einstellungen. Persienne übermittelt ihnen Ihre Dokumente nicht.

## Ihre Rechte und Kontakt

Da der Herausgeber keine Daten aus der Anwendung besitzt, gibt es auf seiner Seite nichts
einzusehen, zu berichtigen oder zu löschen. Bei Fragen erstellen Sie eine Nachricht auf der
[Issues-Seite des Repositorys](https://github.com/Alexis-VS-CSharp/Persienne/issues). Diese Seite
ist öffentlich: Hängen Sie dort kein Dokument an und schreiben Sie keine personenbezogenen Angaben
hinein.

Wenn sich die Funktionsweise von Persienne ändert, werden diese Seite und ihr Datum
aktualisiert.
