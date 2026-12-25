using UnityEngine;

namespace IntrepidBall
{
    /// La flor de la que nace la esfera de luz: está cerrada sobre ella y se abre al dártela.
    public class FlorEsfera : MonoBehaviour
    {
        public GameObject cerrada, abierta;
        public Transform luz;
        float t = -1f;

        void Awake() => abierta.SetActive(false);

        void Update()
        {
            if (t < 0f)
            {
                cerrada.transform.localScale = Vector3.one * (1f + 0.05f * Mathf.Sin(Time.time * 2.6f)); // respira
                if (luz.gameObject.activeSelf) return;
                cerrada.SetActive(false);
                abierta.SetActive(true);
                t = 0f;
            }
            if (t >= 1f) return;
            t = Mathf.Min(1f, t + Time.deltaTime / 0.5f);
            abierta.transform.localScale = Vector3.one * (0.5f + 0.5f * Mathf.Sin(t * 1.95f) / Mathf.Sin(1.95f));
        }
    }
}
