using System.Collections;
using UnityEngine;

namespace IntrepidBall
{
    /// El tocón despierta y crece con la bola encima hasta salir por encima de las copas.
    /// En las copas es el final de ese mismo viaje: llegas subiendo desde la niebla.
    public class Crecer : MonoBehaviour
    {
        [Tooltip("Lo que sube")] public Transform tronco;
        [Tooltip("Copas entre las que subes: crecen contigo")] public Transform hojas;
        [Tooltip("Al empezar el nivel sube estos metros. 0 = sube al terminar")] public float entrada;
        public float metros = 24f, segundos = 4.6f;

        void Awake()
        {
            if (hojas != null) hojas.gameObject.SetActive(false);
        }

        void Start()
        {
            if (entrada > 0f && !Juego.Repite) StartCoroutine(Llegar());
        }

        IEnumerator Llegar()
        {
            Juego j = Juego.Instancia;
            Vector3 pie = tronco.position, b0 = j.bola.transform.position;
            j.EnEscena = true;
            j.bola.Soltar(Vector3.zero);
            Sonido.Tocar(Efecto.Derrumbe, 0.4f, 0.8f);
            Sonido.Tocar(Efecto.Aleteo, 0.6f, 0.8f);
            const float Dura = 2.2f;
            for (float t = 0f; t < 1f; t += Time.deltaTime / Dura)
            {
                float y = -entrada * (1f - t) * (1f - t);
                tronco.position = pie + Vector3.up * y;
                j.bola.transform.position = b0 + Vector3.up * y;
                j.camara.Mirar = new Vector3(0f, b0.y - 0.5f, b0.z + j.camara.Alto * j.camara.bolaAbajo);
                yield return null;
            }
            tronco.position = pie;
            j.bola.Colocar(b0);
            j.camara.Mirar = null;
            j.EnEscena = false;
        }

        /// Sube la bola y la luz con el tronco. La cámara va con ellas.
        public IEnumerator Subir(Transform bola, Transform luz)
        {
            CamaraCenital c = Juego.Instancia.camara;
            Vector3 pie = tronco.position, b0 = bola.position, l0 = luz.position;
            float antes = c.Alto * c.bolaAbajo;
            foreach (Transform h in hojas) h.localScale = Vector3.zero;
            hojas.gameObject.SetActive(true);
            yield return null; // las copas se fabrican aquí: que el tirón no se coma el arranque
            yield return null;
            Sonido.Tocar(Efecto.Derrumbe, 0.6f, 0.7f);
            Sonido.Tocar(Efecto.Runa, 0.8f, 0.7f);
            c.Temblar(0.5f);
            bool susurro = false;
            for (float t = 0f; t < 1f; t += Time.deltaTime / segundos)
            {
                float k = t * t * (3f - 2f * t), y = metros * k;
                tronco.position = pie + Vector3.up * y;
                bola.position = b0 + Vector3.up * y;
                luz.position = l0 + Vector3.up * y;
                c.Mirar = new Vector3(0f, b0.y - 0.5f + y, b0.z + Mathf.Lerp(antes, 1.5f, k));
                // El bosque crece contigo: cada copa brota poco antes de que la cámara llegue a su altura.
                foreach (Transform h in hojas)
                    h.localScale = Vector3.one * Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((t - h.localPosition.y * 0.012f) / 0.3f));
                if (t < 0.3f && Time.frameCount % 6 == 0) c.Temblar(0.12f);
                if (t > 0.35f && !susurro) { susurro = true; Sonido.Tocar(Efecto.Planear, 0.8f, 0.7f); Sonido.Tocar(Efecto.Aleteo, 0.6f, 0.8f); }
                yield return null;
            }
        }
    }
}
