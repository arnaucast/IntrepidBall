using UnityEngine;

namespace IntrepidBall
{
    /// Pisar las placas en orden, del tronco más bajo al más alto. Un fallo las apaga todas.
    public class PuzzleOrden : MonoBehaviour
    {
        [Tooltip("En el orden correcto")] public Placa[] placas;
        public Puerta puerta;
        public Material apagada, encendida;

        int siguiente;

        public void Pisar(Placa placa)
        {
            if (siguiente >= placas.Length) return;
            int cual = System.Array.IndexOf(placas, placa);
            if (cual < siguiente) return; // ya estaba encendida
            if (cual == siguiente)
            {
                placa.Pintar(encendida);
                if (++siguiente == placas.Length) puerta.Abrir();
                return;
            }
            siguiente = 0;
            foreach (Placa p in placas) p.Pintar(apagada);
            Juego.Instancia.marcador.Avisar("Ese no era el orden... fíjate en los troncos");
        }
    }
}
