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
            NHMapRender r = new NHMapRender(x, z, mpp, size); r.Ground(); r.Blocks(); r.Majors(); r.Special(); Color32[] o = new Color32[size * size]; for (int i = 0; i < o.Length; i++) o[i] = r.px[i]; return o;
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
                    float slope = Mathf.Sqrt(hx * hx + hz * hz) / 24f, el = Mathf.Abs(Mathf.Repeat(h, 20f) - 10f); if (h > 14f && el < slope * mpp * .6f) c = Color.Lerp(c, C(0x8fd8b0), .16f); if (co < 12f) c = Color.Lerp(sand, c, Mathf.Clamp01((co - 4f) / 8f));
                }
                float e = Mathf.Abs(co + 1.5f); c = Color.Lerp(c, coast, Mathf.Clamp01(1.2f - e / Mathf.Max(2.2f, mpp * 1.1f)) * .85f); if (co < 0) c = Color.Lerp(c, coast, .20f * Mathf.Exp(co / 26f)); c.a = 1; px[z * n + x] = c;
            }
        }

        private void Blocks()
        {
            const float K = NHWorld.CellSize; int i0 = Mathf.Max(0, Mathf.FloorToInt((x0 + NHWorld.Half) / K) - 2), i1 = Mathf.Min(NHWorld.Cells, Mathf.CeilToInt((x0 + n * mpp + NHWorld.Half) / K) + 2), j0 = Mathf.Max(0, Mathf.FloorToInt((z0 + NHWorld.Half) / K) - 2), j1 = Mathf.Min(NHWorld.Cells, Mathf.CeilToInt((z0 + n * mpp + NHWorld.Half) / K) + 2);
            Color cas = C(0x0e1220), st = C(0x525e7a), mid = C(0x8b97b5, .35f); float w = Mathf.Max(NHWorld.StreetHalf, mpp * .9f);
            for (int pass = 0; pass < 3; pass++)
            {
                if (pass == 2 && mpp > 1.6f) break; for (int j = j0; j <= j1; j++) for (int i = i0; i <= i1; i++) for (int e = 0; e < 2; e++)
                {
                    if (!(e == 0 ? NHWorld.EdgeX[i, j] : NHWorld.EdgeZ[i, j])) continue; Vector2 a = NHWorld.Nodes[i, j], b = e == 0 ? NHWorld.Nodes[i + 1, j] : NHWorld.Nodes[i, j + 1]; Line(a, b, pass == 0 ? w + Mathf.Max(1.6f, mpp * .7f) : pass == 1 ? w : .35f, pass == 0 ? cas : pass == 1 ? st : mid);
                }
            }
            float sh = Mathf.Max(1.5f, mpp);
            for (int j = j0; j < Mathf.Min(j1, NHWorld.Cells); j++) for (int i = i0; i < Mathf.Min(i1, NHWorld.Cells); i++)
            {
                List<NHCity.Building> bs = NHCity.ForBlock(i, j);
                foreach (NHCity.Building b in bs) { float s = sh * (1f + Mathf.Min(b.h, 90f) * .05f); Rect(b.p.x + s, b.p.z - s, b.yaw, b.w * .5f, b.d * .5f, C(0x05070e, .55f)); }
                foreach (NHCity.Building b in bs)
                {
                    float t = Mathf.Clamp01((b.h - 8f) / 75f); Color f = b.style == 3 ? Color.Lerp(C(0x3a3a4c), C(0x5c5570), t) : b.style == 7 || b.style == 4 ? Color.Lerp(C(0x3c3f4a), C(0x5a5c68), t) : Color.Lerp(C(0x2f3b58), C(0x5f7fb8), t); f.a = 1; Rect(b.p.x, b.p.z, b.yaw, b.w * .5f, b.d * .5f, f); if (mpp < 3f) Rect(b.p.x, b.p.z, b.yaw, b.w * .5f, b.d * .5f, C(b.shop ? 0x9fc4f2 : 0x7488ad, mpp < 1.6f ? .75f : .4f), Mathf.Max(.7f, mpp * .8f)); if (b.h > 52f) Rect(b.p.x, b.p.z, b.yaw, b.w * .5f - 3f, b.d * .5f - 3f, Color.Lerp(f, C(0x9fd0ff), .3f));
                }
            }
        }

        private void Majors()
        {
            float x1 = x0 + n * mpp, z1 = z0 + n * mpp; for (int pass = 0; pass < 3; pass++) for (int cls = 0; cls < 2; cls++) foreach (NHWorld.Road R in NHWorld.Roads)
            {
                bool hw = R.cls == 'H'; if (hw != (cls == 1) || pass == 2 && mpp > 2.6f) continue; float w = Mathf.Max(R.width * .5f, mpp * (hw ? 2.1f : 1.5f)); Color fill = R.bridge ? C(0xff3ca8) : hw ? C(0xf0a035) : R.cls == 'C' ? C(0xc77bd8) : C(0xd9cfae);
                for (int i = 0; i < R.p.Length - 1; i += 2)
                {
                    Vector3 p = R.p[i], q = R.p[Mathf.Min(R.p.Length - 1, i + 2)]; if (Mathf.Max(p.x, q.x) < x0 - 60 || Mathf.Min(p.x, q.x) > x1 + 60 || Mathf.Max(p.z, q.z) < z0 - 60 || Mathf.Min(p.z, q.z) > z1 + 60) continue; Vector2 a = new Vector2(p.x, p.z), b = new Vector2(q.x, q.z);
                    if (pass == 0) Line(a, b, w + Mathf.Max(3f, mpp), C(0x0b0d18)); else if (pass == 1) Line(a, b, w, fill); else Line(a, b, .9f, C(0x2a2230, .8f));
                }
            }
        }

        private void Special()
        {
            foreach (NHMapData.Campus c in NHMapData.Campuses)
            {
                Vector2 w = NHWorld.ToWorld(c.c); float hx = c.h.x * 1000 - 45, hz = c.h.y * 1000 - 40; Color k = c.name == "STARTECH" ? C(0x9d5cff) : c.neon == 0 ? C(0x22d8ff) : C(0xff2c9c), f = Color.Lerp(C(0x1b2030), k, .20f); Rect(w.x, w.y, 0, hx, hz, f); Rect(w.x, w.y, 0, hx, hz, k, Mathf.Max(3f, mpp * 1.3f));
                Rect(w.x, w.y, 0, 48, 36, Color.Lerp(f, k, .45f)); Rect(w.x, w.y, 0, 30, 21, Color.Lerp(k, Color.white, .25f)); for (int sx = -1; sx <= 1; sx += 2) for (int q = 0; q < 4; q++) Rect(w.x + sx * Mathf.Lerp(95, hx - 45, q / 2), w.y + (q % 2 * 2 - 1) * hz * .52f, 0, 30, 26, Color.Lerp(f, k, .3f));
            }
            foreach (NHWorld.Reserve r in NHWorld.Reserves)
            {
                if (r.name.StartsWith("CAMI")) { Rect(r.c.x, r.c.y, 28, 32, 32, C(0x6a6250)); Rect(r.c.x + 3, r.c.y + 5, 28, 15, 15, C(0xcdbb8c)); Oval(r.c.x + 3, r.c.y + 5, 10.5f, 10.5f, C(0xf6e6b4)); }
                else if (r.name == "STADYUM") { Oval(r.c.x, r.c.y, 106, 86, C(0x59627c)); Oval(r.c.x, r.c.y, 74, 54, C(0x1a2030)); Rect(r.c.x, r.c.y, 0, 52, 34, C(0x2f9a52)); Rect(r.c.x, r.c.y, 0, 52, 34, C(0xd8ffe0, .7f), 1.2f); Oval(r.c.x, r.c.y, 9, 9, C(0xd8ffe0, .7f), 1.2f); }
                else if (r.name == "HAYDARPASA_GAR") { Rect(r.c.x, r.c.y, 0, 82, 43, C(0x3b3a48)); Rect(r.c.x, r.c.y + 12, 0, 50, 15, C(0xc99a62)); for (int k = 0; k < 4; k++) Line(new Vector2(r.c.x - 75, r.c.y - 20 - k * 6), new Vector2(r.c.x + 75, r.c.y - 20 - k * 6), .7f, C(0xa98a70, .8f)); }
                else if (r.name == "MEYDAN_KADIKOY") { Rect(r.c.x, r.c.y, 0, 85, 70, C(0x4a3f5a)); Rect(r.c.x, r.c.y, 0, 85, 70, C(0xff4a90, .8f), Mathf.Max(2, mpp)); Oval(r.c.x, r.c.y, 16, 16, C(0x35c8ff)); }
                else if (r.name == "CAMLICA_KULESI") { Oval(r.c.x, r.c.y, 44, 44, C(0x4a3a5c)); Oval(r.c.x, r.c.y, 17, 17, C(0xff45b0)); }
                else if (r.name == "POLONEZ_LAB") { Rect(r.c.x, r.c.y, 0, 95, 75, C(0x2e3c34)); Rect(r.c.x - 40, r.c.y + 20, 0, 36, 24, C(0x6f8f78)); Oval(r.c.x + 42, r.c.y - 26, 26, 26, C(0x9fe85a)); }
            }
            foreach (NHVenues.Venue v in NHVenues.All) { Color k = v.icon == 24 ? C(0xff5560) : v.icon == 23 ? C(0x4a80ff) : v.icon == 25 ? C(0xff7a2a) : v.icon >= 26 || v.icon == 21 ? C(0xffc04a) : C(0xff4ab0); Rect(v.c.x, v.c.y, v.free ? 0 : v.yaw, v.half.x, v.half.y, Color.Lerp(C(0x262c40), k, .16f)); Rect(v.c.x, v.c.y, v.free ? 0 : v.yaw, v.half.x * (v.free ? .72f : .45f), v.half.y * (v.free ? .72f : .32f), Color.Lerp(C(0x2f3b58), k, .5f)); Rect(v.c.x, v.c.y, v.free ? 0 : v.yaw, v.half.x, v.half.y, k, Mathf.Max(1.4f, mpp)); }
            for (int j = 0; j < NHWorld.Cells; j++) for (int i = 0; i < NHWorld.Cells; i++) { int d = NHWorld.Block[i, j] == 5 ? 5 : NHChunkData.DecorKind(i, j); if (d < 0) continue; Matrix4x4 m = NHChunkData.DecorMatrix(i, j); if (Mathf.Abs(m.MultiplyPoint3x4(Vector3.zero).x - x0 - n * mpp * .5f) > n * mpp * .5f + 60 || Mathf.Abs(m.MultiplyPoint3x4(Vector3.zero).z - z0 - n * mpp * .5f) > n * mpp * .5f + 60) continue; Vector3 c = m.MultiplyPoint3x4(Vector3.zero), f = m.MultiplyVector(Vector3.forward); float yw = Mathf.Atan2(f.x, f.z) * Mathf.Rad2Deg; if (d == 5) { Rect(c.x, c.z, yw, 27, 27, C(0x3a3630)); for (int q = 0; q < 2; q++) { Vector3 e = m.MultiplyPoint3x4(new Vector3(0, 0, q == 0 ? -17 : 17)); Rect(e.x, e.z, yw, 25, 7, C(0xb07a34)); Rect(e.x, e.z, yw, 25, 7, C(0xffc870, .7f), Mathf.Max(1, mpp)); } } else if (d == 0) for (int q = 0; q < 3; q++) { Vector3 e = m.MultiplyPoint3x4(new Vector3(0, 0, -14 + q * 13)); Rect(e.x, e.z, yw, 24, 1.8f, C(q % 2 == 0 ? 0xd8583a : 0x3aa890)); } else if (d == 1) { Rect(c.x, c.z, yw, 19, 17, C(0x4f8a3a)); Rect(c.x, c.z, yw, 12, 10, C(0xb0603a)); } else if (d == 2) { Rect(c.x, c.z, yw, 8.5f, 15, C(0x2a7f8a)); Rect(c.x, c.z, yw, 7.4f, 14, C(0xd8ffe0, .7f), 1); } else { Rect(c.x, c.z, yw, 30, 30, C(0x1f4a38)); Oval(c.x, c.z, 4.5f, 4.5f, C(0x35c8ff)); } }
            Vector2 kz = NHWorld.ToWorld(NHMapData.LM_KIZ_KULESI); Oval(kz.x, kz.y, 32, 32, C(0x8a7f70)); Rect(kz.x, kz.y, 0, 14, 8, C(0xff8fc8)); foreach (NHLandmarks.Moor m in NHLandmarks.Moorings) { Vector2 p = new Vector2(m.p.x, m.p.z), d = new Vector2(0, m.type == 1 ? 7f : 3.5f); Line(p - d, p + d, m.type == 1 ? 2.4f : 1.4f, C(0xe8f4ff)); }
            foreach (Vector4 s in NHLandmarks.Decks) Line(new Vector2(s.x, s.y), new Vector2(s.z, s.w), Mathf.Max(2f, mpp * .6f), C(0xb08a5a));
        }
    }
}
