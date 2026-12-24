using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace NeonHorizon
{
    /// <summary>İç mekân kaplamalarını ve mobilyalarını (CC0: Poly Haven, ambientCG; çini, halı ve kalem işi kendi üretimimiz) malzeme ve prefab yapar. NHAuto "icaktar".</summary>
    public static class NHIcAktar
    {
        private const string K = "Assets/NeonHorizon/Resources/NeonHorizon/Ic/";
        private static Texture2D D(string yol, bool normal, bool veri, int boy)
        {
            if (!File.Exists(yol)) return null; TextureImporter i = (TextureImporter)AssetImporter.GetAtPath(yol); if (i == null) { AssetDatabase.ImportAsset(yol); i = (TextureImporter)AssetImporter.GetAtPath(yol); }
            if (i.maxTextureSize == boy && i.anisoLevel == 8 && i.textureType == (normal ? TextureImporterType.NormalMap : TextureImporterType.Default) && (normal || i.sRGBTexture != veri)) return AssetDatabase.LoadAssetAtPath<Texture2D>(yol); // ayarı zaten doğru
            i.textureType = normal ? TextureImporterType.NormalMap : TextureImporterType.Default; if (!normal) i.sRGBTexture = !veri; i.alphaIsTransparency = false; i.maxTextureSize = boy; i.mipmapEnabled = true; i.anisoLevel = 8; i.wrapMode = TextureWrapMode.Repeat; i.textureCompression = TextureImporterCompression.Compressed; i.SaveAndReimport(); return AssetDatabase.LoadAssetAtPath<Texture2D>(yol);
        }
        private static Material M(string ad, Texture2D a, Texture2D n, Texture2D m, float parlak, Color renk)
        {
            string yol = K + "Mat/" + ad + ".mat"; Material x = AssetDatabase.LoadAssetAtPath<Material>(yol); if (x == null) { x = new Material(Shader.Find("Universal Render Pipeline/Lit")); AssetDatabase.CreateAsset(x, yol); }
            x.SetTexture("_BaseMap", a); x.SetColor("_BaseColor", renk); if (n != null) { x.SetTexture("_BumpMap", n); x.EnableKeyword("_NORMALMAP"); } if (m != null) { x.SetTexture("_MetallicGlossMap", m); x.EnableKeyword("_METALLICSPECGLOSSMAP"); x.SetFloat("_Smoothness", parlak); } else { x.SetFloat("_Smoothness", .5f * parlak); x.SetFloat("_Metallic", 0); } x.enableInstancing = true; EditorUtility.SetDirty(x); return x;
        }
        public static string Run()
        {
            Directory.CreateDirectory(K + "Mat"); Directory.CreateDirectory(K + "Pre"); AssetDatabase.Refresh(); int nd = 0, np = 0; string log = "";
            foreach (string f in Directory.GetFiles(K + "Doku", "*_A.jpg")) { string ad = Path.GetFileName(f).Replace("_A.jpg", ""), k = K + "Doku/" + ad; M("Ic" + ad, D(k + "_A.jpg", false, false, 1024), D(k + "_N.jpg", true, true, 1024), D(k + "_M.png", false, true, 512), 1, Color.white); nd++; }
            { Texture2D tk = D(K + "Doku/Kizil.png", false, false, 4096); Material mk = M("IcKizil", tk, null, null, .7f, Color.white); mk.EnableKeyword("_EMISSION"); mk.SetTexture("_EmissionMap", tk); mk.SetColor("_EmissionColor", Color.white * 1.7f); mk.globalIlluminationFlags = MaterialGlobalIlluminationFlags.BakedEmissive; } { Texture2D tk = D(K + "Doku/City.png", false, false, 4096); Material mk = M("IcCity", tk, null, null, .7f, Color.white); mk.EnableKeyword("_EMISSION"); mk.SetTexture("_EmissionMap", tk); mk.SetColor("_EmissionColor", Color.white * 1.7f); mk.globalIlluminationFlags = MaterialGlobalIlluminationFlags.BakedEmissive; } { Texture2D tk = D(K + "Doku/Ejutsu.png", false, false, 4096); Material mk = M("IcEjutsu", tk, null, null, .7f, Color.white); mk.EnableKeyword("_EMISSION"); mk.SetTexture("_EmissionMap", tk); mk.SetColor("_EmissionColor", Color.white * 2.3f); mk.globalIlluminationFlags = MaterialGlobalIlluminationFlags.BakedEmissive; } Texture2D t3 = D(K + "Doku/Tabela3.png", false, false, 4096); Material tb = M("IcTabela", t3, null, null, .6f, Color.white); tb.EnableKeyword("_EMISSION"); tb.SetTexture("_EmissionMap", t3); tb.SetColor("_EmissionColor", Color.white * 2.2f); tb.globalIlluminationFlags = MaterialGlobalIlluminationFlags.BakedEmissive;
            Dictionary<string, Material> mat = new Dictionary<string, Material>(); HashSet<string> mob = new HashSet<string>();
            foreach (string s in File.ReadAllLines("Assets/NeonHorizon/Editor/NHIcListe.txt"))
            {
                string[] q = s.Split('|'); if (q.Length < 6) continue; mob.Add(q[0]); string Y(int i) => K + "Mob/" + q[i]; bool lamba = q[1].Contains("lamp") && !q[1].Contains("ceiling_lamp_01_metal") && q[2] == "-" || q[1] == "modern_ceiling_lamp_01_glass", camli = q[5] == "cam" && (q[1].Contains("clock") || q[1].StartsWith("Chandelier"));
                Material x = M("M_" + q[1].Replace(' ', '_'), q[2] == "-" ? null : D(Y(2), false, false, 1024), q[3] == "-" ? null : D(Y(3), true, true, 1024), q[4] == "-" ? null : D(Y(4), false, true, 512), 1, q[1].Contains("wine_red") ? new Color(.25f, .02f, .05f) : Color.white);
                if (lamba) { x.EnableKeyword("_EMISSION"); x.SetColor("_EmissionColor", new Color(1f, .78f, .5f) * 2.4f); x.globalIlluminationFlags = MaterialGlobalIlluminationFlags.BakedEmissive; }
                if (camli) { x.SetFloat("_Surface", 1); x.SetFloat("_Blend", 0); x.SetFloat("_SrcBlend", 5); x.SetFloat("_DstBlend", 10); x.SetFloat("_ZWrite", 0); x.EnableKeyword("_SURFACE_TYPE_TRANSPARENT"); x.SetOverrideTag("RenderType", "Transparent"); x.renderQueue = 3000; x.SetTexture("_BaseMap", null); x.SetColor("_BaseColor", new Color(1, 1, 1, .08f)); }
                if (q[5] == "sil_isik") { x.SetColor("_BaseColor", Color.white); x.EnableKeyword("_EMISSION"); x.SetColor("_EmissionColor", new Color(.85f, .95f, 1f) * 3); x.globalIlluminationFlags = MaterialGlobalIlluminationFlags.BakedEmissive; }
                if (q[5] == "sil_cam") { x.SetFloat("_Surface", 1); x.SetFloat("_Blend", 0); x.SetFloat("_SrcBlend", 5); x.SetFloat("_DstBlend", 10); x.SetFloat("_ZWrite", 0); x.SetFloat("_Smoothness", .95f); x.EnableKeyword("_SURFACE_TYPE_TRANSPARENT"); x.SetOverrideTag("RenderType", "Transparent"); x.renderQueue = 3000; x.SetColor("_BaseColor", new Color(.75f, .9f, .92f, .1f)); }
                if (q[5].StartsWith("renk_cam:")) { float[] r = q[5].Substring(9).Split(',').Select(z => float.Parse(z, System.Globalization.CultureInfo.InvariantCulture)).ToArray(); Color rc = new Color(r[0], r[1], r[2], r[3]); x.SetFloat("_Surface", 1); x.SetFloat("_Blend", 0); x.SetFloat("_SrcBlend", 5); x.SetFloat("_DstBlend", 10); x.SetFloat("_ZWrite", 0); x.SetFloat("_Smoothness", .93f); x.EnableKeyword("_SURFACE_TYPE_TRANSPARENT"); x.SetOverrideTag("RenderType", "Transparent"); x.renderQueue = 3000; x.SetColor("_BaseColor", rc); x.EnableKeyword("_EMISSION"); x.SetColor("_EmissionColor", rc * r[4]); x.globalIlluminationFlags = MaterialGlobalIlluminationFlags.BakedEmissive; }
                mat[q[1]] = x;
            }
            foreach (string ad in mob)
            {
                string f = K + "Mob/" + ad + ".fbx", pre = K + "Pre/" + ad + ".prefab"; if (File.Exists(pre) && File.GetLastWriteTime(pre) > File.GetLastWriteTime(f)) continue; ModelImporter i = (ModelImporter)AssetImporter.GetAtPath(f); i.importAnimation = false; i.animationType = ModelImporterAnimationType.None; i.importCameras = i.importLights = false; i.materialImportMode = ModelImporterMaterialImportMode.ImportViaMaterialDescription; i.materialLocation = ModelImporterMaterialLocation.InPrefab; i.isReadable = false; i.meshCompression = ModelImporterMeshCompression.Medium; i.SaveAndReimport();
                GameObject kaynak = AssetDatabase.LoadAssetAtPath<GameObject>(f), g = new GameObject(ad), c = (GameObject)Object.Instantiate(kaynak, g.transform); c.name = "m"; Bounds b = new Bounds(); bool ilk = true; List<Renderer> rs = new List<Renderer>();
                foreach (MeshRenderer r in c.GetComponentsInChildren<MeshRenderer>()) { r.sharedMaterials = r.sharedMaterials.Select(z => { string n = z == null ? "" : z.name; if (mat.TryGetValue(n, out Material y)) return y; log += "\n   eşleşmedi " + ad + ": " + n; return mat.First(w => w.Key.StartsWith(ad.Substring(0, 5))).Value; }).ToArray(); r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; if (ilk) { b = r.bounds; ilk = false; } else b.Encapsulate(r.bounds); rs.Add(r); }
                BoxCollider k = g.AddComponent<BoxCollider>(); k.center = b.center; k.size = b.size; LODGroup l = g.AddComponent<LODGroup>(); l.SetLODs(new[] { new LOD(.012f, rs.ToArray()) }); l.RecalculateBounds(); PrefabUtility.SaveAsPrefabAsset(g, K + "Pre/" + ad + ".prefab"); Object.DestroyImmediate(g); np++; log += "\n   " + ad + " " + b.size.ToString("0.00") + " alt " + b.min.y.ToString("0.00");
            }
            AssetDatabase.SaveAssets(); return "kaplama " + nd + ", mobilya " + np + log;
        }
        /// <summary>Kullanıcının verdiği gemiler: malzeme + prefab (uzakta sade görünür, gölge yalnız yakında).</summary>
        public static string Gemi()
        {
            const string G = "Assets/NeonHorizon/Resources/NeonHorizon/Gemi/"; Directory.CreateDirectory(G + "Pre"); AssetDatabase.Refresh(); Dictionary<string, Material> mat = new Dictionary<string, Material>(); HashSet<string> ad = new HashSet<string>(); string log = "";
            foreach (string s in File.ReadAllLines("Assets/NeonHorizon/Editor/NHGemiListe.txt")) { string[] q = s.Split('|'); if (q.Length < 6) continue; ad.Add(q[0]); float[] c = q[5].Split(',').Select(z => float.Parse(z, System.Globalization.CultureInfo.InvariantCulture)).ToArray(); bool d = q[2] != "-"; mat[q[0] + "|" + q[1]] = M("G_" + q[0] + "_" + q[1], d ? D(G + q[2], false, false, 2048) : null, q[3] != "-" ? D(G + q[3], true, true, 2048) : null, q[4] != "-" ? D(G + q[4], false, true, 1024) : null, .8f, d ? Color.white : new Color(c[0], c[1], c[2]).gamma); }
            foreach (string a in ad)
            {
                string f = G + a + ".fbx"; ModelImporter i = (ModelImporter)AssetImporter.GetAtPath(f); i.importAnimation = false; i.animationType = ModelImporterAnimationType.None; i.importCameras = i.importLights = false; i.materialImportMode = ModelImporterMaterialImportMode.ImportViaMaterialDescription; i.isReadable = false; i.meshCompression = ModelImporterMeshCompression.Low; i.SaveAndReimport();
                GameObject g = new GameObject(a), c = (GameObject)Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(f), g.transform); c.name = "m"; Bounds b = new Bounds(); bool ilk = true; List<Renderer> rs = new List<Renderer>();
                foreach (MeshRenderer r in c.GetComponentsInChildren<MeshRenderer>()) { r.sharedMaterials = r.sharedMaterials.Select(z => { string n = a + "|" + (z == null ? "" : z.name); if (mat.TryGetValue(n, out Material y)) return y; log += "\n   eşleşmedi " + n; return mat.First(w => w.Key.StartsWith(a)).Value; }).ToArray(); if (ilk) { b = r.bounds; ilk = false; } else b.Encapsulate(r.bounds); rs.Add(r); }
                BoxCollider k = g.AddComponent<BoxCollider>(); k.center = b.center - Vector3.up * b.size.y * .2f; k.size = Vector3.Scale(b.size, new Vector3(.9f, .6f, .95f)); LODGroup l = g.AddComponent<LODGroup>(); l.SetLODs(new[] { new LOD(.006f, rs.ToArray()) }); l.RecalculateBounds(); PrefabUtility.SaveAsPrefabAsset(g, G + "Pre/" + a + ".prefab"); Object.DestroyImmediate(g); log += "\n   " + a + " " + b.size.ToString("0.0") + " alt " + b.min.y.ToString("0.0");
            }
            Material kp = M("G_Kopuk", D(G + "Kopuk.png", false, false, 1024), null, null, .1f, new Color(.95f, .98f, 1f, .75f)); kp.SetFloat("_Surface", 1); kp.SetFloat("_Blend", 0); kp.SetFloat("_SrcBlend", 5); kp.SetFloat("_DstBlend", 10); kp.SetFloat("_ZWrite", 0); kp.EnableKeyword("_SURFACE_TYPE_TRANSPARENT"); kp.SetOverrideTag("RenderType", "Transparent"); kp.renderQueue = 3010; ((Texture2D)kp.GetTexture("_BaseMap")).wrapMode = TextureWrapMode.Clamp;
            AssetDatabase.SaveAssets(); return "gemi " + ad.Count + log;
        }
    }
}
