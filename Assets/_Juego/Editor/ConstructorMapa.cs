using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using static IntrepidBall.Editor.Malla;
using M = IntrepidBall.Editor.Bosque.M;

namespace IntrepidBall.Editor
{
    /// El menú: el Gran Árbol, sus cinco raíces, las cinco tierras y la puerta de las gemas.
    public static partial class ConstructorNivel1
    {
        const string EscenaMapa = Carpeta + "/Escenas/" + Progreso.EscenaMapa + ".unity";
        // Bosque, nieve, desierto, ruinas, cristal
        static readonly Vector2[] Tierra = { new Vector2(0, -34), new Vector2(-8.4f, -20.5f), new Vector2(8.4f, -18), new Vector2(-9.2f, -7.4f), new Vector2(9.2f, -5) };
        static readonly Vector2 Plaza = new Vector2(0, 1.5f), Pie = new Vector2(0, 12);

        static Vector2[] Paradas(int i)
        {
            if (i == 0) return new[] { new Vector2(-3.8f, -36.4f), new Vector2(-.4f, -37), new Vector2(3.5f, -35.2f), new Vector2(.4f, -31.6f) };
            float s = Mathf.Sign(Tierra[i].x); Vector2 t = Tierra[i];
            return new[] { t + new Vector2(-s * 2.7f, .4f), t + new Vector2(-s * .7f, -2.5f), t + new Vector2(s * 2.3f, -1.5f), t + new Vector2(s * .8f, 1.7f) };
        }

        static float Isla(int i, float x, float z)
        {
            Vector2 d = new Vector2(x, z) - Tierra[i]; float a = Mathf.Atan2(d.y, d.x), r = i == 0 ? 6.4f : 4.9f;
            return d.magnitude - r * (.93f + .16f * Fb(Mathf.Cos(a) * 1.7f + i * 9 + 20, Mathf.Sin(a) * 1.7f + 20));
        }

        static void Pegar(Malla m, Mesh s, Vector3 p, Quaternion q, Vector3 e, Color tinte)
        {
            int k = m.v.Count; Vector3[] v = s.vertices, n = s.normals; Color[] c = s.colors; int[] t = s.triangles;
            for (int i = 0; i < v.Length; i++) { Color o = c.Length > 0 ? new Color(c[i].r * c[i].r, c[i].r * c[i].r, c[i].r * c[i].r, c[i].a) : Color.white; m.V(p + q * Vector3.Scale(v[i], e), q * n[i], new Color(Mathf.Min(1, .18f + o.r * 1.25f) * tinte.r, Mathf.Min(1, .18f + o.g * 1.25f) * tinte.g, Mathf.Min(1, .18f + o.b * 1.25f) * tinte.b, o.a)); }
            foreach (int i in t) m.t.Add(k + i);
        }

        /// Construye el Árbol y las tierras, sanos. Quien lo use decide qué enferma.
        static MundoMapa ConstruirMundo()
        {
            grupo = new GameObject("El mundo del Gran Árbol").transform;
            var mundo = grupo.gameObject.AddComponent<MundoMapa>();
            mundo.tierras = new MundoMapa.Tierra[5]; mundo.paradas = new MundoMapa.Parada[20];
            var cuerpos = new List<Renderer>[6]; for (int i = 0; i < 6; i++) cuerpos[i] = new List<Renderer>();
            GameObject Cuerpo(int i, string nombre, Mesh malla, Material mat, Vector3 donde = default) { GameObject g = Bosque.Objeto(nombre, grupo, malla, mat, donde); cuerpos[i].Add(g.GetComponent<Renderer>()); return g; }
            Color Vivo(Color c, float v) => c;
            float[] vida = { 1, 1, 1, 1, 1 };
            var paradas = new List<(Vector2 p, int tierra, int n)>();
            for (int i = 0; i < 5; i++) { Vector2[] q = Paradas(i); for (int k = 0; k < 4; k++) paradas.Add((q[k], i, k)); }
            float CercaParada(float x, float z) { float m = 9; foreach (var p in paradas) m = Mathf.Min(m, (p.p - new Vector2(x, z)).magnitude); return m; }
            float CercaSenda(float x, float z) { float m = 9; var w = new Vector2(x, z); for (int q = 0; q < 20; q++) if (q % 4 < 3) { Vector2 a = paradas[q].p, b = paradas[q + 1].p - a; m = Mathf.Min(m, (w - a - b * Mathf.Clamp01(Vector2.Dot(w - a, b) / b.sqrMagnitude)).magnitude); } return m; }
            // Raíces: camino de cada tierra a la plaza
            var raiz = new List<Vector2>[5];
            raiz[0] = Trazado1.Curva(.4f, -31.6f, 1.5f, -27, -.9f, -20, 1, -12, 0, -6, 0, -2.4f);
            for (int i = 1; i < 5; i++) { Vector2 a = Paradas(i)[0]; float s = Mathf.Sign(a.x); raiz[i] = i < 3 ? Trazado1.Curva(a.x, a.y, a.x - s * 1.6f, a.y + 3, s * 3.6f, -8, s * 2.6f, -1.6f) : Trazado1.Curva(a.x, a.y, a.x - s * 1.4f, a.y + 1.6f, s * 4, .6f, s * 3.4f, 1.4f); }
            float EnRaiz(float x, float z) { float m = 9; foreach (var r in raiz) m = Mathf.Min(m, Trazado1.Lejos(r, x, z)); return m; }

            var piedras = new List<Vector2>();
            float DePlaza(float x, float z) => Mathf.Min((new Vector2(x, z) - Plaza).magnitude - 5, (new Vector2(x * .8f, z) - Pie).magnitude - 5.4f) + (Fb(x * .7f + 40, z * .7f + 40) - .5f) * 1.2f;
            // ---------- Suelo ----------
            Color[] alto = { Lin("7FA83A"), Lin("EAF3FA"), Lin("E9B868"), Lin("9FB08A"), Lin("B79BE0") }, bajo = { Lin("A9743C"), Lin("A9CBE6"), Lin("C98545"), Lin("C9B78E"), Lin("6F78C8") }, roca = { Lin("6E5238"), Lin("7E9CB8"), Lin("9A5A34"), Lin("7B745F"), Lin("5A4C94") };
            var m = new Malla(); var dueno = new List<int>(); const float P = .28f; int W = 112, H = 208;
            for (int j = 0; j <= H; j++)
                for (int i = 0; i <= W; i++)
                {
                    float x = -15.7f + i * P, z = -43 + j * P; int q = 0; float d = 99;
                    for (int k = 0; k < 5; k++) { float e = Isla(k, x, z); if (e < d) { d = e; q = k; } }
                    float dp = DePlaza(x, z); bool plaza = dp < d; if (plaza) d = dp;
                    float f = Fb(x * .9f + 30, z * .9f + 60), y = Mathf.Lerp(-5.5f, 0, Ss(1.3f, -.25f, d)) + Ss(-.2f, -1.6f, d) * (f - .45f) * .4f * Ss(.8f, 1.9f, Mathf.Min(CercaParada(x, z), CercaSenda(x, z)));
                    if (q == 2 && !plaza) y += Ss(-.4f, -2, d) * .32f * Mathf.Abs(Mathf.Sin(x * .9f + z * 1.5f + f * 3)) * Ss(.8f, 1.9f, Mathf.Min(CercaParada(x, z), CercaSenda(x, z)));
                    float senda = Mathf.Min(CercaSenda(x, z), EnRaiz(x, z)); dueno.Add(plaza ? 5 : q);
                    Color c = plaza ? Color.Lerp(Lin("8E9A52"), Lin("B08A54"), Ss(.35f, .6f, f)) : Color.Lerp(bajo[q], alto[q], Ss(.36f, .56f, f));
                    if (!plaza) c = Color.Lerp(bajo[q], c, Ss(.35f, 1.2f, senda + (f - .5f)));
                    c = Color.Lerp(c, plaza ? roca[0] : roca[q], Ss(-.35f, .25f, d));
                    c = Por(c, .72f + .5f * Fb(x * 3 + 9, z * 3 + 9));
                    m.V(new Vector3(x, y, z), Vector3.up, c);
                }
            for (int j = 0; j <= H; j++) for (int i = 0; i <= W; i++) { int k = j * (W + 1) + i; Vector3 a = m.v[Mathf.Max(0, i - 1) + j * (W + 1)], b = m.v[Mathf.Min(W, i + 1) + j * (W + 1)], c = m.v[i + Mathf.Max(0, j - 1) * (W + 1)], d = m.v[i + Mathf.Min(H, j + 1) * (W + 1)]; m.n[k] = Vector3.Cross(d - c, b - a).normalized; }
            for (int trozo = 0; trozo < 6; trozo++)
            {
                var g = new Malla(); var nuevo = new Dictionary<int, int>(); int De(int k) { if (!nuevo.TryGetValue(k, out int v)) nuevo[k] = v = g.V(m.v[k], m.n[k], m.c[k]); return v; }
                for (int j = 0; j < H; j++) for (int i = 0; i < W; i++) { int k = j * (W + 1) + i; if (dueno[k] != trozo || m.v[k].y < -5.4f && m.v[k + W + 2].y < -5.4f) continue; int a = De(k), b = De(k + 1), c = De(k + W + 2), d = De(k + W + 1); g.Tri(a, b, c, Vector3.up); g.Tri(a, c, d, Vector3.up); }
                // Bordillo de piedras: es lo que evita que ruedes al vacío, y se ve
                for (int i = 0; i < 260; i++)
                {
                    float a = i * 6.2832f / 260; Vector2 o = trozo < 5 ? Tierra[trozo] : Plaza + new Vector2(0, 4), d = new Vector2(Mathf.Cos(a), Mathf.Sin(a)); float l = .5f;
                    float Fuera(Vector2 w) => trozo < 5 ? Isla(trozo, w.x, w.y) : DePlaza(w.x, w.y);
                    while (l < 13 && Fuera(o + d * l) < -.42f) l += .05f;
                    Vector2 p = o + d * l; bool junto = false; foreach (Vector2 v in piedras) if ((v - p).sqrMagnitude < .52f) { junto = true; break; }
                    if (junto || EnRaiz(p.x, p.y) < 1.75f || (p - Pie).magnitude < 4.2f) continue;
                    piedras.Add(p); int k = g.v.Count; float e = .4f + .12f * Hs(i, trozo + 60); g.Prisma(Contorno(e, e * .85f, 7, i + trozo * 31), -.5f, .42f + .3f * Hs(i, trozo + 61), .1f, Por(Color.Lerp(trozo < 5 ? roca[trozo] : roca[0], trozo < 5 ? alto[trozo] : Lin("8E9A52"), .45f), 1.1f), Por(trozo < 5 ? roca[trozo] : roca[0], .9f)); g.Mover(new Vector3(p.x, 0, p.y), Quaternion.Euler(0, i * 50, 0), Vector3.one, k);
                }
                Pisable(Cuerpo(trozo, "Suelo " + trozo, g.Guardar("MapaSuelo" + trozo), mColor), Suelo.Tierra);
            }
            // Mar de niebla
            m = new Malla(); Color n0 = Lin("16323C"), n1 = Lin("3E6E74");
            for (int j = 0; j <= 60; j++) for (int i = 0; i <= 44; i++) { float x = -44 + i * 2, z = -62 + j * 2; m.V(new Vector3(x, -4.6f, z), Vector3.up, Color.Lerp(n0, n1, Ss(.4f, .62f, Fb(x * .11f + 20 + Fb(z * .15f + 9, x * .15f + 9), z * .3f + 20)))); if (i > 0 && j > 0) { int k = m.v.Count - 1; m.Tri(k, k - 1, k - 46, Vector3.up); m.Tri(k, k - 46, k - 45, Vector3.up); } }
            Bosque.Objeto("Mar de niebla", grupo, m.Guardar("MapaNiebla"), mColor);

            // ---------- Raíces ----------
            for (int i = 0; i < 5; i++)
            {
                m = new Malla(); var ps = new List<Vector3>(); int N = raiz[i].Count;
                for (int k = 0; k < N; k++) { float t = k / (N - 1f); ps.Add(new Vector3(raiz[i][k].x, -.62f + .5f * Mathf.Sin(t * Mathf.PI) - 1.25f * (1 - Ss(.5f, 2.6f, (raiz[i][k] - raiz[i][0]).magnitude)), raiz[i][k].y)); }
                mundo.tierras[i] = new MundoMapa.Tierra { centro = new Vector3(Tierra[i].x, 0, Tierra[i].y) }; const float v = 1; Color cor = Lin("A87A4C"), mus = Lin("8FB04A");
                m.Tubo(ps, 1.05f, 1.2f, 14, cor, false, .12f);
                for (int l = -1; l < 2; l += 2) { var fino = new List<Vector3>(); for (int k = 0; k < N; k++) { Vector3 dd = (ps[Mathf.Min(N - 1, k + 1)] - ps[Mathf.Max(0, k - 1)]).normalized; fino.Add(ps[k] + Vector3.Cross(Vector3.up, dd).normalized * (l * (1.12f + .07f * Mathf.Sin(k * .5f + i))) + Vector3.up * (.72f + .1f * Mathf.Sin(k * .8f + l))); } m.Tubo(fino, .34f, .4f, 9, cor, false, .3f); }
                m.Pintar((p, n, c) => Por(Vivo(Color.Lerp(c, mus, Ss(.6f, 1, n.y + (Fb(p.x * 2 + 30, p.z * 2 + 60) - .5f) * 1.4f) * .8f), v), .55f + .8f * Fb(p.x * 3 + 30, p.z * 1.2f + 60)));
                Pisable(Cuerpo(i, "Raíz", m.Guardar("MapaRaiz" + i), mRama), Suelo.Madera);
                mundo.tierras[i].camino = ps.ConvertAll(p => p + Vector3.up * 1.15f).ToArray();
                // La savia: dorada si está curada, azul la que estás curando, nada si duerme
                m = new Malla();
                for (int capa = 0; capa < 2; capa++) for (int k = 0; k < N; k++) { Vector3 dd = (ps[Mathf.Min(N - 1, k + 1)] - ps[Mathf.Max(0, k - 1)]).normalized, l = Vector3.Cross(Vector3.up, dd).normalized * (capa == 0 ? .17f : .7f); float h = 1.24f + capa * .02f; Color c = Por(Color.white, capa == 0 ? 1 : .35f); c.a = 1; m.V(ps[k] - l + Vector3.up * h, Vector3.up, c, new Vector2(.001f, .5f)); m.V(ps[k] + l + Vector3.up * h, Vector3.up, c, new Vector2(1, .5f)); if (k > 0) { int b = m.v.Count - 4; m.Tri(b, b + 1, b + 3, Vector3.up); m.Tri(b, b + 3, b + 2, Vector3.up); } }
                Mesh savia = m.Guardar("MapaSavia" + i); mundo.tierras[i].oro = Bosque.Objeto("Savia dorada", grupo, savia, mVetaOro); mundo.tierras[i].azul = Bosque.Objeto("Savia azul", grupo, savia, mVeta);
            }

            // ---------- Lo que crece en cada tierra ----------
            var hojas = new Malla(); m = new Malla(); var ms = new Malla[5]; var hs = new Malla[5]; for (int i = 0; i < 5; i++) { ms[i] = new Malla(); hs[i] = new Malla(); }
            var topes = new GameObject("Topes").transform; topes.SetParent(grupo, false);
            void Sitios(int i, int cuantos, float dentro, float libre, System.Action<Vector3, float> f, float tope = 0)
            {
                m = ms[i]; hojas = hs[i];
                for (int k = 0, h = 0; k < cuantos * 6 && h < cuantos; k++)
                {
                    float r = i == 0 ? 6.6f : 5, x = Tierra[i].x + (Hs(k, i * 7 + 1) * 2 - 1) * r, z = Tierra[i].y + (Hs(k, i * 7 + 2) * 2 - 1) * r;
                    if (Isla(i, x, z) > -dentro || CercaParada(x, z) < libre + .25f || CercaSenda(x, z) < Mathf.Min(libre, 1) || EnRaiz(x, z) < libre + .35f) continue;
                    h++; f(new Vector3(x, -.05f, z), Hs(k, i * 7 + 3));
                    if (tope <= 0) continue;
                    var c = new GameObject("Tope").AddComponent<CapsuleCollider>(); c.transform.SetParent(topes, false); c.transform.localPosition = new Vector3(x, .8f, z); c.radius = tope; c.height = 3;
                }
            }
            void Arbol(Vector3 p, float k, float v)
            {
                float s = .75f + .5f * k; m.Tubo(new[] { p, p + new Vector3(.05f, .5f, 0) * s, p + new Vector3(0, 1.1f, 0) * s }, .13f * s, .07f * s, 6, Vivo(Lin("6B4A30"), v));
                Color c = Vivo(Color.Lerp(Lin("5E9A2C"), Lin("A8C93C"), k), v); m.Esfera(p + Vector3.up * 1.35f * s, Vector3.one * .5f * s, Por(c, .35f), 8, 6);
                for (int q = 0; q < 3; q++) Pegar(hojas, Bosque.Modelo(M.Copa), p + new Vector3(Mathf.Cos(q * 2.1f + k * 6) * .28f, 1.3f + .16f * q, Mathf.Sin(q * 2.1f + k * 6) * .28f) * s, Quaternion.Euler(0, k * 360 + q * 90, 0), Vector3.one * .52f * s, c);
            }
            Sitios(0, 30, .5f, 1.65f, (p, k) => Arbol(p, k, vida[0]), .18f);
            Sitios(0, 60, .3f, .9f, (p, k) => Pegar(hojas, Bosque.Modelo(k < .75f ? M.Hierba : M.Helecho), p, Quaternion.Euler(0, k * 999, 0), Vector3.one * .8f, Vivo(Lin("8FBF3E"), vida[0])));
            Sitios(1, 20, .4f, 1.1f, (p, k) => { float s = .7f + .6f * k; m.Tubo(new[] { p, p + Vector3.up * .6f * s }, .1f * s, .08f * s, 5, Vivo(Lin("5A4638"), vida[1])); for (int q = 0; q < 3; q++) { int a = m.v.Count; m.Tubo(new[] { p + Vector3.up * (.35f + q * .48f) * s, p + Vector3.up * (.7f + q * .5f) * s, p + Vector3.up * (1.05f + q * .52f) * s }, (.62f - q * .15f) * s, .02f, 9, Vivo(Lin("3F9C8E"), vida[1]), false, .3f); m.Pintar((w, n, c) => Color.Lerp(c, Vivo(Lin("F4FAFF"), Mathf.Max(.35f, vida[1])), Ss(.42f, .6f, Fb(w.x * 5 + 90, w.z * 5 + 90)) * .9f), a); } }, 0.4f);
            Sitios(1, 7, .3f, .9f, (p, k) => Cristal(m, p, .22f + .15f * k, 1 + k, Vivo(Lin("A8E4FF"), vida[1]), k * 20), 0.25f);
            Sitios(2, 9, .5f, 1.25f, (p, k) => { float h = .8f + 1.6f * k; int a = m.v.Count; m.Prisma(Contorno(.75f, .62f, 8, k * 50), 0, h, .12f, Vivo(Lin("F0C27A"), vida[2]), Vivo(Lin("C46E3A"), vida[2])); m.Pintar((w, n, c) => Por(c, .8f + .4f * Mathf.Sin(w.y * 9)), a); m.Mover(p, Quaternion.identity, Vector3.one, a); }, 0.7f);
            Sitios(2, 9, .4f, 1, (p, k) => { Color c = Vivo(Lin("5E9A4E"), vida[2]); float s = .7f + .4f * k; m.Tubo(new[] { p, p + Vector3.up * .5f * s, p + Vector3.up * 1.15f * s }, .17f * s, .13f * s, 8, c); m.Esfera(p + Vector3.up * 1.15f * s, Vector3.one * .14f * s, c, 8, 5); foreach (int l in new[] { -1, 1 }) m.Tubo(new[] { p + Vector3.up * (.5f + .1f * l) * s, p + new Vector3(l * .32f, .52f + .1f * l, 0) * s, p + new Vector3(l * .36f, .95f + .1f * l, 0) * s }, .1f * s, .08f * s, 7, c); }, 0.25f);
            Sitios(3, 9, .5f, 1.15f, (p, k) => { Color c = Vivo(Lin("D8CDAA"), vida[3]); float h = .7f + 1.7f * k; for (int q = 0; q < 4; q++) { int a = m.v.Count; m.Prisma(Contorno(.36f, .36f, 8, 3, .02f), q * h / 4, (q + .94f) * h / 4, .04f, c, Por(c, .75f)); m.Mover(p, Quaternion.Euler(0, q * 13, 0), Vector3.one, a); } int b = m.v.Count; m.Prisma(new[] { new Vector2(-.45f, -.45f), new Vector2(.45f, -.45f), new Vector2(.45f, .45f), new Vector2(-.45f, .45f) }, h, h + .2f, .04f, c, Por(c, .7f)); m.Mover(p, Quaternion.identity, Vector3.one, b); }, 0.42f);
            Sitios(3, 9, .4f, 1, (p, k) => Pegar(hojas, Bosque.Modelo(M.Copa), p + Vector3.up * .15f, Quaternion.Euler(0, k * 360, 0), Vector3.one * (.4f + .3f * k), Vivo(Lin("5FA36A"), vida[3])));
            Sitios(4, 20, .4f, 1.1f, (p, k) => { Color c = Vivo(Color.Lerp(Color.Lerp(Lin("FF8AD8"), Lin("7FA8FF"), Ss(.2f, .6f, k)), Lin("8AF0E0"), Ss(.6f, 1, k)), vida[4]); for (int q = 0; q < 3; q++) Cristal(m, p + new Vector3(Mathf.Cos(q * 2.1f), 0, Mathf.Sin(q * 2.1f)) * .22f, .2f + .1f * k, (q == 0 ? 2.1f : 1.1f) * (.6f + .6f * k), c, 14 * (q == 0 ? .3f : 1), q * 120); }, 0.4f);
            // Peñascos que asoman de la niebla
            m = new Malla();
            for (int k = 0; k < 26; k++) { float x = (Hs(k, 71) * 2 - 1) * 15, z = -44 + 66 * Hs(k, 72), d = EnRaiz(x, z) - 1.5f; for (int i = 0; i < 5; i++) d = Mathf.Min(d, Isla(i, x, z)); if (d < 1.4f || z > -5 && Mathf.Abs(x) < 10) continue; int a = m.v.Count; float e = .5f + .8f * Hs(k, 73); m.Prisma(Contorno(e, e * .8f, 9, k), -5, -1.6f + e, .2f, Lin("6F8A50"), Lin("5A5348")); m.Mover(new Vector3(x, 0, z), Quaternion.identity, Vector3.one, a); }
            Bosque.Objeto("Peñascos", grupo, m.Guardar("MapaPenascos"), mColor);
            // Zarzas que cierran las tierras dormidas
            Mesh mata = Marana("MapaMarana", 9, .95f, .8f, 11);
            for (int i = 0; i < 5; i++)
            {
                var zs = new List<Transform>();
                void Zarza(Vector3 p, float giro, float e, bool cierra) { Transform t = Bosque.Objeto("Zarza", grupo, mata, mColor, p).transform; t.localRotation = Quaternion.Euler(0, giro, 0); t.localScale = Vector3.one * e; zs.Add(t); if (!cierra) return; var c = t.gameObject.AddComponent<CapsuleCollider>(); c.radius = 1.15f; c.height = 6; }
                Vector3[] cam = mundo.tierras[i].camino; int N = cam.Length, k0 = N - 1; while (k0 > 3 && DePlaza(cam[k0].x, cam[k0].z) < -.1f) k0--;
                for (int k = k0; k >= 2; k -= 3) Zarza(cam[k] + Vector3.down * .55f, k * 50, 1.15f, true); // la primera es la más cercana a la plaza
                Vector3 al = Vector3.Cross(Vector3.up, cam[k0] - cam[k0 - 1]).normalized * 1.35f; if (i > 0) { Zarza(cam[k0] + al + Vector3.down * .5f, 30, .95f, true); Zarza(cam[k0] - al + Vector3.down * .5f, 80, .95f, true); }
                for (int k = 0; k < 7; k++) { Vector2 p = Tierra[i] + new Vector2(Mathf.Cos(k * .9f + i), Mathf.Sin(k * .9f + i)) * 3.9f; if (CercaParada(p.x, p.y) > 1.2f) Zarza(new Vector3(p.x, 0, p.y), k * 77, .8f, false); }
                mundo.tierras[i].zarzas = zs.ToArray();
            }

            // ---------- Paradas ----------
            Mesh Disco(string n, float r, Color centro) { var d = new Malla(); d.Prisma(Contorno(r * .72f, r * .72f, 16, 3, .02f), .2f, .28f, .03f, centro, Lin("6A6250")); return d.Guardar(n); }
            var discos = new Mesh[2, 3]; for (int b = 0; b < 2; b++) { float r = b == 1 ? 1.15f : .8f; discos[b, 0] = Disco("MapaDiscoOro" + b, r, Lin("FFC23A")); discos[b, 1] = Disco("MapaDiscoAzul" + b, r, Lin("8FE4FF")); discos[b, 2] = Disco("MapaDiscoOscuro" + b, r, Lin("565060")); }
            for (int q = 0; q < 20; q++)
            {
                var (p, i, k) = paradas[q]; int jefe = k == 3 ? 1 : 0; float r = jefe == 1 ? 1.15f : .8f; var donde = new Vector3(p.x, 0, p.y); m = ms[i]; int a = m.v.Count;
                m.Prisma(Contorno(r, r, 16, q, .04f), 0, .22f, .07f, Lin("E6DCC0"), Lin("8F8770")); m.Mover(donde, Quaternion.identity, Vector3.one, a);
                var P0 = new MundoMapa.Parada { p = donde }; mundo.paradas[q] = P0;
                GameObject Estado(string n, int e, Material brillo, float tam) { GameObject g = Bosque.Objeto(n, grupo, discos[jefe, e], mColor, donde); if (brillo != null) Bosque.Objeto("Brillo", g.transform, cuadro, brillo, Vector3.up * .45f).transform.localScale = Vector3.one * r * tam; return g; }
                P0.hecha = Estado("Parada hecha", 0, mBrillo, 3.6f); P0.actual = Estado("Parada abierta", 1, mAzulBrillo, 5.2f); P0.cerrada = Estado("Parada cerrada", 2, null, 0);
                if (k == 3) continue;
                var hueco = donde + new Vector3(r + .4f, .1f, .5f); P0.gema = GemaMapa(grupo, hueco, .33f, true); P0.hueco = GemaMapa(grupo, hueco, .33f, false);
                Vector2 A = p, B = paradas[q + 1].p, d = (B - A).normalized, n = new Vector2(-d.y, d.x) * .2f; float L = (B - A).magnitude; var l = new Malla();
                for (int s = 0; s <= 8; s++) { Vector2 o = A + d * (.75f + (L - 1.6f) * s / 8) + n * Mathf.Sin(s * .8f) * 1.3f * Mathf.Sin(s / 8f * 3.14f); l.V(new Vector3(o.x - n.x, .2f, o.y - n.y), Vector3.up, Color.white, new Vector2(.001f, .5f)); l.V(new Vector3(o.x + n.x, .2f, o.y + n.y), Vector3.up, Color.white, new Vector2(1, .5f)); if (s > 0) { int v = l.v.Count - 4; l.Tri(v, v + 1, v + 3, Vector3.up); l.Tri(v, v + 3, v + 2, Vector3.up); } }
                Mesh senda = l.Guardar("MapaSenda" + q); P0.sendaOro = Bosque.Objeto("Senda dorada", grupo, senda, mVetaOro); P0.sendaAzul = Bosque.Objeto("Senda azul", grupo, senda, mVeta);
            }
            Guardianes(ms, vida, Vivo);
            for (int i = 0; i < 5; i++)
            {
                Cuerpo(i, "Cosas " + i, ms[i].Guardar("MapaCosas" + i), mColor); if (hs[i].v.Count > 0) Cuerpo(i, "Hojas " + i, hs[i].Guardar("MapaHojas" + i), Bosque.matPlantas);
                Vector2 g = Paradas(i)[3]; mundo.tierras[i].destello = Bosque.Objeto("Destello del guardián", grupo, cuadro, mBrillo, new Vector3(g.x, 1.6f, g.y)).transform; mundo.tierras[i].destello.localScale = Vector3.one * 9;
                mundo.tierras[i].destello.gameObject.SetActive(false);
            }
            Vector2 sc = Paradas(0)[3]; Ciervo ciervo = CrearCiervo(new Vector3(sc.x + 1.9f, 0, sc.y + 1.2f), 215, 0); ciervo.transform.SetParent(grupo, true); ciervo.transform.localScale = Vector3.one * .95f; cuerpos[0].AddRange(ciervo.GetComponentsInChildren<MeshRenderer>(true));

            ArbolMapa(mundo, cuerpos, Cuerpo);
            PuertaMapa(mundo);
            for (int i = 0; i < 5; i++) mundo.tierras[i].cuerpos = cuerpos[i].ToArray();
            mundo.centro = cuerpos[5].ToArray();
            return mundo;
        }

        static void Pisable(GameObject g, Suelo suelo) { g.AddComponent<MeshCollider>().sharedMesh = g.GetComponent<MeshFilter>().sharedMesh; if (suelo != Suelo.Tierra) g.AddComponent<Superficie>().suelo = suelo; }

        [MenuItem("IntrepidBall/Reconstruir mapa")]
        public static void ConstruirMapa()
        {
            var escena = Empezar(0); Bosque.Empezar();
            Juego juego = CrearJuego("mapa", 999, 999, new Vector3(Paradas(0)[0].x, .8f, Paradas(0)[0].y));
            Object.DestroyImmediate(juego.GetComponent<Fantasma>().visual.gameObject); Object.DestroyImmediate(juego.GetComponent<Fantasma>());
            juego.alturaMuerte = -3.2f; juego.bola.velocidadMaxima = 7.5f; juego.bola.aceleracion = 30;
            MundoMapa mundo = ConstruirMundo();
            juego.mapa = new GameObject("Mapa").AddComponent<Mapa>(); juego.mapa.mundo = mundo;
            PantallaMapa(juego.marcador.transform, juego.mapa, juego.marcador.telon.transform);
            Ambiente am = CrearAmbiente(juego.bola); juego.ambiente = am; mundo.ambiente = am; AmbienteMapa(am);
            juego.camara = Object.FindAnyObjectByType<CamaraCenital>(); juego.camara.GetComponent<Camera>().farClipPlane = 220; juego.camara.GetComponent<Camera>().backgroundColor = new Color32(70, 112, 112, 255);
            CamaraCenital c = juego.camara; c.inclinacion = 52; c.proporcion = 1.9f; c.anchoMinimo = 13.6f; c.altoMinimo = 24; c.bolaAbajo = .1f; c.medioCamino = 0; c.adelantoLateral = .25f; c.suavidad = .25f;
            CrearSonido(juego.bola);
            EditorSceneManager.SaveScene(escena, EscenaMapa);
            Trazado1.Elegir(1); RegistrarEscenas();
        }

        static void AmbienteMapa(Ambiente a)
        {
            a.enabled = false; a.sombra = null; a.haciaElSol = new Vector3(-7, 10, -3); a.sol = Por(Lin("FFD890"), 1.45f); a.cielo = Por(Lin("9CC4CC"), .55f); a.suelo = Por(Lin("4A4A3A"), .5f); a.niebla = Lin("9CC8B8"); a.borde = Lin("0E2228"); a.alturaNiebla = -1.4f; a.densidadNiebla = .2f; a.abismo = 0; a.enabled = true;
        }

        static void Cristal(Malla m, Vector3 p, float r, float h, Color c, float ladeo, float giro = 0)
        {
            int a = m.v.Count; var b = new Vector3[6]; var t = new Vector3[6]; Vector3 punta = new Vector3(0, h, 0);
            for (int i = 0; i < 6; i++) { float w = i * 1.0472f; b[i] = new Vector3(Mathf.Cos(w) * r, 0, Mathf.Sin(w) * r); t[i] = b[i] * .85f + Vector3.up * h * .76f; }
            for (int i = 0; i < 6; i++) { int j = (i + 1) % 6; Vector3 f = b[i] + b[j]; Color k = Por(c, .7f + .55f * Hs(i, h * 7)); m.Cara(k, f, b[i], b[j], t[j], t[i]); m.Cara(Por(k, 1.35f), f + Vector3.up, t[i], t[j], punta); }
            m.Mover(p, Quaternion.Euler(0, giro, 0) * Quaternion.Euler(0, 0, -ladeo), Vector3.one, a);
        }

        static GameObject GemaMapa(Transform padre, Vector3 p, float r, bool tiene)
        {
            var m = new Malla(); var b = new Vector3[6]; for (int i = 0; i < 6; i++) { float w = i * 1.0472f + .52f; b[i] = new Vector3(Mathf.Cos(w), 0, Mathf.Sin(w)) * r; }
            if (tiene)
            {
                for (int i = 0; i < 6; i++) { int j = (i + 1) % 6; Vector3 f = b[i] + b[j], h = Vector3.up * r * .75f; Color k = Por(Lin("2BE08A"), .75f + .6f * Hs(i, 4)); m.Cara(k, f + Vector3.up * .3f, b[i], b[j], b[j] * .55f + h, b[i] * .55f + h); m.Cara(Lin("B8FFDA"), Vector3.up, b[i] * .55f + h, b[j] * .55f + h, h); }
                GameObject g = Bosque.Objeto("Gema", padre, m.Guardar(r > .35f ? "MapaGemaPuerta" : "MapaGema"), mGema, p); Bosque.Objeto("Brillo", g.transform, cuadro, mVerdeBrillo, Vector3.up * .35f).transform.localScale = Vector3.one * r * 6; return g;
            }
            var o = new Vector3[6]; for (int i = 0; i < 6; i++) o[i] = b[i] * 1.28f + Vector3.up * .06f;
            for (int i = 0; i < 6; i++) { int j = (i + 1) % 6; m.Cara(Lin("CDBE98"), Vector3.up, o[i], o[j], b[j] + Vector3.up * .06f, b[i] + Vector3.up * .06f); m.Cara(Lin("0C1418"), Vector3.up, b[i], b[j], Vector3.down * .02f); }
            return Bosque.Objeto("Hueco de gema", padre, m.Guardar(r > .35f ? "MapaHuecoPuerta" : "MapaHueco"), mColor, p);
        }

        /// Un guardián por tierra. Los dormidos son una silueta de piedra.
        static void Guardianes(Malla[] ms, float[] vida, System.Func<Color, float, Color> vivo)
        {
            Malla m;
            Vector3 En(int i) { Vector2 q = Paradas(i)[3]; return new Vector3(q.x, .25f, q.y); }
            Color C(string h, int i) => vida[i] > 0 ? vivo(Lin(h), vida[i]) : Lin("5C5668"); int k;
            // Nieve: oso
            m = ms[1]; k = m.v.Count; Color o = C("F2F6FA", 1); m.Esfera(new Vector3(0, .75f, 0), new Vector3(.55f, .55f, .8f), o, 14, 9); m.Esfera(new Vector3(0, .95f, -.85f), new Vector3(.34f, .32f, .38f), o, 12, 8); m.Esfera(new Vector3(0, .85f, -1.2f), new Vector3(.15f, .13f, .16f), Por(o, .8f), 8, 6);
            foreach (int l in new[] { -1, 1 }) { m.Esfera(new Vector3(l * .24f, 1.23f, -.78f), Vector3.one * .11f, o, 7, 5); foreach (float z in new[] { -.45f, .45f }) m.Tubo(new[] { new Vector3(l * .33f, .6f, z), new Vector3(l * .35f, 0, z) }, .2f, .19f, 8, o); }
            m.Mover(En(1), Quaternion.Euler(0, -25, 0), Vector3.one, k);
            // Desierto: serpiente
            m = ms[2]; k = m.v.Count; o = C("D8763A", 2); var ps = new Vector3[26]; for (int i = 0; i < 26; i++) { float t = i / 25f, w = t * 11; float r = .95f - .55f * t; ps[i] = new Vector3(Mathf.Cos(w) * r, .2f + t * t * 1.5f, Mathf.Sin(w) * r); } m.Tubo(ps, .17f, .22f, 9, o); m.Esfera(ps[25] + new Vector3(0, .1f, -.2f), new Vector3(.25f, .18f, .38f), o, 10, 7); m.Mover(En(2), Quaternion.identity, Vector3.one, k);
            // Ruinas: tortuga con caparazón de piedra
            m = ms[3]; k = m.v.Count; o = C("6E9A7C", 3); m.Esfera(new Vector3(0, .4f, 0), new Vector3(.85f, .62f, .95f), C("B8AC88", 3), 11, 7, d => 1 + .1f * Mathf.Sin(d.x * 9) * Mathf.Sin(d.z * 9)); m.Esfera(new Vector3(0, .42f, -1.12f), new Vector3(.24f, .22f, .34f), o, 9, 6); foreach (int l in new[] { -1, 1 }) foreach (float z in new[] { -.55f, .55f }) m.Esfera(new Vector3(l * .8f, .18f, z), new Vector3(.32f, .15f, .22f), o, 8, 5); m.Mover(En(3), Quaternion.Euler(0, -20, 0), Vector3.one, k);
            // Cristal: polilla
            m = ms[4]; k = m.v.Count; o = C("E8B8FF", 4); m.Esfera(new Vector3(0, .8f, 0), new Vector3(.17f, .17f, .65f), o, 9, 7); foreach (int l in new[] { -1, 1 }) { m.Cara(C("9AD0FF", 4), Vector3.up, new Vector3(l * .1f, .85f, -.35f), new Vector3(l * 1.25f, 1.15f, -.95f), new Vector3(l * 1.45f, 1.1f, -.25f), new Vector3(l * .1f, .85f, .1f)); m.Cara(C("FF9ADC", 4), Vector3.up, new Vector3(l * .1f, .83f, .05f), new Vector3(l * 1.15f, 1, .15f), new Vector3(l * .85f, .95f, .85f), new Vector3(l * .1f, .83f, .4f)); } m.Mover(En(4), Quaternion.Euler(0, 15, 0), Vector3.one, k);
        }

        delegate GameObject Pone(int i, string nombre, Mesh malla, Material mat, Vector3 donde = default);
        static void ArbolMapa(MundoMapa mundo, List<Renderer>[] cuerpos, Pone cuerpo)
        {
            var m = new Malla(); const float V = 1; Color vivo(Color c, float v) => c; Vector3 pie = new Vector3(Pie.x, 0, Pie.y); Color corteza = Lin("B08050"), musgo = Lin("93B048");
            const int L = 40, H = 14; float Radio(float a, float h) => (1.75f + 1.9f * Mathf.Exp(-h * .8f) + .9f * Ss(6, 10, h)) * (1 + (.1f + .22f * Mathf.Exp(-h * .6f)) * Mathf.Sin(a * 5 + .6f + .15f * h) + .06f * Mathf.Sin(a * 13 + h));
            for (int j = 0; j <= H; j++) for (int i = 0; i <= L; i++) { float a = i % L * 6.2832f / L, h = -.4f + j * .72f, r = Radio(a, h), da = Radio(a + .05f, h) - Radio(a - .05f, h); var d = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a)); var t = new Vector3(-d.z, 0, d.x); float hueco = Ss(1.15f, .5f, new Vector2(Mathf.DeltaAngle(a * Mathf.Rad2Deg, 270) * Mathf.Deg2Rad * r, (h - 2.5f) * .7f).magnitude); Color c = Color.Lerp(corteza, musgo, Ss(.45f, .75f, Fb(a * 4 + 3, h + 5)) * .5f); c = Por(vivo(c, .4f + .6f * V), .6f + .8f * (.5f + .5f * Mathf.Sin(a * 13 + h)) * Fb(a * 6 + 1, h * 2 + 4)); m.V(d * (r - .7f * hueco) + Vector3.up * h, (d - t * (da / .1f / r) * .7f).normalized, Color.Lerp(c, Por(Lin("FFB040"), .5f + V), hueco * .85f)); }
            for (int j = 0; j < H; j++) for (int i = 0; i < L; i++) { int k = j * (L + 1) + i; m.Tri(k, k + 1, k + L + 2, m.n[k] + m.n[k + 1]); m.Tri(k, k + L + 2, k + L + 1, m.n[k] + m.n[k + 1]); }
            for (int q = 0; q < 5; q++) { float a = (200 + q * 35) * Mathf.Deg2Rad; var d = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a)); var ps = new Vector3[8]; for (int i = 0; i < 8; i++) { float t = i / 7f; ps[i] = d * (2.4f + 3.6f * t) + new Vector3(-d.z, 0, d.x) * Mathf.Sin(t * 5 + q) * .4f * t + Vector3.up * Mathf.Lerp(.55f, -.2f, t); } int k = m.v.Count; m.Tubo(ps, .8f, .3f, 10, corteza, false, .3f); m.Pintar((p, n, c) => Por(vivo(Color.Lerp(c, musgo, .6f * Ss(.6f, 1, n.y)), 1), .65f + .7f * Fb(p.x * 2 + 30, p.z * 2 + 30)), k); }
            m.Mover(Vector3.zero, Quaternion.identity, Vector3.one * 1.3f); Pisable(cuerpo(5, "Gran Árbol", m.Guardar("MapaArbol"), mRama, pie), Suelo.Madera);
            // Cinco ramas: cada una florece cuando curas su tierra. De izquierda a derecha: ruinas, nieve, bosque, desierto, cristal
            int[] orden = { 3, 1, 0, 2, 4 };
            for (int q = 0; q < 5; q++)
            {
                float x = (q - 2) / 2f; const float v = 1; int i = orden[q]; m = new Malla(); Vector3 A = new Vector3(x * 1.2f, 8.4f, 0), C = new Vector3(x * 7.4f, 12.6f - Mathf.Abs(x) * 3.2f, 1.2f - Mathf.Abs(x) * 2.6f), B = Vector3.Lerp(A, C, .5f) + Vector3.up * 1.1f; int k = m.v.Count;
                m.Tubo(new[] { A + Vector3.down, A, Vector3.Lerp(A, B, .6f), B, Vector3.Lerp(B, C, .6f), C }, 1, .3f, 10, corteza);
                for (int r = 0; r < 7; r++) { float w = r * .9f + q; Vector3 D = C + new Vector3(Mathf.Cos(w) * 1.9f, .5f + .8f * Hs(r, q), Mathf.Sin(w) * 1.6f); m.Tubo(new[] { Vector3.Lerp(B, C, .5f + .07f * r), Vector3.Lerp(C, D, .5f) + Vector3.up * .3f, D }, .2f, .04f, 6, corteza); }
                m.Pintar((p, n, c) => Por(vivo(c, .25f + .75f * v), .6f + .8f * Fb(p.x * 3 + 60, p.y * 3 + 30)), k);
                m.Mover(Vector3.zero, Quaternion.identity, Vector3.one * 1.3f); cuerpo(i, "Rama " + i, m.Guardar("MapaRama" + i), mRama, pie);
                Color hoja = Color.Lerp(Lin("8FC23A"), Lin("F2C84A"), .15f + .2f * Mathf.Abs(x)); Vector3 centro = C * 1.3f;
                var brotes = new Malla(); var copa = new Malla(); var fondo = new Malla(); fondo.Esfera(Vector3.zero, new Vector3(2, 1.3f, 1.7f), Por(hoja, .3f), 12, 8);
                for (int r = 0; r < 9; r++) { float w = r * 2.4f; Pegar(brotes, Bosque.Modelo(M.Copa), new Vector3(Mathf.Cos(w) * 1.9f, .6f, Mathf.Sin(w) * 1.6f), Quaternion.Euler(0, r * 70, 0), Vector3.one * .5f, hoja); }
                for (int r = 0; r < 30; r++) { float w = r * 2.4f, s = Mathf.Sqrt((r + .5f) / 30f); Pegar(copa, Bosque.Modelo(M.Copa), new Vector3(Mathf.Cos(w) * s * 2.5f, 1.3f * (1 - s) + .3f, Mathf.Sin(w) * s * 2.1f), Quaternion.Euler(0, r * 70, 0), Vector3.one * .95f, Color.Lerp(hoja, Lin("D8E878"), Hs(r, q) * .5f)); }
                foreach (Malla y in new[] { brotes, copa, fondo }) y.Mover(Vector3.zero, Quaternion.identity, Vector3.one * 1.3f);
                MundoMapa.Tierra t0 = mundo.tierras[i]; t0.brotes = cuerpo(i, "Brotes " + i, brotes.Guardar("MapaBrotes" + i), Bosque.matPlantas, pie + centro).transform; t0.copa = cuerpo(i, "Copa " + i, copa.Guardar("MapaCopa" + i), Bosque.matPlantas, pie + centro).transform;
                GameObject fo = Bosque.Objeto("Fondo", t0.copa, fondo.Guardar("MapaCopaFondo" + i), mColor); cuerpos[i].Add(fo.GetComponent<Renderer>());
            }
            mundo.corazon = Forma(PrimitiveType.Sphere, "Corazón", pie + new Vector3(0, 3.1f, -2.6f), Vector3.one * (.5f + .7f * V), mLuz).transform; mundo.resplandor = Bosque.Objeto("Resplandor", grupo, cuadro, mBrillo, pie + new Vector3(0, 3.8f, -3)).transform; mundo.resplandor.localScale = Vector3.one * (4 + 8 * V);
        }

        /// La puerta redonda partida en dos, con diez huecos y la lava asomando por la rendija.
        static void PuertaMapa(MundoMapa mundo)
        {
            Vector3 c = new Vector3(Plaza.x, .05f, Plaza.y); const bool abierta = false; var m = new Malla(); Color piedra = Lin("A89C80"), oscura = Lin("5E5648");
            const float R = 3.7f, r1 = 2.55f; const int N = 60;
            for (int i = 0; i < N; i++) { float a = i * 6.2832f / N, b = (i + 1) * 6.2832f / N; Vector3 A = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a)), B = new Vector3(Mathf.Cos(b), 0, Mathf.Sin(b)), h = Vector3.up * .38f; Color k = Por(piedra, .8f + .35f * Hs(i / 6, 2) + .1f * Hs(i, 3)); m.Cara(k, Vector3.up, A * R + h, B * R + h, B * r1 + h, A * r1 + h); m.Cara(Por(k, .6f), A, A * R + h, B * R + h, B * (R + .1f), A * (R + .1f)); m.Cara(Por(k, .5f), -A, A * r1 + h, B * r1 + h, B * r1, A * r1); }
            float hueco = abierta ? 1.35f : .13f;
            foreach (int l in new[] { -1, 1 })
            {
                // Media hoja con anillos grabados; la rendija va quebrada como una grieta
                for (int an = 0; an < 5; an++)
                    for (int i = 0; i < 16; i++)
                    {
                        float ra = r1 * an / 5f, rb = r1 * (an + .93f) / 5f, a = (-90 + i * 11.25f) * Mathf.Deg2Rad, b = (-90 + (i + 1) * 11.25f) * Mathf.Deg2Rad; Vector3 Q(float r, float w) { float x = Mathf.Cos(w) * r, z = Mathf.Sin(w) * r, g = hueco + .1f * Mathf.Sin(z * 5) * l; x = Mathf.Max(x, 0) * (r1 - hueco) / r1 + g; if (new Vector2(x, z).magnitude > r1) { x = Mathf.Sqrt(Mathf.Max(0, r1 * r1 - z * z)); } return new Vector3(l * x, .24f + (abierta ? -.1f : 0), z); }
                        m.Cara(Por(an % 2 == 0 ? piedra : oscura, .7f + .3f * Hs(i, an)), Vector3.up, Q(ra, a), Q(rb, a), Q(rb, b), Q(ra, b));
                    }
            }
            GameObject puerta = Bosque.Objeto("Puerta de brasa", grupo, m.Guardar("MapaPuerta"), mColor, c); Pisable(puerta, Suelo.Piedra); mundo.puerta = puerta.transform; mundo.lava = new Transform[3]; mundo.huecos = new GameObject[10]; mundo.gemas = new GameObject[10];
            // Lava debajo
            m = new Malla(); for (int i = 0; i < 40; i++) { float a = i * .15708f, b = a + .15708f; Color k = Color.Lerp(Lin("FF5A14"), Lin("FFC84A"), Hs(i, 6)); m.Tri(m.V(Vector3.zero, Vector3.up, Lin("FFE08A")), m.V(new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a)) * r1, Vector3.up, k), m.V(new Vector3(Mathf.Cos(b), 0, Mathf.Sin(b)) * r1, Vector3.up, k), Vector3.up); }
            Material mLava = Mat("Lava", "FFFFFF", 1); mLava.SetColor("_EmissionColor", new Color(1.1f, .2f, .02f)); Bosque.Objeto("Lava", grupo, m.Guardar("MapaLava"), mLava, c + Vector3.up * .1f);
            for (int i = 0; i < 3; i++) { Transform t = Bosque.Objeto("Resplandor de lava", grupo, cuadro, mNaranjaBrillo, c + new Vector3(0, .6f, (i - 1) * 1.5f)).transform; t.localScale = Vector3.one * 3.4f; mundo.lava[i] = t; }
            for (int i = 0; i < 10; i++) { float a = (90 - 36 * (i + .5f)) * Mathf.Deg2Rad; var h = c + new Vector3(Mathf.Cos(a) * 3.12f, .36f, Mathf.Sin(a) * 3.12f); mundo.huecos[i] = GemaMapa(grupo, h, .4f, false); mundo.gemas[i] = GemaMapa(grupo, h, .4f, true); }
        }

        // ---------- Pantalla ----------

        /// Dibuja las formas blancas de la interfaz: panel redondeado, gema y estrella.
        static readonly Dictionary<string, Sprite> hechos = new Dictionary<string, Sprite>();
        static Sprite Icono(string nombre, int borde, System.Func<float, float, float> dentro, int lado = 96)
        {
            string ruta = $"{Carpeta}/Texturas/ui_{nombre}.png"; if (hechos.TryGetValue(nombre, out Sprite ya) && ya != null) return ya; int N = lado; float e = 96f / N;
            var t = new Texture2D(N, N, TextureFormat.RGBA32, false);
            for (int y = 0; y < N; y++) for (int x = 0; x < N; x++) t.SetPixel(x, y, new Color(1, 1, 1, Mathf.Clamp01(.5f - dentro((x + .5f - N / 2f) * e, (y + .5f - N / 2f) * e) / e)));
            System.IO.File.WriteAllBytes(ruta, t.EncodeToPNG()); Object.DestroyImmediate(t); AssetDatabase.ImportAsset(ruta);
            var i = (TextureImporter)AssetImporter.GetAtPath(ruta); i.textureType = TextureImporterType.Sprite; i.spriteImportMode = SpriteImportMode.Single; i.mipmapEnabled = false; i.alphaIsTransparency = true; i.textureCompression = TextureImporterCompression.Uncompressed; i.spriteBorder = Vector4.one * borde; i.SaveAndReimport();
            return hechos[nombre] = AssetDatabase.LoadAssetAtPath<Sprite>(ruta);
        }

        static void PantallaMapa(Transform lienzo, Mapa mapa, Transform telon)
        {
            Marcador mk = lienzo.GetComponent<Marcador>(); mk.aviso.rectTransform.anchoredPosition = new Vector2(0, 300);
            Sprite panel = SpritePanel, hexa = SpriteGema, estrella = SpriteEstrella;
            Color oscuro = new Color(.035f, .1f, .11f, .86f), vacio = new Color(.22f, .33f, .34f, 1), verde = new Color(.2f, .89f, .57f, 1), oro = new Color(1, .8f, .3f, 1);
            var medio = new Vector2(.5f, .5f); Color gris = new Color(.7f, .81f, .79f);

            Image cont = Imagen(lienzo, "Contador de gemas", panel, oscuro, new Vector2(.5f, 1), new Vector2(0, -52), new Vector2(170, 70)); Imagen(cont.transform, "Gema", hexa, verde, new Vector2(0, .5f), new Vector2(42, 0), new Vector2(36, 36));
            mapa.contador = Letra(cont.transform, "Cuenta", medio, new Vector2(20, 0), new Vector2(110, 60), 30, TextAnchor.MiddleCenter, Color.white);
            Image ver = Imagen(lienzo, "Ver todo", panel, oscuro, new Vector2(1, 1), new Vector2(-84, -52), new Vector2(144, 70)); Letra(ver.transform, "Texto", medio, Vector2.zero, new Vector2(140, 60), 24, TextAnchor.MiddleCenter, Color.white).text = "Ver todo"; mapa.verTodo = ver.rectTransform;

            Image f = Imagen(lienzo, "Ficha", panel, oscuro, new Vector2(.5f, 0), new Vector2(0, 24), new Vector2(664, 210)); f.rectTransform.pivot = new Vector2(.5f, 0); f.gameObject.AddComponent<CanvasGroup>(); mapa.ficha = f.rectTransform;
            var ar = new Vector2(0, 1);
            mapa.titulo = Letra(f.transform, "Título", ar, new Vector2(240, -46), new Vector2(410, 50), 36, TextAnchor.MiddleLeft, Color.white); mapa.titulo.fontStyle = FontStyle.Bold;
            mapa.detalle = Letra(f.transform, "Detalle", ar, new Vector2(330, -88), new Vector2(590, 36), 22, TextAnchor.MiddleLeft, gris);
            mapa.estrellas = new Image[3]; for (int i = 0; i < 3; i++) mapa.estrellas[i] = Imagen(f.transform, "Estrella", estrella, vacio, ar, new Vector2(58 + i * 52, -152), new Vector2(46, 46));
            mapa.gema = Imagen(f.transform, "Gema", hexa, vacio, ar, new Vector2(232, -152), new Vector2(40, 40)); mapa.textoGema = Letra(f.transform, "Texto de la gema", ar, new Vector2(352, -152), new Vector2(180, 40), 20, TextAnchor.MiddleLeft, gris);
            Image j = Imagen(f.transform, "Jugar", panel, new Color(1, .84f, .35f), new Vector2(1, 1), new Vector2(-116, -148), new Vector2(180, 84)); mapa.jugar = j.rectTransform; mapa.rotuloJugar = Letra(j.transform, "Texto", medio, Vector2.zero, new Vector2(170, 70), 32, TextAnchor.MiddleCenter, new Color(.09f, .14f, .12f)); mapa.rotuloJugar.text = "Jugar"; mapa.rotuloJugar.fontStyle = FontStyle.Bold;
            mapa.fila = new Image[10]; for (int i = 0; i < 10; i++) mapa.fila[i] = Imagen(f.transform, "Hueco", hexa, vacio, ar, new Vector2(62 + i * 60, -152), new Vector2(46, 46));
            mapa.llena = oro; mapa.vacia = vacio; mapa.gemaLlena = verde;
            foreach (RectTransform b in new[] { mk.sonido, mk.centrar }) { Image im = b.GetComponent<Image>(); im.sprite = panel; im.type = Image.Type.Sliced; im.color = oscuro; }
            mk.sonido.anchoredPosition = new Vector2(-84, -126); mk.sonido.sizeDelta = new Vector2(144, 56); mk.centrar.anchoredPosition = new Vector2(84, -52); mk.centrar.sizeDelta = new Vector2(144, 70);
            // Borrar los datos: pequeño y apartado, y siempre pregunta antes.
            Image bo = Imagen(lienzo, "Borrar datos", panel, oscuro, new Vector2(0, 1), new Vector2(84, -126), new Vector2(144, 56)); Letra(bo.transform, "Texto", medio, Vector2.zero, new Vector2(140, 50), 20, TextAnchor.MiddleCenter, gris).text = "Borrar datos"; mapa.borrar = bo.rectTransform;
            Image tapa = Imagen(lienzo, "Ventana de borrar", null, new Color(.01f, .04f, .05f, .8f), medio, Vector2.zero, Vector2.zero); tapa.rectTransform.anchorMin = Vector2.zero; tapa.rectTransform.anchorMax = Vector2.one; mapa.ventana = tapa.rectTransform;
            Image caja = Imagen(tapa.transform, "Caja", panel, Noche, medio, Vector2.zero, new Vector2(620, 400));
            Letra(caja.transform, "Título", medio, new Vector2(0, 130), new Vector2(560, 60), 38, TextAnchor.MiddleCenter, Color.white, true).text = "¿Borrar todos los datos?";
            Letra(caja.transform, "Texto", medio, new Vector2(0, 28), new Vector2(550, 130), 25, TextAnchor.MiddleCenter, gris).text = "Perderás récords, estrellas, gemas y skins, y el juego empezará desde la introducción. No se puede deshacer.";
            Image no = Imagen(caja.transform, "Cancelar", panel, new Color(1, .84f, .35f), medio, new Vector2(-142, -122), new Vector2(256, 88)); Letra(no.transform, "Texto", medio, Vector2.zero, new Vector2(250, 80), 30, TextAnchor.MiddleCenter, new Color(.09f, .14f, .12f)).text = "Cancelar"; mapa.noBorrar = no.rectTransform;
            Image si = Imagen(caja.transform, "Borrar", panel, new Color(.62f, .2f, .18f), medio, new Vector2(142, -122), new Vector2(256, 88)); Letra(si.transform, "Texto", medio, Vector2.zero, new Vector2(250, 80), 30, TextAnchor.MiddleCenter, Color.white).text = "Borrar todo"; mapa.siBorrar = si.rectTransform;
            tapa.gameObject.SetActive(false);
            telon.SetAsLastSibling();
        }
    }
}
