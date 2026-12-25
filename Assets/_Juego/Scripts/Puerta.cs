using UnityEngine;

namespace IntrepidBall
{
    /// Se hunde al vencer a sus enemigos, o cuando un puzzle la abre.
    public class Puerta : MonoBehaviour
    {
        public Enemigo[] enemigos = new Enemigo[0];
        public bool Abierta { get; private set; }

        Vector3 cerrada;

        void Awake() => cerrada = transform.position;

        void Update()
        {
            if (Abierta)
            {
                transform.position = Vector3.MoveTowards(transform.position, cerrada + Vector3.down * 4f, 6f * Time.deltaTime);
                return;
            }
            if (enemigos.Length == 0) return;
            foreach (Enemigo e in enemigos) if (e.Vivo) return;
            Abrir();
        }

        public void Abrir()
        {
            if (Abierta) return;
            Abierta = true;
            GetComponent<Collider>().enabled = false;
            Juego.Instancia.marcador.Avisar("La puerta se abre");
        }
    }
}
