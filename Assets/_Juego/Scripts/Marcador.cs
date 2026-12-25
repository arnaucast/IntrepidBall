using System.Text;
using UnityEngine;
using UnityEngine.UI;

namespace IntrepidBall
{
    /// Textos en pantalla. Es provisional: la interfaz definitiva vendrá con el menú.
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public class Marcador : MonoBehaviour
    {
        public Text tiempo, estado, aviso, final;
        public GameObject panelFinal;
        [Tooltip("Botones que solo salen en móvil")] public RectTransform centrar, reiniciar;
        public RectTransform sonido;
        [Tooltip("Botones del panel final y de la introducción")] public RectTransform seguir, repetir, verIntro, saltar, irMapa;
        [Tooltip("Tapa la pantalla al cambiar de escena")] public Image telon;

        float avisoHasta;
        int centesimas = -1;

        void Start()
        {
            centrar.gameObject.SetActive(false);
            RotularSonido();
            bool intro = Juego.Instancia.introduccion != null || Juego.Instancia.mapa != null;
            reiniciar.gameObject.SetActive(Dispositivo.Movil && !intro);
            saltar.gameObject.SetActive(Juego.Instancia.introduccion != null);
            irMapa.gameObject.SetActive(!intro);
            tiempo.enabled = estado.enabled = !intro;
            telon.enabled = true;
            telon.color = Color.black;
            Fundir(0f, despertar);
            despertar = 0.6f;
        }

        /// Lo que tarda en abrirse la próxima escena. Al despertar tras la introducción es más lento.
        public static float despertar = 0.6f;
        float telonA, telonV;

        /// El color con el que se tapa la pantalla: negro para cambiar de escena, bruma para el Gran Árbol.
        public void Telon(Color c) { c.a = telon.color.a; telon.color = c; }

        public void Fundir(float opacidad, float segundos)
        {
            telonA = opacidad;
            telonV = 1f / Mathf.Max(0.01f, segundos);
        }

        /// Un toque o un clic: si cae en un botón, hace lo suyo.
        public bool Pulsar(Vector2 pos)
        {
            Juego j = Juego.Instancia;
            if (TocaSonido(pos)) return true;
            if (Toca(irMapa, pos)) { j.Ir(Progreso.EscenaMapa); return true; }
            if (j.mapa != null) return !Toca(centrar, pos) && j.mapa.Tocar(pos);
            if (TocaReiniciar(pos) || Toca(repetir, pos)) { j.Reiniciar(); return true; }
            if (Toca(seguir, pos)) { j.Seguir(); return true; }
            if (Toca(verIntro, pos)) { Introduccion.Ver(); return true; }
            if (Toca(saltar, pos)) { j.introduccion.Saltar(); return true; }
            return false;
        }

        public bool TocaCentrar(Vector2 pos) => Toca(centrar, pos);
        public bool TocaReiniciar(Vector2 pos) => Toca(reiniciar, pos);

        /// Si has tocado el botón de sonido, lo cambia.
        public bool TocaSonido(Vector2 pos)
        {
            if (!Toca(sonido, pos)) return false;
            CambiarSonido();
            return true;
        }

        public void CambiarSonido()
        {
            Sonido.Encendido = !Sonido.Encendido;
            RotularSonido();
        }

        void RotularSonido() => sonido.GetComponentInChildren<Text>().text = Sonido.Encendido ? "Sonido: sí" : "Sonido: no";

        static bool Toca(RectTransform boton, Vector2 pos) =>
            boton.gameObject.activeInHierarchy && RectTransformUtility.RectangleContainsScreenPoint(boton, pos, null);

        void Update()
        {
            Color f = telon.color;
            f.a = Mathf.MoveTowards(f.a, telonA, telonV * Mathf.Min(0.05f, Time.unscaledDeltaTime));
            telon.color = f;
            telon.enabled = f.a > 0f;
            bool inclinando = Juego.Instancia.introduccion == null && Dispositivo.Movil && Dispositivo.Sensor == EstadoSensor.Funciona;
            if (centrar.gameObject.activeSelf != inclinando) centrar.gameObject.SetActive(inclinando);
            Juego j = Juego.Instancia;
            int c = (int)(j.Tiempo * 100f);
            if (c != centesimas)
            {
                centesimas = c;
                tiempo.text = Formato(j.Tiempo);
            }
            string texto = $"{j.Luces} / {j.LucesTotales}";
            if (estado.text != texto) estado.text = texto;
            if (aviso.enabled && Time.time > avisoHasta) aviso.enabled = false;
        }

        public void Avisar(string texto, float segundos = 2.5f)
        {
            aviso.text = texto;
            aviso.enabled = true;
            avisoHasta = Time.time + segundos;
        }

        public void MostrarFinal(int estrellas, float anterior, bool nuevoRecord)
        {
            Juego j = Juego.Instancia;
            var s = new StringBuilder();
            s.AppendLine("<b>NIVEL COMPLETADO</b>").AppendLine();
            s.AppendLine($"Tiempo  {Formato(j.Tiempo)}" + (nuevoRecord ? "   ¡NUEVO RÉCORD!" : ""));
            if (anterior > 0f) s.AppendLine($"Mejor anterior  {Formato(anterior)}");
            s.AppendLine();
            s.AppendLine(Linea((estrellas & 1) != 0, $"Tiempo: menos de {Formato(j.tiempoEstrella)}"));
            s.AppendLine(Linea((estrellas & 2) != 0, $"Todas las luces: {j.Luces}/{j.LucesTotales}"));
            s.AppendLine(Linea((estrellas & 4) != 0, $"Sin golpes ni caídas: {j.Fallos}"));
            s.AppendLine(Linea((estrellas & 8) != 0, $"RUBÍ: todo a la vez en menos de {Formato(j.tiempoRubi)}"));
            s.AppendLine();
            s.AppendLine(Linea(Guardado.Tiene("gema." + j.idNivel), "Gema escondida"));
            s.AppendLine(Linea(Guardado.Tiene("skin." + j.idNivel), "Skin secreta"));
            final.text = s.ToString();
            seguir.gameObject.SetActive(j.siguiente != "");
            panelFinal.SetActive(true);
        }

        static string Linea(bool hecho, string texto) =>
            hecho ? $"<color=#7CFFB2>[X] {texto}</color>" : $"<color=#8890A0>[  ] {texto}</color>";

        static string Formato(float t) => $"{(int)t / 60}:{t % 60f:00.00}";
    }
}
