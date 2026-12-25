using UnityEngine;

namespace IntrepidBall
{
    public enum TipoTrampa
    {
        Balanceo, // tronco con púas que cuelga de lianas y va de lado a lado
        Brote,    // espinos que salen de la tierra y se vuelven a esconder
        Giro,     // raíz que da vueltas alrededor de un tocón
        Borde     // zarza de la orilla: no pincha, se aparta de la luz
    }

    /// El zarzal vivo. Se mueve al compás del tambor, así que quien escucha sabe cuándo pasar.
    public class Trampa : MonoBehaviour
    {
        public TipoTrampa tipo;
        public Transform visual;
        [Tooltip("Golpes de tambor que tarda en repetirse")] public float pulsos = 4f;
        [Tooltip("De 0 a 1: en qué momento del ciclo empieza")] public float desfase;
        [Tooltip("Balanceo: metros a cada lado")] public float recorrido = 2.7f;
        [Tooltip("Medio largo y grosor de lo que pincha")] public float medio = 1.2f, radio = 0.42f;
        [Tooltip("Golpea un poco menos de lo que se ve")] public float perdon = 0.14f;
        [Tooltip("Giro: solo tiene un brazo, y con qué fuerza aparta")] public bool unBrazo;
        public float fuerza = 8f;
        [Tooltip("Empuja en vez de pinchar (ramas del río)")] public bool empuja;

        Rigidbody cuerpo;
        Vector3 inicio;
        float vivo = 1f, angulo, fuera;
        bool asomado, retirada, dormida;

        void Awake()
        {
            inicio = transform.position;
            cuerpo = GetComponent<Rigidbody>();
            angulo = desfase * 360f;
        }

        /// La flor de luz la cierra mientras le llega su luz.
        public void Dormir(bool si) => dormida = si;
        /// Al final del nivel se marchita para siempre.
        public void Retirar() => retirada = true;

        void FixedUpdate()
        {
            float dt = Time.fixedDeltaTime;
            vivo = Mathf.MoveTowards(vivo, retirada || dormida ? 0f : 1f, dt * 1.6f);
            float ciclo = Mathf.Repeat(Sonido.Pulso / pulsos + desfase, 1f);
            Bola bola = Juego.Instancia.bola;
            switch (tipo)
            {
                case TipoTrampa.Balanceo:
                    float x = Mathf.Cos(ciclo * Mathf.PI * 2f) * recorrido;
                    transform.position = inicio + Vector3.right * (x * vivo - recorrido * 1.3f * (1f - vivo));
                    visual.localRotation = Quaternion.Euler(0f, 0f, -x * 9f);
                    if (vivo > 0.5f) Pinchar(bola, transform.position + Vector3.back * medio, transform.position + Vector3.forward * medio);
                    break;
                case TipoTrampa.Brote:
                    // Escondido, asoma las puntas para avisar, y sale de golpe.
                    float sale = ciclo < 0.42f ? 0f : ciclo < 0.54f ? 0.22f : ciclo < 0.95f ? 1f : 0f;
                    fuera = Mathf.MoveTowards(fuera, sale * vivo, dt * (sale > fuera ? 9f : 4f));
                    visual.localScale = new Vector3(0.55f + 0.45f * fuera, Mathf.Max(0.02f, fuera), 0.55f + 0.45f * fuera);
                    if (!asomado && fuera > 0.6f) Sonido.TocarEn(Efecto.Espino, transform.position, 0.4f, Random.Range(0.9f, 1.1f));
                    asomado = fuera > 0.6f;
                    if (asomado && bola.transform.position.y < transform.position.y + 1.25f) Pinchar(bola, transform.position, transform.position);
                    break;
                case TipoTrampa.Giro:
                    angulo += 360f / (pulsos * Sonido.SegundosPorPulso) * dt * (empuja ? 1f : 0.4f + 0.6f * vivo);
                    Quaternion q = Quaternion.Euler(0f, angulo, 0f);
                    if (cuerpo != null) { cuerpo.MoveRotation(q); break; }
                    transform.rotation = q;
                    // Dormida, se recoge hacia el tocón y deja pasar.
                    float brazo = 0.22f + 0.78f * vivo;
                    if (visual != transform) visual.localScale = new Vector3(brazo, brazo, brazo);
                    if (vivo > 0.6f) Pinchar(bola, transform.position - transform.right * (unBrazo ? 0f : medio * brazo), transform.position + transform.right * medio * brazo);
                    break;
                case TipoTrampa.Borde:
                    Vector3 d = bola.transform.position - transform.position;
                    bool huye = retirada || d.sqrMagnitude < 14f;
                    fuera = Mathf.MoveTowards(fuera, huye ? 0.25f : 1f, dt * (huye ? 1.8f : 0.35f));
                    visual.localScale = Vector3.one * fuera;
                    break;
            }
        }

        void Pinchar(Bola bola, Vector3 a, Vector3 b)
        {
            Vector3 p = bola.transform.position, ab = b - a;
            float k = ab.sqrMagnitude < 0.001f ? 0f : Mathf.Clamp01(Vector3.Dot(p - a, ab) / ab.sqrMagnitude);
            Vector3 c = a + ab * k;
            float cerca = radio + Bola.Radio - perdon;
            Vector3 d = p - c;
            if (tipo == TipoTrampa.Brote) d.y = 0f;
            if (d.sqrMagnitude < cerca * cerca) Juego.Instancia.Golpe(c, fuerza);
        }
    }
}
