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

        [Tooltip("Solo el modelo de Blender: cadera, pecho, cuello, cabeza, cola y tres por pata (delante izquierda y derecha, detrás izquierda y derecha)")] public Transform[] huesos;
        [Tooltip("Escarba el suelo con la pata antes de embestir (0-1)")] public float escarba;
        [Tooltip("Da tirones con las astas enganchadas (0-1)")] public float tirones;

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
            GuardarQuieto();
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
            if (huesos != null && huesos.Length > 0) { MoverHuesos(dt); return; }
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

        // ---------- El modelo de Blender: mismas cuentas que Arte/Modelos/ciervo_mueve.py ----------
        // Los ángulos van de perfil: x = hacia delante, y = hacia arriba, y positivo lleva la pata hacia delante.

        Vector2[] sitio; // cada hueso en reposo, de perfil
        Vector3 caderaQuieta;

        void GuardarQuieto()
        {
            if (huesos == null || huesos.Length == 0) return;
            sitio = new Vector2[huesos.Length];
            for (int i = 0; i < huesos.Length; i++) { Vector3 p = cuerpo.InverseTransformPoint(huesos[i].position); sitio[i] = new Vector2(p.z, p.y); }
            caderaQuieta = huesos[0].localPosition;
        }

        static float Suave(float x) { x = Mathf.Clamp01(x); return x * x * (3f - 2f * x); }
        static float Angulo(Vector2 d) => Mathf.Atan2(d.x, -d.y);
        static Vector2 Girar2(Vector2 p, Vector2 c, float a) { Vector2 d = p - c; float s = Mathf.Sin(a), k = Mathf.Cos(a); return new Vector2(c.x + d.x * k - d.y * s, c.y + d.x * s + d.y * k); }
        void Pon(int i, float x, float y = 0f, float z = 0f) =>
            huesos[i].localRotation = Quaternion.Euler(0f, -z * Mathf.Rad2Deg, 0f) * Quaternion.Euler(0f, 0f, -y * Mathf.Rad2Deg) * Quaternion.Euler(-x * Mathf.Rad2Deg, 0f, 0f);

        void MoverHuesos(float dt)
        {
            const float G = Mathf.Deg2Rad, Vuelta = Mathf.PI * 2f;
            float v = Rapidez, t = Time.time; float S(float x) => Mathf.Sin(x);
            // Medio paso, parte del ciclo con la pezuña en el suelo y duración: así no patina a ninguna velocidad.
            float g = Suave((v - 3.2f) / 4.5f), m = Mathf.Clamp01(v / 0.8f), medio = Mathf.Lerp(Mathf.Lerp(0.12f, 0.33f, v / 2.2f), 0.5f, g), apoyo = Mathf.Lerp(0.62f, 0.36f, g);
            if (v > 0.02f) paso = Mathf.Repeat(paso + dt * Mathf.Max(v, 0.05f) * apoyo / (2f * medio * transform.lossyScale.x), 1f);
            medio *= m;
            agachado = Mathf.MoveTowards(agachado, Agacha, dt * 2.5f);
            float baja = Mathf.Max(agachado, cornada), sube = Mathf.Max(0f, -cornada), en = encabritado, c = paso * Vuelta, resp = S(t * 1.9f), flex = S(c + 0.6f) * g * m;
            float cojo = cojera * Mathf.Max(0f, S(c)) * m;
            float alto = 0.008f * resp - 0.012f + m * Mathf.Lerp(-0.035f - 0.015f * Mathf.Cos(2f * c), -0.085f + 0.05f * S(c + 2.2f), g) - 0.07f * tirones + 0.1f * en - 0.05f * baja * (1f - m) - 0.07f * cojo;
            float t1 = 8f * G * flex + 38f * G * en + 5f * G * S(c + 2.6f) * g * m - 4f * G * tirones - 3f * G * cojo, pecho = -12f * G * flex - 7f * G * baja * (1f - 0.6f * m), t2 = t1 + pecho;
            huesos[0].localPosition = caderaQuieta + Vector3.up * alto;
            Pon(0, t1, 0f, 3f * G * S(c) * (1f - g) * m);
            Pon(1, pecho, 2.5f * G * S(c) * (1f - g) * m, -5f * G * S(c) * (1f - g) * m);
            for (int n = 0; n < 4; n++)
            {
                bool delante = n < 2; int b = 5 + n * 3;
                float camina = n == 0 ? 0.25f : n == 1 ? 0.75f : n == 2 ? 0f : 0.5f, galopa = n == 0 ? 0.52f : n == 1 ? 0.63f : n == 2 ? 0f : 0.11f;
                float f = Mathf.Repeat(paso + Mathf.Lerp(camina, galopa, g), 1f), k = medio / 0.5f, y, z, pie, floja = n == 0 ? cojera : 0f;
                if (f < apoyo) { float x = 1f - 2f * f / apoyo; y = medio * x; z = 0.11f * k * Mathf.Pow(Mathf.Abs(x), 2.5f); pie = -38f * G * k * Mathf.Pow(Mathf.Max(0f, -x), 2f) + 14f * G * k * Mathf.Pow(Mathf.Max(0f, x), 3f); }
                else { float u = (f - apoyo) / (1f - apoyo), h = S(Mathf.PI * u); y = Mathf.Lerp(-medio, medio, Suave(u)); z = 0.11f * k + Mathf.Lerp(0.13f, 0.3f, g) * m * h; pie = Mathf.Lerp(-38f * G, 14f * G, u) * k - 55f * G * m * h * (1f - u); }
                y *= 1f - 0.55f * floja; z += 0.12f * floja; pie -= 25f * G * floja; // la pata herida, encogida
                Vector2 a0 = sitio[b], a1 = sitio[b + 1], a2 = sitio[b + 2], q = delante ? Girar2(a0, sitio[1], pecho) : a0;
                q = Girar2(q, sitio[0], t1) + Vector2.up * alto;
                float th = delante ? t2 : t1, l1 = (a1 - a0).magnitude, l2 = (a2 - a1).magnitude;
                Vector2 meta = a2 + new Vector2(y, z), d = meta - q; float D = Mathf.Min(d.magnitude, (l1 + l2) * 0.999f), dobla = Mathf.Acos(Mathf.Clamp((l1 * l1 + D * D - l2 * l2) / (2f * l1 * D), -1f, 1f));
                float u1 = Angulo(d) + (delante ? dobla : -dobla); Vector2 rodilla = q + l1 * new Vector2(S(u1), -Mathf.Cos(u1)); float u2 = Angulo(meta - rodilla);
                float r1 = u1 - Angulo(a1 - a0) - th, r2 = u2 - Angulo(a2 - a1) - th - r1, r3 = pie - th - r1 - r2;
                if (delante && en > 0f) { float e = Suave(en * 2.5f), w = t * 9f + n * 2f; r1 = Mathf.Lerp(r1, 58f * G + 10f * G * S(w), e); r2 = Mathf.Lerp(r2, -82f * G + 16f * G * S(w + 1f), e); r3 = Mathf.Lerp(r3, -30f * G, e); }
                if (n == 1 && escarba > 0f) { float w = Mathf.Repeat(t * 2.3f, 1f), ida = w < 0.5f ? Suave(w * 2f) : 1f - Suave(w * 2f - 1f); r1 = Mathf.Lerp(r1, (-22f + 56f * ida) * G, escarba); r2 = Mathf.Lerp(r2, (-12f - 48f * S(Mathf.PI * w)) * G, escarba); }
                Pon(b, r1); Pon(b + 1, r2); Pon(b + 2, r3);
            }
            float quiere = 0f;
            if (Mira.HasValue) { Vector3 p = transform.InverseTransformPoint(Mira.Value); quiere = Mathf.Clamp(Mathf.Atan2(p.x, p.z) * Mathf.Rad2Deg, -75f, 75f); }
            giroCuello = Mathf.Lerp(giroCuello, quiere, 1f - Mathf.Exp(-5f * dt));
            float cab = S(c * (g > 0.5f ? 1f : 2f) + 0.9f) * m, mira = -giroCuello * G;
            Pon(2, 1.5f * G * resp - Mathf.Lerp(4f, 8f, g) * G * cab - 56f * G * baja + 34f * G * sube - 14f * G * g * (1f - baja) - t2 * 0.5f * g + 14f * G * en + 5f * G * tirones * S(t * 17f), 0f, mira * 0.6f + 20f * G * tirones * S(t * 11f));
            Pon(3, Mathf.Lerp(3f, 5f, g) * G * cab - 6f * G * baja + 10f * G * g * (1f - baja) - 26f * G * en, 12f * G * tirones * S(t * 13f), mira * 0.4f);
            Pon(4, 26f * G * g * m + 20f * G * en, 0f, 14f * G * S(t * 3.1f) + 20f * G * S(c) * m);
        }
    }
}
