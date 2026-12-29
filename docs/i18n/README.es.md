<img align="right" src="../../assets/branding/quicktext-256.png" width="64" alt="QuickText">

# QuickText

<em>un gestor de fragmentos y expansor de texto en la bandeja de Windows.</em>

[⬇ Descargar la última versión (Releases)](https://github.com/rockbenben/QuickText/releases/latest) · Windows · x64 instalador · x64/ARM64 Portable

<details>
<summary>Idiomas</summary>

[English](../../README.md) · [简体中文](../../README.zh.md) · [繁體中文](README.zh-Hant.md) · [日本語](README.ja.md) · [한국어](README.ko.md) · **Español** · [Português](README.pt.md) · [Français](README.fr.md) · [Deutsch](README.de.md) · [Italiano](README.it.md) · [Русский](README.ru.md) · [Tiếng Việt](README.vi.md) · [ไทย](README.th.md) · [Bahasa Indonesia](README.id.md) · [हिन्दी](README.hi.md) · [বাংলা](README.bn.md) · [العربية](README.ar.md) · [Türkçe](README.tr.md)

</details>

![Invoca el panel sobre cualquier ventana, escribe unas letras y el fragmento aparece en el cursor](../images/quicktext-demo.webp)

**Deja de escribir lo mismo dos veces.** QuickText vive en la bandeja de Windows: guarda una vez el texto al que recurres una y otra vez —correo, direcciones, firmas, plantillas, respuestas predefinidas, imágenes— y luego, en **cualquier campo de texto**, escribe unas pocas teclas o una abreviatura y aparece justo en el cursor. Varias líneas, caracteres especiales y emoji preservados carácter por carácter.

- WPF / .NET 10, exe portátil de un solo archivo, **sin cuenta, sin conexión por defecto**: solo la comprobación de actualizaciones opcional contacta con GitHub.
- Los datos son **JSON local** en tu propia carpeta: ponlos en Dropbox / OneDrive / un NAS para sincronizarlos.
- Temas oscuro y claro (o seguir a Windows), **18 idiomas de interfaz** (con reflejo de derecha a izquierda para el árabe), los ajustes se aplican al instante.

## Míralo en 30 segundos

En **cualquier lugar donde puedas escribir**: por ejemplo, necesitas tu correo en un cuadro de chat:

1. **Invoca** — pulsa `Ctrl+Shift+8`; el panel aparece sobre la ventana activa. Suelta las teclas y vuelve a pulsar el atajo para ocultar el panel.
2. **Busca** — escribe unas pocas letras; las coincidencias se resaltan. Busca por nombre, pinyin (completo + iniciales), abreviatura y cuerpo. Cuando solo coincide el cuerpo, la fila del resultado muestra la línea que coincidió.
3. **Enter** — el correo se pega **justo donde estaba tu cursor**. Listo.

- No escribas nada para navegar por categoría, con `Recientes` / `Favoritos` fijados arriba; los que más usas **suben solos** de forma automática. Una categoría vacía muestra el mensaje de estado vacío y el botón «Añadir un fragmento», que coloca el nuevo fragmento en ella; las pistas de fila del pie desaparecen.
- `↑↓` mover · `←→` cambiar de categoría · `Alt+1–9` selección rápida · doble clic en un fragmento para enviarlo · `Esc` para cerrar.
- Pulsa `Ctrl+F` para seleccionar la consulta y `Alt+↓` para abrir las categorías. Solo se busca en la categoría elegida, aunque su nombre tenga espacios. Si no hay resultados, busca lo mismo en todas o pulsa `Enter` para crear un fragmento en la categoría elegida.
- Al explorar categorías, pulsa `Ctrl+1` para ver los 9 fragmentos más usados o `Ctrl+2` para ver todos los favoritos. Haz clic en la estrella junto al fragmento o pulsa `Ctrl+D` para añadirlo a favoritos o quitarlo.
- Las coincidencias en el texto muestran el término en contexto. Amplía la vista previa con `Ctrl+Space`, recorre textos largos con `Page Up` / `Page Down` o abre la imagen completa desde la barra de vista previa.
- Cada fila indica si se copiará, se pegará o se pegará y pulsará Intro. El pie muestra la acción seleccionada. Sin destino solo se copia. El panel fijado muestra brevemente el resultado.
- Durante la composición, el IME gestiona la tecla `Enter`. Una vez confirmado el texto, pulsa `Enter` para enviar el resultado seleccionado.

## Descargar

[↓ QuickText](https://github.com/rockbenben/QuickText/releases/latest) · Windows x64 / ARM64

| Paquete | Entorno |
| --- | --- |
| `QuickText-<tag>-setup.exe` — Instalador (x64) | incluido |
| `QuickText-<tag>-win-x64.zip` — Portátil | incluido |
| `QuickText-<tag>-win-arm64.zip` — Portátil | incluido |
| `QuickText-<tag>-win-x64-needs-dotnet10.zip` — Compacto | [.NET 10 Desktop Runtime](https://dotnet.microsoft.com/download/dotnet/10.0) (x64) |
| `QuickText-<tag>-win-arm64-needs-dotnet10.zip` — Compacto | [.NET 10 Desktop Runtime](https://dotnet.microsoft.com/download/dotnet/10.0) (ARM64) |

Las instalaciones nuevas se hacen para el usuario actual de forma predeterminada. Al actualizar se conserva la instalación para el usuario actual o para todos los usuarios. [Cómo eliminar la copia antigua si están instaladas las versiones 1.5.0 y 1.5.1 (en inglés)](../duplicate-install.md#english)

La desinstalación conserva tus datos y elimina las entradas de inicio de QuickText que apuntan a esta copia. Quizá tengas que eliminar manualmente las entradas de los perfiles de usuarios que hayan cerrado sesión.

`SHA256SUMS.txt` · `certutil -hashfile <file> SHA256` · `gh attestation verify <file> -R rockbenben/QuickText`

El ejecutable no está firmado con código, por lo que Windows SmartScreen avisará en la primera ejecución: haz clic en **Más información → Ejecutar de todas formas**.


## Dónde lo usarías

Allí donde **escribes lo mismo una y otra vez en Windows**. Vive en la bandeja y funciona en todos los campos de texto (ventanas de chat, formularios del navegador, editores, clientes de correo, sin atarse a una sola aplicación). Es un **gestor de fragmentos y expansor de texto en uno**, con búsqueda por pinyin, plantillas con variables e imágenes.

| Quién                                | Qué guardan                                                                                                                       |
| ------------------------------------ | --------------------------------------------------------------------------------------------------------------------------------- |
| **Soporte / comercio electrónico**   | Respuestas predefinidas, respuestas estándar, textos promocionales, códigos QR o fotos de productos                               |
| **Ventas / negocios**                | Plantillas de correo, saludos de apertura, presupuestos, despedidas                                                               |
| **Desarrolladores / operaciones**    | Comandos, configuración, JSON, código base (`{...}` se emite literalmente, nunca se interpreta)                                   |
| **Oficina / rellenar formularios**   | Correo, dirección, teléfono, números de identificación, plantillas de actas de reunión (te preguntan y recuerdan el último valor) |
| **RR. HH. / administración / legal** | Avisos de incorporación, notificaciones estándar, avisos legales: local, sin conexión, apto para contenido sensible               |

> **Antes de guardar algo sensible.** Los fragmentos se guardan como **JSON en texto plano**, sin cifrar y a propósito: así puedes leerlos, compararlos y editarlos tú mismo. Para plantillas y textos estándar en un equipo que solo usas tú, está bien. También significa que un número de identidad o una contraseña guardados ahí son legibles por cualquier cosa que pueda leer el archivo, incluido cualquier otro programa que se ejecute con tu cuenta y el proveedor de sincronización si pones la carpeta en Dropbox / OneDrive. Para secretos de verdad usa un gestor de contraseñas y deja QuickText para el texto que no te importaría tener a la vista.

## Tres formas de acceder: elige la que te venga bien

La misma biblioteca, tres maneras de sacar de ella; combínalas libremente:

| Forma                          | Cómo se activa                                                       | Ideal para                                                         |
| ------------------------------ | -------------------------------------------------------------------- | ------------------------------------------------------------------ |
| 🔍 **Búsqueda en el panel**    | `Ctrl+Shift+8` → escribe → Enter                                     | Muchos fragmentos, uso ocasional, elegir navegando                 |
| ⌨️ **Abreviatura en línea**    | Escribe `;sig` y luego Espacio / Tab / Enter                         | Frases fijas de alta frecuencia, sin necesidad del panel           |
| 🧩 **Plantilla con variables** | Saca un fragmento con `{variables}` por cualquiera de las anteriores | Correo / formularios: una plantilla, unas pocas palabras cambiadas |

- **Imágenes también**: añádelas desde el portapapeles o un archivo, se pegan como imagen al enviar; las imágenes pueden tener abreviaturas, así que escribe la abreviatura y obtén la imagen (códigos QR, firmas con logo).
- **Salida por fragmento**: las frases de chat se envían solas tras pegar, los fragmentos de código nunca lo hacen; no se interfieren.

Todos los detalles sobre abreviaturas y variables están en **En detalle**, más abajo: las secciones **Marcadores de posición** y **Abreviaturas**.

---

**En detalle**

## Funciona nada más instalar

Haz doble clic en **`QuickText.exe`**; vive en la **bandeja del sistema** (sin botón en la barra de tareas). En el **primer arranque**:

- coloca una pequeña **biblioteca de ejemplo** (dos categorías; los textos iniciales están en inglés, japonés o chino, y los demás idiomas de interfaz usan inglés) para que puedas probarla de inmediato;
- muestra un globo con la tecla de invocación, por defecto **`Ctrl+Shift+8`**.

- Los iconos de la esquina superior derecha del panel: **＋ Nuevo** · **Gestor** (abre el editor) · **Ajustes** · **📌 Fijar** (mantén el panel abierto tras un envío, para lanzar varios seguidos). Salta directamente al Gestor / Ajustes sin volver a la bandeja.
- Pulsa `Ctrl+P` para fijar o desfijar el panel. Si está fijo, al usar un fragmento se conservan los resultados y se selecciona el texto de búsqueda. Puedes elegir otro resultado o escribir una consulta nueva. `F1` muestra u oculta los atajos disponibles.

## Añadir / editar tu texto

En la papelera, `Ctrl+F` busca por nombre, texto, abreviatura o categoría original. Selecciona para ver el texto o la imagen. Usa `Ctrl` o `Shift` para restaurar varios elementos en sus categorías originales. Al filtrar se oculta el botón de vaciar. `Esc` borra la búsqueda.

> Reemplazar o quitar imágenes también requiere guardar. Las imágenes antiguas se eliminan tras guardar correctamente; descartar conserva la original.

![Gestor: categorías y fragmentos a la izquierda, editor a la derecha](../images/quicktext-manager.webp)

> Si falla el guardado, el administrador conserva el borrador y permanece en el fragmento actual. La búsqueda utiliza el último contenido guardado correctamente. Vuelve a intentarlo cuando se pueda escribir en el archivo. Al deshacer una eliminación, primero se guarda el fragmento y después se elimina su copia de la papelera. Si falla, vuelve a pulsar Ctrl+Z cuando se pueda escribir en el archivo.

- **Bandeja → Abrir Gestor** — el editor completo: categorías y fragmentos a la izquierda, editor a la derecha. Añade/renombra/elimina categorías (con una **etiqueta de color**: 6 colores o ninguno), edita fragmentos (nombre, abreviatura, cuerpo, imagen). Arrastra para reordenar o mover entre categorías; `Ctrl+Z` deshace un borrado. Al renombrar, la categoría conserva su posición. Usa ↑ / ↓ para ordenar categorías o fragmentos individuales. Selecciona varios con Ctrl o Mayús y elige o crea una categoría en el menú de traslado.
- **Bandeja → Nuevo desde el portapapeles** — crea un fragmento nuevo a partir del portapapeles actual y ábrelo en el Gestor para completarlo (pulsa **Guardar** para escribirlo en disco; al cerrar el Gestor te preguntará si guardar o descartar).
- **Crear en el panel** — escribe el texto en el cuadro de búsqueda y pulsa `Ctrl+N` para guardarlo como un fragmento nuevo (ese texto pasa a ser el cuerpo; `@categoría …` lo archiva en esa categoría, aunque esté vacía) y saltar al Gestor a completarlo (`Ctrl+E` edita el seleccionado).

> **Texto largo / código**: el botón `⤢` sobre el cuerpo lo abre en un editor casi a pantalla completa (o pulsa `Ctrl+Shift+Enter` en el cuerpo); `Esc` o «Listo» finaliza la edición; si cambiaste algo, primero se pregunta si guardar o descartar. Con «Activar marcadores {variable}» marcado, los tokens se **colorean según su tipo** —variables en cian, tokens automáticos como `{date}` en ámbar, `{snippet:x}` en morado, `{cursor}` en cian discontinuo— mientras que un nombre de fragmento mal escrito, un formato de fecha inválido o una llave sin cerrar recibe un **subrayado ondulado rojo** que, al pasar el cursor por encima, muestra el motivo. Todo eso se pega **tal cual** al enviar, algo que antes solo se descubría después de pegar lo que no tocaba. Pasar el cursor sobre un token de fecha también muestra una vista previa de su valor resuelto. Para código, deja la casilla sin marcar: el resaltado queda entonces completamente desactivado, así que un cuerpo lleno de `{}` se mantiene tranquilo, y la barra de estado solo indica cuántos tokens se emitirán tal cual. También incluye: **Enter conserva la sangría** y **`Tab` sangra toda una selección de varias líneas**.
>
> Busca con `Ctrl+Shift+F` en el texto del gestor o `Ctrl+F` en el editor ampliado. `Enter` y `Shift+Enter` recorren los resultados. `Esc` cierra primero la búsqueda. Con las variables activadas, la barra inferior permite insertar marcadores o saltar al siguiente.
>
> Suelta una imagen en el editor o usa un archivo o el portapapeles para añadirla o reemplazarla. Haz clic para ajustarla a la ventana o verla al 100 %. Al quitarla se conserva el texto.
>
> La ventana ampliada **siempre muestra números de línea**, y su pie ofrece un selector de **formato de código** —JSON, YAML, XML, HTML, Markdown, SQL, Python, JavaScript/TypeScript, C#, Java, PowerShell, Shell e INI, 13 en total— que resalta la sintaxis del cuerpo y se recuerda por fragmento. **El texto guardado permanece plano y lo que se pega no cambia.** El resaltado de marcadores pinta el fondo mientras que el resaltado de sintaxis colorea los caracteres, así que nunca chocan entre sí: un cuerpo JSON con `{variables}` dentro muestra a la vez su estructura y sus variables.

## Marcadores de posición (una plantilla, muchas situaciones) · opcional por fragmento

El diálogo comienza en el primer campo vacío. `Tab` cambia de campo y «Siguiente vacío» salta los completados. El último valor tiene prioridad. La flecha o `Ctrl+D` restaura el valor predeterminado. Puedes escribir en las listas y dejar campos vacíos.

Pulsa `Ctrl+K` para buscar categorías en el gestor. Elige con ↑ / ↓, cambia con `Enter` y limpia con `Esc`. La búsqueda conserva el borrador y la selección. **Mover aquí** mueve los fragmentos seleccionados a ese resultado. Usa **…** o el botón derecho para cambiar el nombre, el color o el orden de la categoría o eliminarla.

En el gestor, pulsa `Ctrl+3` para buscar por nombre, abreviatura, contenido o categoría en todas las categorías. Puedes aplicar filtros avanzados. Haz clic en un resultado o pulsa `Enter` para abrirlo en su categoría. Los botones de la fila permiten marcar como favorito o mover solo ese fragmento. `Ctrl+3` recupera la última búsqueda.

En todas las categorías, agrupa por categoría para seguir el orden de la biblioteca. Seleccionar todo junto al encabezado marca solo los resultados del grupo. Pulsa el número de usos o la fecha de modificación para ver primero los fragmentos más usados o recién editados. Vuelve a pulsar para invertir el orden. Desactiva la agrupación para ordenar todos los resultados sin cambiar el orden guardado.

Pulsa el encabezado para contraer o expandir un grupo o usa el botón superior para todos. Al contraer se desmarcan sus resultados. Seleccionar todo solo incluye grupos abiertos. Pulsa `Ctrl+G`, escribe parte del nombre de la categoría y elige con ↑ / ↓. `Enter` abre el grupo y salta al primer resultado. `Esc` vuelve sin cambiar la búsqueda ni el orden.

Haz clic derecho en un resultado para ver, editar, localizar, marcar como favorito o mover solo ese fragmento, aunque haya varios seleccionados. El lápiz bajo la estrella abre la edición rápida.

Arrastra el título o el texto a una categoría de destino. Si el resultado está marcado, se moverán todos los marcados. Si no, solo se moverá ese resultado. La categoría resaltada muestra el total antes y después. Pulsa `Esc` para cancelar.

La barra solo cuenta los fragmentos trasladados. Despliégala para ver sus categorías y posiciones originales. Usa **Deshacer traslado** o `Ctrl+Z` en los resultados antes de cerrar la barra, volver a mover, eliminar, recargar o cerrar el gestor. La categoría nueva se conserva.

Pulsa `F1` en la búsqueda o la lista para ver atajos. `Ctrl+Shift+G` alterna la agrupación, `Ctrl+↑ / ↓` abre el grupo contiguo y `Ctrl+Enter` cambia la marca. `Ctrl+Shift+A` selecciona los resultados expandidos, `Ctrl+Shift+D` cambia los favoritos y `Ctrl+M` mueve la selección. `F6` alterna entre búsqueda y lista. En la lista usa `Space` para marcar, `Ctrl+A` para seleccionar todo y `Delete` para confirmar la eliminación. En la lista, `Shift+↑ / ↓` amplía o reduce el intervalo marcado.

Haz clic en el icono de vista previa o pulsa `Ctrl+Space` en el buscador para ver el texto completo o la imagen. Usa `F2` para editar, `Ctrl+PageUp` / `Ctrl+PageDown` para cambiar de resultado, `Ctrl+S` para guardar y `Esc` para volver. Los fragmentos que dejan de coincidir desaparecen de los resultados.

Marca resultados individuales o selecciona todos los actuales. Pasa el puntero por el recuento para ver las categorías de origen. La barra inferior permite moverlos o añadirlos a favoritos y, si todos son favoritos, quitarlos de favoritos. Los resultados ocultos al filtrar se desmarcan. Se omiten los fragmentos que ya están en el destino.

Antes de borrar, revisa los nombres y las cantidades por categoría. Deshacer devuelve todo el lote a sus categorías y posiciones originales. Restaurar… muestra solo ese lote para devolver los fragmentos elegidos a sus categorías originales. El resto sigue en la papelera.

Pulsa la estrella del gestor para cambiar los favoritos. Con el botón derecho añade la selección o quítala si toda está marcada. `Ctrl+1` muestra los nueve fragmentos más usados y `Ctrl+2` todos los favoritos. Busca por categoría, nombre, abreviatura o texto y pulsa un resultado para ir a su categoría. `Esc` borra la búsqueda y después vuelve a las categorías.

Abre los filtros avanzados con `Ctrl+Shift+L` para combinar tipo, favoritos y uso con la búsqueda. Comprueba el recuento y pulsa `Enter` para ver resultados o `Esc` para cancelar. La × quita los filtros sin borrar la búsqueda. Categorías, recientes y favoritos mantienen filtros independientes en esta ventana. El filtro de inactividad de 30 días excluye los fragmentos nunca usados.

En el gestor, **Ordenar** se aplica a categorías, recientes y favoritos. Elige usos, último uso o modificación para ver el valor en cada fila. Abre de nuevo el menú para cambiar el sentido. Solo cambia la vista de esta ventana. Puedes seguir moviendo fragmentos entre categorías. Vuelve al orden predeterminado y borra el filtro para ordenar manualmente.

En el gestor, usa `Ctrl+N` para crear, `Ctrl+D` para duplicar y `F2` para cambiar el nombre. La copia aparece tras el original con el mismo contenido y ajustes de salida, sin abreviatura. Si el nombre se repite, puedes aceptar la sugerencia o conservarlo.

Marca varias filas. Pulsa el contador de selección para revisar los resultados seleccionados y desmarcar filas. Elige una categoría de destino o confirma la categoría de origen, la cantidad y los nombres antes de enviarlos a la papelera. La × de la barra conserva solo el fragmento en edición.

Tras borrar, verás la categoría y los nombres bajo el editor. Pulsa **Deshacer** o `Ctrl+Z` fuera de un campo de texto para recuperar todo el último lote. Usa la papelera de al lado para recuperar fragmentos anteriores. Al cerrarla se selecciona el primer fragmento del último lote recuperado.

Arrastra el asa de seis puntos a la mitad superior o inferior de una fila para insertar antes o después. La línea marca el hueco y el encabezado muestra la posición. Suelta una fila seleccionada en una categoría resaltada o un resultado de categoría para mover la selección en orden. Borra el filtro de fragmentos para ordenar.

En el gestor, Ctrl+S guarda y Ctrl+F selecciona el texto del filtro. El filtro solo busca en la categoría actual. Borrarlo conserva la selección múltiple y el borrador. El aviso de cambios sin guardar permanece hasta guardar o descartar, incluso si falla el guardado.

El encabezado muestra la categoría, el nombre y la posición. Usa las flechas o `Ctrl+PageUp` y `Ctrl+PageDown` para recorrer los resultados filtrados. Junto a Guardar aparecen los campos modificados. Al cambiar puedes guardar, descartar los cambios o cancelar.

La lista del gestor muestra la primera línea del texto y, si hay una abreviatura, la muestra con su prefijo. Usa × para borrar la búsqueda del panel o el filtro del gestor; borrar el filtro conserva el borrador actual. Las listas comparten la altura disponible y los botones de imagen se ajustan a varias líneas en ventanas estrechas.

Limita la búsqueda al nombre, el texto o la abreviatura. La vista previa muestra el pasaje coincidente. Puedes seleccionar todos los resultados actuales o volver a una sola selección. `Esc` en el buscador borra la consulta.

Los marcadores de posición son un **interruptor por fragmento**: marca "**Activar marcadores {variable}**" en el editor del Gestor y los tokens de abajo se resuelven al enviar; **sin marcar (por defecto), el cuerpo se envía literalmente** —el código, los scripts y el JSON llenos de `{...}` literales nunca se interpretan mal ni piden datos.

> Al actualizar: los marcadores solían estar siempre activos. El primer arranque tras actualizar marca automáticamente el interruptor de los **fragmentos existentes** cuyo cuerpo contiene `{...}`, para que nada cambie de comportamiento; desmárcalo en el Gestor para los que en realidad son código.

Cuando están activados, estos marcadores se resuelven al enviar:

| Marcador                       | Qué hace                                                                                                                                                                                                                                                                               |
| ------------------------------ | -------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| `{name}` (cualquier etiqueta)  | **Te pide que lo rellenes** antes de pegar; **recuerda tu último valor** para que las repeticiones no vuelvan a preguntar                                                                                                                                                              |
| `{name:John}`                  | Variable con un **valor por defecto**, precargado en el cuadro                                                                                                                                                                                                                         |
| `{env\|dev\|test\|prod}`       | Variable con **opciones**: el cuadro muestra un desplegable (la primera opción hace también de valor por defecto; se admite escritura libre)                                                                                                                                           |
| `{clipboard}`                  | Inserta el contenido actual del portapapeles                                                                                                                                                                                                                                           |
| `{cursor}`                     | Deja el cursor en este punto tras pegar (también suprime el Enter automático)                                                                                                                                                                                                          |
| `{date}` `{time}` `{datetime}` | Inserta la fecha/hora actual; admite desplazamientos como `{date+7}` (7 días después) y formatos personalizados como `{date=yyyy-MM-dd}` / `{time=HH:mm:ss}`, combinables con desplazamientos: `{date+7=MM-dd}`. Los alias chinos `{日期}` / `{时间}` / `{日期时间}` también funcionan |
| `{uuid}` `{random}`            | Valores aleatorios: un UUID / 6 dígitos, nuevos en cada aparición                                                                                                                                                                                                                      |
| `{snippet:name}`               | **Inserta el cuerpo de otro fragmento** (3 niveles de profundidad, a prueba de ciclos): mantén las firmas compartidas en un solo sitio                                                                                                                                                 |

Ejemplo: una firma `Best regards,\n{name}` (con los marcadores activados) → pide el nombre al enviar → pega la firma completa.

## Abreviaturas (expandir mientras escribes, sin panel) · opcional

Dale a un fragmento una **abreviatura** para expandirlo directamente en cualquier campo de texto. El **prefijo de activación** se define una vez en Ajustes (por defecto `;`):

1. En el Gestor, escribe solo la **abreviatura en sí**, p. ej. `sig` para tu firma. El prefijo se añade automáticamente (no lo vuelvas a escribir); el campo muestra el prefijo actual `;` delante. Consulta el prefijo en Ajustes. Pulsa el número de conflictos junto al filtro para localizar duplicados en todas las categorías. Guarda los cambios tras aplicar una sugerencia.
2. En cualquier campo de texto escribe **`;sig`** (= prefijo + abreviatura) y luego **Espacio / Tab / Enter** → borra `;sig` y expande el cuerpo (un `{marcador}` pide datos primero cuando ese fragmento tiene los marcadores activados).
3. **¿Te has equivocado?** Pulsa **Retroceso justo después** de la expansión para revertirla a `;sig` (misma ventana, en 5 s).

Detalles: la coincidencia **no distingue mayúsculas** (`;SIG` se activa con Bloq Mayús); una errata corregida con Retroceso aún se expande; dos fragmentos que comparten una abreviatura reciben un **aviso en línea** en el Gestor; y el menú de la bandeja tiene un interruptor de un clic **"Pausar expansión"** (para demostraciones/juegos).

> **Sobre el prefijo:** el prefijo (por defecto `;`) evita que la escritura normal / el pinyin activen por error una abreviatura desnuda. Cámbialo en **Ajustes → Abreviaturas → Prefijo de activación** (a `,`, `:`, …) o **déjalo vacío**. Una abreviatura con prefijo se autodelimita y se activa incluso pegada al texto anterior (p. ej. `thx;sig`); sin prefijo, solo se activa como palabra propia (nunca como el final de una más larga como `graf`). También puedes desactivar las abreviaturas por aplicación (una lista negra, p. ej. `cmd.exe; putty.exe`) o desactivarlas por completo.

Con las abreviaturas activadas, puedes seguir escribiendo caracteres acentuados mediante teclas muertas, como Š, Č y Ř en checo.

## Salida y ajustes comunes (Bandeja → Ajustes)

La barra lateral muestra los ajustes habituales de cada categoría. Si la ventana tiene poca altura, pasa el puntero sobre la categoría para verlos. Los cambios sin guardar se conservan al cambiar de categoría. Puedes redimensionar la ventana; en pantallas bajas el contenido se desplaza y Guardar sigue visible. Usa las flechas en la barra lateral o Ctrl+Tab para cambiar de categoría.

> Copiar solo al portapapeles también se aplica a las abreviaturas. Cambiar de ventana durante la salida cancela las pulsaciones pendientes. El inicio elevado requiere una cuenta de administrador. Al activarlo puede solicitarse aprobación UAC de la misma cuenta. La tarea permanece en este equipo incluso en modo portátil.

- **Salida** Elige pegar directamente (predeterminado), solo copiar (pega con `Ctrl+V`) o pegar con Intro. Intro global solo se aplica al panel de búsqueda. Si eliges pegar con Intro para un fragmento en el gestor, también se aplica a su abreviatura. Un marcador de cursor activo evita Intro. El clic único y la restauración del portapapeles son independientes.
- **Posición del panel** — seguir la ventana activa (por defecto) / seguir el cursor de texto / recordar la última posición.
- **Método de invocación (elige uno)** — ① **combinación de teclas**: haz clic en el cuadro y pulsa una nueva (las teclas normales necesitan `Ctrl`/`Alt`/`Shift`/`Win`; las teclas de función **`F1`–`F24` funcionan solas**); o ② **pulsar un modificador**: **una o dos pulsaciones de un modificador** (p. ej. `Ctrl` derecho, `Shift` derecho) para invocar (un modificador solo no puede ser una tecla rápida normal, así que se detecta por pulsación). Elegir la pulsación desactiva la combinación: las dos son mutuamente excluyentes, así que siempre queda claro cuál está activa.
  Pulsa el campo para grabar y `Esc` para cancelar. Puedes restaurar el atajo de apertura o borrar el de captura rápida. Si hay un conflicto, prueba otro atajo o modifica la asignación existente. Guarda para aplicar.
- **Tecla de captura** — segunda combinación opcional que **guarda en silencio el portapapeles como un fragmento nuevo** (aviso con globo, sin ventana). En la bandeja, selecciona **Guardar ahora el texto del portapapeles** para guardarlo directamente o **Nuevo desde el portapapeles…** para editarlo antes.
- **Carpeta de datos** — apúntala a una unidad de sincronización; **exportar / importar copia de seguridad** (zip, validada con confirmación de sobrescritura); **copia automática** diaria a esta máquina (se conservan las 10 más recientes, acceso a la carpeta con un clic).
- **Idioma** — **18 idiomas**: English · 简体中文 · 繁體中文 · 日本語 · 한국어 · Español · Português · Français · Deutsch · Italiano · Русский · Tiếng Việt · ไทย · Bahasa Indonesia · हिन्दी · বাংলা · العربية (RTL) · Türkçe, con cambio instantáneo. **Iniciar con Windows** opcional, también **como administrador al iniciar sesión** (aprobación UAC única al activarlo, sin más avisos en el inicio).
- **Tema** — oscuro (predeterminado) / claro / seguir a Windows; se aplica al elegirlo, sin reiniciar.
- **Buscar actualizaciones** — desactivado por defecto; si se activa, contacta con GitHub al iniciar para comprobar y descargar una versión nueva al disco local (no sustituye el programa en ejecución; la única vez que usa Internet). «Buscar ahora» lo ejecuta al momento.

## Chuleta de teclado

El menú de la bandeja muestra los atajos configurados. Haz clic derecho en un resultado para copiar, marcar como favorito, editar o crear un fragmento. En el gestor, el clic derecho permite duplicar un fragmento o mover o eliminar una selección.

| Acción                                                | Teclas                                                               |
| ----------------------------------------------------- | -------------------------------------------------------------------- |
| Invocar / cerrar panel                                | `Ctrl+Shift+8` (configurable) / `Esc`                                |
| Seleccionar / cambiar de categoría / selección rápida | `↑↓` / `←→` / `Alt+1–9`                                              |
| Enviar                                                | `Enter` o doble clic en un fragmento (un solo clic opcional)                         |
| Marcar / desmarcar favorito                           | `Ctrl+D`                                                             |
| Crear / editar en el panel                            | `Ctrl+N` / `Ctrl+E`                                                  |
| Vista previa: expandir / contraer                     | `Ctrl+Space` (si hay vista previa)                                   |
| Deshacer borrado (Gestor)                             | `Ctrl+Z`                                                             |
| Abreviatura: activar / deshacer                       | escribe la abreviatura + Espacio·Tab·Enter / Retroceso tras expandir |

---

## Funciones de un vistazo

- **Invocación**: tecla rápida global — una **combinación de teclas** (las teclas de función funcionan como tecla única) o **una/dos pulsaciones de un modificador** (p. ej. `Ctrl` derecho), **elige una**; el panel sigue la ventana activa / el cursor de texto / la posición recordada; los botones de la fila superior saltan a **Nuevo / Gestor / Ajustes**; fíjalo para enviar varios seguidos; arrastra y redimensiona con tamaño recordado.
- **Búsqueda**: nombre / pinyin / iniciales / abreviatura / cuerpo, resaltados; **empates resueltos por frecuencia de uso (frecency)**; `@categoría palabras clave` limita la búsqueda a una categoría (`@categoría` a secas la navega).
- **Contenido**: texto plano (varias líneas, caracteres especiales, emoji sin pérdidas), marcadores de posición (valores por defecto / desplegables de opciones / anidamiento de fragmentos / formatos de fecha personalizados / uuid / aleatorio, **opcional por fragmento**), **imágenes** (desde el portapapeles o un archivo, pegadas como imagen al enviar; **las imágenes también pueden tener abreviaturas**: escribe la abreviatura, obtén la imagen).
- **Abreviaturas**: activadas por terminador, cuadro de variables, deshacer con una pulsación, corrección de erratas con Retroceso, sin distinción de mayúsculas, conservación de acentos con teclas muertas, el clic rompe el token, aviso de duplicados, lista negra por aplicación, **pausa desde la bandeja con un clic**.
- **Salida**: pegar directamente / solo copiar; Enter automático opcional, restaurar portapapeles, envío con un solo clic; **anulación de salida por fragmento**; tecla de captura (portapapeles → fragmento con una pulsación).
- **Gestor**: **editor de cuerpo amplio** (`⤢ Ampliar` lo abre en su propia ventana; los cambios sin guardar siempre se confirman: al cerrarla y al cambiar a otro elemento), **resaltado de marcadores** (coloreado según el tipo; las referencias a fragmentos inexistentes / los formatos de fecha inválidos / las llaves sin cerrar se subrayan en rojo ondulado con el motivo al pasar el cursor; no se resalta nada cuando los marcadores están desactivados —la barra de estado lo indica en su lugar—), **compatible con código** (la ventana ampliada siempre muestra números de línea y ofrece 13 formatos de código para resaltado de sintaxis; Enter conserva la sangría, `Tab` sangra una selección de varias líneas, modo sin ajuste de línea), colores de categoría (6 o ninguno), reordenar / mover arrastrando, **mover / eliminar por lotes con selección múltiple** (selecciona con Ctrl / Shift y luego clic derecho), deshacer borrado, **papelera (restauración de 30 días, con vista previa del cuerpo)**, aviso de abreviatura duplicada, estadísticas de uso, confirmación de guardado.
- **Datos**: JSON local, recarga en caliente (fusiona automáticamente las ediciones externas / la sincronización), aviso de conflicto de sincronización, exportar / importar copia de seguridad, **copia automática diaria (se conservan 10)**, iniciar con Windows (opcionalmente como administrador).
- **Localización**: **18 idiomas de interfaz** (chino simplificado / tradicional, English, 日本語, 한국어, Español, Français, Deutsch, Русский, العربية …) con **reflejo de derecha a izquierda para el árabe**, con cambio en vivo desde Ajustes. Temas oscuro y claro (o seguir a Windows), también al instante.
- **Robustez**: instancia única (un segundo arranque invoca el panel de búsqueda en lugar de instalar los ganchos por duplicado); la CI ejecuta las pruebas más una comprobación de humo de ventana en cada push y publica un instalador x64 y cuatro ZIP portátiles (x64/ARM64, con o sin el entorno de ejecución) en las etiquetas `v*`.

## Datos y sincronización

En Ajustes → Datos elige una copia por fecha y tamaño. Para migrar, exporta el ZIP fuera de la biblioteca, guarda la carpeta de destino e importa. Comprueba el contenido y la ruta antes de sobrescribir.

> Un índice ilegible impide escribir. La importación valida categorías e imágenes; si la exportación falla se conserva la copia anterior. Si falla el cambio de carpeta se mantiene la ruta anterior.

Carpeta de datos (por defecto `Documents\QuickText`, cambiable en Ajustes, puede apuntar a una unidad de sincronización):

```text
<carpeta de datos>/
  ├─ index.json        # orden de categorías + nombre de archivo y color de cada categoría
  ├─ <categoría>.json  # los fragmentos de esa categoría (Snippet[])
  ├─ trash.json        # fragmentos eliminados (borrado suave, purgados tras 30 días)
  └─ images/           # archivos de imagen de los fragmentos con imagen
```

- `Snippet`: `{ Id, Name, Abbr, Body, UseVariables, OutputMode, ImagePath, CodeFormat?, UpdatedAt }` (`IsImage` se deriva de `ImagePath` y también se escribe; las claves se leen sin distinguir mayúsculas).
- **Escrituras atómicas** (`*.tmp` → `File.Replace`) para que una sincronización nunca lea un archivo a medio escribir; recarga en caliente con `FileSystemWatcher` (agrupada), con una protección contra la propia escritura.
- El estado propio de la máquina se mantiene **fuera de la carpeta de sincronización**: los ajustes en `%APPDATA%\QuickText\settings.json`, los recuentos de uso / favoritos en `%APPDATA%\QuickText\usage.stats` (cambian en cada envío y entrarían en conflicto entre máquinas), las copias automáticas diarias en `%APPDATA%\QuickText\backups\`.
- **Guardar los datos junto a la aplicación** — **Ajustes → Guardar los datos junto a la aplicación** — coloca un marcador `QuickText.portable` junto a `QuickText.exe` y **se aplica en el siguiente reinicio** (el primer arranque portátil lleva consigo tus ajustes y tu uso, así que no reconfiguras). Los ajustes, el uso, las copias de seguridad y la biblioteca por defecto pasan entonces a estar bajo `<carpeta del exe>\Data\`. La edición instalada usa la entrada Run del usuario actual y el ZIP portátil usa un acceso directo en la carpeta Inicio. El inicio como administrador usa una tarea local de inicio de sesión de la misma cuenta. Si mueves el programa, repara el inicio desde Ajustes.

## Marca

Los recursos viven en `assets/branding/`: `quicktext-mark.svg` (principal), `quicktext-mark-mono.svg` (monocromo), `quicktext.ico` (16–256, icono de app / bandeja), `quicktext-256.png`, `quicktext-social.png` (og:image de 1200×630), `quicktext-social-2x.png` (2400×1260 @2x), `brand.html` (hoja de marca). El símbolo es un **cursor de inserción de texto (I-beam)** sobre un mosaico menta junto a un bloque ámbar de texto recién colocado —"text▮"—, es decir, colocar tu texto en el cursor. Paleta "terminal dusk": menta (el color de acento de la app `#3DC2A0`) + ámbar `#F2B457` sobre tinta con matiz azul verdoso; un logotipo de palo seco combinado con la monoespaciada Cascadia Code.

## Arquitectura

Core puro (sin Win32, con pruebas unitarias) mantenido separado de Win32/UI.

| Proyecto                     | Contenido                                                                                                                                                                                                                   |
| ---------------------------- | --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| `src/QuickText.Core`         | `Models`, `Persistence` (`Store`, `UsageStore`, `JsonConfig`), `Search` (`SearchIndex`), `Abbr` (`AbbrMatcher`), `Snippets` (`Placeholders`), `Pinyin`, `Settings`, `Localization` (.resx, 18 idiomas)                      |
| `src/QuickText.App`          | Interfaz WPF (`SearchPanel` / `ManagerWindow` / `SettingsWindow` / `AppDialog` / `VariablesDialog`), `Ui/Theme.xaml` (tema oscuro), `Interop` (`GlobalHotkey`, `KeyboardHook`, `PasteEngine`, `Autostart`, `NativeMethods`) |
| `tests/QuickText.Core.Tests` | Pruebas unitarias de Core (xUnit)                                                                                                                                                                                           |

**`tests/QuickText.App.Tests`** — Pruebas aisladas de Windows/WPF para guardado, restauración, cambio de biblioteca, diseño, traducción de teclado e interacción con el sistema.

## Compilar y ejecutar

```bash
dotnet build QuickText.sln -c Debug
dotnet test --project tests/QuickText.Core.Tests -c Release
dotnet test --project tests/QuickText.App.Tests -c Release
dotnet run  --project src/QuickText.App        # o ejecuta QuickText.exe en bin
```

Publica una versión portátil de un solo archivo (win-x64 / win-arm64):

```bash
dotnet publish src/QuickText.App -c Release -p:PublishProfile=win-x64
dotnet publish src/QuickText.App -c Release -p:PublishProfile=win-x64-needs-dotnet10
dotnet publish src/QuickText.App -c Release -p:PublishProfile=win-arm64
dotnet publish src/QuickText.App -c Release -p:PublishProfile=win-arm64-needs-dotnet10
```

Requiere el SDK de .NET 10. Solo Windows (tecla rápida global de Win32 / gancho de teclado / portapapeles).

## Sobre el Plan 365 de código abierto

Proyecto **#023** del [Plan 365 de código abierto](https://github.com/rockbenben/365opensource) — una persona + IA, más de 300 proyectos de código abierto en un año.

[Envía tu idea →](https://365.aishort.top/) · [Discord](https://discord.gg/PZTQfJ4GjX) · [Telegram](https://t.me/aishort_top)
