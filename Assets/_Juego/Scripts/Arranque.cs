using UnityEngine;
using UnityEngine.SceneManagement;

namespace IntrepidBall
{
    /// Lo primero que se abre: la primera vez, la introducción; después, el mapa.
    public class Arranque : MonoBehaviour
    {
        /// Zona de prueba de la idea del nivel 3. Se abre añadiendo ?prueba=savia a la dirección de la web.
        public const string PruebaSavia = "Prueba_Savia";

        void Start()
        {
            if (Application.absoluteURL.Contains("prueba=savia")) { SceneManager.LoadScene(PruebaSavia); return; }
            SceneManager.LoadScene(Introduccion.Vista ? Progreso.EscenaMapa : Introduccion.Escena);
        }
    }
}
