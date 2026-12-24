using System.Collections.Generic;
using UnityEngine;

namespace NeonHorizon
{
    /// <summary>Haritadaki gerçek mekân adlarını kapı üstü tabelası olarak yazar. Yakındaki bütün tabelalar tek mesh, tek çizimdir. (© OpenStreetMap)</summary>
    public partial class NHTabela : MonoBehaviour
    {
        private const string Harf = "ABCÇDEFGĞHIİJKLMNOÖPQRSŞTUÜVWXYZÂÎÛÉabcçdefgğhıijklmnoöpqrsştuüvwxyzâîûé0123456789&.,'’-+/!()· "; private const int Boy = 56;
        private static readonly Color32[] pano = { new Color32(20, 22, 28, 255), new Color32(150, 24, 28, 255), new Color32(18, 52, 98, 255), new Color32(236, 232, 222, 255), new Color32(16, 82, 58, 255), new Color32(196, 120, 18, 255), new Color32(74, 30, 88, 255), new Color32(60, 40, 28, 255) }, yazi = { new Color32(255, 214, 120, 255), new Color32(255, 250, 240, 255), new Color32(240, 248, 255, 255), new Color32(170, 24, 30, 255), new Color32(255, 246, 214, 255), new Color32(30, 18, 10, 255), new Color32(255, 170, 236, 255), new Color32(255, 226, 180, 255) };
        private Font font; private Mesh mesh; private Material mat; private Vector2 son = new Vector2(1e9f, 0); private float bekle; public int Sayi { get; private set; }
        private readonly List<Vector3> v = new List<Vector3>(); private readonly List<Vector2> u = new List<Vector2>(); private readonly List<Color32> c = new List<Color32>(); private readonly List<int> ix = new List<int>();
        private void Start()
        {
            Shader s = Resources.Load<Shader>("NeonHorizon/Shaders/NHYazi"); if (s == null || NHWorld.Pois == null) { enabled = false; return; } font = Font.CreateDynamicFontFromOSFont(new[] { "Bahnschrift", "Segoe UI Semibold", "Arial" }, Boy); mat = new Material(s) { name = "NH_Tabela" }; mesh = new Mesh { name = "Mekan_Tabelalari" }; mesh.MarkDynamic(); gameObject.AddComponent<MeshFilter>().sharedMesh = mesh; MeshRenderer r = gameObject.AddComponent<MeshRenderer>(); r.sharedMaterial = mat; r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; r.receiveShadows = false; Font.textureRebuilt += Yenilendi; PoiAyir(); YonKur();
        }
        private void OnDestroy() { Font.textureRebuilt -= Yenilendi; if (mesh != null) Destroy(mesh); if (mat != null) Destroy(mat); }
        private void Yenilendi(Font f) { if (f == font) son.x = 1e9f; }
        private static readonly Unity.Profiling.ProfilerMarker olcIsaret = new Unity.Profiling.ProfilerMarker("NH NHTabela");
        public void Tick(Vector3 p, float dt)
        { using Unity.Profiling.ProfilerMarker.AutoScope olcum = olcIsaret.Auto();
            if (!enabled || mesh == null || (bekle -= dt) > 0) return; bekle = .5f; Vector2 w = new Vector2(p.x, p.z); if ((w - son).sqrMagnitude < 900) return; son = w; font.RequestCharactersInTexture(Harf, Boy, FontStyle.Bold); mat.mainTexture = font.material.mainTexture; v.Clear(); u.Clear(); c.Clear(); ix.Clear(); Sayi = YonCizilen = 0;
            int ci = NHWorld.ChunkOf(p.x), cj = NHWorld.ChunkOf(p.z); for (int j = Mathf.Max(0, cj - 1); j <= Mathf.Min(39, cj + 1); j++) for (int i = Mathf.Max(0, ci - 1); i <= Mathf.Min(39, ci + 1); i++) { List<int> l = NHWorld.ChunkPois[j * 40 + i]; if (l != null) foreach (int k in l) if ((NHWorld.Pois[k].s - w).sqrMagnitude < 170 * 170 && !NHKilise.Onu(NHWorld.Pois[k].s)) Ekle(NHWorld.Pois[k], k); }
            for (int j = cj - 2; j <= cj + 2; j++) for (int i = ci - 2; i <= ci + 2; i++) if (yonIzgara.TryGetValue(j * 40 + i, out List<Yon> yl)) foreach (Yon y in yl) if ((y.p - p).sqrMagnitude < 240 * 240) YonCiz(y);
            mesh.Clear(); mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32; mesh.SetVertices(v); mesh.SetUVs(0, u); mesh.SetColors(c); mesh.SetTriangles(ix, 0); mesh.RecalculateBounds();
        }
        private void Dort(Vector3 a, Vector3 b, Vector3 d, Vector3 e, Color32 k) { int o = v.Count; v.Add(a); v.Add(b); v.Add(d); v.Add(e); for (int q = 0; q < 4; q++) { u.Add(new Vector2(-1, 0)); c.Add(k); } Yuz(o); }
        private void Yuz(int o) { ix.Add(o); ix.Add(o + 1); ix.Add(o + 2); ix.Add(o); ix.Add(o + 2); ix.Add(o + 3); }
        private void Ekle(NHWorld.Poi p, int id)
        {
            string ad = p.name; if (string.IsNullOrEmpty(ad) || poiEn[id] <= 0) return; p.w = poiEn[id]; if (ad.Length > 26) { int k = ad.LastIndexOf(' ', 25); ad = ad.Substring(0, k > 8 ? k : 26); } float en = 0; foreach (char ch in ad) if (font.GetCharacterInfo(ch, out CharacterInfo q, Boy, FontStyle.Bold)) en += q.advance; if (en < 1) return;
            float W = Mathf.Clamp(Mathf.Min(p.w - .2f, en * .0105f + .7f), 1.6f, 7.5f), H = .74f, s = Mathf.Min(.0105f, (W - .3f) / en), zemin = poiY[id], y0 = 3.1f; Quaternion don = Quaternion.Euler(0, p.yaw, 0); Vector3 o = new Vector3(p.s.x, zemin, p.s.y); Vector3 P(float x, float y, float z) => o + don * new Vector3(x, y0 + y, -z);
            int ren = p.type == 3 ? 3 : p.type == 4 ? 2 : (int)((uint)(id * 2654435761u) >> 29); Color32 b = pano[ren], kn = new Color32((byte)(b.r * .55f), (byte)(b.g * .55f), (byte)(b.b * .55f), 255); float h = W * .5f, z = .2f;
            Dort(P(-h, 0, z), P(-h, H, z), P(h, H, z), P(h, 0, z), b); Dort(P(-h, 0, 0), P(-h, H, 0), P(-h, H, z), P(-h, 0, z), kn); Dort(P(h, 0, z), P(h, H, z), P(h, H, 0), P(h, 0, 0), kn); Dort(P(-h, H, z), P(-h, H, 0), P(h, H, 0), P(h, H, z), kn); Dort(P(-h, 0, 0), P(-h, 0, z), P(h, 0, z), P(h, 0, 0), kn);
            float x0 = -en * s * .5f, yb = H * .5f - Boy * .36f * s; foreach (char ch in ad)
            {
                if (!font.GetCharacterInfo(ch, out CharacterInfo q, Boy, FontStyle.Bold)) continue; if (q.glyphWidth > 0) { int n = v.Count; v.Add(P(x0 + q.minX * s, yb + q.minY * s, z + .015f)); v.Add(P(x0 + q.minX * s, yb + q.maxY * s, z + .015f)); v.Add(P(x0 + q.maxX * s, yb + q.maxY * s, z + .015f)); v.Add(P(x0 + q.maxX * s, yb + q.minY * s, z + .015f)); u.Add(q.uvBottomLeft); u.Add(q.uvTopLeft); u.Add(q.uvTopRight); u.Add(q.uvBottomRight); for (int k = 0; k < 4; k++) c.Add(yazi[ren]); Yuz(n); } x0 += q.advance * s;
            }
            Sayi++; if ((id * 2654435761u >> 7) % 4 != 0 || NHKiraat.KiraatMi(id)) return; string dy = NHMetin.Sabit("duvar", id * 7 + 3); if (dy == null) return;   // dükkânın üstüne sprey yazı
            float dn = 0; foreach (char ch in dy) if (font.GetCharacterInfo(ch, out CharacterInfo q, Boy, FontStyle.Bold)) dn += q.advance; if (dn < 1) return; float ds = Mathf.Min(.0062f, (p.w - .6f) / dn), dx = -dn * ds * .5f, eg = ((id * 13 & 7) - 3.5f) * .008f; Color32 dr = pano[(id * 5 + 1) & 7]; dr = new Color32((byte)Mathf.Min(255, dr.r + 90), (byte)Mathf.Min(255, dr.g + 90), (byte)Mathf.Min(255, dr.b + 90), 215);
            foreach (char ch in dy) { if (!font.GetCharacterInfo(ch, out CharacterInfo q, Boy, FontStyle.Bold)) continue; if (q.glyphWidth > 0) { int n = v.Count; Vector3 D(float x, float yy) => P(x + (yy - 1.5f) * .2f, yy + x * eg, .06f); float t = 1.5f; v.Add(D(dx + q.minX * ds, t + q.minY * ds)); v.Add(D(dx + q.minX * ds, t + q.maxY * ds)); v.Add(D(dx + q.maxX * ds, t + q.maxY * ds)); v.Add(D(dx + q.maxX * ds, t + q.minY * ds)); u.Add(q.uvBottomLeft); u.Add(q.uvTopLeft); u.Add(q.uvTopRight); u.Add(q.uvBottomRight); for (int k = 0; k < 4; k++) c.Add(dr); Yuz(n); } dx += q.advance * ds; }
        }
    }
}
