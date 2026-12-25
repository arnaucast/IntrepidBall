using System.Collections;
using UnityEngine;

namespace IntrepidBall
{
    public enum TipoZona { PuntoDeControl, EsferaSi, EsferaNo, Meta, Saltador, Regreso, Peligro, Cartel, Revelar, Sala, Agua, Cueva, Corriente, Tension, Lugar, Viento, Cortina, Foso }

    /// Zonas del mapa que hacen algo cuando la bola las toca.
    public class Zona : MonoBehaviour
    {
        public TipoZona tipo;
        [Tooltip("Saltador: altura del salto")] public float altura = 4.5f;
        [Tooltip("Corriente: hacia dónde y con qué fuerza lleva a la bola")] public Vector3 empuje;
        [Tooltip("Lugar: qué ambiente se oye dentro")] public Lugar lugar;
        [Tooltip("Cartel: segundos que hay que tardar para que salga")] public float espera;
        [Tooltip("Cartel: si esto ya está curado, no hace falta la ayuda")] public Reseco resuelto;
        [Tooltip("Cueva: oscuridad de 0 a 1 y metros que alumbra tu luz")] public float oscuridad = 1f, alcance = 5.5f;
        [Tooltip("Regreso y punto de control: dónde aparece la bola")] public Vector3 destino;
        [Tooltip("Cartel: texto que se muestra")] public string texto;
        [Tooltip("Cartel: texto en móvil, si es distinto")] public string textoMovil;
        [Tooltip("Revelar: lo que aparece al entrar")] public GameObject oculto;
        [Tooltip("Revelar: lo que desaparece al entrar")] public GameObject tapa;
        [Tooltip("Saltador: lo que se encoge. Esfera: la luz de su altar")] public Transform adorno;

        void Awake()
        {
            if (tipo == TipoZona.EsferaNo && adorno != null) adorno.gameObject.SetActive(false);
            if (oculto != null) oculto.SetActive(false);
        }

        bool usado;
        float rozada = -9f;

        /// Las hojas que tapan la ruta se deshacen poco a poco.
        IEnumerator Abrir()
        {
            var hojas = tapa.GetComponentsInChildren<Renderer>();
            for (float t = 0f; t < 0.7f; t += Time.deltaTime)
            {
                foreach (Renderer r in hojas) r.material.SetFloat("_Disolver", t / 0.7f);
                yield return null;
            }
            tapa.SetActive(false);
        }

        IEnumerator Botar()
        {
            for (float t = 0f; t < 0.6f; t += Time.deltaTime)
            {
                float k = Mathf.Sin(t * 26f) * 0.3f * Mathf.Exp(-t * 7f);
                adorno.localScale = new Vector3(1f + k * 0.5f, 1f - k, 1f + k * 0.5f);
                yield return null;
            }
            adorno.localScale = Vector3.one;
        }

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
                    break;
                case TipoZona.EsferaSi: j.esfera.Encender(true, adorno); break;
                case TipoZona.EsferaNo: j.esfera.Encender(false, adorno); break;
                case TipoZona.Meta: j.Meta(); break;
                case TipoZona.Saltador: 
                    if (bola.Velocidad.y >= 1f) break;
                    bola.Rebotar(altura);
                    Sonido.Tocar(Efecto.Seta, 0.8f);
                    if (adorno != null) { StopAllCoroutines(); StartCoroutine(Botar()); }
                    break;
                case TipoZona.Regreso: bola.Colocar(destino); break;
                case TipoZona.Peligro: j.Golpe(transform.position); break;
                case TipoZona.Revelar:
                    j.camara.MirarAlLado();
                    if (usado) return;
                    usado = true;
                    if (oculto.activeSelf) return; // ya se descubrió por la otra entrada
                    oculto.SetActive(true);
                    Sonido.Tocar(Efecto.Secreto, 0.6f);
                    StartCoroutine(Abrir());
                    break;
                case TipoZona.Sala: j.camara.VerSala(GetComponent<Collider>().bounds); break;
                case TipoZona.Agua: j.AlAgua(); break;
                case TipoZona.Foso: j.AlFoso(); break;
                case TipoZona.Cueva: j.ambiente.Oscurecer(oscuridad, alcance); break;
                case TipoZona.Corriente: bola.Arrastrar(empuje); break;
                case TipoZona.Viento: // solo te lleva si vas en la hoja
                    if (!bola.Planeando) break;
                    bola.Arrastrar(new Vector3(empuje.x, 0f, empuje.z));
                    if (empuje.y > 0f) bola.Elevar(empuje.y);
                    break;
                case TipoZona.Cortina: // rompe una vez por pasada: la hoja que cojas justo detrás se salva
                    if (Time.time > rozada + 0.25f && !bola.EnSuelo) bola.RomperHoja();
                    rozada = Time.time;
                    break;
                case TipoZona.Lugar: Sonido.Estar(lugar); break;
                case TipoZona.Tension: Sonido.Tensar(); break;
                case TipoZona.Cartel:
                    if (usado || resuelto != null && resuelto.Curado || (espera -= Time.fixedDeltaTime) > 0f) return;
                    usado = true;
                    // Sin sensor ya se ha explicado cómo jugar con el dedo.
                    if (Dispositivo.Movil && Dispositivo.Sensor == EstadoSensor.NoHay && !string.IsNullOrEmpty(textoMovil)) return;
                    j.marcador.Avisar(Dispositivo.Movil && !string.IsNullOrEmpty(textoMovil) ? textoMovil : texto, 4f);
                    break;
            }
        }
    }
}
