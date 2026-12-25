using UnityEngine;

namespace IntrepidBall
{
    public enum TipoColeccionable { Luz, Escudo, Gema, SkinSecreta }

    public class Coleccionable : MonoBehaviour
    {
        public TipoColeccionable tipo;
        public Transform visual;

        void Update() => visual.Rotate(0f, 120f * Time.deltaTime, 0f, Space.World);

        void OnTriggerStay(Collider otro)
        {
            if (!otro.TryGetComponent(out Bola _)) return;
            Juego j = Juego.Instancia;
            switch (tipo)
            {
                case TipoColeccionable.Luz:
                    j.SumarLuz();
                    break;
                case TipoColeccionable.Escudo:
                    if (!j.RecuperarEscudo()) return; // se queda ahí hasta que lo necesites
                    break;
                case TipoColeccionable.Gema:
                    Guardado.Conseguir("gema." + j.idNivel);
                    j.marcador.Avisar("¡GEMA DEL BOSQUE! 1 de 10", 4f);
                    break;
                case TipoColeccionable.SkinSecreta:
                    Guardado.Conseguir("skin." + j.idNivel);
                    j.marcador.Avisar("¡Skin secreta desbloqueada!", 4f);
                    break;
            }
            Destello.Crear(transform.position, visual.GetComponentInChildren<Renderer>().sharedMaterial);
            gameObject.SetActive(false);
        }
    }
}
