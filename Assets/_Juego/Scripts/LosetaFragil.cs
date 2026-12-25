using UnityEngine;

namespace IntrepidBall
{
    /// Tiembla al pisarla, se cae y vuelve al cabo de un rato.
    public class LosetaFragil : MonoBehaviour
    {
        public float aguanta = 0.45f;
        public float vuelve = 2.5f;

        Vector3 inicio;
        Collider choque;
        float pisadaHace = -1f;

        void Awake()
        {
            inicio = transform.position;
            choque = GetComponent<Collider>();
        }

        void OnCollisionEnter(Collision c)
        {
            if (pisadaHace < 0f && c.collider.TryGetComponent(out Bola _)) pisadaHace = 0f;
        }

        void Update()
        {
            if (pisadaHace < 0f) return;
            pisadaHace += Time.deltaTime;
            if (pisadaHace < aguanta)
                transform.position = inicio + Vector3.right * Mathf.Sin(pisadaHace * 70f) * 0.05f;
            else if (pisadaHace < aguanta + vuelve)
            {
                choque.enabled = false;
                transform.position += Vector3.down * 12f * Time.deltaTime;
            }
            else
            {
                transform.position = inicio;
                choque.enabled = true;
                pisadaHace = -1f;
            }
        }
    }
}
