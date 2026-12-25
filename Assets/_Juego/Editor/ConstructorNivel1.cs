using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using static IntrepidBall.Editor.Malla;
using M = IntrepidBall.Editor.Bosque.M;

namespace IntrepidBall.Editor
{
    /// Monta el nivel 1, el bosque ancestral. Trazado1 dice por dónde se rueda, Bosque lo viste
    /// y aquí se colocan las cosas con las que se juega. Cada tramo tiene su método.
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public static partial class ConstructorNivel1
    {
        const string Carpeta = "Assets/_Juego";
        const float A = Trazado1.A, B = Trazado1.B; // lo que se corren los tramos por los dos nuevos
        static float G(float m) => Trazado1.Guarida + m; // metros dentro de la guarida de los erizos
        static float P(float m) => Trazado1.Zarzal + m;  // metros dentro del zarzal
        public const string Escena = Carpeta + "/Escenas/Nivel01_Bosque.unity";

        static Transform grupo;
        static Transform tapaTunel, tapaGema, tapaHojas;
        static Mesh cuadro, mRana, mRanaDormida, mMariquita, mErizo, mErizoBola, mErizoHerido, mErizoBolaHerido, mGota;
        static Material mColor, mBola, mLuz, mBlanco, mAzul, mVerdeSeta, mRojo, mGema, mSkin, mEscudo, mFantasma, mSombra, mBrillo, mVerdeBrillo, mAzulBrillo, mPiedraOscura, mNaranja, mNaranjaBrillo, mVeta, mVetaOro, mHoja, mRama;

        [MenuItem("IntrepidBall/Reconstruir nivel 1")]
        static void DesdeMenu()
        {
            if (EditorUtility.DisplayDialog("Reconstruir nivel 1",
                "Se vuelve a crear la escena desde cero. Perderás los cambios que hayas hecho a mano en ella.",
                "Reconstruir", "Cancelar")) Construir();
        }

        /// Todo el bosque, de principio a fin. Deja abierto el nivel 1.
        [MenuItem("IntrepidBall/Reconstruir todo el bosque")]
        public static void ConstruirTodo()
        {
            ConstruirMapa(); ConstruirIntro(); ConstruirCopas(); ConstruirArranque(); Construir();
        }

        public static void Construir()
        {
            Nuevos.Activo = true; // los modelos de Blender, de momento solo aquí
            try { ConstruirBosque(); } finally { Nuevos.Activo = false; }
        }

        static void ConstruirBosque()
        {
            Scene escena = Empezar(1);
            Juego juego = CrearJuego("bosque1c", 150, 115, new Vector3(-3.9f, .6f, -.6f)); // recorrido nuevo: los récords del anterior no se pueden comparar
            juego.despiertaHasta = 150; // solo despierta una parte del bosque
            juego.segundosVuelta = 3.4f;

            Suelos();
            Circuito();
            Escalones();
            TroncosCaidosYArroyo();
            Tunel();
            Ranas();
            SetaYTerraza();
            RutaGema();
            Compuerta();
            Guarida();
            RioDeTroncos();
            PaseoEnBalsa();
            Zarzal();
            juego.altarFinal = Meta();
            Pajaros();

            Bosque.Plantar();
            Terminar(escena, Escena, juego);
        }

        /// Escena vacía con todo listo para dibujar en ella.
        static Scene Empezar(int mapa)
        {
            if (SceneManager.GetActiveScene().isDirty)
                throw new System.InvalidOperationException("La escena abierta tiene cambios sin guardar.");
            foreach (string c in new[] { "Escenas", "Materiales", "Modelos" })
                Directory.CreateDirectory($"{Carpeta}/{c}");
            AssetDatabase.Refresh();

            Scene escena = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            Trazado1.Elegir(mapa);
            AjustarImportados();
            CrearMateriales();
            if (Nuevos.Activo) Nuevos.Empezar();
            Bosque.Empezar();
            CrearModelos();
            tapaTunel = new GameObject("Hojas que tapan el túnel").transform;
            tapaGema = new GameObject("Hojas que tapan la ruta de la gema").transform;
            tapaHojas = new GameObject("Hojas que se atraviesan").transform;
            return escena;
        }

        static Juego CrearJuego(string id, float estrella, float rubi, Vector3 salida)
        {
            Bola bola = CrearJugador(out EsferaLuz esfera, out GameObject escudo);
            bola.transform.position = salida;
            var juego = new GameObject("Juego").AddComponent<Juego>();
            juego.idNivel = id;
            juego.siguiente = Progreso.EscenaMapa;
            juego.bola = bola;
            juego.esfera = esfera;
            juego.escudoVisual = escudo;
            juego.marcador = CrearMarcador();
            juego.tiempoEstrella = estrella;
            juego.tiempoRubi = rubi;
            var fantasma = juego.gameObject.AddComponent<Fantasma>();
            fantasma.visual = Forma(PrimitiveType.Sphere, "Fantasma", Vector3.zero, Vector3.one * 0.7f, mFantasma).transform;
            return juego;
        }

        static void Terminar(Scene escena, string ruta, Juego juego)
        {
            juego.ambiente = CrearAmbiente(juego.bola);
            juego.camara = Object.FindAnyObjectByType<CamaraCenital>();
            Bosque.Levantar(new GameObject("Bosque").transform, tapaTunel, tapaGema, tapaHojas);
            CrearSonido(juego.bola);
            EditorSceneManager.SaveScene(escena, ruta);
            Trazado1.Elegir(1);
            RegistrarEscenas();
        }

        static void RegistrarEscenas()
        {
            var lista = new List<EditorBuildSettingsScene>();
            foreach (string e in Escenas) if (File.Exists(e)) lista.Add(new EditorBuildSettingsScene(e, true));
            EditorBuildSettings.scenes = lista.ToArray();
            AssetDatabase.SaveAssets();
        }

        // ---------- Tramos del nivel ----------

        /// Lo que se pisa y los topes invisibles que siguen el borde del camino.
        static void Suelos()
        {
            Grupo("Suelo que se pisa");
            Piso(-7.5f, 7.5f, -10, 27, 0); Piso(-7.5f, 7.5f, 27, 32.4f, .7f); Piso(-7.5f, 7.5f, 32.4f, 38, 1.4f);
            Piso(-7.5f, 7.5f, 38, 51, 0); Piso(-7.5f, 7.5f, 57, 75.5f, 0); Piso(-7.5f, 7.5f, 75.5f, 78.5f, .9f); Piso(-7.5f, 7.5f, 78.5f, 97, 0); Piso(-7.5f, 7.5f, 97, 111, 3); Piso(-7.5f, 7.5f, 111, 134 + A, 0);
            Piso(-7.5f, 7.5f, 143 + A, 154 + A, 0); Piso(-7.5f, 7.5f, 190.7f + A, 212 + B, 0);
            Piso(-18, -7.5f, 57, 80, 0); Piso(-18, -12, 45, 57, 0); Piso(7.5f, 10.5f, 101, 108, 3);

            FondoArroyo(51, "ChoqueArroyo");
            Topes(1160, "ChoqueBordes");
        }

        static void FondoArroyo(float z0, string nombre)
        {
            // Arroyo poco profundo: se entra y se sale rodando, aquí nadie se cae.
            var m = new Malla();
            const int nx = 40, nz = 12;
            for (int j = 0; j <= nz; j++)
                for (int i = 0; i <= nx; i++)
                {
                    float x = -12.2f + i * 19.8f / nx, z = z0 + j * .5f;
                    float q = Trazado1.Lejos(Trazado1.Arroyo.eje, x, z) - Trazado1.Arroyo.medio;
                    m.V(new Vector3(x, j == 0 || j == nz ? 0 : -.36f * Ss(.4f, -.5f, q), z), Vector3.up, Color.white);
                }
            for (int j = 0; j < nz; j++)
                for (int i = 0; i < nx; i++) { int k = j * (nx + 1) + i; m.Tri(k, k + 1, k + nx + 2, Vector3.up); m.Tri(k, k + nx + 2, k + nx + 1, Vector3.up); }
            Choque("Fondo del arroyo", m.Guardar(nombre)).AddComponent<Superficie>().suelo = Suelo.Agua;

        }

        /// Contorno del camino convertido en pared.
        static void Topes(int az, string nombre)
        {
            var m = new Malla();
            const float paso = .25f, borde = .12f; float x0 = Trazado1.Mapa == 3 ? -36 : -19, z0 = Trazado1.Mapa == 4 ? -17 : -8;
            int ax = Trazado1.Mapa == 3 ? 236 : 152; float fondo = Trazado1.Mapa == 3 ? -6 : -4, techo = Trazado1.Mapa == 3 ? 24 : 16; var s = new float[ax + 1, az + 1];
            for (int i = 0; i <= ax; i++) for (int j = 0; j <= az; j++) s[i, j] = Trazado1.Sd(x0 + i * paso, z0 + j * paso) - borde;
            var corte = new List<Vector2>();
            for (int i = 0; i < ax; i++)
                for (int j = 0; j < az; j++)
                {
                    corte.Clear();
                    void Lado(int a, int b, int c, int d)
                    {
                        float p = s[a, b], q = s[c, d];
                        if (p < 0 != q < 0) corte.Add(Vector2.Lerp(new Vector2(x0 + a * paso, z0 + b * paso), new Vector2(x0 + c * paso, z0 + d * paso), p / (p - q)));
                    }
                    Lado(i, j, i + 1, j); Lado(i + 1, j, i + 1, j + 1); Lado(i + 1, j + 1, i, j + 1); Lado(i, j + 1, i, j);
                    var dentro = new Vector3(s[i, j] - s[i + 1, j] + s[i, j + 1] - s[i + 1, j + 1], 0, s[i, j] - s[i, j + 1] + s[i + 1, j] - s[i + 1, j + 1]);
                    for (int k = 0; k + 1 < corte.Count; k += 2)
                    {
                        Vector2 a = corte[k], b = corte[k + 1];
                        int v = m.V(new Vector3(a.x, fondo, a.y), dentro, Color.white);
                        m.V(new Vector3(b.x, fondo, b.y), dentro, Color.white); m.V(new Vector3(b.x, techo, b.y), dentro, Color.white); m.V(new Vector3(a.x, techo, a.y), dentro, Color.white);
                        if (a == b) continue;
                        m.Tri(v, v + 1, v + 2, dentro); m.Tri(v, v + 2, v + 3, dentro);
                    }
                }
            Choque("Topes del camino", m.Guardar(nombre));
        }

        static void Circuito()
        {
            Grupo("1 Circuito: aprender a rodar");
            Cartel(-3.9f, 0, 1, "Muévete con WASD o las flechas", 4, "Inclina para rodar", 7, 4);
            Luz(-3.9f, 5); Luz(-3.9f, 10); Luz(-2, 15); Luz(0, 10); Luz(0, 5); Luz(2, 1.5f); Luz(3.9f, 7); Luz(3.9f, 13);
            Veta(0, -3.9f, 1.5f, -4.1f, 6, -3.7f, 10, -3.9f, 14); Veta(0, .1f, 13.5f, -.2f, 9, .2f, 5, 0, 2.5f); Veta(0, 3.9f, 3, 4.1f, 7, 3.7f, 11, 3.9f, 15);
            Bicho(3.9f, 10.2f, 1);
        }

        static void Escalones()
        {
            Grupo("2 Escalones: aprender a saltar");
            Cartel(.3f, 0, 25, "Espacio o clic para saltar", 9, "Toca para saltar", 4, 3);
            Veta(0, .3f, 20.5f, .1f, 23, .5f, 24.6f, .2f, 26.4f); Veta(.7f, .2f, 27.6f, -.2f, 29.6f, .1f, 31.8f); Veta(1.4f, .1f, 33, .3f, 35, 0, 37.2f);
            Escalon(27, 0, .7f, -4.6f, 4.8f); Escalon(32.4f, .7f, 1.4f, -4.4f, 4.4f);
            Luz(0, 29.7f, .7f); Luz(-1.8f, 35.2f, 1.4f); Luz(1.8f, 35.2f, 1.4f);
            Bosque.Monolito(-3.1f, 36.6f, .9f); Bosque.Monolito(3.1f, 36.6f, .9f);
            Canto(38, 1.4f, -4.2f, 4.2f);
        }

        static void TroncosCaidosYArroyo()
        {
            Grupo("3 Troncos caídos y arroyo");
            TroncoCaido(-2.3f, 42.3f, 4.4f, 6); TroncoCaido(2.7f, 45.6f, 4.6f, -7); TroncoCaido(-1.9f, 48.8f, 4.2f, 5);
            Luz(2.3f, 42.4f); Luz(-1.6f, 45.7f); Luz(2.8f, 49);
            Veta(0, 1, 40.5f, 2, 42.6f, .8f, 44.4f, -1.4f, 46, 1, 48, 1.4f, 50.4f);
            Control(-.3f, 0, 58.6f);
            Veta(0, .2f, 57.6f, -.4f, 60.6f, .2f, 64, -.1f, 68);
            Bicho(1.5f, 62, 2); Bicho(-1.4f, 66, 2);
            Luz(0, 64.5f);
            PasoDelCiervo();
            // La corriente lleva hacia el secreto: quien se resiste sigue, quien se deja llevar lo encuentra.
            Empuja(new Vector3(-.9f, .15f, 53.75f), new Vector3(10.4f, .9f, 3), Vector3.left * 2.5f);
            TroncoCaido(5.2f, 54.1f, 5.2f, 80, .62f); TroncoCaido(-13.6f, 51.9f, 5, 72, .6f); // cierran el arroyo por los dos lados
            Trampa z = Mata("Primera zarza", -3.3f, 64.6f, 1.15f); z.tipo = TipoTrampa.Borde; // conoces al zarzal cuando aún no hace daño
            // La pista del túnel: una luz río abajo, asomando entre las hojas
            Luz(-5.1f, 53.7f, -.3f);
            Bosque.Brillar(new Vector3(-6.3f, 1.6f, 53.9f), 3.4f, "40E0FF", .7f);
            float[] rastro = { -2.9f, 51.3f, .13f, -3.3f, 55.9f, .14f, -3.9f, 51.5f, .17f, -4.4f, 55.8f, .19f, -5, 51.6f, .22f, -5.5f, 55.6f, .25f };
            for (int i = 0; i < rastro.Length; i += 3) SetaDeLuz(rastro[i], .05f, rastro[i + 1], rastro[i + 2]);
            Bosque.Monolito(-6, 51.3f, .95f); Bosque.Monolito(-6.1f, 56.2f, .95f);
        }

        static void Tunel()
        {
            Transform fuera = grupo;
            foreach (Vector2 p in Trazado1.Tunel)
                if (p.x < -6.9f || p.y > 65 && p.x < -5.2f)
                    for (int k = -1; k <= 1; k++)
                        Bosque.Frondosa(new Vector3(p.x + k * 1.1f, 2.3f + (k == 0 ? .5f : 0), p.y + k * .6f), 1.55f, false, "tunel");
            for (int k = -1; k <= 1; k++) Bosque.Frondosa(new Vector3(-7.7f, 1 + (k == 0 ? .5f : 0), 53.8f + k * 1.4f), .95f, false, "tunel");
            for (int k = -1; k <= 1; k++) Bosque.Frondosa(new Vector3(-5.2f, .8f, 71.2f + k), .9f, false, "tunel");

            Zona a = Revelar(new Vector3(-6.2f, .5f, 53.8f), new Vector3(1.4f, 3, 3.4f), "3b Túnel secreto (oculto)", tapaTunel);
            Zona b = Zona(TipoZona.Revelar, new Vector3(-5, 1, 71.2f), new Vector3(1.4f, 3, 3));
            b.transform.SetParent(fuera);
            b.oculto = a.oculto;
            b.tapa = a.tapa;
            Zona(TipoZona.Cueva, new Vector3(-12, 1, 62), new Vector3(9.4f, 5, 22)).transform.SetParent(fuera);
            Sitio(Lugar.Cueva, new Vector3(-12, 1, 62), new Vector3(9.4f, 5, 22)).transform.SetParent(fuera);
            Coger(TipoColeccionable.SkinSecreta, -13, .8f, 62.5f, mSkin, .5f);
            foreach (var p in new[] { new Vector3(-10.6f, 57.8f, .5f), new Vector3(-10.8f, 53.9f, .4f), new Vector3(-14.4f, 58.6f, .45f), new Vector3(-11.4f, 61.4f, .4f), new Vector3(-14.7f, 63.5f, .6f), new Vector3(-11.3f, 65.2f, .5f), new Vector3(-13, 68, .5f), new Vector3(-9.8f, 70.9f, .45f), new Vector3(-8.6f, 68.2f, .5f) })
                SetaDeLuz(p.x, .1f, p.y, p.z);
        }

        static void Ranas()
        {
            Grupo("4 Claro de las ranas");
            // 1. Una rana dormida al pie de un escalón: al bajar caes encima casi sin querer y sales volando entre chispas.
            Escalon(75.5f, 0, .9f, -5.2f, 5.4f); Canto(78.5f, .9f, -5.2f, 5.4f);
            Veta(.9f, 0, 75.9f, .2f, 77, 0, 78.3f);
            Luz(-3.4f, 77, .9f);
            Perseguidor(TipoEnemigo.Salton, 0, 80.1f, new Rect(-3.6f, 79, 7.2f, 5), 1.7f, true);
            Luz(0, 82.4f, 2.1f); Luz(0, 84.4f, 2.6f);
            // 2. La misma, despierta. 3. Otra dormida que sirve de escalón para subir a la piedra.
            Perseguidor(TipoEnemigo.Salton, 1.6f, 88, new Rect(-1.2f, 85.2f, 5, 4.6f), 1.7f);
            Perseguidor(TipoEnemigo.Salton, -2.5f, 87.4f, new Rect(-4, 86, 3, 3), 1.7f, true);
            Losa("Piedra alta", -2.6f, 2.3f, 90.6f, 1.25f, 2.6f, Lin("B4AB8C")); Bosque.Tapar(-2.6f, 90.4f, 2.2f, .6f);
            Luz(-2.6f, 90.6f, 2.3f);
            Bosque.Monolito(-5.3f, 82.4f, 1.1f); Bosque.Monolito(5.4f, 82, 1.2f); Bosque.Monolito(5.6f, 73.4f, 1);
        }

        static void SetaYTerraza()
        {
            Grupo("5 Seta saltadora y terraza");
            Control(.3f, 0, 85.6f);
            Veta(0, .1f, 84.6f, .5f, 87, .2f, 89.6f, .6f, 92);
            Saltador(.6f, 0, 93.4f, 5.4f);
            Escalon(97, 0, 3, -5, 5.4f);
            Luz(.6f, 99.5f, 3); Luz(-2.6f, 104, 3);
            Bicho(-1, 101.5f, 2, 3); Bicho(-2.5f, 107, 2, 3);
            // La pista de la gema: luz pegada a las hojas de la derecha
            Luz(3.7f, 104.3f, 3);
            Bosque.Brillar(new Vector3(5.6f, 4.6f, 104.4f), 3.4f, "40FFA0", .7f);
            float[] rastro = { 2.2f, 102.4f, .13f, 2.4f, 106, .13f, 3.2f, 102.3f, .17f, 3.5f, 106.2f, .18f, 4.1f, 102.5f, .22f, 4.4f, 106.1f, .24f };
            for (int i = 0; i < rastro.Length; i += 3) SetaDeLuz(rastro[i], 3, rastro[i + 1], rastro[i + 2], true);
            Bosque.Monolito(5.2f, 102, 1); Bosque.Monolito(5.3f, 106.8f, 1);
            Altar(0, 3, 108.3f);
            Veta(3, .5f, 98.4f, .1f, 101, -.4f, 104, 0, 107);
            Canto(111, 3, -4.6f, 4.6f);
        }

        static void RutaGema()
        {
            for (int i = 0; i < 26; i++)
                Bosque.Frondosa(new Vector3(6.6f + i % 3 * 1.7f, 4.6f, 102.6f + i / 9 * 1.7f), 1.3f, false, "gema");
            for (int k = -1; k <= 1; k++) Bosque.Frondosa(new Vector3(6.4f, 3.9f + (k == 0 ? .5f : 0), 104.3f + k * 1.3f), .95f, false, "gema");
            for (float z = 101; z < 131; z += 2) for (float x = 10.6f; x < 18; x += 2) Bosque.Frondosa(new Vector3(x + Mathf.Sin(z) * .5f, 5, z), 1.8f, false, "gema");

            Revelar(new Vector3(5.4f, 4, 104.3f), new Vector3(1.3f, 3, 3), "5b Ruta de la gema (oculta)", tapaGema);
            Loseta(12.5f, 105); Loseta(14.2f, 108.7f); Loseta(12.5f, 112.4f); Loseta(14.4f, 116); Loseta(13.2f, 119.6f);
            Piedra(13.4f, 3, 124.4f, 2.5f, 1.4f);
            Coger(TipoColeccionable.Gema, 13.4f, 3.9f, 124, mGema, .6f);
            Regreso(13.4f, 3, 126, new Vector3(0, 3.7f, 105.5f));
        }

        /// Aprender sin peligro que la luz rompe: un cristal, una puerta y nadie que moleste.
        static void Compuerta()
        {
            Grupo("6 La compuerta");
            Control(0, 0, 113.6f);
            Luz(-3, 119); Luz(2.6f, 122);
            Reactivo cristal = Despierta(TipoReactivo.Cristal, "Cristal de la compuerta", new Vector3(-2.4f, 0, 121.8f), 1);
            var m = new Malla();
            m.Prisma(Contorno(.85f, .8f, 8, 5, .1f), -.3f, .28f, .08f, Lin("8E8670"), Lin("4A4436"));
            Bosque.Objeto("Pedestal", cristal.transform, m.Guardar("Pedestal"), mColor);
            cristal.dormido = new GameObject("Cristal");
            cristal.dormido.transform.SetParent(cristal.transform, false);
            for (int i = 0; i < 4; i++)
            {
                Transform c = Bosque.Objeto("Punta", cristal.dormido.transform, mGota, mNaranja, new Vector3(Mathf.Cos(i * 2.1f) * .26f * Mathf.Min(i, 1), .75f - .1f * i, Mathf.Sin(i * 2.1f) * .26f * Mathf.Min(i, 1))).transform;
                c.localScale = new Vector3(.55f, 1.3f - i * .2f, .55f); c.localRotation = Quaternion.Euler(i * 11, i * 70, i * 9);
            }
            Bosque.Objeto("Resplandor", cristal.dormido.transform, cuadro, mNaranjaBrillo, Vector3.up * .8f).transform.localScale = Vector3.one * 4.5f;
            Bosque.Tapar(-2.4f, 121.8f, 1.5f, .4f);
            Veta(0, 0, 112.6f, .4f, 115.4f, 0, 118.4f, -.9f, 120.8f);
            Veta(0, -1.6f, 122.4f, -.9f, 124, -.6f, 125.8f, -.3f, 127.6f);
            CrearPuerta("Compuerta de piedra", -.3f, 128.8f, 8.8f, 1.5f, cristal);
        }

        static void Guarida()
        {
            Grupo("7 Guarida de los erizos");
            Perseguidor(TipoEnemigo.Espino, -2, G(7.5f), new Rect(-3.6f, G(4.5f), 7, 5.5f), 1.5f);
            Perseguidor(TipoEnemigo.Espino, 1.4f, G(11.5f), new Rect(-3.6f, G(8), 6.4f, 6), 1.6f);
            Perseguidor(TipoEnemigo.Espino, .6f, G(15), new Rect(-2.4f, G(11), 5.8f, 6), 1.8f);
            Luz(2.8f, G(5)); Luz(-3.2f, G(10));
            Veta(0, 0, G(17.4f), -.2f, G(19.4f), .1f, G(21.6f), 0, G(23.6f));
        }

        static void RioDeTroncos()
        {
            Grupo("8 Río de troncos");
            Control(0, 0, 131.3f + A);
            Sitio(Lugar.Rio, new Vector3(0, 2, 160 + A), new Vector3(20, 9, 62));
            float[] rapidez = { 0.9f, 1.9f, 1f }; // muy distintas: así el siguiente tronco llega pronto
            for (int c = 0; c < 3; c++)
                for (int i = 0; i < 4; i++) TroncoRio(-13 + i * 8.5f + c * 3.1f, 135.35f + A + c * 3.15f, rapidez[c]);
            Zona(TipoZona.Agua, new Vector3(0, -2.2f, 138.5f + A), new Vector3(14, 1.6f, 9));
            Luz(0, 138.5f + A, .1f);
            Embarcadero(0, 133.4f + A); Embarcadero(0, 143.5f + A);
            // Restos de un puente: los troncos se cuelan por debajo y la hiedra te frena antes de tocar la piedra.
            foreach (int l in new[] { -1, 1 })
            {
                Pilar(l * 5.55f, 138.5f + A, 10.4f);
                for (int i = 0; i < 13; i++) Bosque.Frondosa(new Vector3(l * (4.75f + .18f * (i % 3)), .55f + .22f * (i % 2), 133.6f + A + i * .82f), .52f, true);
                Empuja(new Vector3(l * 4.1f, .9f, 138.5f + A), new Vector3(1.1f, 2, 9), Vector3.left * (l * 2.7f));
            }
            var runas = new Reactivo[3];
            for (int i = 0; i < 3; i++) runas[i] = Runa(i == 1 ? -.9f : .9f, i == 2 ? .02f : -.42f, 136.92f + A + i * 3.15f);
            CrearPuerta("Reja del embarcadero", .2f, 152 + A, 7.8f, 1.4f, runas);
        }

        static void PaseoEnBalsa()
        {
            Grupo("9 Balsa a oscuras");
            Control(0, 0, 147 + A);
            Veta(0, 0, 145.4f + A, .3f, 147.4f + A, -.1f, 149.4f + A, .2f, 151 + A);
            Embarcadero(.2f, 153.4f + A); Embarcadero(.3f, 191.4f + A);
            Balsa();
            Zona(TipoZona.Agua, new Vector3(1.5f, -2.2f, 172.4f + A), new Vector3(21, 1.6f, 37));
            Zona noche = Zona(TipoZona.Cueva, new Vector3(0, 2, 174.5f + A), new Vector3(16, 8, 26));
            noche.oscuridad = .93f; noche.alcance = 8.5f;
            // Primero una rama que aparta y un tronco quieto que se salta. Después, lo mismo pero girando: uno lento y otro rápido.
            Rama(6.5f, -1, .25f);
            TroncoBajo(11.5f);
            PaloQueGira(19.5f, -1, 7, 0); PaloQueGira(28.5f, 1, 5, .4f);
            foreach (var (d, lado) in new[] { (6.5f, 1.5f), (15f, -1.4f), (24.2f, 0f), (33f, -1f) }) { Vector3 l = EnRio(d, lado); Luz(l.x, l.z); }
            var g = Vacio("Algo enorme", Vector3.zero);
            var cuerpo = g.AddComponent<Leviatan>();
            for (int i = 0; i < 3; i++) Bosque.Objeto("Lomo", g.transform, cuadro, mSombra, new Vector3(0, i * .004f, 1.6f - i * 1.7f)).transform.localScale = new Vector3(4.4f - i * .8f, 1, 6.5f);
            cuerpo.cola = Bosque.Objeto("Cola", g.transform, cuadro, mSombra, new Vector3(0, .01f, -4)).transform;
            cuerpo.cola.localScale = new Vector3(3.4f, 1, 3);
            foreach (int l in new[] { -1, 1 }) Bosque.Objeto("Ojo", g.transform, cuadro, mAzulBrillo, new Vector3(l * .7f, .03f, 3.1f)).transform.localScale = Vector3.one * .75f;
            var paso = new List<Vector3>();
            for (float d = 25; d >= -9; d -= 1.5f) { Vector3 q = d >= 0 ? EnRio(d, 0) : new Vector3(.3f - d * 1.1f, 0, 156.4f + A + d * .35f); q.y = -.5f; paso.Add(q); }
            cuerpo.camino = paso.ToArray();
            cuerpo.despierta = 157.6f + A;
            Pez(EnRio(4, 2.9f), new Vector3(-2.6f, 1.6f, 1.2f)); Pez(new Vector3(-3, -.6f, 137 + A), new Vector3(2.6f, 1.6f, .3f));
        }

        /// El corazón del zarzal: todo lo aprendido, contra la planta que tiene dormido al bosque.
        static void Zarzal()
        {
            Grupo("10 El corazón del zarzal");
            Vector3 centro = new Vector3(0, 2, P(23)), tam = new Vector3(15, 9, 46);
            Sitio(Lugar.Zarzal, centro, tam);
            Zona(TipoZona.Tension, centro, tam);
            Zona penumbra = Zona(TipoZona.Cueva, centro, tam); penumbra.oscuridad = .3f; penumbra.alcance = 11;
            Control(.1f, 0, P(1.5f)); Control(1.9f, 0, P(27.2f));

            Pendulo(-.9f, P(5.8f), 2.9f, 8, 0, 1); Pendulo(-1.2f, P(10), 2.6f, 6, .5f, 1);
            Luz(-2, P(8)); Luz(-2, P(14.6f));
            foreach (float x in new[] { -2.2f, .5f, 3.2f }) Espinos(x, P(18), 0);
            foreach (float x in new[] { -1.4f, 1.3f, 4 }) Espinos(x, P(22), .5f);
            Luz(1.9f, P(26));
            RaizQueGira(.1f, P(33.2f));
            // El final se parte en dos: por la izquierda se llega antes, pero el tercer capullo está a la derecha, entre espinos.
            Espinos(3.4f, P(37.2f), 0); Pendulo(3.6f, P(40.2f), .95f, 4, 0, .62f); // detrás, un rincón tranquilo con el capullo
            Luz(3.5f, P(39.6f)); Luz(3.3f, P(43)); Luz(-4, P(41));
            Veta(0, -2, P(12.6f), -1.8f, P(14.4f), -1.2f, P(16)); Veta(0, 1.6f, P(24.4f), 2.1f, P(26.4f), 1.8f, P(28.6f));

            Vector2 i = Trazado1.Isla;
            for (int k = -2; k <= 2; k++) Bosque.Frondosa(new Vector3(i.x + (k % 2) * .2f, .5f, i.y + k * 1.15f), 1.05f - .12f * Mathf.Abs(k), false);

            // El corazón cierra la salida. Bebe de tres capullos: tu luz tiene que despertarlos todos, y cada uno está detrás de un peligro.
            Vector3 fp = new Vector3(.2f, 0, P(46.8f));
            Reactivo flor = Despierta(TipoReactivo.Flor, "El corazón del zarzal", fp, 1.3f);
            flor.dormido = Flor("Cerrada", flor.transform, 74, 1.7f); flor.despierto = Flor("Abierta", flor.transform, 14, 2.3f);
            Bosque.Objeto("Resplandor", flor.dormido.transform, cuadro, mBrillo, Vector3.up * .5f).transform.localScale = Vector3.one * 4.2f;
            Bosque.Objeto("Resplandor", flor.despierto.transform, cuadro, mBrillo, Vector3.up * .5f).transform.localScale = Vector3.one * 9;
            Bosque.Tapar(fp.x, fp.z, 2.4f, .5f);
            var sitios = new[] { new Vector3(3.1f, 0, P(29.4f)), new Vector3(-3.7f, 0, P(36.4f)), new Vector3(4.3f, 0, P(43.4f)) }; flor.llaves = new Reactivo[3];
            for (int k = 0; k < 3; k++)
            {
                Reactivo c = Despierta(TipoReactivo.Capullo, "Capullo", sitios[k], .75f); flor.llaves[k] = c;
                c.dormido = Flor("Cerrada", c.transform, 74, .85f); c.despierto = Flor("Abierta", c.transform, 14, 1.15f);
                Bosque.Objeto("Resplandor", c.dormido.transform, cuadro, mAzulBrillo, Vector3.up * .4f).transform.localScale = Vector3.one * 3;
                Bosque.Objeto("Resplandor", c.despierto.transform, cuadro, mBrillo, Vector3.up * .4f).transform.localScale = Vector3.one * 5;
                Bosque.Tapar(sitios[k].x, sitios[k].z, 1.4f, .5f);
                c.hilos = new[] { RaizDeLuz(c.transform, sitios[k], fp, k) };
            }
            // La maraña que cierra el paso, de orilla a orilla. Se retira para siempre.
            GameObject muro = Vacio("Zarza que cierra", new Vector3(.2f, 0, P(47.8f))); Mesh mata = Nuevos.Activo ? Nuevos.Malla("zarza") : Marana("MaranaSalida", 13, 1.3f, 1, 21);
            for (int k = 0; k < 14; k++) { Transform t = Bosque.Objeto("Tallos", muro.transform, mata, Nuevos.Activo ? Nuevos.duro : mColor, new Vector3(-4.6f + k % 7 * 1.55f + k / 7 * .7f, 0, (k / 7 - .5f) * 1.2f)).transform; t.localRotation = Quaternion.Euler(0, k * 67, 0); t.localScale = Vector3.one * (1.15f + .3f * Hs(k, 6)); }
            var tope = muro.AddComponent<BoxCollider>(); tope.size = new Vector3(11, 5, 1.1f); tope.center = Vector3.up * 2;
            Zona pincha = Zona(TipoZona.Peligro, muro.transform.position + new Vector3(0, .8f, -.35f), new Vector3(11, 3, 1.5f)); pincha.transform.SetParent(muro.transform);
            flor.cierra = muro.transform;
        }

        /// Raíz oscura entre dos puntos, y encima la luz que la recorre (nace en "a": estirarla es hacerla correr).
        static Transform RaizDeLuz(Transform padre, Vector3 a, Vector3 b, int n)
        {
            Vector3 d = b - a; float largo = d.magnitude; const int N = 18; var ps = new Vector3[N + 1];
            for (int i = 0; i <= N; i++) { float t = i / (float)N; ps[i] = new Vector3(Mathf.Sin(t * 9 + n * 2) * .28f * Mathf.Sin(t * Mathf.PI), .05f, largo * t); }
            var m = new Malla(); m.Tubo(ps, .17f, .13f, 7, Lin("5E3350"), false, .3f);
            for (int i = 1; i < N; i++) Bosque.Pua(m, ps[i] + Vector3.up * .08f, new Vector3(i % 2 * 2 - 1, .8f, .2f).normalized, .2f, .05f, Lin("D9C4A0"));
            GameObject raiz = Bosque.Objeto("Raíz del corazón", grupo, m.Guardar("RaizCorazon" + n), mColor, a); raiz.transform.rotation = Quaternion.LookRotation(d);
            m = new Malla();
            for (int capa = 0; capa < 2; capa++)
                for (int i = 0; i <= N; i++)
                {
                    Color c = Por(Color.white, capa == 0 ? 1 : .4f); c.a = 1; float w = capa == 0 ? .2f : .8f; Vector3 p = ps[i] + Vector3.up * .22f;
                    m.V(p + Vector3.left * w, Vector3.up, c, new Vector2(.001f, .5f)); m.V(p + Vector3.right * w, Vector3.up, c, new Vector2(1, .5f));
                    if (i > 0) { int v = m.v.Count - 4; m.Tri(v, v + 1, v + 3, Vector3.up); m.Tri(v, v + 3, v + 2, Vector3.up); }
                }
            Transform h = Bosque.Objeto("Luz de la raíz", padre, m.Guardar("HiloCorazon" + n), mVetaOro).transform; h.position = a; h.rotation = Quaternion.LookRotation(d);
            return h;
        }

        static Transform Meta()
        {
            Grupo("11 Meta");
            float z = 200.2f + B;
            Sitio(Lugar.Santuario, new Vector3(0, 2, 202.5f + B), new Vector3(15, 9, 18));
            Veta(0, .1f, 194 + B, -.2f, 196 + B, 0, 197.8f + B);
            // El mosaico es un tocón dormido: al terminar crece contigo encima y atraviesa las copas. Ahí mismo empieza el nivel 2.
            Transform meta = grupo; grupo = Vacio("Tocón que crece", new Vector3(0, .02f, z)).transform; Transform tronco = grupo;
            GameObject tocon = Tocon(0, 0, 0, 3.3f, false); Object.DestroyImmediate(tocon.GetComponent<MeshCollider>()); Object.DestroyImmediate(tocon.GetComponent<Superficie>()); tocon.transform.localScale = new Vector3(1, 2.9f, 1);
            GameObject dibujo = Mosaico(0, 0, .02f); dibujo.transform.SetParent(tronco, false); tocon.transform.SetParent(tronco, false); grupo = meta;
            // Los árboles del claro crecen con el tocón: copas a varias alturas, siempre fuera del hueco por el que subís tú y la cámara.
            for (int f = 0; f < 5; f++)
                for (int i = 0; i < 10; i++)
                {
                    float a = (i + f * .5f) * .628f, r = 5.6f + 1.6f * Hs(i, f + 20), px = Mathf.Cos(a) * r, pz = Mathf.Sin(a) * r * 1.15f;
                    if (pz < -3 && Mathf.Abs(px) < 3.4f) continue;
                    var copa = new Vector3(px, 3.5f + f * 3.2f + 1.6f * Hs(f, i), pz); Bosque.Frondosa(copa, 1.4f + .4f * Hs(i, f + 3), false, Bosque.Brote(copa));
                }
            for (float pz = -20; pz <= 24; pz += 2.5f)
                for (float px = -11.2f; px <= 11.3f; px += 2.5f)
                {
                    float qx = px + 1.3f * (Hs(px, pz) - .5f), qz = pz + 1.3f * (Hs(pz, px) - .5f);
                    if (qx * qx + qz * qz < 28 || qz < 0 && qz > -10 && Mathf.Abs(qx) < 3.6f) continue;
                    var mata = new Vector3(Mathf.Round(qx / 5) * 5, 19, Mathf.Round(qz / 5) * 5); // de cuatro en cuatro: menos piezas que dibujar
                    Bosque.Frondosa(new Vector3(qx, 18.6f + 1.8f * Hs(qx, qz), qz), 1.9f + .4f * Hs(qz, qx), false, Bosque.Brote(mata));
                }
            tapaHojas.position = new Vector3(0, 0, z);
            var crece = tronco.gameObject.AddComponent<Crecer>(); crece.tronco = tronco; crece.hojas = tapaHojas; Object.FindAnyObjectByType<Juego>().crecer = crece;
            Zona(TipoZona.Meta, new Vector3(0, 1, z), new Vector3(2.4f, 3, 2.4f));
            for (int i = 0; i < 5; i++) { float a = (i * 45) * Mathf.Deg2Rad; Bosque.Monolito(Mathf.Cos(a) * 6, z + Mathf.Sin(a) * 6, 1.25f); }
            // Donde se posa la luz: enciende el mosaico entero
            Transform luz = Vacio("Luz del mosaico", new Vector3(0, .9f, z)).transform;
            Forma(PrimitiveType.Sphere, "Luz", luz.position, Vector3.one * .7f, mLuz).transform.SetParent(luz);
            Bosque.Objeto("Resplandor", luz, cuadro, mBrillo).transform.localScale = Vector3.one * 11;
            luz.gameObject.SetActive(false);
            Ciervo c = CrearCiervo(new Vector3(3.6f, 0, z + 7.4f), 200, 1); c.cojera = .8f;
            Object.FindAnyObjectByType<Juego>().ciervoFinal = Guion(PapelCiervo.Final, c, 0, 5.5f, new Vector3(2.2f, 0, z + 4.4f), new Vector3(3.5f, 0, z + 9), new Vector3(1, .3f, z + 18));
            return luz;
        }

        static void Pajaros()
        {
            Grupo("Pájaros");
            string[] colores = { "3F78C8", "E0823A", "D8C24A" };
            var suelo = new[] { new Vector2(-1.5f, 24.6f), new Vector2(-.7f, 25.3f), new Vector2(1.5f, 59.8f), new Vector2(2.3f, 60.5f), new Vector2(1.4f, 61.1f), new Vector2(-2, 86), new Vector2(-1.2f, 86.8f), new Vector2(1.8f, 145 + A), new Vector2(2.6f, 145.8f + A), new Vector2(-2.6f, 203 + B), new Vector2(-1.9f, 203.8f + B), new Vector2(2.8f, 203 + B) };
            for (int i = 0; i < suelo.Length; i++) Pajaro(new Vector3(suelo[i].x, .02f, suelo[i].y), true, .62f, Lin(colores[i % 3]), i * 77);
            for (int i = 0; i < 3; i++) Pajaro(new Vector3(20, 6, i * 5), false, 1.1f, Lin(colores[i]), 0);
        }

        // ---------- Piezas ----------

        static void Grupo(string nombre) => grupo = new GameObject(nombre).transform;

        static GameObject Vacio(string nombre, Vector3 p)
        {
            var g = new GameObject(nombre);
            g.transform.SetParent(grupo);
            g.transform.position = p;
            return g;
        }

        static GameObject Forma(PrimitiveType tipo, string nombre, Vector3 pos, Vector3 escala, Material m)
        {
            GameObject g = GameObject.CreatePrimitive(tipo);
            g.name = nombre;
            Object.DestroyImmediate(g.GetComponent<Collider>());
            g.transform.SetParent(grupo);
            g.transform.position = pos;
            g.transform.localScale = escala;
            Bosque.Pintable(g.GetComponent<MeshRenderer>(), m);
            return g;
        }

        static void Piso(float x0, float x1, float z0, float z1, float y)
        {
            var c = Vacio("Piso", new Vector3((x0 + x1) / 2, y - 3, (z0 + z1) / 2)).AddComponent<BoxCollider>();
            c.size = new Vector3(x1 - x0, 6, z1 - z0); // grueso: que nadie se cuele por debajo de una terraza
        }

        static GameObject Choque(string nombre, Mesh m)
        {
            GameObject g = Vacio(nombre, Vector3.zero);
            g.AddComponent<MeshCollider>().sharedMesh = m;
            return g;
        }

        static Zona Zona(TipoZona tipo, Vector3 pos, Vector3 tam)
        {
            GameObject g = Vacio(tipo.ToString(), pos);
            var c = g.AddComponent<BoxCollider>();
            c.isTrigger = true;
            c.size = tam;
            var z = g.AddComponent<Zona>();
            z.tipo = tipo;
            return z;
        }

        /// Crea la zona que descubre una ruta y deja abierto el grupo donde se colocan sus piezas.
        static Zona Revelar(Vector3 pos, Vector3 tam, string nombre, Transform tapa)
        {
            Zona z = Zona(TipoZona.Revelar, pos, tam);
            z.tapa = tapa.gameObject;
            Grupo(nombre);
            z.oculto = grupo.gameObject;
            return z;
        }

        static void Mancha(Transform padre, float ancho, float largo, float y = .04f)
        {
            GameObject g = Bosque.Objeto("Sombra", padre, cuadro, mSombra);
            g.transform.localPosition = Vector3.up * y;
            g.transform.localScale = new Vector3(ancho, 1, largo);
        }

        /// Aquí se guarda, y no se nota: ni marca, ni texto, ni sonido.
        static void Control(float x, float y, float z) =>
            Zona(TipoZona.PuntoDeControl, new Vector3(x, y + 2, z), new Vector3(12, 5, .8f)).destino = new Vector3(x, y + .7f, z);

        static void Empuja(Vector3 pos, Vector3 tam, Vector3 fuerza) => Zona(TipoZona.Corriente, pos, tam).empuje = fuerza;

        static Zona Sitio(Lugar lugar, Vector3 pos, Vector3 tam)
        {
            Zona z = Zona(TipoZona.Lugar, pos, tam);
            z.lugar = lugar;
            return z;
        }

        static void Cartel(float x, float y, float z, string texto, float ancho, string textoMovil, float largo, float espera)
        {
            Zona c = Zona(TipoZona.Cartel, new Vector3(x, y + 2, z), new Vector3(ancho, 5, largo));
            c.espera = espera;
            c.texto = texto;
            c.textoMovil = textoMovil;
        }

        static void Saltador(float x, float y, float z, float altura)
        {
            Zona s = Zona(TipoZona.Saltador, new Vector3(x, y + .65f, z), new Vector3(1.9f, .9f, 1.9f));
            s.altura = altura;
            s.adorno = Vacio("Seta saltadora", new Vector3(x, y, z)).transform;
            Bosque.Objeto("Seta", s.adorno, Bosque.Modelo(M.Seta), Bosque.matSeta, Vector3.up * .25f).transform.localScale = Vector3.one * 1.3f;
            Bosque.Tapar(x, z, 2.2f, .6f);
        }

        static void Regreso(float x, float y, float z, Vector3 destino)
        {
            Zona(TipoZona.Regreso, new Vector3(x, y + .5f, z), Vector3.one).destino = destino;
            Bosque.Objeto("Regreso", grupo, cuadro, mVerdeBrillo, new Vector3(x, y + .1f, z)).transform.localScale = Vector3.one * 3;
        }

        /// Flor de la luz: junta las chispas que traes, se abre y nace la esfera. Es la misma que en el jefe.
        static void Altar(float x, float y, float z)
        {
            Zona a = Zona(TipoZona.EsferaSi, new Vector3(x, y + 1.5f, z), new Vector3(10, 4, 2.2f));
            var m = new Malla();
            m.Prisma(Contorno(1.7f, 1.55f, 18, 4, .1f), -.2f, .03f, .06f, Lin("6E8A3A"), Lin("3E4A24"));
            for (int i = 0; i < 12; i++) { float q = i * .5236f; m.Esfera(new Vector3(Mathf.Cos(q) * 1.68f, .03f, Mathf.Sin(q) * 1.55f), new Vector3(.27f, .17f, .24f) * (.8f + .5f * Hs(i, 4)), Lin(i % 2 == 0 ? "CFC19A" : "9A8E74"), 7, 5); }
            Bosque.Objeto("Cama de la flor", grupo, m.Guardar("CamaFlor"), mColor, new Vector3(x, y, z));
            var flor = Vacio("Flor de la luz", new Vector3(x, y, z)).AddComponent<FlorEsfera>(); FlorDeLuz(flor.transform, out flor.cerrada, out flor.abierta, out flor.luz);
            Bosque.Tapar(x, z, 1.8f, .45f);
            foreach (int l in new[] { -1, 1 }) Bosque.Monolito(x + l * 3.4f, z + .2f, .95f);
            a.adorno = flor.luz;
        }

        /// Setita que brilla: el rastro que lleva a los secretos.
        static void SetaDeLuz(float x, float y, float z, float k, bool verde = false)
        {
            Bosque.Objeto("Seta de luz", grupo, Bosque.Modelo(M.Seta), verde ? mVerdeSeta : mAzul, new Vector3(x, y + k * .7f, z)).transform.localScale = Vector3.one * k;
            Bosque.Objeto("Resplandor", grupo, cuadro, verde ? mVerdeBrillo : mAzulBrillo, new Vector3(x, y + k * 1.5f, z)).transform.localScale = Vector3.one * (k * 8);
        }

        static void Luz(float x, float z, float suelo = 0) => Coger(TipoColeccionable.Luz, x, suelo + .6f, z, mLuz, .3f);

        static void Coger(TipoColeccionable tipo, float x, float y, float z, Material m, float tam)
        {
            GameObject g = Vacio(tipo.ToString(), new Vector3(x, y, z));
            var c = g.AddComponent<SphereCollider>();
            c.isTrigger = true;
            c.radius = .75f;
            GameObject v = tipo == TipoColeccionable.Luz ? Forma(PrimitiveType.Sphere, "Visual", g.transform.position, Vector3.one * tam, m)
                : Bosque.Objeto("Visual", g.transform, mGota, m);
            v.transform.SetParent(g.transform);
            v.transform.localScale = Vector3.one * tam;
            Bosque.Objeto("Resplandor", g.transform, cuadro, tipo == TipoColeccionable.Luz ? mBrillo : mVerdeBrillo).transform.localScale = Vector3.one * (tipo == TipoColeccionable.Luz ? 1.7f : 3.5f);
            var col = g.AddComponent<Coleccionable>();
            col.tipo = tipo;
            col.visual = v.transform;
        }

        static Enemigo CrearEnemigo(TipoEnemigo tipo, Vector3 pos, float radio, Mesh m)
        {
            GameObject g = Vacio(tipo.ToString(), pos);
            var c = g.AddComponent<SphereCollider>();
            c.isTrigger = true;
            c.radius = radio;
            g.AddComponent<Rigidbody>().isKinematic = true;
            var e = g.AddComponent<Enemigo>();
            e.tipo = tipo;
            e.visual = Bosque.Objeto("Visual", g.transform, m, mColor, Vector3.down * pos.y).transform;
            e.visual.rotation = Quaternion.Euler(0, 180, 0);
            return e;
        }

        static void Perseguidor(TipoEnemigo tipo, float x, float z, Rect zona, float velocidad, bool dormida = false)
        {
            Enemigo e = CrearEnemigo(tipo, new Vector3(x, .6f, z), .58f, tipo == TipoEnemigo.Salton ? mRana : mErizo);
            e.zonaMin = zona.min;
            e.zonaMax = zona.max;
            e.velocidad = velocidad;
            e.distanciaAviso = 6;
            if (tipo == TipoEnemigo.Salton) { e.vuelve = 5; e.dormida = dormida; }
            if (dormida) { e.GetComponent<SphereCollider>().radius = .95f; e.visual.GetComponent<MeshFilter>().sharedMesh = mRanaDormida; e.alturaRebote = 4.2f; }
            if (tipo == TipoEnemigo.Espino)
            {
                e.distanciaAviso = 8.5f;
                e.rodando = Bosque.Objeto("Enroscado", e.transform, mErizoBola, mColor).transform;
                e.vida = 2; e.herido = mErizoHerido; e.heridoRodando = mErizoBolaHerido;
                if (Nuevos.Activo) ErizoNuevo(e);
                Coger(TipoColeccionable.Luz, x, .6f, z, mLuz, .3f); Transform luz = grupo.GetChild(grupo.childCount - 1); luz.name = "Luz del erizo"; luz.SetParent(e.transform, true); luz.gameObject.SetActive(false); e.premio = luz;
            }
            Mancha(e.transform, 1.9f, 1.9f, -.55f);
        }

        /// Cambia el erizo por el de Blender, con esqueleto. Las reglas del combate no se tocan.
        static void ErizoNuevo(Enemigo e)
        {
            GameObject g = e.visual.gameObject; Object.DestroyImmediate(g.GetComponent<MeshRenderer>()); Object.DestroyImmediate(g.GetComponent<MeshFilter>());
            var mueve = g.AddComponent<ErizoMueve>(); mueve.enemigo = e; mueve.huesos = Nuevos.Piel(g, g.transform, "erizo", Nuevos.erizo);
            e.herido = Nuevos.Malla("erizo_herido"); e.heridoRodando = Nuevos.Malla("erizo_bola_herido");
            e.rodando.GetComponent<MeshFilter>().sharedMesh = Nuevos.Malla("erizo_bola"); e.rodando.GetComponent<MeshRenderer>().sharedMaterial = Nuevos.erizo;
        }

        static void Bicho(float x, float z, float radio, float y = 0)
        {
            Enemigo e = CrearEnemigo(TipoEnemigo.Bicho, new Vector3(x, .3f, z), .5f, mMariquita);
            e.transform.position += Vector3.up * y;
            e.zonaMin = new Vector2(x - radio, z - radio);
            e.zonaMax = new Vector2(x + radio, z + radio);
            e.velocidad = .7f;
            e.alturaRebote = 1.6f;
            Mancha(e.transform, 1.1f, 1.1f, -.26f);
        }

        static void Pajaro(Vector3 p, bool posado, float tam, Color color, float giro)
        {
            GameObject g = Vacio(posado ? "Pájaro posado" : "Pájaro que cruza", p);
            g.transform.localScale = Vector3.one * tam;
            g.transform.rotation = Quaternion.Euler(0, giro, 0);
            string n = ColorUtility.ToHtmlStringRGB(color);
            var m = new Malla(); PintaPajaro(m, color); var ala = new Malla(); PintaAla(ala, color);
            Bosque.Objeto("Cuerpo", g.transform, m.Guardar("Pajaro_" + n), mColor);
            Mesh a = ala.Guardar("Ala_" + n);
            var c = g.AddComponent<Pajaro>();
            c.posado = posado;
            c.alaDerecha = Bosque.Objeto("Ala derecha", g.transform, a, mColor, new Vector3(.08f, .3f, .05f)).transform;
            c.alaIzquierda = Bosque.Objeto("Ala izquierda", g.transform, a, mColor, new Vector3(-.08f, .3f, .05f)).transform;
            c.alaIzquierda.localScale = new Vector3(-1, 1, 1);
            Mancha(g.transform, 1.3f, 1.3f);
            c.sombra = g.transform.Find("Sombra");
        }

        static void Loseta(float x, float z)
        {
            GameObject g = Losa("Loseta que se hunde", x, 3, z, 1.2f, .45f, Lin("C9A66B"));
            g.AddComponent<LosetaFragil>();
        }

        static void Piedra(float x, float y, float z, float r, float grueso) => Losa("Piedra", x, y, z, r, grueso, Lin("B4AB8C"));

        static GameObject Losa(string nombre, float x, float y, float z, float r, float grueso, Color c)
        {
            var m = new Malla();
            m.Prisma(Contorno(r, r, 9, x + z, .1f), -grueso, 0, .1f, Mez(c, .2f), Por(c, .55f));
            Mesh me = m.Pintar((p, n, k) => Por(k, .85f + .3f * Fb(p.x * 2 + x, p.z * 2 + z))).Guardar($"Losa_{x:0.0}_{z:0.0}".Replace(',', '.'));
            GameObject g = Bosque.Objeto(nombre, grupo, me, mColor, new Vector3(x, y, z));
            var col = g.AddComponent<MeshCollider>();
            col.sharedMesh = me;
            col.convex = true;
            g.AddComponent<Superficie>().suelo = Suelo.Piedra;
            return g;
        }

        static Color Mez(Color c, float k) => Color.Lerp(c, Lin("7F9A44"), k);

        /// Muro de bloques antiguos que sostiene un escalón.
        static void Escalon(float z, float abajo, float arriba, float x0, float x1)
        {
            if (Nuevos.Activo)
            {
                Bosque.Objeto("Muro del escalón", grupo, Nuevos.Muro($"Escalon_{z:0}", x0, x1, arriba + .04f, arriba - abajo + .25f, .8f, z + .33f, .32f), Nuevos.duro);
                for (float x = x0; x < x1; x += .9f) Bosque.Tapar(x, z - .5f, 1.1f, .4f);
                return;
            }
            // Varias hiladas; cada una sobresale un poco más que la de arriba, para que la pared se vea desde la cámara.
            var m = new Malla(); int i = 0, filas = arriba - abajo > 1 ? 4 : 2; float alto = (arriba - abajo) / filas;
            for (int f = 0; f < filas; f++)
                for (float x = x0 - (f % 2) * .4f; x < x1; i++)
                {
                    float w = .8f + .6f * Hs(i, z), tope = arriba - f * alto + (f == 0 ? .04f : 0) - .04f * Hs(i, z + 3), sale = -.1f - f * (filas > 2 ? .2f : .26f) - .05f * Hs(i, z + 5); int k = m.v.Count;
                    Color c = Por(Mez(Lin("CDBF9C"), .5f * Hs(i, 8 + z)), (f == 0 ? 1.05f : .62f - .1f * f) * (.88f + .2f * Hs(i, 2)));
                    m.Prisma(new[] { new Vector2(-w / 2 + .03f, -.05f), new Vector2(w / 2 - .03f, 0), new Vector2(w / 2 - .02f, .75f), new Vector2(-w / 2 + .02f, .7f) }, tope - alto - .3f, tope, .06f, c, Por(c, .42f));
                    m.Mover(new Vector3(x + w / 2, 0, z + sale), Quaternion.identity, Vector3.one, k);
                    x += w;
                }
            Bosque.Objeto("Muro del escalón", grupo, m.Guardar($"Escalon_{z:0}"), mColor);
            for (float x = x0; x < x1; x += .9f) Bosque.Tapar(x, z - .5f, 1.1f, .4f);
        }

        /// Bordillo donde se baja de una terraza: avisa de que ahí acaba el suelo.
        static void Canto(float z, float y, float x0, float x1)
        {
            if (Nuevos.Activo)
            {
                Bosque.Objeto("Bordillo", grupo, Nuevos.Muro($"Canto_{z:0}", x0, x1, y + .03f, 1.45f, .62f, z - .19f, 0), Nuevos.duro);
                for (float x = x0; x < x1; x += .9f) Bosque.Tapar(x, z + .9f, 1.3f, .5f);
                return;
            }
            var m = new Malla(); int i = 0;
            for (float x = x0; x < x1; i++)
            {
                float w = .7f + .5f * Hs(i, z); int k = m.v.Count; Color c = Por(Mez(Lin("CDBF9C"), .5f * Hs(i, 8 + z)), .85f + .2f * Hs(i, 2));
                m.Prisma(new[] { new Vector2(-w / 2 + .03f, -.5f), new Vector2(w / 2 - .03f, -.45f), new Vector2(w / 2 - .02f, .12f), new Vector2(-w / 2 + .02f, .1f) }, -.5f, y + .02f, .05f, c, Por(c, .5f));
                m.Mover(new Vector3(x + w / 2, 0, z), Quaternion.identity, Vector3.one, k);
                x += w;
            }
            Bosque.Objeto("Bordillo", grupo, m.Guardar($"Canto_{z:0}"), mColor);
            for (float x = x0; x < x1; x += .9f) Bosque.Tapar(x, z + .9f, 1.3f, .5f);
        }

        static Mesh MallaTronco(string nombre, float largo, float radio)
        {
            var m = new Malla(); var ps = new Vector3[8];
            for (int i = 0; i < 8; i++) ps[i] = new Vector3(Mathf.Lerp(-largo / 2, largo / 2, i / 7f), 0, 0);
            m.Tubo(ps, radio, radio * .93f, 10, Lin("7A5638"), false, .16f);
            m.Pintar((p, n, c) => Por(Color.Lerp(c, Lin("8A9A48"), Ss(.55f, .95f, n.y * .8f + (Fb(p.x * 1.3f + 9, p.z * 2 + 9) - .5f) * 1.3f)), .65f + .7f * Fb(p.x * .9f + 5, Mathf.Atan2(p.z, p.y) * 3 + 9)));
            for (int e = -1; e <= 1; e += 2)
                for (int a = 0; a < 3; a++)
                {
                    float r = radio * (.96f - a * .3f), x = e * (largo / 2 + .01f + a * .012f); var b = new Vector3[10];
                    for (int i = 0; i < 10; i++) { float g = i * .6283f; b[i] = new Vector3(x, Mathf.Cos(g) * r, Mathf.Sin(g) * r); }
                    m.Cara(Lin(a % 2 == 0 ? "E0BC84" : "BE9058"), Vector3.right * e, b);
                }
            return m.Guardar(nombre);
        }

        static void TroncoCaido(float x, float z, float largo, float giro, float radio = .42f)
        {
            GameObject g = Bosque.Objeto("Tronco caído", grupo, Nuevos.Activo ? Nuevos.Estirar("tronco_caido", $"TroncoCaido_{z:0}", new Vector3(largo / 4.5f, radio / .4f, radio / .4f)) : MallaTronco($"TroncoCaido_{z:0}", largo, radio), Nuevos.Activo ? Nuevos.duro : mColor, new Vector3(x, .28f, z));
            g.transform.rotation = Quaternion.Euler(0, giro, 0);
            var c = g.AddComponent<CapsuleCollider>();
            c.direction = 0;
            c.height = largo + .5f;
            c.radius = radio - .02f;
            g.AddComponent<Superficie>().suelo = Suelo.Madera;
            for (float d = -largo / 2; d <= largo / 2; d += .6f) Bosque.Tapar(x + d * Mathf.Cos(giro * Mathf.Deg2Rad), z - d * Mathf.Sin(giro * Mathf.Deg2Rad), 1.1f, .4f);
        }

        static Tronco Flotante(GameObject g, Vector3 tam, Vector3 centro)
        {
            var rb = g.AddComponent<Rigidbody>();
            rb.isKinematic = true;
            rb.interpolation = RigidbodyInterpolation.Interpolate;
            var c = g.AddComponent<BoxCollider>();
            c.size = tam;
            c.center = centro;
            g.AddComponent<Superficie>().suelo = Suelo.Madera;
            return g.AddComponent<Tronco>();
        }

        static void TroncoRio(float x, float z, float velocidad)
        {
            GameObject g = Bosque.Objeto("Tronco del río", grupo, Nuevos.Activo ? Nuevos.Estirar("tronco_caido", "TroncoRio", new Vector3(6.4f / 4.5f, 2.5f, 2.5f), default, Quaternion.Euler(180, 0, 0)) : MallaTronco("TroncoRio", 6.4f, 1.05f), Nuevos.Activo ? Nuevos.duro : mColor, new Vector3(x, -1.03f, z));
            Tronco t = Flotante(g, new Vector3(6.4f, .8f, 1.95f), new Vector3(0, .63f, 0));
            t.velocidad = velocidad;
            t.limite = 17;
            Bosque.Objeto("Espuma", g.transform, cuadro, mBrillo, new Vector3(-3.6f, .55f, 0)).transform.localScale = new Vector3(2.4f, 1, 2.1f);
        }

        /// Punto del río a s metros del embarcadero y a "lado" metros del centro (derecha positivo).
        static Vector3 EnRio(float s, float lado)
        {
            List<Vector2> b = Trazado1.Balsa; int i = 1;
            for (; i < b.Count - 1 && s > (b[i] - b[i - 1]).magnitude; i++) s -= (b[i] - b[i - 1]).magnitude;
            Vector2 d = (b[i] - b[i - 1]).normalized, p = b[i - 1] + d * s + new Vector2(d.y, -d.x) * lado;
            return new Vector3(p.x, -.4f, p.y);
        }

        /// Hacia dónde corre el río en ese punto.
        static Quaternion Rumbo(float s) { Vector3 d = EnRio(s + .8f, 0) - EnRio(Mathf.Max(0, s - .8f), 0); d.y = 0; return Quaternion.LookRotation(d); }

        static void Dura(GameObject g, float largo, float radio, float centro = 0)
        {
            var c = g.AddComponent<CapsuleCollider>();
            c.direction = 0; c.height = largo; c.radius = radio; c.center = Vector3.right * centro;
            c.sharedMaterial = AssetDatabase.LoadAssetAtPath<PhysicsMaterial>(Carpeta + "/Materiales/SinRoce.physicMaterial");
        }

        static Mesh MallaRama(string nombre, float largo, float grueso)
        {
            var m = new Malla(); var ps = new Vector3[7];
            for (int i = 0; i < 7; i++) ps[i] = new Vector3(largo * i / 6f, (Hs(i, largo) - .5f) * .16f, (Hs(i, largo + 3) - .5f) * .3f * Mathf.Min(1, i));
            m.Tubo(ps, grueso, grueso * .55f, 8, Lin("5A4028"), true, .3f);
            for (int i = 2; i < 6; i++) { float l = i % 2 == 0 ? 1 : -1; m.Tubo(new[] { ps[i], ps[i] + new Vector3(.35f, .12f, .4f * l), ps[i] + new Vector3(.5f, .1f, .85f * l) }, grueso * .4f, .03f, 5, Lin("5A4028")); }
            return m.Pintar((p, n, c) => Por(Color.Lerp(c, Lin("7F9A44"), Ss(.5f, .95f, n.y + (Fb(p.x * 2, p.z * 2 + 5) - .5f))), .75f + .5f * Fb(p.x * 3, p.z * 4 + 9))).Guardar(nombre);
        }

        /// Rama que cuelga desde una orilla (lado -1 izquierda, 1 derecha) y llega hasta "punta" metros del centro.
        static void Rama(float s, int lado, float punta)
        {
            float largo = 5.6f + lado * -punta; Quaternion q = Rumbo(s) * Quaternion.Euler(0, lado > 0 ? 180 : 0, 0);
            GameObject g = Bosque.Objeto("Rama que barre la balsa", grupo, MallaRama($"Rama_{s:0}", largo, .34f), mColor, EnRio(s, lado * 5.6f) + Vector3.up * .95f);
            g.transform.rotation = q;
            Dura(g, largo, .34f, largo / 2);
            for (int i = 0; i < 4; i++) Bosque.Frondosa(g.transform.position + q * new Vector3(largo * (.08f + .2f * i), .3f, (i % 2 - .5f) * .5f), .8f - .1f * i, false);
            Vector3 b = g.transform.position + q * new Vector3(largo - .1f, .1f, 0); SetaDeLuz(b.x, b.y, b.z, .16f); // la punta brilla: por ahí se pasa
        }

        static void TroncoBajo(float s)
        {
            GameObject g = Bosque.Objeto("Tronco bajo: hay que saltarlo", grupo, MallaTronco("TroncoBajo", 9, .22f), mColor, EnRio(s, 0) + Vector3.up * .58f);
            g.transform.rotation = Rumbo(s);
            Dura(g, 9, .2f);
            foreach (float x in new[] { -2.2f, 0, 2.2f }) { Vector3 b = EnRio(s, x) + Vector3.up * .8f; SetaDeLuz(b.x, b.y, b.z, .12f, true); }
        }

        /// Tronco con espinas clavado en un tocón de la orilla: da vueltas y barre toda la balsa. Se salta cuando pasa.
        static void PaloQueGira(float s, int lado, float pulsos, float desfase)
        {
            Vector3 centro = EnRio(s, lado * 3.5f); centro.y = .42f; const float Largo = 5.7f;
            var m = new Malla(); Color corteza = Lin("6B4A30");
            m.Tubo(new[] { new Vector3(0, -2.4f, 0), new Vector3(0, -.6f, 0), new Vector3(0, .3f, 0) }, 1.05f, .72f, 12, corteza, false, .3f);
            for (int a = 0; a < 3; a++) m.Prisma(Contorno(.7f - a * .2f, .7f - a * .2f, 12, 3, .06f), -.2f, .32f + a * .012f, .03f, Lin(a % 2 == 0 ? "D8AC70" : "A87C48"), corteza);
            Bosque.Objeto("Tocón del río", grupo, Nuevos.Activo ? Nuevos.Estirar("tocon", "ToconRio", new Vector3(.9f, 1.18f, .9f), Vector3.down * 2.38f) : m.Guardar("ToconRio"), Nuevos.Activo ? Nuevos.duro : mColor, centro);
            GameObject g = Vacio("Tronco con espinas que gira", centro);
            m = new Malla(); var ps = new Vector3[9];
            for (int i = 0; i < 9; i++) ps[i] = new Vector3(-.9f + i * (Largo + .9f) / 8, .05f * Mathf.Sin(i * 1.3f), .07f * Mathf.Sin(i * .9f));
            m.Tubo(ps, .34f, .25f, 10, Lin("7A5236"), true, .2f);
            for (int i = 0; i < 44; i++) { float x = .9f + i * (Largo - 1) / 43, t = i * 2.4f; var d = new Vector3(0, Mathf.Cos(t), Mathf.Sin(t)); Bosque.Pua(m, new Vector3(x, 0, 0) + d * .26f, d, .4f, .085f, Lin("F4E6BC")); }
            m.Tubo(new[] { new Vector3(.5f, .3f, .1f), new Vector3(1.4f, .33f, -.2f), new Vector3(2.4f, .3f, .22f), new Vector3(3.6f, .32f, -.15f), new Vector3(Largo, .22f, 0) }, .08f, .04f, 5, Lin("8E4468"), false, .1f);
            Transform v = Bosque.Objeto("Tronco", g.transform, m.Guardar("PaloQueGira"), mColor).transform;
            // Brilla de punta a punta: en la oscuridad se ve venir.
            foreach (float x in new[] { 1.6f, 3, 4.4f, 5.7f }) { Bosque.Objeto("Seta de luz", v, Bosque.Modelo(M.Seta), mNaranja, new Vector3(x, .36f, 0)).transform.localScale = Vector3.one * .13f; Bosque.Objeto("Brillo", v, cuadro, mNaranjaBrillo, new Vector3(x, .4f, 0)).transform.localScale = Vector3.one * (x > 5 ? 2.2f : 1.5f); }
            GameObject sombra = Bosque.Objeto("Sombra", g.transform, cuadro, mSombra, new Vector3(Largo / 2, -.42f, 0)); sombra.transform.localScale = new Vector3(Largo + 1, 1, 1.5f);
            var tr = g.AddComponent<Trampa>(); tr.tipo = TipoTrampa.Giro; tr.unBrazo = true; tr.fuerza = 3; tr.pulsos = pulsos; tr.desfase = desfase; tr.medio = Largo; tr.radio = .32f; tr.visual = v;
        }

        // ---------- Lo que responde a la luz ----------

        static Reactivo Despierta(TipoReactivo tipo, string nombre, Vector3 p, float radio)
        {
            GameObject g = Vacio(nombre, p);
            var c = g.AddComponent<SphereCollider>();
            c.isTrigger = true; c.radius = radio; c.center = Vector3.up * .6f;
            var r = g.AddComponent<Reactivo>();
            r.tipo = tipo;
            return r;
        }

        static Reactivo Runa(float x, float y, float z)
        {
            Reactivo r = Despierta(TipoReactivo.Runa, "Runa", new Vector3(x, y, z), 1.2f);
            var m = new Malla();
            m.Prisma(Contorno(.46f, .4f, 7, z, .12f), -1.6f, .3f, .07f, Lin("8E8670"), Lin("4A4436"));
            Bosque.Objeto("Piedra", r.transform, m.Guardar($"RunaPiedra_{z:0}"), mColor);
            GameObject Signo(string nombre, Material mat)
            {
                var s = new Malla();
                for (int i = 0; i < 3; i++) Sector(s, .15f, .25f, i, 4, .34f, Color.white);
                s.Prisma(new[] { new Vector2(-.04f, -.28f), new Vector2(.04f, -.28f), new Vector2(.04f, .12f), new Vector2(-.04f, .12f) }, .2f, .35f, .01f, Color.white, Color.white);
                return Bosque.Objeto(nombre, r.transform, s.Guardar("RunaSigno"), mat);
            }
            r.dormido = Signo("Apagada", mPiedraOscura); r.despierto = Signo("Encendida", mAzul);
            Bosque.Objeto("Resplandor", r.despierto.transform, cuadro, mAzulBrillo, Vector3.up * .5f).transform.localScale = Vector3.one * 3.6f;
            return r;
        }

        static GameObject Flor(string nombre, Transform padre, float cierre, float tam)
        {
            if (Nuevos.Activo) return Bosque.Objeto(nombre, padre, Nuevos.Estirar(cierre > 30 ? "flor_cerrada" : "flor_abierta", "Flor_" + nombre, Vector3.one * tam * .8f), Nuevos.flor);
            var m = new Malla();
            for (int i = 0; i < 7; i++)
            {
                int k = m.v.Count; Color c = Lin("E9E2FF");
                m.Cara(c, Vector3.up, Vector3.zero, new Vector3(.26f, .05f, .5f), new Vector3(0, .12f, 1), new Vector3(-.26f, .05f, .5f));
                m.Mover(Vector3.up * .25f, Quaternion.Euler(-cierre, 0, 0), Vector3.one * tam, k);
                m.Mover(Vector3.zero, Quaternion.Euler(0, i * 51.4f, 0), Vector3.one, k);
            }
            m.Esfera(Vector3.up * .32f, Vector3.one * .2f, Lin("FFCF50"), 8, 5);
            Material doble = Bosque.matTapa; // se ve por las dos caras
            return Bosque.Objeto(nombre, padre, m.Guardar("Flor_" + nombre), doble);
        }

        static void CrearPuerta(string nombre, float x, float z, float ancho, float alto, params Reactivo[] llaves)
        {
            GameObject g = Vacio(nombre, new Vector3(x, 0, z));
            var m = new Malla(); int i = 0;
            for (float a = -ancho / 2; a < ancho / 2 - .1f; i++)
            {
                float w = Mathf.Min(1.05f + .5f * Hs(i, z), ancho / 2 - a); int k = m.v.Count; Color c = Por(Mez(Lin("A9A088"), .35f * Hs(i, 8 + z)), .8f + .25f * Hs(i, 2));
                m.Prisma(new[] { new Vector2(-w / 2 + .03f, -.5f), new Vector2(w / 2 - .03f, -.5f), new Vector2(w / 2 - .03f, .5f), new Vector2(-w / 2 + .03f, .5f) }, -.3f, alto + .12f * Hs(i, z + 3), .1f, c, Por(c, .5f));
                m.Mover(new Vector3(a + w / 2, 0, 0), Quaternion.identity, Vector3.one, k);
                a += w;
            }
            Bosque.Objeto("Losas", g.transform, m.Guardar($"Puerta_{z:0}"), mColor);
            Material ojo = llaves.Length == 1 ? mNaranja : mAzul;
            var ojos = new Transform[llaves.Length]; for (int k = 0; k < llaves.Length; k++) (ojos[k] = Bosque.Objeto("Ojo", g.transform, mGota, ojo, new Vector3((k - (llaves.Length - 1) / 2f) * 1.5f, alto + .1f, 0)).transform).localScale = new Vector3(.5f, .5f, .5f);
            var b = g.AddComponent<BoxCollider>();
            b.size = new Vector3(ancho + 1, 5, 1.05f); b.center = Vector3.up * 2.2f;
            var p = g.AddComponent<Puerta>(); p.ojos = ojos;
            p.llaves = llaves; p.hunde = alto - .03f; // al bajar queda a ras del suelo: se pisa y se sigue viendo
            foreach (int l in new[] { -1, 1 }) Bosque.Monolito(x + l * (ancho / 2 + .1f), z - .2f, 1.35f);
            Bosque.Tapar(x - ancho / 4, z, 2.6f, .35f); Bosque.Tapar(x + ancho / 4, z, 2.6f, .35f);
        }

        /// Resto de puente que cierra el río por un lado.
        static void Pilar(float x, float z, float largo)
        {
            var m = new Malla(); int i = 0;
            for (float a = -largo / 2; a < largo / 2; i++)
            {
                float w = 1.1f + .7f * Hs(i, x); 
                for (int f = 0; f < 2; f++)
                {
                    int k = m.v.Count; float mete = f * .3f; Color c = Por(Mez(Lin("B4AB90"), .5f * Hs(i, x + f)), (f == 0 ? .6f : .95f) * (.85f + .25f * Hs(i, f)));
                    m.Prisma(new[] { new Vector2(-.95f + mete, -w / 2 + .03f), new Vector2(.95f - mete, -w / 2 + .05f), new Vector2(.95f - mete, w / 2 - .03f), new Vector2(-.95f + mete, w / 2 - .02f) }, f == 0 ? -2.4f : .7f, (f == 0 ? .8f : 1.35f) + .35f * Hs(i, x + 5), .1f, c, Por(c, .45f));
                    m.Mover(new Vector3((Hs(i, 9) - .5f) * .12f, 0, a + w / 2), Quaternion.identity, Vector3.one, k);
                }
                a += w;
            }
            Bosque.Objeto("Resto de puente", grupo, m.Guardar(x < 0 ? "PilarIzquierdo" : "PilarDerecho"), mColor, new Vector3(x, 0, z));
        }

        // ---------- El zarzal ----------

        static Trampa Mata(string nombre, float x, float z, float tam)
        {
            GameObject g = Vacio(nombre, new Vector3(x, 0, z));
            var m = new Malla(); Bosque.Zarza(m, 9, 1, 40);
            var t = g.AddComponent<Trampa>();
            t.visual = Vacio("Tallos", g.transform.position).transform; t.visual.SetParent(g.transform);
            Bosque.Objeto("Zarza", t.visual, Nuevos.Activo ? Nuevos.Estirar("zarza", "Mata", Vector3.one * 1.2f) : m.Guardar("Mata"), Nuevos.Activo ? Nuevos.duro : mColor).transform.localScale = Vector3.one * tam;
            return t;
        }

        static Trampa Espinos(float x, float z, float desfase)
        {
            Trampa t = Mata("Espinos que brotan", x, z, 1.15f);
            t.tipo = TipoTrampa.Brote; t.pulsos = 4; t.desfase = desfase; t.radio = 1.08f;
            // La tierra agrietada enseña dónde salen, aunque estén escondidos.
            var m = new Malla(); Color negro = Lin("4A2F1A");
            m.Prisma(Contorno(1.05f, 1, 13, 6, .3f), -.1f, .035f, .12f, negro, negro);
            for (int i = 0; i < 6; i++) { float a = i * 1.05f + Hs(i, 4); Vector3 d = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a)), l = new Vector3(-d.z, 0, d.x) * .1f; m.Cara(negro, Vector3.up, d + l + Vector3.up * .04f, d - l + Vector3.up * .04f, d * (1.6f + .3f * Hs(i, 7)) + Vector3.up * .04f); }
            for (int i = 0; i < 6; i++) Bosque.Pua(m, new Vector3(Mathf.Cos(i * 1.05f) * .5f, .02f, Mathf.Sin(i * 1.05f) * .5f), Vector3.up, .1f, .07f, Lin("8A7550"));
            Bosque.Objeto("Tierra agrietada", t.transform, m.Guardar("Grieta"), mColor);
            return t;
        }

        static Trampa Pendulo(float x, float z, float recorrido, float pulsos, float desfase, float tam)
        {
            GameObject g = Vacio("Tronco con púas", new Vector3(x, .5f, z));
            var t = g.AddComponent<Trampa>();
            t.tipo = TipoTrampa.Balanceo; t.recorrido = recorrido; t.pulsos = pulsos; t.desfase = desfase; t.medio = 1.15f * tam; t.radio = .6f * tam;
            var m = new Malla();
            m.Tubo(new[] { new Vector3(0, 0, -1.3f), new Vector3(0, .03f, -.4f), new Vector3(0, -.02f, .4f), new Vector3(0, 0, 1.3f) }, .4f, .37f, 9, Lin("5A3E28"), true, .15f);
            for (int i = 0; i < 26; i++) { float a = i * 2.4f; Vector3 d = new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0); Bosque.Pua(m, new Vector3(d.x * .34f, d.y * .34f, -1.15f + i * .092f), d, .4f, .08f, Lin("E9D9B0")); }
            t.visual = Bosque.Objeto("Tronco", g.transform, m.Guardar("Pendulo"), mColor).transform;
            t.visual.localScale = Vector3.one * tam;
            Mancha(g.transform, 1.9f * tam, 3.3f * tam, -.44f);
            // La liana cruza de árbol a árbol y enseña por dónde se mueve.
            float w = recorrido + 2.2f; m = new Malla(); var ps = new Vector3[9];
            for (int i = 0; i < 9; i++) { float k = i / 4f - 1; ps[i] = new Vector3(k * w, 1.5f + .5f * k * k, .12f * Mathf.Sin(i * 2)); }
            m.Tubo(ps, .07f, .07f, 5, Lin("4F6A2A"), false, .2f);
            Bosque.Objeto("Liana", grupo, m.Guardar($"Liana_{z:0}"), mColor, new Vector3(x, 0, z));
            return t;
        }

        static Trampa RaizQueGira(float x, float z)
        {
            var m = new Malla();
            m.Tubo(new[] { new Vector3(0, -.3f, 0), new Vector3(0, .4f, 0), new Vector3(0, .8f, 0) }, .75f, .6f, 11, Lin("5A4028"), false, .3f);
            for (int a = 0; a < 3; a++) m.Prisma(Contorno(.58f - a * .18f, .58f - a * .18f, 11, 3, .06f), .5f, .82f + a * .012f, .02f, Lin(a % 2 == 0 ? "C49A62" : "9A7040"), Lin("5A4028"));
            GameObject tocon = Bosque.Objeto("Tocón", grupo, Nuevos.Activo ? Nuevos.Estirar("tocon", "Tocon", new Vector3(.75f, .5f, .75f), Vector3.down * .3f) : m.Guardar("Tocon"), Nuevos.Activo ? Nuevos.duro : mColor, new Vector3(x, 0, z));
            var c = tocon.AddComponent<CapsuleCollider>(); c.radius = .62f; c.height = 3; c.center = Vector3.up;
            Bosque.Tapar(x, z, 1.6f, .5f);
            GameObject g = Vacio("Raíz que gira", new Vector3(x, .4f, z));
            var t = g.AddComponent<Trampa>();
            t.tipo = TipoTrampa.Giro; t.pulsos = 8; t.medio = 3.4f; t.radio = .36f; // las púas llegan hasta donde se ven
            m = new Malla();
            foreach (int l in new[] { -1, 1 })
            {
                var ps = new Vector3[7];
                for (int i = 0; i < 7; i++) ps[i] = new Vector3(l * (.4f + i * .5f), .05f * Mathf.Sin(i * 2), l * .22f * Mathf.Sin(i * 1.1f));
                m.Tubo(ps, .24f, .09f, 7, Lin("4A2433"), true, .25f);
                for (int i = 1; i < 7; i++) for (int j = -1; j <= 1; j += 2) Bosque.Pua(m, ps[i] - Vector3.right * (l * .15f * (j + 1)), new Vector3(l * .3f, .45f, j).normalized, .42f, .08f, Lin("E9D9B0"));
            }
            t.visual = Bosque.Objeto("Raíz", g.transform, m.Guardar("RaizQueGira"), mColor).transform;
            return t;
        }

        /// Surco de luz en el suelo: x, z, x, z...
        static void Veta(float y, params float[] p)
        {
            List<Vector2> l = Trazado1.Curva(p); var m = new Malla(); float largo = 0;
            Vector2 c = l[l.Count / 2]; for (int i = 1; i < l.Count; i++) largo += (l[i] - l[i - 1]).magnitude;
            void Tira(IList<Vector2> q, float ancho, float fuerza)
            {
                int k = m.v.Count;
                for (int i = 0; i < q.Count; i++)
                {
                    Vector2 d = (q[Mathf.Min(i + 1, q.Count - 1)] - q[Mathf.Max(0, i - 1)]).normalized, n = new Vector2(-d.y, d.x) * ancho / 2;
                    float punta = Mathf.Min(1, Mathf.Min(i, q.Count - 1 - i) * .5f + .12f); Vector2 o = q[i] - c;
                    var col = Por(Color.white, fuerza); col.a = 1;
                    m.V(new Vector3(o.x - n.x * punta, 0, o.y - n.y * punta), Vector3.up, col, new Vector2(.001f, .5f)); m.V(new Vector3(o.x + n.x * punta, 0, o.y + n.y * punta), Vector3.up, col, new Vector2(1, .5f));
                    if (i > 0) { int b = k + i * 2; m.Tri(b - 2, b - 1, b + 1, Vector3.up); m.Tri(b - 2, b + 1, b, Vector3.up); }
                }
            }
            var roto = new List<Vector2>(); // se quiebra como una grieta
            for (int i = 0; i < l.Count; i++) roto.Add(l[i] + new Vector2(Hs(i, p[1]) - .5f, Hs(i, p[1] + 4) - .5f) * .34f);
            Tira(roto, .34f, 1); Tira(l, 1.7f, .22f);
            for (int i = 2; i < roto.Count - 2; i += 3)
            {
                Vector2 d = (l[i + 1] - l[i]).normalized, n = new Vector2(-d.y, d.x) * (Hs(i, p[0]) < .5f ? -1 : 1);
                Tira(new[] { roto[i], roto[i] + n * .4f + d * .3f, roto[i] + n * .65f + d * .8f }, .2f, .7f);
            }
            GameObject g = Bosque.Objeto("Veta de luz", grupo, m.Guardar($"Veta_{p[1]:0}_{p[0]:0}"), mVeta, new Vector3(c.x, y + .07f, c.y));
            g.AddComponent<Veta>().distancia = largo / 2 + 1.5f;
        }

        static void Pez(Vector3 p, Vector3 salto)
        {
            var m = new Malla(); Color c = Lin("F08A4A");
            m.Esfera(Vector3.zero, new Vector3(.15f, .2f, .42f), c, 10, 6); m.Esfera(new Vector3(0, -.05f, .05f), new Vector3(.12f, .17f, .34f), Lin("FBE6C0"), 8, 5);
            foreach (int l in new[] { -1, 1 }) { m.Esfera(new Vector3(l * .12f, .06f, .28f), Vector3.one * .045f, Lin("141018"), 6, 4); m.Cara(Por(c, .8f), Vector3.right * l, new Vector3(0, 0, -.34f), new Vector3(0, .26f, -.68f), new Vector3(0, -.26f, -.68f)); m.Cara(Por(c, .8f), Vector3.up, new Vector3(l * .1f, 0, .1f), new Vector3(l * .4f, .02f, -.08f), new Vector3(l * .1f, 0, -.1f)); }
            GameObject g = Bosque.Objeto("Pez", grupo, m.Guardar("Pez"), mColor, p);
            var pez = g.AddComponent<Pez>();
            pez.salto = salto;
        }

        static Tronco Balsa()
        {
            var m = new Malla(); var r = new System.Random(4);
            for (int i = 0; i < 7; i++)
            {
                int k = m.v.Count; float x = -2.16f + i * .72f, l = 4.7f + (float)r.NextDouble() * .5f; Color c = Por(Lin("9A6E44"), .85f + (float)r.NextDouble() * .35f);
                m.Tubo(new[] { new Vector3(x, 0, -l / 2), new Vector3(x, 0, -l / 6), new Vector3(x, 0, l / 6), new Vector3(x, 0, l / 2) }, .38f, .36f, 8, c, true, .1f);
                m.Pintar((p, n, q) => Por(q, .75f + .5f * Fb(p.x * 5 + 9, p.z * .7f + 9)), k);
            }
            foreach (float z in new[] { -1.45f, 1.45f })
                m.Tubo(new[] { new Vector3(-2.5f, .3f, z), new Vector3(-.8f, .33f, z), new Vector3(.8f, .33f, z), new Vector3(2.5f, .3f, z) }, .12f, .12f, 6, Lin("E0C890"), true, 0);
            Vector2 a = Trazado1.Balsa[0];
            GameObject g = Vacio("Balsa", new Vector3(a.x, -.4f, a.y));
            Tronco t = Flotante(g, new Vector3(5, .7f, 4.8f), new Vector3(0, .03f, 0));
            t.velocidad = 2.8f;
            t.desvioMaximo = 0; // sigue su curso: quien esquiva eres tú
            t.visual = Bosque.Objeto("Visual", g.transform, m.Guardar("Balsa"), mColor).transform;
            Mancha(t.visual, 7, 7, -.13f); // la sombra en el agua la despega del río
            const float X = Trazado1.A; t.llegada = new[] { new Vector3(15.5f, -.4f, 149 + X), new Vector3(11.5f, -.4f, 153.6f + X), new Vector3(5, -.4f, 156.4f + X), new Vector3(a.x, -.4f, a.y) };
            t.salida = new[] { new Vector3(.3f, -.4f, 188.6f + X), new Vector3(-6, -.4f, 189.5f + X), new Vector3(-18, -.4f, 190 + X) };
            t.camino = Trazado1.Balsa.ConvertAll(p => new Vector3(p.x, -.4f, p.y)).ToArray();
            return t;
        }

        static void Embarcadero(float x, float z)
        {
            var m = new Malla();
            for (int i = 0; i < 4; i++)
            {
                int k = m.v.Count; Color c = Por(Lin("C89A62"), .8f + .3f * Hs(i, z));
                m.Prisma(new[] { new Vector2(-1.7f, -.17f), new Vector2(1.7f, -.17f), new Vector2(1.7f, .17f), new Vector2(-1.7f, .17f) }, -.1f, .04f, .03f, c, Por(c, .5f));
                m.Mover(new Vector3((Hs(i, z) - .5f) * .3f, 0, i * .4f - .6f), Quaternion.Euler(0, (Hs(i, z + 1) - .5f) * 5, 0), Vector3.one, k);
            }
            Bosque.Objeto("Embarcadero", grupo, m.Guardar($"Embarcadero_{z:0}"), mColor, new Vector3(x, 0, z));
            Bosque.Tapar(x, z, 2.2f, .3f);
            var tabla = Vacio("Tablas", new Vector3(x, -.08f, z)).AddComponent<BoxCollider>();
            tabla.size = new Vector3(3.4f, .2f, 1.6f);
            tabla.gameObject.AddComponent<Superficie>().suelo = Suelo.Madera;
        }

        /// Trozo de anillo de piedra, centrado en el origen.
        static void Sector(Malla m, float r0, float r1, int i, int n, float alto, Color c)
        {
            float a = i * 6.2832f / n, da = 6.2832f / n * .485f; var b = new List<Vector2>();
            for (int k = 0; k <= 3; k++) { float g = a - da + k * da * 2 / 3; b.Add(new Vector2(Mathf.Cos(g), Mathf.Sin(g)) * r1); }
            for (int k = 3; k >= 0; k--) { float g = a - da + k * da * 2 / 3; b.Add(new Vector2(Mathf.Cos(g), Mathf.Sin(g)) * r0); }
            m.Prisma(b, -.2f, alto, .025f, c, Por(c, .5f));
        }

        /// Anillos de hojas en torno a un punto, de "bajo" a "alto" metros por encima.
        static void HojasAlrededor(Vector3 centro, float bajo, float alto, float dentro = 3.4f)
        {
            for (int f = 0; f < 3; f++)
                for (int i = 0; i < 9; i++)
                {
                    float a = (i + f * .5f) * .698f, r = dentro + f * .9f + .5f * Hs(i, f);
                    Bosque.Frondosa(new Vector3(Mathf.Cos(a) * r, Mathf.Lerp(bajo, alto, f / 2f) + .6f * Hs(f, i), Mathf.Sin(a) * r), 1.35f + .4f * Hs(i, f + 3), false, "hojas");
                }
            tapaHojas.position = centro;
        }

        static GameObject Mosaico(float x, float z, float y)
        {
            var m = new Malla();
            for (int i = 0; i < 7; i++) if (i != 1) Sector(m, .56f, 1.44f, i, 7, .04f, Por(Mez(Lin("CFC19A"), .35f * Hs(i, 1)), .9f + .15f * Hs(i, 2)));
            for (int i = 0; i < 13; i++) if (i % 6 != 4) Sector(m, 1.5f, 2.5f, i, 13, .05f, Por(Mez(Lin(i % 3 == 0 ? "4F9AA0" : "D8CBA4"), .3f * Hs(i, 4)), .9f + .15f * Hs(i, 3)));
            m.Prisma(Contorno(.48f, .48f, 16, 1, 0), -.2f, .06f, .04f, Lin("E9B84A"), Lin("A07820"));
            Bosque.Brillar(grupo.position + new Vector3(x, y + .3f, z), 3.4f, "FFD060", .28f);
            return Bosque.Objeto("Mosaico antiguo", grupo, m.Guardar("Mosaico"), mColor, new Vector3(x, y, z));
        }

        // ---------- Animales ----------

        static void CrearModelos()
        {
            var m = new Malla(); Bosque.Cuadro(m, Vector3.zero, Quaternion.identity, 1, 1, Color.white); cuadro = m.Guardar("Lamina");
            Color v = Lin("5F9A3A"), cl = Lin("B8D858"), ne = Lin("141018"), bl = Lin("FFFBE8");
            // Rana: lomo rojo con lunares claros, como la seta. En este bosque, eso quiere decir que rebota.
            for (int sueno = 0; sueno < 2; sueno++)
            {
                m = new Malla(); Color lomo = Lin("E23A2C"), lunar = Lin("FFF2D8");
                m.Esfera(new Vector3(0, .38f, 0), new Vector3(.69f, .46f, .64f), v, 14, 9); m.Esfera(new Vector3(0, .3f, .36f), new Vector3(.44f, .3f, .28f), cl);
                m.Esfera(new Vector3(0, .5f, -.08f), new Vector3(.61f, .45f, .54f), lomo, 16, 10);
                foreach (var q in new[] { (0f, -.06f, .17f), (.3f, .1f, .11f), (-.3f, .12f, .12f), (.27f, -.33f, .12f), (-.25f, -.35f, .11f), (.02f, .3f, .09f), (.46f, -.12f, .08f), (-.46f, -.1f, .09f) })
                {
                    var d = new Vector3(q.Item1 / .61f, 0, q.Item2 / .54f); d.y = Mathf.Sqrt(Mathf.Max(.05f, 1 - d.x * d.x - d.z * d.z));
                    int k0 = m.v.Count; m.Esfera(Vector3.zero, new Vector3(q.Item3, .03f, q.Item3), lunar, 9, 4); m.Mover(new Vector3(q.Item1, .5f + d.y * .45f, q.Item2 - .08f), Quaternion.FromToRotation(Vector3.up, d), Vector3.one, k0);
                }
                foreach (int l in new[] { -1, 1 })
                {
                    m.Esfera(new Vector3(l * .33f, .78f, .36f), Vector3.one * .23f, v);
                    if (sueno == 0) { m.Esfera(new Vector3(l * .34f, .87f, .46f), Vector3.one * .17f, bl); m.Esfera(new Vector3(l * .34f, .95f, .56f), Vector3.one * .085f, ne, 8, 5); }
                    else m.Tubo(new[] { new Vector3(l * .34f - .14f, .97f, .46f), new Vector3(l * .34f, .97f, .56f), new Vector3(l * .34f + .14f, .97f, .46f) }, .03f, .03f, 5, ne); // párpados cerrados
                    m.Esfera(new Vector3(l * .56f, .14f, .38f), new Vector3(.27f, .12f, .32f), v); m.Esfera(new Vector3(l * .6f, .2f, -.32f), new Vector3(.2f, .2f, .42f), Por(v, .85f));
                }
                Mesh rana = m.Pintar((p, n, c) => Por(c, .72f + .4f * Ss(0, 1, p.y))).Guardar(sueno == 0 ? "Rana" : "RanaDormida");
                if (sueno == 0) mRana = rana; else mRanaDormida = rana;
            }

            m = new Malla(); Color ro = Lin("E2382A");
            m.Esfera(new Vector3(0, .12f, -.04f), new Vector3(.4f, .36f, .46f), ro, 14, 8); m.Esfera(new Vector3(0, .16f, .4f), new Vector3(.24f, .2f, .18f), ne);
            foreach (int l in new[] { -1, 1 })
            {
                m.Esfera(new Vector3(l * .11f, .3f, .5f), Vector3.one * .07f, bl, 7, 5);
                m.Esfera(new Vector3(l * .2f, .4f, .12f), new Vector3(.085f, .05f, .085f), ne, 8, 4); m.Esfera(new Vector3(l * .23f, .36f, -.2f), new Vector3(.09f, .05f, .09f), ne, 8, 4);
                for (int i = 0; i < 3; i++) m.Esfera(new Vector3(l * .43f, .06f, .2f - i * .22f), new Vector3(.12f, .05f, .04f), ne, 6, 3);
            }
            m.Esfera(new Vector3(0, .34f, -.03f), new Vector3(.018f, .155f, .43f), ne, 6, 6);
            mMariquita = m.Pintar((p, n, c) => Por(c, .7f + .5f * Ss(0, .45f, p.y))).Guardar("Mariquita");

            Color pu = Lin("5A3A2C"), pu2 = Lin("F0C07A"), roto = Lin("FFD24A");
            for (int herida = 0; herida < 2; herida++)
            {
            // Herido: calvas donde había púas, la piel más pálida y grietas de luz.
            bool mal = herida == 1; Color piel = mal ? Lin("A8705A") : pu;
            m = new Malla();
            m.Esfera(new Vector3(0, .42f, 0), new Vector3(.5f, .42f, .55f), piel, 12, 8); m.Esfera(new Vector3(0, .32f, .5f), new Vector3(.27f, .22f, .28f), Lin("E8C090")); m.Esfera(new Vector3(0, .36f, .8f), Vector3.one * .08f, ne, 7, 5);
            foreach (int l in new[] { -1, 1 }) m.Esfera(new Vector3(l * .15f, .5f, .6f), Vector3.one * .06f, ne, 7, 5);
            for (int i = 0; i < 46; i++)
            {
                float t = Mathf.Acos(1 - i / 46f * 1.1f), g = i * 2.39996f; var d = new Vector3(Mathf.Sin(t) * Mathf.Cos(g), Mathf.Cos(t), Mathf.Sin(t) * Mathf.Sin(g));
                if (d.z > .72f && d.y < .6f || mal && i % 5 != 0) continue;
                Vector3 b = new Vector3(0, .42f, 0) + Vector3.Scale(d, new Vector3(.46f, .4f, .5f)), u = Vector3.Cross(d, Vector3.right).normalized * .085f, w = Vector3.Cross(d, u).normalized * .085f, p = b + d * .36f;
                int k = m.v.Count; m.V(b + u, d, pu); m.V(b - u * .5f + w * .87f, d, pu); m.V(b - u * .5f - w * .87f, d, pu); m.V(p, d, pu2);
                m.Tri(k, k + 1, k + 3, u + w * 1.7f); m.Tri(k + 1, k + 2, k + 3, -u); m.Tri(k + 2, k, k + 3, u - w * 1.7f);
            }
            if (mal) Grieta(m, new Vector3(0, .42f, 0), new Vector3(.51f, .43f, .56f), roto);
            if (mal) mErizoHerido = m.Guardar("ErizoHerido"); else mErizo = m.Guardar("Erizo");
            // Enroscado: una bola de púas con la barriga clara a un lado, para que se vea rodar.
            m = new Malla(); m.Esfera(Vector3.zero, Vector3.one * .42f, piel, 12, 8);
            m.Esfera(Vector3.right * .2f, Vector3.one * .3f, Lin("E8C090"), 8, 6); m.Esfera(Vector3.left * .2f, Vector3.one * .3f, Lin("E8C090"), 8, 6);
            for (int i = 0; i < 64; i++)
            {
                float y = 1 - (i + .5f) / 32f, q = Mathf.Sqrt(1 - y * y), g = i * 2.39996f; var d = new Vector3(y, q * Mathf.Cos(g), q * Mathf.Sin(g));
                if (Mathf.Abs(y) < .86f && (!mal || i % 5 == 0)) Bosque.Pua(m, d * .36f, d, .32f, .085f, i % 3 == 0 ? Lin("FFE0A0") : pu2);
            }
            if (mal) Grieta(m, Vector3.zero, Vector3.one * .43f, roto);
            if (mal) mErizoBolaHerido = m.Guardar("ErizoEnroscadoHerido"); else mErizoBola = m.Guardar("ErizoEnroscado");
            }

            m = new Malla(); m.Prisma(Contorno(.55f, .55f, 6, 1, 0), 0, .45f, .28f, Color.white, Por(Color.white, .6f)); int kk = m.v.Count;
            Vector3 pico = Vector3.down * .7f; for (int i = 0; i < 6; i++) { float a = i * 1.0472f, b = a + 1.0472f; Vector3 A = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a)) * .55f, B = new Vector3(Mathf.Cos(b), 0, Mathf.Sin(b)) * .55f; m.Cara(Por(Color.white, .7f), A + B, A, B, pico); }
            mGota = m.Guardar("Gema");
        }

        /// Grietas en zigzag por el lomo, del color de la luz que se escapa.
        static void Grieta(Malla m, Vector3 c, Vector3 radios, Color luz)
        {
            foreach (var (az, incl) in new[] { (20f, 0f), (150f, .25f), (265f, -.2f) })
                for (int k = 0; k < 6; k++)
                {
                    Vector3 D(int q) { float al = -10 + q * 24, w = (az + (q % 2 * 2 - 1) * 13) * Mathf.Deg2Rad; al *= Mathf.Deg2Rad; return new Vector3(Mathf.Cos(al) * Mathf.Cos(w) + incl * Mathf.Sin(al), Mathf.Sin(al), Mathf.Cos(al) * Mathf.Sin(w)).normalized; }
                    Vector3 a = D(k), b = D(k + 1), l = Vector3.Cross(a, b).normalized * .055f; Vector3 P(Vector3 d, float g) => c + Vector3.Scale((d + l * g).normalized, radios) * 1.02f;
                    m.Cara(luz, a + b, P(a, -1), P(a, 1), P(b, 1), P(b, -1));
                }
        }

        static void PintaPajaro(Malla m, Color c)
        {
            m.Esfera(new Vector3(0, .24f, 0), new Vector3(.2f, .2f, .34f), c, 10, 7); m.Esfera(new Vector3(0, .36f, .3f), Vector3.one * .17f, Por(c, 1.15f), 10, 7);
            m.Esfera(new Vector3(0, .34f, .48f), new Vector3(.05f, .05f, .13f), Lin("F2B03A"), 6, 4); m.Esfera(new Vector3(0, .24f, .16f), new Vector3(.17f, .17f, .2f), Lin("F6ECD0"), 8, 5);
            foreach (int l in new[] { -1, 1 }) m.Esfera(new Vector3(l * .1f, .44f, .38f), Vector3.one * .04f, Lin("141018"), 6, 4);
            m.Cara(Por(c, .6f), Vector3.up, new Vector3(-.07f, .27f, -.25f), new Vector3(.07f, .27f, -.25f), new Vector3(.17f, .27f, -.68f), new Vector3(0, .27f, -.6f), new Vector3(-.17f, .27f, -.68f));
        }

        static void PintaAla(Malla m, Color c)
        {
            Vector3 a = new Vector3(0, 0, .16f), b = new Vector3(.4f, 0, .2f), d = new Vector3(.82f, 0, -.08f), e = new Vector3(.42f, 0, -.2f), f = new Vector3(0, 0, -.2f);
            m.Cara(Por(c, .9f), Vector3.up, a, b, e, f); m.Cara(Por(c, .45f), Vector3.up, b, d, e);
        }

        // ---------- Jugador, cámara e interfaz ----------

        static Bola CrearJugador(out EsferaLuz esfera, out GameObject escudo)
        {
            grupo = null;
            var g = new GameObject("Bola") { layer = 2, tag = "Player" };
            g.transform.position = new Vector3(-3.9f, .6f, -.6f);
            var rb = g.AddComponent<Rigidbody>();
            rb.useGravity = false;
            rb.freezeRotation = true;
            rb.interpolation = RigidbodyInterpolation.Interpolate;
            rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
            var col = g.AddComponent<SphereCollider>();
            col.radius = Bola.Radio;
            col.sharedMaterial = AssetDatabase.LoadAssetAtPath<PhysicsMaterial>(Carpeta + "/Materiales/SinRoce.physicMaterial");

            var bola = g.AddComponent<Bola>();
            g.AddComponent<EntradaJugador>();
            var visual = new GameObject("Visual (aquí irán las skins)").transform;
            visual.SetParent(g.transform, false);
            bola.visual = visual;
            Hijo(PrimitiveType.Sphere, visual, Vector3.one, mBola);

            escudo = Bosque.Objeto("Escudo", g.transform, CrearAnillo(), mEscudo);
            escudo.transform.localScale = Vector3.one * .98f;
            escudo.transform.localPosition = Vector3.down * .42f;
            bola.escudo = escudo.transform;

            var estela = g.AddComponent<TrailRenderer>();
            estela.time = .3f;
            estela.startWidth = .5f;
            estela.endWidth = 0f;
            estela.startColor = new Color(1, .85f, .5f, .35f);
            estela.endColor = new Color(1, .7f, .3f, 0);
            estela.sharedMaterial = Lamina("Estela", null, "FFD890", .5f);
            estela.shadowCastingMode = ShadowCastingMode.Off;
            bola.estela = estela;

            GameObject sombra = Bosque.Objeto("Marca de caída", null, cuadro, mSombra);
            sombra.transform.localScale = new Vector3(1.6f, 1, 1.6f);
            bola.sombra = sombra.transform;
            bola.hoja = Bosque.Objeto("Hoja para planear", g.transform, MallaHoja(), mHoja).transform;
            bola.plegada = new GameObject("Hoja plegada").transform; bola.plegada.SetParent(g.transform, false); bola.plegada.localScale = Vector3.zero;
            foreach (int l in new[] { -1, 1 }) { Transform p = Bosque.Objeto("Media hoja", bola.plegada, MallaHoja(), mHoja, new Vector3(l * .1f, .1f, 0)).transform; p.localScale = new Vector3(.24f, .4f, .4f); p.localRotation = Quaternion.Euler(0, l * 24, l * -14); }

            esfera = new GameObject("Esfera de luz").AddComponent<EsferaLuz>();
            esfera.bola = bola;
            GameObject luz = Forma(PrimitiveType.Sphere, "Luz", Vector3.zero, Vector3.one * .45f, mLuz);
            luz.transform.SetParent(esfera.transform);
            Bosque.Objeto("Resplandor", luz.transform, cuadro, mBrillo).transform.localScale = Vector3.one * 7;
            var cola = luz.AddComponent<TrailRenderer>();
            cola.time = .22f;
            cola.startWidth = .45f;
            cola.endWidth = 0f;
            cola.sharedMaterial = estela.sharedMaterial;
            cola.shadowCastingMode = ShadowCastingMode.Off;
            esfera.luz = luz.transform;
            esfera.chispa = Forma(PrimitiveType.Sphere, "Modelo de chispa", Vector3.down * 60, Vector3.one * .2f, mLuz);
            var m = new Malla();
            for (int i = 0; i < 20; i++) Bosque.Cuadro(m, Quaternion.Euler(0, i * 18, 0) * Vector3.forward, Quaternion.Euler(0, i * 18, 0), .2f, .14f, Color.white);
            esfera.alcance = Bosque.Objeto("Alcance", esfera.transform, m.Guardar("Alcance"), mBrillo).transform;
            return bola;
        }

        static GameObject Hijo(PrimitiveType tipo, Transform padre, Vector3 escala, Material m)
        {
            GameObject g = Forma(tipo, "Forma", Vector3.zero, Vector3.one, m);
            g.transform.SetParent(padre, false);
            g.transform.localScale = escala;
            return g;
        }

        static Ambiente CrearAmbiente(Bola bola)
        {
            var cam = new GameObject("Cámara") { tag = "MainCamera" }.AddComponent<Camera>();
            cam.farClipPlane = 70;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color32(36, 68, 58, 255);
            cam.gameObject.AddComponent<AudioListener>();
            var datos = cam.GetUniversalAdditionalCameraData();
            datos.renderPostProcessing = false; // el tono y la niebla van en los materiales
            datos.renderShadows = false;
            cam.gameObject.AddComponent<CamaraCenital>().bola = bola;
            cam.transform.SetPositionAndRotation(new Vector3(0, 19, 2), Quaternion.Euler(77, 0, 0));

            RenderSettings.skybox = null;
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = Color.black;

            var a = new GameObject("Ambiente").AddComponent<Ambiente>();
            a.enabled = false;
            a.bola = bola;
            a.sol = Por(Lin("FFDBA0"), 1.146f);
            a.cielo = Por(Lin("8FC3C4"), .477f);
            a.suelo = Por(Lin("33502E"), .477f);
            a.niebla = Lin("7FB3A0");
            a.borde = Lin("0F2A28");
            a.sombra = Bosque.DibujarSombra(a.haciaElSol, out Rect mapa);
            a.mapa = mapa;
            a.enabled = true;
            return a;
        }

        static void CrearSonido(Bola bola)
        {
            var s = new GameObject("Sonido").AddComponent<Sonido>();
            AudioClip A(string n) => AssetDatabase.LoadAssetAtPath<AudioClip>($"{Carpeta}/Sonidos/{n}.wav");
            s.bola = bola;
            s.efectos = System.Array.ConvertAll(System.Enum.GetNames(typeof(Efecto)), n => A(n.ToLowerInvariant()));
            s.musica = A("musica");
            s.tension = A("tension");
            s.ambientes = System.Array.ConvertAll(System.Enum.GetNames(typeof(Lugar)), n => A("amb_" + n.ToLowerInvariant()));
            s.rodar = System.Array.ConvertAll(System.Enum.GetNames(typeof(Suelo)), n => A("rodar_" + n.ToLowerInvariant()));
            s.caer = System.Array.ConvertAll(System.Enum.GetNames(typeof(Suelo)), n => A("caer_" + n.ToLowerInvariant()));
            if (Trazado1.Mapa == 1) { Bosque.Losas.Add(new Vector3(0, 200.2f + B, 2.4f)); Bosque.Losas.Add(new Vector3(0, 108.3f, 1.1f)); }
            s.losas = Bosque.Losas.ToArray();
            s.arroyo = A("arroyo");
            s.pajaros = new[] { A("pajaro1"), A("pajaro2"), A("pajaro3"), A("pajaro4") };
            var r = new List<Vector3>();
            if (Trazado1.Arroyo != null) r.Add(new Vector3(0, 0, Trazado1.CentroArroyo + 1));
            if (Trazado1.Mapa == 1) r.Add(new Vector3(0, 0, 138.5f + Trazado1.A));
            for (int i = 0; i < Trazado1.Balsa.Count; i += 6) r.Add(new Vector3(Trazado1.Balsa[i].x, 0, Trazado1.Balsa[i].y));
            s.rios = r.ToArray();
        }

        static Marcador CrearMarcador()
        {
            var g = new GameObject("Marcador");
            var lienzo = g.AddComponent<Canvas>();
            lienzo.renderMode = RenderMode.ScreenSpaceOverlay;
            var esc = g.AddComponent<CanvasScaler>();
            esc.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            esc.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
            esc.referenceResolution = new Vector2(720, 720);
            var m = g.AddComponent<Marcador>();
            m.tiempo = Texto(g.transform, "Tiempo", new Vector2(0.5f, 1), new Vector2(0, -36), new Vector2(400, 60), 42, TextAnchor.MiddleCenter);
            m.estado = Texto(g.transform, "Estado", new Vector2(0.5f, 1), new Vector2(0, -82), new Vector2(700, 34), 22, TextAnchor.MiddleCenter);
            m.aviso = Texto(g.transform, "Aviso", new Vector2(0.5f, 0), new Vector2(0, 90), new Vector2(680, 90), 28, TextAnchor.MiddleCenter);
            m.aviso.enabled = false;
            m.centrar = Boton(g.transform, "Centrar", 0, 80);
            m.reiniciar = Boton(g.transform, "Repetir", 1, -80);
            m.sonido = Boton(g.transform, "Sonido", 1, -80);
            m.sonido.anchoredPosition = new Vector2(-80, -122);
            m.sonido.sizeDelta = new Vector2(136, 48);
            m.sonido.GetComponentInChildren<Text>().fontSize = 20;

            if (Trazado1.Mapa == 2) CrearPistaMantener(g.transform);
            CrearPantallaFinal(m, g.transform);
            m.saltar = Boton(g.transform, "Saltar", 0, 80);
            m.irMapa = Boton(g.transform, "Mapa", 0, 80); m.irMapa.anchoredPosition = new Vector2(80, -122); m.irMapa.sizeDelta = new Vector2(136, 48); m.irMapa.GetComponentInChildren<Text>().fontSize = 20;
            CrearPistaCalibrar(m, g.transform);
            m.telon = new GameObject("Telón").AddComponent<Image>();
            m.telon.transform.SetParent(g.transform, false);
            m.telon.color = new Color(0, 0, 0, 0); // al jugar empieza negro y se abre
            m.telon.raycastTarget = false;
            var rt = m.telon.rectTransform; rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = rt.offsetMax = Vector2.zero;
            return m;
        }

        static readonly Color Tinta = new Color(.09f, .14f, .12f), Oro = new Color(1, .84f, .35f), Gris = new Color(.62f, .73f, .71f), Noche = new Color(.035f, .1f, .11f, .94f);
        static Sprite SpritePanel => Icono("panel", 34, (x, y) => { float dx = Mathf.Max(0, Mathf.Abs(x) - 14), dy = Mathf.Max(0, Mathf.Abs(y) - 14); return Mathf.Sqrt(dx * dx + dy * dy) - 33; });
        static Sprite SpriteGema => Icono("gema", 0, (x, y) => { x = Mathf.Abs(x); y = Mathf.Abs(y); return Mathf.Max(x, x * .5f + y * .866f) - 40; }, 192);
        static Sprite SpriteEstrella => Icono("estrella", 0, (x, y) => { float a = Mathf.Repeat(Mathf.Atan2(x, y) + Mathf.PI / 5, Mathf.PI * .4f) - Mathf.PI / 5, r = Mathf.Sqrt(x * x + y * y); var p = new Vector2(r * Mathf.Cos(a), r * Mathf.Abs(Mathf.Sin(a))); Vector2 A = new Vector2(43, 0), B = new Vector2(22 * Mathf.Cos(.628f), 22 * Mathf.Sin(.628f)), d = (B - A).normalized; return Vector2.Dot(p - A, new Vector2(d.y, -d.x)) - 1.5f; }, 256);
        static Sprite SpriteBola => Icono("bola", 0, (x, y) => Mathf.Sqrt(x * x + y * y) - 40, 192);

        static Image Imagen(Transform padre, string nombre, Sprite s, Color c, Vector2 ancla, Vector2 pos, Vector2 tam)
        {
            var im = new GameObject(nombre).AddComponent<Image>(); im.transform.SetParent(padre, false); im.sprite = s; im.color = c; im.raycastTarget = false;
            if (s != null && s.border.x > 0) im.type = Image.Type.Sliced;
            im.rectTransform.anchorMin = im.rectTransform.anchorMax = ancla; im.rectTransform.anchoredPosition = pos; im.rectTransform.sizeDelta = tam;
            return im;
        }

        static Text Letra(Transform padre, string nombre, Vector2 ancla, Vector2 pos, Vector2 tam, int cuerpo, TextAnchor alinea, Color c, bool gorda = false)
        {
            Text t = Texto(padre, nombre, ancla, pos, tam, cuerpo, alinea); Object.DestroyImmediate(t.GetComponent<Outline>()); t.color = c; if (gorda) t.fontStyle = FontStyle.Bold; return t;
        }

        /// Gesto de mantener pulsado: un dedo en móvil, la barra espaciadora en PC, y un aro que se llena al planear.
        static void CrearPistaMantener(Transform lienzo)
        {
            Vector2 medio = new Vector2(.5f, .5f);
            var g = new GameObject("Pista de mantener", typeof(RectTransform)); g.transform.SetParent(lienzo, false); var r = (RectTransform)g.transform; r.anchorMin = r.anchorMax = new Vector2(.5f, .24f); r.sizeDelta = Vector2.zero;
            var p = g.AddComponent<PistaMantener>(); p.todo = g.AddComponent<CanvasGroup>(); p.todo.blocksRaycasts = false;
            Sprite anillo = Icono("anillo", 0, (x, y) => Mathf.Abs(Mathf.Sqrt(x * x + y * y) - 39) - 4.5f, 256);
            Imagen(g.transform, "Fondo", SpriteBola, new Color(.035f, .1f, .11f, .6f), medio, Vector2.zero, Vector2.one * 178);
            p.hueco = Imagen(g.transform, "Hueco", anillo, new Color(1, 1, 1, .3f), medio, Vector2.zero, Vector2.one * 176);
            p.aro = Imagen(g.transform, "Aro", anillo, new Color(.6f, 1, .4f), medio, Vector2.zero, Vector2.one * 176); p.aro.type = Image.Type.Filled; p.aro.fillMethod = Image.FillMethod.Radial360; p.aro.fillOrigin = 2; p.aro.fillAmount = 0;
            float Tubo(float x, float y, float ax, float ay, float by, float radio) { y = Mathf.Max(0, Mathf.Max(ay - y, y - by)); x -= ax; return Mathf.Sqrt(x * x + y * y) - radio; }
            Sprite mano = Icono("mano", 0, (x, y) => Mathf.Min(Mathf.Min(Tubo(x, y, -9, -30, 34, 8.5f), Tubo(x, y, 8, -30, 2, 8)), Mathf.Min(Tubo(x, y, 23, -30, -3, 7.5f), Mathf.Min(Tubo(x, y, 6, -34, -26, 12), Tubo(x * .8f + y * .6f, y * .8f - x * .6f, -36, -14, 6, 7)))), 256);
            p.dedo = Imagen(g.transform, "Dedo", mano, Color.white, medio, new Vector2(0, -60), Vector2.one * 150).rectTransform;
            Image tecla = Imagen(g.transform, "Tecla", SpritePanel, Color.white, medio, Vector2.zero, new Vector2(132, 46)); tecla.pixelsPerUnitMultiplier = 2.6f; p.tecla = tecla.rectTransform; Letra(tecla.transform, "Texto", medio, Vector2.zero, new Vector2(130, 44), 24, TextAnchor.MiddleCenter, Tinta, true).text = "Espacio";
            Image caja = Imagen(g.transform, "Caja", SpritePanel, new Color(.035f, .1f, .11f, .74f), medio, new Vector2(0, -172), new Vector2(400, 56)); caja.pixelsPerUnitMultiplier = 1.5f;
            p.texto = Letra(caja.transform, "Texto", medio, Vector2.zero, new Vector2(390, 50), 28, TextAnchor.MiddleCenter, Color.white, true);
        }

        /// Panel de centrar: dos dedos a la vez, y la flecha de los gestos de quien juega tumbado.
        static void CrearPistaCalibrar(Marcador m, Transform lienzo)
        {
            Vector2 medio = new Vector2(.5f, .5f);
            Image f = Imagen(lienzo, "Centrar el móvil", null, new Color(.02f, .07f, .08f, .86f), medio, Vector2.zero, Vector2.zero); f.rectTransform.anchorMin = Vector2.zero; f.rectTransform.anchorMax = Vector2.one;
            var p = f.gameObject.AddComponent<PistaCalibrar>(); p.todo = f.gameObject.AddComponent<CanvasGroup>(); p.todo.blocksRaycasts = false; p.todo.alpha = 0; m.calibrar = p; Transform T = f.transform;
            p.titulo = Letra(T, "Título", medio, new Vector2(0, 250), new Vector2(680, 70), 52, TextAnchor.MiddleCenter, Color.white, true);
            p.texto = Letra(T, "Texto", medio, new Vector2(0, 162), new Vector2(690, 100), 29, TextAnchor.MiddleCenter, new Color(.84f, .92f, .9f));
            Sprite anillo = AssetDatabase.LoadAssetAtPath<Sprite>($"{Carpeta}/Texturas/ui_anillo.png"), mano = AssetDatabase.LoadAssetAtPath<Sprite>($"{Carpeta}/Texturas/ui_mano.png"), flecha = Icono("flecha", 0, (x, y) => Mathf.Max(Mathf.Abs(x) * .78f + y * .62f - 22, -y - 18), 128);
            Imagen(T, "Fondo", SpriteBola, new Color(.08f, .2f, .2f, 1), medio, new Vector2(0, -70), Vector2.one * 300);
            Imagen(T, "Hueco", anillo, new Color(1, 1, 1, .22f), medio, new Vector2(0, -70), Vector2.one * 300);
            p.aro = Imagen(T, "Aro", anillo, new Color(.6f, 1, .4f), medio, new Vector2(0, -70), Vector2.one * 300); p.aro.type = Image.Type.Filled; p.aro.fillMethod = Image.FillMethod.Radial360; p.aro.fillOrigin = 2; p.aro.fillAmount = 0;
            p.dedos = new RectTransform[2]; for (int i = 0; i < 2; i++) p.dedos[i] = Imagen(T, "Dedo", mano, Color.white, medio, new Vector2(i * 110 - 55, -85), Vector2.one * 140).rectTransform;
            var centro = new GameObject("Gesto", typeof(RectTransform)).GetComponent<RectTransform>(); centro.SetParent(T, false); centro.anchoredPosition = new Vector2(0, -70); centro.sizeDelta = Vector2.zero;
            Image tel = Imagen(centro, "Móvil", SpritePanel, Color.white, medio, Vector2.zero, new Vector2(96, 172)); tel.pixelsPerUnitMultiplier = 2; p.movil = tel.rectTransform; Imagen(tel.transform, "Pantalla", null, new Color(.2f, .5f, .42f), medio, Vector2.zero, new Vector2(78, 136));
            p.flecha = Imagen(centro, "Flecha", flecha, Oro, medio, Vector2.zero, Vector2.one * 110).rectTransform;
        }

        static void CrearPantallaFinal(Marcador m, Transform lienzo)
        {
            Sprite panel = SpritePanel, estrella = SpriteEstrella, gema = SpriteGema, bola = SpriteBola;
            Vector2 arriba = new Vector2(.5f, 1), medio = new Vector2(.5f, .5f);
            Image fondo = Imagen(lienzo, "Pantalla final", null, new Color(.01f, .04f, .05f, .55f), medio, Vector2.zero, Vector2.zero);
            fondo.rectTransform.anchorMin = Vector2.zero; fondo.rectTransform.anchorMax = Vector2.one;
            var p = fondo.gameObject.AddComponent<PantallaFinal>(); p.fondo = fondo.gameObject.AddComponent<CanvasGroup>(); m.panelFinal = p;
            Image t = Imagen(fondo.transform, "Tarjeta", panel, Noche, medio, Vector2.zero, new Vector2(668, 700)); p.tarjeta = t.rectTransform; Transform T = t.transform;
            Letra(T, "Rótulo", arriba, new Vector2(0, -36), new Vector2(600, 34), 23, TextAnchor.MiddleCenter, Gris).text = "Nivel completado";
            p.nombre = Letra(T, "Nombre", arriba, new Vector2(0, -80), new Vector2(640, 60), 44, TextAnchor.MiddleCenter, Color.white, true);

            p.estrellas = new Image[3]; p.brillos = new Image[3]; p.retos = new Text[3];
            Sprite halo = AssetDatabase.LoadAssetAtPath<Sprite>($"{Carpeta}/Texturas/ui_halo.png"); if (halo == null) halo = Icono("halo", 0, (x, y) => .5f - Mathf.Pow(Mathf.Clamp01(1 - Mathf.Sqrt(x * x + y * y) / 47), 2));
            for (int i = 0; i < 3; i++)
            {
                float x = (i - 1) * 196, y = i == 1 ? -178 : -192, k = i == 1 ? 146 : 122;
                p.brillos[i] = Imagen(T, "Halo", halo, new Color(1, .75f, .25f, .5f), arriba, new Vector2(x, y), Vector2.one * k * 2);
                p.estrellas[i] = Imagen(T, "Estrella", estrella, Gris, arriba, new Vector2(x, y), Vector2.one * k);
            }
            for (int i = 0; i < 3; i++) p.retos[i] = Letra(T, "Reto", arriba, new Vector2((i - 1) * 196, -276), new Vector2(194, 32), 22, TextAnchor.MiddleCenter, Gris);

            p.tiempo = Letra(T, "Tiempo", arriba, new Vector2(0, -338), new Vector2(500, 76), 62, TextAnchor.MiddleCenter, Color.white, true);
            p.mejor = Letra(T, "Mejor", arriba, new Vector2(0, -394), new Vector2(500, 36), 22, TextAnchor.MiddleCenter, Gris);
            Image cinta = Imagen(T, "Récord", panel, Oro, arriba, new Vector2(0, -396), new Vector2(360, 48)); cinta.pixelsPerUnitMultiplier = 1.5f; p.cinta = cinta.rectTransform;
            p.textoCinta = Letra(cinta.transform, "Texto", medio, Vector2.zero, new Vector2(350, 44), 24, TextAnchor.MiddleCenter, Tinta, true);

            p.premios = new RectTransform[3]; p.iconos = new Image[3]; p.estadosPremio = new Text[3]; p.incognitas = new GameObject[3];
            string[] nombres = { "Gema", "Skin secreta", "Rubí" }; Sprite[] formas = { gema, bola, estrella };
            for (int i = 0; i < 3; i++)
            {
                Image c = Imagen(T, nombres[i], panel, new Color(.08f, .18f, .19f, 1), arriba, new Vector2((i - 1) * 210, -506), new Vector2(200, 140)); p.premios[i] = c.rectTransform;
                p.iconos[i] = Imagen(c.transform, "Icono", formas[i], Gris, arriba, new Vector2(0, -40), Vector2.one * 58);
                Text q = Letra(c.transform, "Incógnita", arriba, new Vector2(0, -40), new Vector2(60, 60), 28, TextAnchor.MiddleCenter, Gris, true); q.text = "?"; p.incognitas[i] = q.gameObject;
                Letra(c.transform, "Nombre", arriba, new Vector2(0, -87), new Vector2(190, 30), 22, TextAnchor.MiddleCenter, Color.white, true).text = nombres[i];
                p.estadosPremio[i] = Letra(c.transform, "Estado", arriba, new Vector2(0, -114), new Vector2(196, 28), 19, TextAnchor.MiddleCenter, Gris);
            }

            p.botones = new GameObject("Botones", typeof(RectTransform)).GetComponent<RectTransform>(); p.botones.SetParent(T, false); p.botones.anchorMin = p.botones.anchorMax = arriba; p.botones.anchoredPosition = new Vector2(0, -638); p.botones.sizeDelta = new Vector2(620, 84);
            RectTransform B(string texto, float x, float ancho, bool principal)
            {
                Image b = Imagen(p.botones, "Botón " + texto, panel, principal ? Oro : new Color(.13f, .26f, .27f, 1), medio, new Vector2(x, 0), new Vector2(ancho, 84));
                Letra(b.transform, "Texto", medio, Vector2.zero, new Vector2(ancho, 80), principal ? 32 : 25, TextAnchor.MiddleCenter, principal ? Tinta : Color.white, true).text = texto; return b.rectTransform;
            }
            bool inicio = Trazado1.Mapa == 1; // la introducción se vuelve a ver desde el primer nivel
            m.repetir = B("Repetir", inicio ? -240 : -205, inicio ? 140 : 210, false);
            m.verIntro = B("Ver el inicio", inicio ? -72 : 0, 176, false); m.verIntro.gameObject.SetActive(inicio);
            m.seguir = B("Continuar", inicio ? 165 : 110, inicio ? 280 : 400, true);
            p.chispa = Imagen(T, "Chispa", bola, Oro, medio, Vector2.zero, Vector2.one * 20); p.chispa.gameObject.SetActive(false);
            fondo.gameObject.SetActive(false);
        }

        static RectTransform Boton(Transform padre, string texto, float ladoAncla, float x, float alto = 1, float y = -52, float ancho = 136)
        {
            var fondo = new GameObject("Botón " + texto).AddComponent<Image>();
            fondo.transform.SetParent(padre, false);
            fondo.sprite = SpritePanel; fondo.type = Image.Type.Sliced; fondo.color = new Color(.035f, .1f, .11f, .74f);
            RectTransform r = fondo.rectTransform;
            r.anchorMin = r.anchorMax = new Vector2(ladoAncla, alto);
            r.anchoredPosition = new Vector2(x, y);
            r.sizeDelta = new Vector2(ancho, 76);
            Texto(r, "Texto", new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(ancho, 76), 26, TextAnchor.MiddleCenter).text = texto;
            return r;
        }

        static Text Texto(Transform padre, string nombre, Vector2 ancla, Vector2 pos, Vector2 tam, int cuerpo, TextAnchor alinea)
        {
            var t = new GameObject(nombre).AddComponent<Text>();
            t.transform.SetParent(padre, false);
            t.rectTransform.anchorMin = t.rectTransform.anchorMax = ancla;
            t.rectTransform.anchoredPosition = pos;
            t.rectTransform.sizeDelta = tam;
            t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            t.fontSize = cuerpo;
            t.alignment = alinea;
            t.color = Color.white;
            t.raycastTarget = false;
            var contorno = t.gameObject.AddComponent<Outline>(); // se lee encima de la hierba
            contorno.effectColor = new Color(0.02f, 0.08f, 0.05f, 0.9f);
            contorno.effectDistance = new Vector2(1.6f, -1.6f);
            return t;
        }

        // ---------- Materiales y archivos ----------

        static void AjustarImportados()
        {
            foreach (string t in new[] { "detalle", "reflejos" }) AjustarTextura($"{Carpeta}/Texturas/{t}.png", true, TextureWrapMode.Repeat, true);
            foreach (string t in new[] { "brillo", "rayo", "mancha" }) AjustarTextura($"{Carpeta}/Texturas/{t}.png", true, TextureWrapMode.Clamp, false);
            AjustarTextura($"{Carpeta}/Texturas/seta.png", false, TextureWrapMode.Clamp, true);
            AjustarTextura($"{Carpeta}/Texturas/bola.png", false, TextureWrapMode.Repeat, true);
            foreach (string ruta in Directory.GetFiles($"{Carpeta}/Sonidos", "*.wav"))
            {
                var i = (AudioImporter)AssetImporter.GetAtPath(ruta.Replace('\\', '/'));
                AudioImporterSampleSettings a = i.defaultSampleSettings;
                bool largo = ruta.Contains("musica") || ruta.Contains("tension") || ruta.Contains("arroyo") || ruta.Contains("amb_");
                if (a.quality == .45f && a.compressionFormat == AudioCompressionFormat.Vorbis) continue;
                a.compressionFormat = AudioCompressionFormat.Vorbis;
                a.quality = .45f;
                a.loadType = largo ? AudioClipLoadType.CompressedInMemory : AudioClipLoadType.DecompressOnLoad;
                i.defaultSampleSettings = a;
                i.SaveAndReimport();
            }
        }

        public static void AjustarTextura(string ruta, bool gris, TextureWrapMode borde, bool mip)
        {
            var i = (TextureImporter)AssetImporter.GetAtPath(ruta);
            i.textureType = gris ? TextureImporterType.SingleChannel : TextureImporterType.Default;
            if (gris)
            {
                var s = new TextureImporterSettings();
                i.ReadTextureSettings(s);
                s.singleChannelComponent = TextureImporterSingleChannelComponent.Red;
                i.SetTextureSettings(s);
            }
            i.sRGBTexture = !gris;
            i.wrapMode = borde;
            i.mipmapEnabled = mip;
            i.npotScale = TextureImporterNPOTScale.None;
            i.textureCompression = TextureImporterCompression.Uncompressed;
            i.SaveAndReimport();
        }

        static Texture2D Tex(string n) => AssetDatabase.LoadAssetAtPath<Texture2D>($"{Carpeta}/Texturas/{n}.png");

        static void CrearMateriales()
        {
            mColor = Mat("Color", "FFFFFF");
            Bosque.matSolido = Mat("Piedras", "FFFFFF"); Bosque.matSolido.SetFloat("_Sombra", .55f);
            Bosque.matSuelo = Mat("Suelo", "FFFFFF"); Bosque.matSuelo.SetFloat("_Mundo", 1); Bosque.matSuelo.SetTexture("_BaseMap", Tex("detalle"));
            Bosque.matPlantas = Mat("Plantas", "FFFFFF"); Bosque.matPlantas.SetFloat("_Viento", 1); Bosque.matPlantas.SetFloat("_Cull", 0); Bosque.matPlantas.SetFloat("_Sombra", .35f);
            Bosque.matTapa = Mat("HojasQueSeAbren", "FFFFFF"); Bosque.matTapa.CopyPropertiesFromMaterial(Bosque.matPlantas); Bosque.matTapa.SetFloat("_UsaDisolver", 1); Bosque.matTapa.EnableKeyword("_DISOLVER");
            Bosque.matSeta = Mat("Setas", "FFFFFF"); Bosque.matSeta.SetTexture("_BaseMap", Tex("seta")); Bosque.matSeta.SetFloat("_Reflejo", .12f); Bosque.matSeta.SetFloat("_Sombra", .5f);
            mBola = Mat("Bola", "FFFFFF"); mBola.SetTexture("_BaseMap", Tex("bola")); mBola.SetFloat("_Reflejo", .45f);
            mLuz = Mat("Luz", "FFE9A8", 3f); mBlanco = Mat("Blanco", "FFFFFF", 1f); mAzul = Mat("Azul", "39E6FF", 1f); mVerdeSeta = Mat("SetaVerde", "40FFA0", 1f); mRojo = Mat("Rojo", "FF3B4A", 1f);
            mGema = Mat("Gema", "2BFF9E", .55f); mSkin = Mat("SkinSecreta", "FF6BEA", .6f); mEscudo = Mat("Escudo", "7FD8FF", .7f); mFantasma = Mat("Fantasma", "8FA0D8", .35f);
            mBrillo = Lamina("Brillo", "brillo", "FFCF50", .85f); mVerdeBrillo = Lamina("BrilloVerde", "brillo", "40FFB0", .7f); mAzulBrillo = Lamina("BrilloAzul", "brillo", "20C8FF", .8f);
            Bosque.matBrillo = Lamina("BrillosFijos", "brillo", "FFFFFF", 1); Bosque.matRayo = Lamina("RayosDeSol", "rayo", "FFFFFF", 1);
            mNaranja = Mat("Naranja", "FF8A3D", 1.1f); mNaranjaBrillo = Lamina("BrilloNaranja", "brillo", "FF8A3D", .8f); mVeta = Lamina("Veta", "brillo", "4FE0FF", 1.1f); mPiedraOscura = Mat("PiedraOscura", "2F4A4E");
            mRama = Mat("RamaGrande", "FFFFFF"); mRama.SetFloat("_Mundo", 1); mRama.SetTexture("_BaseMap", Tex("detalle")); mRama.SetFloat("_Sombra", .5f);
            mHoja = Mat("HojaPlaneo", "FFFFFF"); mHoja.SetFloat("_Cull", 0); mHoja.SetFloat("_Sombra", .3f); mVetaOro = Lamina("VetaOro", "brillo", "FFC040", 1.1f);
            mSombra = Lamina("MarcaCaida", "mancha", "000000", 1);
            mSombra.color = new Color(0, 0, 0, .72f); mSombra.SetFloat("_Tapa", 1); mSombra.SetFloat("_Destino", (float)BlendMode.OneMinusSrcAlpha); mSombra.renderQueue = 2995;
            Bosque.matAgua = Cargar("Agua", "IntrepidBall/Agua"); Bosque.matAgua.SetTexture("_BaseMap", Tex("reflejos"));
        }

        static Material Cargar(string nombre, string shader)
        {
            string ruta = $"{Carpeta}/Materiales/{nombre}.mat";
            var m = AssetDatabase.LoadAssetAtPath<Material>(ruta);
            var nuevo = new Material(Shader.Find(shader));
            if (m == null) { AssetDatabase.CreateAsset(nuevo, ruta); return nuevo; }
            nuevo.name = m.name;
            EditorUtility.CopySerialized(nuevo, m);
            Object.DestroyImmediate(nuevo);
            return m;
        }

        static Material Mat(string nombre, string color, float brillo = 0f)
        {
            Material m = Cargar(nombre, "IntrepidBall/Bosque");
            ColorUtility.TryParseHtmlString("#" + color, out Color c);
            m.SetColor("_BaseColor", c);
            if (brillo > 0f) { m.SetColor("_EmissionColor", c.linear * brillo); m.SetFloat("_Sombra", 0); }
            return m;
        }

        static Material Lamina(string nombre, string textura, string color, float fuerza)
        {
            Material m = Cargar(nombre, "IntrepidBall/Lamina");
            if (textura != null) m.SetTexture("_BaseMap", Tex(textura));
            Color c = Por(Lin(color), fuerza);
            c.a = 1;
            m.SetColor("_BaseColor", c);
            return m;
        }

        static Mesh CrearAnillo()
        {
            const string ruta = Carpeta + "/Modelos/Anillo.asset";
            var m = AssetDatabase.LoadAssetAtPath<Mesh>(ruta);
            if (m != null) return m;
            const int lados = 32;
            var v = new Vector3[lados * 2];
            var n = new Vector3[lados * 2];
            var t = new int[lados * 6];
            for (int i = 0; i < lados; i++)
            {
                float a = i * Mathf.PI * 2 / lados;
                var d = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a));
                v[i * 2] = d * 0.62f;
                v[i * 2 + 1] = d * 0.85f;
                n[i * 2] = n[i * 2 + 1] = Vector3.up;
                int s = (i + 1) % lados * 2;
                new[] { i * 2, s, i * 2 + 1, i * 2 + 1, s, s + 1 }.CopyTo(t, i * 6);
            }
            m = new Mesh { name = "Anillo", vertices = v, normals = n, triangles = t };
            m.RecalculateBounds();
            AssetDatabase.CreateAsset(m, ruta);
            return m;
        }
    }
}
