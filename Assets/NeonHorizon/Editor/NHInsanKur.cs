using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace NeonHorizon.EditorTools
{
    /// <summary>Karakter/Insan klasöründeki model ve dokuların içe aktarma ayarı.</summary>
    public class NHInsanIthal : AssetPostprocessor
    {
        public override uint GetVersion() => 2;
        private bool Ours => assetPath.Contains("NeonHorizon/Karakter/Insan/");
        private void OnPreprocessModel()
        {
            if (!Ours) return; ModelImporter m = (ModelImporter)assetImporter; m.animationType = ModelImporterAnimationType.Generic; m.avatarSetup = ModelImporterAvatarSetup.NoAvatar; m.importAnimation = false; m.importBlendShapes = false; m.importCameras = false; m.importLights = false; m.materialImportMode = ModelImporterMaterialImportMode.ImportStandard; m.materialLocation = ModelImporterMaterialLocation.InPrefab; m.importNormals = ModelImporterNormals.Import; m.importTangents = ModelImporterTangents.CalculateMikk; m.isReadable = false; m.skinWeights = ModelImporterSkinWeights.Standard;
        }
        private void OnPreprocessTexture()
        {
            if (!Ours) return; TextureImporter t = (TextureImporter)assetImporter; string n = Path.GetFileNameWithoutExtension(assetPath); bool nor = n.EndsWith("_n") || n.StartsWith("kumas_"); t.textureType = nor && !n.StartsWith("kumas_") ? TextureImporterType.NormalMap : TextureImporterType.Default; t.sRGBTexture = !nor; t.maxTextureSize = 2048; t.mipmapEnabled = true; t.anisoLevel = 4; t.alphaIsTransparency = false; t.alphaSource = TextureImporterAlphaSource.FromInput; t.wrapMode = TextureWrapMode.Repeat;
            if (n.StartsWith("sac_") || n.StartsWith("kas_") || n.StartsWith("kirpik_")) { t.mipMapsPreserveCoverage = true; t.alphaTestReferenceValue = .35f; } t.textureCompression = TextureImporterCompression.CompressedHQ;
        }
    }

    /// <summary>MakeHuman (CC0) verisinden Blender'da üretilen insanları oyuna kurar: malzeme, ortak animasyon, LOD, prefab.</summary>
    public static partial class NHKarakter
    {
        private const string Ins = "Assets/NeonHorizon/Karakter/Insan/", Npc = "Assets/NeonHorizon/Resources/NeonHorizon/Npc";
        private static readonly string[] Bn = { "Hips", "Spine", "Spine1", "Spine2", "Neck", "Head", "LeftShoulder", "LeftArm", "LeftForeArm", "LeftHand", "RightShoulder", "RightArm", "RightForeArm", "RightHand", "LeftUpLeg", "LeftLeg", "LeftFoot", "LeftToeBase", "RightUpLeg", "RightLeg", "RightFoot", "RightToeBase" };

        /// <summary>Sonradan eklenen Mixamo klipleri: dosya, klip, Animator durumu, yerinde mi.</summary>
        private static readonly string[][] EkKlip = { new[] { "Y Bot@Swimming", "yuzme", "Yuzme", "1" }, new[] { "Y Bot@Floating", "suda", "Suda", "1" }, new[] { "Y Bot@Situps", "mekik", "Mekik", "1" }, new[] { "Y Bot@Kidney Hit", "darbe", "Darbe", "1" }, new[] { "Y Bot@Mma Kick", "tekme", "Tekme", "1" }, new[] { "Y Bot@Fall Flat", "dusme", "Dusme", "0" }, new[] { "Y Bot@Running Slide", "kayma", "Kayma", "1" }, new[] { "Y Bot@Swing Dancing", "swing", "Swing", "0" }, new[] { "Y Bot@Robot Hip Hop Dance", "hiphop", "Hiphop", "0" }, new[] { "Y Bot@Drinking", "icme", "Icme", "1" }, new[] { "Y Bot@Boxing", "boks", "Boks", "1" }, new[] { "Y Bot@Button Pushing", "dugme", "Dugme", "1" }, new[] { "Y Bot@Climbing", "tirman", "Tirman", "1" } };
        private static readonly string[] Serbest = { "yuzme", "suda", "tirman" }, TekSefer = { "darbe", "tekme", "dusme", "kayma", "icme", "dugme" }; private static bool ekMi;
        public static string EkAnimasyon()
        {
            log.Clear(); foreach (string[] e in EkKlip) { ModelImporter m = AssetImporter.GetAtPath(Src + e[0] + ".fbx") as ModelImporter; if (m != null && (m.materialImportMode != ModelImporterMaterialImportMode.None || m.animationType != ModelImporterAnimationType.Generic)) { m.materialImportMode = ModelImporterMaterialImportMode.None; m.animationType = ModelImporterAnimationType.Generic; m.SaveAndReimport(); } }
            ekMi = true; try { Animations(AssetDatabase.LoadAssetAtPath<GameObject>(Ins + "Ceyhun.fbx"), out _); } finally { ekMi = false; } return log.ToString();
        }

        [MenuItem("Neon Horizon/6 - İnsanları Kur", false, 4)]
        public static void PeopleMenu() => Debug.Log(People());
        public static string People()
        {
            log.Clear(); if (!AssetDatabase.IsValidFolder(Npc)) AssetDatabase.CreateFolder("Assets/NeonHorizon/Resources/NeonHorizon", "Npc"); if (!AssetDatabase.IsValidFolder(Ins + "Mal")) AssetDatabase.CreateFolder(Ins.TrimEnd('/'), "Mal"); if (!AssetDatabase.IsValidFolder(Ins + "Anim")) AssetDatabase.CreateFolder(Ins.TrimEnd('/'), "Anim");
            string[] fs = Directory.GetFiles(Ins, "*.fbx").Select(f => Path.GetFileNameWithoutExtension(f)).ToArray(); GameObject one = AssetDatabase.LoadAssetAtPath<GameObject>(Ins + "Ceyhun.fbx"); if (one == null) { log.AppendLine("Ceyhun.fbx yok"); return log.ToString(); }
            Animations(one, out float hipY); AssetDatabase.StartAssetEditing(); try { foreach (string f in fs) foreach (Renderer r in AssetDatabase.LoadAssetAtPath<GameObject>(Ins + f + ".fbx").GetComponentsInChildren<Renderer>(true)) foreach (Material m in r.sharedMaterials) if (m != null) PMat(m.name); } finally { AssetDatabase.StopAssetEditing(); }
            RuntimeAnimatorController[] ac = new[] { "Erkek", "Kadin" }.Select(x => AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(Ins + "Anim/" + x + ".controller")).ToArray(); if (ac[0] == null || ac[1] == null) log.AppendLine("HATA denetleyici yok"); foreach (string f in fs) Person(f, ac, hipY); AssetDatabase.SaveAssets(); foreach (string f in fs) AssetDatabase.ImportAsset(f.StartsWith("N") ? Npc + "/" + f + ".prefab" : Res + f + ".prefab", ImportAssetOptions.ForceUpdate); EditorUtility.UnloadUnusedAssetsImmediate(); log.AppendLine(fs.Length + " insan kuruldu"); return log.ToString();
        }
        private static readonly HashSet<string> done = new HashSet<string>();
        private static Material PMat(string n)
        {
            string p = Ins + "Mal/" + n + ".mat"; Material m = AssetDatabase.LoadAssetAtPath<Material>(p); if (m != null && done.Contains(n)) return m; Shader sh = Shader.Find("NeonHorizon/Insan"); if (m == null) { m = new Material(sh); AssetDatabase.CreateAsset(m, p); } m.shader = sh; done.Add(n);
            Texture2D T(string q) => AssetDatabase.LoadAssetAtPath<Texture2D>(Ins + "Doku/" + q + ".png"); string t = n.Split('_')[0]; if (t.StartsWith("esarp")) t = "esarp"; int k = t == "ten" ? 0 : t == "giy" ? 1 : t == "sac" || t == "kas" || t == "kirpik" ? 2 : t == "goz" ? 3 : t == "sakal" ? 5 : 4; if (T(n) == null) log.AppendLine("doku yok " + n);
            m.SetTexture("_BaseMap", T(n)); Texture2D nn = T(n + "_n"); if (nn == null && n.Contains("@") && n.StartsWith("ten_vuc")) nn = T(n.Substring(n.IndexOf('@') + 1) + "_n"); m.SetTexture("_BumpMap", nn); if (nn != null) m.EnableKeyword("_NORMALMAP"); else m.DisableKeyword("_NORMALMAP"); m.SetFloat("_BumpScale", k == 0 ? .8f : k == 2 ? .6f : 1f); m.SetColor("_BaseColor", t == "kirpik" ? new Color(.08f, .06f, .05f) : t == "kas" ? new Color(1.9f, 1.7f, 1.6f) : n.StartsWith("ten_ger") ? new Color(1.6476f, 1.6476f, 1.6476f) : Color.white); m.SetFloat("_DetailAlbedoMapScale", k); m.SetFloat("_Metallic", n.StartsWith("ten_gerN") || n.StartsWith("ten_vuc") || n.StartsWith("goz_ger") && n.Contains("neon") ? 1 : 0);
            bool deri = n.Contains("shoes") || n.Contains("boot") || n.Contains("flat"); string kt = deri ? "deri" : n.Contains("sweater") || n.Contains("esarp") ? "pamuk" : n.Contains("suit0") || n.Contains("pants") ? "dimi" : "pamuk"; m.SetTexture("_DetailAlbedoMap", T("kumas_" + kt)); m.SetFloat("_OcclusionStrength", deri ? 9 : n.Contains("esarp") ? 14 : 22);
            m.SetFloat("_Smoothness", k == 0 ? .44f : k == 3 ? .93f : k == 2 ? t == "sac" ? .46f : .2f : k == 5 ? .25f : deri ? .55f : n.Contains("glasses") ? .8f : n.Contains("dress") || n.Contains("esarp") ? .32f : .18f); m.SetFloat("_Cull", k == 0 || k == 3 ? 2 : 0); m.doubleSidedGI = false;
            bool cl = k == 2 || k == 5; m.SetFloat("_AlphaClip", cl ? 1 : 0); m.SetFloat("_Cutoff", k == 5 ? 1.01f : t == "kas" ? .5f : .35f); if (cl) m.EnableKeyword("_ALPHATEST_ON"); else m.DisableKeyword("_ALPHATEST_ON"); m.renderQueue = cl ? 2450 : 2000; EditorUtility.SetDirty(m); return m;
        }
        private static void Person(string who, RuntimeAnimatorController[] ac, float hipY)
        {
            GameObject f = AssetDatabase.LoadAssetAtPath<GameObject>(Ins + who + ".fbx"); GameObject root = new GameObject(who), m = Object.Instantiate(f, root.transform, false); m.name = "Model"; bool hero = !who.StartsWith("N"); foreach (Transform t in root.GetComponentsInChildren<Transform>(true)) t.gameObject.layer = 2;
            Transform hips = Bone(m.transform, "Hips"); List<LOD> l = new List<LOD>(); float[] at = hero ? new[] { .14f, .05f, .006f } : new[] { .30f, .085f, .012f };
            foreach (LODGroup g in m.GetComponentsInChildren<LODGroup>(true)) Object.DestroyImmediate(g);
            for (int i = 0; i < 3; i++)
            {
                SkinnedMeshRenderer s = m.GetComponentsInChildren<SkinnedMeshRenderer>(true).FirstOrDefault(x => x.name.EndsWith("_LOD" + i)); if (s == null) { log.AppendLine(who + " LOD" + i + " yok"); continue; }
                s.sharedMaterials = s.sharedMaterials.Select(x => PMat(x.name)).ToArray(); s.quality = i == 0 ? SkinQuality.Bone4 : SkinQuality.Bone2; s.updateWhenOffscreen = false; s.rootBone = hips; Bounds b = new Bounds(Vector3.zero, Vector3.one * 2.4f); s.localBounds = b; s.motionVectorGenerationMode = MotionVectorGenerationMode.Camera; s.skinnedMotionVectors = false; l.Add(new LOD(at[i], new Renderer[] { s }));
            }
            LODGroup lg = root.AddComponent<LODGroup>(); lg.SetLODs(l.ToArray()); lg.size = 1.8f; lg.localReferencePoint = new Vector3(0, .9f, 0);
            string kj = "N2 N4 N6 N8 N10 N12 N14 N16 N20 N22 N23 N24 N26 N28 N30 N32 N35 N37 N41 N43"; bool lady = kj.Split(' ').Contains(who); Animator a = m.GetComponent<Animator>(); if (a == null) a = m.AddComponent<Animator>(); a.avatar = null; a.applyRootMotion = false; a.cullingMode = hero ? AnimatorCullingMode.AlwaysAnimate : AnimatorCullingMode.CullCompletely; a.runtimeAnimatorController = ac[lady ? 1 : 0];
            NHRig r = root.AddComponent<NHRig>(); r.anim = a; r.npc = !hero; r.hipK = hips.position.y / hipY; PrefabUtility.SaveAsPrefabAsset(root, hero ? Res + who + ".prefab" : Npc + "/" + who + ".prefab"); Object.DestroyImmediate(root);
        }

        // ------------------------------------------------------------ ORTAK ANİMASYON
        /// <summary>Mixamo klipleri Medea iskeletinde örneklenir, dünya dönüşü farkı yeni iskelete aktarılır. Bütün insanların kemik eksenleri aynı olduğundan tek takım yeter.</summary>
        private static void Animations(GameObject one, out float hipY)
        {
            GameObject sf = Fbx("Medea By M. Arrebola"), src = Object.Instantiate(sf), dst = Object.Instantiate(one); src.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity); dst.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity); int N = Bn.Length; Transform[] A = Bn.Select(b => Bone(src.transform, b)).ToArray(), B = Bn.Select(b => Bone(dst.transform, b)).ToArray(); int I(string n) => System.Array.IndexOf(Bn, n);
            hipY = B[0].position.y; float k = hipY / A[0].position.y, taban = B[I("LeftFoot")].position.y; int fl = I("LeftFoot"), fr = I("RightFoot"); Vector3 rest = B[0].position, srest = A[0].position; Quaternion[] at = A.Select(t => t.rotation).ToArray();
            foreach (string s in new[] { "Left", "Right" }) foreach (string[] p in new[] { new[] { "Arm", "ForeArm" }, new[] { "ForeArm", "Hand" }, new[] { "UpLeg", "Leg" }, new[] { "Leg", "Foot" } }) { int x = I(s + p[0]), y = I(s + p[1]); B[x].rotation = Quaternion.FromToRotation(B[y].position - B[x].position, A[y].position - A[x].position) * B[x].rotation; }
            Quaternion[] bt = B.Select(t => t.rotation).ToArray(); string[] path = B.Select(t => AnimationUtility.CalculateTransformPath(t, dst.transform)).ToArray();
            // Rahat duruş: kollar aşağıda, dirsek hafif kırık, nefes ve bakınma; 8 saniyelik döngü
            void Calm(float t)
            {
                float a = t * Mathf.PI * 2 / 8, nef = Mathf.Sin(a * 2), sal = Mathf.Sin(a); A[0].position = srest + new Vector3(sal * .006f, -.006f, 0);
                for (int i = 0; i < N; i++)
                {
                    string b = Bn[i]; bool sol = b.StartsWith("Left"); float s = sol ? 1 : -1; Quaternion q = Quaternion.identity; if (b == "Spine1" || b == "Spine2") q = Quaternion.Euler(nef * .9f + 1.5f, sal * 1.5f, -sal * .8f); else if (b == "Neck") q = Quaternion.Euler(1, sal * 3, 0); else if (b == "Head") q = Quaternion.Euler(2 - nef, sal * 9, 0); else if (b.EndsWith("Shoulder")) q = Quaternion.Euler(0, 0, s * (4 - nef * .8f));
                    else if (b.EndsWith("ForeArm")) q = Quaternion.Euler(-19 + nef, 0, 0) * Quaternion.Euler(0, 0, s * 85); else if (b.EndsWith("Hand")) q = Quaternion.Euler(-24 + nef, 0, 0) * Quaternion.Euler(0, 0, s * 88); else if (b.EndsWith("Arm")) q = Quaternion.Euler(3 + nef * .8f, 0, 0) * Quaternion.Euler(0, 0, s * 83); else if (b.EndsWith("UpLeg")) q = Quaternion.Euler(sol ? -3 : 1, -s * 7, -s * 1.5f); else if (b.EndsWith("Leg")) q = Quaternion.Euler(sol ? 4 : 1, -s * 7, 0); else if (b.EndsWith("Foot") || b.EndsWith("ToeBase")) q = Quaternion.Euler(0, -s * 9, 0); A[i].rotation = q * at[i];
                }
            }
            AnimationClip Bake(string file, string name, bool inPlace)
            {
                AnimationClip c = file == null ? null : Clip("tmp", src, file, name, inPlace); if (c == null && file != null) return null; float len = c == null ? 8 : c.length; int n = Mathf.Max(2, Mathf.RoundToInt(len * (c == null ? 8 : 30))); float kal = 0; AnimationCurve[,] q = new AnimationCurve[N, 4]; AnimationCurve[] h = { new AnimationCurve(), new AnimationCurve(), new AnimationCurve() }; for (int i = 0; i < N; i++) for (int e = 0; e < 4; e++) q[i, e] = new AnimationCurve(); Quaternion[] last = new Quaternion[N];
                for (int tur = 0; tur < 2; tur++) for (int f = 0; f <= n; f++)
                {
                    if (tur == 0 && f == 0) kal = 1e3f; float t = len * f / n; if (c == null) Calm(t); else c.SampleAnimation(src, Mathf.Min(t, len - .0001f)); B[0].position = rest + (A[0].position - srest) * k; if (tur == 1 && name != "hava" && System.Array.IndexOf(Serbest, name) < 0) B[0].position += Vector3.up * (taban - kal);
                    for (int i = 0; i < N; i++) { Quaternion ab = Bn[i] == "LeftArm" || Bn[i] == "LeftForeArm" || Bn[i] == "LeftHand" ? Quaternion.Euler(0, 0, -5) : Bn[i] == "RightArm" || Bn[i] == "RightForeArm" || Bn[i] == "RightHand" ? Quaternion.Euler(0, 0, 5) : Quaternion.identity; B[i].rotation = ab * A[i].rotation * Quaternion.Inverse(at[i]) * bt[i]; if (tur == 0) continue; Quaternion r = B[i].localRotation; if (f > 0 && Quaternion.Dot(r, last[i]) < 0) r = new Quaternion(-r.x, -r.y, -r.z, -r.w); last[i] = r; q[i, 0].AddKey(t, r.x); q[i, 1].AddKey(t, r.y); q[i, 2].AddKey(t, r.z); q[i, 3].AddKey(t, r.w); }
                    if (tur == 0) { kal = Mathf.Min(kal, B[fl].position.y, B[fr].position.y); if (f == n) log.AppendLine(name + " ayak düzeltme " + (taban - kal).ToString("0.000")); continue; }
                    Vector3 l = B[0].localPosition; h[0].AddKey(t, l.x); h[1].AddKey(t, l.y); h[2].AddKey(t, l.z);
                }
                AnimationClip o = new AnimationClip { frameRate = 30, name = name }; string[] xy = { "x", "y", "z", "w" }; for (int i = 0; i < N; i++) for (int e = 0; e < 4; e++) o.SetCurve(path[i], typeof(Transform), "localRotation." + xy[e], q[i, e]); for (int e = 0; e < 3; e++) o.SetCurve(path[0], typeof(Transform), "localPosition." + xy[e], h[e]);
                o.EnsureQuaternionContinuity(); AnimationClipSettings st = AnimationUtility.GetAnimationClipSettings(o); st.loopTime = System.Array.IndexOf(TekSefer, name) < 0; AnimationUtility.SetAnimationClipSettings(o, st); string p = Ins + "Anim/" + name + ".anim"; AnimationClip old = AssetDatabase.LoadAssetAtPath<AnimationClip>(p); if (old != null) { EditorUtility.CopySerialized(o, old); o = old; } else AssetDatabase.CreateAsset(o, p); AssetDatabase.DeleteAsset(Out + "tmp_" + name + ".anim"); return o;
            }
            if (ekMi)
            {
                AnimatorController[] cs = new[] { "Erkek", "Kadin" }.Select(x => AssetDatabase.LoadAssetAtPath<AnimatorController>(Ins + "Anim/" + x + ".controller")).ToArray();
                foreach (string[] e in EkKlip)
                {
                    AnimationClip kl = Bake(e[0], e[1], e[3] == "1"); if (kl == null) { log.AppendLine("HATA klip yok " + e[0]); continue; } log.AppendLine("KLIP " + e[2] + " " + kl.length.ToString("0.00") + " sn");
                    foreach (AnimatorController ct in cs) { AnimatorStateMachine m = ct.layers[0].stateMachine; AnimatorState st = m.states.Select(x => x.state).FirstOrDefault(x => x.name == e[2]); if (st == null) st = m.AddState(e[2]); st.motion = kl; EditorUtility.SetDirty(ct); }
                }
                Object.DestroyImmediate(src); Object.DestroyImmediate(dst); AssetDatabase.SaveAssets(); return;
            }
            AnimationClip dur = Bake(null, "dur", true), hava = Bake("falling idle", "hava", true), dans = Bake("Medea By M. Arrebola@Dancing", "dans", false), yE = Bake("walking", "yuru_e", true), kE = Bake("running", "kos_e", true), yK = Bake("Medea By M. Arrebola@Walking", "yuru_k", true), kK = Bake("Medea By M. Arrebola@Running", "kos_k", true); Object.DestroyImmediate(src); Object.DestroyImmediate(dst);
            AnimatorController C(string n, AnimationClip y, AnimationClip ko)
            {
                string p = Ins + "Anim/" + n + ".controller"; if (AssetDatabase.LoadAssetAtPath<AnimatorController>(p) != null) return null; AnimatorController c = AnimatorController.CreateAnimatorControllerAtPath(p); c.AddParameter("Speed", AnimatorControllerParameterType.Float); c.AddParameter(new AnimatorControllerParameter { name = "Rate", type = AnimatorControllerParameterType.Float, defaultFloat = 1 }); c.AddParameter("Air", AnimatorControllerParameterType.Bool); c.AddParameter("Dance", AnimatorControllerParameterType.Bool);
                AnimatorState loco = c.CreateBlendTreeInController("Yurume", out BlendTree b); b.blendType = BlendTreeType.Simple1D; b.blendParameter = "Speed"; b.useAutomaticThresholds = false; b.AddChild(dur, 0); b.AddChild(y, 1.5f); b.AddChild(ko, 5.6f); loco.speedParameterActive = true; loco.speedParameter = "Rate"; AnimatorStateMachine sm = c.layers[0].stateMachine; sm.defaultState = loco; AnimatorState air = sm.AddState("Hava"), dance = sm.AddState("Dans"); air.motion = hava; dance.motion = dans;
                void Go(AnimatorState x, AnimatorState z, string w, bool on) { AnimatorStateTransition t = x.AddTransition(z); t.hasExitTime = false; t.duration = .18f; t.AddCondition(on ? AnimatorConditionMode.If : AnimatorConditionMode.IfNot, 0, w); }
                Go(loco, air, "Air", true); Go(air, loco, "Air", false); Go(loco, dance, "Dance", true); Go(dance, loco, "Dance", false); return c;
            }
            C("Erkek", yE, kE); C("Kadin", yK, kK); AssetDatabase.SaveAssets();
        }
    }
}
