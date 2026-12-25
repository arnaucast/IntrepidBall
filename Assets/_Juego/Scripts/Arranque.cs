using UnityEngine;
using UnityEngine.SceneManagement;

namespace IntrepidBall
{
    /// Lo primero que se abre: la primera vez, la introducción; después, el mapa.
    public class Arranque : MonoBehaviour
    {
        void Start()
        {
            SceneManager.LoadScene(Introduccion.Vista ? Progreso.EscenaMapa : Introduccion.Escena);
        }
    }
}
