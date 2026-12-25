using UnityEngine;

namespace IntrepidBall
{
    /// Un brote seco. Al rodearlo con savia revive; si te pones encima, crece y te sube. A los pocos segundos se encoge.
    public class Brote : MonoBehaviour
    {
        public Reseco semilla;
        public Rigidbody plataforma;
        [Tooltip("Metros que sube")] public float sube = 2.8f;
        [Tooltip("Segundos que aguanta arriba")] public float aguanta = 3f;
        [Tooltip("Segundos que espera vivo a que te subas. Después se vuelve a secar")] public float espera = 7f;
        public float radio = 1.3f;

        enum Fase { Quieto, Sube, Arriba, Baja }
        Fase fase;
        float t, vivoHasta, encima;
        Vector3 pie;

        void Awake()
        {
            pie = plataforma.position;
            semilla.AlCurar = () => { vivoHasta = Time.time + espera; encima = 0f; };
        }

        void FixedUpdate()
        {
            Juego j = Juego.Instancia;
            float dt = Time.fixedDeltaTime;
            switch (fase)
            {
                case Fase.Quieto:
                    if (!semilla.Curado) break;
                    Vector3 d = j.bola.transform.position - pie;
                    bool sobre = !j.Muriendo && j.bola.EnSuelo && d.y > 0f && d.y < 1.2f && new Vector2(d.x, d.z).magnitude < radio;
                    encima = sobre ? encima + dt : 0f;
                    if (encima > 0.25f) { fase = Fase.Sube; t = 0f; Sonido.Tocar(Efecto.Planear, 0.7f, 0.8f); }
                    else if (Time.time > vivoHasta) semilla.Secar(0f);
                    break;
                case Fase.Sube:
                    t = Mathf.Min(1f, t + dt / (0.45f + sube * 0.14f));
                    if (t >= 1f) { fase = Fase.Arriba; encima = 0f; }
                    break;
                case Fase.Arriba:
                    encima += dt;
                    if (encima > aguanta || j.Muriendo) fase = Fase.Baja;
                    break;
                case Fase.Baja:
                    t = Mathf.Max(0f, t - dt / 1.1f);
                    if (t <= 0f) { fase = Fase.Quieto; encima = 0f; vivoHasta = Time.time + espera; }
                    break;
            }
            // Avisa antes de encogerse.
            float tiembla = fase == Fase.Arriba && encima > aguanta - 0.8f ? Mathf.Sin(Time.time * 60f) * 0.04f : 0f;
            plataforma.MovePosition(pie + new Vector3(tiembla, sube * t * t * (3f - 2f * t), 0f));
        }
    }
}
