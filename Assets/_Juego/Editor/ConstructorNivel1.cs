using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace IntrepidBall.Editor
{
    /// Monta el nivel 1 con formas simples para probar la jugabilidad. Cada tramo tiene su método.
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public static class ConstructorNivel1
    {
        const string Carpeta = "Assets/_Juego";
        public const string Escena = Carpeta + "/Escenas/Nivel01_Bosque.unity";

        static Transform grupo;
        static GameObject tapaSkin, tapaGema;
        static Mesh cono;
        static Material mSuelo, mSueloAlto, mSeto, mTronco, mCopa, mCopaClara, mBola, mLuz, mSaltador, mEnemigo,
            mEspino, mFlotador, mPuerta, mFragil, mGema, mSkin, mEscudo, mMeta, mControl, mPlaca, mPlacaSi, mSombra, mFantasma, mFondo;

        [MenuItem("IntrepidBall/Reconstruir nivel 1")]
        static void DesdeMenu()
        {
            if (EditorUtility.DisplayDialog("Reconstruir nivel 1",
                "Se vuelve a crear la escena desde cero. Perderás los cambios que hayas hecho a mano en ella.",
                "Reconstruir", "Cancelar")) Construir();
        }

        public static void Construir()
        {
            if (SceneManager.GetActiveScene().isDirty)
                throw new System.InvalidOperationException("La escena abierta tiene cambios sin guardar.");
            foreach (string c in new[] { "Escenas", "Materiales", "Modelos" })
                Directory.CreateDirectory($"{Carpeta}/{c}");
            AssetDatabase.Refresh();

            Scene escena = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            CrearMateriales();
            CrearCono();

            Bola bola = CrearJugador(out EsferaLuz esfera, out GameObject escudo);
            CrearAmbiente(bola);
            Marcador marcador = CrearMarcador();

            var juego = new GameObject("Juego").AddComponent<Juego>();
            juego.bola = bola;
            juego.esfera = esfera;
            juego.escudoVisual = escudo;
            juego.marcador = marcador;
            juego.camara = Object.FindAnyObjectByType<CamaraCenital>();
            var fantasma = juego.gameObject.AddComponent<Fantasma>();
            fantasma.visual = Forma(PrimitiveType.Sphere, "Fantasma", Vector3.zero, Vector3.one * 0.7f, mFantasma, false).transform;
            fantasma.visual.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.Off;

            tapaSkin = new GameObject("Árboles que tapan la skin");
            tapaGema = new GameObject("Árboles que tapan la gema");
            Inicio();
            Plataforma();
            ArenaSaltones();
            ArenaEspinos();
            Puzzle();
            RetoGema();
            VueloYMeta();
            Arboles();

            EditorSceneManager.SaveScene(escena, Escena);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(Escena, true) };
            AssetDatabase.SaveAssets();
        }

        // ---------- Tramos del nivel ----------

        static void Inicio()
        {
            Grupo("1 Inicio y saltos");
            Suelo(0, 0, -4, 20, 11);
            Suelo(0, 0, 22.5f, 28, 8);
            Suelo(0, 0, 31, 43.5f, 10);
            Cartel(0, 0, 3, "Muévete con WASD o flechas. Salta con espacio o clic", 12, "Inclina para rodar y toca para saltar");
            Luz(-3, 0.6f, 8); Luz(3, 0.6f, 13); Luz(0, 0.6f, 18); Luz(0, 1.5f, 29.5f); Luz(0, 0.6f, 35);
            Control(0, 0, 32.5f, 10);
            Saltador(0, 0, 39.5f, 4.5f);
        }

        static void Plataforma()
        {
            Grupo("2 Plataforma alta y skin secreta");
            Suelo(0, 3, 43.5f, 56, 9, mSueloAlto);
            Luz(0, 3.6f, 47);
            Luz(-3.7f, 3.6f, 50); // pista: junto al borde izquierdo
            Revelar(new Vector3(-3.4f, 4, 50), new Vector3(2.6f, 3, 6), "2b Ruta de la skin (oculta)", tapaSkin);
            Flotador(-7.8f, 3f, 50); Flotador(-12.8f, 3f, 50);
            Suelo(-18, 3, 47.5f, 52.5f, 5, mSueloAlto);
            Coger(TipoColeccionable.SkinSecreta, -18, 3.8f, 49, mSkin, 0.8f);
            Regreso(-18, 3, 51.5f, new Vector3(0, 3.7f, 49));
        }

        static void ArenaSaltones()
        {
            Grupo("3 Saltones: písalos");
            Suelo(0, 0, 56, 82, 11);
            Seto(-5.5f, 56, 130); Seto(5.5f, 56, 118); Seto(5.5f, 121, 130);
            Control(0, 0, 58, 11);
            Cartel(0, 0, 60, "Salta encima de los saltones para vencerlos");
            var zona = new Rect(-4.3f, 63, 8.6f, 16);
            Puerta p = Puerta(81);
            p.enemigos = new[]
            {
                Perseguidor(TipoEnemigo.Salton, -3, 68, zona),
                Perseguidor(TipoEnemigo.Salton, 3, 72, zona),
                Perseguidor(TipoEnemigo.Salton, 0, 77, zona)
            };
            Luz(-4, 0.6f, 66); Luz(4, 0.6f, 72); Luz(0, 0.6f, 78.5f);
        }

        static void ArenaEspinos()
        {
            Grupo("4 Espinos: usa la esfera");
            Suelo(0, 0, 82, 108, 11);
            Control(0, 0, 83.5f, 11);
            Aro(0, 87, mLuz, TipoZona.EsferaSi);
            Cartel(0, 0, 86, "Los espinos no se pisan: acércales la esfera de luz");
            var zona = new Rect(-4.2f, 92, 8.4f, 12);
            Puerta p = Puerta(107);
            p.enemigos = new[]
            {
                Perseguidor(TipoEnemigo.Espino, -3, 97, zona),
                Perseguidor(TipoEnemigo.Espino, 3, 99, zona),
                Perseguidor(TipoEnemigo.Espino, 0, 103, zona)
            };
            Luz(-4, 0.6f, 94); Luz(4, 0.6f, 102);
        }

        static void Puzzle()
        {
            Grupo("5 Puzzle de los troncos");
            Suelo(0, 0, 108, 134, 11);
            Control(0, 0, 109.5f, 11);
            Zona(TipoZona.EsferaNo, new Vector3(0, 1, 108.6f), new Vector3(14, 3, 0.6f));
            Coger(TipoColeccionable.Escudo, 0, 0.7f, 111.5f, mEscudo, 0.6f);
            Cartel(0, 0, 112.5f, "Cuatro placas, cuatro troncos... ¿en qué orden?");
            Luz(0, 0.6f, 117.5f);
            // Dentro del puzzle la cámara enseña la sala entera.
            Zona(TipoZona.Sala, new Vector3(0, 2, 119.7f), new Vector3(11, 5, 19));

            var puzzle = new GameObject("Puzzle").AddComponent<PuzzleOrden>();
            puzzle.transform.SetParent(grupo);
            puzzle.apagada = mPlaca;
            puzzle.encendida = mPlacaSi;
            puzzle.puerta = Puerta(129);
            puzzle.placas = new[]
            {
                Placa(puzzle, 2.6f, 123.5f, 0.6f),
                Placa(puzzle, -2.6f, 115, 1.3f),
                Placa(puzzle, 2.6f, 115, 2.1f),
                Placa(puzzle, -2.6f, 123.5f, 3f)
            };
        }

        static void RetoGema()
        {
            Grupo("6 Ruta oculta y reto de la gema");
            // Hojas sin choque que tapan el hueco del seto; una luz asoma como pista.
            for (int i = 0; i < 4; i++)
                Forma(PrimitiveType.Cube, "Hojas falsas", new Vector3(5.5f, 0.8f, 118.4f + i * 0.75f), new Vector3(1.1f, 1.5f, 0.8f), mCopa, false);
            Suelo(7.7f, 0, 118, 121, 3.4f, mSeto);
            Luz(5.4f, 1.5f, 119.5f);
            Cartel(8.4f, 0, 119.5f, "Has encontrado una ruta oculta. ¡No te pares!", 2);

            // El resto del reto no aparece hasta cruzar las hojas: así no se ve desde el camino.
            Revelar(new Vector3(6.9f, 1, 119.5f), new Vector3(1.5f, 3, 3), "6b Reto de la gema (oculto)", tapaGema);
            Loseta(12.4f, 119.5f); Loseta(13.4f, 123.6f); Loseta(11.6f, 127.4f); Loseta(13.6f, 131.2f); Loseta(12, 135);
            Suelo(12.5f, 0, 138, 147, 9);
            GameObject barra = Forma(PrimitiveType.Cube, "Barra giratoria", new Vector3(12.5f, 0.45f, 142), new Vector3(8, 0.35f, 0.35f), mEspino, true);
            barra.GetComponent<Collider>().isTrigger = true;
            barra.AddComponent<Rigidbody>().isKinematic = true;
            barra.AddComponent<Giro>();
            barra.AddComponent<Zona>().tipo = TipoZona.Peligro;
            Saltador(12.5f, 0, 145.6f, 4.8f);
            Suelo(12.5f, 3.4f, 150, 154, 4, mSueloAlto);
            Coger(TipoColeccionable.Gema, 12.5f, 4.4f, 151.6f, mGema, 0.9f);
            Regreso(13.6f, 3.4f, 153.2f, new Vector3(3, 0.7f, 119.5f));
        }

        static void VueloYMeta()
        {
            Grupo("7 Vuelo sobre flotadores y meta");
            Control(0, 0, 131, 11);
            Cartel(0, 0, 131.5f, "Rebota de flotador en flotador");
            Flotador(0, 0.2f, 138); Flotador(1.5f, 0.2f, 144); Flotador(-1, 0.2f, 150);
            Luz(0.7f, 2.6f, 141); Luz(0.2f, 2.6f, 147);
            Suelo(0, 0, 154, 172, 10);
            Luz(0, 0.6f, 159);
            Aro(0, 166, mMeta, TipoZona.Meta);
        }

        static void Arboles()
        {
            Grupo("Árboles");
            Transform fijos = grupo;
            var azar = new System.Random(7);
            float Al(float a, float b) => a + (float)azar.NextDouble() * (b - a);
            for (int lado = -1; lado <= 1; lado += 2)
                for (float z = -8; z < 178; z += 3.2f)
                    for (int fila = 0; fila < 2; fila++)
                    {
                        float x = lado * (10.5f + fila * 5f + Al(-1.2f, 1.2f)), pz = z + Al(-1f, 1f), alto = Al(7.5f, 9.5f);
                        // Donde hay una ruta oculta, los árboles la tapan y desaparecen al descubrirla.
                        grupo = fijos;
                        if (x < 0 && pz > 43 && pz < 57) grupo = tapaSkin.transform;
                        if (x > 0 && pz > 108 && pz < 158)
                        {
                            if (fila == 0 && pz > 116 && pz < 123) continue; // deja ver la luz de la pista
                            grupo = tapaGema.transform;
                        }
                        Forma(PrimitiveType.Cylinder, "Tronco", new Vector3(x, -7 + alto * 0.2f, pz), new Vector3(0.6f, alto * 0.2f, 0.6f), mTronco, false).isStatic = true;
                        Cono(new Vector3(x, -7 + alto * 0.3f, pz), new Vector3(3.4f, alto * 0.55f, 3.4f), mCopa);
                        Cono(new Vector3(x, -7 + alto * 0.62f, pz), new Vector3(2.4f, alto * 0.42f, 2.4f), mCopaClara);
                    }
            grupo = fijos;
            Forma(PrimitiveType.Cube, "Fondo del bosque", new Vector3(5, -7.5f, 85), new Vector3(140, 1, 240), mFondo, false);
        }

        // ---------- Piezas ----------

        static void Grupo(string nombre) => grupo = new GameObject(nombre).transform;

        static GameObject Forma(PrimitiveType tipo, string nombre, Vector3 pos, Vector3 escala, Material m, bool choque)
        {
            GameObject g = GameObject.CreatePrimitive(tipo);
            g.name = nombre;
            if (!choque) Object.DestroyImmediate(g.GetComponent<Collider>());
            g.transform.SetParent(grupo);
            g.transform.position = pos;
            g.transform.localScale = escala;
            g.GetComponent<Renderer>().sharedMaterial = m;
            return g;
        }

        static void Cono(Vector3 pos, Vector3 escala, Material m)
        {
            GameObject g = Forma(PrimitiveType.Cube, "Copa", pos, escala, m, false);
            g.GetComponent<MeshFilter>().sharedMesh = cono;
            g.isStatic = true; // se dibujan juntos: menos trabajo para el móvil
        }

        static void Suelo(float x, float arriba, float z0, float z1, float ancho, Material m = null)
        {
            const float grosor = 1f;
            GameObject g = Forma(PrimitiveType.Cube, "Suelo", new Vector3(x, arriba - grosor / 2, (z0 + z1) / 2),
                new Vector3(ancho, grosor, z1 - z0), m != null ? m : mSuelo, true);
            g.isStatic = true;
            if (arriba <= 0) return;
            // Base de la plataforma alta: la hace leerse como un bloque.
            Forma(PrimitiveType.Cube, "Base", new Vector3(x, (arriba - grosor) / 2 - 0.5f, (z0 + z1) / 2),
                new Vector3(ancho - 0.3f, arriba, z1 - z0 - 0.05f), mSuelo, true).isStatic = true;
        }

        static void Seto(float x, float z0, float z1)
        {
            float c = (z0 + z1) / 2, largo = z1 - z0;
            Forma(PrimitiveType.Cube, "Seto", new Vector3(x, 0.7f, c), new Vector3(1, 1.4f, largo), mSeto, false).isStatic = true;
            Muro("Tope del seto", new Vector3(x, 4, c), new Vector3(1, 10, largo));
        }

        static void Muro(string nombre, Vector3 pos, Vector3 tam)
        {
            var g = new GameObject(nombre);
            g.transform.SetParent(grupo);
            g.transform.position = pos;
            g.AddComponent<BoxCollider>().size = tam;
        }

        static Puerta Puerta(float z)
        {
            GameObject g = Forma(PrimitiveType.Cube, "Puerta", new Vector3(0, 0.9f, z), new Vector3(10, 1.8f, 0.8f), mPuerta, true);
            // El choque es más alto que lo que se ve, para que no se pueda saltar por encima.
            var c = g.GetComponent<BoxCollider>();
            c.size = new Vector3(1, 6, 1);
            c.center = new Vector3(0, 2.4f, 0);
            return g.AddComponent<Puerta>();
        }

        static Zona Zona(TipoZona tipo, Vector3 pos, Vector3 tam)
        {
            var g = new GameObject(tipo.ToString());
            g.transform.SetParent(grupo);
            g.transform.position = pos;
            var c = g.AddComponent<BoxCollider>();
            c.isTrigger = true;
            c.size = tam;
            var z = g.AddComponent<Zona>();
            z.tipo = tipo;
            return z;
        }

        /// Crea la zona que descubre una ruta y deja abierto el grupo donde se colocan sus piezas.
        static void Revelar(Vector3 pos, Vector3 tam, string nombre, GameObject tapa)
        {
            Zona z = Zona(TipoZona.Revelar, pos, tam);
            z.tapa = tapa;
            Grupo(nombre);
            z.oculto = grupo.gameObject;
        }

        static void Control(float x, float y, float z, float ancho)
        {
            Zona(TipoZona.PuntoDeControl, new Vector3(x, y + 2, z), new Vector3(ancho, 5, 0.8f)).destino = new Vector3(x, y + 0.7f, z);
            Forma(PrimitiveType.Cube, "Línea de control", new Vector3(x, y + 0.02f, z), new Vector3(ancho - 1.2f, 0.04f, 0.2f), mControl, false);
        }

        static void Cartel(float x, float y, float z, string texto, float ancho = 12, string textoMovil = "")
        {
            Zona c = Zona(TipoZona.Cartel, new Vector3(x, y + 2, z), new Vector3(ancho, 5, 1));
            c.texto = texto;
            c.textoMovil = textoMovil;
        }

        static void Saltador(float x, float y, float z, float altura)
        {
            Zona(TipoZona.Saltador, new Vector3(x, y + 0.45f, z), new Vector3(1.9f, 0.7f, 1.9f)).altura = altura;
            Forma(PrimitiveType.Cylinder, "Saltador", new Vector3(x, y + 0.08f, z), new Vector3(2.6f, 0.08f, 2.6f), mSaltador, false);
            Forma(PrimitiveType.Cylinder, "Centro", new Vector3(x, y + 0.13f, z), new Vector3(1.5f, 0.08f, 1.5f), mSuelo, false);
        }

        static void Regreso(float x, float y, float z, Vector3 destino)
        {
            Zona(TipoZona.Regreso, new Vector3(x, y + 0.5f, z), new Vector3(1, 1, 1)).destino = destino;
            Forma(PrimitiveType.Cylinder, "Regreso", new Vector3(x, y + 0.05f, z), new Vector3(1.5f, 0.05f, 1.5f), mMeta, false);
        }

        static void Aro(float x, float z, Material m, TipoZona tipo)
        {
            Zona(tipo, new Vector3(x, 1, z), new Vector3(3, 3, 3));
            Forma(PrimitiveType.Cylinder, "Aro", new Vector3(x, 0.04f, z), new Vector3(3.6f, 0.04f, 3.6f), m, false);
            Forma(PrimitiveType.Cylinder, "Aro centro", new Vector3(x, 0.07f, z), new Vector3(2.9f, 0.04f, 2.9f), mSuelo, false);
        }

        static void Luz(float x, float y, float z) => Coger(TipoColeccionable.Luz, x, y, z, mLuz, 0.38f);

        static void Coger(TipoColeccionable tipo, float x, float y, float z, Material m, float tam)
        {
            var g = new GameObject(tipo.ToString());
            g.transform.SetParent(grupo);
            g.transform.position = new Vector3(x, y, z);
            var c = g.AddComponent<SphereCollider>();
            c.isTrigger = true;
            c.radius = 0.6f;
            GameObject v = Forma(PrimitiveType.Cube, "Visual", g.transform.position, Vector3.one * tam, m, false);
            v.transform.SetParent(g.transform);
            v.transform.rotation = Quaternion.Euler(45, 0, 35);
            var col = g.AddComponent<Coleccionable>();
            col.tipo = tipo;
            col.visual = v.transform;
        }

        static Enemigo CrearEnemigo(TipoEnemigo tipo, Vector3 pos, float radio)
        {
            var g = new GameObject(tipo.ToString());
            g.transform.SetParent(grupo);
            g.transform.position = pos;
            var c = g.AddComponent<SphereCollider>();
            c.isTrigger = true;
            c.radius = radio;
            g.AddComponent<Rigidbody>().isKinematic = true;
            var v = new GameObject("Visual").transform;
            v.SetParent(g.transform, false);
            var e = g.AddComponent<Enemigo>();
            e.tipo = tipo;
            e.visual = v;
            return e;
        }

        static void Trozo(Enemigo e, PrimitiveType tipo, Vector3 pos, Vector3 escala, Material m, Quaternion giro = default)
        {
            GameObject g = Forma(tipo, "Forma", Vector3.zero, Vector3.one, m, false);
            g.transform.SetParent(e.visual, false);
            g.transform.localPosition = pos;
            g.transform.localRotation = giro == default ? Quaternion.identity : giro;
            g.transform.localScale = escala;
        }

        static Enemigo Perseguidor(TipoEnemigo tipo, float x, float z, Rect zona)
        {
            Enemigo e = CrearEnemigo(tipo, new Vector3(x, 0.6f, z), 0.6f);
            e.zonaMin = zona.min;
            e.zonaMax = zona.max;
            if (tipo == TipoEnemigo.Salton)
            {
                e.velocidad = 3f;
                Trozo(e, PrimitiveType.Cube, Vector3.zero, new Vector3(1.1f, 0.9f, 1.1f), mEnemigo);
                Trozo(e, PrimitiveType.Cylinder, Vector3.up * 0.48f, new Vector3(0.7f, 0.06f, 0.7f), mSaltador);
            }
            else
            {
                e.velocidad = 2.6f;
                e.vida = 2;
                Trozo(e, PrimitiveType.Sphere, Vector3.zero, Vector3.one * 0.8f, mEspino);
                for (int i = 0; i < 6; i++)
                    Trozo(e, PrimitiveType.Cube, Vector3.zero, new Vector3(1.6f, 0.14f, 0.14f), mEspino, Quaternion.Euler(0, i * 60, i % 2 == 0 ? 35 : -35));
            }
            return e;
        }

        static void Flotador(float x, float y, float z)
        {
            Enemigo e = CrearEnemigo(TipoEnemigo.Flotador, new Vector3(x, y, z), 0.9f);
            e.alturaRebote = 4f;
            Trozo(e, PrimitiveType.Sphere, Vector3.zero, new Vector3(1.7f, 1f, 1.7f), mFlotador);
            Trozo(e, PrimitiveType.Cylinder, Vector3.up * 0.5f, new Vector3(0.8f, 0.05f, 0.8f), mSaltador);
        }

        static Placa Placa(PuzzleOrden puzzle, float x, float z, float tronco)
        {
            GameObject g = Forma(PrimitiveType.Cylinder, "Placa", new Vector3(x, 0.05f, z), new Vector3(2.2f, 0.05f, 2.2f), mPlaca, false);
            Zona t = Zona(TipoZona.Cartel, new Vector3(x, 0.6f, z), new Vector3(1.5f, 1, 1.5f));
            GameObject zona = t.gameObject;
            Object.DestroyImmediate(t);
            zona.name = "Zona de placa";
            var p = zona.AddComponent<Placa>();
            p.puzzle = puzzle;
            p.pintura = g.GetComponent<Renderer>();
            Forma(PrimitiveType.Cylinder, "Tronco pista", new Vector3(x + Mathf.Sign(x) * 1.75f, tronco / 2, z), new Vector3(0.9f, tronco / 2, 0.9f), mTronco, true);
            return p;
        }

        static void Loseta(float x, float z) =>
            Forma(PrimitiveType.Cube, "Loseta frágil", new Vector3(x, -0.2f, z), new Vector3(2.2f, 0.4f, 2.2f), mFragil, true).AddComponent<LosetaFragil>();

        // ---------- Jugador, cámara e interfaz ----------

        static Bola CrearJugador(out EsferaLuz esfera, out GameObject escudo)
        {
            grupo = null;
            var g = new GameObject("Bola") { layer = 2, tag = "Player" };
            g.transform.position = new Vector3(0, 0.6f, 0);
            var rb = g.AddComponent<Rigidbody>();
            rb.useGravity = false;
            rb.freezeRotation = true;
            rb.interpolation = RigidbodyInterpolation.Interpolate;
            rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
            var col = g.AddComponent<SphereCollider>();
            col.radius = Bola.Radio;
            string ruta = Carpeta + "/Materiales/SinRoce.physicMaterial";
            var roce = AssetDatabase.LoadAssetAtPath<PhysicsMaterial>(ruta);
            if (roce == null)
            {
                roce = new PhysicsMaterial
                {
                    dynamicFriction = 0, staticFriction = 0, bounciness = 0,
                    frictionCombine = PhysicsMaterialCombine.Minimum, bounceCombine = PhysicsMaterialCombine.Minimum
                };
                AssetDatabase.CreateAsset(roce, ruta);
            }
            col.sharedMaterial = roce;

            var bola = g.AddComponent<Bola>();
            g.AddComponent<EntradaJugador>();
            var visual = new GameObject("Visual (aquí irán las skins)").transform;
            visual.SetParent(g.transform, false);
            bola.visual = visual;
            Hijo(PrimitiveType.Sphere, visual, Vector3.one, mBola);
            Hijo(PrimitiveType.Cylinder, visual, new Vector3(1.02f, 0.06f, 1.02f), mLuz);

            escudo = Hijo(PrimitiveType.Cylinder, g.transform, new Vector3(1.55f, 0.02f, 1.55f), mEscudo);
            escudo.name = "Escudo";
            bola.escudo = escudo.transform;
            foreach (Renderer r in g.GetComponentsInChildren<Renderer>()) r.shadowCastingMode = ShadowCastingMode.Off;
            escudo.transform.localPosition = Vector3.down * 0.4f;

            var estela = g.AddComponent<TrailRenderer>();
            estela.time = 0.35f;
            estela.startWidth = 0.6f;
            estela.endWidth = 0f;
            estela.sharedMaterial = mLuz;
            estela.shadowCastingMode = ShadowCastingMode.Off;
            bola.estela = estela;

            GameObject sombra = Forma(PrimitiveType.Cylinder, "Marca de caída", Vector3.zero, new Vector3(0.95f, 0.01f, 0.95f), mSombra, false);
            sombra.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.Off;
            bola.sombra = sombra.transform;

            var caida = new GameObject("Aro de caída").AddComponent<AroCaida>();
            caida.gameObject.AddComponent<MeshFilter>().sharedMesh = CrearAnillo();
            caida.aro = caida.gameObject.AddComponent<MeshRenderer>();
            caida.aro.shadowCastingMode = ShadowCastingMode.Off;
            caida.aro.sharedMaterial = mMeta;
            caida.bola = bola;
            caida.enSuelo = mMeta;
            caida.enEnemigo = mSaltador;
            caida.enVacio = mEspino;

            esfera = new GameObject("Esfera de luz").AddComponent<EsferaLuz>();
            esfera.bola = bola;
            GameObject luz = Forma(PrimitiveType.Sphere, "Luz", Vector3.zero, Vector3.one * 0.7f, mLuz, false);
            luz.transform.SetParent(esfera.transform);
            var cola = luz.AddComponent<TrailRenderer>();
            cola.time = 0.22f;
            cola.startWidth = 0.5f;
            cola.endWidth = 0f;
            cola.sharedMaterial = mLuz;
            cola.shadowCastingMode = ShadowCastingMode.Off;
            esfera.luz = luz.transform;
            return bola;
        }

        static GameObject Hijo(PrimitiveType tipo, Transform padre, Vector3 escala, Material m)
        {
            GameObject g = Forma(tipo, "Forma", Vector3.zero, Vector3.one, m, false);
            g.transform.SetParent(padre, false);
            g.transform.localScale = escala;
            return g;
        }

        static void CrearAmbiente(Bola bola)
        {
            var cam = new GameObject("Cámara") { tag = "MainCamera" }.AddComponent<Camera>();
            cam.farClipPlane = 80;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = Hex("0B1A24");
            cam.gameObject.AddComponent<AudioListener>();
            cam.GetUniversalAdditionalCameraData().renderPostProcessing = true;
            cam.gameObject.AddComponent<CamaraCenital>().bola = bola;
            cam.transform.SetPositionAndRotation(new Vector3(0, 19, -7), Quaternion.Euler(83, 0, 0));

            var sol = new GameObject("Luz principal").AddComponent<Light>();
            sol.type = LightType.Directional;
            sol.color = Hex("FFE9C9");
            sol.intensity = 1.3f;
            sol.shadows = LightShadows.Soft;
            sol.transform.rotation = Quaternion.Euler(68, -35, 0);
            RenderSettings.sun = sol;
            RenderSettings.skybox = null;
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = Hex("5A7391");

            var vol = new GameObject("Efectos de imagen").AddComponent<Volume>();
            vol.sharedProfile = AssetDatabase.LoadAssetAtPath<VolumeProfile>("Assets/Settings/SampleSceneProfile.asset");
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

            var panel = new GameObject("Panel final", typeof(RectTransform));
            panel.transform.SetParent(g.transform, false);
            var r = (RectTransform)panel.transform;
            r.anchorMin = Vector2.zero;
            r.anchorMax = Vector2.one;
            r.offsetMin = r.offsetMax = Vector2.zero;
            panel.AddComponent<Image>().color = new Color(0.02f, 0.05f, 0.09f, 0.88f);
            m.final = Texto(panel.transform, "Texto", new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(700, 640), 25, TextAnchor.MiddleCenter);
            m.panelFinal = panel;
            panel.SetActive(false);
            return m;
        }

        static RectTransform Boton(Transform padre, string texto, float ladoAncla, float x)
        {
            var fondo = new GameObject("Botón " + texto).AddComponent<Image>();
            fondo.transform.SetParent(padre, false);
            fondo.color = new Color(0.02f, 0.05f, 0.09f, 0.6f);
            RectTransform r = fondo.rectTransform;
            r.anchorMin = r.anchorMax = new Vector2(ladoAncla, 1);
            r.anchoredPosition = new Vector2(x, -52);
            r.sizeDelta = new Vector2(136, 76);
            Texto(r, "Texto", new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(136, 76), 26, TextAnchor.MiddleCenter).text = texto;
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
            t.gameObject.AddComponent<Shadow>().effectColor = new Color(0, 0, 0, 0.8f);
            return t;
        }

        // ---------- Materiales y modelos ----------

        static void CrearMateriales()
        {
            mSuelo = Mat("Suelo", "3E6B4F"); mSueloAlto = Mat("SueloAlto", "5B8F5E");
            mSeto = Mat("Seto", "1F4A38"); mTronco = Mat("Tronco", "8A5A3C");
            mCopa = Mat("Copa", "1D5140"); mCopaClara = Mat("CopaClara", "2C7053");
            mFondo = Mat("Fondo", "10252B"); mSombra = Mat("MarcaCaida", "14261F");
            mBola = Mat("Bola", "F2F6FF", 0.15f); mFantasma = Mat("Fantasma", "6E7FB8", 0.5f);
            mLuz = Mat("Luz", "FFD75A", 1.6f); mSaltador = Mat("Saltador", "39E6FF", 1.2f);
            mEnemigo = Mat("Salton", "FF8A3D", 0.4f); mEspino = Mat("Espino", "FF3B6B", 0.8f);
            mFlotador = Mat("Flotador", "8C7BFF", 0.6f); mPuerta = Mat("Puerta", "C24BFF", 0.7f);
            mFragil = Mat("LosetaFragil", "C9A66B"); mGema = Mat("Gema", "2BFF9E", 1.6f);
            mSkin = Mat("SkinSecreta", "FF6BEA", 1.4f); mEscudo = Mat("Escudo", "4DA3FF", 1.1f);
            mMeta = Mat("Meta", "FFFFFF", 1.3f); mControl = Mat("Control", "A8FFCB", 0.6f);
            mPlaca = Mat("PlacaApagada", "4A5568"); mPlacaSi = Mat("PlacaEncendida", "7CFFB2", 1.3f);
        }

        static Color Hex(string h)
        {
            ColorUtility.TryParseHtmlString("#" + h, out Color c);
            return c;
        }

        static Material Mat(string nombre, string color, float brillo = 0f)
        {
            string ruta = $"{Carpeta}/Materiales/{nombre}.mat";
            var m = AssetDatabase.LoadAssetAtPath<Material>(ruta);
            if (m == null)
            {
                m = new Material(Shader.Find("Universal Render Pipeline/Simple Lit"));
                AssetDatabase.CreateAsset(m, ruta);
            }
            Color c = Hex(color);
            m.SetColor("_BaseColor", c);
            m.SetColor("_SpecColor", Color.black);
            m.enableInstancing = true;
            if (brillo > 0f)
            {
                m.EnableKeyword("_EMISSION");
                m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None;
                m.SetColor("_EmissionColor", c.linear * brillo);
            }
            EditorUtility.SetDirty(m);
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

        /// Cono de caras planas, de base 1 y altura 1, con el origen en la base.
        static void CrearCono()
        {
            const string ruta = Carpeta + "/Modelos/Cono.asset";
            cono = AssetDatabase.LoadAssetAtPath<Mesh>(ruta);
            if (cono != null) return;
            const int lados = 7;
            var v = new List<Vector3>();
            for (int i = 0; i < lados; i++)
            {
                float a = i * Mathf.PI * 2 / lados, b = (i + 1) * Mathf.PI * 2 / lados;
                var pa = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a)) * 0.5f;
                var pb = new Vector3(Mathf.Cos(b), 0, Mathf.Sin(b)) * 0.5f;
                v.AddRange(new[] { pa, Vector3.up, pb });
            }
            var t = new int[v.Count];
            for (int i = 0; i < t.Length; i++) t[i] = i;
            cono = new Mesh { name = "Cono" };
            cono.SetVertices(v);
            cono.SetTriangles(t, 0);
            cono.RecalculateNormals();
            cono.RecalculateBounds();
            AssetDatabase.CreateAsset(cono, ruta);
        }
    }
}
