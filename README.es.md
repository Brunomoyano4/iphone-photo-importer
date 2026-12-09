<p align="center">
  <img src="docs/icon.png" width="96" alt="">
</p>

<h1 align="center">iPhone Photo Importer</h1>

<p align="center">
  <b>Pasa fotos y videos de tu iPhone (o Android) a una PC con Windows. Míralas, elige las que quieras y listo.</b><br>
  <a href="README.md">Read in English</a>
</p>

![iPhone Photo Importer en español](docs/screenshot-es.png)

Sacar las fotos de un iPhone en Windows es un dolor de cabeza: el Explorador no muestra todas las carpetas y la app Fotos tarda muchísimo en cargar. **iPhone Photo Importer** es una app pequeña y gratis que muestra todo lo que hay en tu iPhone como miniaturas, agrupado por mes, y copia solo lo que tú eliges.

## Qué hace

- **Ves todo**: cada foto y video como miniatura, agrupado por mes (lo más nuevo primero), con la lista de meses al costado para saltar rápido.
- **Eliges lo que quieres**: clic, Shift+clic para un rango, o "Seleccionar los nuevos" para un mes entero. Doble clic para verla en grande antes de decidir. Atajos: **Ctrl+A** selecciona todo lo nuevo, **Esc** quita la selección y **F5** vuelve a leer el iPhone.
- **Solo copia lo nuevo**: recuerda lo que ya pasaste y lo marca con "✓ En la PC".
- **También con Android**: conéctalo, desbloquéalo y elige *Transferencia de archivos* en la notificación USB. Lee las fotos y videos de `DCIM` (cámara, capturas de pantalla…) y `Pictures`, del almacenamiento interno y de la tarjeta SD, y los agrupa por mes según la fecha de cada foto.
- **Una carpeta por teléfono, ordenada por mes**: `Imágenes\iPhone\iPhone de Bruno\2026-11\IMG_1234.HEIC`, con la fecha en que se tomó cada foto. La primera vez que conectas un teléfono te pide el nombre de su carpeta. Cada teléfono se reconoce por su número de serie: dos teléfonos con el mismo nombre (o con fotos que se llaman igual) no se mezclan. Si ya habías importado con una versión anterior (sin carpeta por teléfono), la app te ofrece pasar esas fotos a la carpeta del teléfono para no copiarlas de nuevo.
- **Las Live Photos se ven una sola vez**, y su video corto se copia junto a la foto (opcional).
- **Segura**: comprueba que cada archivo llegue completo, no borra ni cambia nada en tu iPhone salvo que se lo pidas y nada sale de tu PC.
- **Liberar espacio (opcional)**: "Borrar del iPhone lo que ya está en la PC…" borra del iPhone solo los archivos que están en la carpeta de destino con el mismo nombre y tamaño (se vuelve a revisar justo antes de cada uno). Una Live Photo se borra solo si su video corto también está en la PC. Siempre pregunta antes; si usas Fotos de iCloud, también se borran de iCloud y de tus otros dispositivos.
- **Si el iPhone se bloquea**, la copia se pausa y sigue sola cuando lo desbloqueas. Si un archivo falla con el iPhone desbloqueado, sigue con el resto y al final te muestra la lista de los que fallaron (quedan seleccionados para reintentar).
- **Pensada para copias largas**: la PC no se suspende mientras copia, el avance se ve en la barra de tareas y el botón parpadea al terminar.
- **Te avisa cuando el iPhone esconde sus fotos más nuevas** y te explica cómo arreglarlo.
- **En español e inglés.**
- **Liviana**: un solo archivo de ~100 KB, sin instalador, sin internet, sin cuenta de Apple.

## Descarga

1. Entra a [**Releases**](https://github.com/Brunomoyano4/iphone-photo-importer/releases/latest) y descarga `iPhonePhotoImporter.exe`.
2. Ábrelo. Puede que Windows SmartScreen muestre un aviso porque la app no está firmada digitalmente: toca **Más información → Ejecutar de todas formas**. (O [compílala tú mismo](#compilarla-tú-mismo).)

Necesita Windows 10 u 11 (usa .NET Framework 4.8, que ya viene con Windows).

## Cómo se usa

1. Conecta tu iPhone con el cable USB y desbloquéalo. Toca **Confiar** si te lo pregunta.
2. Abre la app. Los meses empiezan a aparecer enseguida; la primera lectura después de conectarlo puede tardar unos minutos si tienes muchas fotos.
3. Toca las fotos y videos que quieras y luego **Copiar a la PC**.

**Con Android:** conéctalo, desbloquéalo y en la notificación USB elige **Transferencia de archivos** (en algunos teléfonos, *MTP* o *Transferir archivos*). Con el modo "Solo carga" la PC no ve las fotos.

> **Consejo:** para copias grandes, pon el bloqueo automático en *Nunca* (Ajustes → Pantalla y brillo) para que el iPhone no se bloquee a mitad de la copia. Si se bloquea, la app espera y sigue cuando lo desbloqueas.

## Problemas comunes

**No aparece el iPhone.** Desbloquéalo y toca *Confiar*. Si tampoco aparece en *Este equipo* en el Explorador, instala **Apple Devices** (o iTunes) desde la Microsoft Store para tener el controlador USB de Apple.

**No aparece el Android.** Desbloquéalo y, en la notificación USB, elige *Transferencia de archivos*. Si no ves la notificación, desconecta y vuelve a conectar el cable. Algunos cables solo cargan: prueba con otro.

**Faltan mis fotos más nuevas** (iPhone). A veces el iPhone se queda con una lista vieja de lo que comparte por el cable. La app muestra un aviso cuando parece que pasa esto. Se arregla en el iPhone:

1. Reinicia el iPhone, vuelve a conectarlo y toca **Volver a leer**.
2. Si no basta: *Ajustes → General → Transferir o restablecer iPhone → Restablecer → Restablecer localización y privacidad*. No borra fotos ni datos; las apps te volverán a pedir permisos y tendrás que tocar *Confiar* otra vez.

**Fotos de iCloud con "Optimizar almacenamiento".** Los originales que solo están en iCloud no están en el teléfono, así que no se pueden copiar por el cable. Descárgalos desde [icloud.com/photos](https://www.icloud.com/photos) o con iCloud para Windows.

**No puedo abrir las fotos .HEIC o los videos del iPhone.** Instala las *Extensiones de imagen HEIF* (gratis) desde la Microsoft Store (algunos videos también necesitan las *Extensiones de video HEVC*). O configura el iPhone en *Ajustes → Fotos → Transferir a Mac o PC → Automático* para recibir JPG (copia más lento).

## Compilarla tú mismo

No necesitas Visual Studio: ejecuta **`build.bat`**. Usa el compilador de C# que ya viene con Windows y crea `iPhonePhotoImporter.exe`.

Cómo funciona: habla con el teléfono a través del Shell de Windows (`IShellItem`, `IShellItemImageFactory`, `IFileOperation`) por la conexión de dispositivos portátiles (la misma para iPhone y Android), el mismo camino que usa el Explorador, pero leyendo solo lo necesario. Qué carpeta es de qué teléfono queda anotado en `.dispositivos.txt` (oculto) dentro de la carpeta de destino.

`iPhonePhotoImporter.exe --demo` abre la app con fotos de ejemplo (así se hicieron las capturas).

## Licencia

[MIT](LICENSE) © Andros Blandon

Sin relación con Apple. iPhone es una marca registrada de Apple Inc.

Si te ahorró un dolor de cabeza, una ⭐ ayuda a que más gente la encuentre.
