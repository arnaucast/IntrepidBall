using System.Collections;
using UnityEngine;

namespace IntrepidBall
{
    public enum TipoReactivo { Cristal, Runa, Flor, Capullo }

    /// Lo que responde a la esfera de luz: el cristal se rompe, la runa se enciende, los capullos despiertan a la flor.
    public class Reactivo : MonoBehaviour
    {
        public TipoReactivo tipo;
        [Tooltip("Apagado y encendido")] public GameObject dormido, despierto;
        [Tooltip("Flor: capullos que tienen que despertar antes")] public Reactivo[] llaves = new Reactivo[0];
        [Tooltip("Flor: la zarza que cierra el paso y se retira")] public Transform cierra;
        [Tooltip("Capullo: la luz que corre por su raíz hasta la flor")] public Transform[] hilos = new Transform[0];

        /// Capullo: su luz ya ha llegado a la flor.
        public bool Llegado { get; private set; }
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
            if (tipo >= TipoReactivo.Flor && !Hecho) dormido.transform.localScale = Vector3.one * (1f + 0.06f * Mathf.Sin(Time.time * 2.4f));
            if (tipo == TipoReactivo.Flor && !Hecho)
            {
                foreach (Reactivo r in llaves) if (!r.Llegado) return;
                Hecho = true;
                Mostrar(true);
                StartCoroutine(Florecer());
            }
            // Al cruzar la fila de una runa la luz siempre la alcanza: nadie se queda encerrado por medio metro.
            if (tipo == TipoReactivo.Runa && !Hecho && j.esfera.Activa && Mathf.Abs(j.bola.transform.position.z - transform.position.z) < 0.7f) Tocar();
        }

        public void Tocar()
        {
            if (Hecho || tipo == TipoReactivo.Flor) return; // la flor solo despierta desde sus raíces
            Hecho = true;
            Mostrar(true);
            if (tipo == TipoReactivo.Cristal)
            {
                Sonido.Tocar(Efecto.Cristal, 0.9f);
                Destello.Crear(transform.position + Vector3.up * 0.4f, dormido.GetComponentInChildren<Renderer>().sharedMaterial);
                return;
            }
            Sonido.Tocar(Efecto.Runa, 0.7f);
            if (tipo == TipoReactivo.Capullo) StartCoroutine(Correr());
        }

        /// La luz sale del capullo y corre por su raíz hasta la flor. Se queda encendida: se ve cuántas faltan.
        IEnumerator Correr()
        {
            StartCoroutine(Abrirse());
            foreach (Transform h in hilos)
            {
                h.gameObject.SetActive(true);
                for (float t = 0f; t < 1f; t += Time.deltaTime / 0.9f) { h.localScale = new Vector3(1f, 1f, Mathf.Max(0.01f, t)); yield return null; }
                h.localScale = Vector3.one;
            }
            Sonido.Tocar(Efecto.Luz, 0.6f, 0.8f);
            Llegado = true;
        }

        /// Con los tres despiertos el corazón se abre y la zarza que cerraba el paso se marchita para siempre.
        IEnumerator Florecer()
        {
            StartCoroutine(Abrirse());
            Sonido.Tocar(Efecto.Runa, 0.9f, 0.75f);
            Sonido.Tocar(Efecto.Derrumbe, 0.4f, 1.3f);
            Juego.Instancia.camara.Temblar(0.35f);
            foreach (Collider c in cierra.GetComponentsInChildren<Collider>()) c.enabled = false;
            var pies = new Vector3[cierra.childCount];
            for (int i = 0; i < pies.Length; i++) pies[i] = cierra.GetChild(i).localScale;
            for (float t = 0f; t < 1f; t += Time.deltaTime / 0.9f)
            {
                for (int i = 0; i < pies.Length; i++)
                {
                    // Del centro a las orillas.
                    float lejos = Mathf.Abs(cierra.GetChild(i).localPosition.x) / 5f, k = Mathf.Clamp01(t * 1.8f - lejos * 0.8f);
                    cierra.GetChild(i).localScale = pies[i] * (1f - k * k);
                }
                yield return null;
            }
            cierra.gameObject.SetActive(false);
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
