using UnityEngine;

namespace IntrepidBall
{
    /// La bola del jugador: rodar, saltar y rebotar. Los valores se ajustan desde el Inspector.
    [RequireComponent(typeof(Rigidbody))]
    public class Bola : MonoBehaviour
    {
        [Header("Rodar")]
        public float velocidadMaxima = 9f;
        public float aceleracion = 38f;
        public float frenado = 26f;
        [Range(0f, 1f)] public float controlEnElAire = 0.7f;

        [Header("Saltar")]
        public float gravedad = 25f;
        public float alturaSalto = 1.3f;
        [Tooltip("Margen para saltar justo después de salir de un borde")]
        public float margenBorde = 0.1f;
        [Tooltip("Si pulsas un poco antes de tocar el suelo, el salto se guarda este tiempo")]
        public float margenPulsacion = 0.12f;

        [Header("Piezas")]
        public Transform visual;
        public Transform sombra;
        public TrailRenderer estela;
        public Transform escudo;
        [Tooltip("Cuánto crece la bola por cada metro que sube (solo se ve, no cambia el choque)")]
        public float crecePorMetro = 0.13f;
        [Tooltip("Lo mismo al rebotar en saltadores y enemigos: se acerca más a la cámara")]
        public float crecePorMetroRebote = 0.22f;

        public const float Radio = 0.5f;

        /// Dirección pedida por el jugador, de -1 a 1 en cada eje.
        public Vector2 Direccion { get; set; }
        public bool EnSuelo { get; private set; }
        public Vector3 Velocidad => cuerpo.linearVelocity;
        /// Altura del último suelo que pisó.
        public float AlturaSuelo { get; private set; }

        Rigidbody cuerpo;
        float tiempoEnAire, esperaSalto, sinSuelo, sinControl, tam = 1f;
        Vector3 escalaSombra, escalaEscudo;
        bool rebotando;

        void Awake()
        {
            cuerpo = GetComponent<Rigidbody>();
            escalaSombra = sombra.localScale;
            escalaEscudo = escudo.localScale;
        }

        public void PedirSalto() => esperaSalto = margenPulsacion;

        /// Salto grande: saltadores y enemigos pisados.
        public void Rebotar(float altura)
        {
            Vector3 v = cuerpo.linearVelocity;
            v.y = Mathf.Sqrt(2f * gravedad * altura);
            rebotando = true;
            cuerpo.linearVelocity = v;
            esperaSalto = 0f;
            sinSuelo = 0.1f;
            tiempoEnAire = 1f;
            EnSuelo = false;
        }

        public void Empujar(Vector3 velocidad)
        {
            cuerpo.linearVelocity = velocidad;
            sinControl = 0.2f;
            sinSuelo = 0.1f;
        }

        public void Colocar(Vector3 posicion)
        {
            cuerpo.linearVelocity = Vector3.zero;
            cuerpo.position = posicion;
            transform.position = posicion;
            esperaSalto = 0f;
            if (estela != null) estela.Clear();
        }

        void FixedUpdate()
        {
            float dt = Time.fixedDeltaTime;
            sinSuelo -= dt;
            sinControl -= dt;
            esperaSalto -= dt;

            EnSuelo = sinSuelo <= 0f && Physics.SphereCast(transform.position, Radio * 0.8f, Vector3.down,
                out _, Radio * 0.2f + 0.08f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
            if (EnSuelo) rebotando = false;
            tiempoEnAire = EnSuelo ? 0f : tiempoEnAire + dt;

            Vector3 v = cuerpo.linearVelocity;
            if (sinControl <= 0f)
            {
                Vector2 pedido = Vector2.ClampMagnitude(Direccion, 1f) * velocidadMaxima;
                float cambio = pedido.sqrMagnitude > 0.01f ? aceleracion : frenado;
                if (!EnSuelo) cambio *= controlEnElAire;
                Vector2 plano = Vector2.MoveTowards(new Vector2(v.x, v.z), pedido, cambio * dt);
                v.x = plano.x;
                v.z = plano.y;
            }

            v.y -= gravedad * dt;
            if (esperaSalto > 0f && tiempoEnAire <= margenBorde)
            {
                v.y = Mathf.Sqrt(2f * gravedad * alturaSalto);
                esperaSalto = 0f;
                sinSuelo = 0.1f;
                tiempoEnAire = 1f;
            }
            cuerpo.linearVelocity = v;
        }

        void LateUpdate()
        {
            // La forma visible rueda aparte: así una skin puede tener cualquier forma sin cambiar el choque.
            Vector3 v = cuerpo.linearVelocity;
            var plano = new Vector3(v.x, 0f, v.z);
            if (plano.sqrMagnitude > 0.001f)
                visual.Rotate(Vector3.Cross(Vector3.up, plano.normalized),
                    plano.magnitude * Time.deltaTime / Radio * Mathf.Rad2Deg, Space.World);

            // Marca justo debajo: encoge cuando la bola sube.
            bool hay = Physics.Raycast(transform.position, Vector3.down, out RaycastHit suelo, 30f,
                Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
            if (hay && EnSuelo) AlturaSuelo = suelo.point.y;
            float subida = Mathf.Max(0f, transform.position.y - Radio - AlturaSuelo);
            sombra.gameObject.SetActive(hay);
            sombra.position = suelo.point + Vector3.up * 0.03f;
            sombra.localScale = escalaSombra / (1f + suelo.distance * 0.25f);

            // Suavizado: al caer en un suelo de otra altura no cambia de tamaño de golpe.
            tam = Mathf.Lerp(tam, 1f + subida * (rebotando ? crecePorMetroRebote : crecePorMetro), 1f - Mathf.Exp(-14f * Time.deltaTime));
            visual.localScale = Vector3.one * tam;
            escudo.localScale = escalaEscudo * tam;
        }
    }
}
