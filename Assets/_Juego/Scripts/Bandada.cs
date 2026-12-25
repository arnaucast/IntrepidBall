using UnityEngine;

namespace IntrepidBall
{
    /// Pájaros que cruzan el camino en fila, siempre al mismo ritmo. No quitan vida: empujan hacia el borde.
    /// Avisan antes con un graznido y hojas por el lado del que vienen.
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public class Bandada : MonoBehaviour
    {
        public Transform[] pajaros, alasIzquierdas, alasDerechas, sombras;
        [Tooltip("1 = vienen de la izquierda, -1 = de la derecha")] public float sentido = 1f;
        [Tooltip("Segundos entre una pasada y la siguiente, y cuándo empieza la primera")] public float cada = 3.2f, desfase;
        public float velocidad = 9f, mitad = 13f, empuje = 8.5f;
        [Tooltip("Segundos de aviso antes de entrar en pantalla")] public float aviso = 0.8f;
        public ParticleSystem hojas;
        [Tooltip("Nudos de la rama: pegado a ellos no te alcanzan")] public Vector3[] refugios = new Vector3[0];
        [Tooltip("Altura de la rama")] public float suelo;

        /// Veces que un pájaro ha tocado a la bola.
        public static int Toques { get; private set; }

        float libre;
        int vuelta = -1;
        Vector3[] sitio;

        void Awake()
        {
            sitio = System.Array.ConvertAll(pajaros, p => p.localPosition);
        }

        void Update()
        {
            Juego j = Juego.Instancia;
            Vector3 b = j.bola.transform.position;
            float t = Time.time + desfase, fase = Mathf.Repeat(t, cada);
            bool cerca = Mathf.Abs(b.z - transform.position.z) < 16f;
            int n = Mathf.FloorToInt(t / cada);
            if (n != vuelta && fase < 0.3f)
            {
                vuelta = n;
                if (cerca && !j.Terminado)
                {
                    Sonido.TocarEn(Efecto.Aleteo, transform.position + Vector3.left * (sentido * 5f), 0.9f, 1.25f);
                    hojas.Play();
                }
            }
            float x = (fase - aviso) * velocidad - mitad * 0.62f;
            for (int i = 0; i < pajaros.Length; i++)
            {
                float px = (x + sitio[i].x) * sentido;
                bool ve = cerca && fase > aviso * 0.5f && Mathf.Abs(px) < mitad;
                if (pajaros[i].gameObject.activeSelf != ve) { pajaros[i].gameObject.SetActive(ve); sombras[i].gameObject.SetActive(ve); }
                if (!ve) continue;
                Vector3 p = transform.position + new Vector3(px, 0.9f + 0.12f * Mathf.Sin(Time.time * 5f + i), sitio[i].z);
                pajaros[i].position = p;
                float a = Mathf.Sin(Time.time * 19f + i * 1.3f) * 46f;
                alasIzquierdas[i].localRotation = Quaternion.Euler(0f, 0f, -a);
                alasDerechas[i].localRotation = Quaternion.Euler(0f, 0f, a);
                sombras[i].position = new Vector3(p.x, suelo + 0.05f, p.z - 0.35f);

                if (Time.time < libre || j.Muriendo || j.Terminado) continue;
                Vector3 d = b - p;
                if (new Vector2(d.x, d.z).sqrMagnitude > 0.95f * 0.95f || Mathf.Abs(d.y) > 1.1f) continue;
                if (Refugiada(b)) continue;
                libre = Time.time + 0.7f;
                Toques++;
                j.bola.Empujar(new Vector3(sentido * empuje, 3.2f, Mathf.Clamp(d.z, -0.5f, 0.5f)));
                Sonido.Tocar(Efecto.Golpe, 0.7f, 1.3f);
                j.camara.Temblar(0.15f);
            }
        }

        bool Refugiada(Vector3 b)
        {
            foreach (Vector3 r in refugios) if (new Vector2(b.x - r.x, b.z - r.z).sqrMagnitude < 1.5f * 1.5f) return true;
            return false;
        }
    }
}
