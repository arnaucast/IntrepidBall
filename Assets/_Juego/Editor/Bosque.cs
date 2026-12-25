using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using static IntrepidBall.Editor.Malla;
using T1 = IntrepidBall.Editor.Trazado1;

namespace IntrepidBall.Editor
{
    /// Viste el nivel 1: suelo, agua, árboles, hierba, piedras y la sombra dibujada.
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    static class Bosque
    {
        public enum M { Hierba, Helecho, Flor, Caida, Copa, CopaB, CopaLejos, Nucleo, Roca, Guijarro, Tronco, TroncoB, Monolito, Losa, LosaB, Seta, Zarza,
            Arbol, ArbolB, Arbusto, ArbustoB, ArbustoBayas, RocaA, RocaB, RocaC, ZarzaB } // desde aquí, los modelos de Blender (Nuevos)

        static readonly Dictionary<string, List<Vegetacion.Pieza>> trozos = new Dictionary<string, List<Vegetacion.Pieza>>();
        static readonly List<Vector4> tapas = new List<Vector4>(); // x, z, radio, fuerza: oscurecen el suelo junto a las cosas
        static readonly List<(Vector3 p, float k, Color c)> brillos = new List<(Vector3, float, Color)>();
        /// Losas del camino (x, z, radio): al pisarlas suenan a piedra.
        public static readonly List<Vector3> Losas = new List<Vector3>();
        static Mesh[] modelos;
        static System.Random azar;
        public static Material matPlantas, matSolido, matSeta, matTapa, matSuelo, matAgua, matBrillo, matRayo;

        const float X0 = -32, Z0 = -24, AnchoMapa = 64, PxMetro = 8;
        static float LargoMapa => T1.Fin + 38;
        static float Denso => T1.Fin / 280f; // la misma vegetación por metro en todos los mapas

        static float R(float a, float b) => a + (float)azar.NextDouble() * (b - a);
        static float R01 => (float)azar.NextDouble();
        static Color Mez(Color a, Color b, float t) => Color.Lerp(a, b, t);

        public static void Empezar()
        {
            azar = new System.Random(11);
            trozos.Clear(); tapas.Clear(); Losas.Clear(); brillos.Clear();
            modelos = CrearModelos();
        }

        // ---------- modelos ----------

        static readonly Color Piedra = Lin("B9AB8C"), Musgo = Lin("7F9A44"), Corteza = Lin("5A4230");

        static Mesh[] CrearModelos()
        {
            var m = new Mesh[17];
            var a = new Malla();
            for (int i = 0; i < 5; i++) a.Brizna(i * 1.2566f + Hs(i, 3), .05f, .36f * (.7f + .6f * Hs(i, 1)), .42f * (.6f + .8f * Hs(i, 7)), .42f, 1);
            m[0] = a.Guardar("Hierba");
            a = new Malla();
            for (int i = 0; i < 8; i++) a.Brizna(i * .785f + Hs(i, 9) * .3f, .13f, .42f * (.7f + .6f * Hs(i, 1)), .95f * (.6f + .8f * Hs(i, 7)), .5f, 1);
            m[1] = a.Guardar("Helecho");
            a = new Malla();
            for (int i = 0; i < 5; i++)
            {
                int k = a.v.Count; Vector3 u = Vector3.up; var b = new Color(1, 1, 1, .6f);
                a.V(new Vector3(0, .08f, 0), u, b); a.V(new Vector3(.3f, .16f, .6f), u, b); a.V(new Vector3(0, .24f, 1.05f), u, b); a.V(new Vector3(-.3f, .16f, .6f), u, b);
                a.Tri(k, k + 1, k + 2, u); a.Tri(k, k + 2, k + 3, u);
                a.Mover(Vector3.zero, Quaternion.Euler(0, i * 72, 0), Vector3.one, k);
            }
            a.Esfera(new Vector3(0, .14f, 0), Vector3.one * .26f, Lin("FFCF40"), 5, 3);
            m[2] = a.Guardar("Flor");
            a = new Malla(); Hoja(a, Vector3.zero, Quaternion.identity, 1, Vector3.up, Color.white); m[3] = a.Guardar("HojaCaida");
            m[4] = Copa(150, 1, 5, "Copa"); m[5] = Copa(130, 1.12f, 6, "CopaB"); m[6] = Copa(44, 1.75f, 7, "CopaLejos");
            a = new Malla(); a.Esfera(Vector3.zero, Vector3.one, new Color(1, 1, 1, .1f), 7, 4); m[7] = a.Guardar("Nucleo");
            a = new Malla();
            a.Esfera(Vector3.zero, new Vector3(1, .8f, 1), Color.white, 10, 7, d => .78f + .45f * Fb(d.x * 1.3f + 5, d.y * 1.3f + d.z * 1.7f + 5, 3));
            a.Pintar((p, n, c) => Por(Mez(Lin("7D7A70"), Lin("6F8D3A"), Ss(.25f, .7f, n.y + (Fb(p.x * 3, p.z * 3) - .5f) * .9f)), .55f + .5f * Ss(-.7f, .5f, p.y)));
            m[8] = a.Guardar("Roca");
            a = new Malla(); a.Prisma(Contorno(1, 1, 6, 4), -.6f, .6f, .35f, Color.white, Por(Color.white, .7f)); m[9] = a.Guardar("Guijarro");
            m[10] = Arbol(3, "TroncoA"); m[11] = Arbol(8, "TroncoB");
            a = new Malla();
            var ct = Contorno(.6f, .45f, 6, 3, .2f);
            a.Prisma(ct, -.4f, 1.7f, .12f, Piedra, Por(Piedra, .8f));
            for (int i = 0; i < a.v.Count; i++) { Vector3 p = a.v[i]; float k = 1 - p.y * .13f; if (p.y > 1) p.y += p.x * .5f; a.v[i] = new Vector3(p.x * k, p.y, p.z * k - p.y * .1f); }
            a.Pintar((p, n, c) => Por(Mez(c, Musgo, Ss(.35f, .9f, n.y * .7f + Fb(p.x * 3, p.z * 3 + p.y) * .5f)), .5f + .55f * Ss(-.2f, 1.6f, p.y)));
            m[12] = a.Guardar("Monolito");
            for (int k = 0; k < 2; k++)
            {
                a = new Malla(); a.Prisma(Contorno(.56f, .5f, 6 + k, 12 + k, .14f), -.4f, .06f, .05f, Color.white, Por(Color.white, .6f));
                m[13 + k] = a.Pintar((p, n, c) => Por(c, .88f + .25f * Fb(p.x * 5 + k, p.z * 5))).Guardar("Losa" + "AB"[k]);
            }
            m[15] = Seta();
            a = new Malla(); Zarza(a, 5, 1, 21); m[16] = a.Guardar("Zarza");
            if (Nuevos.Activo)
            {
                System.Array.Resize(ref m, 26); string[] n = { "arbol", "arbol_b", "arbusto", "arbusto_b", "arbusto_bayas", "roca_a", "roca_b", "roca_c", "zarza_b" };
                for (int i = 0; i < n.Length; i++) m[17 + i] = Nuevos.Malla(n[i]);
            }
            return m;
        }

        /// Mata de zarza: tallos que se arquean hacia fuera, con púas claras.
        public static void Zarza(Malla a, int tallos, float tam, int semilla, string tono = "4A2433")
        {
            Color palo = Lin(tono), pua = Lin("E9D9B0");
            for (int i = 0; i < tallos; i++)
            {
                float g = i * 6.283f / tallos + Hs(i, semilla) * .6f, l = tam * (.8f + .5f * Hs(i, semilla + 1)), alto = tam * (.55f + .4f * Hs(i, semilla + 2)), tuerce = (Hs(i, semilla + 3) - .5f) * 1.6f;
                var ps = new Vector3[5];
                for (int k = 0; k < 5; k++) { float t = k / 4f, gg = g + tuerce * t; ps[k] = new Vector3(Mathf.Cos(gg) * l * t, .05f + alto * Mathf.Sin(t * 2.5f), Mathf.Sin(gg) * l * t); }
                a.Tubo(ps, .1f * tam, .035f * tam, 4, palo, false, .1f);
                for (int k = 1; k < 5; k++)
                {
                    Vector3 d = (ps[k] - ps[k - 1]).normalized, lado = Vector3.Cross(d, Vector3.up).normalized * (k % 2 == 0 ? 1 : -1);
                    Pua(a, Vector3.Lerp(ps[k - 1], ps[k], .6f), (lado + Vector3.up * .5f + d * .3f).normalized, .27f * tam, .055f * tam, pua);
                }
                Pua(a, ps[4], (ps[4] - ps[3]).normalized, .34f * tam, .05f * tam, pua);
            }
        }

        public static void Pua(Malla a, Vector3 b, Vector3 d, float largo, float r, Color c)
        {
            Vector3 u = Vector3.Cross(d, Mathf.Abs(d.y) > .9f ? Vector3.right : Vector3.up).normalized * r, w = Vector3.Cross(d, u).normalized * r, p = b + d * largo;
            Vector3[] q = { b + u, b - u * .5f + w * .87f, b - u * .5f - w * .87f };
            for (int i = 0; i < 3; i++) { Vector3 f = (q[i] + q[(i + 1) % 3]) / 2 - b; a.Cara(i == 0 ? c : Por(c, .7f), f, q[i], q[(i + 1) % 3], p); }
        }

        static void Hoja(Malla a, Vector3 p, Quaternion q, float k, Vector3 normal, Color c)
        {
            int i = a.V(p + q * new Vector3(0, 0, -.62f) * k, normal, c);
            a.V(p + q * new Vector3(.3f, .1f, -.05f) * k, normal, c); a.V(p + q * new Vector3(0, -.02f, .62f) * k, normal, c); a.V(p + q * new Vector3(-.3f, .1f, -.05f) * k, normal, c);
            a.Tri(i, i + 1, i + 2, q * Vector3.up); a.Tri(i, i + 2, i + 3, q * Vector3.up);
        }

        static Mesh Copa(int hojas, float tam, int semilla, string nombre)
        {
            var r = new System.Random(semilla); float Q(float x, float y) => x + (float)r.NextDouble() * (y - x);
            var a = new Malla();
            for (int i = 0; i < hojas; i++)
            {
                float g = Q(0, 6.283f), t = Mathf.Pow(Q(0, 1), .75f) * 1.75f;
                var d = new Vector3(Mathf.Sin(t) * Mathf.Cos(g), Mathf.Cos(t), Mathf.Sin(t) * Mathf.Sin(g));
                Quaternion q = Quaternion.FromToRotation(Vector3.up, (d + new Vector3(Q(-.5f, .5f), Q(-.2f, .5f), Q(-.5f, .5f))).normalized) * Quaternion.Euler(0, Q(0, 360), 0);
                float az = Q(0, 1);
                Hoja(a, Vector3.Scale(d, new Vector3(1, .8f, 1)) * Q(.8f, 1.05f), q, .36f * tam * Q(.8f, 1.35f), d, new Color(az * az, 0, 0, .35f));
            }
            return a.Guardar(nombre);
        }

        static Mesh Arbol(int semilla, string nombre)
        {
            var r = new System.Random(semilla); float Q(float x, float y) => x + (float)r.NextDouble() * (y - x);
            var a = new Malla();
            a.Tubo(new[] { new Vector3(0, -.5f, 0), new Vector3(.05f, .9f, .1f), new Vector3(-.05f, 2, -.1f), new Vector3(0, 3, 0) }, .42f, .17f, 6, Corteza);
            for (int i = 0; i < 5; i++)
            {
                float g = i * 1.257f + Q(-.3f, .3f), l = Q(1, 2.1f);
                var ps = new Vector3[4];
                for (int k = 0; k < 4; k++) { float t = k / 3f; ps[k] = new Vector3(Mathf.Cos(g + t * .5f) * l * t, (1 - t) * .38f - t * .12f, Mathf.Sin(g + t * .5f) * l * t); }
                a.Tubo(ps, .22f, .06f, 4, Corteza);
            }
            return a.Pintar((p, n, c) => Por(Mez(Corteza, Musgo, Ss(.45f, .95f, n.y + (Fb(p.x * 1.5f + 9, p.z * 1.5f + 9) - .5f) * 1.1f)), .7f + .6f * Fb(p.x * 4 + 9, p.z * 4 + p.y * 3 + 9, 3))).Guardar(nombre);
        }

        static Mesh Seta()
        {
            var a = new Malla();
            Vector2[] perfil = { new Vector2(0, .62f), new Vector2(.25f, .605f), new Vector2(.45f, .57f), new Vector2(.65f, .485f), new Vector2(.8f, .38f), new Vector2(.93f, .22f), new Vector2(1, .06f), new Vector2(.92f, -.03f), new Vector2(.3f, .03f) };
            const int L = 18;
            for (int j = 0; j < perfil.Length; j++)
                for (int i = 0; i <= L; i++)
                {
                    float g = i * Mathf.PI * 2 / L; Vector2 q = perfil[j], s = perfil[Mathf.Min(j + 1, perfil.Length - 1)] - perfil[Mathf.Max(0, j - 1)];
                    a.V(new Vector3(q.x * Mathf.Cos(g), q.y, q.x * Mathf.Sin(g)), new Vector3(-s.y * Mathf.Cos(g), s.x, -s.y * Mathf.Sin(g)).normalized, Por(Color.white, .6f + .65f * q.y));
                }
            for (int j = 0; j < perfil.Length - 1; j++)
                for (int i = 0; i < L; i++) { int k = j * (L + 1) + i, b = k + L + 1; Vector3 f = a.n[k] + a.n[b + 1]; a.Tri(k, k + 1, b + 1, f); a.Tri(k, b + 1, b, f); }
            a.Tubo(new[] { new Vector3(0, -.85f, 0), new Vector3(0, .05f, 0) }, .3f, .2f, 7, Lin("E9DCC0"));
            return a.Uv(p => new Vector2(p.x / 2.1f + .5f, .5f - p.z / 2.1f)).Guardar("Seta");
        }

        public static Mesh Modelo(M m) => modelos[(int)m];

        // ---------- colocar ----------

        static string Capa(M t) => t >= M.RocaA ? "NuevoDuro" : t >= M.Arbol ? "NuevoVerde" : t <= M.Nucleo ? "Plantas" : t == M.Seta ? "Setas" : "Piedras";

        public static void Poner(M tipo, Vector3 p, Vector3 giro, Vector3 tam, Color color, string grupo = "")
        {
            string clave = $"{grupo}|{Capa(tipo)}|{Mathf.FloorToInt((p.z + 24) / 12):00}|{(p.x < -12 ? 3 : p.x < -7 ? 0 : p.x > 12 ? 4 : p.x > 7 ? 2 : 1)}"; // lo lejano va aparte: en vertical no se ve ni se dibuja
            if (!trozos.TryGetValue(clave, out var l)) trozos[clave] = l = new List<Vegetacion.Pieza>();
            l.Add(new Vegetacion.Pieza { posicion = p, giro = giro, tam = tam, color = Raiz(color), tipo = (int)tipo });
        }

        public static void Tapar(float x, float z, float r, float k) => tapas.Add(new Vector4(x, z, r, k));
        public static void Brillar(Vector3 p, float tam, string color, float fuerza) { Color c = Por(Lin(color), fuerza); c.a = 1; brillos.Add((p, tam, c)); }

        /// Grupo de una copa que brota desde este punto.
        public static string Brote(Vector3 p) => System.FormattableString.Invariant($"hojas@{p.x:0.00};{p.y:0.00};{p.z:0.00}");

        public static void Frondosa(Vector3 p, float r, bool lejos = false, string grupo = "")
        {
            if (Nuevos.Activo)
            {
                float t = r / .74f, tono = R(.78f, 1);
                Poner(lejos || R01 < .6f ? M.ArbustoB : grupo == "" && R01 < .4f ? M.ArbustoBayas : M.Arbusto, p - Vector3.up * (.42f * t), new Vector3(0, R(0, 360), 0), Vector3.one * t, new Color(tono, tono, tono, 1), grupo);
                return;
            }
            Poner(M.Nucleo, p - Vector3.up * r * .1f, Vector3.zero, new Vector3(.68f, .56f, .68f) * r, Por(Lin("1F5A2C"), .6f), grupo);
            var c = Color.white; c.a = grupo == "" ? R(.25f, .75f) : R(.05f, .45f);
            Poner(lejos ? M.CopaLejos : R01 < .5f ? M.Copa : M.CopaB, p, new Vector3(R(-12, 12), R(0, 360), R(-12, 12)), Vector3.one * r, c, grupo);
        }

        public static void Seta(float x, float z, float s, float y = -99) =>
            Poner(M.Seta, new Vector3(x, (y < -90 ? T1.Alt(x, z) : y) + s * .7f, z), new Vector3(R(-7, 7), R(0, 360), R(-7, 7)), Vector3.one * s, Color.white);

        public static void Monolito(float x, float z, float k)
        {
            float y = T1.Alt(x, z);
            Poner(M.Monolito, new Vector3(x, y, z), new Vector3(R(-6, 6), R(-25, 25), R(-6, 6)), Vector3.one * k, Por(Color.white, .95f));
            Tapar(x, z, 1.5f * k, .6f);
            Brillar(new Vector3(x, y + 1.6f * k, z - .15f), 1.1f * k, "58FFD0", .5f);
        }

        /// Reparte la vegetación por todo el mapa, siempre fuera del camino.
        public static void Plantar()
        {
            // Árboles: los de primera fila son detallados; los de detrás solo los ve un PC y son sencillos.
            for (float z = -20; z < T1.Fin + 12; z += 3.1f)
                for (int lado = -1; lado <= 1; lado += 2)
                    for (int fila = 0; fila < 6; fila++)
                    {
                        float zz = z + R(-1, 1), x = lado * (6.2f + fila * 3.9f + R(-.7f, .7f)), rr = R(1.2f, 1.7f) * (fila > 1 ? 1.35f : 1);
                        for (int k = 0; k < 14 && T1.Sd(x, zz) < rr * 1.15f + .25f; k++) x += lado * .35f;
                        if (T1.Sd(x, zz) < rr * 1.15f + .25f || T1.Agua(x, zz) < 1.1f || Mathf.Abs(x) > 29 || T1.Hueco(x, zz) < 1.2f) continue;
                        float y = T1.Alt(x, zz), h = R(2.1f, 3.1f);
                        if (Nuevos.Activo)
                        {
                            float t = .62f * rr, tono = R(.8f, 1);
                            Poner(fila == 0 ? M.Arbol : M.ArbolB, new Vector3(x, y, zz), new Vector3(R(-3, 3), R(0, 360), R(-3, 3)), new Vector3(t, t * R(.68f, .85f), t), new Color(tono, tono, tono, 1));
                            Tapar(x, zz, rr * 1.7f, .6f);
                            continue;
                        }
                        Poner(R01 < .5f ? M.Tronco : M.TroncoB, new Vector3(x, y, zz), new Vector3(0, R(0, 360), 0), new Vector3(1, h / 3, 1) * Mathf.Lerp(.8f, 1.1f, R01), Color.white);
                        Tapar(x, zz, rr * 1.7f, .6f);
                        int n = fila < 2 ? 3 : 2;
                        for (int i = 0; i < n; i++)
                        {
                            float g = i * 6.283f / n + R(0, 1), d = i > 0 ? rr * .75f : 0;
                            Frondosa(new Vector3(x + Mathf.Cos(g) * d, y + h + R(-.4f, .5f) - (i > 0 ? .5f : -.3f), zz + Mathf.Sin(g) * d), rr * R(.65f, .85f), fila > 1);
                        }
                    }
            // Matorral bajo donde el seto separa dos carriles del circuito
            for (float z = 0; z < 20 && T1.Mapa == 1; z += .62f)
                foreach (float x in new[] { -1.95f, 1.95f })
                    if (T1.Sd(x, z) is var d && d > .24f)
                    {
                        float k = Mathf.Min(R(.42f, .6f), d + .22f);
                        Frondosa(new Vector3(x + R(-.06f, .06f), T1.Alt(x, z) + .18f, z), k, true);
                        Tapar(x, z, .9f, .45f);
                    }

            for (int i = 0; i < 1980 * Denso; i++)
            {
                float x = R(-15, 18), z = R(-14, T1.Fin + 2), d = T1.Sd(x, z), s = R(.14f, .6f) * (d > .5f ? 1 : .6f);
                if (d < .08f || d > 1.7f || T1.Hueco(x, z) < .1f) continue;
                float y = T1.Alt(x, z);
                if (Nuevos.Activo) { float t = R(.72f, 1); Poner(s < .34f ? M.RocaC : R01 < .5f ? M.RocaA : M.RocaB, new Vector3(x, y - s * .15f, z), new Vector3(R(-10, 10), R(0, 360), R(-10, 10)), Vector3.one * (s * 1.25f), new Color(t, t, t, 1)); Tapar(x, z, s * 2.2f, .55f); continue; }
                Poner(M.Roca, new Vector3(x, y + s * .25f, z), new Vector3(R(-17, 17), R(0, 360), R(-17, 17)), new Vector3(R(.9f, 1.4f), 1, R(.9f, 1.3f)) * s, Por(Color.white, R(.7f, 1)));
                Tapar(x, z, s * 2.2f, .55f);
            }
            for (int i = 0; i < 690 * Denso; i++)
            {
                float x = R(-14, 17), z = R(-12, T1.Fin + 2), d = T1.Sd(x, z);
                if (d < .15f || d > 2.2f || T1.Agua(x, z) < .5f || T1.Hueco(x, z) < .3f) continue;
                for (int k = azar.Next(1, 4); k > 0; k--) { float X = x + R(-.35f, .35f), Z = z + R(-.35f, .35f); if (T1.Sd(X, Z) > .05f) Seta(X, Z, R(.1f, .28f)); }
                Tapar(x, z, .5f, .4f);
            }
            for (int i = 0; i < 1190 * Denso; i++)
            {
                float x = R(-14, 17), z = R(-12, T1.Fin + 2), k = R(.55f, 1.1f);
                if (T1.Sd(x, z) < .4f || T1.Agua(x, z) < .5f || T1.Hueco(x, z) < .3f) continue;
                if (Nuevos.Activo)
                {
                    // Los helechos en estrella destacaban demasiado: pocos, pequeños y apagados; el resto, arbustos bajos.
                    if (R01 < .3f) Poner(M.Helecho, new Vector3(x, T1.Alt(x, z), z), new Vector3(R(-6, 6), R(0, 360), 0), Vector3.one * (k * .6f), Mez(Lin("2A4C1E"), Lin("5F7F30"), R(.1f, .9f)));
                    else if (T1.Sd(x, z) > .5f + k * .3f) { float t = R(.75f, 1); Poner(M.ArbustoB, new Vector3(x, T1.Alt(x, z) - .1f, z), new Vector3(0, R(0, 360), 0), new Vector3(k, k * .7f, k) * .75f, new Color(t, t, t, 1)); }
                    Tapar(x, z, k, .3f);
                    continue;
                }
                Poner(M.Helecho, new Vector3(x, T1.Alt(x, z), z), new Vector3(R(-6, 6), R(0, 360), 0), Vector3.one * k, Mez(Lin("2F6A26"), Lin("7FAE35"), R(.1f, .9f)));
                Tapar(x, z, k, .3f);
            }
            // El zarzal invade los bordes: primero suelto, al final por todas partes. Siempre fuera de lo que se pisa.
            for (int i = 0; i < 2600 * Denso; i++)
            {
                float x = R(-9, 9), z = R(100, T1.Fin + 2), d = T1.Sd(x, z), k = R(.55f, 1.15f);
                if (R01 > T1.Maleza(z) * .75f || d < k * .55f + .1f || d > 3.4f || T1.Agua(x, z) < .8f || x > 7.5f && z < 131) continue;
                Poner(Nuevos.Activo ? M.ZarzaB : M.Zarza, new Vector3(x, T1.Alt(x, z) - .08f, z), new Vector3(R(-10, 10), R(0, 360), R(-10, 10)), Vector3.one * k, Por(Color.white, R(.7f, 1.05f)));
                Tapar(x, z, k * 1.3f, .4f);
            }
            // Guijarros del arroyo: se ve el fondo, así que se pisa
            for (int i = 0; i < 900 && T1.Arroyo != null; i++)
            {
                float x = R(-16, 11), z = T1.CentroArroyo + R(-6, 6), k = R(.07f, .24f);
                if (T1.Arroyo.Q(x, z) > -.25f) continue;
                Poner(M.Guijarro, new Vector3(x, T1.Alt(x, z) + k * .3f, z), new Vector3(0, R(0, 360), 0), new Vector3(k * 1.3f, k * .5f, k), Por(Lin("D8CBA6"), R(.65f, 1)));
            }
            // Losas de una civilización antigua, hundidas en el camino
            var losas = new List<Vector2>();
            for (int i = 0; i < 3600 * Denso && losas.Count < 200 * Denso; i++)
            {
                float x = R(-5, 5), z = R(-3, T1.Fin - 2); var q = new Vector2(x, z);
                if (T1.Sd(x, z) > -.6f || T1.Agua(x, z) < 1 || Fb(x * .4f + 8, z * .4f) < .47f || losas.Exists(o => (o - q).sqrMagnitude < 1.1f) || Salto(z)) continue;
                losas.Add(q); float k = R(.65f, 1); Losas.Add(new Vector3(x, z, k * .55f));
                Poner(R01 < .5f ? M.Losa : M.LosaB, new Vector3(x, (T1.ConTerrazas ? T1.Terraza(x, z) : T1.Nivel(z)) - .02f, z), new Vector3(0, R(0, 360), 0), new Vector3(k, 1, k), Por(Mez(Mez(Piedra, Musgo, R(0, .55f)), Lin("A07C50"), .35f), R(.6f, .95f) * Mathf.Min(1, Relieve(x, z, 0))));
                Tapar(x, z, k * .95f, .3f);
            }
            for (int i = 0; i < 5550 * Denso; i++)
            {
                float x = R(-14, 7), z = R(-8, T1.Fin), d = T1.Sd(x, z), k = R(.05f, .14f);
                if (d > .1f || T1.Agua(x, z) < .3f || (d < -.7f && R01 < .6f) || Salto(z)) continue;
                Poner(M.Guijarro, new Vector3(x, T1.Alt(x, z) + k * .15f, z), new Vector3(0, R(0, 360), 0), new Vector3(k * 1.3f, k * .6f, k), Por(Lin("B8A888"), R(.7f, 1)));
            }
            for (int i = 0; i < 2100 * Denso; i++)
            {
                float x = R(-14, 7), z = R(-8, T1.Fin), k = R(.13f, .24f);
                if (T1.Sd(x, z) > .2f || T1.Agua(x, z) < .4f) continue;
                Poner(M.Caida, new Vector3(x, T1.Alt(x, z) + .05f, z), new Vector3(R(-17, 17), R(0, 360), R(-17, 17)), Vector3.one * k, Mez(Lin("3F8A30"), Lin("D3D35A"), R01));
            }

            Color h0 = Lin("2F6A26"), h1 = Lin("7FAE35"), h2 = Lin("CDD45A");
            if (Nuevos.Activo) { h0 = Lin("2A4C1E"); h1 = Lin("5F7F30"); h2 = Lin("8F9A42"); } // los verdes de los arbustos de Blender
            for (int zona = 0; zona < 2; zona++) // cerca, tupida; lejos, menos matas y más grandes
                for (int i = 0; i < (zona == 0 ? 36000 : 11500) * Denso; i++)
                {
                    float x = zona == 0 ? R(-8, 8) : R01 < .5f ? R(-20, -8) : R(8, 22), z = R(-15, T1.Fin + 4), d = T1.Sd(x, z);
                    if (d < -.8f || (d < -.12f && R01 > .16f * Ss(-.8f, -.1f, d)) || T1.Agua(x, z) < .3f || T1.Hueco(x, z) < .2f) continue;
                    float k = R(.72f, 1.36f) * (d < .3f ? .7f : 1) * (zona == 0 ? 1 : 1.5f), t = Fb(x * .5f + 40, z * .5f) + R(-.2f, .2f);
                    if (Nuevos.Activo) k *= .78f;
                    Color c = t < .5f ? Mez(h0, h1, t * 2) : Mez(h1, h2, (t - .5f) * 2.4f);
                    Poner(M.Hierba, new Vector3(x, T1.Alt(x, z) - .03f, z), new Vector3(0, R(0, 360), 0), new Vector3(k, k * .9f, k), Por(c, .45f + .75f * Oclusion(x, z)));
                }
            Color[] fl = { Lin("FFFFFF"), Lin("FFD9EC"), Lin("FFE27A"), Lin("C9B2FF") };
            for (int g = 0; g < 430 * Denso * (T1.Mapa == 0 ? 3 : 1); g++)
            {
                float X = R(-10, 12), Z = R(-10, T1.Fin + 2); Color c = fl[azar.Next(4)];
                for (int i = 0; i < 8; i++)
                {
                    float x = X + R(-.8f, .8f), z = Z + R(-.8f, .8f), k = R(.1f, .18f);
                    if (T1.Sd(x, z) < .05f || R01 < T1.Maleza(z) * .8f || T1.Agua(x, z) < .4f || T1.Hueco(x, z) < .3f) continue;
                    Poner(M.Flor, new Vector3(x, T1.Alt(x, z) + R(.2f, .42f), z), new Vector3(R(-20, 20), R(0, 360), R(-20, 20)), Vector3.one * k, c);
                }
            }
            for (int i = 0; i < 540 * Denso; i++) { float z = R(-8, T1.Fin); Brillar(new Vector3(R(-7, 7), R(.6f, 3) + (T1.ConTerrazas ? T1.Terraza(0, z) : 0), z), R(.08f, .2f), "FFF2C0", R(.4f, .9f)); }
        }

        /// Sombra y luz de los desniveles: oscuro al pie de un muro y donde cae la sombra de una terraza,
        /// claro en el borde de arriba. Desde arriba es lo que hace que se lea la altura.
        static float Relieve(float x, float z, float y)
        {
            float k = 1 + (T1.ConTerrazas ? .02f * T1.Terraza(x, z) : .07f * T1.Nivel(z));
            void Sube(float borde, float alto)
            {
                float d = borde - z, l = .7f + alto * .75f;
                if (d > 0 && d < l) k *= Mathf.Lerp(.24f, 1, Mathf.Pow(d / l, .7f));
                if (d <= 0 && d > -.9f) k *= 1.22f;
            }
            void Baja(float borde, float alto)
            {
                float d = z - borde, l = .6f + alto * 1.05f;
                if (d > 0 && d < l) k *= d < l * .72f ? .3f : Mathf.Lerp(.3f, 1, (d - l * .72f) / (l * .28f));
                if (d <= 0 && d > -.8f) k *= 1.2f;
            }
            if (T1.ConTerrazas)
            {
                // Al pie de cada escalón, sombra; en el filo de arriba, luz.
                float aqui = T1.Terraza(x, z);
                foreach (var (dx, dz) in new[] { (0f, 1f), (0f, -1f), (1f, 0f), (-1f, 0f) })
                {
                    foreach (float l in new[] { .5f, 1f, 1.7f }) if (T1.Terraza(x + dx * l, z + dz * l) > aqui + .5f) { k *= .3f + .3f * l; break; }
                    if (T1.Terraza(x + dx * .7f, z + dz * .7f) < aqui - .5f) k *= 1.25f;
                }
                if (T1.Pozo(x, z, out _) is var p && p < .7f) k *= p > .25f ? 1.3f : .35f;
                return k;
            }
            if (T1.Mapa == 1 && x > -8 && x < 8) { Sube(27, .7f); Sube(32.4f, .7f); Sube(75.5f, .9f); Sube(97, 3); Baja(38, 1.4f); Baja(78.5f, .9f); Baja(111, 3); }
            return y < -.12f ? k * Mathf.Lerp(1, .38f, Ss(-.12f, -1.1f, y)) : k;
        }

        static bool Salto(float z) => T1.ConTerrazas && Mathf.Abs(T1.Terraza(0, z + .9f) - T1.Terraza(0, z - .9f)) > .5f || T1.Mapa == 1 && (Mathf.Abs(z - 27) < .9f || Mathf.Abs(z - 32.4f) < .9f || Mathf.Abs(z - 38) < .9f || Mathf.Abs(z - 75.5f) < .7f || Mathf.Abs(z - 78.5f) < .7f || Mathf.Abs(z - 97) < .9f || Mathf.Abs(z - 111) < .9f);

        static float Oclusion(float x, float z)
        {
            float o = 1;
            foreach (Vector4 t in CercaDe(x, z))
            {
                float dx = x - t.x, dz = z - t.y, q = (dx * dx + dz * dz) / (t.z * t.z);
                if (q < 1) o *= 1 - t.w * (1 - q) * (1 - q);
            }
            return o;
        }

        // Las tapas se agrupan por casillas para no recorrerlas todas en cada punto.
        static Dictionary<Vector2Int, List<Vector4>> rejilla; static int contadas = -1;
        static readonly List<Vector4> nada = new List<Vector4>();
        static List<Vector4> CercaDe(float x, float z)
        {
            if (contadas != tapas.Count)
            {
                contadas = tapas.Count; rejilla = new Dictionary<Vector2Int, List<Vector4>>();
                foreach (Vector4 t in tapas)
                    for (int i = Mathf.FloorToInt((t.x - t.z) / 2); i <= Mathf.FloorToInt((t.x + t.z) / 2); i++)
                        for (int j = Mathf.FloorToInt((t.y - t.z) / 2); j <= Mathf.FloorToInt((t.y + t.z) / 2); j++)
                        {
                            var k = new Vector2Int(i, j);
                            if (!rejilla.TryGetValue(k, out var l)) rejilla[k] = l = new List<Vector4>();
                            l.Add(t);
                        }
            }
            return rejilla.TryGetValue(new Vector2Int(Mathf.FloorToInt(x / 2), Mathf.FloorToInt(z / 2)), out var r) ? r : nada;
        }

        // ---------- crear objetos ----------

        public static void Levantar(Transform padre, Transform tapaTunel, Transform tapaGema, Transform hojas)
        {
            foreach (var par in trozos)
            {
                string[] k = par.Key.Split('|');
                // "hojas@x;y;z": copas que brotan solas, cada una con su propio eje.
                Vector3 eje = Vector3.zero;
                if (k[0].StartsWith("hojas@"))
                {
                    float[] e = System.Array.ConvertAll(k[0].Substring(6).Split(';'), t => float.Parse(t, System.Globalization.CultureInfo.InvariantCulture));
                    eje = new Vector3(e[0], e[1], e[2]); k[0] = "hojas";
                    for (int i = 0; i < par.Value.Count; i++) { var pieza = par.Value[i]; pieza.posicion -= eje; par.Value[i] = pieza; }
                }
                var g = new GameObject($"{k[1]} {k[2]}{"icdID"[int.Parse(k[3])]}");
                g.SetActive(false);
                g.transform.SetParent(k[0] == "tunel" ? tapaTunel : k[0] == "gema" ? tapaGema : k[0] == "hojas" ? hojas : padre, false);
                g.transform.localPosition = eje;
                var v = g.AddComponent<Vegetacion>();
                v.modelos = modelos;
                v.copas = new bool[modelos.Length];
                v.copas[(int)M.Copa] = v.copas[(int)M.CopaB] = v.copas[(int)M.CopaLejos] = true;
                v.datos = Vegetacion.Empaquetar(par.Value);
                Pintable(g.GetComponent<MeshRenderer>(), k[1] == "NuevoDuro" ? Nuevos.duro : k[1] == "NuevoVerde" ? (k[0] != "" ? Nuevos.tapa : Nuevos.plantas) : k[0] != "" ? matTapa : k[1] == "Plantas" ? matPlantas : k[1] == "Setas" ? matSeta : matSolido);
                g.SetActive(true);
            }
            if (T1.Mapa != 2) Suelo(padre);
            foreach (T1.Rio r in T1.Rios) CrearAgua(padre, r);
            Laminas(padre);
        }

        public static void Pintable(MeshRenderer r, Material m)
        {
            r.sharedMaterial = m;
            r.shadowCastingMode = ShadowCastingMode.Off;
            r.receiveShadows = false;
            r.lightProbeUsage = LightProbeUsage.Off;
            r.reflectionProbeUsage = ReflectionProbeUsage.Off;
        }

        public static GameObject Objeto(string nombre, Transform padre, Mesh m, Material mat, Vector3 p = default)
        {
            var g = new GameObject(nombre);
            g.transform.SetParent(padre, false);
            g.transform.localPosition = p;
            g.AddComponent<MeshFilter>().sharedMesh = m;
            Pintable(g.AddComponent<MeshRenderer>(), mat);
            return g;
        }

        static void Suelo(Transform padre)
        {
            Color a = Lin("8A6A42"), b = Lin("B8925C"), v1 = Lin("3F7030"), v0 = Lin("234A24"), roca = Lin("5A4A34");
            var xs = new List<float>();
            for (float x = T1.Mapa == 3 ? -42 : -31; x < (T1.Mapa == 3 ? -36 : -16); x += 1.5f) xs.Add(x);
            for (int i = T1.Mapa == 3 ? -108 : -48; i <= (T1.Mapa == 3 ? 69 : 54); i++) xs.Add(i / 3f);
            for (float x = T1.Mapa == 3 ? 24 : 19.5f; x <= 32; x += 1.5f) xs.Add(x);
            const int Filas = 36;
            for (int tr = 0; tr < Mathf.CeilToInt((T1.Fin + 32) / 12); tr++)
            {
                float z0 = -21 + tr * 12;
                var m = new Malla();
                for (int j = 0; j <= Filas; j++)
                    foreach (float x in xs)
                    {
                        const float h = .15f;
                        float z = z0 + j / 3f, y = T1.Alt(x, z), d = T1.Sd(x, z), q = T1.Agua(x, z);
                        float ex = (T1.Alt(x + h, z) - T1.Alt(x - h, z)) / (2 * h), ez = (T1.Alt(x, z + h) - T1.Alt(x, z - h)) / (2 * h);
                        bool escalon = d < .3f && Mathf.Abs(ez) > 1.5f && q > .5f;
                        Color c = Mez(a, b, Fb(x * 1.1f + 20, z * 1.1f + 20) * 1.6f - .3f);
                        float bo = Ss(-.45f, .25f, d + (Fb(x * 2.5f + 20, z * 2.5f + 20) - .5f) * .9f);
                        c = Mez(c, Mez(v0, v1, Fb(x * .9f + 20, z * .9f + 20) * 1.5f - .2f), bo);
                        c = Mez(c, roca, Ss(.7f, 1.5f, Mathf.Sqrt(ex * ex + ez * ez)) * .7f + Ss(.35f, -.1f, q) * .8f);
                        if (T1.EnCueva(x, z)) c = Mez(Mez(Lin("4E5A68"), Lin("8494A0"), Fb(x * 1.3f + 60, z * 1.3f + 20) * 1.5f - .25f), Lin("232C38"), Ss(-.1f, .7f, d) * .8f); // piedra
                        c = Por(c, (.35f + .75f * Oclusion(x, z)) * (.66f + .34f * Ss(.1f, -1.1f, d) + Ss(.2f, 1, d) * .2f) * Relieve(x, z, y) * (1 - .3f * T1.Maleza(z)));
                        m.V(new Vector3(x, y, z), escalon ? Vector3.up : new Vector3(-ex, 1, -ez).normalized, c);
                    }
                int w = xs.Count;
                for (int j = 0; j < Filas; j++)
                    for (int i = 0; i < w - 1; i++) { int k = j * w + i; m.Tri(k, k + 1, k + w + 1, Vector3.up); m.Tri(k, k + w + 1, k + w, Vector3.up); }
                Objeto($"Suelo {tr:00}", padre, m.Guardar($"Suelo{T1.Mapa}_{tr:00}"), matSuelo);
            }
        }

        static void CrearAgua(Transform padre, T1.Rio r)
        {
            // Una sola regla: clara y con piedras, se pisa; oscura y con espuma en la orilla, te hunde.
            bool pisa = r.fondo > -1;
            Color claro = Lin(pisa ? "A6D8BE" : "3F8F8A"), hondo = Lin(pisa ? "7FC4AE" : "062A33");
            var m = new Malla(); const int N = 22; float s = 0, W = r.medio + 1f;
            for (int j = 0; j < r.eje.Count; j++)
            {
                if (j > 0) s += (r.eje[j] - r.eje[j - 1]).magnitude;
                Vector2 d = (r.eje[Mathf.Min(j + 1, r.eje.Count - 1)] - r.eje[Mathf.Max(0, j - 1)]).normalized, l = new Vector2(-d.y, d.x);
                for (int i = 0; i <= N; i++)
                {
                    float k0 = i / (float)N * 2 - 1, W1 = W;
                    foreach (Vector3 poza in r.pozas)
                    {
                        Vector2 e = (Vector2)poza - r.eje[j]; float al = Vector2.Dot(e, d), la = Vector2.Dot(e, l), R0 = poza.z + 1;
                        if (la * k0 > 0 && Mathf.Abs(al) < R0) W1 = Mathf.Max(W1, Mathf.Abs(la) + Mathf.Sqrt(R0 * R0 - al * al));
                    }
                    float w = k0 * W1; Vector2 p = r.eje[j] + l * w;
                    float h = r.agua - T1.Alt(p.x, p.y), esp = (pisa ? .45f * Ss(.2f, .03f, h) : Ss(.62f, .1f, h) * (.55f + .6f * Fb(p.x * 2.2f, p.y * 2.2f))) * Ss(-.4f, 0, h), tope = pisa ? .3f : .75f;
                    Color c = Mez(Mez(claro, hondo, Ss(.05f, tope, h)), Color.white, esp * .7f);
                    c.a = Mathf.Clamp01((pisa ? .3f : Mathf.Lerp(.5f, .97f, Ss(0, .6f, h))) + esp * .4f) * (j < 2 || j > r.eje.Count - 3 ? 0 : 1);
                    m.V(new Vector3(p.x, r.agua, p.y), Vector3.up, c, new Vector2(s + .001f, w));
                }
            }
            for (int j = 0; j < r.eje.Count - 1; j++)
                for (int i = 0; i < N; i++) { int k = j * (N + 1) + i; m.Tri(k, k + 1, k + N + 2, Vector3.up); m.Tri(k, k + N + 2, k + N + 1, Vector3.up); }
            Objeto("Agua", padre, m.Guardar($"Agua{T1.Mapa}_" + System.Array.IndexOf(T1.Rios, r)), matAgua);
        }

        public static void Cuadro(Malla m, Vector3 p, Quaternion q, float ancho, float largo, Color c)
        {
            int k = m.v.Count;
            for (int i = 0; i < 4; i++)
            {
                float u = i == 1 || i == 2 ? 1 : 0, w = i > 1 ? 1 : 0;
                m.V(p + q * new Vector3((u - .5f) * ancho, 0, (w - .5f) * largo), Vector3.up, c, new Vector2(u, w));
            }
            m.Tri(k, k + 1, k + 2, Vector3.up); m.Tri(k, k + 2, k + 3, Vector3.up);
        }

        static void Laminas(Transform padre)
        {
            var m = new Malla();
            foreach (var b in brillos) Cuadro(m, b.p, Quaternion.Euler(-7, 0, 0), b.k, b.k, b.c);
            Objeto("Brillos", padre, m.Guardar("Brillos" + T1.Mapa), matBrillo);
            m = new Malla();
            for (float z = 4; z < T1.Fin - 2; z += 11)
                for (int i = 0; i < 2 && !(T1.Mapa == 2 && z > 88 && z < 146); i++) // dentro del tronco no: tapaban el camino
                    Cuadro(m, new Vector3(R(-4.5f, 4.5f), 4.6f + T1.Nivel(z) + (T1.ConTerrazas ? T1.Terraza(0, z) : 0), z + R(-3, 3)), Quaternion.Euler(0, 28, 0), R(1.8f, 2.8f), R(13, 17), Por(Lin("FFDBA0"), R(.16f, .27f) * (1 - .8f * T1.Maleza(z))));
            Objeto("Rayos de sol", padre, m.Guardar("Rayos" + T1.Mapa), matRayo);
        }

        /// Proyecta copas, troncos y rocas sobre el suelo y lo guarda como imagen: el juego solo la lee.
        public static Texture2D DibujarSombra(Vector3 sol, out Rect mapa)
        {
            mapa = new Rect(X0, Z0, AnchoMapa, LargoMapa);
            int w = (int)(AnchoMapa * PxMetro), h = (int)(LargoMapa * PxMetro); var luz = new float[w * h];
            Vector2 kx = new Vector2(sol.x / sol.y, sol.z / sol.y);
            foreach (var par in trozos)
            {
                if (!par.Key.StartsWith("|")) continue; // lo que se deshace al descubrir una ruta no deja sombra
                foreach (Vegetacion.Pieza p in par.Value)
                {
                    var tipo = (M)p.tipo;
                    if (tipo < M.Copa || tipo == M.Guijarro || tipo >= M.Losa && tipo != M.Seta && (tipo < M.Arbol || tipo == M.ZarzaB)) continue;
                    Mesh me = modelos[p.tipo]; Vector3[] vs = me.vertices; int[] ts = me.triangles; Quaternion q = Quaternion.Euler(p.giro);
                    var pr = new Vector2[vs.Length];
                    for (int i = 0; i < vs.Length; i++) { Vector3 v = p.posicion + q * Vector3.Scale(vs[i], p.tam); pr[i] = new Vector2((v.x - kx.x * v.y - X0) * PxMetro, (v.z - kx.y * v.y - Z0) * PxMetro); }
                    for (int i = 0; i < ts.Length; i += 3) Rellenar(luz, w, h, pr[ts[i]], pr[ts[i + 1]], pr[ts[i + 2]]);
                }
            }
            for (int eje = 0; eje < 2; eje++) // desenfoque: borde de sombra blando
            {
                var o = new float[w * h];
                for (int y = 0; y < h; y++) for (int x = 0; x < w; x++)
                {
                    int a = eje == 0 ? y * w + Mathf.Max(0, x - 1) : Mathf.Max(0, y - 1) * w + x, b = eje == 0 ? y * w + Mathf.Min(w - 1, x + 1) : Mathf.Min(h - 1, y + 1) * w + x;
                    o[y * w + x] = luz[y * w + x] * .5f + (luz[a] + luz[b]) * .25f;
                }
                luz = o;
            }
            var t = new Texture2D(w, h, TextureFormat.R8, false, true); var px = new byte[w * h];
            for (int i = 0; i < px.Length; i++) px[i] = (byte)(255 * (1 - Mathf.Clamp01(luz[i]) * .94f));
            t.LoadRawTextureData(px); t.Apply();
            string ruta = $"Assets/_Juego/Texturas/sombra_nivel{T1.Mapa}.png";
            System.IO.File.WriteAllBytes(ruta, t.EncodeToPNG()); Object.DestroyImmediate(t);
            AssetDatabase.ImportAsset(ruta);
            ConstructorNivel1.AjustarTextura(ruta, true, TextureWrapMode.Clamp, false);
            return AssetDatabase.LoadAssetAtPath<Texture2D>(ruta);
        }

        static void Rellenar(float[] l, int w, int h, Vector2 a, Vector2 b, Vector2 c)
        {
            int x0 = Mathf.Max(0, Mathf.FloorToInt(Mathf.Min(a.x, Mathf.Min(b.x, c.x)))), x1 = Mathf.Min(w - 1, Mathf.CeilToInt(Mathf.Max(a.x, Mathf.Max(b.x, c.x))));
            int y0 = Mathf.Max(0, Mathf.FloorToInt(Mathf.Min(a.y, Mathf.Min(b.y, c.y)))), y1 = Mathf.Min(h - 1, Mathf.CeilToInt(Mathf.Max(a.y, Mathf.Max(b.y, c.y))));
            float E(Vector2 p, Vector2 q, Vector2 r) => (q.x - p.x) * (r.y - p.y) - (q.y - p.y) * (r.x - p.x);
            float area = E(a, b, c); if (Mathf.Abs(area) < .001f) return; float s = Mathf.Sign(area);
            for (int y = y0; y <= y1; y++) for (int x = x0; x <= x1; x++)
            {
                var p = new Vector2(x + .5f, y + .5f);
                if (E(a, b, p) * s >= 0 && E(b, c, p) * s >= 0 && E(c, a, p) * s >= 0) l[y * w + x] = 1;
            }
        }
    }
}
