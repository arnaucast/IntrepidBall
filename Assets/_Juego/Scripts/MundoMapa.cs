using System;
using System.Collections.Generic;
using UnityEngine;

namespace IntrepidBall
{
    /// El Gran Árbol y sus cinco tierras. Solo sabe enseñarse más vivo o más enfermo:
    /// lo mandan el menú (Mapa) y la introducción.
    public class MundoMapa : MonoBehaviour
    {
        [Serializable]
        public class Tierra
        {
            public Vector3 centro;
            [Tooltip("Todo lo que pierde el color cuando enferma")] public Renderer[] cuerpos;
            public GameObject oro, azul;
            [Tooltip("Zarzas que cierran la raíz y la tierra")] public Transform[] zarzas;
            [Tooltip("Su rama del Árbol: brotes y copa entera")] public Transform brotes, copa;
            [Tooltip("De la tierra a la plaza, por encima de la raíz")] public Vector3[] camino;
            [Tooltip("Se enciende cuando la luz llega a su guardián")] public Transform destello;
        }

        [Serializable]
        public class Parada
        {
            public Vector3 p;
            public GameObject hecha, actual, cerrada, sendaOro, sendaAzul, gema, hueco;
        }

        public Tierra[] tierras;
        public Parada[] paradas;
        [Tooltip("Tronco y plaza: mejoran con la media de las cinco")] public Renderer[] centro;
        public GameObject[] huecos, gemas;
        public Transform puerta, corazon, resplandor;
        public Transform[] lava;
        public Ambiente ambiente;

        public float[] Vida { get; } = new float[5];
        static readonly int idVida = Shader.PropertyToID("_Vida");
        List<Material>[] tintes;
        Vector3 tamCorazon, tamResplandor;
        Vector3[] tamLava, tamDestello;
        Vector3[][] tamZarzas;

        void Awake() => Preparar();

        void Preparar()
        {
            if (tintes != null) return;
            tintes = new List<Material>[6];
            for (int i = 0; i < 6; i++) tintes[i] = Propios(i < 5 ? tierras[i].cuerpos : centro);
            tamCorazon = corazon.localScale;
            tamResplandor = resplandor.localScale;
            tamLava = Array.ConvertAll(lava, t => t.localScale);
            tamDestello = Array.ConvertAll(tierras, t => t.destello.localScale);
            tamZarzas = Array.ConvertAll(tierras, t => Array.ConvertAll(t.zarzas, z => z.localScale));
            foreach (Tierra t in tierras) t.destello.gameObject.SetActive(false);
        }

        /// Cada tierra lleva su copia del material, para poder enfermar sola.
        static List<Material> Propios(Renderer[] rs)
        {
            var copias = new Dictionary<Material, Material>();
            foreach (Renderer r in rs)
            {
                if (!copias.TryGetValue(r.sharedMaterial, out Material m)) copias[r.sharedMaterial] = m = new Material(r.sharedMaterial);
                r.sharedMaterial = m;
            }
            return new List<Material>(copias.Values);
        }

        public float Media => (Vida[0] + Vida[1] + Vida[2] + Vida[3] + Vida[4]) / 5f;

        public void PonerVida(int i, float v)
        {
            Preparar();
            Vida[i] = v;
            foreach (Material m in tintes[i]) m.SetFloat(idVida, v);
            float media = Media;
            foreach (Material m in tintes[5]) m.SetFloat(idVida, 0.35f + 0.65f * media);
            tierras[i].brotes.localScale = Vector3.one * Mathf.SmoothStep(0f, 1f, v * 2.5f);
            tierras[i].copa.localScale = Vector3.one * Mathf.SmoothStep(0f, 1f, (v - 0.8f) * 5f);
            corazon.localScale = tamCorazon * (0.45f + 0.55f * media);
            resplandor.localScale = tamResplandor * (0.35f + 0.65f * media);
        }

        /// El cielo también mejora con las tierras.
        public void Ambientar()
        {
            float v = Media;
            ambiente.sol = Color.Lerp(new Color(0.81f, 0.64f, 0.44f) * 1.15f, new Color(1f, 0.69f, 0.28f) * 1.45f, v);
            ambiente.niebla = Color.Lerp(new Color(0.027f, 0.102f, 0.127f), new Color(0.332f, 0.578f, 0.479f), v);
            ambiente.Aplicar();
            Color c = Color.Lerp(new Color(0.09f, 0.2f, 0.24f), new Color(0.44f, 0.58f, 0.53f), v);
            Camera.main.backgroundColor = c;
        }

        /// 0 = sin zarzas, 1 = cerrada del todo.
        public void Enzarzar(int i, float cuanto)
        {
            Preparar();
            Transform[] zs = tierras[i].zarzas;
            for (int k = 0; k < zs.Length; k++)
            {
                float t = Mathf.Clamp01(cuanto * 2f - (float)k / zs.Length);
                zs[k].gameObject.SetActive(t > 0f);
                zs[k].localScale = tamZarzas[i][k] * Mathf.SmoothStep(0f, 1f, t);
            }
        }

        public void Savia(int i, bool oro, bool azul)
        {
            tierras[i].oro.SetActive(oro);
            tierras[i].azul.SetActive(azul);
        }

        public void PonerParada(int q, bool hecha, bool abierta)
        {
            Parada p = paradas[q];
            p.hecha.SetActive(hecha);
            p.actual.SetActive(!hecha && abierta);
            p.cerrada.SetActive(!hecha && !abierta);
            if (p.sendaOro == null) return;
            p.sendaOro.SetActive(hecha);
            p.sendaAzul.SetActive(!hecha && Vida[q / 4] > 0f);
        }

        public void PonerGema(int q, bool tiene)
        {
            Parada p = paradas[q];
            if (p.gema == null) return;
            p.gema.SetActive(tiene);
            p.hueco.SetActive(!tiene);
        }

        /// Cuántos huecos de la puerta están llenos. Con cada uno asoma más lava.
        public void PonerPuerta(int cuantas)
        {
            Preparar();
            for (int i = 0; i < gemas.Length; i++) { gemas[i].SetActive(i < cuantas); huecos[i].SetActive(i >= cuantas); }
            Brasa(0.35f + 0.65f * Mathf.Clamp01(cuantas / (float)gemas.Length));
        }

        public void Brasa(float fuerza)
        {
            for (int i = 0; i < lava.Length; i++) lava[i].localScale = tamLava[i] * fuerza;
        }

        public void Destello(int i, float fuerza)
        {
            tierras[i].destello.gameObject.SetActive(fuerza > 0f);
            tierras[i].destello.localScale = tamDestello[i] * fuerza;
        }

        /// Punto de la raíz: 0 = en la plaza, 1 = en la tierra.
        public Vector3 EnRaiz(int i, float t)
        {
            Vector3[] c = tierras[i].camino;
            float f = (1f - Mathf.Clamp01(t)) * (c.Length - 1);
            int k = Mathf.Min((int)f, c.Length - 2);
            return transform.TransformPoint(Vector3.Lerp(c[k], c[k + 1], f - k));
        }
    }
}
