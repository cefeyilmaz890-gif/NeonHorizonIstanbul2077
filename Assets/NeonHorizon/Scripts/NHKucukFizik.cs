using System.Collections.Generic;
using UnityEngine;

namespace NeonHorizon
{
    public static class NHKucukFizik
    {
        public static readonly int[] DartSira = { 20, 1, 18, 4, 13, 6, 10, 15, 2, 17, 3, 19, 7, 16, 8, 11, 14, 9, 12, 5 };
        /// <summary>Gerçek tahta ölçüleri (metre): boğa .00635, dış boğa .0159, üçlü .099-.107, ikili .162-.170.</summary>
        public static int DartPuan(Vector2 p, out string ne)
        {
            float r = p.magnitude; if (r < .00635f) { ne = "Tam merkez, 50!"; return 50; } if (r < .0159f) { ne = "Dış merkez, 25"; return 25; } if (r > .17f) { ne = "Tahtanın dışı"; return 0; } float a = Mathf.Atan2(p.x, p.y) * Mathf.Rad2Deg; int s = DartSira[Mathf.FloorToInt(Mathf.Repeat(a + 9, 360) / 18) % 20]; if (r > .099f && r < .107f) { ne = "Üçlü " + s; return s * 3; } if (r > .162f) { ne = "İkili " + s; return s * 2; } ne = s.ToString(); return s;
        }
    }

    /// <summary>Sekiz top bilardo: 16 top, altı cep, bant ve top çarpışması. Çizimden bağımsız.</summary>
    public class NHBilardo
    {
        public const float X = 1.27f, Z = .635f, R = .0286f; public static readonly Vector2[] Cep = { new Vector2(-X - .012f, -Z - .012f), new Vector2(0, -Z - .03f), new Vector2(X + .012f, -Z - .012f), new Vector2(-X - .012f, Z + .012f), new Vector2(0, Z + .03f), new Vector2(X + .012f, Z + .012f) };
        public readonly Vector2[] p = new Vector2[16], v = new Vector2[16]; public readonly bool[] cepte = new bool[16]; public int sira, kazanan = -1; public int[] grup = { -1, -1 }; private int ilkTemas; private readonly List<int> dusen = new List<int>(); private readonly System.Random z = new System.Random();
        public NHBilardo()
        {
            p[0] = new Vector2(-X * .5f, 0); int[] d = { 1, 9, 2, 10, 8, 3, 11, 4, 12, 5, 13, 6, 14, 7, 15 }; int k = 0; for (int s = 0; s < 5; s++) for (int i = 0; i <= s; i++) p[d[k++]] = new Vector2(X * .5f + s * R * 1.745f, (i - s * .5f) * R * 2.02f);
        }
        private static int Grup(int i) => i == 0 || i == 8 ? -1 : i < 8 ? 0 : 1;
        public int Puan(int kim) { if (grup[kim] < 0) return 0; int n = 0; for (int i = 1; i < 16; i++) if (cepte[i] && Grup(i) == grup[kim]) n++; return n; }
        public bool Hareketli { get { for (int i = 0; i < 16; i++) if (!cepte[i] && v[i] != Vector2.zero) return true; return false; } }
        public void Vur(Vector2 y, float g) { v[0] = y.normalized * Mathf.Lerp(.35f, 7, g * g * .75f + g * .25f); ilkTemas = -1; dusen.Clear(); }
        public int Ilerle(float dt)
        {
            int ses = 0, adim = Mathf.CeilToInt(dt / .0014f); float h = dt / adim; for (int a = 0; a < adim; a++)
            {
                for (int i = 0; i < 16; i++)
                {
                    if (cepte[i]) continue; float hiz = v[i].magnitude; if (hiz > 0) { float n = hiz - (.14f + hiz * .2f) * h; v[i] = n < .004f ? Vector2.zero : v[i] * (n / hiz); p[i] += v[i] * h; }
                    bool agiz = false; foreach (Vector2 c in Cep) { float u = (p[i] - c).magnitude; if (u < .056f) { cepte[i] = true; v[i] = Vector2.zero; dusen.Add(i); ses += 2; break; } if (u < .092f) agiz = true; } if (cepte[i] || agiz && Mathf.Abs(p[i].x) < X + .03f && Mathf.Abs(p[i].y) < Z + .05f) continue;
                    if (Mathf.Abs(p[i].x) > X - R) { p[i].x = Mathf.Sign(p[i].x) * (X - R); v[i].x *= -.78f; v[i].y *= .95f; } if (Mathf.Abs(p[i].y) > Z - R) { p[i].y = Mathf.Sign(p[i].y) * (Z - R); v[i].y *= -.78f; v[i].x *= .95f; }
                }
                for (int i = 0; i < 16; i++) { if (cepte[i]) continue; for (int k = i + 1; k < 16; k++) { if (cepte[k]) continue; Vector2 d = p[k] - p[i]; float u2 = d.sqrMagnitude; if (u2 >= 4 * R * R || u2 < 1e-10f) continue; float u = Mathf.Sqrt(u2); d /= u; float ust = 2 * R - u; p[i] -= d * ust * .5f; p[k] += d * ust * .5f; float vn = Vector2.Dot(v[i] - v[k], d); if (vn <= 0) continue; if (i == 0 && ilkTemas < 0) ilkTemas = k; Vector2 j = d * vn * .975f; v[i] -= j; v[k] += j; if (vn > .15f) ses++; } }
            }
            return ses;
        }
        /// <summary>Beyazın gidiş yolunda ilk temasa kadar uzaklık.</summary>
        public float Isin(Vector2 o, Vector2 d, out int kim)
        {
            kim = 0; float en = 9; for (int i = 1; i < 16; i++) { if (cepte[i]) continue; Vector2 w = p[i] - o; float b = Vector2.Dot(w, d); if (b <= 0) continue; float q = w.sqrMagnitude - b * b; if (q >= 4 * R * R) continue; float s = b - Mathf.Sqrt(4 * R * R - q); if (s < en) { en = s; kim = i; } } float tx = d.x > 1e-4f ? (X - R - o.x) / d.x : d.x < -1e-4f ? (-X + R - o.x) / d.x : 9, ty = d.y > 1e-4f ? (Z - R - o.y) / d.y : d.y < -1e-4f ? (-Z + R - o.y) / d.y : 9; if (Mathf.Min(tx, ty) < en) { en = Mathf.Min(tx, ty); kim = 0; } return Mathf.Max(0, en);
        }
        private bool Sira(int kim, int i) => i != 0 && !cepte[i] && (grup[kim] < 0 ? i != 8 : Puan(kim) == 7 ? i == 8 : Grup(i) == grup[kim]);
        private bool Bos(Vector2 a, Vector2 b, int x, int y) { Vector2 d = b - a; float l = d.magnitude; d /= l; for (int i = 1; i < 16; i++) { if (cepte[i] || i == x || i == y) continue; Vector2 w = p[i] - a; float s = Vector2.Dot(w, d); if (s < 0 || s > l) continue; if ((w - d * s).magnitude < 2 * R) return false; } return true; }
        public void EnIyi(int kim, out Vector2 yon, out float guc)
        {
            float en = -1; yon = Vector2.right; guc = .5f; int yedek = 0; for (int i = 1; i < 16; i++) { if (!Sira(kim, i)) continue; yedek = i; foreach (Vector2 c in Cep) { Vector2 d = (c - p[i]).normalized, g = p[i] - d * 2 * R, w = g - p[0]; float kes = Vector2.Dot(w.normalized, d); if (kes < .22f || !Bos(p[0], g, i, i) || !Bos(p[i], c, i, i)) continue; float yol = w.magnitude + (c - p[i]).magnitude, q = kes * 1.6f - yol * .35f + 1; if (q > en) { en = q; yon = w.normalized; guc = Mathf.Clamp(.26f + yol * .16f + (1 - kes) * .22f, .3f, .85f); } } }
            if (en < 0 && yedek > 0) { yon = (p[yedek] - p[0]).normalized; guc = .45f; } float sap = ((float)z.NextDouble() - .5f) * 2.6f * Mathf.Deg2Rad; yon = new Vector2(yon.x * Mathf.Cos(sap) - yon.y * Mathf.Sin(sap), yon.x * Mathf.Sin(sap) + yon.y * Mathf.Cos(sap));
        }
        public string Degerlendir()
        {
            int ben = sira; bool beyaz = dusen.Contains(0), sekiz = dusen.Contains(8); int hakli = 0; bool sekizHak = grup[ben] >= 0 && Puan(ben) == 7; if (sekiz) { kazanan = sekizHak && !beyaz ? ben : 1 - ben; return sekizHak && !beyaz ? "Siyah cepte, oyun bitti" : "Siyah erken düştü, oyun bitti"; }
            foreach (int i in dusen) if (i != 0) { if (grup[ben] < 0) { grup[ben] = Grup(i); grup[1 - ben] = 1 - Grup(i); } if (Grup(i) == grup[ben]) hakli++; } bool faul = beyaz || ilkTemas < 0 || grup[ben] >= 0 && ilkTemas > 0 && dusen.Count == 0 && Grup(ilkTemas) != grup[ben] && !(ilkTemas == 8 && Puan(ben) == 7); if (beyaz) { cepte[0] = false; Vector2 q = new Vector2(-X * .5f, 0); for (int n = 0; n < 40; n++) { bool dolu = false; for (int i = 1; i < 16; i++) if (!cepte[i] && (p[i] - q).sqrMagnitude < 4.2f * R * R) dolu = true; if (!dolu) break; q.y += R * 2.1f; if (q.y > Z - R) { q.y = -Z + R * 2; q.x -= R * 2.1f; } } p[0] = q; v[0] = Vector2.zero; }
            string gr = grup[0] < 0 ? "" : grup[0] == 0 ? "  Seninkiler düz" : "  Seninkiler çizgili"; if (hakli > 0 && !faul) return (ben == 0 ? "Devam, sıra hâlâ sende" : "Sokan devam eder") + gr; sira = 1 - ben; return (faul ? beyaz ? "Beyaz düştü" : "Faul" : "Olmadı") + (sira == 0 ? ", sıra sende" : ", sıra rakipte") + gr;
        }
    }

    /// <summary>Langırt: sekiz çubuk, tek top. Pembe takım (0) sağa hücum eder.</summary>
    public class NHLangirt
    {
        public const float X = .6f, Z = .34f, R = .0175f, Kale = .125f; public readonly int[] takim = { 0, 0, 1, 0, 1, 0, 1, 1 }; public readonly float[] cx = { -.525f, -.375f, -.225f, -.075f, .075f, .225f, .375f, .525f }, kay = new float[8], aci = new float[8], vur = new float[8], sinir = { .13f, .19f, .13f, .09f, .09f, .13f, .19f, .13f }; public readonly float[][] adam = { new[] { -.2f, 0, .2f }, new[] { -.12f, .12f }, new[] { -.2f, 0, .2f }, new[] { -.24f, -.12f, 0, .12f, .24f }, new[] { -.24f, -.12f, 0, .12f, .24f }, new[] { -.2f, 0, .2f }, new[] { -.12f, .12f }, new[] { -.2f, 0, .2f } };
        public Vector2 p, v; public float ses; private float durgun, dogT; private readonly System.Random z = new System.Random(); private float Rn(float a, float b) => a + (float)z.NextDouble() * (b - a);
        public NHLangirt() => Dogur(1); private void Dogur(int y) { p = new Vector2(0, Rn(-.15f, .15f)); v = new Vector2(y * Rn(.12f, .3f), Rn(-.25f, .25f)); dogT = .5f; durgun = 0; }
        private float Yakin(int i, float hedef) { float en = 9, k = 0; foreach (float a in adam[i]) { float q = Mathf.Clamp(hedef - a, -sinir[i], sinir[i]); float u = Mathf.Abs(a + q - hedef) + Mathf.Abs(q - kay[i]) * .15f; if (u < en) { en = u; k = q; } } return k; }
        public float Ister(int t) { int en = 0; float u = 9; for (int i = 0; i < 8; i++) if (takim[i] == t) { float d = p.x - cx[i]; if (t == 0 ? d < -.03f : d > .03f) d = Mathf.Abs(d) * 2.2f; else d = Mathf.Abs(d); if (d < u) { u = d; en = i; } } return Yakin(en, p.y) / sinir[en]; }
        public bool Firsat(int t) { for (int i = 0; i < 8; i++) if (takim[i] == t && Menzilde(i, out _)) return true; return false; }
        private bool Menzilde(int i, out float dz) { dz = 0; float y = takim[i] == 0 ? 1 : -1, d = (p.x - cx[i]) * y; if (d < -.034f || d > .07f) return false; foreach (float a in adam[i]) { dz = p.y - (a + kay[i]); if (Mathf.Abs(dz) < .034f) return true; } return false; }
        public int Ilerle(float dt, float el, bool vurus)
        {
            for (int i = 0; i < 8; i++) { float h; if (takim[i] == 0) { h = el * sinir[i]; kay[i] = Mathf.MoveTowards(kay[i], h, 2.6f * dt); if (vurus && vur[i] <= 0) vur[i] = .26f; } else { float ileri = Mathf.Abs(p.x - cx[i]) < .35f ? 1 : .4f; h = Yakin(i, p.y + v.y * .05f); kay[i] = Mathf.MoveTowards(kay[i], h, .7f * ileri * dt); if (vur[i] <= 0 && Menzilde(i, out _) && Rn(0, 1) < dt * 7) vur[i] = .26f; } if (vur[i] > 0) { vur[i] -= dt; float q = 1 - Mathf.Max(0, vur[i]) / .26f; aci[i] = q < .25f ? -55 * q / .25f : q < .55f ? Mathf.Lerp(-55, 75, (q - .25f) / .3f) : Mathf.Lerp(75, 0, (q - .55f) / .45f); if (q > .25f && q < .6f && Menzilde(i, out float dz)) { float y = takim[i] == 0 ? 1 : -1; v = new Vector2(y * Rn(2.4f, 3.5f), dz * 32 + Rn(-.35f, .35f)); ses = 1; vur[i] = Mathf.Min(vur[i], .1f); } } else aci[i] = Mathf.MoveTowards(aci[i], 0, 400 * dt); }
            if (dogT > 0) { dogT -= dt; return 0; } int adim = Mathf.CeilToInt(dt / .002f); float hh = dt / adim; for (int s = 0; s < adim; s++)
            {
                v *= 1 - .3f * hh; if (Mathf.Abs(p.x) > .5f && Mathf.Abs(p.x) < X) v.x -= Mathf.Sign(p.x) * .9f * hh; if (Mathf.Abs(p.y) > Z - .05f) v.y -= Mathf.Sign(p.y) * .7f * hh; p += v * hh; if (Mathf.Abs(p.y) > Z - R) { p.y = Mathf.Sign(p.y) * (Z - R); v.y *= -.72f; ses = Mathf.Max(ses, .4f); } if (Mathf.Abs(p.x) > X - R) { if (Mathf.Abs(p.y) < Kale - R * .5f) { if (Mathf.Abs(p.x) > X + .04f) { int g = p.x > 0 ? 1 : -1; Dogur(-g); return g; } } else { p.x = Mathf.Sign(p.x) * (X - R); v.x *= -.7f; ses = Mathf.Max(ses, .4f); } }
                for (int i = 0; i < 8; i++) { if (Mathf.Abs(aci[i]) > 45 || Mathf.Abs(p.x - cx[i]) > .04f) continue; foreach (float a in adam[i]) { Vector2 d = p - new Vector2(cx[i], a + kay[i]); float u = d.magnitude, m = R + .013f; if (u >= m || u < 1e-5f) continue; d /= u; p += d * (m - u); float vn = Vector2.Dot(v, d); if (vn < 0) { v -= d * vn * 1.42f; ses = Mathf.Max(ses, .3f); } } }
            }
            durgun = v.magnitude < .07f ? durgun + dt : 0; if (durgun > .6f) { bool ulas = false; for (int i = 0; i < 8; i++) if (Menzilde(i, out _)) ulas = true; if (!ulas || durgun > 2.5f) { v = new Vector2(Rn(.25f, .5f) * (z.NextDouble() < .5 ? -1 : 1), Rn(-.4f, .4f)); durgun = 0; } } return 0;
        }
    }

    /// <summary>Hava hokeyi: disk, iki raket. Oyuncu solda (x eksi).</summary>
    public class NHHokey
    {
        public const float X = 1.05f, Z = .52f, PR = .04f, MR = .05f, Kale = .17f; public Vector2 p, v, m0 = new Vector2(-.75f, 0), m1 = new Vector2(.75f, 0); public float ses; private Vector2 v1; private float sus; private readonly System.Random z = new System.Random(); private float niyet;
        public Vector2 Ister(int t) { float y = t == 0 ? -1 : 1; Vector2 m = t == 0 ? m0 : m1; if (p.x * y > .02f && Mathf.Abs(v.x) < 1.6f) return p + new Vector2(y * (m.x * y > p.x * y ? -.02f : .16f), (m.x * y > p.x * y ? 0 : Mathf.Sign(m.y - p.y) * .1f)); return new Vector2(y * .82f, Mathf.Clamp(p.y * .55f, -.2f, .2f)); }
        private bool Raket(Vector2 m, Vector2 mv) { Vector2 d = p - m; float u = d.magnitude, l = PR + MR; if (u >= l || u < 1e-5f) return false; d /= u; p = m + d * l; float vn = Vector2.Dot(v - mv, d); if (vn < 0) { v -= d * vn * 1.85f; ses = Mathf.Max(ses, Mathf.Clamp01(-vn * .4f)); } return true; }
        private static Vector2 Sinirla(Vector2 m, float y) => new Vector2(y * Mathf.Clamp(m.x * y, MR + .01f, X - MR), Mathf.Clamp(m.y, -Z + MR, Z - MR));
        public int Ilerle(float dt, Vector2 mv)
        {
            Vector2 a = Vector2.ClampMagnitude(mv, 6 * dt), h = Ister(1) + new Vector2(0, niyet); if (z.NextDouble() < dt * 2) niyet = ((float)z.NextDouble() - .5f) * .09f; v1 = Vector2.MoveTowards(v1, Vector2.ClampMagnitude((h - m1) * 9, 1.75f), 14 * dt); int adim = Mathf.CeilToInt(dt / .002f); float hh = dt / adim; for (int s = 0; s < adim; s++)
            {
                Vector2 e0 = m0, e1 = m1; m0 = Sinirla(m0 + a / adim, -1); m1 = Sinirla(m1 + v1 * hh, 1); v *= 1 - .12f * hh; v = Vector2.ClampMagnitude(v, 4.2f); p += v * hh; Raket(m0, (m0 - e0) / hh); Raket(m1, (m1 - e1) / hh);
                if (Mathf.Abs(p.y) > Z - PR) { p.y = Mathf.Sign(p.y) * (Z - PR); v.y *= -.92f; ses = Mathf.Max(ses, .3f); } if (Mathf.Abs(p.x) > X - PR) { if (Mathf.Abs(p.y) < Kale - PR * .4f) { if (Mathf.Abs(p.x) > X + .05f) { int g = p.x > 0 ? 1 : -1; p = new Vector2(g * .25f, 0); v = Vector2.zero; m0 = new Vector2(-.75f, 0); m1 = new Vector2(.75f, 0); v1 = Vector2.zero; return g; } } else { p.x = Mathf.Sign(p.x) * (X - PR); v.x *= -.92f; ses = Mathf.Max(ses, .3f); } }
            }
            sus = v.magnitude < .05f ? sus + dt : 0; if (sus > 5) { p = new Vector2(((float)z.NextDouble() - .5f) * .1f, 0); sus = 0; } return 0;
        }
    }
}
