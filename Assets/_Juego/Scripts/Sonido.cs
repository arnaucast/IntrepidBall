using UnityEngine;

namespace IntrepidBall
{
    public enum Efecto { Salto, Seta, Aplastar, Luz, Agua, Golpe, Control, Secreto, Meta, Rana, Aleteo, Cristal, Puerta, Espino, Runa, Leviatan, Planear, Rasgar, Ciervo, Derrumbe }

    public enum Lugar { Bosque, Rio, Cueva, Zarzal, Santuario, Copas }

    /// Música, ambiente y efectos. Lo que se oye depende de dónde estés y de lo que pises.
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public class Sonido : MonoBehaviour
    {
        static Sonido yo;

        [Tooltip("En el mismo orden que la lista Efecto")] public AudioClip[] efectos;
        public AudioClip musica, tension, arroyo;
        [Tooltip("Golpes de tambor por minuto de la música")] public float pulsosPorMinuto = 66f;
        public AudioClip[] pajaros;
        [Tooltip("En el mismo orden que la lista Lugar")] public AudioClip[] ambientes;
        [Tooltip("En el mismo orden que la lista Suelo")] public AudioClip[] rodar, caer;
        [Tooltip("Losas antiguas del camino: x, z y radio")] public Vector3[] losas = new Vector3[0];
        [Range(0f, 1f)] public float volumenMusica = 0.42f, volumenArroyo = 0.35f, volumenPajaros = 0.3f, volumenLugar = 0.4f, volumenRodar = 0.5f;
        [Tooltip("Orillas: el agua suena más fuerte cerca")] public Vector3[] rios;
        public Bola bola;

        AudioSource fuenteMusica, fuenteTension, fuenteArroyo;
        float tensionHasta, mezcla, reloj, largoMusica, cuadrar, musicaViva = 1f;
        bool callada;
        AudioSource[] fuentesLugar, fuentesRodar;
        Lugar lugar;
        float lugarHasta;
        Suelo suelo;
        AudioClip ecoClip;
        float ecoEn, ecoVolumen, ecoTono, ecoLado;
        int ecosQuedan;

        /// Golpes de tambor desde que empezó la música: los espinos se mueven con él.
        public static float Pulso => yo != null ? yo.reloj / SegundosPorPulso : 0f;
        public static float SegundosPorPulso => yo != null ? 60f / yo.pulsosPorMinuto : 1f;
        /// Cada bola suena distinta al rodar, encima del sonido del suelo. Vacío = la de siempre.
        public static void Rueda(string clip)
        {
            if (yo == null) return;
            if (yo.fuenteBola == null) { yo.fuenteBola = yo.gameObject.AddComponent<AudioSource>(); yo.fuenteBola.loop = true; yo.fuenteBola.volume = 0f; }
            yo.fuenteBola.clip = clip == "" ? null : Coleccion.Cargar<AudioClip>("rueda_" + clip);
            if (yo.fuenteBola.clip != null) yo.fuenteBola.Play();
        }

        /// Al abrir un menú con el juego parado no debe quedarse sonando el rodar.
        public static void Silencio()
        {
            if (yo == null) return;
            foreach (AudioSource f in yo.fuentesRodar) f.volume = 0f;
            if (yo.fuenteBola != null) yo.fuenteBola.volume = 0f;
        }
        AudioSource fuenteBola;

        public static void Tensar() { if (yo != null) yo.tensionHasta = Time.time + 0.4f; }
        public static void Callar() { if (yo != null) yo.callada = true; }
        readonly AudioSource[] voces = new AudioSource[8];
        int turno;
        float proximoPajaro = 2f;

        public static bool Encendido
        {
            get => PlayerPrefs.GetInt("sonido", 1) == 1;
            set { PlayerPrefs.SetInt("sonido", value ? 1 : 0); PlayerPrefs.Save(); AudioListener.volume = value ? 1f : 0f; }
        }

        void Awake()
        {
            yo = this;
            AudioListener.volume = Encendido ? 1f : 0f;
            fuenteMusica = Fuente(musica, volumenMusica);
            fuenteTension = Fuente(tension, 0f);
            fuenteArroyo = Fuente(arroyo, 0f);
            fuentesLugar = System.Array.ConvertAll(ambientes, c => Fuente(c, 0f));
            fuentesRodar = System.Array.ConvertAll(rodar, c => Fuente(c, 0f));
            for (int i = 0; i < voces.Length; i++) voces[i] = gameObject.AddComponent<AudioSource>();
        }

        AudioSource Fuente(AudioClip clip, float volumen)
        {
            var f = gameObject.AddComponent<AudioSource>();
            f.clip = clip;
            f.loop = true;
            f.volume = volumen;
            f.Play();
            return f;
        }

        public static void Tocar(Efecto e, float volumen = 1f, float tono = 1f)
        {
            if (yo != null) yo.Voz(yo.efectos[(int)e], volumen, tono, 0f);
        }

        /// El mismo efecto, más flojo cuanto más lejos y hacia su lado.
        public static void TocarEn(Efecto e, Vector3 donde, float volumen = 1f, float tono = 1f)
        {
            if (yo == null) return;
            Vector3 d = donde - yo.bola.transform.position;
            float cerca = Mathf.Clamp01(1f - d.magnitude / 14f);
            if (cerca > 0f) yo.Voz(yo.efectos[(int)e], volumen * cerca, tono, Mathf.Clamp(d.x / 8f, -0.8f, 0.8f));
        }

        void Voz(AudioClip clip, float volumen, float tono, float lado)
        {
            if (Time.time < lugarHasta && lugar == Lugar.Cueva)
            {
                ecoClip = clip;
                ecoVolumen = volumen;
                ecoTono = tono;
                ecoLado = lado == 0f ? 0.5f : lado;
                ecoEn = Time.time + 0.19f;
                ecosQuedan = 3;
            }
            Emitir(clip, volumen, tono, lado);
        }

        void Emitir(AudioClip clip, float volumen, float tono, float lado)
        {
            AudioSource v = voces[turno++ % voces.Length];
            v.clip = clip;
            v.volume = volumen;
            v.pitch = tono;
            v.panStereo = lado;
            v.Play();
        }

        public static void Estar(Lugar l) { if (yo != null) { yo.lugar = l; yo.lugarHasta = Time.time + 0.3f; } }

        /// Golpe al caer: suena a lo que pisas y más fuerte cuanto más alto venías.
        public static void Caer(Collider donde, float velocidad)
        {
            if (yo == null) return;
            yo.suelo = yo.QueSuelo(donde);
            yo.Voz(yo.caer[(int)yo.suelo], Mathf.Clamp01(velocidad / 16f) * 0.8f, Random.Range(0.92f, 1.08f), 0f);
        }

        Suelo QueSuelo(Collider c)
        {
            Vector3 p = bola.transform.position;
            if (c != null && c.TryGetComponent(out Superficie s))
                return s.suelo != Suelo.Agua || p.y < 0.42f ? s.suelo : Suelo.Tierra; // la orilla seca del arroyo no chapotea
            foreach (Vector3 l in losas)
                if ((p.x - l.x) * (p.x - l.x) + (p.z - l.y) * (p.z - l.y) < l.z * l.z) return Suelo.Piedra;
            return Suelo.Tierra;
        }

        void Ambientar(float dt)
        {
            Lugar aqui = Time.time < lugarHasta ? lugar : Lugar.Bosque;
            for (int i = 0; i < fuentesLugar.Length; i++)
                fuentesLugar[i].volume = Mathf.MoveTowards(fuentesLugar[i].volume, i == (int)aqui ? volumenLugar : 0f, dt * 0.35f);

            float v = bola.Rodando;
            if (bola.Pisado != null) suelo = QueSuelo(bola.Pisado);
            float fuerza = bola.Pisado != null ? Mathf.Clamp01(v / 8f) : 0f;
            for (int i = 0; i < fuentesRodar.Length; i++)
            {
                fuentesRodar[i].volume = Mathf.MoveTowards(fuentesRodar[i].volume, i == (int)suelo ? fuerza * volumenRodar : 0f, dt * 5f);
                fuentesRodar[i].pitch = 0.7f + 0.45f * Mathf.Clamp01(v / 9f);
            }

            if (fuenteBola != null)
            {
                fuenteBola.volume = Mathf.MoveTowards(fuenteBola.volume, fuerza * 0.4f, dt * 5f);
                fuenteBola.pitch = 0.6f + 0.6f * Mathf.Clamp01(v / 9f);
            }

            // En la cueva los sonidos se repiten a lo lejos.
            if (ecosQuedan == 0 || Time.time < ecoEn) return;
            ecosQuedan--;
            ecoVolumen *= 0.45f;
            ecoEn = Time.time + 0.19f;
            Emitir(ecoClip, ecoVolumen, ecoTono * 0.98f, ecoLado = -ecoLado);
        }

        /// Las dos músicas suenan a la vez y a compás; solo cambia cuál se oye.
        void Mezclar(float dt)
        {
            reloj += dt;
            // En la web la música tarda en cargar: mientras tanto el compás corre solo, y luego se ajusta a ella.
            if (largoMusica < 1f && musica.loadState == AudioDataLoadState.Loaded) largoMusica = musica.length;
            if (largoMusica > 1f && fuenteMusica.isPlaying && fuenteMusica.time > 0f)
            {
                float d = Mathf.Repeat(fuenteMusica.time - reloj + largoMusica / 2f, largoMusica) - largoMusica / 2f;
                reloj += Mathf.Abs(d) > 0.5f ? d : d * Mathf.Min(1f, 2f * dt);
                // La segunda música puede empezar más tarde: se cuadra con la primera mientras no se oye.
                if (mezcla <= 0f && Time.time > cuadrar && tension.loadState == AudioDataLoadState.Loaded)
                {
                    cuadrar = Time.time + 3f;
                    float e = Mathf.Abs(fuenteTension.time - fuenteMusica.time);
                    if (e > 0.06f && e < largoMusica - 0.5f) fuenteTension.time = fuenteMusica.time;
                }
            }
            mezcla = Mathf.MoveTowards(mezcla, Time.time < tensionHasta ? 1f : 0f, dt * 0.45f);
            musicaViva = Mathf.MoveTowards(musicaViva, callada ? 0f : 1f, dt * 1.2f);
            fuenteMusica.volume = volumenMusica * musicaViva * Mathf.Cos(mezcla * Mathf.PI / 2f);
            fuenteTension.volume = volumenMusica * musicaViva * Mathf.Sin(mezcla * Mathf.PI / 2f);
        }

        void Update()
        {
            Mezclar(Time.deltaTime);
            Ambientar(Time.deltaTime);
            float lejos = 99f;
            foreach (Vector3 r in rios) lejos = Mathf.Min(lejos, Vector3.Distance(r, bola.transform.position));
            fuenteArroyo.volume = Mathf.MoveTowards(fuenteArroyo.volume, volumenArroyo * Mathf.Clamp01(1.2f - lejos / 14f), Time.deltaTime * 0.4f);

            // Los pájaros callan en la cueva, en el zarzal y al llegar al final.
            if (Time.time < proximoPajaro || callada || Time.time < lugarHasta && lugar != Lugar.Rio && lugar != Lugar.Copas) return;
            proximoPajaro = Time.time + Random.Range(2.5f, 7f);
            Voz(pajaros[Random.Range(0, pajaros.Length)], volumenPajaros * Random.Range(0.4f, 1f), Random.Range(0.92f, 1.1f), Random.Range(-0.8f, 0.8f));
        }
    }
}
