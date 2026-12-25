using UnityEngine;

namespace IntrepidBall
{
    /// Mientras la bola está en el aire, marca dónde va a caer si sigue igual:
    /// blanco = suelo, azul = enemigo que puedes pisar, rojo = vacío.
    /// Cuanto más abajo queda el sitio, más ancho el aro; planeando, una línea lo une con la bola.
    public class AroCaida : MonoBehaviour
    {
        public Bola bola;
        public Renderer aro;
        public LineRenderer guia;
        public Material enSuelo, enEnemigo, enVacio;

        const float Paso = 0.04f;
        const int Pasos = 150;
        float enAire;

        void LateUpdate()
        {
            // Un instante de margen: el balanceo de la balsa no cuenta como salto.
            enAire = bola.EnSuelo ? 0f : enAire + Time.deltaTime;
            bool ver = enAire > 0.07f && !Juego.Instancia.Terminado;
            aro.enabled = ver;
            guia.enabled = ver && bola.Planeando;
            if (!ver) return;

            Vector3 p = bola.transform.position, v = bola.Velocidad;
            Vector3 vacio = p;
            for (int i = 0; i < Pasos; i++)
            {
                if (bola.Planeando) v.y = -bola.caidaPlaneando;
                else v.y -= bola.gravedad * Paso;
                Vector3 q = p + v * Paso;
                if (v.y < 0f)
                {
                    foreach (Enemigo e in Juego.Instancia.Enemigos)
                        if (e.SePuedePisar && e.isActiveAndEnabled && (e.transform.position - q).sqrMagnitude < 1.2f)
                        {
                            Marcar(e.transform.position + Vector3.up * 0.7f, enEnemigo);
                            return;
                        }
                    if (Physics.Linecast(p, q + Vector3.down * Bola.Radio, out RaycastHit h,
                            Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore) && h.normal.y > 0.5f)
                    {
                        Marcar(h.point, enSuelo);
                        return;
                    }
                    if (p.y > bola.AlturaSuelo) vacio = q;
                }
                p = q;
            }
            vacio.y = bola.AlturaSuelo;
            Marcar(vacio, enVacio);
        }

        void Marcar(Vector3 donde, Material material)
        {
            transform.position = donde + Vector3.up * 0.06f;
            float baja = Mathf.Max(0f, bola.transform.position.y - Bola.Radio - donde.y);
            transform.localScale = Vector3.one * (1f + Mathf.Min(1.4f, baja * 0.16f));
            guia.sharedMaterial = material;
            guia.SetPosition(0, bola.transform.position + Vector3.down * 0.3f);
            guia.SetPosition(1, transform.position);
            aro.sharedMaterial = material;
        }
    }
}
