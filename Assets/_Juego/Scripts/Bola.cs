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

        [Header("Planear con la hoja")]
        [Tooltip("Metros por segundo que baja mientras planea")] public float caidaPlaneando = 1.8f;
        public float velocidadPlaneando = 8f;
        [Tooltip("Segundos apoyada en el suelo para que la hoja vuelva a brotar")] public float segundosBrote = 0.35f;
        [Tooltip("La hoja que se abre debajo de la bola. Sin ella no se puede planear")] public Transform hoja;
        [Tooltip("La misma hoja plegada encima de la bola: si la ves, puedes planear")] public Transform plegada;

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
        /// Lo que pisa ahora mismo, y a qué velocidad rueda respecto a ello.
        public Collider Pisado => EnSuelo ? pisado : null;
        public float Rodando => anclada || !enabled ? 0f : new Vector2(cuerpo.linearVelocity.x - arrastre.x, cuerpo.linearVelocity.z - arrastre.z).magnitude;
        public Vector3 Velocidad => cuerpo.linearVelocity;
        /// Altura del último suelo que pisó.
        public float AlturaSuelo { get; private set; }

        /// Botón de salto mantenido: abre la hoja al empezar a caer.
        public bool Planear { get; set; }
        public bool Planeando { get; private set; }
        public bool TieneHoja { get; private set; }

        /// Recoges una hoja: a partir de ahora puedes planear.
        public void DarHoja()
        {
            TieneHoja = conoceHoja = true;
            brote = 0f;
        }

        /// Las zarzas rompen la hoja. Vuelve a brotar al apoyarte en madera, o coges otra al vuelo.
        public void RomperHoja()
        {
            if (!TieneHoja) return;
            TieneHoja = Planeando = false;
            // Un pequeño tirón hacia arriba: da tiempo a ver la siguiente hoja y alcanzarla.
            Vector3 v = cuerpo.linearVelocity;
            if (!EnSuelo) cuerpo.linearVelocity = new Vector3(v.x, 3f, v.z);
            brote = 0f;
            Sonido.Tocar(Efecto.Rasgar, 0.9f);
            Destello.Crear(transform.position, hoja.GetComponentInChildren<Renderer>(true).sharedMaterial);
        }

        /// Corriente de aire: con la hoja abierta sube a esta velocidad.
        public void Elevar(float velocidad) => elevar = Mathf.Max(elevar, velocidad);

        bool conoceHoja;
        float brote, elevar, abierta, lista;
        bool tenia;

        Rigidbody cuerpo;
        float tiempoEnAire, esperaSalto, sinSuelo, sinControl, tam = 1f;
        Vector3 escalaSombra, escalaEscudo;
        bool rebotando;
        Collider pisado;
        Tronco tronco;
        Vector3 arrastre, ancla; // velocidad de lo que te lleva, y el punto donde te has parado encima
        bool anclada;
        Vector3 corriente;
        float velocidadCaida;

        void Awake()
        {
            cuerpo = GetComponent<Rigidbody>();
            escalaSombra = sombra.localScale;
            escalaEscudo = escudo.localScale;
            if (hoja != null) hoja.localScale = Vector3.zero;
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

        /// Se ha salido del camino: cae hacia fuera y ya no vuelve.
        public void Caer(Vector3 lado)
        {
            Vector3 v = cuerpo.linearVelocity;
            cuerpo.linearVelocity = new Vector3(lado.x, v.y, lado.z);
            sinControl = 0.1f;
        }

        /// Agua que arrastra o hiedra que frena: velocidad que se suma mientras estés dentro.
        public void Arrastrar(Vector3 velocidad) => corriente = velocidad;

        /// Deja de responder y se queda flotando con esta velocidad (se hunde, se apaga...).
        public void Soltar(Vector3 velocidad)
        {
            enabled = false;
            cuerpo.linearVelocity = velocidad;
        }

        public void Colocar(Vector3 posicion)
        {
            enabled = true;
            corriente = Vector3.zero;
            elevar = 0f;
            TieneHoja = conoceHoja;
            AlturaSuelo = posicion.y - Radio;
            cuerpo.linearVelocity = Vector3.zero;
            cuerpo.position = posicion;
            transform.position = posicion;
            arrastre = Vector3.zero;
            pisado = null;
            tronco = null;
            anclada = false;
            esperaSalto = 0f;
            if (estela != null) estela.Clear();
            if (TryGetComponent(out Traje traje)) traje.Cortar();
        }

        void FixedUpdate()
        {
            float dt = Time.fixedDeltaTime;
            sinSuelo -= dt;
            sinControl -= dt;
            esperaSalto -= dt;

            bool volaba = !EnSuelo;
            float caida = velocidadCaida;
            bool toca = Physics.SphereCast(transform.position, Radio * 0.8f, Vector3.down, out RaycastHit piso,
                Radio * 0.2f + 0.08f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
            EnSuelo = toca && sinSuelo <= 0f;
            if (EnSuelo) rebotando = false;
            if (EnSuelo && piso.collider != pisado)
            {
                pisado = piso.collider;
                tronco = pisado.GetComponentInParent<Tronco>();
            }
            if (EnSuelo && volaba && caida < -3f) Sonido.Caer(pisado, -caida);
            // Encima de un tronco, rodar se cuenta respecto a él: si no haces nada, te lleva.
            // En el aire se conserva ese impulso: si saltas en la balsa, caes en la balsa.
            bool quieta = Direccion.sqrMagnitude < 0.01f;
            if (EnSuelo)
            {
                arrastre = Vector3.zero;
                if (tronco != null)
                {
                    tronco.Pisar(cuerpo.position);
                    arrastre = tronco.VelocidadEn(cuerpo.position);
                }
            }
            Vector3 suelta = cuerpo.linearVelocity - arrastre;
            suelta.y = 0f;
            if (!EnSuelo || tronco == null || !quieta || corriente != Vector3.zero
                || anclada && (tronco.AMundo(ancla) - cuerpo.position).sqrMagnitude > 0.16f) anclada = false;
            else if (!anclada && suelta.sqrMagnitude < 0.25f)
            {
                anclada = true;
                ancla = tronco.ALocal(cuerpo.position);
            }
            tiempoEnAire = EnSuelo ? 0f : tiempoEnAire + dt;

            Vector3 v = cuerpo.linearVelocity;
            if (conoceHoja && !TieneHoja && EnSuelo && (brote += dt) > segundosBrote) TieneHoja = true;
            bool abre = TieneHoja && Planear && !EnSuelo && sinSuelo <= 0f && v.y < Mathf.Max(0.8f, elevar + 0.5f);
            if (abre && !Planeando) Sonido.Tocar(Efecto.Planear, 0.5f, Random.Range(0.94f, 1.06f));
            Planeando = abre;
            if (sinControl <= 0f)
            {
                Vector2 pedido = Vector2.ClampMagnitude(Direccion, 1f) * (Planeando ? velocidadPlaneando : velocidadMaxima);
                float cambio = pedido.sqrMagnitude > 0.01f ? aceleracion : frenado;
                pedido += new Vector2(arrastre.x + corriente.x, arrastre.z + corriente.z);
                if (anclada)
                {
                    Vector3 d = tronco.AMundo(ancla) - cuerpo.position;
                    pedido += new Vector2(d.x, d.z) * 8f;
                }
                if (!EnSuelo) cambio *= controlEnElAire;
                Vector2 plano = Vector2.MoveTowards(new Vector2(v.x, v.z), pedido, cambio * dt);
                v.x = plano.x;
                v.z = plano.y;
            }

            // Con la hoja abierta baja despacio; dentro de una corriente, sube.
            if (Planeando) v.y = Mathf.MoveTowards(v.y, elevar > 0f ? elevar : -caidaPlaneando, (elevar > 0f ? 22f : 48f) * dt);
            else v.y -= gravedad * dt;
            if (esperaSalto > 0f && tiempoEnAire <= margenBorde)
            {
                v.y = Mathf.Sqrt(2f * gravedad * alturaSalto);
                esperaSalto = 0f;
                sinSuelo = 0.1f;
                tiempoEnAire = 1f;
                Sonido.Tocar(Efecto.Salto, 0.5f, Random.Range(0.95f, 1.08f));
            }
            cuerpo.linearVelocity = v;
            velocidadCaida = v.y;
            corriente = Vector3.zero;
            elevar = 0f;
        }

        /// La bola va subida en la hoja: se ve entera, y la hoja se inclina hacia donde vas.
        void MoverHoja(Vector3 v)
        {
            abierta = Mathf.MoveTowards(abierta, Planeando ? 1f : 0f, Time.deltaTime * 7f);
            hoja.gameObject.SetActive(abierta > 0f);
            // Plegada encima: brota poco a poco en la madera y al estar lista da un botecito.
            if (TieneHoja && !tenia && !Planeando) { lista = 1.45f; Sonido.Tocar(Efecto.Luz, 0.4f, 1.5f); }
            tenia = TieneHoja;
            float quiere = TieneHoja ? 1f : conoceHoja ? 0.6f * Mathf.Clamp01(brote / segundosBrote) : 0f;
            lista = Mathf.MoveTowards(lista, quiere, Time.deltaTime * (TieneHoja ? 2.2f : 9f));
            // Pequeña y a un lado, como un brote: no tapa la bola que hayas elegido.
            plegada.localScale = Vector3.one * (0.62f * lista * (1f - abierta) * tam);
            plegada.localPosition = new Vector3(0.2f, 0.42f, 0.24f) * tam;
            plegada.rotation = Quaternion.Euler(Mathf.Clamp(v.z, -9f, 9f) * -1.6f, 24f + 5f * Mathf.Sin(Time.time * 2.3f), Mathf.Clamp(v.x, -9f, 9f) * 1.6f);
            if (abierta <= 0f) return;
            hoja.localScale = new Vector3(abierta, abierta, 0.4f + 0.6f * abierta) * (0.35f + 0.65f * tam);
            hoja.localPosition = Vector3.down * (0.42f * tam);
            v.y = 0f;
            Quaternion rumbo = v.sqrMagnitude > 1f ? Quaternion.LookRotation(v) : Quaternion.Euler(0f, hoja.eulerAngles.y, 0f);
            Quaternion ladeo = Quaternion.Euler(v.z * 2.2f, 0f, -v.x * 2.8f + Mathf.Sin(Time.time * 5f) * 3f);
            hoja.rotation = Quaternion.Slerp(hoja.rotation, ladeo * rumbo, 1f - Mathf.Exp(-9f * Time.deltaTime));
        }

        void LateUpdate()
        {
            // La forma visible rueda aparte: así una skin puede tener cualquier forma sin cambiar el choque.
            // Solo rueda lo que se mueve respecto a lo que pisa: parada en un tronco, no gira.
            Vector3 v = cuerpo.linearVelocity - arrastre;
            var plano = new Vector3(v.x, 0f, v.z);
            if (plano.sqrMagnitude > 0.001f && !anclada && !Planeando)
                visual.Rotate(Vector3.Cross(Vector3.up, plano.normalized),
                    plano.magnitude * Time.deltaTime / Radio * Mathf.Rad2Deg, Space.World);

            if (hoja != null) MoverHoja(v);

            // Marca justo debajo: encoge cuando la bola sube.
            bool hay = Physics.Raycast(transform.position, Vector3.down, out RaycastHit suelo, 30f,
                Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
            if (hay && EnSuelo) AlturaSuelo = suelo.point.y;
            // En un vuelo largo la cámara baja contigo.
            else if (Planeando) AlturaSuelo = Mathf.Min(AlturaSuelo, transform.position.y - Radio);
            float subida = Mathf.Max(0f, transform.position.y - Radio - AlturaSuelo);
            sombra.gameObject.SetActive(hay);
            sombra.position = suelo.point + Vector3.up * 0.03f;
            // Es lo único que dice dónde vas a caer: que se vea bien también desde arriba.
            sombra.localScale = escalaSombra * (EnSuelo ? 1f : 1.15f) / (1f + suelo.distance * 0.1f);

            // Suavizado: al caer en un suelo de otra altura no cambia de tamaño de golpe.
            tam = Mathf.Lerp(tam, 1f + subida * (rebotando ? crecePorMetroRebote : crecePorMetro), 1f - Mathf.Exp(-14f * Time.deltaTime));
            visual.localScale = Vector3.one * tam;
            escudo.localScale = escalaEscudo * tam;
        }
    }
}
