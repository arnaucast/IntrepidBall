using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

namespace IntrepidBall
{
    /// Controles. PC: teclado y ratón. Móvil: inclinar y tocar; si no hay sensor, arrastrar el dedo.
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    [RequireComponent(typeof(Bola))]
    public class EntradaJugador : MonoBehaviour
    {
        [Header("Inclinación (1 = 90 grados)")]
        [Tooltip("Inclinación que se ignora, para que la bola pueda quedarse quieta")]
        public float zonaMuerta = 0.03f;
        [Tooltip("Inclinación para ir a tope. Menos = más sensible (0,25 son unos 15 grados)")]
        public float inclinacionMaxima = 0.25f;
        [Tooltip("Más de 1 = más precisión con inclinaciones pequeñas")]
        public float curva = 1.2f;
        [Tooltip("Cuánto se filtra el temblor de la mano. Más = responde antes")]
        public float respuesta = 25f;
        [Tooltip("Segundos con dos dedos en la pantalla para fijar la postura")]
        public float segundosCalibrar = 0.5f;

        [Tooltip("Tumbado, cuánto se multiplica lo que inclinas a los lados: con los brazos en alto cuesta mucho más")]
        public float ayudaLados = 2.2f;

        [Header("Arrastrar el dedo")]
        [Tooltip("Recorrido del dedo para ir a tope, como parte del ancho de la pantalla")]
        public float recorridoDedo = 0.16f;

        // Se conserva al repetir el nivel: no hay que calibrar en cada intento.
        static float giro0, cabeceo0; // cómo tenías el móvil al centrar, en radianes
        static Quaternion postura0 = Quaternion.identity;
        // Tumbado: con qué gesto vas a los lados (volcar el móvil o girarlo como un volante) y si hace falta menos inclinación.
        static bool volante, tumbado;
        static float signoX = 1f, signoY = 1f;
        static bool calibrado, explicado;

        Bola bola;
        Vector3 suma, filtrada;
        float conDos, gestoDesde, toque1, girado;
        int muestras, gesto;
        bool pausa;

        int dedo = -1;
        Vector2 dedoInicio;
        float dedoDesde;
        bool dedoArrastra;

        void Awake() => bola = GetComponent<Bola>();

        void OnDisable()
        {
            if (bola != null) bola.Direccion = Vector2.zero;
        }

        /// Al borrar los datos se vuelve a explicar todo desde el principio.
        public static void Olvidar() => calibrado = explicado = false;

        void Update()
        {
            if (Dispositivo.Girado) return; // el juego está en pausa
            if (Juego.Instancia.marcador.Coleccion) { Elegir(); return; }
            if (Dispositivo.Movil) Movil();
            else Pc();
        }

        /// Con el menú de bolas abierto solo cuentan los toques.
        void Elegir()
        {
            Marcador m = Juego.Instancia.marcador;
            dedo = -1;
            if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame) { m.CerrarColeccion(); return; }
            if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame) { m.Pulsar(Mouse.current.position.ReadValue()); return; }
            if (Dispositivo.Movil && Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasPressedThisFrame) m.Pulsar(Touchscreen.current.primaryTouch.position.ReadValue());
        }

        void Aplicar(Vector2 direccion, bool saltar, bool mantener)
        {
            bola.Planear = mantener;
            if (Juego.Instancia.EnEscena) return; // manda la escena
            if (Juego.Instancia.mapa != null)
            {
                Vector2? m = Juego.Instancia.mapa.Mandar(direccion);
                if (!m.HasValue) return; // va sola
                direccion = m.Value;
            }
            if (Juego.Instancia.Terminado)
            {
                bola.Direccion = Vector2.zero;
                if (!saltar) return;
                if (Juego.Instancia.PuedeRepetir) Juego.Instancia.Seguir();
                else { Juego.Instancia.Prisa(); Juego.Instancia.marcador.panelFinal.Acabar(); }
                return;
            }
            bola.Direccion = direccion;
            if (saltar) bola.PedirSalto();
        }

        // ---------- PC ----------

        void Pc()
        {
            Keyboard t = Keyboard.current;
            Vector2 d = Vector2.zero;
            if (t != null)
            {
                if (t.wKey.isPressed || t.upArrowKey.isPressed) d.y += 1f;
                if (t.sKey.isPressed || t.downArrowKey.isPressed) d.y -= 1f;
                if (t.dKey.isPressed || t.rightArrowKey.isPressed) d.x += 1f;
                if (t.aKey.isPressed || t.leftArrowKey.isPressed) d.x -= 1f;
                if (t.mKey.wasPressedThisFrame) Juego.Instancia.marcador.CambiarSonido();
                if (t.rKey.wasPressedThisFrame) { Juego.Instancia.Reiniciar(); return; }
                if (t.escapeKey.wasPressedThisFrame && Juego.Instancia.introduccion != null) { Juego.Instancia.introduccion.Saltar(); return; }
                if (t.escapeKey.wasPressedThisFrame && Juego.Instancia.mapa != null) Juego.Instancia.mapa.Preguntar(false);
                if (t.escapeKey.wasPressedThisFrame && Juego.Instancia.mapa == null) { Juego.Instancia.Ir(Progreso.EscenaMapa); return; }
                if (Juego.Instancia.mapa != null && (t.enterKey.wasPressedThisFrame || t.spaceKey.wasPressedThisFrame) && Juego.Instancia.mapa.Jugar()) return;
            }
            bool clic = Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;
            if (clic && Juego.Instancia.marcador.Pulsar(Mouse.current.position.ReadValue())) return;
            Aplicar(d, clic || (t != null && t.spaceKey.wasPressedThisFrame),
                Mouse.current != null && Mouse.current.leftButton.isPressed || t != null && t.spaceKey.isPressed);
        }

        // ---------- Móvil ----------

        void Movil()
        {
            EstadoSensor sensor = Dispositivo.Sensor;
            if (sensor == EstadoSensor.Esperando) return; // aún no ha tocado "Jugar"
            bool inclinar = sensor == EstadoSensor.Funciona;
            if (!inclinar && !explicado)
            {
                explicado = true;
                Juego.Instancia.marcador.Avisar("Arrastra el dedo para rodar. Toca para saltar", 5f);
            }

            if (inclinar && Centrar()) return;

            bool saltar = false, mantener = false;
            Vector2 arrastre = Vector2.zero;
            if (Touchscreen.current != null)
                foreach (TouchControl toque in Touchscreen.current.touches)
                {
                    int id = toque.touchId.ReadValue();
                    // Mantener: con el móvil inclinado vale cualquier dedo; arrastrando, el segundo.
                    if (toque.press.isPressed && (inclinar || dedo >= 0 && id != dedo)) mantener = true;
                    Vector2 pos = toque.position.ReadValue();
                    if (toque.press.wasPressedThisFrame)
                    {
                        Marcador m = Juego.Instancia.marcador;
                        bool espera = !inclinar && Juego.Instancia.mapa != null && !Juego.Instancia.mapa.EsBoton(pos) && !m.TocaSonido(pos);
                        if (!espera && m.Pulsar(pos)) return;
                        if (m.TocaCentrar(pos)) { PlayerPrefs.DeleteKey("tumbado2"); calibrado = false; return; } // vuelve a enseñarlo todo
                        if (inclinar || dedo >= 0 || Juego.Instancia.Terminado) saltar = conDos <= 0f; // con el dedo, el segundo salta
                        else
                        {
                            dedo = id;
                            dedoInicio = pos;
                            dedoDesde = Time.unscaledTime;
                            dedoArrastra = false;
                        }
                    }
                    else if (id == dedo)
                    {
                        float recorrido = Screen.width * recorridoDedo;
                        Vector2 d = pos - dedoInicio;
                        if (d.magnitude > recorrido * 0.25f) dedoArrastra = true;
                        if (toque.press.isPressed)
                        {
                            if (dedoArrastra) arrastre = Vector2.ClampMagnitude(d / recorrido, 1f);
                            // El centro sigue al dedo: cambiar de sentido es inmediato.
                            if (d.magnitude > recorrido) dedoInicio = pos - d.normalized * recorrido;
                        }
                        else
                        {
                            if (!dedoArrastra && Time.unscaledTime - dedoDesde < 0.3f) saltar = Juego.Instancia.mapa == null || !Juego.Instancia.marcador.Pulsar(pos); // toque corto
                            dedo = -1;
                        }
                    }
                }

            Aplicar(inclinar ? Inclinacion() : arrastre, saltar, mantener);
        }

        /// Giro de lado y cabeceo del móvil. Por ángulos y no por la rotación más corta: así también vale
        /// tumbado con la pantalla hacia el suelo, donde esa rotación se vuelve loca.
        static float Giro(Vector3 g) => Mathf.Asin(Mathf.Clamp(g.x, -1f, 1f));
        static float Cabeceo(Vector3 g) => Mathf.Atan2(g.y, -g.z);

        /// Cuánto has girado el móvil como un volante desde que centraste, en radianes. Hacia la derecha, positivo.
        static float Volante()
        {
            Quaternion d = Quaternion.Inverse(postura0) * Dispositivo.Postura;
            return -Mathf.DeltaAngle(0f, 2f * Mathf.Atan2(d.z, d.w) * Mathf.Rad2Deg) * Mathf.Deg2Rad;
        }

        static Vector2 Apartado(Vector3 g)
        {
            g.Normalize();
            float cabeceo = Mathf.DeltaAngle(cabeceo0 * Mathf.Rad2Deg, Cabeceo(g) * Mathf.Rad2Deg) * Mathf.Deg2Rad;
            // Con el móvil casi de canto el cabeceo no se mide bien: cuenta menos.
            return new Vector2(Mathf.Sin(Giro(g) - giro0), Mathf.Sin(Mathf.Clamp(cabeceo, -1.5f, 1.5f)) * new Vector2(g.y, g.z).magnitude);
        }

        /// Mide cuánto te has apartado de la postura con la que sujetabas el móvil al centrar.
        Vector2 Inclinacion()
        {
            filtrada = Vector3.Lerp(filtrada, Dispositivo.Gravedad, 1f - Mathf.Exp(-respuesta * Time.unscaledDeltaTime));
            Vector2 a = Apartado(filtrada);
            if (volante) a.x = girado = Mathf.Lerp(girado, Mathf.Sin(Mathf.Clamp(Volante(), -1.5f, 1.5f)), 1f - Mathf.Exp(-respuesta * Time.unscaledDeltaTime));
            Vector2 plano = Vector2.Scale(a, new Vector2(signoX, signoY));
            if (tumbado) plano.x *= ayudaLados;
            float fuerza = Mathf.Clamp01((plano.magnitude - zonaMuerta) / (inclinacionMaxima - zonaMuerta));
            return plano.normalized * Mathf.Pow(fuerza, curva);
        }

        /// Dos dedos a la vez fijan la postura en cualquier momento. Al entrar es lo primero que se hace, en pausa.
        /// Devuelve true mientras el panel manda.
        bool Centrar()
        {
            Juego j = Juego.Instancia;
            if (j.Terminado) return false;
            PistaCalibrar panel = j.marcador.calibrar;
            Vector3 g = Dispositivo.Gravedad;
            int dedos = 0;
            if (Touchscreen.current != null)
                foreach (TouchControl toque in Touchscreen.current.touches)
                {
                    if (!toque.press.isPressed) continue;
                    dedos++;
                    if (!toque.press.wasPressedThisFrame) continue;
                    // Jugando, el segundo dedo tiene que llegar casi a la vez que el primero.
                    if (dedos == 1 && conDos <= 0f) toque1 = Time.unscaledTime;
                }
            bool primera = PlayerPrefs.GetInt("sabe.centrar", 0) == 0;

            if (gesto == 0)
            {
                bool juntos = calibrado ? dedos >= 2 && (conDos > 0f || Time.unscaledTime - toque1 < 0.2f) : dedos >= 2;
                if (juntos)
                {
                    if (conDos <= 0f) { suma = Vector3.zero; muestras = 0; }
                    suma += g;
                    muestras++;
                    conDos += Time.unscaledDeltaTime;
                    if (conDos >= segundosCalibrar && muestras > 0)
                    {
                        Fijar((suma / muestras).normalized);
                        conDos = 0.001f; // hasta que levantes los dedos no vuelve a contar
                        toque1 = -9f;
                        suma = Vector3.zero;
                        muestras = -100000;
                    }
                }
                else if (dedos == 0) conDos = 0f;
            }

            if (gesto > 0) Aprender(panel);
            else if (!calibrado)
                panel.Mostrar(primera ? "Ponte cómodo" : "¿Listo?",
                    primera ? "Sentado, de pie o tumbado: como quieras jugar.\nToca con dos dedos a la vez y mantén." : "Toca con dos dedos a la vez\npara centrar el móvil.",
                    0, Mathf.Clamp01(conDos / segundosCalibrar));

            bool manda = !calibrado || gesto > 0;
            if (manda) { Time.timeScale = 0f; pausa = true; bola.Direccion = Vector2.zero; }
            else if (pausa)
            {
                pausa = false;
                Time.timeScale = 1f;
                panel.Cerrar();
                Sonido.Tocar(Efecto.Runa, 0.6f, 1.3f);
                PlayerPrefs.SetInt("sabe.centrar", 1);
                PlayerPrefs.Save();
                j.marcador.Avisar(primera ? "¿Cambias de postura? Dos dedos a la vez y se vuelve a centrar" : "Inclina para rodar y toca para saltar", primera ? 6f : 3f);
            }
            return manda;
        }

        void Fijar(Vector3 g)
        {
            bool avisa = calibrado;
            filtrada = g;
            giro0 = Giro(g);
            cabeceo0 = Cabeceo(g);
            postura0 = Dispositivo.Postura;
            girado = 0f;
            tumbado = volante = false;
            signoX = signoY = 1f;
            calibrado = true;
            if (g.z > 0.25f)
            {
                // La pantalla mira hacia el suelo: estás tumbado. Cada uno inclina a su manera, así que la primera vez se pregunta.
                tumbado = true;
                int sabe = PlayerPrefs.GetInt("tumbado2", 0);
                if (sabe == 0) { gesto = 1; gestoDesde = 0f; return; }
                signoX = (sabe & 1) != 0 ? 1f : -1f;
                signoY = (sabe & 2) != 0 ? 1f : -1f;
                volante = (sabe & 8) != 0;
            }
            if (!avisa) return;
            Sonido.Tocar(Efecto.Runa, 0.6f, 1.3f);
            Juego.Instancia.marcador.Avisar("Centrado", 1.2f);
        }

        /// Tumbado: inclinas hacia la derecha y hacia arriba como te salga, y el juego se queda con tu manera.
        void Aprender(PistaCalibrar panel)
        {
            filtrada = Vector3.Lerp(filtrada, Dispositivo.Gravedad, 1f - Mathf.Exp(-respuesta * Time.unscaledDeltaTime));
            Vector2 a = Apartado(filtrada);
            // A los lados unos vuelcan el móvil y otros lo giran como un volante: cuenta lo que más hayas movido.
            float v = Mathf.Sin(Mathf.Clamp(Volante(), -1.5f, 1.5f));
            bool gira = gesto == 1 && Mathf.Abs(v) > Mathf.Abs(a.x) * 1.2f;
            float este = gesto == 1 ? (gira ? v : a.x) : a.y, otro = gesto == 1 ? a.y : a.x;
            bool vale = Mathf.Abs(este) > (gesto == 1 ? 0.12f : 0.16f) && Mathf.Abs(este) > Mathf.Abs(otro) * 1.2f;
            gestoDesde = vale ? gestoDesde + Time.unscaledDeltaTime : 0f;
            panel.Mostrar("Estás tumbado", gesto == 1 ? "Inclina o gira el móvil, como te salga,\npara que la bola vaya a la derecha." : "Ahora, para que vaya hacia arriba.", gesto, Mathf.Clamp01(gestoDesde / 0.35f));
            if (gestoDesde < 0.35f) return;
            gestoDesde = 0f;
            Sonido.Tocar(Efecto.Luz, 0.6f, gesto == 1 ? 1f : 1.3f);
            if (gesto == 1) { signoX = Mathf.Sign(este); volante = gira; gesto = 2; return; }
            signoY = Mathf.Sign(este);
            gesto = 0;
            PlayerPrefs.SetInt("tumbado2", 4 | (volante ? 8 : 0) | (signoX > 0f ? 1 : 0) | (signoY > 0f ? 2 : 0));
        }

        void Start()
        {
            // Al repetir nivel, el filtro empieza en la postura actual.
            filtrada = Dispositivo.Gravedad;
        }
    }
}
