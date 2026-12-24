using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace NeonHorizon.EditorTools
{
    public static partial class NHKarakter
    {
        /// <summary>BLENDER_ASSETS/hareket/*.hrk (Mixamo ve Rokoko hareketlerinin ortak biçimi) dosyalarını oyun iskeletine klip olarak işler, denetleyicilere ekler.</summary>
        public static string Hareketler()
        {
            log.Clear(); GameObject dst = Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(Ins + "Ceyhun.fbx")); dst.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity); int N = Bn.Length; Transform[] B = Bn.Select(b => Bone(dst.transform, b)).ToArray(); int I(string n) => System.Array.IndexOf(Bn, n);
            float kalca = B[0].position.y, taban = B[I("LeftFoot")].position.y; Vector3 rest = B[0].position; int fl = I("LeftFoot"), fr = I("RightFoot"), tl = I("LeftToeBase"), tr = I("RightToeBase"); float tabanUc = B[tl].position.y;
            foreach (string s in new[] { "Left", "Right" }) { float x = s == "Left" ? -1 : 1; foreach (string[] p in new[] { new[] { "Arm", "ForeArm" }, new[] { "ForeArm", "Hand" }, new[] { "UpLeg", "Leg" }, new[] { "Leg", "Foot" } }) { int a = I(s + p[0]), c = I(s + p[1]); B[a].rotation = Quaternion.FromToRotation(B[c].position - B[a].position, p[0].EndsWith("Arm") ? new Vector3(x, 0, 0) : Vector3.down) * B[a].rotation; } }
            Quaternion[] bt = B.Select(t => t.rotation).ToArray(); string[] yol = B.Select(t => AnimationUtility.CalculateTransformPath(t, dst.transform)).ToArray(), xy = { "x", "y", "z", "w" }; string[] tek = { "Cekilme", "Kalk", "YereCok", "CanCekis" };
            AnimatorController[] cs = new[] { "Erkek", "Kadin" }.Select(x => AssetDatabase.LoadAssetAtPath<AnimatorController>(Ins + "Anim/" + x + ".controller")).ToArray();
            foreach (string f in Directory.GetFiles("E:/NEON_HORIZON_STUDIO/BLENDER_ASSETS/hareket", "*.hrk"))
            {
                string ad = Path.GetFileNameWithoutExtension(f); using BinaryReader rd = new BinaryReader(File.OpenRead(f)); int n = rd.ReadInt32(); float fps = rd.ReadSingle(); rd.ReadInt32(); Quaternion[,] R = new Quaternion[n, N]; Vector3[] P = new Vector3[n]; float alt = 1e3f; bool otur = ad.StartsWith("Otur");
                for (int k = 0; k < n; k++)
                {
                    Vector3 p = new Vector3(rd.ReadSingle(), rd.ReadSingle(), rd.ReadSingle()) * kalca; B[0].position = rest + p; for (int i = 0; i < N; i++) { Quaternion q = new Quaternion(rd.ReadSingle(), rd.ReadSingle(), rd.ReadSingle(), rd.ReadSingle()), ab = Bn[i] == "LeftArm" || Bn[i] == "LeftForeArm" || Bn[i] == "LeftHand" ? Quaternion.Euler(0, 0, -4) : Bn[i] == "RightArm" || Bn[i] == "RightForeArm" || Bn[i] == "RightHand" ? Quaternion.Euler(0, 0, 4) : Quaternion.identity; B[i].rotation = q * ab * bt[i]; Quaternion r = B[i].localRotation; if (k > 0 && Quaternion.Dot(r, R[k - 1, i]) < 0) r = new Quaternion(-r.x, -r.y, -r.z, -r.w); R[k, i] = r; }
                    P[k] = p; alt = Mathf.Min(alt, Mathf.Min(B[fl].position.y, B[fr].position.y) - taban, Mathf.Min(B[tl].position.y, B[tr].position.y) - tabanUc);
                }
                float ort = P.Average(p => p.y); Vector3 L(int k) { Vector3 p = P[k]; p.y = otur ? p.y - ort : p.y - alt; B[0].position = rest + p; return B[0].localPosition; }
                AnimationClip o = new AnimationClip { frameRate = 30, name = ad }; int top = 0;
                // Az anahtar: ara kareler doğrusal geçişten sapmıyorsa yazılmaz
                for (int i = 0; i < N; i++)
                {
                    System.Collections.Generic.List<int> sec = new System.Collections.Generic.List<int> { 0 }; int a = 0; while (a < n - 1) { int e = a + 1; while (e + 1 < n && e + 1 - a <= 12) { bool iyi = true; for (int m = a + 1; m <= e && iyi; m++) iyi = Quaternion.Angle(Quaternion.Slerp(R[a, i], R[e + 1, i], (m - a) / (float)(e + 1 - a)), R[m, i]) < .7f; if (!iyi) break; e++; } sec.Add(e); a = e; }
                    top += sec.Count; for (int e = 0; e < 4; e++) o.SetCurve(yol[i], typeof(Transform), "localRotation." + xy[e], new AnimationCurve(sec.Select(k => new Keyframe(k / fps, R[k, i][e])).ToArray()).Yumusat());
                }
                Vector3[] h = Enumerable.Range(0, n).Select(L).ToArray(); for (int e = 0; e < 3; e++) o.SetCurve(yol[0], typeof(Transform), "localPosition." + xy[e], new AnimationCurve(Enumerable.Range(0, n).Where(k => k % 2 == 0 || k == n - 1).Select(k => new Keyframe(k / fps, h[k][e])).ToArray()).Yumusat());
                o.EnsureQuaternionContinuity(); AnimationClipSettings st = AnimationUtility.GetAnimationClipSettings(o); st.loopTime = System.Array.IndexOf(tek, ad) < 0; AnimationUtility.SetAnimationClipSettings(o, st); string yer = Ins + "Anim/h_" + ad + ".anim"; AnimationClip eski = AssetDatabase.LoadAssetAtPath<AnimationClip>(yer); if (eski != null) { EditorUtility.CopySerialized(o, eski); o = eski; } else AssetDatabase.CreateAsset(o, yer);
                foreach (AnimatorController ct in cs) { AnimatorStateMachine m = ct.layers[0].stateMachine; AnimatorState s = m.states.Select(x => x.state).FirstOrDefault(x => x.name == ad); if (s == null) s = m.AddState(ad); s.motion = o; if (ad.StartsWith("Yuru") || ad.StartsWith("Kos")) { s.speedParameterActive = true; s.speedParameter = "Rate"; } EditorUtility.SetDirty(ct); }
                log.AppendLine("KLIP " + ad + " " + o.length.ToString("0.0") + " sn, anahtar " + top + " / " + n * N + ", zemin " + alt.ToString("0.00"));
            }
            Object.DestroyImmediate(dst); AssetDatabase.SaveAssets(); return log.ToString();
        }
        private static AnimationCurve Yumusat(this AnimationCurve c) { for (int i = 0; i < c.length; i++) c.SmoothTangents(i, 0); return c; }
    }
}
