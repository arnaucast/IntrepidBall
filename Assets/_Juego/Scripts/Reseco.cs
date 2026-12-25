using System.Collections;
using UnityEngine;

namespace IntrepidBall
{
    public enum TipoReseco
    {
        Flor,   // quieta: revive al rodearla
        Bicho,  // mariquita enzarzada: anda, pincha y corta el rastro hasta que la encierras
        Zarza,  // no se cura: pincha y corta el rastro
        Brote,  // crece y te sube (Brote.cs)
        Ciervo  // solo se puede rodear cuando está enganchado
    }

    /// Lo que la savia puede curar, y las zarzas que la cortan.
    public class Reseco : MonoBehaviour
    {
        public TipoReseco tipo;
        public GameObject seco, vivo;
        [Tooltip("Lo que pincha y lo que corta")] public float radio = 0.55f;
        [Tooltip("Bicho: por dónde da vueltas")] public Vector3[] ronda = new Vector3[0];
        public float velocidad = 1.5f;
        [Tooltip("Bicho: lo que se para en cada esquina antes de girar")] public float pausa = 0.6f;
        [Tooltip("Bicho: lo que se queda comiendo cuando corta tu rastro. Es el momento de encerrarlo")] public float come = 1.5f;
        [Tooltip("Ahora mismo no se puede curar, aunque lo rodees")] public bool cerrado;

        public bool Curado { get; private set; }
        public bool Comiendo => Time.time < comeHasta;
        public bool Cuenta => tipo == TipoReseco.Flor || tipo == TipoReseco.Bicho;
        public bool SePuedeCurar => tipo != TipoReseco.Zarza && !Curado && !cerrado && gameObject.activeInHierarchy;
        /// Qué pasa al curarlo, además de verse vivo.
        public System.Action AlCurar;
        int va = 1;
        float comeHasta, andaDesde, sinHambre;

        void Awake() => Mostrar();

        void Mostrar()
        {
            if (seco != null) seco.SetActive(!Curado);
            if (vivo != null) vivo.SetActive(Curado);
        }

        public void Curar()
        {
            Curado = true;
            Mostrar();
            StopAllCoroutines();
            if (vivo != null) StartCoroutine(Brotar());
            AlCurar?.Invoke();
        }

        /// Las que hay que rodear todas a la vez se vuelven a secar.
        public void Secar(float dentroDe) { StopAllCoroutines(); if (vivo != null) vivo.transform.localScale = Vector3.one; StartCoroutine(Marchitar(dentroDe)); }

        IEnumerator Marchitar(float segundos)
        {
            if (segundos > 0f) yield return new WaitForSeconds(segundos);
            Curado = false;
            Mostrar();
        }

        IEnumerator Brotar()
        {
            for (float t = 0f; t < 1f; t += Time.deltaTime / 0.5f)
            {
                vivo.transform.localScale = Vector3.one * (0.4f + 0.6f * Mathf.Sin(t * 1.95f) / Mathf.Sin(1.95f));
                yield return null;
            }
            vivo.transform.localScale = Vector3.one;
        }

        void FixedUpdate()
        {
            Juego j = Juego.Instancia;
            if (tipo == TipoReseco.Bicho && !Curado) seco.transform.localScale = Vector3.one * (Comiendo ? 1f + 0.1f * Mathf.Sin(Time.time * 22f) : 1f);
            if (ronda.Length > 1 && !Comiendo && Time.time > andaDesde)
            {
                Vector3 d = ronda[va] - transform.position; d.y = 0f;
                if (d.magnitude < 0.15f) { va = (va + 1) % ronda.Length; andaDesde = Time.time + pausa; }
                else
                {
                    transform.position += d.normalized * ((Curado ? 0.7f : velocidad) * Time.fixedDeltaTime);
                    transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(d), 6f * Time.fixedDeltaTime);
                }
            }
            if (tipo != TipoReseco.Bicho && tipo != TipoReseco.Zarza || Curado || j.Muriendo) return;
            // Comiendo no corta: lo que pintes a su alrededor aguanta.
            if (!Comiendo && Time.time > sinHambre && j.savia.Cortar(transform.position, radio) && tipo == TipoReseco.Bicho)
            {
                comeHasta = Time.time + come;
                sinHambre = comeHasta + 0.8f;
            }
            Vector3 b = j.bola.transform.position - transform.position;
            if (Mathf.Abs(b.y) < 1.2f && new Vector2(b.x, b.z).magnitude < radio + Bola.Radio - 0.15f) j.Golpe(transform.position);
        }
    }
}
