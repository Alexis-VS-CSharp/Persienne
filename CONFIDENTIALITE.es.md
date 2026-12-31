[English](CONFIDENTIALITE.md) | [Français](CONFIDENTIALITE.fr.md) | [Deutsch](CONFIDENTIALITE.de.md) | [Nederlands](CONFIDENTIALITE.nl.md) | Español

# Política de privacidad de Persienne

Última actualización: 31 de diciembre de 2026.

Esta política la publica el editor de Persienne (cuenta de GitHub
[Alexis-VS-CSharp](https://github.com/Alexis-VS-CSharp)). Se aplica a la aplicación Persienne,
sea cual sea la forma de instalarla, y a su línea de comandos.

## En resumen

- Sus documentos se tratan en su ordenador. Persienne no los envía a ninguna parte.
- Persienne no tiene cuenta de usuario, telemetría, estadísticas de uso ni publicidad.
- El editor de Persienne no recibe ningún dato de la aplicación.

## Sus documentos

Un PDF puede contener información personal (nombres, direcciones, números). Persienne la lee en su
ordenador para proponerle lo que hay que censurar, también con su modelo de IA, y después escribe
la copia censurada donde usted elija. Su archivo original no se modifica.

La aplicación no guarda historial ni copia de sus documentos. La línea de comandos puede, si usted
lo pide, escribir un archivo con los pasajes detectados: contiene esos pasajes en texto legible.
Permanece en su ordenador, y le corresponde a usted eliminarlo.

## El único acceso a Internet: el modelo de IA

Para encontrar los nombres y las direcciones, Persienne necesita un modelo de IA (unos 476 MB).
Solo se descarga si usted lo pide: en la aplicación, después de hacer clic en **Descargar**; en la
línea de comandos, con el comando de instalación del modelo. Procede del sitio
[huggingface.co](https://huggingface.co) y de los servidores a los que ese sitio redirige.

Como en cualquier descarga, esos servidores ven entonces su **dirección IP** y los datos técnicos
de la conexión. Persienne no les envía ningún documento ni fragmento de documento. El tratamiento
de esta información por parte de Hugging Face se describe en su
[política de privacidad](https://huggingface.co/privacy).

Una vez descargado el modelo, Persienne funciona sin conexión.

## Qué se guarda en su ordenador

En una carpeta `Persienne` de sus datos de aplicación:

- el modelo de IA, si lo ha descargado;
- el tema de colores que haya elegido.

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
