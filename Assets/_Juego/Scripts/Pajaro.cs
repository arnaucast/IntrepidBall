using UnityEngine;

namespace IntrepidBall
{
    /// Pájaro. Posado: picotea y sale volando si te acercas. Si no, cruza el cielo cada cierto tiempo.
    public class Pajaro : MonoBehaviour
    {
        public bool posado;
        public Transform alaIzquierda, alaDerecha, sombra;
        public float velocidad = 7f, altura = 6f, asusta = 3.4f;

        bool volando;
        float espera, fase;
        Vector3 rumbo;

        void Start()
        {
            fase = transform.position.x * 3f + transform.position.z;
            espera = Mathf.Repeat(fase, 5f) + 1f;
            if (!posado) Mostrar(false);
        }

        void Mostrar(bool si)
        {
            foreach (Transform h in transform) h.gameObject.SetActive(si);
        }

        void Update()
        {
            Vector3 b = Juego.Instancia.bola.transform.position;
            if (volando) { Volar(b); return; }
            if (posado)
            {
                Alas(78f);
                float t = Mathf.Repeat(Time.time * 0.8f + fase, 3f);
                transform.localRotation = Quaternion.Euler(t < 0.6f ? Mathf.Sin(t / 0.6f * Mathf.PI * 3f) * 22f : 0f, transform.localEulerAngles.y, 0f);
                Vector3 d = transform.position - b;
                d.y = 0f;
                if (d.magnitude > asusta) return;
                rumbo = (d.normalized + new Vector3(Mathf.Sin(fase) * 0.6f, 0f, 0.5f)).normalized;
                Sonido.TocarEn(Efecto.Aleteo, transform.position, 0.8f, Random.Range(0.9f, 1.2f));
            }
            else
            {
                espera -= Time.deltaTime;
                if (espera > 0f) return;
                float lado = Random.value < 0.5f ? -1f : 1f;
                transform.position = b + new Vector3(lado * 13f, altura, Random.Range(0f, 11f));
                rumbo = new Vector3(-lado, 0f, Random.Range(-0.3f, 0.6f)).normalized;
                Mostrar(true);
            }
            volando = true;
        }

        void Volar(Vector3 b)
        {
            float dt = Time.deltaTime;
            Vector3 p = transform.position + rumbo * velocidad * dt;
            if (posado) p.y = Mathf.MoveTowards(p.y, altura, 5f * dt);
            transform.position = p;
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(rumbo), 8f * dt);
            // Bate unas cuantas veces y planea un momento.
            Alas(Mathf.Repeat(Time.time + fase, 2.2f) < 1.5f || posado ? Mathf.Sin(Time.time * 22f + fase) * 50f : 6f);
            if (sombra != null) sombra.position = new Vector3(p.x + 1.5f, 0.05f, p.z - 1f);
            if ((p - b).sqrMagnitude < 24f * 24f) return;
            volando = false;
            if (posado) { gameObject.SetActive(false); return; }
            espera = Random.Range(3f, 9f);
            Mostrar(false);
        }

        void Alas(float grados)
        {
            alaIzquierda.localRotation = Quaternion.Euler(0f, 0f, -grados);
            alaDerecha.localRotation = Quaternion.Euler(0f, 0f, grados);
        }
    }
}
