using UnityEngine;

namespace IntrepidBall
{
    /// Si te sales del camino, la bola cae por fuera y se la ve caer: nunca pasa por debajo de la madera.
    public class BordeSenda : MonoBehaviour
    {
        public Vector3[] puntos;
        public float medio = 1f;

        void FixedUpdate()
        {
            Juego j = Juego.Instancia;
            Bola b = j.bola;
            if (b.EnSuelo || j.Muriendo) return;
            Vector3 p = b.transform.position;
            if (p.z < puntos[0].z - 1f || p.z > puntos[puntos.Length - 1].z + 1f) return;
            int c = 0;
            float cerca = 1e9f;
            for (int i = 0; i < puntos.Length; i++)
            {
                float d = (puntos[i].x - p.x) * (puntos[i].x - p.x) + (puntos[i].z - p.z) * (puntos[i].z - p.z);
                if (d < cerca) { cerca = d; c = i; }
            }
            Vector3 q = puntos[c];
            if (p.y > q.y + 0.42f || cerca > (medio + 1.6f) * (medio + 1.6f)) return;
            var fuera = new Vector3(p.x - q.x, 0f, p.z - q.z);
            b.Caer(fuera.sqrMagnitude > 0.001f ? fuera.normalized * 5f : Vector3.right * 5f);
        }
    }
}
