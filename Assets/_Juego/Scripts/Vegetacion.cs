using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Rendering;

namespace IntrepidBall
{
    /// Un trozo de bosque. Guarda solo dónde va cada planta y la malla se fabrica al cargar:
    /// la descarga pesa muy poco y el móvil dibuja cada trozo de una sola vez.
    [ExecuteAlways, RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public class Vegetacion : MonoBehaviour
    {
        [Serializable, StructLayout(LayoutKind.Sequential)]
        public struct Pieza
        {
            public Vector3 posicion, giro, tam;
            public Color32 color; // raíz del color lineal; en las copas, la alfa aclara u oscurece
            public int tipo;
        }

        [StructLayout(LayoutKind.Sequential)]
        struct Vertice { public Vector3 p; public uint n; public Color32 c; public Vector2 uv; }

        class Modelo { public Vector3[] v, n; public Color32[] c; public Vector2[] uv; public int[] t; }

        public Mesh[] modelos;
        [Tooltip("Modelos que son hojas de copa: su color sale de la luz que les da")] public bool[] copas;
        [HideInInspector] public byte[] datos;

        static readonly Dictionary<Mesh, Modelo> leidos = new Dictionary<Mesh, Modelo>();
        static readonly Vector3 Sol = new Vector3(-0.501f, 0.788f, 0.358f);
        static readonly Color[] Hoja = { Lin("1F5A2C"), Lin("3F8A30"), Lin("8FBF3C"), Lin("D3D35A") };
        Mesh malla;

        static Color Lin(string h) { ColorUtility.TryParseHtmlString("#" + h, out Color c); return c.linear; }
        static byte Raiz(float x) => (byte)(Mathf.Sqrt(Mathf.Clamp01(x)) * 255f + 0.5f);

        public static byte[] Empaquetar(List<Pieza> l) => MemoryMarshal.AsBytes(new ReadOnlySpan<Pieza>(l.ToArray())).ToArray();

        void OnEnable()
        {
            if (datos == null || datos.Length == 0 || modelos == null) return;
            malla = Fabricar(MemoryMarshal.Cast<byte, Pieza>(datos));
            GetComponent<MeshFilter>().sharedMesh = malla;
        }

        void OnDisable()
        {
            if (malla == null) return;
            if (Application.isPlaying) Destroy(malla); else DestroyImmediate(malla);
        }

        static Modelo Leer(Mesh m)
        {
            if (leidos.TryGetValue(m, out Modelo r)) return r;
            r = new Modelo { v = m.vertices, n = m.normals, c = m.colors32, uv = m.uv, t = m.triangles };
            if (r.uv.Length == 0) r.uv = new Vector2[r.v.Length];
            return leidos[m] = r;
        }

        static uint Normal(Vector3 n) =>
            (uint)(byte)(sbyte)(n.x * 127f) | (uint)(byte)(sbyte)(n.y * 127f) << 8 | (uint)(byte)(sbyte)(n.z * 127f) << 16;

        Mesh Fabricar(ReadOnlySpan<Pieza> piezas)
        {
            if (!Application.isPlaying) leidos.Clear(); // en el editor los modelos pueden haber cambiado
            int nv = 0, nt = 0;
            foreach (Pieza p in piezas) { Modelo m = Leer(modelos[p.tipo]); nv += m.v.Length; nt += m.t.Length; }
            var vs = new NativeArray<Vertice>(nv, Allocator.Temp, NativeArrayOptions.UninitializedMemory);
            var ts = new NativeArray<int>(nt, Allocator.Temp, NativeArrayOptions.UninitializedMemory);
            int iv = 0, it = 0;
            Vector3 min = Vector3.one * 1e9f, max = -min;
            foreach (Pieza p in piezas)
            {
                Modelo m = Leer(modelos[p.tipo]);
                bool copa = copas[p.tipo];
                Quaternion q = Quaternion.Euler(p.giro);
                Color tinte = p.color;
                for (int i = 0; i < m.v.Length; i++)
                {
                    Vector3 n = q * m.n[i], v = p.posicion + q * Vector3.Scale(m.v[i], p.tam);
                    Color32 c = m.c[i];
                    if (copa)
                    {
                        float luz = Mathf.Clamp01(0.42f + 0.55f * Vector3.Dot(n, Sol) + (c.r / 255f - 0.5f) * 0.46f + (tinte.a - 0.5f) * 0.5f);
                        Color k = luz < 0.5f ? Color.Lerp(Hoja[0], Hoja[1], luz * 2f)
                            : luz < 0.8f ? Color.Lerp(Hoja[1], Hoja[2], (luz - 0.5f) / 0.3f) : Color.Lerp(Hoja[2], Hoja[3], (luz - 0.8f) / 0.3f);
                        c = new Color32(Raiz(k.r), Raiz(k.g), Raiz(k.b), c.a);
                        n = Vector3.up;
                    }
                    else
                        c = new Color32((byte)(c.r * tinte.r), (byte)(c.g * tinte.g), (byte)(c.b * tinte.b), c.a);
                    vs[iv + i] = new Vertice { p = v, n = Normal(n), c = c, uv = m.uv[i] };
                    min = Vector3.Min(min, v);
                    max = Vector3.Max(max, v);
                }
                for (int i = 0; i < m.t.Length; i++) ts[it + i] = m.t[i] + iv;
                iv += m.v.Length;
                it += m.t.Length;
            }

            var r = new Mesh { name = name, hideFlags = HideFlags.DontSave };
            r.SetVertexBufferParams(nv,
                new VertexAttributeDescriptor(VertexAttribute.Position, VertexAttributeFormat.Float32, 3),
                new VertexAttributeDescriptor(VertexAttribute.Normal, VertexAttributeFormat.SNorm8, 4),
                new VertexAttributeDescriptor(VertexAttribute.Color, VertexAttributeFormat.UNorm8, 4),
                new VertexAttributeDescriptor(VertexAttribute.TexCoord0, VertexAttributeFormat.Float32, 2));
            r.SetVertexBufferData(vs, 0, 0, nv);
            r.SetIndexBufferParams(nt, IndexFormat.UInt32);
            r.SetIndexBufferData(ts, 0, 0, nt);
            r.SetSubMesh(0, new SubMeshDescriptor(0, nt), MeshUpdateFlags.DontRecalculateBounds);
            r.bounds = new Bounds((min + max) / 2f, max - min + Vector3.one * 0.3f);
            r.UploadMeshData(Application.isPlaying);
            return r;
        }
    }
}
