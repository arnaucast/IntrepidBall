using UnityEngine;

namespace IntrepidBall
{
    /// La zarza sube detrás de ti. No corre mucho, pero no se para.
    public class MareaZarza : MonoBehaviour
    {
        [Tooltip("Metro en el que la bola la despierta y metro donde se rinde")] public float despierta, acaba;
        public float velocidad = 0.9f;
        [Tooltip("Altura del suelo a lo largo del camino: metro y altura")] public Vector2[] alturas;
        float z0, z;
        bool viva;

        void Start() { z0 = z = transform.position.z; Ver(false); }

        /// Hasta que te persigue no se ve: quieta parecería una barrera.
        void Ver(bool si) { foreach (Renderer r in GetComponentsInChildren<Renderer>()) r.enabled = si; }

        void Update()
        {
            Juego j = Juego.Instancia;
            float b = j.bola.transform.position.z;
            // Al reaparecer te deja la misma ventaja que tenías al llegar.
            if (j.Muriendo) { if (viva) Ver(false); viva = false; return; }
            if (!viva) { if (b < despierta || b > acaba) return; viva = true; Ver(true); z = Mathf.Max(z0, b - 6f); Sonido.Tocar(Efecto.Derrumbe, 0.5f, 0.7f); }
            if (b < acaba) Sonido.Tensar();
            z = Mathf.Min(acaba - 3f, z + (b - z > 11f ? 2.2f : 1f) * velocidad * Time.deltaTime);
            float y = 0f;
            foreach (Vector2 a in alturas) if (z >= a.x) y = a.y;
            Vector3 p = transform.position;
            transform.position = new Vector3(p.x, Mathf.MoveTowards(p.y, y, 4f * Time.deltaTime), z);
            foreach (Transform t in transform) t.localScale = Vector3.one * (1f + 0.07f * Mathf.Sin(Time.time * 3f + t.localPosition.x * 2f));
            if (b < z + 1.1f && b > z - 6f) j.AlFoso();
        }
    }
}
