using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace NeonHorizon.EditorTools
{
    /// <summary>
    /// Mixamo dosyalarından Ceyhun, Kerem ve Lara'yı kurar. Assets/Maxiomo içindeki dosyalara dokunmaz, sonuçları Karakter ve Resources klasörlerine yazar.
    /// Assets/Maxiomo/Ceyhun.fbx veya Kerem.fbx varsa giydirme yapılmaz, model olduğu gibi kullanılır.
    /// </summary>
    public static partial class NHKarakter
    {
        private const string Src = "Assets/Maxiomo/", Out = "Assets/NeonHorizon/Karakter/", Res = "Assets/NeonHorizon/Resources/NeonHorizon/Chr_";
        private static readonly System.Text.StringBuilder log = new System.Text.StringBuilder();

        [MenuItem("Neon Horizon/5 - Karakterleri Kur", false, 3)]
        public static void Menu() => Debug.Log(Build());

        public static string Build()
        {
            log.Clear(); if (!AssetDatabase.IsValidFolder("Assets/NeonHorizon/Karakter")) AssetDatabase.CreateFolder("Assets/NeonHorizon", "Karakter");
            Lara(); if (File.Exists(Ins + "Ceyhun.fbx")) { string a = log.ToString(); return a + People(); } Man("Ceyhun", 1.80f); Man("Kerem", 1.78f); AssetDatabase.SaveAssets(); return log.ToString();
        }
        private static GameObject Fbx(string n) => AssetDatabase.LoadAssetAtPath<GameObject>(Src + n + ".fbx");
        private static Transform Bone(Transform r, string n) => r.GetComponentsInChildren<Transform>(true).FirstOrDefault(t => t.name.EndsWith(":" + n));

        // ------------------------------------------------------------ LARA
        private static void Lara()
        {
            GameObject f = Fbx("Medea By M. Arrebola"); if (f == null) { log.AppendLine("Medea bulunamadı"); return; }
            Texture2D T(string n) => AssetDatabase.LoadAssetAtPath<Texture2D>(Out + "Lara_" + n + ".png");
            GameObject root = Spawn(f, "Lara", 1.70f, out GameObject m); SkinnedMeshRenderer s = m.GetComponentInChildren<SkinnedMeshRenderer>();
            DressLara(m, s, T("yuz") ?? T("MEDEA_diffuse"));
            Finish(root, m, "Lara", f, "Medea By M. Arrebola@Walking", "Medea By M. Arrebola@Running", "idle");
        }

        // ------------------------------------------------------------ ERKEKLER
        private static void Man(string who, float height)
        {
            GameObject own = Fbx(who), f = own != null ? own : Fbx("Y Bot"); if (f == null) f = Fbx("Y Bot@Running Slide"); if (f == null) { log.AppendLine(who + ": erkek model yok"); return; }
            GameObject root = Spawn(f, who, height, out GameObject m); if (own == null) Dress(m, who == "Ceyhun", who); Finish(root, m, who, f, "walking", "running", "idle");
        }

        private static GameObject Spawn(GameObject f, string who, float height, out GameObject m)
        {
            GameObject root = new GameObject(who); m = Object.Instantiate(f, root.transform, false); m.name = "Model"; m.transform.localPosition = Vector3.zero; m.transform.localRotation = Quaternion.identity; if (m.GetComponentInChildren<SkinnedMeshRenderer>(true) == null) TPose(m);
            Transform top = Bone(m.transform, "HeadTop_End"), hd = Bone(m.transform, "Head"); float h = top != null ? top.position.y : hd.position.y * 1.12f; m.transform.localScale *= height / h; log.AppendLine(who + " ölçek " + (height / h)); return root;
        }
        private static void Finish(GameObject root, GameObject m, string who, GameObject f, string walk, string run, string idle)
        {
            foreach (Transform t in root.GetComponentsInChildren<Transform>(true)) t.gameObject.layer = 2;
            foreach (SkinnedMeshRenderer s in root.GetComponentsInChildren<SkinnedMeshRenderer>(true)) { s.updateWhenOffscreen = true; s.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On; }
            Animator a = m.GetComponent<Animator>(); if (a == null) a = m.AddComponent<Animator>(); a.avatar = null; a.applyRootMotion = false; a.cullingMode = AnimatorCullingMode.AlwaysAnimate; a.runtimeAnimatorController = Controller(who, m, walk, run, idle);
            NHRig r = root.AddComponent<NHRig>(); r.anim = a; PrefabUtility.SaveAsPrefabAsset(root, Res + who + ".prefab"); Object.DestroyImmediate(root); log.AppendLine(who + " hazır");
        }

        // ------------------------------------------------------------ ANİMASYON
        private static AnimatorController Controller(string who, GameObject m, string walk, string run, string idle)
        {
            string p = Out + who + ".controller"; AssetDatabase.DeleteAsset(p); AnimatorController c = AnimatorController.CreateAnimatorControllerAtPath(p);
            c.AddParameter("Speed", AnimatorControllerParameterType.Float); c.AddParameter(new AnimatorControllerParameter { name = "Rate", type = AnimatorControllerParameterType.Float, defaultFloat = 1 }); c.AddParameter("Air", AnimatorControllerParameterType.Bool); c.AddParameter("Dance", AnimatorControllerParameterType.Bool);
            AnimatorState loco = c.CreateBlendTreeInController("Yurume", out BlendTree b); b.blendType = BlendTreeType.Simple1D; b.blendParameter = "Speed"; b.useAutomaticThresholds = false; b.AddChild(Clip(who, m, idle, "bekle", true), 0); b.AddChild(Clip(who, m, walk, "yuru", true), 1.6f); b.AddChild(Clip(who, m, run, "kos", true), 5.6f); loco.speedParameterActive = true; loco.speedParameter = "Rate";
            AnimatorStateMachine sm = c.layers[0].stateMachine; sm.defaultState = loco; AnimatorState air = sm.AddState("Hava"), dance = sm.AddState("Dans"); air.motion = Clip(who, m, "falling idle", "hava", true); dance.motion = Clip(who, m, "Medea By M. Arrebola@Dancing", "dans", false);
            void Go(AnimatorState x, AnimatorState y, string q, bool on) { AnimatorStateTransition t = x.AddTransition(y); t.hasExitTime = false; t.duration = .18f; t.AddCondition(on ? AnimatorConditionMode.If : AnimatorConditionMode.IfNot, 0, q); }
            Go(loco, air, "Air", true); Go(air, loco, "Air", false); Go(loco, dance, "Dance", true); Go(dance, loco, "Dance", false); return c;
        }
        /// <summary>Klibi bu iskelete uyarlar: kemik öneki, kalça yüksekliği, yerinde yürüme, döngü.</summary>
        private static AnimationClip Clip(string who, GameObject m, string file, string name, bool inPlace)
        {
            AnimationClip s = AssetDatabase.LoadAllAssetsAtPath(Src + file + ".fbx").OfType<AnimationClip>().FirstOrDefault(c => !c.name.StartsWith("__")); if (s == null) { log.AppendLine("klip yok: " + file); return null; }
            GameObject sf = Fbx(file); Transform sh = Bone(sf.transform, "Hips"), dh = Bone(m.transform, "Hips"); float k = dh.localPosition.y / sh.localPosition.y; string pre = dh.name.Substring(0, dh.name.IndexOf(':') + 1), spre = sh.name.Substring(0, sh.name.IndexOf(':') + 1);
            if (sh.localPosition.y < .001f) k = dh.localPosition.y / .1f; AnimationClip o = new AnimationClip { frameRate = s.frameRate, name = who + "_" + name };
            foreach (EditorCurveBinding b0 in AnimationUtility.GetCurveBindings(s))
            {
                EditorCurveBinding b = b0; bool hip = b.path.EndsWith("Hips"), pos = b.propertyName.StartsWith("m_LocalPosition"); if (b.propertyName.StartsWith("m_LocalScale") || pos && !hip) continue; AnimationCurve q = AnimationUtility.GetEditorCurve(s, b); b.path = b.path.Replace(spre, pre);
                if (pos) { bool y = b.propertyName.EndsWith(".y"); float first = q.Evaluate(0); if (inPlace && !y) q = AnimationCurve.Constant(0, s.length, 0); else { Keyframe[] ks = q.keys; for (int i = 0; i < ks.Length; i++) { ks[i].value = (ks[i].value - (y ? 0 : first)) * k; ks[i].inTangent *= k; ks[i].outTangent *= k; } q = new AnimationCurve(ks); } }
                AnimationUtility.SetEditorCurve(o, b, q);
            }
            o.EnsureQuaternionContinuity(); AnimationClipSettings st = AnimationUtility.GetAnimationClipSettings(o); st.loopTime = true; AnimationUtility.SetAnimationClipSettings(o, st);
            string p = Out + who + "_" + name + ".anim"; AssetDatabase.DeleteAsset(p); AssetDatabase.CreateAsset(o, p); return o;
        }

        private static Material Mat(string n, Color c, float smooth, Texture2D t = null, bool clip = false)
        {
            string p = Out + n + ".mat"; Material m = AssetDatabase.LoadAssetAtPath<Material>(p); if (m == null) { m = new Material(Shader.Find("Universal Render Pipeline/Lit")); AssetDatabase.CreateAsset(m, p); }
            m.SetColor("_BaseColor", c); m.SetTexture("_BaseMap", t); m.SetFloat("_Smoothness", smooth); m.SetFloat("_Metallic", 0); if (clip) { m.SetFloat("_AlphaClip", 1); m.SetFloat("_Cutoff", .4f); m.EnableKeyword("_ALPHATEST_ON"); m.SetFloat("_Cull", 0); m.renderQueue = 2450; } EditorUtility.SetDirty(m); return m;
        }

        // ------------------------------------------------------------ GÖVDE ÖRME (dosya "Without Skin" indiyse)
        /// <summary>Animasyon dosyalarının iskeleti ilk karede durur; T duruşu Medea'nın iskeletinden kopyalanır.</summary>
        private static void TPose(GameObject m)
        {
            GameObject f = Fbx("Medea By M. Arrebola"); if (f == null) return; string K(string n) => n.Substring(n.IndexOf(':') + 1); Dictionary<string, Quaternion> q = new Dictionary<string, Quaternion>(); foreach (Transform t in f.GetComponentsInChildren<Transform>(true)) if (t.name.Contains(":")) q[K(t.name)] = t.localRotation;
            foreach (Transform t in m.GetComponentsInChildren<Transform>(true)) if (t.name.Contains(":") && q.TryGetValue(K(t.name), out Quaternion r)) t.localRotation = r;
            Transform h = Bone(m.transform, "Hips"), toe = Bone(m.transform, "LeftToeBase"); Vector3 p = h.position; p.x = p.z = 0; h.position = p; p.y -= toe.position.y - .012f * p.y; h.position = p;
        }
        private struct Ring { public Vector3 p; public float a, b; public string x, y; public float w; public Ring(Vector3 p, float a, float b, string x, string y = null, float w = 0) { this.p = p; this.a = a; this.b = b; this.x = x; this.y = y ?? x; this.w = w; } }
        private static SkinnedMeshRenderer Weave(GameObject model)
        {
            List<Transform> bones = model.GetComponentsInChildren<Transform>(true).Where(t => t.name.Contains(":")).ToList(); Dictionary<string, int> id = new Dictionary<string, int>(); for (int i = 0; i < bones.Count; i++) id[bones[i].name.Substring(bones[i].name.IndexOf(':') + 1)] = i;
            List<Vector3> v = new List<Vector3>(), n = new List<Vector3>(); List<BoneWeight> w = new List<BoneWeight>(); List<int> tr = new List<int>(); Vector3 P(string b) => bones[id[b]].position;
            void Grid(int st, int rows, int seg) { for (int j = 0; j < rows - 1; j++) for (int k = 0; k < seg; k++) { int a = st + j * (seg + 1) + k, b = a + seg + 1; int[] q = { a, b, b + 1, a, b + 1, a + 1 }; for (int e = 0; e < 6; e += 3) { Vector3 g = Vector3.Cross(v[q[e + 1]] - v[q[e]], v[q[e + 2]] - v[q[e]]), o = n[q[e]] + n[q[e + 1]] + n[q[e + 2]]; bool fl = Vector3.Dot(g, o) < 0; tr.Add(q[e]); tr.Add(q[e + (fl ? 2 : 1)]); tr.Add(q[e + (fl ? 1 : 2)]); } } }
            void Tube(Vector3 side, int seg, params Ring[] key)
            {
                List<Ring> r = new List<Ring>(); for (int i = 0; i < key.Length - 1; i++) for (int q = 0; q < 4; q++) { float t = q / 4f; Ring x = key[i], y = key[i + 1], a = key[Mathf.Max(0, i - 1)], b = key[Mathf.Min(key.Length - 1, i + 2)]; float C(float p0, float p1, float p2, float p3) => .5f * (2 * p1 + (p2 - p0) * t + (2 * p0 - 5 * p1 + 4 * p2 - p3) * t * t + (3 * p1 - p0 - 3 * p2 + p3) * t * t * t); r.Add(new Ring(Vector3.Lerp(x.p, y.p, t), Mathf.Max(.001f, C(a.a, x.a, y.a, b.a)), Mathf.Max(.001f, C(a.b, x.b, y.b, b.b)), t < .5f ? x.x : y.x, t < .5f ? x.y : y.y, t < .5f ? x.w : y.w)); } r.Add(key[key.Length - 1]);
                int st = v.Count; for (int j = 0; j < r.Count; j++)
                {
                    Vector3 ax = (r[Mathf.Min(r.Count - 1, j + 1)].p - r[Mathf.Max(0, j - 1)].p).normalized, s = Vector3.ProjectOnPlane(side, ax).normalized, u = Vector3.Cross(ax, s); float sl = (r[Mathf.Min(r.Count - 1, j + 1)].a - r[Mathf.Max(0, j - 1)].a) / Mathf.Max(.001f, (r[Mathf.Min(r.Count - 1, j + 1)].p - r[Mathf.Max(0, j - 1)].p).magnitude);
                    for (int k = 0; k <= seg; k++) { float g = k * Mathf.PI * 2 / seg, c = Mathf.Cos(g), d = Mathf.Sin(g); v.Add(r[j].p + s * (c * r[j].a) + u * (d * r[j].b)); n.Add((s * (c / r[j].a) + u * (d / r[j].b)).normalized - ax * Mathf.Clamp(sl, -2, 2)); n[n.Count - 1] = n[n.Count - 1].normalized; w.Add(new BoneWeight { boneIndex0 = id[r[j].x], weight0 = 1 - r[j].w, boneIndex1 = id[r[j].y], weight1 = r[j].w }); }
                }
                Grid(st, r.Count, seg);
            }
            Vector3 X = Vector3.right, hp = P("Hips"), s1 = P("Spine"), s2 = P("Spine1"), s3 = P("Spine2"), nk = P("Neck"), hd = P("Head"), F = Vector3.forward; float sw = Mathf.Abs(P("LeftArm").x);
            Tube(X, 56, new Ring(hp - Vector3.up * .11f, .06f, .05f, "Hips"), new Ring(hp - Vector3.up * .07f, .15f, .108f, "Hips"), new Ring(hp, .162f, .112f, "Hips"), new Ring(s1, .15f, .104f, "Spine", "Hips", .4f), new Ring(s2, .155f, .108f, "Spine1", "Spine", .4f), new Ring(s3, .176f, .122f, "Spine2", "Spine1", .35f), new Ring(Vector3.Lerp(s3, nk, .45f), .186f, .124f, "Spine2"), new Ring(Vector3.Lerp(s3, nk, .8f), sw * .82f, .098f, "Spine2"), new Ring(nk, .085f, .072f, "Spine2"), new Ring(nk + Vector3.up * .015f, .05f, .05f, "Spine2"));
            Tube(X, 18, new Ring(nk - Vector3.up * .03f, .064f, .062f, "Neck", "Spine2", .4f), new Ring(Vector3.Lerp(nk, hd, .5f), .056f, .058f, "Neck"), new Ring(hd + Vector3.up * .03f + F * .008f, .055f, .06f, "Neck", "Head", .45f));
            foreach (string e in new[] { "Left", "Right" })
            {
                Vector3 a = P(e + "Arm"), f = P(e + "ForeArm"), h = P(e + "Hand"), d = (f - a).normalized; Tube(Vector3.up, 16, new Ring(a - d * .075f, .03f, .03f, e + "Shoulder"), new Ring(a - d * .035f, .066f, .062f, e + "Shoulder", e + "Arm", .3f), new Ring(a + d * .02f, .068f, .064f, e + "Arm"), new Ring(Vector3.Lerp(a, f, .5f), .053f, .052f, e + "Arm"), new Ring(f, .045f, .045f, e + "Arm", e + "ForeArm", .5f), new Ring(Vector3.Lerp(f, h, .3f), .044f, .046f, e + "ForeArm"), new Ring(h, .029f, .033f, e + "ForeArm", e + "Hand", .4f));
                if (id.ContainsKey(e + "HandMiddle1")) { Vector3 m = P(e + "HandMiddle1"); Tube(F, 12, new Ring(h - (m - h) * .15f, .027f, .02f, e + "Hand"), new Ring(Vector3.Lerp(h, m, .55f), .042f, .016f, e + "Hand"), new Ring(m, .041f, .013f, e + "Hand"), new Ring(m + (m - h) * .06f, .03f, .006f, e + "Hand")); }
                foreach (string g in new[] { "Thumb", "Index", "Middle", "Ring", "Pinky" }) { string b = e + "Hand" + g; if (!id.ContainsKey(b + "3")) continue; Vector3 p1 = P(b + "1"), p2 = P(b + "2"), p3 = P(b + "3"), p4 = id.ContainsKey(b + "4") ? P(b + "4") : p3 + (p3 - p2) * .8f; float R = g == "Thumb" ? .0115f : g == "Pinky" ? .0078f : .0092f; Tube(Vector3.up, 8, new Ring(p1, R, R, b + "1"), new Ring(p2, R * .95f, R * .95f, b + "2", b + "1", .5f), new Ring(p3, R * .88f, R * .88f, b + "3", b + "2", .5f), new Ring(p4, .002f, .002f, b + "3")); }
                Vector3 u = P(e + "UpLeg"), k = P(e + "Leg"), o = P(e + "Foot"), t = P(e + "ToeBase"); Vector3 dn = (k - u).normalized; Tube(X, 18, new Ring(u - dn * .06f, .05f, .06f, "Hips"), new Ring(u + dn * .02f, .086f, .096f, e + "UpLeg", "Hips", .4f), new Ring(Vector3.Lerp(u, k, .4f), .08f, .088f, e + "UpLeg"), new Ring(k, .06f, .064f, e + "UpLeg", e + "Leg", .5f), new Ring(Vector3.Lerp(k, o, .3f), .06f, .066f, e + "Leg"), new Ring(o + Vector3.up * .03f, .054f, .06f, e + "Leg"), new Ring(o, .05f, .056f, e + "Leg"));
                Vector3 fl = new Vector3(o.x, 0, o.z), td = new Vector3(t.x - o.x, 0, t.z - o.z).normalized; Tube(X, 14, new Ring(fl - td * .075f + Vector3.up * .04f, .012f, .02f, e + "Foot"), new Ring(fl - td * .06f + Vector3.up * .045f, .036f, .044f, e + "Foot"), new Ring(fl + td * .0f + Vector3.up * .05f, .042f, .05f, e + "Foot"), new Ring(fl + td * .08f + Vector3.up * .038f, .046f, .037f, e + "Foot"), new Ring(new Vector3(t.x, .029f, t.z) + td * .02f, .05f, .028f, e + "ToeBase", e + "Foot", .4f), new Ring(new Vector3(t.x, .024f, t.z) + td * .075f, .038f, .021f, e + "ToeBase"), new Ring(new Vector3(t.x, .02f, t.z) + td * .1f, .008f, .008f, e + "ToeBase"));
            }
            // Kafa: elipsoid + çene daralması, elmacık, göz çukuru
            Vector3 c0 = hd + new Vector3(0, .085f, .018f); int st0 = v.Count, RW = 110, SG = 132; float G(float x, float m, float q) => Mathf.Exp(-(x - m) * (x - m) / (q * q));
            Vector3 HP(float ph, float th) { Vector3 q = new Vector3(Mathf.Sin(ph) * Mathf.Sin(th), Mathf.Cos(ph), Mathf.Sin(ph) * Mathf.Cos(th)); float ax = Mathf.Abs(q.x), fr = Mathf.Clamp01(q.z * 1.6f), jaw = Mathf.Clamp01(-q.y); float x = q.x * (1 - .3f * jaw * jaw - .06f * fr * jaw), z = q.z * (1 - .1f * jaw * (q.z < 0 ? 2.6f : 0)); z += fr * (.07f * G(q.y, -.82f, .2f) * G(q.x, 0, .3f) + .035f * G(q.y, .24f, .1f) - .06f * G(q.y, .06f, .11f) * G(ax, .43f, .17f) + .03f * G(q.y, -.12f, .16f) * G(ax, .5f, .16f) + .045f * G(q.y, -.5f, .13f) * G(q.x, 0, .26f)); return c0 + new Vector3(x * .079f, q.y * .12f, z * .098f); }
            for (int j = 0; j < RW; j++) for (int k = 0; k <= SG; k++) { float ph = Mathf.Lerp(.03f, Mathf.PI - .03f, j / (RW - 1f)), th = k * Mathf.PI * 2 / SG; Vector3 q = HP(ph, th), nn = (Vector3.Cross(HP(ph + .02f, th) - q, HP(ph, th + .02f) - q) * 1e5f).normalized; if (Vector3.Dot(nn, q - c0) < 0) nn = -nn; v.Add(q); n.Add(nn); w.Add(new BoneWeight { boneIndex0 = id["Head"], weight0 = 1 }); } Grid(st0, RW, SG);
            GameObject go = new GameObject("Govde"); go.transform.SetParent(model.transform.parent, false); Mesh mesh = new Mesh { indexFormat = UnityEngine.Rendering.IndexFormat.UInt32 }; mesh.SetVertices(v); mesh.SetNormals(n); mesh.boneWeights = w.ToArray(); mesh.bindposes = bones.Select(b => b.worldToLocalMatrix * go.transform.localToWorldMatrix).ToArray(); mesh.SetTriangles(tr, 0); mesh.RecalculateBounds();
            SkinnedMeshRenderer sm = go.AddComponent<SkinnedMeshRenderer>(); sm.bones = bones.ToArray(); sm.rootBone = bones[id["Hips"]]; sm.sharedMesh = mesh; return sm;
        }

        // ------------------------------------------------------------ GİYDİRME
        private enum C { Skin, Top, Shirt, Pants, Shoe, Hair, Beard, Count }
        private static void Dress(GameObject model, bool cey, string who)
        {
            SkinnedMeshRenderer s = null; foreach (SkinnedMeshRenderer r in model.GetComponentsInChildren<SkinnedMeshRenderer>(true)) if (s == null || r.sharedMesh.vertexCount > s.sharedMesh.vertexCount) s = r; if (s == null) { log.AppendLine(who + ": dosyada gövde yok, iskelete göre örülüyor"); s = Weave(model); }
            foreach (SkinnedMeshRenderer r in model.GetComponentsInChildren<SkinnedMeshRenderer>(true)) if (r != s) r.gameObject.SetActive(false);
            Mesh src = s.sharedMesh; Vector3[] v = src.vertices, n = src.normals; BoneWeight[] w = src.boneWeights; Matrix4x4[] bp = src.bindposes; Transform[] bones = s.bones; int[] tri = src.triangles; int N = v.Length;
            Vector3[] P = new Vector3[N]; string[] dom = new string[N]; float unit = 1;
            for (int i = 0; i < N; i++) { Matrix4x4 M = bones[w[i].boneIndex0].localToWorldMatrix * bp[w[i].boneIndex0]; P[i] = M.MultiplyPoint3x4(v[i]); if (i == 0) unit = M.MultiplyVector(Vector3.up).magnitude; string b = bones[w[i].boneIndex0].name; dom[i] = b.Substring(b.IndexOf(':') + 1); }
            Vector3 lo = Vector3.one * 9, hi = Vector3.one * -9; for (int i = 0; i < N; i++) if (dom[i].StartsWith("Head")) { lo = Vector3.Min(lo, P[i]); hi = Vector3.Max(hi, P[i]); }
            Vector3 hc = (lo + hi) * .5f, he = (hi - lo) * .5f; float hipY = Bone(model.transform, "Hips").position.y; log.AppendLine(who + " kafa " + lo.ToString("0.000") + hi.ToString("0.000") + " kalça " + hipY + " tepe " + N);
            float Front(float x, float y) { float z = hc.z; for (int i = 0; i < N; i++) if (dom[i].StartsWith("Head") && Mathf.Abs(P[i].x - x) < .014f && Mathf.Abs(P[i].y - y) < .014f) z = Mathf.Max(z, P[i].z); return z; }
            float Body(float y, float x) { float z = 0; for (int i = 0; i < N; i++) if ((dom[i].StartsWith("Spine") || dom[i] == "Hips") && Mathf.Abs(P[i].x - x) < .035f && Mathf.Abs(P[i].y - y) < .035f) z = Mathf.Max(z, P[i].z); return z; }
            C Kind(Vector3 p, string b)
            {
                if (b.StartsWith("Head"))
                {
                    Vector3 q = p - hc; q = new Vector3(q.x / he.x, q.y / he.y, q.z / he.z); float line = q.z > .35f ? .5f : q.z > -.05f ? Mathf.Lerp(-.05f, .5f, (q.z + .05f) / .4f) : -.42f; if (q.y > line) return C.Hair;
                    if (cey && q.y < -.42f && q.z > -.15f) return C.Beard; return C.Skin;
                }
                if (b == "Neck") return C.Skin; if (b.Contains("Hand")) return C.Skin; if (b.Contains("Foot") || b.Contains("Toe")) return C.Shoe; if (b.Contains("UpLeg") || b.Contains("Leg")) return p.y > hipY - .035f ? C.Top : C.Pants; if (b == "Hips") return p.y > hipY - .06f ? C.Top : C.Pants;
                if (!cey && b.StartsWith("Spine") && p.z > .02f && Mathf.Abs(p.x) < .06f) return C.Shirt; return C.Top;
            }
            float[] grow = { 0, .017f, .004f, .006f, .009f, cey ? .012f : .004f, .0025f }; Dictionary<long, int> map = new Dictionary<long, int>(); List<Vector3> nv = new List<Vector3>(), nn = new List<Vector3>(); List<BoneWeight> nw = new List<BoneWeight>(); List<int>[] sub = new List<int>[(int)C.Count]; for (int i = 0; i < sub.Length; i++) sub[i] = new List<int>();
            for (int t = 0; t < tri.Length; t += 3)
            {
                Vector3 c = (P[tri[t]] + P[tri[t + 1]] + P[tri[t + 2]]) / 3; int k = (int)Kind(c, dom[tri[t]]);
                for (int e = 0; e < 3; e++) { int i = tri[t + e]; long key = (long)i * 16 + k; if (!map.TryGetValue(key, out int id)) { id = nv.Count; map[key] = id; nv.Add(v[i] + n[i] * (grow[k] / unit)); nn.Add(n[i]); nw.Add(w[i]); } sub[k].Add(id); }
            }
            Mesh o = new Mesh { name = who + "_govde", indexFormat = UnityEngine.Rendering.IndexFormat.UInt32 }; o.SetVertices(nv); o.SetNormals(nn); o.boneWeights = nw.ToArray(); o.bindposes = bp; o.subMeshCount = sub.Length; for (int i = 0; i < sub.Length; i++) o.SetTriangles(sub[i], i); o.RecalculateBounds();
            string mp = Out + who + "_mesh.asset"; AssetDatabase.DeleteAsset(mp); AssetDatabase.CreateAsset(o, mp); s.sharedMesh = o;
            Color H(string h) { ColorUtility.TryParseHtmlString(h, out Color q); return q; }
            Color skin = cey ? H("#C68A66") : H("#CF9A78"), top = cey ? H("#E4E8EF") : H("#7A4522"), hair = cey ? H("#120D0B") : H("#1C1310"), dark = H("#0D0D11"), fur = H("#E9DCBE");
            Material mSkin = Mat(who + "_ten", skin, .35f), mTop = Mat(who + "_mont", top, cey ? .32f : .22f), mHair = Mat(who + "_sac", hair, .5f), mDark = Mat(who + "_koyu", dark, .4f), mFur = Mat(who + "_kurk", fur, .05f), mWhite = Mat(who + "_goz", H("#EDEAE4"), .7f), mIris = Mat(who + "_iris", H("#2B1609"), .8f), mLip = Mat(who + "_dudak", Color.Lerp(skin, H("#A2423F"), .5f), .4f);
            s.sharedMaterials = new[] { mSkin, mTop, Mat(who + "_tisort", H("#B3201C"), .15f), Mat(who + "_pantolon", cey ? H("#1B2233") : H("#0E0E12"), .15f), mDark, mHair, Mat(who + "_sakal", Color.Lerp(skin, hair, .5f), .2f) };

            // Kemiklere bağlı sert parçalar (sahne uzayında kurulur, kemiğe takılır)
            void Part(string bone, Material mt, System.Action<NHMeshBuilder> f)
            {
                NHMeshBuilder b = new NHMeshBuilder(); f(b); b.Reset(); Mesh q = b.ToMesh(who + "_" + mt.name, out _); AssetDatabase.AddObjectToAsset(q, mp); GameObject g = new GameObject("p_" + mt.name); g.AddComponent<MeshFilter>().sharedMesh = q; g.AddComponent<MeshRenderer>().sharedMaterial = mt; g.transform.SetParent(Bone(model.transform, bone), true);
            }
            const NHMat S = NHMat.Solid; const NHCol K = NHCol.White; Vector3 V(float x, float y, float z) => new Vector3(x, y, z); float eyeY = hc.y + he.y * .06f, mouthY = hc.y - he.y * .5f, noseY = hc.y - he.y * .16f, ex = he.x * .43f;
            Part("Head", mWhite, b => { foreach (int q in new[] { -1, 1 }) b.Ellipsoid(S, V(q * ex, eyeY, Front(q * ex, eyeY) - .004f), V(.0145f, .0072f, .008f), 10, 6, K); });
            Part("Head", mIris, b => { foreach (int q in new[] { -1, 1 }) b.Ellipsoid(S, V(q * ex, eyeY, Front(q * ex, eyeY) + .001f), V(.0062f, .0064f, .0045f), 10, 6, K); });
            Part("Head", mHair, b =>
            {
                foreach (int q in new[] { -1, 1 }) { Vector3 B(float x, float y) => V(q * x, y, Front(q * x, y) + .003f); float t = cey ? .0088f : .0062f, y0 = eyeY + .021f; b.Beam(S, B(ex - .019f, y0 - .002f), B(ex + .003f, y0 + .004f), t, K); b.Beam(S, B(ex + .002f, y0 + .004f), B(ex + .021f, y0 - .003f), t * .75f, K); b.Beam(S, V(q * (ex - .013f), eyeY + .0068f, Front(q * ex, eyeY) + .003f), V(q * (ex + .014f), eyeY + .006f, Front(q * ex, eyeY) + .001f), .003f, K); }
                if (cey)   // dalgalı, yana taranmış tutamlar
                {
                    // yassı tutamlar: önden kalkıp sağa ve arkaya taranır
                    NHRng r = new NHRng(77); void Lock(Vector3 c, Vector3 d, Vector3 nrm, float L, float W, float T) { b.Set(Matrix4x4.TRS(c, Quaternion.LookRotation(d, nrm), Vector3.one)); b.Ellipsoid(S, Vector3.zero, new Vector3(W, T, L), 8, 6, K); b.Reset(); }
                    for (int q = 0; q < 210; q++)
                    {
                        float th = r.Range(-3.14f, 3.14f), fr = Mathf.Cos(th), ph = Mathf.Sqrt(r.Value) * (fr > .3f ? .98f : fr > -.1f ? 1.12f : 1.75f); Vector3 u = V(Mathf.Sin(ph) * Mathf.Sin(th), Mathf.Cos(ph), Mathf.Sin(ph) * Mathf.Cos(th)), nr = V(u.x / he.x, u.y / he.y, u.z / he.z).normalized;
                        float vol = Mathf.Lerp(.004f, .021f, Mathf.Clamp01(u.y * 1.25f)) * (fr > .2f ? 1.2f : 1); Vector3 at = hc + V(u.x * he.x, u.y * he.y, u.z * he.z) + nr * vol, flow = V(u.y > .55f ? .8f : u.x > 0 ? .25f : -.25f, u.y > .75f ? .1f : -.7f, -.75f) + V(r.Range(-.4f, .4f), r.Range(-.2f, .2f), r.Range(-.35f, .35f)); flow = Vector3.ProjectOnPlane(flow, nr).normalized;
                        Lock(at, (flow + nr * r.Range(-.05f, .22f)).normalized, nr, r.Range(.02f, .031f), r.Range(.0065f, .0105f), r.Range(.005f, .008f));
                    }
                    for (int q = 0; q < 13; q++) { float a = Mathf.Lerp(-.72f, .8f, q / 12f); Vector3 at = V(a * he.x, hc.y + he.y * (.8f - a * a * .22f), hc.z + he.z * (.7f - a * a * .3f)); Lock(at, V(.75f, .3f + r.Range(-.2f, .25f), -.35f).normalized, V(0, .7f, .7f), r.Range(.026f, .036f), .0115f, .0095f); }
                }
                else { b.Ellipsoid(S, V(0, hc.y + he.y * .38f, lo.z - .022f), V(.032f, .03f, .034f), 10, 7, K); b.Ellipsoid(S, V(0, hc.y + he.y * .35f, lo.z + .004f), V(.022f, .02f, .02f), 8, 5, K); }
            });
            Part("Head", mSkin, b => { float z = Front(0, noseY); b.Ellipsoid(S, V(0, noseY + .002f, z + .003f), V(.0125f, .011f, .014f), 10, 7, K); b.Beam(S, V(0, eyeY + .006f, Front(0, eyeY) - .002f), V(0, noseY + .004f, z + .008f), .013f, K); foreach (int q in new[] { -1, 1 }) { b.Ellipsoid(S, V(q * .0105f, noseY - .001f, z), V(.0075f, .0065f, .008f), 8, 5, K); b.Ellipsoid(S, V(q * (he.x + .002f), hc.y - .004f, hc.z - .004f), V(.009f, .028f, .017f), 8, 6, K); } });
            Part("Head", mLip, b => { float z = Front(0, mouthY); b.Ellipsoid(S, V(0, mouthY + .0035f, z), V(.022f, .0042f, .005f), 10, 5, K); b.Ellipsoid(S, V(0, mouthY - .004f, z), V(.0195f, .0055f, .0055f), 10, 5, K); });
            Transform nk = Bone(model.transform, "Neck"); Vector3 np = nk.position; float ny = np.y - .035f, nz = np.z + .005f;
            Material mCol = cey ? mTop : mFur; float ch = cey ? .085f : .045f;
            Part("Spine2", mCol, b => { b.Lathe(S, V(0, ny, nz), cey ? new[] { new Vector2(.105f, -.02f), new Vector2(.088f, .02f), new Vector2(.092f, ch), new Vector2(.086f, ch + .003f) } : new[] { new Vector2(.112f, -.012f), new Vector2(.126f, .004f), new Vector2(.112f, .034f), new Vector2(.09f, .05f), new Vector2(.076f, .036f) }, 20, K, 1f, .92f); });
            Part("Spine2", cey ? mDark : mFur, b => b.Lathe(S, V(0, ny, nz), new[] { new Vector2(.086f, ch), new Vector2(.074f, .02f), new Vector2(.07f, -.02f) }, 20, K, 1f, .92f));
            string[] sb = { "Hips", "Spine", "Spine1", "Spine2" }; for (int i = 0; i < 4; i++)   // fermuar / kürk şerit
            {
                float y0 = i == 0 ? hipY - .05f : Bone(model.transform, sb[i]).position.y, y1 = i < 3 ? Bone(model.transform, sb[i + 1]).position.y : ny + (cey ? .07f : -.01f);
                if (cey) Part(sb[i], mDark, b => { for (int q = 0; q < 6; q++) { float a = Mathf.Lerp(y0, y1, q / 6f), c = Mathf.Lerp(y0, y1, (q + 1) / 6f); float Z(float y) => y > ny ? nz + .086f : Mathf.Max(Body(y, 0), .05f) + .026f; b.Beam(S, V(0, a, Z(a)), V(0, c, Z(c)), .011f, K); } });
                else Part(sb[i], mFur, b => { foreach (int e in new[] { -1, 1 }) for (int q = 0; q < 6; q++) { float a = Mathf.Lerp(y0, y1, q / 6f), c = Mathf.Lerp(y0, y1, (q + 1) / 6f); Vector3 Q(float y) => V(e * .064f, y, Mathf.Max(Body(y, e * .064f), .04f) + .013f); b.Beam(S, Q(a), Q(c), .026f, K); b.Ellipsoid(S, Q(c), Vector3.one * .0145f, 7, 5, K); } });
            }
            if (cey) Part("Spine2", mDark, b => { float y = Bone(model.transform, "Spine2").position.y; b.Beam(S, V(-.055f, y + .06f, Body(y + .06f, -.055f) + .018f), V(-.085f, y - .05f, Body(y - .05f, -.085f) + .018f), .007f, K); });
            else foreach (int e in new[] { -1, 1 }) Part("Spine1", mTop, b => { float y = Bone(model.transform, "Spine1").position.y; b.Box(S, V(e * .115f, y - .02f, Body(y, e * .11f) + .012f), V(.075f, .1f, .022f), K, true); b.Box(S, V(e * .115f, y + .035f, Body(y, e * .11f) + .018f), V(.08f, .03f, .022f), K, true); });
            float hx = 0, hz0 = 9, hz1 = -9; for (int i = 0; i < N; i++) if (Mathf.Abs(P[i].y - (hipY - .03f)) < .03f && !dom[i].Contains("Hand") && !dom[i].Contains("Arm")) { hx = Mathf.Max(hx, Mathf.Abs(P[i].x)); hz0 = Mathf.Min(hz0, P[i].z); hz1 = Mathf.Max(hz1, P[i].z); }
            Part("Hips", cey ? mTop : mFur, b => { float R = hx + .024f, sz = ((hz1 - hz0) * .5f + .026f) / R; b.Lathe(S, V(0, hipY - .055f, (hz0 + hz1) * .5f), new[] { new Vector2(R - .02f, -.02f), new Vector2(R + .004f, -.018f), new Vector2(R + .004f, .02f), new Vector2(R - .012f, .035f) }, 24, K, 1f, sz); });
            foreach (string e in new[] { "Left", "Right" }) Part(e + "ForeArm", cey ? mDark : mFur, b => { Vector3 h = Bone(model.transform, e + "Hand").position, a = Bone(model.transform, e + "ForeArm").position, d = (h - a).normalized; b.Set(Matrix4x4.TRS(h - d * (cey ? .02f : .035f), Quaternion.FromToRotation(Vector3.up, d), Vector3.one)); float R = cey ? .04f : .052f; b.Lathe(S, Vector3.zero, new[] { new Vector2(R - .006f, -.012f), new Vector2(R, -.008f), new Vector2(R, cey ? .012f : .03f), new Vector2(R - .012f, cey ? .016f : .036f) }, 14, K); });
        }
    }
}
