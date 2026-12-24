using System.Collections.Generic;
using UnityEngine;

namespace NeonHorizon
{
    /// <summary>Çizgiyle çizilmiş hologram panolar: İstanbul siluetleri, vapur, Galata, harita, nabız, insan bedeni ve neon yazı. Doku kullanmaz, her boyda keskindir.</summary>
    public sealed class NHHolo
    {
        public const int Siluet = 0, Galata = 1, KizKulesi = 2, Vapur = 3, Harita = 4, Nabiz = 5, Beden = 6, Arti = 7;
        // Harfler 3x5 ızgarada: ilk rakam x (0-2), ikinci rakam y (0-4); virgül yeni çizgi
        private static readonly Dictionary<char, string> Harf = new Dictionary<char, string>
        {
            ['A'] = "0003142320,0222", ['B'] = "00041423221202,1221201000", ['C'] = "24040020", ['D'] = "00041423211000", ['E'] = "24040020,0212", ['F'] = "240400,0212", ['G'] = "240400202212", ['H'] = "0004,2024,0222", ['I'] = "1014", ['J'] = "24211001", ['K'] = "0004,240220", ['L'] = "040020", ['M'] = "0004122420", ['N'] = "00042024", ['O'] = "0004242000", ['P'] = "0004242202", ['R'] = "0004242202,1220", ['S'] = "240402222000", ['T'] = "0424,1410", ['U'] = "04002024", ['V'] = "041024", ['Y'] = "041224,1210", ['Z'] = "04240020",
            ['0'] = "0004242000", ['1'] = "031410", ['2'] = "042422020020", ['3'] = "04242000,0222", ['4'] = "040222,2420", ['5'] = "240402222000", ['6'] = "240400202202", ['7'] = "042410", ['8'] = "0004242000,0222", ['9'] = "220204242000", ['+'] = "0222,1311", ['-'] = "0222", ['/'] = "0024", ['°'] = "0304141303", ['>'] = "042200", ['.'] = "1011"
        };
        private readonly NHMeshBuilder b; private readonly Vector3 o, r, u, n; private readonly float w, h; private float kat;

        /// <summary>o: panonun ortası, r: bakana göre sağ, u: yukarı.</summary>
        public NHHolo(NHMeshBuilder b, Vector3 o, Vector3 r, Vector3 u, float w, float h) { this.b = b; this.o = o; this.r = r.normalized; this.u = u.normalized; n = -Vector3.Cross(this.r, this.u); this.w = w; this.h = h; }
        private Vector3 P(float x, float y) => o + r * ((x - .5f) * w) + u * ((y - .5f) * h) + n * (.02f + kat);
        private void Ciz(Vector3 a, Vector3 c, float t, NHCol renk) { Vector3 d = c - a; if (d.sqrMagnitude < 1e-7f) return; d.Normalize(); Vector3 p = Vector3.Cross(n, d) * (t * .5f); if (Vector3.Dot(Vector3.Cross(d, p), Vector3.Cross(r, u)) < 0) p = -p; d *= t * .5f; b.Quad(NHMat.Neon, a - d - p, a - d + p, c + d + p, c + d - p, renk); }
        /// <summary>Art arda x,y noktaları (0-1 arası).</summary>
        public NHHolo Yol(NHCol renk, float t, params float[] p) { for (int i = 0; i + 3 < p.Length; i += 2) Ciz(P(p[i], p[i + 1]), P(p[i + 2], p[i + 3]), t, renk); return this; }
        /// <summary>Yay; oran korunur, yarıçap yükseklik cinsinden.</summary>
        public NHHolo Yay(NHCol renk, float t, float x, float y, float q, float a0 = 0, float a1 = 360, int seg = 24, float basik = 1) { float e = h / w; for (int i = 0; i < seg; i++) { float a = Mathf.Lerp(a0, a1, i / (float)seg) * Mathf.Deg2Rad, c = Mathf.Lerp(a0, a1, (i + 1) / (float)seg) * Mathf.Deg2Rad; Ciz(P(x + Mathf.Cos(a) * q * e, y + Mathf.Sin(a) * q * basik), P(x + Mathf.Cos(c) * q * e, y + Mathf.Sin(c) * q * basik), t, renk); } return this; }
        /// <summary>Koyu cam zemin ve ışıklı çerçeve.</summary>
        public NHHolo Zemin(NHCol cerceve, float t = .025f) { Vector3 a = P(0, 0) - n * .012f, c = P(0, 1) - n * .012f, d = P(1, 1) - n * .012f, e = P(1, 0) - n * .012f; b.Quad(NHMat.Paint, a, c, d, e, NHCol.Black); return Yol(cerceve, t, 0, 0, 0, 1, 1, 1, 1, 0, 0, 0); }
        /// <summary>Yazı; x: hiza 0 sol, .5 orta. boy: panonun yüksekliğine oranı.</summary>
        public NHHolo Yazi(string s, float x, float y, float boy, NHCol renk, float hiza = .5f, float t = 0)
        {
            float g = boy * h, en = g * .5f, ara = en * 1.5f, top = s.Length * ara - (ara - en), bas = (x - .5f) * w - top * hiza; if (t <= 0) t = g * .11f; Vector3 S(float px, float py) => o + r * px + u * ((y - .5f) * h + py) + n * (.024f + kat);
            for (int i = 0; i < s.Length; i++)
            {
                char c = s[i]; float x0 = bas + i * ara; char k = c == 'İ' ? 'I' : c == 'Ş' ? 'S' : c == 'Ğ' ? 'G' : c == 'Ö' ? 'O' : c == 'Ü' ? 'U' : c == 'Ç' ? 'C' : c; if (!Harf.TryGetValue(k, out string yol)) continue;
                foreach (string q0 in yol.Split(',')) { string q = q0.Replace(" ", ""); for (int j = 0; j + 3 < q.Length; j += 2) Ciz(S(x0 + (q[j] - '0') * en * .5f, (q[j + 1] - '0') * g * .25f - g * .5f), S(x0 + (q[j + 2] - '0') * en * .5f, (q[j + 3] - '0') * g * .25f - g * .5f), t, renk); }
                float mx = x0 + en * .5f; if (c == 'İ') Ciz(S(mx, g * .68f), S(mx, g * .72f), t, renk); if (c == 'Ö' || c == 'Ü') foreach (int e in new[] { -1, 1 }) Ciz(S(mx + e * en * .25f, g * .68f), S(mx + e * en * .25f, g * .72f), t, renk); if (c == 'Ğ') { Ciz(S(mx - en * .3f, g * .74f), S(mx, g * .65f), t, renk); Ciz(S(mx, g * .65f), S(mx + en * .3f, g * .74f), t, renk); } if (c == 'Ş' || c == 'Ç') { Ciz(S(mx, -g * .5f), S(mx, -g * .68f), t, renk); Ciz(S(mx, -g * .68f), S(mx - en * .2f, -g * .72f), t, renk); }
            }
            return this;
        }
        public NHHolo Resim(int tip, NHCol a, NHCol c, float t = .012f)
        {
            float e = h / w; switch (tip)
            {
                case Siluet:
                    Yol(a, t, .03f, .22f, .97f, .22f); for (int i = 0; i < 9; i++) Yol(a, t * .7f, .06f + i * .1f, .16f - i % 3 * .035f, .12f + i * .1f, .16f - i % 3 * .035f);
                    // Köprü
                    foreach (float x in new[] { .62f, .86f }) Yol(c, t * 1.4f, x - .008f, .22f, x - .004f, .74f, x + .004f, .74f, x + .008f, .22f); Yol(c, t, .5f, .34f, .97f, .34f); { float px = .62f, py = .72f; for (int i = 1; i <= 16; i++) { float k = i / 16f, x = .62f + .24f * k, y = .38f + Mathf.Pow(k * 2 - 1, 2) * .34f; Yol(c, t, px, py, x, y); if (i < 16) Yol(c, t * .6f, x, y, x, .34f); px = x; py = y; } } Yol(c, t, .62f, .72f, .5f, .34f); Yol(c, t, .86f, .72f, .97f, .36f);
                    // Cami: kubbe ve minareler
                    Yay(a, t, .28f, .36f, .16f, 0, 180, 18); Yay(a, t, .28f - .17f * e, .3f, .08f, 0, 180, 12); Yay(a, t, .28f + .17f * e, .3f, .08f, 0, 180, 12); Yol(a, t, .28f - .26f * e, .22f, .28f - .26f * e, .3f, .28f + .26f * e, .3f, .28f + .26f * e, .22f); Yol(a, t, .28f, .52f, .28f, .58f); foreach (int s in new[] { -1, 1 }) foreach (float q in new[] { .3f, .36f }) { float x = .28f + s * q * e; Yol(a, t, x - .01f * e, .22f, x - .01f * e, .62f, x, .72f, x + .01f * e, .62f, x + .01f * e, .22f); Yol(a, t, x - .022f * e, .52f, x + .022f * e, .52f); }
                    Kule(.09f, .22f, .55f, a, t); for (int i = 0; i < 11; i++) { float x = .41f + i * .012f * (1 + i % 2), y = .3f + (i * 7 % 5) * .05f; Yol(a, t * .7f, x, .22f, x, y, x + .014f, y, x + .014f, .22f); } break;
                case Galata: Kule(.5f, .1f, .8f, a, t); Yol(c, t, .08f, .1f, .92f, .1f); for (int i = 0; i < 7; i++) { float x = .1f + i * .115f, y = .16f + (i * 5 % 4) * .04f; if (Mathf.Abs(x + .04f - .5f) < .16f) continue; Yol(c, t * .7f, x, .1f, x, y, x + .04f, y + .03f, x + .08f, y, x + .08f, .1f); } break;
                case KizKulesi:
                    { float x = .5f; Yol(a, t, x - .34f * e, .2f, x - .3f * e, .28f, x + .3f * e, .28f, x + .34f * e, .2f); Yol(a, t, x - .24f * e, .28f, x - .24f * e, .42f, x + .1f * e, .42f, x + .1f * e, .28f); Yol(a, t, x - .24f * e, .42f, x - .07f * e, .5f, x + .1f * e, .42f); Yol(a, t, x - .02f * e, .46f, x - .02f * e, .64f, x + .14f * e, .64f, x + .14f * e, .28f); Yol(a, t, x - .05f * e, .64f, x + .17f * e, .64f); Yay(a, t, x + .06f * e, .66f, .075f, 0, 180, 12); Yol(a, t, x + .06f * e, .735f, x + .06f * e, .88f); Yol(c, t, x + .06f * e, .87f, x + .16f * e, .85f, x + .06f * e, .81f); for (int i = 0; i < 4; i++) Yol(a, t * .7f, x - (.19f - i * .07f) * e, .33f, x - (.19f - i * .07f) * e, .38f); for (int i = 0; i < 3; i++) Yol(c, t, .12f + i * .05f, .15f - i * .045f, .88f - i * .07f, .15f - i * .045f); } break;
                case Vapur:
                    Yol(a, t, .1f, .42f, .16f, .26f, .84f, .26f, .92f, .44f, .1f, .42f); Yol(a, t, .18f, .43f, .18f, .54f, .82f, .54f, .82f, .435f); Yol(a, t, .26f, .54f, .26f, .64f, .74f, .64f, .74f, .54f); for (int i = 0; i < 10; i++) Yol(a, t * .7f, .22f + i * .06f, .46f, .25f + i * .06f, .46f, .25f + i * .06f, .5f, .22f + i * .06f, .5f, .22f + i * .06f, .46f); Yol(c, t * 1.3f, .47f, .64f, .47f, .8f, .55f, .8f, .55f, .64f); Yol(c, t, .47f, .75f, .55f, .75f); for (int i = 0; i < 6; i++) Yay(a, t, .1f + i * .16f, .16f, .05f, 20, 160, 6); foreach ((float x, float y) in new[] { (.2f, .82f), (.3f, .74f), (.8f, .84f) }) Yol(c, t, x - .04f, y + .03f, x, y, x + .04f, y + .035f); break;
                case Harita:
                    Yay(a, t, .5f, .5f, .42f, 0, 360, 40); Yay(a, t * .7f, .5f, .5f, .27f, 0, 360, 32); { float px = .46f, py = .92f; for (int i = 1; i <= 12; i++) { float y = .92f - i * .07f, x = .5f + Mathf.Sin(i * .9f) * .05f; foreach (float q in new[] { -.035f, .035f }) Yol(c, t * 1.3f, px + q, py, x + q, y); px = x; py = y; } } for (int i = 0; i < 9; i++) { float g = i * 40 * Mathf.Deg2Rad; Yol(a, t * .6f, .5f + Mathf.Cos(g) * .12f * e, .5f + Mathf.Sin(g) * .12f, .5f + Mathf.Cos(g + .25f) * .4f * e, .5f + Mathf.Sin(g + .25f) * .4f); } Yay(c, t * 1.4f, .5f + .2f * e, .42f, .035f, 0, 360, 10); break;
                case Nabiz: Yol(a, t * 1.6f, .04f, .5f, .3f, .5f, .35f, .62f, .4f, .4f, .46f, .92f, .53f, .08f, .59f, .6f, .64f, .5f, .96f, .5f); break;
                case Arti: { float q = .13f, s = .4f; Yol(a, t * 1.6f, .5f - q * e, .5f + s, .5f + q * e, .5f + s, .5f + q * e, .5f + q, .5f + s * e, .5f + q, .5f + s * e, .5f - q, .5f + q * e, .5f - q, .5f + q * e, .5f - s, .5f - q * e, .5f - s, .5f - q * e, .5f - q, .5f - s * e, .5f - q, .5f - s * e, .5f + q, .5f - q * e, .5f + q, .5f - q * e, .5f + s); } break;
                case Beden:
                    Yay(a, t, .5f, .88f, .062f, 0, 360, 18); foreach (int s in new[] { -1, 1 }) { float X(float q) => .5f + s * q * e; Yol(a, t, X(.022f), .82f, X(.025f), .79f, X(.13f), .75f, X(.155f), .69f, X(.175f), .56f, X(.2f), .43f, X(.17f), .425f, X(.14f), .55f, X(.115f), .65f, X(.095f), .53f, X(.115f), .43f, X(.1f), .26f, X(.08f), .07f, X(.035f), .07f, X(.03f), .26f, X(0), .42f); for (int i = 0; i < 4; i++) Yol(c, t * .7f, X(.01f), .71f - i * .035f, X(.07f), .69f - i * .035f); } Yol(c, t * .8f, .5f, .78f, .5f, .46f); Yay(c, t * 1.4f, .5f + .03f * e, .67f, .022f, 0, 360, 10); break;
            }
            return this;
        }
        private void Kule(float x, float y, float b0, NHCol a, float t) { float e = h / w; float X(float q) => x + q * b0 * e; float Y(float q) => y + q * b0; Yol(a, t, X(-.15f), Y(0), X(-.135f), Y(.58f), X(-.175f), Y(.6f), X(-.175f), Y(.66f), X(-.125f), Y(.67f), X(-.125f), Y(.76f), X(0), Y(1), X(.125f), Y(.76f), X(.125f), Y(.67f), X(.175f), Y(.66f), X(.175f), Y(.6f), X(.135f), Y(.58f), X(.15f), Y(0)); Yol(a, t, X(-.175f), Y(.6f), X(.175f), Y(.6f)); Yol(a, t, X(-.125f), Y(.67f), X(.125f), Y(.67f)); Yol(a, t, X(-.125f), Y(.76f), X(.125f), Y(.76f)); Yol(a, t, X(0), Y(1), X(0), Y(1.07f)); for (int i = 0; i < 4; i++) foreach (int s in new[] { -1, 0, 1 }) Yol(a, t * .8f, X(s * .07f), Y(.12f + i * .12f), X(s * .07f), Y(.17f + i * .12f)); foreach (int s in new[] { -1, 0, 1 }) Yol(a, t * .8f, X(s * .07f), Y(.69f), X(s * .07f), Y(.735f)); }
    }
}
