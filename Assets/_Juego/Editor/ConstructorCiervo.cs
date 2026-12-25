using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using static IntrepidBall.Editor.Malla;
using M = IntrepidBall.Editor.Bosque.M;

namespace IntrepidBall.Editor
{
    /// Monta el nivel 4, el claro del ciervo guardián. Lo que pasa en el combate está en Jefe.cs.
    public static partial class ConstructorNivel1
    {
        [MenuItem("IntrepidBall/Reconstruir nivel 4 (el ciervo)")]
        public static void ConstruirJefe()
        {
            var escena = Empezar(4); const float Z = 16;
            Juego juego = CrearJuego("bosque4", 210, 150, new Vector3(0, .6f, -10));
            juego.despiertaHasta = 14; juego.segundosVuelta = 1.6f;
            Grupo("Suelo que se pisa"); SueloDeTerrazas(-9, 9, -16, 30); Topes(190, "ChoqueBordesJefe");
            CrearSavia(juego, -5);

            Grupo("El guardián");
            // Se ve el claro entero: aquí la cámara no te sigue.
            Zona(TipoZona.Sala, new Vector3(0, 3, Z), new Vector3(14.6f, 12, 23.6f)); Sitio(Lugar.Zarzal, new Vector3(0, 3, Z), new Vector3(16, 12, 24));
            Control(0, 0, 5.4f);
            var j = Vacio("Jefe", new Vector3(0, 0, Z)).AddComponent<Jefe>(); juego.jefe = j;
            CiervoCaza c = Caza(0, Z + 3, 180, 3, new Rect(-5.4f, 6.8f, 10.8f, 18.4f), 7.6f); j.caza = c;
            c.velocidad = 4.4f; c.vista = 9; c.segundosAviso = .85f; c.segundosEnganchado = 3.4f;
            var tr = new List<Transform>(); foreach (var (x, z) in new[] { (-3.2f, 12f), (3.4f, 15.6f), (-2.4f, 20.6f) }) { Transform t = TroncoDuro(x, z); tr.Add(t); c.estorbos.Add(Tope(t, .85f, .85f, false)); }
            j.troncos = tr.ToArray(); j.guia = c.guia; c.guia = null;
            j.senales = tr.ConvertAll(t => { Transform s = Bosque.Objeto("Señal del tronco", grupo, cuadro, mBrillo, t.position + Vector3.up * .12f).transform; s.gameObject.SetActive(false); return s; }).ToArray();

            // Fase 2: la flor de la esfera, la misma del nivel 1, y su coraza de cristal.
            j.flor = Vacio("Flor de la luz", new Vector3(3.2f, 0, 9.6f)).AddComponent<Reseco>(); j.flor.tipo = TipoReseco.Brote;
            FlorDeLuz(j.flor.transform, out j.flor.seco, out j.flor.vivo, out j.luzFlor);
            var m = new Malla();
            for (int i = 0; i < 12; i++) { float a = i * 2.4f, z = .8f - i * .15f; int k = m.v.Count; m.Prisma(new[] { new Vector2(-.13f, -.13f), new Vector2(.13f, -.13f), new Vector2(.13f, .13f), new Vector2(-.13f, .13f) }, 0, .55f + .3f * Hs(i, 2), .12f, Lin("C9F4FF"), Lin("4FA8C8")); m.Mover(new Vector3(Mathf.Sin(a) * .3f, 1.55f, z), Quaternion.Euler(Mathf.Cos(a) * 24, a * 50, -Mathf.Sin(a) * 50), Vector3.one, k); }
            j.coraza = new GameObject("Coraza de cristal"); j.coraza.transform.SetParent(c.ciervo.cuerpo, false); Bosque.Objeto("Cristales", j.coraza.transform, m.Guardar("CorazaCristal"), mAzul); Bosque.Objeto("Brillo", j.coraza.transform, cuadro, mAzulBrillo, Vector3.up * 1.9f).transform.localScale = Vector3.one * 3.4f;
            m = new Malla(); for (int i = 0; i < 40; i++) { float a = i * Mathf.PI / 20; var p = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a)); Bosque.Pua(m, p, (Vector3.up + p * .3f).normalized, .5f, .05f, Lin("F0E0B8")); }
            // Los erizos corruptos: el doble de grandes, morados, con ojos de brasa y la misma zarza que el ciervo.
            Mesh Corrupta(Mesh de, string nombre)
            {
                var q = new Malla(); Vector3[] v = de.vertices, no = de.normals; Color[] co = de.colors; Vector2[] uv = de.uv; int[] t = de.triangles;
                for (int i = 0; i < v.Length; i++) { Color c0 = co[i]; float l = c0.grayscale; q.V(v[i], no[i], Color.Lerp(c0, Por(Lin("7A2A78"), .35f + 1.5f * l), .82f), uv.Length > i ? uv[i] : Vector2.zero); }
                for (int i = 0; i < t.Length; i++) q.t.Add(t[i]);
                return q.Guardar(nombre);
            }
            Mesh malo = Corrupta(mErizo, "ErizoCorrupto"), maloBola = Corrupta(mErizoBola, "ErizoCorruptoBola"), maloHerido = Corrupta(mErizoHerido, "ErizoCorruptoHerido"), maloBolaHerido = Corrupta(mErizoBolaHerido, "ErizoCorruptoBolaHerido"); var ma = new List<Enemigo>(); var sa = new List<Transform>(); const float Tam = 1.9f;
            foreach (var (x, z) in new[] { (0f, 21f), (-3.4f, 16.4f), (3.6f, 20.6f) })
            {
                Enemigo e = CrearEnemigo(TipoEnemigo.Espino, new Vector3(x, .6f, z), .58f, malo); e.name = "Erizo corrupto"; e.zonaMin = new Vector2(-4.8f, 8.4f); e.zonaMax = new Vector2(4.8f, 22.4f);
                e.velocidad = 1.5f; e.distanciaAviso = 30; e.vida = 3; e.herido = maloHerido; e.heridoRodando = maloBolaHerido; e.segundosAviso = .8f; e.segundosMareo = 2.2f; e.velocidadEmbestida = 7;
                e.rodando = Bosque.Objeto("Enroscado", e.transform, maloBola, mColor).transform;
                // La zarza va pegada a lo que gira: una sobre el lomo y dos medias que envuelven la bola.
                Mesh zarza = Marana("MaranaCorrupto", 7, .7f, .75f, 5, "8E2E7E");
                Bosque.Objeto("Zarza", e.visual, zarza, mColor, Vector3.up * .1f);
                foreach (int l in new[] { 0, 180 }) { Transform z2 = Bosque.Objeto("Zarza", e.rodando, zarza, mColor).transform; z2.localRotation = Quaternion.Euler(l, l * .5f, 0); z2.localScale = new Vector3(.85f, .95f, .85f); }
                Bosque.Objeto("Brasa", e.transform, cuadro, mNaranjaBrillo, Vector3.down * .5f).transform.localScale = Vector3.one * 3;
                foreach (int l in new[] { -1, 1 }) { GameObject ojo = Forma(PrimitiveType.Sphere, "Ojo", Vector3.zero, Vector3.one * .13f, mRojo); ojo.transform.SetParent(e.visual, false); ojo.transform.localPosition = new Vector3(l * .16f, .52f, .5f); }
                Mancha(e.transform, 1.9f, 1.9f, -.55f); e.transform.localScale = Vector3.one * Tam; e.transform.position = new Vector3(x, .6f * Tam, z); e.gameObject.SetActive(false); ma.Add(e);
                Transform s = Vacio("Erizo curado", new Vector3(x, 0, z)).transform; Bosque.Objeto("Visual", s, mErizo, mColor); Bosque.Objeto("Alivio", s, cuadro, mVerdeBrillo, Vector3.up * .3f).transform.localScale = Vector3.one * 3; s.gameObject.SetActive(false); sa.Add(s);
            }
            j.corruptos = ma.ToArray(); j.sanos = sa.ToArray();
            GameObject o = Vacio("Onda de púas", new Vector3(0, 0, Z)); Bosque.Objeto("Púas", o.transform, m.Guardar("OndaPuas"), mColor); j.onda = o.AddComponent<Onda>();
            m = new Malla(); for (int i = 0; i < 48; i++) { float a = i * Mathf.PI / 24, b = a + Mathf.PI / 24; Vector3 A = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a)), B0 = new Vector3(Mathf.Cos(b), 0, Mathf.Sin(b)); int k = m.V(A * .93f, Vector3.up, Color.white, new Vector2(.001f, .5f)); m.V(A * 1.07f, Vector3.up, Color.white, new Vector2(1, .5f)); m.V(B0 * 1.07f, Vector3.up, Color.white, new Vector2(1, .5f)); m.V(B0 * .93f, Vector3.up, Color.white, new Vector2(.001f, .5f)); m.Tri(k, k + 1, k + 2, Vector3.up); m.Tri(k, k + 2, k + 3, Vector3.up); }
            Bosque.Objeto("Luz", o.transform, m.Guardar("OndaLuz"), mNaranjaBrillo);

            // Fase 3: tocones que asoman, zarza por todo el suelo y un brazo que gira.
            // El 0 es donde brota la planta; en tres de los otros hay raíces que regar.
            var sitios = new[] { (0f, -7.4f), (-5f, -3.4f), (5f, -3.4f), (-5f, 3.4f), (5f, 3.4f), (0f, 7.4f) }; var tc = new List<Transform>(); var rs = new List<Reseco>(); var vs = new List<GameObject>();
            for (int i = 0; i < 6; i++)
            {
                (float x, float z) = sitios[i]; GameObject t = Tocon(x, 0, Z + z, 1.4f, false); var rb = t.AddComponent<Rigidbody>(); rb.isKinematic = true; tc.Add(t.transform);
                if (i != 1 && i != 4 && i != 5) continue;
                Reseco r = Raiz(x, Z + z); r.name = "Raíz que lo sujeta"; r.transform.SetParent(t.transform, true); r.transform.localPosition = Vector3.up * .05f; r.transform.localScale = Vector3.one * .8f; rs.Add(r);
                Bosque.Objeto("Llama", r.seco.transform, cuadro, mNaranjaBrillo, Vector3.up * .4f).transform.localScale = Vector3.one * 4;
                Transform antes = grupo; Transform v = Vacio("Savia hasta el ciervo", Vector3.zero).transform; grupo = v; Veta(1, x, Z + z, x * .7f + z * .12f, Z + z * .7f - x * .12f, x * .35f, Z + z * .35f, 0, Z);
                foreach (Veta q in v.GetComponentsInChildren<Veta>()) { q.GetComponent<Renderer>().sharedMaterial = mVetaOro; Object.DestroyImmediate(q); }
                grupo = antes; vs.Add(v.gameObject);
            }
            j.tocones = tc.ToArray(); j.raices = rs.ToArray(); j.venas = vs.ToArray();
            // La planta que te regala el ciervo: la misma hoja que en las copas.
            m = new Malla(); m.Tubo(new[] { Vector3.zero, new Vector3(.12f, .4f, 0), new Vector3(0, .85f, .05f) }, .12f, .05f, 7, Lin("5F8A38"), false, .1f);
            for (int i = 0; i < 6; i++) { int k = m.v.Count; m.Cara(Lin(i % 2 == 0 ? "7FB03C" : "A8E04A"), Vector3.up, Vector3.zero, new Vector3(.28f, .08f, .55f), new Vector3(0, .04f, 1.1f), new Vector3(-.28f, .08f, .55f)); m.Mover(Vector3.up * .06f, Quaternion.Euler(-10, i * 60, 0), Vector3.one, k); }
            j.planta = Bosque.Objeto("Planta de la hoja", grupo, m.Guardar("PlantaHoja"), Bosque.matTapa, new Vector3(0, 0, Z - 7.4f)).transform;
            j.hojaPlanta = Bosque.Objeto("Hoja", j.planta, MallaHoja(), mHoja, Vector3.up).transform; j.hojaPlanta.localScale = Vector3.one * .75f;
            Bosque.Objeto("Resplandor", j.planta, cuadro, mVerdeBrillo, Vector3.up * .3f).transform.localScale = Vector3.one * 5;
            j.suelo = Vacio("Zarza del suelo", new Vector3(0, 0, Z)).transform; Mesh mata = Marana("MaranaJefe", 8, 1.1f, 1.1f, 12, "B8608C");
            for (float z = -9.6f; z <= 9.7f; z += 1.6f) for (float x = -6.4f; x <= 6.5f; x += 1.6f)
                {
                    float qx = x + .5f * Hs(x, z), qz = z + .5f * Hs(z, x); if (Trazado1.Sd(qx, Z + qz) > -.2f || qx * qx + qz * qz < 2.4f) continue;
                    bool pisa = false; foreach (Transform t in tc) pisa |= new Vector2(t.position.x - qx, t.position.z - Z - qz).magnitude < 1.8f; if (pisa) continue;
                    Transform v = Bosque.Objeto("Mata", j.suelo, mata, mColor, new Vector3(qx, 0, qz)).transform; v.localRotation = Quaternion.Euler(0, 360 * Hs(x, z + 3), 0);
                }
            Zona pincha = Zona(TipoZona.Foso, new Vector3(0, .15f, Z), new Vector3(15, .5f, 22)); j.pincha = pincha.GetComponent<Collider>();
            m = new Malla(); var ps = new Vector3[14]; for (int i = 0; i < 14; i++) ps[i] = new Vector3(1.2f + i * .31f, .1f * Mathf.Sin(i * 1.4f), .16f * Mathf.Sin(i * .9f));
            m.Tubo(ps, .26f, .12f, 7, Lin("B8608C"), true, .2f); for (int i = 0; i < 26; i++) Bosque.Pua(m, ps[i / 2], new Vector3(0, Mathf.Cos(i * 2), Mathf.Sin(i * 2)), .5f, .06f, Lin("F0E0B8"));
            j.brazo = Bosque.Objeto("Brazo de zarza", grupo, m.Guardar("BrazoZarza"), mColor).transform; Bosque.Objeto("Sombra del brazo", j.brazo, cuadro, mSombra, new Vector3(3.4f, -.98f, 0)).transform.localScale = new Vector3(5.6f, 1, 1.1f);
            m = new Malla(); for (int i = 0; i < 6; i++) { float a = i * 1.047f; var q = new Vector3[7]; for (int k = 0; k < 7; k++) { float t = k / 6f; q[k] = new Vector3(Mathf.Cos(a + t * 1.6f) * (2.6f - 1.7f * t), Mathf.Sin(t * 2.6f) * 1.9f - .2f, Mathf.Sin(a + t * 1.6f) * (2.6f - 1.7f * t)); } m.Tubo(q, .3f, .1f, 7, Lin("5A2E48"), false, .2f); for (int k = 1; k < 7; k++) Bosque.Pua(m, q[k], (Vector3.up + new Vector3(q[k].x, 0, q[k].z).normalized).normalized, .45f, .06f, Lin("F0E0B8")); }
            j.raiz = Bosque.Objeto("Raíz que lo atrapa", grupo, m.Guardar("RaizJefe"), mColor, new Vector3(0, 0, Z)).transform;

            Grupo("Meta"); MetaMosaico(juego, 7.6f, false);
            Bosque.Plantar(); Terminar(escena, EscenaJefe, juego);
            Ambiente am = juego.ambiente; am.enabled = false; // noche clara, con la última luz detrás
            am.sol = Por(Lin("FFB484"), 1.1f); am.cielo = Por(Lin("8C8CC8"), .7f); am.suelo = Por(Lin("3A3A4A"), .5f); am.niebla = Lin("3C3858"); am.borde = Lin("141226"); am.enabled = true; am.Aplicar();
            UnityEditor.SceneManagement.EditorSceneManager.SaveScene(escena, EscenaJefe);
        }

        /// La flor de la que nace la esfera de luz. Es igual en el nivel 1 y en el del guardián: así se reconoce.
        static void FlorDeLuz(Transform padre, out GameObject cerrada, out GameObject abierta, out Transform luz)
        {
            GameObject F(string nombre, float cierre, float tam)
            {
                if (Nuevos.Activo) return Bosque.Objeto(nombre, padre, Nuevos.Estirar(cierre > 30 ? "flor_cerrada" : "flor_abierta", cierre > 30 ? "FlorLuzCerrada" : "FlorLuzAbierta", Vector3.one * (cierre > 30 ? 1.7f : 1.15f)), Nuevos.flor);
                var m = new Malla();
                for (int capa = 0; capa < 2; capa++) for (int i = 0; i < 7; i++)
                    {
                        int k = m.v.Count; m.Cara(Lin(capa == 0 ? "BFD8FF" : "F4F0FF"), Vector3.up, Vector3.zero, new Vector3(.38f, .06f, .6f), new Vector3(0, .16f, 1.25f), new Vector3(-.38f, .06f, .6f));
                        m.Mover(Vector3.up * (.16f + .08f * capa), Quaternion.Euler(-cierre - capa * 12, 0, 0), Vector3.one * (tam - capa * .25f), k); m.Mover(Vector3.zero, Quaternion.Euler(0, (i + capa * .5f) * 51.4f, 0), Vector3.one, k);
                    }
                m.Esfera(Vector3.up * .3f, Vector3.one * .26f, Lin("FFCF50"), 10, 6);
                return Bosque.Objeto(nombre, padre, m.Guardar("FlorLuz_" + nombre), Bosque.matTapa);
            }
            cerrada = F("Cerrada", 52, 1.15f); abierta = F("Abierta", 8, 1.35f);
            luz = Vacio("Luz de la flor", padre.position + Vector3.up * .85f).transform; luz.SetParent(padre, true);
            Forma(PrimitiveType.Sphere, "Luz", luz.position, Vector3.one * .55f, mLuz).transform.SetParent(luz);
            Bosque.Objeto("Resplandor", luz, cuadro, mBrillo).transform.localScale = Vector3.one * 5;
        }
    }
}
