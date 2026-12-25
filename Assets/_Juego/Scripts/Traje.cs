using UnityEngine;

namespace IntrepidBall
{
    /// Viste a la bola con la forma y la estela elegidas. Solo cambia lo que se ve y se oye: el choque es siempre el mismo.
    public class Traje : MonoBehaviour
    {
        Bola bola;
        Transform forma;
        EstelaBola estela;
        GameObject original;

        void Awake()
        {
            bola = GetComponent<Bola>();
            original = bola.visual.GetComponentInChildren<Renderer>(true).gameObject;
        }

        void Start() => Vestir();

        public void Vestir()
        {
            int n = Coleccion.Puesta(false), e = Coleccion.Puesta(true);
            if (forma != null) { forma.gameObject.SetActive(false); Destroy(forma.gameObject); }
            forma = n > 0 ? Coleccion.Modelo(n, bola.visual) : null;
            original.SetActive(n == 0);
            if (estela != null) Destroy(estela.gameObject);
            estela = e > 0 ? EstelaBola.Crear(e, transform, false) : null;
            bola.estela.enabled = e == 0;
            Sonido.Rueda(Coleccion.Suena(n));
        }

        /// Al reaparecer no debe quedar un rastro de punta a punta.
        public void Cortar() { if (estela != null) estela.Cortar(); }
    }
}
