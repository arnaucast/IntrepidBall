using UnityEngine;

namespace IntrepidBall
{
    public enum TipoReactivo { Cristal, Runa, Flor }

    /// Lo que responde a la esfera de luz: el cristal se rompe, la runa se enciende, la flor se abre.
    public class Reactivo : MonoBehaviour
    {
        public TipoReactivo tipo;
        [Tooltip("Apagado y encendido")] public GameObject dormido, despierto;
        [Tooltip("Flor: los espinos que duerme")] public Trampa[] espinos = new Trampa[0];
        [Tooltip("Flor: segundos que duran dormidos")] public float segundos = 7f;

        public bool Hecho { get; private set; }
        float vuelve;

        void Awake() => Mostrar(false);

        void Mostrar(bool si)
        {
            if (dormido != null) dormido.SetActive(!si);
            if (despierto != null) despierto.SetActive(si);
        }

        void Update()
        {
            Juego j = Juego.Instancia;
            if (tipo == TipoReactivo.Flor && Hecho && Time.time > vuelve) { Hecho = false; Mostrar(false); }
            // Al cruzar la fila de una runa la luz siempre la alcanza: nadie se queda encerrado por medio metro.
            if (tipo == TipoReactivo.Runa && !Hecho && j.esfera.Activa && Mathf.Abs(j.bola.transform.position.z - transform.position.z) < 0.7f) Tocar();
        }

        public void Tocar()
        {
            if (Hecho) return;
            Hecho = true;
            Mostrar(true);
            if (tipo == TipoReactivo.Cristal)
            {
                Sonido.Tocar(Efecto.Cristal, 0.9f);
                Destello.Crear(transform.position + Vector3.up * 0.4f, dormido.GetComponentInChildren<Renderer>().sharedMaterial);
                return;
            }
            Sonido.Tocar(Efecto.Runa, 0.7f, tipo == TipoReactivo.Flor ? 0.75f : 1f);
            if (tipo != TipoReactivo.Flor) return;
            vuelve = Time.time + segundos + 1.5f;
            foreach (Trampa t in espinos) t.Calmar(segundos);
        }
    }
}
