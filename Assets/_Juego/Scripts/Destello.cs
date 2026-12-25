using UnityEngine;

namespace IntrepidBall
{
    /// Trocitos que saltan al vencer a un enemigo o recoger algo.
    public class Destello : MonoBehaviour
    {
        const float Duracion = 0.45f;
        float vida;
        readonly Vector3[] rumbos = new Vector3[8];

        public static void Crear(Vector3 donde, Material material)
        {
            var d = new GameObject("Destello").AddComponent<Destello>();
            d.transform.position = donde;
            for (int i = 0; i < d.rumbos.Length; i++)
            {
                GameObject t = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                Destroy(t.GetComponent<Collider>());
                t.GetComponent<Renderer>().sharedMaterial = material;
                t.transform.SetParent(d.transform, false);
                t.transform.localScale = Vector3.one * 0.28f; // sin esto, el primer fotograma es una bola enorme
                float a = i * Mathf.PI * 2f / d.rumbos.Length;
                d.rumbos[i] = new Vector3(Mathf.Cos(a), 0.8f, Mathf.Sin(a)) * 5f;
            }
        }

        void Update()
        {
            vida += Time.deltaTime;
            float t = vida / Duracion;
            if (t >= 1f) { Destroy(gameObject); return; }
            for (int i = 0; i < rumbos.Length; i++)
            {
                Transform h = transform.GetChild(i);
                h.localPosition = rumbos[i] * vida;
                h.localScale = Vector3.one * 0.28f * (1f - t);
            }
        }
    }
}
