using UnityEngine;

namespace IntrepidBall
{
    /// Anillo de púas que crece por el suelo. Se salta.
    public class Onda : MonoBehaviour
    {
        public float velocidad = 6.5f, hasta = 11f;
        float r;

        public void Lanzar(Vector3 desde)
        {
            transform.position = desde + Vector3.up * 0.1f;
            r = 1f;
            gameObject.SetActive(true);
            Update();
        }

        void Update()
        {
            Juego j = Juego.Instancia;
            r += velocidad * Time.deltaTime;
            transform.localScale = new Vector3(r, 1f, r);
            if (r > hasta || j.Muriendo) { gameObject.SetActive(false); return; }
            Vector3 d = j.bola.transform.position - transform.position;
            if (Mathf.Abs(new Vector2(d.x, d.z).magnitude - r) < 0.45f && d.y < 0.85f) j.Golpe(transform.position, 6f);
        }
    }
}
