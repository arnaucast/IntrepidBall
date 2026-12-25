using System.Collections;
using UnityEngine;

namespace IntrepidBall
{
    /// Un reto de savia: cuando todo lo suyo está curado, se marchita la zarza que cierra el paso.
    public class EtapaSavia : MonoBehaviour
    {
        public Reseco[] cosas;
        [Tooltip("Tienen que caber todas en el mismo círculo")] public bool juntas;
        [Tooltip("Zarza que cierra el paso. Vacía = es la última etapa")] public Transform cierra;
        bool hecha;
        int antes;

        void Update()
        {
            if (hecha) return;
            int n = 0;
            foreach (Reseco r in cosas) if (r.Curado) n++;
            if (n == cosas.Length) { hecha = true; StartCoroutine(Abrir()); return; }
            if (juntas && n > antes) foreach (Reseco r in cosas) if (r.Curado) r.Secar(1.5f);
            antes = n;
        }

        IEnumerator Abrir()
        {
            Juego j = Juego.Instancia;
            if (cierra == null)
            {
                Sonido.Tocar(Efecto.Meta, 0.9f);
                float t0 = j.Tiempo;
                j.marcador.Avisar($"¡Prueba superada en {(int)t0 / 60}:{t0 % 60f:00}!", 600f);
                yield break;
            }
            Sonido.Tocar(Efecto.Derrumbe, 0.4f, 1.3f);
            j.camara.Temblar(0.3f);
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
