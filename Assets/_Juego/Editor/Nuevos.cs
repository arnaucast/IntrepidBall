using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace IntrepidBall.Editor
{
    /// Los modelos hechos en Blender (Arte/Modelos). De momento solo los usa el nivel 1: se encienden en Construir().
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    static class Nuevos
    {
        public static bool Activo;
        public static Material duro, plantas, tapa, flor, ciervo, erizo;
        const string Origen = "Arte/Modelos/hechos/juego/";

        class Datos { public Vector3[] v, n; public Vector2[] uv; public Color32[] c; public int[] t; public BoneWeight[] w; public int[] padre; public Vector3[] hueso; }
        static readonly Dictionary<string, Datos> leidos = new Dictionary<string, Datos>();

        static Datos Leer(string nombre)
        {
            if (leidos.TryGetValue(nombre, out Datos d)) return d;
            using var r = new BinaryReader(File.OpenRead(Origen + nombre + ".bin"));
            int nv = r.ReadInt32(), nt = r.ReadInt32(), nh = r.ReadInt32(); Vector3 V() => new Vector3(r.ReadSingle(), r.ReadSingle(), r.ReadSingle());
            d = new Datos { v = new Vector3[nv], n = new Vector3[nv], uv = new Vector2[nv], c = new Color32[nv], w = new BoneWeight[nv], t = new int[nt * 3], padre = new int[nh], hueso = new Vector3[nh] };
            for (int i = 0; i < nv; i++)
            {
                d.v[i] = V(); d.n[i] = V(); d.uv[i] = new Vector2(r.ReadSingle(), r.ReadSingle()); d.c[i] = new Color32(255, 255, 255, (byte)(255 * r.ReadSingle()));
                d.w[i] = new BoneWeight { boneIndex0 = r.ReadInt32(), boneIndex1 = r.ReadInt32(), boneIndex2 = r.ReadInt32(), boneIndex3 = r.ReadInt32(), weight0 = r.ReadSingle(), weight1 = r.ReadSingle(), weight2 = r.ReadSingle(), weight3 = r.ReadSingle() };
            }
            if (nombre.StartsWith("flor")) for (int i = 0; i < nv; i++) d.n[i] = (Vector3.up + d.n[i] * .3f).normalized; // cerrada, si no, sale casi negra
            for (int i = 0; i < d.t.Length; i++) d.t[i] = r.ReadInt32();
            for (int i = 0; i < nh; i++) { d.padre[i] = r.ReadInt32(); d.hueso[i] = V(); }
            return leidos[nombre] = d;
        }

        public static void Empezar()
        {
            leidos.Clear();
            foreach (string t in new[] { "entorno", "erizo", "ciervo" }) foreach (string s in new[] { "_c", "_n" }) Textura($"Assets/_Juego/Texturas/mod_{t}{s}.png", s == "_c");
            duro = Mat("ModeloDuro", "entorno", .6f); plantas = Mat("ModeloPlantas", "entorno", .4f); plantas.SetFloat("_Viento", 1); plantas.SetFloat("_Cull", 0);
            tapa = Mat("ModeloTapa", "entorno", .4f); tapa.SetFloat("_Viento", 1); tapa.SetFloat("_Cull", 0); tapa.SetFloat("_UsaDisolver", 1); tapa.EnableKeyword("_DISOLVER");
            flor = Mat("ModeloFlor", "entorno", .3f); flor.SetTexture("_Relieve", null); flor.SetFloat("_Cull", 0); flor.SetColor("_BaseColor", new Color(1.35f, 1.35f, 1.45f, 1));
            ciervo = Mat("ModeloCiervo", "ciervo", .5f); erizo = Mat("ModeloErizo", "erizo", .5f);
        }

        static void Textura(string ruta, bool color)
        {
            var i = (TextureImporter)AssetImporter.GetAtPath(ruta);
            if (i.sRGBTexture == color && i.textureCompression == TextureImporterCompression.CompressedHQ && i.alphaIsTransparency == false && i.anisoLevel == 4) return;
            i.textureType = TextureImporterType.Default; i.sRGBTexture = color; i.alphaIsTransparency = false; i.mipmapEnabled = true; i.wrapMode = TextureWrapMode.Clamp; i.maxTextureSize = 2048; i.anisoLevel = 4;
            i.alphaSource = color ? TextureImporterAlphaSource.FromInput : TextureImporterAlphaSource.None; i.textureCompression = TextureImporterCompression.CompressedHQ; i.SaveAndReimport();
        }

        static Material Mat(string nombre, string textura, float sombra)
        {
            string ruta = $"Assets/_Juego/Materiales/{nombre}.mat"; var m = AssetDatabase.LoadAssetAtPath<Material>(ruta); Shader s = Shader.Find("IntrepidBall/Modelo");
            if (m == null) { m = new Material(s); AssetDatabase.CreateAsset(m, ruta); }
            m.shader = s; m.SetTexture("_BaseMap", Tex(textura + "_c")); m.SetTexture("_Relieve", Tex(textura + "_n")); m.SetFloat("_Sombra", sombra); EditorUtility.SetDirty(m); return m;
        }
        static Texture2D Tex(string n) => AssetDatabase.LoadAssetAtPath<Texture2D>($"Assets/_Juego/Texturas/mod_{n}.png");

        static Mesh Guardar(string nombre, Vector3[] v, Vector3[] n, Vector2[] uv, Color32[] c, int[] t, BoneWeight[] w = null, Matrix4x4[] quieto = null)
        {
            string ruta = $"Assets/_Juego/Modelos/N_{nombre}.asset"; var m = AssetDatabase.LoadAssetAtPath<Mesh>(ruta); bool nueva = m == null;
            if (nueva) m = new Mesh { name = "N_" + nombre }; else m.Clear();
            m.vertices = v; m.normals = n; m.uv = uv; m.colors32 = c; m.triangles = t;
            if (w != null) { m.boneWeights = w; m.bindposes = quieto; }
            m.RecalculateBounds();
            if (nueva) AssetDatabase.CreateAsset(m, ruta); else EditorUtility.SetDirty(m);
            m.UploadMeshData(false); return m;
        }

        public static Mesh Malla(string nombre)
        {
            Datos d = Leer(nombre); Matrix4x4[] q = null;
            if (d.hueso.Length > 0) { q = new Matrix4x4[d.hueso.Length]; for (int i = 0; i < q.Length; i++) q[i] = Matrix4x4.Translate(-d.hueso[i]); }
            return Guardar(nombre, d.v, d.n, d.uv, d.c, d.t, q == null ? null : d.w, q);
        }

        /// Copia de un modelo girada, estirada y movida, ya en su sitio: así no hay que escalar el objeto que lleva el choque.
        public static Mesh Estirar(string modelo, string nombre, Vector3 tam, Vector3 mueve = default, Quaternion? giro = null)
        {
            Datos d = Leer(modelo); var v = new Vector3[d.v.Length]; var n = new Vector3[v.Length]; Quaternion q = giro ?? Quaternion.identity;
            for (int i = 0; i < v.Length; i++) { v[i] = mueve + q * Vector3.Scale(d.v[i], tam); n[i] = (q * new Vector3(d.n[i].x / tam.x, d.n[i].y / tam.y, d.n[i].z / tam.z)).normalized; }
            return Guardar(nombre, v, n, d.uv, d.c, d.t);
        }

        /// Muro de x0 a x1 repitiendo el tramo de Blender. "inclina" saca el pie hacia la cámara para que se vea la pared.
        public static Mesh Muro(string nombre, float x0, float x1, float arriba, float alto, float fondo, float zc, float inclina)
        {
            Datos d = Leer("muro"); int k = Mathf.Max(1, Mathf.RoundToInt((x1 - x0) / 2f)); float w = (x1 - x0) / k, sy = Mathf.Max(1f, alto / 1.45f);
            var v = new List<Vector3>(); var n = new List<Vector3>(); var uv = new List<Vector2>(); var c = new List<Color32>(); var t = new List<int>();
            for (int j = 0; j < k; j++)
            {
                int b = v.Count; float g = j % 2 == 0 ? 1 : -1; // uno de cada dos, visto por detrás: que no se note que se repite
                for (int i = 0; i < d.v.Length; i++)
                {
                    float h = (1.45f - d.v[i].y) * sy;
                    v.Add(new Vector3(x0 + w * (j + .5f) + d.v[i].x * g * w / 2f, arriba - h, zc + d.v[i].z * g * fondo / .8f - inclina * h));
                    Vector3 q = new Vector3(d.n[i].x * g, d.n[i].y, d.n[i].z * g); q.y += -inclina * q.z * -1f; n.Add(q.normalized);
                    byte s = (byte)(255 * Mathf.Lerp(1f, .72f, h / 1.6f)); uv.Add(d.uv[i]); c.Add(new Color32(s, s, s, 0));
                }
                foreach (int i in d.t) t.Add(i + b);
            }
            return Guardar(nombre, v.ToArray(), n.ToArray(), uv.ToArray(), c.ToArray(), t.ToArray());
        }

        /// Pone en g la malla con esqueleto y crea sus huesos. Los huesos quietos no giran: sus ejes son los del modelo.
        public static Transform[] Piel(GameObject g, Transform raiz, string modelo, Material mat)
        {
            Datos d = Leer(modelo); var h = new Transform[d.hueso.Length];
            for (int i = 0; i < h.Length; i++)
            {
                h[i] = new GameObject("Hueso " + i).transform; bool suelto = d.padre[i] < 0;
                h[i].SetParent(suelto ? raiz : h[d.padre[i]], false); h[i].localPosition = suelto ? d.hueso[i] : d.hueso[i] - d.hueso[d.padre[i]];
            }
            var s = g.AddComponent<SkinnedMeshRenderer>(); s.sharedMesh = Malla(modelo); s.bones = h; s.rootBone = raiz; s.sharedMaterial = mat; s.quality = SkinQuality.Bone4;
            s.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; s.receiveShadows = false; Bounds b = s.sharedMesh.bounds; b.Expand(1.2f); s.localBounds = b; return h;
        }
    }
}
