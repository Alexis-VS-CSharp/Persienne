[English](GUIDE-STORE.md) | [Français](GUIDE-STORE.fr.md) | [Deutsch](GUIDE-STORE.de.md) | [Nederlands](GUIDE-STORE.nl.md) | Español

# Publicar Persienne en Microsoft Store

Esta guía está dirigida a un particular. Una aplicación instalada desde la Store está firmada por
Microsoft: no provoca la pantalla «Windows protegió su PC» (*Windows protected your PC*,
*Unknown publisher*). Los archivos `.exe` y `.zip` descargados desde GitHub, en cambio, la
seguirán mostrando.

Siga los siete pasos en orden. Todo es gratuito.

**Lo que no se ha podido comprobar.** Los pasos se basan en la documentación oficial, consultada
el 30 de diciembre de 2026, pero nadie ha hecho todavía este recorrido con una cuenta real. Los
nombres exactos de Partner Center (el sitio donde se gestionan las aplicaciones; aquí en inglés,
con el nombre en español entre paréntesis) pueden variar. Microsoft anuncia el registro gratuito
de particulares en «cerca de 200 países» sin citarlos en esa página: por tanto, Francia no queda
confirmada en ella.

## Acaba de ejecutar «Publication»: ¿en qué punto está la Store?

**No se ha enviado nada a Microsoft.** «Publication» solo fabrica el archivo que usted mismo
enviará.

### Comprobar el paquete

En GitHub, abra **Actions**, **Publication** y después su última ejecución.

1. La casilla **store** debe tener una marca verde: el paquete está fabricado.
2. Las dos pruebas **essai-store** (x64 y arm64) también: el paquete se instala, abre Persienne y
   se desinstala en una máquina Windows de GitHub.
3. Al final de la página, **store-windows** figura en **Artifacts**.
4. Busque «**Paquet d'essai**» («paquete de prueba») en las advertencias (**Annotations**). **Si
   todavía no ha hecho el paso 4 de más abajo, este mensaje es normal**, pero ese archivo no se
   puede enviar: habrá que volver a ejecutar «Publication».

Estas marcas no dicen que Microsoft vaya a aceptar la aplicación: solo Microsoft lo decide,
después del envío.

### Enviarlo

1. [Hacer público el repositorio](#1-hacer-público-el-repositorio) (lea antes la advertencia).
2. [Crear su cuenta de desarrollador](#2-crear-la-cuenta-de-desarrollador-particular).
3. [Reservar el nombre](#3-reservar-el-nombre-persienne).
4. [Copiar la identidad en GitHub](#4-copiar-la-identidad-de-la-aplicación-en-github).
5. [Volver a ejecutar «Publication»](#5-fabricar-el-paquete-y-descargarlo) con un número
   **nuevo** (si había usado `1.0.0`, use `1.0.1`) y descargar después el paquete.
6. [Rellenar el envío](#6-rellenar-el-envío) y hacer clic en **Submit to the Store**.
7. Una vez aceptado, [instalar desde la Store para comprobar](#7-después-de-la-aceptación).

## 1. Hacer público el repositorio

**Antes de hacer clic, sepa esto:** dos commits del historial llevan sus direcciones de correo
electrónico personales (los commits `8313d79` y `467fb05`). Serán visibles para todos, y los
robots pueden recopilarlas. Para retirarlas hay que reescribir el historial: si lo desea, pídalo
**antes** de hacer público el repositorio. El código, las versiones publicadas y los registros de
la pestaña **Actions** también se hacen públicos.

1. En la página de GitHub del repositorio, abra **Settings**.
2. Al final del todo, en **Danger Zone**, en la línea **Change repository visibility**, haga clic
   en **Change visibility**, elija hacer público el repositorio y confirme.
3. Todavía en **Settings**, página **General**, compruebe que la casilla **Issues** (apartado
   **Features**) está marcada: es el contacto indicado en la política de privacidad.

Documentación: [visibilidad de un repositorio de GitHub](https://docs.github.com/en/repositories/managing-your-repositorys-settings-and-features/managing-repository-settings/setting-repository-visibility).

## 2. Crear la cuenta de desarrollador «particular»

Necesita una cuenta Microsoft **personal** (no una cuenta profesional o educativa), un documento
de identidad oficial y un teléfono para las fotos.

1. Empiece **obligatoriamente** por <https://storedeveloper.microsoft.com>: las demás entradas
   llevan al recorrido antiguo, de pago.
2. Haga clic en **Get started for free** y elija **Individual developer**.
3. Inicie sesión con su cuenta Microsoft o cree una.
4. Verifique su identidad: foto del documento original y selfi, con buena iluminación.
5. Revise el perfil, rellenado previamente a partir del documento. **El nombre de editor será
   visible para todos en la Store.**
6. Haga clic en **Go to Partner Center dashboard** y elija la **misma** cuenta Microsoft. La
   página de las aplicaciones puede tardar unos minutos en aparecer.

**Si le piden un pago, no pague**: está en el recorrido antiguo. Cierre la página y vuelva a
empezar desde la dirección de arriba.

La cuenta «particular» está reservada a una difusión sin relación con su oficio o una actividad
comercial. Si le hacen la pregunta **trader / non-trader** (profesional o no, en el sentido del
derecho europeo), responda según su situación real: este punto no se ha comprobado.

Documentación: [registro gratuito de particulares](https://learn.microsoft.com/en-us/windows/apps/publish/whats-new-individual-developer),
[abrir una cuenta de desarrollador](https://learn.microsoft.com/en-us/windows/apps/publish/partner-center/open-a-developer-account).

## 3. Reservar el nombre «Persienne»

1. Abra la página de las aplicaciones de Partner Center: <https://aka.ms/submitwindowsapp>.
2. Haga clic en **New product** (Nuevo producto) y después en **MSIX or PWA app** (aplicación
   MSIX o PWA).
3. Escriba **Persienne**, haga clic en **Check availability** (Comprobar disponibilidad) y
   después en **Reserve product name** (Reservar nombre del producto).

Si el nombre está ocupado, elija otro y anótelo **exactamente**: lo pondrá en `STORE_NOM` en el
paso 4. La reserva caduca si no se publica nada en **tres meses**.

Documentación: [reservar el nombre](https://learn.microsoft.com/es-es/windows/apps/publish/publish-your-app/msix/reserve-your-apps-name).

## 4. Copiar la identidad de la aplicación en GitHub

1. En Partner Center, abra su aplicación y después **Product management** (Gestión de productos)
   y **Product identity** (Identidad del producto).
2. En otra pestaña, en la página de GitHub del repositorio: **Settings**,
   **Secrets and variables**, **Actions**, pestaña **Variables**, botón
   **New repository variable**.
3. Cree estas variables, una por una:

| Nombre de la variable de GitHub | Valor que copiar desde Partner Center |
|---|---|
| `STORE_IDENTITE` | **Package/Identity/Name** |
| `STORE_EDITEUR` | **Package/Identity/Publisher** (empieza por `CN=`) |
| `STORE_EDITEUR_AFFICHE` | **Package/Properties/PublisherDisplayName** |
| `STORE_NOM` | Solo si el nombre reservado no es «Persienne»: ese nombre |

Copie y pegue los valores **sin cambiar las mayúsculas ni los espacios**, y sin añadir ningún
espacio al principio o al final. Cree **variables**, no *secrets*.

Documentación: [identidad de la aplicación](https://learn.microsoft.com/es-es/windows/apps/publish/view-app-identity-details),
[variables de GitHub Actions](https://docs.github.com/en/actions/how-tos/write-workflows/choose-what-workflows-do/use-variables).

## 5. Fabricar el paquete y descargarlo

Ejecutar «Publication» crea **también** una nueva versión en la página de versiones de GitHub.

1. En la página de GitHub del repositorio, abra **Actions**, después **Publication** y después
   **Run workflow**.
2. Indique una versión **nunca utilizada**, de tres números, el primero de los cuales no sea 0
   (por ejemplo `1.0.0`). No añada un sufijo como `-beta`. Cada envío a la Store exige un número
   mayor que el anterior.
3. Espere a que termine y abra la ejecución.
4. **Compruebe que las dos pruebas `essai-store` (x64 y arm64) tienen una marca verde.** Si
   fallan, no bloquean la versión de GitHub: la versión puede publicarse aunque el paquete de la
   Store no funcione. Si han fallado, no envíe nada.
5. Compruebe que no aparece ninguna advertencia «**Paquet d'essai**» en la ejecución. Si hay una,
   faltan las variables del paso 4 y Partner Center rechazará el paquete: créelas y vuelva a
   empezar con un número nuevo.
6. Al final de la página, en **Artifacts**, haga clic en **store-windows** (hay que haber
   iniciado sesión en GitHub; el archivo se conserva 90 días de forma predeterminada).
7. Descomprima el zip descargado (clic derecho, **Extraer todo…**). Obtendrá
   **Persienne-windows-store.msixbundle**. No está firmado y no se abre con doble clic: es
   normal, la Store lo firmará.

Documentación: [descargar un artefacto](https://docs.github.com/en/actions/how-tos/manage-workflow-runs/download-workflow-artifacts).

## 6. Rellenar el envío

### Preparar una captura de pantalla

Hace falta al menos una, en formato **PNG**, de **1366 × 768 píxeles o más**.

1. Instale la versión de GitHub de Persienne y abra un PDF **inventado**, sin datos personales
   reales: la captura será pública.
   Si Persienne pregunta si debe buscar versiones nuevas, haga clic primero en **Rechazar**,
   para que la pregunta no salga en la captura.
2. Marque algunas zonas y maximice la ventana a pantalla completa.
3. Pulse a la vez la tecla **Windows** y la tecla **Impr Pant**. La imagen se guarda en
   **Imágenes**, **Capturas de pantalla**.
4. Sus dimensiones aparecen en **Propiedades**, pestaña **Detalles**. Hace falta una pantalla de
   al menos 1366 × 768.

Para una captura en otro idioma, elíjalo en **Ajustes**, cierre Persienne y vuelva a abrirlo.

### Enviar

En la página de la aplicación, haga clic en **Start submission** (Iniciar presentación) y
rellene cada parte.

**Pricing and availability** (Precios y disponibilidad): precio base **Free** (gratis).
Mercados: deje todos los mercados o limítelos a los que quiera.

**Properties** (Propiedades):

- categoría: **Productivity** (Productividad);
- a la pregunta sobre la información personal, responda **Yes**: la aplicación lee documentos que
  pueden contenerla, aunque no los envíe;
- dirección de la política de privacidad:
  `https://github.com/Alexis-VS-CSharp/Persienne/blob/main/CONFIDENTIALITE.md`
- sitio web: `https://github.com/Alexis-VS-CSharp/Persienne`
- contacto de soporte: `https://github.com/Alexis-VS-CSharp/Persienne/issues`

Abra estas direcciones en una ventana privada del navegador: deben mostrarse sin iniciar sesión.

**Age ratings** (Clasificaciones por edades): responda con sinceridad al cuestionario. Persienne
es una herramienta, sin violencia, juegos de azar, compras ni intercambios entre usuarios.
Microsoft transmite su nombre de editor y su dirección de correo electrónico al organismo de
clasificación (IARC).

**Packages** (Paquetes): suba **Persienne-windows-store.msixbundle** y espere a la validación.

**Store listings** (Listados de la tienda). El paquete declara cinco idiomas: `en-US`, `fr-FR`,
`de-DE`, `nl-NL` y `es-ES`. **Rellene la ficha para cada uno de estos cinco idiomas.** En cada
una, añada su captura de pantalla, pegue la descripción del idioma en **Description**
(Descripción) y sus condiciones en el campo **Additional license terms** (condiciones de
licencia):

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

**Submission options** (opciones de envío). Los probadores de Microsoft leen inglés. En
**Restricted capabilities**, para `runFullTrust`, pegue:

```text
Persienne is a classic .NET desktop application (Win32, Avalonia UI) packaged as MSIX. runFullTrust is required to run it as a desktop process: it opens the PDF files chosen by the user, writes the censored copy where the user chooses, and loads native libraries (PDF rendering, ONNX Runtime). It does not request administrator rights and installs no service or driver.
```

En **Notes for certification** (Notas para la certificación), pegue:

```text
No account needed. The user interface follows the Windows display language (English, French, German, Dutch or Spanish) unless another language is chosen in Settings (applied at the next start); the button names below are the English ones.
1. Click "Open a PDF…" and open any PDF containing text.
2. Select text or draw a rectangle ("Rectangle"), then click "Export redacted copy…".
Optional: "Detect names and addresses" asks for consent, then downloads a 476 MB AI model from huggingface.co (click "Download (476 MB)"). After an AI detection, click "Confirm review" before exporting. The rest of the app works offline without the model, which can be uninstalled in Settings. This Store version does not check for updates: the model download is its only network access.
```

Revise y haga clic en **Submit to the Store**. La certificación suele tardar hasta **tres días
hábiles**, a veces más. En caso de rechazo, el informe de certificación dice qué corregir.

Documentación: [lista de elementos de un envío](https://learn.microsoft.com/es-es/windows/apps/publish/publish-your-app/msix/create-app-submission),
[precio](https://learn.microsoft.com/es-es/windows/apps/publish/publish-your-app/msix/price-and-availability),
[propiedades](https://learn.microsoft.com/es-es/windows/apps/publish/publish-your-app/msix/enter-app-properties),
[edad](https://learn.microsoft.com/es-es/windows/apps/publish/publish-your-app/msix/age-ratings),
[capturas de pantalla](https://learn.microsoft.com/es-es/windows/apps/publish/publish-your-app/msix/screenshots-and-images),
[opciones y funcionalidades restringidas](https://learn.microsoft.com/es-es/windows/apps/publish/publish-your-app/msix/manage-submission-options),
[certificación](https://learn.microsoft.com/es-es/windows/apps/publish/publish-your-app/msix/app-certification-process),
[directivas de la Store](https://learn.microsoft.com/es-es/windows/apps/publish/store-policies).

## 7. Después de la aceptación

1. **Añada el enlace de la ficha al README.** Figura en Partner Center, página
   **Product identity** (con la forma `https://apps.microsoft.com/detail/…`). Añádalo al apartado
   «Desde Microsoft Store» del [README](README.es.md) y retire de allí la mención «cuando
   Persienne haya sido aceptado».
2. **Compruebe que no hay ninguna advertencia**: instale Persienne desde la Store y ábralo.
3. **Compruebe qué ocurre con el modelo de IA al desinstalar**, preferiblemente en un PC en el
   que la versión de GitHub nunca haya descargado el modelo:
   - instale desde la Store y descargue el modelo;
   - anote dónde se encuentra: según Microsoft, en `%LOCALAPPDATA%\Packages\`, en la carpeta de
     Persienne, y después `LocalCache\Local\Persienne`;
   - desinstale y mire si esa carpeta sigue existiendo.

   La [documentación de Microsoft](https://learn.microsoft.com/es-es/windows/msix/desktop/desktop-to-uwp-behind-the-scenes)
   indica que esos datos se eliminan con la aplicación, pero no se ha probado. Si la carpeta
   `%LOCALAPPDATA%\Persienne` ya existía, la aplicación de la Store puede utilizarla, y
   permanecerá. Corrija después el README según lo que observe.
4. **Cada nueva versión se envía a mano**: repita el paso 5 y después, en Partner Center, cree
   una actualización del envío, sustituya el paquete y envíe. Publicar en GitHub no actualiza la
   Store, y la versión de la Store no busca actualizaciones en GitHub.
