using System.IO;
using UnityEditor;
using UnityEngine;

namespace IntrepidBall.Editor
{
    /// Convierte los modelos de Arte/Bolas (hechos en Blender) en mallas del juego y prepara sus materiales y dibujos.
    public static class ConstructorColeccion
    {
        const string C = "Assets/_Juego/Resources/Coleccion/";

        [MenuItem("IntrepidBall/Preparar la colección de bolas")]
        public static void Construir()
        {
            for (int i = 1; i <= Coleccion.Bolas; i++) Bola(i);
            Material("MaterialBola", "Bola"); Material("MaterialEstudio", "Bola").SetFloat("_Estudio", 1);
            Dibujo("bolas", true); Dibujo("siluetas", true); Dibujo("estelas", false); Dibujo("particulas", true); Dibujo("semilla", true);
            // Dibujos de las cintas: una fila de píxeles de lado a lado.
            string[] h = { "FF3C5A", "FF9628", "FAE63C", "3CE678", "3CAAFF", "AA5AFF" };
            Tira("arcoiris", v => { float x = v * 6f; int k = Mathf.Min(5, (int)x); ColorUtility.TryParseHtmlString("#" + h[k], out Color a); ColorUtility.TryParseHtmlString("#" + h[Mathf.Min(5, k + 1)], out Color b); Color c = Color.Lerp(a, b, Mathf.SmoothStep(0, 1, (x - k - .7f) / .3f)); c.a = Mathf.SmoothStep(0, 1, Mathf.Min(v, 1 - v) * 12); return c; });
            Tira("cinta", v => { float d = Mathf.Abs(v * 2 - 1); return new Color(1, 1, 1, Mathf.Pow(1 - d, 1.6f)); });
            Material p = Material("Particula", "Particula"); p.SetTexture("_BaseMap", Tex("particulas"));
            p = Material("ParticulaLuz", "Particula"); p.SetTexture("_BaseMap", Tex("particulas")); p.SetFloat("_Suma", 1); p.SetFloat("_Fuerza", 1.15f);
            foreach (string t in new[] { "arcoiris", "cinta" }) { p = Material(t, "Particula"); p.SetTexture("_BaseMap", Tex(t + "_t")); p.SetFloat("_Suma", t == "cinta" ? 1 : .55f); }
            foreach (string r in Directory.GetFiles(C, "*.wav"))
            {
                var a = (AudioImporter)AssetImporter.GetAtPath(r.Replace('\\', '/')); AudioImporterSampleSettings s = a.defaultSampleSettings;
                s.compressionFormat = AudioCompressionFormat.Vorbis; s.quality = .45f; s.loadType = AudioClipLoadType.DecompressOnLoad; a.defaultSampleSettings = s; a.SaveAndReimport();
            }
            AssetDatabase.SaveAssets();
        }

        static Texture2D Tex(string n) => AssetDatabase.LoadAssetAtPath<Texture2D>(C + n + ".png");

        static Material Material(string nombre, string shader)
        {
            string ruta = C + nombre + ".mat"; var m = AssetDatabase.LoadAssetAtPath<Material>(ruta); Shader s = Shader.Find("IntrepidBall/" + shader);
            if (m == null) { m = new Material(s); AssetDatabase.CreateAsset(m, ruta); }
            m.shader = s; EditorUtility.SetDirty(m); return m;
        }

        static void Dibujo(string n, bool alfa)
        {
            var i = (TextureImporter)AssetImporter.GetAtPath(C + n + ".png"); if (i == null) return;
            i.textureType = TextureImporterType.Default; i.sRGBTexture = true; i.alphaIsTransparency = alfa; i.mipmapEnabled = n == "particulas"; i.wrapMode = TextureWrapMode.Clamp; i.npotScale = TextureImporterNPOTScale.None;
            i.textureCompression = TextureImporterCompression.Uncompressed; i.SaveAndReimport();
        }

        static void Tira(string n, System.Func<float, Color> f)
        {
            var t = new Texture2D(4, 64, TextureFormat.RGBA32, false); for (int y = 0; y < 64; y++) for (int x = 0; x < 4; x++) t.SetPixel(x, y, f((y + .5f) / 64));
            File.WriteAllBytes(C + n + "_t.png", t.EncodeToPNG()); Object.DestroyImmediate(t); AssetDatabase.ImportAsset(C + n + "_t.png"); Dibujo(n + "_t", true);
        }

        static void Bola(int i)
        {
            using var r = new BinaryReader(File.OpenRead($"Arte/Bolas/m{i:00}.bin")); int nv = r.ReadInt32(), nt = r.ReadInt32();
            var p = new Vector3[nv]; var n = new Vector3[nv]; var c = new Color32[nv]; var u = new Vector3[nv]; var t = new int[nt * 3];
            for (int k = 0; k < nv; k++)
            {
                p[k] = new Vector3(r.ReadSingle(), r.ReadSingle(), r.ReadSingle()); n[k] = new Vector3(r.ReadSingle(), r.ReadSingle(), r.ReadSingle());
                byte L() => (byte)(255 * Mathf.Pow(r.ReadByte() / 255f, .8f)); c[k] = new Color32(L(), L(), L(), r.ReadByte()); u[k] = new Vector3(r.ReadSingle(), r.ReadSingle(), r.ReadSingle());
            }
            for (int k = 0; k < nt; k++) { t[k * 3] = r.ReadUInt16(); t[k * 3 + 2] = r.ReadUInt16(); t[k * 3 + 1] = r.ReadUInt16(); }
            string ruta = $"{C}b{i:00}.asset"; var m = AssetDatabase.LoadAssetAtPath<Mesh>(ruta); bool nueva = m == null; if (nueva) m = new Mesh(); else m.Clear();
            m.name = $"b{i:00}"; m.SetVertices(p); m.SetNormals(n); m.SetColors(c); m.SetUVs(0, u); m.SetTriangles(t, 0); m.RecalculateBounds();
            if (nueva) AssetDatabase.CreateAsset(m, ruta); else EditorUtility.SetDirty(m);
        }
    }
}
