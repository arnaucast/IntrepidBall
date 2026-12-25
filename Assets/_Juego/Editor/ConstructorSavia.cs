using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using static IntrepidBall.Editor.Malla;

namespace IntrepidBall.Editor
{
    /// Zona de prueba de la savia (idea del nivel 3). No sale en el mapa: se abre con ?prueba=savia en la dirección.
    public static partial class ConstructorNivel1
    {
        const string EscenaSavia = Carpeta + "/Escenas/" + Arranque.PruebaSavia + ".unity";

        [MenuItem("IntrepidBall/Reconstruir prueba de la savia")]
        public static void ConstruirSavia()
        {
            var escena = Empezar(3);
            Juego juego = CrearJuego("prueba.savia", 999, 999, new Vector3(0, .6f, -1));
            Object.DestroyImmediate(juego.GetComponent<Fantasma>().visual.gameObject);
            Object.DestroyImmediate(juego.GetComponent<Fantasma>());
            Grupo("Suelo que se pisa");
            Piso(-8, 8, -10, 96, 0); Topes(420, "ChoqueBordesSavia");

            Grupo("Savia");
            var m = new Malla(); m.Prisma(Contorno(1.7f, 1.3f, 20, 4, .16f), -.1f, .06f, .1f, Lin("F7A51C"), Lin("8A4A08"));
            Transform charco = Bosque.Objeto("Charco de savia", grupo, m.Guardar("CharcoSavia"), mColor, new Vector3(0, 0, 4)).transform;
            Bosque.Brillar(new Vector3(0, .5f, 4), 5, "FFB030", .5f);
            Savia s = juego.gameObject.AddComponent<Savia>(); juego.savia = s; s.bola = juego.bola; s.charco = charco;
            Mesh hueca = new Malla().Guardar("SaviaVacia");
            s.cinta = Bosque.Objeto("Rastro", grupo, hueca, mColor).GetComponent<MeshFilter>();
            s.halo = Bosque.Objeto("Brillo del rastro", grupo, hueca, mVetaOro).GetComponent<MeshFilter>();
            s.relleno = Bosque.Objeto("Círculo cerrado", grupo, hueca, mVetaOro).GetComponent<MeshFilter>();

            Grupo("1 Flores quietas");
            Cartel(0, 0, 9, "Rodea la flor hasta cerrar el círculo", 9, "", 3, 0);
            Etapa(false, Barrera(30.5f), FlorSeca(0, 14.5f), FlorSeca(-2.3f, 22), FlorSeca(2.3f, 22));
            Control(0, 0, 33);

            Grupo("2 Bichos enzarzados");
            Cartel(0, 0, 35, "Encierra a los bichos. Pinchan y cortan tu rastro", 9, "", 3, 0);
            Espinar(3.7f, 46, 1);
            Etapa(false, Barrera(61.5f),
                Enzarzado(1.5f, -2.6f, 39.5f, 2.4f, 39.5f, 2.4f, 41, -2.6f, 41),
                Enzarzado(2, -2.7f, 44, .6f, 44, .6f, 48, -2.7f, 48),
                Enzarzado(2.3f, -2.6f, 53, 2.6f, 53, 2.6f, 50.6f, -2.6f, 50.6f));
            Control(0, 0, 64);

            Grupo("3 Todas a la vez");
            Cartel(0, 0, 66, "Las cuatro en un solo círculo", 9, "", 3, 0);
            Espinar(-4, 73.5f, .8f); Espinar(4, 75.5f, .8f);
            Etapa(true, null, FlorSeca(-1.4f, 73.1f), FlorSeca(1.4f, 73.1f), FlorSeca(-1.4f, 75.9f), FlorSeca(1.4f, 75.9f));

            Bosque.Plantar();
            Terminar(escena, EscenaSavia, juego);
            // Atardecer: la luz del nivel 3.
            Ambiente a = juego.ambiente; a.enabled = false;
            a.sol = Por(Lin("FFC070"), 1.3f); a.cielo = Por(Lin("B09AA8"), .5f);
            a.enabled = true; a.Aplicar();
            UnityEditor.SceneManagement.EditorSceneManager.SaveScene(escena, EscenaSavia);
        }

        static void Etapa(bool juntas, Transform cierra, params Reseco[] cosas)
        {
            var e = Vacio("Reto", cosas[0].transform.position).AddComponent<EtapaSavia>();
            e.juntas = juntas; e.cierra = cierra; e.cosas = cosas;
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

        static Reseco FlorSeca(float x, float z)
        {
            var r = Vacio("Flor seca", new Vector3(x, 0, z)).AddComponent<Reseco>();
            r.tipo = TipoReseco.Flor;
            r.seco = FlorSavia("Seca", r.transform, 14, .9f, "CDB894", "5A3A22");
            r.vivo = FlorSavia("Viva", r.transform, 8, 1, "FFE3EC", "FFC030");
            Bosque.Objeto("Resplandor", r.vivo.transform, cuadro, mBrillo, Vector3.up * .2f).transform.localScale = Vector3.one * 3.4f;
            return r;
        }

        static Reseco Enzarzado(float velocidad, params float[] p)
        {
            var ronda = new List<Vector3>();
            for (int i = 0; i < p.Length; i += 2) ronda.Add(new Vector3(p[i], 0, p[i + 1]));
            var r = Vacio("Bicho enzarzado", ronda[0]).AddComponent<Reseco>();
            r.tipo = TipoReseco.Bicho; r.radio = .7f; r.velocidad = velocidad; r.ronda = ronda.ToArray();
            r.seco = new GameObject("Enzarzado"); r.seco.transform.SetParent(r.transform, false);
            Bosque.Objeto("Cuerpo", r.seco.transform, mMariquita, mPiedraOscura).transform.localScale = Vector3.one * 1.3f;
            Bosque.Objeto("Zarza", r.seco.transform, Marana("MaranaBicho", 7, .72f, .8f, 5), mColor, Vector3.up * .15f);
            r.vivo = new GameObject("Mariquita"); r.vivo.transform.SetParent(r.transform, false);
            Bosque.Objeto("Cuerpo", r.vivo.transform, mMariquita, mColor).transform.localScale = Vector3.one * 1.3f;
            Mancha(r.transform, 1.7f, 1.7f);
            return r;
        }

        static void Espinar(float x, float z, float tam)
        {
            var r = Vacio("Zarza", new Vector3(x, 0, z)).AddComponent<Reseco>();
            r.tipo = TipoReseco.Zarza; r.radio = .85f * tam;
            Bosque.Objeto("Tallos", r.transform, Marana("MaranaSavia", 9, 1, 1, 8), mColor).transform.localScale = Vector3.one * tam;
            Bosque.Tapar(x, z, 1.6f * tam, .5f);
        }

        static Transform Barrera(float z)
        {
            GameObject g = Vacio("Zarza que cierra el paso", new Vector3(0, 0, z));
            Mesh mata = Marana("MaranaSavia", 9, 1, 1, 8);
            for (int i = 0; i < 7; i++)
            {
                Transform t = new GameObject("Mata").transform; t.SetParent(g.transform, false); t.localPosition = new Vector3(-3.6f + i * 1.2f, 0, .3f * (i % 2));
                Transform v = Bosque.Objeto("Tallos", t, mata, mColor).transform; v.localScale = Vector3.one * 1.15f; v.localRotation = Quaternion.Euler(0, i * 67, 0);
            }
            var c = g.AddComponent<BoxCollider>(); c.size = new Vector3(10, 5, 1.5f); c.center = new Vector3(0, 2, .1f);
            return g.transform;
        }
    }
}
