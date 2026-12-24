using System.Collections.Generic;
using UnityEngine;

namespace NeonHorizon
{
    /// <summary>BeforeLife'ın içi. Girişte neon kemerli salon, ortada canlı pist, karşıda DJ sahnesi ve dev ekran, solda devre desenli bar, sağda krom duvarlı localar.</summary>
    public partial class NHVenueBuild
    {
        /// <summary>Canlı yüzeyler (dünya koordinatı): ekran ve pist. NHKulup boyar.</summary>
        public Vector3 kulupEkran, kulupPist; public float kulupYaw; public Vector2 kulupEkranBoy, kulupYari;

        private static void Yol(NHMeshBuilder b, NHMat m, IList<Vector3> p, float t, NHCol c) { for (int i = 0; i + 1 < p.Count; i++) { Vector3 d = (p[i + 1] - p[i]).normalized * (t * .5f); b.Beam(m, p[i] - d, p[i + 1] + d, t, c); } }
        /// <summary>Köşeleri yuvarlak kapı kemeri; z düzleminde, tabanı y = 0.</summary>
        private static List<Vector3> Kemer(float cx, float z, float w, float h, float rad)
        {
            List<Vector3> p = new List<Vector3> { V(cx - w * .5f, .02f, z) }; for (int k = 0; k <= 6; k++) { float a = Mathf.PI - k * Mathf.PI / 12; p.Add(V(cx - w * .5f + rad + Mathf.Cos(a) * rad, h - rad + Mathf.Sin(a) * rad, z)); } for (int k = 0; k <= 6; k++) { float a = Mathf.PI * .5f - k * Mathf.PI / 12; p.Add(V(cx + w * .5f - rad + Mathf.Cos(a) * rad, h - rad + Mathf.Sin(a) * rad, z)); } p.Add(V(cx + w * .5f, .02f, z)); return p;
        }
        /// <summary>Yatay ya da dikey kapsül halka. u ve v düzlemin eksenleri, a ve b yarım boylar.</summary>
        private static List<Vector3> Halka(Vector3 c, Vector3 u, Vector3 v, float a, float b, float rad, int n = 5)
        {
            List<Vector3> p = new List<Vector3>(); float[] sx = { 1, -1, -1, 1 }, sy = { 1, 1, -1, -1 }; for (int q = 0; q < 4; q++) for (int k = 0; k <= n; k++) { float g = (q + k / (float)n) * Mathf.PI * .5f; p.Add(c + u * (sx[q] * (a - rad) + Mathf.Cos(g) * rad) + v * (sy[q] * (b - rad) + Mathf.Sin(g) * rad)); } p.Add(p[0]); return p;
        }
        /// <summary>Devre deseni: düz ve 45 derece kırılan neon hatlar, uçlarında lehim noktası.</summary>
        private void Devre(Vector3 o, Vector3 u, Vector3 n, float en, float boy, int adet)
        {
            for (int k = 0; k < adet; k++)
            {
                float x = (k + .5f) * en / adet, y = 0; NHCol c = k % 3 == 0 ? NHCol.Magenta : k % 3 == 1 ? NHCol.Cyan : NHCol.Violet; List<Vector3> p = new List<Vector3> { o + u * x }; float son = boy * r.Range(.55f, 1);
                while (y < son) { y += r.Range(.5f, 1.5f); p.Add(o + u * x + Vector3.up * Mathf.Min(y, boy)); if (y >= son) break; float s = r.Range(.18f, .55f) * (r.Chance(.5f) ? 1 : -1); if (x + s < .1f || x + s > en - .1f) s = -s; x += s; y += Mathf.Abs(s); p.Add(o + u * x + Vector3.up * Mathf.Min(y, boy)); }
                Yol(inn, NHMat.Neon, p, k % 4 == 0 ? .055f : .035f, c); inn.Ellipsoid(NHMat.Neon, p[p.Count - 1], V(.07f, .07f, .07f), 8, 4, c);
            }
            inn.Box(NHMat.Paint, o + u * (en * .5f) + Vector3.up * (boy * .5f) - n * .07f, V(Mathf.Abs(u.x) * en + .06f, boy + .5f, Mathf.Abs(u.z) * en + .06f), NHCol.Black, true);
        }
        /// <summary>Dikey dolgulu kadife koltuk. a'dan b'ye sırt hattı, on: oturanın baktığı yön.</summary>
        private void Kanal(Vector3 a, Vector3 b, Vector3 on, NHCol renk, NHCol led)
        {
            float l = (b - a).magnitude; Vector3 d = (b - a) / l, m = (a + b) * .5f; bool x = Mathf.Abs(d.x) > .5f; Vector3 S(float boy, float h, float der) => x ? V(boy, h, der) : V(der, h, boy); int n = Mathf.Max(2, Mathf.RoundToInt(l / .23f)); float g = l / n;
            I(NHMat.Paint, m + on * .44f + Vector3.up * .1f, S(l - .06f, .2f, .78f), NHCol.Black, false); I(NHMat.Neon, m + on * .85f + Vector3.up * .09f, S(l, .055f, .03f), led); I(NHMat.PaintMatte, m + on * .05f + Vector3.up * .5f, S(l, .92f, .1f), renk, true); col.Box(inn.M, m + on * .47f + Vector3.up * .22f, S(l, .44f, .85f));
            for (int k = 0; k < n; k++) { Vector3 p = a + d * ((k + .5f) * g); inn.Lathe(NHMat.PaintMatte, p + on * .16f + Vector3.up * .42f, new[] { new Vector2(g * .5f, 0), new Vector2(g * .52f, .3f), new Vector2(g * .5f, .5f), new Vector2(g * .34f, .58f), new Vector2(.004f, .61f) }, 9, renk); }
            int o = Mathf.Max(1, Mathf.RoundToInt(l / 1.05f)); float w = l / o; for (int k = 0; k < o; k++) { Vector3 p = a + d * ((k + .5f) * w) + on * .5f; I(NHMat.PaintMatte, p + Vector3.up * .31f, S(w - .025f, .22f, .74f), renk); I(NHMat.PaintMatte, p + Vector3.up * .435f, S(w - .1f, .05f, .66f), renk); }
        }
        /// <summary>Siyah mermer sehpa, yanında üç ışık şeridi; üstünde şişe, buz kovası, kadeh, tırtıklı lamba.</summary>
        private void Sehpa(float x, float z, float w, float d, NHCol c, bool lamba)
        {
            Kap(NHMat.IcMermerSiyah, x, .26f, z, w - .06f, .42f, d - .06f, 1.4f, true); Kap(NHMat.IcMermerSiyah, x, .485f, z, w, .035f, d, 1.4f); for (int k = 0; k < 3; k++) Yol(inn, NHMat.Neon, Halka(V(x, .12f + k * .13f, z), Vector3.right, Vector3.forward, w * .5f - .02f, d * .5f - .02f, .06f, 2), .022f, c);
            inn.Cylinder(NHMat.PaintChrome, V(x - w * .2f, .5f, z), .1f, .13f, .2f, 16, NHCol.Chrome); for (int k = 0; k < 2; k++) { inn.Cylinder(NHMat.Paint, V(x - w * .2f + (k - .5f) * .09f, .58f, z + .02f), .035f, .035f, .16f, 10, k == 0 ? NHCol.Leaf1 : NHCol.Amber); inn.Cylinder(NHMat.Paint, V(x - w * .2f + (k - .5f) * .09f, .74f, z + .02f), .03f, .013f, .13f, 10, k == 0 ? NHCol.Yellow : NHCol.Black); }
            for (int k = 0; k < 3; k++) { Vector3 g = V(x + w * (.02f + k * .12f), .503f, z + (k - 1) * d * .22f); inn.Lathe(NHMat.PaintChrome, g, new[] { new Vector2(.032f, 0), new Vector2(.005f, .012f), new Vector2(.005f, .08f), new Vector2(.03f, .12f), new Vector2(.034f, .17f) }, 10, NHCol.Chrome); inn.Ellipsoid(NHMat.Neon, g + V(0, .135f, 0), V(.024f, .018f, .024f), 8, 4, k == 1 ? NHCol.Cyan : NHCol.Pink); }
            if (lamba) Tirtik(x + w * .38f, .5f, z, .34f);
        }
        private void Tirtik(float x, float y, float z, float h) { inn.Cylinder(NHMat.Lamp, V(x, y + .02f, z), .055f, .055f, h, 12, NHCol.Amber); for (int k = 0; k < 14; k++) { float a = k * Mathf.PI / 7; inn.Beam(NHMat.PaintChrome, V(x + Mathf.Cos(a) * .085f, y, z + Mathf.Sin(a) * .085f), V(x + Mathf.Cos(a) * .085f, y + h, z + Mathf.Sin(a) * .085f), .014f, NHCol.Chrome); } inn.Cylinder(NHMat.Paint, V(x, y + h, z), .1f, .06f, .07f, 14, NHCol.Black); inn.Cylinder(NHMat.Paint, V(x, y, z), .1f, .1f, .02f, 14, NHCol.Black); }
        /// <summary>Dalgalı krom duvar: x sabit, z boyunca; yüzü -X'e bakar.</summary>
        private void KromDalga(float x, float z0, float z1, float y0, float y1)
        {
            int n = Mathf.RoundToInt((z1 - z0) / .3f), m = 14; NHMeshBuilder.Sub s = inn.Get(NHMat.PaintChrome); int st = s.v.Count; Vector2 uv = NHMeshBuilder.Pal(NHCol.Lead);
            float F(float z, float y) => .16f * Mathf.Sin(z * 1.7f + 1.3f * Mathf.Sin(y * 1.1f)) + .09f * Mathf.Sin(y * 2.7f + z * .9f);
            for (int j = 0; j <= m; j++) for (int i = 0; i <= n; i++) { float z = Mathf.Lerp(z0, z1, i / (float)n), y = Mathf.Lerp(y0, y1, j / (float)m), f = F(z, y); Vector3 nr = V(-1, (f - F(z, y + .05f)) * 20, (f - F(z + .05f, y)) * 20); inn.Vert(s, V(x - .25f - f, y, z), nr.normalized, uv, Vector3.forward, new Color32(255, 128, 255, 255)); }
            for (int j = 0; j < m; j++) for (int i = 0; i < n; i++) { int a = st + j * (n + 1) + i, b = a + n + 1; s.i.Add(a); s.i.Add(a + 1); s.i.Add(b + 1); s.i.Add(a); s.i.Add(b + 1); s.i.Add(b); }
        }
        private void Bistro(float x, float z, NHCol c)
        {
            inn.Cylinder(NHMat.PaintChrome, V(x, .03f, z), .3f, .26f, .03f, 20, NHCol.Chrome); inn.Cylinder(NHMat.PaintChrome, V(x, .05f, z), .035f, .035f, 1.02f, 10, NHCol.Chrome); inn.Lathe(NHMat.Paint, V(x, 1.06f, z), new[] { new Vector2(.02f, 0), new Vector2(.4f, .015f), new Vector2(.42f, .03f), new Vector2(.42f, .05f), new Vector2(.001f, .05f) }, 28, NHCol.ColdWhite); inn.Lathe(NHMat.Neon, V(x, 1.07f, z), new[] { new Vector2(.42f, 0), new Vector2(.435f, .015f), new Vector2(.42f, .03f) }, 28, c); inn.GroundGlow(V(x, .05f, z), 1.1f, c == NHCol.Cyan ? new Color32(0, 90, 130, 255) : new Color32(120, 10, 90, 255)); col.Box(inn.M, V(x, .55f, z), V(.5f, 1.1f, .5f));
            for (int k = 0; k < 3; k++) { float a = k * 2.1f + x; inn.Cylinder(NHMat.Neon, V(x + Mathf.Cos(a) * .22f, 1.115f, z + Mathf.Sin(a) * .22f), .024f, .03f, .1f, 9, k == 0 ? NHCol.Pink : k == 1 ? NHCol.Amber : NHCol.Cyan); }
        }
        /// <summary>Basamaklı yuvarlak sahne, her basamağı ışık şeritli; üstünde dansçı.</summary>
        private void Podyum(float x, float z, float ra, int kat, NHCol c, int variant)
        {
            for (int k = 0; k < kat; k++) { float q = ra - k * .16f; inn.Cylinder(NHMat.Paint, V(x, k * .2f, z), q, q, .2f, 36, NHCol.Black); inn.Lathe(NHMat.Neon, V(x, k * .2f + .13f, z), new[] { new Vector2(q, 0), new Vector2(q + .02f, .02f), new Vector2(q, .04f) }, 36, c); } float h = kat * .2f, g = ra * 1.42f; col.Box(inn.M, V(x, h * .5f, z), V(g, h, g)); inn.Cylinder(NHMat.PaintChrome, V(x, h, z), .028f, .028f, 8.3f - h, 10, NHCol.Chrome); Who(V(x + .35f, h, z - .3f), 180, 2, variant);
        }
        private void HatHoparlor(float x, float z, float yaw)
        {
            Matrix4x4 k = inn.M; for (int i = 0; i < 6; i++) { inn.Set(k * Matrix4x4.TRS(V(x, 6.4f - i * .44f, z), Quaternion.Euler(-i * 3.5f, yaw, 0), Vector3.one)); inn.Box(NHMat.PaintMatte, Vector3.zero, V(1.3f, .41f, .6f), NHCol.Black, true); inn.Box(NHMat.PaintMatte, V(0, 0, -.31f), V(1.2f, .33f, .03f), NHCol.DarkGrey, true); foreach (int s in new[] { -1, 1 }) inn.Ellipsoid(NHMat.Paint, V(s * .36f, 0, -.32f), V(.14f, .14f, .03f), 14, 4, NHCol.Black); } inn.Set(k); foreach (int s in new[] { -1, 1 }) inn.Beam(NHMat.PaintChrome, V(x + s * .5f, 6.6f, z), V(x + s * .5f, 8.4f, z), .03f, NHCol.Chrome);
        }
        private void Makas(Vector3 a, Vector3 b)
        {
            Vector3 d = (b - a).normalized, y = Vector3.Cross(Vector3.up, d) * .17f, u = Vector3.up * .34f; foreach (Vector3 o in new[] { y, -y, y + u, -y + u }) inn.Beam(NHMat.PaintChrome, a + o, b + o, .045f, NHCol.Grey); int n = Mathf.RoundToInt((b - a).magnitude / .5f); for (int k = 0; k < n; k++) { Vector3 p = Vector3.Lerp(a, b, k / (float)n), q = Vector3.Lerp(a, b, (k + 1f) / n); bool t = k % 2 == 0; inn.Beam(NHMat.PaintChrome, p + y + (t ? u : Vector3.zero), q + y + (t ? Vector3.zero : u), .025f, NHCol.Grey); inn.Beam(NHMat.PaintChrome, p - y + (t ? u : Vector3.zero), q - y + (t ? Vector3.zero : u), .025f, NHCol.Grey); }
        }

        private void BeforeIc(float z, float h, float d)
        {
            const float cx = -27.5f, kx = -26, x0 = -48.05f, x1 = -6.95f, pz = 1; float w = x1 - x0, mx = (x0 + x1) * .5f; Vector3 X = Vector3.right, Y = Vector3.up, Z = Vector3.forward;
            // Dış kapı
            Sign(ext, "BeforeLife", V(kx, 5.2f, -z - .7f), 15); foreach (int s in new[] { -1, 1 }) { ext.Box(NHMat.Neon, V(kx + s * 2.2f, 1.9f, -z - .3f), V(.18f, 3.8f, .18f), s < 0 ? NHCol.Magenta : NHCol.Blue, true); Who(V(kx + s * 3f, 0, -z - 1.2f), 180, 0, 21); } ext.Box(NHMat.Neon, V(kx, 3.8f, -z - .3f), V(4.6f, .18f, .18f), NHCol.Violet, true); Light(V(kx, 3.2f, -z - 4), new Color(1f, .1f, .7f), 18, 8);
            // Kabuk: parlak siyah mermer zemin, koyu duvar, tavanda sahneye koşan çizgiler
            Kap(NHMat.IcMermerSiyah, mx, .035f, 0, w, .025f, d - .4f, 3); I(NHMat.PaintMatte, V(mx, h - .06f, 0), V(w, .06f, d - .4f), NHCol.Black); foreach (float q in new[] { x0 + .05f, x1 - .05f }) I(NHMat.Paint, V(q, h * .5f, 0), V(.1f, h, d - .4f), NHCol.Black); I(NHMat.Paint, V(mx, h * .5f, z - .26f), V(w, h, .1f), NHCol.Black); foreach (float q in new[] { (x0 + kx - 1.6f) * .5f, (x1 + kx + 1.6f) * .5f }) I(NHMat.Paint, V(q, h * .5f, -z + .26f), V(q < kx ? kx - 1.6f - x0 : x1 - kx - 1.6f, h, .1f), NHCol.Black);
            foreach (int s in new[] { -1, 1 }) { Yol(inn, NHMat.Neon, new[] { V(cx + s * 7.4f, h - .12f, -7.4f), V(cx + s * 7.4f, h - .12f, 8.6f), V(cx + s * 4.2f, h - .12f, 12.4f) }, .07f, NHCol.Magenta); Yol(inn, NHMat.Neon, new[] { V(cx + s * 7.9f, h - .12f, -7.4f), V(cx + s * 7.9f, h - .12f, 8.9f), V(cx + s * 4.8f, h - .12f, 12.6f) }, .045f, NHCol.Blue); }

            // ---- 1. Neon kemerli giriş salonu
            const float sw = 9.6f, sh = 5; float s1 = -7.8f; foreach (int s in new[] { -1, 1 }) { I(NHMat.Paint, V(kx + s * (sw * .5f + .3f), h * .5f, (-z + s1) * .5f), V(.3f, h, s1 + z), NHCol.Black, true); for (int k = 0; k < 5; k++) { float q = -z + 2.35f + k * 2.1f; Kap(NHMat.IcMermerSiyah, kx + s * (sw * .5f + .12f), 2.5f, q, .06f, 4.2f, 1.5f, 1.6f); Yol(inn, NHMat.Neon, new[] { V(kx + s * (sw * .5f + .06f), 1.5f, q - .3f), V(kx + s * (sw * .5f + .06f), 2.3f, q - .3f), V(kx + s * (sw * .5f + .06f), 2.7f, q + .1f), V(kx + s * (sw * .5f + .06f), 3.5f, q + .1f) }, .05f, NHCol.Amber); } }
            I(NHMat.Paint, V(kx, sh + .28f, (-z + s1) * .5f), V(sw + .9f, .2f, s1 + z), NHCol.Black); I(NHMat.Paint, V(kx, (sh + h) * .5f + .2f, s1), V(sw + .9f, h - sh - .4f, .2f), NHCol.Black); Sign(inn, "BeforeLife", V(kx, 6.7f, s1 + .16f), 8, true);
            for (int k = 0; k < 6; k++) { float q = -z + 1.25f + k * 2.1f; Yol(inn, NHMat.Paint, Kemer(kx, q, sw + .1f, sh + .06f, 1.1f), .36f, NHCol.Black); Yol(inn, NHMat.Neon, Kemer(kx, q - .02f, sw - .34f, sh - .16f, 1), .085f, k % 2 == 0 ? NHCol.Magenta : NHCol.Violet); Yol(inn, NHMat.PaintChrome, Kemer(kx, q - .19f, sw - .2f, sh - .09f, 1.05f), .035f, NHCol.Chrome); }
            foreach (int s in new[] { -1, 1 }) { Yol(inn, NHMat.Neon, new[] { V(kx + s * 1.5f, sh + .13f, -z + .8f), V(kx + s * .55f, sh + .13f, s1) }, .11f, NHCol.Pink); for (int k = 0; k < 2; k++) { float a = -z + 2 + k * 5.2f, e = a + 4.4f, u = kx + s * (sw * .5f - .1f); Kanal(V(u, 0, a), V(u, 0, e), V(-s, 0, 0), NHCol.Purple, NHCol.Cyan); Kanal(V(u - s * .9f, 0, k == 0 ? a : e), V(u - s * 2.1f, 0, k == 0 ? a : e), V(0, 0, k == 0 ? 1 : -1), NHCol.Purple, NHCol.Cyan); Sehpa(u - s * 1.75f, (a + e) * .5f, .7f, 1.3f, NHCol.Magenta, true); inn.GroundGlow(V(u - s * 1.1f, .05f, (a + e) * .5f), 2.4f, new Color32(0, 70, 120, 255)); Who(V(u - s * .52f, .06f, a + 1.5f + k), -s * 90, 1); if (k == 1 || s > 0) Who(V(u - s * .52f, .06f, a + 2.7f), -s * 90, 1); foreach (float q in new[] { a + .35f, e - .35f }) I(NHMat.PaintMatte, V(u - s * .3f, .62f, q), V(.16f, .38f, .4f), NHCol.Navy); } }
            Light(V(kx, 3.4f, -16), new Color(.8f, .2f, .9f), 12, 6); Light(V(kx, 3.4f, -10.6f), new Color(.4f, .3f, 1f), 12, 6);

            // ---- 2. Pist ve sahne
            kulupPist = W(V(cx, .075f, pz)); kulupYaw = YawW(0); kulupYari = V(w * .5f, d * .5f, 0); Yol(inn, NHMat.PaintChrome, Halka(V(cx, .06f, pz), X, Z, 6.1f, 6.1f, .08f, 1), .1f, NHCol.Chrome); Yol(inn, NHMat.Neon, Halka(V(cx, .06f, pz), X, Z, 6.24f, 6.24f, .08f, 1), .06f, NHCol.Cyan);
            I(NHMat.Paint, V(cx, .5f, z - 3.3f), V(18, 1, 6), NHCol.Black, true); Kap(NHMat.IcMermerSiyah, cx, 1.01f, z - 3.3f, 18, .02f, 6, 2.4f); for (int k = 0; k < 4; k++) I(NHMat.Neon, V(cx, .17f + k * .22f, z - 6.31f), V(17.6f, .035f, .02f), k % 2 == 0 ? NHCol.Magenta : NHCol.Cyan); for (int k = 0; k < 3; k++) foreach (int s in new[] { -1, 1 }) I(NHMat.Paint, V(cx + s * 8.2f, .125f + k * .25f, z - 7.35f + k * .35f), V(1.4f, .25f, .7f), NHCol.DarkGrey, true);
            kulupEkranBoy = new Vector2(17, 5.9f); kulupEkran = W(V(cx, 4.55f, z - .42f)); I(NHMat.PaintMatte, V(cx, 4.55f, z - .32f), V(17.4f, 6.3f, .1f), NHCol.Black); Yol(inn, NHMat.Neon, Halka(V(cx, 4.55f, z - .4f), X, Y, 8.72f, 3.17f, .1f, 1), .06f, NHCol.Blue);
            Mob("dj_kabin", cx, 1.02f, z - 3.9f, 180, 1.35f); Who(V(cx, 1.02f, z - 2.75f), 180, NHRig.Sarkici, 20); foreach (int s in new[] { -1, 1 }) { I(NHMat.Paint, V(cx + s * 3.6f, 1.55f, z - 4), V(3.4f, 1.06f, .8f), NHCol.Black, true); I(NHMat.Neon, V(cx + s * 3.6f, 1.95f, z - 4.41f), V(3.3f, .05f, .02f), NHCol.Cyan); for (int k = 0; k < 6; k++) I(NHMat.Neon, V(cx + s * 3.6f + (k - 2.5f) * .52f, 1.5f, z - 4.41f), V(.03f, .5f + .1f * (k % 3), .02f), NHCol.Magenta); Mob("hoparlor", cx + s * 3.1f, 2.08f, z - 4, 180, 1.9f, false); }
            foreach (int s in new[] { -1, 1 }) { HatHoparlor(cx + s * 10.1f, z - 5.6f, s * 12); for (int k = 0; k < 2; k++) { I(NHMat.PaintMatte, V(cx + s * (10.1f + k * 1.3f), .55f, z - 5), V(1.22f, 1.1f, 1), NHCol.Black, true); inn.Ellipsoid(NHMat.Paint, V(cx + s * (10.1f + k * 1.3f), .55f, z - 5.51f), V(.42f, .42f, .06f), 22, 5, NHCol.DarkGrey); inn.Lathe(NHMat.Neon, V(cx + s * (10.1f + k * 1.3f), 1.1f, z - 5), new[] { new Vector2(.2f, 0), new Vector2(.22f, .02f), new Vector2(.2f, .03f) }, 18, NHCol.Blue); } Podyum(cx + s * 9.2f, 9.4f, 1.5f, 4, s < 0 ? NHCol.Cyan : NHCol.Magenta, 21 + s); }
            // Işık makası, spot başları, avize ve sis
            const float my = 6.7f; Makas(V(cx - 6.6f, my, pz - 6.2f), V(cx + 6.6f, my, pz - 6.2f)); Makas(V(cx - 6.6f, my, pz + 6.2f), V(cx + 6.6f, my, pz + 6.2f)); foreach (int s in new[] { -1, 1 }) { Makas(V(cx + s * 6.6f, my, pz - 6.2f), V(cx + s * 6.6f, my, pz + 6.2f)); foreach (int q in new[] { -1, 1 }) inn.Beam(NHMat.PaintChrome, V(cx + s * 6.6f, my + .3f, pz + q * 6.2f), V(cx + s * 6.6f, h, pz + q * 6.2f), .03f, NHCol.Chrome); for (int k = 0; k < 5; k++) { Vector3 p = V(cx - 5.2f + k * 2.6f, my - .3f, pz + s * 6.2f); inn.Cylinder(NHMat.Paint, p + V(0, .1f, 0), .09f, .09f, .22f, 12, NHCol.Black); inn.Ellipsoid(NHMat.Paint, p, V(.17f, .2f, .17f), 14, 8, NHCol.Black); inn.Ellipsoid(NHMat.Neon, p - V(0, .15f, 0), V(.1f, .06f, .1f), 12, 5, k % 2 == 0 ? NHCol.Cyan : NHCol.Pink); } }
            Mob("Chandelier_03", cx, h - .12f, pz, 0, 2.6f, false); foreach (float q in new[] { 2.1f, 2.7f }) inn.Lathe(NHMat.Neon, V(cx, h - .2f, pz), new[] { new Vector2(q, 0), new Vector2(q + .04f, .03f), new Vector2(q, .06f) }, 48, q < 2.5f ? NHCol.Violet : NHCol.Blue);
            for (int k = 0; k < 5; k++) { Vector3 p = V(cx - 8 + k * 4, 1.7f, z - 6.9f); inn.GlowQuad(p + V(-4, -1.5f, 0), p + V(-4, 2.4f, 0), p + V(4, 2.4f, 0), p + V(4, -1.5f, 0), 3, k % 2 == 0 ? new Color32(46, 10, 70, 255) : new Color32(10, 26, 70, 255)); }
            foreach (int s in new[] { -1, 1 }) for (int k = 0; k < 3; k++) { Bistro(cx + s * 7.7f, -3 + k * 3.7f, (k + s) % 2 == 0 ? NHCol.Magenta : NHCol.Cyan); if (k != 1) Who(V(cx + s * 8.5f, .05f, -3 + k * 3.7f), -s * 90, 0); }
            for (int k = 0; k < 24; k++) { float a = k * 2.4f, q = 1.1f + 4.5f * Mathf.Sqrt((k + .4f) / 24); Who(V(cx + Mathf.Cos(a) * q, .08f, pz + 1.2f + Mathf.Sin(a) * q * .82f), k % 3 == 0 ? r.Range(0, 360) : r.Range(-35, 35), 2, k % 3 == 0 ? 20 + k % 4 : -1); }
            Light(V(cx, 5, 10.8f), new Color(.75f, .25f, 1f), 16, 15); Light(V(cx, 3.6f, pz), new Color(1f, .2f, .4f), 13, 9);

            // ---- 3. Bar: arkadan aydınlatılmış şişeler, turuncu hat, tavanda yüzen ışık halkası, devre duvarı
            const float bz = 2; Kap(NHMat.IcMermerSiyah, -43, .55f, bz, 1, 1.1f, 16, 1.8f, true); Kap(NHMat.IcMermerSiyah, -42.95f, 1.13f, bz, 1.25f, .06f, 16.3f, 1.8f); I(NHMat.Neon, V(-42.31f, 1.13f, bz), V(.03f, .07f, 16.3f), NHCol.Orange); I(NHMat.Neon, V(-42.48f, .1f, bz), V(.03f, .06f, 16), NHCol.Cyan); for (int k = 0; k < 20; k++) I(NHMat.PaintChrome, V(-42.49f, .6f, bz - 7.6f + k * .8f), V(.02f, .8f, .03f), NHCol.Chrome); inn.Beam(NHMat.PaintChrome, V(-42.2f, .28f, bz - 8), V(-42.2f, .28f, bz + 8), .05f, NHCol.Chrome);
            for (int k = 0; k < 5; k++) Mob("bar_raf", -47.45f, .05f, bz - 6.24f + k * 3.12f, 90, 1); I(NHMat.Neon, V(-47.9f, 2.75f, bz), V(.05f, .06f, 15.7f), NHCol.Pink); I(NHMat.Neon, V(-47.05f, 2.7f, bz), V(.04f, .04f, 15.7f), NHCol.Cyan);
            Devre(V(-47.86f, 2.95f, bz - 8.4f), Z, X, 16.8f, 4.9f, 34); Sign(inn, "BeforeLife", V(-43, 4.05f, bz - 8.15f), 3.4f); for (int k = 0; k < 7; k++) Mob("bar_chair_round_01", -41.7f, .05f, bz - 6.6f + k * 2.2f, -90, 1.08f, false); for (int k = 0; k < 4; k++) Who(V(-41.7f, .33f, bz - 6.6f + (k * 2 + (k > 1 ? 1 : 0)) * 1.9f + .02f * k), -90, 1); Who(V(-44.5f, .05f, bz - 3), 90, 4); Who(V(-44.5f, .05f, bz + 3.4f), 90, 4, 22);
            I(NHMat.Paint, V(-43, 4.72f, bz), V(4.1f, .2f, 16.2f), NHCol.Black); foreach (float q in new[] { 4.58f, 4.86f }) Yol(inn, NHMat.Neon, Halka(V(-43, q, bz), X, Z, 2.3f, 8.35f, 1.4f, 7), q < 4.7f ? .09f : .05f, q < 4.7f ? NHCol.ColdWhite : NHCol.Magenta); foreach (float q in new[] { bz - 7.4f, bz, bz + 7.4f }) { inn.Beam(NHMat.PaintChrome, V(-43, 4.8f, q), V(-43, h, q), .04f, NHCol.Chrome); inn.Cylinder(NHMat.PaintChrome, V(-40.2f, .03f, q), .2f, .2f, h, 22, NHCol.Chrome); inn.Lathe(NHMat.Neon, V(-40.2f, .12f, q), new[] { new Vector2(.21f, 0), new Vector2(.25f, .03f), new Vector2(.21f, .06f) }, 22, NHCol.Cyan); col.Box(inn.M, V(-40.2f, 2, q), V(.4f, 4, .4f)); }
            for (int k = 0; k < 6; k++) { float q = bz - 6.5f + k * 2.6f; inn.Cylinder(NHMat.Neon, V(-42.8f, 1.17f, q), .028f, .036f, .12f, 10, k % 3 == 0 ? NHCol.Pink : k % 3 == 1 ? NHCol.Cyan : NHCol.Amber); } Mob("cashregister_01", -43.2f, 1.16f, bz + 6.6f, 90, 1, false); Do(V(-41.6f, 0, bz), "[E] İçki söyle", "menu", "club", 3.4f); Light(V(-43.5f, 3.4f, bz - 4), new Color(1f, .25f, .6f), 11, 9); Light(V(-43.5f, 3.4f, bz + 4), new Color(.2f, .7f, 1f), 11, 9);

            // ---- 4. Sol ön köşe: devre duvarlı oturma köşesi, basamaklı küçük sahne
            Devre(V(-47, .5f, -z + .42f), X, Z, 14, 6.6f, 30); Podyum(-34.6f, -13.6f, 2, 3, NHCol.Violet, 23); Kanal(V(-47.7f, 0, -17.2f), V(-47.7f, 0, -9.4f), X, NHCol.Violet, NHCol.Magenta); Kanal(V(-46.6f, 0, -18.9f), V(-39.4f, 0, -18.9f), Z, NHCol.Violet, NHCol.Magenta); foreach (float q in new[] { -15.6f, -11.8f }) Sehpa(-45.6f, q, .8f, 1.5f, NHCol.Cyan, true); Sehpa(-42.4f, -17, 1.6f, .8f, NHCol.Cyan, false); Who(V(-47.18f, .06f, -15.4f), 90, 1); Who(V(-47.18f, .06f, -11.4f), 90, 1); Who(V(-42.8f, .06f, -18.38f), 0, 1); Who(V(-41.4f, .06f, -18.38f), 0, 1); Light(V(-41, 3.4f, -14), new Color(.6f, .25f, 1f), 14, 11);

            // ---- 5. Localar: dalgalı krom duvar, oval neonlar, U koltuklar
            KromDalga(x1, -z + .4f, z - 7, 1.05f, h - .2f); NHCol[] ov = { NHCol.Cyan, NHCol.Amber, NHCol.Blue, NHCol.Magenta };
            for (int k = 0; k < 4; k++)
            {
                float q = -16 + k * 6.5f, u = -7.55f; Kanal(V(u, 0, q - 2.7f), V(u, 0, q + 2.7f), -X, k % 2 == 0 ? NHCol.Navy : NHCol.Purple, NHCol.Cyan); foreach (int s in new[] { -1, 1 }) Kanal(V(u - .9f, 0, q + s * 2.7f), V(u - 3.9f, 0, q + s * 2.7f), V(0, 0, -s), k % 2 == 0 ? NHCol.Navy : NHCol.Purple, NHCol.Cyan);
                Yol(inn, NHMat.Neon, Halka(V(x1 - .62f, 3, q), Z, Y, 2.3f, .95f, .94f, 8), .08f, ov[k]); Yol(inn, NHMat.Neon, Halka(V(x1 - .62f, 3, q), Z, Y, 1.7f, .5f, .49f, 8), .045f, ov[(k + 1) % 4]); Yol(inn, NHMat.Neon, Halka(V(x1 - .6f, 5.9f, q), Z, Y, 2.6f, .8f, .79f, 8), .05f, ov[(k + 2) % 4]); Sehpa(u - 2.3f, q - .75f, 1.5f, .85f, NHCol.Pink, true); Sehpa(u - 2.6f, q + .75f, 1.2f, .7f, NHCol.Cyan, false);
                foreach (int s in new[] { -1, 1 }) { inn.Cylinder(NHMat.PaintChrome, V(-12.4f, .03f, q + s * 2.2f), .16f, .16f, .03f, 16, NHCol.Chrome); inn.Cylinder(NHMat.PaintChrome, V(-12.4f, .05f, q + s * 2.2f), .03f, .03f, .95f, 10, NHCol.Chrome); inn.Ellipsoid(NHMat.PaintChrome, V(-12.4f, 1.03f, q + s * 2.2f), V(.055f, .055f, .055f), 12, 8, NHCol.Chrome); Yol(inn, NHMat.PaintMatte, new[] { V(-12.4f, .94f, q + s * 2.2f), V(-12.4f, .74f, q + s * 1.75f), V(-12.4f, .7f, q + s * 1.45f), V(-12.4f, .78f, q + s * 1.1f) }, .045f, NHCol.Magenta); }
                int kac = 2 + k % 3; for (int e = 0; e < kac; e++) Who(e == 0 ? V(u - .52f, .06f, q - .6f) : e == 1 ? V(u - .52f, .06f, q + .7f) : V(u - 2.4f, .06f, q + (e == 2 ? 2.18f : -2.18f)), e < 2 ? -90 : e == 2 ? 180 : 0, 1); Light(V(-10.5f, 3.2f, q), k % 2 == 0 ? new Color(.25f, .55f, 1f) : new Color(1f, .35f, .55f), 9, 8);
            }
            Who(V(-13.2f, .05f, -6.2f), -90, 0, 21); Yansi(kx, 2.5f, (-z + s1) * .5f, sw, sh, s1 + z); Yansi(mx, h * .45f, 0, w, h, d); this.club = W(V(cx, 0, pz)); hasClub = true; Do(V(cx, 0, pz - 3.5f), "[E] Dans et", "dance", "", 4.5f);
        }
    }
}
