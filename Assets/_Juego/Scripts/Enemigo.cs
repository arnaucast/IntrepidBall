using UnityEngine;

namespace IntrepidBall
{
    public enum TipoEnemigo
    {
        Salton,   // te persigue a saltitos: se pisa
        Espino,   // te persigue: solo cae con la esfera
        Flotador  // quieto sobre el vacío: se pisa para impulsarse y vuelve a salir
    }

    public class Enemigo : MonoBehaviour
    {
        public TipoEnemigo tipo;
        public Transform visual;
        public int vida = 1;
        public float velocidad = 3f;
        public float distanciaAviso = 9f;
        [Tooltip("Altura a la que lanza a la bola al pisarlo")]
        public float alturaRebote = 3.5f;
        [Tooltip("Zona de la que no puede salir")]
        public Vector2 zonaMin, zonaMax;

        public bool Vivo { get; private set; } = true;
        public bool SePuedePisar => Vivo && tipo != TipoEnemigo.Espino;

        Collider choque;
        Vector3 inicio, escala, empuje;
        float reaparece, inmuneHasta, fase;

        void Awake()
        {
            choque = GetComponent<Collider>();
            inicio = transform.position;
            escala = visual.localScale;
            fase = inicio.x + inicio.z;
        }

        void Update()
        {
            if (!Vivo)
            {
                if (tipo == TipoEnemigo.Flotador && Time.time > reaparece) Revivir();
                return;
            }
            if (tipo == TipoEnemigo.Flotador)
            {
                visual.localPosition = Vector3.up * Mathf.Sin(Time.time * 2f + fase) * 0.1f;
                return;
            }

            float dt = Time.deltaTime;
            Vector3 hacia = Juego.Instancia.bola.transform.position - transform.position;
            hacia.y = 0f;
            bool persigue = hacia.sqrMagnitude < distanciaAviso * distanciaAviso && !Juego.Instancia.Terminado;
            empuje = Vector3.MoveTowards(empuje, Vector3.zero, 25f * dt);
            Vector3 p = transform.position + (empuje + (persigue ? hacia.normalized * velocidad : Vector3.zero)) * dt;
            p.x = Mathf.Clamp(p.x, zonaMin.x, zonaMax.x);
            p.z = Mathf.Clamp(p.z, zonaMin.y, zonaMax.y);
            transform.position = p;

            if (tipo == TipoEnemigo.Salton)
                visual.localPosition = Vector3.up * (persigue ? Mathf.Abs(Mathf.Sin(Time.time * 6f + fase)) * 0.4f : 0f);
            else
                visual.Rotate(0f, 160f * dt, 0f, Space.World);
        }

        void OnTriggerEnter(Collider otro) => Tocar(otro);
        void OnTriggerStay(Collider otro) => Tocar(otro);

        void Tocar(Collider otro)
        {
            if (!Vivo || !otro.TryGetComponent(out Bola bola)) return;
            bool desdeArriba = bola.transform.position.y > transform.position.y + 0.35f && bola.Velocidad.y < 0.5f;
            if (tipo != TipoEnemigo.Espino && desdeArriba)
            {
                bola.Rebotar(alturaRebote);
                Morir();
            }
            else if (tipo != TipoEnemigo.Flotador)
                Juego.Instancia.Golpe(transform.position);
        }

        /// Golpe de la esfera de luz. Solo afecta a los espinos.
        public void GolpeDeEsfera(Vector3 desde)
        {
            if (!Vivo || tipo != TipoEnemigo.Espino || Time.time < inmuneHasta) return;
            inmuneHasta = Time.time + 0.4f;
            Vector3 fuera = transform.position - desde;
            fuera.y = 0f;
            empuje = fuera.normalized * 9f;
            vida--;
            visual.localScale = escala * (vida > 0 ? 0.8f : 1f);
            if (vida <= 0) Morir();
        }

        void Morir()
        {
            Vivo = false;
            reaparece = Time.time + 2.5f;
            choque.enabled = false;
            visual.gameObject.SetActive(false);
            Destello.Crear(transform.position, visual.GetComponentInChildren<Renderer>().sharedMaterial);
        }

        void Revivir()
        {
            Vivo = true;
            choque.enabled = true;
            visual.gameObject.SetActive(true);
        }
    }
}
