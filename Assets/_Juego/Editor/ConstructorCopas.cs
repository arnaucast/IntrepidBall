using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using static IntrepidBall.Editor.Malla;
using M = IntrepidBall.Editor.Bosque.M;

namespace IntrepidBall.Editor
{
    /// Monta el nivel 2, las copas. Una sola idea, planear con la hoja:
    /// 1 aprender con ramas que te lanzan, 2 la subida de corriente en corriente, 3 el tronco hueco, que se rueda en zigzag,
    /// 4 la tormenta con ráfagas y setas gigantes, 5 la gran rama que se parte y el gran vuelo con el ciervo.
    /// Regla del nivel: la madera se pisa; las hojas de abajo, no.
    public static partial class ConstructorNivel1
    {
        const float Carretera = 186, Salto = 213; // donde empieza la gran rama y donde se acaba

        [MenuItem("IntrepidBall/Reconstruir nivel 2")]
        public static void ConstruirCopas()
        {
            var escena = Empezar(2);
            Juego juego = CrearJuego("bosque2b", 90, 68, new Vector3(0, .6f, -.8f));
            juego.alturaMuerte = -7;
            juego.despiertaHasta = 190; juego.segundosVuelta = 3.2f;

            Aprender(); LaSubida(); TroncoHueco(); LaTormenta(); GranVuelo(juego);
            Sitio(Lugar.Copas, new Vector3(0, 0, 125), new Vector3(80, 40, 300));
            Mar();
            Terminar(escena, EscenaCopas, juego);

            Ambiente a = juego.ambiente; a.enabled = false;
            a.sol = Por(Lin("FFE2B0"), 1.3f); a.cielo = Por(Lin("A6CBD6"), .55f); a.suelo = Por(Lin("4A6A50"), .5f);
            a.niebla = Lin("5C9CA6"); a.borde = Lin("2A5A62"); a.alturaNiebla = -1.3f; a.densidadNiebla = .23f; a.abismo = 0; a.sigue = true;
            Ambiente.Tramo Luz(float z, string sol, float ks, string cielo, float kc, string niebla, string borde) => new Ambiente.Tramo { z = z, sol = Por(Lin(sol), ks), cielo = Por(Lin(cielo), kc), suelo = Por(Lin("4A6A50"), .5f), niebla = Lin(niebla), borde = Lin(borde) };
            a.tramos = new[] { Luz(48, "FFE2B0", 1.3f, "A6CBD6", .55f, "5C9CA6", "2A5A62"), Luz(66, "FFEBC0", 1.5f, "BFE0E8", .62f, "86BCC4", "4A7E88"), Luz(89, "FFEBC0", 1.5f, "BFE0E8", .62f, "86BCC4", "4A7E88"),
                Luz(98, "C8B090", .9f, "8098A0", .5f, "14262C", "0A1418"), Luz(126, "C8B090", .9f, "8098A0", .5f, "14262C", "0A1418"), Luz(136, "AFC0D8", .85f, "8FA6BE", .55f, "35485C", "141E2A"), Luz(178, "AFC0D8", .85f, "8FA6BE", .55f, "35485C", "141E2A"),
                Luz(192, "FFC890", 1.45f, "D0B8C8", .6f, "B07A72", "5A3440"), Luz(236, "FFD6A0", 1.6f, "D8C8D8", .65f, "C89484", "6A4048") };
            a.tormenta = new Vector2(133, 183); a.lluvia = Lluvia();
            a.enabled = true;
            Object.FindAnyObjectByType<Camera>().backgroundColor = new Color32(52, 104, 114, 255);
            UnityEditor.SceneManagement.EditorSceneManager.SaveScene(escena, EscenaCopas);
        }

        // ---------- 1. Aprender: si no llegas, una rama te recoge y una seta te devuelve ----------

        static void Aprender()
        {
            Grupo("1 Aprender a planear");
            // El mismo tocón del final del nivel 1: acabas de subir con él y sale entre las hojas, a la luz.
            Transform tramo = grupo; grupo = Vacio("Tocón que llega", Vector3.zero).transform; Transform tronco = grupo;
            GameObject tocon = Tocon(0, 0, 0, 3.3f), dibujo = Mosaico(0, 0, .05f); tocon.transform.SetParent(tronco); dibujo.transform.SetParent(tronco); grupo = tramo;
            var crece = tronco.gameObject.AddComponent<Crecer>(); crece.tronco = tronco; crece.entrada = 7;
            // Una rama ancha y recta, la hoja en medio y un tocón enfrente: se ve adónde hay que llegar.
            RamaGrande(1.8f, 0, 0, 2, -.4f, 0, 7.5f, .3f, 0, 13);
            Luz(-.4f, 5.6f);
            HojaSuelta(0, .75f, 9);
            // El ciervo, peor que ayer: te mira y se va.
            RamaGrande(.95f, 5.1f, .3f, 9, 4.7f, .3f, 15, 7.6f, .3f, 24);
            Ciervo c = CrearCiervo(new Vector3(4.85f, .3f, 13.4f), 235, 2); c.cojera = .5f;
            Guion(PapelCiervo.Asoma, c, 5.5f, 5.5f, Vector3.zero, new Vector3(4.7f, .3f, 15), new Vector3(6, .3f, 19.5f), new Vector3(7.6f, .3f, 24), new Vector3(12, -5, 30));
            Vuelo(.4f, 1.5f, 15, .8f, .9f, 20.4f);
            // Debajo, una rama que recoge y lleva a un lado: la seta no estorba en el vuelo ni parece el destino.
            RamaGrande(1.9f, .5f, -3, 12, .9f, -3, 17, -.6f, -3, 19.6f, -3.4f, -3, 21);
            Saltador(-3.2f, -3, 20.8f, 5.9f);
            Tocon(.8f, 0, 22.4f, 2.6f); Control(.8f, 0, 21.6f);
            RamaGrande(1.4f, .8f, 0, 24.2f, .6f, 0, 27, .1f, 0, 29.6f);
            Bicho(.6f, 26.2f, .7f);

            // La rama joven se dobla y te lanza: el primer vuelo largo. Debajo sigue habiendo red.
            RamaQueLanza(0, 0, 29.8f, 5.2f, 5.5f);
            Vuelo(-.1f, 6.2f, 38, -1.8f, 2.6f, 51);
            Luz(-.2f, 36.5f, 5); Luz(-.6f, 41, 4.4f); Luz(-1.1f, 45.5f, 3.4f);
            RamaGrande(2, -.4f, -2.9f, 29.2f, -.8f, -2.9f, 37, -1.2f, -2.9f, 46);
            Saltador(-1.1f, -2.9f, 44.4f, 5.9f);
            // Quien se cae puede encontrar esto: la rama de abajo sigue hacia la izquierda.
            Transform fuera = grupo;
            foreach (var (x, z, k) in new[] { (-2.4f, 32.4f, .13f), (-2.6f, 35.6f, .15f), (-3.4f, 32.8f, .18f), (-3.8f, 35.8f, .2f) }) SetaDeLuz(x, -2.95f, z, k);
            for (int i = 0; i < 7; i++) Bosque.Frondosa(new Vector3(-6.2f - i * .85f, -1.7f + .3f * (i % 2), 34.2f + (i % 3 - 1) * 1.1f + i * .25f), 1.15f, false, "tunel");
            Revelar(new Vector3(-7.6f, -2, 35.2f), new Vector3(7.6f, 3, 6), "1b Rama escondida", tapaTunel);
            Coger(TipoColeccionable.SkinSecreta, -10, -2.1f, 36, mSkin, .5f);
            foreach (var (x, z) in new[] { (-6.4f, 33.4f), (-7.6f, 35.6f), (-9, 34.2f), (-10.8f, 37) }) SetaDeLuz(x, -2.9f, z, .3f);
            Regreso(-10.6f, -2.9f, 38, new Vector3(1, .7f, 25));
            grupo = fuera;
            RamaGrande(1.5f, -1.5f, -2.92f, 34.2f, -6, -2.92f, 34.2f, -10.6f, -2.92f, 38.4f);

            Tocon(-2.2f, -.4f, 53.4f, 2.4f);
            Control(-2.2f, -.4f, 53);
        }

        // ---------- 2. La subida: el aire también es camino, y va hacia arriba ----------

        static void LaSubida()
        {
            Grupo("2 La subida");
            RamaGrande(1.2f, -1.4f, -.4f, 54.8f, 1.6f, -.4f, 57.6f);
            Viento(3, 62, 2.3f, Vector3.up * 6.2f, 5);
            Luz(3, 62, 1.4f); Luz(3, 62, 3.6f);
            Tocon(-1.4f, 2.8f, 68.4f, 2.2f); Control(-1.4f, 2.8f, 67.8f);
            Viento(-3, 74.6f, 2.2f, Vector3.up * 6.2f, 8.2f);
            Luz(-3, 74.6f, 4.8f); Luz(-3, 74.6f, 7);
            Tocon(1.6f, 6, 81, 2.2f); Control(1.6f, 6, 80.4f);
            Viento(3.2f, 87.2f, 2.2f, Vector3.up * 6.2f, 11.4f);
            Luz(3.2f, 87.2f, 8); Luz(3.2f, 87.2f, 10.2f);
            // La cima: desde aquí se ve todo el bosque debajo.
            Tocon(0, 9, 94.4f, 2.8f); Control(0, 9, 93.6f);

            // La gema: desde arriba del todo de la segunda corriente, hacia la izquierda.
            Transform fuera = grupo;
            foreach (var (x, y, z) in new[] { (-5.2f, 6.2f, 75.2f), (-6, 6, 75.8f) }) Bosque.Brillar(new Vector3(x, y, z), 1.6f, "40FFA0", .6f);
            Luz(-5, 75.2f, 6.4f);
            for (int i = 0; i < 9; i++) Bosque.Frondosa(new Vector3(-8.2f - (i % 3) * 1.5f, 6.6f + .3f * (i % 2), 74.2f + i / 3 * 1.6f), 1.25f, false, "gema");
            Revelar(new Vector3(-6.4f, 6.5f, 75.6f), new Vector3(1.4f, 7, 6), "2b Nido escondido", tapaGema);
            // Fuera del camino empieza una vuelta entera por encima del bosque: subir, cruzar la zarza, aguantar la tormenta y volver a subir.
            Vuelo(-11.6f, 6.4f, 77.6f, -15.8f, 5.4f, 80.8f);
            Tocon(-16.6f, 4, 81.5f, 1.4f); ControlDe(-16.6f, 4, 81.5f, 2.6f);
            Viento(-17.6f, 88.2f, 1.9f, Vector3.up * 6.2f, 11);
            Tocon(-20.5f, 7.6f, 93.8f, 1.4f); ControlDe(-20.5f, 7.6f, 93.8f, 2.6f);
            // La zarza rompe la hoja. Justo detrás hay otra: hay que caer sobre ella.
            Vuelo(-21, 9, 92.4f, -24.6f, 7.4f, 87.6f);
            Cortina(-27.6f, 7, 86.4f); HojaSuelta(-25.4f, 6, 84.4f, 1.4f); Bosque.Brillar(new Vector3(-25.4f, 6, 84.4f), 2.4f, "A8FF60", .6f);
            Viento(-25.6f, 77.6f, 2, Vector3.up * 6.4f, 10.5f);
            // Tormenta de lado, con dos agujas de zarza en medio.
            Rafagas(-24.4f, 68.6f, 13, 3.4f);
            foreach (var (x, z) in new[] { (-22.9f, 71.6f), (-26.6f, 67.4f) }) { Tocon(x, 6.4f, z, .8f); Matojo(x, 6.5f, z, 1.15f, true); }
            Tocon(-24.6f, 4.6f, 61.6f, 1.6f); ControlDe(-24.6f, 4.6f, 61.6f, 2.8f);
            // El último: una corriente estrecha y el nido, más alto que todo lo demás.
            Viento(-18.4f, 59.4f, 1.7f, Vector3.up * 6, 11);
            for (int i = 0; i < 5; i++) Bosque.Frondosa(new Vector3(-12.6f + Mathf.Cos(i * 1.26f + .4f) * 2.7f, 7, 64.6f + Mathf.Sin(i * 1.26f + .4f) * 2.7f), .8f, false);
            Tocon(-12.6f, 7.6f, 64.6f, 2); Coger(TipoColeccionable.Gema, -12.6f, 8.4f, 64.2f, mGema, .6f);
            Regreso(-12, 7.6f, 65.9f, new Vector3(1.6f, 6.7f, 80.6f));
            grupo = fuera;
            Tocon(-10, 4.8f, 76.2f, 2.5f);
            for (float z = 34; z < 122; z += 2.5f) for (float x = -38; x < -16; x += 2.5f) Bosque.Frondosa(new Vector3(x + Hs(x, z), -9 + 1.4f * Hs(z, x), z + Hs(x, z + 5)), 2 + .6f * Hs(x + 1, z), true);
        }

        // ---------- 3. El tronco hueco: aquí no se vuela, se rueda. Un camino estrecho en zigzag sobre los pinchos ----------

        /// Altura de referencia del tronco: el suelo de pinchos queda 3 metros por debajo.
        static float Bajada(float z) => 9.6f - (z - 97) * .22f;

        static void TroncoHueco()
        {
            Grupo("3 El tronco hueco");
            const float Z0 = 98.4f, Z1 = 134.6f, R = 5;
            var m = new Malla(); var dura = new Malla(); const int N = 46, L = 22;
            for (int i = 0; i <= N; i++)
            {
                float z = Mathf.Lerp(Z0, Z1, i / (float)N), y = Bajada(z) + 1.4f;
                for (int j = 0; j <= L; j++)
                {
                    float a = Mathf.Lerp(-.42f, Mathf.PI + .42f, j / (float)L), ca = Mathf.Cos(a), sa = Mathf.Sin(a), rr = R * (1 + .07f * (Fb(j * .9f, z * .35f) - .5f)) + (i == 0 || i == N ? .3f * Hs(j, i) : 0);
                    var p = new Vector3(ca * rr, y - sa * rr, z); var n = new Vector3(-ca, sa, 0);
                    float veta = Fb(j * 1.7f, z * .16f + 4); Color c = Por(Color.Lerp(Lin("5A3A24"), Lin("B07A48"), Ss(.3f, .7f, veta)), .5f + .7f * Ss(1, -.35f, sa));
                    m.V(p, n, c); dura.V(p, n, Color.white);
                }
            }
            for (int i = 0; i < N; i++) for (int j = 0; j < L; j++) { int k = i * (L + 1) + j; Vector3 f = m.n[k]; foreach (Malla q in new[] { m, dura }) { q.Tri(k, k + 1, k + L + 2, f); q.Tri(k, k + L + 2, k + L + 1, f); } }
            // El borde del tronco, claro y ancho: se ve dónde empieza la pared.
            foreach (int e in new[] { 0, L })
                for (int i = 0; i < N; i++)
                {
                    int k = i * (L + 1) + e; Vector3 a = m.v[k], b = m.v[k + L + 1], o = new Vector3(Mathf.Sign(a.x) * 1.1f, -.25f, 0);
                    m.Cara(Por(Lin("8E9A4A"), .8f + .4f * Hs(i, e)), Vector3.up, a, b, b + o, a + o);
                }
            GameObject g = Bosque.Objeto("Tronco hueco", grupo, m.Guardar("TroncoHueco"), mColor);
            g.AddComponent<MeshCollider>().sharedMesh = dura.Guardar("ChoqueTroncoHueco"); g.AddComponent<Superficie>().suelo = Suelo.Madera;
            for (int i = 0; i < 16; i++) { float z = Z0 + 1 + i * 2.2f; foreach (int l in new[] { -1, 1 }) Bosque.Frondosa(new Vector3(l * (6.3f + .5f * Hs(i, l)), Bajada(z) + 2.6f, z), .8f + .4f * Hs(l, i), false); }

            // El fondo está lleno de zarza.
            float zm = (Z0 + Z1) / 2, largo = Z1 - Z0;
            Zona suelo = Zona(TipoZona.Foso, new Vector3(0, Bajada(zm) - 3, zm), new Vector3(7, 1.5f, largo + .6f)); suelo.transform.rotation = Quaternion.Euler(Mathf.Atan(.22f) * Mathf.Rad2Deg, 0, 0);
            Mesh mata = Marana("MaranaCopas", 9, 1, .85f, 5, "B8608C");
            for (int i = 0; i < 26; i++) { float z = Z0 + 1 + i * 1.36f; Bosque.Objeto("Zarza del fondo", grupo, mata, mColor, new Vector3((i % 3 - 1) * 1.7f + Hs(i, 4) - .5f, Bajada(z) - 3.3f, z)).transform.localScale = Vector3.one * (1.2f + .4f * Hs(i, 5)); }
            // El camino: primero más ancho, un descanso a la mitad y después más estrecho. Las luces marcan cada esquina.
            const float Medio = 5;
            Senda("SendaA", .98f, 9, Medio, 0, 96.4f, 0, 99.6f, 2.7f, 102, -2.7f, 105.9f, 2.7f, 109.8f, 0, 112.6f, 0, 113.6f);
            Tocon(0, Medio, 114.8f, 1.9f, false); Control(0, Medio, 114.4f);
            Senda("SendaB", .82f, Medio, .2f, 0, 116, -2.7f, 118.8f, 2.7f, 122.2f, -2.7f, 125.6f, 2.7f, 129, 0, 132, 0, 136.4f);
            float A(float z) => Mathf.Lerp(9, Medio, (z - 96.4f) / 17.2f); float B2(float z) => Mathf.Lerp(Medio, .2f, (z - 116) / 20.4f);
            foreach (var (x, z) in new[] { (2.7f, 102f), (-2.7f, 105.9f), (2.7f, 109.8f) }) { Luz(x, z, A(z)); SetaDeLuz(x + Mathf.Sign(x) * 1.15f, A(z) - .25f, z + .3f, .3f); }
            foreach (var (x, z) in new[] { (-2.7f, 118.8f), (2.7f, 122.2f), (-2.7f, 125.6f), (2.7f, 129f) }) { Luz(x, z, B2(z)); SetaDeLuz(x + Mathf.Sign(x) * 1, B2(z) - .25f, z + .3f, .3f); }
            for (int i = 0; i < 15; i++) { float z = Z0 + 2 + i * 2.35f; int l = i % 2 * 2 - 1; SetaDeLuz(l * 3.9f, Bajada(z) - .5f, z, .13f + .06f * Hs(i, 6)); }
            Zona cueva = Zona(TipoZona.Cueva, new Vector3(0, 5, zm + 1), new Vector3(12, 24, largo - 5)); cueva.oscuridad = .38f; cueva.alcance = 10;
            Sitio(Lugar.Cueva, new Vector3(0, 5, zm), new Vector3(12, 24, largo));
            Tocon(0, .2f, 138.6f, 2.8f); Control(0, .2f, 138);
        }

        // ---------- 4. La tormenta: el viento cambia de lado. Una seta te da el impulso y otra, enorme, te espera a mitad del vuelo ----------

        static void LaTormenta()
        {
            Grupo("4 La tormenta");
            // Aviso sin peligro de lo que hará el ciervo al final: derriba un árbol lejos de ti.
            RamaGrande(.95f, 5.6f, -.6f, 141, 5.8f, -.6f, 154);
            Ciervo c = CrearCiervo(new Vector3(5.6f, -.6f, 142.4f), 190, 2); c.cojera = .5f;
            CiervoGuion g = Guion(PapelCiervo.Abre, c, 137, 6, new Vector3(5.8f, -.6f, 151.4f), new Vector3(5.8f, -.6f, 154), new Vector3(9, -3, 161), new Vector3(13, -7, 167));
            g.estorbo = ArbolQueCae(6.1f, 153.6f, Vector3.left, 0);

            LaBandada();
            Tocon(-1, 0, 158, 2.4f); Control(-1, 0, 157.4f);
            Saltador(-.6f, 0, 159.5f, 3.6f); SetaGrande(1.2f, 167, 5);
            Luz(1, 170.4f, 3.4f);
            Tocon(.6f, 0, 174.4f, 2.2f); Control(.6f, 0, 173.8f);
            Saltador(.3f, 0, 175.7f, 3.6f); SetaGrande(-.6f, 181.4f, 4.5f);
            Rafagas(0, 168, 14, 3.6f); Rafagas(0, 182, 12, 4.2f);
        }

        /// Una rama sin saltos: las bandadas la cruzan de lado. Primero una; luego otra desde el lado contrario; al final, las dos seguidas.
        static void LaBandada()
        {
            const float Y = 0; float[] p = { 0, Y, 139.6f, .2f, Y, 142, 1.3f, Y, 145, -.9f, Y, 149, .8f, Y, 153, -1, Y, 157 };
            RamaGrande(1.5f, p);
            var nudos = new[] { new Vector3(1.75f, Y, 145.4f), new Vector3(-1.3f, Y, 149.4f), new Vector3(1.25f, Y, 153) };
            foreach (Vector3 n in nudos) Nudo(n);
            Pajaros(143.1f, 1, 3.4f, 0, 3, Y, nudos); Pajaros(147.4f, -1, 3.4f, 1.7f, 4, Y, nudos);
            Pajaros(150.9f, 1, 3.4f, .4f, 3, Y, nudos); Pajaros(155, -1, 3.4f, 1.3f, 4, Y, nudos);
            Luz(-.9f, 147.4f, Y); Luz(.1f, 150.9f, Y); Luz(-.4f, 155, Y);
            var r = Vacio("Reto de las plumas", new Vector3(0, Y, 148)).AddComponent<RetoPlumas>(); r.desde = 141; r.hasta = 157;
        }

        /// Un nudo gordo de la rama: choca, y pegado a él los pájaros no te alcanzan.
        static void Nudo(Vector3 p)
        {
            var m = new Malla(); m.Esfera(new Vector3(0, .15f, 0), new Vector3(.72f, .85f, .72f), Lin("8A5A34"), 14, 8, d => 1 + .12f * Mathf.Sin(d.x * 9 + d.z * 7));
            for (int i = 0; i < 3; i++) m.Tubo(Aro(.56f - i * .17f, .62f + i * .16f), .05f, .05f, 5, Lin(i % 2 == 0 ? "E0B070" : "5A3820"));
            GameObject g = Bosque.Objeto("Nudo", grupo, m.Guardar("NudoRama"), mColor, p); var c = g.AddComponent<SphereCollider>(); c.radius = .75f; c.center = Vector3.up * .2f; g.AddComponent<Superficie>().suelo = Suelo.Madera; Mancha(g.transform, 2.2f, 2.2f, .06f);
        }
        static Vector3[] Aro(float r, float y) { var v = new Vector3[17]; for (int i = 0; i < 17; i++) { float a = i / 16f * 6.2832f; v[i] = new Vector3(Mathf.Cos(a) * r, y, Mathf.Sin(a) * r); } return v; }

        static void Pajaros(float z, float sentido, float cada, float desfase, int cuantos, float y, Vector3[] nudos)
        {
            GameObject g = Vacio("Bandada", new Vector3(0, y, z)); var b = g.AddComponent<Bandada>(); b.sentido = sentido; b.cada = cada; b.desfase = desfase; b.refugios = nudos; b.suelo = y;
            Color azul = Lin("A9D4FF"); var m = new Malla(); PintaPajaro(m, azul); Mesh cuerpo = m.Guardar("PajaroBandada"); m = new Malla(); PintaAla(m, Lin("F4FAFF")); Mesh ala = m.Guardar("AlaBandada");
            b.pajaros = new Transform[cuantos]; b.alasDerechas = new Transform[cuantos]; b.alasIzquierdas = new Transform[cuantos]; b.sombras = new Transform[cuantos];
            for (int i = 0; i < cuantos; i++)
            {
                // En punta de flecha.
                int k = (i + 1) / 2; Transform t = Vacio("Pájaro", Vector3.zero).transform; t.SetParent(g.transform, false); t.localPosition = new Vector3(-k * 1.35f, 0, (i % 2 * 2 - 1) * k * .85f); t.rotation = Quaternion.Euler(0, 90 * sentido, 0); t.localScale = Vector3.one * 1.65f; b.pajaros[i] = t;
                Bosque.Objeto("Cuerpo", t, cuerpo, mColor); b.alasDerechas[i] = Bosque.Objeto("Ala derecha", t, ala, mColor, new Vector3(.08f, .3f, .05f)).transform; b.alasIzquierdas[i] = Bosque.Objeto("Ala izquierda", t, ala, mColor, new Vector3(-.08f, .3f, .05f)).transform; b.alasIzquierdas[i].localScale = new Vector3(-1, 1, 1);
                Mancha(g.transform, 1.9f, 1.5f); b.sombras[i] = g.transform.GetChild(g.transform.childCount - 1);
            }
            // El aviso: hojas que entran por el lado del que vienen.
            ParticleSystem h = HojasDeViento(new Vector3(-sentido * 3, y + 1.4f, z), 1.6f, Vector3.right * sentido, 1.2f)[0]; GameObject sobra = h.transform.parent.gameObject; h.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear); var mm = h.main; mm.loop = false; mm.prewarm = false; mm.duration = .7f; mm.playOnAwake = false; var em = h.emission; em.enabled = true; em.rateOverTime = 26; h.transform.SetParent(g.transform, true); Object.DestroyImmediate(sobra); b.hojas = h;
        }

        /// Un trozo de cielo en el que el viento sopla a un lado y luego al otro.
        static void Rafagas(float x, float z, float largo, float fuerza)
        {
            Zona v = Zona(TipoZona.Viento, new Vector3(x, 2, z), new Vector3(16, 16, largo)); GameObject g = v.gameObject; g.name = "Ráfagas"; Object.DestroyImmediate(v);
            var r = g.AddComponent<Rafaga>(); r.fuerza = fuerza;
            r.derecha = HojasDeViento(new Vector3(x, 2.4f, z), 6, Vector3.right, largo / 2); r.izquierda = HojasDeViento(new Vector3(x, 2.4f, z), 6, Vector3.left, largo / 2);
        }

        /// Seta gigante sobre un tocón: se acierta sin apuntar y te devuelve muy arriba.
        static void SetaGrande(float x, float z, float altura)
        {
            const float K = 2.7f, Y = -2.2f;
            Tocon(x, Y, z, 1.8f);
            Zona s = Zona(TipoZona.Saltador, new Vector3(x, Y + 1.5f, z), new Vector3(4.2f, 1.7f, 4.2f)); s.altura = altura;
            s.adorno = Vacio("Seta gigante", new Vector3(x, Y, z)).transform;
            Bosque.Objeto("Seta", s.adorno, Bosque.Modelo(M.Seta), Bosque.matSeta, Vector3.up * .5f).transform.localScale = Vector3.one * K;
            Bosque.Brillar(new Vector3(x, .4f, z), 6.5f, "FFD8B0", .35f);
        }

        /// Raíz por la que se rueda con el vacío a los lados: clara por arriba, para que se lea a oscuras. Puntos x, z; baja de y0 a y1.
        static void Senda(string nombre, float medio, float y0, float y1, params float[] p)
        {
            // Esquinas de verdad, solo un poco redondeadas.
            var l = new List<Vector2>(); int n = p.Length / 2; Vector2 Q(int i) => new Vector2(p[i * 2], p[i * 2 + 1]);
            l.Add(Q(0));
            for (int i = 1; i < n - 1; i++)
            {
                Vector2 a = Q(i) + (Q(i - 1) - Q(i)).normalized * .9f, b = Q(i) + (Q(i + 1) - Q(i)).normalized * .9f; Vector2 antes = l[l.Count - 1]; int k = Mathf.CeilToInt((a - antes).magnitude / .5f);
                for (int j = 1; j <= k; j++) l.Add(Vector2.Lerp(antes, a, j / (float)k));
                for (int j = 1; j <= 5; j++) { float t = j / 5f; l.Add((1 - t) * (1 - t) * a + 2 * t * (1 - t) * Q(i) + t * t * b); }
            }
            { Vector2 antes = l[l.Count - 1]; int k = Mathf.CeilToInt((Q(n - 1) - antes).magnitude / .5f); for (int j = 1; j <= k; j++) l.Add(Vector2.Lerp(antes, Q(n - 1), j / (float)k)); }
            Vector3 P(int i) => new Vector3(l[i].x, Mathf.Lerp(y0, y1, (l[i].y - l[0].y) / (l[l.Count - 1].y - l[0].y)), l[i].y);
            // Dentro del tronco está oscuro, pero el camino se ve entero: es donde tienes que mirar.
            Material mSenda = Mat("Senda", "FFFFFF"); mSenda.SetFloat("_Sombra", 0); mSenda.SetFloat("_Firme", .8f);
            Mesh Hacer(bool fina, string archivo)
            {
                var m = new Malla(); const int Lados = 16;
                for (int i = 0; i < l.Count; i++)
                {
                    Vector2 d = (l[Mathf.Min(i + 1, l.Count - 1)] - l[Mathf.Max(0, i - 1)]).normalized; var lado = new Vector3(d.y, 0, -d.x);
                    Vector3 c = P(i);
                    for (int j = 0; j <= Lados; j++)
                    {
                        float a = j % Lados * 6.2832f / Lados, ca = Mathf.Cos(a), sa = Mathf.Sin(a), alto = sa > 0 ? sa * .1f - .1f : sa * .9f - .1f, bulto = fina && sa < 0 ? 1 + .2f * (Fb(j, i * .4f) - .5f) : 1;
                        float veta = Fb(ca * 4 + 20, i * .22f), canto = Ss(.8f, .9f, Mathf.Abs(ca));
                        // Madera clara de lado a lado y un filo aún más claro: se ve maciza y dónde acaba.
                        Color k = Por(Color.Lerp(Color.Lerp(Lin("9A6234"), Lin("D9A264"), Ss(.3f, .7f, veta)), Lin("FFF3D0"), canto), sa >= -.01f ? .95f : .4f + .25f * sa);
                        m.V(c + lado * (ca * medio * bulto) + Vector3.up * alto, (lado * ca * (sa > 0 ? .3f : 1) + Vector3.up * (sa > -.01f ? 1 : sa)).normalized, k);
                    }
                }
                for (int i = 0; i < l.Count - 1; i++) for (int j = 0; j < Lados; j++) { int k = i * (Lados + 1) + j; Vector3 f = m.n[k] + m.n[k + 1]; m.Tri(k, k + 1, k + Lados + 2, f); m.Tri(k, k + Lados + 2, k + Lados + 1, f); }
                return m.Guardar(archivo);
            }
            GameObject g = Bosque.Objeto("Senda", grupo, Hacer(true, nombre), mSenda);
            g.AddComponent<MeshCollider>().sharedMesh = Hacer(false, "Choque" + nombre); g.AddComponent<Superficie>().suelo = Suelo.Madera;
            var b2 = g.AddComponent<BordeSenda>(); b2.medio = medio; b2.puntos = new Vector3[l.Count]; for (int i = 0; i < l.Count; i++) b2.puntos[i] = P(i);
            // Sombra ancha sobre la zarza: separa el camino del fondo.
            var so = new Malla(); for (int i = 0; i < l.Count - 1; i++) { Vector3 A = P(i), B0 = P(i + 1), la = Vector3.Cross(Vector3.up, B0 - A).normalized * (medio * 1.9f), ba = Vector3.down * 1.5f + Vector3.back * .5f; int k = so.V(A - la + ba, Vector3.up, Color.white, new Vector2(0, .5f)); so.V(A + la + ba, Vector3.up, Color.white, new Vector2(1, .5f)); so.V(B0 + la + ba, Vector3.up, Color.white, new Vector2(1, .5f)); so.V(B0 - la + ba, Vector3.up, Color.white, new Vector2(0, .5f)); so.Tri(k, k + 1, k + 2, Vector3.up); so.Tri(k, k + 2, k + 3, Vector3.up); }
            Bosque.Objeto("Sombra de la senda", grupo, so.Guardar("Sombra" + nombre), mSombra);
        }

        /// Rama joven sujeta por un extremo. Se dobla al pisar la punta y te lanza.
        static void RamaQueLanza(float x, float y, float z, float largo, float altura)
        {
            GameObject g = Vacio("Rama que lanza", new Vector3(x, y, z)); var rb = g.AddComponent<Rigidbody>(); rb.isKinematic = true; rb.interpolation = RigidbodyInterpolation.Interpolate;
            var m = new Malla(); Vector2[] b = Contorno(.9f, 1, 16, 5, .04f);
            m.Tubo(new[] { new Vector3(0, -.3f, -.6f), new Vector3(.05f, -.26f, largo * .4f), new Vector3(-.03f, -.24f, largo * .75f), new Vector3(0, -.22f, largo) }, .5f, .3f, 10, Lin("8FB048"), true, .12f);
            for (int i = 0; i < 4; i++) { float t = .8f + i * .5f; foreach (int l in new[] { -1, 1 }) m.Tubo(new[] { new Vector3(0, -.25f, t), new Vector3(l * .5f, -.12f, t + .5f), new Vector3(l * .95f, -.1f, t + 1.1f) }, .1f, .05f, 5, Lin("8FB048")); }
            // Una hoja ancha en la punta, roja y con lunares como todo lo que rebota.
            for (int i = 0; i < 16; i++) b[i] = new Vector2(b[i].x * 1.35f, b[i].y * 1.5f + largo - 1.5f);
            m.Prisma(b, -.14f, 0, .06f, Lin("E23A2C"), Lin("9A2A20"));
            foreach (var (px, pz, r) in new[] { (0f, 0f, .3f), (.7f, .5f, .17f), (-.65f, .55f, .2f), (.6f, -.65f, .2f), (-.7f, -.5f, .16f), (.05f, 1, .14f), (0f, -1f, .13f) }) m.Esfera(new Vector3(px, 0, largo - 1.5f + pz), new Vector3(r, .025f, r), Lin("FFF2D8"), 9, 4);
            Bosque.Objeto("Visual", g.transform, m.Guardar("RamaQueLanza"), mColor);
            var c = g.AddComponent<BoxCollider>(); c.size = new Vector3(2.4f, .5f, largo + .8f); c.center = new Vector3(0, -.25f, largo / 2 - .2f);
            g.AddComponent<Superficie>().suelo = Suelo.Madera; g.AddComponent<RamaElastica>().altura = altura;
        }

        static ParticleSystem Lluvia()
        {
            grupo = null; GameObject o = Vacio("Lluvia", new Vector3(0, 8, 150)); var s = o.AddComponent<ParticleSystem>(); s.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var m = s.main; m.loop = true; m.simulationSpace = ParticleSystemSimulationSpace.World; m.maxParticles = 220; m.startSpeed = 0; m.startLifetime = .7f; m.startSize = .05f; m.startColor = new Color(.7f, .85f, 1, .5f);
            var e = s.emission; e.rateOverTime = 260; e.enabled = false; var f = s.shape; f.enabled = true; f.shapeType = ParticleSystemShapeType.Box; f.scale = new Vector3(14, 1, 26);
            var w = s.velocityOverLifetime; w.enabled = true; w.space = ParticleSystemSimulationSpace.World; w.x = new ParticleSystem.MinMaxCurve(-3); w.y = new ParticleSystem.MinMaxCurve(-24); w.z = new ParticleSystem.MinMaxCurve(-5);
            var r = o.GetComponent<ParticleSystemRenderer>(); r.renderMode = ParticleSystemRenderMode.Stretch; r.velocityScale = .045f; r.lengthScale = 1; r.sharedMaterial = Lamina("Aire", "brillo", "BFF6E8", 1.1f); r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            return s;
        }

        // ---------- 5. La gran rama se parte detrás de ti, y el gran vuelo ----------

        /// Punto de control del tamaño de un tocón.
        static void ControlDe(float x, float y, float z, float lado) => Zona(TipoZona.PuntoDeControl, new Vector3(x, y + 1.2f, z), new Vector3(lado, 2.4f, lado)).destino = new Vector3(x, y + .7f, z);

        static void GranVuelo(Juego juego)
        {
            Grupo("5 El gran vuelo");
            Vector3 centro = new Vector3(0, 2, 220), tam = new Vector3(26, 30, 70);
            Control(0, -.4f, Carretera + 1.4f); Control(.2f, -.4f, Salto - 3.6f);
            var rama = new[] { 0, -.4f, Carretera, 1.5f, -.4f, 194, -1.5f, -.4f, 204, .5f, -.4f, Salto };
            var trozos = new List<Transform>(); float[] cortes = { Carretera, 191.5f, 197.5f, 203.5f, 208.5f, Salto }; List<Vector2> eje = Trazado1.Curva(0, Carretera, 1.5f, 194, -1.5f, 204, .5f, Salto);
            for (int i = 1; i < cortes.Length; i++)
            {
                var p = new List<float>(); foreach (float z in new[] { cortes[i - 1], (cortes[i - 1] + cortes[i]) / 2, cortes[i] }) { int k = 1; while (k < eje.Count - 1 && eje[k].y < z) k++; p.Add(Mathf.Lerp(eje[k - 1].x, eje[k].x, Mathf.InverseLerp(eje[k - 1].y, eje[k].y, z))); p.Add(-.4f); p.Add(z); }
                trozos.Add(RamaGrande(2.3f, p.ToArray()).transform);
            }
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
            e.trozos = trozos.GetRange(0, trozos.Count - 1).ToArray(); e.acaba = new[] { cortes[1], cortes[2], cortes[3], cortes[4] };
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
        static GameObject RamaGrande(float medio, params float[] p)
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
            return g;
        }

        /// Árbol gigante cortado: los anillos claros se ven desde lejos como sitio donde caer.
        static GameObject Tocon(float x, float y, float z, float r, bool copas = true)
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
            for (int i = 0; i < 9 && copas; i++) { float a = i * .698f + z, k = r + .55f; Bosque.Frondosa(new Vector3(x + Mathf.Cos(a) * k, y - 1.5f - .4f * (i % 2), z + Mathf.Sin(a) * k), 1 + .25f * Hs(i, z), false); }
            return g;
        }

        /// Línea de motas verdes que enseña por dónde va el vuelo.
        static void Vuelo(float x0, float y0, float z0, float x1, float y1, float z1)
        {
            for (int i = 0; i <= 5; i++) { float k = i / 5f; Bosque.Brillar(new Vector3(Mathf.Lerp(x0, x1, k), Mathf.Lerp(y0, y1, k), Mathf.Lerp(z0, z1, k)), .8f, "A8FF60", .75f); }
        }

        /// Corriente de aire. Hacia arriba se ve como un remolino de hojas; de lado, como hojas que cruzan.
        static void Viento(float x, float z, float radio, Vector3 empuje, float alto, float bajo = -6)
        {
            bool sube = empuje.y > 0;
            Zona v = Zona(TipoZona.Viento, new Vector3(x, (bajo + alto) / 2, z), new Vector3(radio * 2, alto - bajo, radio * 2)); v.empuje = empuje;
            if (sube) Bosque.Brillar(new Vector3(x, alto - 5.5f, z), radio * 3.6f, "D8FFF0", .42f);
            HojasDeViento(new Vector3(x, sube ? alto - 9 : 1.8f, z), radio, empuje, radio);
        }

        static ParticleSystem[] HojasDeViento(Vector3 donde, float radio, Vector3 empuje, float fondo)
        {
            bool sube = empuje.y > 0; var lista = new ParticleSystem[2];
            GameObject g = Vacio(sube ? "Hojas que suben" : "Hojas que cruzan", donde);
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
                else { f.shapeType = ParticleSystemShapeType.Box; f.scale = new Vector3(.4f, 4, fondo * 2); f.position = new Vector3(-Mathf.Sign(empuje.x) * radio * 1.3f, 0, 0); }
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
                s.Play(); lista[capa] = s;
            }
            return lista;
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
                    float a = Hs(z, l), x = l * (7.9f + 1.5f * a), y = -1.2f + 2 * Hs(l, z + 2) + 9.4f * Ss(58, 92, z) * Ss(100, 96, z);
                    if (l < 0 && (z > 28 && z < 43 || z > 70 && z < 82 || z > 203 && z < 262) || l > 0 && (z < 32 || z > 136 && z < 170) || z > 95 && z < 138) continue; // ahí hay algo escondido o anda el ciervo
                    Bosque.Poner(a < .5f ? M.Tronco : M.TroncoB, new Vector3(x, y - 3, z), new Vector3(0, a * 360, 0), Vector3.one * 1.15f, Color.white);
                    for (int i = 0; i < 3; i++) { float g = i * 2.09f + a * 6; Bosque.Frondosa(new Vector3(x + Mathf.Cos(g) * 1.2f, y + .35f * i, z + Mathf.Sin(g) * 1.2f), 1.3f + .3f * a, false); }
                }
            for (int i = 0; i < 260; i++) Bosque.Brillar(new Vector3((Hs(i, 1) - .5f) * 14, 4 * Hs(i, 2) + 9 * Ss(58, 92, Hs(i, 3) * 262) * Ss(136, 100, Hs(i, 3) * 262), Hs(i, 3) * 262), .1f + .1f * Hs(i, 4), "FFF2C0", .7f);
        }
    }
}
