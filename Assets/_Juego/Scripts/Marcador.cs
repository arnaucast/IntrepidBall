using UnityEngine;
using UnityEngine.UI;

namespace IntrepidBall
{
    /// Lo que se ve encima del juego: tiempo, luces, avisos y botones. El final del nivel lo lleva PantallaFinal.
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public class Marcador : MonoBehaviour
    {
        public Text tiempo, estado, aviso;
        public PantallaFinal panelFinal;
        public PistaCalibrar calibrar;
        [Tooltip("Botones que solo salen en móvil")] public RectTransform centrar, reiniciar;
        public RectTransform sonido;
        [Tooltip("Botones del panel final y de la introducción")] public RectTransform seguir, repetir, verIntro, saltar, irMapa;
        [Tooltip("Tapa la pantalla al cambiar de escena")] public Image telon;

        MenuColeccion coleccion;
        /// Está abierto el menú de bolas y estelas.
        public bool Coleccion => coleccion != null && coleccion.Abierto;
        public void CerrarColeccion() => coleccion.Cerrar();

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
            if (Juego.Instancia.introduccion == null) coleccion = MenuColeccion.Crear(this);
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
            if (j.mapa != null && j.mapa.Preguntando) return j.mapa.Tocar(pos); // la ventana manda
            if (coleccion != null && !(j.mapa != null && j.mapa.Ocupado && !coleccion.Abierto) && coleccion.Pulsar(pos)) return true;
            if (TocaSonido(pos)) return true;
            if (Toca(irMapa, pos)) { j.Ir(Progreso.EscenaMapa); return true; }
            if (j.mapa != null) return !Toca(centrar, pos) && j.mapa.Tocar(pos);
            if (j.Terminado)
            {
                j.Prisa();
                if (panelFinal.Animando) { panelFinal.Acabar(); return true; }
            }
            if (TocaReiniciar(pos) || Toca(repetir, pos)) { j.Reiniciar(); return true; }
            if (Toca(seguir, pos)) { j.Seguir(); return true; }
            if (Toca(verIntro, pos)) { Introduccion.Ver(); return true; }
            if (Toca(saltar, pos)) { j.introduccion.Saltar(); return true; }
            return j.Terminado; // al final solo mandan los botones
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
            bool inclinando = Juego.Instancia.introduccion == null && !Juego.Instancia.Terminado && Dispositivo.Movil && Dispositivo.Sensor == EstadoSensor.Funciona;
            if (centrar.gameObject.activeSelf != inclinando) centrar.gameObject.SetActive(inclinando);
            Juego j = Juego.Instancia;
            int c = (int)(j.Tiempo * 100f);
            if (c != centesimas)
            {
                centesimas = c;
                tiempo.text = Formato(j.Tiempo);
            }
            string texto = j.jefe != null ? $"{j.jefe.Hechos} / {Jefe.Circulos}" : $"{j.Luces} / {j.LucesTotales}";
            if (estado.text != texto) estado.text = texto;
            if (aviso.enabled && Time.time > avisoHasta) aviso.enabled = false;
        }

        /// En el jefe el aviso dice siempre qué toca: se ve más grande.
        public void AvisoGrande() => aviso.fontSize = Mathf.RoundToInt(aviso.fontSize * 1.45f);

        public void Avisar(string texto, float segundos = 2.5f)
        {
            aviso.text = texto;
            aviso.enabled = true;
            avisoHasta = Time.time + segundos;
        }

        public void MostrarFinal(int estrellas, int previas, float anterior, bool nuevoRecord)
        {
            Juego j = Juego.Instancia;
            foreach (Component c in new Component[] { tiempo, estado, reiniciar, sonido, irMapa, centrar }) c.gameObject.SetActive(false);
            aviso.enabled = false;
            panelFinal.Mostrar(estrellas, previas, anterior, nuevoRecord, j.GemaNueva, j.SkinNueva);
        }

        static string Formato(float t) => $"{(int)t / 60}:{t % 60f:00.00}";
    }
}
