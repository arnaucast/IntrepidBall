using System.Collections;
using UnityEngine;

namespace IntrepidBall
{
    /// Un árbol que se viene abajo. Primero cruje y su sombra crece en el sitio donde va a caer.
    public class Derribo : MonoBehaviour
    {
        [Tooltip("Lo que se mueve: el tronco, de pie a lo largo de Y")] public Transform arbol;
        [Tooltip("Hacia dónde cae")] public Vector3 hacia = Vector3.right;
        [Tooltip("Grados que gira desde que está de pie")] public float grados = 96f;
        public float largo = 12f, radio = 0.5f;
        public float segundosAviso = 0.85f, segundosCaida = 0.5f;
        [Tooltip("Franja oscura que avisa")] public Transform sombra;
        [Tooltip("Hace daño mientras cae")] public bool golpea = true;
        [Tooltip("Después sigue cayendo hasta perderse de vista")] public bool seHunde = true;
        [Tooltip("Se aparta por el suelo en vez de caer")] public bool seAparta;
        [Tooltip("Metro del camino en el que la bola lo provoca (lo usa la embestida del ciervo)")] public float dispara;

        public bool Hecho { get; private set; }
        Vector3 inicio, tamSombra;
        Quaternion giro;

        void Awake()
        {
            inicio = arbol.localPosition;
            giro = arbol.localRotation;
            if (sombra == null) return;
            tamSombra = sombra.localScale;
            sombra.gameObject.SetActive(false);
        }

        public void Caer()
        {
            if (Hecho) return;
            Hecho = true;
            StartCoroutine(seAparta ? Apartarse() : Caida());
        }

        /// Otra vez en pie, para un nuevo intento.
        public void Levantar()
        {
            StopAllCoroutines();
            Hecho = false;
            arbol.gameObject.SetActive(true);
            arbol.localPosition = inicio;
            arbol.localRotation = giro;
            if (sombra != null) sombra.gameObject.SetActive(false);
        }

        IEnumerator Apartarse()
        {
            Sonido.TocarEn(Efecto.Derrumbe, transform.position, 0.8f, 1.25f);
            Juego.Instancia.camara.Temblar(0.25f);
            foreach (Collider c in GetComponentsInChildren<Collider>()) c.enabled = false;
            for (float t = 0f; t < 1f; t += Time.deltaTime / segundosCaida)
            {
                float k = 1f - (1f - t) * (1f - t);
                arbol.localPosition = inicio + hacia * k + Vector3.up * Mathf.Sin(k * Mathf.PI) * 0.7f;
                arbol.localRotation = Quaternion.AngleAxis(grados * k, Vector3.up) * giro;
                foreach (Transform z in arbol) z.localScale = Vector3.one * (1f - k); // la zarza se suelta y se deshace
                yield return null;
            }
            // Donde queda, estorba: es un tronco como los demás, que se salta.
            arbol.localPosition = inicio + hacia;
            arbol.localRotation = Quaternion.AngleAxis(grados, Vector3.up) * giro;
            foreach (Collider c in GetComponentsInChildren<Collider>()) c.enabled = true;
        }

        IEnumerator Caida()
        {
            Vector3 eje = Vector3.Cross(Vector3.up, hacia).normalized;
            Sonido.TocarEn(Efecto.Derrumbe, Juego.Instancia.bola.transform.position + hacia * -3f, 0.8f, Random.Range(0.92f, 1.08f));
            if (sombra != null) sombra.gameObject.SetActive(true);
            for (float t = 0f; t < 1f; t += Time.deltaTime / segundosAviso)
            {
                if (sombra != null) sombra.localScale = new Vector3(tamSombra.x, 1f, tamSombra.z * (0.25f + 0.75f * t));
                arbol.localRotation = Quaternion.AngleAxis(Mathf.Sin(t * 40f) * 1.2f + 7f * t * t, eje) * giro;
                yield return null;
            }
            for (float t = 0f; t < 1f; t += Time.deltaTime / segundosCaida)
            {
                Poner(Mathf.Lerp(7f, grados, t * t), eje);
                yield return null;
            }
            Juego.Instancia.camara.Temblar(0.45f);
            if (sombra != null) sombra.gameObject.SetActive(false);
            if (!seHunde) yield break;
            for (float t = 0f; t < 1.6f; t += Time.deltaTime)
            {
                arbol.localPosition = inicio + Vector3.down * (2f + 9f * t) * t;
                Poner(grados + 8f * t, eje, t < 0.15f);
                yield return null;
            }
            arbol.gameObject.SetActive(false);
        }

        void Poner(float a, Vector3 eje, bool pega = true)
        {
            arbol.localRotation = Quaternion.AngleAxis(a, eje) * giro;
            if (!golpea || !pega) return;
            Vector3 p = Juego.Instancia.bola.transform.position, o = arbol.position, d = arbol.up;
            float k = Mathf.Clamp(Vector3.Dot(p - o, d), 0f, largo);
            float cerca = radio + Bola.Radio - 0.12f;
            if ((p - o - d * k).sqrMagnitude < cerca * cerca) Juego.Instancia.Golpe(o + d * k);
        }
    }
}
