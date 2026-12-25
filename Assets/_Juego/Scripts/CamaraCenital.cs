using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace IntrepidBall
{
    /// Cámara desde arriba. Garantiza que se vea siempre un mínimo de ancho y de alto,
    /// así el camino cabe entero en un móvil en vertical y en un PC en horizontal.
    [RequireComponent(typeof(Camera))]
    public class CamaraCenital : MonoBehaviour
    {
        public Bola bola;
        [Range(60f, 90f)] public float inclinacion = 83f;
        [Tooltip("Más cerca = la bola crece más al saltar")]
        public float distancia = 19f;
        [Tooltip("Metros de mapa que se ven como mínimo")]
        public float anchoMinimo = 12.5f, altoMinimo = 16f;

        [Header("Seguimiento")]
        [Tooltip("Cuánto se adelanta hacia donde vas")]
        public float adelanto = 0.2f;
        [Tooltip("Parte de la pantalla que la bola se sitúa por debajo del centro")]
        [Range(0f, 0.3f)] public float bolaAbajo = 0.14f;
        public float suavidad = 0.16f;

        [Header("Hacia los lados")]
        [Tooltip("A menos de esto del centro es el camino principal: se queda quieta para que se vea entero")]
        public float medioCamino = 5f;
        [Tooltip("Fuera del camino, cuánto se adelanta hacia donde ruedas")]
        public float adelantoLateral = 0.45f;
        public float suavidadLateral = 0.28f;

        Camera camara;
        Vector3 foco, velocidad;
        float alto, velocidadAlto, velocidadLado, salaHasta, ladoHasta;
        Bounds sala;

        void Start()
        {
            camara = GetComponent<Camera>();
            // Los efectos de imagen gastan mucho en móviles modestos.
            if (Dispositivo.Movil) camara.GetUniversalAdditionalCameraData().renderPostProcessing = false;
            alto = AltoDeseado();
            foco = Destino();
            Situar();
        }

        void LateUpdate()
        {
            alto = Mathf.SmoothDamp(alto, AltoDeseado(), ref velocidadAlto, 0.35f);
            Vector3 destino = Destino();
            float lado = Mathf.SmoothDamp(foco.x, destino.x, ref velocidadLado, suavidadLateral);
            foco = Vector3.SmoothDamp(foco, destino, ref velocidad, EnSala ? 0.35f : suavidad);
            // Pase lo que pase, la bola nunca se sale por los lados.
            float margen = alto * camara.aspect * 0.5f - 2f, x = bola.transform.position.x;
            foco.x = Mathf.Clamp(lado, x - margen, x + margen);
            Situar();
        }

        bool EnSala => Time.time < salaHasta && Time.time >= ladoHasta;

        /// Lo llama la zona de una sala mientras la bola está dentro: se ve la sala entera.
        public void VerSala(Bounds limites)
        {
            sala = limites;
            salaHasta = Time.time + 0.15f;
        }

        /// Lo llama la entrada de una ruta oculta: la cámara mira hacia el lado antes de que saltes.
        public void MirarAlLado() => ladoHasta = Time.time + 0.15f;

        float AltoDeseado()
        {
            float normal = Mathf.Max(altoMinimo, anchoMinimo / camara.aspect);
            return EnSala ? Mathf.Max(normal, sala.size.z, sala.size.x / camara.aspect) : normal;
        }

        Vector3 Destino()
        {
            if (EnSala) return new Vector3(sala.center.x, bola.AlturaSuelo, sala.center.z);
            Vector3 p = bola.transform.position;
            bool fuera = Mathf.Abs(p.x) > medioCamino || Time.time < ladoHasta;
            return new Vector3(
                fuera ? p.x + bola.Velocidad.x * adelantoLateral : Mathf.Clamp(p.x, -0.7f, 0.7f),
                // Sigue la altura del suelo, no la de la bola: por eso se acerca a la cámara al saltar.
                bola.AlturaSuelo,
                p.z + bola.Velocidad.z * adelanto + alto * bolaAbajo);
        }

        void Situar()
        {
            camara.fieldOfView = 2f * Mathf.Atan(alto * 0.5f / distancia) * Mathf.Rad2Deg;
            Quaternion giro = Quaternion.Euler(inclinacion, 0f, 0f);
            transform.SetPositionAndRotation(foco - giro * Vector3.forward * distancia, giro);
        }
    }
}
