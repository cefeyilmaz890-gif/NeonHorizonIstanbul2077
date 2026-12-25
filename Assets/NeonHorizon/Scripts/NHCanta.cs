using System.Collections.Generic;
using UnityEngine;

namespace NeonHorizon
{
    /// <summary>Sokakta yürüyen bazı insanların sırt çantası. Gövdenin sırt ve göğüs çizgisi her insan türü için bir kez ölçülür; çanta sırta, askılar omuzdan göğse oturur.</summary>
    public static class NHCanta
    {
        private static readonly Dictionary<int, Mesh> ag = new Dictionary<int, Mesh>(); private static readonly Dictionary<int, Material[]> mat = new Dictionary<int, Material[]>();
        private static readonly NHCol[] Renk = { NHCol.DarkGrey, NHCol.Navy, NHCol.Black, NHCol.Teal, NHCol.Purple, NHCol.Sand };
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] private static void Sifirla() { ag.Clear(); mat.Clear(); }
        public static bool Tak(NHHumanoid h, int v, int renk)
        {
            if (h == null) return false; SkinnedMeshRenderer s = null; foreach (SkinnedMeshRenderer q in h.GetComponentsInChildren<SkinnedMeshRenderer>(true)) if (s == null || q.sharedMesh != null && s.sharedMesh != null && q.sharedMesh.vertexCount > s.sharedMesh.vertexCount) s = q; if (s == null || s.sharedMesh == null) return false;
            Transform om = null, k = h.transform; foreach (Transform t in h.GetComponentsInChildren<Transform>(true)) if (t.name.EndsWith(":Spine1") || t.name.EndsWith(":Spine2") && om == null) om = t; if (om == null) return false;
            int no = v * 8 + renk % Renk.Length; if (!ag.TryGetValue(no, out Mesh e) || e == null)
            {
                Mesh b = new Mesh(); s.BakeMesh(b, true); Vector3[] p = b.vertices; Matrix4x4 m = k.worldToLocalMatrix * s.transform.localToWorldMatrix; float y0 = k.InverseTransformPoint(om.position).y, sirt = 0, om1 = 0; const int N = 9; float[] on = new float[N], ar = new float[N]; for (int i = 0; i < N; i++) { on[i] = -9; ar[i] = 9; }
                for (int i = 0; i < p.Length; i++) { Vector3 q = m.MultiplyPoint3x4(p[i]); float x = Mathf.Abs(q.x); if (x < .13f && q.y > y0 - .12f && q.y < y0 + .2f) sirt = Mathf.Min(sirt, q.z); if (x > .075f && x < .125f && q.y > y0 - .1f && q.y < y0 + .42f) { om1 = Mathf.Max(om1, q.y); } p[i] = q; } if (om1 <= 0) om1 = y0 + .3f; float alt = y0 - .1f, ad = (om1 - alt) / N;
                foreach (Vector3 q in p) { float x = Mathf.Abs(q.x); int i = Mathf.FloorToInt((q.y - alt) / ad); if (x < .06f || x > .14f || i < 0 || i >= N) continue; on[i] = Mathf.Max(on[i], q.z); ar[i] = Mathf.Min(ar[i], q.z); } Object.Destroy(b); if (sirt > -.03f || sirt < -.45f) return false;
                NHMeshBuilder c = new NHMeshBuilder(); c.Set(Matrix4x4.identity); NHCol r = Renk[renk % Renk.Length], sr = r == NHCol.Black ? NHCol.DarkGrey : NHCol.Black; float cy = om1 - .25f, cz = sirt - .06f; Yumusak(c, r, new Vector3(0, cy, cz), new Vector3(.15f, .215f, .08f)); Yumusak(c, r, new Vector3(0, cy - .07f, cz - .08f), new Vector3(.115f, .1f, .035f)); c.Beam(NHMat.PaintMatte, new Vector3(-.105f, cy + .015f, cz - .1f), new Vector3(.105f, cy + .015f, cz - .1f), .006f, sr); c.Beam(NHMat.Neon, new Vector3(-.09f, cy + .07f, cz - .078f), new Vector3(.09f, cy + .07f, cz - .078f), .006f, renk % 2 == 0 ? NHCol.Cyan : NHCol.Magenta);
                foreach (int yan in new[] { -1, 1 }) { Vector3 o = new Vector3(yan * .07f, cy + .17f, sirt - .01f); void Git(Vector3 q) { Vector3 d = q - o; if (d.magnitude < .004f) return; c.Beam(NHMat.PaintMatte, o, q, .016f, sr); c.Beam(NHMat.PaintMatte, o + new Vector3(yan * .014f, 0, 0), q + new Vector3(yan * .014f, 0, 0), .016f, sr); o = q; } for (int i = N - 2; i < N; i++) if (ar[i] < 8) Git(new Vector3(yan * .09f, alt + (i + .5f) * ad, ar[i] - .008f)); Git(new Vector3(yan * .095f, om1 + .008f, 0)); for (int i = N - 1; i >= 1; i--) if (on[i] > -8) Git(new Vector3(yan * (.095f + (N - 1 - i) * .005f), alt + (i + .5f) * ad, on[i] + .008f)); Git(new Vector3(yan * .15f, alt + ad * .5f, 0)); Git(new Vector3(yan * .12f, cy - .16f, sirt - .01f)); }
                ag[no] = e = c.ToMesh("Canta_" + no, out Material[] mt); mat[no] = mt;
            }
            GameObject g = new GameObject("Canta") { layer = 2 }; g.transform.SetPositionAndRotation(k.position, k.rotation); g.transform.localScale = k.lossyScale; g.transform.SetParent(om, true); g.AddComponent<MeshFilter>().sharedMesh = e; MeshRenderer mr = g.AddComponent<MeshRenderer>(); mr.sharedMaterials = mat[no];
            LODGroup l = h.GetComponentInChildren<LODGroup>(true); if (l != null) { LOD[] a = l.GetLODs(); for (int i = 0; i < a.Length && i < 3; i++) { Renderer[] x = a[i].renderers, y = new Renderer[x.Length + 1]; x.CopyTo(y, 0); y[x.Length] = mr; a[i].renderers = y; } l.SetLODs(a); } return true;
        }
        private static void Yumusak(NHMeshBuilder c, NHCol r, Vector3 p, Vector3 b)
        {
            const float n = .42f; Vector3 K(float a, float t) { float U(float q) => Mathf.Sign(q) * Mathf.Pow(Mathf.Abs(q), n); return p + new Vector3(U(Mathf.Cos(t)) * U(Mathf.Cos(a)) * b.x, U(Mathf.Sin(t)) * b.y, U(Mathf.Cos(t)) * U(Mathf.Sin(a)) * b.z); }
            for (int j = 0; j < 10; j++) for (int i = 0; i < 20; i++) { float a0 = i / 20f * Mathf.PI * 2, a1 = (i + 1) / 20f * Mathf.PI * 2, t0 = (j / 10f - .5f) * Mathf.PI, t1 = ((j + 1) / 10f - .5f) * Mathf.PI; c.Quad(NHMat.PaintMatte, K(a0, t0), K(a0, t1), K(a1, t1), K(a1, t0), r); }
        }
    }
}
