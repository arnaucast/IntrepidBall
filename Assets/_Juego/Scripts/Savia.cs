using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace IntrepidBall
{
    /// El rastro de savia: por donde ruedas queda pintado. Si vuelves a tocarlo, se cierra
    /// y lo que haya quedado dentro revive. Se mide en metros: pararse a pensar no castiga.
    public class Savia : MonoBehaviour
    {
        public Bola bola;
        [Tooltip("Donde te empapas la primera vez")] public Transform charco;
        public MeshFilter cinta, halo, relleno;
        [Header("Tacto")]
        [Tooltip("Metros de rastro. Lo más viejo se borra")] public float largo = 24f;
        [Tooltip("A cuántos metros de tu rastro se cierra solo")] public float cierre = 0.9f;
        [Tooltip("Un círculo más corto que esto no cuenta")] public float minimo = 5f;
        [Tooltip("Lo que se perdona si algo queda justo en el borde")] public float perdon = 0.45f;
        public float ancho = 0.3f;

        public bool Activa { get; private set; }
        /// El rastro, de lo más viejo a lo más nuevo: el ciervo lo sigue.
        public List<Vector3> Puntos => puntos;
        public int Curados { get { int n = 0; foreach (Reseco r in cosas) if (r.Cuenta && r.Curado) n++; return n; } }
        public int Total { get; private set; }

        const float Paso = 0.25f;
        readonly List<Vector3> puntos = new List<Vector3>();
        Reseco[] cosas;
        Mesh mCinta, mHalo, mRelleno;
        Renderer dibujoRelleno;
        MaterialPropertyBlock bloque;
        Color colorRelleno;
        bool muriendo;
        float brillo, mudoHasta;

        static readonly int ColorBase = Shader.PropertyToID("_BaseColor");
        static readonly Color Orilla = new Color(0.5f, 0.22f, 0.02f), Miel = new Color(1f, 0.62f, 0.08f), Clara = new Color(1f, 0.93f, 0.6f);

        void Awake()
        {
            cosas = FindObjectsByType<Reseco>(FindObjectsInactive.Include);
            foreach (Reseco r in cosas) if (r.Cuenta) Total++;
            cinta.sharedMesh = mCinta = Nueva();
            halo.sharedMesh = mHalo = Nueva();
            relleno.sharedMesh = mRelleno = Nueva();
            dibujoRelleno = relleno.GetComponent<Renderer>();
            colorRelleno = dibujoRelleno.sharedMaterial.GetColor(ColorBase);
            bloque = new MaterialPropertyBlock();
            dibujoRelleno.enabled = false;
        }

        static Mesh Nueva() { var m = new Mesh(); m.MarkDynamic(); return m; }

        void LateUpdate()
        {
            if (brillo > 0f)
            {
                brillo -= Time.deltaTime / 0.7f;
                dibujoRelleno.enabled = brillo > 0f;
                Color c = colorRelleno * Mathf.Clamp01(brillo); c.a = 1f;
                bloque.SetColor(ColorBase, c);
                dibujoRelleno.SetPropertyBlock(bloque);
            }
            Juego j = Juego.Instancia;
            if (j.Muriendo) { if (!muriendo) { muriendo = true; puntos.Clear(); Dibujar(); } return; }
            muriendo = false;
            Vector3 p = bola.sombra.position; // en el aire cae en gotas y pinta lo de abajo
            if (!bola.sombra.gameObject.activeSelf) return; // debajo no hay nada que pintar
            p.y += 0.06f;
            if (!Activa)
            {
                Vector3 d = p - charco.position; d.y = 0f;
                if (d.sqrMagnitude > 2.2f) return;
                Activa = true;
                Sonido.Tocar(Efecto.Runa, 0.8f, 0.6f);
            }
            if (puntos.Count > 0 && (p - puntos[puntos.Count - 1]).sqrMagnitude < Paso * Paso) return;
            puntos.Add(p);
            Recortar();
            Cerrar();
            Dibujar();
        }

        void Recortar()
        {
            float suma = 0f;
            for (int i = puntos.Count - 1; i > 0; i--)
            {
                suma += Lejos(puntos[i], puntos[i - 1]); // en llano: asomarse a un pozo no gasta rastro
                if (suma > largo) { puntos.RemoveRange(0, i); return; }
            }
        }

        /// Busca el círculo más grande que se cierra aquí. Si no tiene nada dentro, el rastro se queda como está.
        void Cerrar()
        {
            int n = puntos.Count - 1;
            float resto = 0f;
            for (int i = 1; i <= n; i++) resto += Lejos(puntos[i], puntos[i - 1]);
            for (int i = 0; i < n && resto > minimo; i++)
            {
                if (Lejos(puntos[i], puntos[n]) < cierre && Abrazar(i)) return;
                resto -= Lejos(puntos[i + 1], puntos[i]);
            }
        }

        static float Lejos(Vector3 a, Vector3 b) => new Vector2(a.x - b.x, a.z - b.z).magnitude;

        bool Abrazar(int desde)
        {
            var dentro = new List<Reseco>();
            foreach (Reseco r in cosas)
                if (r.SePuedeCurar && Contiene(desde, r.transform.position)) dentro.Add(r);
            if (dentro.Count == 0) return false;
            Encender(desde);
            foreach (Reseco r in dentro) r.Curar();
            Sonido.Tocar(Efecto.Runa, 0.8f, 1f + 0.12f * dentro.Count);
            if (puntos.Count > 1) puntos.RemoveRange(0, puntos.Count - 1);
            return true;
        }

        bool Contiene(int desde, Vector3 q)
        {
            bool si = false;
            for (int i = desde, k = puntos.Count - 1; i < puntos.Count; k = i++)
            {
                Vector3 a = puntos[i], b = puntos[k];
                if (a.z > q.z != b.z > q.z && q.x < (b.x - a.x) * (q.z - a.z) / (b.z - a.z) + a.x) si = !si;
            }
            if (si) return true;
            // Casi: solo se perdona si el rastro encierra sitio de verdad, no si es una ida y vuelta.
            float area = 0f, cerca = 99f;
            for (int i = desde, k = puntos.Count - 1; i < puntos.Count; k = i++)
            {
                area += (puntos[k].x - puntos[i].x) * (puntos[k].z + puntos[i].z) * 0.5f;
                cerca = Mathf.Min(cerca, Lejos(puntos[i], q));
            }
            return Mathf.Abs(area) > 3f && cerca < perdon;
        }

        public void Borrar() { puntos.Clear(); Dibujar(); }

        /// Las zarzas cortan: se pierde todo lo que quedaba por detrás del corte. Devuelve si había algo que cortar.
        public bool Cortar(Vector3 centro, float radio)
        {
            for (int i = puntos.Count - 3; i >= 0; i--)
            {
                if (Lejos(puntos[i], centro) > radio || Mathf.Abs(puntos[i].y - centro.y) > 1.5f) continue;
                Vector3 p = puntos[i];
                puntos.RemoveRange(0, i + 1);
                Dibujar();
                if (Time.time < mudoHasta) return true;
                mudoHasta = Time.time + 0.5f;
                Sonido.TocarEn(Efecto.Rasgar, p, 0.6f);
                Destello.Crear(p, cinta.GetComponent<Renderer>().sharedMaterial);
                return true;
            }
            return false;
        }

        /// El círculo recién cerrado se llena de luz un instante.
        void Encender(int desde)
        {
            var v = new List<Vector3>(); var t = new List<int>(); Vector3 medio = Vector3.zero;
            for (int i = desde; i < puntos.Count; i++) { v.Add(puntos[i] + Vector3.up * 0.05f); medio += puntos[i]; }
            int n = v.Count; v.Add(medio / n + Vector3.up * 0.05f);
            for (int i = 0; i < n; i++) { int s = (i + 1) % n; t.Add(n); t.Add(i); t.Add(s); t.Add(n); t.Add(s); t.Add(i); }
            var c = new Color[n + 1]; var uv = new Vector2[n + 1]; var nn = new Vector3[n + 1];
            for (int i = 0; i <= n; i++) { c[i] = Color.white; uv[i] = new Vector2(0.5f, 0.5f); nn[i] = Vector3.up; }
            mRelleno.Clear();
            mRelleno.SetVertices(v); mRelleno.normals = nn; mRelleno.colors = c; mRelleno.uv = uv; mRelleno.SetTriangles(t, 0);
            mRelleno.RecalculateBounds();
            brillo = 1f;
        }

        void Dibujar()
        {
            Tira(mCinta, new[] { -1f, -0.62f, 0f, 0.62f, 1f }, new[] { Orilla, Miel, Clara, Miel, Orilla }, ancho, 0f);
            Tira(mHalo, new[] { -1f, 1f }, new[] { Color.white, Color.white }, ancho * 3f, 0.03f);
        }

        void Tira(Mesh m, float[] lados, Color[] colores, float medio, float sube)
        {
            m.Clear();
            int n = puntos.Count, k = lados.Length;
            if (n < 2) return;
            var v = new Vector3[n * k]; var c = new Color[n * k]; var uv = new Vector2[n * k]; var nn = new Vector3[n * k]; var t = new int[(n - 1) * (k - 1) * 6];
            float cola = 0f; int q = 0;
            for (int i = 0; i < n; i++)
            {
                Vector3 d = puntos[Mathf.Min(i + 1, n - 1)] - puntos[Mathf.Max(0, i - 1)]; d.y = 0f; d.Normalize();
                if (i > 0) cola += (puntos[i] - puntos[i - 1]).magnitude;
                float w = medio * Mathf.Clamp01(0.15f + cola / 1.6f); // la punta vieja se afina: se ve dónde se está borrando
                for (int a = 0; a < k; a++)
                {
                    int e = i * k + a;
                    v[e] = puntos[i] + new Vector3(d.z, 0f, -d.x) * (lados[a] * w) + Vector3.up * sube;
                    c[e] = colores[a]; nn[e] = Vector3.up; uv[e] = new Vector2(a == 0 ? 0.001f : a / (k - 1f), 0.5f);
                    if (i == 0 || a == 0) continue;
                    int o = e - k;
                    t[q++] = o - 1; t[q++] = e - 1; t[q++] = e; t[q++] = o - 1; t[q++] = e; t[q++] = o;
                }
            }
            m.vertices = v; m.normals = nn; m.colors = c; m.uv = uv; m.triangles = t;
            m.RecalculateBounds();
        }
    }
}
