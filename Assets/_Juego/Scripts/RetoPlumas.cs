using UnityEngine;

namespace IntrepidBall
{
    /// Cruzar la rama de los pájaros de punta a punta sin que te toquen ni caerte: te llevas la estela de plumas.
    public class RetoPlumas : MonoBehaviour
    {
        [Tooltip("Empieza en esta z y acaba en la otra")] public float desde, hasta;
        int toques, fallos;
        bool dentro;

        void Update()
        {
            Juego j = Juego.Instancia;
            float z = j.bola.transform.position.z;
            if (z < desde) { dentro = true; toques = Bandada.Toques; fallos = j.Fallos; return; }
            if (!dentro || z < hasta || !j.bola.EnSuelo) return;
            dentro = false;
            if (toques != Bandada.Toques || fallos != j.Fallos || Guardado.Tiene("estela.3")) return;
            Guardado.Conseguir("estela.3");
            j.marcador.Avisar("Estela nueva: Plumas", 4f);
            Sonido.Tocar(Efecto.Secreto, 0.9f);
        }
    }
}
