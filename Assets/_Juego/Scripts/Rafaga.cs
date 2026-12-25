using UnityEngine;

namespace IntrepidBall
{
    /// Viento de tormenta: sopla a un lado y luego al otro. Las hojas cambian de lado un poco antes que la fuerza.
    public class Rafaga : MonoBehaviour
    {
        public float fuerza = 4f, periodo = 3.4f, aviso = 0.8f;
        public ParticleSystem[] derecha, izquierda;

        float t;
        int lado;

        void Start() => Cambiar(1);

        void Cambiar(int nuevo)
        {
            lado = nuevo;
            t = 0f;
            foreach (ParticleSystem p in derecha) { var e = p.emission; e.enabled = lado > 0; }
            foreach (ParticleSystem p in izquierda) { var e = p.emission; e.enabled = lado < 0; }
            Vector3 b = Juego.Instancia.bola.transform.position;
            if (GetComponent<Collider>().bounds.Contains(b)) Sonido.Tocar(Efecto.Planear, 0.7f, 0.55f);
        }

        void Update()
        {
            t += Time.deltaTime;
            if (t > periodo) Cambiar(-lado);
        }

        void OnTriggerStay(Collider otro)
        {
            if (!otro.TryGetComponent(out Bola bola) || !bola.Planeando) return;
            float k = Mathf.Clamp01((t - aviso) * 3f) * Mathf.Clamp01((periodo - t) * 4f);
            bola.Arrastrar(Vector3.right * (lado * fuerza * k));
        }
    }
}
