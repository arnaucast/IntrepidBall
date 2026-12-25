using UnityEngine;

namespace IntrepidBall
{
    /// El cuerpo del erizo nuevo: anda pata a pata y, mareado, le da vueltas la cabeza. Qué hacer lo decide Enemigo.
    public class ErizoMueve : MonoBehaviour
    {
        [Tooltip("Cuerpo, cabeza y los cuatro pies: delante izquierda y derecha, detrás izquierda y derecha")] public Transform[] huesos;
        public Enemigo enemigo;
        Vector3[] quieto;
        Vector3 antes;
        float paso, rapidez, abre;

        void Awake()
        {
            quieto = new Vector3[huesos.Length];
            for (int i = 0; i < huesos.Length; i++) quieto[i] = huesos[i].localPosition;
        }

        void OnEnable() { antes = transform.position; rapidez = 0f; abre = 0f; }

        void Pon(int i, Vector3 mueve, float x, float y, float z)
        {
            huesos[i].localPosition = quieto[i] + mueve;
            huesos[i].localRotation = Quaternion.Euler(0f, -z, 0f) * Quaternion.Euler(0f, 0f, -y) * Quaternion.Euler(-x, 0f, 0f);
        }

        void LateUpdate()
        {
            float dt = Time.deltaTime, t = Time.time;
            if (dt <= 0f) return;
            Vector3 d = transform.position - antes; antes = transform.position; d.y = 0f;
            rapidez = Mathf.Lerp(rapidez, Mathf.Min(6f, d.magnitude / dt), 1f - Mathf.Exp(-14f * dt));
            abre += dt;
            // Al desenroscarse da un botecito, como un muelle.
            float mu = enemigo.Mareado ? 0.28f * Mathf.Exp(-abre * 9f) * Mathf.Cos(abre * 32f) : 0f;
            if (enemigo.Mareado)
            {
                float c = t * 6f;
                for (int i = 2; i < 6; i++) Pon(i, Vector3.zero, 0f, 0f, 0f);
                Pon(0, new Vector3(0.04f * Mathf.Sin(c), 0f, 0f), 6f * Mathf.Cos(c), 8f * Mathf.Sin(c), 0f);
                Pon(1, Vector3.zero, 12f * Mathf.Cos(c - 0.8f), 14f * Mathf.Sin(c - 0.8f), 20f * Mathf.Sin(c - 0.8f));
            }
            else
            {
                float m = Mathf.Clamp01(rapidez / 0.6f), escala = transform.lossyScale.x;
                paso += rapidez * dt / (0.44f * escala);
                float c = paso * Mathf.PI * 2f, s = Mathf.Sin(c);
                for (int i = 2; i < 6; i++)
                {
                    float k = Mathf.Repeat(paso + (i == 3 || i == 4 ? 0.5f : 0f), 1f), y = k < 0.5f ? Mathf.Lerp(0.11f, -0.11f, k * 2f) : Mathf.SmoothStep(-0.11f, 0.11f, k * 2f - 1f), alza = Mathf.Max(0f, -Mathf.Sin(k * Mathf.PI * 2f)) * m;
                    Pon(i, new Vector3(0f, 0.09f * alza, y * m), 28f * alza, 0f, 0f);
                }
                float r = Mathf.Sin(t * 2.2f); // quieto, respira y olisquea
                Pon(0, new Vector3(0.03f * s, 0.03f * Mathf.Abs(s), 0f) * m, 2.5f * Mathf.Sin(2f * c) * m, 7f * s * m, 6f * Mathf.Sin(c + 0.5f) * m);
                Pon(1, Vector3.zero, 5f * Mathf.Sin(2f * c + 1f) * m + 3f * r * (1f - m), 0f, -9f * Mathf.Sin(c + 0.3f) * m + 6f * Mathf.Sin(t * 0.9f) * (1f - m));
            }
            float alto = 1f + mu, ancho = 1f / Mathf.Sqrt(alto);
            huesos[0].localScale = new Vector3(ancho, alto, ancho);
        }
    }
}
