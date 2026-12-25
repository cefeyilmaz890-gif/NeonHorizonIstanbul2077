using System.Collections.Generic;
using UnityEngine;

namespace NeonHorizon
{
    /// <summary>Oyuncunun çevresindeki gerçek ot. 8 m'lik karolar halinde, kare başına en çok bir karo kurulur; arazi renginin yeşil olduğu yerde çıkar.</summary>
    public class NHCim : MonoBehaviour
    {
        private const float K = 8; private const int R = 4, Adet = 620; private class Karo { public GameObject g; public Mesh m; public int x, z, l; public bool dolu; }
        // Dolu karelerin tablosu: her karede bütün listeyi taramak yerine tek bakış. Hepsi doluysa, kare değişene dek hiç taranmaz.
        private const int GEN = R * 2 + 1; private readonly bool[] var = new bool[4 * GEN * GEN]; private bool tamam; private int sonX, sonZ, tamamKat; private Vector3 sonP; private float hiz;
        // Karo tek karede değil, süre bütçesiyle ekilir: yarım kalan bir sonraki karede sürer.
        private Karo ekilen; private int ekQ; private NHRng ekR; private Vector3 ekO; private readonly System.Diagnostics.Stopwatch ekS = new System.Diagnostics.Stopwatch();
        private readonly List<Karo> karo = new List<Karo>(); private Material mat; private Transform cam; private readonly List<Vector3> v = new List<Vector3>(), n = new List<Vector3>(); private readonly List<Vector2> u = new List<Vector2>(); private readonly List<Color32> c = new List<Color32>(); private readonly List<int> ix = new List<int>();
        public int Ot { get; private set; }
        public static NHCim Kur(Transform kok, Camera kam)
        {
            Shader s = Resources.Load<Shader>("NeonHorizon/Shaders/NHCim"); if (s == null || !s.isSupported || NHMaterials.World == null) return null; NHCim q = new GameObject("Cim").AddComponent<NHCim>(); q.transform.SetParent(kok, false); q.cam = kam.transform; q.mat = new Material(s) { name = "NH_Cim" }; q.mat.SetFloat("_Smoothness", .22f); return q;
        }
        private void OnDestroy() { foreach (Karo k in karo) Destroy(k.m); if (mat != null) Destroy(mat); }
        private static readonly Unity.Profiling.ProfilerMarker olcIsaret = new Unity.Profiling.ProfilerMarker("NH Karo");
        public void Tick()
        { using Unity.Profiling.ProfilerMarker.AutoScope olcum = olcIsaret.Auto();
            Vector3 p = cam.position; int cx = Mathf.FloorToInt(p.x / K), cz = Mathf.FloorToInt(p.z / K); float dt = Mathf.Max(Time.unscaledDeltaTime, .001f); hiz = Mathf.Lerp(hiz, Mathf.Min(60, (p - sonP).magnitude / dt), .1f); sonP = p; int kat = hiz > 14 ? 1 : 4;   // hızlı giderken sık ot görünmez, yalnız ilk kat ekilir
            if (ekilen != null) { Ek(); return; } if (tamam && kat <= tamamKat && cx == sonX && cz == sonZ) return; tamam = false; sonX = cx; sonZ = cz; Karo bos = null; System.Array.Clear(var, 0, var.Length); foreach (Karo k in karo) { int vx = k.x - cx + R, vz = k.z - cz + R; if (vx >= 0 && vz >= 0 && vx <= 2 * R && vz <= 2 * R) var[k.l * GEN * GEN + vz * GEN + vx] = true; } foreach (Karo k in karo) if (Mathf.Abs(k.x - cx) > R + 1 || Mathf.Abs(k.z - cz) > R + 1 || k.l > 0 && (k.x - cx) * (k.x - cx) + (k.z - cz) * (k.z - cz) > 13) { if (k.g.activeSelf) k.g.SetActive(false); bos = k; }
            int ex = 0, ez = 0, el = 0, en = int.MaxValue; for (int l = 0; l < kat; l++) for (int j = -R; j <= R; j++) for (int i = -R; i <= R; i++) { int d = i * i + j * j; if (d > R * R + 4 || l > 0 && d > 6 || (d += l * 5) >= en) continue; if (!var[l * GEN * GEN + (j + R) * GEN + i + R]) { en = d; ex = cx + i; ez = cz + j; el = l; } }
            if (en == int.MaxValue) { tamam = true; tamamKat = kat; return; } if (bos == null) { bos = new Karo { g = new GameObject("Karo"), m = new Mesh { name = "Cim_Karo" } }; bos.g.transform.SetParent(transform, false); bos.m.MarkDynamic(); bos.g.AddComponent<MeshFilter>().sharedMesh = bos.m; MeshRenderer r = bos.g.AddComponent<MeshRenderer>(); r.sharedMaterial = mat; r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; karo.Add(bos); } bos.l = el; Doldur(bos, ex, ez);
        }
        private static float Yesil(float x, float z, out Color r) { // GetPixelBilinear ekran kartından yarım piksel (2,4 m) kayık okur; burada piksel ortası esas alınır
            Texture2D w = NHMaterials.World; float fx = (x + NHWorld.Half) / NHWorld.Size * w.width - .5f, fz = (z + NHWorld.Half) / NHWorld.Size * w.height - .5f; int ix0 = Mathf.FloorToInt(fx), iz0 = Mathf.FloorToInt(fz); fx -= ix0; fz -= iz0; r = Color.Lerp(Color.Lerp(w.GetPixel(ix0, iz0), w.GetPixel(ix0 + 1, iz0), fx), Color.Lerp(w.GetPixel(ix0, iz0 + 1), w.GetPixel(ix0 + 1, iz0 + 1), fx), fz); return r.g - (r.r + r.b) * .5f; }
        private void Doldur(Karo k, int x, int z)
        {
            Ot -= k.dolu ? 1 : 0; k.x = x; k.z = z; k.dolu = false; v.Clear(); n.Clear(); u.Clear(); c.Clear(); ix.Clear(); float X = x * K, Z = z * K, en = 0; for (int q = 0; q < 9; q++) en = Mathf.Max(en, Yesil(X + q % 3 * K * .5f, Z + q / 3 * K * .5f, out _)); if (en < .045f || NHWorld.HeightAt(X + 4, Z + 4) < .3f) { k.g.SetActive(false); return; }
            k.g.SetActive(false); ekilen = k; ekQ = 0; ekR = NHRng.At(x, z, 4099 + k.l * 131); ekO = new Vector3(X, NHWorld.HeightAt(X, Z), Z); Ek();
        }
        private void Ek()
        {
            Karo k = ekilen; float X = k.x * K, Z = k.z * K; NHRng r = ekR; Vector3 o = ekO; double sure = hiz > 14 ? 1.0 : 1.8; ekS.Restart(); for (int q = ekQ; q < Adet; q++)
            {
                if ((q & 15) == 15 && ekS.Elapsed.TotalMilliseconds > sure) { ekQ = q; ekR = r; return; }
                float px = X + r.Value * K, pz = Z + r.Value * K, s = Yesil(px, pz, out Color renk) + r.Range(-.012f, .012f); float h = r.Range(.10f, .22f) * (r.Value < .06f ? 1.7f : 1), a0 = r.Range(0, 6.283f), ton = r.Value; if (s < .052f) continue; float y = NHWorld.Ground(px, pz, 0).y; /* kaldırım +17, yol +7 cm: orada ot bitmez */
                if (!Physics.Raycast(new Vector3(px, y + 30, pz), Vector3.down, out RaycastHit t, 32, ~(1 << 2), QueryTriggerInteraction.Ignore) || t.point.y > y + .035f) continue; h *= Mathf.Clamp01((s - .045f) * 30); Vector3 kok = new Vector3(px, t.point.y - .01f, pz) - o;
                Color g = Color.Lerp(renk, new Color(.27f, .40f, .13f), .4f) * (.85f + ton * .4f); if (ton > .9f) g = new Color(.50f, .47f, .22f); Color32 dip = new Color(g.r, g.g, g.b, 0), uc = new Color(g.r, g.g, g.b, 1), ort = new Color(g.r, g.g, g.b, .55f);
                for (int b = 0; b < 4; b++) { float a = a0 + b * 1.7f, l = h * (1 - b * .13f); Vector3 d = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a)), e = new Vector3(-d.z, 0, d.x) * .011f, kk = kok + d * .03f, m = kk + Vector3.up * (l * .6f) + d * (l * .16f), w = kk + Vector3.up * l + d * (l * .45f); int i0 = v.Count; v.Add(kk - e); v.Add(kk + e); v.Add(m - e * .75f); v.Add(m + e * .75f); v.Add(w); Vector3 nn = (Vector3.up + d * .25f).normalized; for (int f = 0; f < 5; f++) { n.Add(nn); u.Add(new Vector2(l, 0)); } c.Add(dip); c.Add(dip); c.Add(ort); c.Add(ort); c.Add(uc); ix.Add(i0); ix.Add(i0 + 2); ix.Add(i0 + 1); ix.Add(i0 + 1); ix.Add(i0 + 2); ix.Add(i0 + 3); ix.Add(i0 + 2); ix.Add(i0 + 4); ix.Add(i0 + 3); }
            }
            ekilen = null; if (v.Count == 0) { k.g.SetActive(false); return; } k.dolu = true; Ot++; k.g.transform.localPosition = o; k.m.Clear(); k.m.SetVertices(v); k.m.SetNormals(n); k.m.SetUVs(0, u); k.m.SetColors(c); k.m.SetTriangles(ix, 0); k.g.SetActive(true);
        }
    }
}
