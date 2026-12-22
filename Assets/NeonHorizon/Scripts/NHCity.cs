using System.Collections.Generic;
using UnityEngine;

namespace NeonHorizon
{
    /// <summary>Şehir verisi: her blok için bina yerleşimi. Yakın ve uzak LOD aynı veriyi kullanır, bu yüzden silüet zıplamaz.</summary>
    public static class NHCity
    {
        public struct Building
        {
            public Vector3 p; public float yaw, w, d, h, neon; public int style, seed; public NHMat facade;
            public Vector2 uvo; public bool shop; public int wealth;
        }
        public const float Floor = 3.2f, ShopH = 4.2f;

        public static List<Building> ForBlock(int i, int j)
        {
            List<Building> o = new List<Building>();
            if (NHWorld.Block[i, j] != 1) return o;
            int di = NHWorld.BlockDistrict[i, j]; if (di < 0) return o;
            NHMapData.District D = NHMapData.Districts[di];
            NHRng r = NHRng.At(i, j, 7);
            Vector2[] q = { NHWorld.Nodes[i, j], NHWorld.Nodes[i + 1, j], NHWorld.Nodes[i + 1, j + 1], NHWorld.Nodes[i, j + 1] };
            bool[] street = { NHWorld.EdgeX[i, j], NHWorld.EdgeZ[i + 1, j], NHWorld.EdgeX[i, j + 1], NHWorld.EdgeZ[i, j] };
            float setback = NHWorld.StreetHalf + 4.2f;

            if (D.style == 2)      // CBD: blok başına 1-3 kule + podyum
            {
                int n = r.Int(2, 5);
                Vector2 c = (q[0] + q[1] + q[2] + q[3]) * .25f; float yaw = Yaw(q[1] - q[0]);
                for (int k = 0; k < n; k++)
                {
                    float w = 6 * r.Int(4, 7), d = 6 * r.Int(4, 6);
                    Vector2 off = Rot(new Vector2((k % 2 == 0 ? -1 : 1) * 25f, (k / 2 == 0 ? -1 : 1) * 24f), yaw);
                    float t = r.Value; Add(o, c + off, yaw, w, d, Mathf.Lerp(D.minH, D.maxH, t * t), D, ref r, true);
                }
                return o;
            }
            for (int e = 0; e < 4; e++)
            {
                if (!street[e] && !r.Chance(.35f)) continue;
                Vector2 a = q[e], b = q[(e + 1) % 4]; Vector2 dir = (b - a).normalized, inn = new Vector2(-dir.y, dir.x);
                float len = Vector2.Distance(a, b), t = setback + 1f; float yaw = Yaw(dir);
                float dep0 = D.style == 3 ? 30 : 18;
                while (true)
                {
                    float w = D.style == 3 ? 6 * r.Int(4, 7) : D.style == 4 || D.style == 7 ? 6 * r.Int(2, 3) : 6 * r.Int(2, 5);
                    float d = D.style == 3 ? 6 * r.Int(3, 5) : D.style == 4 || D.style == 7 ? 12 : 6 * r.Int(2, 4);
                    if (t + w > len - setback - dep0 - 2f) break;
                    float keep = D.style == 4 ? .55f : D.style == 7 ? .8f : .93f;
                    Vector2 c = a + dir * (t + w * .5f) + inn * (setback + d * .5f + (D.style == 4 ? 6f : 0f));
                    if (r.Chance(keep * Mathf.Lerp(.55f, 1f, D.density)))
                        Add(o, c, yaw, w, d, r.Range(D.minH, D.maxH), D, ref r, street[e]);
                    t += w + (D.style == 4 || D.style == 7 ? r.Range(7f, 15f) : D.style == 3 ? 7f : r.Chance(.25f) ? r.Range(3f, 7f) : .4f);
                }
            }
            return o;
        }

        private static void Add(List<Building> o, Vector2 c, float yaw, float w, float d, float h, NHMapData.District D, ref NHRng r, bool front)
        {
            float rad = Mathf.Sqrt(w * w + d * d) * .5f;
            // Sokak kıvrımlarında köşe taşmasını, ana yol / kıyı / özel alan çakışmasını ele.
            if (NHWorld.InReserve(c.x, c.y, rad * .8f)) return;
            float lo = 1e9f, hi = -1e9f;
            for (int k = 0; k < 9; k++)
            {
                Vector2 p = c + Rot(new Vector2((k % 3 - 1) * w * .5f, (k / 3 - 1) * d * .5f), yaw);
                if (Mathf.Abs(p.x) > NHWorld.Half - 30 || Mathf.Abs(p.y) > NHWorld.Half - 30) return;
                if (NHWorld.Sample(NHWorld.MajorDist, p.x, p.y) < 4.5f || NHWorld.Sample(NHWorld.Coast, p.x, p.y) < 20f) return;
                float y = NHWorld.HeightAt(p.x, p.y); lo = Mathf.Min(lo, y); hi = Mathf.Max(hi, y);
            }
            if (hi - lo > 7f) return;
            int fl = Mathf.Max(1, Mathf.RoundToInt((h - ShopH) / Floor));
            Building b = new Building
            {
                p = new Vector3(c.x, Mathf.Lerp(lo, hi, .35f) + NHWorld.PadY, c.y), yaw = yaw, w = w, d = d, h = ShopH + fl * Floor,
                style = D.style, neon = D.neon, seed = r.Int(1, 1 << 23), uvo = new Vector2(r.Int(0, 8) / 8f, r.Int(0, 8) / 8f)
            };
            b.wealth = NHMapData.Wealth(NHWorld.DistrictAt(c.x, c.y));
            b.shop = front && D.style != 4 && D.style != 3;
            switch (D.style)
            {
                case 2: b.facade = r.Chance(.7f) ? NHMat.FacadeGlass : NHMat.FacadeOffice; break;
                case 3: b.facade = r.Chance(.6f) ? NHMat.FacadeInd : NHMat.FacadeOffice; break;
                case 1: b.facade = r.Chance(.5f) ? NHMat.FacadeApt : r.Chance(.6f) ? NHMat.FacadeOffice : NHMat.FacadeGlass; break;
                case 5: case 6: b.facade = r.Chance(.65f) ? NHMat.FacadeApt : NHMat.FacadeOffice; break;
                default: b.facade = NHMat.FacadeApt; break;
            }
            o.Add(b);
        }

        /// <summary>Yerel -Z ön cephe (sokağa) bakacak yaw.</summary>
        public static float Yaw(Vector2 dir) => Mathf.Atan2(-dir.y, dir.x) * Mathf.Rad2Deg;
        public static Vector2 Rot(Vector2 v, float yaw)
        {
            float a = -yaw * Mathf.Deg2Rad, c = Mathf.Cos(a), s = Mathf.Sin(a); return new Vector2(v.x * c - v.y * s, v.x * s + v.y * c);
        }

        private static void Walls(NHMeshBuilder m, NHMat mat, float w, float d, float y0, float y1, Vector2 uvo, float cx = 0, float cz = 0)
        {
            // Doku karosu: 8 pencere (24 m) x 8 kat (25.6 m)
            Color32 kd = m.Kind; float x = w * .5f, z = d * .5f; float v0 = uvo.y, v1 = uvo.y + (y1 - y0) / (8 * Floor);
            Vector3 P(float a, float y, float b) => new Vector3(cx + a * x, y, cz + b * z);
            void F(Vector3 a, Vector3 b, Vector3 c, Vector3 e, float len, float o) => m.Quad(mat, a, b, c, e, new Vector2(uvo.x + o, v0), new Vector2(uvo.x + o + len / 24f, v1), kd);
            F(P(-1, y0, -1), P(-1, y1, -1), P(1, y1, -1), P(1, y0, -1), w, 0);
            F(P(1, y0, -1), P(1, y1, -1), P(1, y1, 1), P(1, y0, 1), d, .25f);
            F(P(1, y0, 1), P(1, y1, 1), P(-1, y1, 1), P(-1, y0, 1), w, .5f);
            F(P(-1, y0, 1), P(-1, y1, 1), P(-1, y1, -1), P(-1, y0, -1), d, .75f);
        }

        private static void Tiers(Building b, out float w2, out float d2, out float hA)
        {
            bool t = b.h > 52f; NHRng r = new NHRng(b.seed);
            hA = t ? ShopH + Mathf.Round((b.h - ShopH) * r.Range(.5f, .75f) / Floor) * Floor : b.h;
            w2 = t ? b.w - 6f : b.w; d2 = t ? b.d - 6f : b.d;
        }

        public static void BuildFar(NHMeshBuilder m, Building b)
        {
            m.Set(b.p, b.yaw); Tiers(b, out float w2, out float d2, out float hA);
            Walls(m, b.facade, b.w, b.d, ShopH, hA, b.uvo);
            Walls(m, NHMat.Concrete, b.w, b.d, -3f, ShopH, Vector2.zero);
            Top(m, b.w, b.d, hA);
            if (hA < b.h) { Walls(m, b.facade, w2, d2, hA, b.h, b.uvo); Top(m, w2, d2, b.h); }
            NHRng r = new NHRng(b.seed + 5);
            if (r.Chance(b.neon * (b.h > 40 ? .8f : .3f))) EdgeNeon(m, b, w2, d2, NeonCol(ref r), .5f);
            m.Reset();
        }

        private static void Top(NHMeshBuilder m, float w, float d, float y) =>
            m.Quad(NHMat.Concrete, new Vector3(-w * .5f, y, -d * .5f), new Vector3(-w * .5f, y, d * .5f), new Vector3(w * .5f, y, d * .5f), new Vector3(w * .5f, y, -d * .5f), Vector2.zero, new Vector2(w / 6f, d / 6f));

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

        private static void EdgeNeon(NHMeshBuilder m, Building b, float w, float d, NHCol c, float t)
        {
            float y = b.h + .3f, x = w * .5f, z = d * .5f;
            m.Box(NHMat.Neon, new Vector3(0, y, -z), new Vector3(w + t, t, t), c); m.Box(NHMat.Neon, new Vector3(0, y, z), new Vector3(w + t, t, t), c);
            m.Box(NHMat.Neon, new Vector3(-x, y, 0), new Vector3(t, t, d), c); m.Box(NHMat.Neon, new Vector3(x, y, 0), new Vector3(t, t, d), c);
        }

        private static readonly NHCol[] Cloth = { NHCol.White, NHCol.Red, NHCol.Blue, NHCol.Yellow, NHCol.Teal, NHCol.Cream, NHCol.Purple };
        /// <summary>Fakir semt: çamaşır, çanak anten, yamalı tuğla, filizli çatı. Zengin semt: saksı, taş kaplama, sıcak ışık.</summary>
        private static void Character(NHMeshBuilder m, Building b, float w2, float d2, float x, float z)
        {
            NHRng r = new NHRng(b.seed + 91); if (b.wealth < 0)
            {
                if (b.shop)   // çoğu dükkânın kepengi inik, yanlar sağır duvar
                {
                    int n = Mathf.Max(2, Mathf.RoundToInt(b.w / 6f)); float pw = b.w / n; for (int k = 0; k < n; k++) { if (r.Chance(.2f)) continue; float cx = -x + pw * (k + .5f); m.Box(NHMat.Solid, new Vector3(cx, ShopH * .5f, -z - .06f), new Vector3(pw, ShopH, .1f), NHCol.Concrete); NHCol sc = r.Chance(.4f) ? NHCol.Rust : r.Chance(.5f) ? NHCol.Grey : NHCol.Lead; for (int q = 0; q < 9; q++) m.Box(NHMat.Solid, new Vector3(cx, .2f + q * .31f, -z - .14f), new Vector3(pw - .9f, .26f, .07f), sc, true); }
                    foreach (int e in new[] { -1, 1 }) if (r.Chance(.85f)) m.Box(NHMat.Solid, new Vector3(e * (x + .05f), ShopH * .5f, 0), new Vector3(.1f, ShopH, z * 2), r.Chance(.5f) ? NHCol.Brick : NHCol.Concrete);
                }
                for (int k = 0; k < 4; k++) if (r.Chance(.6f)) { float pw = r.Range(2.5f, 5f), ph = r.Range(1.6f, 3f), px = r.Range(-x + 2.6f, x - 2.6f), py = r.Range(ShopH + 1.5f, Mathf.Max(ShopH + 2f, b.h - 2f)); m.Box(NHMat.Solid, new Vector3(px, py, -z - .02f), new Vector3(pw, ph, .08f), r.Chance(.6f) ? NHCol.Brick : NHCol.Concrete); }
                if (b.h < 60) for (float y = ShopH + Floor; y < b.h - 1; y += Floor) { if (!r.Chance(.45f)) continue; float cx = r.Range(-x + 2.5f, x - 2.5f), len = r.Range(1.6f, 2.4f); m.Box(NHMat.Solid, new Vector3(cx, y + 1.5f, -z - 1.45f), new Vector3(len * 2, .02f, .02f), NHCol.LightGrey); for (float q = -len + .25f; q < len; q += .55f) if (r.Chance(.8f)) { float h = r.Range(.4f, .85f); m.Box(NHMat.Solid, new Vector3(cx + q, y + 1.49f - h * .5f, -z - 1.45f), new Vector3(.42f, h, .025f), Cloth[r.Int(0, Cloth.Length)], true); } }
                for (int k = 0; k < 5; k++) if (r.Chance(.6f)) { Vector3 q = new Vector3(r.Range(-.42f, .42f) * w2, b.h + 1.2f, -d2 * .42f); m.Box(NHMat.Solid, q - Vector3.up * .5f, new Vector3(.06f, 1f, .06f), NHCol.Grey); m.Ellipsoid(NHMat.Solid, q + Vector3.up * .15f, new Vector3(.45f, .45f, .1f), 9, 4, NHCol.LightGrey); }
                if (r.Chance(.5f)) foreach (int a in new[] { -1, 1 }) foreach (int c in new[] { -1, 0, 1 }) for (int q = 0; q < 3; q++) m.Box(NHMat.Solid, new Vector3(c * w2 * .4f + q * .14f, b.h + 1.1f, a * d2 * .4f + (q % 2) * .14f), new Vector3(.035f, r.Range(1.2f, 2.2f), .035f), NHCol.Rust);
                if (r.Chance(.45f)) { m.Box(NHMat.Solid, new Vector3(x - 1.2f, .5f, -z - .9f), new Vector3(1.3f, 1f, .8f), NHCol.Rust); for (int q = 0; q < 4; q++) m.Ellipsoid(NHMat.Solid, new Vector3(x - 2.4f - q * .55f, .28f, -z - r.Range(.6f, 1.1f)), new Vector3(.32f, .3f, .3f), 7, 4, q % 2 == 0 ? NHCol.Black : NHCol.DarkGrey); }
            }
            else
            {
                for (float q = -x + 1.4f; q < x - 1f; q += 5.6f) { m.Box(NHMat.Solid, new Vector3(q, .35f, -z - 1.1f), new Vector3(1.5f, .7f, .6f), NHCol.Stone); m.Ellipsoid(NHMat.Solid, new Vector3(q, .95f, -z - 1.1f), new Vector3(.72f, .45f, .34f), 8, 5, r.Chance(.5f) ? NHCol.Leaf1 : NHCol.Leaf2); if (r.Chance(.5f)) for (int e = 0; e < 5; e++) m.Ellipsoid(NHMat.Solid, new Vector3(q + r.Range(-.55f, .55f), 1.28f, -z - 1.1f + r.Range(-.2f, .2f)), Vector3.one * .08f, 5, 3, r.Chance(.5f) ? NHCol.Pink : NHCol.White); }
                foreach (int e in new[] { -1, 1 }) { m.Box(NHMat.Solid, new Vector3(e * (x - .3f), ShopH * .5f, -z - .12f), new Vector3(.6f, ShopH, .3f), NHCol.Stone); m.Box(NHMat.Lamp, new Vector3(e * (x - .3f), 2.7f, -z - .32f), new Vector3(.16f, .5f, .1f), NHCol.WarmWhite, true); }
                m.Box(NHMat.Lamp, new Vector3(0, b.h + .05f, -d2 * .5f - .22f), new Vector3(w2, .08f, .08f), NHCol.WarmWhite, true);
            }
        }

        /// <summary>Yakın LOD: dükkan vitrini, balkon, tabela, reklam ekranı, çatı ekipmanı.</summary>
        public static void BuildNear(NHMeshBuilder m, NHMeshBuilder props, NHCollision col, List<NHChunkData.L> lights, Building b)
        {
            NHRng r = new NHRng(b.seed); r.Value.ToString();
            m.Set(b.p, b.yaw); props.Set(m.M); Tiers(b, out float w2, out float d2, out float hA);
            float x = b.w * .5f, z = b.d * .5f;
            Walls(m, b.facade, b.w, b.d, ShopH, hA, b.uvo);
            if (hA < b.h) { Walls(m, b.facade, w2, d2, hA, b.h, b.uvo); Top(m, b.w, b.d, hA); }
            Top(m, w2, d2, b.h);
            col.Box(m.M, new Vector3(0, (hA - 4f) * .5f, 0), new Vector3(b.w, hA + 4f, b.d));
            if (hA < b.h) col.Box(m.M, new Vector3(0, (hA + b.h) * .5f, 0), new Vector3(w2, b.h - hA, d2));

            // Zemin kat
            Walls(m, NHMat.Concrete, b.w, b.d, -4f, 0f, Vector2.zero);
            if (b.shop)
            {
                float o = r.Int(0, 8) / 8f;
                m.Quad(NHMat.Shop, new Vector3(-x, 0, -z), new Vector3(-x, ShopH, -z), new Vector3(x, ShopH, -z), new Vector3(x, 0, -z), new Vector2(o, 0), new Vector2(o + b.w / 48f, 1));
                m.Quad(NHMat.Shop, new Vector3(x, 0, -z), new Vector3(x, ShopH, -z), new Vector3(x, ShopH, z), new Vector3(x, 0, z), new Vector2(o + .5f, 0), new Vector2(o + .5f + b.d / 48f, 1));
                m.Quad(NHMat.Shop, new Vector3(-x, 0, z), new Vector3(-x, ShopH, z), new Vector3(-x, ShopH, -z), new Vector3(-x, 0, -z), new Vector2(o + .25f, 0), new Vector2(o + .25f + b.d / 48f, 1));
                m.Quad(NHMat.Concrete, new Vector3(x, 0, z), new Vector3(x, ShopH, z), new Vector3(-x, ShopH, z), new Vector3(-x, 0, z), Vector2.zero, new Vector2(b.w / 6f, .7f));
                // Tente / saçak + altı ışık şeridi
                NHCol nc = NeonCol(ref r);
                props.Box(NHMat.Solid, new Vector3(0, ShopH - .05f, -z - .7f), new Vector3(b.w, .14f, 1.4f), NHCol.DarkGrey, true);
                props.Box(b.wealth < 0 ? NHMat.Solid : NHMat.Neon, new Vector3(0, ShopH - .05f, -z - 1.42f), new Vector3(b.w - .2f, .1f, .06f), b.wealth < 0 ? NHCol.Grey : nc);
                if (r.Chance(b.wealth < 0 ? .2f : .6f)) lights.Add(new NHChunkData.L { p = m.M.MultiplyPoint3x4(new Vector3(0, 3.4f, -z - 2.2f)), c = ToColor(nc), r = 13f, i = 2.2f });
                if (b.wealth >= 0) props.GroundGlow(new Vector3(0, .06f, -z - 2.2f), 5f, (Color32)(ToColor(nc) * .55f));
            }
            else Walls(m, b.style == 3 ? NHMat.FacadeInd : NHMat.FacadeApt, b.w, b.d, 0f, ShopH, b.uvo);

            // Kat silmeleri + parapet
            m.Box(NHMat.Solid, new Vector3(0, ShopH + .1f, 0), new Vector3(b.w + .5f, .28f, b.d + .5f), NHCol.Concrete, true);
            void Rim(float w, float d, float y)
            {
                m.Box(NHMat.Solid, new Vector3(0, y + .4f, -d * .5f), new Vector3(w + .3f, .9f, .3f), NHCol.Concrete); m.Box(NHMat.Solid, new Vector3(0, y + .4f, d * .5f), new Vector3(w + .3f, .9f, .3f), NHCol.Concrete);
                m.Box(NHMat.Solid, new Vector3(-w * .5f, y + .4f, 0), new Vector3(.3f, .9f, d), NHCol.Concrete); m.Box(NHMat.Solid, new Vector3(w * .5f, y + .4f, 0), new Vector3(.3f, .9f, d), NHCol.Concrete);
            }
            Rim(w2, d2, b.h); if (hA < b.h) Rim(b.w, b.d, hA);

            // Balkonlar (apartman)
            if (b.facade == NHMat.FacadeApt && b.h < 60)
                for (float y = ShopH + Floor; y < b.h - 1f; y += Floor)
                    for (float bx = -x + 3f; bx < x - 1f; bx += 6f)
                    {
                        if (!r.Chance(.72f)) continue;
                        props.Box(NHMat.Solid, new Vector3(bx, y, -z - .6f), new Vector3(2.7f, .14f, 1.2f), NHCol.Concrete, true);
                        props.Box(NHMat.Solid, new Vector3(bx, y + .52f, -z - 1.17f), new Vector3(2.7f, .9f, .05f), r.Chance(.5f) ? NHCol.DarkGrey : NHCol.Lead);
                        if (new NHRng(b.seed + (int)(y * 31 + bx * 7)).Chance(.045f)) NHLandmarks.Flag(props, new Vector3(bx - .75f, y - .35f, -z - 1.24f), 1f);
                        if (r.Chance(.22f)) props.Box(NHMat.Solid, new Vector3(bx + 1f, y + .5f, -z - .3f), new Vector3(.8f, .6f, .4f), NHCol.LightGrey, true);
                    }

            if (b.wealth != 0) Character(props, b, w2, d2, x, z); if (b.wealth > 0) for (float q = -x + 1.4f; q < x - 1f; q += 5.6f) col.Box(m.M, new Vector3(q, .5f, -z - 1.1f), new Vector3(1.5f, 1f, .6f));
            // Çatı: klima, su deposu, anten
            int n = r.Int(1, 4);
            for (int k = 0; k < n; k++)
                props.Box(NHMat.Solid, new Vector3(r.Range(-.32f, .32f) * w2, b.h + .8f, r.Range(-.3f, .3f) * d2), new Vector3(r.Range(1.4f, 3.4f), 1.6f, r.Range(1.2f, 2.6f)), r.Chance(.5f) ? NHCol.Grey : NHCol.LightGrey);
            if (r.Chance(.35f)) props.Cylinder(NHMat.Solid, new Vector3(-w2 * .25f, b.h, d2 * .2f), 1.2f, 1.2f, 2.4f, 8, NHCol.Rust);
            if (b.h > 24f && r.Chance(.5f))
            {
                float ah = r.Range(5f, 14f); props.Box(NHMat.Solid, new Vector3(w2 * .2f, b.h + ah * .5f, 0), new Vector3(.18f, ah, .18f), NHCol.DarkGrey);
                props.Box(NHMat.Neon, new Vector3(w2 * .2f, b.h + ah, 0), new Vector3(.4f, .4f, .4f), NHCol.Red);
            }

            // Neon
            NHRng rf = new NHRng(b.seed + 5);
            if (rf.Chance(b.neon * (b.h > 40 ? .8f : .3f))) { NHCol ec = NeonCol(ref rf); EdgeNeon(m, b, w2, d2, ec, .3f); }
            if (b.shop && r.Chance(b.neon))   // dikey blade tabela (iki yüz)
            {
                NHMeshBuilder.SignUV(20 + r.Int(0, 8), out Vector2 ua, out Vector2 ub); float sh = Mathf.Min(7.5f, b.h - ShopH - .6f), sw = sh / 3f; float sx = r.Chance(.5f) ? -x + .8f : x - .8f, y0 = ShopH + .5f;
                if (sh > 3f)
                {
                    Vector3 A(float zz, float y) => new Vector3(sx, y, -z - .3f - zz);
                    props.Quad(NHMat.Sign, A(sw, y0) + Vector3.right * .12f, A(sw, y0 + sh) + Vector3.right * .12f, A(0, y0 + sh) + Vector3.right * .12f, A(0, y0) + Vector3.right * .12f, ua, ub);
                    props.Quad(NHMat.Sign, A(0, y0) - Vector3.right * .12f, A(0, y0 + sh) - Vector3.right * .12f, A(sw, y0 + sh) - Vector3.right * .12f, A(sw, y0) - Vector3.right * .12f, ua, ub);
                    props.Box(NHMat.Solid, new Vector3(sx, y0 + sh * .5f, -z - .3f - sw * .5f), new Vector3(.2f, sh + .2f, sw + .2f), NHCol.Black, true);
                }
            }
            if (b.shop && r.Chance(b.neon * .8f))   // yatay tabela
            {
                NHMeshBuilder.SignUV(r.Int(0, 20), out Vector2 ua, out Vector2 ub); float sw = Mathf.Min(6.4f, b.w * .5f), sh = sw * .5f; float sx = r.Range(-.2f, .2f) * b.w, sy = ShopH + .5f;
                if (sy + sh < b.h) { props.Box(NHMat.Solid, new Vector3(sx, sy + sh * .5f, -z - 1.32f), new Vector3(sw + .2f, sh + .2f, .16f), NHCol.Black, true);
                props.Quad(NHMat.Sign, new Vector3(sx - sw * .5f, sy, -z - 1.42f), new Vector3(sx - sw * .5f, sy + sh, -z - 1.42f), new Vector3(sx + sw * .5f, sy + sh, -z - 1.42f), new Vector3(sx + sw * .5f, sy, -z - 1.42f), ua, ub); }
            }
            if (b.h > 26f && b.w >= 18f && r.Chance(b.neon * .45f))   // dev reklam ekranı
            {
                int ad = r.Int(0, 8); Vector2 ua = new Vector2((ad % 2) * .5f + .002f, (ad / 2) * .25f + .002f), ub = ua + new Vector2(.496f, .246f);
                float sw = Mathf.Min(16f, b.w - 3f), sh = sw * .5f, sy = Mathf.Min(hA - sh - 1.5f, r.Range(12f, 22f));
                if (sy > ShopH + 3f)
                {
                    m.Box(NHMat.Solid, new Vector3(0, sy + sh * .5f, -z - 1.45f), new Vector3(sw + .5f, sh + .5f, .3f), NHCol.Black, true);
                    m.Quad(NHMat.Ad, new Vector3(-sw * .5f, sy, -z - 1.63f), new Vector3(-sw * .5f, sy + sh, -z - 1.63f), new Vector3(sw * .5f, sy + sh, -z - 1.63f), new Vector3(sw * .5f, sy, -z - 1.63f), ua, ub);
                    lights.Add(new NHChunkData.L { p = m.M.MultiplyPoint3x4(new Vector3(0, sy, -z - 6f)), c = ad % 2 == 0 ? new Color(1f, .2f, .7f) : new Color(.2f, .8f, 1f), r = 26f, i = 4f });
                }
            }
            m.Reset(); props.Reset();
        }
    }
}
