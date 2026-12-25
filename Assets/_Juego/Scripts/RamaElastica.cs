using UnityEngine;

namespace IntrepidBall
{
    /// Rama joven: se dobla con tu peso y te lanza hacia arriba.
    [RequireComponent(typeof(Rigidbody))]
    public class RamaElastica : MonoBehaviour
    {
        [Tooltip("Metros que sube la bola")] public float altura = 5.5f;
        public float segundosDoblar = 0.2f, grados = 11f;

        Rigidbody cuerpo;
        Quaternion recta;
        float dobla, vibra = 9f;

        void Awake()
        {
            cuerpo = GetComponent<Rigidbody>();
            recta = transform.rotation;
        }

        void FixedUpdate()
        {
            Bola bola = Juego.Instancia.bola;
            bool encima = bola.Pisado != null && bola.Pisado.transform.IsChildOf(transform) && bola.transform.position.z > transform.position.z + 1.9f;
            float dt = Time.fixedDeltaTime;
            vibra += dt;
            if (encima && dobla == 0f && vibra > 0.3f) Sonido.TocarEn(Efecto.Derrumbe, transform.position, 0.25f, 1.8f);
            // Cuando empieza a doblarse ya no te suelta: aunque ruedes deprisa, sales lanzado.
            bool cerca = dobla > 0f && (bola.transform.position - transform.position).sqrMagnitude < 49f && Mathf.Abs(bola.transform.position.y - transform.position.y) < 1.4f;
            dobla = encima || cerca ? dobla + dt / segundosDoblar : 0f;
            float giro = dobla > 0f ? grados * Mathf.Sin(Mathf.Min(1f, dobla) * Mathf.PI * 0.5f) : -9f * Mathf.Sin(vibra * 24f) * Mathf.Exp(-vibra * 4f);
            if (dobla >= 1f)
            {
                bola.Rebotar(altura);
                Sonido.Tocar(Efecto.Seta, 0.8f, 0.85f);
                dobla = vibra = 0f;
            }
            cuerpo.MoveRotation(recta * Quaternion.Euler(giro, 0f, 0f));
        }
    }
}
