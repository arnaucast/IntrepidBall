using System.Collections;
using UnityEngine;

namespace IntrepidBall
{
    public enum TipoReseco
    {
        Flor,  // quieta: revive al rodearla
        Bicho, // mariquita enzarzada: anda, pincha y corta el rastro hasta que la encierras
        Zarza  // no se cura: pincha y corta el rastro
    }

    /// Lo que la savia puede curar, y las zarzas que la cortan.
    public class Reseco : MonoBehaviour
    {
        public TipoReseco tipo;
        public GameObject seco, vivo;
        [Tooltip("Lo que pincha y lo que corta")] public float radio = 0.55f;
        [Tooltip("Bicho: por dónde da vueltas")] public Vector3[] ronda = new Vector3[0];
        public float velocidad = 1.5f;

        public bool Curado { get; private set; }
        int va = 1;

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
            StartCoroutine(Brotar());
        }

        /// Las que hay que rodear todas a la vez se vuelven a secar.
        public void Secar(float dentroDe) { StopAllCoroutines(); vivo.transform.localScale = Vector3.one; StartCoroutine(Marchitar(dentroDe)); }

        IEnumerator Marchitar(float segundos)
        {
            yield return new WaitForSeconds(segundos);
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
            if (ronda.Length > 1)
            {
                Vector3 d = ronda[va] - transform.position; d.y = 0f;
                if (d.magnitude < 0.15f) va = (va + 1) % ronda.Length;
                else
                {
                    transform.position += d.normalized * ((Curado ? 0.7f : velocidad) * Time.fixedDeltaTime);
                    transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(d), 6f * Time.fixedDeltaTime);
                }
            }
            if (tipo == TipoReseco.Flor || Curado || j.Muriendo) return;
            j.savia.Cortar(transform.position, radio);
            Vector3 b = j.bola.transform.position - transform.position;
            if (b.y < 1.2f && new Vector2(b.x, b.z).magnitude < radio + Bola.Radio - 0.15f) j.Golpe(transform.position);
        }
    }
}
