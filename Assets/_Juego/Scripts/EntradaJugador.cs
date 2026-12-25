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
        [Tooltip("Segundos quieto para fijar la postura")]
        public float segundosCalibrar = 0.6f;

        [Header("Arrastrar el dedo")]
        [Tooltip("Recorrido del dedo para ir a tope, como parte del ancho de la pantalla")]
        public float recorridoDedo = 0.16f;

        // Se conserva al repetir el nivel: no hay que calibrar en cada intento.
        static Quaternion postura = Quaternion.identity;
        static bool calibrado, explicado;

        Bola bola;
        Vector3 suma, filtrada;
        float tiempoQuieto;
        int muestras;

        int dedo = -1;
        Vector2 dedoInicio;
        float dedoDesde;
        bool dedoArrastra;

        void Awake() => bola = GetComponent<Bola>();

        void OnDisable()
        {
            if (bola != null) bola.Direccion = Vector2.zero;
        }

        void Update()
        {
            if (Dispositivo.Girado) return; // el juego está en pausa
            if (Dispositivo.Movil) Movil();
            else Pc();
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
                        if (m.TocaCentrar(pos)) { calibrado = false; tiempoQuieto = 0f; continue; }
                        if (inclinar || dedo >= 0 || Juego.Instancia.Terminado) saltar = true; // con el dedo, el segundo salta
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

        /// Mide cuánto te has apartado de la postura con la que sujetabas el móvil al calibrar.
        Vector2 Inclinacion()
        {
            Vector3 g = Dispositivo.Gravedad;
            if (!calibrado)
            {
                Calibrar(g);
                return Vector2.zero;
            }
            filtrada = Vector3.Lerp(filtrada, g, 1f - Mathf.Exp(-respuesta * Time.unscaledDeltaTime));
            Vector3 v = postura * filtrada;
            var plano = new Vector2(v.x, v.y);
            float fuerza = Mathf.Clamp01((plano.magnitude - zonaMuerta) / (inclinacionMaxima - zonaMuerta));
            return plano.normalized * Mathf.Pow(fuerza, curva);
        }

        void Calibrar(Vector3 g)
        {
            if (muestras == 0 || tiempoQuieto <= 0f || (suma / muestras - g).magnitude > 0.08f)
            {
                suma = Vector3.zero;
                muestras = 0;
                tiempoQuieto = 0f;
            }
            suma += g;
            muestras++;
            tiempoQuieto += Time.unscaledDeltaTime;
            Juego.Instancia.marcador.Avisar("Sujeta el móvil quieto, como quieras jugar", 0.3f);
            if (tiempoQuieto < segundosCalibrar) return;

            filtrada = (suma / muestras).normalized;
            postura = Quaternion.Inverse(Quaternion.FromToRotation(Vector3.back, filtrada));
            calibrado = true;
            muestras = 0;
            Juego.Instancia.marcador.Avisar("¡Listo! Inclina para rodar y toca para saltar", 4f);
        }

        void Start()
        {
            // Al repetir nivel, el filtro empieza en la postura actual.
            filtrada = Dispositivo.Gravedad;
        }
    }
}
