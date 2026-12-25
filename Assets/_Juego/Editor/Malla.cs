using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace IntrepidBall.Editor
{
    /// Dibuja modelos sencillos por código. Los colores se manejan en lineal y se guardan como raíz.
    class Malla
    {
        public readonly List<Vector3> v = new List<Vector3>(), n = new List<Vector3>();
        public readonly List<Color> c = new List<Color>();
        public readonly List<Vector2> uv = new List<Vector2>();
        public readonly List<int> t = new List<int>();

        // ---------- ruido y ayudas ----------
        public static float Hs(float x, float y) { double k = Math.Sin(x * 127.1 + y * 311.7) * 43758.5453; return (float)(k - Math.Floor(k)); }
        static float Su(float t) => t * t * (3 - 2 * t);
        static float Ns(float x, float y)
        {
            float i = Mathf.Floor(x), j = Mathf.Floor(y), u = Su(x - i), w = Su(y - j);
            return (Hs(i, j) * (1 - u) + Hs(i + 1, j) * u) * (1 - w) + (Hs(i, j + 1) * (1 - u) + Hs(i + 1, j + 1) * u) * w;
        }
        public static float Fb(float x, float y, int o = 4)
        {
            float s = 0, a = .5f;
            for (int i = 0; i < o; i++) { s += a * Ns(x, y); x = x * 2.03f + 7.1f; y = y * 2.03f + 3.7f; a *= .5f; }
            return s * 1.06f;
        }
        public static float Ss(float a, float b, float x) => Su(Mathf.Clamp01((x - a) / (b - a)));
        public static Color Lin(string h) { ColorUtility.TryParseHtmlString("#" + h, out Color c); return c.linear; }
        public static Color Por(Color c, float k) => new Color(c.r * k, c.g * k, c.b * k, c.a);
        public static Color32 Raiz(Color c) => new Color(Mathf.Sqrt(Mathf.Clamp01(c.r)), Mathf.Sqrt(Mathf.Clamp01(c.g)), Mathf.Sqrt(Mathf.Clamp01(c.b)), Mathf.Clamp01(c.a));

        // ---------- formas ----------
        public int V(Vector3 p, Vector3 normal, Color col, Vector2 u = default)
        {
            v.Add(p); n.Add(normal); c.Add(col); uv.Add(u);
            return v.Count - 1;
        }

        /// Triángulo mirando hacia "fuera".
        public void Tri(int a, int b, int d, Vector3 fuera)
        {
            bool bien = Vector3.Dot(Vector3.Cross(v[b] - v[a], v[d] - v[a]), fuera) >= 0;
            t.Add(a); t.Add(bien ? b : d); t.Add(bien ? d : b);
        }

        public void Cara(Color col, Vector3 fuera, params Vector3[] ps)
        {
            Vector3 m = Vector3.Cross(ps[1] - ps[0], ps[2] - ps[0]).normalized;
            if (Vector3.Dot(m, fuera) < 0) m = -m;
            int k = v.Count;
            foreach (Vector3 p in ps) V(p, m, col);
            for (int i = 2; i < ps.Length; i++) Tri(k, k + i - 1, k + i, m);
        }

        public void Esfera(Vector3 centro, Vector3 radios, Color col, int lados = 12, int pisos = 8, Func<Vector3, float> bulto = null)
        {
            int k = v.Count;
            for (int j = 0; j <= pisos; j++)
                for (int i = 0; i <= lados; i++)
                {
                    float a = i * Mathf.PI * 2 / lados, b = j * Mathf.PI / pisos;
                    var d = new Vector3(Mathf.Sin(b) * Mathf.Cos(a), Mathf.Cos(b), Mathf.Sin(b) * Mathf.Sin(a));
                    if (i == lados) d = new Vector3(Mathf.Sin(b), Mathf.Cos(b), 0);
                    V(centro + Vector3.Scale(d, radios) * (bulto?.Invoke(d) ?? 1f),
                        new Vector3(d.x / radios.x, d.y / radios.y, d.z / radios.z).normalized, col);
                }
            for (int j = 0; j < pisos; j++)
                for (int i = 0; i < lados; i++)
                {
                    int a = k + j * (lados + 1) + i, b = a + lados + 1;
                    Vector3 f = n[a] + n[b + 1];
                    if (j > 0) Tri(a, a + 1, b + 1, f);
                    if (j < pisos - 1) Tri(a, b + 1, b, f);
                }
        }

        public void Tubo(IList<Vector3> ps, float ra, float rb, int lados, Color col, bool tapas = false, float rugoso = .25f)
        {
            int k = v.Count, m = ps.Count;
            for (int i = 0; i < m; i++)
            {
                Vector3 d = (ps[Mathf.Min(m - 1, i + 1)] - ps[Mathf.Max(0, i - 1)]).normalized;
                Vector3 l = Vector3.Cross(d, Mathf.Abs(d.y) > .9f ? Vector3.right : Vector3.up).normalized, u = Vector3.Cross(l, d);
                float r = Mathf.Lerp(ra, rb, i / (m - 1f));
                for (int j = 0; j <= lados; j++)
                {
                    float a = j % lados * Mathf.PI * 2 / lados;
                    Vector3 q = l * Mathf.Cos(a) + u * Mathf.Sin(a);
                    V(ps[i] + q * r * (1 + rugoso * (Fb(i * .9f + ps[0].x, j % lados * 1.7f) - .5f)), q, col);
                }
            }
            for (int i = 0; i < m - 1; i++)
                for (int j = 0; j < lados; j++)
                {
                    int a = k + i * (lados + 1) + j, b = a + lados + 1;
                    Tri(a, a + 1, b + 1, n[a] + n[a + 1]); Tri(a, b + 1, b, n[a] + n[a + 1]);
                }
            if (!tapas) return;
            for (int e = 0; e < 2; e++)
            {
                Vector3 f = e == 0 ? ps[0] - ps[1] : ps[m - 1] - ps[m - 2];
                var borde = new Vector3[lados];
                for (int j = 0; j < lados; j++) borde[j] = v[k + (e == 0 ? 0 : m - 1) * (lados + 1) + j];
                Cara(col, f, borde);
            }
        }

        /// Losa de contorno libre con el canto biselado. El contorno va en x, z.
        public void Prisma(IList<Vector2> borde, float y0, float y1, float bisel, Color arriba, Color lado)
        {
            Vector2 m = Vector2.zero;
            foreach (Vector2 b in borde) m += b / borde.Count;
            Vector3 P(Vector2 b, float y, float mete) { Vector2 d = b - m; b -= d.normalized * mete; return new Vector3(b.x, y, b.y); }
            var techo = new Vector3[borde.Count];
            for (int i = 0; i < borde.Count; i++) techo[i] = P(borde[i], y1, bisel);
            Cara(arriba, Vector3.up, techo);
            for (int i = 0; i < borde.Count; i++)
            {
                Vector2 a = borde[i], b = borde[(i + 1) % borde.Count], o = (a + b) / 2 - m;
                var f = new Vector3(o.x, 0, o.y);
                Cara(Color.Lerp(arriba, lado, .35f), f.normalized + Vector3.up, P(a, y1, bisel), P(b, y1, bisel), P(b, y1 - bisel, 0), P(a, y1 - bisel, 0));
                Cara(lado, f, P(a, y1 - bisel, 0), P(b, y1 - bisel, 0), P(b, y0, 0), P(a, y0, 0));
            }
        }

        public static Vector2[] Contorno(float rx, float rz, int lados, float semilla, float irregular = .16f)
        {
            var r = new Vector2[lados];
            for (int i = 0; i < lados; i++)
            {
                float a = (i + (Hs(i, semilla) - .5f) * .5f) * Mathf.PI * 2 / lados, k = 1 - irregular * Hs(i + 9, semilla);
                r[i] = new Vector2(Mathf.Cos(a) * rx * k, Mathf.Sin(a) * rz * k);
            }
            return r;
        }

        /// Hoja de hierba o de helecho: dos tramos que se doblan hacia fuera. La alfa es cuánto la mueve el viento.
        public void Brizna(float a, float ancho, float largo, float curva, float c0, float c1)
        {
            float dx = Mathf.Cos(a), dz = Mathf.Sin(a);
            var p = new Vector3(-dz, 0, dx) * ancho;
            Vector3 m = new Vector3(dx * curva * .45f, largo * .62f, dz * curva * .45f), punta = new Vector3(dx * curva * 1.15f, largo * .85f, dz * curva * 1.15f);
            Color G(float k, float w) => new Color(k, k, k, w);
            float cm = (c0 + c1) / 2;
            int i = V(-p, Vector3.up, G(c0, 0));
            V(p, Vector3.up, G(c0, 0)); V(m + p * .8f, Vector3.up, G(cm, .5f)); V(m - p * .8f, Vector3.up, G(cm, .5f)); V(punta, Vector3.up, G(c1, 1));
            Tri(i, i + 1, i + 2, Vector3.up); Tri(i, i + 2, i + 3, Vector3.up); Tri(i + 3, i + 2, i + 4, Vector3.up);
        }

        public Malla Pintar(Func<Vector3, Vector3, Color, Color> f, int desde = 0)
        {
            for (int i = desde; i < v.Count; i++) c[i] = f(v[i], n[i], c[i]);
            return this;
        }

        public Malla Mover(Vector3 p, Quaternion q, Vector3 s, int desde = 0)
        {
            for (int i = desde; i < v.Count; i++) { v[i] = p + q * Vector3.Scale(v[i], s); n[i] = q * n[i]; }
            return this;
        }

        public Malla Uv(Func<Vector3, Vector2> f) { for (int i = 0; i < v.Count; i++) uv[i] = f(v[i]); return this; }

        public Mesh Guardar(string nombre)
        {
            // Se reescribe la misma malla vértice a vértice: copiarla entera dejaba a veces en pantalla la forma anterior.
            string ruta = $"Assets/_Juego/Modelos/{nombre}.asset";
            var m = AssetDatabase.LoadAssetAtPath<Mesh>(ruta);
            bool nueva = m == null;
            if (nueva) m = new Mesh { name = nombre };
            else m.Clear();
            m.indexFormat = v.Count > 65000 ? UnityEngine.Rendering.IndexFormat.UInt32 : UnityEngine.Rendering.IndexFormat.UInt16;
            m.SetVertices(v); m.SetNormals(n);
            var cs = new Color32[c.Count];
            for (int i = 0; i < cs.Length; i++) cs[i] = Raiz(c[i]);
            m.SetColors(cs);
            if (uv.Exists(q => q != Vector2.zero)) m.SetUVs(0, uv);
            m.SetTriangles(t, 0);
            m.RecalculateBounds();
            if (nueva) AssetDatabase.CreateAsset(m, ruta);
            else EditorUtility.SetDirty(m);
            m.UploadMeshData(false);
            return m;
        }
    }
}
