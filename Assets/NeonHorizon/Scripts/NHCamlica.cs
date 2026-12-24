using System.Collections.Generic;
using UnityEngine;

namespace NeonHorizon
{
    /// <summary>
    /// Büyük Çamlıca Camii. Yerel +z kıble yönüdür (gerçekte yaklaşık 152 derece), avlu -z'de, dış avlu terası -x'tedir.
    /// Ölçüler: dört minare 107.1 m, iki minare 90 m, kubbe tepesi 72 m, kubbe çapı 34 m, ana alem 7.77 m; minare aralıkları OpenStreetMap'ten.
    /// Yükseklikler dış avlu zemininden (yerel y = 1) sayılır. Oturum yarı ölçüleri: HX, HZ.
    /// </summary>
    public static class NHCamlica
    {
        /// <summary>Merdivenler dahil oturum alanının yarı ölçüleri (m), zemin noktası ortadadır.</summary>
        public const float HX = 77.5f, HZ = 95f, KapiZ = -6;
        private const float Y0 = 1f, YC = 4f;                 // dış avlu, iç avlu ve harim zemini
        private const float B = 6.6f, W = 42.9f;              // revak gözü, yapının yarı eni
        private const float ZF = -77.6f, ZH = -5f, ZQ = 80f;  // avlu ön duvarı, harim ön duvarı, kıble duvarı
        private const float ZA = (ZF + ZH) * .5f, ZD = 42.1f; // avlu ortası, ana kubbe merkezi
        private const float Alt = -14f, Rad = Mathf.Deg2Rad;

        // Köşe rengi: r gölge, g doku katmanı (8 taş, 255 palet tablosu). Açık taş rengi + taş dokusu için gerekir.
        private static readonly Color32 Tas = new Color32(255, 8, 255, 255), Duz = new Color32(255, 255, 255, 255);
        private const NHCol Duvar = NHCol.P13, Silme = NHCol.Cream, Altin = NHCol.P3;

        /// <summary>Duvar düzlemi: r sağ, n dışarı; P(sağ, yukarı, dışarı).</summary>
        private struct Yuz
        {
            public Vector3 o, r, n;
            public Yuz(Vector3 o, Vector3 disari) { this.o = o; n = disari; r = Vector3.Cross(disari, Vector3.up); }
            public Vector3 P(float u, float v, float d) => o + r * u + Vector3.up * v + n * d;
        }

        // ---- temel parçalar ----

        private static void Q(NHLandmarks.Part p, NHMat m, Vector3 a, Vector3 b, Vector3 c, Vector3 d, NHCol col, Color32 k) { Vector2 t = NHMeshBuilder.Pal(col); p.m.Quad(m, a, b, c, d, t, t, k); }
        private static void Q(NHLandmarks.Part p, Vector3 a, Vector3 b, Vector3 c, Vector3 d, NHCol col) => Q(p, NHMat.Solid, a, b, c, d, col, Tas);
        private static void Carp(NHLandmarks.Part p, Vector3 a, Vector3 b, Vector3 c, Vector3 d) { Matrix4x4 M = p.m.M; p.c.Quad(M.MultiplyPoint3x4(a), M.MultiplyPoint3x4(b), M.MultiplyPoint3x4(c), M.MultiplyPoint3x4(d)); }

        /// <summary>Yüze göre kutu; carp yalnız eksenlere paralel yüzlerde kullanılır.</summary>
        private static void Kutu(NHLandmarks.Part p, Yuz f, float u0, float u1, float v0, float v1, float d0, float d1, NHCol col, Color32 k, bool carp = false, bool alt = false, NHMat m = NHMat.Solid)
        {
            Q(p, m, f.P(u0, v0, d1), f.P(u0, v1, d1), f.P(u1, v1, d1), f.P(u1, v0, d1), col, k);
            Q(p, m, f.P(u1, v0, d0), f.P(u1, v1, d0), f.P(u0, v1, d0), f.P(u0, v0, d0), col, k);
            Q(p, m, f.P(u0, v0, d0), f.P(u0, v1, d0), f.P(u0, v1, d1), f.P(u0, v0, d1), col, k);
            Q(p, m, f.P(u1, v0, d1), f.P(u1, v1, d1), f.P(u1, v1, d0), f.P(u1, v0, d0), col, k);
            Q(p, m, f.P(u0, v1, d1), f.P(u0, v1, d0), f.P(u1, v1, d0), f.P(u1, v1, d1), col, k);
            if (alt) Q(p, m, f.P(u0, v0, d0), f.P(u0, v0, d1), f.P(u1, v0, d1), f.P(u1, v0, d0), col, k);
            if (!carp) return;
            Vector3 a = f.P(u0, v0, d0), s = f.P(u1, v1, d1) - a; p.c.Box(p.m.M, a + s * .5f, new Vector3(Mathf.Abs(s.x), Mathf.Abs(s.y), Mathf.Abs(s.z)));
        }
        private static readonly Yuz Dunya = new Yuz(Vector3.zero, Vector3.back); // u = x, v = y, d = -z
        private static void Blok(NHLandmarks.Part p, float x0, float x1, float y0, float y1, float z0, float z1, NHCol col, bool carp = false, bool alt = false) => Kutu(p, Dunya, x0, x1, y0, y1, -z1, -z0, col, Tas, carp, alt);
        /// <summary>Kütlenin üst kenarını dolaşan iki kademeli silme.</summary>
        private static void Korn(NHLandmarks.Part p, float x0, float x1, float z0, float z1, float y)
        {
            Blok(p, x0 - .3f, x1 + .3f, y - .55f, y - .2f, z0 - .3f, z1 + .3f, Silme, false, true); Blok(p, x0 - .6f, x1 + .6f, y - .2f, y + .2f, z0 - .6f, z1 + .6f, Silme, false, true);
        }

        private static Vector2 V(float x, float y) => new Vector2(x, y);
        private static Vector3 Yon(float a) => new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a));

        /// <summary>Yay da olabilen dönel yüzey; keskin köşeler otomatik ayrılır, yassi: çokgen gövde.</summary>
        private static void Don(NHLandmarks.Part p, NHMat m, Vector3 c, Vector2[] pr, int seg, NHCol col, Color32 k, float a0 = 0, float a1 = 360, bool yassi = false)
        {
            a0 *= Rad; a1 *= Rad; Vector3 P(int j, int i) => c + Yon(Mathf.Lerp(a0, a1, i / (float)seg)) * pr[j].x + Vector3.up * pr[j].y;
            if (yassi) { for (int j = 0; j < pr.Length - 1; j++) for (int i = 0; i < seg; i++) Q(p, m, P(j, i), P(j + 1, i), P(j + 1, i + 1), P(j, i + 1), col, k); return; }
            NHMeshBuilder.Sub s = p.m.Get(m); Vector2 uv = NHMeshBuilder.Pal(col);
            for (int j0 = 0; j0 < pr.Length - 1;)
            {
                int j1 = j0 + 1; while (j1 < pr.Length - 1 && Vector2.Angle(pr[j1] - pr[j1 - 1], pr[j1 + 1] - pr[j1]) < 32f) j1++;
                int st = s.v.Count;
                for (int j = j0; j <= j1; j++)
                {
                    Vector2 d = (pr[Mathf.Min(j1, j + 1)] - pr[Mathf.Max(j0, j - 1)]).normalized;
                    for (int i = 0; i <= seg; i++) { Vector3 e = Yon(Mathf.Lerp(a0, a1, i / (float)seg)); p.m.Vert(s, P(j, i), new Vector3(e.x * d.y, -d.x, e.z * d.y), uv, new Vector3(-e.z, 0, e.x), k); }
                }
                for (int j = 0; j < j1 - j0; j++) for (int i = 0; i < seg; i++)
                {
                    int a = st + j * (seg + 1) + i, b = a + seg + 1; s.i.Add(a); s.i.Add(b); s.i.Add(b + 1);
                    s.i.Add(a); s.i.Add(b + 1); s.i.Add(a + 1);
                }
                j0 = j1;
            }
        }

        /// <summary>Kurşun kubbe: y tabanı c'de, isteğe bağlı kaburgalar ve yay.</summary>
        private static void Kubbe(NHLandmarks.Part p, Vector3 c, float r, float h, int seg, int hal, int kab, float a0 = 0, float a1 = 360)
        {
            Vector2[] pr = new Vector2[hal + 1]; for (int i = 0; i <= hal; i++) { float a = i * 90f / hal * Rad; pr[i] = V(Mathf.Max(.01f, Mathf.Cos(a) * r), Mathf.Sin(a) * h); }
            Don(p, NHMat.Solid, c, pr, seg, NHCol.Lead, Duz, a0, a1);
            for (int q = 0; q < kab; q++)
            {
                float a = Mathf.Lerp(a0, a1, q / (float)kab) * Rad; Vector3 e = Yon(a), t = new Vector3(-e.z, 0, e.x);
                for (int j = 0; j < hal - 1; j++)
                {
                    Vector3 S(int i, float w, float y) => c + e * (pr[i].x * (1 + y)) + t * (w * Mathf.Max(.25f, pr[i].x / r)) + Vector3.up * (pr[i].y * (1 + y));
                    float g = r * .009f, up = .009f; Q(p, NHMat.Solid, S(j, -g, 0), S(j + 1, -g, 0), S(j + 1, 0, up), S(j, 0, up), NHCol.Lead, Duz); Q(p, NHMat.Solid, S(j, 0, up), S(j + 1, 0, up), S(j + 1, g, 0), S(j, g, 0), NHCol.Lead, Duz);
                }
            }
        }

        /// <summary>Altın alem: üst üste küreler, büyüklerde hilal.</summary>
        private static void Alem(NHLandmarks.Part p, Vector3 c, float h, bool hilal)
        {
            float r = h * .13f; int seg = hilal ? 12 : 5;
            Vector2[] pr = hilal ? new[] { V(r * .8f, -.05f * h), V(r * .35f, .06f * h), V(r, .16f * h), V(r * 1.05f, .22f * h), V(r * .3f, .32f * h), V(r * .7f, .40f * h), V(r * .22f, .49f * h), V(r * .45f, .55f * h), V(r * .12f, .62f * h), V(r * .1f, .765f * h) }
                : new[] { V(r * .4f, -.05f * h), V(r, .25f * h), V(r * .25f, .48f * h), V(.01f, h) };
            Don(p, NHMat.PaintChrome, c, pr, seg, Altin, Duz); if (!hilal) return;
            Vector3 o = c + Vector3.up * (h * .873f); float R = h * .155f, t = h * .018f; const int N = 14;
            // Dış daire ile yukarı kaydırılmış iç daire arasında, uçları yukarı bakan hilal.
            Vector3 D(int i, float z) { float a = (125f + 290f * i / N) * Rad; return o + new Vector3(Mathf.Cos(a) * R, Mathf.Sin(a) * R, z); }
            Vector3 I(int i, float z) { float a = (125f + 290f * i / N) * Rad, w = Mathf.Sin(Mathf.PI * i / N) * .38f; return o + new Vector3(Mathf.Cos(a) * R * (1 - w), Mathf.Sin(a) * R * (1 - w), z); }
            for (int i = 0; i < N; i++)
            {
                Q(p, NHMat.PaintChrome, D(i, -t), I(i, -t), I(i + 1, -t), D(i + 1, -t), Altin, Duz); Q(p, NHMat.PaintChrome, D(i + 1, t), I(i + 1, t), I(i, t), D(i, t), Altin, Duz);
                Q(p, NHMat.PaintChrome, D(i, t), D(i, -t), D(i + 1, -t), D(i + 1, t), Altin, Duz); Q(p, NHMat.PaintChrome, I(i, -t), I(i, t), I(i + 1, t), I(i + 1, -t), Altin, Duz);
            }
        }

        /// <summary>Sivri kemer eğrisi: soldan sağa 2n+1 nokta; a yarı açıklık, y yükseklik.</summary>
        private static Vector2[] Sivri(float a, float y, int n)
        {
            if (y < a) { Vector2[] e = new Vector2[2 * n + 1]; for (int i = 0; i <= 2 * n; i++) { float b = Mathf.PI * (1 - i / (2f * n)); e[i] = V(Mathf.Cos(b) * a, Mathf.Sin(b) * y); } return e; } // basık kemer
            float q = (a * a + y * y) / (2 * a), t = Mathf.Asin(Mathf.Min(1, y / q)); Vector2[] o = new Vector2[2 * n + 1];
            for (int i = 0; i <= n; i++) { float b = t * i / n; o[2 * n - i] = V(a - q + q * Mathf.Cos(b), q * Mathf.Sin(b)); o[i] = V(-o[2 * n - i].x, o[2 * n - i].y); }
            return o;
        }

        /// <summary>Kemer boyunca dışarı taşan çerçeve; inis: kemer altındaki dik sövenin boyu.</summary>
        private static void Cerceve(NHLandmarks.Part p, Yuz f, float u, float v, float a, float y, float inis, float en, float d, int n, NHCol col)
        {
            Vector2[] k = Sivri(a, y, n); List<Vector2> i = new List<Vector2>(), o = new List<Vector2>(); float mx = (a + en) / a, my = (y + en) / y;
            if (inis > 0) { i.Add(V(-a, -inis)); o.Add(V(-a - en, -inis)); }
            foreach (Vector2 q in k) { i.Add(q); o.Add(V(q.x * mx, q.y * my)); }
            if (inis > 0) { i.Add(V(a, -inis)); o.Add(V(a + en, -inis)); }
            for (int j = 0; j < i.Count - 1; j++)
            {
                Vector3 I(int s, float e) => f.P(u + i[s].x, v + i[s].y, e); Vector3 O(int s, float e) => f.P(u + o[s].x, v + o[s].y, e);
                Q(p, O(j, d), O(j + 1, d), I(j + 1, d), I(j, d), col); Q(p, O(j, 0), O(j + 1, 0), O(j + 1, d), O(j, d), col); Q(p, I(j, d), I(j + 1, d), I(j + 1, 0), I(j, 0), col);
            }
        }

        private static int sayac;
        /// <summary>Taş çerçeveli kemerli pencere; v alt kenar. Camların ışığı pencereden pencereye değişir.</summary>
        private static void Pencere(NHLandmarks.Part p, Yuz f, float u, float v, float w, float h, int n = 3)
        {
            float a = w * .5f, y = a * 1.2f, s = h - y; Vector2[] k = Sivri(a, y, n); sayac++; NHCol cam = sayac * 7 % 11 < 3 ? NHCol.WoodDark : NHCol.Wood; const float d = .04f;
            for (int i = 0; i < k.Length - 1; i++) Q(p, NHMat.Lamp, f.P(u + k[i].x, v, d), f.P(u + k[i].x, v + s + k[i].y, d), f.P(u + k[i + 1].x, v + s + k[i + 1].y, d), f.P(u + k[i + 1].x, v, d), cam, Duz);
            void Cubuk(float u0, float v0, float u1, float v1) => Q(p, NHMat.Solid, f.P(u0, v0, .1f), f.P(u0, v1, .1f), f.P(u1, v1, .1f), f.P(u1, v0, .1f), NHCol.Grey, Duz);
            Cubuk(u - .06f, v, u + .06f, v + h - .1f); Cubuk(u - a, v + s * .5f - .05f, u + a, v + s * .5f + .05f); Cubuk(u - a, v + s - .07f, u + a, v + s + .07f);
            Cerceve(p, f, u, v + s, a, y, s, .28f, .3f, n, Silme); Kutu(p, f, u - a - .45f, u + a + .45f, v - .3f, v, 0, .45f, Silme, Tas, false, true);
        }

        /// <summary>Kemer gözlü duvar parçası (üzengiden yukarısı): iki yüz, kemer altı, iki renkli kemer taşları.</summary>
        private static void Kemerli(NHLandmarks.Part p, Yuz f, float u0, float u1, float v, float a, float y, float ust, float t, bool cift, int n = 5)
        {
            Vector2[] k = Sivri(a, y, n); float c = (u0 + u1) * .5f;
            void Yan(Yuz g, bool tas)
            {
                Q(p, g.P(u0, v, 0), g.P(u0, ust, 0), g.P(c - a, ust, 0), g.P(c - a, v, 0), Duvar); Q(p, g.P(c + a, v, 0), g.P(c + a, ust, 0), g.P(u1, ust, 0), g.P(u1, v, 0), Duvar);
                for (int i = 0; i < k.Length - 1; i++)
                {
                    Q(p, g.P(c + k[i].x, v + k[i].y, 0), g.P(c + k[i].x, ust, 0), g.P(c + k[i + 1].x, ust, 0), g.P(c + k[i + 1].x, v + k[i + 1].y, 0), Duvar); if (!tas) continue;
                    Vector2 D(int j) => V(k[j].x * (1 + .5f / a), k[j].y * (1 + .5f / y));
                    Q(p, g.P(c + D(i).x, v + D(i).y, .05f), g.P(c + D(i + 1).x, v + D(i + 1).y, .05f), g.P(c + k[i + 1].x, v + k[i + 1].y, .05f), g.P(c + k[i].x, v + k[i].y, .05f), i % 2 == 0 ? NHCol.Grey : NHCol.White);
                }
            }
            Yan(f, true); Yan(new Yuz(f.P(u0 + u1, 0, -t), -f.n), cift);
            for (int i = 0; i < k.Length - 1; i++) Q(p, f.P(c + k[i].x, v + k[i].y, 0), f.P(c + k[i + 1].x, v + k[i + 1].y, 0), f.P(c + k[i + 1].x, v + k[i + 1].y, -t), f.P(c + k[i].x, v + k[i].y, -t), Silme);
        }

        private static void Sutun(NHLandmarks.Part p, float x, float z, float y, float h, float r)
        {
            Don(p, NHMat.Solid, new Vector3(x, y, z), new[] { V(r * 1.5f, 0), V(r * 1.5f, .25f), V(r * 1.15f, .5f), V(r, .55f), V(r * .88f, h - .95f), V(r * 1.05f, h - .9f), V(r * 1.05f, h - .78f), V(r * 1.55f, h - .2f) }, 10, NHCol.White, Tas);
            Blok(p, x - .55f, x + .55f, y + h - .22f, y + h, z - .55f, z + .55f, Silme, false, true); p.c.Box(p.m.M, new Vector3(x, y + h * .5f, z), new Vector3(r * 2, h, r * 2));
        }

        private static void Fener(NHLandmarks.Part p, float x, float z, float y, float ip)
        {
            p.m.Beam(NHMat.Solid, new Vector3(x, y, z), new Vector3(x, y + ip, z), .05f, NHCol.DarkGrey);
            Don(p, NHMat.Lamp, new Vector3(x, y - .7f, z), new[] { V(.02f, 0), V(.3f, .15f), V(.34f, .5f), V(.12f, .75f) }, 6, NHCol.WarmWhite, Duz);
        }

        /// <summary>Üst kenarın ortasından dışarı inen, yan duvarlı merdiven. Çarpışma basamak burunlarından geçen rampadır.</summary>
        private static void Merdiven(NHLandmarks.Part p, Vector3 ust, Vector3 dis, float en, float in_)
        {
            Yuz f = new Yuz(ust, dis); int n = Mathf.Max(1, Mathf.RoundToInt(in_ / .1667f)); float h = in_ / n, g = .34f, L = (n - 1) * g, x = en * .5f;
            for (int i = 0; i < n; i++)
            {
                Q(p, f.P(-x, -(i + 1) * h, i * g), f.P(-x, -i * h, i * g), f.P(x, -i * h, i * g), f.P(x, -(i + 1) * h, i * g), Silme);
                if (i < n - 1) Q(p, f.P(-x, -(i + 1) * h, (i + 1) * g), f.P(-x, -(i + 1) * h, i * g), f.P(x, -(i + 1) * h, i * g), f.P(x, -(i + 1) * h, (i + 1) * g), NHCol.LightGrey);
            }
            Carp(p, f.P(-x, -in_, L + g * .5f), f.P(-x, 0, -g * .5f), f.P(x, 0, -g * .5f), f.P(x, -in_, L + g * .5f));
            for (int s = -1; s <= 1; s += 2)
            {
                float a = s < 0 ? -x - .6f : x, b = a + .6f, t0 = .75f, t1 = -in_ + .75f, dip = -in_ - 1f; Vector3[] q = {
                    f.P(a, dip, 0), f.P(a, t0, 0), f.P(a, t1, L), f.P(a, dip, L), f.P(b, dip, L), f.P(b, t1, L), f.P(b, t0, 0), f.P(b, dip, 0),
                    f.P(a, t1, L), f.P(a, t0, 0), f.P(b, t0, 0), f.P(b, t1, L), f.P(a, dip, L), f.P(a, t1, L), f.P(b, t1, L), f.P(b, dip, L) };
                for (int i = 0; i < 16; i += 4) { Q(p, q[i], q[i + 1], q[i + 2], q[i + 3], Duvar); Carp(p, q[i], q[i + 1], q[i + 2], q[i + 3]); }
            }
        }

        private static void Korkuluk(NHLandmarks.Part p, Yuz f, float u0, float u1, float y)
        {
            Kutu(p, f, u0, u1, y - .02f, y + .9f, -.6f, -.3f, Duvar, Tas, true); Kutu(p, f, u0, u1, y + .9f, y + 1.05f, -.7f, -.2f, Silme, Tas, false, true);
            int n = Mathf.Max(1, Mathf.RoundToInt((u1 - u0) / 7f)); for (int i = 0; i <= n; i++) { float u = Mathf.Lerp(u0 + .35f, u1 - .35f, i / (float)n); Kutu(p, f, u - .35f, u + .35f, y - .02f, y + 1.3f, -.8f, -.1f, Silme, Tas); }
        }

        /// <summary>Avlu taçkapısı: içinden geçilen kemerli kütle, önünde merdiven. f.o eşik ortasında, dış yüzdedir.</summary>
        private static void Tackapi(NHLandmarks.Part p, Yuz f, float x, float h, float kal, float cik)
        {
            Kutu(p, f, -x, x, Y0 - YC - .05f, 0, -cik + .15f, 0, Silme, Tas, true); // duvarın dışına taşan eşik zemini
            const float a = 2.75f, s = 4.6f, k = 3.6f; Kutu(p, f, -x, -a, 0, s, -kal, 0, Duvar, Tas, true); Kutu(p, f, a, x, 0, s, -kal, 0, Duvar, Tas, true); Kemerli(p, f, -x, x, s, a, k, h, kal, true, 7);
            for (int q = -1; q <= 1; q += 2)
            {
                Yuz g = new Yuz(f.P(q * x, 0, -kal * .5f), f.r * q); Q(p, g.P(-kal * .5f, s, 0), g.P(-kal * .5f, h, 0), g.P(kal * .5f, h, 0), g.P(kal * .5f, s, 0), Duvar);
                Kutu(p, f, q * (x - .5f) - .5f, q * (x - .5f) + .5f, -.02f, h, 0, .35f, Silme, Tas); Don(p, NHMat.Solid, f.P(q * (x - .8f), h + .6f, -kal * .5f), new[] { V(.75f, 0), V(.75f, 2.2f), V(.95f, 2.4f), V(.95f, 2.6f) }, 8, Duvar, Tas, 0, 360, true); Kubbe(p, f.P(q * (x - .8f), h + 3.2f, -kal * .5f), .9f, .9f, 8, 3, 0); Alem(p, f.P(q * (x - .8f), h + 4.1f, -kal * .5f), 1f, false);
                Kutu(p, f, q * (x + a) * .5f - .8f, q * (x + a) * .5f + .8f, 1.4f, 4.2f, 0, .12f, NHCol.Teal, Duz, false, false, NHMat.PaintMatte); // çini pano
            }
            Kutu(p, f, -x, x, h - .02f, h + .6f, -kal, 0, Duvar, Tas); Kutu(p, f, -x - .4f, x + .4f, h - .3f, h + .1f, -kal - .4f, .55f, Silme, Tas, false, true); Kutu(p, f, -x - .2f, x + .2f, h - .65f, h - .3f, -kal - .2f, .4f, Silme, Tas, false, true);
            Cerceve(p, f, 0, s, a + .55f, k + .6f, s, .35f, .25f, 7, Silme);
            Kutu(p, f, -3.2f, 3.2f, h - 2.4f, h - 1.1f, 0, .1f, NHCol.P4, Duz, false, true, NHMat.PaintMatte); Kutu(p, f, -2.8f, 2.8f, h - 1.95f, h - 1.55f, .1f, .16f, Altin, Duz, false, true, NHMat.PaintChrome); // kitabe
            Kubbe(p, f.P(0, h + .6f, -kal * .5f), Mathf.Min(kal * .5f, x * .6f), kal * .4f, 16, 4, 0); Alem(p, f.P(0, h + .6f + kal * .4f, -kal * .5f), 2f, false);
            p.c.Box(p.m.M, f.P(0, (s + k + h) * .5f, -kal * .5f), new Vector3(Mathf.Abs(f.r.x) * x * 2 + Mathf.Abs(f.n.x) * kal, h - s - k, Mathf.Abs(f.r.z) * x * 2 + Mathf.Abs(f.n.z) * kal));
            Merdiven(p, f.o, f.n, x * 2, YC - Y0);
        }

        // ---- bölümler ----

        private static void Teras(NHLandmarks.Part p)
        {
            const float x0 = -88, x1 = 54, z0 = -89, z1 = 88; float cx = (x0 + x1) * .5f, cz = (z0 + z1) * .5f;
            p.m.TexBox(NHMat.Pave, new Vector3(cx, Y0 - .3f, cz), new Vector3(x1 - x0 + .6f, .6f, z1 - z0 + .6f), 4f, true); Blok(p, x0, x1, Alt, Y0 - .6f, z0, z1, Duvar);
            p.c.Box(p.m.M, new Vector3(cx, (Alt + Y0) * .5f, cz), new Vector3(x1 - x0 + .6f, Y0 - Alt, z1 - z0 + .6f));
            const float en = 8f, dus = 6f; Yuz on = new Yuz(new Vector3(0, 0, z0 - .3f), Vector3.back), bati = new Yuz(new Vector3(x0 - .3f, 0, 0), Vector3.left), arka = new Yuz(new Vector3(0, 0, z1 + .3f), Vector3.forward), dogu = new Yuz(new Vector3(x1 + .3f, 0, 0), Vector3.right);
            // Ön ve terasın yanındaki merdivenler 6 m iner; düz arazide alt basamaklar toprağın içinde kalır.
            Merdiven(p, new Vector3(0, Y0, z0 - .3f), Vector3.back, en * 2 + 6, dus); Korkuluk(p, on, x0, -11.6f, Y0); Korkuluk(p, on, 11.6f, x1, Y0); Korkuluk(p, arka, -x1, -x0, Y0); Korkuluk(p, dogu, z0, z1, Y0);
            float[] m = { ZA, 40f }; float u = -z1; foreach (float z in new[] { m[1], m[0] }) { Merdiven(p, new Vector3(x0 - .3f, Y0, z), Vector3.left, en * 2, dus); Korkuluk(p, bati, u, -z - en - .6f, Y0); u = -z + en + .6f; }
            Korkuluk(p, bati, u, -z0, Y0);
            // Teras altı (müze, galeri) cephesi: arazi alçaldıkça görünür.
            for (int i = 0; i < 22; i++) { float z = z0 + 6 + i * 7.9f; if (Mathf.Abs(z - m[0]) < 11 || Mathf.Abs(z - m[1]) < 11) continue; Pencere(p, bati, -z, -6.4f, 3.4f, 5.4f, 4); }
            for (float z = z0 + 2; z < z1; z += 7.9f) if (Mathf.Abs(z - m[0]) > 9.4f && Mathf.Abs(z - m[1]) > 9.4f) Kutu(p, bati, -z - .5f, -z + .5f, Alt, .4f, 0, .5f, Silme, Tas);
            // Terastaki cam tonoz (müze ışıklığı), ağaçlar, aydınlatma direkleri.
            Blok(p, -72, -62, Y0 - .02f, Y0 + .7f, -9, 9, Silme, true);
            for (int i = 0; i < 8; i++) { Vector3 T(int j, float z) { float a = (180 - j * 22.5f) * Rad; return new Vector3(-67 + Mathf.Cos(a) * 4.6f, Y0 + .7f + Mathf.Sin(a) * 2.6f, z); } Q(p, NHMat.Paint, T(i, -8.6f), T(i, 8.6f), T(i + 1, 8.6f), T(i + 1, -8.6f), NHCol.Glass, Duz); for (int s = -1; s <= 1; s += 2) { Vector3 o = new Vector3(-67, Y0 + .7f, s * 8.6f), a = T(i, s * 8.6f), b = T(i + 1, s * 8.6f); Q(p, NHMat.Paint, o, s < 0 ? a : b, s < 0 ? b : a, o, NHCol.Glass, Duz); } p.m.Beam(NHMat.Solid, T(i, -8.6f), T(i, 8.6f), .16f, NHCol.LightGrey); }
            p.c.Box(p.m.M, new Vector3(-67, Y0 + 1.8f, 0), new Vector3(8, 2.4f, 17));
            for (int i = 0; i < 8; i++)
            {
                float z = -72 + i * 20f; if (Mathf.Abs(z - ZA) < 6) z += 8; Blok(p, -56, -53.6f, Y0 - .02f, Y0 + .6f, z - 1.2f, z + 1.2f, Silme, true);
                Don(p, NHMat.Solid, new Vector3(-54.8f, Y0 + .5f, z), new[] { V(.18f, 0), V(.18f, .9f), V(1.05f, 1.3f), V(1.15f, 2.6f), V(.75f, 5.2f), V(.02f, 7.6f) }, 8, i % 2 == 0 ? NHCol.Leaf1 : NHCol.Leaf3, Duz);
                Direk(p, -80, z + 9);
            }
            for (int s = -1; s <= 1; s += 2) { Direk(p, s * 15, z0 + 2.2f); Direk(p, s * 30, z0 + 2.2f); }
        }
        private static void Direk(NHLandmarks.Part p, float x, float z)
        {
            Don(p, NHMat.Solid, new Vector3(x, Y0, z), new[] { V(.22f, 0), V(.2f, .5f), V(.08f, .6f), V(.07f, 4.4f), V(.2f, 4.5f) }, 6, NHCol.DarkGrey, Duz); Don(p, NHMat.Lamp, new Vector3(x, Y0 + 4.5f, z), new[] { V(.18f, 0), V(.27f, .3f), V(.02f, .62f) }, 6, NHCol.WarmWhite, Duz); p.c.Box(p.m.M, new Vector3(x, Y0 + 2.2f, z), new Vector3(.3f, 4.4f, .3f));
        }

        private static void Avlu(NHLandmarks.Part p)
        {
            const float ust = 14.3f, dam = 13.9f, tav = 12.9f, s = YC + 4.6f; float ix = 4.5f * B, iz0 = ZF + B, iz1 = ZH - B; // iç açıklık 59.4 x 59.4
            Blok(p, -W, W, Y0 - .05f, YC - .3f, ZF, ZQ, Duvar); p.m.TexBox(NHMat.Pave, new Vector3(0, YC - .15f, (ZF + ZQ) * .5f), new Vector3(W * 2 + .3f, .3f, ZQ - ZF + .3f), 3f, true); p.c.Box(p.m.M, new Vector3(0, (Y0 + YC) * .5f, (ZF + ZQ) * .5f), new Vector3(W * 2 + .3f, YC - Y0, ZQ - ZF + .3f));
            // Zemin deseni: mermer kuşaklar.
            void Serit(float x0, float x1, float z0, float z1, NHCol c, float y = YC + .02f) => Q(p, new Vector3(x0, y, z0), new Vector3(x0, y, z1), new Vector3(x1, y, z1), new Vector3(x1, y, z0), c);
            foreach (float r in new[] { 12f, 20f, 27.5f }) for (int q = -1; q <= 1; q += 2) { Serit(-r - .5f, r + .5f, ZA + q * r - .5f, ZA + q * r + .5f, NHCol.White); Serit(q * r - .5f, q * r + .5f, ZA - r + .5f, ZA + r - .5f, NHCol.White); }
            for (int q = -1; q <= 1; q += 2) { Serit(-1.6f, 1.6f, q < 0 ? iz0 : ZA + 12.5f, q < 0 ? ZA - 12.5f : iz1, NHCol.Grey, YC + .035f); Serit(q < 0 ? -ix : 12.5f, q < 0 ? -12.5f : ix, ZA - 1.6f, ZA + 1.6f, NHCol.Grey, YC + .035f); }

            // Dış duvarlar, kapı boşlukları ve iki sıra pencere.
            Yuz[] dis = { new Yuz(new Vector3(0, 0, ZF), Vector3.back), new Yuz(new Vector3(-W, 0, ZA), Vector3.left), new Yuz(new Vector3(W, 0, ZA), Vector3.right) }; float[] yari = { W, (ZH - ZF) * .5f, (ZH - ZF) * .5f }; int[] goz = { 13, 11, 11 };
            for (int k = 0; k < 3; k++)
            {
                Yuz f = dis[k]; float L = yari[k]; const float g = 2.9f; Kutu(p, f, -L, -g, YC - .05f, ust, -.9f, 0, Duvar, Tas, true); Kutu(p, f, g, L, YC - .05f, ust, -.9f, 0, Duvar, Tas, true); Kutu(p, f, -g, g, 12.3f, ust, -.9f, 0, Duvar, Tas, true, true);
                Kutu(p, f, -L - .3f, L + .3f, ust - .15f, ust + .3f, -1.1f, .45f, Silme, Tas, false, true); for (int q = -1; q <= 1; q += 2) Kutu(p, f, q < 0 ? -L : 6.6f, q < 0 ? -6.6f : L, YC - .3f, YC + .05f, 0, .3f, Silme, Tas, false, true);
                for (int i = 0; i < goz[k]; i++) { float u = (i - (goz[k] - 1) * .5f) * B; if (Mathf.Abs(u) < 7f) continue; Pencere(p, f, u, YC + 1.3f, 2.1f, 4.2f); Pencere(p, f, u, YC + 7f, 1.5f, 2.4f, 2); if (i > 0) Kutu(p, f, u - B * .5f - .4f, u - B * .5f + .4f, Y0, ust, 0, .4f, Silme, Tas); }
            }
            Tackapi(p, new Yuz(new Vector3(0, YC, ZF - 2.4f), Vector3.back), 6.4f, 15f, 4.2f, 2.4f); for (int q = -1; q <= 1; q += 2) Tackapi(p, new Yuz(new Vector3(q * (W + 2.1f), YC, ZA), new Vector3(q, 0, 0)), 5.4f, 12.2f, 3.6f, 2.1f);

            // Revak: kemer dizileri, sütunlar, tavan ve küçük kubbeler.
            void Dizi(Vector3 o, Vector3 yon, int n) { Yuz f = new Yuz(o + yon * .35f, yon); for (int i = 0; i < n; i++) Kemerli(p, f, (i - n * .5f) * B, (i + 1 - n * .5f) * B, s, 2.75f, 3.1f, tav + .02f, .7f, false); }
            Vector3 O(float x, float z) => new Vector3(x, 0, z);
            for (int q = -1; q <= 1; q += 2) { Dizi(O(q * ix, ZA), new Vector3(-q, 0, 0), 11); Dizi(O(q * (ix + B), ZA), new Vector3(-q, 0, 0), 11); }
            Dizi(O(0, iz0), Vector3.forward, 13); Dizi(O(0, iz1), Vector3.back, 13);
            for (int i = 0; i < 12; i++) for (int j = 0; j < 10; j++) { float x = (i - 5.5f) * B, z = iz0 + j * B; if (Mathf.Abs(x) > ix - 1 || j == 0 || j == 9) Sutun(p, x, z, YC, 4.6f, .42f); }
            Blok(p, -W + .5f, W - .5f, tav, dam, ZF + .5f, iz0 + .35f, Duvar, true, true); Blok(p, -W + .5f, W - .5f, tav, dam, iz1 - .35f, ZH + .1f, Duvar, true, true);
            for (int q = -1; q <= 1; q += 2) Blok(p, q < 0 ? -W + .5f : ix - .35f, q < 0 ? -ix + .35f : W - .5f, tav, dam, iz0 + .35f, iz1 - .35f, Duvar, true, true);
            // İç cephe saçağı ve altındaki ince ışık çizgisi.
            Yuz[] ic = { new Yuz(O(0, iz0 + .35f), Vector3.forward), new Yuz(O(0, iz1 - .35f), Vector3.back), new Yuz(O(-ix + .35f, ZA), Vector3.right), new Yuz(O(ix - .35f, ZA), Vector3.left) };
            foreach (Yuz f in ic) { Kutu(p, f, -ix + .35f, ix - .35f, tav + .3f, tav + .7f, -.1f, .35f, Silme, Tas, false, true); Kutu(p, f, -ix, ix, tav + .7f, ust, -.3f, .6f, Silme, Tas, false, true); Kutu(p, f, -ix + .4f, ix - .4f, tav + .12f, tav + .22f, 0, .08f, NHCol.WarmWhite, Duz, false, true, NHMat.Lamp); }
            for (int i = 0; i < 13; i++) for (int j = 0; j < 11; j++)
            {
                if (i > 1 && i < 11 && j > 0 && j < 10) continue; if (i == 6 && j == 0) continue; float x = (i - 6) * B, z = ZF + (j + .5f) * B; bool ana = i == 6 && j == 10; float y = dam + (ana ? 1.6f : 0);
                Don(p, NHMat.Solid, new Vector3(x, dam - .02f, z), new[] { V(2.85f, 0), V(2.85f, y - dam + .75f), V(3.02f, y - dam + .8f), V(3.02f, y - dam + 1f), V(2.7f, y - dam + 1.02f) }, 16, Duvar, Tas); Kubbe(p, new Vector3(x, y + .98f, z), 2.72f, ana ? 2.5f : 1.9f, 16, 5, 0); Alem(p, new Vector3(x, y + .98f + (ana ? 2.5f : 1.9f), z), 1.1f, false);
                if (i == 1 || i == 11 || j == 0 || j == 10) Fener(p, x, z, s + 1.2f, tav - s - 1.2f);
            }
        }

        private static void Sadirvan(NHLandmarks.Part p)
        {
            Vector3 c = new Vector3(0, YC, ZA); Color32 d = Duz; // çatı yarıçapı 7.1 m (OpenStreetMap)
            Don(p, NHMat.Solid, c, new[] { V(7.2f, 0), V(7.2f, .17f), V(6.9f, .17f), V(6.9f, .34f), V(.1f, .34f) }, 8, Silme, Tas, 22.5f, 382.5f, true);
            Don(p, NHMat.Solid, c, new[] { V(3.6f, .3f), V(3.6f, 1.5f), V(3.8f, 1.55f), V(3.8f, 1.75f), V(3.4f, 1.75f), V(3.4f, 1.3f) }, 8, NHCol.White, Tas, 22.5f, 382.5f, true); Don(p, NHMat.Paint, c, new[] { V(3.42f, 1.5f), V(.02f, 1.5f) }, 8, NHCol.P6, d, 22.5f, 382.5f);
            Don(p, NHMat.Solid, c, new[] { V(.5f, 1.3f), V(.35f, 2.2f), V(1.1f, 2.5f), V(1.15f, 2.65f), V(.9f, 2.6f), V(.12f, 2.55f), V(.02f, 3.2f) }, 12, NHCol.White, Tas); p.c.Box(p.m.M, c + Vector3.up * .9f, new Vector3(6.6f, 1.8f, 6.6f)); p.c.Box(p.m.M, c + Vector3.up * .17f, new Vector3(12.6f, .34f, 12.6f));
            float ap = 6.1f * Mathf.Cos(22.5f * Rad), yk = 6.1f * Mathf.Sin(22.5f * Rad);
            for (int i = 0; i < 8; i++)
            {
                Vector3 e = Yon((i * 45 + 22.5f) * Rad); Sutun(p, e.x * 6.1f, ZA + e.z * 6.1f, YC + .3f, 3.6f, .27f); Vector3 n = Yon(i * 45 * Rad); Kemerli(p, new Yuz(c + n * (ap + .22f), n), -yk - .09f, yk + .09f, 3.9f, yk - .4f, 2.3f, 6.9f, .44f, false, 4);
                p.m.Cylinder(NHMat.PaintChrome, c + n * 3.75f + Vector3.up * .85f, .07f, .07f, .18f, 6, Altin); Blok(p, n.x * 5 - .3f, n.x * 5 + .3f, YC + .34f, YC + .75f, ZA + n.z * 5 - .3f, ZA + n.z * 5 + .3f, NHCol.White);
            }
            Don(p, NHMat.Solid, c, new[] { V(6.2f, 6.75f), V(7.4f, 6.6f), V(7.4f, 6.85f), V(5.1f, 7.5f), V(4.9f, 7.5f), V(4.9f, 8.3f), V(5.2f, 8.35f), V(5.2f, 8.6f), V(4.7f, 8.6f) }, 8, Silme, Tas, 22.5f, 382.5f, true); Don(p, NHMat.Solid, c, new[] { V(.05f, 6.72f), V(6.3f, 6.72f) }, 8, Silme, Tas, 22.5f, 382.5f); // tavan aşağı bakar
            Kubbe(p, c + Vector3.up * 8.6f, 4.75f, 3.9f, 24, 7, 16); Alem(p, c + Vector3.up * 12.4f, 2.2f, true); Fener(p, 0, ZA, YC + 5.4f, 1.3f);
        }

        private static void Harim(NHLandmarks.Part p)
        {
            const float y1 = 17f, y2 = 27f, bx = 37.5f, bz0 = 5.5f, bz1 = 78.5f, kap = 4.2f, nis = 3f; Vector3 K = new Vector3(0, 0, ZD);
            // Alt kütle: giriş nişi için ön dilim ikiye ayrılır.
            Blok(p, -W, W, YC - .1f, y1, nis, ZQ, Duvar, true); Blok(p, -W, -kap, YC - .1f, y1, ZH, nis + .1f, Duvar, true); Blok(p, kap, W, YC - .1f, y1, ZH, nis + .1f, Duvar, true); Blok(p, -kap, kap, 14f, y1, ZH, nis + .1f, Duvar, true, true); Korn(p, -W, W, ZH, ZQ, y1);
            Yuz on = new Yuz(new Vector3(0, 0, ZH), Vector3.back), arka = new Yuz(new Vector3(0, 0, ZQ), Vector3.forward), sol = new Yuz(new Vector3(-W, 0, (ZH + ZQ) * .5f), Vector3.left), sag = new Yuz(new Vector3(W, 0, (ZH + ZQ) * .5f), Vector3.right);
            for (int i = 0; i < 13; i++)
            {
                float u = (i - 6) * 6.4f; foreach (Yuz f in new[] { sol, sag, arka }) { if (f.n.z > .5f && i == 6) continue; Pencere(p, f, u, YC + 1.4f, 2.6f, 5.2f, 4); Pencere(p, f, u, YC + 8f, 2f, 3.4f); }
                if (Mathf.Abs(i - 6) > 0 && Mathf.Abs(i - 6) < 6) Pencere(p, on, (i - 6) * B, YC + 1.2f, 2.3f, 4.6f);
                if (i > 0) foreach (Yuz f in new[] { sol, sag, arka }) { Kutu(p, f, u - 3.9f, u - 2.5f, Y0, 13.6f, 0, 1.3f, Duvar, Tas, true); Kutu(p, f, u - 3.7f, u - 2.7f, 13.6f, 15.6f, 0, .8f, Duvar, Tas); Kutu(p, f, u - 4f, u - 2.4f, 13.45f, 13.75f, 0, 1.45f, Silme, Tas, false, true); }
            }
            foreach (Yuz f in new[] { sol, sag, arka }) Kutu(p, f, -42.4f, 42.4f, YC + 7f, YC + 7.35f, 0, .3f, Silme, Tas, false, true);
            Blok(p, -4.5f, 4.5f, Y0, 15f, ZQ - .1f, ZQ + 1.8f, Duvar, true); Blok(p, -4.8f, 4.8f, 15f, 15.5f, ZQ - .1f, ZQ + 2.1f, Silme, false, true); Pencere(p, new Yuz(new Vector3(0, 0, ZQ + 1.8f), Vector3.forward), 0, 8, 2.4f, 5f, 4); // mihrap çıkıntısı

            // Giriş nişi: ana kapı 5 x 6.5 m.
            Kemerli(p, new Yuz(new Vector3(0, 0, ZH - .25f), Vector3.back), -kap - .6f, kap + .6f, YC + 5f, 3.7f, 4.4f, 14.6f, .5f, false, 8); for (int q = -1; q <= 1; q += 2) { Kutu(p, on, q * 4.25f - .55f, q * 4.25f + .55f, YC, YC + 5, -.3f, .25f, Silme, Tas, true); Kutu(p, new Yuz(new Vector3(q * kap, YC, -1f), new Vector3(-q, 0, 0)), -3f, 3f, 1f, 5.4f, 0, .08f, NHCol.Teal, Duz, false, true, NHMat.PaintMatte); Kutu(p, new Yuz(new Vector3(q * kap, YC, -1f), new Vector3(-q, 0, 0)), -3.2f, 3.2f, 5.4f, 5.7f, 0, .16f, Altin, Duz, false, true, NHMat.PaintChrome); }
            Yuz kapi = new Yuz(new Vector3(0, YC, nis), Vector3.back); Kutu(p, kapi, -3.2f, -2.5f, 0, 7.2f, 0, .6f, NHCol.White, Tas, true); Kutu(p, kapi, 2.5f, 3.2f, 0, 7.2f, 0, .6f, NHCol.White, Tas, true); Kutu(p, kapi, -3.2f, 3.2f, 6.5f, 7.3f, 0, .65f, NHCol.White, Tas, false, true);
            Kutu(p, kapi, -2.4f, 2.4f, 7.6f, 8.6f, 0, .1f, NHCol.P4, Duz, false, true, NHMat.PaintMatte); Kutu(p, kapi, -2.1f, 2.1f, 7.95f, 8.25f, .1f, .16f, Altin, Duz, false, true, NHMat.PaintChrome);
            for (int q = -1; q <= 1; q += 2)
            {
                float a = q < 0 ? -2.5f : .03f; Kutu(p, kapi, a, a + 2.47f, 0, 6.5f, 0, .2f, NHCol.WoodDark, Duz);
                for (int r = 0; r < 4; r++) { float v = .35f + r * 1.55f; Kutu(p, kapi, a + .3f, a + 2.17f, v, v + 1.25f, .2f, .28f, NHCol.Wood, Duz, false, true); Kutu(p, kapi, a + .75f, a + 1.72f, v + .3f, v + .95f, .28f, .33f, NHCol.WoodDark, Duz, false, true); }
                p.m.Cylinder(NHMat.PaintChrome, kapi.P(q * .35f, 2.6f, .4f), .06f, .06f, .9f, 6, Altin);
            }
            Fener(p, 0, -1f, 11.5f, 2.5f);

            // Alt dam küçük kubbeleri.
            void Kucuk(float x, float z) { Don(p, NHMat.Solid, new Vector3(x, y1, z), new[] { V(2.5f, 0), V(2.5f, .9f), V(2.65f, .95f), V(2.65f, 1.15f), V(2.4f, 1.17f) }, 14, Duvar, Tas); Kubbe(p, new Vector3(x, y1 + 1.15f, z), 2.42f, 1.9f, 14, 4, 0); Alem(p, new Vector3(x, y1 + 3.05f, z), 1.1f, false); }
            for (int i = 0; i < 11; i++) { Kucuk(-40.1f, 9 + i * 6.5f); Kucuk(40.1f, 9 + i * 6.5f); } for (int i = 0; i < 13; i++) Kucuk((i - 6) * 6.6f, 0);

            // İkinci kademe.
            Blok(p, -bx, bx, y1 - .1f, y2, bz0, bz1, Duvar, true); Korn(p, -bx, bx, bz0, bz1, y2);
            foreach (Yuz f in new[] { new Yuz(new Vector3(0, 0, bz0), Vector3.back), new Yuz(new Vector3(0, 0, bz1), Vector3.forward), new Yuz(new Vector3(-bx, 0, ZD), Vector3.left), new Yuz(new Vector3(bx, 0, ZD), Vector3.right) })
                for (int i = 0; i < 9; i++) { float u = (i - 4) * 7.6f; Pencere(p, f, u, 21f, 2.3f, 4.6f); if (i > 0) Kutu(p, f, u - 4.4f, u - 3.2f, y1, 25.6f, 0, .8f, Duvar, Tas); }

            // Dört yarım kubbe, her birinde iki eksedra.
            for (int k = 0; k < 4; k++)
            {
                float a = k * 90f; Vector3 n = Yon(a * Rad), c = K + n * 17.5f;
                Don(p, NHMat.Solid, c, new[] { V(17.2f, y2 - .1f), V(17.2f, 37.7f), V(17.5f, 37.8f), V(17.5f, 38.1f), V(17.9f, 38.2f), V(17.9f, 38.6f), V(16.9f, 38.75f) }, 36, Duvar, Tas, a - 96, a + 96); Kubbe(p, c + Vector3.up * 38.7f, 17f, 11f, 40, 10, 20, a - 96, a + 96);
                Don(p, NHMat.Lamp, c, new[] { V(17.22f, 37.35f), V(17.3f, 37.45f), V(17.22f, 37.55f) }, 36, NHCol.WarmWhite, Duz, a - 90, a + 90);
                for (int i = -4; i <= 4; i++) { float t = (a + i * 18f) * Rad; Vector3 e = Yon(t); Yuz f = new Yuz(c + e * 17.16f, e); Pencere(p, f, 0, 33.2f, 2f, 3.7f); if (Mathf.Abs(i) < 2) Pencere(p, f, 0, 28.2f, 2f, 3.8f); if (i < 4) { Vector3 g = Yon(t + 9 * Rad); Kutu(p, new Yuz(c + g * 17.1f, g), -.45f, .45f, y2, 37f, 0, .6f, Silme, Tas); } }
                for (int q = -1; q <= 1; q += 2)
                {
                    float b = a + q * 52f; Vector3 o = c + Yon(b * Rad) * 17.2f; Don(p, NHMat.Solid, o, new[] { V(5.6f, y2 - .1f), V(5.6f, 32f), V(5.95f, 32.1f), V(5.95f, 32.5f), V(5.5f, 32.55f) }, 20, Duvar, Tas); Kubbe(p, o + Vector3.up * 32.5f, 5.55f, 4.3f, 20, 6, 12); Alem(p, o + Vector3.up * 36.8f, 1.6f, false);
                    for (int i = -1; i <= 1; i++) { Vector3 e = Yon((b + i * 42f) * Rad); Pencere(p, new Yuz(o + e * 5.56f, e), 0, 28.1f, 1.5f, 3.1f, 2); }
                }
                Cerceve(p, new Yuz(K + n * 19.3f, n), 0, 38.6f, 16.85f, 10.9f, 0, 1.1f, .6f, 10, Silme);
                // Köşe kubbesi ve ağırlık kulesi.
                Vector3 h = K + new Vector3(k < 2 ? 28f : -28f, 0, k % 2 == 0 ? 28f : -28f), w = K + new Vector3(k < 2 ? 19f : -19f, 0, k % 2 == 0 ? 19f : -19f);
                Don(p, NHMat.Solid, h, new[] { V(6.6f, y2 - .1f), V(6.6f, 33f), V(7f, 33.1f), V(7f, 33.6f), V(6.3f, 33.7f) }, 8, Duvar, Tas, 22.5f, 382.5f, true); Kubbe(p, h + Vector3.up * 33.6f, 6.2f, 5f, 24, 7, 16); Alem(p, h + Vector3.up * 38.6f, 2f, false);
                for (int i = 0; i < 8; i++) { Vector3 e = Yon(i * 45 * Rad); Pencere(p, new Yuz(h + e * 6.1f, e), 0, 28.2f, 1.8f, 3.6f); }
                Don(p, NHMat.Solid, w, new[] { V(3.5f, y2 - .1f), V(3.5f, 47.4f), V(3.8f, 47.5f), V(3.8f, 47.9f), V(3.2f, 48f), V(3.2f, 51f), V(3.6f, 51.2f), V(3.6f, 51.6f), V(3.1f, 51.7f) }, 8, Duvar, Tas, 22.5f, 382.5f, true); Kubbe(p, w + Vector3.up * 51.6f, 3.15f, 3.1f, 16, 5, 8); Alem(p, w + Vector3.up * 54.7f, 1.8f, false);
                for (int i = 0; i < 8; i++) { Vector3 e = Yon(i * 45 * Rad); if (Vector3.Dot(e, w - K) > 1) Pencere(p, new Yuz(w + e * 2.96f, e), 0, 48.5f, 1f, 2.1f, 2); }
            }

            // Merkez küp, kasnak, 34 m çaplı ana kubbe (tepe: dış avludan 72 m).
            Blok(p, -19.3f, 19.3f, y2 - .1f, 50.5f, ZD - 19.3f, ZD + 19.3f, Duvar); Korn(p, -19.3f, 19.3f, ZD - 19.3f, ZD + 19.3f, 50.5f);
            Don(p, NHMat.Solid, K, new[] { V(18.6f, 50.5f), V(18.6f, 51.6f), V(17.8f, 51.8f), V(17.8f, 58.9f), V(18.2f, 59f), V(18.2f, 59.4f), V(18.7f, 59.5f), V(18.7f, 60f), V(16.9f, 60.3f) }, 56, Duvar, Tas);
            Don(p, NHMat.Lamp, K, new[] { V(17.82f, 58.45f), V(17.92f, 58.6f), V(17.82f, 58.75f) }, 56, NHCol.WarmWhite, Duz);
            for (int i = 0; i < 28; i++) { float t = i * 360f / 28 * Rad; Vector3 e = Yon(t), g = Yon(t + 180f / 28 * Rad); Pencere(p, new Yuz(K + e * 17.74f, e), 0, 52.6f, 1.9f, 5.2f, 4); Yuz f = new Yuz(K + g * 17.7f, g); Kutu(p, f, -.5f, .5f, 51.6f, 57.8f, 0, .9f, Silme, Tas); }
            Kubbe(p, K + Vector3.up * 60.2f, 17f, Y0 + 72f - 60.2f, 64, 16, 32); Alem(p, K + Vector3.up * (Y0 + 72f), 7.77f, true);
        }

        /// <summary>Çokgen gövdeli minare; h zeminden alem ucuna, serefe balkon sayısı.</summary>
        private static void Minare(NHLandmarks.Part p, float x, float z, float h, int serefe)
        {
            Vector3 c = new Vector3(x, Y0, z); float kul = h - 17.1f; List<Vector2> g = new List<Vector2> { V(4.7f, -.05f), V(4.7f, 1.2f), V(4f, 1.6f), V(4f, 19f), V(4.35f, 19.3f), V(4.35f, 20f), V(4f, 20.2f), V(2.75f, 28f), V(3f, 28.3f), V(3f, 28.9f), V(2.55f, 29.2f) }; float r = 2.55f;
            for (int i = 0; i < serefe; i++)
            {
                float y = kul - 11.5f - (serefe - 1 - i) * 10f, q = r - .06f; r -= .18f; // mukarnas kademeleri, şerefe, korkuluk
                g.AddRange(new[] { V(q, y - 2.6f), V(q + .4f, y - 2.3f), V(q + .4f, y - 1.9f), V(q + .85f, y - 1.6f), V(q + .85f, y - 1.2f), V(q + 1.3f, y - .8f), V(q + 1.3f, y - .4f), V(q + 1.7f, y - .1f), V(q + 1.7f, y + 1.15f), V(q + 1.5f, y + 1.15f), V(q + 1.5f, y + .1f), V(r, y + .1f) });
                Don(p, NHMat.Lamp, c, new[] { V(q + 1.45f, y - .42f), V(q + 1.55f, y - .34f), V(q + 1.6f, y - .24f) }, 16, NHCol.WarmWhite, Duz); Don(p, NHMat.Solid, c, new[] { V(q + 1.78f, y + 1.15f), V(q + 1.78f, y + 1.3f), V(q + 1.42f, y + 1.3f) }, 16, Silme, Tas);
                float ka = (z > 0 ? 270 : 90) * Rad; Yuz f = new Yuz(c + Yon(ka) * (r - .02f), Yon(ka)); Kutu(p, f, -.5f, .5f, y + .1f, y + 2.3f, -.2f, .08f, NHCol.WoodDark, Duz);
            }
            g.AddRange(new[] { V(r - .05f, kul - .9f), V(r + .3f, kul - .6f), V(r + .3f, kul - .2f), V(r + .6f, kul) }); Don(p, NHMat.Solid, c, g.ToArray(), 16, Duvar, Tas, 0, 360, true);
            Don(p, NHMat.Solid, c, new[] { V(r + .6f, kul), V(r + .5f, kul + .3f), V(r * .62f, kul + 6f), V(.12f, h - 4f) }, 16, NHCol.Lead, Duz); Alem(p, c + Vector3.up * (h - 4.1f), 4.1f, true);
            for (int i = 0; i < 8; i++) { Vector3 e = Yon((i * 45 + 11.25f) * Rad); Yuz f = new Yuz(c + e * 3.92f, e); Cerceve(p, f, 0, 14f, 1f, 1.4f, 8f, .22f, .14f, 3, Silme); }
            p.c.Box(p.m.M, c + Vector3.up * 14f, new Vector3(7.4f, 28, 7.4f)); p.c.Box(p.m.M, c + Vector3.up * (28 + (kul - 28) * .5f), new Vector3(4.6f, kul - 28, 4.6f));
        }

        public static void Build(NHLandmarks.Part p, Vector3 zemin, float yaw)
        {
            sayac = 0; p.m.Set(Matrix4x4.TRS(zemin, Quaternion.Euler(0, yaw, 0), Vector3.one) * Matrix4x4.TRS(new Vector3(23f, 0, 6.5f), Quaternion.identity, Vector3.one));
            Teras(p); Avlu(p); Sadirvan(p); Harim(p);
            for (int q = -1; q <= 1; q += 2) { Minare(p, q * 44f, ZQ, 107.1f, 3); Minare(p, q * 44f, ZH, 107.1f, 3); Minare(p, q * 43f, ZF - 1f, 90f, 2); }
            Color sicak = new Color(1f, .76f, .48f), kubbe = new Color(1f, .86f, .68f);
            void Isik(float x, float y, float z, Color c, float r, float i) => NHLandmarks.Lights.Add(new NHChunkData.L { p = p.m.M.MultiplyPoint3x4(new Vector3(x, y, z)), c = c, r = r, i = i });
            Isik(0, 9, ZF - 9, sicak, 34, 11); Isik(0, YC + 4.5f, ZA, sicak, 24, 9); Isik(0, 10, -8, sicak, 26, 10); Isik(-52, 9, ZA, sicak, 30, 9); Isik(-60, 9, 40, sicak, 40, 10); Isik(50, 9, ZA, sicak, 26, 8);
            Isik(0, 62, ZD - 38, kubbe, 55, 16); Isik(-38, 62, ZD, kubbe, 55, 16);
            p.m.Reset();
        }
    }
}
