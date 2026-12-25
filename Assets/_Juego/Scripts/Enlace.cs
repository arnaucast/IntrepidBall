using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace IntrepidBall
{
    /// La otra forma de usar la savia: tu rastro es un cauce. Si llegas a la raíz sin que se haya
    /// cortado desde la fuente, la savia corre por él y la riega.
    public class Enlace : MonoBehaviour
    {
        public Transform fuente;
        public Reseco raiz;
        [Tooltip("Resplandor de la fuente: crece mientras tu rastro sigue unido a ella")] public Transform brillo;
        [Tooltip("La gota de luz que corre por el rastro")] public Transform gota;
        public float cerca = 1.6f;
        float unido, tam;
        bool corriendo;

        void Awake() { raiz.cerrado = true; tam = brillo.localScale.x; gota.gameObject.SetActive(false); }

        static float Lejos(Vector3 a, Vector3 b) => new Vector2(a.x - b.x, a.z - b.z).magnitude;

        void LateUpdate()
        {
            Juego j = Juego.Instancia;
            List<Vector3> p = j.savia.Puntos;
            int desde = j.savia.Activa && !j.Muriendo ? Desde(p) : -1;
            unido = Mathf.MoveTowards(unido, desde >= 0 ? 1f : 0f, 4f * Time.deltaTime);
            brillo.localScale = Vector3.one * (tam * (1f + unido * (0.6f + 0.12f * Mathf.Sin(Time.time * 9f)) + 0.08f * Mathf.Sin(Time.time * 2.4f)));
            if (desde < 0 || corriendo || raiz.Curado || !raiz.gameObject.activeInHierarchy) return;
            Vector3 b = j.bola.transform.position, r = raiz.transform.position;
            if (Lejos(b, r) > cerca || Mathf.Abs(b.y - r.y) > 1.8f) return;
            StartCoroutine(Correr(p.GetRange(desde, p.Count - desde)));
        }

        /// El punto del rastro que toca la fuente, si desde ahí llega entero hasta la bola.
        int Desde(List<Vector3> p)
        {
            for (int i = p.Count - 1; i >= 0; i--)
            {
                if (i < p.Count - 1 && Lejos(p[i], p[i + 1]) > 2.2f) return -1;
                if (Lejos(p[i], fuente.position) < 1.3f && Mathf.Abs(p[i].y - fuente.position.y) < 1f) return i;
            }
            return -1;
        }

        IEnumerator Correr(List<Vector3> camino)
        {
            corriendo = true;
            Sonido.Tocar(Efecto.Runa, 0.7f, 1.3f);
            gota.gameObject.SetActive(true);
            for (float t = 0f; t < 1f; t += Time.deltaTime / 0.45f)
            {
                gota.position = camino[Mathf.Min(camino.Count - 1, (int)(t * camino.Count))] + Vector3.up * 0.3f;
                yield return null;
            }
            gota.gameObject.SetActive(false);
            raiz.Curar();
            Sonido.Tocar(Efecto.Runa, 0.8f, 1f);
            corriendo = false;
        }
    }
}
