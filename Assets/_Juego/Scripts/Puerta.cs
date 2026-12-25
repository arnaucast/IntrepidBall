using UnityEngine;

namespace IntrepidBall
{
    /// Compuerta de piedra. Se hunde hasta quedar a ras del suelo al vencer a sus enemigos o cuando la luz despierta todas sus llaves,
    /// y ya no se vuelve a cerrar aunque mueras.
    public class Puerta : MonoBehaviour
    {
        public Enemigo[] enemigos = new Enemigo[0];
        public Reactivo[] llaves = new Reactivo[0];
        [Tooltip("Piedras de luz de encima: al abrirse quedan planas en el suelo")] public Transform[] ojos = new Transform[0];
        public float hunde = 3f, velocidad = 1.7f;
        public bool Abierta { get; private set; }

        Vector3 cerrada;
        float espera = 0.35f;

        void Awake() => cerrada = transform.position;

        void Update()
        {
            if (Abierta)
            {
                if ((espera -= Time.deltaTime) > 0f) return;
                Vector3 abajo = cerrada + Vector3.down * hunde;
                Vector3 p = Vector3.MoveTowards(transform.position, abajo, velocidad * Time.deltaTime);
                p.x = p == abajo ? cerrada.x : cerrada.x + Mathf.Sin(Time.time * 60f) * 0.025f; // tiembla mientras baja
                transform.position = p;
                foreach (Transform o in ojos) o.localScale = new Vector3(0.5f, Mathf.MoveTowards(o.localScale.y, 0.12f, Time.deltaTime * 0.5f), 0.5f);
                if (cerrada.y - p.y > 1.1f) GetComponent<Collider>().enabled = false;
                return;
            }
            if (enemigos.Length + llaves.Length == 0) return;
            foreach (Enemigo e in enemigos) if (e.Vivo) return;
            foreach (Reactivo r in llaves) if (!r.Hecho) return;
            Abrir();
        }

        public void Abrir()
        {
            if (Abierta) return;
            Abierta = true;
            Sonido.Tocar(Efecto.Puerta, 0.9f);
        }
    }
}
