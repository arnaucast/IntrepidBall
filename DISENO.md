# IntrepidBall: diseño del juego

Documento vivo. **[Decidido]** lo ha pedido Arnau; **[Propuesta]** está por validar.

## Idea central
Una bola vista desde arriba que se mueve inclinando el móvil. **Tu cuerpo es el arma**: no hay botón de ataque. Se vence saltando encima de los enemigos o haciendo que la esfera de luz los golpee.

## Controles [Decidido]
| | Móvil | PC |
|---|---|---|
| Moverse | Inclinar (o arrastrar el dedo si no hay sensor) | WASD o flechas |
| Salto pequeño | Tocar la pantalla | Clic o espacio |
| Salto grande | Saltadores y enemigos que se pueden pisar | Igual |

## Cámara y pantalla
- Vista casi totalmente cenital **[Decidido]**. La bola se acerca a la cámara al subir **[Decidido]**.
- Móvil **siempre en vertical [Decidido]**: los niveles avanzan hacia arriba y se ve más camino por delante.
- Los caminos miden como mucho 11 m de ancho y la cámara muestra siempre al menos 12,5 m: el camino cabe entero en cualquier móvil.
- El límite de ancho es para lo que hay que ver a la vez, no para el mapa: la cámara sigue a la bola hacia los lados y se adelanta hacia donde rueda.
- Rutas ocultas horizontales: apoyos laterales a 4 o 5 m como máximo. Los saltos largos van hacia arriba.
- Toda ruta oculta tiene una pista visible desde el camino. Los árboles la tapan hasta que se descubre, para que en PC no se vea antes de tiempo.
- Salas de puzzle: más altas que anchas. Si no caben, la cámara se aleja mientras la bola está dentro.
- Si se gira el móvil, el juego se pausa y pide volver a ponerlo en vertical (iPhone no permite bloquear el giro en una web).
- Un aro marca dónde caerá la bola: blanco, suelo; azul, enemigo que se puede pisar; rojo, vacío.

## Mundos [Propuesta]
Cinco mundos de dos niveles: 10 niveles, 10 gemas. El segundo nivel de cada mundo acaba en jefe. Detrás de la puerta está el sexto mundo.

| Mundo | Novedad | Enemigos nuevos | Puzzle | Jefe |
|---|---|---|---|---|
| 1. Bosque | Salto, saltadores, esfera | Saltón, Espino, Flotador | Placas en orden | Rana de luz |
| 2. Nieve | Hielo que resbala, bola gigante | Lanzador que se destruye con sus propios disparos | Empujar bolas de nieve | Gólem de hielo |
| 3. Desierto | Arena que frena, plataformas que se hunden | Serpiente que se entierra | Espejos y rayos de luz | Serpiente gigante |
| 4. Río y ruinas | Toboganes, corrientes, gran salto a cámara lenta | Enemigos por fases | Compuertas y nivel del agua | Guardián de las compuertas |
| 5. Ciudad de cristal | Esferas de varios colores, láseres | Enemigos que exigen un color | Combinar colores | Torre de láseres |
| 6. Lava (secreto) | Todo mezclado | Versiones de fuego | Todos los anteriores | Jefe final |

## Reglas de cada nivel
- Recorrido de salida a meta, con puntos de reaparición y vidas ilimitadas; el reloj no se para.
- Escudo de un golpe. Sin escudo, el siguiente impacto te devuelve al último punto.
- Puertas que se abren al vencer a los enemigos de la zona o al resolver un puzzle.
- **Tres estrellas:** tiempo, todas las luces y sin perder el escudo ni caer.
- **Estrella rubí:** las tres en la misma partida y con un tiempo más exigente.
- **Una gema** y **una skin secreta** por nivel.
- **Fantasma** de tu mejor partida. Récords separados para móvil y PC, guardados en el dispositivo.

## Las 10 gemas [Decidido]
Encontrar la ruta oculta no basta: siempre lleva a un reto difícil. Al conseguirla, queda guardada.

## Menú principal [Decidido]
Una estructura con 10 huecos para las gemas y, en el centro, una puerta circular partida en dos. Por la rendija se intuye un mundo de lava. Con cada gema se enciende un hueco; con las 10, la puerta se abre.

## Colección de skins [Decidido]
Todas en una sola pantalla con secciones. Las no conseguidas se ven en silueta, con una pista. Una skin puede cambiar la forma de la bola (agujeros, jaula, anillos), pero **nunca su tamaño de choque**, para que los récords sean justos.

| Sección | Ejemplos de cómo se consiguen |
|---|---|
| Aventura | Completar 1, 3, 5 y 10 niveles; vencer a cada jefe |
| Estrellas | Sumar 5, 15 y 30 estrellas; conseguir 1, 5 y 10 rubíes |
| Contrarreloj | Bajar del tiempo objetivo; ganar a tu fantasma 5 veces |
| Destreza | 5 enemigos seguidos sin tocar el suelo; un jefe sin perder el escudo |
| Secretos | Una escondida en cada nivel |
| Leyenda | Las 10 gemas; terminar el mundo de lava |

## Aspecto y rendimiento [Propuesta]
- Formas sencillas (*low poly*) hechas en Blender, colores planos y detalles de luz neón.
- Sin terrenos de Unity ni texturas grandes: una paleta de color compartida por todo el juego.
- Piezas modulares por mundo (suelo, borde, árbol, roca) que se reutilizan.
- Objetivo: 60 imágenes por segundo en móviles medios, 30 estables en modestos, y una primera descarga de menos de 20 MB.

## Fuera por ahora
Minijuegos, multijugador, cofres y monedas.

## Orden de trabajo
1. Nivel 1 con formas simples en PC.
2. Inclinación y prueba en móvil real.
3. Ajustar la jugabilidad.
4. Menú, colección de skins y guardado completo.
5. Aspecto definitivo del bosque y segundo nivel con jefe.
6. Resto de mundos.
