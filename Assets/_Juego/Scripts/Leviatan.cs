using UnityEngine;

namespace IntrepidBall
{
    /// Algo enorme pasa una sola vez por debajo de la balsa. No ataca: solo se deja ver.
    public class Leviatan : MonoBehaviour
    {
        public Vector3[] camino = new Vector3[0];
        [Tooltip("Sale cuando la bola pasa de esta z")] public float despierta;
        public float segundos = 7f;
        public Transform cola;

        float t = -1f;
        Renderer[] dibujos;

        void Awake()
        {
            dibujos = GetComponentsInChildren<Renderer>();
            foreach (Renderer r in dibujos) r.enabled = false;
        }

        void Update()
        {
            if (t < 0f)
            {
                if (Juego.Instancia.bola.transform.position.z < despierta) return;
                t = 0f;
                foreach (Renderer r in dibujos) r.enabled = true;
                Sonido.Tocar(Efecto.Leviatan, 0.8f);
            }
            t += Time.deltaTime / segundos;
            if (t >= 1f) { gameObject.SetActive(false); return; }
            Vector3 p = En(t), q = En(Mathf.Min(1f, t + 0.02f));
            transform.position = p;
            if ((q - p).sqrMagnitude > 0.0001f) transform.rotation = Quaternion.LookRotation(q - p);
            cola.localRotation = Quaternion.Euler(0f, Mathf.Sin(Time.time * 2.6f) * 16f, 0f);
        }

        Vector3 En(float k)
        {
            float f = k * (camino.Length - 1);
            int i = Mathf.Min((int)f, camino.Length - 2);
            return Vector3.Lerp(camino[i], camino[i + 1], f - i);
        }
    }
}
