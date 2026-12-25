using System.Collections;
using UnityEngine;

namespace IntrepidBall
{
    public enum TipoEnemigo
    {
        Salton,   // te persigue a saltitos: se pisa
        Espino,   // erizo: se hace bola, avisa y te embiste rodando. Solo cae con la esfera
        Bicho,    // inofensivo: pasea y se aplasta con solo pasarle por encima
        Flotador  // quieto sobre el vacío: se pisa para impulsarse y vuelve a salir
    }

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

        [Header("Erizo")]
        [Tooltip("La forma enroscada, que es la que rueda")] public Transform rodando;
        [Tooltip("A qué distancia se lanza, a qué velocidad y cuánto dura la embestida")] public float alcance = 5.2f;
        public float velocidadEmbestida = 7.5f, segundosEmbestida = 1f;
        [Tooltip("Lo que tiembla antes de salir: tu tiempo para apartarte")] public float segundosAviso = 0.6f;
        [Tooltip("Lo que se queda mareado después")] public float segundosMareo = 1.1f;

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
            if (rodando != null) rodando.gameObject.SetActive(false);
            fase = inicio.x + inicio.z;
        }

        void Update()
        {
            if (!Vivo)
            {
                if (tipo == TipoEnemigo.Flotador && Time.time > reaparece) Revivir();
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
                    if (!ve || hacia.magnitude > distanciaAviso) break;
                    rumbo = hacia.normalized;
                    if (lleva > 0.5f && hacia.magnitude < alcance)
                    {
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
                    if (k < 1f) break;
                    rodando.localPosition = Vector3.zero;
                    Cambiar(Plan.Rodar);
                    Sonido.TocarEn(Efecto.Golpe, transform.position, 0.5f, 1.4f);
                    break;
                case Plan.Rodar:
                    float v = velocidadEmbestida * Mathf.Clamp01((segundosEmbestida - lleva) * 4f + 0.25f);
                    paso = rumbo * v;
                    rodando.Rotate(Vector3.Cross(Vector3.up, rumbo), v / 0.55f * Mathf.Rad2Deg * dt, Space.World);
                    if (lleva > segundosEmbestida) Cambiar(Plan.Mareo);
                    break;
                case Plan.Mareo:
                    visual.localPosition = pie;
                    visual.rotation = Quaternion.LookRotation(rumbo) * Quaternion.Euler(0f, 0f, Mathf.Sin(Time.time * 13f) * 11f * Mathf.Clamp01(1f - lleva / segundosMareo));
                    if (lleva > segundosMareo) Cambiar(Plan.Andar);
                    break;
            }
            if (plan == Plan.Andar) visual.rotation = Quaternion.Slerp(visual.rotation, Quaternion.LookRotation(rumbo), 7f * dt);

            Vector3 p = transform.position + (empuje + paso) * dt;
            var dentro = new Vector3(Mathf.Clamp(p.x, zonaMin.x, zonaMax.x), p.y, Mathf.Clamp(p.z, zonaMin.y, zonaMax.y));
            // Si choca con la maleza rebota un poco y se marea antes.
            if (plan == Plan.Rodar && (dentro - p).sqrMagnitude > 1e-6f)
            {
                empuje = -rumbo * 3f;
                Cambiar(Plan.Mareo);
                Sonido.TocarEn(Efecto.Aplastar, transform.position, 0.5f, 0.8f);
            }
            transform.position = dentro;
        }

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
            else if (tipo != TipoEnemigo.Flotador)
                Juego.Instancia.Golpe(transform.position);
        }

        /// Golpe de la esfera de luz. Solo afecta a los espinos.
        public void GolpeDeEsfera(Vector3 desde)
        {
            if (!Vivo || tipo != TipoEnemigo.Espino || Time.time < inmuneHasta) return;
            inmuneHasta = Time.time + 0.4f;
            Vector3 fuera = transform.position - desde;
            fuera.y = 0f;
            empuje = fuera.normalized * 9f;
            vida--;
            visual.localScale = escala * (vida > 0 ? 0.8f : 1f);
            if (vida <= 0) Morir();
        }

        void Morir()
        {
            Vivo = false;
            reaparece = Time.time + 2.5f;
            choque.enabled = false;
            Sonido.Tocar(Efecto.Aplastar, 0.9f, Random.Range(0.9f, 1.15f));
            if (tipo == TipoEnemigo.Salton || tipo == TipoEnemigo.Bicho) StartCoroutine(Aplastado());
            else { visual.gameObject.SetActive(false); if (rodando != null) rodando.gameObject.SetActive(false); }
            Destello.Crear(transform.position, visual.GetComponentInChildren<Renderer>(true).sharedMaterial);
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
            choque.enabled = true;
            visual.gameObject.SetActive(true);
        }
    }
}
