// Triángulos de lo que entra en la cámara ahora mismo (con el juego en marcha), por material.
var cam = UnityEngine.Camera.main; var pl = UnityEngine.GeometryUtility.CalculateFrustumPlanes(cam); long total = 0, vert = 0; int n = 0; var por = new System.Collections.Generic.Dictionary<string, long>();
foreach (var r in UnityEngine.Object.FindObjectsByType<UnityEngine.Renderer>())
{
    if (!r.enabled || !r.gameObject.activeInHierarchy || !UnityEngine.GeometryUtility.TestPlanesAABB(pl, r.bounds)) continue;
    UnityEngine.Mesh m = r is UnityEngine.SkinnedMeshRenderer s ? s.sharedMesh : r.TryGetComponent(out UnityEngine.MeshFilter f) ? f.sharedMesh : null; if (m == null) continue;
    long t = 0; for (int i = 0; i < m.subMeshCount; i++) t += m.GetIndexCount(i) / 3; total += t; vert += m.vertexCount; n++;
    string k = r.sharedMaterial ? r.sharedMaterial.name : "?"; por.TryGetValue(k, out long a); por[k] = a + t;
}
var l = new System.Collections.Generic.List<string>(por.Keys); l.Sort((a, b) => por[b].CompareTo(por[a])); string q = ""; for (int i = 0; i < l.Count && i < 6; i++) q += $" {l[i]}={por[l[i]] / 1000}k";
return $"z={cam.transform.position.z:0} triangulos={total / 1000}k vertices={vert / 1000}k objetos={n} |{q}";
