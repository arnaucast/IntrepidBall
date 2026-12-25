using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using static IntrepidBall.Editor.Malla;
using M = IntrepidBall.Editor.Bosque.M;

namespace IntrepidBall.Editor
{
    /// Monta el nivel 2, las copas. Una sola idea, planear con la hoja:
    /// 1 aprender con ramas debajo, 2 corrientes de aire, 3 zarzas que rompen la hoja, 4 el gran vuelo con el ciervo detrás.
    /// Regla del nivel: la madera se pisa; las hojas de abajo, no.
    public static partial class ConstructorNivel1
    {
        const float Carretera = 186, Salto = 213; // donde empieza la gran rama y donde se acaba

        [MenuItem("IntrepidBall/Reconstruir nivel 2")]
        public static void ConstruirCopas()
        {
            var escena = Empezar(2);
            Juego juego = CrearJuego("bosque2a", 85, 62, new Vector3(0, .6f, -.8f));
            juego.alturaMuerte = -7;
            juego.despiertaHasta = 190; juego.segundosVuelta = 3.2f;

            Aprender(); Corrientes(); ZarzasEnElAire(); GranVuelo(juego);
            Sitio(Lugar.Copas, new Vector3(0, 0, 125), new Vector3(40, 40, 300));
            Mar();
            Terminar(escena, EscenaCopas, juego);

            Ambiente a = juego.ambiente; a.enabled = false;
            a.sol = Por(Lin("FFE2B0"), 1.3f); a.cielo = Por(Lin("A6CBD6"), .55f); a.suelo = Por(Lin("4A6A50"), .5f);
            a.niebla = Lin("28606C"); a.borde = Lin("153A44"); a.alturaNiebla = -3.2f; a.densidadNiebla = .5f; a.abismo = 0;
            a.enabled = true;
            Object.FindAnyObjectByType<Camera>().backgroundColor = new Color32(52, 104, 114, 255);
            UnityEditor.SceneManagement.EditorSceneManager.SaveScene(escena, EscenaCopas);
        }

        // ---------- 1. Aprender: si no llegas, una rama te recoge y una seta te devuelve ----------

        static void Aprender()
        {
            Grupo("1 Aprender a planear");
            Tocon(0, 0, 0, 3.3f);
            RamaGrande(1.45f, 0, 0, 2, -.9f, 0, 8, .6f, 0, 15);
            Luz(-.6f, 6);
            // El ciervo, peor que ayer: te mira y se va.
            RamaGrande(.95f, 5.1f, .3f, 9, 4.7f, .3f, 15, 7.6f, .3f, 24);
            Ciervo c = CrearCiervo(new Vector3(4.85f, .3f, 13.4f), 235, 2); c.cojera = .5f;
            Guion(PapelCiervo.Asoma, c, 5.5f, 5.5f, Vector3.zero, new Vector3(4.7f, .3f, 15), new Vector3(6, .3f, 19.5f), new Vector3(7.6f, .3f, 24), new Vector3(12, -5, 30));
            HojaSuelta(0, .75f, 10.6f);
            Cartel(.3f, 0, 13.4f, "Salta y mantén Espacio en el aire: planeas", 5, "Toca para saltar y mantén el dedo: planeas", 3.6f, .15f);

            RamaGrande(2, .8f, -2.6f, 13.8f, 1, -2.6f, 21.4f);
            Saltador(1, -2.6f, 20, 5.6f);
            Vuelo(.6f, 1.7f, 16.2f, 1, .9f, 21);
            Control(.9f, 0, 23.6f);
            RamaGrande(1.35f, 1, 0, 22.4f, 1.5f, 0, 26, -.4f, 0, 30.5f);
            Bicho(1.2f, 25.6f, .7f);

            RamaGrande(2, -.6f, -2.9f, 29.2f, -.8f, -2.9f, 37.6f);
            Saltador(-.8f, -2.9f, 36.2f, 5.9f);
            Vuelo(-.5f, 1.8f, 32, -.8f, .4f, 37.4f);
            Control(-.6f, -.3f, 39.6f);
            RamaGrande(1.25f, -.8f, -.3f, 38.4f, .5f, -.3f, 42, 2.4f, -.3f, 46);
            // Quien se cae puede encontrar esto: la rama de abajo sigue hacia la izquierda.
            Transform fuera = grupo;
            foreach (var (x, z, k) in new[] { (-2.4f, 32.4f, .13f), (-2.6f, 35.6f, .15f), (-3.4f, 32.8f, .18f), (-3.8f, 35.8f, .2f) }) SetaDeLuz(x, -2.95f, z, k);
            for (int i = 0; i < 7; i++) Bosque.Frondosa(new Vector3(-6.2f - i * .85f, -1.7f + .3f * (i % 2), 34.2f + (i % 3 - 1) * 1.1f + i * .25f), 1.15f, false, "tunel");
            Revelar(new Vector3(-4.4f, -2, 34.2f), new Vector3(1.2f, 3, 3.6f), "1b Rama escondida", tapaTunel);
            Coger(TipoColeccionable.SkinSecreta, -10, -2.1f, 36, mSkin, .5f);
            foreach (var (x, z) in new[] { (-6.4f, 33.4f), (-7.6f, 35.6f), (-9, 34.2f), (-10.8f, 37) }) SetaDeLuz(x, -2.9f, z, .3f);
            Regreso(-10.6f, -2.9f, 38, new Vector3(-.6f, .4f, 39.6f));
            grupo = fuera;
            RamaGrande(1.5f, -1.5f, -2.92f, 34.2f, -6, -2.92f, 34.2f, -10.6f, -2.92f, 38.4f);

            // El primer salto sin red, y de lado.
            Vuelo(1.4f, 1.3f, 48, -1.4f, .5f, 51.4f);
            Tocon(-2.2f, -.4f, 53.4f, 2.4f);
            Control(-2.2f, -.4f, 53);
            Luz(-3.4f, 54, -.4f);
        }

        // ---------- 2. Corrientes: el aire también es camino ----------

        static void Corrientes()
        {
            Grupo("2 Corrientes de aire");
            RamaGrande(1.2f, -2.2f, -.4f, 54.6f, -1.4f, -.4f, 60.4f);
            Bicho(-1.8f, 57.4f, .7f);
            Viento(-1, 66.2f, 2.3f, Vector3.up * 6.2f, 6);
            Luz(-1, 66.2f, 2.6f);
            Tocon(.6f, 1.7f, 74, 2.5f);
            Control(.6f, 1.7f, 73.4f);
            RamaGrande(1.2f, .6f, 1.7f, 75.6f, 1.9f, 1.7f, 81);

            // Aviso sin peligro de lo que hará el ciervo al final: derriba un árbol lejos de ti.
            RamaGrande(.95f, 5.3f, 1.2f, 84, 5.5f, 1.2f, 97);
            Ciervo c = CrearCiervo(new Vector3(5.3f, 1.2f, 85.4f), 190, 2); c.cojera = .5f;
            CiervoGuion g = Guion(PapelCiervo.Abre, c, 74.5f, 6, new Vector3(5.5f, 1.2f, 94.4f), new Vector3(5.5f, 1.2f, 97), new Vector3(9, -2, 104), new Vector3(13, -7, 110));
            g.estorbo = ArbolQueCae(5.8f, 96.6f, Vector3.left, 0);

            // Viento de lado
            Viento(1, 86, 4.6f, new Vector3(-3.4f, 0, 0), 5);
            Vuelo(2.2f, 3, 84, 1.2f, 1.9f, 88.6f);
            Control(1, 1.1f, 91);
            RamaGrande(1.35f, 1.2f, 1.1f, 89.8f, -.5f, 1.1f, 96);

            // Dos corrientes en zigzag
            Viento(-2.4f, 102, 2.1f, Vector3.up * 6.2f, 6.2f); Viento(2.3f, 109, 2.1f, Vector3.up * 6.2f, 6.4f);
            Luz(-2.4f, 102, 3); Luz(2.3f, 109, 3.6f);
            // La gema: desde arriba del todo de la primera corriente, hacia la izquierda.
            Transform fuera = grupo;
            foreach (var (x, y, z) in new[] { (-4.6f, 4.2f, 102.6f), (-5.4f, 4, 103.2f) }) { Bosque.Brillar(new Vector3(x, y, z), 1.6f, "40FFA0", .6f); }
            Luz(-4.4f, 102.6f, 4.4f);
            for (int i = 0; i < 9; i++) Bosque.Frondosa(new Vector3(-7.6f - (i % 3) * 1.5f, 4.6f + .3f * (i % 2), 101.6f + i / 3 * 1.6f), 1.25f, false, "gema");
            Revelar(new Vector3(-5.8f, 4.5f, 103), new Vector3(1.4f, 7, 6), "2b Nido escondido", tapaGema);
            Coger(TipoColeccionable.Gema, -9.6f, 3.6f, 103.4f, mGema, .6f);
            Regreso(-9.8f, 2.8f, 105, new Vector3(0, 3.8f, 116));
            grupo = fuera;
            Tocon(-9.4f, 2.8f, 103.6f, 2.5f);
        }

        // ---------- 3. Zarzas: te quedas sin hoja y hay que coger otra al vuelo ----------

        static void ZarzasEnElAire()
        {
            Grupo("3 Zarzas en el aire");
            Tocon(0, 3.1f, 116.4f, 2.6f);
            Control(0, 3.1f, 115.8f);
            RamaGrande(1.3f, 0, 3.1f, 118.2f, -.8f, 3.1f, 123);
            Matojo(1.3f, 3, 119.6f, .8f); Matojo(-2, 3, 121.8f, .8f);
            // Con red debajo: aquí se aprende que la zarza rompe la hoja.
            Cortina(-.2f, 5.6f, 127);
            HojaSuelta(-.1f, 3.7f, 129.6f, 1.6f);
            RamaGrande(2, -.4f, -1.6f, 125, 0, -1.6f, 133.8f);
            Saltador(0, -1.6f, 132.4f, 5.4f);
            Control(.1f, .8f, 136);
            RamaGrande(1.35f, 0, .8f, 134.8f, 1.5f, .8f, 141);

            // Muros de zarza a los lados: hay que ir de hueco en hueco.
            Muro(-6.4f, -.4f, 3, 146.2f); Muro(.9f, 6.4f, 4, 153);
            Viento(3, 147.4f, 2.2f, Vector3.up * 6.8f, 4.6f);
            Luz(3, 147.4f, 2.4f); Luz(-2, 153, 2.6f);
            HojaSuelta(-2.4f, 1.6f, 150.6f, 1.3f);
            Tocon(-1.8f, .4f, 160, 2.5f);
            Control(-1.8f, .4f, 159.4f);
            RamaGrande(1.25f, -1.8f, .4f, 161.8f, 0, .4f, 166.6f);

            // Dos cortinas seguidas y una corriente en medio
            Cortina(0, 3, 170.6f);
            HojaSuelta(0, 1, 173.1f, 1.6f);
            Viento(0, 175.8f, 2.3f, Vector3.up * 6.6f, 4.6f);
            Cortina(0, 4.4f, 179.4f);
            HojaSuelta(0, 1.7f, 182, 1.7f);
        }

        // ---------- 4. El gran vuelo ----------

        static void GranVuelo(Juego juego)
        {
            Grupo("4 El gran vuelo");
            Vector3 centro = new Vector3(0, 2, 220), tam = new Vector3(26, 30, 70);
            Control(0, -.4f, Carretera + 1.4f); Control(.2f, -.4f, Salto - 3.6f);
            var rama = new[] { 0, -.4f, Carretera, 1.5f, -.4f, 194, -1.5f, -.4f, 204, .5f, -.4f, Salto };
            RamaGrande(2.3f, rama);
            Matojo(2.6f, -.35f, 196.4f, 1.1f, true); Matojo(-2.9f, -.35f, 201, 1.1f, true); Matojo(.9f, -.35f, 206.6f, 1, true);
            Luz(-.4f, 197, -.4f); Luz(.6f, 203, -.4f);

            var carril = new[] { -3.6f, -1, 205, -5.3f, -1, 215, -5.5f, -1, 249 };
            RamaGrande(1, carril);
            for (float z = 212; z < 246; z += 3.1f) Matojo(-4.6f - (z % 2), -.9f, z, .75f);
            Zona(TipoZona.Peligro, new Vector3(-5.4f, -.3f, 230), new Vector3(1.8f, 1, 34));

            Viento(1.4f, 220, 2.3f, Vector3.up * 6.8f, 6.5f); Viento(-.8f, 230.4f, 2.2f, Vector3.up * 6.8f, 6.5f); Viento(1.8f, 240.4f, 2.2f, Vector3.up * 6.8f, 6.5f);
            Luz(1.4f, 220, 2.4f); Luz(-.8f, 230.4f, 3); Luz(1.8f, 240.4f, 3);

            HojaSuelta(.6f, 2, 226.4f, 1.3f); HojaSuelta(.4f, 2.4f, 236.8f, 1.3f); HojaSuelta(1, 2, 246.4f, 1.3f); // por si un árbol te la rompe
            var e = Vacio("La embestida", Vector3.zero).AddComponent<Embestida>();
            e.ciervo = CrearCiervo(new Vector3(0, -.4f, Carretera), 0, 2); e.ciervo.cojera = .15f;
            e.rama = Puntos(rama); e.carril = Puntos(carril); e.despierta = 193.5f; e.borde = Salto - .4f;
            e.arboles = new[] { ArbolQueCae(-6.3f, 224.6f, Vector3.right, 209), ArbolQueCae(-6.3f, 235, Vector3.right, 223), ArbolQueCae(-6.3f, 245, Vector3.right, 232.5f) };

            Tocon(0, .3f, 254, 4.4f);
            Control(0, .3f, 252);
            Mosaico(0, 255, .3f);
            Zona(TipoZona.Meta, new Vector3(0, 1.3f, 255), new Vector3(2.4f, 3, 2.4f));
            Transform luz = Vacio("Luz del mosaico", new Vector3(0, 1.2f, 255)).transform;
            Forma(PrimitiveType.Sphere, "Luz", luz.position, Vector3.one * .7f, mLuz).transform.SetParent(luz);
            Bosque.Objeto("Resplandor", luz, cuadro, mBrillo).transform.localScale = Vector3.one * 11;
            luz.gameObject.SetActive(false);
            juego.altarFinal = luz;
            juego.ciervoFinal = Guion(PapelCiervo.Final, e.ciervo, 0, 6, new Vector3(-5.2f, -1, 250), new Vector3(-6.4f, -1.4f, 253), new Vector3(-10, -6, 260));
        }

        // ---------- Piezas de las copas ----------

        static Vector3[] Puntos(float[] p)
        {
            var r = new Vector3[p.Length / 3];
            for (int i = 0; i < r.Length; i++) r[i] = new Vector3(p[i * 3], p[i * 3 + 1], p[i * 3 + 2]);
            return r;
        }

        /// Rama enorme por la que se rueda: casi plana por arriba. Puntos x, y, z.
        static void RamaGrande(float medio, params float[] p)
        {
            Vector3[] q = Puntos(p); var plano = new float[q.Length * 2]; for (int i = 0; i < q.Length; i++) { plano[i * 2] = q[i].x; plano[i * 2 + 1] = q[i].z; }
            List<Vector2> l = Trazado1.Curva(plano); float y = q[0].y; string nombre = $"RamaG_{p[2]:0}_{p[0]:0.0}_{y:0.0}".Replace(',', '.').Replace("-", "m");
            Vector2 o = l[0]; const int Lados = 26; float total = 0, s = 0; for (int i = 1; i < l.Count; i++) total += (l[i] - l[i - 1]).magnitude;
            Malla Hacer(bool fina)
            {
                var m = new Malla(); s = 0;
                for (int i = 0; i < l.Count; i++)
                {
                    if (i > 0) s += (l[i] - l[i - 1]).magnitude;
                    Vector2 d = (l[Mathf.Min(i + 1, l.Count - 1)] - l[Mathf.Max(0, i - 1)]).normalized; var n = new Vector3(d.y, 0, -d.x); var c = new Vector3(l[i].x - o.x, 0, l[i].y - o.y);
                    float w = medio * Mathf.Lerp(.78f, 1, Mathf.Clamp01(Mathf.Min(s, total - s) / .9f)) * (fina ? 1 + .1f * (Fb(s * .7f + p[2], 3) - .5f) : 1);
                    for (int j = 0; j <= Lados; j++)
                    {
                        float a = j % Lados * 6.2832f / Lados, ca = Mathf.Cos(a), sa = Mathf.Sin(a), alto = sa > 0 ? sa * .2f - .2f : sa * medio * .8f - .2f;
                        float bulto = fina && sa <= .01f ? 1 + .18f * (Fb(j * 1.3f, s * .8f) - .5f) : 1;
                        m.V(c + n * (ca * w * bulto) + Vector3.up * alto, (n * ca * (sa > 0 ? .45f : 1) + Vector3.up * (sa > 0 ? 1 : sa)).normalized, Color.white);
                        if (!fina) continue;
                        // Vetas de corteza a lo largo, musgo a manchas por encima y borde claro
                        float u = ca * 2.6f, veta = Fb(u * 2.4f + 20, s * .35f + p[2]), hoja = Ss(.5f, .68f, Fb(u * .7f + 9, s * .5f + p[0] + 30)) * Ss(.1f, .6f, sa);
                        float surco = Hs(j + Mathf.Floor(s * .45f + Hs(j, 5) * 3) * 7, p[2]); // placas de corteza
                        Color k = Por(Color.Lerp(Lin("8A5E38"), Lin("D8A264"), Ss(.3f, .7f, veta)), (.55f + .6f * Ss(-.6f, .7f, sa)) * (surco < .28f ? .62f : .9f + .25f * surco));
                        m.c[m.c.Count - 1] = Color.Lerp(k, Por(Lin("86A83E"), .75f + .4f * veta), hoja * .8f);
                    }
                }
                for (int i = 0; i < l.Count - 1; i++) for (int j = 0; j < Lados; j++) { int k = i * (Lados + 1) + j; Vector3 f = m.n[k] + m.n[k + 1]; m.Tri(k, k + 1, k + Lados + 2, f); m.Tri(k, k + Lados + 2, k + Lados + 1, f); }
                for (int e = 0; e < 2; e++) // corte de los extremos: madera clara
                {
                    int k = e * (l.Count - 1) * (Lados + 1); var b = new Vector3[Lados]; for (int j = 0; j < Lados; j++) b[j] = m.v[k + j];
                    Vector2 d = e == 0 ? l[0] - l[1] : l[l.Count - 1] - l[l.Count - 2]; m.Cara(Lin("E2BC82"), new Vector3(d.x, 0, d.y), b);
                }
                return m;
            }
            Mesh dura = Hacer(false).Guardar("Choque_" + nombre);
            GameObject g = Bosque.Objeto("Rama grande", grupo, Hacer(true).Guardar(nombre), mRama, new Vector3(o.x, y, o.y));
            g.AddComponent<MeshCollider>().sharedMesh = dura;
            g.AddComponent<Superficie>().suelo = Suelo.Madera;
            // Hojas a los lados, algo más bajas: adornan el borde sin taparlo
            s = 0; float sig = 1.2f; int cual = 0;
            for (int i = 1; i < l.Count; i++)
            {
                s += (l[i] - l[i - 1]).magnitude; if (s < sig) continue;
                sig += 1.5f; cual++; Vector2 d = (l[i] - l[i - 1]).normalized; int lado = cual % 2 == 0 ? 1 : -1; var n = new Vector3(d.y, 0, -d.x) * lado; float r = .5f + .3f * Hs(cual, p[2]);
                Bosque.Frondosa(new Vector3(l[i].x, y - .75f, l[i].y) + n * (medio + r * .75f), r, false);
            }
        }

        /// Árbol gigante cortado: los anillos claros se ven desde lejos como sitio donde caer.
        static void Tocon(float x, float y, float z, float r)
        {
            string nombre = $"ToconG_{z:0}_{r:0.0}".Replace(',', '.'); Vector2[] b = Contorno(r, r, 22, z, .07f);
            var m = new Malla(); var tabla = new Malla();
            for (int i = 0; i < 22; i++)
            {
                Vector2 p = b[i], q = b[(i + 1) % 22]; var f = new Vector3(p.x + q.x, 0, p.y + q.y); float k = .6f + .5f * Hs(i, z);
                Vector3 A = new Vector3(p.x, -.12f, p.y), B0 = new Vector3(q.x, -.12f, q.y), D = new Vector3(p.x * .8f, -9, p.y * .8f), E = new Vector3(q.x * .8f, -9, q.y * .8f);
                m.Cara(Por(Color.Lerp(Lin("6A4A32"), Lin("7F9A44"), .5f * Hs(i, z + 1)), k), f, A, B0, E, D);
            }
            m.Prisma(b, -.3f, 0, .12f, Lin("7A5638"), Lin("5A4028"));
            for (int a = 0; a < 7; a++) { float k = 1 - .1f - a * .135f; var c = new Vector2[22]; for (int i = 0; i < 22; i++) c[i] = b[i] * k; m.Prisma(c, -.1f, .004f + a * .004f, .01f, Por(Lin(a % 2 == 0 ? "FFD49A" : "E0A460"), 1.05f + .1f * Hs(a, z)), Lin("A87C48")); }
            for (int i = 0; i < 4; i++) { float a = Hs(i, z) * 6.28f; var d = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a)); m.Cara(Lin("8A6438"), Vector3.up, d * r * .12f + Vector3.up * .04f, d * r * .8f + new Vector3(-d.z, 0, d.x) * .05f + Vector3.up * .04f, d * r * .8f - new Vector3(-d.z, 0, d.x) * .05f + Vector3.up * .04f); }
            tabla.Prisma(b, -3, 0, .05f, Color.white, Color.white);
            GameObject g = Bosque.Objeto("Tocón gigante", grupo, m.Guardar(nombre), mColor, new Vector3(x, y, z));
            var col = g.AddComponent<MeshCollider>(); col.sharedMesh = tabla.Guardar("Choque_" + nombre); col.convex = true;
            g.AddComponent<Superficie>().suelo = Suelo.Madera;
            for (int i = 0; i < 9; i++) { float a = i * .698f + z, k = r + .55f; Bosque.Frondosa(new Vector3(x + Mathf.Cos(a) * k, y - 1.5f - .4f * (i % 2), z + Mathf.Sin(a) * k), 1 + .25f * Hs(i, z), false); }
        }

        /// Línea de motas verdes que enseña por dónde va el vuelo.
        static void Vuelo(float x0, float y0, float z0, float x1, float y1, float z1)
        {
            for (int i = 0; i <= 5; i++) { float k = i / 5f; Bosque.Brillar(new Vector3(Mathf.Lerp(x0, x1, k), Mathf.Lerp(y0, y1, k), Mathf.Lerp(z0, z1, k)), .8f, "A8FF60", .75f); }
        }

        /// Corriente de aire. Hacia arriba se ve como un remolino de hojas; de lado, como hojas que cruzan.
        static void Viento(float x, float z, float radio, Vector3 empuje, float alto)
        {
            bool sube = empuje.y > 0; const float bajo = -6;
            Zona v = Zona(TipoZona.Viento, new Vector3(x, (bajo + alto) / 2, z), new Vector3(radio * 2, alto - bajo, radio * 2)); v.empuje = empuje;
            if (sube) Bosque.Brillar(new Vector3(x, -.5f, z), radio * 3.6f, "D8FFF0", .42f);
            GameObject g = Vacio(sube ? "Hojas que suben" : "Hojas que cruzan", new Vector3(x, sube ? -4 : 1.8f, z));
            for (int capa = 0; capa < 2; capa++)
            {
                var o = new GameObject(capa == 0 ? "Hojas" : "Aire"); o.transform.SetParent(g.transform, false);
                var s = o.AddComponent<ParticleSystem>(); s.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
                var m = s.main; m.loop = true; m.prewarm = true; m.simulationSpace = ParticleSystemSimulationSpace.World; m.maxParticles = 60; m.startSpeed = 0;
                float vel = sube ? 5.5f : 6, vida = sube ? 9.5f / vel : radio * 2.6f / vel; m.startLifetime = vida; m.duration = 4;
                m.startSize = capa == 0 ? new ParticleSystem.MinMaxCurve(.26f, .5f) : new ParticleSystem.MinMaxCurve(.16f, .3f);
                m.startRotation3D = capa == 0; m.startRotationX = m.startRotationY = m.startRotationZ = new ParticleSystem.MinMaxCurve(0, 6.28f);
                m.startColor = capa == 0 ? new ParticleSystem.MinMaxGradient(new Color(.55f, .85f, .3f), new Color(.95f, .9f, .4f)) : new ParticleSystem.MinMaxGradient(new Color(.8f, 1, .95f));
                var e = s.emission; e.rateOverTime = (capa == 0 ? 18 : 16) * (sube ? 1 : 1.3f);
                var f = s.shape; f.enabled = true;
                if (sube) { f.shapeType = ParticleSystemShapeType.Circle; f.radius = radio * .92f; f.radiusThickness = .45f; f.rotation = new Vector3(-90, 0, 0); }
                else { f.shapeType = ParticleSystemShapeType.Box; f.scale = new Vector3(.4f, 2.4f, radio * 2); f.position = new Vector3(-Mathf.Sign(empuje.x) * radio * 1.3f, 0, 0); }
                var w = s.velocityOverLifetime; w.enabled = true; w.space = ParticleSystemSimulationSpace.World;
                w.x = new ParticleSystem.MinMaxCurve(sube ? 0 : vel * Mathf.Sign(empuje.x)); w.y = new ParticleSystem.MinMaxCurve(sube ? vel : 0); w.z = new ParticleSystem.MinMaxCurve(0);
                if (sube) w.orbitalY = new ParticleSystem.MinMaxCurve(2.2f);
                var t = s.sizeOverLifetime; t.enabled = true; t.size = new ParticleSystem.MinMaxCurve(1, new AnimationCurve(new Keyframe(0, 0), new Keyframe(.15f, 1), new Keyframe(.8f, 1), new Keyframe(1, 0)));
                var r = o.GetComponent<ParticleSystemRenderer>(); r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; r.receiveShadows = false;
                if (capa == 0)
                {
                    var ro = s.rotationOverLifetime; ro.enabled = true; ro.separateAxes = true; ro.x = ro.y = ro.z = new ParticleSystem.MinMaxCurve(1, 4);
                    r.renderMode = ParticleSystemRenderMode.Mesh; r.mesh = Bosque.Modelo(M.Caida); r.sharedMaterial = mHoja; r.alignment = ParticleSystemRenderSpace.World;
                }
                else { r.renderMode = ParticleSystemRenderMode.Stretch; r.velocityScale = .22f; r.lengthScale = 1; r.sharedMaterial = Lamina("Aire", "brillo", "BFF6E8", 1.1f); }
                s.Play();
            }
        }

        /// Tallos que cruzan el aire de lado a lado: se atraviesan, pero rompen la hoja.
        static void Cortina(float x, float y, float z)
        {
            GameObject g = Vacio("Cortina de zarza", new Vector3(x, y, z)); var m = new Malla(); Color palo = Lin("B8608C"), pua = Lin("F0E0B8");
            for (int i = 0; i < 6; i++)
            {
                var ps = new Vector3[15]; float zz = (i - 2.5f) * .28f, yy = .5f - i * .55f;
                for (int k = 0; k < 15; k++) { float t = k / 14f * 2 - 1; ps[k] = new Vector3(t * 8, yy - .7f * (1 - t * t) + .3f * Mathf.Sin(k * 1.3f + i * 2), zz + .32f * Mathf.Sin(k * .9f + i * 1.7f)); }
                m.Tubo(ps, .085f, .085f, 5, palo, false, .2f);
                for (int k = 1; k < 28; k++) { Vector3 p = Vector3.Lerp(ps[k / 2], ps[Mathf.Min(14, k / 2 + 1)], k % 2 * .5f); Bosque.Pua(m, p, new Vector3(Hs(k, i) - .5f, .5f, k % 2 * 2 - 1).normalized, .36f, .055f, pua); }
            }
            Bosque.Objeto("Tallos", g.transform, m.Guardar("Cortina"), mColor);
            var c = g.AddComponent<BoxCollider>(); c.isTrigger = true; c.size = new Vector3(16, 14, .9f);
            g.AddComponent<Zona>().tipo = TipoZona.Cortina;
        }

        /// Masa de zarza que no se atraviesa: te quita la hoja y te aparta.
        static void Muro(float x0, float x1, float y, float z)
        {
            GameObject g = Vacio("Muro de zarza", new Vector3((x0 + x1) / 2, y, z)); Mesh mata = Marana("MaranaMuro", 16, 1.9f, 1.05f, 8, "B8608C");
            for (int i = 0; i < 6; i++)
            {
                Transform t = Bosque.Objeto("Tallos", g.transform, mata, mColor, new Vector3(Mathf.Lerp(x0, x1, (i % 3 + .5f) / 3) - (x0 + x1) / 2, -.5f - 1.6f * (i / 3), (i % 2 - .5f) * .5f)).transform;
                t.localRotation = Quaternion.Euler(0, i * 180 + 12 * (i % 3 - 1), 0); t.localScale = new Vector3(1, 1.7f, 1);
            }
            var c = g.AddComponent<BoxCollider>(); c.isTrigger = true; c.size = new Vector3(x1 - x0, 12, 1.7f);
            g.AddComponent<Zona>().tipo = TipoZona.Peligro;
        }

        static void Matojo(float x, float y, float z, float tam, bool pincha = false)
        {
            GameObject g = Vacio("Zarza", new Vector3(x, y, z));
            Bosque.Objeto("Tallos", g.transform, Marana("MaranaCopas", 9, 1, .85f, 5, "B8608C"), mColor).transform.localScale = Vector3.one * tam;
            if (!pincha) return;
            var c = g.AddComponent<SphereCollider>(); c.isTrigger = true; c.radius = tam * .85f; c.center = Vector3.up * .3f;
            g.AddComponent<Zona>().tipo = TipoZona.Peligro;
        }

        static Derribo ArbolQueCae(float x, float z, Vector3 hacia, float dispara, float largo = 11.5f)
        {
            GameObject g = Vacio("Árbol que cae", new Vector3(x, -.8f, z));
            var m = new Malla(); Color corteza = Lin("6B4A30");
            m.Tubo(new[] { new Vector3(0, -8, 0), new Vector3(0, -2, 0), new Vector3(.05f, 3, .05f), new Vector3(-.05f, 8, 0), new Vector3(0, largo, 0) }, .75f, .38f, 11, corteza, true, .2f);
            m.Pintar((p, n, c) => Por(Color.Lerp(c, Lin("8A9A48"), .6f * Ss(.5f, .7f, Fb(p.y * .7f + 20, Mathf.Atan2(p.z, p.x) * 2 + 9))), .65f + .7f * Fb(p.y * .5f + 20, Mathf.Atan2(p.z, p.x) * 4 + 9)));
            // Árbol seco y ahogado por las zarzas: ramas rotas arriba y tallos morados enroscados.
            for (int i = 0; i < 7; i++) { float a = i * 2.2f, h = largo - 4.6f + i * .7f, l = 1.5f - i * .12f; m.Tubo(new[] { new Vector3(0, h, 0), new Vector3(Mathf.Cos(a) * l * .5f, h + .5f, Mathf.Sin(a) * l * .5f), new Vector3(Mathf.Cos(a) * l, h + 1.3f, Mathf.Sin(a) * l) }, .17f, .04f, 5, Por(corteza, .8f)); }
            var vuelta = new Vector3[40];
            for (int i = 0; i < 40; i++) { float t = i / 39f, a = t * 31; vuelta[i] = new Vector3(Mathf.Cos(a) * (.8f - .3f * t), -1 + t * (largo - .5f), Mathf.Sin(a) * (.8f - .3f * t)); }
            m.Tubo(vuelta, .1f, .06f, 5, Lin("B8608C"), false, .1f);
            for (int i = 1; i < 39; i++) Bosque.Pua(m, vuelta[i], new Vector3(vuelta[i].x, .3f, vuelta[i].z).normalized, .34f, .055f, Lin("F0E0B8"));
            var r = g.AddComponent<Derribo>();
            r.arbol = Bosque.Objeto("Tronco", g.transform, m.Guardar("ArbolQueCae"), mColor).transform;
            r.hacia = hacia; r.largo = largo; r.radio = .5f; r.dispara = dispara; r.grados = 97;
            GameObject s = Bosque.Objeto("Sombra que avisa", g.transform, cuadro, mSombra, hacia * 6 + Vector3.up * .3f);
            s.transform.localRotation = Quaternion.LookRotation(hacia); s.transform.localScale = new Vector3(2.4f, 1, 15);
            r.sombra = s.transform;
            return r;
        }

        /// El mar de copas de abajo y los árboles que asoman a los lados.
        static void Mar()
        {
            for (float z = -16; z < 288; z += 2.5f)
                for (float x = -16; x <= 16; x += 2.5f)
                {
                    float a = Hs(x, z), b = Hs(x + 3, z + 7);
                    Bosque.Frondosa(new Vector3(x + (a - .5f) * 1.8f, -9.4f + 1.6f * Fb(x * .2f + 9, z * .2f + 9) + b * .8f, z + (b - .5f) * 1.8f), 2 + .6f * a, true);
                }
            // Copas altas que enmarcan el camino, sin tapar lo que se juega
            for (float z = -12; z < 268; z += 4.4f)
                foreach (int l in new[] { -1, 1 })
                {
                    float a = Hs(z, l), x = l * (7.9f + 1.5f * a), y = -1.2f + 2 * Hs(l, z + 2);
                    if (l < 0 && (z > 28 && z < 43 || z > 97 && z < 109 || z > 203 && z < 262) || l > 0 && (z < 32 || z > 80 && z < 112)) continue; // ahí hay algo escondido o anda el ciervo
                    Bosque.Poner(a < .5f ? M.Tronco : M.TroncoB, new Vector3(x, y - 3, z), new Vector3(0, a * 360, 0), Vector3.one * 1.15f, Color.white);
                    for (int i = 0; i < 3; i++) { float g = i * 2.09f + a * 6; Bosque.Frondosa(new Vector3(x + Mathf.Cos(g) * 1.2f, y + .35f * i, z + Mathf.Sin(g) * 1.2f), 1.3f + .3f * a, false); }
                }
            for (int i = 0; i < 260; i++) Bosque.Brillar(new Vector3((Hs(i, 1) - .5f) * 14, 4 * Hs(i, 2), Hs(i, 3) * 262), .1f + .1f * Hs(i, 4), "FFF2C0", .7f);
        }
    }
}
