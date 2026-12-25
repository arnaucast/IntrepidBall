using UnityEngine;
using UnityEngine.UI;

namespace IntrepidBall
{
    /// Enseña a mantener pulsado: un dedo que baja y se queda. El aro se llena mientras planeas
    /// y la pista no se va hasta que lo has hecho un segundo seguido.
    public class PistaMantener : MonoBehaviour
    {
        public CanvasGroup todo;
        public RectTransform dedo, tecla;
        public Image aro, hueco;
        public Text texto;
        public float segundos = 1f;

        float lleva, hecho;
        bool aprendido;

        void Start()
        {
            aprendido = Guardado.Tiene("sabe.planear");
            todo.alpha = 0f;
            dedo.gameObject.SetActive(Dispositivo.Movil);
            tecla.gameObject.SetActive(!Dispositivo.Movil);
        }

        void Update()
        {
            Juego j = Juego.Instancia;
            Bola b = j.bola;
            float dt = Time.deltaTime;
            bool ver = !aprendido && b.TieneHoja && !j.Terminado && !j.Muriendo;
            if (aprendido) { hecho += dt; ver = hecho < 0.8f && todo.alpha > 0f; }
            todo.alpha = Mathf.MoveTowards(todo.alpha, ver ? 1f : 0f, dt * 4f);
            if (todo.alpha <= 0f) return;

            // Sin planear, el dedo repite el gesto: baja, se queda y suelta.
            float c = Mathf.Repeat(Time.time, 2.4f), baja = b.Planeando ? 1f : Mathf.Clamp01(c * 7f) * Mathf.Clamp01((2f - c) * 7f);
            dedo.anchoredPosition = new Vector2(0f, -78f + 26f * baja);
            dedo.localScale = Vector3.one * (1.12f - 0.12f * baja);
            tecla.localScale = new Vector3(1f, 1f - 0.12f * baja, 1f);
            hueco.color = new Color(1f, 1f, 1f, 0.2f + 0.25f * baja);
            if (aprendido) { aro.fillAmount = 1f; transform.localScale = Vector3.one * (1f + 0.15f * Mathf.Sin(Mathf.Clamp01(hecho * 3f) * Mathf.PI)); return; }

            lleva = b.Planeando ? lleva + dt : Mathf.MoveTowards(lleva, 0f, dt * 3f);
            aro.fillAmount = lleva / segundos;
            texto.text = b.Planeando ? "¡Así! No sueltes" : !b.EnSuelo ? "Mantén pulsado" : "Salta y mantén pulsado";
            if (lleva < segundos) return;
            aprendido = true;
            texto.text = "¡Ya sabes planear!";
            Guardado.Conseguir("sabe.planear");
            Sonido.Tocar(Efecto.Runa, 0.7f, 1.4f);
        }
    }
}
