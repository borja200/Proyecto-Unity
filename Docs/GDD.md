# Circuito Silencioso - Documento de diseño (GDD)

> Título provisional.

## 1. Ficha del juego

| | |
|---|---|
| Título | Circuito Silencioso (provisional) |
| Autor | Borja Abal Dios |
| Género | Sigilo / puzles de acción |
| 2D / 3D | 3D, vista isométrica |
| Plataformas | Windows (opcional: Web) |
| Versión de Unity y pipeline | Unity 6 - URP (plantilla Universal 3D) |
| Público objetivo y PEGI | Jugadores casuales y aficionados al sigilo y los puzles. PEGI 7 (violencia nula; el jugador nunca ataca) |
| Duración de una partida | 20-30 minutos (unos 7-10 minutos por nivel) |
| Repositorio | [github.com/borja200/Proyecto-Unity](https://github.com/borja200/Proyecto-Unity) |
| Página de itch.io | *(pendiente)* |

## 2. Concepto

### Resumen

Un juego de sigilo en 3D isométrico en el que controlas a un pequeño dron infiltrado que debe robar la tarjeta de acceso de cada planta de un edificio corporativo y llegar al ascensor sin que lo detecten las cámaras ni los robots de seguridad.

### Pilares de diseño

1. **Ver y ser visto**: toda la información de detección es visible y fiable. Los conos de visión que se dibujan son exactamente los que detectan, así que si te pillan es por tu culpa, no por el juego.
2. **Planificar antes de actuar**: cada habitación es un pequeño puzle que se resuelve observando las patrullas y eligiendo el momento.
3. **Herramientas que se combinan**: ninguna mecánica resuelve una sala por sí sola; la gracia está en encadenarlas (señuelo + hackeo, camuflaje + conducto...).
4. **Cada planta enseña algo nuevo**: cada nivel introduce una amenaza o herramienta nueva en una situación segura antes de exigirla en una difícil.

### Referencias

- ***Lara Croft GO* / *Hitman GO***: niveles pequeños tipo diorama que se leen de un vistazo y cámara isométrica fija.
- ***Metal Gear Solid* (vista cenital)**: conos de visión, guardias que investigan ruidos y estado de alerta.
- ***Mark of the Ninja***: información de sigilo siempre visible (ondas de sonido, conos de visión) y el uso del ruido como herramienta.
- ***Monaco***: sensación de "golpe" con un objetivo claro y una huida contrarreloj.

### Qué lo hace diferente

El protagonista es un dron: no puede atacar ni noquear a nadie, solo esquivar, engañar y hackear. El sigilo es la única opción, no una alternativa al combate. Además, el camuflaje óptico depende de una batería, un recurso que obliga a decidir cuándo esconderse y cuándo arriesgarse.

## 3. Historia y ambientación

**Premisa**: en un futuro cercano, la corporación Helix guarda en la bóveda de su sede un núcleo de datos con pruebas de sus experimentos ilegales. Un grupo de hackers introduce en el edificio un pequeño dron de mantenimiento reprogramado para robarlo.

**Protagonista**: el dron, apodado **"Chispa"** por el grupo. Su objetivo es subir planta a planta, desde la recepción hasta la bóveda, robar el núcleo de datos y escapar antes de que el edificio se cierre.

**Cómo se cuenta la historia**: con mensajes breves por radio del grupo de hackers al inicio y al final de cada nivel (cuadros de texto en el HUD) y con el propio escenario. El edificio se vuelve más frío y vigilado cuanto más alto subes. No hay cinemáticas.

**Ambientación**: oficinas y laboratorios corporativos limpios, de colores fríos, con iluminación artificial. La sensación buscada es la de tensión contenida: silencio, zumbido de máquinas y el paso mecánico de los robots de seguridad.

## 4. Jugabilidad

### Objetivo

En cada nivel: encontrar y recoger la **tarjeta de acceso** y llegar al **ascensor** sin ser detectado. En el último nivel la tarjeta se sustituye por el **núcleo de datos**, y tras recogerlo hay que llegar al ascensor antes de que termine la cuenta atrás.

### Bucle de juego

```mermaid
flowchart LR
    A[Observar la sala] --> B[Planificar ruta]
    B --> C[Usar herramientas:<br/>hackear, señuelo, camuflaje]
    C --> D[Avanzar a la siguiente sala]
    D --> A
    D --> E[Tarjeta conseguida]
    E --> F[Llegar al ascensor]
```

*Observar → planificar → actuar con las herramientas → avanzar → repetir hasta conseguir la tarjeta y llegar al ascensor.*

### Condiciones de victoria y derrota

- **Victoria de nivel**: entrar en el ascensor con la tarjeta (o el núcleo) en tu poder. Se pasa al siguiente nivel.
- **Victoria del juego**: completar el nivel 3. Se muestra la pantalla de victoria y después los créditos.
- **Derrota**:
  - El **medidor de detección** de una cámara o un guardia se llena por completo (te han visto).
  - En el nivel 3, la **cuenta atrás** de la alarma llega a cero.
- Tras perder aparece la pantalla de derrota, con las opciones de reintentar el nivel o volver al menú principal.

### Progresión

- La dificultad sube planta a planta: primero amenazas estáticas (cámaras), después móviles (robots de patrulla) y por último una presión de tiempo (cuenta atrás).
- Cada mecánica se presenta primero en una sala segura, sin riesgo de detección, y se exige después en salas con vigilancia.
- Al avanzar, el jugador consigue nuevas herramientas: los señuelos en el nivel 2 y el acceso a los conductos.
- Contenido opcional: en cada nivel hay **archivos de datos** escondidos (coleccionables) y se guarda el mejor tiempo y el número de detecciones evitadas.

## 5. Mecánicas

| Mecánica | Descripción | Control | Nivel en el que aparece |
|----------|-------------|---------|-------------------------|
| Hackear terminales | Manteniendo pulsada la tecla junto a un terminal durante 1,5 s, se desactiva una cámara de seguridad durante 8 s o se abre una puerta durante 10 s. Si te alejas, el hackeo se cancela. | Mantener `E` / botón `X` | 1 |
| Recoger objetos | Al pasar por encima se recoge la tarjeta de acceso (necesaria para el ascensor), las baterías (recargan el camuflaje) y los archivos de datos (coleccionables). | Automático | 1 |
| Camuflaje óptico | El dron se vuelve invisible para cámaras y guardias mientras esté quieto. Consume 25 puntos de batería por segundo (máximo 100, unos 4 s). Moverse o agotar la batería lo cancela. | Mantener `Q` / botón `B` | 1 |
| Lanzar señuelos | Se lanza un dispositivo con físicas 3D que hace ruido al chocar. Los guardias que lo oyen dentro de su radio dejan la patrulla y van a investigar. Hay un número limitado por nivel (3 iniciales; se pueden recoger más). | Apuntar con el ratón + clic izquierdo / gatillo derecho | 2 |
| Conductos de ventilación | Rejillas por las que el dron entra y sale en otro punto de la sala o en otra sala. Dentro de un conducto es indetectable. | `E` / botón `X` junto a la rejilla | 2 |
| Láseres de seguridad | Barreras que activan la detección al atravesarlas. Algunas se pueden desactivar desde un terminal; otras se encienden y apagan con un ciclo fijo. | — (obstáculo) | 2 |
| Suelo ruidoso | Placas metálicas que hacen ruido al cruzarlas a velocidad normal y atraen a los guardias. Se pueden cruzar en silencio moviéndose despacio. | Mantener `Shift` / gatillo izquierdo (moverse despacio) | 3 |

**Cómo se combinan:**

- **Señuelo + hackeo**: se lanza un señuelo para alejar a un guardia de un terminal y hackearlo mientras no mira.
- **Hackeo + camuflaje**: si un guardia se acerca mientras hackeas, el camuflaje te mantiene oculto. Pero no puedes moverte, así que hay que elegir bien el sitio.
- **Conductos + señuelos**: un señuelo lanzado nada más salir de un conducto crea la distracción justo donde la necesitas.
- **Suelo ruidoso como señuelo**: en el nivel 3, el ruido de las placas puede usarse a propósito para atraer a un guardia y despejar otra zona.
- **Cuenta atrás + todo lo anterior**: en la huida del nivel 3, moverse despacio o esperar a que la batería se recargue cuesta tiempo, así que el jugador tiene que arriesgar.

**Detección:**

- Las cámaras y los guardias tienen un **cono de visión** (ángulo + distancia + raycast para que las paredes bloqueen la vista). Se representa con una luz Spot que usa *exactamente* los mismos valores.
- Dentro del cono se llena un **medidor de detección**, más rápido cuanto más cerca está el dron. Fuera del cono se vacía poco a poco. Si se llena, el jugador pierde.
- Valores iniciales (se ajustarán en las pruebas): velocidad del dron 4 m/s (2 m/s en modo silencioso), cono de cámara de 60° y 8 m, cono de guardia de 70° y 10 m, radio de audición del señuelo de 7 m.

**Comportamiento de los guardias (máquina de estados):**

`Patrulla` → (oye ruido) → `Investigar` (va al punto del ruido con NavMesh y mira alrededor) → (no encuentra nada) → `Volver a patrulla`.
Desde cualquier estado → (ve al dron) → `Alerta` (se llena el medidor y el guardia se gira hacia él) → (el medidor se llena) → derrota; (el dron escapa) → `Investigar` en su última posición conocida.


## 6. Controles

| Acción | Teclado y ratón | Mando |
|--------|-----------------|-------|
| Moverse | `W` `A` `S` `D` / flechas | Joystick izquierdo |
| Moverse despacio (silencioso) | Mantener `Shift` | Mantener gatillo izquierdo |
| Hackear un terminal | Mantener `E` | Mantener botón `X` |
| Entrar o salir de un conducto | `E` junto a la rejilla | Botón `X` |
| Camuflaje óptico | Mantener `Q` | Mantener botón `B` |
| Apuntar y lanzar un señuelo | Ratón + clic izquierdo | Joystick derecho + gatillo derecho |
| Pausa | `Esc` | `Start` |

**Cómo se enseñan los controles** *(previsto)*: cada herramienta se presenta en una sala segura con una indicación en pantalla de su tecla o botón. Junto a terminales y rejillas aparece un aviso de interacción ("Mantén E para hackear"). Los controles también se pueden consultar desde el menú de pausa.

## 7. Niveles

> Diseño previsto. Los mapas se añadirán a `Docs/img` cuando estén montados.

### Nivel 1: Recepción

- **Objetivo**: recoger la tarjeta de acceso y llegar al ascensor.
- **Qué aporta**: es el nivel de aprendizaje. Presenta las cámaras de seguridad (amenaza estática), el hackeo de terminales, el camuflaje óptico y la recogida de objetos.
- **Escena de Unity**: *(pendiente)*
- **Duración y dificultad**: 7-10 minutos. Es el más fácil.
- **Contenido opcional**: archivos de datos escondidos.

### Nivel 2: Oficinas y laboratorios

- **Objetivo**: recoger la tarjeta de acceso y llegar al ascensor.
- **Qué aporta**: aparecen los robots de patrulla (amenaza móvil) y las herramientas para burlarlos: señuelos, conductos de ventilación y láseres de seguridad.
- **Escena de Unity**: *(pendiente)*
- **Duración y dificultad**: 7-10 minutos. Dificultad media.
- **Contenido opcional**: archivos de datos escondidos.

### Nivel 3: La bóveda

- **Objetivo**: robar el núcleo de datos y llegar al ascensor antes de que termine la cuenta atrás.
- **Qué aporta**: el suelo ruidoso y la presión de tiempo de la cuenta atrás, que obliga a combinar todas las herramientas anteriores.
- **Escena de Unity**: *(pendiente)*
- **Duración y dificultad**: 7-10 minutos. Es el más difícil.
- **Contenido opcional**: archivos de datos escondidos.

En todos los niveles se guarda el mejor tiempo y el número de detecciones evitadas.

## 8. Personajes y enemigos

### Chispa (jugador)

- Dron de mantenimiento reprogramado. No puede atacar.
- Velocidad: 4 m/s, o 2 m/s en modo silencioso.
- Batería de camuflaje: 100 puntos. El camuflaje consume 25 por segundo y se recarga con las baterías que hay por el nivel.
- No tiene vida: si un medidor de detección se llena, la partida termina.
- Herramientas: hackeo y camuflaje desde el nivel 1; señuelos (3 iniciales) y conductos desde el nivel 2.

### Cámara de seguridad

- **Qué hace**: vigila una zona con un cono de visión de 60° y 8 m, girando 35° a cada lado con una pausa en los extremos.
- **Comportamiento**: si ve al dron, deja de girar y llena su medidor de detección (entre 0,5 s de cerca y 2 s de lejos). Si lo pierde de vista, el medidor se vacía en 3 s.
- **Cómo se evita**: esquivando su cono, con el camuflaje o hackeando su terminal, que la apaga durante 8 s.
- **Niveles**: 1, 2 y 3.

### Robot guardia

- **Qué hace**: patrulla una ruta con un cono de visión de 70° y 10 m, y oye los ruidos en un radio de 7 m.
- **Comportamiento**: máquina de estados (ver el apartado 5): `Patrulla` → `Investigar` → `Volver a patrulla`, y `Alerta` al ver al dron. Se mueve con NavMesh.
- **Cómo se evita**: con el camuflaje, distrayéndolo con señuelos o con el suelo ruidoso, o usando los conductos.
- **Niveles**: 2 y 3.

### Obstáculos

- **Láseres de seguridad**: activan la detección al cruzarlos. Algunos se apagan desde un terminal y otros siguen un ciclo fijo. Niveles 2 y 3.
- **Suelo ruidoso**: hace ruido si se cruza a velocidad normal y atrae a los guardias. Nivel 3.
- **Puertas**: se abren durante 10 s al hackear su terminal. Todos los niveles.

## 9. Interfaz y flujo de pantallas

### Diagrama de flujo

```mermaid
flowchart LR
    M[Menú principal] --> N1[Nivel 1]
    M --> O[Opciones]
    M --> C[Créditos]
    M --> S[Salir]
    N1 --> N2[Nivel 2] --> N3[Nivel 3] --> V[Victoria] --> C
    N1 & N2 & N3 -->|Esc| P[Pausa]
    P --> O
    P -->|Volver al menú| M
    N1 & N2 & N3 -->|Detectado / tiempo agotado| D[Derrota]
    D -->|Reintentar| N1
    D -->|Volver al menú| M
    V -->|Volver al menú| M
    C --> M
```

*Al reintentar desde la derrota se repite el nivel en el que se ha perdido.*

### HUD

*(Previsto; se añadirá un boceto.)*

- Batería del camuflaje.
- Señuelos restantes.
- Indicador de tarjeta (o núcleo) conseguida.
- Medidor de detección sobre cada cámara o guardia que está viendo al dron.
- Cuenta atrás en el nivel 3.
- Mensajes de radio al inicio y al final de cada nivel.
- Aviso de interacción junto a terminales y rejillas.

### Menús

- **Menú principal**: Jugar, Opciones, Créditos y Salir.
- **Pausa**: Continuar, Opciones y Volver al menú principal. Detiene el juego con `Time.timeScale = 0`.
- **Opciones**: volumen de la música y de los efectos por separado. *(Opciones extra pendientes.)*
- **Victoria y derrota**: Reintentar o jugar de nuevo, y Volver al menú principal.
- **Créditos**: autor y recursos de terceros. También se muestran al terminar el juego.

## 10. Dirección de arte

- **Estilo visual**: 3D *low poly* de ciencia ficción con texturas sencillas.
- **Paleta**: colores fríos (azules, grises y blancos) en el escenario. Rojo para las amenazas y la detección, y cian para el dron y los elementos con los que se interactúa.
- **Tipografías**: *(pendiente)*
- **Tablero de referencias**: *(pendiente)*
- **Coherencia**: los modelos son de un único autor, Quaternius (*Modular Sci-Fi MegaKit* y *Sci-Fi Essentials Kit*), que comparten estilo, nivel de detalle y texturas.

## 11. Sonido y música

*(Pendiente, hito 4.)*

- **Estilo musical**: electrónica ambiental y tensa, acorde con el silencio del edificio.
- **Organización prevista**: un Audio Mixer con un grupo para la música y otro para los efectos, controlados desde el menú de opciones.
- **Pistas de música**: *(pendiente)*
- **Efectos de sonido**: *(pendiente)*

## 12. Efectos visuales y game feel

- **Cámara**: ortográfica con ángulo isométrico fijo (35,26° de inclinación y 45° de giro). Sigue al dron con suavizado para que el jugador vea siempre la sala completa en la que está. *(Pendiente: límites de la sala, sacudida al ser detectado y cambios de zoom.)*
- **Iluminación**: los conos de visión se representan con luces Spot que usan los mismos valores que la detección. *(Resto pendiente, hito 5.)*
- **Efectos visuales y de partículas**: *(pendiente, hito 5)*
- **Técnicas de game feel**: *(pendiente, hito 5)*

## 13. Recursos de terceros

| Recurso | Tipo | Autor | Licencia | Enlace | Dónde se usa |
|---------|------|-------|----------|--------|--------------|
| Modular Sci-Fi MegaKit (Standard) | Modelos 3D y texturas | Quaternius | CC0 1.0 | [quaternius.itch.io/modular-sci-fi-megakit](https://quaternius.itch.io/modular-sci-fi-megakit) | Paredes, suelos, puertas, columnas, terminales y props de los niveles |
| Sci-Fi Essentials Kit (Standard) | Modelos 3D y texturas | Quaternius | CC0 1.0 | [quaternius.itch.io/sci-fi-essentials-kit](https://quaternius.itch.io/sci-fi-essentials-kit) | Robots guardia, tarjeta de acceso y mobiliario |

## 14. Declaración de uso de IA

### Herramientas

- **Claude** (Anthropic), desde la aplicación de escritorio Claude Code.

### Para qué se ha usado

| Fecha | Parte del proyecto | Cómo |
|-------|--------------------|------|
| 2026-11-29 | Planificación | Dividir el desarrollo en pasos a partir de este GDD. |
| 2026-11-29 | `CamaraIsometrica.cs` | Código generado por la IA. |
| 2026-11-29 | Montaje de escenas | Instrucciones paso a paso para el editor de Unity. |
| 2026-11-29 | Recursos de terceros | Copiar al proyecto una selección de modelos de los packs de Quaternius y redactar su fila en el apartado 13. |
| 2026-12-04 | GDD | Adaptarlo a la plantilla del curso y redactar un primer borrador de los apartados 6 a 18 a partir del diseño de los apartados 1 a 5. |
| 2026-12-04 | `CreadorSalaPruebas.cs` | Código generado por la IA. |
| 2026-12-04 | Controles | Crear el asset `ControlesSinSenal.inputactions` (mapa `Jugador`) y el script `MovimientoDron.cs`, generado por la IA. |
| 2026-12-23 | Cámara de seguridad | Scripts `ConoVision`, `MedidorDeteccion`, `CamaraSeguridad`, `BarraDeteccion` y `CreadorCamaraSeguridad` (Editor), generados y probados por la IA. |
| 2026-12-23 | Partida, victoria y derrota | Scripts `GestorPartida`, `TarjetaAcceso`, `Ascensor`, `InterfazPartida` y `CreadorObjetivoNivel` (Editor), y la interfaz `Partida.uxml` y `Partida.uss`, generados y probados por la IA. La interfaz es solo código (texto, colores y cajas), sin imágenes. |
| 2026-12-23 | Hackeo | Scripts `Interactuable`, `InteraccionDron`, `Hackeable`, `Terminal`, `PuertaHackeable` y `CreadorHackeo` (Editor), y cambios en `CamaraSeguridad`, `MedidorDeteccion`, `ConoVision` e `InterfazPartida`, generados y probados por la IA. |

### Cambios y problemas

*(Pendiente: qué he cambiado en lo que me ha dado la IA y qué problemas ha habido.)*

### Recursos

No se ha usado IA generativa para ningún recurso gráfico, música, efecto de sonido ni efecto visual. Los modelos son de Quaternius y están hechos a mano.

## 15. Aspectos técnicos

### Estructura del proyecto

```
Assets/
├── _Project/
│   ├── Audio/
│   ├── Input/
│   ├── Materials/
│   ├── Prefabs/
│   ├── Scenes/
│   ├── Scripts/
│   └── UI/
└── ThirdParty/
    ├── Quaternius_SciFiEssentials/
    └── Quaternius_SciFiMegakit/
```

**Escenas**: `prueba` (escena temporal para el prototipo; se eliminará antes de la entrega).

### Arquitectura del código

| Script | Función |
|--------|---------|
| `CamaraIsometrica` | Mantiene el ángulo isométrico y sigue al dron con suavizado en `LateUpdate`. |
| `MovimientoDron` | Mueve al dron con un `CharacterController` a 4 m/s (2 m/s en sigilo), con direcciones relativas a la cámara y aceleración suave. Lee las acciones `Jugador/Mover` y `Jugador/Sigilo`. |
| `ConoVision` | Comprueba si se ve al dron: distancia, ángulo y raycast para las paredes. Ajusta la luz Spot con los mismos valores. Lo reutilizarán los guardias. |
| `MedidorDeteccion` | Llena o vacía el medidor según lo que ve su `ConoVision`, y lanza el evento `DronDetectado` al llenarse. |
| `CamaraSeguridad` | Gira de un lado a otro y se detiene mientras ve al dron. |
| `BarraDeteccion` | Muestra el medidor en una barra sobre la cámara. |
| `CreadorCamaraSeguridad` (Editor) | Añade el menú *Sin Señal > Añadir cámara de seguridad*, que crea el prefab y lo coloca en la escena. No entra en la build. |
| `GestorPartida` | Reglas del nivel: tarjeta, victoria, derrota y reinicio. Es un *singleton* por escena y avisa a los demás con eventos. |
| `TarjetaAcceso` | Tarjeta que se recoge al pasar por encima. |
| `Ascensor` | Salida del nivel. Luz roja sin tarjeta y verde con ella. |
| `InterfazPartida` | Muestra el objetivo, los avisos y la pantalla de victoria o derrota (UI Toolkit). |
| `CreadorObjetivoNivel` (Editor) | Añade el menú *Sin Señal > Añadir objetivo del nivel*, que coloca la partida, la tarjeta y el ascensor. No entra en la build. |
| `InteraccionDron` | Detecta lo que se puede usar cerca del dron y cuenta el tiempo que se mantiene la tecla. |
| `Interactuable` | Clase base de lo que se usa con la tecla de interactuar. La hereda `Terminal`. |
| `Hackeable` | Clase base de lo que se puede hackear. Lleva la cuenta atrás en una corrutina. La heredan `CamaraSeguridad` y `PuertaHackeable`. |
| `Terminal` | Hackea la cámara o la puerta que tenga asignada. |
| `PuertaHackeable` | Puerta corredera que se abre 10 s y no se cierra con el dron debajo. |
| `CreadorHackeo` (Editor) | Añade el menú *Sin Señal > Añadir terminales y puerta* para la sala de pruebas. No entra en la build. |
| `CreadorSalaPruebas` (Editor) | Añade el menú *Sin Señal > Crear sala de pruebas*, que monta la sala de cubos, el dron provisional y la cámara. No entra en la build. |

*(Previsto: una máquina de estados para los guardias.)*

### Paquetes de Unity

- Universal Render Pipeline.
- Input System, para teclado, ratón y mando. Los controles están en `Assets/_Project/Input/ControlesSinSenal.inputactions`, configurado como *project-wide actions*.
- AI Navigation, para el NavMesh de los guardias.
- UI Toolkit, para la interfaz (incluido en Unity).

### Guardado de datos

*(Previsto)*: las opciones, el mejor tiempo de cada nivel y las detecciones evitadas, con `PlayerPrefs`.

### Problemas técnicos y errores conocidos

*(Ninguno por ahora.)*

## 16. Diario de desarrollo

### 2026-10-09

- Creación del repositorio en GitHub.

### 2026-10-16

- Primera versión del GDD: concepto, historia, jugabilidad y mecánicas.

### 2026-10-23

- Cambio del nombre del repositorio a "Sin Señal".

### 2026-11-08

- Proyecto base de Unity 6 con la plantilla Universal 3D (URP) y `.gitignore` de Unity.

### 2026-11-29

- Se crea la rama `Dev` para el desarrollo y se pone al día con `main`.
- Estructura de carpetas en `Assets/_Project`.
- Cámara isométrica (`CamaraIsometrica.cs`).
- Se añaden los packs de modelos de Quaternius en `Assets/ThirdParty`.
- Escena de pruebas para el prototipo.
- **Decisión**: hacer primero el prototipo con cubos y dejar los modelos para el montaje de los niveles, para comprobar que las mecánicas funcionan antes de decorar.

### 2026-12-04

- Revisión del enunciado y de la rúbrica.
- El GDD pasa a `Docs/GDD.md` con los 18 apartados de la plantilla y la declaración de uso de IA.
- Botón de editor para crear la sala de pruebas.
- Movimiento del dron y controles del juego con el Input System.

### 2026-12-23

- Cámara de seguridad: cono de visión, medidor de detección y barra.
- Tarjeta de acceso, ascensor y pantallas de victoria y derrota: primera versión que se puede ganar y perder.
- Hackeo de cámaras y puertas desde terminales, con aviso y barra de progreso.
- **Problema**: al probarlo, el dron podía quedarse encerrado en el ascensor si entraba sin la tarjeta. Se ha puesto un terminal también por dentro.
- **Decisión**: hacer la interfaz con UI Toolkit, que separa la estructura (UXML) del estilo (USS).
- **Decisión**: separar el cono de visión y el medidor de la cámara, para usarlos también en los guardias.

## 17. Pruebas con jugadores

*(Pendiente, hito 5: al menos 3 personas.)*

| Persona | Versión | Qué ha observado | Cambios hechos |
|---------|---------|------------------|----------------|
| | | | |

## 18. Postmortem

*(Pendiente, hito 6.)*
