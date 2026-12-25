using System.Text;
using UnityEngine;
using UnityEngine.UI;

namespace IntrepidBall
{
    /// Textos en pantalla. Es provisional: la interfaz definitiva vendrá con el menú.
    public class Marcador : MonoBehaviour
    {
        public Text tiempo, estado, aviso, final;
        public GameObject panelFinal;
        [Tooltip("Botones que solo salen en móvil")] public RectTransform centrar, reiniciar;

        float avisoHasta;
        int centesimas = -1;

        void Start()
        {
            centrar.gameObject.SetActive(false);
            reiniciar.gameObject.SetActive(Dispositivo.Movil);
        }

        public bool TocaCentrar(Vector2 pos) => Toca(centrar, pos);
        public bool TocaReiniciar(Vector2 pos) => Toca(reiniciar, pos);

        static bool Toca(RectTransform boton, Vector2 pos) =>
            boton.gameObject.activeInHierarchy && RectTransformUtility.RectangleContainsScreenPoint(boton, pos, null);

        void Update()
        {
            bool inclinando = Dispositivo.Movil && Dispositivo.Sensor == EstadoSensor.Funciona;
            if (centrar.gameObject.activeSelf != inclinando) centrar.gameObject.SetActive(inclinando);
            Juego j = Juego.Instancia;
            int c = (int)(j.Tiempo * 100f);
            if (c != centesimas)
            {
                centesimas = c;
                tiempo.text = Formato(j.Tiempo);
            }
            string g = Guardado.Tiene("gema." + j.idNivel) ? "Gema: sí" : "Gema: no";
            string texto = $"Luces {j.Luces}/{j.LucesTotales}   {(j.Escudo ? "Escudo: sí" : "Escudo: NO")}   {g}";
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
            s.AppendLine().Append(Dispositivo.Movil ? "Toca para repetir" : "Espacio o clic para repetir");
            final.text = s.ToString();
            panelFinal.SetActive(true);
        }

        static string Linea(bool hecho, string texto) =>
            hecho ? $"<color=#7CFFB2>[X] {texto}</color>" : $"<color=#8890A0>[  ] {texto}</color>";

        static string Formato(float t) => $"{(int)t / 60}:{t % 60f:00.00}";
    }
}
