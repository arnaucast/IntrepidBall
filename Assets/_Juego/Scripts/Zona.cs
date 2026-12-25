using UnityEngine;

namespace IntrepidBall
{
    public enum TipoZona { PuntoDeControl, EsferaSi, EsferaNo, Meta, Saltador, Regreso, Peligro, Cartel, Revelar, Sala }

    /// Zonas del mapa que hacen algo cuando la bola las toca.
    public class Zona : MonoBehaviour
    {
        public TipoZona tipo;
        [Tooltip("Saltador: altura del salto")] public float altura = 4.5f;
        [Tooltip("Regreso y punto de control: dónde aparece la bola")] public Vector3 destino;
        [Tooltip("Cartel: texto que se muestra")] public string texto;
        [Tooltip("Cartel: texto en móvil, si es distinto")] public string textoMovil;
        [Tooltip("Revelar: lo que aparece al entrar")] public GameObject oculto;
        [Tooltip("Revelar: lo que desaparece al entrar")] public GameObject tapa;

        void Awake()
        {
            if (oculto != null) oculto.SetActive(false);
        }

        bool usado;

        void OnTriggerStay(Collider otro)
        {
            if (!otro.TryGetComponent(out Bola bola)) return;
            Juego j = Juego.Instancia;
            switch (tipo)
            {
                case TipoZona.PuntoDeControl:
                    if (usado) return;
                    usado = true;
                    j.PuntoDeControl(destino);
                    j.marcador.Avisar("Punto de control", 1.2f);
                    break;
                case TipoZona.EsferaSi: j.esfera.Encender(true); break;
                case TipoZona.EsferaNo: j.esfera.Encender(false); break;
                case TipoZona.Meta: j.Meta(); break;
                case TipoZona.Saltador: if (bola.Velocidad.y < 1f) bola.Rebotar(altura); break;
                case TipoZona.Regreso: bola.Colocar(destino); break;
                case TipoZona.Peligro: j.Golpe(transform.position); break;
                case TipoZona.Revelar:
                    oculto.SetActive(true);
                    tapa.SetActive(false);
                    j.camara.MirarAlLado();
                    break;
                case TipoZona.Sala: j.camara.VerSala(GetComponent<Collider>().bounds); break;
                case TipoZona.Cartel:
                    if (usado) return;
                    usado = true;
                    // Sin sensor ya se ha explicado cómo jugar con el dedo.
                    if (Dispositivo.Movil && Dispositivo.Sensor == EstadoSensor.NoHay && !string.IsNullOrEmpty(textoMovil)) return;
                    j.marcador.Avisar(Dispositivo.Movil && !string.IsNullOrEmpty(textoMovil) ? textoMovil : texto, 4f);
                    break;
            }
        }
    }
}
