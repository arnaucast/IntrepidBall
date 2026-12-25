using System.Collections.Generic;
using UnityEngine;
using static IntrepidBall.Editor.Malla;

namespace IntrepidBall.Editor
{
    /// El mapa del bosque en números (0 = introducción, 1 = nivel 1, 2 = las copas, que no tiene suelo, 3 = la savia, 4 = el claro del ciervo): por dónde se puede rodar, a qué altura y por dónde va el agua.
    /// El suelo, los topes invisibles, la hierba y los árboles salen todos de aquí.
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    static class Trazado1
    {
        public class Rio
        {
            public List<Vector2> eje; public float medio, agua, fondo;
            /// Remansos redondos pegados a una orilla: x, z y radio.
            public Vector3[] pozas = new Vector3[0];
            Rect caja;
            public float Q(float x, float z, float ruido = .3f)
            {
                if (caja.width == 0)
                {
                    caja = new Rect(eje[0], Vector2.zero);
                    foreach (Vector2 p in eje) { caja.min = Vector2.Min(caja.min, p); caja.max = Vector2.Max(caja.max, p); }
                    caja.min -= Vector2.one * (medio + 3); caja.max += Vector2.one * (medio + 3);
                }
                if (!caja.Contains(new Vector2(x, z))) return 9; // lejos del río no hace falta medir
                float d = Lejos(eje, x, z) - medio;
                foreach (Vector3 poza in pozas) d = Mathf.Min(d, (new Vector2(x, z) - (Vector2)poza).magnitude - poza.z);
                return d + (Fb(x * .7f + 3, z * .7f) - .5f) * ruido;
            }
        }

        struct Tramo { public Vector2 a, b; public float r; }
        static readonly List<Tramo> tramos = new List<Tramo>();
        public static List<Vector2> Tunel, Balsa, Sima;
        public static Rio Arroyo, Cruce, Curvas;
        public static Rio[] Rios;
        /// Qué mapa se está dibujando, dónde acaba y por dónde pasa su arroyo.
        public static int Mapa { get; private set; } = 1;
        public static float Fin = 210 + B, CentroArroyo = 52;
        /// Metros que mueven todo lo que viene detrás: la guarida de los erizos y el zarzal.
        public const float A = 22, B = 70, Guarida = 130, Zarzal = 195.5f + A;
        public static readonly Vector2 Isla = new Vector2(-.2f, Zarzal + 42); // la mata que parte el camino en dos

        static Trazado1() => Elegir(1);

        public static void Elegir(int mapa)
        {
            Mapa = mapa;
            tramos.Clear();
            Tunel = Balsa = Sima = new List<Vector2>();
            Rios = new Rio[0];
            Arroyo = null;
            if (mapa == 0) Introduccion();
            if (mapa == 1) Nivel1();
            if (mapa == 2) Fin = 262;
            Terrazas.Clear(); Pozos.Clear();
            if (mapa == 3) LaSavia();
            if (mapa == 4) ElClaro();
        }

        /// Un paseo ancho y sin peligro, un arroyo y el claro del Gran Árbol.
        static void Introduccion()
        {
            Fin = 96; CentroArroyo = 40;
            Camino(2.9f, 0, -2, -.7f, 12, 1, 26, .4f, 40, -.8f, 54, 0, 66);
            Camino(4, 0, 66, 0, 75); Camino(6.1f, 0, 75, 0, 79); Camino(3.6f, 0, 82, 0, 92);
            Arroyo = new Rio { eje = Curva(34, 43, 12, 41, 0, 40, -12, 39.6f, -34, 36), medio = 1.6f, agua = -.13f, fondo = -.45f };
            Rios = new[] { Arroyo };
        }

        /// Suelo a varias alturas (niveles 3 y 4): manda el primer rectángulo que contiene el punto. x0, x1, z0, z1, altura.
        public static readonly List<float[]> Terrazas = new List<float[]>();
        /// Agujeros: centro x, z, medio ancho, medio fondo, profundidad y 1 si es redondo.
        public static readonly List<float[]> Pozos = new List<float[]>();

        public static bool ConTerrazas => Mapa >= 3;

        public static float Terraza(float x, float z)
        {
            foreach (float[] t in Terrazas) if (x >= t[0] && x < t[1] && z >= t[2] && z < t[3]) return t[4];
            return 0;
        }

        /// Negativo dentro del agujero.
        public static float Pozo(float x, float z, out float hondo)
        {
            float m = 9; hondo = 0;
            foreach (float[] p in Pozos)
            {
                float dx = Mathf.Abs(x - p[0]), dz = Mathf.Abs(z - p[1]);
                float d = p[5] > 0 ? new Vector2(dx, dz).magnitude - p[2] : Mathf.Max(dx - p[2], dz - p[3]);
                if (d < m) { m = d; hondo = p[4]; }
            }
            return m;
        }

        public static bool EnCueva(float x, float z) => Mapa == 3 && x < -8.4f && z < 67;

        /// Nivel 3: el espinazo sube de sur a norte; a la izquierda se baja a la cueva y a la derecha se trepa el acantilado.
        static void LaSavia()
        {
            Fin = 176; CentroArroyo = -99;
            void T(float x0, float x1, float z0, float z1, float y) => Terrazas.Add(new[] { x0, x1, z0, z1, y });
            T(-24.5f, -8.5f, -20, 20, 1); T(-60, -8.5f, -20, 66, -1.6f);
            T(7.5f, 60, 50, 58.5f, 5); T(7.5f, 60, 58.5f, 67.5f, 7.6f); T(7.5f, 60, 67.5f, 86, 10.2f);
            T(-60, 60, -30, 30.5f, 0); T(-60, 60, 30.5f, 84.5f, 2.4f); T(-60, 60, 84.5f, 118, 5); T(-60, 60, 118, 130, 7.6f); T(-60, 60, 130, 142, 10.2f); T(-60, 60, 142, 220, 12.8f);
            // Espinazo
            Camino(3, 0, -2, 0, 9); Camino(4.6f, 0, 14, 0, 18); Camino(3, 0, 18, 0, 24); Camino(4.4f, 0, 26, 0, 29); Camino(3.6f, 0, 29, 0, 34);
            Camino(5, 0, 37, 0, 45); Camino(2.8f, 0, 45, 0, 51); Camino(6.2f, 0, 56, 0, 58); Camino(3, 0, 60, 0, 68);
            Camino(5.4f, 0, 71, 0, 75.5f); Camino(3.4f, 0, 75.5f, 0, 88); Camino(5.4f, 0, 91, 0, 97); Camino(3.4f, 0, 97, 0, 104); Camino(5.4f, 0, 106, 0, 109.5f); Camino(3.6f, 0, 109.5f, 0, 121);
            Camino(4, 0, 121, 0, 126); Camino(3.4f, 0, 126, 0, 133); Camino(4, 0, 133, 0, 138); Camino(3.4f, 0, 138, 0, 145); Camino(5.6f, 0, 149, 0, 154); Camino(3, 0, 154, 0, 162); Camino(4.6f, 0, 166, 0, 168);
            // Cueva: un anillo que vuelve a la entrada
            Camino(2.2f, -5, 57, -11, 57); Camino(3.4f, -12, 57.2f, -12.4f, 57.2f); Camino(2.4f, -12, 58, -21, 58); Camino(4, -20.5f, 58, -23, 58); Camino(2.4f, -23, 58, -29.5f, 53); Camino(3.3f, -28, 56, -27.8f, 56);
            Camino(4.6f, -29.5f, 47.5f, -29.5f, 47.4f); Camino(2.4f, -29.5f, 44, -29, 38); Camino(5.2f, -27.5f, 35.5f, -25.5f, 35.5f); Camino(2.4f, -25, 35.5f, -18, 36);
            Camino(4.4f, -16.8f, 36.5f, -16.8f, 37.5f); Camino(2.4f, -16, 39, -12.8f, 54);
            // Ruta de la gema, debajo de la cueva
            Camino(2.1f, -28.5f, 34, -29, 27); Camino(3.4f, -29, 26, -29, 12); Camino(3, -28.6f, 9, -27, 8); Camino(2.2f, -27, 8, -23, 8); Camino(4, -20, 7.6f, -19, 7.6f); Camino(2.4f, -18, 7.6f, -12.8f, 7.6f);
            // Acantilado, y la repisa de la bola secreta
            Camino(2.2f, 5, 54, 11, 54); Camino(4.6f, 13, 54, 13, 56); Camino(3.2f, 13, 56, 13, 61); Camino(4.4f, 13, 62, 13, 64); Camino(3.2f, 13, 64, 13, 70); Camino(5, 13, 75, 13, 75.2f); Camino(1.5f, 16, 62, 20.8f, 62);
            Pozos.Add(new[] { -21.8f, 58, 3.4f, 7, 9, 0 });
            Pozos.Add(new[] { -29.5f, 47.5f, 4.2f, 4.2f, 9, 1 });
            Pozos.Add(new[] { -29, 19.5f, 7, 6, 9, 0 });
            Pozos.Add(new[] { 13, 75.2f, 2.1f, 2.1f, 3.6f, 1 });
        }

        /// Nivel 4: un pasillo corto y el claro del guardián.
        static void ElClaro()
        {
            Fin = 44; CentroArroyo = -99;
            Terrazas.Add(new[] { -99f, 99, -99, 99, 0 });
            Camino(3, 0, -12, 0, 2); Camino(7, 0, 12, 0, 20);
        }

        static void Nivel1()
        {
            Fin = 210 + B; CentroArroyo = 52;
            // 1. Circuito: subir, volver hacia atrás y volver a subir
            Camino(1.45f, -3.9f, -1, -3.9f, 15, 0, 15, 0, 1.5f, 3.9f, 1.5f, 3.9f, 16.5f);
            Camino(1.7f, 3.9f, 16.5f, .5f, 21);
            // 2. Dos escalones  3. Troncos caídos y arroyo
            Camino(4f, .3f, 23.5f, 0, 37); Camino(3.8f, 0, 37, .8f, 51); Camino(3.5f, .8f, 51, -.5f, 58, 0, 71);
            // 4. Claro de las ranas  5. Seta y terraza  6. Erizos
            Camino(5f, 0, 78, .1f, 78.5f); Camino(3.7f, 0, 78, .6f, 94); Camino(4.3f, .6f, 94, 0, 111, -.5f, 124); Camino(3.7f, -.5f, 124, -.2f, Guarida);
            Banda(Guarida, 0, -4.3f, 3.9f, 4, -4.4f, 4.6f, 9, -5.2f, 3.4f, 14, -3.6f, 5, 18, -3.2f, 3.2f, 22, -4.1f, 3.9f);
            // 7. Troncos del río  8. Balsa  9. Meta
            Camino(4.4f, 0, 133 + A, 0, 150 + A); Camino(3.4f, 0, 150 + A, .3f, 156 + A);
            Balsa = Mover(Curva(.3f, 156.4f, -.6f, 159.2f, -2.5f, 163.4f, -2.8f, 169, 0, 172.8f, 2.4f, 176, 3.1f, 181, 1.6f, 185.4f, .3f, 188.6f), A);
            for (int i = 1; i < Balsa.Count; i++) tramos.Add(new Tramo { a = Balsa[i - 1], b = Balsa[i], r = 3.5f });
            Camino(4.1f, .3f, 190 + A, .2f, Zarzal);
            Banda(Zarzal, 0, -3.7f, 4.1f, 4, -4.6f, 3.8f, 8, -5.6f, 3.4f, 11, -5.2f, 2.6f, 14.5f, -4.6f, .6f, 18, -3.6f, 4.2f, 22, -3, 5.2f, 25.5f, -.8f, 4.8f,
                28.5f, -.6f, 4.4f, 31.5f, -4.6f, 4.8f, 35.5f, -4.8f, 4.8f, 38.5f, -5.6f, 5.2f, 43, -6, 5.6f, 46, -4.8f, 4.8f, 48, -3.7f, 4.1f);
            Camino(5.2f, 0, 200 + B, .1f, 200 + B); Camino(4.1f, .2f, Zarzal + 48, 0, 200 + B);
            // Rutas ocultas
            Tunel = Curva(-5.5f, 53.8f, -9, 54.8f, -12.4f, 58, -13, 64, -10.6f, 69, -6, 71, -2, 71.3f);
            for (int i = 1; i < Tunel.Count; i++) tramos.Add(new Tramo { a = Tunel[i - 1], b = Tunel[i], r = 1.55f });
            Camino(1.5f, 4, 104, 9, 104.4f);
            Sima = new List<Vector2> { new Vector2(13.4f, 105), new Vector2(13.4f, 128) };
            Camino(3.1f, 13.4f, 105, 13.4f, 127);

            Arroyo = new Rio { eje = Curva(34, 56, 12, 54.6f, 0, 53.7f, -8, 53.6f, -20, 49.5f, -34, 47), medio = 1.75f, agua = -.13f, fondo = -.45f };
            Cruce = new Rio { eje = Mover(Curva(-34, 141, -14, 138.4f, -7, 138.5f, 0, 138.5f, 7, 138.5f, 11, 139.2f), A), medio = 4.6f, agua = -.55f, fondo = -2.3f };
            Curvas = new Rio { eje = Mover(Curva(9, 138.8f, 15, 142, 15.5f, 149, 10, 155, 1.5f, 158, -2.5f, 163.4f, -2.8f, 169, 0, 172.8f, 2.4f, 176, 3.1f, 181, .8f, 186.4f, -6, 189.5f, -16, 190, -34, 187), A), medio = 3.9f, agua = -.55f, fondo = -2.3f, pozas = new[] { new Vector3(-4.3f, 173.6f + A, 5), new Vector3(6.6f, 183.4f + A, 5) } };
            Rios = new[] { Arroyo, Cruce, Curvas };
        }

        static void Camino(float r, params float[] p)
        {
            for (int i = 2; i < p.Length; i += 2)
                tramos.Add(new Tramo { a = new Vector2(p[i - 2], p[i - 1]), b = new Vector2(p[i], p[i + 1]), r = r });
        }

        static List<Vector2> Mover(List<Vector2> l, float z) => l.ConvertAll(p => p + Vector2.up * z);

        /// Camino que se ensancha, se estrecha y se tuerce: metros desde el principio, borde izquierdo y borde derecho.
        static void Banda(float z0, params float[] p)
        {
            Vector3 En(float m)
            {
                int i = 0; while (i < p.Length - 6 && m > p[i + 3]) i += 3;
                float k = Ss(0, 1, (m - p[i]) / (p[i + 3] - p[i])), l = Mathf.Lerp(p[i + 1], p[i + 4], k), r = Mathf.Lerp(p[i + 2], p[i + 5], k);
                return new Vector3((l + r) / 2, z0 + m, (r - l) / 2);
            }
            float fin = p[p.Length - 3];
            for (float m = 0; m < fin; m += .8f)
            {
                Vector3 a = En(m), b = En(Mathf.Min(fin, m + .8f));
                tramos.Add(new Tramo { a = a, b = b, r = (a.z + b.z) / 2 });
            }
        }

        public static List<Vector2> Curva(params float[] p)
        {
            var o = new List<Vector2>();
            int m = p.Length / 2;
            Vector2 P(int i) { i = Mathf.Clamp(i, 0, m - 1); return new Vector2(p[i * 2], p[i * 2 + 1]); }
            for (int i = 0; i < m - 1; i++)
            {
                int k = Mathf.Max(2, Mathf.CeilToInt((P(i + 1) - P(i)).magnitude / .8f));
                for (int j = 0; j < k; j++)
                {
                    float t = j / (float)k; Vector2 a = P(i - 1), b = P(i), c = P(i + 1), d = P(i + 2);
                    o.Add(.5f * (2 * b + (c - a) * t + (2 * a - 5 * b + 4 * c - d) * t * t + (3 * b - a - 3 * c + d) * t * t * t));
                }
            }
            o.Add(P(m - 1));
            return o;
        }

        static float Segmento(Vector2 a, Vector2 b, Vector2 p)
        {
            Vector2 d = b - a;
            return (p - a - d * Mathf.Clamp01(Vector2.Dot(p - a, d) / d.sqrMagnitude)).magnitude;
        }

        public static float Lejos(List<Vector2> l, float x, float z)
        {
            float m = 999; var p = new Vector2(x, z);
            for (int i = 1; i < l.Count; i++) m = Mathf.Min(m, Segmento(l[i - 1], l[i], p));
            return m;
        }

        /// Distancia al borde del camino: negativa dentro, positiva fuera.
        public static float Sd(float x, float z)
        {
            float m = 999; var p = new Vector2(x, z);
            foreach (Tramo t in tramos)
            {
                if (z < Mathf.Min(t.a.y, t.b.y) - 12 || z > Mathf.Max(t.a.y, t.b.y) + 12) continue;
                m = Mathf.Min(m, Segmento(t.a, t.b, p) - t.r);
            }
            if (Mapa == 1 && Mathf.Abs(z - Isla.y) < 6) m = Mathf.Max(m, 1.7f * (1 - new Vector2((x - Isla.x) / 1.7f, (z - Isla.y) / 3.5f).magnitude));
            float fijo = ConTerrazas ? .35f : z < 19.5f || z > 128 || x < -5 || x > 5.5f ? .3f : 1.1f;
            return m + (Fb(x * .55f + 9, z * .55f) - .5f) * fijo + (Fb(x * 2, z * 2, 2) - .4f) * .25f;
        }

        public static float Nivel(float z) => Mapa != 1 || z < 27 ? 0 : z < 32.4f ? .7f : z < 38 ? 1.4f : z >= 75.5f && z < 78.5f ? .9f : z >= 97 && z < 111 ? 3 : 0;

        static float Base(float x, float z, float d)
        {
            if (ConTerrazas) return Terraza(x, z);
            if (Mapa != 1) return 0;
            if (x < -6.5f && z > 45 && z < 80) return 0;
            if (x > 6 && z > 101 && z < 108) return 3;
            float suave = 0;
            for (int i = -3; i <= 3; i++) suave += Nivel(z + i) / 7f;
            return Mathf.Lerp(Nivel(z), suave, Ss(.2f, 2f, d));
        }

        /// Donde no crece nada: el foso del nivel 1 y la cueva del 3.
        public static float Hueco(float x, float z) => EnCueva(x, z) ? -1 : ConTerrazas ? Pozo(x, z, out _) : Mapa != 1 || x < 8 || z < 98 || z > 136 ? 9 : Lejos(Sima, x, z) - 3f + (Fb(x, z) - .5f) * .8f;

        public static float Alt(float x, float z)
        {
            float d = Sd(x, z), f = Fb(x * .8f, z * .8f);
            float y = Base(x, z, d) + (f - .5f) * .04f + Ss(.1f, 1.5f, d) * (.4f + f * .75f) + Ss(2, 6, d) * 1.1f;
            foreach (Rio r in Rios)
            {
                float q = r.Q(x, z);
                if (q < .5f) y = Mathf.Lerp(y, r.fondo + (r == Arroyo ? 0 : f * .5f), Ss(.4f, r == Arroyo ? -.6f : -.9f, q));
            }
            if (ConTerrazas)
            {
                if (EnCueva(x, z)) y += Ss(.1f, 1.2f, d) * (1.6f + f);
                float p = Pozo(x, z, out float hondo);
                return p < .3f ? Mathf.Lerp(y, Base(x, z, d) - hondo, Ss(.25f, -.25f, p)) : y;
            }
            float h = Hueco(x, z);
            return h < .5f ? Mathf.Lerp(y, -8, Ss(.3f, -.5f, h)) : y;
        }

        /// De 0 a 1: cuánto manda el zarzal. Va creciendo desde el arroyo y al llegar a la meta desaparece.
        public static float Maleza(float z) => Mapa != 1 ? 0 : (.25f * Ss(110, 160, z) + .75f * Ss(Zarzal - 4, Zarzal + 12, z)) * Ss(Zarzal + 49, Zarzal + 42, z);

        public static float Agua(float x, float z)
        {
            float m = 99;
            foreach (Rio r in Rios) m = Mathf.Min(m, r.Q(x, z));
            return m;
        }
    }
}
