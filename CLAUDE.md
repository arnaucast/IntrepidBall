# IntrepidBall: lo que hay que saber para seguir

Juego de Unity (6000.7.1f1, URP, exportado a web). Una bola vista desde arriba que se mueve inclinando el móvil, salta, lleva una esfera de luz que gira a su alrededor y planea con una hoja. Se juega **siempre en vertical** en el móvil (Android y iPhone) y también en PC.

- Diseño completo y decisiones: `DISENO.md`. **Léelo antes de proponer o cambiar nada.**
- Juego publicado: https://arnaucast.github.io/IntrepidBall/ (rama `gh-pages`)

## Cómo trabajar con Arnau
- Responde siempre **en español y con palabras sencillas**: no programa mucho.
- Si pide «propuesta», enséñala con imágenes y **no programes nada** hasta que diga que sí. Cuando la aprueba, hazlo entero.
- Avisa antes de usar cualquier cosa de pago.
- El proyecto antiguo, `C:\Users\Arnau\BolaAnnntiguo`, **no se modifica nunca**.
- Las pruebas y capturas, en vertical.
- Al acabar una tanda de cambios: probar, guardar en Git, publicar la web y darle el enlace.
- Di con claridad qué has probado y qué no.
- El repositorio lo puede ver otra gente: nada de emails, claves ni datos personales.

## Reglas del juego que ya están decididas
- Cada nivel gira en torno a una sola idea y la desarrolla de principio a fin, como en Mario.
- Nada de paredes invisibles: lo que corta el paso se ve y tiene sentido. Todas las zarzas nacen de la puerta.
- Cada mundo son 3 niveles y un jefe. Son 20 bolas, una por parada del mapa, y todas se mueven igual.
- El menú de bolas es una semilla de madera tallada, no una Pokéball (es una marca de Nintendo).
- El rendimiento en móviles modestos está aplazado por Arnau.

## Cómo está hecho
- Todo lo propio está en `Assets/_Juego`. **Las escenas se generan por código**: los cambios van en `Editor/Constructor*.cs`, `Bosque.cs`, `PiezasBosque.cs` y `Trazado1.cs`, y luego se reconstruye. Lo que se toque a mano en una escena se pierde.
- Si cambias el jugador o el marcador (`CrearJugador`, `CrearMarcador`), reconstruye **todas** las escenas.
- `Scripts/Coleccion.cs`: bolas y estelas. `TodasEnLosNiveles = true` deja probarlas todas dentro de los niveles; **hay que ponerlo en `false` en el juego final**.
- `Scripts/EntradaJugador.cs`: inclinación, centrado con dos dedos y modo tumbado (vale volcar el móvil o girarlo como un volante).
- `Scripts/Savia.cs`: el rastro y los círculos (largo, cierre y perdón se ajustan ahí); `Enlace.cs`, regar de una fuente a una raíz; `Reseco.cs` es lo que se cura o lo corta; `EtapaSavia.cs`, cada reto; `Brote.cs`, `LuzCueva.cs` y `MareaZarza.cs`, las piezas del nivel 3.
- `Scripts/CiervoCaza.cs`: el ciervo que persigue y embiste (niveles 3 y 4). `Scripts/Jefe.cs`: las fases del jefe y la ayuda que sale si se tarda (`Explicar`).
- Nivel 3 en `Editor/ConstructorSavia.cs`, jefe en `Editor/ConstructorCiervo.cs`, piezas comunes en `PiezasSavia.cs`; las alturas y los pozos, en `Trazado1.cs`.
- `Scripts/Enemigo.cs`: erizos (dos golpes, atacan por turnos, mareados no pinchan, sueltan una luz que cuenta).
- `Arte/Bolas`: `modelos.py` (Blender) hace los modelos, `exporta.py` los convierte en mallas ligeras y `recursos.py` hace iconos y sonidos. Los `.bin` y las imágenes `b01.png`…`b20.png` ya están hechos; los scripts de Python se lanzan desde esa carpeta.

## Herramientas (Git Bash, con el proyecto abierto en Unity)
Necesitan la línea de comandos de Unity (`%LOCALAPPDATA%\Unity\bin\unity.exe`) y Python con Pillow.

| Para | Orden |
|---|---|
| Compilar | `bash Herramientas/comp.sh` (si no dice nada, bien) |
| Reconstruir | `bash Herramientas/eval.sh construir_nivel1` (o `_nivel2`, `_nivel3`, `_nivel4`, `_intro`, `_mapa`, `_coleccion`) |
| Jugar solo el nivel 1 | `BOT=nivel1 bash Herramientas/jugar.sh a Nivel01_Bosque 130 "$(cat Herramientas/rutas/nivel1.txt)"` |
| Jugar solo el nivel 2 | `BOT=nivel2 bash Herramientas/jugar.sh b Nivel02_Copas 110 "$(cat Herramientas/rutas/nivel2.txt)"` |
| Jugar solo el nivel 3, por zonas | `bash Herramientas/serie.sh Nivel03_Savia "inicio3:45 cueva:75 acantilado:50 gema3:60 caza:110"` |
| Jugar solo el jefe (y muriendo a propósito) | `bash Herramientas/serie.sh Nivel04_Ciervo "nivel4:200 muere4:200"` |
| Jugar solo la gema del nivel 2 | `BOT=nivel2 bash Herramientas/serie.sh Nivel02_Copas "gema2:60"` |
| Borrar los récords de prueba del editor | `bash Herramientas/eval.sh limpia` |
| Generar la web (4-5 min) | `bash Herramientas/web.sh` |
| Publicarla | `bash Herramientas/publicar.sh "qué cambia"` |

Una ruta son pasos `orden,x,z` separados por `;`. Los más útiles: `ir`, `salta`, `foto,0,N`, `espera,segundos,0`, `poner,x,z`, `viste,bola,estela`. Las capturas quedan en `Herramientas/salida` (no se sube a Git).

Trampas conocidas:
- Deja `Arranque` como última escena abierta (`construir_mapa` lo hace).
- `poner` necesita antes `espera,2,0;ir,0,3`: hasta que acaba la entrada del nivel, no hace efecto. En el nivel 1, además, las puertas cerradas cortan el paso.
- El jugador automático no esquiva: que muera con los erizos no siempre es un fallo del juego.
- Las pruebas guardan récords en el editor: usa `limpia` al acabar.
- Mira que no haya un servidor de prueba (puerto 8123) usando `Builds/Web` antes de generar la web.
- En el navegador se puede simular la inclinación con eventos `deviceorientation`, pero hay que empezar a mandarlos **antes** de pulsar «Jugar». Con pantalla de móvil, el juego solo atiende a toques (`TouchEvent`), no a clics.

## Dónde estamos (25 de diciembre de 2026)
Hecho y publicado: introducción, mapa del Gran Árbol, el mundo del bosque entero (niveles 1, 2, 3 y el jefe), menú con 20 bolas y 10 estelas. Para abrir un nivel directamente: `?nivel=3` o `?nivel=4` en la dirección de la web.

Sin comprobar:
- El nivel 3 entero y el jefe solo los ha jugado el jugador automático (el nivel 3, por zonas). Falta saber cómo se sienten inclinando el móvil y si la dificultad es la buena.
- El último ajuste de los erizos del nivel 1. Arnau dijo que el combate está bien: no lo retoques sin que lo pida. El jugador automático muere ahí porque no esquiva.
- El control tumbado solo se ha probado con sensores simulados.

Siguiente: ajustar lo que Arnau diga de los niveles 3 y 4; después, el segundo mundo (nieve). Está en `DISENO.md`.

La página donde Arnau dejaba notas era privada de su cuenta anterior de Claude. No quedaba ninguna pendiente. Su contenido está en `Arte/Notas`; si quiere usarla otra vez, hay que publicarla de nuevo desde la cuenta actual, con una base de datos con la colección `notas`. Los planos se rehacen con `Herramientas/planos.cs`.

## Modelos de Blender (de momento, solo en el nivel 1)
- En el juego: `Editor/Nuevos.cs` (los lee y los guarda como mallas `N_…`; `Nuevos.Activo` los enciende solo en `Construir()`), `Shaders/Modelo.shader`, `ErizoMueve.cs` y los huesos de `Ciervo.cs`. Para rehacerlos: `Arte/Modelos/exporta.py` en Blender y reconstruir el nivel.
- Triángulos en pantalla: `eval.sh poligonos` con el juego en marcha. Nivel 1: 210.000-300.000; nivel 2 (modelos antiguos): 75.000-165.000. Arnau pidió no aligerar hasta probarlo en su móvil.
- `Arte/Modelos`: `comun.py` (herramientas), `ciervo.py`, `erizo.py`, `savia.py`, `entorno.py` y `madera.py` (tocón, tronco, árbol y arbustos realistas; se carga después de `entorno.py`). `ciervo_mueve.py` y `erizo_mueve.py` llevan el esqueleto y el movimiento, pensados para pasarlos a C#. `muestra.py` monta un bosque y graba vídeos. Texturas en `hechos/`.
- Blender en directo: se abre con `en_vivo.py` y se le mandan pasos con `bash Herramientas/vivo.sh archivo.py segundos`.
- Página para Arnau: `Arte/Propuesta_modelos`. Faltan las zarzas y el cristal del ciervo, los erizos heridos, la mariquita, la rana y el pájaro. No pasarlos a otros niveles hasta que Arnau lo apruebe.
