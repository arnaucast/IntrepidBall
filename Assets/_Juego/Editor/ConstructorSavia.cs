using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using static IntrepidBall.Editor.Malla;
using M = IntrepidBall.Editor.Bosque.M;

namespace IntrepidBall.Editor
{
    /// Monta el nivel 3, la savia. Una sola idea, tu rastro de savia: cerrado, cura; tendido de una fuente a una raíz, riega.
    /// 1 aprender; 2 los brotes que te suben; 3 el claro de la raíz, con la cueva a un lado (abajo) y el acantilado al otro (arriba);
    /// 4 el ciervo que sigue tu rastro y rompe lo que tú no puedes, y las fuentes; 5 la subida con la zarza detrás; 6 te reconoce.
    public static partial class ConstructorNivel1
    {
        [MenuItem("IntrepidBall/Reconstruir nivel 3")]
        public static void ConstruirSavia()
        {
            var escena = Empezar(3);
            Juego juego = CrearJuego("bosque3", 300, 220, new Vector3(0, .6f, -1));
            juego.alturaMuerte = -7; juego.despiertaHasta = 90; juego.segundosVuelta = 3.6f;
            Grupo("Suelo que se pisa");
            SueloDeTerrazas(-36, 23, -8, 176); Topes(760, "ChoqueBordesSavia");
            Muro(0, 30.5f, 9, 0, 2.4f); Muro(0, 84.5f, 9, 2.4f, 5); Muro(0, 118, 9, 5, 7.6f); Muro(0, 130, 9, 7.6f, 10.2f); Muro(0, 142, 9, 10.2f, 12.8f);
            Muro(13, 58.5f, 9, 5, 7.6f); Muro(13, 67.5f, 9, 7.6f, 10.2f); Muro(7.5f, 54, 6, 2.4f, 5, 90);
            Muro(-8.5f, 57, 6.5f, -1.6f, 2.4f, 90 + 180); Muro(-24.5f, 8, 7, -1.6f, 1, 90);
            CrearSavia(juego, 4);

            AprenderSavia(); Transform[] ramal = ClaroDeLaRaiz(out EtapaSavia raiz);
            EtapaSavia cueva = Cueva(juego, ramal[0]), alto = Acantilado(ramal[1]);
            raiz.llaves = new[] { cueva, alto };
            LaCaza(); LaZarzaSube(); TeReconoce();
            Grupo("7 Meta");
            Sitio(Lugar.Santuario, new Vector3(0, 14, 166), new Vector3(14, 9, 14));
            MetaMosaico(juego, 167, true);

            Bosque.Plantar(); RocasDeCueva();
            Terminar(escena, EscenaSavia, juego);
            Ambiente a = juego.ambiente; a.enabled = false;
            // Atardece según subes; arriba del todo queda la última luz.
            a.sol = Por(Lin("FFC070"), 1.3f); a.cielo = Por(Lin("B09AA8"), .5f); a.suelo = Por(Lin("4A4A36"), .5f);
            a.niebla = Lin("5A5A6A"); a.borde = Lin("1C1A26"); a.alturaNiebla = -1.3f; a.densidadNiebla = .14f; a.abismo = 0; a.sigue = true;
            Ambiente.Tramo L(float z, string sol, float ks, string cielo, float kc, string niebla) => new Ambiente.Tramo { z = z, sol = Por(Lin(sol), ks), cielo = Por(Lin(cielo), kc), suelo = Por(Lin("4A4A36"), .5f), niebla = Lin(niebla), borde = Lin("1C1A26") };
            a.tramos = new[] { L(20, "FFD9A0", 1.25f, "A8B4B8", .5f, "6E8088"), L(60, "FFC070", 1.3f, "B09AA8", .5f, "5A5A6A"), L(100, "FF9E60", 1.25f, "9A86A8", .52f, "5C4860"), L(140, "FF8A5C", 1.15f, "8C7CB0", .6f, "4A3C60"), L(166, "FFB070", 1.3f, "A08CC0", .65f, "5A4870") };
            a.enabled = true; a.Aplicar();
            UnityEditor.SceneManagement.EditorSceneManager.SaveScene(escena, EscenaSavia);
        }

        /// Frase que solo sale si llevas un rato dentro de la zona sin resolverla.
        static void Ayuda(float x0, float x1, float z0, float z1, float y, string texto, float espera, Reseco resuelto = null)
        {
            Zona c = Zona(TipoZona.Cartel, new Vector3((x0 + x1) / 2, y + 2, (z0 + z1) / 2), new Vector3(x1 - x0, 5, z1 - z0));
            c.espera = espera; c.texto = texto; c.resuelto = resuelto;
        }

        // ---------- 1 y 2. Un círculo cura; alrededor de un brote, además te sube ----------

        static void AprenderSavia()
        {
            Grupo("1 El primer círculo");
            LuzEn(-1.2f, 8); LuzEn(1.2f, 10);
            Reseco flor = FlorSeca(0, 16);
            Ayuda(-5, 5, 9, 21, 0, "Rodea la flor hasta cerrar el círculo", 6, flor);
            Etapa(false, Barrera(0, 21), flor);
            LuzEn(-3, 16); LuzEn(3, 16); ControlEn(0, 23);

            Grupo("2 El primer brote");
            CrearBrote(0, 27.4f, 2.5f, 3.5f);
            Ayuda(-5, 5, 23, 30, 0, "Rodea el brote y súbete encima", 7); Luz(0, 27.4f, 2.6f);
            ControlEn(0, 32);

            Grupo("3 Bichos enzarzados");
            Reseco bicho = Enzarzado(1.1f, false, -2.4f, 37.4f, 2.4f, 37.4f);
            Ayuda(-5, 5, 33, 40.4f, 2.4f, "Cuando comen savia se paran: rodéalos", 7, bicho);
            // La segunda idea: el rastro también lleva savia de un sitio a otro.
            Reseco r = Raiz(2.2f, 47); Une(-3.2f, 41.2f, r); Espinar(-.4f, 44, .95f);
            Ayuda(-5, 5, 40.5f, 49, 2.4f, "Lleva la savia de la fuente a la raíz, sin que se corte", 7, r);
            Etapa(false, Barrera(0, 49), bicho, r);
            LuzEn(-3.6f, 41); LuzEn(3.8f, 43); LuzEn(0, 46.5f); ControlEn(0, 51.4f);
        }

        // ---------- 3. El claro de la raíz: dos ramales secos, uno baja a la cueva y otro trepa ----------

        static Transform[] ClaroDeLaRaiz(out EtapaSavia raiz)
        {
            Grupo("4 El claro de la raíz"); const float Alto = 2.4f;
            var m = new Malla(); Color palo = Lin("8A6A4A");
            // Raíz seca: un nudo en el centro y dos brazos que apuntan a donde hay que ir. No estorba: es baja y se rueda por encima.
            m.Esfera(new Vector3(0, -.15f, 0), new Vector3(1.5f, .4f, 1.5f), palo, 16, 8, d => 1 + .12f * Mathf.Sin(d.x * 8 + d.z * 6));
            Bosque.Objeto("Raíz seca", grupo, m.Pintar((v, n, c) => Por(c, .7f + .6f * Fb(v.x * 3 + 9, v.z * 3 + 9))).Guardar("RaizSeca"), mColor, new Vector3(0, Alto, 59.6f));
            Transform Brazo(string nombre, params float[] p)
            {
                List<Vector2> l = Trazado1.Curva(p); var seca = new Malla(); var ps = new List<Vector3>(); foreach (Vector2 v in l) ps.Add(new Vector3(v.x, Alto - .06f, v.y));
                seca.Tubo(ps, .26f, .16f, 7, palo, false, .3f); Bosque.Objeto("Raíz " + nombre, grupo, seca.Guardar("RaizSeca" + nombre), mColor);
                Transform antes = grupo; Transform luz = Vacio("Savia " + nombre, Vector3.zero).transform; grupo = luz;
                Veta(Alto + .12f, p); foreach (Veta v in luz.GetComponentsInChildren<Veta>()) { v.GetComponent<Renderer>().sharedMaterial = mVetaOro; Object.DestroyImmediate(v); }
                grupo = antes; return luz;
            }
            Transform a = Brazo("izquierda", -7.4f, 57, -4.6f, 57.6f, -2.4f, 59.4f, 0, 59.6f), b = Brazo("derecha", 6.6f, 54, 4, 55.6f, 2.2f, 58.6f, 0, 59.6f);
            LuzEn(-4, 54.5f); LuzEn(3, 60);
            raiz = Etapa(false, Barrera(0, 64.5f)); raiz.transform.position = new Vector3(0, Alto, 59.6f);
            GameObject g = Bosque.Objeto("La raíz despierta", grupo, cuadro, mBrillo, new Vector3(0, Alto + .5f, 59.6f)); g.transform.localScale = Vector3.one * 9; raiz.enciende = new[] { g };
            Ayuda(-4, 4, 54, 64, Alto, "Despierta los dos ramales de la raíz", 9);
            return new[] { a, b };
        }

        // ---------- La cueva: las luciérnagas duran unos segundos y los faroles se curan con un círculo ----------

        static EtapaSavia Cueva(Juego juego, Transform ramal)
        {
            Grupo("5 La cueva"); const float S = -1.6f;
            Sitio(Lugar.Cueva, new Vector3(-23, 0, 46), new Vector3(28.6f, 7, 44)); Sitio(Lugar.Cueva, new Vector3(-22, 0, 14), new Vector3(27, 7, 40));
            var luz = Vacio("Luz de la cueva", Vector3.zero).AddComponent<LuzCueva>();
            luz.sitios = new[] { new Bounds(new Vector3(-24, 0, 46), new Vector3(30.6f, 6, 42)), new Bounds(new Vector3(-22, 0, 11), new Vector3(27, 9, 34)) };
            var ls = new Transform[8]; for (int i = 0; i < 8; i++) ls[i] = Bosque.Objeto("Luciérnaga", luz.transform, cuadro, mBrillo).transform; luz.luces = ls;
            var enjambres = new List<Transform>();
            void Enjambre(float x, float z)
            {
                Transform t = Vacio("Enjambre", new Vector3(x, Y(x, z) + .7f, z)).transform; enjambres.Add(t);
                for (int i = 0; i < 9; i++) Bosque.Objeto("Luciérnaga", t, cuadro, mBrillo, new Vector3(Hs(i, 1) - .5f, Hs(i, 2) * .8f, Hs(i, 3) - .5f) * 1.7f).transform.localScale = Vector3.one * (.35f + .4f * Hs(i, 4));
                Bosque.Objeto("Resplandor", t, cuadro, mBrillo).transform.localScale = Vector3.one * 4;
            }
            // Entrada: se cae rodando. El brote de vuelta está ahí mismo, seco: nadie se queda encerrado.
            CrearBrote(-11.2f, 57.2f, 4.2f, 3.5f); ControlEn(-14.6f, 58, 1.4f, 5);
            Enjambre(-15.6f, 58);
            Ayuda(-30.5f, -13.6f, 53.5f, 61, S, "Las luciérnagas se apagan. Los faroles las despiertan", 12);
            // Sala 1: piedras sobre el vacío. Hay que ir viendo la siguiente.
            foreach (var (x, z) in new[] { (-19.4f, 57), (-21.5f, 59.4f), (-23.5f, 57.3f) }) Piedra(x, S, z, 1.05f, 1.2f);
            LuzEn(-21.5f, 59.4f);
            Reseco f1 = Farol(-28.2f, 56); ControlEn(-26.4f, 55.6f, 2.4f, 2.4f);
            // Sala 2: el farol está en una columna y el anillo se hunde a tu paso. Hay que decidirse y no parar.
            Piedra(-29.5f, S, 47.5f, 1.15f, 2); Reseco f2 = Farol(-29.5f, 47.5f);
            for (int i = 0; i < 9; i++) { float a = i * .698f + Mathf.PI / 2; LosetaEn(-29.5f + Mathf.Cos(a) * 2.75f, 47.5f + Mathf.Sin(a) * 2.75f, 1, S, 1.1f); }
            Etapa(false, Barrera(-29.4f, 41.4f, 4.8f), f2); ControlEn(-29.3f, 42.6f, 3, 1);
            // Sala 3: a oscuras, y el rastro es a la vez la luz y el cauce.
            ControlEn(-29, 39.4f, 3, 1);
            Reseco beber = Raiz(-23, 35.8f); Une(-29.8f, 33.4f, beber); Espinar(-27.2f, 34, .9f); Espinar(-25.6f, 37, .9f);
            Etapa(false, Barrera(-20.8f, 35.7f, 4.8f, 90), beber); LuzEn(-25.4f, 33.6f);
            // Sala 4: los tres a la vez, con una zarza en medio del paso y un bicho rondando.
            ControlEn(-19.8f, 36, 1.2f, 3); Enjambre(-19.6f, 34.6f);
            Reseco g1 = Farol(-18, 38), g2 = Farol(-15.7f, 38), g3 = Farol(-16.8f, 36);
            Espinar(-13.7f, 34.6f, .8f); Espinar(-19.8f, 40.2f, .8f);
            EtapaSavia fin = Etapa(true, Barrera(-14.4f, 46, 4.8f, 14), g1, g2, g3); fin.enciende = new[] { ramal.gameObject };
            LuzEn(-14, 48);

            RutaGemaSavia(Enjambre, out Reseco fg);
            luz.enjambres = enjambres.ToArray(); luz.faroles = new[] { f1, f2, g1, g2, g3, fg };
            return fin;
        }

        /// La gema: por debajo de la cueva, larga y sin faroles hasta la mitad. Losetas en zigzag, un brote y cuatro flores con un bicho en un solo círculo.
        static void RutaGemaSavia(System.Action<float, float> enjambre, out Reseco farol)
        {
            const float S = -1.6f; Transform fuera = grupo;
            for (int i = 0; i < 9; i++) Bosque.Frondosa(new Vector3(-28.6f + (i % 3 - 1) * 1.2f, S + .7f, 30.6f - i / 3 * 1.2f), .95f, false, "gema");
            foreach (var (x, z, k) in new[] { (-30.6f, 33.2f, .14f), (-29.9f, 32.4f, .18f), (-27.2f, 32.2f, .2f) }) SetaDeLuz(x, S, z, k, true);
            Revelar(new Vector3(-28.6f, S + 1, 31), new Vector3(3.6f, 3, 1.6f), "5b Ruta de la gema (oculta)", tapaGema);
            enjambre(-29, 27.4f); ControlEn(-29, 27, 3, 1);
            // Zigzag de losetas: se hunden, y la luz también se acaba.
            foreach (var (x, z) in new[] { (-29.8f, 24.2f), (-31, 21.8f), (-28.9f, 20.1f), (-26.8f, 18.4f), (-28.6f, 16.3f), (-30.7f, 15) }) LosetaEn(x, z, 1, S, 2.2f);
            ControlEn(-29, 11.8f, 5, 1);
            farol = Farol(-30, 9.4f); CrearBrote(-26.6f, 7.8f, 2.7f, 2.2f);
            // Arriba: todo en un círculo, y el rastro da casi justo.
            ControlEn(-23.2f, 7.8f, 1.2f, 3);
            Reseco a = FlorSeca(-21.2f, 8.8f), b = FlorSeca(-17.6f, 8.8f), c = FlorSeca(-21.2f, 6.6f), d = FlorSeca(-17.6f, 6.6f);
            Enzarzado(1.2f, true, -22.6f, 11, -17, 11);
            Etapa(true, Barrera(-15, 7.6f, 3.6f, 90), a, b, c, d);
            Coger(TipoColeccionable.Gema, -13.2f, 1.9f, 7.6f, mGema, .6f);
            Regreso(-11.8f, 1, 7.6f, new Vector3(-18.5f, S + .7f, 35.2f));
            grupo = fuera;
        }

        /// Paredes de la cueva: rocas a los lados y setas que apenas alumbran.
        static void RocasDeCueva()
        {
            for (int i = 0; i < 2600; i++)
            {
                float x = Mathf.Lerp(-35.5f, -8.8f, Hs(i, 1)), z = Mathf.Lerp(0, 65, Hs(i, 2)), d = Trazado1.Sd(x, z), k = .35f + .75f * Hs(i, 3);
                if (d < k * .75f || d > 2.6f) continue;
                Bosque.Poner(M.Roca, new Vector3(x, Trazado1.Alt(x, z) + k * .2f, z), new Vector3(Hs(i, 4) * 30, Hs(i, 5) * 360, Hs(i, 6) * 30), new Vector3(1.1f, 1 + .8f * Hs(i, 7), 1.1f) * k, Por(Lin("8494A8"), .6f + .5f * Hs(i, 8)));
            }
            Grupo("Setas de la cueva"); int n = 0;
            for (int i = 0; i < 900 && n < 46; i++)
            {
                float x = Mathf.Lerp(-34, -9, Hs(i, 11)), z = Mathf.Lerp(3, 63, Hs(i, 12)), d = Trazado1.Sd(x, z);
                if (d < -.25f || d > .15f || Trazado1.Pozo(x, z, out _) < .4f) continue;
                n++; SetaDeLuz(x, Trazado1.Alt(x, z), z, .12f + .1f * Hs(i, 13));
            }
        }

        // ---------- El acantilado: de brote en brote. Arriba, lo que pintas gotea ----------

        static EtapaSavia Acantilado(Transform ramal)
        {
            Grupo("6 El acantilado");
            CrearBrote(4.7f, 54, 2.7f, 2.6f); ControlEn(9.4f, 54, 1.2f, 6);
            Une(9.8f, 51.4f, CrearBrote(13, 55.6f, 2.7f, 2.2f).semilla); Espinar(12, 52.8f, .7f); Espinar(16, 53, .8f); LuzEn(13, 51);
            ControlEn(13, 59.6f);
            CrearBrote(13, 64.9f, 2.7f, 2.2f); Espinar(15.6f, 65.4f, .7f);
            LuzEn(10, 63); LuzEn(16, 64.6f); ControlEn(13, 68.8f);
            // La bola secreta, detrás de las hojas de la derecha.
            Transform fuera = grupo;
            for (int i = 0; i < 8; i++) Bosque.Frondosa(new Vector3(18.2f + i % 4 * .95f, 8.8f, 61.4f + i / 4 * 1.3f), 1.05f, false, "tunel");
            foreach (var (z, k) in new[] { (60.6f, .16f), (63.4f, .2f) }) SetaDeLuz(16.9f, 7.6f, z, k);
            Revelar(new Vector3(17.6f, 8.6f, 62), new Vector3(1.2f, 3, 3), "6b Repisa escondida", tapaTunel);
            Coger(TipoColeccionable.SkinSecreta, 20.8f, 8.3f, 62, mSkin, .5f); grupo = fuera;

            // El pozo: tres flores en el fondo. Se rodean desde el borde, con un bicho dando la vuelta en contra.
            const float Fondo = 6.6f; const float X = 13, Z = 75.2f;
            
            Piso(X - 2.5f, X + 2.5f, Z - 2.5f, Z + 2.5f, Fondo - .3f);
            Reseco a = FlorSeca(X - .8f, Z - .5f, Fondo), b = FlorSeca(X + .8f, Z - .5f, Fondo), c = FlorSeca(X, Z + .9f, Fondo);
            Ayuda(X - 6, X + 6, 69, 81, 10.2f, "Lo que rodeas arriba, revive abajo", 9, a);
            var ronda = new float[16]; for (int i = 0; i < 8; i++) { ronda[i * 2] = X + Mathf.Cos(i * Mathf.PI / 4) * 4.1f; ronda[i * 2 + 1] = Z + Mathf.Sin(i * Mathf.PI / 4) * 4.1f; }
            Enzarzado(1.2f, false, ronda).pausa = 0;
            Bosque.Brillar(new Vector3(X, Fondo + .6f, Z), 5, "FFC060", .5f);
            Zona foso = Zona(TipoZona.Foso, new Vector3(X, 7.7f, Z), new Vector3(3.4f, 1.4f, 3.4f));
            EtapaSavia e = Etapa(true, null, a, b, c);
            fuera = grupo; grupo = Vacio("Vuelta al claro", Vector3.zero).transform; GameObject vuelta = grupo.gameObject;
            Regreso(X, Fondo + .3f, Z, new Vector3(3, 3.1f, 57)); grupo = fuera;
            e.enciende = new[] { vuelta, ramal.gameObject }; e.apaga = new[] { foso.gameObject };
            LuzEn(9.4f, 78); LuzEn(16.6f, 78);
            return e;
        }

        // ---------- 4. La caza: tu rastro te delata, y también lo lleva a donde tú quieres ----------

        static void LaCaza()
        {
            Grupo("7 La caza");
            ControlEn(0, 66.6f);
            Ayuda(-5, 5, 68, 79, 2.4f, "Que embista contra los troncos: apártate a tiempo", 12);
            CiervoCaza c = Caza(0, 76.5f, 180, 2, new Rect(-4.3f, 68, 8.6f, 10.4f), 69.5f);
            c.estorbos.Add(Tope(Barricada(79.6f, 7), 4, .7f, true)); c.huida = new[] { new Vector3(1, 2.4f, 83), new Vector3(6, 3.4f, 83.4f), new Vector3(12, 1, 86) };
            LuzEn(-3.6f, 72); LuzEn(3.6f, 74); ControlEn(0, 81); CrearBrote(0, 82.1f, 2.7f, 3);

            // Con un ciervo basta: ya se ha ido. Ahora, una fuente para dos raíces.
            ControlEn(0, 86.4f);
            Reseco a = Raiz(-3.4f, 97.4f), b = Raiz(3.4f, 97.4f); Une(0, 88.8f, a); Une(0, 88.8f, b);
            Espinar(0, 92.4f, 1); Espinar(-.2f, 94.8f, .9f); Espinar(.2f, 97.2f, 1); Espinar(-4.6f, 93, .8f); Espinar(4.6f, 94.4f, .8f);
            Etapa(false, Barrera(0, 100.4f), a, b); LuzEn(-2.6f, 94); LuzEn(2.6f, 92.6f);

            // Regar el brote desde lejos, con un bicho que se come el cauce. Se le puede curar o pasar deprisa.
            ControlEn(0, 102.6f);
            Une(0, 104.4f, CrearBrote(0, 115.4f, 2.7f, 2.6f).semilla); Enzarzado(1.2f, false, -3, 108.6f, 3, 108.6f);
            Espinar(-2.2f, 112, .8f); Espinar(2.6f, 111.4f, .8f); LuzEn(-3.8f, 107); LuzEn(3.8f, 107);
        }

        // ---------- 5. La zarza sube detrás ----------

        static void LaZarzaSube()
        {
            Grupo("8 La subida");
            ControlEn(0, 119.4f);
            GameObject g = Vacio("Marea de zarza", new Vector3(0, 5, 112)); var z = g.AddComponent<MareaZarza>();
            z.despierta = 119; z.acaba = 143; z.velocidad = 1; z.alturas = new[] { new Vector2(0, 5), new Vector2(117, 7.6f), new Vector2(129, 10.2f), new Vector2(141, 12.8f) };
            Mesh mata = Marana("MaranaMarea", 12, 1.3f, 1.2f, 8);
            for (int i = 0; i < 18; i++) { Transform t = new GameObject("Mata").transform; t.SetParent(g.transform, false); t.localPosition = new Vector3((i % 9 - 4) * 1.1f, 0, i / 9 * -1.3f + .3f * (i % 2)); Bosque.Objeto("Tallos", t, mata, mColor).transform.localRotation = Quaternion.Euler(0, i * 67, 0); }
            Espinar(-2.2f, 122.4f, .8f); Espinar(2.4f, 124.2f, .8f); LuzEn(0, 123.4f); Une(0, 120.8f, CrearBrote(0, 127.3f, 2.7f, 2.4f).semilla);
            ControlEn(0, 131.4f);
            Reseco r = Raiz(2.6f, 135.4f); Une(-2.6f, 132.6f, r); Espinar(.2f, 134, .8f); Etapa(false, Barrera(0, 137), r); LuzEn(-3, 136); LuzEn(0, 132); CrearBrote(-.6f, 139.3f, 2.7f, 2.4f);
        }

        // ---------- 6. Lo rodeas y, por un segundo, te reconoce ----------

        static void TeReconoce()
        {
            Grupo("9 Te reconoce");
            ControlEn(0, 144);
            Ayuda(-5, 5, 145.6f, 158, 12.8f, "Engánchalo en un tronco y rodéalo", 13);
            CiervoCaza c = Caza(0, 156, 180, 2, new Rect(-4.6f, 145.6f, 9.2f, 11.6f), 146.4f); c.velocidad = 4.8f; c.segundosAviso = .7f; c.segundosEnganchado = 3.4f;
            c.estorbos.Add(Tope(TroncoDuro(-2.6f, 149), .85f, .85f, false)); c.estorbos.Add(Tope(TroncoDuro(2.6f, 153), .85f, .85f, false));
            c.abre = Barrera(0, 159.4f); c.huida = new[] { new Vector3(3, 12.8f, 159), new Vector3(7, 13.6f, 162), new Vector3(13, 12, 166) };
            LuzEn(-4.4f, 154); LuzEn(4.4f, 149);
        }
    }
}
