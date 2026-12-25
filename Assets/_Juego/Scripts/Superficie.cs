using UnityEngine;

namespace IntrepidBall
{
    public enum Suelo { Tierra, Piedra, Madera, Agua }

    /// De qué está hecho lo que se pisa: cambia cómo suena rodar y caer. Sin esto, es tierra.
    public class Superficie : MonoBehaviour
    {
        public Suelo suelo;
    }
}
