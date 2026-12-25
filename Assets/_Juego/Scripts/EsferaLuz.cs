using System.Collections;
using UnityEngine;

namespace IntrepidBall
{
    /// La luz que gira alrededor de la bola: rompe, enciende, espanta y alumbra.
    /// Nace en el altar con las chispas que has reunido y se queda en el mosaico del final.
    public class EsferaLuz : MonoBehaviour
    {
        public Bola bola;
        public Transform luz;
        [Tooltip("Modelo de las chispas que se juntan en el altar")] public GameObject chispa;
        [Tooltip("Círculo en el suelo que enseña hasta dónde llega")] public Transform alcance;
        public float radioGiro = 1.9f;
        public float gradosPorSegundo = 330f;
        public float radioGolpe = 0.5f;
        public float segundosVuelo = 0.6f;

        public bool Activa { get; private set; }

        float angulo, vuelo;
        Vector3 origen;
        Transform altarOrigen, altarDestino;
        readonly Collider[] tocados = new Collider[8];

        void Awake()
        {
            luz.gameObject.SetActive(false);
            alcance.gameObject.SetActive(false);
        }

        /// luzDelAltar: la luz que se ve flotando sobre el altar.
        public void Encender(bool si, Transform luzDelAltar)
        {
            if (Activa == si) return;
            Activa = si;
            vuelo = 0f;
            alcance.gameObject.SetActive(si);
            if (si)
            {
                if (altarDestino != null) altarDestino = null;
                altarOrigen = luzDelAltar;
                origen = luzDelAltar.position;
                luzDelAltar.gameObject.SetActive(false);
                luz.gameObject.SetActive(true);
                Sonido.Tocar(Efecto.Runa, 0.9f, 0.6f);
                StartCoroutine(Reunir(luzDelAltar.position));
            }
            else
            {
                origen = luz.position;
                altarDestino = luzDelAltar;

            }
        }

        /// Las chispas recogidas salen de la bola y se juntan en el altar.
        IEnumerator Reunir(Vector3 centro)
        {
            int n = Mathf.Clamp(Juego.Instancia.Luces, 3, 14);
            var chispas = new Transform[n];
            for (int i = 0; i < n; i++) chispas[i] = Instantiate(chispa).transform;
            for (float t = 0f; t < 1f; t += Time.deltaTime / 0.9f)
            {
                for (int i = 0; i < n; i++)
                {
                    float k = Mathf.Clamp01(t * 1.5f - i * 0.5f / n), a = i * 2.4f + k * 5f;
                    var giro = new Vector3(Mathf.Cos(a), 0.6f, Mathf.Sin(a)) * (Mathf.Sin(k * Mathf.PI) * 2.2f);
                    chispas[i].position = Vector3.Lerp(bola.transform.position, centro, k * k) + giro;
                    chispas[i].localScale = Vector3.one * (0.24f * Mathf.Sin(Mathf.Clamp(k, 0.05f, 0.95f) * Mathf.PI));
                }
                yield return null;
            }
            foreach (Transform c in chispas) Destroy(c.gameObject);
        }

        void LateUpdate()
        {
            if (!luz.gameObject.activeSelf) return;
            vuelo = Mathf.Min(1f, vuelo + Time.deltaTime / segundosVuelo);
            float k = vuelo * vuelo * (3f - 2f * vuelo);
            Vector3 arco = Vector3.up * (Mathf.Sin(k * Mathf.PI) * 1.2f);
            if (!Activa)
            {
                luz.position = Vector3.Lerp(origen, altarDestino.position, k) + arco;
                if (vuelo < 1f) return;
                luz.gameObject.SetActive(false);
                altarDestino.gameObject.SetActive(true);
                return;
            }

            angulo += gradosPorSegundo * Time.deltaTime;
            float r = angulo * Mathf.Deg2Rad;
            Vector3 centro = bola.transform.position;
            luz.position = Vector3.Lerp(origen, centro + new Vector3(Mathf.Cos(r), 0.1f, Mathf.Sin(r)) * radioGiro, k) + arco;
            alcance.position = centro + Vector3.down * 0.42f;
            alcance.localScale = Vector3.one * (radioGiro * k);
            alcance.rotation = Quaternion.Euler(0f, -angulo * 0.15f, 0f);

            int n = Physics.OverlapSphereNonAlloc(luz.position, radioGolpe, tocados,
                Physics.DefaultRaycastLayers, QueryTriggerInteraction.Collide);
            for (int i = 0; i < n; i++)
            {
                if (tocados[i].TryGetComponent(out Enemigo e)) e.GolpeDeEsfera(centro);
                else if (vuelo >= 1f && tocados[i].TryGetComponent(out Reactivo reactivo)) reactivo.Tocar();
            }
        }
    }
}
