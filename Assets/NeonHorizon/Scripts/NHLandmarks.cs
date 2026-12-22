using System.Collections.Generic;
using UnityEngine;

namespace NeonHorizon
{
    /// <summary>Haritadaki özel yapılar: Boğaz köprüsü, Kalamış Marina, Çamlıca Kulesi, Kız Kulesi, kampüsler, camiler, gar, stadyum, iskeleler.</summary>
    public static class NHLandmarks
    {
        /// <summary>Kampüs otoparkındaki araç; yapı Blender modeliyle değiştikten sonra eklenir.</summary>
        public struct Parked { public Matrix4x4 at; public int type; public NHCol paint; }
        public class Part { public readonly List<Parked> cars = new List<Parked>(); public string name; public NHMeshBuilder m = new NHMeshBuilder(); public NHCollision c = new NHCollision(); }
        public struct Kid { public NHVenueBuild.Actor a; } public static readonly List<Kid> Extra = new List<Kid>();
        public struct Moor { public Vector3 p; public float yaw; public int type; }
        public static readonly List<Moor> Moorings = new List<Moor>();
        public static readonly List<NHChunkData.L> Lights = new List<NHChunkData.L>();
        public static readonly List<Vector4> Decks = new List<Vector4>();   // haritada gösterilen iskeleler (x,z,x,z)
        public static readonly List<Vector4> Holos = new List<Vector4>();  // xyz + ölçek

        public static List<Part> Build()
        {
            Moorings.Clear(); Lights.Clear(); Holos.Clear(); Decks.Clear(); Extra.Clear(); NHLife.Plan(); List<Part> o = new List<Part>();
            Part P(string n) { Part p = new Part { name = n }; o.Add(p); return p; }
            Bridge(P("Bogaz_Koprusu")); Marina(P("Kalamis_Marina")); Camlica(P("Camlica_Kulesi")); KizKulesi(P("Kiz_Kulesi")); Stadium(P("Stadyum")); Station(P("Haydarpasa_Gar")); Lab(P("Polonez_Lab")); Square(P("Kadikoy_Meydani"));
            foreach (string s in new[] { "CAMI_USKUDAR", "CAMI_KADIKOY", "CAMI_UMRANIYE" }) Mosque(P(s), NHWorld.GetReserve(s));
            foreach (NHMapData.Campus c in NHMapData.Campuses) Campus(P("Kampus_" + c.name), c);
            foreach (NHMapData.PierDef d in NHMapData.Piers) Pier(P(d.name), d); FishPier(P("Balikci_Iskelesi")); Home(); Promenade(P("Sahil_Banklari"));
            Overpass(P("Ust_Gecit")); o.Add(NHTransit.BuildStatic());
            Horizon(P("Ufuk"));
            return o;
        }

        private static void Solid(Part p, NHMat m, Vector3 c, Vector3 s, NHCol col, bool bottom = false) { p.m.Box(m, c, s, col, bottom); p.c.Box(p.m.M, c, s); }
        private static void Conc(Part p, Vector3 c, Vector3 s, float tile = 6f) { p.m.TexBox(NHMat.Concrete, c, s, tile, true); p.c.Box(p.m.M, c, s); }
        private static void Light(Vector3 p, Color c, float r, float i) => Lights.Add(new NHChunkData.L { p = p, c = c, r = r, i = i });
        /// <summary>Cephe dokulu blok (8x8 pencere = 24 x 25.6 m).</summary>
        private static void Tower(Part p, NHMat f, Vector3 b, Vector3 s, float off = 0)
        {
            float x = s.x * .5f, z = s.z * .5f, v = s.y / 25.6f; Vector3 Q(float a, float y, float c) => b + new Vector3(a * x, y, c * z);
            void F(Vector3 a, Vector3 c, Vector3 d, Vector3 e, float l, float u) => p.m.Quad(f, a, c, d, e, new Vector2(u + off, off), new Vector2(u + off + l / 24f, v + off), p.m.Kind);
            F(Q(-1, 0, -1), Q(-1, s.y, -1), Q(1, s.y, -1), Q(1, 0, -1), s.x, 0); F(Q(1, 0, -1), Q(1, s.y, -1), Q(1, s.y, 1), Q(1, 0, 1), s.z, .25f);
            F(Q(1, 0, 1), Q(1, s.y, 1), Q(-1, s.y, 1), Q(-1, 0, 1), s.x, .5f); F(Q(-1, 0, 1), Q(-1, s.y, 1), Q(-1, s.y, -1), Q(-1, 0, -1), s.z, .75f);
            p.m.Quad(NHMat.Concrete, Q(-1, s.y, -1), Q(-1, s.y, 1), Q(1, s.y, 1), Q(1, s.y, -1), Vector2.zero, new Vector2(s.x / 6, s.z / 6)); p.c.Box(p.m.M, b + Vector3.up * (s.y * .5f - 2f), s + Vector3.up * 4f);
        }
        private static void Rim(Part p, Vector3 c, float w, float d, float t, NHCol col)
        {
            p.m.Box(NHMat.Neon, c + new Vector3(0, 0, -d * .5f), new Vector3(w + t, t, t), col); p.m.Box(NHMat.Neon, c + new Vector3(0, 0, d * .5f), new Vector3(w + t, t, t), col); p.m.Box(NHMat.Neon, c + new Vector3(-w * .5f, 0, 0), new Vector3(t, t, d), col); p.m.Box(NHMat.Neon, c + new Vector3(w * .5f, 0, 0), new Vector3(t, t, d), col);
        }
        private static void AdBoard(Part p, int ad, Vector3 c, float w, bool back = false)
        {
            Vector2 a = new Vector2((ad % 2) * .5f + .002f, (3 - ad / 2) * .25f + .002f), b = a + new Vector2(.496f, .246f); float h = w * .5f, x = w * .5f * (back ? -1 : 1), z = back ? .25f : -.25f;
            p.m.Box(NHMat.Solid, c, new Vector3(w + .8f, h + .8f, .4f), NHCol.Black, true); p.m.Quad(NHMat.Ad, c + new Vector3(-x, -h * .5f, z), c + new Vector3(-x, h * .5f, z), c + new Vector3(x, h * .5f, z), c + new Vector3(x, -h * .5f, z), a, b);
        }

        private static void Bridge(Part p)
        {
            NHWorld.Road R = null; foreach (NHWorld.Road r in NHWorld.Roads) if (r.bridge) R = r; if (R == null) return; int n = R.p.Length; float hw = R.width * .5f;
            NHMeshBuilder.Sub s = p.m.Get(NHMat.Highway);
            for (int i = 0; i < n - 1; i++)
            {
                Vector3 a = R.p[i], b = R.p[i + 1], ra = R.Right(i) * hw, rb = R.Right(i + 1) * hw, d = Vector3.up * 1.8f, t = Vector3.up * .3f;
                p.m.Quad(NHMat.Highway, a - ra + t, b - rb + t, b + rb + t, a + ra + t, new Vector2(0, i * .5f), new Vector2(1, i * .5f + .5f)); p.c.Quad(a - ra + t, b - rb + t, b + rb + t, a + ra + t);
                p.m.Quad(NHMat.Solid, a + ra - d, b + rb - d, b - rb - d, a - ra - d, NHCol.DarkGrey);
                for (int q = -1; q <= 1; q += 2)
                {
                    Vector3 e = a + ra * q, f = b + rb * q, u = Vector3.up * 1.4f; if (q > 0) { p.m.Quad(NHMat.Solid, e - d, e + u, f + u, f - d, NHCol.Grey); p.m.Quad(NHMat.Solid, f, f + u, e + u, e, NHCol.Grey); p.c.Quad(f, f + u, e + u, e); }
                    else { p.m.Quad(NHMat.Solid, f - d, f + u, e + u, e - d, NHCol.Grey); p.m.Quad(NHMat.Solid, e, e + u, f + u, f, NHCol.Grey); p.c.Quad(e, e + u, f + u, f); }
                    p.m.Beam(NHMat.Neon, e + u, f + u, .28f, NHCol.Magenta); p.m.Beam(NHMat.Neon, e - d * .5f, f - d * .5f, .4f, NHCol.Violet);
                }
                if (i % 5 == 0) Light(a + Vector3.up * 8f, new Color(1f, .3f, .75f), 34f, 7f);
            }
            int t0 = n / 5, t1 = n * 3 / 5; float top = 165f;   // iki kule
            foreach (int k in new[] { t0, t1 })
            {
                Vector3 c = R.p[k], r = R.Right(k); float yaw = Mathf.Atan2(R.dir[k].x, R.dir[k].z) * Mathf.Rad2Deg; p.m.Set(new Vector3(c.x, 0, c.z), yaw);
                for (int q = -1; q <= 1; q += 2) { Conc(p, new Vector3(q * (hw + 4f), -6f, 0), new Vector3(16, 20, 18)); Solid(p, NHMat.Paint, new Vector3(q * (hw + 4f), top * .5f, 0), new Vector3(5f, top, 6.5f), NHCol.Lead); p.m.Box(NHMat.Neon, new Vector3(q * (hw + 4f), top * .5f + 6f, -3.4f), new Vector3(.8f, top - 14f, .3f), NHCol.Magenta); p.m.Box(NHMat.Neon, new Vector3(q * (hw + 4f), top * .5f + 6f, 3.4f), new Vector3(.8f, top - 14f, .3f), NHCol.Magenta); p.m.Box(NHMat.Neon, new Vector3(q * (hw + 4f), top + 1.5f, 0), new Vector3(2, 3, 2), NHCol.Red); }
                foreach (float y in new[] { c.y - 5f, 88f, 128f, top - 6f }) p.m.Box(NHMat.Paint, new Vector3(0, y, 0), new Vector3(hw * 2 + 8f, 5f, 4.5f), NHCol.Lead, true); p.m.Reset();
            }
            float Cable(int i)
            {
                if (i < t0) return Mathf.Lerp(R.p[0].y + 40f, top, Mathf.Pow(i / (float)t0, 1.4f)); if (i > t1) return Mathf.Lerp(top, R.p[n - 1].y + 2f, 1f - Mathf.Pow(1f - (i - t1) / (float)(n - 1 - t1), 1.35f));
                float u = (i - t0) / (float)(t1 - t0) * 2f - 1f; return Mathf.Lerp(R.p[(t0 + t1) / 2].y + 9f, top, u * u);
            }
            for (int i = 0; i < n - 1; i++) for (int q = -1; q <= 1; q += 2)
            {
                Vector3 a = R.p[i] + R.Right(i) * (q * (hw + 1f)), b = R.p[i + 1] + R.Right(i + 1) * (q * (hw + 1f)); Vector3 ca = new Vector3(a.x, Cable(i), a.z), cb = new Vector3(b.x, Cable(i + 1), b.z); p.m.Beam(NHMat.Paint, ca, cb, .7f, NHCol.Lead); p.m.Beam(NHMat.Neon, ca + Vector3.up * .5f, cb + Vector3.up * .5f, .3f, NHCol.Pink); if (i % 2 == 0) p.m.Beam(NHMat.Solid, a, ca, .16f, NHCol.LightGrey);
            }
            // Avrupa yakası kapısı (harita sınırı)
            Vector3 g = R.p[0] + R.dir[0] * 25f; p.m.Set(g, Mathf.Atan2(R.dir[0].x, R.dir[0].z) * Mathf.Rad2Deg); for (int y = 0; y < 6; y++) p.m.Box(NHMat.Neon, new Vector3(0, 2f + y * 3f, 0), new Vector3(hw * 2f, .15f, .15f), NHCol.Magenta); p.c.Box(p.m.M, new Vector3(0, 9f, 0), new Vector3(hw * 2f, 18f, 1f)); p.m.Reset();
        }

        private static void Marina(Part p)
        {
            Vector2 c = NHWorld.ToWorld(NHMapData.LM_KALAMIS_MARINA); NHRng r = new NHRng(5); float X = c.x, Z = c.y; int boats = 0;
            // Havzayı tara: batıdan doğuya uzanan ponton parmakları (haritadaki gibi)
            for (int k = 0; k < 9; k++)
            {
                float z = Z + 170f - k * 62f, x0 = float.NaN, x1 = 0, best = 0, run = float.NaN;
                for (float x = X - 420f; x < X + 420f; x += 5f) { bool w = NHWorld.HeightAt(x, z) < -1.2f; if (w && float.IsNaN(run)) run = x; if ((!w || x > X + 414f) && !float.IsNaN(run)) { if (x - run > best) { best = x - run; x0 = run; x1 = x; } run = float.NaN; } }
                if (best < 90f) continue; bool west = k % 2 == 0; float len = Mathf.Min(best - 60f, 170f), a = west ? x0 - 9f : x1 + 9f, b = west ? x0 + len : x1 - len; float mid = (a + b) * .5f, L = Mathf.Abs(b - a);
                Solid(p, NHMat.Solid, new Vector3(mid, .85f, z), new Vector3(L, .5f, 4f), NHCol.Wood, true); Decks.Add(new Vector4(a, z, b, z)); p.m.Box(NHMat.Neon, new Vector3(mid, 1.02f, z - 2.02f), new Vector3(L, .1f, .06f), NHCol.Cyan); p.m.Box(NHMat.Neon, new Vector3(mid, 1.02f, z + 2.02f), new Vector3(L, .1f, .06f), NHCol.Magenta);
                for (float t = 18f; t < L - 5f; t += 14f)
                {
                    float x = Mathf.Lerp(a, b, t / L); for (int s = -1; s <= 1; s += 2)
                    {
                        if (NHWorld.HeightAt(x, z + s * 14f) > -1f) continue; Solid(p, NHMat.Solid, new Vector3(x - 5.5f, .8f, z + s * 8f), new Vector3(1.4f, .35f, 12f), NHCol.WoodDark, true);
                        if (r.Chance(.86f)) { int ty = r.Int(0, 3); Moorings.Add(new Moor { p = new Vector3(x + 1.2f, 0, z + s * (ty == 1 ? 13.5f : ty == 2 ? 9f : 7f)), yaw = s > 0 ? 180 : 0, type = ty }); boats++; }
                    }
                    if ((int)(t / 14f) % 2 == 0) { p.m.Box(NHMat.Solid, new Vector3(x, 2.3f, z), new Vector3(.12f, 2.6f, .12f), NHCol.DarkGrey); p.m.Box(NHMat.Lamp, new Vector3(x, 3.6f, z), new Vector3(.4f, .3f, .4f), NHCol.WarmWhite); Light(new Vector3(x, 3.4f, z), new Color(1f, .7f, .45f), 14f, 2.5f); }
                }
            }
            // Marina girişinde tabela kulesi ve gece kulüpleri: havzanın kuzey kıyısı
            int made = 0;
            for (float x = X - 330f; x < X + 330f && made < 9; x += 46f)
            {
                float z = Z; while (z < Z + 420f && NHWorld.Sample(NHWorld.Coast, x, z) < 26f) z += 5f; if (z >= Z + 420f || NHWorld.Sample(NHWorld.MajorDist, x, z) < 26f) continue; float g = NHWorld.HeightAt(x, z); if (NHWorld.InReserve(x, z, 30)) continue;
                p.m.Set(new Vector3(x, g, z), 0); NHCol nc = NHCity.NeonCol(ref r); float h = r.Range(6f, 11f); Solid(p, NHMat.Solid, new Vector3(0, h * .5f - 1f, 8f), new Vector3(30, h + 2f, 15), NHCol.Black); p.m.Quad(NHMat.Shop, new Vector3(-15, 0, .45f), new Vector3(-15, 4.2f, .45f), new Vector3(15, 4.2f, .45f), new Vector3(15, 0, .45f), new Vector2(made * .125f, 0), new Vector2(made * .125f + .625f, 1)); Rim(p, new Vector3(0, h + .1f, 8f), 30, 15, .35f, nc);
                NHMeshBuilder.SignUV((made * 5 + 1) % 16, out Vector2 ua, out Vector2 ub); p.m.Box(NHMat.Solid, new Vector3(0, h + 3f, 2f), new Vector3(9.4f, 4.9f, .3f), NHCol.Black, true); p.m.Quad(NHMat.Sign, new Vector3(-4.6f, h + .7f, 1.8f), new Vector3(-4.6f, h + 5.3f, 1.8f), new Vector3(4.6f, h + 5.3f, 1.8f), new Vector3(4.6f, h + .7f, 1.8f), ua, ub);
                for (int t = 0; t < 5; t++) { float tx = -12f + t * 6f; p.m.Cylinder(NHMat.Solid, new Vector3(tx, .1f, -3.2f), .5f, .5f, .75f, 8, NHCol.White); p.m.Lathe(NHMat.Solid, new Vector3(tx, 2.2f, -3.2f), new[] { new Vector2(1.6f, 0), new Vector2(.01f, .6f) }, 8, t % 2 == 0 ? NHCol.Magenta : NHCol.Teal); p.m.Box(NHMat.Solid, new Vector3(tx, 1.4f, -3.2f), new Vector3(.06f, 2.2f, .06f), NHCol.Grey); }
                p.m.Reset(); Light(new Vector3(x, g + 4f, z - 5f), NHCity.ToColor(nc), 22f, 5f); made++;
            }
        }

        private static void Camlica(Part p)
        {
            NHWorld.Reserve R = NHWorld.GetReserve("CAMLICA_KULESI"); float g = NHWorld.HeightAt(R.c.x, R.c.y); p.m.Set(new Vector3(R.c.x, g, R.c.y), 0);
            p.m.Lathe(NHMat.Concrete, new Vector3(0, -2f, 0), new[] { new Vector2(44, 0), new Vector2(44, 3), new Vector2(43.9f, 3), new Vector2(.1f, 3) }, 32, NHCol.Concrete); p.c.Box(p.m.M, new Vector3(0, -.5f, 0), new Vector3(62, 3, 62));
            Vector2[] f = { new Vector2(17, 0), new Vector2(9, 22), new Vector2(7, 60), new Vector2(6.5f, 118), new Vector2(13, 130), new Vector2(17, 142), new Vector2(17.5f, 158), new Vector2(15, 172), new Vector2(8, 186), new Vector2(5, 196), new Vector2(2.6f, 214), new Vector2(1.4f, 240), new Vector2(.4f, 290) }; p.m.Lathe(NHMat.Paint, Vector3.up, f, 24, NHCol.Lead);
            foreach (float y in new[] { 131f, 143f, 151f, 159f, 173f }) { float rr = 0; for (int i = 0; i < f.Length - 1; i++) if (y >= f[i].y && y <= f[i + 1].y) rr = Mathf.Lerp(f[i].x, f[i + 1].x, Mathf.InverseLerp(f[i].y, f[i + 1].y, y)); p.m.Lathe(NHMat.Neon, new Vector3(0, y + 1, 0), new[] { new Vector2(rr + .15f, -.7f), new Vector2(rr + .5f, 0), new Vector2(rr + .15f, .7f) }, 24, y > 150 ? NHCol.Violet : NHCol.Magenta); }
            for (int k = 0; k < 6; k++) { float a = k * Mathf.PI / 3f; Vector3 d = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a)); p.m.Beam(NHMat.Neon, d * 17.2f + Vector3.up, d * 9.2f + Vector3.up * 23f, .5f, NHCol.Magenta); p.m.Beam(NHMat.Neon, d * 9.2f + Vector3.up * 23f, d * 6.8f + Vector3.up * 119f, .4f, NHCol.Magenta); }
            p.m.Box(NHMat.Neon, new Vector3(0, 292, 0), new Vector3(1.6f, 3, 1.6f), NHCol.Red); p.c.Box(p.m.M, new Vector3(0, 60, 0), new Vector3(16, 124, 16)); p.m.Reset(); for (int k = 0; k < 4; k++) Light(new Vector3(R.c.x + (k % 2 * 2 - 1) * 28, g + 8, R.c.y + (k / 2 * 2 - 1) * 28), new Color(1f, .15f, .7f), 45, 12);
        }

        private static void KizKulesi(Part p)
        {
            Vector2 c = NHWorld.ToWorld(NHMapData.LM_KIZ_KULESI); p.m.Set(new Vector3(c.x, 0, c.y), 0);
            p.m.Lathe(NHMat.Concrete, new Vector3(0, -10, 0), new[] { new Vector2(34, 0), new Vector2(29, 12.6f), new Vector2(28.9f, 12.6f), new Vector2(.1f, 12.6f) }, 24, NHCol.Stone); p.c.Box(p.m.M, new Vector3(0, 1.3f, 0), new Vector3(42, 2.6f, 42)); p.m.Lathe(NHMat.Neon, new Vector3(0, 2.5f, 0), new[] { new Vector2(29, -.2f), new Vector2(29.3f, 0), new Vector2(29, .2f) }, 24, NHCol.Magenta);
            Tower(p, NHMat.FacadeApt, new Vector3(4, 2.6f, 0), new Vector3(24, 7.4f, 15), .125f); p.m.Hull(NHMat.Solid, new[] { -8f, 0, 8f }, new[] { 12.4f, .3f, 12.4f }, new[] { 12.6f, 12.6f, 12.6f }, new[] { 10f, 10f, 10f }, new[] { 10.1f, 13.5f, 10.1f }, NHCol.Rust);
            Tower(p, NHMat.FacadeApt, new Vector3(-8, 2.6f, 0), new Vector3(9, 19, 9), .25f); p.m.Box(NHMat.Solid, new Vector3(-8, 21.8f, 0), new Vector3(11, .8f, 11), NHCol.Cream, true); p.m.Cylinder(NHMat.Solid, new Vector3(-8, 22, 0), 3.4f, 3.2f, 5, 12, NHCol.Cream); p.m.Lathe(NHMat.Lamp, new Vector3(-8, 24, 0), new[] { new Vector2(3.5f, 0), new Vector2(3.45f, 1.6f) }, 12, NHCol.WarmWhite);
            p.m.Lathe(NHMat.Solid, new Vector3(-8, 27, 0), new[] { new Vector2(4, 0), new Vector2(3.4f, 1.6f), new Vector2(1.4f, 3.2f), new Vector2(.4f, 4.6f), new Vector2(.05f, 12) }, 12, NHCol.Lead); p.m.Box(NHMat.Neon, new Vector3(-8, 39.4f, 0), new Vector3(.7f, .7f, .7f), NHCol.Red); p.m.Reset(); Light(new Vector3(c.x, 14, c.y - 18), new Color(1f, .35f, .8f), 50, 14); Light(new Vector3(c.x - 8, 25, c.y), new Color(1f, .8f, .5f), 40, 10);
        }

        private static void Mosque(Part p, NHWorld.Reserve R)
        {
            float g = NHWorld.HeightAt(R.c.x, R.c.y); p.m.Set(new Vector3(R.c.x, g, R.c.y), 28); Conc(p, new Vector3(0, -.6f, 0), new Vector3(64, 2.4f, 64)); float b = .6f;
            Solid(p, NHMat.Solid, new Vector3(0, b + 7, 6), new Vector3(30, 14, 30), NHCol.Stone); Solid(p, NHMat.Solid, new Vector3(0, b + 9.5f, 6), new Vector3(23, 15, 23), NHCol.Stone);
            Vector2[] Dome(float r, float h) { Vector2[] d = new Vector2[9]; for (int i = 0; i < 9; i++) { float a = i / 8f * Mathf.PI * .5f; d[i] = new Vector2(Mathf.Max(.02f, Mathf.Cos(a) * r), Mathf.Sin(a) * h); } return d; }
            p.m.Cylinder(NHMat.Solid, new Vector3(0, b + 17, 6), 10.6f, 10.4f, 3, 20, NHCol.Stone); p.m.Lathe(NHMat.Lamp, new Vector3(0, b + 18, 6), new[] { new Vector2(10.75f, 0), new Vector2(10.6f, 1.2f) }, 20, NHCol.WarmWhite); p.m.Lathe(NHMat.Solid, new Vector3(0, b + 20, 6), Dome(10.8f, 8.6f), 22, NHCol.Lead); p.m.Beam(NHMat.Paint, new Vector3(0, b + 28.4f, 6), new Vector3(0, b + 32, 6), .3f, NHCol.Yellow);
            for (int k = 0; k < 4; k++) { float a = k * 90f * Mathf.Deg2Rad; p.m.Lathe(NHMat.Solid, new Vector3(Mathf.Cos(a) * 10f, b + 14, 6 + Mathf.Sin(a) * 10f), Dome(5.2f, 4.4f), 14, NHCol.Lead); }
            for (int k = 0; k < 5; k++) { p.m.Lathe(NHMat.Solid, new Vector3(-12 + k * 6, b + 6, -13), Dome(2.8f, 2f), 10, NHCol.Lead); p.m.Cylinder(NHMat.Solid, new Vector3(-15 + k * 6, b, -15.6f), .4f, .36f, 5.4f, 8, NHCol.Cream); }
            Solid(p, NHMat.Solid, new Vector3(0, b + 5.7f, -12.8f), new Vector3(31, .7f, 7), NHCol.Stone, true); for (int k = -2; k <= 2; k++) for (int s = -1; s <= 1; s += 2) p.m.Box(NHMat.Lamp, new Vector3(s * 15.05f, b + 8, 6 + k * 5), new Vector3(.08f, 3.4f, 1.3f), NHCol.Amber);
            foreach (Vector2 q in new[] { new Vector2(-18, -10), new Vector2(18, -10) })
            {
                Vector3 m = new Vector3(q.x, b, q.y); p.m.Lathe(NHMat.Solid, m, new[] { new Vector2(2.3f, 0), new Vector2(2.2f, 8), new Vector2(1.5f, 10), new Vector2(1.4f, 28), new Vector2(2.3f, 29.4f), new Vector2(2.3f, 30.6f), new Vector2(1.3f, 30.7f), new Vector2(1.2f, 40) }, 12, NHCol.Stone); p.m.Lathe(NHMat.Lamp, m, new[] { new Vector2(2.36f, 29.5f), new Vector2(2.36f, 30) }, 12, NHCol.WarmWhite); p.m.Lathe(NHMat.Solid, m, new[] { new Vector2(1.6f, 40), new Vector2(.05f, 49) }, 12, NHCol.Lead); p.c.Box(p.m.M, m + Vector3.up * 20, new Vector3(3.4f, 40, 3.4f));
            }
            Vector3 w = p.m.M.MultiplyPoint3x4(new Vector3(0, 9, -22)); p.m.Reset(); Light(w, new Color(1f, .72f, .4f), 45, 12);
        }

        private static void Campus(Part p, NHMapData.Campus C)
        {
            Vector2 c = NHWorld.ToWorld(C.c); float hx = C.h.x * 1000 - 45, hz = C.h.y * 1000 - 40, g = NHWorld.HeightAt(c.x, c.y); NHCol nc = C.neon == 0 ? NHCol.Cyan : NHCol.Magenta; if (C.name == "STARTECH") nc = NHCol.Violet; Color lc = NHCity.ToColor(nc); int ad = C.name == "CEYBIOTECH" ? 0 : C.name == "ASEDEFENSE" ? 1 : C.name == "STARTECH" ? 2 : 3; NHRng r = new NHRng(ad * 7 + 3);
            p.m.Set(new Vector3(c.x, g, c.y), 0);
            p.m.TexBox(NHMat.Pave, new Vector3(0, -1.85f, 0), new Vector3(hx * 2, 4.2f, hz * 2), 4f); p.c.Box(p.m.M, new Vector3(0, -1.85f, 0), new Vector3(hx * 2, 4.2f, hz * 2)); Rim(p, new Vector3(0, .32f, 0), hx * 2, hz * 2, .3f, nc); float b = .25f;
            // Merkez kule: kademeli
            float hh = ad == 1 ? 150 : ad == 3 ? 118 : 178; Tower(p, NHMat.FacadeGlass, new Vector3(0, b, 0), new Vector3(96, 16, 72)); Tower(p, NHMat.FacadeGlass, new Vector3(0, b + 16, 0), new Vector3(60, hh * .55f, 42), .125f); Tower(p, NHMat.FacadeGlass, new Vector3(0, b + 16 + hh * .55f, 0), new Vector3(42, hh * .45f, 30), .25f);
            Rim(p, new Vector3(0, b + 16.3f, 0), 96, 72, .5f, nc); Rim(p, new Vector3(0, b + 16.3f + hh * .55f, 0), 60, 42, .6f, nc); Rim(p, new Vector3(0, b + 16.3f + hh, 0), 42, 30, .8f, nc);
            for (int sx = -1; sx <= 1; sx += 2) for (int sz = -1; sz <= 1; sz += 2) { p.m.Box(NHMat.Neon, new Vector3(sx * 30, b + 16 + hh * .275f, sz * 21), new Vector3(.7f, hh * .55f, .7f), nc); p.m.Box(NHMat.Neon, new Vector3(sx * 21, b + 16 + hh * .775f, sz * 15), new Vector3(.6f, hh * .45f, .6f), nc); }
            AdBoard(p, ad, new Vector3(0, b + 16 + hh * .4f, -21.8f), 44); AdBoard(p, ad, new Vector3(0, b + 16 + hh * .4f, 21.8f), 44, true); p.m.Box(NHMat.Solid, new Vector3(0, b + 26 + hh, 0), new Vector3(.8f, 20, .8f), NHCol.Grey); p.m.Box(NHMat.Neon, new Vector3(0, b + 37 + hh, 0), new Vector3(1.4f, 1.4f, 1.4f), NHCol.Red);
            // Boş alan dolgusu: otopark, ağaç, bank
            for (int sx = -1; sx <= 1; sx += 2) for (int sz = -1; sz <= 1; sz += 2) { for (int k = 0; k < 11; k++) { Vector3 q = new Vector3(sx * (66 + k * 4.2f), b, sz * 12f); if (q.x * sx > hx - 20 || !r.Chance(.72f)) continue; p.m.Set(new Vector3(c.x, g, c.y) + q, sz > 0 ? 180 : 0); p.cars.Add(new Parked { at = p.m.M, type = r.Int(0, 4), paint = NHModels.RandomPaint(ref r) }); p.c.Box(p.m.M, Vector3.up * .7f, new Vector3(1.8f, 1.4f, 4.2f)); } p.m.Set(new Vector3(c.x, g, c.y), 0); for (int k = 0; k < 14; k++) { Vector3 q = new Vector3(sx * r.Range(56, hx - 8), b, sz * (hz - r.Range(5, 11))); p.m.Lathe(NHMat.Solid, q, new[] { new Vector2(.22f, 0), new Vector2(.14f, 3) }, 5, NHCol.Trunk); p.m.Ellipsoid(NHMat.Solid, q + Vector3.up * 4.2f, new Vector3(1.7f, 1.6f, 1.7f), 7, 4, NHCol.Leaf2); if (k % 4 == 0) p.m.Box(NHMat.Solid, q + new Vector3(2.5f, .45f, 0), new Vector3(2, .1f, .6f), NHCol.Wood, true); } }
            // Yan binalar
            for (int sx = -1; sx <= 1; sx += 2) for (int k = 0; k < 4; k++)
            {
                float x = sx * Mathf.Lerp(95, hx - 45, (k / 2)), z = (k % 2 * 2 - 1) * hz * .52f; bool ind = ad == 3 || ad == 1 && k % 2 == 0; Vector3 s = ind ? new Vector3(72, r.Range(16, 26), 60) : new Vector3(6 * r.Int(7, 12), r.Range(26, 74), 6 * r.Int(6, 10)); Tower(p, ind ? NHMat.FacadeInd : r.Chance(.5f) ? NHMat.FacadeOffice : NHMat.FacadeGlass, new Vector3(x, b, z), s, k * .125f); Rim(p, new Vector3(x, b + s.y + .2f, z), s.x, s.z, .35f, nc);
                Light(new Vector3(c.x + x, g + 7, c.y + z - s.z * .5f - 6), lc, 30, 7);
            }
            if (ad == 0) for (int k = 0; k < 3; k++) { Vector3 q = new Vector3(-150 + k * 150, b, -hz + 34); p.m.Lathe(NHMat.Paint, q, new[] { new Vector2(13, 0), new Vector2(12, 5), new Vector2(8.6f, 9), new Vector2(.1f, 11.5f) }, 18, NHCol.Glass); p.m.Lathe(NHMat.Neon, q, new[] { new Vector2(13.1f, .1f), new Vector2(13.1f, .6f) }, 18, NHCol.Lime); }
            if (ad == 2) { Vector3 q = new Vector3(hx - 60, b, 0); p.m.Lathe(NHMat.Paint, q, new[] { new Vector2(5, 0), new Vector2(5, 34), new Vector2(4.2f, 42), new Vector2(2, 50), new Vector2(.05f, 55) }, 16, NHCol.White); p.m.Lathe(NHMat.Neon, q, new[] { new Vector2(5.1f, 30), new Vector2(5.1f, 32) }, 16, NHCol.Violet); p.c.Box(p.m.M, q + Vector3.up * 25, new Vector3(8, 50, 8)); }
            if (ad == 3) for (int k = 0; k < 90; k++) { NHCol[] cc = { NHCol.Red, NHCol.Teal, NHCol.Navy, NHCol.Orange, NHCol.LightGrey }; int st = r.Int(1, 4); Vector3 q = new Vector3(-130 + (k % 30) * 9f, b, -hz + 14 + (k / 30) * 9f); for (int y = 0; y < st; y++) p.m.Box(NHMat.Solid, q + Vector3.up * (1.3f + y * 2.6f), new Vector3(6.1f, 2.55f, 2.44f), cc[r.Int(0, 5)]); p.c.Box(p.m.M, q + Vector3.up * st * 1.3f, new Vector3(6.1f, st * 2.6f, 2.44f)); }
            p.m.Reset(); Light(new Vector3(c.x, g + 10, c.y - 46), lc, 60, 16); Light(new Vector3(c.x, g + 10, c.y + 46), lc, 60, 16); Holos.Add(new Vector4(c.x, g + 52 + hh, c.y, ad == 1 ? 13 : 16));
        }

        private static void Stadium(Part p)
        {
            NHWorld.Reserve R = NHWorld.GetReserve("STADYUM"); float g = NHWorld.HeightAt(R.c.x, R.c.y); p.m.Set(new Vector3(R.c.x, g, R.c.y), 0); const int S = 40; Vector3 E(int k, float a, float b, float y) { float t = k * Mathf.PI * 2f / S; return new Vector3(Mathf.Cos(t) * a, y, Mathf.Sin(t) * b); }
            p.m.Box(NHMat.Solid, new Vector3(0, .2f, 0), new Vector3(105, .3f, 68), NHCol.Green); for (int k = -2; k <= 2; k++) p.m.Box(NHMat.Solid, new Vector3(k * 26f, .37f, 0), new Vector3(.3f, .02f, 66), NHCol.White);
            for (int k = 0; k < S; k++)
            {
                if (k % 10 == 0) continue;   // girişler
                p.m.Quad(NHMat.Solid, E(k + 1, 72, 52, 1), E(k + 1, 104, 84, 24), E(k, 104, 84, 24), E(k, 72, 52, 1), k % 2 == 0 ? NHCol.Navy : NHCol.Yellow); p.c.Quad(E(k + 1, 72, 52, 1), E(k + 1, 104, 84, 24), E(k, 104, 84, 24), E(k, 72, 52, 1));
                p.m.Quad(NHMat.FacadeOffice, E(k, 106, 86, 0), E(k, 106, 86, 26), E(k + 1, 106, 86, 26), E(k + 1, 106, 86, 0), new Vector2(k * .5f, 0), new Vector2(k * .5f + .5f, 1)); p.c.Quad(E(k, 106, 86, 0), E(k, 106, 86, 26), E(k + 1, 106, 86, 26), E(k + 1, 106, 86, 0));
                p.m.Quad(NHMat.Solid, E(k, 107, 87, 28), E(k, 78, 58, 32), E(k + 1, 78, 58, 32), E(k + 1, 107, 87, 28), NHCol.White); p.m.Quad(NHMat.Solid, E(k + 1, 107, 87, 28), E(k + 1, 78, 58, 32), E(k, 78, 58, 32), E(k, 107, 87, 28), NHCol.Grey); p.m.Beam(NHMat.Neon, E(k, 107, 87, 28), E(k + 1, 107, 87, 28), .5f, NHCol.Cyan); p.m.Beam(NHMat.Lamp, E(k, 78, 58, 31.6f), E(k + 1, 78, 58, 31.6f), .6f, NHCol.ColdWhite);
            }
            p.m.Reset(); for (int k = 0; k < 4; k++) Light(new Vector3(R.c.x + (k % 2 * 2 - 1) * 34, g + 26, R.c.y + (k / 2 * 2 - 1) * 24), new Color(.85f, .92f, 1f), 62, 22);
        }

        private static void Station(Part p)
        {
            NHWorld.Reserve R = NHWorld.GetReserve("HAYDARPASA_GAR"); float g = NHWorld.HeightAt(R.c.x, R.c.y); p.m.Set(new Vector3(R.c.x, g, R.c.y), 0); Conc(p, new Vector3(0, -.8f, 0), new Vector3(165, 2.2f, 86)); Tower(p, NHMat.FacadeApt, new Vector3(0, .3f, 12), new Vector3(96, 22.4f, 30), .125f); for (int s = -1; s <= 1; s += 2) { Tower(p, NHMat.FacadeApt, new Vector3(s * 48, .3f, 4), new Vector3(18, 28.8f, 24), .25f); p.m.Lathe(NHMat.Solid, new Vector3(s * 48, 29, 4), new[] { new Vector2(12.5f, 0), new Vector2(7, 5), new Vector2(3, 13), new Vector2(.05f, 21) }, 4, NHCol.Lead); }
            p.m.Hull(NHMat.Solid, new[] { -4f, 12f, 28f }, new[] { 48.5f, 40f, 48.5f }, new[] { 49, 49, 49f }, new[] { 22.7f, 22.7f, 22.7f }, new[] { 22.9f, 31f, 22.9f }, NHCol.Lead); p.m.Lathe(NHMat.Lamp, new Vector3(0, 18, -3.4f), new[] { new Vector2(.01f, 0), new Vector2(.02f, .01f) }, 4, NHCol.WarmWhite); for (int k = 0; k < 4; k++) { p.m.Box(NHMat.Solid, new Vector3(0, .5f, -20 - k * 6), new Vector3(150, .15f, .2f), NHCol.Rust); p.m.Box(NHMat.Solid, new Vector3(0, .5f, -21.4f - k * 6), new Vector3(150, .15f, .2f), NHCol.Rust); }
            Rim(p, new Vector3(0, 23, 12), 97, 31, .4f, NHCol.Amber); p.m.Reset(); Light(new Vector3(R.c.x, g + 9, R.c.y - 12), new Color(1f, .7f, .4f), 55, 14);
            // Konteyner limanı vinçleri: batı kıyısında
            for (int k = 0; k < 4; k++)
            {
                float z = R.c.y - 30 - k * 85, x = R.c.x; while (x > -4900 && NHWorld.Sample(NHWorld.Coast, x, z) > 14f) x -= 6f; if (NHWorld.Sample(NHWorld.Coast, x + 20, z) < 14f) continue; p.m.Set(new Vector3(x + 12, NHWorld.HeightAt(x + 12, z), z), 0);
                for (int a = -1; a <= 1; a += 2) for (int b = -1; b <= 1; b += 2) p.m.Box(NHMat.Solid, new Vector3(a * 8, 17, b * 9), new Vector3(1.4f, 36, 1.4f), NHCol.Orange); p.m.Box(NHMat.Solid, new Vector3(-14, 35, 0), new Vector3(70, 2.4f, 4), NHCol.Orange, true); p.m.Beam(NHMat.Solid, new Vector3(4, 54, 0), new Vector3(-46, 36, 0), .5f, NHCol.Orange); p.m.Beam(NHMat.Solid, new Vector3(4, 54, 0), new Vector3(20, 36, 0), .5f, NHCol.Orange); p.m.Box(NHMat.Solid, new Vector3(4, 45, 0), new Vector3(1.4f, 18, 1.4f), NHCol.Orange); p.m.Box(NHMat.Neon, new Vector3(-14, 33.6f, 0), new Vector3(68, .3f, .3f), NHCol.Amber); p.m.Box(NHMat.Neon, new Vector3(4, 54.6f, 0), new Vector3(1, 1, 1), NHCol.Red); p.m.Reset();
            }
        }

        private static void Lab(Part p)
        {
            NHWorld.Reserve R = NHWorld.GetReserve("POLONEZ_LAB"); float g = NHWorld.HeightAt(R.c.x, R.c.y); p.m.Set(new Vector3(R.c.x, g, R.c.y), 0); Conc(p, new Vector3(0, -.8f, 0), new Vector3(190, 2, 150)); Tower(p, NHMat.FacadeInd, new Vector3(-40, .2f, 20), new Vector3(72, 16, 48)); Tower(p, NHMat.FacadeOffice, new Vector3(40, .2f, 34), new Vector3(48, 25.6f, 30), .125f);
            p.m.Lathe(NHMat.Paint, new Vector3(42, .2f, -26), new[] { new Vector2(26, 0), new Vector2(25, 8), new Vector2(20, 17), new Vector2(11, 23), new Vector2(.1f, 25.5f) }, 26, NHCol.Glass); p.c.Box(p.m.M, new Vector3(42, 8, -26), new Vector3(38, 18, 38)); foreach (float y in new[] { .6f, 8.2f, 17.2f }) p.m.Lathe(NHMat.Neon, new Vector3(42, y, -26), new[] { new Vector2(y < 1 ? 26.1f : y < 10 ? 25.1f : 20.1f, 0), new Vector2(y < 1 ? 26.1f : y < 10 ? 25f : 20f, .4f) }, 26, NHCol.Lime);
            p.m.Reset(); Light(new Vector3(R.c.x + 42, g + 6, R.c.y - 58), new Color(.6f, 1f, .3f), 45, 12);
        }

        private static void Square(Part p)
        {
            NHWorld.Reserve R = NHWorld.GetReserve("MEYDAN_KADIKOY"); float g = NHWorld.HeightAt(R.c.x, R.c.y); p.m.Set(new Vector3(R.c.x, g, R.c.y), 0); p.m.TexBox(NHMat.Pave, new Vector3(0, -1.8f, 0), new Vector3(170, 4, 140), 4); p.c.Box(p.m.M, new Vector3(0, -1.8f, 0), new Vector3(170, 4, 140));
            p.m.Lathe(NHMat.Concrete, new Vector3(0, .2f, 0), new[] { new Vector2(16, 0), new Vector2(16, .9f), new Vector2(14.8f, .9f), new Vector2(14.6f, .4f), new Vector2(.1f, .4f) }, 28, NHCol.Stone); p.m.Lathe(NHMat.Neon, new Vector3(0, .2f, 0), new[] { new Vector2(16.1f, .5f), new Vector2(16.1f, .8f) }, 28, NHCol.Cyan); p.m.Cylinder(NHMat.Paint, new Vector3(0, .4f, 0), 3, 1.6f, 4, 12, NHCol.Lead);
            for (int k = 0; k < 4; k++) { float x = (k % 2 * 2 - 1) * 70f, z = (k / 2 * 2 - 1) * 55f; p.m.Box(NHMat.Solid, new Vector3(x, 9, z), new Vector3(1, 18, 1), NHCol.DarkGrey); AdBoard(p, 4 + k, new Vector3(x, 20, z), 18, k >= 2); p.c.Box(p.m.M, new Vector3(x, 9, z), new Vector3(1, 18, 1)); }
            Bull(p, new Vector3(0, .2f, -42f)); for (int k = 0; k < 10; k++) { float a = k * .63f; Extra.Add(new Kid { a = new NHVenueBuild.Actor { p = new Vector3(R.c.x + Mathf.Cos(a) * 6.5f, g + .2f, R.c.y - 42 + Mathf.Sin(a) * 6.5f), yaw = -a * Mathf.Rad2Deg - 90, pose = 0, variant = k % 16 + 1, scale = 1 } }); }
            NHRng r = new NHRng(9); for (int k = 0; k < 14; k++) { float a = k * Mathf.PI / 7f; Vector3 q = new Vector3(Mathf.Cos(a) * 34, .2f, Mathf.Sin(a) * 32); p.m.Box(NHMat.Solid, q + Vector3.up * .4f, new Vector3(2.2f, .14f, .6f), NHCol.Wood, true); p.m.Box(NHMat.Solid, q + Vector3.up * .15f, new Vector3(1.8f, .4f, .3f), NHCol.DarkGrey); }
            p.m.Reset(); Holos.Add(new Vector4(R.c.x, g + 22, R.c.y, 9)); for (int k = 0; k < 4; k++) Light(new Vector3(R.c.x + (k % 2 * 2 - 1) * 45, g + 9, R.c.y + (k / 2 * 2 - 1) * 35), k % 2 == 0 ? new Color(1f, .15f, .65f) : new Color(.1f, .8f, 1f), 42, 12);
        }

        /// <summary>Kadıköy boğa heykeli (Isidore Bonheur'ün 1864 tarihli kamu malı eserinden esinle, sade form).</summary>
        private static void Bull(Part p, Vector3 o)
        {
            Matrix4x4 k = p.m.M; p.m.Set(k * Matrix4x4.TRS(o, Quaternion.Euler(0, 90, 0), Vector3.one)); p.m.TexBox(NHMat.Concrete, new Vector3(0, .7f, 0), new Vector3(2.6f, 1.4f, 5), 3); p.c.Box(p.m.M, new Vector3(0, 1.8f, 0), new Vector3(2.4f, 3.6f, 4.8f)); p.m.Box(NHMat.Neon, new Vector3(0, .08f, 0), new Vector3(2.7f, .08f, 5.1f), NHCol.Amber); NHCol c = NHCol.P0; NHMat m = NHMat.Paint; void El(float x, float y, float z, float a, float b, float d) => p.m.Ellipsoid(m, new Vector3(x, 1.4f + y, z), new Vector3(a, b, d), 12, 8, c);
            El(0, 1.45f, -.2f, .52f, .58f, 1.25f); El(0, 1.62f, .75f, .56f, .68f, .72f); El(0, 1.5f, -1.15f, .47f, .52f, .5f); El(0, 1.45f, 1.45f, .34f, .42f, .55f); El(0, 1.1f, 1.95f, .25f, .29f, .42f); El(0, .92f, 2.25f, .17f, .16f, .2f); foreach (int s in new[] { -1, 1 }) { p.m.Beam(m, new Vector3(s * .18f, 2.75f, 1.8f), new Vector3(s * .55f, 2.85f, 1.9f), .13f, c); p.m.Beam(m, new Vector3(s * .55f, 2.85f, 1.9f), new Vector3(s * .62f, 3.15f, 2.15f), .08f, NHCol.Cream); El(s * .3f, 1.3f, 1.7f, .16f, .07f, .08f); void Leg(float z, float bend) { p.m.Beam(m, new Vector3(s * .3f, 2.55f, z), new Vector3(s * .32f, 1.95f, z + bend), .34f, c); p.m.Beam(m, new Vector3(s * .32f, 1.98f, z + bend), new Vector3(s * .32f, 1.42f, z + bend * .4f), .2f, c); p.m.Box(m, new Vector3(s * .32f, 1.46f, z + bend * .4f + .05f), new Vector3(.24f, .14f, .32f), c); } Leg(.85f, .12f * s); Leg(-1.15f, -.16f); } p.m.Beam(m, new Vector3(0, 3.1f, -1.6f), new Vector3(.1f, 2.2f, -1.85f), .08f, c); p.m.Beam(m, new Vector3(.1f, 2.2f, -1.85f), new Vector3(.1f, 1.9f, -1.8f), .16f, c); p.m.Set(k);
        }

        /// <summary>Optimum ile Hilton arasında D100 üst geçidi.</summary>
        private static void Overpass(Part p)
        {
            Vector2 a = NHWorld.ToWorld(new Vector2(7.404f, 5.655f)), b = NHWorld.ToWorld(new Vector2(7.548f, 5.655f)); float top = 0; for (int i = 0; i <= 20; i++) { Vector2 q = Vector2.Lerp(a, b, i / 20f); top = Mathf.Max(top, NHWorld.HeightAt(q.x, q.y)); } top += 6.8f; float L = b.x - a.x, cx = (a.x + b.x) * .5f; p.m.Reset(); Conc(p, new Vector3(cx, top - .2f, a.y), new Vector3(L + 4, .4f, 4)); foreach (int s in new[] { -1, 1 }) { p.m.Box(NHMat.Paint, new Vector3(cx, top + .6f, a.y + s * 1.95f), new Vector3(s > 0 ? L - 4 : L + 4, 1.2f, .08f), NHCol.Glass, true); p.c.Box(Matrix4x4.identity, new Vector3(cx, top + .8f, a.y + s * 1.95f), new Vector3(s > 0 ? L - 4 : L + 4, 1.6f, .1f)); p.m.Box(NHMat.Neon, new Vector3(cx, top + 1.24f, a.y + s * 1.95f), new Vector3(L, .07f, .07f), s < 0 ? NHCol.Magenta : NHCol.Cyan, true); p.m.Box(NHMat.Neon, new Vector3(cx, top - .2f, a.y + s * 2.03f), new Vector3(L + 4, .16f, .05f), NHCol.Amber, true); } p.m.Box(NHMat.Solid, new Vector3(cx, top + 3, a.y), new Vector3(L + 4, .12f, 4.4f), NHCol.DarkGrey, true); for (float x = a.x; x <= b.x + .1f; x += L / 8f) { foreach (int s in new[] { -1, 1 }) p.m.Box(NHMat.Solid, new Vector3(x, top + 1.5f, a.y + s * 2), new Vector3(.12f, 3, .12f), NHCol.Grey); p.m.Box(NHMat.Lamp, new Vector3(x, top + 2.9f, a.y), new Vector3(1.4f, .06f, .2f), NHCol.ColdWhite, true); }
            for (int e = 0; e < 2; e++) { Vector2 q = e == 0 ? a : b; float gy = NHWorld.HeightAt(q.x, q.y + 17) + .1f, h = top - gy; Conc(p, new Vector3(q.x, (top + gy) * .5f - 1, q.y - 1.2f), new Vector3(1.2f, h, 1.2f)); const int N = 22; Vector3 T = new Vector3(q.x, top, q.y + 1.9f), D = new Vector3(q.x, gy, q.y + 17); for (int k = 0; k < N; k++) { Vector3 w = Vector3.Lerp(D, T, (k + .5f) / N); p.m.Box(NHMat.Solid, w - Vector3.up * .15f, new Vector3(3.6f, .3f, 15.1f / N + .02f), k % 2 == 0 ? NHCol.Grey : NHCol.LightGrey, true); } foreach (int s in new[] { -1, 1 }) p.m.Beam(NHMat.Neon, T + new Vector3(s * 1.8f, 1, 0), D + new Vector3(s * 1.8f, 1, 0), .08f, NHCol.Cyan); Vector3 r = new Vector3(1.8f, 0, 0); p.c.Quad(D + r, T + r, T - r, D - r); p.c.Quad(D - r, T - r, T + r, D + r); Light(new Vector3(q.x, top + 2.4f, q.y), new Color(.6f, .85f, 1f), 18, 5); }
        }

        // Kadıköy balıkçı iskelesi ve Ceyhun'un teknesi: NHSocial etkileşim noktalarını buradan alır.
        public static Vector3 FishSpot, FishFood, FishTea, BoatSpot; public static readonly List<Vector3> FishRods = new List<Vector3>();
        private static void Home()
        {
            Vector2 mc = NHWorld.ToWorld(NHMapData.LM_KALAMIS_MARINA); BoatSpot = NHWorld.Ground(mc.x, mc.y, .5f); float b = 1e9f; foreach (Moor m in Moorings) { float d = (new Vector2(m.p.x, m.p.z) - mc).sqrMagnitude; if (d < b) { b = d; Vector3 f = Quaternion.Euler(0, m.yaw, 0) * Vector3.forward; float L = m.type == 1 ? 13.5f : m.type == 2 ? 9f : 7f; BoatSpot = new Vector3(m.p.x, 1.1f, m.p.z) + f * L; } }
        }
        public static readonly List<Vector3> Shores = new List<Vector3>();
        /// <summary>Verilen noktadan güneye inip kıyıya en yakın kuru yeri bulur.</summary>
        private static Vector3 Shore(Vector2 w) { for (int k = 0; k < 160 && NHWorld.Sample(NHWorld.Coast, w.x, w.y) < 12f; k++) w.y += 4; for (int k = 0; k < 160 && NHWorld.Sample(NHWorld.Coast, w.x, w.y) > 12f; k++) w.y -= 4; return NHWorld.Ground(w.x, w.y, .1f); }
        /// <summary>Caddebostan–Suadiye sahili: denize bakan banklar, fenerler, saksılar, bayrak.</summary>
        private static void Promenade(Part p)
        {
            Shores.Clear(); foreach (Vector2 km in new[] { new Vector2(5.12f, 3.32f), new Vector2(4.9f, 3.32f), new Vector2(5.6f, 3.3f), new Vector2(6.1f, 3.2f) })
            {
                Vector2 w = NHWorld.ToWorld(km); Vector3 c = Shore(w); Shores.Add(c);
                for (int k = -3; k <= 3; k++)
                {
                    Vector3 b = Shore(new Vector2(c.x + k * 11 + 3, w.y)); if (Mathf.Abs(b.z - c.z) > 70) continue; float e = 6, gx = NHWorld.Sample(NHWorld.Coast, b.x + e, b.z) - NHWorld.Sample(NHWorld.Coast, b.x - e, b.z), gz = NHWorld.Sample(NHWorld.Coast, b.x, b.z + e) - NHWorld.Sample(NHWorld.Coast, b.x, b.z - e); p.m.Set(b, Mathf.Atan2(-gx, -gz) * Mathf.Rad2Deg); Matrix4x4 M = p.m.M;
                    p.m.Box(NHMat.Solid, new Vector3(0, .46f, 0), new Vector3(1.9f, .07f, .5f), NHCol.Wood, true); p.m.Box(NHMat.Solid, new Vector3(0, .82f, -.27f), new Vector3(1.9f, .42f, .06f), NHCol.Wood, true); foreach (int s in new[] { -1, 1 }) p.m.Box(NHMat.Solid, new Vector3(s * .8f, .22f, 0), new Vector3(.08f, .46f, .5f), NHCol.DarkGrey);
                    p.m.Box(NHMat.Solid, new Vector3(4.2f, .35f, -.4f), new Vector3(1.4f, .7f, .7f), NHCol.Stone); p.m.Ellipsoid(NHMat.Solid, new Vector3(4.2f, .98f, -.4f), new Vector3(.7f, .45f, .4f), 8, 5, NHCol.Leaf1);
                    if (k % 2 == 0) { p.m.Cylinder(NHMat.Solid, new Vector3(2.4f, -.3f, -.9f), .08f, .05f, 4.1f, 8, NHCol.DarkGrey); p.m.Ellipsoid(NHMat.Lamp, new Vector3(2.4f, 4f, -.9f), Vector3.one * .24f, 10, 7, NHCol.WarmWhite); Light(M.MultiplyPoint3x4(new Vector3(2.4f, 3.7f, -.5f)), new Color(1f, .82f, .56f), 17, 4f); }
                    if (k == 1) { p.m.Cylinder(NHMat.Solid, new Vector3(-3.6f, -.3f, -2f), .09f, .05f, 9.3f, 8, NHCol.LightGrey); Flag(p.m, new Vector3(-3.55f, 7f, -2f), 1.8f); }
                }
            }
            p.m.Reset();
        }
        /// <summary>Türk bayrağı, 2893 sayılı kanundaki oranlarla. a: direğe bağlı alt köşe, g: bayrağın eni.</summary>
        public static void Flag(NHMeshBuilder m, Vector3 a, float g)
        {
            m.Box(NHMat.Solid, a + new Vector3(.75f * g, .5f * g, 0), new Vector3(1.5f * g, g, .012f), NHCol.Red, true); const int N = 22; Vector2 At(float cx, float r, float t) => new Vector2(cx + Mathf.Cos(t) * r, .5f + Mathf.Sin(t) * r);
            foreach (int s in new[] { -1, 1 })
            {
                Vector3 V(Vector2 q) => a + new Vector3(q.x * g, q.y * g, s * (.006f + .004f * g)); void T(Vector2 x, Vector2 y, Vector2 z, Vector2 w) { if (s < 0) m.Quad(NHMat.Solid, V(x), V(y), V(z), V(w), NHCol.White); else m.Quad(NHMat.Solid, V(w), V(z), V(y), V(x), NHCol.White); }
                // hilal: dış çember (çap 0,5g) ile iç çember (çap 0,4g, merkezi 0,0625g ileride) arasında kalan alan
                const float D = .0625f, R = .25f, r = .2f; float X = (R * R - r * r + D * D) / (2 * D), t0 = Mathf.Acos(Mathf.Clamp(X / R, -1, 1)), i0 = Mathf.Acos(Mathf.Clamp((X - D) / r, -1, 1));
                for (int k = 0; k < N; k++) { float u = k / (float)N, v = (k + 1f) / N; Vector2 o0 = At(.5f, R, Mathf.Lerp(t0, 2 * Mathf.PI - t0, u)), o1 = At(.5f, R, Mathf.Lerp(t0, 2 * Mathf.PI - t0, v)), n0 = At(.5f + D, r, Mathf.Lerp(i0, 2 * Mathf.PI - i0, u)), n1 = At(.5f + D, r, Mathf.Lerp(i0, 2 * Mathf.PI - i0, v)); T(o1, o0, n0, n1); }
                // yıldız: çevrel çember çapı 0,25g, bir ucu hilale bakar
                const float S = .82083f; for (int k = 0; k < 5; k++) { float t = Mathf.PI + k * Mathf.PI * .4f; Vector2 c = new Vector2(S, .5f), tip = At(S, .125f, t), l = At(S, .125f * .381966f, t - Mathf.PI * .2f), q = At(S, .125f * .381966f, t + Mathf.PI * .2f); T(c, q, tip, l); }
            }
        }
        /// <summary>Kadıköy sahilinde ahşap balıkçı iskelesi: oltacılar, tabureler, balık ekmek tezgâhı, çay ocağı, sandallar.</summary>
        private static void FishPier(Part p)
        {
            FishRods.Clear(); const float Yw = 262f; Vector2 dir = new Vector2(Mathf.Sin(Yw * Mathf.Deg2Rad), Mathf.Cos(Yw * Mathf.Deg2Rad)), q = NHWorld.ToWorld(new Vector2(2.08f, 4.94f));
            for (int k = 0; k < 80 && NHWorld.Sample(NHWorld.Coast, q.x, q.y) < 6f; k++) q -= dir * 4f; for (int k = 0; k < 200 && NHWorld.Sample(NHWorld.Coast, q.x, q.y) > 6f; k++) q += dir * 2f;
            p.m.Set(new Vector3(q.x, 0, q.y), Yw); Matrix4x4 M = p.m.M; Vector3 V(float x, float y, float z) => new Vector3(x, y, z); Vector3 Wd(float x, float y, float z) => M.MultiplyPoint3x4(new Vector3(x, y, z)); float g = Mathf.Clamp(NHWorld.HeightAt(q.x, q.y) + .1f, 1.1f, 2.4f); NHRng r = new NHRng(414);
            Decks.Add(new Vector4(q.x, q.y, q.x + dir.x * 52, q.y + dir.y * 52)); Solid(p, NHMat.Solid, V(0, g - .15f, 21), V(6, .3f, 62), NHCol.Wood, true); Solid(p, NHMat.Solid, V(0, g - .15f, 47), V(18, .3f, 10), NHCol.Wood, true); for (int k = 0; k < 62; k += 2) p.m.Box(NHMat.Solid, V(0, g + .005f, -9 + k), V(6, .012f, .07f), NHCol.WoodDark);
            for (int k = 0; k < 11; k++) foreach (int s in new[] { -1, 1 }) p.m.Cylinder(NHMat.Solid, V(s * 2.7f, -8, k * 5), .2f, .17f, g + 8.7f, 7, NHCol.WoodDark); foreach (int s in new[] { -1, 1 }) for (int k = 0; k < 7; k++) { p.m.Box(NHMat.Solid, V(s * 2.85f, g + .95f, 3 + k * 6.2f), V(.05f, .05f, 5.6f), NHCol.WoodDark); }
            // Sıcak ampul dizisi
            for (int k = 0; k < 6; k++) { float z = 2 + k * 9; p.m.Box(NHMat.Solid, V(2.85f, g + 1.9f, z), V(.1f, 3.8f, .1f), NHCol.WoodDark); if (k < 5) for (int e = 0; e < 9; e++) { float t = e / 8f; p.m.Ellipsoid(NHMat.Lamp, V(2.85f, g + 3.7f - Mathf.Sin(t * Mathf.PI) * .7f, z + t * 9), Vector3.one * .07f, 6, 4, NHCol.WarmWhite); } if (k % 2 == 0) Light(Wd(1.5f, g + 3.2f, z), new Color(1f, .74f, .42f), 15, 3.4f); }
            // Oltacılar
            void Man(float x, float z, float yaw, int pose, int v) => Extra.Add(new Kid { a = new NHVenueBuild.Actor { p = Wd(x, g, z), yaw = Yw + yaw, pose = pose, variant = v, scale = 1 } });
            for (int k = 0; k < 9; k++)
            {
                int s = k % 2 == 0 ? -1 : 1; float z = 9 + k * 3.6f, x = s * 2.35f; p.m.Beam(NHMat.Solid, V(x + s * .1f, g + .75f, z + .3f), V(s * 5.6f, g + 2.9f, z + .5f), .035f, NHCol.Black); p.m.Beam(NHMat.Solid, V(s * 5.6f, g + 2.9f, z + .5f), V(s * 6.4f, 0, z + .5f), .008f, NHCol.LightGrey); p.m.Cylinder(NHMat.Solid, V(x - s * .7f, g, z + .6f), .15f, .19f, .32f, 9, k % 3 == 0 ? NHCol.Blue : k % 3 == 1 ? NHCol.Red : NHCol.White);
                if (k % 3 != 2) Man(x - s * .15f, z, s * 90, k % 4 == 1 ? 1 : 4, r.Int(1, 17)); else FishRods.Add(Wd(x - s * .4f, g, z)); if (k % 4 == 1) p.m.Box(NHMat.Solid, V(x - s * .15f, g + .22f, z), V(.4f, .44f, .4f), NHCol.Orange);
            }
            FishRods.Add(Wd(-5, g, 50.5f)); FishRods.Add(Wd(5, g, 50.5f)); foreach (int s in new[] { -1, 1 }) p.m.Beam(NHMat.Solid, V(s * 5, g + .6f, 51.3f), V(s * 5, g + 2.8f, 54.5f), .035f, NHCol.Black);
            // Balık ekmek tezgâhı + tabela
            Solid(p, NHMat.Solid, V(-6.2f, g + .5f, 46), V(1.2f, 1, 3.4f), NHCol.Red); p.m.Box(NHMat.Solid, V(-6.2f, g + 1.02f, 46), V(1.35f, .05f, 3.6f), NHCol.White, true); for (int k = 0; k < 7; k++) p.m.Ellipsoid(NHMat.Solid, V(-6.1f, g + 1.09f, 44.7f + k * .42f), V(.24f, .035f, .07f), 7, 4, NHCol.LightGrey); for (int k = 0; k < 6; k++) p.m.Box(NHMat.Solid, V(-6.2f, g + 2.55f, 44.3f + k * .68f), V(2.6f, .08f, .68f), k % 2 == 0 ? NHCol.Red : NHCol.White, true); foreach (int a in new[] { -1, 1 }) p.m.Box(NHMat.Solid, V(-7.2f, g + 1.25f, 46 + a * 1.8f), V(.07f, 2.5f, .07f), NHCol.Grey); Man(-7.3f, 46, 90, 4, 6); FishFood = Wd(-4.7f, g, 46); Light(Wd(-5.5f, g + 2.2f, 46), new Color(1f, .8f, .5f), 11, 4);
            NHMeshBuilder.SignUV(13, out Vector2 ua, out Vector2 ub); p.m.Box(NHMat.Solid, V(0, g + 4.4f, 1), V(4.4f, 2.3f, .16f), NHCol.Black, true); p.m.Quad(NHMat.Sign, V(-2.1f, g + 3.35f, .9f), V(-2.1f, g + 5.45f, .9f), V(2.1f, g + 5.45f, .9f), V(2.1f, g + 3.35f, .9f), ua, ub); foreach (int s in new[] { -1, 1 }) Solid(p, NHMat.Solid, V(s * 2.6f, g + 2.4f, 1), V(.2f, 4.8f, .2f), NHCol.WoodDark);
            // Çay ocağı, tabureler, sohbet edenler
            for (int k = 0; k < 3; k++) { float z = 43.6f + k * 2.4f; p.m.Cylinder(NHMat.Solid, V(6, g, z), .05f, .05f, .5f, 6, NHCol.Grey); p.m.Cylinder(NHMat.Solid, V(6, g + .5f, z), .42f, .42f, .04f, 14, NHCol.Chrome); foreach (int s in new[] { -1, 1 }) { p.m.Box(NHMat.Solid, V(6 + s * .85f, g + .4f, z), V(.36f, .05f, .36f), NHCol.WoodDark, true); p.m.Box(NHMat.Solid, V(6 + s * .85f, g + .2f, z), V(.26f, .4f, .26f), NHCol.Wood); p.m.Cylinder(NHMat.Solid, V(6 + s * .16f, g + .54f, z), .03f, .035f, .09f, 7, NHCol.Rust); if (k < 2) Man(6 + s * .85f, z, s * -90, 1, r.Int(1, 17)); } } FishTea = Wd(5.15f, g, 48.4f); Light(Wd(6, g + 2.4f, 46), new Color(1f, .7f, .4f), 11, 3);
            p.m.Cylinder(NHMat.Solid, V(8.4f, g, 51.4f), .07f, .04f, 6.4f, 8, NHCol.LightGrey); Flag(p.m, V(8.45f, g + 4.8f, 51.4f), 1.5f);
            // Bağlı sandallar ve ağ
            for (int k = 0; k < 4; k++) { int s = k % 2 == 0 ? -1 : 1; p.m.Set(M * Matrix4x4.TRS(V(s * 5.6f, 0, 12 + k * 8), Quaternion.Euler(0, s * 6, 0), Vector3.one)); p.m.Hull(NHMat.Solid, new[] { -2.4f, -1.4f, .6f, 2.6f }, new[] { .62f, .85f, .8f, .06f }, new[] { .4f, .6f, .5f, .03f }, new[] { -.3f, -.35f, -.32f, -.05f }, new[] { .42f, .38f, .42f, .72f }, k % 2 == 0 ? NHCol.Blue : NHCol.White); p.m.Box(NHMat.Solid, V(0, .4f, -.6f), V(1.5f, .06f, .3f), NHCol.Wood, true); p.m.Box(NHMat.Solid, V(0, .4f, .7f), V(1.4f, .06f, .3f), NHCol.Wood, true); }
            p.m.Set(M); for (int k = 0; k < 7; k++) p.m.Ellipsoid(NHMat.Solid, V(-7.8f + r.Range(-.5f, .5f), g + .15f, 49.5f + r.Range(-.8f, .8f)), V(.5f, .22f, .45f), 8, 4, k % 3 == 0 ? NHCol.Orange : NHCol.Teal); FishSpot = Wd(0, g + .05f, 40); p.m.Reset();
        }

        /// <summary>Kıyıyı bulup denize uzanan feribot iskelesi.</summary>
        private static void Pier(Part p, NHMapData.PierDef d)
        {
            Vector2 s = NHWorld.ToWorld(d.p), dir = new Vector2(Mathf.Sin(d.yaw * Mathf.Deg2Rad), Mathf.Cos(d.yaw * Mathf.Deg2Rad)); Vector2 q = s; for (int k = 0; k < 60 && NHWorld.Sample(NHWorld.Coast, q.x, q.y) < 9f; k++) q -= dir * 5f; for (int k = 0; k < 60 && NHWorld.Sample(NHWorld.Coast, q.x, q.y) > 9f; k++) q += dir * 5f;
            p.m.Set(new Vector3(q.x, 0, q.y), d.yaw); Decks.Add(new Vector4(q.x, q.y, q.x + dir.x * 64f, q.y + dir.y * 64f)); Solid(p, NHMat.Solid, new Vector3(0, 1.75f, 28), new Vector3(12, .6f, 74), NHCol.Wood, true); for (int k = 0; k < 6; k++) for (int x = -1; x <= 1; x += 2) p.m.Cylinder(NHMat.Solid, new Vector3(x * 5, -9, k * 12), .5f, .5f, 11, 8, NHCol.WoodDark);
            Solid(p, NHMat.Solid, new Vector3(0, 4, 4), new Vector3(10, 4, 14), NHCol.Cream); p.m.Lathe(NHMat.Solid, new Vector3(0, 6, 4), new[] { new Vector2(9.6f, 0), new Vector2(.1f, 3.4f) }, 4, NHCol.Rust); p.m.Box(NHMat.Lamp, new Vector3(0, 4.2f, 11.05f), new Vector3(8, 1.8f, .1f), NHCol.WarmWhite); for (int x = -1; x <= 1; x += 2) p.m.Box(NHMat.Neon, new Vector3(x * 6.05f, 1.8f, 28), new Vector3(.1f, .16f, 74), NHCol.Cyan);
            Light(p.m.M.MultiplyPoint3x4(new Vector3(0, 5, 18)), new Color(1f, .75f, .5f), 26, 6); Light(p.m.M.MultiplyPoint3x4(new Vector3(0, 5, 52)), new Color(.2f, .85f, 1f), 24, 5); p.m.Reset();
        }

        /// <summary>Harita sınırının dışındaki arazi: dünya boşlukta bitmesin.</summary>
        private static void Horizon(Part p)
        {
            NHMeshBuilder.Sub s = p.m.Get(NHMat.TerrainFar); const int Seg = 100; float[] ex = { 0, 260, 700, 1500, 2600 }; Vector3[] dirs = { Vector3.back, Vector3.right, Vector3.forward, Vector3.left };
            for (int e = 0; e < 4; e++)
            {
                Vector3 o = dirs[e], a = Vector3.Cross(Vector3.up, o); int st = s.v.Count;
                for (int k = 0; k <= Seg; k++) for (int q = 0; q < ex.Length; q++)
                {
                    float t = k / (float)Seg * 2f - 1f; Vector3 b = o * NHWorld.Half + a * (t * NHWorld.Half); float h = NHWorld.HeightAt(b.x, b.z); Vector3 w = b + o * ex[q] + a * (t * ex[q]);
                    float n = NHNoise.Perlin(w.x * .0011f + 70, w.z * .0011f + 70); float y = h < 0 ? Mathf.Lerp(h, -20, q / 2f) : q == 0 ? h : q == ex.Length - 1 ? -20 : h * (1 + .3f * q * (n - .3f)) + q * 26f * n; p.m.Vert(s, new Vector3(w.x, y, w.z), Vector3.up, new Vector2(Mathf.Clamp(b.x / NHWorld.Size + .5f, .002f, .998f), Mathf.Clamp(b.z / NHWorld.Size + .5f, .002f, .998f)), Vector3.right, new Color32(255, 255, 255, 255));
                }
                for (int k = 0; k < Seg; k++) for (int q = 0; q < ex.Length - 1; q++) { int i = st + k * ex.Length + q, j = i + ex.Length; s.i.Add(i); s.i.Add(i + 1); s.i.Add(j + 1); s.i.Add(i); s.i.Add(j + 1); s.i.Add(j); }
            }
        }
    }
}
