using UnityEngine;
using UnityEngine.SceneManagement;

namespace IntrepidBall
{
    /// Lo primero que se abre: la primera vez, la introducción; después, el mapa.
    public class Arranque : MonoBehaviour
    {
        /// Para probar un nivel sin pasar los anteriores: ?nivel=3 en la dirección de la web (?prueba=savia también vale).

        void Start()
        {
            string u = Application.absoluteURL;
            for (int q = 0; q < Progreso.Paradas; q++)
                if (Progreso.Existe(q) && (u.EndsWith("nivel=" + (q + 1)) || q == 2 && u.Contains("prueba=savia"))) { SceneManager.LoadScene(Progreso.Escena(q)); return; }
            SceneManager.LoadScene(Introduccion.Vista ? Progreso.EscenaMapa : Introduccion.Escena);
        }
    }
}
