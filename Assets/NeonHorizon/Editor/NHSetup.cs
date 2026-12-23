using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

namespace NeonHorizon.EditorTools
{
    /// <summary>Menü: Neon Horizon. Sahneyi kurar, URP ayarlarını yapar, texture import ayarlarını otomatik uygular.</summary>
    public class NHSetup : AssetPostprocessor
    {
        private void OnPreprocessTexture()
        {
            if (!assetPath.Contains("NeonHorizon/")) return; TextureImporter t = (TextureImporter)assetImporter; string n = Path.GetFileNameWithoutExtension(assetPath); t.maxTextureSize = n == "Signs2" || n == "Ads" || n.StartsWith("NH_Gercek") ? 4096 : 2048; t.anisoLevel = 8;
            if (n == "NH_Map" || n == "NH_Kapak" || n == "NH_Icons") { t.mipmapEnabled = n == "NH_Icons"; t.alphaIsTransparency = n == "NH_Icons"; t.npotScale = TextureImporterNPOTScale.None; t.wrapMode = TextureWrapMode.Clamp; t.textureCompression = TextureImporterCompression.Uncompressed; return; }
            if (n == "Water_N" || n == "Detail" || n == "Glow") { t.sRGBTexture = false; t.textureCompression = TextureImporterCompression.CompressedHQ; } else if (n.EndsWith("_N")) t.textureType = TextureImporterType.NormalMap; else if (n == "Signs" || n == "Signs2" || n == "Ads" || n.EndsWith("_E")) t.textureCompression = TextureImporterCompression.CompressedHQ; t.wrapMode = TextureWrapMode.Repeat;
        }

        private static string Root() { foreach (string g in AssetDatabase.FindAssets("NeonHorizonGame t:MonoScript")) { string p = AssetDatabase.GUIDToAssetPath(g); return Path.GetDirectoryName(Path.GetDirectoryName(p)).Replace('\\', '/'); } return "Assets/NeonHorizon"; }

        [MenuItem("Neon Horizon/1 - Sahneyi Kur (tek tık)", false, 1)]
        public static void Setup()
        {
            if (!(GraphicsSettings.currentRenderPipeline is UniversalRenderPipelineAsset)) { EditorUtility.DisplayDialog("Neon Horizon", "Bu proje URP kullanmıyor.\n\nUnity Hub > New Project > Universal 3D şablonuyla proje aç, klasörü oraya kopyala.", "Tamam"); return; }
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return; BuildScene(); if (EditorUtility.DisplayDialog("Neon Horizon", "Sahne hazır. Şimdi oynatılsın mı?", "PLAY", "Sonra")) EditorApplication.isPlaying = true;
        }

        /// <summary>Soru sormadan sahneyi kurar (menü ve NHAuto kullanır).</summary>
        public static void BuildScene()
        {
            AssetDatabase.ImportAsset(Root() + "/Resources/NeonHorizon", ImportAssetOptions.ImportRecursive | ImportAssetOptions.ForceUpdate); Templates(); Urp(); Scene s = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            GameObject c = new GameObject("Main Camera") { tag = "MainCamera" }; c.AddComponent<Camera>(); c.AddComponent<AudioListener>(); GameObject g = new GameObject("NEON_HORIZON"); g.AddComponent<NeonHorizonGame>(); string path = Root() + "/NeonHorizon.unity"; EditorSceneManager.SaveScene(s, path);
            List<EditorBuildSettingsScene> l = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes); l.RemoveAll(x => x.path == path); l.Insert(0, new EditorBuildSettingsScene(path, true)); EditorBuildSettings.scenes = l.ToArray(); Selection.activeGameObject = g;
        }

        /// <summary>Emisyon/normal/detail varyantlarının build'e girmesi için şablon materyaller.</summary>
        private static void Templates()
        {
            string d = Root() + "/Resources/NeonHorizon"; Shader sh = Shader.Find("Universal Render Pipeline/Lit"); void M(string n, bool em)
            {
                string p = d + "/" + n + ".mat"; if (AssetDatabase.LoadAssetAtPath<Material>(p) != null) return; Material m = new Material(sh) { enableInstancing = true }; if (em) { m.EnableKeyword("_EMISSION"); m.SetColor("_EmissionColor", Color.white); m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None; } AssetDatabase.CreateAsset(m, p);
            }
            M("NH_LitBase", false); M("NH_LitEmissive", true); Texture2D T(string n) => AssetDatabase.LoadAssetAtPath<Texture2D>(d + "/Tex/" + n + ".png");
            void V(string n, System.Action<Material> f) { string p = d + "/" + n + ".mat"; if (AssetDatabase.LoadAssetAtPath<Material>(p) != null) return; Material m = new Material(sh) { enableInstancing = true }; f(m); AssetDatabase.CreateAsset(m, p); }
            V("NH_VarNormal", m => { m.SetTexture("_BumpMap", T("Pave_N")); m.EnableKeyword("_NORMALMAP"); }); V("NH_VarNormalEmis", m => { m.SetTexture("_BumpMap", T("FacadeApt_N")); m.EnableKeyword("_NORMALMAP"); m.EnableKeyword("_EMISSION"); m.SetColor("_EmissionColor", Color.white); m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None; }); V("NH_VarDetail", m => { m.SetTexture("_DetailAlbedoMap", T("Detail")); m.SetTexture("_DetailNormalMap", T("Detail_N")); m.EnableKeyword("_DETAIL_MULX2"); }); AssetDatabase.SaveAssets();
        }

        [MenuItem("Neon Horizon/2 - URP Ayarlarını Uygula", false, 2)]
        public static void Urp()
        {
            if (!(GraphicsSettings.currentRenderPipeline is UniversalRenderPipelineAsset a)) return; a.supportsHDR = true; a.shadowDistance = 190f; a.shadowCascadeCount = 4; a.mainLightShadowmapResolution = 4096; EditorUtility.SetDirty(a);
            SerializedObject so = new SerializedObject(a); SerializedProperty list = so.FindProperty("m_RendererDataList"); if (list != null) for (int i = 0; i < list.arraySize; i++) if (list.GetArrayElementAtIndex(i).objectReferenceValue is UniversalRendererData r) { r.renderingMode = RenderingMode.ForwardPlus; EditorUtility.SetDirty(r); }
            if (list != null) for (int i = 0; i < list.arraySize; i++) if (list.GetArrayElementAtIndex(i).objectReferenceValue is UniversalRendererData rd) Features(rd);
            PlayerSettings.colorSpace = ColorSpace.Linear; AssetDatabase.SaveAssets(); Debug.Log("NEON HORIZON: URP ayarlandı (Forward+, HDR, 190 m gölge).");
        }

        /// <summary>Ekran yansıması, sis/huzme geçişi ve temas gölgesi ayarlarını PC renderer'a ekler (varsa dokunmaz).</summary>
        private static void Features(UniversalRendererData rd)
        {
            T Need<T>(string n) where T : ScriptableRendererFeature { foreach (ScriptableRendererFeature x in rd.rendererFeatures) if (x is T y && (typeof(T) != typeof(FullScreenPassRendererFeature) || x.name == n)) return y; T f = ScriptableObject.CreateInstance<T>(); f.name = n; AssetDatabase.AddObjectToAsset(f, rd); AssetDatabase.TryGetGUIDAndLocalFileIdentifier(f, out string _, out long id); SerializedObject o = new SerializedObject(rd); SerializedProperty l = o.FindProperty("m_RendererFeatures"), m = o.FindProperty("m_RendererFeatureMap"); l.arraySize++; l.GetArrayElementAtIndex(l.arraySize - 1).objectReferenceValue = f; m.arraySize++; m.GetArrayElementAtIndex(m.arraySize - 1).longValue = id; o.ApplyModifiedProperties(); return f; }
            string p = Root() + "/Resources/NeonHorizon/NH_Sis.mat"; Material mat = AssetDatabase.LoadAssetAtPath<Material>(p); if (mat == null) { mat = new Material(Shader.Find("NeonHorizon/Sis")); AssetDatabase.CreateAsset(mat, p); }
            Need<ScreenSpaceReflectionRendererFeature>("NH_Yansima"); FullScreenPassRendererFeature fs = Need<FullScreenPassRendererFeature>("NH_Sis"); fs.passMaterial = mat; fs.fetchColorBuffer = false; fs.requirements = ScriptableRenderPassInput.Depth; fs.injectionPoint = FullScreenPassRendererFeature.InjectionPoint.BeforeRenderingTransparents; EditorUtility.SetDirty(fs);
            foreach (ScriptableRendererFeature x in rd.rendererFeatures) if (x != null && x.GetType().Name == "ScreenSpaceAmbientOcclusion") { SerializedObject o = new SerializedObject(x); void S(string n, float v) { SerializedProperty q = o.FindProperty("m_Settings." + n); if (q == null) return; if (q.propertyType == SerializedPropertyType.Float) q.floatValue = v; else q.intValue = (int)v; } S("Mode", 1); S("Intensity", 1.1f); S("Radius", 1.1f); S("DirectLightingStrength", .3f); o.ApplyModifiedProperties(); }
            rd.SetDirty(); EditorUtility.SetDirty(rd);
        }

        private const string Prev = "NH_ONIZLEME";
        [MenuItem("Neon Horizon/3 - Dünyayı Editörde Önizle", false, 20)]
        public static void Preview()
        {
            Clear(); try
            {
                EditorUtility.DisplayProgressBar("Neon Horizon", "Topoğrafya...", .1f); NHWorld.Init(2077); NHNav.Build(); NHTransit.Plan(); NHMaterials.Create(); NHMaterials.SetTime(1, .5f); GameObject g = new GameObject(Prev); NeonHorizonGame.BuildStatics(g.transform, false); NHLife.Preview(g.transform, false, null); int n = NHWorld.Chunks * NHWorld.Chunks; for (int i = 0; i < n; i++) { if (i % 50 == 0) EditorUtility.DisplayProgressBar("Neon Horizon", "Şehir " + i + "/" + n, .2f + .8f * i / n); NHChunkData d = NHChunkData.BuildFar(i % NHWorld.Chunks, i / NHWorld.Chunks); if (!d.far.Empty) d.far.ToObject("Far_" + i, g.transform, false); }
                foreach (Transform t in g.GetComponentsInChildren<Transform>()) t.gameObject.hideFlags = HideFlags.DontSave; Selection.activeGameObject = g; if (SceneView.lastActiveSceneView != null) SceneView.lastActiveSceneView.LookAt(Vector3.zero, Quaternion.Euler(40, 0, 0), 5500);
            }
            finally { EditorUtility.ClearProgressBar(); }
        }
        [MenuItem("Neon Horizon/4 - Önizlemeyi Temizle", false, 21)]
        public static void Clear() { GameObject g = GameObject.Find(Prev); if (g != null) Object.DestroyImmediate(g); }
    }
}
