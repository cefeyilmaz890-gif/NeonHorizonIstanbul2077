using System.Collections.Generic;
using UnityEngine;

namespace NeonHorizon
{
    /// <summary>Bir 250x250 m chunk'ın tüm geometrisi. Build() arka plan thread'inde çalışır.</summary>
    public partial class NHChunkData
    {
        public struct L { public Vector3 p; public Color c; public float r, i; }
        public int cx, cz;
        public readonly NHMeshBuilder main = new NHMeshBuilder(), props = new NHMeshBuilder(), far = new NHMeshBuilder();
        public readonly NHCollision col = NHPaket.CarpAl();
        /// <summary>Paketle() sonrası sahneye alınacak hazır veriler; üretim listeleri havuza dönmüştür.</summary>
        public NHPaket pMain, pProps, pCol; public readonly List<NHPark> parks = new List<NHPark>(); private int parkNo;
        public NHChunkData Paketle() { pMain = NHPaket.Yap(main); pProps = NHPaket.Yap(props); pCol = NHPaket.Yap(col); foreach (NHPark a in parks) for (int i = 0; i < a.parca.Count; i++) { Vector3Int q = a.parca[i]; q.y += pProps.Bas((NHMat)q.x); a.parca[i] = q; } return this; }
        private readonly int[] once = new int[(int)NHMat.Count];
        public void Bosalt() { pMain?.Bosalt(); pProps?.Bosalt(); pCol?.Bosalt(); }
        public readonly List<L> lights = new List<L>(); public readonly List<Vector3> kiosks = new List<Vector3>();
        public bool hasLand;

        private float X0 => cx * NHWorld.ChunkSize - NHWorld.Half;
        private float Z0 => cz * NHWorld.ChunkSize - NHWorld.Half;

        private int C => cz * NHWorld.Chunks + cx;
        private bool Mine(float x, float z) => x >= X0 && z >= Z0 && x < X0 + 250f && z < Z0 + 250f;
        private static Vector3 Up(float x, float z) => new Vector3(NHWorld.HeightAt(x - 5, z) - NHWorld.HeightAt(x + 5, z), 10f, NHWorld.HeightAt(x, z - 5) - NHWorld.HeightAt(x, z + 5)).normalized;

        // ------------------------------------------------------------ UZAK LOD
        public static NHChunkData BuildFar(int cx, int cz)
        {
            NHChunkData d = new NHChunkData { cx = cx, cz = cz }; d.Terrain(d.far, NHMat.TerrainFar, 5, false); if (!d.hasLand) return d;
            for (int b = NHWorld.Bld0[d.C]; b < NHWorld.Bld0[d.C + 1]; b++) NHCity.Far(d.far, b);
            foreach (NHWorld.Edge e in d.Roads()) if (e.bridge) d.Bridge(d.far, e, false);
            NHRng r = NHRng.At(cx, cz, 91);
            for (int k = 0; k < 90; k++)   // uzak orman silüeti
            {
                float x = d.X0 + r.Value * 250f, z = d.Z0 + r.Value * 250f, h = r.Range(7, 13); if (!TreeOk(x, z)) continue;
                d.far.Lathe(NHMat.Solid, NHWorld.Ground(x, z, -1f), new[] { new Vector2(h * .5f, 0), new Vector2(h * .42f, h * .55f), new Vector2(.01f, h) }, 5, (NHCol)((int)NHCol.Leaf1 + r.Int(0, 3)));
            }
            return d;
        }
        private IEnumerable<NHWorld.Edge> Roads() { List<int> l = NHWorld.ChunkEdges[C]; if (l != null) foreach (int i in l) yield return NHWorld.Edges[i]; }
        private static bool TreeOk(float x, float z) => NHWorld.CoverAt(x, z) == 3 && NHWorld.Sample(NHWorld.Coast, x, z) > 12f && NHWorld.Sample(NHWorld.MajorDist, x, z) > 4f && !NHWorld.InReserve(x, z, 8f);

        // ------------------------------------------------------------ YAKIN LOD
        private static readonly Unity.Profiling.ProfilerMarker[] asama = System.Array.ConvertAll(new[] { "Arazi", "Ortu", "Yol", "Bina", "Dekor", "Yesil", "Paket" }, x => new Unity.Profiling.ProfilerMarker("NH U" + x)); public static Unity.Profiling.ProfilerMarker.AutoScope Olc(int k) => asama[k].Auto();
        public static NHChunkData BuildNear(int cx, int cz)
        {
            NHChunkData d = new NHChunkData { cx = cx, cz = cz }; d.main.havuz = 0; d.props.havuz = (int)NHMat.Count; using (Olc(0)) d.Terrain(d.main, NHMat.Terrain, 1, true); if (!d.hasLand) return d;
            using (Olc(1)) { d.Drape(0, NHMat.Street, NHWorld.StreetY, true); d.Drape(1, NHMat.Pave, NHWorld.PadY, true); d.Drape(2, NHMat.Street, NHWorld.StreetY - .02f, true); d.Drape(3, NHMat.Paint, .1f, false); d.CurbLines(); }
            using (Olc(2)) foreach (NHWorld.Edge e in d.Roads()) { if (e.bridge) d.Bridge(d.main, e, true); d.Paint(e); if (NHPazar.Var(e)) { for (float t = e.ta + 9; t < e.len - e.tb - 5; t += 13) { Vector3 q = d.On(e, t, 0, 3.1f); if (d.Mine(q.x, q.z)) d.lights.Add(new L { p = q, c = new Color(1f, .82f, .58f), r = 12, i = 2.2f }); } continue; } d.Furniture(e); d.Refuj(e); d.Babalar(e); d.Oklar(e); }
            d.Signals(); using (Olc(3)) for (int b = NHWorld.Bld0[d.C]; b < NHWorld.Bld0[d.C + 1]; b++) NHCity.Near(d.main, d.props, d.col, d.lights, b);
            using (Olc(4)) for (int i = 0; i < NHWorld.Decors.Length; i++) { NHWorld.Dec q = NHWorld.Decors[i]; if (!d.Mine(q.c.x, q.c.y)) continue; if (q.kind == 5) d.Industry(q, i); else if (q.kind >= 8) d.Peyzaj(q, i); else if (q.kind >= 6) d.Pitch(q); else d.Decor(q, i); }
            using (Olc(5)) { d.Green(); d.CoastProps(); } return d;
        }

        // ------------------------------------------------------------ ARAZİYE ÖRTÜLEN KATMAN
        /// <summary>Katman üçgenlerini 10 m'lik arazi üçgenlerine keser; böylece yüzey araziyle birebir oturur.</summary>
        private void Drape(int layer, NHMat mat, float up, bool collide)
        {
            NHWorld.Layer L = NHWorld.Layers[layer]; int v0 = L.v0[C], i0 = L.i0[C], i1 = L.i0[C + 1]; if (i1 == i0) return; NHMeshBuilder.Sub s = main.Get(mat); Vector2[] a = new Vector2[16], b = new Vector2[16], c = new Vector2[16];
            Color32 wh = new Color32(255, 255, 255, 255); Vector2 pal = NHMeshBuilder.Pal(NHCol.Cyan);
            void Emit(Vector2[] p, int n)
            {
                if (n < 3) return; if (layer == 1 && NHPeyzaj.Bahcede(X0 + (p[0].x + p[1].x + p[2].x) / 3, Z0 + (p[0].y + p[1].y + p[2].y) / 3)) return; float ar = 0; for (int k = 1; k < n - 1; k++) ar += Mathf.Abs((p[k].x - p[0].x) * (p[k + 1].y - p[0].y) - (p[k].y - p[0].y) * (p[k + 1].x - p[0].x)); if (ar < .004f) return;
                int st = s.v.Count, cs = col.v.Count; for (int k = 0; k < n; k++) { float x = X0 + p[k].x, z = Z0 + p[k].y; Vector3 g = NHWorld.Ground(x, z, up); main.Vert(s, g, Up(x, z), mat == NHMat.Pave ? new Vector2(x, z) / 4f : mat == NHMat.Paint ? pal : new Vector2(.36f, .3f), Vector3.right, wh); if (collide) col.v.Add(g); }
                for (int k = 1; k < n - 1; k++) { s.i.Add(st); s.i.Add(st + k); s.i.Add(st + k + 1); if (collide) { col.i.Add(cs); col.i.Add(cs + k); col.i.Add(cs + k + 1); } }
            }
            // f(p) = p.x*nx + p.y*ny - d >= 0 tarafı kalır
            int Clip(Vector2[] p, int n, Vector2[] o, float nx, float ny, float d)
            {
                int m = 0; for (int k = 0; k < n; k++) { Vector2 u = p[k], w = p[(k + 1) % n]; float fu = u.x * nx + u.y * ny - d, fw = w.x * nx + w.y * ny - d; if (fu >= 0) o[m++] = u; if (fu >= 0 != fw >= 0) o[m++] = Vector2.Lerp(u, w, fu / (fu - fw)); } return m;
            }
            for (int q = i0; q < i1; q += 3)
            {
                Vector2 P(int k) { int w = (v0 + L.i[q + k]) * 2; return new Vector2(L.v[w] * .01f, L.v[w + 1] * .01f); } Vector2 A = P(0), B = P(1), D = P(2);
                int x0 = Mathf.Clamp((int)(Mathf.Min(A.x, Mathf.Min(B.x, D.x)) / 10f), 0, 24), x1 = Mathf.Clamp((int)(Mathf.Max(A.x, Mathf.Max(B.x, D.x)) / 10f), 0, 24), z0 = Mathf.Clamp((int)(Mathf.Min(A.y, Mathf.Min(B.y, D.y)) / 10f), 0, 24), z1 = Mathf.Clamp((int)(Mathf.Max(A.y, Mathf.Max(B.y, D.y)) / 10f), 0, 24);
                for (int z = z0; z <= z1; z++) for (int x = x0; x <= x1; x++)
                {
                    a[0] = A; a[1] = B; a[2] = D; int n = 3; if (x0 != x1) { n = Clip(a, n, b, 1, 0, x * 10f); n = Clip(b, n, a, -1, 0, -(x + 1) * 10f); } if (z0 != z1 && n > 2) { n = Clip(a, n, b, 0, 1, z * 10f); n = Clip(b, n, a, 0, -1, -(z + 1) * 10f); } if (n < 3) continue;
                    float dg = (x + z + 1) * 10f; Emit(c, Clip(a, n, c, -1, -1, -dg)); Emit(c, Clip(a, n, c, 1, 1, dg));
                }
            }
        }
        private void CurbLines()
        {
            for (int k = NHWorld.Curb0[C]; k < NHWorld.Curb0[C + 1]; k++) { ushort[] c = NHWorld.Curbs; float ax = X0 + c[k * 4] * .01f, az = Z0 + c[k * 4 + 1] * .01f, bx = X0 + c[k * 4 + 2] * .01f, bz = Z0 + c[k * 4 + 3] * .01f; main.Quad(NHMat.Solid, NHWorld.Ground(bx, bz, -.05f), NHWorld.Ground(bx, bz, NHWorld.PadY + .01f), NHWorld.Ground(ax, az, NHWorld.PadY + .01f), NHWorld.Ground(ax, az, -.05f), NHCol.Grey); Vector3 ic = new Vector3(bz - az, 0, ax - bx).normalized * .2f; const float ty = NHWorld.PadY + .012f; main.Quad(NHMat.Solid, NHWorld.Ground(bx, bz, ty), NHWorld.Ground(bx + ic.x, bz + ic.z, ty), NHWorld.Ground(ax + ic.x, az + ic.z, ty), NHWorld.Ground(ax, az, ty), NHCol.Concrete); }
        }

        // ------------------------------------------------------------ KÖPRÜ
        private void Bridge(NHMeshBuilder m, NHWorld.Edge e, bool near)
        {
            int n = Mathf.Max(1, Mathf.CeilToInt(e.len / (near ? 8f : 24f))); float hw = e.w * .5f + (e.cls < 5 ? .5f : .1f); NHCol wall = NHCol.Concrete;
            for (int k = 0; k < n; k++)
            {
                Vector3 a = e.At(e.len * k / n, out Vector3 da), b = e.At(e.len * (k + 1) / n, out Vector3 db); if (!Mine((a.x + b.x) * .5f, (a.z + b.z) * .5f)) continue; Vector3 ra = new Vector3(da.z, 0, -da.x).normalized * hw, rb = new Vector3(db.z, 0, -db.x).normalized * hw, up = Vector3.up * NHWorld.StreetY, dn = Vector3.down * 1.1f;
                Vector3 A = a - ra + up, B = b - rb + up, D = b + rb + up, E = a + ra + up; m.Quad(near ? NHMat.Street : NHMat.Concrete, A, B, D, E, new Vector2(.36f, .3f), new Vector2(.36f, .3f)); m.Quad(NHMat.Solid, E + dn, D + dn, B + dn, A + dn, wall); m.Quad(NHMat.Solid, E + dn, E, D, D + dn, wall); m.Quad(NHMat.Solid, B + dn, B, A, A + dn, wall);
                if (near) { col.Quad(A, B, D, E); Vector3 h = Vector3.up * 1f; foreach (int s in new[] { -1, 1 }) { Vector3 p = a + ra * s + up, q = b + rb * s + up, ia = -ra.normalized * s * .25f, ib = -rb.normalized * s * .25f; m.Quad(NHMat.Solid, p, p + h, q + h, q, wall); m.Quad(NHMat.Solid, q, q + h, p + h, p, wall); m.Quad(NHMat.Solid, q + ib, q + ib + h, p + ia + h, p + ia, wall); m.Quad(NHMat.Solid, p + ia, p + ia + h, q + ib + h, q + ib, wall); m.Quad(NHMat.Solid, p + h, q + h, q + ib + h, p + ia + h, NHCol.LightGrey); m.Quad(NHMat.Solid, p + ia + h, q + ib + h, q + h, p + h, NHCol.LightGrey); col.Quad(p, p + h, q + h, q); col.Quad(q, q + h, p + h, p); } }
                float gy = NHWorld.HeightAt(a.x, a.z); if (k > 0 && k % (near ? 3 : 1) == 0 && a.y - gy > 3.2f && NHWorld.Sample(NHWorld.MajorDist, a.x, a.z) > 1.2f) { m.Cylinder(NHMat.Solid, new Vector3(a.x, gy - 1f, a.z), 1f, 1f, a.y - gy - .1f, near ? 10 : 5, wall); if (near) col.Box(Matrix4x4.identity, new Vector3(a.x, (a.y + gy) * .5f - 1, a.z), new Vector3(1.7f, a.y - gy, 1.7f)); }
            }
        }

        // ------------------------------------------------------------ ŞERİT ÇİZGİLERİ
        private Vector3 On(NHWorld.Edge e, float t, float off, float up) { Vector3 p = e.At(Mathf.Clamp(t, 0, e.len), out Vector3 d); Vector3 r = new Vector3(d.z, 0, -d.x).normalized; p += r * off; if (e.bridge) p.y += up; else p.y = NHWorld.HeightAt(p.x, p.z) + up; return p; }
        private void Stripe(NHWorld.Edge e, float off, float w, float dash, float gap, NHCol c)
        {
            float t0 = e.ta + .5f, t1 = e.len - e.tb - .5f; const float y = NHWorld.StreetY + .022f; float step = gap > 0 ? dash + gap : 4f;
            for (float t = t0; t < t1 - .4f; t += step) { float q = Mathf.Min(t1, t + (gap > 0 ? dash : 4f)); Vector3 m = On(e, (t + q) * .5f, off, 0); if (!Mine(m.x, m.z) || NHWorld.InReserve(m.x, m.z, -1)) continue; main.Quad(NHMat.Solid, On(e, t, off - w, y), On(e, q, off - w, y), On(e, q, off + w, y), On(e, t, off + w, y), c); }
        }
        private void Paint(NHWorld.Edge e)
        {
            if (e.cls > 4 || e.len - e.ta - e.tb < 5f) return; float hw = e.w * .5f; int n = e.lanes; NHYol.Pay(e, out float mar, out float sag); float lw = (e.w - mar - sag) / n;
            if (e.cls < 4 || e.w > 7.6f) for (int k = 1; k < n; k++) { bool mid = !e.one && k * 2 == n; if (mid && e.cls < 3) { Stripe(e, -.14f, .06f, 4, 0, NHCol.White); Stripe(e, .14f, .06f, 4, 0, NHCol.White); } else Stripe(e, -hw + mar + lw * k, .065f, 3f, e.cls == 0 ? 7f : 4f, NHCol.White); }
            if (e.cls < 2) { Stripe(e, -hw + .4f, .07f, 4, 0, NHCol.White); Stripe(e, sag > 1 ? hw - sag + .1f : hw - .4f, sag > 1 ? .1f : .07f, 4, 0, NHCol.White); }
            // Emniyet şeridi: çizginin dışında kedi gözleri
            if (sag > 1 && !e.bridge) for (float t = e.ta + 3; t < e.len - e.tb - 2; t += 12) { Vector3 p = On(e, t, hw - sag + .34f, NHWorld.StreetY + .02f), q = On(e, t + .14f, hw - sag + .34f, NHWorld.StreetY + .02f); if (!Mine(p.x, p.z) || Busy(e, p)) continue; Vector3 f = (q - p).normalized * .06f, y = new Vector3(f.z, 0, -f.x), u = Vector3.up * .035f; main.Quad(NHMat.Neon, p - y - f, p - y * .8f + u, p + y * .8f + u, p + y - f, NHCol.Amber); }
            if (e.cls == 0 || e.link || e.bridge || e.round) return;
            for (int z = 0; z < 2; z++)   // yaya geçidi + dur çizgisi
            {
                int node = z == 0 ? e.a : e.b; bool sig = NHWorld.Signal[node] != 0; if (NHWorld.NodeEdges[node].Length < 3 || !sig && e.cls != 3 && e.cls != 2) continue; float t = z == 0 ? e.ta + .8f : e.len - e.tb - .8f, s = z == 0 ? 1 : -1; if (e.len - e.ta - e.tb < 14f) continue; Vector3 c = On(e, t, 0, 0); if (!Mine(c.x, c.z)) continue; const float y = NHWorld.StreetY + .024f;
                for (float o = -hw + .5f; o < hw - .4f; o += 1f) { Vector3 a0 = On(e, t, o - .25f, y), a1 = On(e, t + s * 3f, o - .25f, y), a2 = On(e, t + s * 3f, o + .25f, y), a3 = On(e, t, o + .25f, y); if (s > 0) main.Quad(NHMat.Solid, a0, a1, a2, a3, NHCol.White); else main.Quad(NHMat.Solid, a3, a2, a1, a0, NHCol.White); }
                float l = e.one ? -hw + .3f : z == 0 ? -hw + .3f : .1f, r = e.one ? hw - .3f : z == 0 ? -.1f : hw - .3f; if (e.one && z == 0) continue; Vector3 p0 = On(e, t + s * 4f, l, y), p1 = On(e, t + s * 4.4f, l, y), p2 = On(e, t + s * 4.4f, r, y), p3 = On(e, t + s * 4f, r, y); if (s > 0) main.Quad(NHMat.Solid, p0, p1, p2, p3, NHCol.White); else main.Quad(NHMat.Solid, p3, p2, p1, p0, NHCol.White);
            }
        }

        // ------------------------------------------------------------ LAMBA, BARİYER, AĞAÇ, PARK ETMİŞ ARAÇ
        private void Furniture(NHWorld.Edge e)
        {
            NHRng r = new NHRng(e.id * 7 + 3); float hw = e.w * .5f, t0 = e.ta + 3, t1 = e.len - e.tb - 3; if (e.cls == 5 || t1 - t0 < 6f) return; NHYol.Ara(e, out float r0, out float r1); bool refuj = r1 - r0 > 16f; bool Ortada(float t) => refuj && t > r0 && t < r1 && (NHYol.Ince(e) || NHYol.Bosluk(e, t) > -50); int ad = Caddenin(e), tur = new[] { 0, 1, 2, 3, 7 }[ad / 3 % 5]; float boyu = 4.2f + ad % 7 * .2f; Vector3 mid = e.Mid; int wl = NHMapData.Wealth(NHWorld.DistrictAt(mid.x, mid.z)); bool dark = wl < 0 && e.cls == 4 && r.Chance(.5f);   // fakir semtte sokakların yarısı karanlık
            if (e.cls == 0 && !e.bridge)
                for (float t = e.ta; t < e.len - e.tb - 1; t += 8f) for (int s = -1; s <= 1; s += 2)
                {
                    float q = Mathf.Min(e.len - e.tb, t + 8f), o = s * (hw + .15f); if (s < 0 && NHYol.Bosluk(e, (t + q) * .5f) > -50 && t >= r0 - 2 && q <= r1 + 2) continue; Vector3 a = On(e, t, o, 0), b = On(e, q, o, 0), m = (a + b) * .5f; if (!Mine(m.x, m.z) || Busy(e, a) || Busy(e, b) || Busy(e, m)) continue; Vector3 u = Vector3.up * .95f, n = Vector3.Cross(Vector3.up, (b - a).normalized) * .16f;
                    main.Quad(NHMat.Solid, a + n, a + n + u, b + n + u, b + n, NHCol.Concrete); main.Quad(NHMat.Solid, b - n, b - n + u, a - n + u, a - n, NHCol.Concrete); main.Quad(NHMat.Solid, a - n + u, b - n + u, b + n + u, a + n + u, NHCol.LightGrey); main.Quad(NHMat.Solid, b + n, b + n + u, a + n + u, a + n, NHCol.Concrete); main.Quad(NHMat.Solid, a - n, a - n + u, b - n + u, b - n, NHCol.Concrete); col.Quad(a, a + u, b + u, b); col.Quad(b, b + u, a + u, a);
                    if (NHYol.Otoban(e)) { Vector3 g = -s * 1.06f * n, y0 = Vector3.up * .74f, y1 = Vector3.up * .8f; if (s > 0) main.Quad(NHMat.Neon, b + g + y0, b + g + y1, a + g + y1, a + g + y0, NHCol.Cyan); else main.Quad(NHMat.Neon, a + g + y0, a + g + y1, b + g + y1, b + g + y0, NHCol.Cyan); }
                }
            if (e.cls != 6 || e.w > 4) { float gap = e.cls == 0 ? 44 : e.cls == 6 ? 26 : e.cls < 3 ? 30 : 34; int k = 0; for (float t = t0 + r.Range(1, 8); t < t1; t += gap, k++) { float s = k % 2 == 0 ? 1 : -1; if (e.one && e.cls < 3) s = 1; if (e.cls > 0 && e.cls < 4 && Ortada(t)) continue; Vector3 p = On(e, t, s * (hw + .55f), 0); if (!Mine(p.x, p.z) || !e.bridge && Busy(e, p)) continue; e.At(t, out Vector3 d); Vector3 R = new Vector3(d.z, 0, -d.x).normalized; bool big = e.cls < 3; Lamp(p, -R * s, big ? (e.cls == 0 ? 11 : 8.5f) : e.cls == 6 ? 4f : 6.2f, e.cls == 0 ? 3.5f : big ? 2.6f : e.cls == 6 ? .5f : 1.7f, e.cls < 2 ? NHCol.Amber : wl != 0 || r.Chance(.8f) ? (wl < 0 ? NHCol.Amber : NHCol.WarmWhite) : NHCity.NeonCol(ref r), big ? 5f : wl < 0 ? 1.8f : 3.4f, dark || wl < 0 && k % 2 == 1 && e.cls == 4); } }
            if (e.bridge || e.Walk <= 0) return; Vector2 sp = NHWorld.ToWorld(NHMapData.LM_SPAWN);
            int sira = 0; for (float t = t0 + 6; t < t1 - 4; t += 6.6f, sira++) for (int s = -1; s <= 1; s += 2)
            {
                float v = r.Value, w = r.Value; if (s < 0 && NHYol.Bosluk(e, t) > -50) continue; Vector3 p = On(e, t, s * (hw + .15f), 0); if (!Mine(p.x, p.z)) continue; e.At(t, out Vector3 d); Vector3 R = new Vector3(d.z, 0, -d.x).normalized;
                if (e.cls >= 3 && v < (e.cls == 4 ? .3f : .16f))   // İstanbul usulü: iki tekeri kaldırımda
                {
                    if ((p - NHYapi.TombiliP).sqrMagnitude < 49f || NHKiraat.Onunde(p) || (new Vector2(p.x, p.z) - sp).sqrMagnitude < 900f || Busy(e, p) || Busy(e, p + d * 2.4f) || Busy(e, p - d * 2.4f)) continue; Vector3 f = NHWorld.Ground(p.x + d.x, p.z + d.z) - NHWorld.Ground(p.x - d.x, p.z - d.z); if (s < 0 && !e.one) f = -f; if (f.sqrMagnitude < .01f) continue; Matrix4x4 mt = Matrix4x4.TRS(NHWorld.Ground(p.x, p.z, NHWorld.StreetY + .05f), Quaternion.LookRotation(f.normalized, Vector3.up), Vector3.one); int ct = NHModels.Tur(r.Int(0, 20)); NHCol cp = NHModels.RandomPaint(ref r); int key = C * 1000 + parkNo++; if (NHPark.Alindi(key)) continue;
                    for (int m = 0; m < once.Length; m++) once[m] = props.subs[m] == null ? 0 : props.subs[m].i.Count; props.Set(mt); NHModels.Car(props, ct, cp, false, true); props.Reset();
                    NHPark a = new NHPark { p = mt.GetColumn(3), q = mt.rotation, type = ct, paint = cp, key = key }; for (int m = 0; m < once.Length; m++) if (props.subs[m] != null && props.subs[m].i.Count > once[m]) a.parca.Add(new Vector3Int(m, once[m], props.subs[m].i.Count - once[m])); parks.Add(a); continue;
                }
                Vector3 q = p + R * s * .75f; if (NHWorld.Sample(NHWorld.MajorDist, q.x, q.z) < .4f || InBld(q.x, q.z, 1.2f) || NHWorld.InReserve(q.x, q.z, -3)) continue; q.y = NHWorld.HeightAt(q.x, q.z) + NHWorld.PadY;
                if (e.cls < 3 ? sira % 2 == 0 : e.cls == 3 ? sira % 3 == 0 : v > .76f) KaldirimAgaci(q, d.normalized, boyu * (e.cls > 3 ? .72f : 1), tur); else if (e.cls < 4 ? sira % 4 == 1 : w < .05f) CaddeEsya(q, d.normalized, R, s, e.cls > 3 ? 1 : (sira / 4 + ad + (s > 0 ? 2 : 0)) % 4);
                else if (w > .965f && e.cls < 4) { Vector3 g = p + R * s * 1.9f; if (!InBld(g.x, g.z, 1.6f) && NHWorld.Sample(NHWorld.MajorDist, g.x, g.z) > 1.3f) Kiosk(NHWorld.Ground(g.x, g.z, NHWorld.PadY), NHCity.Yaw(new Vector2(d.x, d.z)) + (s > 0 ? 0 : 180), ref r); }
            }
        }
        /// <summary>Nokta başka bir (köprü olmayan) yolun üstünde mi?</summary>
        private bool Busy(NHWorld.Edge self, Vector3 p)
        {
            List<int> yl = NHWorld.ChunkEdges[C]; if (yl != null) foreach (int yi in yl) { NHWorld.Edge e = NHWorld.Edges[yi]; if (e == self || e.bridge || e.cls == 6) continue; float w = e.w * .5f + .7f; for (int k = 0; k < e.p.Length - 1; k++) { Vector3 a = e.p[k], b = e.p[k + 1]; float dx = b.x - a.x, dz = b.z - a.z, t = Mathf.Clamp01(((p.x - a.x) * dx + (p.z - a.z) * dz) / Mathf.Max(1e-4f, dx * dx + dz * dz)), ex = a.x + dx * t - p.x, ez = a.z + dz * t - p.z; if (ex * ex + ez * ez < w * w) return true; } }
            return false;
        }
        public static bool InBld(float x, float z, float margin)
        {
            int px = NHWorld.ChunkOf(x), pz = NHWorld.ChunkOf(z); if (px < 0 || pz < 0 || px > 39 || pz > 39) return false; int c = pz * 40 + px;
            for (int i = NHWorld.Bld0[c]; i < NHWorld.Bld0[c + 1]; i++)
            {
                NHWorld.Bld b = NHWorld.Blds[i]; float lx = x - b.p.x, lz = z - b.p.z; if (Mathf.Abs(lx) > 90 || Mathf.Abs(lz) > 90) continue; int n = NHWorld.BRing[b.r0]; bool ins = false; float best = 1e9f;
                for (int k = 0, j = n - 1; k < n; j = k++) { float ax = NHWorld.BV[(b.v0 + k) * 2] * .01f, az = NHWorld.BV[(b.v0 + k) * 2 + 1] * .01f, bx = NHWorld.BV[(b.v0 + j) * 2] * .01f, bz = NHWorld.BV[(b.v0 + j) * 2 + 1] * .01f; if (az > lz != bz > lz && lx < (bx - ax) * (lz - az) / (bz - az) + ax) ins = !ins; float dx = bx - ax, dz = bz - az, t = Mathf.Clamp01(((lx - ax) * dx + (lz - az) * dz) / Mathf.Max(1e-4f, dx * dx + dz * dz)); best = Mathf.Min(best, (ax + dx * t - lx) * (ax + dx * t - lx) + (az + dz * t - lz) * (az + dz * t - lz)); }
                if (ins || best < margin * margin) return true;
            }
            return false;
        }
        private void Signals()
        {
            foreach (NHWorld.Edge e in Roads()) for (int z = 0; z < 2; z++)
            {
                int n = z == 0 ? e.a : e.b; if (NHWorld.Signal[n] == 0 || e.cls > 4 || e.one && z == 0) continue; float t = z == 0 ? e.ta + 5f : e.len - e.tb - 5f; if (t < 0 || t > e.len) continue; e.At(t, out Vector3 d); if (z == 1) d = -d;   // d: kavşaktan dışarı
                Vector3 p = On(e, t, (z == 0 ? -1 : 1) * (e.w * .5f + .5f), 0); if (!Mine(p.x, p.z)) continue; NHMat m = NHWorld.SignalAxis(e, n) ? NHMat.SignalA : NHMat.SignalB; props.Set(p, Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg); bool arm = e.cls < 3 && e.w > 9;
                props.Box(NHMat.Solid, new Vector3(0, arm ? 2.9f : 2.1f, 0), new Vector3(.16f, arm ? 5.8f : 4.2f, .16f), NHCol.DarkGrey); void Head(float x, float y) { props.Box(NHMat.Solid, new Vector3(x, y, .1f), new Vector3(.42f, .95f, .3f), NHCol.Black, true); props.Quad(m, new Vector3(x + .15f, y - .4f, .27f), new Vector3(x + .15f, y + .4f, .27f), new Vector3(x - .15f, y + .4f, .27f), new Vector3(x - .15f, y - .4f, .27f), Vector2.zero, Vector2.one); } Head(0, 3.6f); if (arm) { props.Beam(NHMat.Solid, new Vector3(0, 5.7f, 0), new Vector3(4.4f, 5.9f, 0), .13f, NHCol.DarkGrey); Head(4.2f, 5.5f); } int hs = Mathf.Abs(n * 31 + z * 17 + e.cls * 7); if (hs % 5 < 3) { int sk = hs / 5 % NHMeshBuilder.SeritSay; Vector3 pc = arm ? new Vector3(2, 5.05f, 0) : new Vector3(0, 2.62f, 0); float pw = arm ? 2.7f : 1.5f; props.Box(NHMat.Solid, pc, new Vector3(pw + .1f, pw / 3 + .1f, .1f), NHCol.Black, true); props.Serit(sk, pc, pw, true); props.Serit((sk + 7) % NHMeshBuilder.SeritSay, pc, pw, false); } props.Reset();
            }
        }

        // ------------------------------------------------------------ YEŞİL ALAN
        private void Green()
        {
            NHRng r = NHRng.At(cx, cz, 77); List<int> l = NHWorld.ChunkTrees[C]; if (l != null) foreach (int i in l) { Vector2 p = NHWorld.Trees[i]; if (NHWorld.Sample(NHWorld.MajorDist, p.x, p.y) > .5f && !NHWorld.InReserve(p.x, p.y, 1)) Tree(NHWorld.Ground(p.x, p.y), r.Range(5f, 9f), ref r); }
            for (int k = 0; k < 420; k++)
            {
                float x = X0 + r.Value * 250f, z = Z0 + r.Value * 250f, h = r.Range(5.5f, 12f), v = r.Value; int c = NHWorld.CoverAt(x, z); if (c == 3 ? v > .8f : c == 2 || c == 5 ? v > .3f : c != 0 || v > .1f) continue; if (NHWorld.Sample(NHWorld.Coast, x, z) < 12f || NHWorld.Sample(NHWorld.MajorDist, x, z) < 3.6f || NHWorld.InReserve(x, z, 4) || InBld(x, z, 3)) continue;
                bool dec = false; foreach (NHWorld.Dec q in NHWorld.Decors) if ((q.c - new Vector2(x, z)).sqrMagnitude < (q.h.magnitude + 3) * (q.h.magnitude + 3)) { dec = true; break; } if (!dec) Tree(NHWorld.Ground(x, z), h, ref r, c == 3);
            }
        }
        private void Pitch(NHWorld.Dec q)
        {
            props.Set(NHWorld.Ground(q.c.x, q.c.y, .12f), q.yaw); float x = q.h.x - .5f, z = q.h.y - .5f; void B(NHMat m, Vector3 c, Vector3 s, NHCol k, bool solid = false) { props.Box(m, c, s, k, true); if (solid) col.Box(props.M, c, s); } bool ten = q.kind == 7;
            B(NHMat.Solid, new Vector3(0, -.3f, 0), new Vector3(x * 2, .7f, z * 2), ten ? NHCol.Rust : NHCol.Green); foreach (int s in new[] { -1, 1 }) { B(NHMat.Solid, new Vector3(s * (x - .8f), .06f, 0), new Vector3(.1f, .02f, z * 2 - 1.6f), NHCol.White); B(NHMat.Solid, new Vector3(0, .06f, s * (z - .8f)), new Vector3(x * 2 - 1.6f, .02f, .1f), NHCol.White); for (float t = -z; t <= z + .1f; t += Mathf.Max(3f, z / 5)) B(NHMat.Solid, new Vector3(s * x, 2f, t), new Vector3(.08f, 4f, .08f), NHCol.Grey); B(NHMat.Solid, new Vector3(s * x, 4f, 0), new Vector3(.06f, .06f, z * 2), NHCol.Grey); if (!ten) { foreach (int o in new[] { -1, 1 }) B(NHMat.Solid, new Vector3(o * 1.8f, 1f, s * (z - .9f)), new Vector3(.1f, 2f, .1f), NHCol.White, true); B(NHMat.Solid, new Vector3(0, 2f, s * (z - .9f)), new Vector3(3.7f, .1f, .1f), NHCol.White); } }
            B(NHMat.Solid, new Vector3(0, .06f, 0), new Vector3(x * 2 - 1.6f, .02f, .1f), NHCol.White); if (ten) B(NHMat.Solid, new Vector3(0, .5f, 0), new Vector3(x * 1.6f, .95f, .05f), NHCol.LightGrey, true); props.Reset(); lights.Add(new L { p = NHWorld.Ground(q.c.x, q.c.y, 7), c = new Color(.85f, .92f, 1f), r = 28, i = 8 });
        }
        public static Matrix4x4 DecorMatrix(NHWorld.Dec q) => Matrix4x4.TRS(new Vector3(q.c.x, 0, q.c.y), Quaternion.Euler(0, q.yaw, 0), Vector3.one);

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

        private void Lamp(Vector3 p, Vector3 toRoad, float h, float arm, NHCol c, float power, bool dead = false)
        {
            if (h < 4.5f)   // park feneri
            {
                props.Lathe(NHMat.Solid, p, new[] { new Vector2(.17f, 0), new Vector2(.15f, .2f), new Vector2(.06f, .35f), new Vector2(.05f, h - .5f), new Vector2(.17f, h - .45f) }, 6, NHCol.DarkGrey); props.Cylinder(dead ? NHMat.Solid : NHMat.Lamp, p + Vector3.up * (h - .45f), .13f, .17f, .4f, 6, dead ? NHCol.Grey : c); props.Lathe(NHMat.Solid, p + Vector3.up * (h - .05f), new[] { new Vector2(.27f, 0), new Vector2(0, .16f) }, 6, NHCol.DarkGrey); if (dead) return;
                Color kf = NHCity.ToColor(c), gf = kf * .5f; gf.a = 1; props.GroundGlow(NHWorld.Ground(p.x, p.z, .34f), h * .95f, gf); lights.Add(new L { p = p + Vector3.up * (h - .5f) + toRoad * .4f, c = kf, r = h * 2.6f, i = power }); return;
            }
            props.Lathe(NHMat.Solid, p, new[] { new Vector2(.19f, 0), new Vector2(.17f, .28f), new Vector2(.1f, .45f), new Vector2(.055f, h) }, 6, NHCol.DarkGrey); Vector3 b = p + Vector3.up * (h - .45f);
            if (dead) { Vector3 u = b + toRoad * arm + Vector3.up * .4f; props.Beam(NHMat.Solid, b, u, .08f, NHCol.DarkGrey); props.Box(NHMat.Solid, u, new Vector3(.4f, .09f, .4f), NHCol.Black, true); return; }
            Kol(b, toRoad, arm, .45f, c, h, power);
        }

        private static readonly NHCol[] Goods = { NHCol.Red, NHCol.Orange, NHCol.Yellow, NHCol.Green, NHCol.Lime, NHCol.P11, NHCol.P2, NHCol.Purple }, Cloth = { NHCol.Blue, NHCol.Pink, NHCol.White, NHCol.Teal, NHCol.Black, NHCol.P10, NHCol.Red }, Awn = { NHCol.Red, NHCol.Teal, NHCol.Orange, NHCol.Blue, NHCol.Green, NHCol.Purple };
        private void Decor(NHWorld.Dec q0, int i)
        {
            int j = 0, kind = q0.kind; Matrix4x4 M = DecorMatrix(q0); NHRng r = NHRng.At(i, j, 44); void At(float x, float z, float yaw) { Vector3 p = M.MultiplyPoint3x4(new Vector3(x, 0, z)); Vector3 f = M.MultiplyVector(Vector3.forward); props.Set(NHWorld.Ground(p.x, p.z, NHWorld.PadY), Mathf.Atan2(f.x, f.z) * Mathf.Rad2Deg + yaw); } Vector3 V(float x, float y, float z) => new Vector3(x, y, z); void B(NHMat m, Vector3 c, Vector3 s, NHCol k, bool solid = false) { props.Box(m, c, s, k, true); if (solid) col.Box(props.M, c, s); }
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
        private void Industry(NHWorld.Dec q0, int i)
        {
            int j = 0; Matrix4x4 M = DecorMatrix(q0); NHRng r = NHRng.At(i, j, 66); Vector3 F = M.MultiplyVector(Vector3.forward); float yaw = Mathf.Atan2(F.x, F.z) * Mathf.Rad2Deg; Vector3 V(float x, float y, float z) => new Vector3(x, y, z); void B(NHMat m, Vector3 c, Vector3 s, NHCol k, bool solid = false) { props.Box(m, c, s, k, true); if (solid) col.Box(props.M, c, s); }
            const float W = 10, D = 14, H = 5.2f; List<NHSanayi.Birim> birim = new List<NHSanayi.Birim>(); for (int side = 0; side < 2; side++) for (int u = 0; u < 5; u++)
            {
                Vector3 p = M.MultiplyPoint3x4(V((side == 0 ? -1 : 1) * (-20 + u * 10), 0, (side == 0 ? -1 : 1) * 17f)); if (NHWorld.Sample(NHWorld.MajorDist, p.x, p.z) < 5.5f) continue; Matrix4x4 U = Matrix4x4.TRS(NHWorld.Ground(p.x, p.z, NHWorld.PadY + .06f), Quaternion.Euler(0, yaw + (side == 0 ? 0 : 180), 0), Vector3.one); props.Set(U); int t = r.Int(0, Trade.Length); NHCol wall = r.Chance(.4f) ? NHCol.Cream : r.Chance(.5f) ? NHCol.Lead : NHCol.Brick, ac = Awn[r.Int(0, 6)];
                foreach (int s in new[] { -1, 1 }) B(NHMat.Solid, V(s * (W * .5f - .12f), H * .5f - .8f, 0), V(.24f, H + 1.6f, D), wall, true); B(NHMat.Solid, V(0, H * .5f - .8f, D * .5f), V(W, H + 1.6f, .24f), wall, true); props.TexBox(NHMat.Concrete, V(0, -.7f, 0), V(W, 1.4f, D), 5, false); col.Box(U, V(0, -.7f, 0), V(W, 1.4f, D)); props.TexBox(NHMat.Concrete, V(0, H + .15f, 0), V(W, .3f, D + .6f), 6, true); col.Box(U, V(0, H + .15f, 0), V(W, .3f, D)); B(NHMat.Solid, V(0, H - .45f, -D * .5f), V(W, .9f, .3f), ac); for (int k = 0; k < 5; k++) B(NHMat.Paint, V(0, H - 1f - k * .09f, -D * .5f + .2f + k * .05f), V(W - .6f, .07f, .1f), NHCol.Grey);
                int id = System.Array.IndexOf(NHSignData.Names, Trade[t]); Vector2 a = new Vector2((id % 2) * .5f + .001f, 1f - (id / 2 + 1) / 32f + .0006f), b = a + new Vector2(.498f, 1f / 32f - .0012f); props.Quad(NHMat.Sign2, V(-3.8f, H - .92f, -D * .5f - .2f), V(-3.8f, H + .03f, -D * .5f - .2f), V(3.8f, H + .03f, -D * .5f - .2f), V(3.8f, H - .92f, -D * .5f - .2f), a, b); foreach (float z in new[] { -3.5f, 2.5f }) B(NHMat.Lamp, V(0, H - .1f, z), V(4, .08f, .25f), NHCol.ColdWhite); lights.Add(new L { p = U.MultiplyPoint3x4(V(0, H - 1.2f, -2)), c = new Color(.92f, .96f, 1f), r = 16, i = 3 });
                bool lift = t != 5 && t != 9 && t != 10 && r.Chance(.75f), yerde = false; if (t == 10) for (int k = 0; k < 4; k++) { props.Set(U * Matrix4x4.TRS(V(-2 + (k % 2) * 4, (k / 2) * 1.35f, 1.5f), Quaternion.Euler(0, r.Range(-12, 12), r.Range(-3, 3)), Vector3.one)); NHModels.Car(props, r.Int(0, 3), NHCol.Rust, false, false); props.Set(U); } else if (lift || (yerde = r.Chance(.6f))) { float ly = lift ? 1.95f : 0; bool bos = lift && (i * 16 + side * 5 + u) % 5 < 2; if (!bos) { props.Set(U * Matrix4x4.TRS(V(-1.6f, ly, 1), Quaternion.Euler(0, 180, 0), Vector3.one)); NHModels.Car(props, NHModels.Tur(r.Int(0, 20)), NHModels.RandomPaint(ref r), false, true); props.Set(U); } else { r.Int(0, 4); NHModels.RandomPaint(ref r); } if (lift) { foreach (int s in new[] { -1, 1 }) { B(NHMat.Paint, V(-1.6f + s * 1.45f, 1.75f, 1), V(.26f, 3.5f, .32f), ac, true); B(NHMat.Solid, V(-1.6f + s * 1.45f, .04f, 1), V(.6f, .08f, .8f), NHCol.DarkGrey); foreach (int e in new[] { -1, 1 }) props.Beam(NHMat.Paint, V(-1.6f + s * 1.35f, 1.98f, 1), V(-1.6f + s * .62f, 1.98f, 1 + e * 1.15f), .11f, NHCol.DarkGrey); } B(NHMat.Paint, V(-1.6f, 3.52f, 1), V(3.1f, .12f, .2f), ac); } else col.Box(U, V(-1.6f, .7f, 1), V(1.8f, 1.4f, 4.2f)); }
                if (t != 10) birim.Add(new NHSanayi.Birim { M = U, lift = lift, bos = lift && (i * 16 + side * 5 + u) % 5 < 2, araba = yerde, is_ = t, no = i * 16 + side * 5 + u });
                B(NHMat.Solid, V(3.2f, .5f, 5.4f), V(2.6f, 1, .9f), NHCol.Red, true); int st = t == 2 ? 6 : 2; for (int k = 0; k < st; k++) for (int q = 0; q < 4; q++) props.Lathe(NHMat.Solid, V(4.1f - (k % 3) * .0f, q * .24f, -5.6f + k * .85f), new[] { new Vector2(.2f, 0), new Vector2(.36f, .02f), new Vector2(.38f, .12f), new Vector2(.36f, .22f), new Vector2(.2f, .24f) }, 9, NHCol.Rubber); if (r.Chance(.5f)) props.Cylinder(NHMat.Solid, V(-4.2f, 0, -5.8f), .32f, .32f, .95f, 10, NHCol.Blue);
                if (r.Chance(.7f)) { props.Set(U * Matrix4x4.TRS(V(r.Range(-1.5f, 1.5f), -.06f, -D * .5f - 4.2f), Quaternion.Euler(0, r.Range(-20, 20), 0), Vector3.one)); NHModels.Car(props, NHModels.Tur(r.Int(0, 20)), r.Chance(.2f) ? NHCol.Rust : NHModels.RandomPaint(ref r), false, true); col.Box(props.M, V(0, .7f, 0), V(1.8f, 1.4f, 4.2f)); }
            }
            NHSanayi.Bildir(i, birim); props.Reset(); for (int k = 0; k < 7; k++) { Vector3 p = M.MultiplyPoint3x4(V(-22 + k * 7.4f, 0, r.Range(-3f, 3f))); if (NHWorld.Sample(NHWorld.MajorDist, p.x, p.z) < 3) continue; props.Set(NHWorld.Ground(p.x, p.z, NHWorld.PadY), yaw + 90 + r.Range(-14, 14)); if (r.Chance(.5f)) { NHModels.Car(props, r.Int(0, 3), NHCol.Rust, false, r.Chance(.5f)); col.Box(props.M, V(0, .7f, 0), V(1.8f, 1.4f, 4.2f)); } else { B(NHMat.Solid, V(0, 1.2f, 0), V(2.4f, 2.4f, 5), Awn[r.Int(0, 6)], true); } props.Reset(); }
            if ((i + j) % 4 == 0) { Vector3 p = M.MultiplyPoint3x4(V(0, 0, -40)); if (NHWorld.Sample(NHWorld.MajorDist, p.x, p.z) > 2) { props.Set(NHWorld.Ground(p.x, p.z, NHWorld.PadY), yaw); int id = System.Array.IndexOf(NHSignData.Names, "OTO SANAYİ SİTESİ"); Vector2 a = new Vector2((id % 2) * .5f + .001f, 1f - (id / 2 + 1) / 32f + .0006f), b = a + new Vector2(.498f, 1f / 32f - .0012f); foreach (int s in new[] { -1, 1 }) B(NHMat.Paint, V(s * 6, 3, 0), V(.4f, 6, .4f), NHCol.Yellow, true); B(NHMat.Solid, V(0, 6, 0), V(12.6f, 1.8f, .3f), NHCol.Black); props.Quad(NHMat.Sign2, V(-6, 5.25f, -.17f), V(-6, 6.75f, -.17f), V(6, 6.75f, -.17f), V(6, 5.25f, -.17f), a, b); props.Quad(NHMat.Sign2, V(6, 5.25f, .17f), V(6, 6.75f, .17f), V(-6, 6.75f, .17f), V(-6, 5.25f, .17f), a, b); props.Reset(); } }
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

        public void Tree(Vector3 p, float h, ref NHRng r, bool forest = false)
        { if (NHWorld.InReserve(p.x, p.z, -3)) return; // mekân arsasının içine ağaç dikme
            if (NHAgac.Hazir) { int kk = r.Int(2, 4); for (int k = 0; k < kk * 4; k++) r.Chance(.5f); int t = (int)Mathf.Abs(p.x * 7.3f + p.z * 3.1f), u = t % 16, tur = forest ? (u < 6 ? 4 : u < 10 ? 5 : u < 13 ? 6 : 7) : u < 6 ? 0 : u < 10 ? 1 : u < 12 ? 2 : u < 14 ? 3 : u == 14 ? 5 : 7; NHAgac.Bas(props, p, h * (tur == 7 ? 1.25f : tur == 0 ? 1.2f : 1.08f), tur); return; }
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