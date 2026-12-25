using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using static IntrepidBall.Editor.Malla;
using M = IntrepidBall.Editor.Bosque.M;

namespace IntrepidBall.Editor
{
    /// Monta la introducción: un paseo con el ciervo por el bosque vivo hasta el Gran Árbol.
    public static partial class ConstructorNivel1
    {
        const float ZArbol = 92;

        [MenuItem("IntrepidBall/Reconstruir introducción")]
        public static void ConstruirIntro()
        {
            var escena = Empezar(0);
            Juego juego = CrearJuego("intro", 999, 999, new Vector3(-.2f, .6f, 0));
            Object.DestroyImmediate(juego.GetComponent<Fantasma>().visual.gameObject);
            Object.DestroyImmediate(juego.GetComponent<Fantasma>());
            Grupo("Suelo que se pisa");
            Piso(-7.5f, 7.5f, -10, 37, 0); Piso(-7.5f, 7.5f, 43, 100, 0);
            FondoArroyo(37, "ChoqueArroyo0"); Topes(420, "ChoqueBordes0");
            Losa("Piedra del arroyo", -3.4f, .02f, 40.3f, .8f, .5f, Lin("B4AB8C"));

            Grupo("Paseo");
            juego.introduccion = new GameObject("Introducción").AddComponent<Introduccion>();
            Introduccion intro = juego.introduccion;
            intro.camino = new[] { new Vector3(0, 0, -2), new Vector3(-.7f, 0, 12), new Vector3(1, 0, 26), new Vector3(.4f, 0, 40), new Vector3(-.8f, 0, 54), new Vector3(0, 0, 66), new Vector3(0, 0, 90) };
            intro.arroyo = 40.4f; intro.llegada = 72;
            intro.ciervo = CrearCiervo(new Vector3(1.6f, 0, 4.4f), 200, 0);
            Cartel(0, 0, 1, "Muévete con WASD o las flechas", 8, "Inclina para rodar", 7, 2.5f);
            foreach (var p in new[] { (-.8f, 10f), (-1.4f, 16f), (.4f, 21f), (1.6f, 27f), (.2f, 33f), (.4f, 40f), (-1.2f, 47f), (-.6f, 54f), (.6f, 60f), (0f, 67f) }) Luz(p.Item1, p.Item2);
            Material azul = mVeta; mVeta = mVetaOro; // aquí las raíces del Gran Árbol todavía tienen luz
            Veta(0, -.6f, 5, -1, 9, -.4f, 13, .3f, 18); Veta(0, .9f, 21, 1.4f, 25, .7f, 30, .5f, 35); Veta(0, .2f, 44, -.6f, 48, -.9f, 53, -.4f, 58); Veta(0, .1f, 61, -.2f, 65, 0, 70); intro.vena = grupo.GetChild(grupo.childCount - 1).GetComponentInChildren<Renderer>();
            mVeta = azul;
            Bicho(-1.8f, 9, 1); Bicho(2.2f, 24, 1.2f); Bicho(-1.6f, 31, 1.2f); Bicho(1.4f, 51, 1.2f); Bicho(-3.4f, 74, 2);
            string[] colores = { "3F78C8", "E0823A", "D8C24A" }; int i = 0;
            foreach (var p in new[] { (1.8f, 13f), (2.3f, 13.8f), (-1.2f, 23f), (-1.9f, 23.7f), (2.6f, 34.5f), (-2.6f, 45f), (-1.9f, 45.8f), (1.6f, 57f), (2.2f, 57.8f), (-3.6f, 70f), (3.8f, 71f), (3f, 72f) })
                Pajaro(new Vector3(p.Item1, .02f, p.Item2), true, .62f, Lin(colores[i++ % 3]), i * 77);
            for (i = 0; i < 3; i++) Pajaro(new Vector3(20, 6, i * 5), false, 1.1f, Lin(colores[i]), 0);
            Bosque.Monolito(-3.6f, 37.4f, 1); Bosque.Monolito(4.1f, 37.2f, .9f); Bosque.Monolito(-6.3f, 76, 1.2f); Bosque.Monolito(6.4f, 75.5f, 1.2f);

            Sitio(Lugar.Zarzal, new Vector3(0, 2, 82), new Vector3(20, 9, 40)); // los pájaros se callan antes de que pase nada
            GranArbol(intro);

            Bosque.Plantar();
            Terminar(escena, EscenaIntro, juego);
            // Más dorado que el nivel 1: es el bosque antes de caer.
            Ambiente a = juego.ambiente; a.enabled = false;
            a.sol = Por(Lin("FFD488"), 1.4f); a.cielo = Por(Lin("A8CDBC"), .52f); a.niebla = Lin("B8C890"); a.borde = Lin("2A3A20");
            a.enabled = true;
            // El mundo entero, lejos y apagado: sale cuando la cámara sube a enseñar las cinco raíces.
            Bosque.Empezar();
            MundoMapa mundo = ConstruirMundo(); intro.mundo = mundo;
            foreach (MundoMapa.Parada p in mundo.paradas) foreach (GameObject o in new[] { p.hecha, p.actual, p.cerrada, p.sendaOro, p.sendaAzul, p.gema, p.hueco }) if (o != null) o.SetActive(false);
            foreach (Collider c in mundo.GetComponentsInChildren<Collider>(true)) Object.DestroyImmediate(c);
            Ambiente am = new GameObject("Ambiente del mundo").AddComponent<Ambiente>(); am.bola = juego.bola; mundo.ambiente = am; AmbienteMapa(am);
            am.gameObject.SetActive(false); mundo.gameObject.SetActive(false); mundo.transform.position = new Vector3(400, 0, 0);
            a.Aplicar();
            UnityEditor.SceneManagement.EditorSceneManager.SaveScene(escena, EscenaIntro);
        }

        static void GranArbol(Introduccion intro)
        {
            Grupo("El Gran Árbol");
            Color corteza = Lin("B98A5C"), musgo = Lin("9DB852");
            // Tronco con nervaduras que se abren en raíces
            var m = new Malla(); const int L = 44, H = 15;
            float Radio(float a, float h) => Mathf.Lerp(3, 4.7f, Mathf.Exp(-h * .7f)) * (1 + (.09f + .3f * Mathf.Exp(-h * .8f)) * Mathf.Sin(a * 5 + .6f + .12f * h) + .07f * Mathf.Sin(a * 13 + h * .7f) + .08f * (Fb(a * 3, h * .8f) - .5f));
            for (int j = 0; j <= H; j++)
                for (int i = 0; i <= L; i++)
                {
                    float a = i % L * 6.2832f / L, h = -.6f + j * .95f, r = Radio(a, h), da = Radio(a + .05f, h) - Radio(a - .05f, h); var d = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a)); var t = new Vector3(-d.z, 0, d.x);
                    float hueco = Ss(1.5f, .75f, new Vector2(Mathf.DeltaAngle(a * Mathf.Rad2Deg, 270) * Mathf.Deg2Rad * r, (h - 2.6f) * .8f).magnitude);
                    Color c = Color.Lerp(corteza, musgo, Ss(.45f, .75f, Fb(a * 4 + 3, h * .9f + 5)) * .35f); c = Por(c, .7f + .9f * (.5f + .5f * Mathf.Sin(a * 13 + h * .7f)) * Fb(a * 6, h * 2 + 4) + .25f * Ss(0, 6, h));
                    m.V(d * (r - .9f * hueco) + Vector3.up * h, (d - t * (da / .1f / r) * .7f + Vector3.up * .9f).normalized, Color.Lerp(c, Por(Lin("FFB040"), 1.5f), hueco * .75f));
                }
            for (int j = 0; j < H; j++) for (int i = 0; i < L; i++) { int k = j * (L + 1) + i; m.Tri(k, k + 1, k + L + 2, m.n[k] + m.n[k + 1]); m.Tri(k, k + L + 2, k + L + 1, m.n[k] + m.n[k + 1]); }
            // Raíces: cinco grandes, una por cada tierra
            float[] angulos = { 200, 232, 270, 308, 340 }; var luces = new List<Renderer>(); var hilos = new List<Vector3>();
            for (int q = 0; q < 5; q++)
            {
                float a = angulos[q] * Mathf.Deg2Rad, largo = q == 2 ? 7.5f : 9.5f; var d = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a)); var lado = new Vector3(-d.z, 0, d.x); var ps = new Vector3[9];
                for (int i = 0; i < 9; i++) { float t = i / 8f; ps[i] = d * (3.2f + largo * t) + lado * (Mathf.Sin(t * 5 + q * 2) * .55f * t) + Vector3.up * Mathf.Lerp(.75f, -.28f, Mathf.Pow(t, .6f)); }
                if (q != 2) { int k = m.v.Count; m.Tubo(ps, 1.25f, .2f, 12, corteza, false, .3f); m.Pintar((p, n, c) => Por(Color.Lerp(c, musgo, .7f * Ss(.75f, 1.05f, n.y + (Fb(p.x * 1.6f + 20, p.z * 1.6f + 20) - .5f) * 1.6f)), .7f + .55f * Fb(p.x * 2 + 30, p.z * 2 + 30)), k); }
                // Hilo de luz dorada sobre cada raíz. El objeto nace en el árbol: al encogerse, la luz vuelve a él.
                var h = new Malla(); Color oro = Color.white;
                for (int capa = 0; capa < 2; capa++)
                    for (int i = 0; i <= 16; i++)
                    {
                        float t = i / 16f, w = (capa == 0 ? .16f : .75f) * (1 - .6f * t), x = Mathf.Sin(t * 5 + q * 2) * .55f * t; Color c = Por(oro, capa == 0 ? 1 : .35f); c.a = 1;
                        float y = q == 2 ? .08f : Mathf.Lerp(.75f + 1.25f, -.28f + .24f, Mathf.Pow(t, .6f)) + .1f, zz = 3.2f + largo * t;
                        h.V(new Vector3(-x - w, y, zz), Vector3.up, c, new Vector2(.001f, .5f)); h.V(new Vector3(-x + w, y, zz), Vector3.up, c, new Vector2(1, .5f));
                        if (i > 0) { int v = h.v.Count - 4; h.Tri(v, v + 1, v + 3, Vector3.up); h.Tri(v, v + 3, v + 2, Vector3.up); }
                    }
                GameObject o = Bosque.Objeto("Luz de la raíz", grupo, h.Guardar("HiloRaiz" + q), mVetaOro, new Vector3(0, 0, ZArbol)); o.transform.rotation = Quaternion.LookRotation(d);
                luces.Add(o.GetComponent<Renderer>());
                for (int i = 1; i < 8; i++) hilos.Add(new Vector3(0, 0, ZArbol) + ps[i] + lado * (Hs(i, q) - .5f) * 1.3f);
            }
            GameObject arbol = Bosque.Objeto("Tronco del Gran Árbol", grupo, m.Guardar("GranArbol"), mRama, new Vector3(0, 0, ZArbol));
            arbol.AddComponent<MeshCollider>().sharedMesh = arbol.GetComponent<MeshFilter>().sharedMesh;
            Bosque.Tapar(0, ZArbol, 7, .55f);
            intro.raices = luces.ToArray();

            intro.corazon = Vacio("Corazón del árbol", new Vector3(0, 2.6f, ZArbol - 3.9f)).transform;
            Forma(PrimitiveType.Sphere, "Luz", intro.corazon.position, new Vector3(1.1f, 1.3f, .8f), mLuz).transform.SetParent(intro.corazon);
            Bosque.Objeto("Resplandor", intro.corazon, cuadro, mBrillo, Vector3.up * .8f).transform.localScale = Vector3.one * 12;

            // La misma puerta que se ve en el mapa, cerrada al pie del árbol
            Transform arboleda = grupo; Vector3 sitio = new Vector3(0, 0, ZArbol - 9); const float K = .56f;
            Transform p0 = Vacio("Puerta al pie del árbol", Vector3.zero).transform; grupo = p0;
            var falso = p0.gameObject.AddComponent<MundoMapa>(); PuertaMapa(falso); foreach (GameObject o in falso.gemas) o.SetActive(false);
            intro.puerta = falso.puerta; var brasas = new List<Transform>(falso.lava); Object.DestroyImmediate(falso);
            Transform raja = Bosque.Objeto("Rendija", p0, cuadro, mNaranjaBrillo, new Vector3(Plaza.x, .75f, Plaza.y)).transform; raja.localScale = new Vector3(1.5f, 1, 7); brasas.Add(raja);
            Transform claro = Bosque.Objeto("Resplandor de la puerta", p0, cuadro, mNaranjaBrillo, new Vector3(Plaza.x, .9f, Plaza.y)).transform; claro.localScale = new Vector3(11, 1, 11); brasas.Add(claro);
            intro.rendija = brasas.ToArray(); p0.localScale = Vector3.one * K; p0.position = sitio - new Vector3(Plaza.x, 0, Plaza.y) * K; grupo = arboleda;

            // La zarza que ataca: sale de la puerta, sube por el tronco y sigue las raíces hacia fuera
            Mesh mata = Marana("MaranaIntro", 9, 1.15f, .95f, 3);
            hilos.Sort((a, b) => (a - sitio).sqrMagnitude.CompareTo((b - sitio).sqrMagnitude));
            var lista = new List<Transform>();
            Transform Mata(Vector3 p, Quaternion giro, float tam) { Transform t = Vacio("Zarza que brota", p).transform; t.rotation = giro; Bosque.Objeto("Tallos", t, mata, mColor).transform.localScale = Vector3.one * tam; lista.Add(t); return t; }
            Mata(sitio + Vector3.up * .2f, Quaternion.identity, 1.1f);
            for (int i = 0; i < 9; i++) { float a = i * .698f + .2f; Mata(sitio + new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a)) * 2, Quaternion.Euler(0, 90 - a * Mathf.Rad2Deg, 0), .9f + .3f * Hs(i, 8)); }
            for (int i = 0; i < 12; i++)
            {
                float h = .6f + i * .72f, a = (270 + 44 * Mathf.Sin(i * 2.1f)) * Mathf.Deg2Rad; var d = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a));
                Mata(new Vector3(0, h, ZArbol) + d * (Radio(a, h) + .1f), Quaternion.LookRotation(Vector3.up, d), 1 + .4f * Hs(i, 9));
            }
            intro.avisos = new Transform[5]; int na = 0;
            foreach (var (x, z, k) in new[] { (-2.6f, 45.5f, .38f), (2.5f, 55, .5f), (-2.4f, 60.5f, .6f), (2.8f, 65, .75f), (-2.9f, 68.5f, .9f) }) { intro.avisos[na++] = Mata(new Vector3(x, 0, z), Quaternion.Euler(0, x * 60, 0), k); lista.RemoveAt(lista.Count - 1); }
            foreach (Vector3 p in hilos)
            {
                if (Mathf.Abs(p.x) > 7.5f) continue;
                Transform t = Vacio("Zarza que brota", new Vector3(p.x, 0, p.z)).transform; t.rotation = Quaternion.Euler(0, p.x * 90, 0);
                Bosque.Objeto("Tallos", t, mata, mColor).transform.localScale = Vector3.one * (1 + .4f * Hs(p.x, p.z));
                lista.Add(t);
            }
            intro.zarzas = lista.ToArray();
            intro.cerco = Vacio("Cerco", new Vector3(0, 0, 74)).transform;
            for (int i = 0; i < 10; i++)
            {
                float a = i * .6283f + .3f; Transform t = Vacio("Zarza del cerco", new Vector3(Mathf.Cos(a) * 2.6f, 0, 74 + Mathf.Sin(a) * 2.6f)).transform; t.SetParent(intro.cerco); t.rotation = Quaternion.Euler(0, 90 - a * Mathf.Rad2Deg, 0);
                Bosque.Objeto("Tallos", t, mata, mColor).transform.localScale = Vector3.one * (.95f + .25f * Hs(i, 3));
            }
        }
    }
}
