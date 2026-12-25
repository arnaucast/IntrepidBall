using UnityEngine;

namespace IntrepidBall
{
    public enum TipoColeccionable { Luz, Escudo, Gema, SkinSecreta, Hoja }

    public class Coleccionable : MonoBehaviour
    {
        public TipoColeccionable tipo;
        public Transform visual;

        void Update() => visual.Rotate(0f, 120f * Time.deltaTime, 0f, Space.World);

        void Start()
        {
            // La bola escondida se ve tal cual es.
            int n = IntrepidBall.Coleccion.DelNivel(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
            if (tipo != TipoColeccionable.SkinSecreta || n <= 0) return;
            foreach (Renderer r in visual.GetComponentsInChildren<Renderer>()) if (r.sharedMaterial.shader.name.EndsWith("Bosque")) r.enabled = false;
            Transform f = IntrepidBall.Coleccion.Modelo(n, transform);
            f.SetParent(visual, true);
            f.localRotation = Quaternion.identity;
        }

        void Volver() => gameObject.SetActive(true);

        void OnTriggerStay(Collider otro)
        {
            if (!otro.TryGetComponent(out Bola bola)) return;
            Juego j = Juego.Instancia;
            switch (tipo)
            {
                case TipoColeccionable.Luz:
                    j.SumarLuz();
                    break;
                case TipoColeccionable.Escudo:
                    if (!j.RecuperarEscudo()) return; // se queda ahí hasta que lo necesites
                    break;
                case TipoColeccionable.Hoja:
                    if (bola.TieneHoja) return;
                    bola.DarHoja();
                    Sonido.Tocar(Efecto.Planear, 0.8f, 1.2f);
                    Invoke(nameof(Volver), 3f); // otra hoja brota en el mismo sitio
                    break;
                case TipoColeccionable.Gema:
                    j.GemaNueva |= !Guardado.Tiene("gema." + j.idNivel);
                    Guardado.Conseguir("gema." + j.idNivel);
                    j.marcador.Avisar("Gema del bosque", 4f);
                    Sonido.Tocar(Efecto.Secreto, 0.9f);
                    break;
                case TipoColeccionable.SkinSecreta:
                    j.SkinNueva |= !Guardado.Tiene("skin." + j.idNivel);
                    Guardado.Conseguir("skin." + j.idNivel);
                    int n = IntrepidBall.Coleccion.DelNivel(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
                    IntrepidBall.Coleccion.Poner(false, n);
                    j.marcador.Avisar($"Bola nueva: {IntrepidBall.Coleccion.Nombre(false, n)}", 4f);
                    Sonido.Tocar(Efecto.Secreto, 0.9f);
                    break;
            }
            Destello.Crear(transform.position, visual.GetComponentInChildren<Renderer>().sharedMaterial);
            gameObject.SetActive(false);
        }
    }
}
