[English](CONFIDENTIALITE.md) | [Français](CONFIDENTIALITE.fr.md) | Deutsch | [Nederlands](CONFIDENTIALITE.nl.md) | [Español](CONFIDENTIALITE.es.md)

# Datenschutzerklärung von Persienne

Letzte Aktualisierung: 31. Dezember 2026.

Diese Erklärung wird vom Herausgeber von Persienne veröffentlicht (GitHub-Konto
[Alexis-VS-CSharp](https://github.com/Alexis-VS-CSharp)). Sie gilt für die Anwendung Persienne,
unabhängig von der Art der Installation, und für deren Befehlszeile.

## Kurz gefasst

- Ihre Dokumente werden auf Ihrem Computer verarbeitet. Persienne sendet sie nirgendwohin.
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

## Der einzige Internetzugriff: das KI-Modell

Um Namen und Adressen zu finden, benötigt Persienne ein KI-Modell (etwa 476 MB). Es wird nur
heruntergeladen, wenn Sie es verlangen: in der Anwendung, nachdem Sie auf **Herunterladen**
geklickt haben; in der Befehlszeile mit dem Befehl zur Installation des Modells. Es stammt von der
Website [huggingface.co](https://huggingface.co) und von den Servern, auf die diese Website
weiterleitet.

Wie bei jedem Download sehen diese Server dabei Ihre **IP-Adresse** und die technischen Angaben
zur Verbindung. Persienne sendet ihnen weder ein Dokument noch einen Auszug aus einem Dokument.
Wie Hugging Face diese Angaben verarbeitet, steht in seiner
[Datenschutzerklärung](https://huggingface.co/privacy).

Sobald das Modell heruntergeladen ist, funktioniert Persienne offline.

## Was auf Ihrem Computer gespeichert wird

In einem Ordner `Persienne` in Ihren Anwendungsdaten:

- das KI-Modell, falls Sie es heruntergeladen haben;
- das Farbschema, das Sie gewählt haben.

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
