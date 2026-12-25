using System.Collections.Generic;
using UnityEngine;

namespace NeonHorizon
{
    /// <summary>Gerçek bina izleri: çokgen duvar, dükkân katı, balkon, çatı. Yakın ve uzak görünüm aynı veriyi kullanır, silüet zıplamaz.</summary>
    public static class NHCity
    {
        public const float Floor = 3.2f, ShopH = 4.2f;
        /// <summary>Yerel -Z ön cephe (sokağa) bakacak yaw.</summary>
        public static float Yaw(Vector2 dir) => Mathf.Atan2(-dir.y, dir.x) * Mathf.Rad2Deg;
        public static Vector2 Rot(Vector2 v, float yaw) { float a = -yaw * Mathf.Deg2Rad, c = Mathf.Cos(a), s = Mathf.Sin(a); return new Vector2(v.x * c - v.y * s, v.x * s + v.y * c); }
        private static readonly NHCol[] neon = { NHCol.Cyan, NHCol.Magenta, NHCol.Pink, NHCol.Violet, NHCol.Amber, NHCol.Cyan, NHCol.Magenta };
        public static NHCol NeonCol(ref NHRng r) => neon[r.Int(0, neon.Length)];
        public static Color ToColor(NHCol c)
        {
            switch (c)
            {
                case NHCol.Cyan: return new Color(.1f, .85f, 1f); case NHCol.Magenta: return new Color(1f, .08f, .6f); case NHCol.Pink: return new Color(1f, .25f, .45f);
                case NHCol.Violet: return new Color(.55f, .25f, 1f); case NHCol.Amber: return new Color(1f, .55f, .15f); default: return new Color(1f, .82f, .6f);
            }
        }

        internal static Vector2 P(int k) => new Vector2(NHWorld.BV[k * 2] * .01f, NHWorld.BV[k * 2 + 1] * .01f);
        private static Vector3 V(Vector2 p, float y) => new Vector3(p.x, y, p.y);
        /// <summary>Tarihi semtlerde taş söveli, tuğla cepheli eski apartmanların payı.</summary>
        private static float Eski(int d) { string n = NHMapData.Districts[d].name; return n == "KADIKOY_MERKEZ" ? .6f : n == "MODA" ? .55f : n == "YELDEGIRMENI" ? .65f : 0; }
        private static NHMat Facade(NHWorld.Bld b, int id)
        {
            NHRng r = new NHRng(id * 31 + 11); float v = r.Value;
            switch (b.type) { case 1: return v < .55f ? NHMat.FacadeOffice : NHMat.FacadeGlass; case 2: return v < .6f ? NHMat.FacadeGlass : v < .85f ? NHMat.FacadeOffice : NHMat.FacadeApt; case 3: return NHMat.FacadeInd; case 4: case 7: return NHMat.Concrete; case 6: return v < .6f ? NHMat.FacadeOffice : NHMat.FacadeApt; default: return b.type == 0 && b.h < 27 && new NHRng(id * 13 + 7).Value < Eski(b.district) ? NHMat.FacadeEski : NHMat.FacadeApt; }
        }
        /// <summary>Kırma kiremit çatı alacak mı? (dört köşeli, alçak apartman ve müstakil evler)</summary>
        private static bool Hip(NHWorld.Bld b, int id) => b.rings == 1 && NHWorld.BRing[b.r0] == 4 && (b.type == 5 || b.type == 0 && b.h < 24f && new NHRng(id * 17 + 5).Value < .5f);
        private static void Roof(NHMeshBuilder m, NHWorld.Bld b, int id, NHCollision col, float eave)
        {
            if (Hip(b, id))
            {
                Vector2 a = P(b.v0), q = P(b.v0 + 1), c = P(b.v0 + 2), d = P(b.v0 + 3), o = (a + q + c + d) * .25f; Vector2 E(Vector2 p) => p + (p - o).normalized * eave; a = E(a); q = E(q); c = E(c); d = E(d);
                if ((q - a).sqrMagnitude < (c - q).sqrMagnitude) { Vector2 t = a; a = q; q = c; c = d; d = t; } float w = Mathf.Min((c - q).magnitude, (a - d).magnitude), L = (q - a).magnitude, h = Mathf.Min(3.2f, w * .24f), f = Mathf.Clamp(w * .5f / L, .1f, .5f);
                Vector2 e0 = (a + d) * .5f, e1 = (q + c) * .5f; Vector3 r0 = V(Vector2.Lerp(e0, e1, f), b.h + h), r1 = V(Vector2.Lerp(e1, e0, f), b.h + h), A = V(a, b.h), Q = V(q, b.h), C = V(c, b.h), D = V(d, b.h); NHCol k = new NHRng(id).Value < .6f ? NHCol.Brick : NHCol.Rust;
                m.Quad(NHMat.Solid, A, r0, r1, Q, k); m.Quad(NHMat.Solid, C, r1, r0, D, k); Tri(m, Q, r1, C, k); Tri(m, D, r0, A, k); if (eave > 0) m.Quad(NHMat.Solid, A, Q, C, D, NHCol.Concrete); if (col == null) return;
            }
            NHMeshBuilder.Sub s = m.Get(NHMat.Concrete); int st = s.v.Count, n = 0, cs = col == null ? 0 : col.v.Count; for (int k = 0; k < b.rings; k++) n += NHWorld.BRing[b.r0 + k];
            for (int k = 0; k < n; k++) { Vector2 p = P(b.v0 + k); m.Vert(s, V(p, b.h), Vector3.up, p / 6f, Vector3.right, m.Kind); if (col != null) col.v.Add(m.M.MultiplyPoint3x4(V(p, b.h))); }
            for (int k = 0; k < b.ni; k++) { int i = NHWorld.BIdx[b.i0 + k]; s.i.Add(st + i); if (col != null) col.i.Add(cs + i); }
        }
        private static void Tri(NHMeshBuilder m, Vector3 a, Vector3 b, Vector3 c, NHCol k) { NHMeshBuilder.Sub s = m.Get(NHMat.Solid); Vector3 n = Vector3.Cross(b - a, c - a).normalized; Vector2 u = NHMeshBuilder.Pal(k); Color32 w = new Color32(255, 255, 255, 255); int i = m.Vert(s, a, n, u, (c - a).normalized, w); m.Vert(s, b, n, u, (c - a).normalized, w); m.Vert(s, c, n, u, (c - a).normalized, w); s.i.Add(i); s.i.Add(i + 1); s.i.Add(i + 2); }

        /// <summary>Cami gövdesinin üstüne kubbe ve minare.</summary>
        private static void Dome(NHMeshBuilder m, NHWorld.Bld b, NHWorld.Mosque q, int seg)
        {
            Vector3 c = new Vector3(q.c.x - b.p.x, 0, q.c.y - b.p.z); float r = q.r * .86f, y = b.h; m.Lathe(NHMat.Solid, c + Vector3.up * y, new[] { new Vector2(r, 0), new Vector2(r, r * .22f) }, seg, NHCol.Stone); Vector2[] p = new Vector2[7]; for (int k = 0; k < 7; k++) { float a = k / 6f * Mathf.PI * .5f; p[k] = new Vector2(Mathf.Max(.02f, Mathf.Cos(a) * r), r * .22f + Mathf.Sin(a) * r * .8f); } m.Lathe(NHMat.Solid, c + Vector3.up * y, p, seg, NHCol.Lead); m.Cylinder(NHMat.Solid, c + Vector3.up * (y + r * 1.02f), .1f, .03f, 1.6f, 5, NHCol.Amber);
            if (!q.minaret) return; Vector2 far = P(b.v0); int n = NHWorld.BRing[b.r0]; for (int k = 1; k < n; k++) if ((P(b.v0 + k) - new Vector2(c.x, c.z)).sqrMagnitude > (far - new Vector2(c.x, c.z)).sqrMagnitude) far = P(b.v0 + k); far = Vector2.MoveTowards(far, new Vector2(c.x, c.z), 1.3f);
            float H = y + 13f + q.r * 1.3f; Vector3 f = V(far, 0); m.Cylinder(NHMat.Solid, f, 1.15f, .95f, H, seg, NHCol.Stone); m.Cylinder(NHMat.Solid, f + Vector3.up * (H * .74f), 1f, 1.6f, .9f, seg, NHCol.Stone); m.Cylinder(NHMat.Neon, f + Vector3.up * (H * .74f + .95f), 1.62f, 1.62f, .08f, seg, NHCol.Amber); m.Lathe(NHMat.Solid, f + Vector3.up * H, new[] { new Vector2(1.15f, 0), new Vector2(.03f, 5f) }, seg, NHCol.Lead);
        }

        public static void Far(NHMeshBuilder m, int id)
        {
            NHWorld.Bld b = NHWorld.Blds[id]; if (b.type == 7 || NHYapi.Gizli(b.p.x, b.p.z)) return; m.Set(new Vector3(b.p.x, b.p.y, b.p.z), 0); NHMat f = Facade(b, id); Color32 kd = m.Kind; NHRng r = new NHRng(id); Vector2 o = new Vector2(r.Int(0, 8) / 8f, r.Int(0, 8) / 8f); float lo = b.lo - b.p.y - 2f, per = o.x;
            for (int k = 0; k < b.nu; k++)
            {
                int i = b.u0 + k, j = b.u0 + (k + 1) % b.nu; Vector2 p = new Vector2(NHWorld.BUV[i * 2] * .01f, NHWorld.BUV[i * 2 + 1] * .01f), q = new Vector2(NHWorld.BUV[j * 2] * .01f, NHWorld.BUV[j * 2 + 1] * .01f); float w = Mathf.Max(1, Mathf.Round((q - p).magnitude / 3f)) / 8f;
                m.Quad(f, V(p, lo), V(p, b.h), V(q, b.h), V(q, lo), new Vector2(per, o.y + (lo - ShopH) / (8 * Floor)), new Vector2(per + w, o.y + (b.h - ShopH) / (8 * Floor)), kd); per += w;
            }
            Roof(m, b, id, null, 0); if (b.type == 4 && NHWorld.Mosques.TryGetValue(id, out NHWorld.Mosque q0)) Dome(m, b, q0, 8); m.Reset();
        }

        public static void Near(NHMeshBuilder m, NHMeshBuilder props, NHCollision col, List<NHChunkData.L> lights, int id)
        {
            NHWorld.Bld b = NHWorld.Blds[id]; if (NHYapi.Gizli(b.p.x, b.p.z)) return; NHMapData.District D = NHMapData.Districts[b.district]; m.Set(b.p, 0); Color32 kd = m.Kind; NHRng r = new NHRng(id); Vector2 uvo = new Vector2(r.Int(0, 8) / 8f, r.Int(0, 8) / 8f); NHMat f = Facade(b, id); int wealth = D.wealth; bool hip = Hip(b, id), flat = !hip && b.type != 4 && b.type != 7, apt = (f == NHMat.FacadeApt || f == NHMat.FacadeEski) && b.h < 60 && b.type != 6; float lo = b.lo - b.p.y - 1.5f, per = uvo.x, v1 = uvo.y + (b.h - ShopH) / (8 * Floor); int vi = b.v0, best = -1; float bl = 0; bool low = b.h < ShopH + 1f;
            for (int ring = 0; ring < b.rings; ring++)
            {
                int n = NHWorld.BRing[b.r0 + ring];
                for (int k = 0; k < n; k++)
                {
                    int i = vi + k; Vector2 p = P(i), q = P(vi + (k + 1) % n); float len = (q - p).magnitude; if (len < .05f) continue; int fl = NHWorld.BWall[i]; bool front = (fl & 1) != 0, shop = (fl & 2) != 0 && b.type != 3 && b.type != 4 && b.type != 7 && len > 2.6f; float w = Mathf.Max(1, Mathf.Round(len / 3f)) / 8f; NHMat wall = len < 1.5f && f != NHMat.FacadeGlass ? NHMat.Concrete : f; float y0 = low ? 0 : ShopH;
                    if (front && len > bl) { bl = len; best = i; }
                    if (!low) m.Quad(wall, V(p, y0), V(p, b.h), V(q, b.h), V(q, y0), new Vector2(per, uvo.y), new Vector2(per + w, v1), kd);
                    if (shop) { Alinlik(m, b, p, q, len); float u = r.Int(0, 8) / 8f; m.Quad(NHMat.Shop, V(p, 0), V(p, ShopH), V(q, ShopH), V(q, 0), new Vector2(u, 0), new Vector2(u + Mathf.Max(1, Mathf.Round(len / 6f)) / 8f, 1)); }
                    else m.Quad(wall, V(p, 0), V(p, low ? b.h : ShopH), V(q, low ? b.h : ShopH), V(q, 0), new Vector2(per, uvo.y - (low ? b.h : ShopH) / (8 * Floor)), new Vector2(per + w, uvo.y), kd);
                    m.Quad(NHMat.Concrete, V(p, lo), V(p, 0), V(q, 0), V(q, lo), Vector2.zero, new Vector2(len / 6f, -lo / 6f), kd); col.Quad(b.p + V(p, lo), b.p + V(p, b.h), b.p + V(q, b.h), b.p + V(q, lo)); per += w;
                    if (flat) { m.Quad(NHMat.Concrete, V(p, b.h), V(p, b.h + .9f), V(q, b.h + .9f), V(q, b.h), Vector2.zero, new Vector2(len / 6f, .15f), kd); Vector2 nn = new Vector2(-(q - p).y, (q - p).x) / len * .22f, dd = (q - p) / len * .1f; m.Quad(NHMat.Concrete, V(q + nn, b.h), V(q + nn, b.h + .9f), V(p + nn, b.h + .9f), V(p + nn, b.h), Vector2.zero, new Vector2(len / 6f, .15f), kd); m.Quad(NHMat.Concrete, V(p, b.h + .9f), V(p + nn, b.h + .9f), V(q + nn, b.h + .9f), V(q, b.h + .9f), Vector2.zero, new Vector2(len / 6f, .04f), kd); }
                    if (ring > 0 || len < 4.5f || low) continue; Vector2 mid = (p + q) * .5f; props.Set(Matrix4x4.TRS(b.p + V(mid, 0), Quaternion.Euler(0, Yaw((q - p) / len), 0), Vector3.one));
                    if (shop) Shop(props, lights, D, len, ref r); if (front && !low) props.Box(NHMat.Solid, new Vector3(0, ShopH + .02f, -.1f), new Vector3(len, .24f, .3f), NHCol.Concrete, true);
                    if (apt && front) Balconies(props, b, id * 97 + k, len, wealth);
                }
                vi += n;
            }
            Roof(m, b, id, col, .5f); if (b.type == 4 && NHWorld.Mosques.TryGetValue(id, out NHWorld.Mosque ms)) Dome(m, b, ms, 18);
            if (flat && b.type != 5 && b.ni >= 3) RoofGear(props, b, wealth, D.neon, ref r); if (best >= 0 && !low && b.type != 4) Front(m, props, lights, b, D, best, bl, ref r); m.Reset(); props.Reset();
        }

        /// <summary>Adı olan dükkânın duvarında, dokudaki hayalî yazının üstünü düz alınlıkla kapatır; gerçek tabela onun üstüne gelir.</summary>
        private static void Alinlik(NHMeshBuilder m, NHWorld.Bld b, Vector2 p, Vector2 q, float len)
        {
            Vector2 d = (q - p) / len, w = new Vector2(b.p.x, b.p.z) + p, o = w + d * len * .5f; List<int> l = NHWorld.ChunkPois[Mathf.Clamp(NHWorld.ChunkOf(o.y), 0, 39) * 40 + Mathf.Clamp(NHWorld.ChunkOf(o.x), 0, 39)]; if (l == null) return;
            foreach (int k in l) { Vector2 e = NHWorld.Pois[k].s - w; float t = Vector2.Dot(e, d); if (t < 0 || t > len || Mathf.Abs(e.x * d.y - e.y * d.x) > 1.2f) continue; Vector2 n = new Vector2(d.y, -d.x) * .06f; m.Quad(NHMat.Solid, V(p + n, 2.98f), V(p + n, ShopH - .02f), V(q + n, ShopH - .02f), V(q + n, 2.98f), NHCol.Black); return; }
        }
        /// <summary>Tente, ışık şeridi, kepenk (fakir semt), tabela.</summary>
        private static void Shop(NHMeshBuilder p, List<NHChunkData.L> lights, NHMapData.District D, float w, ref NHRng r)
        {
            NHCol nc = NeonCol(ref r); bool poor = D.wealth < 0; if (r.Value < .6f) { p.Box(NHMat.Solid, new Vector3(0, ShopH - .3f, -.6f), new Vector3(w - .2f, .1f, 1.2f), r.Value < .5f ? NHCol.DarkGrey : poor ? NHCol.Teal : NHCol.Navy, true); p.Box(poor ? NHMat.Solid : NHMat.Neon, new Vector3(0, ShopH - .3f, -1.22f), new Vector3(w - .3f, .07f, .05f), poor ? NHCol.Grey : nc); }
            if (poor && r.Value < .55f) for (int q = 0; q < 9; q++) p.Box(NHMat.Solid, new Vector3(0, .2f + q * .33f, -.07f), new Vector3(w - .6f, .28f, .06f), q == 0 ? NHCol.Rust : NHCol.Grey, true);
            if (r.Chance(poor ? .15f : .4f)) lights.Add(new NHChunkData.L { p = p.M.MultiplyPoint3x4(new Vector3(0, 3.3f, -2f)), c = ToColor(nc), r = 12f, i = 2f }); if (!poor && r.Value < .5f) p.GroundGlow(new Vector3(0, .12f, -2f), Mathf.Min(4.5f, w * .6f), (Color32)(ToColor(nc) * .45f));
            if (w > 4.6f && r.Chance(.25f + D.neon * .6f)) { NHMeshBuilder.SignUV(r.Int(0, 16), out Vector2 a, out Vector2 b); float sw = Mathf.Min(5.2f, w * .7f), sh = sw * .5f, y = ShopH + .15f; if (sh > 2.6f) { sh = 2.6f; sw = 5.2f; } p.Box(NHMat.Solid, new Vector3(0, y + sh * .5f, -.22f), new Vector3(sw + .16f, sh + .16f, .16f), NHCol.Black, true); p.Quad(NHMat.Sign, new Vector3(-sw * .5f, y, -.32f), new Vector3(-sw * .5f, y + sh, -.32f), new Vector3(sw * .5f, y + sh, -.32f), new Vector3(sw * .5f, y, -.32f), a, b); }
        }
        private static readonly NHCol[] Cloth = { NHCol.White, NHCol.Red, NHCol.Blue, NHCol.Yellow, NHCol.Teal, NHCol.Cream, NHCol.Purple };
        private static void Balconies(NHMeshBuilder p, NHWorld.Bld b, int seed, float len, int wealth)
        {
            NHRng r = new NHRng(seed); int n = Mathf.Max(1, Mathf.RoundToInt(len / 6f)); if (len < 5f) return; float st = len / n; NHCol rail = r.Chance(.5f) ? NHCol.DarkGrey : r.Chance(.5f) ? NHCol.Lead : NHCol.White; float keep = r.Value < .25f ? 0 : .8f;
            for (float y = ShopH + Floor; y < b.h - 1.5f; y += Floor) for (int k = 0; k < n; k++)
            {
                if (!r.Chance(keep)) { if (r.Chance(.12f) && k < n - 1) p.Box(NHMat.Solid, new Vector3(-len * .5f + st * (k + .8f), y + .4f, -.2f), new Vector3(.8f, .6f, .4f), NHCol.LightGrey, true); continue; } float x = -len * .5f + st * (k + .5f), w = Mathf.Min(st - 1.5f, 3.4f);
                p.Box(NHMat.Solid, new Vector3(x, y, -.55f), new Vector3(w, .14f, 1.1f), NHCol.Concrete, true); p.Box(NHMat.Solid, new Vector3(x, y + .52f, -1.07f), new Vector3(w, .9f, .05f), rail); foreach (int s in new[] { -1, 1 }) p.Box(NHMat.Solid, new Vector3(x + s * w * .5f, y + .52f, -.55f), new Vector3(.05f, .9f, 1.05f), rail);
                if (r.Chance(.03f)) NHLandmarks.Flag(p, new Vector3(x - .6f, y - .35f, -1.14f), 1f); else if (r.Chance(wealth < 0 ? .3f : wealth == 0 ? .1f : .02f)) for (float q = -w * .5f + .3f; q < w * .5f; q += .5f) { float h = r.Range(.4f, .8f); p.Box(NHMat.Solid, new Vector3(x + q, y + 1.2f - h * .5f, -1.2f), new Vector3(.38f, h, .02f), Cloth[r.Int(0, Cloth.Length)], true); }
                if (wealth > 0 && r.Chance(.25f)) p.Ellipsoid(NHMat.Solid, new Vector3(x + w * .3f, y + 1f, -.95f), new Vector3(.5f, .22f, .2f), 6, 3, NHCol.Leaf2);
            }
        }
        private static void RoofGear(NHMeshBuilder p, NHWorld.Bld b, int wealth, float neonK, ref NHRng r)
        {
            int n = Mathf.Min(4, 1 + b.ni / 9); for (int k = 0; k < n; k++)
            {
                int t = r.Int(0, b.ni / 3) * 3; Vector2 a = P(b.v0 + NHWorld.BIdx[b.i0 + t]), q = P(b.v0 + NHWorld.BIdx[b.i0 + t + 1]), c = P(b.v0 + NHWorld.BIdx[b.i0 + t + 2]); if (Mathf.Abs((q.x - a.x) * (c.y - a.y) - (q.y - a.y) * (c.x - a.x)) < 40) continue; Vector2 o = (a + q + c) / 3f; p.Set(b.p + V(o, b.h), Yaw((q - a).normalized)); float v = r.Value;
                if (v < .35f) p.Box(NHMat.Solid, new Vector3(0, .7f, 0), new Vector3(r.Range(1.2f, 2.4f), 1.4f, r.Range(1f, 2f)), NHCol.LightGrey); else if (v < .55f) p.Box(NHMat.Solid, new Vector3(0, 1.3f, 0), new Vector3(2.8f, 2.6f, 3f), NHCol.Concrete); else if (v < .7f) p.Cylinder(NHMat.Solid, Vector3.zero, .8f, .8f, 1.7f, 8, wealth < 0 ? NHCol.Rust : NHCol.Blue); else if (v < .9f) { p.Box(NHMat.Solid, new Vector3(0, .5f, 0), new Vector3(.06f, 1f, .06f), NHCol.Grey); p.Ellipsoid(NHMat.Solid, new Vector3(0, 1.1f, 0), new Vector3(.45f, .45f, .1f), 8, 4, NHCol.LightGrey); }
                if (b.h > 40 && k == 0) { float h = r.Range(5, 14); p.Box(NHMat.Solid, new Vector3(0, h * .5f, 0), new Vector3(.18f, h, .18f), NHCol.DarkGrey); p.Box(NHMat.Neon, new Vector3(0, h, 0), new Vector3(.4f, .4f, .4f), NHCol.Red); }
            }
        }
        /// <summary>Sokağa bakan en uzun cephe: dikey tabela, reklam ekranı, çatı neonu.</summary>
        private static void Front(NHMeshBuilder m, NHMeshBuilder p, List<NHChunkData.L> lights, NHWorld.Bld b, NHMapData.District D, int i, float len, ref NHRng r)
        {
            int n = NHWorld.BRing[b.r0]; Vector2 a = P(i), q = P(b.v0 + (i - b.v0 + 1) % n), mid = (a + q) * .5f; if (len < 5) return; p.Set(Matrix4x4.TRS(b.p + V(mid, 0), Quaternion.Euler(0, Yaw((q - a) / len), 0), Vector3.one));
            if (r.Chance(D.neon * (b.h > 40 ? .7f : .2f))) p.Box(NHMat.Neon, new Vector3(0, b.h + 1f, -.05f), new Vector3(len, .16f, .16f), NeonCol(ref r));
            if ((NHWorld.BWall[i] & 2) != 0 && b.h > 11 && r.Chance(D.neon * .7f))
            {
                NHMeshBuilder.SignUV(20 + r.Int(0, 8), out Vector2 ua, out Vector2 ub); float sh = Mathf.Min(6.6f, b.h - ShopH - .8f), sw = sh / 3f, sx = (r.Chance(.5f) ? -1 : 1) * (len * .5f - .5f), y0 = ShopH + .6f; Vector3 A(float z, float y, float e) => new Vector3(sx + e, y, -.25f - z);
                p.Quad(NHMat.Sign, A(sw, y0, .12f), A(sw, y0 + sh, .12f), A(0, y0 + sh, .12f), A(0, y0, .12f), ua, ub); p.Quad(NHMat.Sign, A(0, y0, -.12f), A(0, y0 + sh, -.12f), A(sw, y0 + sh, -.12f), A(sw, y0, -.12f), ua, ub); p.Box(NHMat.Solid, new Vector3(sx, y0 + sh * .5f, -.25f - sw * .5f), new Vector3(.2f, sh + .2f, sw + .2f), NHCol.Black, true);
            }
            if (b.h > 24 && len > 14 && r.Chance(D.neon * .4f))
            {
                int ad = r.Int(0, NHMeshBuilder.AdSay); NHMeshBuilder.AdUV(ad, out Vector2 ua, out Vector2 ub); float sw = Mathf.Min(14f, len - 3f), sh = sw * .5f, sy = r.Range(9.5f, Mathf.Max(10, b.h - sh - 2));
                p.Box(NHMat.Solid, new Vector3(0, sy + sh * .5f, -1.3f), new Vector3(sw + .5f, sh + .5f, .3f), NHCol.Black, true); p.Quad(NHMat.Ad, new Vector3(-sw * .5f, sy, -1.48f), new Vector3(-sw * .5f, sy + sh, -1.48f), new Vector3(sw * .5f, sy + sh, -1.48f), new Vector3(sw * .5f, sy, -1.48f), ua, ub); lights.Add(new NHChunkData.L { p = p.M.MultiplyPoint3x4(new Vector3(0, sy, -6f)), c = ad % 2 == 0 ? new Color(1f, .2f, .7f) : new Color(.2f, .8f, 1f), r = 24f, i = 3.6f });
            }
            else if (b.h > 9 && len > 7)
            {   // küçük panolar: gökdelende köşede üst üste, apartmanda dükkân üstünde tek
                NHRng hr = new NHRng(i * 7919 + 13); int kat = b.h > 34 ? 3 : b.h > 22 ? 2 : 1; if (!hr.Chance(D.neon * (kat > 1 ? .45f : .16f))) return; float w = kat > 1 ? Mathf.Min(6.6f, len * .5f) : 3.6f, h = w / 3, x = (hr.Chance(.5f) ? -1 : 1) * (len * .5f - w * .5f - .5f), y = kat > 1 ? 12 : ShopH + 1.1f; int k0 = hr.Int(0, NHMeshBuilder.SeritSay);
                for (int k = 0; k < kat; k++) { Vector3 c = new Vector3(x, y + k * (h + 1.4f), -1.25f); if (c.y + h * .5f > b.h - .5f) break; p.Box(NHMat.Solid, c, new Vector3(w + .16f, h + .16f, .1f), NHCol.Black, true); p.Serit((k0 + k * 5) % NHMeshBuilder.SeritSay, c, w, false); }
            }
        }
    }
}
