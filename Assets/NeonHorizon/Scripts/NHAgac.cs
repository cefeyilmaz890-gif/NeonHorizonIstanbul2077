using System.Collections.Generic;
using UnityEngine;

namespace NeonHorizon
{
    /// <summary>
    /// Kodla üretilen ağaçlar: dallı gövde + yaprak öbeği kartları. Boy 1 birimdir, basarken büyütülür. Bir kez kurulur, arka plan iş parçacıkları okur.
    /// 0 çınar, 1 ıhlamur, 2 erguvan, 3 genç çınar, 4 kızılçam, 5 meşe, 6 fıstık çamı, 7 servi.
    /// </summary>
    public static class NHAgac
    {
        private class Damga { public Vector3[] v, n, yv, yn; public Vector2[] yu; public Color32[] yc; public int[] i, yi; }
        private static Damga[] hepsi; public static bool Hazir => hepsi != null; public const int Cinar = 0, Servi = 7, FistikCami = 6;

        /// <summary>Doku ve gölgelendirici yoksa eski ağaçlar kalır.</summary>
        public static void Kur(bool var) { if (!var) { hepsi = null; return; } if (hepsi != null) return; Damga[] h = new Damga[24]; for (int k = 0; k < h.Length; k++) h[k] = Uret(k % 8, new NHRng(913 + k * 77)); hepsi = h; }

        private static Damga Uret(int tur, NHRng r)
        {
            List<Vector3> v = new List<Vector3>(), n = new List<Vector3>(), yv = new List<Vector3>(), yn = new List<Vector3>(); List<Vector2> yu = new List<Vector2>(); List<Color32> yc = new List<Color32>(); List<int> ix = new List<int>(), yi = new List<int>();
            void Boru(Vector3 a, Vector3 b, float ra, float rb, int seg)
            {
                Vector3 d = (b - a).normalized, x = Vector3.Cross(d, Mathf.Abs(d.y) < .9f ? Vector3.up : Vector3.right).normalized, z = Vector3.Cross(d, x); int o = v.Count; for (int k = 0; k <= seg; k++) { float t = k * 2 * Mathf.PI / seg; Vector3 q = x * Mathf.Cos(t) + z * Mathf.Sin(t); v.Add(a + q * ra); n.Add(q); v.Add(b + q * rb); n.Add(q); }
                for (int k = 0; k < seg; k++) { int q = o + k * 2; ix.Add(q); ix.Add(q + 1); ix.Add(q + 3); ix.Add(q); ix.Add(q + 3); ix.Add(q + 2); }
            }
            // m: tacın ortası, y: yarı eksenler. Normal taçtan dışa bakar; ışık bütün taç bir kütleymiş gibi yumuşak düşer.
            void Kart(Vector3 p, Vector3 sag, Vector3 ust, float en, float boy, int hucre, Color ton, Vector3 m, Vector3 yar)
            {
                Vector2 u0 = new Vector2(hucre % 2 * .5f + .004f, hucre / 2 * .5f + .004f); const float du = .492f; bool ay = r.Value < .5f; int o = yv.Count; for (int k = 0; k < 4; k++)
                {
                    float a = k == 0 || k == 1 ? -.5f : .5f, b = k == 1 || k == 2 ? .5f : -.5f; Vector3 q = p + sag * (a * en) + ust * (b * boy), e = q - m; e = new Vector3(e.x / yar.x, e.y / yar.y, e.z / yar.z); float dis = Mathf.Clamp01(e.magnitude), alt = Mathf.Clamp01(.5f + e.y * .5f), g = Mathf.Lerp(.5f, 1, dis * dis) * Mathf.Lerp(.62f, 1.06f, alt); yv.Add(q); yn.Add((e.normalized + Vector3.up * .35f).normalized); yu.Add(u0 + new Vector2((ay ? .5f - a : a + .5f) * du, (b + .5f) * du)); yc.Add(new Color(Mathf.Clamp01(ton.r * g), Mathf.Clamp01(ton.g * g), Mathf.Clamp01(ton.b * g), Mathf.Clamp01(q.y * .5f + dis * .5f)));
                }
                yi.Add(o); yi.Add(o + 1); yi.Add(o + 2); yi.Add(o); yi.Add(o + 2); yi.Add(o + 3);
            }
            Vector3 Rast() { float z = r.Range(-1f, 1f), a = r.Range(0, 6.283f), q = Mathf.Sqrt(1 - z * z); return new Vector3(q * Mathf.Cos(a), z, q * Mathf.Sin(a)); }
            void Tac(Vector3 m, Vector3 yar, int adet, float boy, int hucre, Color ton)
            {
                for (int k = 0; k < adet; k++)
                {
                    float y = 1 - 2 * (k + .5f) / adet, a = k * 2.39996f + r.Range(-.3f, .3f), q = Mathf.Sqrt(1 - y * y), ic = k % 4 == 3 ? r.Range(.25f, .6f) : r.Range(.72f, .95f); Vector3 d = new Vector3(q * Mathf.Cos(a), y, q * Mathf.Sin(a)), p = m + Vector3.Scale(d, yar) * ic, bak = (d + Rast() * .55f).normalized, sag = Vector3.Cross(Vector3.up, bak); if (sag.sqrMagnitude < .02f) sag = Vector3.right; sag.Normalize(); Vector3 ust = Vector3.Cross(bak, sag); float don = r.Range(-.6f, .6f); Vector3 s2 = sag * Mathf.Cos(don) + ust * Mathf.Sin(don), u2 = ust * Mathf.Cos(don) - sag * Mathf.Sin(don), t = Vector3.one * r.Range(.88f, 1.08f); float bo = boy * r.Range(.85f, 1.15f); Kart(p, s2, u2, bo, bo, hucre, new Color(ton.r * t.x, ton.g * t.y, ton.b * t.z), m, yar * 1.12f);
                }
            }
            switch (tur)
            {
                case 0: case 1: case 2: case 3: case 5:
                    {
                        float ip = tur == 2 ? .26f : tur == 1 ? .3f : .36f, kal = tur == 0 ? .034f : tur == 5 ? .036f : tur == 3 ? .02f : .024f; Vector3 bas = new Vector3(r.Range(-.03f, .03f), ip, r.Range(-.03f, .03f)); Boru(new Vector3(0, -.06f, 0), Vector3.up * .03f, kal * 1.5f, kal * 1.12f, 7); Boru(Vector3.up * .03f, bas, kal * 1.12f, kal * .8f, 7);
                        Vector3 m = new Vector3(0, tur == 2 ? .62f : .66f, 0), yar = tur == 0 ? new Vector3(.37f, .33f, .37f) : tur == 1 ? new Vector3(.26f, .36f, .26f) : tur == 2 ? new Vector3(.36f, .3f, .36f) : tur == 3 ? new Vector3(.24f, .31f, .24f) : new Vector3(.4f, .31f, .4f); int dal = tur == 3 ? 3 : 5;
                        for (int k = 0; k < dal; k++) { float a = k * 6.283f / dal + r.Range(-.4f, .4f), g = r.Range(.45f, .7f); Vector3 u = m + new Vector3(Mathf.Cos(a) * yar.x * g, r.Range(-.1f, .16f), Mathf.Sin(a) * yar.z * g), o = Vector3.Lerp(bas, u, .5f) + Vector3.up * .035f; Boru(bas - Vector3.up * r.Range(0, .05f), o, kal * .55f, kal * .36f, 5); Boru(o, u, kal * .36f, kal * .12f, 4); }
                        Color ton = tur == 2 ? new Color(1f, .5f, .86f) : tur == 1 ? new Color(.86f, .98f, .72f) : tur == 5 ? new Color(.66f, .74f, .52f) : new Color(.92f, .96f, .72f); Tac(m, yar, tur == 3 ? 30 : tur == 5 ? 34 : 46, tur == 3 ? .3f : tur == 5 ? .4f : .35f, tur == 1 || tur == 2 || tur == 5 ? 1 : 0, ton); break;
                    }
                case 4:
                    {
                        Vector3 e = new Vector3(r.Range(-.05f, .05f), .92f, r.Range(-.05f, .05f)); Boru(new Vector3(0, -.06f, 0), e * .5f, .022f, .015f, 6); Boru(e * .5f, e, .015f, .004f, 5);
                        for (int kat = 0; kat < 6; kat++) { float y = .4f + kat * .105f, R = Mathf.Lerp(.25f, .07f, kat / 5f); int c = kat < 4 ? 4 : 3; for (int k = 0; k < c; k++) { float a = k * 6.283f / c + kat * 1.1f + r.Range(-.3f, .3f); Vector3 d = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a)), p = e * (y / .92f) + d * R * .62f + Vector3.up * r.Range(-.02f, .02f); p.y = y; Vector3 sag = Vector3.Cross(Vector3.up, d), ust = (d * .55f + Vector3.up * .8f).normalized; float b = R * 1.7f + .06f; Kart(p, sag, ust, b, b * .9f, 2, new Color(.72f, .84f, .66f), new Vector3(0, .66f, 0), new Vector3(.27f, .36f, .27f)); if (kat < 4 && k % 2 == 0) Boru(e * (y / .92f), p, .006f, .002f, 3); } }
                        break;
                    }
                case 6:
                    {
                        Vector3 e = new Vector3(r.Range(-.04f, .04f), .66f, r.Range(-.04f, .04f)); Boru(new Vector3(0, -.06f, 0), e * .6f, .026f, .02f, 7); Boru(e * .6f, e, .02f, .016f, 6); Vector3 m = new Vector3(0, .82f, 0), yar = new Vector3(.4f, .14f, .4f);
                        for (int k = 0; k < 6; k++) { float a = k * 1.047f + r.Range(-.3f, .3f); Boru(e, m + new Vector3(Mathf.Cos(a) * .27f, -.03f, Mathf.Sin(a) * .27f), .012f, .004f, 4); } Tac(m, yar, 26, .33f, 2, new Color(.7f, .84f, .6f)); break;
                    }
                default:
                    {
                        Boru(new Vector3(0, -.06f, 0), Vector3.up * .3f, .016f, .012f, 5); Vector3 m = new Vector3(0, .52f, 0), yar = new Vector3(.1f, .5f, .1f); for (int kat = 0; kat < 5; kat++) { float y = .19f + kat * .165f, R = kat == 0 ? .085f : kat == 1 ? .1f : kat == 2 ? .09f : kat == 3 ? .068f : .038f; for (int k = 0; k < 4; k++) { float a = k * 1.571f + kat * .7f + r.Range(-.15f, .15f); Vector3 d = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a)); Kart(d * R * .5f + Vector3.up * (y + r.Range(-.02f, .02f)), Vector3.Cross(Vector3.up, d), (Vector3.up - d * .06f).normalized, R * 2.5f, .31f, 3, new Color(.62f, .74f, .6f), m, yar); } } break;
                    }
            }
            return new Damga { v = v.ToArray(), n = n.ToArray(), i = ix.ToArray(), yv = yv.ToArray(), yn = yn.ToArray(), yu = yu.ToArray(), yc = yc.ToArray(), yi = yi.ToArray() };
        }

        /// <summary>Ağacı mesh kurucuya ekler. Yeri belirleyici tohumdur: aynı noktada hep aynı ağaç çıkar.</summary>
        /// <summary>Çalı, çit ve fide: ağaç tacından seyreltilmiş yaprak kartları, gövdesiz. p zemin, en yarıçap, boy yükseklik.</summary>
        public static void Cali(NHMeshBuilder b, Vector3 p, float en, float boy, int kart = 18, int tur = 1)
        {
            if (hepsi == null) { b.Ellipsoid(NHMat.Solid, p + Vector3.up * boy * .5f, new Vector3(en, boy * .5f, en), 9, 6, NHCol.Leaf1); return; }
            int tohum = (int)Mathf.Abs(p.x * 53.7f + p.z * 91.3f); Damga d = hepsi[tohum % 3 * 8 + tur]; Vector3 lo = Vector3.one * 9, hi = -lo; foreach (Vector3 v in d.yv) { lo = Vector3.Min(lo, v); hi = Vector3.Max(hi, v); } Vector3 m = (lo + hi) * .5f, y2 = (hi - lo) * .5f; Quaternion q = Quaternion.Euler(0, tohum % 360, 0); NHMeshBuilder.Sub y = b.Get(NHMat.Yaprak); int n = d.yv.Length / 4, ad = Mathf.Max(1, n / kart); float ton = .82f + tohum % 23 * .012f;
            for (int c = tohum % ad; c < n; c += ad)
            {
                Vector3 orta = (d.yv[c * 4] + d.yv[c * 4 + 2]) * .5f, w = orta - m; w = new Vector3(w.x / y2.x, w.y / y2.y, w.z / y2.z); float kk = 1.9f * en / Mathf.Max(.01f, y2.x) * .75f; int o = y.v.Count;
                for (int k = 0; k < 4; k++) { Vector3 yer = new Vector3(w.x * en * .8f, boy * (.5f + w.y * .38f), w.z * en * .8f) + Vector3.Scale(d.yv[c * 4 + k] - orta, new Vector3(kk, Mathf.Min(kk, boy / Mathf.Max(.01f, y2.y) * .7f), kk)); Color32 r = d.yc[c * 4 + k]; r.r = (byte)Mathf.Min(255, r.r * ton); r.g = (byte)Mathf.Min(255, r.g * ton); r.b = (byte)Mathf.Min(255, r.b * ton); b.Vert(y, p + q * yer, q * d.yn[c * 4 + k], d.yu[c * 4 + k], Vector3.right, r); }
                y.i.Add(o); y.i.Add(o + 1); y.i.Add(o + 2); y.i.Add(o); y.i.Add(o + 2); y.i.Add(o + 3);
            }
        }
        public static void Bas(NHMeshBuilder b, Vector3 p, float h, int tur, bool pembe = false)
        {
            int tohum = (int)Mathf.Abs(p.x * 53.7f + p.z * 91.3f); Damga d = hepsi[tohum / 7 % 3 * 8 + tur]; Quaternion q = Quaternion.Euler(0, tohum % 360, 0); float en = h * (.92f + tohum % 17 * .01f); Vector3 olcu = new Vector3(en, h, en); Vector2 pal = NHMeshBuilder.Pal(NHCol.Trunk); float ton = .88f + tohum % 23 * .011f, sari = tohum % 11 * .012f;
            NHMeshBuilder.Sub s = b.Get(NHMat.Solid), y = b.Get(NHMat.Yaprak); int o = s.v.Count; Color32 ak = new Color32(235, 0, 255, 255); for (int k = 0; k < d.v.Length; k++) b.Vert(s, p + q * Vector3.Scale(d.v[k], olcu), q * d.n[k], pal, Vector3.right, ak); foreach (int i in d.i) s.i.Add(o + i);
            o = y.v.Count; for (int k = 0; k < d.yv.Length; k++) { Color32 c = d.yc[k]; c.r = (byte)Mathf.Min(255, c.r * (ton + sari)); c.g = (byte)Mathf.Min(255, c.g * ton); c.b = (byte)Mathf.Min(255, c.b * ton); if (pembe) { float g = c.g * (.9f + k / 4 % 5 * .05f); c.r = (byte)Mathf.Min(255, g * 1.6f); c.g = (byte)(g * .4f); c.b = (byte)Mathf.Min(255, g * .95f); } b.Vert(y, p + q * Vector3.Scale(d.yv[k], olcu), q * d.yn[k], d.yu[k], Vector3.right, c); } foreach (int i in d.yi) y.i.Add(o + i);
        }
    }
}
