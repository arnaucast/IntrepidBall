using UnityEngine;

namespace IntrepidBall
{
    public enum TipoColeccionable { Luz, Escudo, Gema, SkinSecreta, Hoja }

    public class Coleccionable : MonoBehaviour
    {
        public TipoColeccionable tipo;
        public Transform visual;

        void Update() => visual.Rotate(0f, 120f * Time.deltaTime, 0f, Space.World);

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
                    j.marcador.Avisar("Has encontrado una skin secreta", 4f);
                    Sonido.Tocar(Efecto.Secreto, 0.9f);
                    break;
            }
            Destello.Crear(transform.position, visual.GetComponentInChildren<Renderer>().sharedMaterial);
            gameObject.SetActive(false);
        }
    }
}
