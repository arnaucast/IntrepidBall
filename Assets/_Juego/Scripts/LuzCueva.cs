using UnityEngine;

namespace IntrepidBall
{
    /// La cueva está a oscuras. Unas luciérnagas te alumbran unos segundos y se van apagando de una en una.
    /// Se recuperan en los enjambres y junto a las flores farol que ya has curado.
    public class LuzCueva : MonoBehaviour
    {
        [Tooltip("Trozos de cueva")] public Bounds[] sitios;
        [Tooltip("Segundos que duran las luciérnagas")] public float dura = 16f;
        [Tooltip("Metros que alumbran con todas y sin ninguna")] public float maximo = 10f, minimo = 2.1f;
        [Tooltip("Enjambres: al tocarlos vuelven todas")] public Transform[] enjambres;
        [Tooltip("Flores farol: curadas, alumbran su sala para siempre")] public Reseco[] faroles;
        [Tooltip("Las que dan vueltas a tu alrededor")] public Transform[] luces;

        float queda;
        bool dentro;

        void Awake() { foreach (Transform l in luces) l.gameObject.SetActive(false); }

        void Llenar()
        {
            if (queda < dura * 0.8f) { Sonido.Tocar(Efecto.Luz, 0.7f, 0.8f); Sonido.Tocar(Efecto.Aleteo, 0.35f, 1.5f); }
            queda = dura;
        }

        static float Lejos(Vector3 a, Vector3 b) => new Vector2(a.x - b.x, a.z - b.z).magnitude;

        void Update()
        {
            Juego j = Juego.Instancia;
            Vector3 b = j.bola.transform.position;
            bool antes = dentro;
            dentro = false;
            foreach (Bounds s in sitios) dentro |= s.Contains(b);
            if (dentro)
            {
                if (j.Muriendo) queda = dura; // al volver a intentarlo, luz entera
                else if (antes) queda = Mathf.Max(0f, queda - Time.deltaTime);
                foreach (Transform e in enjambres) if (Lejos(e.position, b) < 1.7f && Mathf.Abs(e.position.y - b.y) < 3f) Llenar();
                foreach (Reseco f in faroles) if (f.Curado && Lejos(f.transform.position, b) < 4f) Llenar();
                float k = queda / dura;
                j.ambiente.Oscurecer(1f, Mathf.Lerp(minimo, maximo, Mathf.Sqrt(k)));
                if (k < 0.25f) Sonido.Tensar();
            }
            for (int i = 0; i < luces.Length; i++)
            {
                float mia = dentro ? Mathf.Clamp01(queda / dura * luces.Length - i) : 0f;
                luces[i].gameObject.SetActive(mia > 0f);
                float a = Time.time * (1.3f + i * 0.13f) + i * 2.4f;
                luces[i].position = b + new Vector3(Mathf.Cos(a) * (0.9f + 0.1f * i), 0.5f + 0.25f * Mathf.Sin(a * 1.7f), Mathf.Sin(a) * (0.9f + 0.1f * i));
                // La que se está apagando parpadea.
                luces[i].localScale = Vector3.one * (0.75f * Mathf.Sqrt(mia) * (mia < 0.6f ? 0.6f + 0.4f * Mathf.Sin(Time.time * 18f) : 1f));
            }
        }
    }
}
