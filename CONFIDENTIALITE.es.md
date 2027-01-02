[English](CONFIDENTIALITE.md) | [Français](CONFIDENTIALITE.fr.md) | [Deutsch](CONFIDENTIALITE.de.md) | [Nederlands](CONFIDENTIALITE.nl.md) | Español

# Política de privacidad de Persienne

Última actualización: 2 de enero de 2027.

Esta política la publica el editor de Persienne (cuenta de GitHub
[Alexis-VS-CSharp](https://github.com/Alexis-VS-CSharp)). Se aplica a la aplicación Persienne,
sea cual sea la forma de instalarla, y a su línea de comandos.

## En resumen

- Sus documentos se tratan en su ordenador. Persienne no los envía a ninguna parte.
- La aplicación solo usa Internet para dos cosas: descargar su modelo de IA, y buscar y descargar
  una actualización en GitHub. Lo segundo no ocurre al iniciar mientras usted no lo acepte.
- Persienne no tiene cuenta de usuario, telemetría, estadísticas de uso ni publicidad.
- El editor de Persienne no recibe ningún dato de la aplicación.

## Sus documentos

Un PDF puede contener información personal (nombres, direcciones, números). Persienne la lee en su
ordenador para proponerle lo que hay que censurar, también con su modelo de IA, y después escribe
la copia censurada donde usted elija. Su archivo original no se modifica.

La aplicación no guarda historial ni copia de sus documentos. La línea de comandos puede, si usted
lo pide, escribir un archivo con los pasajes detectados: contiene esos pasajes en texto legible.
Permanece en su ordenador, y le corresponde a usted eliminarlo.

## Los dos accesos a Internet

### El modelo de IA

Para encontrar los nombres y las direcciones, Persienne necesita un modelo de IA (unos 476 MB).
Solo se descarga si usted lo pide: en la aplicación, después de hacer clic en **Descargar**; en la
línea de comandos, con el comando de instalación del modelo. Procede del sitio
[huggingface.co](https://huggingface.co) y de los servidores a los que ese sitio redirige.

Como en cualquier descarga, esos servidores ven entonces su **dirección IP** y los datos técnicos
de la conexión. Persienne no les envía ningún documento ni fragmento de documento. El tratamiento
de esta información por parte de Hugging Face se describe en su
[política de privacidad](https://huggingface.co/privacy).

### Las actualizaciones

La aplicación puede preguntar a GitHub si existe una versión más reciente de Persienne. La línea de
comandos nunca lo hace.

- **Al iniciar**, solo si usted lo acepta. Hasta entonces la comprobación está desactivada:
  Persienne se lo pregunta una vez, y puede cambiar su respuesta en cualquier momento en
  **Ajustes**, con **Comprobar al iniciar**.
- **A petición**, con el botón **Buscar actualizaciones** de Ajustes. También consulta a GitHub,
  aunque la comprobación al iniciar esté desactivada.
- **Descarga**: una versión nueva solo se descarga después de hacer clic en **Descargar e
  instalar**, desde la dirección que indica su publicación en GitHub (GitHub redirige a sus
  servidores de archivos).

GitHub ve entonces su **dirección IP** y los datos de la conexión, entre ellos el nombre de la
aplicación, Persienne. No se envía ningún documento, ningún fragmento de documento ni ningún
identificador. El tratamiento de esta información por parte de GitHub se describe en su
[declaración de privacidad](https://docs.github.com/en/site-policy/privacy-policies/github-general-privacy-statement).
El botón **Abrir la página de versiones**, cuando aparece, abre
GitHub en su navegador.

La versión de Microsoft Store no hace esta búsqueda ni descarga ninguna actualización: de ello se
encarga la Store.

Aparte de estos dos accesos, la aplicación funciona sin conexión.

## Qué se guarda en su ordenador

En una carpeta `Persienne` de sus datos de aplicación:

- el modelo de IA, si lo ha descargado. Puede desinstalarlo en Ajustes, en **IA local**, con
  **Desinstalar**;
- el tema de colores que haya elegido;
- el idioma que haya elegido en Ajustes;
- su decisión sobre la comprobación de actualizaciones al iniciar;
- el archivo de actualización descargado, en la subcarpeta `telechargements`. En Linux se elimina
  una vez instalada la actualización; en Windows, o si la instalación no se completa, permanece
  allí.

Puede eliminar esta carpeta en cualquier momento. El [README](README.es.md) explica dónde
encontrarla.

## Lo que no depende de Persienne

Microsoft Store, Windows y GitHub pueden recopilar su propia información (por ejemplo, durante una
descarga, una instalación o un fallo), según sus normas y los ajustes de usted. Persienne no les
transmite sus documentos.

## Sus derechos y contacto

Como el editor no posee ningún dato procedente de la aplicación, no tiene nada que consultar,
corregir ni borrar por su parte. Para cualquier pregunta, abra un mensaje en la página de
[Issues del repositorio](https://github.com/Alexis-VS-CSharp/Persienne/issues). Esta página es
pública: no adjunte ningún documento ni escriba en ella información personal.

Si el funcionamiento de Persienne cambia, esta página y su fecha se actualizarán.
