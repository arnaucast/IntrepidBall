using System.Collections;
using UnityEngine;

namespace IntrepidBall
{
    public enum TipoEnemigo
    {
        Salton,   // rana de lomo rojo con lunares, como la seta: se pisa y rebotas
        Espino,   // erizo: se hace bola, avisa y te embiste rodando. Solo cae con la esfera
        Bicho,    // inofensivo: pasea y se aplasta con solo pasarle por encima
        Flotador  // quieto sobre el vacío: se pisa para impulsarse y vuelve a salir
    }

    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public class Enemigo : MonoBehaviour
    {
        public TipoEnemigo tipo;
        public Transform visual;
        public int vida = 1;
        public float velocidad = 3f;
        public float distanciaAviso = 9f;
        [Tooltip("Altura a la que lanza a la bola al pisarlo")]
        public float alturaRebote = 3.5f;
        [Tooltip("Zona de la que no puede salir")]
        public Vector2 zonaMin, zonaMax;

        [Tooltip("Salton: está dormida. No persigue ni hace daño, pero si caes encima rebotas igual")] public bool dormida;
        [Tooltip("Segundos que tarda en volver después de pisarla. 0 = no vuelve")] public float vuelve;

        [Header("Erizo")]
        [Tooltip("La forma enroscada, que es la que rueda")] public Transform rodando;
        [Tooltip("A qué distancia se lanza, a qué velocidad y cuánto rueda como mucho si no choca con nada")] public float alcance = 5.2f;
        public float velocidadEmbestida = 7.5f, segundosEmbestida = 4f;
        [Tooltip("Lo que tiembla antes de salir: tu tiempo para apartarte")] public float segundosAviso = 0.6f;
        [Tooltip("Lo que se queda mareado después")] public float segundosMareo = 1.6f;
        [Tooltip("Cómo queda tras el primer golpe: sin púas y con la luz asomando")] public Mesh herido, heridoRodando;
        [Tooltip("La luz que lleva dentro: cae al vencerlo y cuenta para las tres estrellas")] public Transform premio;

        Mesh sano, sanoRodando;
        int vidas;
        EstelaBola fuga;

        public bool Vivo { get; private set; } = true;
        public bool SePuedePisar => Vivo && tipo != TipoEnemigo.Espino;

        Collider choque;
        Vector3 inicio, escala, empuje, pie;
        float reaparece, inmuneHasta, fase, proximaVoz;

        void Awake()
        {
            choque = GetComponent<Collider>();
            inicio = transform.position;
            escala = visual.localScale;
            pie = visual.localPosition;
            vidas = vida;
            if (rodando != null)
            {
                rodando.gameObject.SetActive(false);
                sano = Forma(visual);
                sanoRodando = rodando.GetComponent<MeshFilter>().sharedMesh;
            }
            fase = inicio.x + inicio.z;
        }

        void Update()
        {
            if (!Vivo)
            {
                if ((tipo == TipoEnemigo.Flotador || vuelve > 0f) && Time.time > reaparece && (Juego.Instancia.bola.transform.position - inicio).sqrMagnitude > 9f) Revivir();
                return;
            }
            if (tipo == TipoEnemigo.Flotador)
            {
                visual.localPosition = Vector3.up * Mathf.Sin(Time.time * 2f + fase) * 0.1f;
                return;
            }

            float dt = Time.deltaTime;
            if (tipo == TipoEnemigo.Bicho) { Pasear(dt); return; }
            Vector3 hacia = Juego.Instancia.bola.transform.position - transform.position;
            hacia.y = 0f;
            if (tipo == TipoEnemigo.Espino) { Embestir(hacia, dt); return; }
            if (dormida)
            {
                // Respira hondo: se ve que duerme.
                float r = Mathf.Sin(Time.time * 1.7f + fase) * 0.07f;
                visual.localScale = Vector3.Scale(escala, new Vector3(1f - r * 0.4f, 1f + r, 1f - r * 0.4f));
                return;
            }
            bool persigue = hacia.sqrMagnitude < distanciaAviso * distanciaAviso && !Juego.Instancia.Terminado;
            empuje = Vector3.MoveTowards(empuje, Vector3.zero, 25f * dt);
            Vector3 p = transform.position + (empuje + (persigue ? hacia.normalized * velocidad : Vector3.zero)) * dt;
            p.x = Mathf.Clamp(p.x, zonaMin.x, zonaMax.x);
            p.z = Mathf.Clamp(p.z, zonaMin.y, zonaMax.y);
            transform.position = p;

            visual.localPosition = pie + Vector3.up * (persigue ? Mathf.Abs(Mathf.Sin(Time.time * 6f + fase)) * 0.4f : 0f);
            if (!persigue) return;
            visual.rotation = Quaternion.Slerp(visual.rotation, Quaternion.LookRotation(hacia), 6f * dt);
            if (Time.time < proximaVoz) return;
            proximaVoz = Time.time + Random.Range(1.2f, 2.8f);
            Sonido.TocarEn(Efecto.Rana, transform.position, 0.6f, Random.Range(0.85f, 1.25f));
        }

        enum Plan { Andar, Avisar, Rodar, Mareo }
        Plan plan;
        float planDesde;
        Vector3 rumbo = Vector3.back;
        float visto; // segundos desde que te ha visto
        static Enemigo turno; // los erizos atacan de uno en uno: dos a la vez no se pueden esquivar

        bool MeToca => turno == null || turno == this || !turno.Vivo || (turno.plan != Plan.Avisar && turno.plan != Plan.Rodar && Time.time - turno.planDesde > 0.5f);

        void Cambiar(Plan p)
        {
            plan = p;
            planDesde = Time.time;
            bool bola = p == Plan.Avisar || p == Plan.Rodar;
            visual.gameObject.SetActive(!bola);
            rodando.gameObject.SetActive(bola);
        }

        /// Se acerca andando, se enrosca y tiembla (el aviso), sale rodando en línea recta y se queda mareado.
        void Embestir(Vector3 hacia, float dt)
        {
            float lleva = Time.time - planDesde;
            bool ve = !Juego.Instancia.Terminado && !Juego.Instancia.Muriendo;
            empuje = Vector3.MoveTowards(empuje, Vector3.zero, 25f * dt);
            Vector3 paso = Vector3.zero;
            switch (plan)
            {
                case Plan.Andar:
                    // Desde que te ve ya no se echa atrás: dos pasos y se lanza, te alejes o no.
                    if (!ve || visto <= 0f && hacia.magnitude > distanciaAviso) { visto = 0f; break; }
                    visto += dt;
                    rumbo = hacia.normalized;
                    bool listo = lleva > 0.5f && (hacia.magnitude < alcance || visto > 0.9f);
                    if (listo && !MeToca) { visual.localPosition = pie; break; } // espera su turno, mirándote
                    if (listo)
                    {
                        turno = this;
                        visto = 0f;
                        Cambiar(Plan.Avisar);
                        Sonido.TocarEn(Efecto.Espino, transform.position, 0.6f, 1.5f);
                        break;
                    }
                    paso = rumbo * velocidad;
                    visual.localPosition = pie + Vector3.up * Mathf.Abs(Mathf.Sin(Time.time * 11f + fase)) * 0.07f;
                    break;
                case Plan.Avisar:
                    // Coge impulso hacia atrás y gira en el sitio, cada vez más deprisa.
                    float k = lleva / segundosAviso;
                    if (k < 0.75f && hacia.sqrMagnitude > 0.1f) rumbo = hacia.normalized; // después ya no corrige: apártate
                    paso = -rumbo * 0.9f;
                    rodando.localPosition = new Vector3(Mathf.Sin(Time.time * 60f) * 0.05f, 0f, 0f);
                    rodando.Rotate(Vector3.Cross(Vector3.up, rumbo), 900f * k * dt, Space.World);
                    if (k < (vida < vidas ? 0.75f : 1f)) break; // herido se lanza antes
                    rodando.localPosition = Vector3.zero;
                    Cambiar(Plan.Rodar);
                    Sonido.TocarEn(Efecto.Golpe, transform.position, 0.5f, 1.4f);
                    break;
                case Plan.Rodar:
                    float v = velocidadEmbestida;
                    paso = rumbo * v;
                    rodando.Rotate(Vector3.Cross(Vector3.up, rumbo), v / 0.55f * Mathf.Rad2Deg * dt, Space.World);
                    if (Choca(v * dt))
                    {
                        empuje = -rumbo * 3.5f;
                        Cambiar(Plan.Mareo);
                        Sonido.TocarEn(Efecto.Aplastar, transform.position, 0.7f, 0.8f);
                        if ((Juego.Instancia.bola.transform.position - transform.position).sqrMagnitude < 60f) Juego.Instancia.camara.Temblar(0.15f);
                        paso = Vector3.zero;
                    }
                    else if (!Physics.Raycast(transform.position, Vector3.down, 2f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
                    {
                        // Se ha pasado de largo y ha acabado en el río.
                        Sonido.TocarEn(Efecto.Agua, transform.position, 0.9f);
                        Morir();
                        return;
                    }
                    else if (lleva > segundosEmbestida || transform.position.z < zonaMin.y - 5f) Cambiar(Plan.Mareo); // no se pierde camino atrás
                    break;
                case Plan.Mareo:
                    visual.localPosition = pie;
                    visual.rotation = Quaternion.LookRotation(rumbo) * Quaternion.Euler(0f, 0f, Mathf.Sin(Time.time * 13f) * 11f * Mathf.Clamp01(1f - lleva / segundosMareo));
                    if (lleva > segundosMareo) Cambiar(Plan.Andar);
                    break;
            }
            if (plan == Plan.Andar) visual.rotation = Quaternion.Slerp(visual.rotation, Quaternion.LookRotation(rumbo), 7f * dt);

            Vector3 p = transform.position + (empuje + paso) * dt;
            // Rodando va hasta donde llegue; después vuelve andando a su sitio.
            if (plan != Plan.Rodar)
                p = Vector3.MoveTowards(p, new Vector3(Mathf.Clamp(p.x, zonaMin.x, zonaMax.x), p.y, Mathf.Clamp(p.z, zonaMin.y, zonaMax.y)), (plan == Plan.Andar ? 2f : 0f) * velocidad * dt);
            transform.position = p;
        }

        /// ¿Hay delante una pared, una piedra o la maleza?
        bool Choca(float metros) =>
            Physics.SphereCast(transform.position, 0.4f * transform.localScale.x, rumbo, out RaycastHit h, metros + 0.15f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore) && h.normal.y < 0.5f;

        void Pasear(float dt)
        {
            float a = Mathf.PerlinNoise(fase, Time.time * 0.25f) * 14f;
            Vector3 d = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)), p = transform.position + d * velocidad * dt;
            p.x = Mathf.Clamp(p.x, zonaMin.x, zonaMax.x);
            p.z = Mathf.Clamp(p.z, zonaMin.y, zonaMax.y);
            transform.position = p;
            visual.rotation = Quaternion.Slerp(visual.rotation, Quaternion.LookRotation(d), 4f * dt);
        }

        void OnTriggerEnter(Collider otro) => Tocar(otro);
        void OnTriggerStay(Collider otro) => Tocar(otro);

        void Tocar(Collider otro)
        {
            if (!Vivo || !otro.TryGetComponent(out Bola bola)) return;
            bool desdeArriba = bola.transform.position.y > transform.position.y + 0.35f && bola.Velocidad.y < 0.5f;
            if (tipo == TipoEnemigo.Bicho)
            {
                if (desdeArriba) bola.Rebotar(alturaRebote);
                Morir();
            }
            else if (tipo != TipoEnemigo.Espino && desdeArriba)
            {
                bola.Rebotar(alturaRebote);
                Morir();
            }
            else if (dormida)
            {
                // De lado no pasa nada: te aparta con un croar.
                Vector3 fuera = bola.transform.position - transform.position;
                fuera.y = 0f;
                bola.Empujar(fuera.normalized * 4f + Vector3.up * 2f);
                if (Time.time > proximaVoz) Sonido.TocarEn(Efecto.Rana, transform.position, 0.6f, 0.7f);
                proximaVoz = Time.time + 0.5f;
            }
            else if (tipo == TipoEnemigo.Espino && plan == Plan.Mareo) return; // mareado no pincha: es tu momento
            else if (tipo != TipoEnemigo.Flotador)
                Juego.Instancia.Golpe(transform.position);
        }

        /// Si mueres a medias, la manada vuelve entera a su sitio. Vencida del todo, no.
        public void Empezar()
        {
            transform.position = inicio;
            empuje = Vector3.zero;
            visto = 0f;
            rumbo = Vector3.back;
            Revivir();
            Cambiar(Plan.Andar);
        }

        /// Golpe de la esfera de luz. Solo afecta a los espinos.
        public void GolpeDeEsfera(Vector3 desde)
        {
            if (!Vivo || tipo != TipoEnemigo.Espino || Time.time < inmuneHasta) return;
            inmuneHasta = Time.time + 0.9f;
            Vector3 fuera = transform.position - desde;
            fuera.y = 0f;
            empuje = fuera.normalized * 9f;
            vida--;
            if (vida <= 0) Morir();
            else Herir();
        }

        /// Primer golpe: pierde las púas, se queda mareado y se le escapa la luz por las grietas.
        void Herir()
        {
            Sonido.TocarEn(Efecto.Rasgar, transform.position, 1f, 0.8f);
            Sonido.TocarEn(Efecto.Cristal, transform.position, 0.5f, 1.2f);
            EstelaBola.Puas(transform.position);
            Destello.Crear(transform.position, Juego.Instancia.esfera.luz.GetComponent<Renderer>().sharedMaterial);
            Juego.Instancia.camara.Temblar(0.12f);
            Vestir(true);
            Cambiar(Plan.Mareo);
        }

        static Mesh Forma(Transform t) => t.TryGetComponent(out SkinnedMeshRenderer s) ? s.sharedMesh : t.GetComponent<MeshFilter>().sharedMesh;

        /// Está recuperándose: no pincha.
        public bool Mareado => tipo == TipoEnemigo.Espino && plan == Plan.Mareo;

        void Vestir(bool conHerida)
        {
            if (sano == null || herido == null) return;
            if (visual.TryGetComponent(out SkinnedMeshRenderer piel)) piel.sharedMesh = conHerida ? herido : sano;
            else visual.GetComponent<MeshFilter>().sharedMesh = conHerida ? herido : sano;
            rodando.GetComponent<MeshFilter>().sharedMesh = conHerida ? heridoRodando : sanoRodando;
            if (conHerida && fuga == null) fuga = EstelaBola.Fuga(transform);
            if (!conHerida && fuga != null) { Destroy(fuga.gameObject); fuga = null; }
        }

        /// La luz sale por los aires y cae donde se pueda coger, nunca en el río ni entre la maleza.
        IEnumerator Soltar()
        {
            Transform p = premio;
            premio = null; // solo hay una, aunque la manada vuelva
            Vector3 a = transform.position, b = new Vector3(Mathf.Clamp(a.x, zonaMin.x + 0.6f, zonaMax.x - 0.6f), inicio.y, Mathf.Clamp(a.z, zonaMin.y + 0.6f, zonaMax.y - 0.6f));
            var c = p.GetComponent<Collider>();
            p.SetParent(null, true);
            p.position = a;
            c.enabled = false;
            p.gameObject.SetActive(true);
            for (float t = 0f; t < 1f; t += Time.deltaTime / 0.55f)
            {
                p.position = Vector3.Lerp(a, b, t) + Vector3.up * (Mathf.Sin(t * Mathf.PI) * 1.8f);
                yield return null;
            }
            p.position = b;
            c.enabled = true;
        }

        void Morir()
        {
            if (premio != null) StartCoroutine(Soltar());
            if (fuga != null) { Destroy(fuga.gameObject); fuga = null; }
            Vivo = false;
            reaparece = Time.time + (vuelve > 0f ? vuelve : 2.5f);
            choque.enabled = false;
            Sonido.Tocar(Efecto.Aplastar, 0.9f, Random.Range(0.9f, 1.15f));
            if (tipo == TipoEnemigo.Salton || tipo == TipoEnemigo.Bicho) StartCoroutine(Aplastado());
            else { visual.gameObject.SetActive(false); if (rodando != null) rodando.gameObject.SetActive(false); }
            Destello.Crear(transform.position, visual.TryGetComponent(out SkinnedMeshRenderer _) ? Juego.Instancia.esfera.luz.GetComponent<Renderer>().sharedMaterial : visual.GetComponentInChildren<Renderer>(true).sharedMaterial);
        }

        /// Se queda plano como una pegatina, tiembla y desaparece. Nada de sangre.
        IEnumerator Aplastado()
        {
            for (float t = 0f; t < 0.9f; t += Time.deltaTime)
            {
                float plano = Mathf.Min(1f, t / 0.06f), fin = Mathf.Clamp01((t - 0.65f) / 0.25f);
                float ancho = Mathf.Lerp(1f, 1.45f + Mathf.Sin(t * 30f) * 0.12f * Mathf.Exp(-t * 7f), plano) * (1f - fin);
                visual.localPosition = pie + Vector3.up * 0.03f;
                visual.localScale = new Vector3(escala.x * ancho, escala.y * Mathf.Lerp(1f, 0.1f, plano), escala.z * ancho);
                yield return null;
            }
            visual.gameObject.SetActive(false);
        }

        void Revivir()
        {
            Vivo = true;
            vida = vidas;
            Vestir(false);
            choque.enabled = true;
            if (tipo == TipoEnemigo.Salton) { transform.position = inicio; visual.localPosition = pie; }
            visual.localScale = escala;
            visual.gameObject.SetActive(true);
        }
    }
}
