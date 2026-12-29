using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace NeonHorizon
{
    public enum NHMat
    {
        Terrain, TerrainFar, Pave, Street, Avenue, Highway, FacadeApt, FacadeOffice, FacadeGlass, FacadeInd,
        Shop, Concrete, Solid, Paint, PaintMatte, PaintChrome, Neon, Lamp, Sign, Sign2, Ad, SignalA, SignalB, Glow, Yaprak, VitrayCam,
        // İç mekân kaplamaları (Resources/NeonHorizon/Ic/Mat)
        IcMermerBeyaz, IcMermerSiyah, IcMermerKrem, IcMermerGri, IcOniks, IcTraverten, IcTerrazzo, IcDama, IcFayans, IcLinolyum, IcTavan, IcParke, IcMese, IcGul, IcLambri, IcHaliLacivert, IcHaliBej, IcKadife, IcDeri, IcSiva, IcJakar, IcCini, IcCamiHali, IcKalemIsi, IcCam, IcTabela, IcKizil, IcCity, IcEjutsu, IcKafeTas, IcEskiMese, IcTabaDeri, IcKaraAhsap, IcIkona, IcKafeEsya, FacadeEski, IcRevzen, IcKundekari, ArabaDoku, IcAfis, Count
    }

    /// <summary>16x16 palet: Solid / Paint / Neon / Lamp malzemeleri tek texture paylaşır (az draw call).</summary>
    public enum NHCol
    {
        Black, DarkGrey, Grey, LightGrey, White, Concrete, Brick, Wood, WoodDark, Sand, Leaf1, Leaf2, Leaf3, Trunk, Red, Orange,
        Yellow, Green, Teal, Blue, Navy, Purple, Magenta, Pink, Cyan, Amber, Violet, Lime, Skin1, Skin2, Skin3, Hair,
        Denim, Jacket, Boot, Glass, Rust, Cream, Stone, Lead, WarmWhite, ColdWhite, SignalRed, SignalGreen, Hull, Deck, Rubber, Chrome,
        P0, P1, P2, P3, P4, P5, P6, P7, P8, P9, P10, P11, P12, P13, P14, P15, Count
    }

    /// <summary>Arka plan thread'inde doldurulabilen, malzeme başına submesh üreten mesh kurucu.</summary>
    public class NHMeshBuilder
    {
        public class Sub
        {
            public readonly List<Vector3> v = new List<Vector3>(), n = new List<Vector3>();
            public readonly List<Vector4> t = new List<Vector4>();
            public readonly List<Vector2> uv = new List<Vector2>();
            public readonly List<Color32> c = new List<Color32>();
            public readonly List<int> i = new List<int>(); public long boy;
        }
        public readonly Sub[] subs = new Sub[(int)NHMat.Count]; public List<NHPark> park;   // ağa işlenen, sonradan binilebilen arabalar
        /// <summary>Yerel -> üretim dönüşümü (Push ile değişir).</summary>
        public Matrix4x4 M = Matrix4x4.identity;
        private bool identity = true;

        public void Set(Vector3 p, float yaw) { M = Matrix4x4.TRS(p, Quaternion.Euler(0, yaw, 0), Vector3.one); identity = false; }
        public void Set(Matrix4x4 m) { M = m; identity = false; }
        public void Reset() { M = Matrix4x4.identity; identity = true; }

        public Sub Get(NHMat m) => subs[(int)m] ?? (subs[(int)m] = havuz < 0 ? new Sub() : NHPaket.SubAl(havuz + (int)m));
        /// <summary>0 ve üstü: listeler NHPaket havuzundan gelir (yalnızca mahalle üretimi).</summary>
        public int havuz = -1;
        public static Vector2 Pal(NHCol c) => new Vector2(((int)c % 16 + 0.5f) / 16f, ((int)c / 16 + 0.5f) / 16f);

        public int Vert(Sub s, Vector3 p, Vector3 n, Vector2 uv, Vector3 tan, Color32 c)
        {
            if (!identity) { p = M.MultiplyPoint3x4(p); n = M.MultiplyVector(n).normalized; tan = M.MultiplyVector(tan).normalized; }
            s.v.Add(p); s.n.Add(n); s.uv.Add(uv); s.t.Add(new Vector4(tan.x, tan.y, tan.z, -1f)); s.c.Add(c);
            return s.v.Count - 1;
        }

        /// <summary>Binanın yerinden türeyen cephe çeşidi (sıva, tuğla, renk).</summary>
        public Color32 Kind => new Color32(255, (byte)((Mathf.Abs(Mathf.RoundToInt(M.m03 * 3.1f) * 73 ^ Mathf.RoundToInt(M.m23 * 2.7f) * 151)) % 250), 255, 255);
        private static readonly Color32 W = new Color32(255, 255, 255, 255);

        /// <summary>Önden bakınca a sol-alt, b sol-üst, c sağ-üst, d sağ-alt.</summary>
        public void Quad(NHMat m, Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector2 uvMin, Vector2 uvMax, Color32? col = null)
        {
            Sub s = Get(m); Vector3 n = Vector3.Cross(b - a, c - a); if (n.sqrMagnitude < 1e-10f) { Vector3 n2 = Vector3.Cross(c - a, d - a); if (n2.sqrMagnitude > n.sqrMagnitude) n = n2; } float nb = n.magnitude; n = nb > 1e-14f ? n / nb : Vector3.up; Vector3 t = d - a; float tb = t.magnitude; t = tb > 1e-9f ? t / tb : Vector3.right; Color32 k = col ?? W;
            int i = Vert(s, a, n, uvMin, t, k);
            Vert(s, b, n, new Vector2(uvMin.x, uvMax.y), t, k); Vert(s, c, n, uvMax, t, k); Vert(s, d, n, new Vector2(uvMax.x, uvMin.y), t, k);
            s.i.Add(i); s.i.Add(i + 1); s.i.Add(i + 2); s.i.Add(i); s.i.Add(i + 2); s.i.Add(i + 3);
        }
        /// <summary>Köşe köşe doku koordinatı verilen yüzey (yamuk ve kemerli parçalar için).</summary>
        public void QuadUV(NHMat m, Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector2 ua, Vector2 ub, Vector2 uc, Vector2 ud)
        {
            Sub s = Get(m); Vector3 n = Vector3.Cross(b - a, c - a); if (n.sqrMagnitude < 1e-10f) n = Vector3.Cross(c - a, d - a); n = n.sqrMagnitude > 1e-14f ? n.normalized : Vector3.up; Vector3 t = (d - a).sqrMagnitude > 1e-8f ? (d - a).normalized : (c - b).normalized; int i = Vert(s, a, n, ua, t, W); Vert(s, b, n, ub, t, W); Vert(s, c, n, uc, t, W); Vert(s, d, n, ud, t, W); s.i.Add(i); s.i.Add(i + 1); s.i.Add(i + 2); s.i.Add(i); s.i.Add(i + 2); s.i.Add(i + 3);
        }
        public void Quad(NHMat m, Vector3 a, Vector3 b, Vector3 c, Vector3 d, NHCol col) { Vector2 p = Pal(col); Quad(m, a, b, c, d, p, p); }

        /// <summary>Paletli kutu; c merkez.</summary>
        public void Box(NHMat m, Vector3 c, Vector3 size, NHCol col, bool bottom = false)
        {
            Vector2 p = Pal(col); Kutu(m, c, size, p, p, p, p, bottom);
        }
        public void Box(NHMat m, Vector3 c, Vector3 size, System.Func<float, float, Vector2> uv, Vector2 uv0, bool bottom = false) => Kutu(m, c, size, uv0, uv(size.x, size.y), uv(size.z, size.y), uv(size.x, size.z), bottom);
        private void Kutu(NHMat m, Vector3 c, Vector3 size, Vector2 uv0, Vector2 f, Vector2 g, Vector2 t, bool bottom)
        {
            float x = size.x * .5f, y = size.y * .5f, z = size.z * .5f;
            Vector3 P(float a, float b, float d) => new Vector3(c.x + a * x, c.y + b * y, c.z + d * z);
            Quad(m, P(-1, -1, -1), P(-1, 1, -1), P(1, 1, -1), P(1, -1, -1), uv0, f);
            Quad(m, P(1, -1, 1), P(1, 1, 1), P(-1, 1, 1), P(-1, -1, 1), uv0, f);
            Quad(m, P(1, -1, -1), P(1, 1, -1), P(1, 1, 1), P(1, -1, 1), uv0, g);
            Quad(m, P(-1, -1, 1), P(-1, 1, 1), P(-1, 1, -1), P(-1, -1, -1), uv0, g);
            Quad(m, P(-1, 1, -1), P(-1, 1, 1), P(1, 1, 1), P(1, 1, -1), uv0, t);
            if (bottom) Quad(m, P(-1, -1, 1), P(-1, -1, -1), P(1, -1, -1), P(1, -1, 1), uv0, t);
        }

        /// <summary>Metre ölçekli dokulu kutu (beton, kaldırım).</summary>
        public void TexBox(NHMat m, Vector3 c, Vector3 size, float tile, bool bottom = false) =>
            Box(m, c, size, (w, h) => new Vector2(w / tile, h / tile), Vector2.zero, bottom);

        /// <summary>Dönel yüzey: profil (yarıçap, y). Kubbe, kule, minare, teker, gövde...</summary>
        public void Lathe(NHMat m, Vector3 c, Vector2[] prof, int seg, NHCol col, float sx = 1f, float sz = 1f)
        {
            Sub s = Get(m); Vector2 uv = Pal(col); int st = s.v.Count;
            for (int j = 0; j < prof.Length; j++)
            {
                Vector2 d = (prof[Mathf.Min(prof.Length - 1, j + 1)] - prof[Mathf.Max(0, j - 1)]).normalized;
                for (int k = 0; k <= seg; k++)
                {
                    float a = k * Mathf.PI * 2f / seg; float ca = Mathf.Cos(a), sa = Mathf.Sin(a);
                    Vert(s, new Vector3(c.x + ca * prof[j].x * sx, c.y + prof[j].y, c.z + sa * prof[j].x * sz),
                        new Vector3(ca * d.y / sx, -d.x, sa * d.y / sz).normalized, uv, new Vector3(-sa, 0, ca), W);
                }
            }
            for (int j = 0; j < prof.Length - 1; j++) for (int k = 0; k < seg; k++)
            {
                int a = st + j * (seg + 1) + k, b = a + seg + 1;
                s.i.Add(a); s.i.Add(b); s.i.Add(b + 1); s.i.Add(a); s.i.Add(b + 1); s.i.Add(a + 1);
            }
        }
        public void Cylinder(NHMat m, Vector3 baseC, float r0, float r1, float h, int seg, NHCol col) =>
            Lathe(m, baseC, new[] { new Vector2(r0, 0), new Vector2(r1, h), new Vector2(r1, h), new Vector2(0.001f, h) }, seg, col);

        public void Ellipsoid(NHMat m, Vector3 c, Vector3 r, int seg, int rings, NHCol col)
        {
            Vector2[] p = new Vector2[rings + 1];
            for (int i = 0; i <= rings; i++) { float a = -Mathf.PI * .5f + Mathf.PI * i / rings; p[i] = new Vector2(Mathf.Max(0.001f, Mathf.Cos(a)) * r.x, Mathf.Sin(a) * r.y); }
            Lathe(m, c, p, seg, col, 1f, r.z / r.x);
        }

        /// <summary>Yuvarlatılmış kesitli, uçlara doğru incelen kavisli parça (tampon, etek, rüzgarlık). boyuna: false x, true z boyunca uzanır. yay: uçların derinlikte geri kaçması (işaretli), kalk: uçların yükselmesi, ince: uçta incelme oranı.</summary>
        public void Kavis(NHMat m, Vector3 c, float en, float boy, float der, float yay, float kalk, float ince, NHCol col, bool boyuna = false)
        {
            const int N = 14, R = 16; Sub s = Get(m); Vector2 uv = Pal(col); int st = s.v.Count; Vector3 T(float u, float y, float d) => boyuna ? new Vector3(d, y, u) : new Vector3(u, y, d); Vector3 ek = T(1, 0, 0); Vector3[] p = new Vector3[(N + 1) * (R + 1)], n = new Vector3[p.Length];
            for (int i = 0; i <= N; i++)
            {
                float t = -1 + 2f * i / N, t2 = t * t, k = 1 - ince * t2 * t2, h = boy * .5f * k, d = der * .5f * k;
                for (int j = 0; j <= R; j++) { float a = j * Mathf.PI * 2 / R, x = Mathf.Cos(a), y = Mathf.Sin(a), sx = Mathf.Sign(x) * Mathf.Pow(Mathf.Abs(x), .55f), sy = Mathf.Sign(y) * Mathf.Pow(Mathf.Abs(y), .55f); p[i * (R + 1) + j] = c + T(t * en * .5f, kalk * t2 + sy * h, -yay * t2 + sx * d); n[i * (R + 1) + j] = T(0, Mathf.Sign(y) * Mathf.Pow(Mathf.Abs(y), 1.45f) / Mathf.Max(h, .001f), Mathf.Sign(x) * Mathf.Pow(Mathf.Abs(x), 1.45f) / Mathf.Max(d, .001f)).normalized; }
            }
            for (int q = 0; q < p.Length; q++) Vert(s, p[q], n[q], uv, ek, W);
            void Uc(int i0, int i1, int i2, Vector3 q0, Vector3 q1, Vector3 q2, Vector3 yon) { bool ters = Vector3.Dot(Vector3.Cross(q1 - q0, q2 - q0), yon) < 0; s.i.Add(i0); s.i.Add(ters ? i2 : i1); s.i.Add(ters ? i1 : i2); }
            for (int i = 0; i < N; i++) for (int j = 0; j < R; j++) { int a = i * (R + 1) + j, b = a + R + 1; Vector3 y = n[a] + n[a + 1]; Uc(st + a, st + b, st + b + 1, p[a], p[b], p[b + 1], y); Uc(st + a, st + b + 1, st + a + 1, p[a], p[b + 1], p[a + 1], y); }
            foreach (int i in new[] { 0, N }) { Vector3 yon = i == 0 ? -ek : ek, o = c + T((i == 0 ? -.5f : .5f) * en, kalk, -yay); int v0 = Vert(s, o, yon, uv, Vector3.up, W); for (int j = 0; j <= R; j++) Vert(s, p[i * (R + 1) + j], yon, uv, Vector3.up, W); for (int j = 0; j < R; j++) Uc(v0, v0 + 1 + j, v0 + 2 + j, o, p[i * (R + 1) + j], p[i * (R + 1) + j + 1], yon); }
        }

        /// <summary>İki nokta arası kiriş/kablo.</summary>
        public void Beam(NHMat m, Vector3 a, Vector3 b, float w, NHCol col)
        {
            Vector3 d = (b - a).normalized; Vector3 r = Vector3.Cross(Mathf.Abs(d.y) > .95f ? Vector3.right : Vector3.up, d).normalized * (w * .5f);
            Vector3 u = Vector3.Cross(d, r).normalized * (w * .5f);
            Quad(m, a - r - u, b - r - u, b - r + u, a - r + u, col); Quad(m, b + r - u, a + r - u, a + r + u, b + r + u, col);
            Quad(m, a - r + u, b - r + u, b + r + u, a + r + u, col); Quad(m, a + r - u, b + r - u, b - r - u, a - r - u, col);
        }

        /// <summary>Loft: z ekseni boyunca kesitler (x yarı genişlik, y alt, y üst). Araba ve tekne gövdeleri.</summary>
        public void Hull(NHMat m, float[] z, float[] halfTop, float[] halfBot, float[] yBot, float[] yTop, NHCol col, bool cap = true)
        {
            for (int i = 0; i < z.Length - 1; i++)
            {
                Vector3 A(int s) => new Vector3(s * halfBot[i], yBot[i], z[i]); Vector3 B(int s) => new Vector3(s * halfTop[i], yTop[i], z[i]);
                Vector3 C(int s) => new Vector3(s * halfTop[i + 1], yTop[i + 1], z[i + 1]); Vector3 D(int s) => new Vector3(s * halfBot[i + 1], yBot[i + 1], z[i + 1]);
                Quad(m, A(1), B(1), C(1), D(1), col); Quad(m, D(-1), C(-1), B(-1), A(-1), col);
                Quad(m, B(-1), C(-1), C(1), B(1), col); Quad(m, D(-1), A(-1), A(1), D(1), col);
            }
            if (!cap) return; int e = z.Length - 1;
            Quad(m, new Vector3(-halfBot[0], yBot[0], z[0]), new Vector3(-halfTop[0], yTop[0], z[0]), new Vector3(halfTop[0], yTop[0], z[0]), new Vector3(halfBot[0], yBot[0], z[0]), col);
            Quad(m, new Vector3(halfBot[e], yBot[e], z[e]), new Vector3(halfTop[e], yTop[e], z[e]), new Vector3(-halfTop[e], yTop[e], z[e]), new Vector3(-halfBot[e], yBot[e], z[e]), col);
        }

        /// <summary>Glow atlası: 0 yer ışık havuzu, 1 ışık konisi, 2 hologram, 3 parlama.</summary>
        public void GlowQuad(Vector3 a, Vector3 b, Vector3 c, Vector3 d, int cell, Color32 col)
        {
            Vector2 o = new Vector2((cell % 2) * .5f, (cell / 2) * .5f);
            Quad(NHMat.Glow, a, b, c, d, o + new Vector2(.01f, .01f), o + new Vector2(.49f, .49f), col);
        }
        public void GroundGlow(Vector3 p, float r, Color32 col) => GlowQuad(p + new Vector3(-r, 0, -r), p + new Vector3(-r, 0, r), p + new Vector3(r, 0, r), p + new Vector3(r, 0, -r), 0, col);

        /// <summary>Tabela atlası: 0-19 yatay (2:1), 20-27 dikey (1:3).</summary>
        /// <summary>Reklam atlası: 0-15 küçük panolar (sol üstte 4x4), 16-27 sol yarıdaki, 28-43 sağ yarıdaki büyük panolar. AdSay dolu olanların sayısıdır.</summary>
        public const int AdSay = 33, SeritSay = 18; /// <summary>3:1 küçük pano: 33. yuvadan başlayarak her yuvada altlı üstlü iki tane.</summary>
        public static void SeritUV(int k, out Vector2 a, out Vector2 b) { AdUV(33 + k / 2, out a, out b); float o = Mathf.Lerp(a.y, b.y, .5f); if (k % 2 == 0) a.y = o + .0012f; else b.y = o - .0012f; }
        /// <summary>Küçük pano: M uzayında, ön yüzü -z (arka: +z). c orta nokta, w genişlik.</summary>
        public void Serit(int k, Vector3 c, float w, bool arka) { float h = w / 3, x = arka ? -w * .5f : w * .5f, z = arka ? .06f : -.06f; SeritUV(k, out Vector2 a, out Vector2 b); Quad(NHMat.Ad, c + new Vector3(-x, -h * .5f, z), c + new Vector3(-x, h * .5f, z), c + new Vector3(x, h * .5f, z), c + new Vector3(x, -h * .5f, z), a, b); }
        public static void AdUV(int id, out Vector2 a, out Vector2 b) { if (id < 16) { a = new Vector2(id % 4 * .125f + .0008f, (15 - id / 4) * .0625f + .0008f); b = a + new Vector2(.1234f, .0609f); } else { bool sag = id >= 28; int k = sag ? id - 28 : id - 12; a = new Vector2((sag ? .5f : 0) + k % 2 * .25f + .0008f, (7 - k / 2) * .125f + .0008f); b = a + new Vector2(.2484f, .1234f); } }
        public static void SignUV(int id, out Vector2 a, out Vector2 b)
        {
            const float e = .002f;
            if (id < 20) { a = new Vector2((id % 4) * .25f + e, 1f - (id / 4 + 1) * .125f + e); b = a + new Vector2(.25f - 2 * e, .125f - 2 * e); }
            else { a = new Vector2((id - 20) * .125f + e, e); b = a + new Vector2(.125f - 2 * e, .375f - 2 * e); }
        }

        public bool Empty { get { foreach (Sub s in subs) if (s != null && s.i.Count > 0) return false; return true; } }

        public Mesh ToMesh(string name, out Material[] mats)
        {
            int total = 0, cnt = 0; foreach (Sub s in subs) if (s != null && s.i.Count > 0) { total += s.v.Count; cnt++; }
            List<Vector3> v = new List<Vector3>(total), n = new List<Vector3>(total); List<Vector4> t = new List<Vector4>(total);
            List<Vector2> uv = new List<Vector2>(total); List<Color32> c = new List<Color32>(total);
            mats = new Material[cnt]; int[] baseV = new int[cnt]; Sub[] act = new Sub[cnt]; int k = 0;
            for (int m = 0; m < subs.Length; m++)
            {
                Sub s = subs[m]; if (s == null || s.i.Count == 0) continue;
                baseV[k] = v.Count; act[k] = s; mats[k++] = NHMaterials.Get((NHMat)m);
                v.AddRange(s.v); n.AddRange(s.n); t.AddRange(s.t); uv.AddRange(s.uv); c.AddRange(s.c);
            }
            Mesh mesh = new Mesh { name = name, indexFormat = total > 65000 ? IndexFormat.UInt32 : IndexFormat.UInt16 };
            mesh.SetVertices(v); mesh.SetNormals(n); mesh.SetTangents(t); mesh.SetUVs(0, uv); mesh.SetColors(c);
            mesh.subMeshCount = cnt;
            for (int i = 0; i < cnt; i++) mesh.SetTriangles(act[i].i, i, true, baseV[i]);
            mesh.RecalculateBounds();
            return mesh;
        }

        public GameObject ToObject(string name, Transform parent, bool shadows = true)
        {
            GameObject go = new GameObject(name); go.transform.SetParent(parent, false);
            if (Empty) return go;
            Mesh ag = ToMesh(name, out Material[] mats); go.AddComponent<MeshFilter>().sharedMesh = ag; if (park != null) NHPark.Yaz(this, ag);
            MeshRenderer r = go.AddComponent<MeshRenderer>(); r.sharedMaterials = mats;
            r.shadowCastingMode = shadows ? ShadowCastingMode.On : ShadowCastingMode.Off;
            return go;
        }
    }

    /// <summary>Sadece çarpışma için pozisyon + indeks.</summary>
    public class NHCollision
    {
        public readonly List<Vector3> v = new List<Vector3>(); public readonly List<int> i = new List<int>();
        public void Quad(Vector3 a, Vector3 b, Vector3 c, Vector3 d)
        {
            int k = v.Count; v.Add(a); v.Add(b); v.Add(c); v.Add(d);
            i.Add(k); i.Add(k + 1); i.Add(k + 2); i.Add(k); i.Add(k + 2); i.Add(k + 3);
        }
        public void Box(Matrix4x4 m, Vector3 c, Vector3 s)
        {
            s *= .5f; Vector3 P(float x, float y, float z) => m.MultiplyPoint3x4(new Vector3(c.x + x * s.x, c.y + y * s.y, c.z + z * s.z));
            Quad(P(-1, -1, -1), P(-1, 1, -1), P(1, 1, -1), P(1, -1, -1)); Quad(P(1, -1, 1), P(1, 1, 1), P(-1, 1, 1), P(-1, -1, 1));
            Quad(P(1, -1, -1), P(1, 1, -1), P(1, 1, 1), P(1, -1, 1)); Quad(P(-1, -1, 1), P(-1, 1, 1), P(-1, 1, -1), P(-1, -1, -1));
            Quad(P(-1, 1, -1), P(-1, 1, 1), P(1, 1, 1), P(1, 1, -1));
        }
        public Mesh ToMesh(string name)
        {
            Mesh m = new Mesh { name = name, indexFormat = v.Count > 65000 ? IndexFormat.UInt32 : IndexFormat.UInt16 };
            m.SetVertices(v); m.SetTriangles(i, 0); m.RecalculateBounds(); return m;
        }
        public void AddTo(GameObject go) { if (i.Count > 0) go.AddComponent<MeshCollider>().sharedMesh = ToMesh(go.name + "_col"); }
    }
}
