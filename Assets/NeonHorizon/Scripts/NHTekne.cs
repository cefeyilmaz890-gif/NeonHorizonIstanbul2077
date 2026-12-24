using UnityEngine;

namespace NeonHorizon
{
    /// <summary>Tekneler: pürüzsüz gövde, tik güverte, cam, korkuluk. 0 sürat teknesi, 1 motoryat, 2 yelkenli (hazır model yoksa), 3 şehir hatları vapuru. Baş +Z, su çizgisi y = 0.</summary>
    public static class NHTekne
    {
        private static NHMeshBuilder b; private static float L, B, F, D; private static readonly Color32 Beyaz = new Color32(255, 255, 255, 255);
        private static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);
        private static float Yari(float u) => B * .5f * (u < .5f ? Mathf.Lerp(.86f, 1, Mathf.Sin(u * Mathf.PI)) : Mathf.Pow(Mathf.Max(0, 1 - Mathf.Pow((u - .5f) * 2, 2.6f)), .8f));
        private static float Bord(float u) => F * (1 + .3f * Mathf.Pow(u, 2.6f));
        /// <summary>Gövde yüzeyi: u kıçtan başa, v omurgadan küpeşteye.</summary>
        private static Vector3 Nokta(float u, float v)
        {
            float w = Yari(u), bas = Mathf.Max(0, (u - .62f) / .38f), dip = -D + (D + F * .55f) * Mathf.Pow(bas, 2.6f), kose = Mathf.Lerp(F * .08f, F * .62f, bas * bas), ust = Bord(u), x, y; const float k = .42f;
            if (v < k) { float q = v / k; x = w * Mathf.Lerp(.84f, .5f, bas) * Mathf.Pow(q, .85f); y = Mathf.Lerp(dip, Mathf.Max(dip, kose), Mathf.Pow(q, 1.35f)); } else { float q = (v - k) / (1 - k); x = w * Mathf.Lerp(Mathf.Lerp(.84f, .5f, bas), 1, Mathf.Sin(q * Mathf.PI * .5f)); y = Mathf.Lerp(Mathf.Max(dip, kose), ust, q); }
            return V(x, y, -L * .5f + L * u - bas * bas * F * .75f * (1 - v));
        }
        private static void Yuzey(NHMat m, System.Func<float, float, Vector3> f, int nu, float v0, float v1, int nv, bool ters, Vector2 uv, float tile = 0)
        {
            NHMeshBuilder.Sub s = b.Get(m); int bas = -1; for (int i = 0; i <= nu; i++) for (int j = 0; j <= nv; j++)
            {
                float u = i / (float)nu, v = Mathf.Lerp(v0, v1, j / (float)nv); Vector3 p = f(u, v), du = f(Mathf.Min(1, u + .01f), v) - f(Mathf.Max(0, u - .01f), v), dv = f(u, Mathf.Min(1, v + .01f)) - f(u, Mathf.Max(0, v - .01f)), n = Vector3.Cross(dv, du); if (n.sqrMagnitude < 1e-12f) n = Vector3.up; n = n.normalized * (ters ? -1 : 1);
                int k = b.Vert(s, p, n, tile > 0 ? new Vector2(p.x / tile, p.z / tile) : uv, Vector3.forward, Beyaz); if (bas < 0) bas = k;
            }
            for (int i = 0; i < nu; i++) for (int j = 0; j < nv; j++) { int a = bas + i * (nv + 1) + j, c = a + nv + 1; if (!ters) { s.i.Add(a); s.i.Add(a + 1); s.i.Add(c + 1); s.i.Add(a); s.i.Add(c + 1); s.i.Add(c); } else { s.i.Add(a); s.i.Add(c + 1); s.i.Add(a + 1); s.i.Add(a); s.i.Add(c); s.i.Add(c + 1); } }
        }
        private static void Govde(float l, float en, float bord, float su, NHCol alt, NHCol ust, NHCol serit, NHCol neon)
        {
            L = l; B = en; F = bord; D = su; const int N = 26; foreach (int s in new[] { -1, 1 })
            {
                Vector3 G(float u, float v) { Vector3 p = Nokta(u, v); p.x *= s; return p; } bool t = s > 0; Yuzey(NHMat.Paint, G, N, 0, .42f, 5, !t, NHMeshBuilder.Pal(alt)); Yuzey(NHMat.Paint, G, N, .42f, .5f, 1, !t, NHMeshBuilder.Pal(serit)); Yuzey(NHMat.Paint, G, N, .5f, .86f, 5, !t, NHMeshBuilder.Pal(ust)); Yuzey(NHMat.Paint, G, N, .86f, .92f, 1, !t, NHMeshBuilder.Pal(serit)); Yuzey(NHMat.Paint, G, N, .92f, 1, 1, !t, NHMeshBuilder.Pal(ust));
                for (int i = 0; i < 9; i++) { Vector3 p = Nokta(0, i / 9f), q = Nokta(0, (i + 1) / 9f); p.x *= s; q.x *= s; Vector3 o = V(0, p.y, p.z), r = V(0, q.y, q.z); if (s < 0) b.Quad(NHMat.Paint, p, q, r, o, i < 4 ? alt : ust); else b.Quad(NHMat.Paint, o, r, q, p, i < 4 ? alt : ust); }
                for (int i = 0; i < N; i++) { Vector3 p = G(i / (float)N, 1), q = G((i + 1) / (float)N, 1); b.Beam(NHMat.Paint, p, q, l > 30 ? .12f : .05f, l < 8 ? NHCol.Grey : NHCol.White); Vector3 h = G(i / (float)N, .8f), k = G((i + 1) / (float)N, .8f); h.x += s * .015f; k.x += s * .015f; b.Beam(NHMat.Neon, h, k, l > 30 ? .07f : .025f, neon); }
            }
        }
        /// <summary>Güverte şeridi; oran: yarı genişliğe göre iç ve dış kenar.</summary>
        private static void Guverte(NHMat m, float u0, float u1, float ic, float dis, float y, float tile)
        {
            foreach (int s in new[] { -1, 1 }) Yuzey(m, (u, v) => { float q = Mathf.Lerp(u0, u1, u); return V(s * Yari(q) * Mathf.Lerp(ic, dis, v), y < 0 ? Bord(q) - .02f : y, -L * .5f + L * q); }, 14, 0, 1, 1, s > 0, y < 0 && tile <= 0 ? NHMeshBuilder.Pal(NHCol.White) : Vector2.zero, tile);
        }
        /// <summary>Kokpit çukuru: zemin, iç duvarlar, yan güverteler.</summary>
        private static void Kokpit(float u0, float u1, float oran, float y, NHCol ic)
        {
            Guverte(NHMat.IcMese, u0, u1, 0, oran, y, 1); Guverte(NHMat.Paint, u0, u1, oran, 1, -1, 0); Guverte(NHMat.IcMese, u1, .985f, 0, .97f, -1, 1); if (u0 > .005f) Guverte(NHMat.IcMese, 0, u0, 0, 1, -1, 1);
            foreach (int s in new[] { -1, 1 }) Yuzey(NHMat.Paint, (u, v) => { float q = Mathf.Lerp(u0, u1, u); return V(s * Yari(q) * oran, Mathf.Lerp(y, Bord(q) - .02f, v), -L * .5f + L * q); }, 10, 0, 1, 1, s > 0, NHMeshBuilder.Pal(ic));
            float w = Yari(u1) * oran, z = -L * .5f + L * u1; b.Quad(NHMat.Paint, V(-w, y, z), V(-w, Bord(u1), z), V(w, Bord(u1), z), V(w, y, z), ic); w = Yari(u0) * oran; z = -L * .5f + L * u0; b.Quad(NHMat.Paint, V(w, y, z), V(w, Bord(u0), z), V(-w, Bord(u0), z), V(-w, y, z), ic);
        }
        /// <summary>Küpeşte üstü korkuluk.</summary>
        private static void Korkuluk(float u0, float u1, int n, float h, float oran, float kalin)
        {
            foreach (int s in new[] { -1, 1 }) for (int i = 0; i <= n; i++) { Vector3 P(int k) { float q = Mathf.Lerp(u0, u1, k / (float)n); return V(s * Yari(q) * oran, Bord(q), -L * .5f + L * q); } Vector3 a = P(i); b.Beam(NHMat.Paint, a, a + V(0, h, 0), kalin, NHCol.LightGrey); if (i == n) break; Vector3 c = P(i + 1); b.Beam(NHMat.Paint, a + V(0, h, 0), c + V(0, h, 0), kalin * 1.2f, NHCol.LightGrey); b.Beam(NHMat.Paint, a + V(0, h * .5f, 0), c + V(0, h * .5f, 0), kalin * .6f, NHCol.LightGrey); }
        }
        /// <summary>Kavisli ön cam: iki yüzü de görünür.</summary>
        private static void OnCam(float z, float y, float rx, float rz, float h, float yat)
        {
            const int N = 10; for (int i = 0; i < N; i++) { Vector3 P(int k, float t) { float a = Mathf.Lerp(-1.35f, 1.35f, k / (float)N); return V(Mathf.Sin(a) * (rx - t * .1f), y + t * h, z + Mathf.Cos(a) * (rz - t * yat * .3f) - t * yat); } Vector3 p = P(i, 0), q = P(i, 1), r = P(i + 1, 1), s = P(i + 1, 0); b.Quad(NHMat.IcCam, s, r, q, p, NHCol.Glass); b.Quad(NHMat.IcCam, p, q, r, s, NHCol.Glass); b.Beam(NHMat.PaintChrome, q, r, .035f, NHCol.Chrome); b.Beam(NHMat.Paint, p, s, .05f, NHCol.Black); if (i % 5 == 0) b.Beam(NHMat.PaintChrome, p, q, .03f, NHCol.Chrome); }
        }
        /// <summary>Üst yapı katı: burnu yuvarlak plan, koyu cam şeridi, saçaklı çatı.</summary>
        private static void Kat(float z0, float z1, float w, float y0, float y1, float burun, float yat, NHCol renk, NHCol cam, float sac)
        {
            const int N = 12; Vector2 Pl(int i) { if (i == 0) return new Vector2(-w * .5f, z0); if (i == N + 2) return new Vector2(w * .5f, z0); float a = Mathf.Lerp(-Mathf.PI * .5f, Mathf.PI * .5f, (i - 1) / (float)N); return new Vector2(Mathf.Sin(a) * w * .5f, z1 - burun + Mathf.Cos(a) * burun); }
            Vector3 P(int i, float t, float ek) { Vector2 p = Pl(i); float on = Mathf.Clamp01((p.y - (z1 - burun)) / Mathf.Max(.01f, burun)); return V(p.x * (1 - t * .05f + ek / w * 2), Mathf.Lerp(y0, y1, t), p.y - on * yat * t + (i == 0 || i == N + 2 ? -ek : on * ek)); }
            void Bant(float t0, float t1, NHMat m, NHCol c) { for (int i = 0; i < N + 2; i++) b.Quad(m, P(i + 1, t0, 0), P(i + 1, t1, 0), P(i, t1, 0), P(i, t0, 0), c); b.Quad(m, P(0, t0, 0), P(0, t1, 0), P(N + 2, t1, 0), P(N + 2, t0, 0), c); }
            Bant(0, .28f, NHMat.Paint, renk); Bant(.28f, .82f, NHMat.Paint, cam); Bant(.82f, 1, NHMat.Paint, renk);
            float kal = Mathf.Min(.22f, sac * .6f + .08f); for (int i = 0; i < N + 2; i++) { Vector3 a = P(i, 1, sac), d = P(i + 1, 1, sac), k = V(0, kal, 0), o = V(0, y1, (z0 + z1) * .5f); b.Quad(NHMat.Paint, d, d + k, a + k, a, renk); b.Quad(NHMat.Paint, a + k, d + k, o + k, o + k, renk); b.Quad(NHMat.Paint, d, a, o, o, renk); }
            { Vector3 a = P(0, 1, sac), d = P(N + 2, 1, sac), k = V(0, kal, 0), o = V(0, y1, (z0 + z1) * .5f); b.Quad(NHMat.Paint, a, a + k, d + k, d, renk); b.Quad(NHMat.Paint, d + k, a + k, o + k, o + k, renk); b.Quad(NHMat.Paint, a, d, o, o, renk); }
        }
        private static void Kutu(NHMat m, float x, float y, float z, float w, float h, float d, NHCol c) => b.Box(m, V(x, y, z), V(w, h, d), c, true);
        private static void Koltuk(float x, float y, float z, float w, NHCol c) { Kutu(NHMat.PaintChrome, x, y + .16f, z, .1f, .32f, .1f, NHCol.Chrome); Kutu(NHMat.Solid, x, y + .38f, z, w, .14f, .5f, c); b.Beam(NHMat.Solid, V(x, y + .42f, z - .24f), V(x, y + .92f, z - .34f), w * .82f > .4f ? .16f : .12f, c); Kutu(NHMat.Solid, x, y + .7f, z - .29f, w, .48f, .12f, c); }
        private static void Fener(float y, float z, float x) { b.Ellipsoid(NHMat.Neon, V(-x, y, z), Vector3.one * .045f, 8, 6, NHCol.Red); b.Ellipsoid(NHMat.Neon, V(x, y, z), Vector3.one * .045f, 8, 6, NHCol.Green); }

        public static void Ciz(NHMeshBuilder m, int tip)
        {
            b = m; switch (tip)
            {
                case 0: Surat(); break; case 1: Yat(); break; case 2: Yelkenli(); break; default: Vapur(); break;
            }
            b = null;
        }
        private static void Surat()
        {
            Govde(7.4f, 2.5f, 1.12f, .5f, NHCol.Black, NHCol.Hull, NHCol.Cyan, NHCol.Cyan); Kokpit(.1f, .62f, .84f, .82f, NHCol.Cream);
            OnCam(.55f, 1.18f, .98f, .62f, .55f, .42f); Kutu(NHMat.Paint, 0, 1.08f, .62f, 1.9f, .3f, .42f, NHCol.Black); Kutu(NHMat.Neon, .42f, 1.2f, .4f, .42f, .13f, .02f, NHCol.Cyan); Kutu(NHMat.Neon, -.42f, 1.2f, .4f, .3f, .1f, .02f, NHCol.Magenta);
            for (int i = 0; i < 12; i++) { float a = i * Mathf.PI / 6, e = a + Mathf.PI / 6; b.Beam(NHMat.Solid, V(.42f + Mathf.Sin(a) * .17f, 1.2f + Mathf.Cos(a) * .15f, .24f + Mathf.Cos(a) * .07f), V(.42f + Mathf.Sin(e) * .17f, 1.2f + Mathf.Cos(e) * .15f, .24f + Mathf.Cos(e) * .07f), .028f, NHCol.Black); }
            Koltuk(-.45f, .8f, -.75f, .56f, NHCol.White); Koltuk(.45f, .8f, -1.05f, .56f, NHCol.White); Kutu(NHMat.Solid, 0, 1, -2.55f, 1.8f, .3f, .55f, NHCol.White); Kutu(NHMat.Solid, 0, 1.28f, -2.8f, 1.8f, .4f, .14f, NHCol.Teal);
            foreach (int s in new[] { -1, 1 })
            {   // Kıçtan takma motorlar, wake kemeri, burun korkuluğu
                b.Ellipsoid(NHMat.Paint, V(s * .42f, 1.28f, -3.95f), V(.17f, .3f, .29f), 16, 10, NHCol.Black); Kutu(NHMat.Paint, s * .42f, .55f, -3.92f, .1f, 1.2f, .24f, NHCol.Black); Kutu(NHMat.Paint, s * .42f, -.12f, -4, .34f, .04f, .5f, NHCol.Black); b.Ellipsoid(NHMat.Paint, V(s * .42f, -.4f, -4), V(.08f, .08f, .3f), 10, 8, NHCol.Black); Kutu(NHMat.Neon, s * .42f, 1.36f, -4.29f, .24f, .03f, .02f, NHCol.Cyan);
                b.Beam(NHMat.PaintChrome, V(s * 1.08f, 1.15f, -1.7f), V(s * .92f, 2.35f, -2), .06f, NHCol.Black); b.Beam(NHMat.PaintChrome, V(s * 1.04f, 1.15f, -2.3f), V(s * .92f, 2.35f, -2), .05f, NHCol.Black); Kutu(NHMat.Lamp, s * .6f, 2.3f, -1.93f, .16f, .08f, .06f, NHCol.ColdWhite);
            }
            b.Beam(NHMat.PaintChrome, V(-.92f, 2.35f, -2), V(.92f, 2.35f, -2), .07f, NHCol.Black); b.Beam(NHMat.Neon, V(-.86f, 2.41f, -2), V(.86f, 2.41f, -2), .025f, NHCol.Magenta); Korkuluk(.66f, .95f, 4, .24f, .84f, .025f); Fener(1.4f, 2.6f, .42f); Kutu(NHMat.PaintChrome, 0, 1.44f, 3.1f, .14f, .08f, .2f, NHCol.Chrome);
        }
        private static void Yat()
        {
            Govde(19, 5.2f, 2.15f, .95f, NHCol.Navy, NHCol.White, NHCol.Black, NHCol.Magenta); Guverte(NHMat.IcMese, 0, .985f, 0, .97f, -1, 1.2f); Korkuluk(.42f, .975f, 13, .8f, .93f, .035f);
            foreach (int s in new[] { -1, 1 }) { for (int i = 0; i < 5; i++) { float u = .42f + i * .085f; Vector3 p = Nokta(u, .68f); b.Ellipsoid(NHMat.Paint, V(s * (p.x - .02f), p.y, p.z), V(.06f, .15f, .42f), 14, 8, NHCol.Glass); } for (int i = 0; i < 3; i++) { float u = .2f + i * .2f; b.Ellipsoid(NHMat.Solid, V(s * (Yari(u) + .13f), 1.15f, -L * .5f + L * u), V(.14f, .42f, .14f), 12, 8, NHCol.Navy); b.Beam(NHMat.Solid, V(s * (Yari(u) + .1f), 1.5f, -L * .5f + L * u), V(s * Yari(u), 2.2f, -L * .5f + L * u), .02f, NHCol.White); } }
            Kat(-5.2f, 4.6f, 4, 2.15f, 4.15f, 3.4f, 1.5f, NHCol.White, NHCol.Glass, .3f); Kutu(NHMat.Paint, 0, 4.25f, -6.6f, 4.1f, .16f, 3, NHCol.White); foreach (int s in new[] { -1, 1 }) { b.Beam(NHMat.Paint, V(s * 1.95f, 2.15f, -7.7f), V(s * 1.95f, 4.2f, -7.4f), .14f, NHCol.White); b.Beam(NHMat.Neon, V(s * 2.06f, 4.18f, -8), V(s * 2.18f, 4.18f, 1), .04f, NHCol.Magenta); }
            Kutu(NHMat.Lamp, 0, 4.15f, -6.6f, 2.6f, .03f, 1.6f, NHCol.WarmWhite); Kutu(NHMat.Solid, 0, 2.4f, -8, 3.4f, .42f, .8f, NHCol.Cream); Kutu(NHMat.Solid, 0, 2.75f, -8.36f, 3.4f, .5f, .18f, NHCol.Cream); b.Cylinder(NHMat.IcMese, V(0, 2.15f, -6.7f), .08f, .08f, .62f, 10, NHCol.White); b.Cylinder(NHMat.Paint, V(0, 2.76f, -6.7f), .7f, .7f, .05f, 20, NHCol.White); Kutu(NHMat.IcMese, 0, .42f, -10.1f, 4, .1f, 1.3f, NHCol.White);
            // Üst köprü: ön cam, dümen, koltuk, sert tente, radar
            OnCam(-.1f, 4.35f, 1.55f, .8f, .7f, .5f); Kutu(NHMat.Paint, 0, 4.7f, .1f, 2.6f, .6f, .5f, NHCol.White); Kutu(NHMat.Neon, .5f, 5.02f, -.12f, .6f, .02f, .24f, NHCol.Cyan); Koltuk(.5f, 4.35f, -1.2f, .62f, NHCol.Cream); Koltuk(-.5f, 4.35f, -1.2f, .62f, NHCol.Cream); Kutu(NHMat.Solid, 0, 4.6f, -4.2f, 2.8f, .4f, .8f, NHCol.Cream);
            foreach (int s in new[] { -1, 1 }) { b.Beam(NHMat.Paint, V(s * 1.7f, 4.3f, -3.6f), V(s * 1.45f, 6.4f, -2.7f), .16f, NHCol.White); b.Beam(NHMat.Paint, V(s * 1.6f, 4.9f, -.3f), V(s * 1.4f, 6.4f, -.9f), .08f, NHCol.White); for (int i = 0; i < 6; i++) { b.Beam(NHMat.PaintChrome, V(s * 1.95f, 4.35f, -7.8f + i * .72f), V(s * 1.95f, 5.1f, -7.8f + i * .72f), .03f, NHCol.Chrome); if (i < 5) b.Beam(NHMat.PaintChrome, V(s * 1.95f, 5.1f, -7.8f + i * .72f), V(s * 1.95f, 5.1f, -7.08f + i * .72f), .04f, NHCol.Chrome); } }
            b.Ellipsoid(NHMat.Paint, V(0, 6.46f, -2.1f), V(1.75f, .1f, 1.9f), 24, 8, NHCol.White); b.Ellipsoid(NHMat.Paint, V(-.7f, 6.85f, -2.9f), V(.36f, .4f, .36f), 16, 10, NHCol.White); Kutu(NHMat.Paint, .5f, 6.85f, -2.7f, 1.3f, .1f, .14f, NHCol.White); b.Beam(NHMat.PaintChrome, V(.5f, 6.5f, -2.7f), V(.5f, 6.85f, -2.7f), .1f, NHCol.White); b.Beam(NHMat.PaintChrome, V(0, 6.5f, -3.2f), V(0, 8.6f, -3.6f), .03f, NHCol.Chrome); Kutu(NHMat.Solid, 0, 2.42f, 6.1f, 1.9f, .22f, 1.7f, NHCol.Cream); Fener(2.9f, 7, 1.05f);
        }
        private static void Yelkenli()
        {
            Govde(11, 3.2f, 1.1f, .8f, NHCol.Navy, NHCol.White, NHCol.Teal, NHCol.Cyan); Kokpit(.08f, .4f, .7f, .6f, NHCol.White); Kat(-1.1f, 2.6f, 1.7f, 1.1f, 1.7f, 1.4f, .6f, NHCol.White, NHCol.Glass, .04f); b.Beam(NHMat.PaintChrome, V(0, 1.1f, .9f), V(0, 14, .9f), .15f, NHCol.Chrome); b.Beam(NHMat.PaintChrome, V(0, 2.4f, .8f), V(0, 2.4f, -3.9f), .12f, NHCol.Chrome); b.Beam(NHMat.Solid, V(0, 2.58f, .6f), V(0, 2.58f, -3.7f), .3f, NHCol.Navy); b.Beam(NHMat.Solid, V(0, 13.8f, .9f), V(0, 1.4f, 5.2f), .03f, NHCol.Grey); b.Beam(NHMat.Solid, V(0, 13.8f, .9f), V(0, 1.1f, -5.3f), .03f, NHCol.Grey); Korkuluk(.02f, .96f, 12, .6f, .95f, .025f);
        }
        private static void Vapur()
        {
            Govde(56, 11.5f, 3.1f, 1.8f, NHCol.Brick, NHCol.White, NHCol.Black, NHCol.Amber); Guverte(NHMat.IcMese, 0, .985f, 0, .97f, -1, 2.4f); Korkuluk(.72f, .985f, 12, 1, .94f, .06f); Korkuluk(.005f, .12f, 5, 1, .94f, .06f);
            void Salon(float z0, float z1, float w, float y0, float y1, int n) { Kutu(NHMat.Paint, 0, (y0 + y1) * .5f, (z0 + z1) * .5f, w, y1 - y0, z1 - z0, NHCol.Cream); float a = (z1 - z0) / n; foreach (int s in new[] { -1, 1 }) for (int i = 0; i < n; i++) { float z = z0 + a * (i + .5f); Kutu(NHMat.Lamp, s * w * .5f, y0 + (y1 - y0) * .6f, z, .06f, (y1 - y0) * .46f, a * .72f, NHCol.WarmWhite); Kutu(NHMat.IcGul, s * w * .5f, y0 + (y1 - y0) * .34f, z, .12f, .09f, a * .8f, NHCol.White); Kutu(NHMat.IcGul, s * w * .5f, y0 + (y1 - y0) * .6f, z, .1f, (y1 - y0) * .46f, .07f, NHCol.White); } foreach (int s in new[] { -1, 1 }) for (int i = 0; i < 4; i++) Kutu(NHMat.Lamp, -w * .36f + i * w * .24f, y0 + (y1 - y0) * .6f, s > 0 ? z1 : z0, w * .17f, (y1 - y0) * .46f, .06f, NHCol.WarmWhite); }
            void Gezinti(float z0, float z1, float w, float y, float h) { int n = Mathf.RoundToInt((z1 - z0) / 2); foreach (int s in new[] { -1, 1 }) { for (int i = 0; i <= n; i++) { float z = Mathf.Lerp(z0, z1, i / (float)n); b.Beam(NHMat.Paint, V(s * w * .5f, y, z), V(s * w * .5f, y + h, z), .1f, NHCol.White); } foreach (float q in new[] { .4f, .72f, 1.05f }) b.Beam(q > 1 ? NHMat.Solid : NHMat.Paint, V(s * w * .5f, y + q, z0), V(s * w * .5f, y + q, z1), q > 1 ? .1f : .045f, q > 1 ? NHCol.Wood : NHCol.White); } }
            Salon(-22, 17, 8.8f, 3.1f, 5.9f, 17); Gezinti(-23, 18.5f, 10.8f, 3.1f, 2.9f); Kutu(NHMat.Paint, 0, 6.05f, -2, 11.3f, .26f, 43, NHCol.White); Kutu(NHMat.IcMese, 0, 6.2f, -2, 11, .05f, 42.6f, NHCol.White); foreach (int s in new[] { -1, 1 }) Kutu(NHMat.Neon, s * 5.67f, 6.05f, -2, .03f, .06f, 42, NHCol.Amber);
            Salon(-17, 11, 7.6f, 6.2f, 8.8f, 12); Gezinti(-22.8f, 18.6f, 10.8f, 6.2f, 1.05f); foreach (int s in new[] { -1, 1 }) for (int i = 0; i < 7; i++) b.Beam(NHMat.Paint, V(s * 4.9f, 6.2f, -17 + i * 5), V(s * 4.9f, 8.9f, -17 + i * 5), .1f, NHCol.White); Kutu(NHMat.Paint, 0, 8.95f, -3, 10.2f, .24f, 34, NHCol.White); for (int i = 0; i < 6; i++) foreach (int s in new[] { -1, 1 }) { Kutu(NHMat.IcMese, s * 2.4f, 6.62f, -21.6f + i * .75f, 3, .08f, .36f, NHCol.White); }
            // Kaptan köşkü, baca, direkler, filikalar, can simitleri
            Kat(6.5f, 12.6f, 6, 9.05f, 11.5f, 1.6f, .3f, NHCol.White, NHCol.Glass, .4f); foreach (int s in new[] { -1, 1 }) { Kutu(NHMat.Paint, s * 4.1f, 9.5f, 9.6f, 2.4f, .9f, 1.6f, NHCol.White); }
            b.Lathe(NHMat.Solid, V(0, 9, -5), new[] { new Vector2(1.75f, 0), new Vector2(1.6f, .3f), new Vector2(1.45f, 4.6f), new Vector2(1.55f, 4.7f), new Vector2(1.55f, 4.8f) }, 24, NHCol.Yellow); b.Lathe(NHMat.Solid, V(0, 13.8f, -5), new[] { new Vector2(1.52f, 0), new Vector2(1.5f, 1.1f), new Vector2(1.2f, 1.12f), new Vector2(1.1f, .5f), new Vector2(.01f, .5f) }, 24, NHCol.Black); foreach (int s in new[] { -1, 1 }) { b.Beam(NHMat.PaintChrome, V(s * 1.52f, 10.7f, -5), V(s * 1.52f, 12.7f, -5), .16f, NHCol.Red); b.Beam(NHMat.PaintChrome, V(s * 1.52f, 11.2f, -5.6f), V(s * 1.52f, 11.2f, -4.4f), .14f, NHCol.Red); }
            foreach (int s in new[] { -1, 1 }) for (int i = 0; i < 2; i++) { float z = -13 + i * 7; b.Ellipsoid(NHMat.Paint, V(s * 4.3f, 10, z), V(.85f, .7f, 2.5f), 18, 10, NHCol.Orange); b.Ellipsoid(NHMat.Paint, V(s * 4.3f, 10.2f, z), V(.8f, .72f, 2.35f), 18, 10, NHCol.White); foreach (float q in new[] { -1.7f, 1.7f }) { b.Beam(NHMat.Paint, V(s * 3.2f, 9.1f, z + q), V(s * 3.5f, 11.2f, z + q), .12f, NHCol.White); b.Beam(NHMat.Paint, V(s * 3.5f, 11.2f, z + q), V(s * 4.4f, 11.3f, z + q), .1f, NHCol.White); } }
            for (int i = 0; i < 6; i++) foreach (int s in new[] { -1, 1 }) for (int k = 0; k < 10; k++) { float z = -19 + i * 7, a = k * Mathf.PI / 5, e = a + Mathf.PI / 5; b.Beam(NHMat.Solid, V(s * 5.46f, 6.85f + Mathf.Sin(a) * .34f, z + Mathf.Cos(a) * .34f), V(s * 5.46f, 6.85f + Mathf.Sin(e) * .34f, z + Mathf.Cos(e) * .34f), .13f, k % 5 < 2 ? NHCol.White : NHCol.Orange); }
            b.Beam(NHMat.Paint, V(0, 11.6f, 8), V(0, 17.5f, 7.4f), .2f, NHCol.Yellow); b.Beam(NHMat.Paint, V(-1.6f, 15.2f, 7.6f), V(1.6f, 15.2f, 7.6f), .1f, NHCol.Yellow); Kutu(NHMat.Paint, 0, 13, 8.3f, 2.2f, .16f, .3f, NHCol.White); b.Beam(NHMat.Paint, V(0, 3.1f, -26.5f), V(0, 7, -27.3f), .1f, NHCol.White); Kutu(NHMat.Solid, 0, 6.4f, -27.9f, .03f, .9f, 1.4f, NHCol.Red); b.Ellipsoid(NHMat.Lamp, V(0, 17.6f, 7.4f), Vector3.one * .16f, 10, 8, NHCol.WarmWhite); Fener(10.3f, 9.6f, 5.35f);
        }

        private static GameObject yelken;
        /// <summary>Yelkenli için kullanıcının verdiği hazır model; yoksa kodla çizilen.</summary>
        public static GameObject Yelken(Transform p)
        {
            if (yelken == null) yelken = Resources.Load<GameObject>("NeonHorizon/Gemi/Pre/sailboat"); if (yelken == null) return null; GameObject k = new GameObject("Tekne_2"); k.transform.SetParent(p, false); GameObject g = Object.Instantiate(yelken, k.transform); BoxCollider c = g.GetComponent<BoxCollider>(); float o = 1; if (c != null) { o = 11.4f / Mathf.Max(.1f, Mathf.Max(c.size.z, c.size.x)); c.enabled = false; Object.Destroy(c); } g.transform.localPosition = Vector3.down * .3f; g.transform.localRotation = Quaternion.identity; g.transform.localScale = Vector3.one * o; g.transform.GetChild(0).localPosition += Vector3.down * .2f; return k;
        }
    }
}
