using System.Collections.Generic;
using UnityEngine;

namespace NeonHorizon
{
    /// <summary>Bölünmüş yolların eşini bulur: hangi noktada karşı yön solda, arada kaç metre boşluk var.</summary>
    public static class NHYol
    {
        public const float Adim = 4f;
        private static float[][] bos; private static int[][] es;

        /// <summary>Harita okununca bir kez. bos: iki asfaltın arası (m); refüj yoksa -99.</summary>
        public static void Kur()
        {
            NHWorld.Edge[] E = NHWorld.Edges; bos = new float[E.Length][]; es = new int[E.Length][]; const float K = 24f;
            Dictionary<long, List<int>> g = new Dictionary<long, List<int>>(); long Key(int x, int z) => ((long)x << 32) ^ (uint)z;
            foreach (NHWorld.Edge e in E)
            {
                if (e.cls > 5) continue; HashSet<long> gor = new HashSet<long>();
                for (float t = 0; ; t += 12f) { Vector3 p = e.At(Mathf.Min(t, e.len), out _); long k = Key(Mathf.FloorToInt(p.x / K), Mathf.FloorToInt(p.z / K)); if (gor.Add(k)) { if (!g.TryGetValue(k, out List<int> l)) g[k] = l = new List<int>(); l.Add(e.id); } if (t >= e.len) break; }
            }
            List<int> aday = new List<int>();
            foreach (NHWorld.Edge e in E)
            {
                if (!Uygun(e)) continue; int n = Mathf.CeilToInt(e.len / Adim) + 1; float[] b = new float[n]; int[] s = new int[n]; bool var = false;
                for (int i = 0; i < n; i++)
                {
                    b[i] = -99; s[i] = -1; float t = Mathf.Min(i * Adim, e.len); Vector3 p = e.At(t, out Vector3 d); d.y = 0; d.Normalize(); Vector3 sol = new Vector3(-d.z, 0, d.x); aday.Clear();
                    int gx = Mathf.FloorToInt(p.x / K), gz = Mathf.FloorToInt(p.z / K); for (int x = -1; x <= 1; x++) for (int z = -1; z <= 1; z++) if (g.TryGetValue(Key(gx + x, gz + z), out List<int> l)) foreach (int q in l) if (q != e.id && !aday.Contains(q)) aday.Add(q);
                    float en = 99; int ei = -1; foreach (int q in aday)
                    {
                        NHWorld.Edge o = E[q]; if (!Uygun(o)) continue; Vector3 y = Yakin(o, p, out Vector3 od); float yan = Vector3.Dot(y - p, sol), boy = Vector3.Dot(y - p, d); if (yan < 2f || Mathf.Abs(boy) > 3f || Vector3.Dot(od, d) > -.9f || Mathf.Abs(y.y - p.y) > 2.5f) continue; if (yan < en) { en = yan; ei = q; }
                    }
                    if (ei < 0) continue; float a = en - e.w * .5f - E[ei].w * .5f; float pay = Mathf.Min(Pay(e), Pay(E[ei])); if (a > 12f || a * .5f < .3f - pay) continue;
                    Vector3 m = p + sol * (en * .5f); bool kes = false; foreach (int q in aday) { if (q == ei) continue; NHWorld.Edge o = E[q]; if (o.bridge) continue; Vector3 y = Yakin(o, m, out _); float w = o.w * .5f + .8f; if ((new Vector2(y.x - m.x, y.z - m.z)).sqrMagnitude < w * w) { kes = true; break; } }
                    if (kes) continue; b[i] = a; s[i] = ei; var = true;
                }
                if (var) { bos[e.id] = b; es[e.id] = s; }
            }
        }
        private static bool Uygun(NHWorld.Edge e) => e.one && e.cls <= 3 && !e.bridge && !e.round && e.len > 8f;
        /// <summary>Refüjün asfalta girebileceği pay: iç şeritteki araç yine rahat geçer.</summary>
        public static float Pay(NHWorld.Edge e) => e.cls < 2 ? .95f : .6f;
        private static Vector3 Yakin(NHWorld.Edge e, Vector3 p, out Vector3 yon)
        {
            float en = 1e9f; Vector3 r = e.p[0]; yon = Vector3.forward; for (int k = 0; k < e.p.Length - 1; k++) { Vector3 a = e.p[k], b = e.p[k + 1]; float dx = b.x - a.x, dz = b.z - a.z, t = Mathf.Clamp01(((p.x - a.x) * dx + (p.z - a.z) * dz) / Mathf.Max(1e-4f, dx * dx + dz * dz)), ex = a.x + dx * t - p.x, ez = a.z + dz * t - p.z, u = ex * ex + ez * ez; if (u < en) { en = u; r = Vector3.Lerp(a, b, t); yon = new Vector3(dx, 0, dz).normalized; } } return r;
        }
        /// <summary>t noktasında sol tarafta refüj boşluğu (m); yoksa -99.</summary>
        public static float Bosluk(NHWorld.Edge e, float t) { float[] b = bos?[e.id]; if (b == null) return -99; return b[Mathf.Clamp(Mathf.RoundToInt(t / Adim), 0, b.Length - 1)]; }
        public static int Es(NHWorld.Edge e, float t) { int[] b = es?[e.id]; if (b == null) return -1; return b[Mathf.Clamp(Mathf.RoundToInt(t / Adim), 0, b.Length - 1)]; }
        /// <summary>Tek parça geniş caddenin (iki yön, dört şerit) ortasına ince refüj.</summary>
        /// <summary>Asfaltın kenar payları. Otobanda sağda emniyet şeridi kalır; şerit çizgisi ve trafik aynı payı kullanır.</summary>
        public static void Pay(NHWorld.Edge e, out float sol, out float sag) { sol = sag = e.cls < 2 ? .75f : .4f; if (Otoban(e)) { sol = .5f; sag = Mathf.Clamp(e.w - .5f - e.lanes * 3.05f, .75f, 3); } }
        public static bool Otoban(NHWorld.Edge e) => e.cls == 0 && e.one && !e.link;
        public static bool Ince(NHWorld.Edge e) => !e.one && e.cls == 1 && e.lanes >= 4 && !e.bridge && !e.round && !e.link;
        /// <summary>Nokta refüjün üstünde mi? pay: noktanın çevresindeki yarı genişlik.</summary>
        public static bool Icinde(Vector3 p, float pay)
        {
            NHWorld.Edge e = NHWorld.Nearest(p.x, p.z, 14f, 0x0F, out _, out float t); if (e == null || e.bridge) return false; Ara(e, out float t0, out float t1); if (t < t0 + 1 || t > t1 - 1 || t1 - t0 < 6) return false; Vector3 c = e.At(t, out Vector3 d); if (Mathf.Abs(p.y - c.y) > 2.5f) return false; d.y = 0; d.Normalize(); float sag = Vector3.Dot(p - c, new Vector3(d.z, 0, -d.x)); if (Ince(e)) return Mathf.Abs(sag) < .35f + pay; float b = Bosluk(e, t); if (b < -50) return false; float hw = e.w * .5f, ic = -(hw + b * .5f), yuz = Mathf.Max(-hw - .12f, ic + .3f); return sag < yuz + pay && sag > ic;
        }
        public static bool Gecit(NHWorld.Edge e, int z) { int n = z == 0 ? e.a : e.b; if (e.cls == 0 || e.link || e.bridge || e.round || NHWorld.NodeEdges[n].Length < 3 || e.len - e.ta - e.tb < 14f) return false; return NHWorld.Signal[n] != 0 || e.cls == 3 || e.cls == 2; }
        /// <summary>Refüjün başladığı ve bittiği yer: kavşak ağzı ve yaya geçidi açık kalır.</summary>
        public static void Ara(NHWorld.Edge e, out float t0, out float t1) { t0 = NHWorld.NodeEdges[e.a].Length < 3 ? 0 : e.ta + (Gecit(e, 0) ? 5.4f : 1.5f); t1 = e.len - (NHWorld.NodeEdges[e.b].Length < 3 ? 0 : e.tb + (Gecit(e, 1) ? 5.4f : 1.5f)); }
    }

    public partial class NHChunkData
    {
        private const float RefujY = NHWorld.PadY + .1f;
        private static int Caddenin(NHWorld.Edge e) { int h = 7; if (e.name != null) foreach (char c in e.name) h = h * 31 + c; return h & 0x7FFFFFFF; }

        // ------------------------------------------------------------ REFÜJ
        /// <summary>Her yön kendi yarısını çizer, iki yarı ortada birleşir. Lamba ve ağaçları numarası küçük olan diker.</summary>
        private void Refuj(NHWorld.Edge e)
        {
            bool ince = NHYol.Ince(e); NHYol.Ara(e, out float t0, out float t1); if (t1 - t0 < 6f) return; float hw = e.w * .5f; int ad = Caddenin(e), agac = new[] { 0, 2, 7, 1 }[ad % 4];
            float Bos(float t) => ince ? .7f : NHYol.Bosluk(e, t);
            // yüz: refüjün yola bakan kenarı, ic: iki yönün ortası (yol ekseninden sola uzaklık)
            void Kenar(float t, float b, out float yuz, out float ic) { if (ince) { ic = 0; yuz = -.35f; return; } ic = -(hw + b * .5f); yuz = Mathf.Max(-hw - .12f, ic + .3f); }
            int n = Mathf.Max(1, Mathf.RoundToInt((t1 - t0) / NHYol.Adim)); float st = (t1 - t0) / n;
            for (int i = 0; i < n; i++)
            {
                float a = t0 + i * st, b = a + st, m = (a + b) * .5f; Vector3 om = On(e, m, -hw, 0); float ba = Bos(a), bb = Bos(b); if (ba < -50 || bb < -50) continue; bool bas = i == 0 && NHWorld.NodeEdges[e.a].Length >= 3 || i > 0 && Bos(a - st) < -50, son = i == n - 1 && NHWorld.NodeEdges[e.b].Length >= 3 || i < n - 1 && Bos(b + st) < -50;
                if (!Mine(om.x, om.z)) continue; Kenar(a, ba, out float ya, out float ia); Kenar(b, bb, out float yb, out float ib);
                for (int yan = 0; yan < (ince ? 2 : 1); yan++)
                {
                    float s = yan == 0 ? 1 : -1, tb = .16f; Vector3 A = On(e, a, ya * s, RefujY), B = On(e, b, yb * s, RefujY), Ai = On(e, a, ia * s, RefujY), Bi = On(e, b, ib * s, RefujY); if (ince) { A = On(e, a, .35f * s, RefujY); B = On(e, b, .35f * s, RefujY); Ai = On(e, a, 0, RefujY); Bi = On(e, b, 0, RefujY); }
                    if (bas) A = Vector3.Lerp(Ai, A, .35f) + (A - Ai).normalized * .05f; if (son) B = Vector3.Lerp(Bi, B, .35f) + (B - Bi).normalized * .05f;   // uçlar daralır
                    Vector3 At = Vector3.MoveTowards(A, Ai, tb), Bt = Vector3.MoveTowards(B, Bi, tb), dn = Vector3.down * .3f; bool ters = ince && s < 0;
                    void Q(NHMat mt, Vector3 p, Vector3 q, Vector3 r, Vector3 u, NHCol c) { if (ters) main.Quad(mt, u, r, q, p, c); else main.Quad(mt, p, q, r, u, c); }
                    void Ust(NHMat mt, Vector3 p, Vector3 q, Vector3 r, Vector3 u) { if (ters) { Vector3 x = p; p = u; u = x; x = q; q = r; r = x; } NHMeshBuilder.Sub z = main.Get(mt); int o = z.v.Count; Color32 w = new Color32(255, 255, 255, 255); foreach (Vector3 v in new[] { p, q, r, u }) main.Vert(z, v, Vector3.up, new Vector2(v.x, v.z) / 4f, Vector3.right, w); z.i.Add(o); z.i.Add(o + 1); z.i.Add(o + 2); z.i.Add(o); z.i.Add(o + 2); z.i.Add(o + 3); }
                    Ust(NHMat.Concrete, Ai, Bi, Bt, At); Q(NHMat.Solid, At, Bt, B, A, NHCol.Concrete); Q(NHMat.Solid, A, B, B + dn, A + dn, NHCol.Grey);
                    if (bas) { Q(NHMat.Solid, Ai, A, A + dn, Ai + dn, NHCol.Grey); } if (son) { Q(NHMat.Solid, B, Bi, Bi + dn, B + dn, NHCol.Grey); }
                    if (e.cls == 0) { Vector3 u = Vector3.up * .8f, k = (A - Ai).normalized * .22f, k2 = (B - Bi).normalized * .22f; Q(NHMat.Solid, Ai + u + k * .4f, Bi + u + k2 * .4f, Bi + k2, Ai + k, NHCol.Concrete); Q(NHMat.Solid, Ai + u, Bi + u, Bi + u + k2 * .4f, Ai + u + k * .4f, NHCol.Concrete); col.Quad(Ai + k, Ai + u, Bi + u, Bi + k2); col.Quad(Bi + k2, Bi + u, Ai + u, Ai + k); }
                    Vector3 cA = A + (A - Ai).normalized * .14f + Vector3.down * .2f, cB = B + (B - Bi).normalized * .14f + Vector3.down * .2f; if (ters) { col.Quad(At, Bt, Bi, Ai); col.Quad(cA, cB, Bt, At); } else { col.Quad(Ai, Bi, Bt, At); col.Quad(At, Bt, cB, cA); }
                }
                float gen = Mathf.Min(ba, bb); bool benim = ince || e.id < NHYol.Es(e, m); if (!benim || e.cls == 0) continue; float ort = ince ? 0 : (ia + ib) * .5f;
                if (gen >= 2f && !bas && !son) Tarh(e, a, b, ia, ib, Mathf.Min(2.4f, gen - 1.1f) * .5f, i, ad);   // toprak bant ve çalılar
                else if (gen >= .9f && !bas && !son && i % 2 == 0) { Vector3 c = On(e, m, ort, RefujY); props.Set(c, Mathf.Atan2(Bir(e, m).x, Bir(e, m).z) * Mathf.Rad2Deg); props.TexBox(NHMat.Concrete, new Vector3(0, .2f, 0), new Vector3(.5f, .4f, 1.7f), 1f); props.Reset(); for (int k = -1; k <= 1; k++) NHAgac.Cali(props, c + Bir(e, m) * (k * .55f) + Vector3.up * .36f, .34f, .5f, 7); }
                if (bas || son) { float tu = bas ? a + 1.1f : b - 1.1f; Vector3 p = On(e, tu, ort, RefujY); props.Cylinder(NHMat.Solid, p, .09f, .07f, .85f, 7, NHCol.DarkGrey); props.Cylinder(NHMat.Neon, p + Vector3.up * .68f, .085f, .085f, .07f, 7, NHCol.Amber); }
            }
            if (e.cls == 0) return;
            // ağaç ve lamba: kavşaktan kavşağa eşit aralık
            float ag = 8.5f; int say = Mathf.Max(1, Mathf.RoundToInt((t1 - t0 - 8) / ag)); float ar = (t1 - t0 - 8) / say; if (ar < 5 || t1 - t0 < 16) return; NHRng r = new NHRng(e.id * 13 + 5);
            for (int k = 0; k <= say; k++)
            {
                float t = t0 + 4 + k * ar, bo = Bos(t); if (bo < -50 || !ince && e.id > NHYol.Es(e, t)) continue; Vector3 p = On(e, t, ince ? 0 : -(hw + bo * .5f), RefujY - .02f); if (!Mine(p.x, p.z)) continue; Vector3 d = Bir(e, t), R = new Vector3(d.z, 0, -d.x);
                if (k % 4 == 1 || say < 4 && k == 0) CiftLamba(p, R, e.cls < 3 ? 8.6f : 6.8f, Mathf.Clamp(bo * .5f + 1.5f, 1.7f, 3.4f), ad); else if (bo >= 1.5f) Tree(p, agac == 7 ? 5.2f : 5.4f + ad % 5 * .2f, agac);
            }
        }
        private static Vector3 Bir(NHWorld.Edge e, float t) { e.At(Mathf.Clamp(t, 0, e.len), out Vector3 d); d.y = 0; return d.normalized; }
        private void Tree(Vector3 p, float h, int tur) { if (NHWorld.InReserve(p.x, p.z, -3)) return; NHRng r = new NHRng(3); if (NHAgac.Hazir) NHAgac.Bas(props, p, h * (tur == 7 ? 1.25f : tur == 0 ? 1.2f : 1.08f), tur); else Tree(p, h, ref r); }
        /// <summary>Refüjün ortasında bordürlü toprak bant, içinde sıra sıra çalı; cadde başına tek renk çiçek.</summary>
        private void Tarh(NHWorld.Edge e, float a, float b, float ia, float ib, float g, int i, int ad)
        {
            const float y = RefujY + .1f; Vector3 A = On(e, a, ia - g, y), B = On(e, b, ib - g, y), C = On(e, b, ib + g, y), D = On(e, a, ia + g, y), dn = Vector3.down * .16f; Vector3 ka = (D - A).normalized * .1f, kb = (C - B).normalized * .1f;
            main.Quad(NHMat.Solid, A + ka, B + kb, C - kb, D - ka, NHCol.Trunk); main.Quad(NHMat.Solid, A, B, B + kb, A + ka, NHCol.Concrete); main.Quad(NHMat.Solid, D - ka, C - kb, C, D, NHCol.Concrete); main.Quad(NHMat.Solid, D, C, C + dn, D + dn, NHCol.Concrete); main.Quad(NHMat.Solid, B, A, A + dn, B + dn, NHCol.Concrete);
            NHCol cic = new[] { NHCol.Magenta, NHCol.Yellow, NHCol.Pink, NHCol.Violet, NHCol.Orange }[ad / 4 % 5]; int k = Mathf.Max(2, Mathf.RoundToInt((b - a) / 1.35f));
            for (int j = 0; j < k; j++) { float t = Mathf.Lerp(a, b, (j + .5f) / k), o = Mathf.Lerp(ia, ib, (j + .5f) / k); Vector3 c = On(e, t, o + ((i * k + j) % 2 == 0 ? .5f : -.5f) * Mathf.Max(0, g - .45f), y - .04f); float en = Mathf.Min(.55f, g * .9f); NHAgac.Cali(props, c, en, .52f, 7); if ((i * k + j) % 3 == 0) for (int q = 0; q < 3; q++) { float aa = q * 2.1f + j; props.Box(NHMat.Solid, c + new Vector3(Mathf.Sin(aa) * en * .6f, .46f + q * .03f, Mathf.Cos(aa) * en * .6f), Vector3.one * .1f, cic); } }
        }
        /// <summary>İki yöne kol uzatan, konik direkli lamba; direkte ince neon halka.</summary>
        private void CiftLamba(Vector3 p, Vector3 R, float h, float kol, int ad)
        {
            NHCol halka = ad % 3 == 0 ? NHCol.Cyan : ad % 3 == 1 ? NHCol.Magenta : NHCol.Amber; props.Lathe(NHMat.Solid, p, new[] { new Vector2(.26f, 0), new Vector2(.24f, .3f), new Vector2(.13f, .5f), new Vector2(.07f, h) }, 7, NHCol.DarkGrey); props.Cylinder(NHMat.Neon, p + Vector3.up * 2.6f, .135f, .135f, .09f, 7, halka);
            for (int s = -1; s <= 1; s += 2) { Kol(p + Vector3.up * (h - .5f), R * s, kol, .5f, NHCol.WarmWhite, h, 5f); }
        }
        /// <summary>Yukarı kıvrılan kol, ince LED başlık, ışık konisi ve yerde aydınlık.</summary>
        private void Kol(Vector3 b, Vector3 y, float kol, float yuk, NHCol c, float h, float guc)
        {
            Vector3 m = b + y * (kol * .4f) + Vector3.up * (yuk * .8f), u = b + y * kol + Vector3.up * yuk; props.Beam(NHMat.Solid, b, m, .1f, NHCol.DarkGrey); props.Beam(NHMat.Solid, m, u, .08f, NHCol.DarkGrey);
            props.Set(u, Mathf.Atan2(y.x, y.z) * Mathf.Rad2Deg); props.Box(NHMat.Solid, new Vector3(0, .02f, .1f), new Vector3(.3f, .09f, .95f), NHCol.DarkGrey, true); props.Box(NHMat.Lamp, new Vector3(0, -.045f, .14f), new Vector3(.22f, .04f, .76f), c, true); props.Reset();
            Vector3 head = u + y * .14f; Color k = NHCity.ToColor(c); float r = h * .5f; Color32 cc = k * .15f; cc.a = 255; float dy = -h + .35f; for (int q = 0; q < 2; q++) { Vector3 s = q == 0 ? new Vector3(1, 0, 0) : new Vector3(0, 0, 1); props.GlowQuad(head + s * -r + Vector3.up * dy, head + s * -r, head + s * r, head + s * r + Vector3.up * dy, 1, cc); }
            Color32 gc = k * .55f; gc.a = 255; props.GroundGlow(NHWorld.Ground(head.x, head.z, .34f), h * .9f, gc); lights.Add(new L { p = head - Vector3.up * .6f, c = k, r = h * 2.6f, i = guc });
        }

        // ------------------------------------------------------------ KALDIRIM EŞYASI
        /// <summary>Kaldırım ağacı: demir ızgaralı kare toprak içinde.</summary>
        private void KaldirimAgaci(Vector3 q, Vector3 d, float h, int tur)
        { if (NHWorld.InReserve(q.x, q.z, -3)) return; /* mekân arsasının içine ağaç dikme */
            props.Set(q, Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg); props.Box(NHMat.Solid, new Vector3(0, .015f, 0), new Vector3(1.05f, .05f, 1.05f), NHCol.DarkGrey); props.Box(NHMat.Solid, new Vector3(0, .02f, 0), new Vector3(.8f, .06f, .8f), NHCol.Trunk); props.Reset(); Tree(q, h, tur);
        }
        /// <summary>Cadde eşyası: bank, akıllı çöp kutusu, saksı, bisiklet demiri.</summary>
        private void CaddeEsya(Vector3 q, Vector3 d, Vector3 R, float s, int tur)
        {
            props.Set(q, Mathf.Atan2(R.x * s, R.z * s) * Mathf.Rad2Deg);   // +z binaya, -z yola bakar
            switch (tur)
            {
                case 0: for (int k = 0; k < 4; k++) props.Box(NHMat.Solid, new Vector3(0, .45f, -.2f + k * .13f), new Vector3(1.7f, .05f, .1f), NHCol.Wood); for (int k = 0; k < 3; k++) props.Box(NHMat.Solid, new Vector3(0, .62f + k * .14f, .3f + k * .03f), new Vector3(1.7f, .1f, .04f), NHCol.Wood); for (int x = -1; x <= 1; x += 2) { props.Box(NHMat.Solid, new Vector3(x * .72f, .22f, 0), new Vector3(.07f, .44f, .5f), NHCol.DarkGrey); props.Box(NHMat.Solid, new Vector3(x * .72f, .7f, .35f), new Vector3(.06f, .56f, .05f), NHCol.DarkGrey); } break;
                case 1: props.Cylinder(NHMat.Solid, Vector3.zero, .25f, .27f, .82f, 10, NHCol.DarkGrey); props.Cylinder(NHMat.Neon, Vector3.up * .82f, .27f, .27f, .04f, 10, NHCol.Lime); props.Lathe(NHMat.Solid, Vector3.up * .86f, new[] { new Vector2(.28f, 0), new Vector2(.24f, .1f), new Vector2(0, .15f) }, 10, NHCol.Grey); break;
                case 2: props.TexBox(NHMat.Concrete, new Vector3(0, .28f, 0), new Vector3(1.5f, .56f, .6f), 1f); props.Reset(); for (int k = -1; k <= 1; k++) NHAgac.Cali(props, q + d * (k * .45f) + Vector3.up * .5f, .32f, .5f, 7); return;
                default: for (int k = -1; k <= 1; k++) { float x = k * .7f; props.Beam(NHMat.Solid, new Vector3(x, 0, -.3f), new Vector3(x, .78f, -.3f), .05f, NHCol.Grey); props.Beam(NHMat.Solid, new Vector3(x, .78f, -.32f), new Vector3(x, .78f, .32f), .05f, NHCol.Grey); props.Beam(NHMat.Solid, new Vector3(x, .78f, .3f), new Vector3(x, 0, .3f), .05f, NHCol.Grey); } break;
            }
            props.Reset();
        }
        /// <summary>Yaya geçidinin iki ucunda araç girmesin diye kısa baba sırası.</summary>
        private void Babalar(NHWorld.Edge e)
        {
            if (e.cls > 3 || e.Walk <= 0) return; for (int z = 0; z < 2; z++) { if (!NHYol.Gecit(e, z)) continue; float t = z == 0 ? e.ta + .4f : e.len - e.tb - .4f, y = z == 0 ? 1 : -1; for (int s = -1; s <= 1; s += 2) for (int k = 0; k < 4; k++) { float tt = t + y * k * 1.35f; if (s < 0 && NHYol.Bosluk(e, tt) > -50) continue; Vector3 p = On(e, tt, s * (e.w * .5f + .45f), NHWorld.PadY); if (!Mine(p.x, p.z) || Busy(e, p) || NHWorld.Sample(NHWorld.MajorDist, p.x, p.z) < .1f) continue; props.Cylinder(NHMat.Solid, p, .07f, .06f, .75f, 6, NHCol.DarkGrey); props.Cylinder(NHMat.Solid, p + Vector3.up * .58f, .075f, .075f, .08f, 6, NHCol.White); } }
        }
        /// <summary>Kavşağa gelirken şerit okları: en sağ sağa ve düz, en sol sola, ortadakiler düz.</summary>
        private void Oklar(NHWorld.Edge e)
        {
            if (e.cls == 0 || e.cls > 2 || e.link || e.bridge || e.round || e.len - e.ta - e.tb < 40) return; float hw = e.w * .5f, mar = e.cls < 2 ? .75f : .4f; int n = e.one ? e.lanes : Mathf.Max(1, e.lanes / 2); if (n < 2) return;
            for (int z = e.one ? 1 : 0; z < 2; z++)
            {
                int no = z == 0 ? e.a : e.b; if (NHWorld.NodeEdges[no].Length < 3 || NHWorld.Signal[no] == 0) continue; float y = z == 1 ? 1 : -1, lw = e.one ? (e.w - mar * 2) / n : (hw - mar) / n;
                for (int l = 0; l < n; l++) for (int q = 0; q < 2; q++)
                {
                    float o = (hw - mar - lw * (l + .5f)) * y, t = (z == 1 ? e.len - e.tb : e.ta) - y * (11 + q * 18); if (t < 6 || t > e.len - 6) continue; Vector3 c = On(e, t, o, 0); if (!Mine(c.x, c.z)) continue; const float h = NHWorld.StreetY + .023f; Vector3 P(float x, float f) => On(e, t + y * f, o + y * x, h);
                    void Serit(float x0, float f0, float x1, float f1, float w) { Vector2 v = new Vector2(x1 - x0, f1 - f0).normalized, u = new Vector2(v.y, -v.x) * w; main.Quad(NHMat.Solid, P(x0 - u.x, f0 - u.y), P(x1 - u.x, f1 - u.y), P(x1 + u.x, f1 + u.y), P(x0 + u.x, f0 + u.y), NHCol.White); }
                    void Uc(float x, float f, float a) { Vector2 v = new Vector2(Mathf.Sin(a), Mathf.Cos(a)), u = new Vector2(v.y, -v.x) * .32f; Vector3 k = P(x + v.x * .95f, f + v.y * .95f); main.Quad(NHMat.Solid, P(x - u.x, f - u.y), k, k, P(x + u.x, f + u.y), NHCol.White); }
                    bool duz = l < n - 1 || n == 1, yan = l == 0 || l == n - 1; float s = l == 0 ? 1 : -1; Serit(0, -1.8f, 0, duz ? 1.1f : .3f, .08f); if (duz) Uc(0, 1.1f, 0); if (yan) { Serit(0, -.2f, s * .55f, .35f, .08f); Uc(s * .5f, .3f, s * Mathf.PI * .42f); }
                }
            }
        }
    }
}
