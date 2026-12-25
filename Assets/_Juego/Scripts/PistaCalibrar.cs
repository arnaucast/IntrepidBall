using UnityEngine;
using UnityEngine.UI;

namespace IntrepidBall
{
    /// Panel para centrar el móvil: dos dedos a la vez, estés como estés. Tumbado, además, enseñas hacia dónde inclinas.
    public class PistaCalibrar : MonoBehaviour
    {
        public CanvasGroup todo;
        public Text titulo, texto;
        [Tooltip("Los dos dedos y su aro")] public RectTransform[] dedos;
        public Image aro;
        [Tooltip("Móvil y flecha que enseñan hacia dónde inclinar")] public RectTransform movil, flecha;

        public bool Abierto { get; private set; }
        float lleno;
        int gesto;

        void Awake() { todo.alpha = 0f; }

        /// gesto: 0 = dos dedos, 1 = derecha, 2 = arriba.
        public void Mostrar(string rotulo, string explica, int queGesto, float progreso)
        {
            Abierto = true;
            titulo.text = rotulo;
            texto.text = explica;
            gesto = queGesto;
            lleno = progreso;
        }

        public void Cerrar() => Abierto = false;

        void Update()
        {
            float dt = Time.unscaledDeltaTime;
            todo.alpha = Mathf.MoveTowards(todo.alpha, Abierto ? 1f : 0f, dt * 5f);
            if (todo.alpha <= 0f) return;
            float t = Time.unscaledTime, c = Mathf.Repeat(t, 2.2f), baja = lleno > 0f ? 1f : Mathf.Clamp01(c * 6f) * Mathf.Clamp01((1.8f - c) * 6f);
            foreach (RectTransform d in dedos)
            {
                d.gameObject.SetActive(gesto == 0);
                d.localScale = Vector3.one * (1.14f - 0.14f * baja);
            }
            aro.fillAmount = lleno;
            movil.gameObject.SetActive(gesto > 0);
            flecha.gameObject.SetActive(gesto > 0);
            if (gesto == 0) return;
            float k = 0.5f - 0.5f * Mathf.Cos(t * 3f);
            flecha.localRotation = Quaternion.Euler(0f, 0f, gesto == 1 ? -90f : 0f);
            flecha.anchoredPosition = (gesto == 1 ? Vector2.right : Vector2.up) * (150f + 18f * k);
        }
    }
}
