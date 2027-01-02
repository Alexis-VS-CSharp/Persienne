[English](README.md) | [Français](README.fr.md) | [Deutsch](README.de.md) | Nederlands | [Español](README.es.md)

# Persienne

<p align="center">
  <picture>
    <source media="(prefers-color-scheme: dark)" srcset="docs/images/persienne-en-dark.png">
    <img alt="Persienne: lak uw pdf's voorgoed. Lokale verwerking, vrije software." src="docs/images/persienne-en-light.png" width="100%">
  </picture>
</p>

Persienne lakt een pdf-bestand op uw computer. U kiest wat moet verdwijnen, en Persienne schrijft
een **kopie** waarin wat onder de zwarte vakken zit voorgoed is verwijderd: het is niet zomaar een
tekening die erbovenop is gelegd. **Uw oorspronkelijke bestand wordt nooit gewijzigd.**

![Verbergen is niet verwijderen: onder een eenvoudig zwart vlak is de naam “Camille Verdelais” nog terug te vinden; in de gelakte kopie staat hij er niet meer.](docs/images/comparaison-en.png)

## Persienne downloaden

<p>
  <a href="https://apps.microsoft.com/detail/9nw4k8wnr379"><img src="https://get.microsoft.com/images/nl%20dark.svg" alt="Downloaden via Microsoft Store" height="56"></a>
</p>

**Installeer Persienne op Windows uit de Microsoft Store (aanbevolen)**, zonder
waarschuwingsscherm; zie [Uit de Microsoft Store](#uit-de-microsoft-store). De onderstaande
rechtstreekse downloads blijven beschikbaar, voor Windows en voor Linux.

Open de pagina met versies: <https://github.com/Alexis-VS-CSharp/Persienne/releases>.
Wordt de pagina niet gevonden, meld u dan bij GitHub aan met een account dat toegang heeft tot
deze repository. Biedt ze nog geen enkele versie aan, zie dan [Een nieuwe versie publiceren](#een-nieuwe-versie-publiceren).

Klik onder de recentste versie op **één enkel** bestand, dat voor uw computer:

| Uw computer | Te downloaden bestand |
|---|---|
| Windows, x64-processor (AMD64: Intel of AMD) | **Persienne-windows-x64-setup.exe** (aanbevolen) of **Persienne-windows-x64.zip** |
| Windows, ARM64-processor | **Persienne-windows-arm64-setup.exe** (aanbevolen) of **Persienne-windows-arm64.zip** |
| Linux, Debian of Ubuntu (x64) | **Persienne-linux-x64.deb** |
| Linux, Fedora (x64) | **Persienne-linux-x64.rpm** |
| Andere Linux-distributie (x64) | **Persienne-linux-x64.AppImage** |
| Linux, Debian of Ubuntu (ARM64) | **Persienne-linux-arm64.deb** |
| Linux, Fedora (ARM64) | **Persienne-linux-arm64.rpm** |
| Andere Linux-distributie (ARM64) | **Persienne-linux-arm64.AppImage** |

Geen van deze bestanden is ondertekend (Persienne heeft geen uitgeverscertificaat).

## Installeren op Windows

U hebt een pc met 64-bits Windows nodig. Om te weten welke processor hij heeft, opent u
**Instellingen**, **Systeem**, **Info** (of **Over**), en leest u de regel **Systeemtype**:

- “x64-processor” (ook AMD64 genoemd): neem een **x64**-bestand;
- “ARM-processor” (“op ARM gebaseerde processor”): neem een **arm64**-bestand.

### Uit de Microsoft Store

Op Windows is dit de aanbevolen weg. Klik op de knop hierboven, of zoek Persienne in de app
**Microsoft Store** van Windows (minstens Windows 10 versie 1809):

- zonder het scherm “Windows heeft uw pc beschermd”, omdat Microsoft de toepassing ondertekent;
- de Store kiest de versie die bij uw processor past en werkt Persienne bij;
- bij het verwijderen van deze versie kan **ook het gedownloade AI-model worden gewist**, dat u
  dan na een nieuwe installatie opnieuw zou moeten downloaden (dit gedrag is niet gecontroleerd).

De volgende aanwijzingen gaan over de bestanden die u van GitHub downloadt.

### Met het installatieprogramma

1. Download **Persienne-windows-x64-setup.exe** of **Persienne-windows-arm64-setup.exe**.
2. Dubbelklik in uw map “Downloads” op het bestand. Toont Windows
   “Windows heeft uw pc beschermd”, dan is dat te verwachten: klik op
   **Meer informatie** en daarna op **Toch uitvoeren**.
3. Wilt u een snelkoppeling op het bureaublad, vink dan **Maak een snelkoppeling op het
   bureaublad** aan. Klik op **Volgende**, daarna op **Installeren** en daarna op **Voltooien**.
4. Open **Persienne** vanuit het menu Start.

De installatie gebeurt alleen voor uw account, zonder beheerdersrechten.

**Bijwerken.** Persienne kan dat zelf doen vanuit de [Instellingen](#de-instellingen). U kunt
het ook met de hand doen: sluit Persienne, download het nieuwe installatieprogramma en start het.
Het vervangt de oude versie, zonder dat u eerst iets hoeft te verwijderen.

**Verwijderen.** Sluit Persienne, open **Instellingen**, **Apps** en daarna
**Geïnstalleerde apps** (of **Apps en onderdelen**), en verwijder
**Persienne** (weergegeven met zijn versienummer). Het AI-model blijft op de pc: zie
[Het AI-model verwijderen onder Windows](#het-ai-model-verwijderen-onder-windows).

### Zonder installatie, met het zipbestand

1. Download **Persienne-windows-x64.zip** of **Persienne-windows-arm64.zip**.
2. Klik in uw map “Downloads” met de rechtermuisknop op het bestand, kies
   **Alles uitpakken…**, en kies waar u Persienne wilt bewaren. Open het programma niet vanuit
   het zipbestand: het heeft alle uitgepakte bestanden nodig.
3. Open de uitgepakte map en dubbelklik op **Persienne.exe**. Het staat tussen vele andere
   bestanden, die erbij moeten blijven. Windows kan het einde van de naam verbergen: zoek dan
   “Persienne”, van het type “Toepassing”.
4. Toont Windows bij de eerste start “Windows heeft uw pc beschermd”, klik dan op
   **Meer informatie** en daarna op **Toch uitvoeren**.

Er hoeft niets anders te worden geïnstalleerd. Om Persienne gemakkelijk terug te vinden, klikt u
met de rechtermuisknop op **Persienne.exe** en maakt u een snelkoppeling op het bureaublad, of
maakt u het vast aan het menu Start.

**Bijwerken.** Vanuit de [Instellingen](#de-instellingen) start de update het
installatieprogramma: Persienne wordt dan op de computer geïnstalleerd, en de uitgepakte map (en
uw oude snelkoppeling) moet u zelf verwijderen. Wilt u het zonder installatie blijven gebruiken,
download dan het nieuwe zipbestand, pak het uit in een nieuwe map en verwijder daarna de oude
(en maak uw snelkoppeling opnieuw). In beide gevallen wordt het al gedownloade AI-model apart
bewaard en blijft het staan.

**Verwijderen.** Verwijder de map waarin u Persienne hebt uitgepakt, en uw snelkoppeling. Het
AI-model blijft op de pc.

### Het AI-model verwijderen onder Windows

Zolang Persienne geïnstalleerd is, is de knop **Lokale AI
verwijderen** in de [Instellingen](#de-instellingen) de eenvoudigste weg. Plak anders `%LOCALAPPDATA%` in de
adresbalk van Verkenner, druk op Enter en verwijder daarna de map `Persienne` (die bevat ook uw
instellingen).

## Installeren op Linux

U hebt een computer nodig met een x64-processor (Intel of AMD) of een 64-bits ARM-processor
(ARM64), met een grafisch bureaublad en de systeembibliotheek glibc in minstens versie 2.28 (de
opdracht `ldd --version` toont de uwe). Distributies zonder glibc, zoals Alpine, zijn niet
geschikt.

Om te weten welke processor u hebt, opent u een terminal en voert u `uname -m` uit:

- `x86_64`: neem een **x64**-bestand;
- `aarch64`: neem een **arm64**-bestand.

32-bits ARM-processors (antwoord `armv7l`, bijvoorbeeld) worden niet ondersteund.

De pakketten zijn niet ondertekend en er is geen online repository: uw updatebeheer zal nooit een
nieuwe versie van Persienne aanbieden. Persienne zelf kan wel vanuit de
[Instellingen](#de-instellingen) naar de nieuwe versie zoeken en die installeren.

**Een beperking die alleen voor Linux geldt: u kunt geen pdf in het venster slepen.** Het
welkomstscherm toont daar “Open een pdf”: gebruik de knop **Een pdf openen…** of **Openen…**.

### Debian en Ubuntu (.deb)

Open een terminal in de map waar het gedownloade bestand staat, en voer dan uit:

```sh
sudo apt install ./Persienne-linux-x64.deb      # x64-processor
sudo apt install ./Persienne-linux-arm64.deb    # ARM64-processor
```

Voer alleen de regel uit die bij uw processor hoort.

Open daarna **Persienne** vanuit het toepassingenmenu.

- **Bijwerken**: download het nieuwe bestand en voer dezelfde opdracht opnieuw uit.
- **Verwijderen**: `sudo apt remove persienne`

### Fedora (.rpm)

Open een terminal in de map waar het gedownloade bestand staat, en voer dan uit:

```sh
sudo dnf install ./Persienne-linux-x64.rpm      # x64-processor
sudo dnf install ./Persienne-linux-arm64.rpm    # ARM64-processor
```

Voer alleen de regel uit die bij uw processor hoort.

Gebruik beslist `dnf`: recente Fedora-versies weigeren dit niet-ondertekende pakket met `rpm -i`.
Open daarna **Persienne** vanuit het toepassingenmenu.

- **Bijwerken**: download het nieuwe bestand en voer dezelfde opdracht opnieuw uit.
- **Verwijderen**: `sudo dnf remove persienne`

### Andere distributies (.AppImage)

De AppImage is één enkel bestand, dat niet wordt geïnstalleerd.

1. Zet **Persienne-linux-x64.AppImage** (of **Persienne-linux-arm64.AppImage**) waar u wilt.
2. Maak het uitvoerbaar: rechtermuisklik, **Eigenschappen**, en dan de optie die toestaat het als
   programma uit te voeren (de naam ervan verschilt per bureaublad). Of, in een terminal die in
   zijn map is geopend: `chmod +x Persienne-linux-x64.AppImage`, of
   `chmod +x Persienne-linux-arm64.AppImage`
3. Dubbelklik erop, of voer `./Persienne-linux-x64.AppImage` uit, of
   `./Persienne-linux-arm64.AppImage`.

De AppImage installeert niet wat op het systeem ontbreekt. Ze heeft nodig:

- de bibliotheken die een Debian- of Ubuntu-bureaublad gewoonlijk heeft (X11-weergave, OpenGL,
  fontconfig, ICU, OpenSSL, certificaten);
- FUSE (de opdracht `fusermount` of `fusermount3`). Voer zonder FUSE
  `./Persienne-linux-x64.AppImage --appimage-extract-and-run` uit, of
  `./Persienne-linux-arm64.AppImage --appimage-extract-and-run`.

Ze voegt niets toe aan het toepassingenmenu.

- **Bijwerken**: vervang het bestand door het nieuwe en maak dat op zijn beurt uitvoerbaar.
- **Verwijderen**: verwijder het bestand.

### Het AI-model verwijderen onder Linux

Bij het verwijderen van Persienne blijft het AI-model staan. Vóór het verwijderen is de knop
**Lokale AI verwijderen** in de [Instellingen](#de-instellingen) de eenvoudigste weg.
Verwijder anders de map `~/.local/share/Persienne` (in uw persoonlijke map; `.local` is een
verborgen map, die met Ctrl+H in de meeste bestandsbeheerders zichtbaar wordt); die bevat ook uw
instellingen.

## Het AI-model (eenmalig te downloaden)

Om namen van personen en adressen te vinden, gebruikt Persienne een AI-model dat in geen van de te
downloaden bestanden zit. De toepassing wijst u de weg:

1. Open een pdf en klik daarna op **Namen en adressen detecteren**.
2. De eerste keer vraagt een venster uw toestemming. Klik op **Downloaden (476 MB)**
   (of op **Niet nu** om ervan af te zien).
3. Ongeveer **476 MB** wordt gedownload van de site huggingface.co, **slechts één keer**. Een balk
   toont de voortgang. De knop **Stoppen** stopt alles; een onderbroken download begint de
   volgende keer weer van voren af aan.

**Uw documenten worden nooit verzonden**: de detectie gebeurt volledig op uw computer. Buiten
deze download gebruikt Persienne het internet alleen voor updates: om naar een nieuwe versie te
zoeken (bij het starten als u dat hebt geaccepteerd, of wanneer u erom vraagt) en om die te
downloaden wanneer u erop klikt. Zie [De instellingen](#de-instellingen). De detectie zelf
werkt offline.

## Een pdf lakken

![Alles gebeurt op uw computer: oorspronkelijke pdf, selectie en detectie, controle, gelakte kopie. Het origineel blijft intact.](docs/images/fonctionnement-en.png)

1. **Openen**: klik op **Openen…** (of op **Een pdf openen…** op het welkomstscherm). Onder
   Windows kunt u de pdf ook in het venster slepen; onder Linux werkt dat niet. Een pdf die met
   een wachtwoord is beveiligd of waarvan de rechten beperkt zijn, wordt geweigerd: sla er eerst
   een kopie zonder beveiliging van op.
2. **Markeren wat moet verdwijnen**, met een of meer van deze methoden:
   - **Tekst**: sleep met de muis over de tekst, zoals in een tekstverwerker.
   - **Rechthoek**: teken een kader over een willekeurig deel van de pagina (foto, handtekening,
     stempel, gescande pagina).
   - Een woord zoeken: typ het in het vak “Te lakken woord” en klik op **Zoeken**. Alle
     voorkomens als heel woord worden gevonden, met of zonder hoofdletters en accenten.
   - **Gevoelige gegevens zoeken**: e-mailadressen, telefoonnummers, IBAN, bankkaarten, socialezekerheidsnummers,
     SIREN en SIRET.
   - **Namen en adressen detecteren**: door de AI (zie hierboven).
3. **De lijst nalezen**, rechts. Klik op een regel om de plaats op de pagina te zien. Een
   aangevinkte regel wordt gelakt; vink haar uit om de passage te behouden. De prullenbak (of de
   toets Del) verwijdert de gekozen regel. Met de pijlen **Ongedaan maken** (Ctrl+Z) en
   **Opnieuw** (Ctrl+Y) komt u terug op uw handelingen. **Alle**, **Te lakken** en **Geweigerd**
   filteren de lijst zonder iets aan het lakken te veranderen. **Alles weigeren** vinkt alle
   automatisch gevonden resultaten uit, **Alles herstellen** vinkt ze weer aan; wat u met de hand
   hebt getekend, verandert niet.
4. **Na een detectie door de AI is de controle verplicht**: lees de lijst na, voeg toe wat
   ontbreekt en klik dan op **Controle bevestigen**. Het exporteren blijft geblokkeerd zolang dat
   niet is gebeurd, en elke wijziging van de lijst vraagt een nieuwe bevestiging.
5. **Exporteren**: klik op **Gelakte kopie exporteren…** en kies waar u ze wilt opslaan. De
   voorgestelde naam is die van het origineel, gevolgd door “-gelakt”. Persienne leest de kopie
   opnieuw voordat ze wordt bewaard; blijft er inhoud onder een zwart vak, dan wordt er geen
   kopie weggeschreven.
6. **Nakijken**: open de kopie en lees ze helemaal na voordat u ze verspreidt.

Onder de pagina kunt u met een zwevende balk van pagina en weergavegrootte veranderen. Links
brengen de miniaturen u naar elke pagina en tonen ze in het zwart wat zal worden gelakt.

Persienne slaat uw lopende werk niet op: de lijst met zones gaat bij het sluiten verloren. Zijn er
zones die nog niet zijn geëxporteerd, dan vraagt het u dat eerst (**Zones verwerpen** of
**Terug naar het document**).

### De instellingen

Rechtsboven opent de ronde knop **Instellingen** het instellingenscherm. **Sluiten** brengt u
terug naar uw document, zoals u het achterliet.

- **Thema**: **Licht** of **Donker**, en zes kleurenreeksen (**Luikblauw**, die van het begin,
  **Olijf**, **Blauweregen**, **Baskisch rood**, **Leisteen** en **Hoog contrast**). Uw keuze
  wordt bij de volgende start onthouden. De pagina's van het document blijven wit.
- **Taal**: **English**, **Français**, **Deutsch**, **Nederlands** of **Español**. In het begin
  volgt Persienne de taal van de computer. **De nieuwe taal geldt vanaf de volgende keer dat u
  Persienne start.**
- **Lokale AI**: het scherm toont of het AI-model geïnstalleerd is. **Lokale AI verwijderen**
  wist na een bevestiging (**Verwijderen** of **Behouden**) de bestanden ervan (476 MB). De rest
  van Persienne verandert niet, en de volgende detectie stelt voor het model opnieuw te
  downloaden.
- **Geïnstalleerde versie**: het nummer van uw Persienne.
- **Updates**: zie hieronder.

**Naar een nieuwe versie zoeken.** De controle bij het starten staat uit zolang u die niet
accepteert. Vanaf de eerste start stelt een balk die voor: **Accepteren** of **Weigeren**. Hij komt bij elke start terug tot u hebt geantwoord.
Met de schakelaar **Controleren bij het starten** kunt u uw keuze wijzigen. De knop **Naar
updates zoeken** werkt ook als deze controle uit staat. Persienne vraagt dan aan GitHub wat de
nieuwste versie is, zonder documenten of identificatiegegevens te verzenden. Vindt de controle
bij het starten een nieuwere versie, dan meldt een balk dat, met de knop **Update bekijken**.
Zonder internet start Persienne zoals gewoonlijk, zonder foutmelding.

**De nieuwe versie installeren.** Klik op **Downloaden en installeren** (de grootte van het
bestand staat op de knop). Vóór die klik wordt er niets gedownload. Wat volgt, hangt af van uw
installatie:

- **Windows, met het installatieprogramma**: het installatieprogramma start en Persienne sluit.
  Volg de stappen en open Persienne daarna weer via het menu Start. Zijn er zones die nog niet
  zijn geëxporteerd, dan vraagt Persienne eerst of die moeten worden verworpen.
- **Windows, met het zipbestand**: hetzelfde, maar het installatieprogramma installeert
  Persienne op deze computer. De uitgepakte map blijft staan: verwijder die zelf.
- **AppImage**: het bestand wordt vervangen. Sluit Persienne en open het opnieuw.
- **.deb en .rpm**: het systeem vraagt om uw wachtwoord. Sluit Persienne daarna en open het
  opnieuw.
- **Microsoft Store**: updates verlopen via de Store; Persienne zoekt en installeert zelf niets.

Kan Persienne geen bestand aanbieden dat bij uw installatie past, dan verschijnt in de plaats de
knop **Versiepagina openen**.

## De beperkingen die u moet kennen

- **De AI kan namen of adressen vergeten**, en er ten onrechte voorstellen. Ze zoekt niets anders
  (bijvoorbeeld geen geboortedata of dossiernummers).
- **Het zoeken van gevoelige gegevens herkent alleen de bovenstaande lijst**, aan de vorm van de
  nummers, vooral Franse. Er kunnen er ontsnappen.
- **Afbeeldingen en gescande pagina's worden niet geanalyseerd**: noch het zoeken, noch het
  opsporen van gevoelige gegevens, noch de AI ziet er iets in als er geen tekst is. Lak ze met
  het gereedschap **Rechthoek**.
- **Alleen wat gemarkeerd is, wordt gelakt.** Een naam die op één plaats is gemarkeerd, kan elders
  blijven staan: zoek hem met **Zoeken**.
- **De bestandsnaam wordt niet gelakt.** Bevat hij een naam of een nummer, wijzig hem dan bij het
  exporteren.
- Persienne verwijdert verborgen informatie uit de kopie (auteur en andere documenteigenschappen,
  opmerkingen, bijlagen). Daarentegen **kunnen verborgen lagen, koppelingen, bladwijzers en
  scripts van de pdf achterblijven**, met hun inhoud. Controleer die bij een gevoelig document in
  uw pdf-lezer.
- In de kopie kunnen formuliervelden niet meer worden gewijzigd, en een elektronische
  handtekening is niet meer geldig.

## Bij problemen

- **“De AI-engine (ONNX Runtime) kan op dit systeem niet worden geladen”**: mogelijk ontbreekt er
  een onderdeel van Windows. U kunt proberen de “Microsoft Visual C++ Redistributable” te
  installeren die past bij de geïnstalleerde versie van Persienne, en Persienne daarna opnieuw te
  starten: x64-versie <https://aka.ms/vs/17/release/vc_redist.x64.exe>, ARM64-versie
  <https://aka.ms/vs/17/release/vc_redist.arm64.exe>. De getoonde melding geeft de juiste
  koppeling.
- **“Het model kon niet in … worden geïnstalleerd”**: controleer uw internetverbinding en de vrije
  ruimte op de schijf, en klik daarna opnieuw op **Namen en adressen detecteren**.
- **“Het AI-model in … kan niet worden geladen”**: verwijder de map die in de melding wordt
  genoemd en klik daarna opnieuw op **Namen en adressen detecteren**: Persienne stelt voor het
  opnieuw te downloaden.
- **“Een kleine afbeelding … is maar gedeeltelijk bedekt”**: maak de rechthoek groter zodat hij de
  hele afbeelding bedekt.

## De opdrachtregel

Persienne bestaat ook als opdrachtregelprogramma, voor wie gewend is aan de terminal (project
`src/Persienne`, hulp met `persienne --help`). Het zit **niet in de zipbestanden, niet in de
installatieprogramma's en niet in de Linux-pakketten**: u moet het uit de broncode bouwen. De
opdracht `persienne` die door de .deb en de .rpm wordt geïnstalleerd, opent de grafische
toepassing.

## Een nieuwe versie publiceren

De te downloaden bestanden worden door GitHub op verzoek gemaakt. **Dat is minstens één keer nodig
om de allereerste versie te laten bestaan.**

1. Open op de GitHub-pagina van de repository het tabblad **Actions**.
2. Kies in de lijst links **Publication**.
3. Klik op **Run workflow**, geef een nog nooit gebruikt versienummer op (bijvoorbeeld
   `1.0.0`) en bevestig daarna met de knop **Run workflow**.
4. Wanneer de uitvoering klaar is (groen vinkje), verschijnt de versie op de pagina met versies,
   met haar tien bestanden:
   - **Persienne-windows-x64-setup.exe** en **Persienne-windows-x64.zip**;
   - **Persienne-windows-arm64-setup.exe** en **Persienne-windows-arm64.zip**;
   - **Persienne-linux-x64.deb**, **Persienne-linux-x64.rpm** en **Persienne-linux-x64.AppImage**;
   - **Persienne-linux-arm64.deb**, **Persienne-linux-arm64.rpm** en
     **Persienne-linux-arm64.AppImage**.

Vóór de publicatie installeert en start GitHub de Windows-installatieprogramma's en de
Linux-pakketten (Debian 12, Ubuntu 26.04, Fedora 45, en de AppImage op Ubuntu 24.04), die laatste
in x64 op een x64-machine en in arm64 op een ARM64-machine. Mislukt een test, dan wordt er niets
gepubliceerd.

Dezelfde uitvoering maakt het pakket voor de Microsoft Store, **store-windows**, dat niet op de
pagina met versies verschijnt: u downloadt het onderaan de pagina van de uitvoering en stuurt het
daarna met de hand naar de Store. Het wordt apart getest (**essai-store**). **Een mislukking
ervan blokkeert de GitHub-versie niet**: controleer deze test vóór elke verzending.

## Privacy

Persienne verwerkt uw documenten op uw computer. De details staan in het
[privacybeleid](CONFIDENTIALITE.nl.md).

## Licentie

Persienne wordt verspreid onder de licentie [GNU AGPL, versie 3](LICENSE).
