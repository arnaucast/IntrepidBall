using System;
using UnityEngine;

namespace IntrepidBall
{
    /// Todo lo que se guarda en el dispositivo. Los récords de móvil y PC van separados.
    public static class Guardado
    {
        static string Plataforma => Dispositivo.Movil ? "movil" : "pc";
        static string Clave(string nivel, string dato) => $"{nivel}.{Plataforma}.{dato}";

        public static float Record(string nivel) => PlayerPrefs.GetFloat(Clave(nivel, "record"), 0f);

        public static void GuardarRecord(string nivel, float tiempo, string fantasma)
        {
            PlayerPrefs.SetFloat(Clave(nivel, "record"), tiempo);
            PlayerPrefs.SetString(Clave(nivel, "fantasma"), fantasma);
            PlayerPrefs.Save();
        }

        public static string Fantasma(string nivel) => PlayerPrefs.GetString(Clave(nivel, "fantasma"), "");

        /// Estrellas: 1 = tiempo, 2 = luces, 4 = sin golpes, 8 = rubí. Se acumulan entre partidas.
        public static int Estrellas(string nivel) => PlayerPrefs.GetInt(Clave(nivel, "estrellas"), 0);

        public static void SumarEstrellas(string nivel, int nuevas)
        {
            PlayerPrefs.SetInt(Clave(nivel, "estrellas"), Estrellas(nivel) | nuevas);
            PlayerPrefs.Save();
        }

        /// Por dónde ibas: ahí se abre el juego la próxima vez.
        public static string UltimaEscena
        {
            get => PlayerPrefs.GetString("ultima", "");
            set { PlayerPrefs.SetString("ultima", value); PlayerPrefs.Save(); }
        }

        /// Como recién instalado: récords, estrellas, gemas, skins y lo ya explicado. El sonido se queda como lo tenías.
        public static void BorrarTodo()
        {
            bool sonido = Sonido.Encendido;
            PlayerPrefs.DeleteAll();
            Sonido.Encendido = sonido;
        }

        public static bool Tiene(string secreto) => PlayerPrefs.GetInt("secreto." + secreto, 0) == 1
            // La gema y la skin de las copas se conservan aunque el recorrido sea nuevo.
            || secreto.EndsWith("bosque2b") && PlayerPrefs.GetInt("secreto." + secreto.Replace("2b", "2a"), 0) == 1;

        public static void Conseguir(string secreto)
        {
            PlayerPrefs.SetInt("secreto." + secreto, 1);
            PlayerPrefs.Save();
        }
    }
}
