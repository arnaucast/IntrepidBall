using UnityEngine;

namespace IntrepidBall
{
    /// La esfera que gira alrededor de la bola y golpea a los espinos.
    public class EsferaLuz : MonoBehaviour
    {
        public Bola bola;
        public Transform luz;
        public float radioGiro = 1.9f;
        public float gradosPorSegundo = 330f;
        public float radioGolpe = 0.5f;

        public bool Activa { get; private set; }

        float angulo;
        readonly Collider[] tocados = new Collider[8];

        void Awake() => luz.gameObject.SetActive(false);

        public void Encender(bool si)
        {
            if (Activa == si) return;
            Activa = si;
            luz.gameObject.SetActive(si);
            if (si) Situar();
            Juego.Instancia.marcador.Avisar(si ? "¡Esfera de luz activada!" : "La esfera se apaga");
        }

        void Situar()
        {
            float r = angulo * Mathf.Deg2Rad;
            luz.position = bola.transform.position + new Vector3(Mathf.Cos(r), 0.1f, Mathf.Sin(r)) * radioGiro;
        }

        void LateUpdate()
        {
            if (!Activa) return;
            angulo += gradosPorSegundo * Time.deltaTime;
            Situar();
            int n = Physics.OverlapSphereNonAlloc(luz.position, radioGolpe, tocados,
                Physics.DefaultRaycastLayers, QueryTriggerInteraction.Collide);
            for (int i = 0; i < n; i++)
                if (tocados[i].TryGetComponent(out Enemigo e)) e.GolpeDeEsfera(bola.transform.position);
        }
    }
}
