using System.Collections;
using UnityEngine;

namespace IntrepidBall
{
    /// El guardián del bosque. Aquí solo está su cuerpo: anda, galopa, cojea, mira y embiste.
    /// Lo que decide hacer lo ponen Introduccion, CiervoGuion y Embestida.
    public class Ciervo : MonoBehaviour
    {
        public Transform cuerpo, cuello;
        [Tooltip("Delantera izquierda, delantera derecha, trasera izquierda, trasera derecha")] public Transform[] patas;
        [Tooltip("Zarzas que lleva encima en cada fase, de menos a más")] public GameObject[] zarzas;
        [Tooltip("Cuántas fases de zarzas se ven")] public int enfermo;
        [Tooltip("0 = sano, 1 = casi no apoya la pata")] [Range(0f, 1f)] public float cojera;

        /// Punto al que mira. Vacío = mira al frente.
        public Vector3? Mira { get; set; }
        /// De 0 a 1: agacha la cabeza.
        public float Agacha { get; set; }
        public float Rapidez { get; private set; }

        Vector3 antes;
        Quaternion cuelloQuieto;
        float paso, agachado, giroCuello, cornada, encabritado;

        void Awake()
        {
            antes = transform.position;
            cuelloQuieto = cuello.localRotation;
            Enfermar(enfermo);
        }

        void OnEnable() => antes = transform.position;

        public void Enfermar(int fase)
        {
            enfermo = fase;
            for (int i = 0; i < zarzas.Length; i++) zarzas[i].SetActive(i < fase);
        }

        /// Una fase más de zarzas, que le crecen a la vista.
        public IEnumerator Empeorar(float segundos)
        {
            if (enfermo >= zarzas.Length) yield break;
            Transform z = zarzas[enfermo].transform;
            Enfermar(enfermo + 1);
            for (float t = 0f; t < 1f; t += Time.deltaTime / segundos)
            {
                z.localScale = Vector3.one * Mathf.SmoothStep(0f, 1f, t);
                yield return null;
            }
            z.localScale = Vector3.one;
        }

        /// Un paso hacia un punto. Devuelve verdadero al llegar.
        public bool Ir(Vector3 destino, float velocidad, float giro = 7f)
        {
            Vector3 d = destino - transform.position;
            transform.position = Vector3.MoveTowards(transform.position, destino, velocidad * Time.deltaTime);
            Girar(d, giro);
            return (destino - transform.position).sqrMagnitude < 0.01f;
        }

        public void Girar(Vector3 hacia, float giro = 7f)
        {
            hacia.y = 0f;
            if (hacia.sqrMagnitude < 0.01f) return;
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(hacia), 1f - Mathf.Exp(-giro * Time.deltaTime));
        }

        public void Bramar(float volumen = 1f) => Sonido.TocarEn(Efecto.Ciervo, transform.position, volumen, Random.Range(0.94f, 1.04f));

        /// Baja la cabeza y la levanta de golpe.
        public IEnumerator Cornada()
        {
            for (float t = 0f; t < 1f; t += Time.deltaTime / 0.16f) { cornada = t; yield return null; }
            for (float t = 0f; t < 1f; t += Time.deltaTime / 0.14f) { cornada = 1f - 1.7f * t; yield return null; }
            for (float t = 0f; t < 1f; t += Time.deltaTime / 0.3f) { cornada = -0.7f * (1f - t); yield return null; }
            cornada = 0f;
        }

        /// Se levanta sobre las patas traseras.
        public IEnumerator Encabritarse()
        {
            for (float t = 0f; t < 1f; t += Time.deltaTime / 1.1f) { encabritado = Mathf.Sin(t * Mathf.PI); yield return null; }
            encabritado = 0f;
        }

        void LateUpdate()
        {
            float dt = Time.deltaTime;
            if (dt <= 0f) return;
            Vector3 d = transform.position - antes;
            antes = transform.position;
            d.y = 0f;
            Rapidez = Mathf.Lerp(Rapidez, Mathf.Min(14f, d.magnitude / dt), 1f - Mathf.Exp(-12f * dt));
            float v = Rapidez, galopa = Mathf.InverseLerp(3.5f, 6.5f, v);
            paso += v / (1.9f + v * 0.28f) * Mathf.PI * 2f * dt;

            float amplitud = Mathf.Min(42f, v * 9f);
            for (int i = 0; i < 4; i++)
            {
                // Al paso cruza las patas; al galope van las dos de delante y las dos de atrás.
                float cruza = i == 0 || i == 3 ? 0f : Mathf.PI, junta = (i < 2 ? 0f : 2.4f) + (i % 2) * 0.5f;
                float a = Mathf.Sin(paso + Mathf.Lerp(cruza, junta, galopa)) * amplitud;
                if (i == 0) a = a * (1f - 0.7f * cojera) - 16f * cojera; // la pata herida, encogida
                if (i < 2) a -= 55f * encabritado;
                patas[i].localRotation = Quaternion.Euler(-a, 0f, 0f);
            }
            float respira = Mathf.Sin(Time.time * 1.8f) * 0.015f, bote = Mathf.Abs(Mathf.Sin(paso)) * Mathf.Min(0.16f, v * 0.03f);
            float cojo = cojera * Mathf.Max(0f, Mathf.Sin(paso)) * Mathf.Min(1f, v);
            cuerpo.localPosition = Vector3.up * (respira + bote - 0.12f * cojo + 0.55f * encabritado);
            cuerpo.localRotation = Quaternion.Euler(Mathf.Sin(paso) * 5f * galopa + 4f * cojo - 34f * encabritado, 0f, 7f * cojo);

            agachado = Mathf.MoveTowards(agachado, Agacha, dt * 2.5f);
            float quiere = 0f;
            if (Mira.HasValue)
            {
                Vector3 m = transform.InverseTransformPoint(Mira.Value);
                quiere = Mathf.Clamp(Mathf.Atan2(m.x, m.z) * Mathf.Rad2Deg, -75f, 75f);
            }
            giroCuello = Mathf.Lerp(giroCuello, quiere, 1f - Mathf.Exp(-5f * dt));
            cuello.localRotation = Quaternion.Euler(0f, giroCuello, 0f) * cuelloQuieto *
                Quaternion.Euler(Mathf.Sin(paso * 2f) * 3f * Mathf.Min(1f, v) + 52f * Mathf.Max(agachado, cornada) + 40f * Mathf.Min(0f, cornada), 0f, 0f);
        }
    }
}
