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
        [Range(60f, 90f)] public float inclinacion = 77f;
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

        [Header("Mapa")]
        [Tooltip("0 = distancia fija. Si no, la cámara se aleja con lo que tiene que enseñar")] public float proporcion;

        /// Encuadre obligado: a qué mira y cuántos metros de alto se ven.
        public (Vector3 foco, float alto)? Toma { get; set; }

        [System.NonSerialized] public float lentitudToma = 0.3f;

        /// Salta al encuadre de golpe, sin recorrido.
        public void Cortar()
        {
            velocidad = Vector3.zero;
            velocidadAlto = velocidadLado = 0f;
            alto = AltoDeseado();
            foco = Destino();
            Situar();
        }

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

        /// En una escena animada la cámara mira a este punto en vez de a la bola.
        public Vector3? Mirar { get; set; }

        public Vector3 Foco => foco;
        public float Alto => alto;
        float vuelta = -1f, segundosVuelta;
        Vector3 desde;
        float hasta = 7f;

        /// Al terminar recorre el nivel hacia atrás, hasta el principio.
        public void Volver(Vector3 principio, float segundos, float metros = 7f)
        {
            hasta = metros;
            desde = principio;
            segundosVuelta = segundos;
            vuelta = 0f;
        }

        /// Después de recorrer el nivel, otra vez con la bola, de golpe.
        public void Regresar(Vector3 donde)
        {
            vuelta = -1f;
            Mirar = new Vector3(0f, donde.y - 0.5f, donde.z + 1.5f);
            Cortar();
        }

        void LateUpdate()
        {
            if (vuelta >= 0f)
            {
                vuelta = Mathf.Min(1f, vuelta + Time.deltaTime / segundosVuelta);
                float k = vuelta * vuelta * (3f - 2f * vuelta);
                foco = new Vector3(Mathf.Lerp(foco.x, 0f, 0.05f), Mathf.Lerp(foco.y, 1f, 0.05f), Mathf.Lerp(desde.z, hasta, k));
                Situar();
                return;
            }
            alto = Mathf.SmoothDamp(alto, AltoDeseado(), ref velocidadAlto, Toma.HasValue ? lentitudToma : 0.35f);
            Vector3 destino = Destino();
            float lado = Mathf.SmoothDamp(foco.x, destino.x, ref velocidadLado, Toma.HasValue ? lentitudToma : suavidadLateral);
            foco = Vector3.SmoothDamp(foco, destino, ref velocidad, Toma.HasValue ? lentitudToma : EnSala || Mirar.HasValue && proporcion > 0f ? 0.35f : suavidad);
            // Pase lo que pase, la bola nunca se sale por los lados.
            float margen = alto * camara.aspect * 0.5f - 2f, x = bola.transform.position.x;
            foco.x = Mirar.HasValue || Toma.HasValue ? lado : Mathf.Clamp(lado, x - margen, x + margen);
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
            if (Toma.HasValue) return Toma.Value.alto;
            float normal = Mathf.Max(altoMinimo, anchoMinimo / camara.aspect);
            return EnSala ? Mathf.Max(normal, sala.size.z, sala.size.x / camara.aspect) : normal;
        }

        Vector3 Destino()
        {
            if (Toma.HasValue) return Toma.Value.foco;
            if (Mirar.HasValue) return Mirar.Value;
            if (EnSala) return new Vector3(sala.center.x, bola.AlturaSuelo, sala.center.z);
            Vector3 p = bola.transform.position;
            // En el mapa se queda más centrada: así se ve entera la tierra en la que estás.
            if (proporcion > 0f) return new Vector3(p.x * 0.55f, bola.AlturaSuelo, p.z + bola.Velocidad.z * adelanto + alto * bolaAbajo);
            bool fuera = Mathf.Abs(p.x) > medioCamino || Time.time < ladoHasta;
            return new Vector3(
                fuera ? p.x + bola.Velocidad.x * adelantoLateral : Mathf.Clamp(p.x, -0.7f, 0.7f),
                // Sigue la altura del suelo, no la de la bola: por eso se acerca a la cámara al saltar.
                bola.AlturaSuelo,
                p.z + bola.Velocidad.z * adelanto + alto * bolaAbajo);
        }

        float temblor;
        /// Sacudida breve: algo grande ha caído cerca.
        public void Temblar(float metros) => temblor = Mathf.Max(temblor, metros);

        void Situar()
        {
            float lejos = proporcion > 0f ? alto * proporcion : distancia;
            camara.fieldOfView = 2f * Mathf.Atan(alto * 0.5f / lejos) * Mathf.Rad2Deg;
            Quaternion giro = Quaternion.Euler(inclinacion, 0f, 0f);
            temblor = Mathf.MoveTowards(temblor, 0f, Time.deltaTime * 0.9f);
            Vector3 t = new Vector3(Mathf.PerlinNoise(Time.time * 22f, 0f) - 0.5f, 0f, Mathf.PerlinNoise(0f, Time.time * 22f) - 0.5f) * temblor;
            transform.SetPositionAndRotation(foco + t - giro * Vector3.forward * lejos, giro);
        }
    }
}
