using System;
using System.Collections.Generic;
using UnityEngine;

namespace IntrepidBall
{
    /// Graba tu partida y reproduce la mejor como una bola fantasma.
    public class Fantasma : MonoBehaviour
    {
        public Transform visual;
        const float Paso = 0.1f;
        const float Escala = 100f; // guarda centímetros en 2 bytes por eje

        readonly List<Vector3> grabado = new List<Vector3>();
        readonly List<Vector3> mejor = new List<Vector3>();

        void Start()
        {
            string datos = Guardado.Fantasma(Juego.Instancia.idNivel);
            if (datos.Length > 0) Importar(datos);
            visual.gameObject.SetActive(mejor.Count > 1);
        }

        void Update()
        {
            Juego j = Juego.Instancia;
            if (!j.Empezado || j.Terminado) return;
            while (grabado.Count * Paso <= j.Tiempo) grabado.Add(j.bola.transform.position);

            if (mejor.Count < 2) return;
            float t = j.Tiempo / Paso;
            int i = Mathf.Min((int)t, mejor.Count - 2);
            Vector3 a = mejor[i], b = mejor[i + 1];
            // Si el salto es muy grande fue una reaparición: no se desliza por el mapa.
            visual.position = (b - a).sqrMagnitude > 16f ? b : Vector3.Lerp(a, b, t - i);
        }

        public string Exportar()
        {
            grabado.Add(Juego.Instancia.bola.transform.position);
            var bytes = new byte[grabado.Count * 6];
            for (int i = 0; i < grabado.Count; i++)
                for (int e = 0; e < 3; e++)
                {
                    short v = (short)Mathf.Clamp(grabado[i][e] * Escala, short.MinValue, short.MaxValue);
                    bytes[i * 6 + e * 2] = (byte)v;
                    bytes[i * 6 + e * 2 + 1] = (byte)(v >> 8);
                }
            return Convert.ToBase64String(bytes);
        }

        void Importar(string datos)
        {
            byte[] bytes = Convert.FromBase64String(datos);
            for (int i = 0; i + 5 < bytes.Length; i += 6)
            {
                var p = new Vector3();
                for (int e = 0; e < 3; e++)
                    p[e] = (short)(bytes[i + e * 2] | (bytes[i + e * 2 + 1] << 8)) / Escala;
                mejor.Add(p);
            }
        }
    }
}
