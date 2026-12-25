using System.Collections.Generic;
using UnityEngine;
using static IntrepidBall.Editor.Malla;
using M = IntrepidBall.Editor.Bosque.M;

namespace IntrepidBall.Editor
{
    /// Piezas de la savia que comparten el nivel 3 y el del guardián.
    public static partial class ConstructorNivel1
    {
        const string EscenaSavia = Carpeta + "/Escenas/Nivel03_Savia.unity", EscenaJefe = Carpeta + "/Escenas/Nivel04_Ciervo.unity";

        static float Y(float x, float z) => Trazado1.Terraza(x, z);

        /// El suelo que se pisa, hecho de cajas: cada terraza a su altura y los pozos vacíos.
        static void SueloDeTerrazas(float x0, float x1, float z0, float z1)
        {
            const float P = .5f; int nx = Mathf.RoundToInt((x1 - x0) / P), nz = Mathf.RoundToInt((z1 - z0) / P); var h = new float[nx, nz];
            for (int i = 0; i < nx; i++) for (int j = 0; j < nz; j++) { float x = x0 + (i + .5f) * P, z = z0 + (j + .5f) * P; h[i, j] = Trazado1.Sd(x, z) > 1.2f || Trazado1.Pozo(x, z, out _) < 0 ? -99 : Y(x, z); }
            for (int j = 0; j < nz; j++)
                for (int i = 0; i < nx; i++)
                {
                    float y = h[i, j]; if (y < -90) continue;
                    int a = i; while (a < nx && h[a, j] == y) a++;
                    int b = j + 1; for (; b < nz; b++) { bool todo = true; for (int k = i; k < a && todo; k++) todo = h[k, b] == y; if (!todo) break; }
                    for (int k = i; k < a; k++) for (int l = j; l < b; l++) h[k, l] = -99;
                    Piso(x0 + i * P, x0 + a * P, z0 + j * P, z0 + b * P, y);
                }
        }

        /// Muro de bloques de un escalón, mirando a donde haga falta (giro 0 = hacia atrás, 90 = hacia la izquierda).
        static void Muro(float x, float z, float largo, float abajo, float arriba, float giro = 0)
        {
            var m = new Malla(); int i = 0, filas = Mathf.Max(2, Mathf.RoundToInt((arriba - abajo) / .75f)); float alto = (arriba - abajo) / filas, s = x + z;
            for (int f = 0; f < filas; f++)
                for (float q = -largo / 2 - f % 2 * .4f; q < largo / 2; i++)
                {
                    float w = .8f + .6f * Hs(i, s), tope = arriba - f * alto + (f == 0 ? .04f : 0) - .04f * Hs(i, s + 3), sale = -.1f - f * .2f - .05f * Hs(i, s + 5); int k = m.v.Count;
                    Color c = Por(Mez(Lin("CDBF9C"), .5f * Hs(i, 8 + s)), (f == 0 ? 1.05f : .66f - .08f * f) * (.88f + .2f * Hs(i, 2)));
                    m.Prisma(new[] { new Vector2(-w / 2 + .03f, -.05f), new Vector2(w / 2 - .03f, 0), new Vector2(w / 2 - .02f, .75f), new Vector2(-w / 2 + .02f, .7f) }, tope - alto - .3f, tope, .06f, c, Por(c, .42f));
                    m.Mover(new Vector3(q + w / 2, 0, sale), Quaternion.identity, Vector3.one, k); q += w;
                }
            Bosque.Objeto("Muro del escalón", grupo, m.Guardar($"Muro{Trazado1.Mapa}_{z:0}_{x:0}"), mColor, new Vector3(x, 0, z)).transform.rotation = Quaternion.Euler(0, giro, 0);
        }

        static void ControlEn(float x, float z, float ancho = 6, float largo = 1) { float y = Y(x, z); Zona(TipoZona.PuntoDeControl, new Vector3(x, y + 1.2f, z), new Vector3(ancho, 2.4f, largo)).destino = new Vector3(x, y + .7f, z); }
        static void LuzEn(float x, float z) => Luz(x, z, Y(x, z));

        static Savia CrearSavia(Juego juego, float z)
        {
            Grupo("Savia");
            var m = new Malla(); m.Prisma(Contorno(1.7f, 1.3f, 20, 4, .16f), -.1f, .06f, .1f, Lin("F7A51C"), Lin("8A4A08"));
            Transform charco = Bosque.Objeto("Charco de savia", grupo, m.Guardar("CharcoSavia"), mColor, new Vector3(0, 0, z)).transform;
            Bosque.Brillar(new Vector3(0, .5f, z), 5, "FFB030", .5f);
            Savia s = juego.gameObject.AddComponent<Savia>(); juego.savia = s; s.bola = juego.bola; s.charco = charco;
            Mesh hueca = new Malla().Guardar("SaviaVacia");
            s.cinta = Bosque.Objeto("Rastro", grupo, hueca, mColor).GetComponent<MeshFilter>();
            s.halo = Bosque.Objeto("Brillo del rastro", grupo, hueca, mVetaOro).GetComponent<MeshFilter>();
            s.relleno = Bosque.Objeto("Círculo cerrado", grupo, hueca, mVetaOro).GetComponent<MeshFilter>();
            return s;
        }

        static EtapaSavia Etapa(bool juntas, Transform cierra, params Reseco[] cosas)
        {
            var e = Vacio("Reto", cosas.Length > 0 ? cosas[0].transform.position : Vector3.zero).AddComponent<EtapaSavia>();
            e.juntas = juntas; e.cierra = cierra; e.cosas = cosas;
            return e;
        }

        static GameObject FlorSavia(string nombre, Transform padre, float cierre, float tam, string petalo, string centro)
        {
            var m = new Malla();
            for (int i = 0; i < 8; i++)
            {
                int k = m.v.Count;
                m.Cara(Lin(petalo), Vector3.up, Vector3.zero, new Vector3(.3f, .05f, .5f), new Vector3(0, .1f, 1), new Vector3(-.3f, .05f, .5f));
                m.Mover(Vector3.up * .25f, Quaternion.Euler(-cierre, 0, 0), Vector3.one * tam, k);
                m.Mover(Vector3.zero, Quaternion.Euler(0, i * 45, 0), Vector3.one, k);
            }
            m.Esfera(Vector3.up * .34f, Vector3.one * .24f, Lin(centro), 9, 6);
            return Bosque.Objeto(nombre, padre, m.Guardar("FlorSavia_" + nombre), Bosque.matTapa);
        }

        static Reseco FlorSeca(float x, float z, float y = -99)
        {
            var r = Vacio("Flor seca", new Vector3(x, y < -90 ? Y(x, z) : y, z)).AddComponent<Reseco>();
            r.tipo = TipoReseco.Flor;
            r.seco = FlorSavia("Seca", r.transform, 14, .9f, "CDB894", "5A3A22");
            r.vivo = FlorSavia("Viva", r.transform, 8, 1, "FFE3EC", "FFC030");
            Bosque.Objeto("Resplandor", r.vivo.transform, cuadro, mBrillo, Vector3.up * .2f).transform.localScale = Vector3.one * 3.4f;
            return r;
        }

        /// Flor que al revivir alumbra su sala de la cueva. Dormida, solo late un poco: se la encuentra a oscuras.
        static Reseco Farol(float x, float z)
        {
            var r = Vacio("Flor farol", new Vector3(x, Y(x, z), z)).AddComponent<Reseco>();
            r.tipo = TipoReseco.Flor;
            r.seco = FlorSavia("FarolDormido", r.transform, 40, .8f, "5E7690", "3FE0FF");
            Bosque.Objeto("Latido", r.seco.transform, cuadro, mAzulBrillo, Vector3.up * .4f).transform.localScale = Vector3.one * 1.8f;
            r.vivo = FlorSavia("FarolVivo", r.transform, 8, 1.05f, "FFF0B8", "FFD040");
            Bosque.Objeto("Resplandor", r.vivo.transform, cuadro, mBrillo, Vector3.up * .5f).transform.localScale = Vector3.one * 11;
            Forma(PrimitiveType.Sphere, "Luz", r.transform.position + Vector3.up * .45f, Vector3.one * .5f, mLuz).transform.SetParent(r.vivo.transform);
            return r;
        }

        static Reseco Enzarzado(float velocidad, bool ojos, params float[] p)
        {
            var ronda = new List<Vector3>();
            for (int i = 0; i < p.Length; i += 2) ronda.Add(new Vector3(p[i], Y(p[i], p[i + 1]), p[i + 1]));
            var r = Vacio("Bicho enzarzado", ronda[0]).AddComponent<Reseco>();
            r.tipo = TipoReseco.Bicho; r.radio = .7f; r.velocidad = velocidad; r.ronda = ronda.ToArray();
            r.seco = new GameObject("Enzarzado"); r.seco.transform.SetParent(r.transform, false);
            Bosque.Objeto("Cuerpo", r.seco.transform, mMariquita, mPiedraOscura).transform.localScale = Vector3.one * 1.3f;
            Bosque.Objeto("Zarza", r.seco.transform, Marana("MaranaBicho", 7, .72f, .8f, 5), mColor, Vector3.up * .15f);
            if (ojos) foreach (int l in new[] { -1, 1 })
            {
                GameObject o = Forma(PrimitiveType.Sphere, "Ojo", Vector3.zero, Vector3.one * .17f, mRojo); o.transform.SetParent(r.seco.transform, false); o.transform.localPosition = new Vector3(l * .24f, .62f, .55f);
                Bosque.Objeto("Brillo del ojo", r.seco.transform, cuadro, mNaranjaBrillo, new Vector3(l * .24f, .7f, .55f)).transform.localScale = Vector3.one * .9f;
            }
            r.vivo = new GameObject("Mariquita"); r.vivo.transform.SetParent(r.transform, false);
            Bosque.Objeto("Cuerpo", r.vivo.transform, mMariquita, mColor).transform.localScale = Vector3.one * 1.3f;
            Mancha(r.transform, 1.7f, 1.7f);
            return r;
        }

        static void Espinar(float x, float z, float tam)
        {
            var r = Vacio("Zarza", new Vector3(x, Y(x, z), z)).AddComponent<Reseco>();
            r.tipo = TipoReseco.Zarza; r.radio = .85f * tam;
            Bosque.Objeto("Tallos", r.transform, Marana("MaranaSavia", 9, 1, 1, 8), mColor).transform.localScale = Vector3.one * tam;
            Bosque.Tapar(x, z, 1.6f * tam, .5f);
        }

        static Transform Barrera(float x, float z, float ancho = 8.4f, float giro = 0)
        {
            GameObject g = Vacio("Zarza que cierra el paso", new Vector3(x, Y(x, z), z)); g.transform.rotation = Quaternion.Euler(0, giro, 0);
            Mesh mata = Marana("MaranaSavia", 9, 1, 1, 8); int n = Mathf.CeilToInt(ancho / 1.2f);
            for (int i = 0; i < n; i++)
            {
                Transform t = new GameObject("Mata").transform; t.SetParent(g.transform, false); t.localPosition = new Vector3((i - (n - 1) / 2f) * 1.2f, 0, .3f * (i % 2));
                Transform v = Bosque.Objeto("Tallos", t, mata, mColor).transform; v.localScale = Vector3.one * 1.15f; v.localRotation = Quaternion.Euler(0, i * 67, 0);
            }
            var c = g.AddComponent<BoxCollider>(); c.size = new Vector3(ancho + 1, 6, 1.5f); c.center = new Vector3(0, 2, .1f);
            return g.transform;
        }

        /// Brote que crece y te sube.
        static Brote CrearBrote(float x, float z, float sube, float aguanta = 3)
        {
            float y = Y(x, z); const float R = 1.35f;
            GameObject g = Vacio("Brote", new Vector3(x, y, z));
            var b = g.AddComponent<Brote>(); b.sube = sube; b.aguanta = aguanta; b.radio = R;
            var p = new GameObject("Plataforma"); p.transform.SetParent(g.transform, false); p.transform.localPosition = Vector3.zero;
            b.plataforma = p.AddComponent<Rigidbody>(); b.plataforma.isKinematic = true; b.plataforma.interpolation = RigidbodyInterpolation.Interpolate;
            var m = new Malla();
            m.Prisma(Contorno(R, R, 18, 3, .05f), -.3f, .07f, .1f, Lin("6E8A3A"), Lin("3E5A24"));
            for (int a = 0; a < 3; a++) { Vector2[] c = Contorno(R * (.82f - a * .24f), R * (.82f - a * .24f), 18, 3, .05f); m.Prisma(c, -.1f, .075f + a * .004f, .01f, Lin(a % 2 == 0 ? "9DBB4C" : "7FA040"), Lin("5A7A30")); }
            m.Tubo(new[] { new Vector3(0, -.2f, 0), new Vector3(.12f, -sube * .4f, .05f), new Vector3(-.1f, -sube * .8f, 0), new Vector3(0, -sube - .5f, 0) }, .42f, .6f, 9, Lin("5F8A38"), false, .15f);
            Bosque.Objeto("Tallo", p.transform, m.Guardar($"Brote_{sube:0.0}".Replace(',', '.')), mColor);
            var dura = new Malla(); dura.Prisma(Contorno(R, R, 18, 3, .05f), -.3f, .07f, .08f, Color.white, Color.white);
            var mc = p.AddComponent<MeshCollider>(); mc.sharedMesh = dura.Guardar("ChoqueBrote"); mc.convex = true; p.AddComponent<Superficie>().suelo = Suelo.Madera;
            var r = g.AddComponent<Reseco>(); r.tipo = TipoReseco.Brote; b.semilla = r;
            r.seco = new GameObject("Seco"); r.seco.transform.SetParent(p.transform, false);
            // Seco: hojas pardas cerradas sobre el disco. Vivo: hojas verdes abiertas alrededor y una flecha de luz.
            Mesh Hojas(string nombre, float abre, float largo, string color, int n)
            {
                var q = new Malla();
                for (int i = 0; i < n; i++) { int k = q.v.Count; q.Cara(Lin(color), Vector3.up, Vector3.zero, new Vector3(.3f, .06f, largo * .5f), new Vector3(0, .02f, largo), new Vector3(-.3f, .06f, largo * .5f)); q.Mover(new Vector3(0, 0, abre), Quaternion.Euler(-12, 0, 0), Vector3.one, k); q.Mover(Vector3.up * .1f, Quaternion.Euler(0, i * 360f / n, 0), Vector3.one, k); }
                return q.Guardar(nombre);
            }
            Bosque.Objeto("Hojas secas", r.seco.transform, Hojas("BroteSeco", .1f, 1.15f, "B89A6A", 7), Bosque.matTapa);
            r.vivo = new GameObject("Vivo"); r.vivo.transform.SetParent(p.transform, false);
            Bosque.Objeto("Hojas verdes", r.vivo.transform, Hojas("BroteVivo", R * .9f, .85f, "A8E04A", 9), Bosque.matTapa);
            Bosque.Objeto("Resplandor", r.vivo.transform, cuadro, mVerdeBrillo, Vector3.up * .15f).transform.localScale = Vector3.one * 5;
            Bosque.Tapar(x, z, 2, .35f);
            return b;
        }

        /// Fuente de savia y lo que riega: hay que llegar de una a otra sin que se corte el rastro.
        static void Une(float fx, float fz, Reseco raiz)
        {
            var e = Vacio("Fuente de savia", new Vector3(fx, Y(fx, fz), fz)).AddComponent<Enlace>(); e.fuente = e.transform; e.raiz = raiz;
            var m = new Malla(); m.Prisma(Contorno(.95f, .85f, 16, 4, .14f), -.1f, .07f, .1f, Lin("F7A51C"), Lin("8A4A08"));
            for (int i = 0; i < 9; i++) { float a = i * .7f; m.Esfera(new Vector3(Mathf.Cos(a) * 1.02f, .03f, Mathf.Sin(a) * .94f), new Vector3(.24f, .17f, .22f) * (.8f + .4f * Hs(i, 4)), Lin("9A8468"), 7, 5); }
            m.Esfera(new Vector3(.1f, .05f, 0), new Vector3(.3f, .16f, .3f), Lin("FFE08A"), 10, 6);
            Bosque.Objeto("Charco", e.transform, m.Guardar("FuenteSavia"), mColor);
            e.brillo = Bosque.Objeto("Resplandor", e.transform, cuadro, mBrillo, Vector3.up * .25f).transform; e.brillo.localScale = Vector3.one * 3.6f;
            e.gota = Bosque.Objeto("Gota de luz", e.transform, cuadro, mBrillo).transform; e.gota.localScale = Vector3.one * 3;
            Bosque.Tapar(fx, fz, 1.5f, .3f);
        }

        /// Raíz seca que bebe de una fuente.
        static Reseco Raiz(float x, float z)
        {
            var r = Vacio("Raíz sedienta", new Vector3(x, Y(x, z), z)).AddComponent<Reseco>(); r.tipo = TipoReseco.Brote; r.cerrado = true;
            Mesh Nudo(string nombre, string color, float grosor)
            {
                var m = new Malla(); m.Esfera(Vector3.zero, new Vector3(.75f, .32f, .75f), Lin(color), 14, 8, d => 1 + .14f * Mathf.Sin(d.x * 8 + d.z * 6));
                for (int i = 0; i < 6; i++) { float a = i * 1.047f; var p = new Vector3[5]; for (int k = 0; k < 5; k++) { float t = k / 4f, g = a + .5f * Mathf.Sin(t * 3 + i); p[k] = new Vector3(Mathf.Cos(g) * (.5f + t), .1f - .12f * t, Mathf.Sin(g) * (.5f + t)); } m.Tubo(p, grosor, .05f, 6, Lin(color), false, .3f); }
                return m.Guardar(nombre);
            }
            r.seco = Bosque.Objeto("Seca", r.transform, Nudo("RaizSedienta", "7A6048", .15f), mColor);
            r.vivo = Bosque.Objeto("Regada", r.transform, Nudo("RaizRegada", "F2A52A", .2f), mColor);
            Bosque.Objeto("Resplandor", r.vivo.transform, cuadro, mBrillo, Vector3.up * .4f).transform.localScale = Vector3.one * 5;
            Mancha(r.transform, 3, 3, .02f);
            return r;
        }

        /// Aro de rayas doradas, de radio 1: "rodéalo".
        static Transform Guia()
        {
            var m = new Malla(); const int N = 12;
            for (int i = 0; i < N; i++) for (int k = 0; k < 4; k++)
                {
                    float a = (i + k * .15f) * Mathf.PI * 2 / N, b = (i + (k + 1) * .15f) * Mathf.PI * 2 / N; Vector3 A = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a)), B = new Vector3(Mathf.Cos(b), 0, Mathf.Sin(b));
                    int q = m.V(A * .955f, Vector3.up, Color.white, new Vector2(.4f, .5f)); m.V(A * 1.045f, Vector3.up, Color.white, new Vector2(.6f, .5f)); m.V(B * 1.045f, Vector3.up, Color.white, new Vector2(.6f, .5f)); m.V(B * .955f, Vector3.up, Color.white, new Vector2(.4f, .5f)); m.Tri(q, q + 1, q + 2, Vector3.up); m.Tri(q, q + 2, q + 3, Vector3.up);
                }
            Transform t = Bosque.Objeto("Aro que señala", grupo, m.Guardar("AroGuia"), mVetaOro).transform; t.localScale = new Vector3(2.7f, 1, 2.7f); t.gameObject.SetActive(false);
            return t;
        }

        /// Loseta que se hunde, a cualquier altura.
        static void LosetaEn(float x, float z, float r, float y, float vuelve = 1.8f)
        {
            GameObject g = Losa("Loseta que se hunde", x, y, z, r, .45f, Lin("C9A66B"));
            g.AddComponent<LosetaFragil>().vuelve = vuelve;
        }

        /// Tronco recio, clavado en el suelo: aquí se le enganchan las astas.
        static Transform TroncoDuro(float x, float z)
        {
            const float R = .85f, H = 2.3f; var m = new Malla(); Vector2[] b = Contorno(R, R, 16, 7, .06f);
            m.Prisma(b, -.4f, H, .12f, Lin("8A5E38"), Lin("5E3E26"));
            for (int a = 0; a < 5; a++) { var c = new Vector2[16]; for (int i = 0; i < 16; i++) c[i] = b[i] * (.88f - a * .17f); m.Prisma(c, H - .2f, H + .004f + a * .004f, .01f, Lin(a % 2 == 0 ? "FFD49A" : "D89A58"), Lin("A87C48")); }
            // Cuerda con señales de otras astas: se entiende que ahí choca.
            for (int i = 0; i < 6; i++) { float a = i * 1.05f; int k = m.v.Count; m.Prisma(new[] { new Vector2(-.06f, -.3f), new Vector2(.06f, -.3f), new Vector2(.03f, .3f), new Vector2(-.03f, .3f) }, 0, .06f, .01f, Lin("FFE2B0"), Lin("C99A60")); m.Mover(new Vector3(Mathf.Cos(a) * R, 1.2f, Mathf.Sin(a) * R), Quaternion.Euler(0, -a * Mathf.Rad2Deg, 90), Vector3.one, k); }
            float y = Y(x, z); GameObject g = Bosque.Objeto("Tronco recio", grupo, m.Guardar("TroncoRecio"), mColor, new Vector3(x, y, z));
            var c2 = g.AddComponent<CapsuleCollider>(); c2.radius = R; c2.height = 5; c2.center = Vector3.up * 1.2f; g.AddComponent<Superficie>().suelo = Suelo.Madera;
            Mancha(g.transform, 3.2f, 3.2f, .05f);
            return g.transform;
        }

        /// Montón de troncos y piedras que solo rompe una embestida del ciervo.
        static Transform Barricada(float z, float ancho)
        {
            float y = Y(0, z); GameObject g = Vacio("Barricada", new Vector3(0, y, z)); Mesh palo = MallaTronco("TroncoBarricada", 3.4f, .42f); int n = Mathf.CeilToInt(ancho / 1.5f);
            for (int i = 0; i < n; i++)
            {
                Transform t = Bosque.Objeto("Tronco", g.transform, palo, mColor, new Vector3((i - (n - 1) / 2f) * 1.5f, .45f + .5f * (i % 2), .25f * (i % 3 - 1))).transform; t.localRotation = Quaternion.Euler(0, i % 2 * 34 - 17, 8 * (i % 3 - 1));
                Transform r = Bosque.Objeto("Roca", g.transform, Bosque.Modelo(M.Roca), Bosque.matSolido, new Vector3((i - (n - 1) / 2f) * 1.5f + .6f, .3f, -.45f + .9f * (i % 2))).transform; r.localScale = Vector3.one * .62f; r.localRotation = Quaternion.Euler(20 * i, 50 * i, 0);
            }
            var c = g.AddComponent<BoxCollider>(); c.size = new Vector3(ancho + 1.5f, 7, 1.4f); c.center = Vector3.up * 2.5f;
            return g.transform;
        }

        static CiervoCaza Caza(float x, float z, float giro, int fase, Rect zona, float despierta)
        {
            Ciervo c = CrearCiervo(new Vector3(x, Y(x, z), z), giro, fase);
            var q = Vacio("La caza", c.transform.position).AddComponent<CiervoCaza>(); q.ciervo = c; q.zona = zona; q.despierta = despierta;
            GameObject f = Bosque.Objeto("Franja que avisa", grupo, cuadro, mNaranjaBrillo, c.transform.position); f.transform.localScale = new Vector3(3, 1, 14); q.franja = f.transform;
            var r = new GameObject("Corazón"); r.transform.SetParent(c.transform, false); q.corazon = r.AddComponent<Reseco>(); q.corazon.tipo = TipoReseco.Ciervo; q.corazon.cerrado = true;
            q.guia = Guia();
            return q;
        }

        static CiervoCaza.Estorbo Tope(Transform t, float medioX, float medioZ, bool rompe) => new CiervoCaza.Estorbo { cosa = t, medio = new Vector2(medioX, medioZ), rompe = rompe };

        /// Mosaico final, con la luz que se posa en él.
        static void MetaMosaico(Juego juego, float z, bool toca)
        {
            float y = Y(0, z);
            Mosaico(0, z, y);
            if (toca) Zona(TipoZona.Meta, new Vector3(0, y + 1, z), new Vector3(2.4f, 3, 2.4f));
            Transform luz = Vacio("Luz del mosaico", new Vector3(0, y + .9f, z)).transform;
            Forma(PrimitiveType.Sphere, "Luz", luz.position, Vector3.one * .7f, mLuz).transform.SetParent(luz);
            Bosque.Objeto("Resplandor", luz, cuadro, mBrillo).transform.localScale = Vector3.one * 11;
            luz.gameObject.SetActive(false);
            juego.altarFinal = luz;
        }
    }
}
