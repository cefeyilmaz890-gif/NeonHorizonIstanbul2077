using System.Collections.Generic;
using UnityEngine;

namespace NeonHorizon
{
    /// <summary>Bir 250x250 m chunk'ın tüm geometrisi. Build() arka plan thread'inde çalışır.</summary>
    public class NHChunkData
    {
        public struct L { public Vector3 p; public Color c; public float r, i; }
        public int cx, cz;
        public readonly NHMeshBuilder main = new NHMeshBuilder(), props = new NHMeshBuilder(), far = new NHMeshBuilder();
        public readonly NHCollision col = new NHCollision();
        public readonly List<L> lights = new List<L>(); public readonly List<Vector3> kiosks = new List<Vector3>();
        public bool hasLand;

        private float X0 => cx * NHWorld.ChunkSize - NHWorld.Half;
        private float Z0 => cz * NHWorld.ChunkSize - NHWorld.Half;

        // ------------------------------------------------------------ UZAK LOD
        public static NHChunkData BuildFar(int cx, int cz)
        {
            NHChunkData d = new NHChunkData { cx = cx, cz = cz };
            d.Terrain(d.far, NHMat.TerrainFar, 5, false);
            if (!d.hasLand) return d;
            for (int j = cz * 2; j < cz * 2 + 2; j++) for (int i = cx * 2; i < cx * 2 + 2; i++)
                foreach (NHCity.Building b in NHCity.ForBlock(i, j)) NHCity.BuildFar(d.far, b);
            NHRng r = NHRng.At(cx, cz, 91);
            for (int k = 0; k < 110; k++)   // uzak orman silüeti
            {
                float x = d.X0 + r.Value * 250f, z = d.Z0 + r.Value * 250f, h = r.Range(7, 13); if (!TreeOk(x, z)) continue;
                d.far.Lathe(NHMat.Solid, NHWorld.Ground(x, z, -1f), new[] { new Vector2(h * .5f, 0), new Vector2(h * .42f, h * .55f), new Vector2(.01f, h) }, 5, (NHCol)((int)NHCol.Leaf1 + r.Int(0, 3)));
            }
            return d;
        }

        private static bool TreeOk(float x, float z)
        {
            float c = NHWorld.Sample(NHWorld.Coast, x, z); if (c < 35f) return false;
            return NHWorld.Sample(NHWorld.Density, x, z) < .16f && NHWorld.Sample(NHWorld.MajorDist, x, z) > 9f && !NHWorld.InReserve(x, z, 12f);
        }

        // ------------------------------------------------------------ YAKIN LOD
        public static NHChunkData BuildNear(int cx, int cz)
        {
            NHChunkData d = new NHChunkData { cx = cx, cz = cz };
            d.Terrain(d.main, NHMat.Terrain, 1, true);
            if (!d.hasLand) return d;
            for (int j = cz * 2; j < cz * 2 + 2; j++) for (int i = cx * 2; i < cx * 2 + 2; i++) d.BlockAndStreets(i, j);
            d.Majors(); d.Forest(); d.CoastProps();
            return d;
        }

        private void Terrain(NHMeshBuilder m, NHMat mat, int skip, bool collide)
        {
            int q = 25 / skip, n = q + 1; int gx = cx * 25, gz = cz * 25; float maxH = -99f;
            for (int z = 0; z <= 25; z++) for (int x = 0; x <= 25; x++) maxH = Mathf.Max(maxH, NHWorld.H[(gz + z) * NHWorld.N + gx + x]);
            hasLand = maxH > -1f; if (maxH < -8f) return;
            NHMeshBuilder.Sub s = m.Get(mat); int st = s.v.Count, cs = col.v.Count;
            Vector3 P(int x, int z) { int ix = gx + x * skip, iz = gz + z * skip; return new Vector3(ix * NHWorld.Step - NHWorld.Half, NHWorld.H[iz * NHWorld.N + ix], iz * NHWorld.Step - NHWorld.Half); }
            float HH(int ix, int iz) => NHWorld.H[Mathf.Clamp(iz, 0, NHWorld.N - 1) * NHWorld.N + Mathf.Clamp(ix, 0, NHWorld.N - 1)];
            void V(Vector3 p, int x, int z, float drop)
            {
                int ix = gx + x * skip, iz = gz + z * skip;
                Vector3 nn = new Vector3(HH(ix - 1, iz) - HH(ix + 1, iz), 2 * NHWorld.Step, HH(ix, iz - 1) - HH(ix, iz + 1)).normalized;
                m.Vert(s, p - new Vector3(0, drop, 0), nn, new Vector2(p.x / NHWorld.Size + .5f, p.z / NHWorld.Size + .5f), Vector3.right, new Color32(255, 255, 255, 255));
            }
            for (int z = 0; z < n; z++) for (int x = 0; x < n; x++) { Vector3 p = P(x, z); V(p, x, z, 0); if (collide) col.v.Add(p); }
            for (int z = 0; z < q; z++) for (int x = 0; x < q; x++)
            {
                int a = z * n + x; int[] t = { a, a + n, a + 1, a + 1, a + n, a + n + 1 };
                foreach (int k in t) { s.i.Add(st + k); if (collide) col.i.Add(cs + k); }
            }
            // LOD dikişlerini gizleyen etek
            float dr = skip > 1 ? 9f : 3f;
            void Skirt(int x0, int z0, int x1, int z1)
            {
                int b = s.v.Count; Vector3 p = P(x0, z0), r = P(x1, z1); V(p, x0, z0, 0); V(r, x1, z1, 0); V(r, x1, z1, dr); V(p, x0, z0, dr);
                s.i.Add(b); s.i.Add(b + 1); s.i.Add(b + 2); s.i.Add(b); s.i.Add(b + 2); s.i.Add(b + 3);
            }
            for (int k = 0; k < q; k++) { Skirt(k, 0, k + 1, 0); Skirt(k + 1, q, k, q); Skirt(0, k + 1, 0, k); Skirt(q, k, q, k + 1); }
        }

        /// <summary>Araziye oturan şerit yol. cross: enine bölme sayısı.</summary>
        private void Ribbon(NHMat mat, Vector2 a, Vector2 ra, Vector2 b, Vector2 rb, float hw, int cross, float up, float v0, float v1)
        {
            NHMeshBuilder.Sub s = main.Get(mat); int st = s.v.Count, cs = col.v.Count; Vector2 f = (b - a).normalized; Vector3 tan = new Vector3(ra.x, 0, ra.y);
            for (int e = 0; e < 2; e++) for (int k = 0; k <= cross; k++)
            {
                float u = k / (float)cross; Vector2 p = (e == 0 ? a : b) + (e == 0 ? ra : rb) * ((u * 2f - 1f) * hw);
                Vector3 g = NHWorld.Ground(p.x, p.y, up);
                float hx = NHWorld.HeightAt(p.x + 5, p.y) - NHWorld.HeightAt(p.x - 5, p.y), hz = NHWorld.HeightAt(p.x, p.y + 5) - NHWorld.HeightAt(p.x, p.y - 5);
                main.Vert(s, g, new Vector3(-hx, 10f, -hz).normalized, new Vector2(u, e == 0 ? v0 : v1), tan, new Color32(255, 255, 255, 255)); col.v.Add(g);
            }
            for (int k = 0; k < cross; k++)
            {
                int i = k, j = k + cross + 1; int[] t = { i, j, j + 1, i, j + 1, i + 1 };
                foreach (int q in t) { s.i.Add(st + q); col.i.Add(cs + q); }
            }
        }

        private void Lamp(Vector3 p, Vector3 toRoad, float h, float arm, NHCol c, float power, bool dead = false)
        {
            Vector3 head = p + Vector3.up * h + toRoad * arm;
            props.Box(NHMat.Solid, p + Vector3.up * (h * .5f), new Vector3(.16f, h, .16f), NHCol.DarkGrey);
            props.Beam(NHMat.Solid, p + Vector3.up * h, head, .12f, NHCol.DarkGrey);
            if (dead) { props.Box(NHMat.Solid, head - Vector3.up * .08f, new Vector3(.55f, .12f, .55f), NHCol.Black, true); return; }
            props.Box(NHMat.Lamp, head - Vector3.up * .08f, new Vector3(.55f, .12f, .55f), c == NHCol.Amber ? NHCol.Amber : c, true);
            Color k = NHCity.ToColor(c);
            float r = h * .62f, y = -h + .35f; Color32 cc = k * .20f; cc.a = 255;
            for (int q = 0; q < 2; q++)   // ışık konisi: çapraz iki kart
            {
                Vector3 s = q == 0 ? new Vector3(1, 0, 0) : new Vector3(0, 0, 1);
                props.GlowQuad(head + s * -r + Vector3.up * y, head + s * -r, head + s * r, head + s * r + Vector3.up * y, 1, cc);
            }
            Vector3 g = NHWorld.Ground(head.x, head.z, .34f); Color32 gc = k * .6f; gc.a = 255; props.GroundGlow(g, h * .95f, gc);
            lights.Add(new L { p = head - Vector3.up * .6f, c = k, r = h * 2.6f, i = power });
        }

        private void BlockAndStreets(int i, int j)
        {
            Vector2[,] N = NHWorld.Nodes; NHRng r = NHRng.At(i, j, 23);
            if (NHWorld.EdgeX[i, j]) StreetEdge(N[i, j], N[i + 1, j], ref r);
            if (NHWorld.EdgeZ[i, j]) StreetEdge(N[i, j], N[i, j + 1], ref r);
            Junction(i, j);
            int kind = NHWorld.Block[i, j]; if (kind == 0) return;

            bool grass = kind == 2 && DecorKind(i, j) != 0 && DecorKind(i, j) != 1 && DecorKind(i, j) != 2;
            // Kaldırım/avlu plakası
            Vector2 a = N[i, j], b = N[i + 1, j], c = N[i + 1, j + 1], d = N[i, j + 1], ctr = (a + b + c + d) * .25f;
            Vector2 In(Vector2 p, Vector2 pr, Vector2 nx)
            {
                Vector2 e0 = (p - pr).normalized, e1 = (nx - p).normalized, n0 = new Vector2(-e0.y, e0.x), n1 = new Vector2(-e1.y, e1.x);
                Vector2 bis = (n0 + n1).normalized; return p + bis * (NHWorld.StreetHalf / Mathf.Max(.4f, Vector2.Dot(bis, n1)));
            }
            Vector2 A = In(a, d, b), B = In(b, a, c), C = In(c, b, d), D = In(d, c, a);
            NHMeshBuilder.Sub s = main.Get(grass ? NHMat.Terrain : NHMat.Pave); const int Q = 11; int st = s.v.Count, cs = col.v.Count;
            for (int z = 0; z <= Q; z++) for (int x = 0; x <= Q; x++)
            {
                Vector2 p = Vector2.Lerp(Vector2.Lerp(A, B, x / (float)Q), Vector2.Lerp(D, C, x / (float)Q), z / (float)Q);
                float hx = NHWorld.HeightAt(p.x + 5, p.y) - NHWorld.HeightAt(p.x - 5, p.y), hz = NHWorld.HeightAt(p.x, p.y + 5) - NHWorld.HeightAt(p.x, p.y - 5);
                Vector3 g = NHWorld.Ground(p.x, p.y, NHWorld.PadY);
                main.Vert(s, g, new Vector3(-hx, 10, -hz).normalized, grass ? new Vector2(p.x / NHWorld.Size + .5f, p.y / NHWorld.Size + .5f) : p / 4f, Vector3.right, new Color32(255, 255, 255, 255)); col.v.Add(g);
            }
            for (int z = 0; z < Q; z++) for (int x = 0; x < Q; x++)
            {
                int k = z * (Q + 1) + x; int[] t = { k, k + Q + 1, k + 1, k + 1, k + Q + 1, k + Q + 2 };
                foreach (int q in t) { s.i.Add(st + q); col.i.Add(cs + q); }
            }
            // Bordür
            void Curb(Vector2 p, Vector2 q)
            {
                for (int k = 0; k < Q; k++)
                {
                    Vector2 u = Vector2.Lerp(p, q, k / (float)Q), v = Vector2.Lerp(p, q, (k + 1f) / Q);
                    if (NHWorld.Sample(NHWorld.MajorDist, u.x, u.y) < 1f) continue;
                    main.Quad(NHMat.Solid, NHWorld.Ground(u.x, u.y, -.1f), NHWorld.Ground(u.x, u.y, NHWorld.PadY), NHWorld.Ground(v.x, v.y, NHWorld.PadY), NHWorld.Ground(v.x, v.y, -.1f), NHCol.LightGrey);
                }
            }
            Curb(A, B); Curb(B, C); Curb(C, D); Curb(D, A);

            List<NHCity.Building> bs = NHCity.ForBlock(i, j);
            foreach (NHCity.Building bd in bs) NHCity.BuildNear(main, props, col, lights, bd);

            // Avlu / park ağaçları, banklar, park halinde araçlar yolda
            if (kind == 5) Industry(i, j); int dk = DecorKind(i, j); if (dk >= 0) Decor(i, j, dk); int trees = kind >= 4 ? 0 : dk == 0 || dk == 1 || dk == 2 ? 6 : kind == 2 ? 30 : kind == 3 ? 16 : 7;
            for (int k = 0; k < trees; k++)
            {
                Vector2 p = ctr + new Vector2(r.Range(-1, 1), r.Range(-1, 1)) * (kind >= 2 ? 46f : 24f); if (dk >= 0 && dk < 3 && Mathf.Max(Mathf.Abs(p.x - ctr.x), Mathf.Abs(p.y - ctr.y)) < 27f) continue; if (NHWorld.InReserve(p.x, p.y, 3f)) continue;
                bool ok = NHWorld.Sample(NHWorld.MajorDist, p.x, p.y) > 5f && !NHWorld.InReserve(p.x, p.y, 4f);
                if (NHWorld.InReserve(p.x, p.y, 3f)) ok = false; foreach (NHCity.Building bd in bs) if (new Vector2(bd.p.x - p.x, bd.p.z - p.y).magnitude < Mathf.Max(bd.w, bd.d) * .72f + 2f) ok = false;
                if (ok) Tree(NHWorld.Ground(p.x, p.y, .1f), r.Range(5f, 9f), ref r);
            }
            // Avlu otoparkı: blok ortaları boş kalmasın
            if (kind == 1 && r.Chance(.55f)) { Vector2 ax = (b - a).normalized, az = new Vector2(-ax.y, ax.x); for (int k = 0; k < 8; k++) { Vector2 p = ctr + ax * (-10.5f + (k % 4) * 7f) + az * (k / 4 * 11f - 5.5f); bool ok = r.Chance(.6f) && NHWorld.Sample(NHWorld.MajorDist, p.x, p.y) > 7f; foreach (NHCity.Building bd in bs) if (Mathf.Abs(bd.p.x - p.x) + Mathf.Abs(bd.p.z - p.y) < (bd.w + bd.d) * .62f + 4f) ok = false; if (!ok) continue; props.Set(NHWorld.Ground(p.x, p.y, NHWorld.PadY), NHCity.Yaw(ax) + (k < 4 ? 0 : 180)); NHModels.Car(props, r.Int(0, 3), NHModels.RandomPaint(ref r), false, true); col.Box(props.M, new Vector3(0, .7f, 0), new Vector3(1.8f, 1.4f, 4.2f)); props.Reset(); } }
            // Kaldırım ağaçları + çöp kutusu + büfe
            Vector2[] qd = { A, B, C, D };
            for (int e = 0; e < 4; e++)
            {
                Vector2 p = qd[e], q = qd[(e + 1) % 4], dr = (q - p).normalized, inn = new Vector2(-dr.y, dr.x); float len = Vector2.Distance(p, q);
                for (float t = 12f; t < len - 10f; t += 17f)
                {
                    Vector2 w = p + dr * t + inn * .9f; if (NHWorld.Sample(NHWorld.MajorDist, w.x, w.y) < 3f || NHWorld.InReserve(w.x, w.y, 2f)) continue;
                    if (r.Chance(.5f)) Tree(NHWorld.Ground(w.x, w.y, NHWorld.PadY), r.Range(3.6f, 5.4f), ref r);
                    else if (r.Chance(.3f)) props.Box(NHMat.Solid, NHWorld.Ground(w.x, w.y, .7f), new Vector3(.55f, 1f, .55f), NHCol.Teal);
                    else if (r.Chance(.14f)) Kiosk(NHWorld.Ground(w.x + inn.x, w.y + inn.y, NHWorld.PadY), NHCity.Yaw(dr), ref r);
                }
            }
        }

        // ------------------------------------------------------------ PAZAR / ÇOCUK PARKI / SAHA / BAHÇE
        public static int DecorKind(int i, int j)
        {
            int k = NHWorld.Block[i, j]; if (k != 2 && k != 3) return -1; Vector2 c = (NHWorld.Nodes[i, j] + NHWorld.Nodes[i + 1, j + 1]) * .5f; if (NHWorld.Sample(NHWorld.Density, c.x, c.y) < .3f) { if (k != 2) return -1; for (int z = -1; z <= 1; z++) for (int x = -1; x <= 1; x++) { Vector2 p = c + new Vector2(x, z) * 12f; if (NHWorld.Sample(NHWorld.MajorDist, p.x, p.y) < 5f || NHWorld.InReserve(p.x, p.y, 3f)) return -1; } return 3; } for (int z = -2; z <= 2; z++) for (int x = -2; x <= 2; x++) { Vector2 p = c + new Vector2(x, z) * 14f; if (NHWorld.Sample(NHWorld.MajorDist, p.x, p.y) < 5f || NHWorld.InReserve(p.x, p.y, 3f) || NHWorld.Sample(NHWorld.Coast, p.x, p.y) < 14f) return -1; } float v = NHRng.At(i, j, 99).Value; return v < .32f ? 0 : v < .64f ? 1 : v < .8f ? 2 : 3;
        }
        public static Matrix4x4 DecorMatrix(int i, int j) { Vector2 c = (NHWorld.Nodes[i, j] + NHWorld.Nodes[i + 1, j] + NHWorld.Nodes[i, j + 1] + NHWorld.Nodes[i + 1, j + 1]) * .25f; return Matrix4x4.TRS(new Vector3(c.x, 0, c.y), Quaternion.Euler(0, NHCity.Yaw((NHWorld.Nodes[i + 1, j] - NHWorld.Nodes[i, j]).normalized), 0), Vector3.one); }
        private static readonly NHCol[] Goods = { NHCol.Red, NHCol.Orange, NHCol.Yellow, NHCol.Green, NHCol.Lime, NHCol.P11, NHCol.P2, NHCol.Purple }, Cloth = { NHCol.Blue, NHCol.Pink, NHCol.White, NHCol.Teal, NHCol.Black, NHCol.P10, NHCol.Red }, Awn = { NHCol.Red, NHCol.Teal, NHCol.Orange, NHCol.Blue, NHCol.Green, NHCol.Purple };
        private void Decor(int i, int j, int kind)
        {
            Matrix4x4 M = DecorMatrix(i, j); NHRng r = NHRng.At(i, j, 44); void At(float x, float z, float yaw) { Vector3 p = M.MultiplyPoint3x4(new Vector3(x, 0, z)); Vector3 f = M.MultiplyVector(Vector3.forward); props.Set(NHWorld.Ground(p.x, p.z, NHWorld.PadY), Mathf.Atan2(f.x, f.z) * Mathf.Rad2Deg + yaw); } Vector3 V(float x, float y, float z) => new Vector3(x, y, z); void B(NHMat m, Vector3 c, Vector3 s, NHCol k, bool solid = false) { props.Box(m, c, s, k, true); if (solid) col.Box(props.M, c, s); }
            void Sign(string t, float w) { int id = System.Array.IndexOf(NHSignData.Names, t); Vector2 a = new Vector2((id % 2) * .5f + .001f, 1f - (id / 2 + 1) / 32f + .0006f), b = a + new Vector2(.498f, 1f / 32f - .0012f); float h = w / 8; foreach (int s in new[] { -1, 1 }) { B(NHMat.Solid, V(s * w * .52f, 2, 0), V(.16f, 4 + h, .16f), NHCol.DarkGrey, true); } B(NHMat.Solid, V(0, 3.6f, 0), V(w + .2f, h + .2f, .14f), NHCol.Black); props.Quad(NHMat.Sign2, V(-w * .5f, 3.6f - h * .5f, -.09f), V(-w * .5f, 3.6f + h * .5f, -.09f), V(w * .5f, 3.6f + h * .5f, -.09f), V(w * .5f, 3.6f - h * .5f, -.09f), a, b); props.Quad(NHMat.Sign2, V(w * .5f, 3.6f - h * .5f, .09f), V(w * .5f, 3.6f + h * .5f, .09f), V(-w * .5f, 3.6f + h * .5f, .09f), V(-w * .5f, 3.6f - h * .5f, .09f), a, b); }
            if (kind == 0)
            {
                At(0, -26, 0); Sign("SEMT PAZARI", 10); for (int row = 0; row < 3; row++) for (int k = 0; k < 11; k++)
                {
                    float x = -22 + k * 4.4f; At(x, -14 + row * 13, 0); int g = (row * 11 + k + i) % 4; NHCol aw = Awn[r.Int(0, 6)]; B(NHMat.Solid, V(0, .45f, 0), V(3.4f, .9f, 2), NHCol.Wood, true); foreach (int s in new[] { -1, 1 }) foreach (int q in new[] { -1, 1 }) props.Box(NHMat.Solid, V(s * 1.75f, 1.25f, q * 1.05f), V(.06f, 2.5f, .06f), NHCol.Grey); for (int q = 0; q < 5; q++) props.Quad(NHMat.Solid, V(-2 + q * .8f, 2.35f, -1.5f), V(-2 + q * .8f, 2.75f, 0), V(-1.2f + q * .8f, 2.75f, 0), V(-1.2f + q * .8f, 2.35f, -1.5f), q % 2 == 0 ? aw : NHCol.White); for (int q = 0; q < 5; q++) props.Quad(NHMat.Solid, V(-1.2f + q * .8f, 2.35f, 1.5f), V(-1.2f + q * .8f, 2.75f, 0), V(-2 + q * .8f, 2.75f, 0), V(-2 + q * .8f, 2.35f, 1.5f), q % 2 == 0 ? aw : NHCol.White); B(NHMat.Lamp, V(0, 2.3f, 0), V(.16f, .16f, .16f), NHCol.WarmWhite);
                    if (g < 2) for (int q = 0; q < 6; q++) { float bx = -1.35f + (q % 3) * 1.35f, bz = -.5f + (q / 3); props.Box(NHMat.Solid, V(bx, 1f, bz), V(1.2f, .2f, .85f), NHCol.WoodDark); NHCol c = Goods[r.Int(0, 8)]; for (int e = 0; e < 6; e++) props.Ellipsoid(NHMat.Solid, V(bx - .4f + (e % 3) * .4f, 1.16f, bz - .2f + (e / 3) * .4f), V(.19f, .15f, .19f), 5, 3, c); } else if (g == 2) for (int q = 0; q < 14; q++) { NHCol c = Goods[r.Int(0, 8)]; Vector3 p = V(-1.4f + (q % 7) * .46f, 1.05f, -.45f + (q / 7) * .9f); if (q % 3 == 0) props.Ellipsoid(NHMat.Solid, p + V(0, .08f, 0), V(.15f, .18f, .13f), 6, 4, c); else props.Box(NHMat.Solid, p, V(.22f, .22f, .3f), c); } else { for (int q = 0; q < 9; q++) props.Box(NHMat.Solid, V(-1.5f + q * .37f, 1.75f, 0), V(.06f, .7f, .55f), Cloth[r.Int(0, 7)]); props.Box(NHMat.Solid, V(0, 2.12f, 0), V(3.4f, .04f, .04f), NHCol.Chrome); for (int q = 0; q < 6; q++) props.Box(NHMat.Solid, V(-1.3f + q * .52f, .97f, -.6f), V(.42f, .14f, .5f), Cloth[r.Int(0, 7)]); }
                }
                At(0, 0, 0); props.Reset(); Vector3 lc = M.MultiplyPoint3x4(Vector3.zero); for (int k = -1; k <= 1; k++) { Vector3 q = M.MultiplyPoint3x4(new Vector3(k * 16, 0, 0)); lights.Add(new L { p = NHWorld.Ground(q.x, q.z, 4), c = new Color(1f, .8f, .55f), r = 20, i = 6 }); }
            }
            else if (kind == 1)
            {
                At(0, -24, 0); Sign("ÇOCUK PARKI", 9); At(0, 0, 0); B(NHMat.Solid, V(0, .02f, 0), V(38, .1f, 34), NHCol.P11); B(NHMat.Solid, V(0, .04f, 0), V(24, .1f, 20), NHCol.P0); foreach (int s in new[] { -1, 1 }) for (int k = 0; k < 19; k++) B(NHMat.Solid, V(-18 + k * 2, .5f, s * 17), V(.1f, 1, .1f), Goods[k % 8]); foreach (int s in new[] { -1, 1 }) B(NHMat.Solid, V(0, .85f, s * 17), V(36, .06f, .06f), NHCol.White);
                At(-8, 5, 0); foreach (int s in new[] { -1, 1 }) foreach (int q in new[] { -1, 1 }) props.Beam(NHMat.Solid, V(s * 2.6f, 0, q * 1.1f), V(s * 2.6f, 2.6f, 0), .1f, NHCol.Red); props.Beam(NHMat.Solid, V(-2.6f, 2.6f, 0), V(2.6f, 2.6f, 0), .1f, NHCol.Yellow); for (int k = -1; k <= 1; k++) { float sw = k * .5f; foreach (int s in new[] { -1, 1 }) props.Beam(NHMat.Solid, V(k * 1.6f + s * .22f, 2.6f, 0), V(k * 1.6f + s * .22f, .6f, sw), .025f, NHCol.Grey); props.Box(NHMat.Solid, V(k * 1.6f, .58f, sw), V(.55f, .06f, .25f), NHCol.Blue, true); }
                At(8, 4, 0); B(NHMat.Solid, V(0, 1.5f, 2), V(1.8f, .1f, 1.8f), NHCol.Yellow, true); foreach (int s in new[] { -1, 1 }) foreach (int q in new[] { -1, 1 }) B(NHMat.Solid, V(s * .85f, 1.4f, 2 + q * .85f), V(.1f, 2.8f, .1f), NHCol.Blue); props.Lathe(NHMat.Solid, V(0, 2.8f, 2), new[] { new Vector2(1.5f, 0), new Vector2(.05f, 1) }, 4, NHCol.Red); for (int k = 0; k < 8; k++) props.Box(NHMat.Solid, V(0, 1.45f - k * .18f, .95f - k * .42f), V(.8f, .06f, .5f), NHCol.Orange, true); foreach (int s in new[] { -1, 1 }) props.Beam(NHMat.Solid, V(s * .42f, 1.65f, 1), V(s * .42f, .25f, -2.3f), .08f, NHCol.Red); for (int k = 0; k < 5; k++) props.Box(NHMat.Solid, V(0, .25f + k * .28f, 3.2f + (5 - k) * .16f), V(.9f, .06f, .2f), NHCol.White, true);
                At(0, -7, 25); props.Beam(NHMat.Solid, V(-2, .35f, 0), V(2, .95f, 0), .22f, NHCol.Green); props.Lathe(NHMat.Solid, V(0, 0, 0), new[] { new Vector2(.35f, 0), new Vector2(.08f, .62f) }, 8, NHCol.Yellow); At(-9, -7, 0); props.Cylinder(NHMat.Solid, V(0, .25f, 0), 1.6f, 1.6f, .1f, 16, NHCol.Magenta); for (int k = 0; k < 6; k++) { float a = k * 1.047f; props.Beam(NHMat.Solid, V(Mathf.Cos(a) * 1.4f, .3f, Mathf.Sin(a) * 1.4f), V(Mathf.Cos(a) * 1.4f, 1.1f, Mathf.Sin(a) * 1.4f), .06f, NHCol.Yellow); } At(9, -8, 0); B(NHMat.Solid, V(0, .15f, 0), V(5, .3f, 5), NHCol.Wood); B(NHMat.Solid, V(0, .2f, 0), V(4.6f, .26f, 4.6f), NHCol.Sand); for (int k = 0; k < 4; k++) { At(-17, -9 + k * 5.4f, 0); B(NHMat.Solid, V(0, .44f, 0), V(.5f, .08f, 2), NHCol.Wood, true); } Vector3 lc = M.MultiplyPoint3x4(Vector3.zero); lights.Add(new L { p = NHWorld.Ground(lc.x, lc.z, 6), c = new Color(1f, .85f, .6f), r = 28, i = 9 });
            }
            else if (kind == 2)
            {
                At(0, 0, 0); B(NHMat.Solid, V(0, .02f, 0), V(17, .1f, 30), NHCol.P6); B(NHMat.Solid, V(0, .03f, 0), V(15, .1f, 28), NHCol.P0); foreach (int s in new[] { -1, 1 }) { B(NHMat.Solid, V(s * 7.4f, .04f, 0), V(.1f, .1f, 28), NHCol.White); B(NHMat.Solid, V(0, .04f, s * 13.9f), V(15, .1f, .1f), NHCol.White); B(NHMat.Solid, V(0, 1.9f, s * 14.6f), V(.2f, 3.8f, .2f), NHCol.DarkGrey, true); B(NHMat.Solid, V(0, 3.5f, s * 14.1f), V(1.8f, 1.1f, .08f), NHCol.White); B(NHMat.Neon, V(0, 3.5f, s * 14.05f), V(1.9f, 1.2f, .04f), NHCol.Magenta); props.Lathe(NHMat.Neon, V(0, 3.05f, s * 13.75f), new[] { new Vector2(.24f, 0), new Vector2(.26f, .03f) }, 12, NHCol.Orange); for (int k = 0; k < 13; k++) B(NHMat.Solid, V(s * 9.5f, 2, -15 + k * 2.5f), V(.07f, 4, .07f), NHCol.Grey); B(NHMat.Solid, V(s * 9.5f, 4, 0), V(.06f, .06f, 30), NHCol.Grey); B(NHMat.Solid, V(s * 9.5f, 2, 0), V(.04f, .04f, 30), NHCol.Grey); } B(NHMat.Solid, V(0, .04f, 0), V(15, .1f, .1f), NHCol.White); Vector3 lc = M.MultiplyPoint3x4(Vector3.zero); lights.Add(new L { p = NHWorld.Ground(lc.x, lc.z, 7), c = new Color(.85f, .92f, 1f), r = 28, i = 10 });
            }
            else { At(0, 0, 0); props.Lathe(NHMat.Solid, V(0, 0, 0), new[] { new Vector2(4.5f, 0), new Vector2(4.5f, .6f), new Vector2(4, .6f), new Vector2(3.9f, .3f), new Vector2(.1f, .3f) }, 20, NHCol.Stone); props.Lathe(NHMat.Neon, V(0, .4f, 0), new[] { new Vector2(4.52f, 0), new Vector2(4.52f, .1f) }, 20, NHCol.Cyan); for (int k = 0; k < 6; k++) { float a = k * 1.047f; At(Mathf.Cos(a) * 9, Mathf.Sin(a) * 9, -k * 60 + 90); B(NHMat.Solid, V(0, .44f, 0), V(2, .08f, .5f), NHCol.Wood, true); B(NHMat.Solid, V(0, .75f, .25f), V(2, .4f, .06f), NHCol.Wood); } }
            props.Reset();
        }

        private static readonly string[] Trade = { "USTA OTO TAMİR", "KAPORTA - BOYA", "LASTİKÇİ", "OTO ELEKTRİK", "EGZOZCU", "YEDEK PARÇA", "OTO CAM", "ŞANZIMAN USTASI", "OTO YIKAMA", "OTO DÖŞEME", "HURDACI" };
        /// <summary>Oto sanayi bloğu: sırt sırta açık atölyeler, liftte araçlar, lastik yığınları, hurda avlusu.</summary>
        private void Industry(int i, int j)
        {
            Matrix4x4 M = DecorMatrix(i, j); NHRng r = NHRng.At(i, j, 66); Vector3 F = M.MultiplyVector(Vector3.forward); float yaw = Mathf.Atan2(F.x, F.z) * Mathf.Rad2Deg; Vector3 V(float x, float y, float z) => new Vector3(x, y, z); void B(NHMat m, Vector3 c, Vector3 s, NHCol k, bool solid = false) { props.Box(m, c, s, k, true); if (solid) col.Box(props.M, c, s); }
            const float W = 10, D = 14, H = 5.2f; for (int side = 0; side < 2; side++) for (int u = 0; u < 5; u++)
            {
                Vector3 p = M.MultiplyPoint3x4(V((side == 0 ? -1 : 1) * (-20 + u * 10), 0, (side == 0 ? -1 : 1) * 17f)); if (NHWorld.Sample(NHWorld.MajorDist, p.x, p.z) < 16 || NHWorld.InReserve(p.x, p.z, 9) || NHWorld.Sample(NHWorld.Coast, p.x, p.z) < 20) continue; Matrix4x4 U = Matrix4x4.TRS(NHWorld.Ground(p.x, p.z, NHWorld.PadY + .06f), Quaternion.Euler(0, yaw + (side == 0 ? 0 : 180), 0), Vector3.one); props.Set(U); int t = r.Int(0, Trade.Length); NHCol wall = r.Chance(.4f) ? NHCol.Cream : r.Chance(.5f) ? NHCol.Lead : NHCol.Brick, ac = Awn[r.Int(0, 6)];
                foreach (int s in new[] { -1, 1 }) B(NHMat.Solid, V(s * (W * .5f - .12f), H * .5f - .8f, 0), V(.24f, H + 1.6f, D), wall, true); B(NHMat.Solid, V(0, H * .5f - .8f, D * .5f), V(W, H + 1.6f, .24f), wall, true); props.TexBox(NHMat.Concrete, V(0, -.7f, 0), V(W, 1.4f, D), 5, false); col.Box(U, V(0, -.7f, 0), V(W, 1.4f, D)); props.TexBox(NHMat.Concrete, V(0, H + .15f, 0), V(W, .3f, D + .6f), 6, true); col.Box(U, V(0, H + .15f, 0), V(W, .3f, D)); B(NHMat.Solid, V(0, H - .45f, -D * .5f), V(W, .9f, .3f), ac); for (int k = 0; k < 5; k++) B(NHMat.Paint, V(0, H - 1f - k * .09f, -D * .5f + .2f + k * .05f), V(W - .6f, .07f, .1f), NHCol.Grey);
                int id = System.Array.IndexOf(NHSignData.Names, Trade[t]); Vector2 a = new Vector2((id % 2) * .5f + .001f, 1f - (id / 2 + 1) / 32f + .0006f), b = a + new Vector2(.498f, 1f / 32f - .0012f); props.Quad(NHMat.Sign2, V(-3.8f, H - .92f, -D * .5f - .2f), V(-3.8f, H + .03f, -D * .5f - .2f), V(3.8f, H + .03f, -D * .5f - .2f), V(3.8f, H - .92f, -D * .5f - .2f), a, b); foreach (float z in new[] { -3.5f, 2.5f }) B(NHMat.Lamp, V(0, H - .1f, z), V(4, .08f, .25f), NHCol.ColdWhite); lights.Add(new L { p = U.MultiplyPoint3x4(V(0, H - 1.2f, -2)), c = new Color(.92f, .96f, 1f), r = 16, i = 3 });
                bool lift = t != 5 && t != 9 && r.Chance(.75f); if (t == 10) for (int k = 0; k < 4; k++) { props.Set(U * Matrix4x4.TRS(V(-2 + (k % 2) * 4, (k / 2) * 1.35f, 1.5f), Quaternion.Euler(0, r.Range(-12, 12), r.Range(-3, 3)), Vector3.one)); NHModels.Car(props, r.Int(0, 3), NHCol.Rust, false, false); props.Set(U); } else if (lift || r.Chance(.6f)) { float ly = lift ? 1.55f : 0; props.Set(U * Matrix4x4.TRS(V(-1.6f, ly, 1), Quaternion.Euler(0, 180, 0), Vector3.one)); NHModels.Car(props, r.Int(0, 4), NHModels.RandomPaint(ref r), false, true); props.Set(U); if (lift) { foreach (int s in new[] { -1, 1 }) B(NHMat.Paint, V(-1.6f + s * 1.45f, 1.5f, 1), V(.3f, 3, .35f), ac, true); B(NHMat.Paint, V(-1.6f, 1.5f, 1), V(2.9f, .12f, .5f), NHCol.DarkGrey); } else col.Box(U, V(-1.6f, .7f, 1), V(1.8f, 1.4f, 4.2f)); }
                B(NHMat.Solid, V(3.2f, .5f, 5.4f), V(2.6f, 1, .9f), NHCol.Red, true); for (int k = 0; k < 5; k++) B(NHMat.Paint, V(2.2f + k * .5f, 1.1f, 5.4f), V(.3f, .2f, .25f), k % 2 == 0 ? NHCol.Chrome : NHCol.Yellow); int st = t == 2 ? 6 : 2; for (int k = 0; k < st; k++) for (int q = 0; q < 4; q++) props.Lathe(NHMat.Solid, V(4.1f - (k % 3) * .0f, q * .24f, -5.6f + k * .85f), new[] { new Vector2(.2f, 0), new Vector2(.36f, .02f), new Vector2(.38f, .12f), new Vector2(.36f, .22f), new Vector2(.2f, .24f) }, 9, NHCol.Rubber); if (r.Chance(.5f)) props.Cylinder(NHMat.Solid, V(-4.2f, 0, -5.8f), .32f, .32f, .95f, 10, NHCol.Blue);
                if (r.Chance(.7f)) { props.Set(U * Matrix4x4.TRS(V(r.Range(-1.5f, 1.5f), -.06f, -D * .5f - 4.2f), Quaternion.Euler(0, r.Range(-20, 20), 0), Vector3.one)); NHModels.Car(props, r.Int(0, 4), r.Chance(.2f) ? NHCol.Rust : NHModels.RandomPaint(ref r), false, true); col.Box(props.M, V(0, .7f, 0), V(1.8f, 1.4f, 4.2f)); }
            }
            props.Reset(); for (int k = 0; k < 7; k++) { Vector3 p = M.MultiplyPoint3x4(V(-22 + k * 7.4f, 0, r.Range(-3f, 3f))); if (NHWorld.InReserve(p.x, p.z, 4) || NHWorld.Sample(NHWorld.MajorDist, p.x, p.z) < 6) continue; props.Set(NHWorld.Ground(p.x, p.z, NHWorld.PadY), yaw + 90 + r.Range(-14, 14)); if (r.Chance(.5f)) { NHModels.Car(props, r.Int(0, 3), NHCol.Rust, false, r.Chance(.5f)); col.Box(props.M, V(0, .7f, 0), V(1.8f, 1.4f, 4.2f)); } else { B(NHMat.Solid, V(0, 1.2f, 0), V(2.4f, 2.4f, 5), Awn[r.Int(0, 6)], true); } props.Reset(); }
            if ((i + j) % 4 == 0) { Vector3 p = M.MultiplyPoint3x4(V(0, 0, -40)); if (NHWorld.Sample(NHWorld.MajorDist, p.x, p.z) > 5 && !NHWorld.InReserve(p.x, p.z, 4)) { props.Set(NHWorld.Ground(p.x, p.z, NHWorld.PadY), yaw); int id = System.Array.IndexOf(NHSignData.Names, "OTO SANAYİ SİTESİ"); Vector2 a = new Vector2((id % 2) * .5f + .001f, 1f - (id / 2 + 1) / 32f + .0006f), b = a + new Vector2(.498f, 1f / 32f - .0012f); foreach (int s in new[] { -1, 1 }) B(NHMat.Paint, V(s * 6, 3, 0), V(.4f, 6, .4f), NHCol.Yellow, true); B(NHMat.Solid, V(0, 6, 0), V(12.6f, 1.8f, .3f), NHCol.Black); props.Quad(NHMat.Sign2, V(-6, 5.25f, -.17f), V(-6, 6.75f, -.17f), V(6, 6.75f, -.17f), V(6, 5.25f, -.17f), a, b); props.Quad(NHMat.Sign2, V(6, 5.25f, .17f), V(6, 6.75f, .17f), V(-6, 6.75f, .17f), V(-6, 5.25f, .17f), a, b); props.Reset(); } }
        }

        private void Kiosk(Vector3 p, float yaw, ref NHRng r)
        {
            kiosks.Add(p); props.Set(p, yaw); NHCol c = NHCity.NeonCol(ref r);
            props.Box(NHMat.Solid, new Vector3(0, .55f, 0), new Vector3(2.4f, 1.1f, 1.5f), NHCol.DarkGrey); props.Box(NHMat.Solid, new Vector3(0, 2.55f, 0), new Vector3(2.9f, .2f, 2.1f), NHCol.Black, true);
            props.Box(NHMat.Solid, new Vector3(0, 1.8f, .65f), new Vector3(2.4f, 1.5f, .1f), NHCol.Grey); props.Box(NHMat.Neon, new Vector3(0, 2.42f, -1.04f), new Vector3(2.7f, .12f, .06f), c);
            props.Box(NHMat.Lamp, new Vector3(0, 2.4f, 0), new Vector3(1.6f, .06f, .3f), NHCol.WarmWhite, true);
            col.Box(props.M, new Vector3(0, 1.3f, 0), new Vector3(2.4f, 2.6f, 1.5f));
            lights.Add(new L { p = p + Vector3.up * 2.1f, c = NHCity.ToColor(c), r = 8f, i = 1.6f }); props.Reset();
        }

        private void StreetEdge(Vector2 a, Vector2 b, ref NHRng r)
        {
            Vector2 d = (b - a).normalized, rt = new Vector2(d.y, -d.x); float len = Vector2.Distance(a, b); int n = Mathf.CeilToInt((len - 13f) / 9f);
            Vector2 s0 = a + d * 6.5f, s1 = b - d * 6.5f;
            for (int k = 0; k < n; k++)
                Ribbon(NHMat.Street, Vector2.Lerp(s0, s1, k / (float)n), rt, Vector2.Lerp(s0, s1, (k + 1f) / n), rt, NHWorld.StreetHalf + .3f, 2, NHWorld.StreetY, k * 9f / 18f, (k + 1) * 9f / 18f);
            Vector2 mid = (a + b) * .5f; int wl = NHMapData.Wealth(NHWorld.DistrictAt(mid.x, mid.y)); bool dark = wl < 0 && new NHRng((int)(mid.x * 3) * 7919 ^ (int)(mid.y * 3)).Chance(.5f);   // fakir semtte sokakların yarısı tamamen karanlık
            for (int k = 0; k < 4; k++)
            {
                float t = (k + .5f) / 4f; float side = k % 2 == 0 ? 1 : -1; Vector2 p = Vector2.Lerp(s0, s1, t) + rt * side * (NHWorld.StreetHalf + .6f);
                if (NHWorld.Sample(NHWorld.MajorDist, p.x, p.y) < 2f) continue;
                Lamp(NHWorld.Ground(p.x, p.y), new Vector3(-rt.x, 0, -rt.y) * side, 6.2f, 1.9f, wl != 0 || r.Chance(.72f) ? (wl < 0 ? NHCol.Amber : NHCol.WarmWhite) : NHCity.NeonCol(ref r), wl < 0 ? 1.7f : wl > 0 ? 4.2f : 3.2f, dark || wl < 0 && k % 2 == 1);
            }
            // Park etmiş araçlar
            for (float t = 14f; t < len - 20f; t += 6.4f)
            {
                if (!r.Chance(.2f)) continue; Vector2 sp = NHWorld.ToWorld(NHMapData.LM_SPAWN) - (a + d * t); if (sp.sqrMagnitude < 150f * 150f) continue; float side = r.Chance(.5f) ? 1 : -1; Vector2 p = a + d * t + rt * side * (NHWorld.StreetHalf - 1.15f);
                if (NHWorld.Sample(NHWorld.MajorDist, p.x, p.y) < 7f) continue;
                Vector3 f = NHWorld.Ground(p.x + d.x, p.y + d.y) - NHWorld.Ground(p.x - d.x, p.y - d.y); if (side < 0) f = -f;
                Matrix4x4 mt = Matrix4x4.TRS(NHWorld.Ground(p.x, p.y, NHWorld.StreetY), Quaternion.LookRotation(f.normalized, Vector3.up), Vector3.one);
                props.Set(mt); NHModels.Car(props, r.Int(0, 4), NHModels.RandomPaint(ref r), false, true); props.Reset();
                col.Box(mt, new Vector3(0, .7f, 0), new Vector3(1.8f, 1.4f, 4.2f));
            }
        }

        private void Junction(int i, int j)
        {
            bool e = NHWorld.EdgeX[i, j], n = NHWorld.EdgeZ[i, j], w = i > 0 && NHWorld.EdgeX[i - 1, j], s = j > 0 && NHWorld.EdgeZ[i, j - 1];
            int cnt = (e ? 1 : 0) + (n ? 1 : 0) + (w ? 1 : 0) + (s ? 1 : 0); if (cnt == 0) return;
            Vector2 c = NHWorld.Nodes[i, j]; NHMeshBuilder.Sub sb = main.Get(NHMat.Street); int st = sb.v.Count, cs = col.v.Count; const int S = 12;
            Vector2 uv = new Vector2(.36f, .3f);
            for (int k = 0; k <= S; k++)
            {
                float a = -(k - 1) * Mathf.PI * 2f / S; Vector2 p = k == 0 ? c : c + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * 9.2f;
                Vector3 g = NHWorld.Ground(p.x, p.y, NHWorld.StreetY - .01f); main.Vert(sb, g, Vector3.up, uv + (p - c) * .012f, Vector3.right, new Color32(255, 255, 255, 255)); col.v.Add(g);
            }
            for (int k = 1; k <= S; k++) { int[] t = { 0, k, k % S + 1 }; foreach (int q in t) { sb.i.Add(st + q); col.i.Add(cs + q); } }
            if (cnt < 3 || NHWorld.Sample(NHWorld.MajorDist, c.x, c.y) < 25f) return;
            // Trafik ışıkları: X ekseni SignalA, Z ekseni SignalB
            void Sig(Vector2 to, NHMat m)
            {
                Vector2 d = (to - c).normalized, rt = new Vector2(d.y, -d.x); Vector2 p = c + d * 8.4f - rt * (NHWorld.StreetHalf + .5f);
                props.Set(NHWorld.Ground(p.x, p.y), Mathf.Atan2(d.x, d.y) * Mathf.Rad2Deg);
                props.Box(NHMat.Solid, new Vector3(0, 2.1f, 0), new Vector3(.14f, 4.2f, .14f), NHCol.DarkGrey); props.Box(NHMat.Solid, new Vector3(0, 4f, .1f), new Vector3(.42f, .95f, .3f), NHCol.Black);
                props.Quad(m, new Vector3(.15f, 3.6f, .27f), new Vector3(.15f, 4.4f, .27f), new Vector3(-.15f, 4.4f, .27f), new Vector3(-.15f, 3.6f, .27f), Vector2.zero, Vector2.one); props.Reset();
            }
            if (e) Sig(NHWorld.Nodes[i + 1, j], NHMat.SignalA); if (w) Sig(NHWorld.Nodes[i - 1, j], NHMat.SignalA);
            if (n) Sig(NHWorld.Nodes[i, j + 1], NHMat.SignalB); if (s) Sig(NHWorld.Nodes[i, j - 1], NHMat.SignalB);
        }

        private void Majors()
        {
            List<int> segs = NHWorld.ChunkRoadSegs[cz * NHWorld.Chunks + cx]; if (segs == null) return;
            foreach (int id in segs)
            {
                NHWorld.Road R = NHWorld.Roads[id >> 16]; int i = id & 0xFFFF; Vector3 a = R.p[i], b = R.p[i + 1], ra = R.Right(i), rb = R.Right(i + 1);
                float hw = R.width * .5f; bool H = R.cls == 'H';
                Ribbon(H ? NHMat.Highway : NHMat.Avenue, new Vector2(a.x, a.z), new Vector2(ra.x, ra.z), new Vector2(b.x, b.z), new Vector2(rb.x, rb.z), hw, 6, NHWorld.MajorY + (id >> 16) * .004f, i * .5f, i * .5f + .5f);
                bool open = Crowded(id >> 16, a, hw);
                if (H)
                {
                    if (!open)
                    {
                        Vector3 A(float o) { Vector3 p = a + ra * o; return NHWorld.Ground(p.x, p.z, 0); } Vector3 B(float o) { Vector3 p = b + rb * o; return NHWorld.Ground(p.x, p.z, 0); }
                        for (int s = -1; s <= 1; s++)   // orta refüj + yan bariyer
                        {
                            float o = s * (hw - .3f), t = .22f, h = 1.05f; Vector3 u = Vector3.up * h;
                            main.Quad(NHMat.Solid, A(o + t), A(o + t) + u, B(o + t) + u, B(o + t), NHCol.Concrete); main.Quad(NHMat.Solid, B(o - t), B(o - t) + u, A(o - t) + u, A(o - t), NHCol.Concrete);
                            main.Quad(NHMat.Solid, A(o - t) + u, B(o - t) + u, B(o + t) + u, A(o + t) + u, NHCol.LightGrey);
                            if (s != 0) props.Beam(NHMat.Neon, A(o) + u * 1.06f, B(o) + u * 1.06f, .09f, s < 0 ? NHCol.Magenta : NHCol.Amber);
                        }
                    }
                    if (i % 5 == 0 && !open) { Vector3 g = NHWorld.Ground(a.x, a.z); Lamp(g, ra, 11f, 4.5f, NHCol.Amber, 6f); Lamp(g, -ra, 11f, 4.5f, NHCol.Amber, 6f); }
                    if (i % 60 == 30 && !open) Gantry(R, i, hw);
                }
                else
                {
                    if (i % 4 == 0) for (int s = -1; s <= 1; s += 2)
                    {
                        Vector3 p = a + ra * (s * (hw + 1f)); if (Crowded(id >> 16, p, 3f)) continue;
                        Lamp(NHWorld.Ground(p.x, p.z), -ra * s, 8.5f, 3f, R.cls == 'C' ? NHCol.Pink : i % 8 == 0 ? NHCol.WarmWhite : NHCol.Amber, 4.5f);
                    }
                    if (R.cls == 'C' && i % 2 == 0 && !open)   // sahil yolu: palmiye ve ışıklı korkuluk
                    {
                        NHRng r = NHRng.At(id, i, 5); float cs = NHWorld.Sample(NHWorld.Coast, a.x + ra.x * 30, a.z + ra.z * 30) < NHWorld.Sample(NHWorld.Coast, a.x - ra.x * 30, a.z - ra.z * 30) ? 1 : -1;
                        Vector3 p = a + ra * (cs * (hw + 5f)); if (NHWorld.HeightAt(p.x, p.z) > 1.2f) Palm(NHWorld.Ground(p.x, p.z), r.Range(6, 9), ref r);
                        Vector3 e = a + ra * (cs * (hw + 9f)), f = b + rb * (cs * (hw + 9f));
                        if (NHWorld.HeightAt(e.x, e.z) > .8f && NHWorld.HeightAt(f.x, f.z) > .8f) { props.Beam(NHMat.Neon, NHWorld.Ground(e.x, e.z, 1f), NHWorld.Ground(f.x, f.z, 1f), .08f, NHCol.Magenta); props.Box(NHMat.Solid, NHWorld.Ground(e.x, e.z, .5f), new Vector3(.1f, 1f, .1f), NHCol.DarkGrey); }
                    }
                }
            }
        }

        /// <summary>Başka bir ana yol bu noktaya yakın mı? (kavşakta bariyer/lamba koyma)</summary>
        private static bool Crowded(int self, Vector3 p, float r)
        {
            int px = NHWorld.ChunkOf(p.x), pz = NHWorld.ChunkOf(p.z);
            for (int z = pz - 1; z <= pz + 1; z++) for (int x = px - 1; x <= px + 1; x++)
            {
                if (x < 0 || z < 0 || x >= NHWorld.Chunks || z >= NHWorld.Chunks) continue; List<int> l = NHWorld.ChunkRoadSegs[z * NHWorld.Chunks + x]; if (l == null) continue;
                foreach (int id in l)
                {
                    if (id >> 16 == self) continue; NHWorld.Road R = NHWorld.Roads[id >> 16]; Vector3 q = R.p[id & 0xFFFF]; float d = R.width * .5f + r + 6f;
                    if ((q.x - p.x) * (q.x - p.x) + (q.z - p.z) * (q.z - p.z) < d * d) return true;
                }
            }
            return false;
        }

        private void Gantry(NHWorld.Road R, int i, float hw)
        {
            Vector3 p = R.p[i]; props.Set(NHWorld.Ground(p.x, p.z), Mathf.Atan2(R.dir[i].x, R.dir[i].z) * Mathf.Rad2Deg);
            for (int s = -1; s <= 1; s += 2) props.Box(NHMat.Solid, new Vector3(s * (hw + .6f), 3.8f, 0), new Vector3(.5f, 7.6f, .5f), NHCol.Grey);
            props.Box(NHMat.Solid, new Vector3(0, 7.4f, 0), new Vector3(hw * 2 + 1.6f, .5f, .6f), NHCol.Grey, true);
            for (int s = -1; s <= 1; s += 2)
            {
                NHMeshBuilder.SignUV(16 + (i / 60 + (s > 0 ? 1 : 0)) % 4, out Vector2 a, out Vector2 b); float x = s * hw * .5f, w = 3.4f; float f = s > 0 ? -1 : 1;   // sağ şerit akışına (–z'den gelen) bakar
                props.Box(NHMat.Solid, new Vector3(x, 6.7f, f * .5f), new Vector3(w * 2 + .3f, w + .3f, .12f), NHCol.Black, true);
                Vector3 P(float u, float v) => new Vector3(x - f * u * w, 6.7f + v * w * .5f, f * .6f);
                props.Quad(NHMat.Sign, P(-1, -1) , P(-1, 1), P(1, 1), P(1, -1), a, b);
            }
            props.Reset();
        }

        public void Tree(Vector3 p, float h, ref NHRng r, bool forest = false)
        {
            int va = (int)(Mathf.Abs(p.x * 7.3f + p.z * 3.1f)) % 4 + (forest ? 4 : 0); bool ready = NHBlend.Has("Agac_" + va); int[] mark = ready ? NHBlend.Mark(props) : null; NHCol leaf = NHCol.Leaf1;
            props.Lathe(NHMat.Solid, p - Vector3.up * .4f, new[] { new Vector2(h * .035f + .05f, 0), new Vector2(h * .022f + .03f, h * .55f) }, 5, NHCol.Trunk); int n = r.Int(2, 4);
            for (int k = 0; k < n; k++)
            {
                float s = h * r.Range(.2f, .3f); Vector3 o = new Vector3(r.Range(-.16f, .16f) * h, h * (.55f + .16f * k), r.Range(-.16f, .16f) * h);
                props.Ellipsoid(NHMat.Solid, p + o, new Vector3(s, s * .85f, s * 1.05f), 7, 4, leaf = (NHCol)((int)NHCol.Leaf1 + r.Int(0, 3)));
            }
            if (ready) { NHBlend.Cut(props, mark); Matrix4x4 k = props.M; props.Set(k * Matrix4x4.TRS(p, Quaternion.Euler(0, (p.x * 53 + p.z * 91) % 360, 0), Vector3.one * h)); NHBlend.Stamp(props, "Agac_" + va, leaf); props.Set(k); }
        }

        public void Palm(Vector3 p, float h, ref NHRng r)
        {
            props.Lathe(NHMat.Solid, p, new[] { new Vector2(.24f, 0), new Vector2(.15f, h) }, 6, NHCol.Trunk); Vector3 t = p + Vector3.up * h; float o = r.Range(0, 60);
            for (int k = 0; k < 8; k++)
            {
                float a = (o + k * 45f) * Mathf.Deg2Rad; Vector3 d = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a)), s = new Vector3(-d.z, 0, d.x) * .28f; Vector3 m1 = t + d * 1.3f + Vector3.up * .55f, m2 = t + d * 2.7f - Vector3.up * .5f;
                NHCol c = k % 2 == 0 ? NHCol.Leaf2 : NHCol.Leaf3;
                props.Quad(NHMat.Solid, t - s * .3f, m1 - s, m1 + s, t + s * .3f, c); props.Quad(NHMat.Solid, m1 - s, m2 - s * .2f, m2 + s * .2f, m1 + s, c);
                props.Quad(NHMat.Solid, t + s * .3f, m1 + s, m1 - s, t - s * .3f, c); props.Quad(NHMat.Solid, m1 + s, m2 + s * .2f, m2 - s * .2f, m1 - s, c);
            }
        }

        private void Forest()
        {
            NHRng r = NHRng.At(cx, cz, 77);
            for (int k = 0; k < 330; k++) { float x = X0 + r.Value * 250f, z = Z0 + r.Value * 250f, h = r.Range(6f, 13f); if (TreeOk(x, z)) Tree(NHWorld.Ground(x, z), h, ref r, true); }
        }

        private void CoastProps()
        {
            NHRng r = NHRng.At(cx, cz, 78);
            for (int k = 0; k < 420; k++)   // kıyı tahkimat kayaları
            {
                float x = X0 + r.Value * 250f, z = Z0 + r.Value * 250f, c = NHWorld.Sample(NHWorld.Coast, x, z); if (c < -6f || c > 4f) continue;
                float s = r.Range(.7f, 2f); props.Ellipsoid(NHMat.Solid, NHWorld.Ground(x, z, s * .2f), new Vector3(s, s * .7f, s * 1.2f), 5, 3, r.Chance(.5f) ? NHCol.Stone : NHCol.Grey);
            }
        }
    }
}
