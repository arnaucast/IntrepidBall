using UnityEngine;
using UnityEngine.SceneManagement;

namespace IntrepidBall
{
    /// Reglas de la partida: tiempo, escudo, reaparición, estrellas y meta.
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public class Juego : MonoBehaviour
    {
        public static Juego Instancia { get; private set; }

        [Header("Nivel")]
        public string idNivel = "bosque1";
        public Bola bola;
        public Marcador marcador;
        public CamaraCenital camara;
        public EsferaLuz esfera;
        public GameObject escudoVisual;

        [Header("Tiempos objetivo (segundos)")]
        public float tiempoEstrella = 75f;
        public float tiempoRubi = 55f;

        [Header("Golpes")]
        public float alturaMuerte = -5f;
        public float segundosInvulnerable = 1.2f;

        public bool Empezado { get; private set; }
        public bool Terminado { get; private set; }
        public float Tiempo { get; private set; }
        public int Luces { get; private set; }
        public int LucesTotales { get; private set; }
        public int Fallos { get; private set; }
        public bool Escudo { get; private set; } = true;
        public Enemigo[] Enemigos { get; private set; }
        public bool PuedeRepetir => Terminado && Time.time > finEn + 0.8f;

        Vector3 reaparicion;
        float invulnerableHasta, finEn;
        bool girado;

        void Awake()
        {
            Instancia = this;
            Enemigos = FindObjectsByType<Enemigo>(FindObjectsInactive.Include);
            reaparicion = bola.transform.position;
        }

        void Start()
        {
            foreach (Coleccionable c in FindObjectsByType<Coleccionable>(FindObjectsInactive.Include))
                if (c.tipo == TipoColeccionable.Luz) LucesTotales++;
        }

        void Update()
        {
            if (Dispositivo.Girado != girado)
            {
                girado = !girado;
                Time.timeScale = girado ? 0f : 1f;
            }
            if (Terminado) return;
            if (!Empezado && bola.Direccion.sqrMagnitude > 0.01f) Empezado = true;
            if (Empezado) Tiempo += Time.deltaTime;

            if (bola.transform.position.y < alturaMuerte)
            {
                Fallos++;
                Reaparecer("¡Te has caído!");
            }

            bool parpadeo = Time.time < invulnerableHasta && Mathf.Repeat(Time.time * 10f, 1f) > 0.5f;
            escudoVisual.SetActive(Escudo);
            bola.visual.gameObject.SetActive(!parpadeo);
        }

        public void Golpe(Vector3 desde)
        {
            if (Terminado || Time.time < invulnerableHasta) return;
            Fallos++;
            if (!Escudo)
            {
                Reaparecer("¡Golpe! Vuelves al último punto");
                return;
            }
            Escudo = false;
            invulnerableHasta = Time.time + segundosInvulnerable;
            Vector3 fuera = bola.transform.position - desde;
            fuera.y = 0f;
            fuera = fuera.sqrMagnitude > 0.01f ? fuera.normalized : Vector3.back;
            bola.Empujar(fuera * 8f + Vector3.up * 4f);
            marcador.Avisar("Has perdido el escudo");
        }

        void Reaparecer(string aviso)
        {
            Escudo = true;
            invulnerableHasta = Time.time + segundosInvulnerable;
            bola.Colocar(reaparicion);
            marcador.Avisar(aviso);
        }

        public void PuntoDeControl(Vector3 posicion) => reaparicion = posicion;

        public void SumarLuz() => Luces++;

        public bool RecuperarEscudo()
        {
            if (Escudo) return false;
            Escudo = true;
            marcador.Avisar("Escudo recuperado");
            return true;
        }

        public void Meta()
        {
            if (Terminado) return;
            Terminado = true;
            finEn = Time.time;

            int estrellas = 0;
            if (Tiempo <= tiempoEstrella) estrellas |= 1;
            if (Luces >= LucesTotales) estrellas |= 2;
            if (Fallos == 0) estrellas |= 4;
            if (estrellas == 7 && Tiempo <= tiempoRubi) estrellas |= 8;
            Guardado.SumarEstrellas(idNivel, estrellas);

            float anterior = Guardado.Record(idNivel);
            bool nuevo = anterior <= 0f || Tiempo < anterior;
            if (nuevo) Guardado.GuardarRecord(idNivel, Tiempo, GetComponent<Fantasma>().Exportar());
            marcador.MostrarFinal(estrellas, anterior, nuevo);
        }

        public void Reiniciar() => SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
