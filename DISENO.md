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
| Planear (con la hoja) | Saltar y mantener el dedo | Saltar y mantener espacio o clic |
| Centrar el móvil | Dos dedos a la vez, en cualquier momento | No hace falta |

- Al entrar, el juego se para y pide centrar con dos dedos: así se aprende haciéndolo. Vale sentado, de pie o tumbado.
- Tumbado con la pantalla hacia el suelo cada uno se mueve a su manera: la primera vez se pregunta (derecha y arriba) y se recuerda. A los lados vale volcar el móvil o girarlo como un volante, y basta con la mitad de inclinación.
- En el mapa se pueden borrar todos los datos, siempre con confirmación, para empezar desde la introducción.

## Cámara y pantalla
- Vista casi totalmente cenital **[Decidido]**. La bola se acerca a la cámara al subir **[Decidido]**.
- Móvil **siempre en vertical [Decidido]**: los niveles avanzan hacia arriba y se ve más camino por delante.
- Los caminos miden como mucho 11 m de ancho y la cámara muestra siempre al menos 12,5 m: el camino cabe entero en cualquier móvil.
- El límite de ancho es para lo que hay que ver a la vez, no para el mapa: la cámara sigue a la bola hacia los lados y se adelanta hacia donde rueda.
- Rutas ocultas horizontales: apoyos laterales a 4 o 5 m como máximo. Los saltos largos van hacia arriba.
- Toda ruta oculta tiene una pista visible desde el camino. Los árboles la tapan hasta que se descubre, para que en PC no se vea antes de tiempo.
- Salas de puzzle: más altas que anchas. Si no caben, la cámara se aleja mientras la bola está dentro.
- Si se gira el móvil, el juego se pausa y pide volver a ponerlo en vertical (iPhone no permite bloquear el giro en una web).
- Solo la sombra de la bola dice dónde vas a caer. Se quitó el aro de colores: despistaba más de lo que ayudaba.

## Hilo conductor [Decidido]
El **Gran Árbol** reparte la luz a cinco tierras por cinco raíces. Algo que viene de la lava, bajo sus raíces, las está apagando y enferma al guardián de cada tierra. La introducción lo enseña sin texto: la cámara sube, la luz recorre las cinco raíces la puerta de la plaza se agrieta, la zarza sale de ella, recorre las mismas raíces y las tierras se apagan una a una hasta la del ciervo. **Toda zarza nace siempre de esa puerta.** Cada mundo cura una raíz; el menú es el propio Árbol. Así ningún mundo aparece de golpe: siempre se llega siguiendo una raíz.

- Cada mundo: **tres niveles y el cuarto es el jefe**. El jefe es el guardián enfermo: no se le mata, se le libera.
- 15 gemas, una por nivel normal. La puerta de la lava se abre con 10.

| Mundo | Novedad | Guardián |
|---|---|---|
| 1. Bosque | Esfera de luz, hoja, savia | Ciervo [Decidido] |
| 2. Nieve | Hielo que resbala, bola gigante | Por decidir |
| 3. Desierto | Arena que frena y se hunde | Por decidir |
| 4. Río y ruinas | Corrientes, compuertas | Por decidir |
| 5. Ciudad de cristal | Colores y láseres | Por decidir |
| 6. Lava (secreto) | Todo mezclado | El origen del mal |

## Mundo 1: el bosque [Decidido]
| Parte | Idea | El ciervo |
|---|---|---|
| Introducción | Paseo con el ciervo hasta el Gran Árbol. Hay avisos por el camino (ramitas negras, una raíz que parpadea, pájaros que callan); la zarza sale de la puerta, sube por el tronco y os atrapa, y él te lanza lejos para salvarte | Sano; queda atrapado |
| Nivel 1 | La esfera de luz | Cojea, te reconoce y te abre un paso |
| Nivel 2, las copas | La hoja: saltar y mantener para planear | Medio cubierto; te persigue y la rama se rompe a su paso, detrás de ti, pero duda |
| Nivel 3, la savia | El rastro: cerrarlo cura, tenderlo riega | Solo un ojo limpio; te da caza una vez y, al final, te reconoce un segundo |
| Nivel 4, el ciervo guardián | El jefe | Lo liberas de las zarzas |

La introducción sale solo la primera vez, no cuenta para ningún tiempo, no lleva texto, se puede saltar y se puede volver a ver desde el final de un nivel. Terminar el nivel 1 despierta solo una parte del bosque.

**Los seis tramos de la hoja (nivel 2):**
1. *Aprender*: el juego enseña el gesto (saltar y mantener) sobre ramas que te recogen; una rama elástica te lanza.
2. *La subida*: corrientes de aire de tocón en tocón, cada vez más alto. A un lado, la gema.
3. *El tronco hueco*: el cambio de ritmo. Aquí no se salta: se rueda por un camino estrecho en zigzag, con los pinchos debajo. El camino es de madera clara y no lo tapa ni la niebla ni la oscuridad; si te sales, la bola cae por fuera, a la vista. Un descanso a la mitad y luces en cada esquina.
4. *La bandada*: una rama sin saltos que cruzan pájaros de lado, siempre al mismo ritmo. Avisan con un graznido y hojas, empujan (no quitan vida) y detrás de los nudos no te alcanzan. Cruzarla sin que te toquen da la estela de plumas.
5. *La tormenta*: ráfagas de lado. Una seta da el impulso y otra, gigante, espera a mitad del vuelo.
6. *El ciervo*: huida por una rama que se parte detrás y el gran vuelo final.

**Nivel 3, la savia [Hecho; falta que Arnau lo pruebe]:** por donde ruedas dejas un rastro de savia de 24 metros, y sirve para dos cosas:
- **Rodear:** si cierras un círculo, lo que queda dentro revive (flores, bichos enzarzados, brotes, faroles).
- **Regar:** si el rastro llega sin cortarse de una fuente a una raíz seca, la savia corre por él. Se añadió porque rodear siempre cansaba.

Recorrido: aprender; un claro con dos ramales en el orden que se quiera; el ciervo rompe una barrera (**una sola vez**: Arnau no quiere otro ciervo justo después); dos raíces con una fuente; la zarza sube detrás; y arriba se le rodea una vez.
- **La cueva (izquierda, abajo):** un enjambre de luciérnagas alumbra unos segundos y se apagan de una en una; los faroles las despiertan. A Arnau le gusta mucho. Pocos bichos y pasillos anchos.
- **El acantilado (derecha, arriba):** brotes que crecen y te suben, y un pozo en el que lo que rodeas arriba revive abajo.
- **La gema:** bajo la cueva, a oscuras: losetas que se hunden, un brote y cuatro flores en un solo círculo.

**Nivel 4, el ciervo guardián [Hecho; falta que Arnau lo pruebe]:** no se le pega nunca. Ocho pasos:
1. *Engañarlo* para que se enganche en un tronco y rodearlo (dos veces).
2. *La esfera:* se cubre de cristal y se aparta; una flor presta la luz y salen tres erizos gigantes **corruptos** (primero uno, luego dos). Al vencerlos queda el erizo sano, que huye. Después embiste levantando ondas de púas y se le rodea dos veces.
3. *Falso final y hoja:* parece curado y hace brotar una planta con una hoja, que es su regalo. Al cogerla, una raíz lo atrapa, el claro se llena de zarza y se vuela de tocón en tocón para regar las tres raíces rojas que lo sujetan.
4. *Último círculo*, sin ataques.

Si mueres, repites solo la fase, y las raíces regadas se conservan. **La ayuda (frase y aro) solo sale si se tarda en pillarlo.**

**La flor que da la esfera [Hecho]:** en el nivel 1 la esfera nace de una flor, no de un altar, y es la misma que la presta en el jefe.

**Las gemas [Decidido]:** su camino oculto es un reto largo y difícil. El del nivel 1 está bien como está. El del nivel 2 es ahora una vuelta de unos 60 metros por encima del bosque.

**Alturas legibles:** lo que está más abajo se pierde en la niebla y lo de arriba recibe más sol; la sombra señala dónde vas a caer.

**La salida del nivel 1:** una zarza cierra el paso y solo la retira la flor grande, que bebe de tres capullos. La esfera tiene que despertarlos, cada uno detrás de un peligro, y una raíz de luz enseña cuántos faltan.

**Final del nivel 1:** el tocón crece y te sube directamente, sin que la cámara se vaya a otro sitio. Las copas brotan contigo y el nivel 2 empieza con ese mismo tocón llegando arriba.

## Filosofía de diseño [Decidido]
Las dos claves, que mandan sobre todo lo demás:
1. **Un solo concepto o habilidad por nivel.** Todo el nivel gira en torno a él.
2. **Cuatro pasos** (Hayashida, Super Mario 3D Land): enseñar sin peligro, complicar, dar un giro y hacer que el jugador lo demuestre.

También cuentan:
- **Divertirse es aprender** (Koster): cada tramo da un uso nuevo a la habilidad. Si un tramo no enseña ni pide nada nuevo, se quita o se cambia.
- **Tensión y descanso** (Schell): buen comienzo, picos con respiros en medio y un gran final.
- **Difícil pero amable** (Celeste): márgenes un poco a favor del jugador, sin que se note.
- **Guiar sin decirlo** (guía de Unity): luz, contraste y forma del camino antes que textos.
- **Morir no rompe la inmersión** (Inside): reaparecer es rápido y la música no se corta.
- **La música sale del lugar** (Ori): los instrumentos suenan a los materiales de cada mundo.

**Prueba para cada nivel nuevo, antes de construirlo:** se dice su idea en una frase y se señala qué tramo hace cada uno de los cuatro pasos. Si no se puede, el diseño no está listo.

## Una idea por nivel [Decidido]
Cada nivel gira alrededor de **una sola idea exacta**, como en Mario, y casi siempre es una **capacidad** nueva. Todo lo del nivel (enemigos, trampas, secreto, final) la usa de una forma distinta, en cuatro pasos: se enseña sin peligro, se complica, da un giro y se pone a prueba. Si algo no tiene que ver con la idea, sobra.

**Nivel 1 [Decidido]: la esfera de luz.** El desarrollo «Lleva la luz» quedó aprobado por Arnau en el mapa interactivo: reunir chispas, nacer la luz de la flor, romper el cristal, defenderse, encender runas, alumbrarse en la balsa, dormir los espinos y despertar el bosque.

### Capacidades para los demás mundos [Propuesta]
Ideas por repartir, tres por mundo. Todas se usan con lo que ya hay: inclinar y tocar.

| Mundo | Ideas |
|---|---|
| Nieve | Crecer al rodar como bola de nieve; patinar: la velocidad te protege |
| Desierto | Bola de hierro que pesa; enterrarse bajo la arena |
| Ruinas | Imán que se pega al metal; gancho para balancearse |
| Cristal | Eco que repite lo que hiciste; cambiar de color |
| Lava | Ninguna nueva: todas las anteriores, de dos en dos |

## Reglas de cada nivel
- El guardado es automático e invisible: nada en el suelo ni en pantalla lo anuncia. **[Decidido]**
- Todo integrado en el lugar: ninguna zona de trampas aparte ni suelos rectangulares. Las trampas nacen del propio escenario y se anuncian antes sin hacer daño. **[Decidido]**
- Ninguna pared invisible: los bordes son siempre algo real que se ve antes de tocarlo. **[Decidido]**
- Agua clara con piedras: se pisa. Agua oscura con espuma: hunde. Igual en todos los niveles. **[Decidido]**
- Cada superficie suena distinta al rodar y al caer (tierra, piedra, madera, agua) y cada zona tiene su propio ambiente. En la cueva hay eco; donde manda el peligro, los pájaros callan. **[Decidido]**
- Tono adulto en música y sonido: grave, antiguo, sin melodías alegres ni efectos de dibujos animados. **[Decidido]**
- Recorrido de salida a meta, con puntos de reaparición y vidas ilimitadas; el reloj no se para.
- Escudo de un golpe. Sin escudo, el siguiente impacto te devuelve al último punto.
- Los puntos de reaparición van después de cada reto, no en medio. Si mueres con erizos vivos, vuelve la manada entera.
- **Los erizos aguantan dos golpes de la esfera.** Con el primero pierden las púas y se les escapa la luz por las grietas; con el segundo la sueltan. Atacan de uno en uno y, mientras están mareados, no pinchan. Esa luz cuenta, así que para las tres estrellas hay que vencerlos a todos.
- Las compuertas abiertas quedan a ras del suelo, a la vista: se nota lo que has hecho.
- Puertas que se abren al vencer a los enemigos de la zona o al resolver un puzzle.
- **Tres estrellas:** tiempo, todas las luces y sin perder el escudo ni caer.
- **Estrella rubí:** las tres en la misma partida y con un tiempo más exigente.
- **Una gema** y **una skin secreta** por nivel.
- **Al terminar**, una tarjeta enseña las estrellas y el reto de cada una, el tiempo contando, si es récord y por cuánto, y si tienes o te falta la gema, la skin y el rubí. **[Decidido]**
- **Fantasma** de tu mejor partida. Récords separados para móvil y PC, guardados en el dispositivo.

## Las gemas [Decidido]
Encontrar la ruta oculta no basta: siempre lleva a un reto difícil. Al conseguirla, queda guardada.

## Menú principal [Decidido]
El menú es un mapa 3D: el Gran Árbol, cinco raíces y una tierra al final de cada una. La bola rueda por él como en los niveles.

- **Dos formas de moverse:** inclinar para rodar libre, o tocar una parada y la bola va sola por el camino. Parada en un nivel, el pulso de la mano no la mueve. Tocar otra vez la parada, o "Jugar", entra.
- **Se ve la mejora:** la tierra dormida es gris y está cerrada con zarzas. Al abrirse recupera color con cada nivel, y al liberar al guardián su raíz se vuelve dorada, florece su rama del Árbol y se retiran las zarzas de la siguiente.
- **Las gemas:** cada nivel normal tiene al lado su hueco, vacío o encendido. Al volver con una, vuela por la raíz hasta la puerta, que tiembla y dice cuántas faltan. Arriba siempre se ve la cuenta sobre 10.
- **Flujo:** la primera vez, introducción y nivel 1. Después el juego se abre en el mapa, y todo nivel termina en él.

La puerta está en el centro de la plaza: una puerta circular partida en dos. Por la rendija se intuye un mundo de lava. Con cada gema se enciende un hueco; con las 10, la puerta se abre.

### La sexta raíz [Propuesta]
Detrás de la puerta hay una tierra olvidada, la del fuego: su raíz se cortó y por eso enfermó a las demás. No se destruye, se vuelve a unir. Tres niveles de lava que mezclan lo aprendido y su jefe. Con las 15 gemas, una skin especial.

## Colección de skins [Decidido]
La semilla de la esquina del mapa guarda **20 bolas y 10 estelas**. Hay una bola por parada: escondida en cada nivel y, en los jefes, regalo del guardián. Las que faltan se intuyen por la silueta, con una pista. Las estelas son de partículas y se ganan con retos o secretos. Una bola puede tener cualquier forma y su propio sonido al rodar, pero **nunca cambia el choque**, para que los récords sean justos.

Mientras se prueba el juego, dentro de los niveles se puede abrir la semilla y usar todas. En la versión final no: se quita con `TodasEnLosNiveles` en `Coleccion.cs`. Los modelos salen de `Arte/Bolas` (Blender) con el menú IntrepidBall > Preparar la colección de bolas.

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
1. Introducción, mapa, nivel 1 y nivel 2 del bosque (hechos; falta probarlos en móvil real).
2. Ajustar la jugabilidad.
3. Niveles 3 y 4 del bosque.
4. Rendimiento en móviles modestos (aplazado por Arnau).
5. La puerta y la sexta raíz, colección de skins y guardado completo.
6. Resto de mundos.
