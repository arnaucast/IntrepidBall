using System.Collections;
using UnityEngine;

namespace IntrepidBall
{
    /// El tocón despierta y crece con la bola encima hasta salir por encima de las copas.
    /// Al empezar las copas se usa al revés: las hojas que te rodean se apartan.
    public class Crecer : MonoBehaviour
    {
        [Tooltip("Lo que sube. Vacío = solo se apartan las hojas")] public Transform tronco;
        [Tooltip("Copas entre las que subes")] public Transform hojas;
        public float metros = 24f, segundos = 4.6f;

        void Awake()
        {
            if (tronco != null) hojas.gameObject.SetActive(false);
        }

        void Start()
        {
            if (tronco == null) StartCoroutine(Apartar());
        }

        IEnumerator Apartar()
        {
            for (float t = 0f; t < 1f; t += Time.deltaTime / 1.7f)
            {
                float k = t * t * (3f - 2f * t);
                foreach (Transform h in hojas)
                {
                    var fuera = new Vector3(h.localPosition.x, 0f, h.localPosition.z).normalized;
                    h.localPosition += fuera * (Time.deltaTime * 3.2f);
                    h.localScale = Vector3.one * (1f - k);
                }
                yield return null;
            }
            hojas.gameObject.SetActive(false);
        }

        /// Las copas de alrededor, en su sitio antes de que se vea nada: al subir entran solas por los bordes.
        public void Preparar() => hojas.gameObject.SetActive(true);

        /// Sube la bola y la luz con el tronco. La cámara va con ellas.
        public IEnumerator Subir(Transform bola, Transform luz)
        {
            CamaraCenital c = Juego.Instancia.camara;
            Vector3 pie = tronco.position, b0 = bola.position, l0 = luz.position;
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
                // Al principio la cámara se queda: la plataforma viene hacia ti. Luego os vais juntos y el suelo queda lejos.
                float atras = 5f * Mathf.Sin(Mathf.Clamp01(t * 1.25f) * Mathf.PI);
                c.Mirar = new Vector3(0f, b0.y - 0.5f + y - atras, b0.z + 1.5f);
                if (t < 0.3f && Time.frameCount % 6 == 0) c.Temblar(0.12f);
                if (t > 0.45f && !susurro) { susurro = true; Sonido.Tocar(Efecto.Planear, 0.8f, 0.7f); Sonido.Tocar(Efecto.Aleteo, 0.6f, 0.8f); }
                yield return null;
            }
        }
    }
}
