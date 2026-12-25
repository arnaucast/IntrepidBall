using System.Collections;
using UnityEngine;

namespace IntrepidBall
{
    public enum TipoReactivo { Cristal, Runa, Flor }

    /// Lo que responde a la esfera de luz: el cristal se rompe, la runa se enciende, la flor se abre.
    public class Reactivo : MonoBehaviour
    {
        public TipoReactivo tipo;
        [Tooltip("Apagado y encendido")] public GameObject dormido, despierto;
        [Tooltip("Flor: las zarzas que cierra, en orden, y la luz de la raíz que llega a cada una")] public Trampa[] espinos = new Trampa[0];
        public Transform[] hilos = new Transform[0];
        [Tooltip("Flor: segundos con todo cerrado antes de que la luz se retire")] public float segundos = 5f;

        public bool Hecho { get; private set; }

        void Awake()
        {
            Mostrar(false);
            foreach (Transform h in hilos) h.gameObject.SetActive(false);
        }

        void Mostrar(bool si)
        {
            if (dormido != null) dormido.SetActive(!si);
            if (despierto != null) despierto.SetActive(si);
        }

        void Update()
        {
            Juego j = Juego.Instancia;
            if (tipo == TipoReactivo.Flor && !Hecho) dormido.transform.localScale = Vector3.one * (1f + 0.06f * Mathf.Sin(Time.time * 2.4f));
            // Al cruzar la fila de una runa la luz siempre la alcanza: nadie se queda encerrado por medio metro.
            if (tipo == TipoReactivo.Runa && !Hecho && j.esfera.Activa && Mathf.Abs(j.bola.transform.position.z - transform.position.z) < 0.7f) Tocar();
        }

        public void Tocar()
        {
            if (Hecho) return;
            Hecho = true;
            Mostrar(true);
            if (tipo == TipoReactivo.Cristal)
            {
                Sonido.Tocar(Efecto.Cristal, 0.9f);
                Destello.Crear(transform.position + Vector3.up * 0.4f, dormido.GetComponentInChildren<Renderer>().sharedMaterial);
                return;
            }
            Sonido.Tocar(Efecto.Runa, 0.7f, tipo == TipoReactivo.Flor ? 0.75f : 1f);
            if (tipo == TipoReactivo.Flor) StartCoroutine(Florecer());
        }

        /// La luz corre por la raíz y va cerrando zarzas, una a una. Al rato se retira por donde vino, persiguiéndote.
        IEnumerator Florecer()
        {
            StartCoroutine(Abrirse());
            int n = hilos.Length;
            var pie = new Vector3[n];
            for (int i = 0; i < n; i++)
            {
                pie[i] = hilos[i].localPosition;
                hilos[i].gameObject.SetActive(true);
                for (float t = 0f; t < 1f; t += Time.deltaTime / 0.32f) { hilos[i].localScale = new Vector3(1f, 1f, Mathf.Max(0.01f, t)); yield return null; }
                hilos[i].localScale = Vector3.one;
                espinos[i].Dormir(true);
                Sonido.TocarEn(Efecto.Runa, espinos[i].transform.position, 0.6f, 1f + 0.12f * i);
            }
            yield return new WaitForSeconds(segundos);
            for (int i = 0; i < n; i++)
            {
                Vector3 lejos = hilos[i].localRotation * Vector3.forward * hilos[i].GetComponent<MeshFilter>().sharedMesh.bounds.max.z;
                for (float t = 0f; t < 1f; t += Time.deltaTime / 1.1f)
                {
                    hilos[i].localPosition = pie[i] + lejos * t;
                    hilos[i].localScale = new Vector3(1f, 1f, Mathf.Max(0.01f, 1f - t));
                    yield return null;
                }
                hilos[i].gameObject.SetActive(false);
                hilos[i].localPosition = pie[i];
                espinos[i].Dormir(false);
            }
            Mostrar(false);
            Hecho = false;
        }

        IEnumerator Abrirse()
        {
            for (float t = 0f; t < 1f; t += Time.deltaTime / 0.5f)
            {
                despierto.transform.localScale = Vector3.one * (0.4f + 0.6f * Mathf.Sin(t * Mathf.PI * 0.62f) / Mathf.Sin(Mathf.PI * 0.62f));
                yield return null;
            }
            despierto.transform.localScale = Vector3.one;
        }
    }
}
