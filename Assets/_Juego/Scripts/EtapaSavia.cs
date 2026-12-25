using System.Collections;
using UnityEngine;

namespace IntrepidBall
{
    /// Un reto de savia: cuando todo lo suyo está curado, se marchita la zarza que cierra el paso.
    public class EtapaSavia : MonoBehaviour
    {
        public Reseco[] cosas = new Reseco[0];
        [Tooltip("Otros retos que tienen que estar hechos antes")] public EtapaSavia[] llaves = new EtapaSavia[0];
        [Tooltip("Tienen que caber todas en el mismo círculo")] public bool juntas;
        [Tooltip("Zarza que cierra el paso, si la hay")] public Transform cierra;
        [Tooltip("Lo que aparece y lo que desaparece al conseguirlo")] public GameObject[] enciende = new GameObject[0];
        public GameObject[] apaga = new GameObject[0];
        public bool Hecha { get; private set; }
        int antes;

        void Awake() { foreach (GameObject g in enciende) g.SetActive(false); }

        void Update()
        {
            if (Hecha) return;
            int n = 0;
            foreach (Reseco r in cosas) if (r.Curado) n++;
            bool abiertas = true;
            foreach (EtapaSavia e in llaves) abiertas &= e.Hecha;
            if (n == cosas.Length && abiertas) { Hecha = true; StartCoroutine(Abrir()); return; }
            if (juntas && n > antes) foreach (Reseco r in cosas) if (r.Curado) r.Secar(1.5f);
            antes = n;
        }

        IEnumerator Abrir()
        {
            foreach (GameObject g in enciende) g.SetActive(true);
            foreach (GameObject g in apaga) g.SetActive(false);
            if (enciende.Length > 0) Sonido.Tocar(Efecto.Secreto, 0.6f, 0.8f);
            if (cierra != null) yield return Retirar(cierra);
        }

        /// Una barrera de zarza se encoge y deja pasar.
        public static IEnumerator Retirar(Transform cierra)
        {
            Sonido.Tocar(Efecto.Derrumbe, 0.4f, 1.3f);
            Juego.Instancia.camara.Temblar(0.3f);
            foreach (Collider c in cierra.GetComponentsInChildren<Collider>()) c.enabled = false;
            for (float t = 0f; t < 1f; t += Time.deltaTime / 0.9f)
            {
                foreach (Transform z in cierra) z.localScale = Vector3.one * (1f - t * t);
                yield return null;
            }
            cierra.gameObject.SetActive(false);
        }
    }
}
