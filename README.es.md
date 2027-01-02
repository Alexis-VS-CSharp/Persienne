[English](README.md) | [Français](README.fr.md) | [Deutsch](README.de.md) | [Nederlands](README.nl.md) | Español

# Persienne

<p align="center">
  <picture>
    <source media="(prefers-color-scheme: dark)" srcset="docs/images/persienne-en-dark.png">
    <img alt="Persienne: censure sus PDF de forma definitiva. Tratamiento local, software libre." src="docs/images/persienne-en-light.png" width="100%">
  </picture>
</p>

Persienne censura un archivo PDF en su ordenador. Usted elige lo que debe desaparecer, y Persienne
escribe una **copia** en la que lo que hay bajo los recuadros negros se elimina de forma
definitiva: no es un simple dibujo puesto encima. **Su archivo original nunca se modifica.**

![Ocultar no es eliminar: bajo un simple tapado negro, el nombre «Camille Verdelais» todavía se puede recuperar; en la copia censurada ya no está.](docs/images/comparaison-en.png)

## Descargar Persienne

<p>
  <a href="https://apps.microsoft.com/detail/9nw4k8wnr379"><img src="https://get.microsoft.com/images/es%20dark.svg" alt="Consíguelo en Microsoft Store" height="56"></a>
</p>

**En Windows, instale Persienne desde Microsoft Store (recomendado)**, sin ninguna pantalla de
advertencia; consulte [Desde Microsoft Store](#desde-microsoft-store). Las descargas directas
siguientes se siguen ofreciendo, para Windows y para Linux.

Abra la página de versiones: <https://github.com/Alexis-VS-CSharp/Persienne/releases>.
Si la página no se encuentra, inicie sesión en GitHub con una cuenta que tenga acceso a este
repositorio. Si todavía no ofrece ninguna versión, consulte [Publicar una nueva versión](#publicar-una-nueva-versión).

En la versión más reciente, haga clic en **un solo** archivo, el de su ordenador:

| Su ordenador | Archivo que debe descargar |
|---|---|
| Windows, procesador x64 (AMD64: Intel o AMD) | **Persienne-windows-x64-setup.exe** (recomendado) o **Persienne-windows-x64.zip** |
| Windows, procesador ARM64 | **Persienne-windows-arm64-setup.exe** (recomendado) o **Persienne-windows-arm64.zip** |
| Linux, Debian o Ubuntu (x64) | **Persienne-linux-x64.deb** |
| Linux, Fedora (x64) | **Persienne-linux-x64.rpm** |
| Otra distribución de Linux (x64) | **Persienne-linux-x64.AppImage** |
| Linux, Debian o Ubuntu (ARM64) | **Persienne-linux-arm64.deb** |
| Linux, Fedora (ARM64) | **Persienne-linux-arm64.rpm** |
| Otra distribución de Linux (ARM64) | **Persienne-linux-arm64.AppImage** |

Ninguno de estos archivos está firmado (Persienne no tiene certificado de editor).

## Instalar en Windows

Necesita un PC con Windows de 64 bits. Para saber qué procesador tiene, abra **Configuración**,
**Sistema**, **Información** (o **Acerca de**), y lea la línea **Tipo de sistema**:

- «procesador x64» (también llamado AMD64): elija un archivo **x64**;
- «procesador ARM» («procesador basado en ARM»): elija un archivo **arm64**.

### Desde Microsoft Store

En Windows, es la vía recomendada. Haga clic en el botón de arriba, o busque Persienne en la
aplicación **Microsoft Store** de Windows (como mínimo Windows 10 versión 1809):

- sin la pantalla «Windows protegió su PC», porque Microsoft firma la aplicación;
- la tienda elige la versión adecuada para su procesador y actualiza Persienne;
- al desinstalar esta versión **puede que también se elimine el modelo de IA** descargado, que
  entonces habría que descargar de nuevo tras reinstalar (este comportamiento no se ha
  comprobado).

Las instrucciones siguientes se refieren a los archivos descargados desde GitHub.

### Con el instalador

1. Descargue **Persienne-windows-x64-setup.exe** o **Persienne-windows-arm64-setup.exe**.
2. En su carpeta «Descargas», haga doble clic en el archivo. Si Windows muestra
   «Windows protegió su PC», es lo esperado: haga clic en
   **Más información** y después en **Ejecutar de todas formas**.
3. Si quiere un acceso directo en el escritorio, marque **Crear un acceso directo en el
   escritorio**. Haga clic en **Siguiente**, después en **Instalar** y después en **Finalizar**.
4. Abra **Persienne** desde el menú Inicio.

La instalación se hace solo para su cuenta, sin permisos de administrador.

**Actualizar.** Persienne puede hacerlo desde sus [Ajustes](#los-ajustes). También puede
hacerlo a mano: ciérrelo, descargue el nuevo instalador y ejecútelo. Sustituye a la versión
anterior, sin desinstalar nada antes.

**Desinstalar.** Cierre Persienne, abra **Configuración**, **Aplicaciones** y después
**Aplicaciones instaladas** (o **Aplicaciones y características**), y desinstale
**Persienne** (aparece con su número de versión). El modelo de IA permanece en el PC: consulte
[Eliminar el modelo de IA en Windows](#eliminar-el-modelo-de-ia-en-windows).

### Sin instalar, con el zip

1. Descargue **Persienne-windows-x64.zip** o **Persienne-windows-arm64.zip**.
2. En su carpeta «Descargas», haga clic derecho en el archivo, después en
   **Extraer todo…**, y elija dónde guardar Persienne. No abra el programa desde dentro del zip:
   necesita todos los archivos extraídos.
3. Abra la carpeta extraída y haga doble clic en **Persienne.exe**. Está en medio de muchos otros
   archivos, que deben permanecer con él. Windows puede ocultar el final del nombre: en ese caso,
   busque «Persienne», de tipo «Aplicación».
4. En el primer inicio, si Windows muestra «Windows protegió su PC», haga clic en
   **Más información** y después en **Ejecutar de todas formas**.

No hay que instalar nada más. Para encontrar Persienne fácilmente, haga clic derecho en
**Persienne.exe** y cree un acceso directo en el escritorio, o ánclelo al menú Inicio.

**Actualizar.** Desde los [Ajustes](#los-ajustes), la actualización abre el instalador:
Persienne queda entonces instalado en el ordenador, y la carpeta descomprimida (y su antiguo
acceso directo) tiene que borrarlos usted mismo. Para seguir sin instalar, descargue el nuevo
zip, extráigalo en una carpeta nueva y después elimine la anterior (y vuelva a crear su acceso
directo). En ambos casos, el modelo de IA ya descargado se guarda aparte y permanece en su
sitio.

**Desinstalar.** Elimine la carpeta donde extrajo Persienne, y su acceso directo. El modelo de IA
permanece en el PC.

### Eliminar el modelo de IA en Windows

Mientras Persienne está instalado, lo más sencillo es el botón **Desinstalar la IA local** de
los [Ajustes](#los-ajustes). Si no, pegue `%LOCALAPPDATA%` en la barra de direcciones del
Explorador de archivos, pulse Intro y después elimine la carpeta `Persienne` (contiene también
sus ajustes).

## Instalar en Linux

Necesita un ordenador con procesador x64 (Intel o AMD) o ARM de 64 bits (ARM64), con un
escritorio gráfico y la biblioteca del sistema glibc en su versión 2.28 como mínimo (la orden
`ldd --version` muestra la suya). Las distribuciones sin glibc, como Alpine, no sirven.

Para saber qué procesador tiene, abra un terminal y ejecute `uname -m`:

- `x86_64`: elija un archivo **x64**;
- `aarch64`: elija un archivo **arm64**.

Los procesadores ARM de 32 bits (respuesta `armv7l`, por ejemplo) no son compatibles.

Los paquetes no están firmados y no hay repositorio en línea: su gestor de actualizaciones nunca
ofrecerá una versión nueva de Persienne. En cambio, el propio Persienne puede buscar
la versión nueva e instalarla desde sus [Ajustes](#los-ajustes).

**Una limitación propia de Linux: no se puede arrastrar un PDF a la ventana.** La pantalla de
inicio muestra allí «Abra un PDF»: use el botón **Abrir un PDF…** o **Abrir…**.

### Debian y Ubuntu (.deb)

Abra un terminal en la carpeta donde está el archivo descargado y ejecute:

```sh
sudo apt install ./Persienne-linux-x64.deb      # procesador x64
sudo apt install ./Persienne-linux-arm64.deb    # procesador ARM64
```

Ejecute solo la línea que corresponde a su procesador.

Después abra **Persienne** desde el menú de aplicaciones.

- **Actualizar**: descargue el nuevo archivo y vuelva a ejecutar la misma orden.
- **Desinstalar**: `sudo apt remove persienne`

### Fedora (.rpm)

Abra un terminal en la carpeta donde está el archivo descargado y ejecute:

```sh
sudo dnf install ./Persienne-linux-x64.rpm      # procesador x64
sudo dnf install ./Persienne-linux-arm64.rpm    # procesador ARM64
```

Ejecute solo la línea que corresponde a su procesador.

Use `dnf`: las versiones recientes de Fedora rechazan este paquete sin firmar con `rpm -i`.
Después abra **Persienne** desde el menú de aplicaciones.

- **Actualizar**: descargue el nuevo archivo y vuelva a ejecutar la misma orden.
- **Desinstalar**: `sudo dnf remove persienne`

### Otras distribuciones (.AppImage)

La AppImage es un único archivo, que no se instala.

1. Guarde **Persienne-linux-x64.AppImage** (o **Persienne-linux-arm64.AppImage**) donde quiera.
2. Hágalo ejecutable: clic derecho, **Propiedades**, y después la opción que permite ejecutarlo
   como programa (su nombre varía según el escritorio). O bien, en un terminal abierto en su
   carpeta: `chmod +x Persienne-linux-x64.AppImage`, o
   `chmod +x Persienne-linux-arm64.AppImage`
3. Haga doble clic en él, o ejecute `./Persienne-linux-x64.AppImage`, o
   `./Persienne-linux-arm64.AppImage`.

La AppImage no instala lo que le falta al sistema. Necesita:

- las bibliotecas que un escritorio Debian o Ubuntu suele tener (pantalla X11, OpenGL,
  fontconfig, ICU, OpenSSL, certificados);
- FUSE (la orden `fusermount` o `fusermount3`). Sin él, ejecute
  `./Persienne-linux-x64.AppImage --appimage-extract-and-run`, o
  `./Persienne-linux-arm64.AppImage --appimage-extract-and-run`.

No añade nada al menú de aplicaciones.

- **Actualizar**: sustituya el archivo por el nuevo y hágalo ejecutable a su vez.
- **Desinstalar**: elimine el archivo.

### Eliminar el modelo de IA en Linux

La desinstalación de Persienne deja el modelo de IA en su sitio. Antes de desinstalar, lo más
sencillo es el botón **Desinstalar la IA local** de los [Ajustes](#los-ajustes). Si no, borre la
carpeta `~/.local/share/Persienne` (en su carpeta personal; `.local` es una carpeta oculta, que
Ctrl+H muestra en la mayoría de los gestores de archivos); contiene también sus ajustes.

## El modelo de IA (se descarga una vez)

Para encontrar los nombres de personas y las direcciones, Persienne usa un modelo de IA que no
está en ninguno de los archivos para descargar. La aplicación le guía:

1. Abra un PDF y haga clic en **Detectar nombres y direcciones**.
2. La primera vez, una ventana le pide su consentimiento. Haga clic en **Descargar (476 MB)**
   (o en **Ahora no** para renunciar).
3. Se descargan unos **476 MB** desde el sitio huggingface.co, **una sola vez**. Una barra muestra
   el progreso. El botón **Interrumpir** lo detiene todo; una descarga interrumpida vuelve a
   empezar desde cero la vez siguiente.

**Sus documentos nunca se envían**: la detección se hace por completo en su ordenador. Aparte
de esta descarga, Persienne solo usa Internet para las actualizaciones: buscar una versión
nueva (al iniciar si usted lo ha aceptado, o cuando lo pida) y descargarla cuando haga clic.
Véase [Los ajustes](#los-ajustes). La detección en sí funciona sin conexión.

## Censurar un PDF

![Todo ocurre en su ordenador: PDF original, selección y detección, revisión, copia censurada. El original permanece intacto.](docs/images/fonctionnement-en.png)

1. **Abrir**: haga clic en **Abrir…** (o en **Abrir un PDF…** en la pantalla de inicio). En
   Windows también puede arrastrar el PDF a la ventana; en Linux esto no funciona. Un PDF
   protegido con contraseña, o cuyos permisos estén restringidos, se rechaza: guarde antes una
   copia sin protección.
2. **Marcar lo que debe desaparecer**, con uno o varios de estos métodos:
   - **Texto**: arrastre el ratón sobre el texto, como en un procesador de textos.
   - **Rectángulo**: trace un marco sobre cualquier parte de la página (foto, firma, sello, página
     escaneada).
   - Buscar una palabra: escríbala en la casilla «Palabra a censurar» y haga clic en **Buscar**.
     Se encuentran todas las apariciones como palabra completa, con o sin mayúsculas y acentos.
   - **Localizar datos sensibles**: correos electrónicos, teléfonos, IBAN, tarjetas bancarias,
     números de la seguridad social, SIREN y SIRET.
   - **Detectar nombres y direcciones**: mediante la IA (ver más arriba).
3. **Revisar la lista**, a la derecha. Haga clic en una línea para ver el lugar en la página. Una
   línea marcada se censurará; desmárquela para conservar el pasaje. La papelera (o la tecla
   Supr) quita la línea elegida. Las flechas **Deshacer** (Ctrl+Z) y **Rehacer** (Ctrl+Y)
   permiten volver sobre sus acciones. **Todas**, **A censurar** y **Rechazadas** filtran la
   lista sin cambiar nada en la censura. **Rechazar todo** desmarca todos los resultados
   encontrados automáticamente, **Restaurar todo** los vuelve a marcar; lo que usted haya trazado
   a mano no cambia.
4. **Tras una detección por IA, la revisión es obligatoria**: relea la lista, añada lo que falte y
   haga clic en **Confirmar la revisión**. La exportación permanece bloqueada mientras no se haga,
   y cualquier cambio en la lista exige una nueva confirmación.
5. **Exportar**: haga clic en **Exportar la copia censurada…** y elija dónde guardarla. El nombre
   propuesto es el del original seguido de «-censurado». Persienne vuelve a leer la copia antes de
   conservarla; si queda contenido bajo un recuadro negro, no se escribe ninguna copia.
6. **Comprobar**: abra la copia y reléala entera antes de difundirla.

Bajo la página, una barra flotante permite cambiar de página y de tamaño de visualización. A la
izquierda, las miniaturas llevan a cada página y muestran en negro lo que se censurará.

Persienne no guarda su trabajo en curso: la lista de zonas se pierde al cerrar. Si quedan zonas
sin exportar, le pregunta antes (**Descartar las zonas** o **Volver al documento**).

### Los ajustes

Arriba a la derecha, el botón redondo **Ajustes** abre la pantalla de ajustes. **Cerrar** le
devuelve a su documento, tal como lo dejó.

- **Tema**: **Claro** u **Oscuro**, y seis juegos de colores (**Azul persiana**, el inicial,
  **Olivo**, **Glicina**, **Rojo vasco**, **Pizarra** y **Alto contraste**). Su elección se
  recuerda en el siguiente inicio. Las páginas del documento siguen siendo blancas.
- **Idioma**: **English**, **Français**, **Deutsch**, **Nederlands** o **Español**. Al
  principio, Persienne usa el idioma del ordenador. **El nuevo idioma se aplicará la próxima vez
  que inicie Persienne.**
- **IA local**: la pantalla indica si el modelo de IA está instalado. **Desinstalar la IA
  local** elimina sus archivos (476 MB) tras una confirmación (**Desinstalar** o
  **Conservar**). El resto de Persienne no cambia, y la siguiente detección ofrecerá descargar de
  nuevo el modelo.
- **Versión instalada**: el número de su Persienne.
- **Actualizaciones**: véase a continuación.

**Buscar una versión nueva.** La comprobación al iniciar está desactivada mientras usted no la
acepte. Desde el primer inicio, una franja la propone: **Aceptar** o **Rechazar**. Vuelve en cada inicio hasta que usted responda.
Puede cambiar de opinión con el interruptor **Comprobar al iniciar**. El botón **Buscar
actualizaciones** funciona aunque esta comprobación esté desactivada. Persienne pregunta entonces
a GitHub cuál es la última versión, sin enviar documentos ni identificadores. Cuando la
comprobación al iniciar encuentra una versión más reciente, una franja la anuncia, con el botón
**Ver la actualización**. Sin Internet, Persienne se inicia como siempre, sin mensaje de error.

**Instalar la versión nueva.** Haga clic en **Descargar e instalar** (el botón indica el tamaño
del archivo). No se descarga nada antes de ese clic. Lo que sigue depende de su instalación:

- **Windows, con el instalador**: el instalador se abre y Persienne se cierra. Siga sus pasos y
  vuelva a abrir Persienne desde el menú Inicio. Si quedan zonas sin exportar, Persienne pregunta
  primero si hay que descartarlas.
- **Windows, con el zip**: lo mismo, pero el instalador instala Persienne en este ordenador. La
  carpeta descomprimida se conserva: bórrela usted mismo.
- **AppImage**: el archivo se sustituye. Cierre Persienne y vuelva a abrirlo.
- **.deb y .rpm**: el sistema le pide su contraseña. Después cierre Persienne y vuelva a abrirlo.
- **Microsoft Store**: las actualizaciones llegan a través de la Store; Persienne no busca ni
  instala nada por sí mismo.

Si Persienne no puede ofrecer un archivo adecuado a su instalación, aparece en su lugar el botón
**Abrir la página de versiones**.

## Los límites que conviene conocer

- **La IA puede olvidar nombres o direcciones**, y proponer otros por error. No busca nada más (ni
  fechas de nacimiento ni números de expediente, por ejemplo).
- **La localización de datos sensibles solo reconoce la lista anterior**, por la forma de los
  números, sobre todo franceses. Se le pueden escapar algunos.
- **Las imágenes y las páginas escaneadas no se analizan**: ni la búsqueda, ni la localización, ni
  la IA ven nada en ellas si no hay texto. Censúrelas con la herramienta **Rectángulo**.
- **Solo se censura lo que está marcado.** Un nombre marcado en un sitio puede quedar en otro:
  búsquelo con **Buscar**.
- **El nombre del archivo no se censura.** Si contiene un nombre o un número, cámbielo al
  exportar.
- Persienne elimina de la copia la información oculta (autor y demás propiedades del documento,
  comentarios, archivos adjuntos). En cambio, **las capas ocultas, los enlaces, los marcadores y
  los scripts del PDF pueden permanecer**, con su contenido. En un documento sensible,
  compruébelos en su lector de PDF.
- En la copia, los campos de formulario ya no se pueden modificar, y una firma electrónica ya no
  es válida.

## En caso de problema

- **«El motor de IA (ONNX Runtime) no se puede cargar en este sistema»**: puede que falte un
  componente de Windows. Puede intentar instalar el «Microsoft Visual C++ Redistributable» que
  corresponde a la versión de Persienne instalada y volver a iniciar Persienne: versión x64
  <https://aka.ms/vs/17/release/vc_redist.x64.exe>, versión ARM64
  <https://aka.ms/vs/17/release/vc_redist.arm64.exe>. El mensaje mostrado da el enlace correcto.
- **«No se ha podido instalar el modelo en …»**: compruebe su conexión a Internet y el espacio
  libre en el disco, y haga clic de nuevo en **Detectar nombres y direcciones**.
- **«El modelo de IA de … no se puede cargar»**: elimine la carpeta indicada en el mensaje y haga
  clic de nuevo en **Detectar nombres y direcciones**: Persienne propondrá descargarlo otra vez.
- **«Una imagen pequeña … solo está cubierta en parte»**: amplíe el rectángulo para cubrir toda la
  imagen.

## La línea de órdenes

Persienne también existe en línea de órdenes, para las personas acostumbradas al terminal
(proyecto `src/Persienne`, ayuda con `persienne --help`). **No está ni en los zip, ni en los
instaladores, ni en los paquetes de Linux**: hay que compilarla a partir del código fuente. La
orden `persienne` que instalan el .deb y el .rpm abre la aplicación gráfica.

## Publicar una nueva versión

Los archivos para descargar los fabrica GitHub, bajo demanda. **Es necesario al menos una vez para
que exista la primera versión.**

1. En la página de GitHub del repositorio, abra la pestaña **Actions**.
2. En la lista de la izquierda, elija **Publication**.
3. Haga clic en **Run workflow**, indique un número de versión nunca usado (por ejemplo `1.0.0`)
   y confirme con el botón **Run workflow**.
4. Cuando termine la ejecución (marca verde), la versión aparece en la página de versiones, con
   sus diez archivos:
   - **Persienne-windows-x64-setup.exe** y **Persienne-windows-x64.zip**;
   - **Persienne-windows-arm64-setup.exe** y **Persienne-windows-arm64.zip**;
   - **Persienne-linux-x64.deb**, **Persienne-linux-x64.rpm** y **Persienne-linux-x64.AppImage**;
   - **Persienne-linux-arm64.deb**, **Persienne-linux-arm64.rpm** y
     **Persienne-linux-arm64.AppImage**.

Antes de publicar, GitHub instala y arranca los instaladores de Windows y los paquetes de Linux
(Debian 12, Ubuntu 26.04, Fedora 45, y la AppImage en Ubuntu 24.04), estos últimos en x64 en una
máquina x64 y en arm64 en una máquina ARM64. Si una prueba falla, no se publica nada.

La misma ejecución fabrica el paquete de Microsoft Store, **store-windows**, que no aparece en la
página de versiones: se descarga al final de la página de la ejecución y después se envía a mano a
la tienda. Se prueba aparte (**essai-store**). **Su fallo no bloquea la versión de GitHub**:
compruebe esa prueba antes de cualquier envío.

## Confidencialidad

Persienne trata sus documentos en su ordenador. El detalle está en la
[política de privacidad](CONFIDENTIALITE.es.md).

## Licencia

Persienne se distribuye bajo la licencia [GNU AGPL, versión 3](LICENSE).
