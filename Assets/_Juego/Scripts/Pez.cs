using UnityEngine;

namespace IntrepidBall
{
    /// Pez que salta de vez en cuando fuera del agua. Solo adorna: ni golpea ni estorba.
    public class Pez : MonoBehaviour
    {
        public Vector3 salto = new Vector3(2.4f, 1.5f, 0f);
        public float cada = 5f;

        Vector3 inicio;
        float t;

        void Awake()
        {
            inicio = transform.position;
            t = -Random.Range(0.5f, cada);
        }

        void Update()
        {
            const float dura = 0.9f;
            float antes = t;
            t += Time.deltaTime;
            float k = Mathf.Clamp01(t / dura);
            var plano = new Vector3(salto.x, 0f, salto.z);
            transform.position = inicio + plano * k + Vector3.up * (salto.y * 4f * k * (1f - k) - 0.5f);
            transform.rotation = Quaternion.LookRotation(plano + Vector3.up * (salto.y * 4f * (1f - 2f * k)));
            if (antes < 0f && t >= 0f || antes < dura && t >= dura)
                Sonido.TocarEn(Efecto.Agua, transform.position, 0.16f, Random.Range(1.5f, 1.9f));
            if (t > dura) t = -cada * Random.Range(0.6f, 1.3f);
        }
    }
}
