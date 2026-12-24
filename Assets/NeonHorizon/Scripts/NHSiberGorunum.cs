using System.Collections.Generic;
using UnityEngine;

namespace NeonHorizon
{
    /// <summary>
    /// Yetişkin NPC'lerin yarısında görünen donanım: yüz çizgisi, göz halkası, kol ve bacak plakası. Tür numarasına göre hep aynıdır; ragdoll da aynı parçayla düşer.
    /// Mesh'ler tür başına bir kez üretilip paylaşılır, parçalar kemiğe takılır ve NPC havuzuyla birlikte tekrar kullanılır. Kare başına iş yapmaz.
    /// </summary>
    public static class NHSiberGorunum
    {
        private static readonly string[,] Kemik = { { "Head", "Head" }, { "Head", "Head" }, { "Neck", "Neck" }, { "Head", "Head" }, { "LeftForeArm", "RightForeArm" }, { "LeftHand", "RightHand" }, { "LeftLeg", "RightLeg" } };
        private static readonly Dictionary<int, KeyValuePair<Mesh, Material[]>> mesh = new Dictionary<int, KeyValuePair<Mesh, Material[]>>(); private static Material neon; private static readonly List<Renderer> yeni = new List<Renderer>();
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] private static void Sifirla() { mesh.Clear(); yeni.Clear(); neon = null; }

        /// <summary>Beyaz liste: 1-16 ve 20-39 yetişkin. 40-43 çocuk; listede olmayan her tür de çocuk gibi korunur.</summary>
        public static bool Yetiskin(int v) => v >= 1 && v <= 16 || v >= 20 && v <= 39;
        public static bool Donanimli(int v) => Yetiskin(v) && System.Array.IndexOf(Dogal, v) < 0;
        /// <summary>İmplantsız azınlık: 36 yetişkin türün 6'sı. Bunlar hacklenemez.</summary>
        private static readonly int[] Dogal = { 3, 4, 7, 12, 26, 36 };

        /// <summary>NHModels.MakeHuman'dan bir kez çağrılır: kişiyi hedef listesine alır, donanımı varsa parçalarını takar.</summary>
        public static NHHumanoid Tak(NHHumanoid h, int v)
        {
            if (h == null) return h; NHSiberKisi k = h.gameObject.AddComponent<NHSiberKisi>(); k.Kur(h, v); if (!k.donanimli) return h;
            if (!NHSiberOlcu.Hepsi.TryGetValue(v, out NHSiberOlcu.Kisi o)) return h; if (neon != NHMaterials.Get(NHMat.Neon)) { mesh.Clear(); neon = NHMaterials.Get(NHMat.Neon); }
            Transform[] t = h.GetComponentsInChildren<Transform>(true); yeni.Clear();
            for (int i = 0; i < o.p.Length; i++)
            {
                NHSiberOlcu.Parca p = o.p[i]; if (p.tur < 6) continue;   /* yüz, boyun, kol ve el implantları modelin kendisinde */ Transform b = Bul(t, Kemik[p.tur, p.sag ? 1 : 0]); if (b == null) continue;
                if (!mesh.TryGetValue(v * 8 + i, out KeyValuePair<Mesh, Material[]> e) || e.Key == null) { NHMeshBuilder m = new NHMeshBuilder(); Yap(m, p, o.stil, v); Mesh q = m.ToMesh("Siber_" + v + "_" + i, out Material[] mats); mesh[v * 8 + i] = e = new KeyValuePair<Mesh, Material[]>(q, mats); }
                GameObject g = new GameObject("Siber") { layer = 2 }; g.transform.SetParent(b, false); g.AddComponent<MeshFilter>().sharedMesh = e.Key; MeshRenderer r = g.AddComponent<MeshRenderer>(); r.sharedMaterials = e.Value; r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; yeni.Add(r);
            }
            // Karakterin kendi LOD grubuna eklenir: uzakta motor kapatır, kod kontrol etmez
            LODGroup l = h.GetComponentInChildren<LODGroup>(true); if (l != null && yeni.Count > 0) { LOD[] a = l.GetLODs(); for (int i = 0; i < a.Length && i < 2; i++) { Renderer[] x = a[i].renderers, y = new Renderer[x.Length + yeni.Count]; x.CopyTo(y, 0); yeni.CopyTo(y, x.Length); a[i].renderers = y; } l.SetLODs(a); }
            yeni.Clear(); return h;
        }
        private static Transform Bul(Transform[] t, string ad) { foreach (Transform b in t) { int i = b.name.LastIndexOf(':'); if (i >= 0 && b.name.Length - i - 1 == ad.Length && string.CompareOrdinal(b.name, i + 1, ad, 0, ad.Length) == 0) return b; } return null; }

        // ------------------------------------------------------------ PARÇA ÜRETİMİ (kemik ekseninde)
        private static void Yap(NHMeshBuilder m, NHSiberOlcu.Parca p, int stil, int v)
        {
            int n = p.n.Length / 6; Vector3[] c = new Vector3[n], u = new Vector3[n]; for (int i = 0; i < n; i++) { c[i] = new Vector3(p.n[i * 6], p.n[i * 6 + 1], p.n[i * 6 + 2]) * 1e-4f; u[i] = new Vector3(p.n[i * 6 + 3], p.n[i * 6 + 4], p.n[i * 6 + 5]).normalized; }
            NHCol isik = stil == 1 ? (v % 2 == 0 ? NHCol.WarmWhite : NHCol.Amber) : stil == 2 ? NHCol.Orange : v % 2 == 0 ? NHCol.Magenta : NHCol.Cyan, metal = stil == 1 ? NHCol.P3 : stil == 2 ? NHCol.Rust : stil == 3 ? NHCol.Black : NHCol.Lead; NHMat mm = stil == 1 ? NHMat.PaintChrome : NHMat.PaintMatte;
            switch (p.tur)
            {
                case 3: Halka(m, c[0], u[0], isik); break;
                case 4: case 6:
                    // Plakalar arasında boşluk kalır; çizgi hepsini bağlar
                    for (int i = 0; i < n - 1; i++) Serit(m, mm, metal, Vector3.Lerp(c[i], c[i + 1], .06f), Vector3.Lerp(c[i], c[i + 1], .9f), u[i], u[i + 1], .034f, .025f, -.007f, .0045f);
                    for (int i = 0; i < n - 1; i++) Serit(m, NHMat.Neon, isik, c[i], c[i + 1], u[i], u[i + 1], .005f, .0035f, .003f, .0062f); break;
                default:
                    float w = p.tur == 5 ? .013f : p.tur == 2 ? .011f : .0075f; for (int i = 0; i < n - 1; i++) { Serit(m, mm, metal, c[i], c[i + 1], u[i], u[i + 1], w, w * .7f, -.002f, .0018f); Serit(m, NHMat.Neon, isik, c[i], c[i + 1], u[i], u[i + 1], w * .32f, w * .24f, .0012f, .0028f); }
                    Vector3 d = (c[n - 1] - c[n - 2]).normalized * w * .5f; Serit(m, NHMat.Neon, isik, c[n - 1] - d, c[n - 1] + d, u[n - 1], u[n - 1], w * 1.1f, w * .8f, -.001f, .0031f); break;
            }
        }
        /// <summary>İki yüzey noktası arasında yamuk kesitli şerit. w0 taban, w1 üst genişlik; y0, y1 yüzeyden yükseklik.</summary>
        private static void Serit(NHMeshBuilder m, NHMat k, NHCol r, Vector3 a, Vector3 b, Vector3 na, Vector3 nb, float w0, float w1, float y0, float y1)
        {
            Vector3 t = (b - a).normalized, sa = Vector3.Cross(na, t).normalized, sb = Vector3.Cross(nb, t).normalized;
            Vector3 a0 = a + na * y0 - sa * w0 * .5f, a1 = a + na * y1 - sa * w1 * .5f, a2 = a + na * y1 + sa * w1 * .5f, a3 = a + na * y0 + sa * w0 * .5f, b0 = b + nb * y0 - sb * w0 * .5f, b1 = b + nb * y1 - sb * w1 * .5f, b2 = b + nb * y1 + sb * w1 * .5f, b3 = b + nb * y0 + sb * w0 * .5f, u = na + nb;
            Dort(m, k, a1, b1, b2, a2, u, r); Dort(m, k, a0, b0, b1, a1, u - (sa + sb) * 2, r); Dort(m, k, a2, b2, b3, a3, u + (sa + sb) * 2, r); Dort(m, k, a0, a1, a2, a3, -t, r); Dort(m, k, b0, b1, b2, b3, t, r);
        }
        private static void Dort(NHMeshBuilder m, NHMat k, Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 dis, NHCol r) { if (Vector3.Dot(Vector3.Cross(b - a, c - a), dis) >= 0) m.Quad(k, a, b, c, d, r); else m.Quad(k, d, c, b, a, r); }
        private static void Halka(NHMeshBuilder m, Vector3 c, Vector3 n, NHCol r)
        {
            Vector3 x = Vector3.Cross(n, Vector3.forward).normalized, y = Vector3.Cross(x, n); c += n * .0007f; const int S = 14;
            for (int i = 0; i < S; i++) { float a = i * Mathf.PI * 2 / S, b = (i + 1) * Mathf.PI * 2 / S; Vector3 p = x * Mathf.Cos(a) + y * Mathf.Sin(a), q = x * Mathf.Cos(b) + y * Mathf.Sin(b); Dort(m, NHMat.Neon, c + p * .0034f, c + p * .0056f, c + q * .0056f, c + q * .0034f, n, r); }
        }
    }
}
