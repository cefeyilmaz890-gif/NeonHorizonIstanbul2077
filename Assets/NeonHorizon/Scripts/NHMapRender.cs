using System.Collections.Generic;
using UnityEngine;

namespace NeonHorizon
{
    /// <summary>Şehir planını gerçek dünya verisinden çizer (bina izleri, sokaklar, yollar, kıyı). Thread-safe.</summary>
    public class NHMapRender
    {
        private readonly int n; private readonly float x0, z0, mpp; private readonly Color[] px;
        private NHMapRender(float x, float z, float m, int size) { x0 = x; z0 = z; mpp = m; n = size; px = new Color[size * size]; }
        private static Color C(int h, float a = 1f) => new Color((h >> 16 & 255) / 255f, (h >> 8 & 255) / 255f, (h & 255) / 255f, a);

        public static Color32[] Tile(float x, float z, float mpp, int size)
        {
            NHMapRender r = new NHMapRender(x, z, mpp, size); r.Ground(); r.Majors(); r.Blocks(); r.Special(); Color32[] o = new Color32[size * size]; for (int i = 0; i < o.Length; i++) o[i] = r.px[i]; return o;
        }

        private void Put(int k, Color c, float a) { if (a <= 0) return; if (a > 1) a = 1; Color d = px[k]; px[k] = new Color(d.r + (c.r - d.r) * a, d.g + (c.g - d.g) * a, d.b + (c.b - d.b) * a, 1f); }
        private bool Span(float cx, float cz, float r, out int ax, out int bx, out int az, out int bz)
        {
            ax = Mathf.Max(0, Mathf.FloorToInt((cx - r - x0) / mpp)); bx = Mathf.Min(n - 1, Mathf.CeilToInt((cx + r - x0) / mpp)); az = Mathf.Max(0, Mathf.FloorToInt((cz - r - z0) / mpp)); bz = Mathf.Min(n - 1, Mathf.CeilToInt((cz + r - z0) / mpp)); return ax <= bx && az <= bz;
        }
        /// <summary>Döndürülmüş dikdörtgen; line > 0 ise sadece kenar çizgisi.</summary>
        private void Rect(float cx, float cz, float yaw, float hx, float hz, Color c, float line = 0f)
        {
            if (!Span(cx, cz, Mathf.Sqrt(hx * hx + hz * hz) + mpp * 2, out int ax, out int bx, out int az, out int bz)) return; float a = yaw * Mathf.Deg2Rad, co = Mathf.Cos(a), si = Mathf.Sin(a);
            for (int z = az; z <= bz; z++) for (int x = ax; x <= bx; x++)
            {
                float dx = x0 + (x + .5f) * mpp - cx, dz = z0 + (z + .5f) * mpp - cz, u = Mathf.Abs(dx * co - dz * si) - hx, v = Mathf.Abs(dx * si + dz * co) - hz, d = Mathf.Max(u, v); if (line > 0) d = Mathf.Abs(d + line * .5f) - line * .5f; Put(z * n + x, c, (.5f - d / mpp) * c.a);
            }
        }
        private void Line(Vector2 a, Vector2 b, float w, Color c)
        {
            Vector2 m = (a + b) * .5f, d = b - a; float l2 = Mathf.Max(1e-4f, d.sqrMagnitude); if (!Span(m.x, m.y, d.magnitude * .5f + w + mpp * 2, out int ax, out int bx, out int az, out int bz)) return;
            for (int z = az; z <= bz; z++) for (int x = ax; x <= bx; x++) { float px_ = x0 + (x + .5f) * mpp - a.x, pz = z0 + (z + .5f) * mpp - a.y, t = Mathf.Clamp01((px_ * d.x + pz * d.y) / l2), ex = px_ - d.x * t, ez = pz - d.y * t; Put(z * n + x, c, (.5f - (Mathf.Sqrt(ex * ex + ez * ez) - w) / mpp) * c.a); }
        }
        private void Oval(float cx, float cz, float rx, float rz, Color c, float line = 0f)
        {
            if (!Span(cx, cz, Mathf.Max(rx, rz) + mpp * 2, out int ax, out int bx, out int az, out int bz)) return;
            for (int z = az; z <= bz; z++) for (int x = ax; x <= bx; x++) { float dx = (x0 + (x + .5f) * mpp - cx) / rx, dz = (z0 + (z + .5f) * mpp - cz) / rz, d = (Mathf.Sqrt(dx * dx + dz * dz) - 1f) * Mathf.Min(rx, rz); if (line > 0) d = Mathf.Abs(d) - line * .5f; Put(z * n + x, c, (.5f - d / mpp) * c.a); }
        }

        private void Ground()
        {
            Color sea0 = C(0x123a55), sea1 = C(0x071320), land = C(0x1b2030), wood = C(0x12302a), wood2 = C(0x1b4234), sand = C(0x5b4f45), coast = C(0x35e0ff);
            for (int z = 0; z < n; z++) for (int x = 0; x < n; x++)
            {
                float wx = x0 + (x + .5f) * mpp, wz = z0 + (z + .5f) * mpp, co = NHWorld.Sample(NHWorld.Coast, wx, wz), h = NHWorld.HeightAt(wx, wz); Color c;
                if (h < 0)
                {
                    float t = Mathf.Clamp01(-co / 420f); float band = Mathf.Floor(t * 7f) / 7f; c = Color.Lerp(sea0, sea1, Mathf.Lerp(t, band, .7f)); float gx = Mathf.Abs(Mathf.Repeat(wx, 500f) - 250f), gz = Mathf.Abs(Mathf.Repeat(wz, 500f) - 250f); if (Mathf.Min(gx, gz) < mpp * .6f) c = Color.Lerp(c, coast, .07f);
                }
                else
                {
                    float d = NHWorld.Sample(NHWorld.Density, wx, wz), hx = NHWorld.HeightAt(wx + 12, wz) - NHWorld.HeightAt(wx - 12, wz), hz = NHWorld.HeightAt(wx, wz + 12) - NHWorld.HeightAt(wx, wz - 12); float shade = Mathf.Clamp((hx - hz) * .022f, -.32f, .32f);
                    float tr = NHNoise.Perlin(wx * .045f, wz * .045f); c = Color.Lerp(Color.Lerp(wood, wood2, Mathf.SmoothStep(0, 1, (tr - .35f) * 2.4f)), land, Mathf.Clamp01((d - .12f) * 9f)); c = new Color(c.r * (1 + shade), c.g * (1 + shade), c.b * (1 + shade), 1);
                    float slope = Mathf.Sqrt(hx * hx + hz * hz) / 24f, el = Mathf.Abs(Mathf.Repeat(h, 20f) - 10f); if (h > 14f && el < slope * mpp * .6f) c = Color.Lerp(c, C(0x8fd8b0), .16f); int cv = NHWorld.CoverAt(wx, wz); if (cv >= 2 && cv != 7 && cv != 9) c = Color.Lerp(c, cv == 2 ? C(0x24523a) : cv == 3 ? C(0x173f2f) : cv == 4 ? C(0x2f8a4e) : cv == 5 ? C(0x2c4a3c) : cv == 6 ? sand : cv == 8 ? C(0x2a3044) : cv == 9 ? C(0x2c2a33) : C(0x1d6f94), .8f); if (co < 12f) c = Color.Lerp(sand, c, Mathf.Clamp01((co - 4f) / 8f));
                }
                float e = Mathf.Abs(co + 1.5f); c = Color.Lerp(c, coast, Mathf.Clamp01(1.2f - e / Mathf.Max(2.2f, mpp * 1.1f)) * .85f); if (co < 0) c = Color.Lerp(c, coast, .20f * Mathf.Exp(co / 26f)); c.a = 1; px[z * n + x] = c;
            }
        }

        private void Tri(Vector2 a, Vector2 b, Vector2 c, Color k)
        {
            float mx0 = Mathf.Min(a.x, Mathf.Min(b.x, c.x)), mx1 = Mathf.Max(a.x, Mathf.Max(b.x, c.x)), mz0 = Mathf.Min(a.y, Mathf.Min(b.y, c.y)), mz1 = Mathf.Max(a.y, Mathf.Max(b.y, c.y)); int ax = Mathf.Max(0, Mathf.CeilToInt((mx0 - x0) / mpp - .5f)), bx = Mathf.Min(n - 1, Mathf.FloorToInt((mx1 - x0) / mpp - .5f)), az = Mathf.Max(0, Mathf.CeilToInt((mz0 - z0) / mpp - .5f)), bz = Mathf.Min(n - 1, Mathf.FloorToInt((mz1 - z0) / mpp - .5f));
            float X(Vector2 p, Vector2 q, float x, float z) => (q.x - p.x) * (z - p.y) - (q.y - p.y) * (x - p.x); if (X(a, b, c.x, c.y) < 0) { Vector2 t = b; b = c; c = t; }
            for (int z = az; z <= bz; z++) for (int x = ax; x <= bx; x++) { float wx = x0 + (x + .5f) * mpp, wz = z0 + (z + .5f) * mpp; if (X(a, b, wx, wz) >= 0 && X(b, c, wx, wz) > 0 && X(c, a, wx, wz) >= 0) Put(z * n + x, k, k.a); }
        }
        private IEnumerable<int> ChunksIn() { int a = Mathf.Max(0, NHWorld.ChunkOf(x0 - 60)), b = Mathf.Min(39, NHWorld.ChunkOf(x0 + n * mpp + 60)), c = Mathf.Max(0, NHWorld.ChunkOf(z0 - 60)), d = Mathf.Min(39, NHWorld.ChunkOf(z0 + n * mpp + 60)); for (int z = c; z <= d; z++) for (int x = a; x <= b; x++) yield return z * NHWorld.Chunks + x; }
        private static Vector2 BP(NHWorld.Bld b, int k) => new Vector2(b.p.x + NHWorld.BV[k * 2] * .01f, b.p.z + NHWorld.BV[k * 2 + 1] * .01f);

        private void Blocks()
        {
            float sh = Mathf.Max(1.5f, mpp); foreach (int ch in ChunksIn()) for (int i = NHWorld.Bld0[ch]; i < NHWorld.Bld0[ch + 1]; i++)
            {
                NHWorld.Bld b = NHWorld.Blds[i]; float s = sh * (1f + Mathf.Min(b.h, 90f) * .05f); Vector2 o = new Vector2(s, -s); float t = Mathf.Clamp01((b.h - 8f) / 75f); Color f = b.type == 4 ? C(0xcdbb8c) : b.type == 3 ? Color.Lerp(C(0x3a3a4c), C(0x5c5570), t) : b.type == 0 || b.type == 5 ? Color.Lerp(C(0x39435e), C(0x5f7fb8), t) : Color.Lerp(C(0x3d4a6e), C(0x78a0dc), t);
                for (int pass = 0; pass < 2; pass++) for (int k = 0; k < b.ni; k += 3) { Vector2 p = BP(b, b.v0 + NHWorld.BIdx[b.i0 + k]), q = BP(b, b.v0 + NHWorld.BIdx[b.i0 + k + 1]), w = BP(b, b.v0 + NHWorld.BIdx[b.i0 + k + 2]); if (pass == 0) Tri(p + o, q + o, w + o, C(0x05070e, .5f)); else Tri(p, q, w, f); }
                if (mpp < 3f) { int m = NHWorld.BRing[b.r0]; Color c = C(0x8fa4cc, mpp < 1.6f ? .7f : .35f); for (int k = 0; k < m; k++) Line(BP(b, b.v0 + k), BP(b, b.v0 + (k + 1) % m), Mathf.Max(.35f, mpp * .4f), c); }
            }
        }

        private void Majors()
        {
            HashSet<int> ids = new HashSet<int>(); foreach (int ch in ChunksIn()) if (NHWorld.ChunkEdges[ch] != null) ids.UnionWith(NHWorld.ChunkEdges[ch]); List<NHWorld.Edge>[] by = new List<NHWorld.Edge>[7]; for (int i = 0; i < 7; i++) by[i] = new List<NHWorld.Edge>(); foreach (int id in ids) by[NHWorld.Edges[id].cls].Add(NHWorld.Edges[id]);
            Color[] fill = { C(0xf0a035), C(0xe2cf95), C(0xc9c3b0), C(0x8f9ab6), C(0x606c8a), C(0x48526c), C(0x7d6a86) }; float[] min = { 2.1f, 1.6f, 1.2f, .8f, .55f, .35f, .3f };
            for (int g = 0; g < 2; g++) for (int pass = 0; pass < 3; pass++) for (int c = 6; c >= 0; c--)
            {
                if (g == 0 != c > 2 || pass == 2 && (mpp > 1.6f || c > 4)) continue; if (c > 4 && mpp > 3) continue;
                foreach (NHWorld.Edge e in by[c]) { float w = Mathf.Max(e.w * .5f, mpp * min[c]); Color k = pass == 0 ? C(0x0b0d18) : pass == 2 ? C(0x2a2230, .45f) : c == 0 && e.bridge && NHWorld.HeightAt(e.Mid.x, e.Mid.z) < 0 ? C(0xff3ca8) : fill[c]; float hw = pass == 0 ? w + Mathf.Max(c < 3 ? 2f : 1f, mpp * .6f) : pass == 1 ? w : .3f; if (pass == 2 && e.one) continue; for (int i = 0; i < e.p.Length - 1; i++) Line(new Vector2(e.p[i].x, e.p[i].z), new Vector2(e.p[i + 1].x, e.p[i + 1].z), hw, k); }
            }
        }

        private void Special()
        {
            foreach (NHMapData.Campus c in NHMapData.Campuses)
            {
                Vector2 w = NHWorld.ToWorld(c.c); bool tr = c.h.y > c.h.x; float hx = (tr ? c.h.y : c.h.x) * 1000 - 4, hz = (tr ? c.h.x : c.h.y) * 1000 - 4, yw = c.yaw + (tr ? 90 : 0); Color k = c.name == "STARTECH" ? C(0x9d5cff) : c.neon == 0 ? C(0x22d8ff) : C(0xff2c9c), f = Color.Lerp(C(0x1b2030), k, .20f); Rect(w.x, w.y, yw, hx, hz, f); Rect(w.x, w.y, yw, hx, hz, k, Mathf.Max(3f, mpp * 1.3f)); Rect(w.x, w.y, yw, 48, 36, Color.Lerp(f, k, .45f)); Rect(w.x, w.y, yw, 30, 21, Color.Lerp(k, Color.white, .25f));
                Matrix4x4 m = Matrix4x4.TRS(new Vector3(w.x, 0, w.y), Quaternion.Euler(0, yw, 0), Vector3.one); for (int sx = -1; sx <= 1; sx += 2) for (int q = -1; q <= 1; q += 2) { Vector3 e = m.MultiplyPoint3x4(new Vector3(sx * hx * .72f, 0, q * hz * .52f)); Rect(e.x, e.z, yw, 30, 26, Color.Lerp(f, k, .3f)); }
            }
            foreach (NHWorld.Reserve r in NHWorld.Reserves)
            {
                Vector2 Lo(float x, float z) { Vector3 v = r.M.MultiplyPoint3x4(new Vector3(x, 0, z)); return new Vector2(v.x, v.z); } void Rc(float x, float z, float a, float b, Color k, float l = 0) { Vector2 v = Lo(x, z); Rect(v.x, v.y, r.yaw, a, b, k, l); }
                if (r.name == "CAMLICA_CAMII") { Rc(0, 0, r.h.x, r.h.y, C(0x6a6250)); Rc(0, 20, 36, 36, C(0xcdbb8c)); Vector2 v = Lo(0, 20); Oval(v.x, v.y, 17, 17, C(0xf6e6b4)); }
                else if (r.name.StartsWith("CAMI")) { Rc(0, 0, 32, 32, C(0x6a6250)); Rc(0, 6, 15, 15, C(0xcdbb8c)); Vector2 v = Lo(0, 6); Oval(v.x, v.y, 10.5f, 10.5f, C(0xf6e6b4)); }
                else if (r.name == "STADYUM") { Rc(0, 0, r.h.x, r.h.y, C(0x59627c)); Rc(0, 0, r.h.x * .7f, r.h.y * .64f, C(0x1a2030)); Rc(0, 0, r.h.x * .49f, r.h.y * .39f, C(0x2f9a52)); Rc(0, 0, r.h.x * .49f, r.h.y * .39f, C(0xd8ffe0, .7f), 1.2f); Oval(r.c.x, r.c.y, 9, 9, C(0xd8ffe0, .7f), 1.2f); }
                else if (r.name == "HAYDARPASA_GAR") { Rc(0, 0, r.h.x, r.h.y, C(0x3b3a48)); Rc(0, 12, r.h.x * .6f, 15, C(0xc99a62)); }
                else if (r.name == "MEYDAN_KADIKOY") { Rc(0, 0, r.h.x, r.h.y, C(0x4a3f5a)); Rc(0, 0, r.h.x, r.h.y, C(0xff4a90, .8f), Mathf.Max(2, mpp)); Oval(r.c.x, r.c.y, 16, 16, C(0x35c8ff)); }
                else if (r.name == "CAMLICA_KULESI") { Oval(r.c.x, r.c.y, 44, 44, C(0x4a3a5c)); Oval(r.c.x, r.c.y, 17, 17, C(0xff45b0)); }
                else if (r.name == "POLONEZ_LAB") { Rc(0, 0, r.h.x, r.h.y, C(0x2e3c34)); Rc(-40, 20, 36, 24, C(0x6f8f78)); Vector2 v = Lo(42, -26); Oval(v.x, v.y, 26, 26, C(0x9fe85a)); }
            }
            foreach (NHVenues.Venue v in NHVenues.All) { Color k = v.icon == 24 ? C(0xff5560) : v.icon == 23 ? C(0x4a80ff) : v.icon == 25 ? C(0xff7a2a) : v.icon >= 26 || v.icon == 21 ? C(0xffc04a) : C(0xff4ab0); Rect(v.c.x, v.c.y, v.yaw, v.half.x, v.half.y, Color.Lerp(C(0x262c40), k, .16f)); Rect(v.c.x, v.c.y, v.yaw, v.half.x * (v.free ? .72f : .45f), v.half.y * (v.free ? .72f : .32f), Color.Lerp(C(0x2f3b58), k, .5f)); Rect(v.c.x, v.c.y, v.yaw, v.half.x, v.half.y, k, Mathf.Max(1.4f, mpp)); }
            foreach (NHWorld.Dec D in NHWorld.Decors) { int d = D.kind; if (d > 5) continue; Matrix4x4 m = NHChunkData.DecorMatrix(D); if (Mathf.Abs(m.MultiplyPoint3x4(Vector3.zero).x - x0 - n * mpp * .5f) > n * mpp * .5f + 60 || Mathf.Abs(m.MultiplyPoint3x4(Vector3.zero).z - z0 - n * mpp * .5f) > n * mpp * .5f + 60) continue; Vector3 c = m.MultiplyPoint3x4(Vector3.zero), f = m.MultiplyVector(Vector3.forward); float yw = Mathf.Atan2(f.x, f.z) * Mathf.Rad2Deg; if (d == 5) { Rect(c.x, c.z, yw, 27, 27, C(0x3a3630)); for (int q = 0; q < 2; q++) { Vector3 e = m.MultiplyPoint3x4(new Vector3(0, 0, q == 0 ? -17 : 17)); Rect(e.x, e.z, yw, 25, 7, C(0xb07a34)); Rect(e.x, e.z, yw, 25, 7, C(0xffc870, .7f), Mathf.Max(1, mpp)); } } else if (d == 0) for (int q = 0; q < 3; q++) { Vector3 e = m.MultiplyPoint3x4(new Vector3(0, 0, -14 + q * 13)); Rect(e.x, e.z, yw, 24, 1.8f, C(q % 2 == 0 ? 0xd8583a : 0x3aa890)); } else if (d == 1) { Rect(c.x, c.z, yw, 19, 17, C(0x4f8a3a)); Rect(c.x, c.z, yw, 12, 10, C(0xb0603a)); } else if (d == 2) { Rect(c.x, c.z, yw, 8.5f, 15, C(0x2a7f8a)); Rect(c.x, c.z, yw, 7.4f, 14, C(0xd8ffe0, .7f), 1); } else { Rect(c.x, c.z, yw, 30, 30, C(0x1f4a38)); Oval(c.x, c.z, 4.5f, 4.5f, C(0x35c8ff)); } }
            Vector2 kz = NHWorld.ToWorld(NHMapData.LM_KIZ_KULESI); Oval(kz.x, kz.y, 32, 32, C(0x8a7f70)); Rect(kz.x, kz.y, 0, 14, 8, C(0xff8fc8)); foreach (NHLandmarks.Moor m in NHLandmarks.Moorings) { Vector2 p = new Vector2(m.p.x, m.p.z), d = new Vector2(0, m.type == 1 ? 7f : 3.5f); Line(p - d, p + d, m.type == 1 ? 2.4f : 1.4f, C(0xe8f4ff)); }
            foreach (Vector4 s in NHLandmarks.Decks) Line(new Vector2(s.x, s.y), new Vector2(s.z, s.w), Mathf.Max(2f, mpp * .6f), C(0xb08a5a));
        }
    }
}
