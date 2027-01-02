[English](CONFIDENTIALITE.md) | [Français](CONFIDENTIALITE.fr.md) | [Deutsch](CONFIDENTIALITE.de.md) | Nederlands | [Español](CONFIDENTIALITE.es.md)

# Privacybeleid van Persienne

Laatst bijgewerkt: 2 januari 2027.

Dit beleid wordt gepubliceerd door de uitgever van Persienne (GitHub-account
[Alexis-VS-CSharp](https://github.com/Alexis-VS-CSharp)). Het geldt voor de toepassing Persienne,
ongeacht hoe u die installeert, en voor de bijbehorende opdrachtregel.

## Samengevat

- Uw documenten worden op uw computer verwerkt. Persienne verstuurt ze nergens heen.
- De toepassing gebruikt internet maar voor twee dingen: haar AI-model downloaden, en op GitHub naar
  een update zoeken en die downloaden. Het tweede gebeurt bij het starten pas als u ermee instemt.
- Persienne heeft geen gebruikersaccount, geen telemetrie, geen gebruiksstatistieken en geen
  reclame.
- De uitgever van Persienne ontvangt geen enkel gegeven van de toepassing.

## Uw documenten

Een PDF kan persoonsgegevens bevatten (namen, adressen, nummers). Persienne leest die op uw
computer om u voor te stellen wat moet worden gelakt, ook met zijn AI-model, en schrijft
vervolgens de gelakte kopie naar de plaats die u kiest. Uw oorspronkelijke bestand wordt niet
gewijzigd.

De toepassing bewaart geen geschiedenis en geen kopie van uw documenten. De opdrachtregel kan op
uw verzoek een bestand schrijven met de gevonden passages: het bevat die passages in leesbare
tekst. Het blijft op uw computer, en het is aan u om het te verwijderen.

## De twee toegangen tot internet

### Het AI-model

Om namen en adressen te vinden heeft Persienne een AI-model nodig (ongeveer 476 MB). Het wordt
alleen gedownload als u daarom vraagt: in de toepassing, nadat u op **Downloaden** hebt geklikt;
op de opdrachtregel, met de opdracht voor de installatie van het model. Het komt van de website
[huggingface.co](https://huggingface.co) en van de servers waarnaar die website doorverwijst.

Zoals bij elke download zien die servers dan uw **IP-adres** en de technische gegevens van de
verbinding. Persienne stuurt hun geen document en geen uittreksel uit een document. Hoe Hugging
Face deze gegevens verwerkt, staat beschreven in zijn
[privacybeleid](https://huggingface.co/privacy).

### De updates

De toepassing kan aan GitHub vragen of er een nieuwere versie van Persienne bestaat. De
opdrachtregel doet dat nooit.

- **Bij het starten**, alleen als u ermee instemt. Tot dan staat de controle uit: Persienne stelt u
  de vraag één keer, en u kunt uw antwoord altijd wijzigen in de **Instellingen**, met
  **Controleren bij het starten**.
- **Op verzoek**, met de knop **Naar updates zoeken** in de Instellingen. Die raadpleegt GitHub ook,
  zelfs als de controle bij het starten uit staat.
- **Downloaden**: een nieuwere versie wordt pas gedownload nadat u op **Downloaden en installeren**
  hebt geklikt, vanaf het adres dat haar publicatie op GitHub opgeeft (GitHub verwijst door naar
  zijn bestandsservers).

GitHub ziet dan uw **IP-adres** en de verbindingsgegevens, waaronder de naam van de toepassing,
Persienne. Er wordt geen document, geen uittreksel uit een document en geen identificatiegegeven
verzonden. Hoe GitHub deze gegevens verwerkt, staat in zijn [privacyverklaring](https://docs.github.com/en/site-policy/privacy-policies/github-general-privacy-statement).
De knop **Versiepagina openen** opent, wanneer die wordt getoond, GitHub in uw browser.

De versie uit de Microsoft Store zoekt niet naar updates en downloadt er geen: de Store zorgt
daarvoor.

Buiten deze twee toegangen werkt de toepassing offline.

## Wat op uw computer wordt opgeslagen

In een map `Persienne` binnen uw toepassingsgegevens:

- het AI-model, als u het hebt gedownload. U kunt het verwijderen in de Instellingen, onder
  **Lokale AI**, met **Verwijderen**;
- het kleurthema dat u hebt gekozen;
- de taal die u in de Instellingen hebt gekozen;
- uw keuze over het zoeken naar updates bij het starten;
- het gedownloade updatebestand, in de submap `telechargements`. Onder Linux wordt het verwijderd
  zodra de update is geïnstalleerd; onder Windows, of als de installatie niet lukt, blijft het daar
  staan.

U kunt deze map op elk moment verwijderen. De [README](README.nl.md) legt uit waar u ze vindt.

## Wat niet van Persienne afhangt

De Microsoft Store, Windows en GitHub kunnen hun eigen informatie verzamelen (bijvoorbeeld bij
een download, een installatie of een crash), volgens hun regels en uw instellingen. Persienne
geeft uw documenten niet aan hen door.

## Uw rechten en contact

Omdat de uitgever geen gegevens uit de toepassing bezit, valt er aan zijn kant niets in te zien,
te verbeteren of te wissen. Hebt u een vraag, plaats dan een bericht op de
[pagina Issues van de repository](https://github.com/Alexis-VS-CSharp/Persienne/issues). Deze
pagina is openbaar: voeg er geen document bij en schrijf er geen persoonsgegevens.

Als de werking van Persienne verandert, worden deze pagina en de datum ervan bijgewerkt.
