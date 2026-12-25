using System.Collections;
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
        public Ambiente ambiente;
        [Tooltip("Donde se posa la luz al terminar")] public Transform altarFinal;
        [Tooltip("Lo que tarda la cámara en volver al principio")] public float segundosVuelta = 5.5f;

        [Tooltip("Escena que viene después. Vacío = todavía no hay")] public string siguiente = "";
        [Tooltip("Metros hasta donde despierta el bosque al terminar")] public float despiertaHasta = 7f;
        [Tooltip("El árbol que crece contigo al terminar, si lo hay")] public Crecer crecer;
        [Tooltip("Lo que hace el ciervo al terminar, si aparece")] public CiervoGuion ciervoFinal;
        [Tooltip("Solo en la introducción")] public Introduccion introduccion;
        [Tooltip("Solo en el menú")] public Mapa mapa;
        [Tooltip("Solo donde hay rastro de savia")] public Savia savia;
        [Tooltip("Solo en el nivel del guardián")] public Jefe jefe;

        [Header("Tiempos objetivo (segundos)")]
        public float tiempoEstrella = 75f;
        public float tiempoRubi = 55f;

        [Header("Golpes")]
        public float alturaMuerte = -5f;
        public float segundosInvulnerable = 1.2f;
        [Tooltip("El escudo vuelve solo pasado este tiempo. 0 = no vuelve")] public float segundosEscudo = 8f;

        public bool Empezado { get; private set; }
        public bool Terminado { get; private set; }
        public bool Muriendo { get; private set; }
        /// Durante una escena animada la bola no obedece y no pasa el tiempo.
        public bool EnEscena { get; set; }
        public float Tiempo { get; private set; }
        public int Luces { get; private set; }
        public int LucesTotales { get; private set; }
        public int Fallos { get; private set; }
        public bool Escudo { get; private set; } = true;
        public Enemigo[] Enemigos { get; private set; }
        public bool PuedeRepetir => Terminado && Time.time > finEn + 0.8f && !marcador.panelFinal.Animando;
        /// Conseguidas en esta partida por primera vez.
        public bool GemaNueva { get; set; }
        public bool SkinNueva { get; set; }

        Vector3 reaparicion;
        float invulnerableHasta, finEn, escudoVuelve;
        bool girado;

        void Awake()
        {
            Instancia = this;
            Enemigos = FindObjectsByType<Enemigo>(FindObjectsInactive.Include);
            reaparicion = bola.transform.position;
            if (introduccion == null) bola.gameObject.AddComponent<Traje>();
        }

        void Start()
        {
            foreach (Coleccionable c in FindObjectsByType<Coleccionable>(FindObjectsInactive.Include))
                if (c.tipo == TipoColeccionable.Luz) LucesTotales++;
            if (introduccion == null && mapa == null && Progreso.DeEscena(SceneManager.GetActiveScene().name) >= 0) Guardado.UltimaEscena = SceneManager.GetActiveScene().name;
        }

        void Update()
        {
            if (Dispositivo.Girado != girado)
            {
                girado = !girado;
                Time.timeScale = girado || marcador.Coleccion ? 0f : 1f;
            }
            if (Terminado || Muriendo || EnEscena) return;
            if (!Empezado && bola.Direccion.sqrMagnitude > 0.01f) Empezado = true;
            if (Empezado) Tiempo += Time.deltaTime;

            if (bola.transform.position.y < alturaMuerte)
            {
                Fallos++;
                Reaparecer(Vector3.down * 9f);
            }

            if (!Escudo && segundosEscudo > 0f && Time.time > escudoVuelve) RecuperarEscudo();

            bool parpadeo = Time.time < invulnerableHasta && Mathf.Repeat(Time.time * 10f, 1f) > 0.5f;
            escudoVisual.SetActive(Escudo);
            bola.visual.gameObject.SetActive(!parpadeo);
        }

        public void Golpe(Vector3 desde, float fuerza = 8f)
        {
            if (Terminado || Muriendo || EnEscena || Time.time < invulnerableHasta) return;
            // Volando, la hoja se lleva el golpe.
            if (bola.Planeando) { bola.RomperHoja(); invulnerableHasta = Time.time + 0.5f; return; }
            Fallos++;
            if (!Escudo)
            {
                Sonido.Tocar(Efecto.Golpe);
                Destello.Crear(bola.transform.position, bola.visual.GetComponentInChildren<Renderer>().sharedMaterial);
                bola.visual.gameObject.SetActive(false);
                Reaparecer(Vector3.zero);
                return;
            }
            Escudo = false;
            escudoVuelve = Time.time + segundosEscudo;
            Sonido.Tocar(Efecto.Golpe);
            invulnerableHasta = Time.time + segundosInvulnerable;
            Vector3 fuera = bola.transform.position - desde;
            fuera.y = 0f;
            fuera = fuera.sqrMagnitude > 0.01f ? fuera.normalized : Vector3.back;
            bola.Empujar(fuera * fuerza + Vector3.up * 4f);
        }

        public void AlAgua()
        {
            if (Terminado || Muriendo) return;
            Fallos++;
            Sonido.Tocar(Efecto.Agua, 0.9f);
            Reaparecer(Vector3.down * 1.6f); // se hunde despacio
        }

        /// Un foso de pinchos: nada de rebotar dentro, vuelves enseguida.
        public void AlFoso()
        {
            if (Terminado || Muriendo || EnEscena) return;
            Fallos++;
            Sonido.Tocar(Efecto.Espino, 0.9f);
            Reaparecer(Vector3.down * 1.2f);
        }

        void Reaparecer(Vector3 deriva) => StartCoroutine(Renacer(deriva));

        /// Menos de un segundo, sin textos y sin cortar la música.
        IEnumerator Renacer(Vector3 deriva)
        {
            Muriendo = true;
            bola.Soltar(deriva);
            yield return new WaitForSeconds(0.55f);
            Escudo = true;
            invulnerableHasta = Time.time + segundosInvulnerable;
            bola.Colocar(reaparicion);
            bool queda = false;
            foreach (Enemigo e in Enemigos) queda |= e.tipo == TipoEnemigo.Espino && e.Vivo && e.isActiveAndEnabled;
            if (queda) foreach (Enemigo e in Enemigos) if (e.tipo == TipoEnemigo.Espino && e.isActiveAndEnabled) e.Empezar();
            Sonido.Tocar(Efecto.Runa, 0.3f, 0.8f);
            Muriendo = false;
        }

        public void PuntoDeControl(Vector3 posicion) => reaparicion = posicion;

        public void SumarLuz()
        {
            Luces++;
            Sonido.Tocar(Efecto.Luz, 0.5f, 1f + Luces % 5 * 0.06f);
        }

        public bool RecuperarEscudo()
        {
            if (Escudo) return false;
            Escudo = true;
            return true;
        }

        public void Meta()
        {
            if (Terminado) return;
            Terminado = true;
            finEn = 1e9f;

            int estrellas = 0;
            if (Tiempo <= tiempoEstrella) estrellas |= 1;
            if (Luces >= LucesTotales) estrellas |= 2;
            if (Fallos == 0) estrellas |= 4;
            if (estrellas == 7 && Tiempo <= tiempoRubi) estrellas |= 8;
            int previas = Guardado.Estrellas(idNivel);
            Guardado.SumarEstrellas(idNivel, estrellas);

            float anterior = Guardado.Record(idNivel);
            bool nuevo = anterior <= 0f || Tiempo < anterior;
            if (nuevo) Guardado.GuardarRecord(idNivel, Tiempo, GetComponent<Fantasma>().Exportar());
            StartCoroutine(Despertar(estrellas, previas, anterior, nuevo));
        }

        /// Silencio, la luz se posa en el mosaico y el bosque se enciende de vuelta hasta el principio.
        IEnumerator Despertar(int estrellas, int previas, float anterior, bool nuevo)
        {
            bola.Soltar(Vector3.zero);
            Sonido.Callar();
            // Rueda sola hasta el centro del mosaico y ahí se queda.
            Vector3 de = bola.transform.position, al = altarFinal.position + Vector3.down * 0.4f;
            Vector3 eje = Vector3.Cross(Vector3.up, al - de);
            float grados = new Vector2(al.x - de.x, al.z - de.z).magnitude / Bola.Radio * Mathf.Rad2Deg;
            for (float t = 0f; t < 1f; t += Time.deltaTime / 0.45f)
            {
                float k = 1f - (1f - t) * (1f - t);
                bola.transform.position = Vector3.Lerp(de, al, k);
                bola.visual.Rotate(eje.normalized, grados * 2f * (1f - t) * Time.deltaTime / 0.45f, Space.World);
                yield return null;
            }
            bola.transform.position = al;
            esfera.Encender(false, altarFinal);
            yield return new WaitForSeconds(crecer != null ? 0.6f : 0.9f);
            Sonido.Tocar(Efecto.Meta, 0.9f);
            foreach (Trampa t in FindObjectsByType<Trampa>()) t.Retirar();
            Veta[] vetas = FindObjectsByType<Veta>();
            if (crecer != null)
            {
                // Directo: el tocón te sube mientras el ciervo se despide abajo. La cámara no se va a ninguna parte.
                if (ciervoFinal != null) StartCoroutine(ciervoFinal.Despedida());
                foreach (Veta v in vetas) if (v.transform.position.z > altarFinal.position.z - 30f) v.Encender(1.9f);
                yield return new WaitForSeconds(ciervoFinal != null ? 1.5f : 0f);
                yield return crecer.Subir(bola.transform, esfera.Activa ? esfera.luz : altarFinal);
                Time.timeScale = 1f;
                finEn = Time.time;
                marcador.MostrarFinal(estrellas, previas, anterior, nuevo);
                yield break;
            }
            if (ciervoFinal != null) yield return ciervoFinal.Despedida();
            camara.Volver(bola.transform.position, segundosVuelta, despiertaHasta);
            for (float t = 0f; t < segundosVuelta; t += Time.deltaTime)
            {
                foreach (Veta v in vetas) if (v.transform.position.z > camara.Foco.z - 9f) v.Encender(1.9f);
                yield return null;
            }
            Time.timeScale = 1f;
            finEn = Time.time;
            marcador.MostrarFinal(estrellas, previas, anterior, nuevo);
        }

        /// Un toque durante el final lo pasa deprisa.
        public void Prisa() { if (Terminado && finEn > 1e8f) Time.timeScale = 3f; }

        public void Reiniciar() => Ir(SceneManager.GetActiveScene().name);
        public void Seguir() => Ir(siguiente != "" ? siguiente : SceneManager.GetActiveScene().name);

        /// Funde a negro y cambia de escena.
        public void Ir(string escena, float segundos = 0.35f)
        {
            if (saliendo) return;
            saliendo = true;
            Repite = escena == SceneManager.GetActiveScene().name;
            StartCoroutine(Salir(escena, segundos));
        }

        /// Se ha vuelto a cargar el mismo nivel: las entradas animadas sobran.
        public static bool Repite { get; private set; }

        bool saliendo;
        IEnumerator Salir(string escena, float segundos)
        {
            marcador.Fundir(1f, segundos);
            yield return new WaitForSecondsRealtime(segundos + 0.05f);
            Time.timeScale = 1f;
            SceneManager.LoadScene(escena);
        }
    }
}
