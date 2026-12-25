using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using static IntrepidBall.Editor.Malla;
using M = IntrepidBall.Editor.Bosque.M;

namespace IntrepidBall.Editor
{
    /// Piezas que comparten la introducción, el nivel 1 y las copas: el ciervo, la hoja y los árboles que caen.
    public static partial class ConstructorNivel1
    {
        const string NombreCopas = "Nivel02_Copas";
        const string EscenaArranque = Carpeta + "/Escenas/Arranque.unity";
        const string EscenaIntro = Carpeta + "/Escenas/" + Introduccion.Escena + ".unity";
        const string EscenaCopas = Carpeta + "/Escenas/" + NombreCopas + ".unity";
        /// En el orden en que van en el juego. La primera es la que se abre.
        public static readonly string[] Escenas = { EscenaArranque, EscenaMapa, EscenaIntro, Escena, EscenaCopas, EscenaSavia, EscenaJefe };

        [MenuItem("IntrepidBall/Borrar progreso (vuelve a salir la introducción)")]
        static void BorrarProgreso()
        {
            if (EditorUtility.DisplayDialog("Borrar progreso", "Se borran récords, estrellas, secretos y la marca de haber visto la introducción. Solo en este ordenador.", "Borrar", "Cancelar"))
                PlayerPrefs.DeleteAll();
        }

        // ---------- Ciervo ----------

        /// fase: cuántas zarzas lleva encima (0 sano, 3 casi cubierto).
        static Ciervo CrearCiervo(Vector3 p, float giro, int fase)
        {
            GameObject g = Vacio("Ciervo guardián", p);
            g.transform.rotation = Quaternion.Euler(0, giro, 0);
            g.transform.localScale = Vector3.one * 1.45f;
            Color pelo = Lin("A5662F"), lomo = Lin("6B3D20"), crema = Lin("F0DDB4"), oscuro = Lin("2A1A12"), musgo = Lin("7FA33C");
            Color Pelaje(Vector3 q, Vector3 n, Color c)
            {
                Color r = Color.Lerp(crema, Color.Lerp(pelo, lomo, Ss(.55f, .95f, n.y + (Fb(q.x * 4 + 9, q.z * 4 + 9) - .5f) * .6f)), Ss(-.75f, -.1f, n.y));
                // motas claras a los lados del lomo
                float mota = Hs(Mathf.Floor(q.x * 7 + 30), Mathf.Floor(q.z * 7 + 30)); var dentro = new Vector2(Mathf.Repeat(q.x * 7 + 30, 1) - .5f, Mathf.Repeat(q.z * 7 + 30, 1) - .5f);
                return Por(mota > .62f && dentro.magnitude < .34f && n.y > .15f ? crema : r, .72f + .4f * Ss(.6f, 1.6f, q.y));
            }

            var c = g.AddComponent<Ciervo>();
            c.cuerpo = new GameObject("Cuerpo").transform; c.cuerpo.SetParent(g.transform, false);
            Malla m;
            if (Nuevos.Activo)
            {
                var piel = new GameObject("Piel"); piel.transform.SetParent(c.cuerpo, false); Transform[] h = Nuevos.Piel(piel, c.cuerpo, "ciervo", Nuevos.ciervo);
                c.huesos = h; c.cuello = h[2]; c.patas = new[] { h[5], h[8], h[11], h[14] };
            }
            else
            {
            m = new Malla();
            m.Esfera(new Vector3(0, 1.3f, .45f), new Vector3(.37f, .44f, .55f), pelo, 16, 11); m.Esfera(new Vector3(0, 1.25f, -.1f), new Vector3(.34f, .38f, .75f), pelo, 16, 11); m.Esfera(new Vector3(0, 1.32f, -.66f), new Vector3(.36f, .4f, .45f), pelo, 16, 11);
            m.Pintar(Pelaje);
            m.Esfera(new Vector3(0, 1.36f, -1.09f), new Vector3(.12f, .17f, .17f), crema, 8, 6);
            // Crin de musgo y hojas: es parte del bosque
            for (int i = 0; i < 11; i++) { float z = .75f - i * .135f; m.Esfera(new Vector3((Hs(i, 3) - .5f) * .14f, 1.68f - .05f * Mathf.Abs(i - 4) * .3f, z), new Vector3(.15f, .08f, .13f), Por(musgo, .8f + .4f * Hs(i, 8)), 7, 5); }
            Bosque.Objeto("Tronco", c.cuerpo, m.Guardar("CiervoCuerpo"), mColor);

            c.cuello = new GameObject("Cuello").transform; c.cuello.SetParent(c.cuerpo, false); c.cuello.localPosition = new Vector3(0, 1.46f, .78f);
            m = new Malla();
            m.Tubo(new[] { new Vector3(0, -.12f, -.12f), new Vector3(0, .22f, .16f), new Vector3(0, .52f, .3f), new Vector3(0, .72f, .42f) }, .29f, .15f, 11, pelo, false, .05f);
            m.Esfera(new Vector3(0, .78f, .55f), new Vector3(.17f, .17f, .25f), pelo, 12, 8); m.Esfera(new Vector3(0, .7f, .82f), new Vector3(.105f, .1f, .2f), pelo, 10, 7);
            m.Pintar((q, n, k) => Por(Color.Lerp(crema, Color.Lerp(pelo, lomo, Ss(.5f, .95f, n.y)), Ss(-.6f, 0, n.y)), .85f + .25f * q.y));
            for (int i = 0; i < 5; i++) m.Esfera(new Vector3((Hs(i, 5) - .5f) * .12f, .1f + i * .13f, -.17f + i * .085f), new Vector3(.14f, .08f, .11f), Por(musgo, .8f + .4f * Hs(i, 9)), 7, 5);
            m.Esfera(new Vector3(0, .72f, 1.0f), new Vector3(.06f, .05f, .05f), oscuro, 7, 5);
            Color asta = Lin("F2E2B8"), base1 = Lin("8A6A42");
            foreach (int l in new[] { -1, 1 })
            {
                m.Esfera(new Vector3(l * .14f, .83f, .62f), Vector3.one * .045f, oscuro, 7, 5); m.Esfera(new Vector3(l * .15f, .85f, .635f), Vector3.one * .015f, Color.white, 5, 3);
                int k0 = m.v.Count; m.Esfera(Vector3.zero, new Vector3(.16f, .035f, .075f), pelo, 8, 5); m.Mover(new Vector3(l * .27f, .84f, .42f), Quaternion.Euler(0, l * 25, l * 18), Vector3.one, k0);
                // Cornamenta abierta hacia los lados: se reconoce desde arriba
                Vector3 V(float x, float y, float z) => new Vector3(l * x, y, z);
                var tallo = new[] { V(.08f, .92f, .48f), V(.24f, 1.12f, .32f), V(.52f, 1.26f, .26f), V(.8f, 1.34f, .42f), V(.96f, 1.42f, .72f) };
                int k1 = m.v.Count; m.Tubo(tallo, .085f, .035f, 7, asta, false, .1f);
                m.Tubo(new[] { tallo[1], V(.26f, 1.26f, .56f), V(.24f, 1.34f, .8f) }, .055f, .02f, 6, asta, false, .1f);
                m.Tubo(new[] { tallo[2], V(.6f, 1.36f, .55f), V(.6f, 1.44f, .78f) }, .052f, .02f, 6, asta, false, .1f);
                m.Tubo(new[] { tallo[2], V(.62f, 1.4f, .08f), V(.74f, 1.5f, -.12f) }, .05f, .02f, 6, asta, false, .1f);
                m.Tubo(new[] { tallo[3], V(.98f, 1.44f, .34f), V(1.14f, 1.5f, .3f) }, .045f, .02f, 6, asta, false, .1f);
                m.Pintar((q, n, k) => Color.Lerp(base1, asta, Ss(.05f, .4f, Mathf.Abs(q.x))), k1);
                foreach (Vector3 q in new[] { tallo[4], V(.24f, 1.34f, .8f), V(.6f, 1.44f, .78f), V(.74f, 1.5f, -.12f), V(1.14f, 1.5f, .3f) })
                    Bosque.Objeto("Punta de luz", c.cuello, cuadro, mBrillo, q).transform.localScale = Vector3.one * .42f;
            }
            Bosque.Objeto("Cabeza", c.cuello, m.Guardar("CiervoCabeza"), mColor);

            c.patas = new Transform[4];
            for (int d = 0; d < 2; d++)
            {
                m = new Malla(); float a = d == 0 ? 0 : .1f;
                m.Tubo(new[] { new Vector3(0, .12f, 0), new Vector3(0, -.3f, -a), new Vector3(0, -.62f, a * .8f), new Vector3(0, -.95f, 0), new Vector3(0, -1.06f, .02f) }, d == 0 ? .13f : .17f, .05f, 8, pelo, false, .05f);
                m.Pintar((q, n, k) => Por(Color.Lerp(oscuro, pelo, Ss(-1, -.75f, q.y)), .8f + .3f * Ss(-1, 0, q.y)));
                m.Esfera(new Vector3(0, -1.08f, .05f), new Vector3(.07f, .06f, .1f), oscuro, 7, 5);
                Mesh pata = m.Guardar("CiervoPata" + d);
                for (int l = 0; l < 2; l++) c.patas[d * 2 + l] = Bosque.Objeto("Pata", c.cuerpo, pata, mColor, new Vector3((l * 2 - 1) * .21f, 1.13f, d == 0 ? .58f : -.72f)).transform;
            }

            }
            // Las zarzas que le van cubriendo: primero una pata, luego medio cuerpo, al final casi todo.
            c.zarzas = new GameObject[3];
            for (int f = 0; f < 3; f++)
            {
                c.zarzas[f] = new GameObject("Zarzas, fase " + (f + 1)); c.zarzas[f].transform.SetParent(c.cuerpo, false);
                m = new Malla(); Color palo = Lin("7E3A5C"), pua = Lin("E9D9B0");
                void Rodea(Vector3 centro, float r, float alto, float vueltas, float aplasta, float s)
                {
                    int n = Mathf.CeilToInt(vueltas * 9); var q = new Vector3[n + 1];
                    for (int i = 0; i <= n; i++) { float t = i / (float)n, w = s + t * vueltas * 6.283f; q[i] = centro + new Vector3(Mathf.Cos(w) * r, (t - .5f) * alto, Mathf.Sin(w) * r * aplasta) * (1 + .12f * Hs(i, s)); }
                    m.Tubo(q, .055f, .03f, 5, palo, false, .1f);
                    for (int i = 1; i < n; i++) Bosque.Pua(m, q[i], (q[i] - centro + Vector3.up * .15f).normalized, .19f, .035f, pua);
                }
                void Cincha(float z, float r, float s) // alrededor del cuerpo, de lado a lado
                {
                    var q = new Vector3[11]; for (int i = 0; i < 11; i++) { float w = i * .6283f; q[i] = new Vector3(Mathf.Cos(w) * r, 1.3f + Mathf.Sin(w) * r * 1.12f, z + .16f * Mathf.Sin(w * 2 + s)); }
                    m.Tubo(q, .06f, .06f, 5, palo, false, .1f);
                    for (int i = 0; i < 10; i++) Bosque.Pua(m, q[i], (q[i] - new Vector3(0, 1.3f, z)).normalized, .22f, .04f, pua);
                }
                if (f == 0) { Rodea(new Vector3(-.21f, .72f, .58f), .17f, .85f, 3, 1, 0); Rodea(new Vector3(-.24f, 1.3f, .6f), .3f, .3f, 1.2f, 1, 2); }
                if (f == 1) { Cincha(-.75f, .47f, 0); Cincha(-.45f, .45f, 1.5f); Cincha(-.1f, .43f, 3); Rodea(new Vector3(.21f, .75f, -.72f), .2f, .8f, 3, 1, 1); Rodea(new Vector3(-.21f, .75f, -.72f), .2f, .8f, 2, 1, 3); }
                if (f == 2) { Cincha(.25f, .46f, 2); Cincha(.6f, .46f, 0); Rodea(new Vector3(0, 1.85f, 1.02f), .3f, .5f, 2.2f, 1, 1); Rodea(new Vector3(-.5f, 2.65f, 1.15f), .22f, .3f, 2, 1, 0); }
                Bosque.Objeto("Tallos", c.zarzas[f].transform, m.Guardar("CiervoZarza" + f), mColor);
                c.zarzas[f].SetActive(f < fase);
            }
            c.enfermo = fase;
            if (Nuevos.Activo) for (int f = 0; f < 3; f++) c.zarzas[f].transform.SetParent(c.huesos[f == 0 ? 5 : f == 1 ? 0 : 1], true); // las zarzas siguen al hueso que rodean
            Mancha(g.transform, 2.1f, 3.4f, .05f);
            return c;
        }

        static CiervoGuion Guion(PapelCiervo papel, Ciervo c, float despierta, float velocidad, Vector3 empujaDesde, params Vector3[] huida)
        {
            var g = Vacio("Lo que hace el ciervo", c.transform.position).AddComponent<CiervoGuion>();
            g.papel = papel; g.ciervo = c; g.despierta = despierta; g.velocidad = velocidad; g.empujaDesde = empujaDesde; g.huida = huida;
            return g;
        }

        /// Un árbol caído con zarzas cierra el camino. El ciervo te reconoce, lo aparta y se va cojeando.
        static void PasoDelCiervo()
        {
            const float z = 68.2f;
            GameObject g = Vacio("Árbol que cierra el paso", new Vector3(-.1f, 0, z));
            var d = g.AddComponent<Derribo>();
            d.arbol = Bosque.Objeto("Tronco", g.transform, Nuevos.Activo ? Nuevos.Estirar("tronco_caido", "TroncoPaso", new Vector3(8.4f / 4.5f, 1.55f, 1.55f)) : MallaTronco("TroncoPaso", 8.4f, .62f), Nuevos.Activo ? Nuevos.duro : mColor, Vector3.up * .5f).transform;
            d.arbol.localRotation = Quaternion.Euler(0, 7, 0);
            var c = d.arbol.gameObject.AddComponent<CapsuleCollider>(); c.direction = 0; c.height = 9; c.radius = .6f;
            d.arbol.gameObject.AddComponent<Superficie>().suelo = Suelo.Madera;
            var m = new Malla(); Bosque.Zarza(m, 7, .8f, 33); Mesh zarza = Nuevos.Activo ? Nuevos.Estirar("zarza", "ZarzaPaso", Vector3.one * .95f) : m.Guardar("ZarzaPaso");
            foreach (float x in new[] { -2.6f, -.4f, 1.9f }) Bosque.Objeto("Zarza", d.arbol, zarza, Nuevos.Activo ? Nuevos.duro : mColor, new Vector3(x, .35f, 0));
            d.seAparta = true; d.golpea = false; d.seHunde = false; d.hacia = new Vector3(-6.4f, -.34f, 2.4f); d.grados = -62; d.segundosCaida = .75f;
            Ciervo ci = CrearCiervo(new Vector3(1.4f, 0, 73.6f), 190, 1); ci.cojera = .8f;
            CiervoGuion gu = Guion(PapelCiervo.Abre, ci, 58, 5, new Vector3(1, 0, 70.6f), new Vector3(3.4f, 0, 74.4f), new Vector3(6.8f, .8f, 77), new Vector3(11, 1.2f, 84));
            gu.estorbo = d;
        }

        /// Maraña de zarza: arcos que se cruzan de lado a lado, con púas claras y hojas moradas.
        static Mesh Marana(string nombre, int arcos, float largo, float ancho, int semilla, string tono = "7E3A5C")
        {
            var m = new Malla(); Color palo = Lin(tono), pua = Lin("F0E0B8");
            for (int i = 0; i < arcos; i++)
            {
                float a = i * 2.4f + Hs(i, semilla), b = a + 2.2f + 1.6f * Hs(i, semilla + 1), alto = .35f + .5f * Hs(i, semilla + 2); var ps = new Vector3[8];
                Vector3 A = new Vector3(Mathf.Cos(a) * largo, -.05f, Mathf.Sin(a) * ancho), B = new Vector3(Mathf.Cos(b) * largo, -.05f, Mathf.Sin(b) * ancho), C = Vector3.Cross(B - A, Vector3.up).normalized * (Hs(i, semilla + 3) - .5f) * 1.1f;
                for (int k = 0; k < 8; k++) { float t = k / 7f, s = Mathf.Sin(t * Mathf.PI); ps[k] = Vector3.Lerp(A, B, t) + Vector3.up * (alto * s) + C * s + new Vector3(Mathf.Sin(k * 2.1f + i), 0, Mathf.Cos(k * 1.7f + i)) * .06f; }
                m.Tubo(ps, .085f, .05f, 5, Por(palo, .8f + .5f * Hs(i, 9)), false, .2f);
                for (int k = 1; k < 7; k++) Bosque.Pua(m, ps[k], (Vector3.up * .7f + new Vector3(Hs(k, i) - .5f, 0, Hs(k, i + 4) - .5f) * 2).normalized, .26f, .05f, pua);
                for (int k = 2; k < 6; k += 2) { int v = m.v.Count; m.Cara(Lin(i % 2 == 0 ? "6E4A78" : "8E5A6A"), Vector3.up, new Vector3(0, 0, 0), new Vector3(.13f, .03f, .16f), new Vector3(0, .02f, .36f), new Vector3(-.13f, .03f, .16f)); m.Mover(ps[k] + Vector3.up * .06f, Quaternion.Euler(0, 360 * Hs(k, i + 7), 0), Vector3.one, v); }
            }
            return m.Pintar((p, n, c) => Por(c, .75f + .5f * Ss(-.05f, .7f, p.y))).Guardar(nombre);
        }

        // ---------- Hoja ----------

        static Mesh MallaHoja()
        {
            var m = new Malla(); Color v = Lin("8CCB3A"), claro = Lin("D8EE7A"), nervio = Lin("F2F7B8"); const int L = 14, A = 6;
            float Ancho(float t) => .98f * Mathf.Pow(Mathf.Sin(Mathf.PI * Mathf.Pow(t, .8f)), .75f);
            for (int i = 0; i <= L; i++)
                for (int j = 0; j <= A; j++)
                {
                    float t = i / (float)L, u = j / (float)A * 2 - 1, w = Ancho(t) * (1 - .07f * (i % 2));
                    float raya = Mathf.Abs(Mathf.Repeat(t * 7 - Mathf.Abs(u) * .9f, 1) - .5f);
                    Color c = Color.Lerp(v, claro, .55f * Mathf.Abs(u) + .25f * Ss(.35f, .5f, raya)); if (j == A / 2) c = nervio;
                    m.V(new Vector3(u * w, .2f * u * u - .05f + .28f * (t - .5f) * (t - .5f), (t - .5f) * 2.9f), new Vector3(-u * .4f, 1, 0).normalized, c);
                }
            for (int i = 0; i < L; i++) for (int j = 0; j < A; j++) { int k = i * (A + 1) + j; m.Tri(k, k + 1, k + A + 2, Vector3.up); m.Tri(k, k + A + 2, k + A + 1, Vector3.up); }
            m.Tubo(new[] { new Vector3(0, .02f, -1.4f), new Vector3(.03f, .1f, -1.65f), new Vector3(.12f, .22f, -1.85f) }, .05f, .03f, 5, nervio);
            return m.Guardar("HojaPlaneo");
        }

        static Coleccionable HojaSuelta(float x, float y, float z, float radio = 1.1f)
        {
            GameObject g = Vacio("Hoja para planear", new Vector3(x, y, z));
            var c = g.AddComponent<SphereCollider>(); c.isTrigger = true; c.radius = radio;
            var v = Bosque.Objeto("Visual", g.transform, MallaHoja(), mHoja).transform; v.localScale = Vector3.one * .62f; v.localRotation = Quaternion.Euler(0, x * 40 + z * 20, 12);
            Bosque.Objeto("Resplandor", g.transform, cuadro, mVerdeBrillo, Vector3.down * .15f).transform.localScale = Vector3.one * 4.4f;
            var col = g.AddComponent<Coleccionable>(); col.tipo = TipoColeccionable.Hoja; col.visual = v;
            return col;
        }

        // ---------- Escena que elige por dónde se empieza ----------

        public static void ConstruirArranque()
        {
            var e = UnityEditor.SceneManagement.EditorSceneManager.NewScene(UnityEditor.SceneManagement.NewSceneSetup.EmptyScene, UnityEditor.SceneManagement.NewSceneMode.Single);
            var c = new GameObject("Cámara").AddComponent<Camera>(); c.clearFlags = CameraClearFlags.SolidColor; c.backgroundColor = Color.black; c.cullingMask = 0;
            new GameObject("Arranque").AddComponent<Arranque>();
            UnityEditor.SceneManagement.EditorSceneManager.SaveScene(e, EscenaArranque);
        }
    }
}
