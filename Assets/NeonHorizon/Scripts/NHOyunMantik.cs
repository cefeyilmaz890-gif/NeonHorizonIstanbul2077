using System.Collections.Generic;
using UnityEngine;

namespace NeonHorizon
{
    /// <summary>Kuş bakışı arena: 5v5 maç ya da tek başına dalga dalga gelen dronlar. Çizimden bağımsız; Unity açılmadan da denenebilir.</summary>
    public class NHArena
    {
        public const int G = 40, Y = 20, Bitis = 40; public const float Boy = .5f, Govde = .42f;   // gövde, yol karesinden ince: köşeye takılmaz
        public class Er { public Vector2 p, bak = Vector2.right, git; public float can = 100, bekle, dogus, plan, yan = 1; public int takim, vur; public bool dron; public bool Sag => can > 0; }
        public class Mermi { public Vector2 p, v; public int takim; public float omur; public Er kim; }
        public readonly List<Er> er = new List<Er>(); public readonly List<Mermi> mermi = new List<Mermi>(); public readonly int[] skor = new int[2]; public readonly bool gece; public float sure = 180; public int dalga; public bool bitti; public float ara; public bool vurdu, vuruldu;
        /// <summary>Duvarlar; harita iki takıma simetrik.</summary>
        public static readonly Rect[] Duvar = { new Rect(8, 3, 1.5f, 5), new Rect(8, 12, 1.5f, 5), new Rect(30.5f, 3, 1.5f, 5), new Rect(30.5f, 12, 1.5f, 5), new Rect(14, 9, 3, 2), new Rect(23, 9, 3, 2), new Rect(18.5f, 3, 3, 1.5f), new Rect(18.5f, 15.5f, 3, 1.5f) };
        private readonly System.Random z; private readonly int[] uzak = new int[G * Y]; private readonly Queue<int> kuyruk = new Queue<int>(); private static bool[] dolu;
        public Er Ben => er[0]; private float R(float a, float b) => a + (float)z.NextDouble() * (b - a);
        public NHArena(bool gece, int tohum)
        {
            this.gece = gece; z = new System.Random(tohum); if (dolu == null) { bool[] d = new bool[G * Y]; for (int i = 0; i < d.Length; i++) d[i] = Engel(new Vector2(i % G + .5f, i / G + .5f), Boy); dolu = d; }
            if (gece) { er.Add(new Er { p = new Vector2(20, 7) }); ara = 2; } else for (int i = 0; i < 10; i++) { Er e = new Er { takim = i / 5 }; er.Add(e); Dogur(e, i % 5); }
        }
        public static bool Engel(Vector2 p, float r) { if (p.x < r || p.y < r || p.x > G - r || p.y > Y - r) return true; foreach (Rect d in Duvar) if (p.x > d.xMin - r && p.x < d.xMax + r && p.y > d.yMin - r && p.y < d.yMax + r) return true; return false; }
        private void Dogur(Er e, int sira) { e.p = new Vector2(e.takim == 0 ? 2 : G - 2, 4 + sira * 3); e.can = 100; e.bak = e.takim == 0 ? Vector2.right : Vector2.left; e.bekle = .4f; e.plan = 0; }
        /// <summary>Arada duvar var mı; r gövde payı (yürürken .45, ateşte .05).</summary>
        public static bool Gorur(Vector2 a, Vector2 b, float r = .05f) { Vector2 d = b - a; int n = Mathf.Max(1, (int)(d.magnitude / .4f)); for (int i = 1; i < n; i++) if (Engel(a + d * ((float)i / n), r)) return false; return true; }
        private void Yuru(Er e, Vector2 d, float hiz, float dt) { d *= hiz * dt; if (!Engel(e.p + new Vector2(d.x, 0), Govde)) e.p.x += d.x; if (!Engel(e.p + new Vector2(0, d.y), Govde)) e.p.y += d.y; }
        /// <summary>Hedefe giden yolda bir sonraki kare (genişlik öncelikli arama).</summary>
        private Vector2 Yol(Vector2 a, Vector2 b)
        {
            int H(Vector2 q) => Mathf.Clamp((int)q.y, 0, Y - 1) * G + Mathf.Clamp((int)q.x, 0, G - 1); for (int i = 0; i < uzak.Length; i++) uzak[i] = -1; int s = H(b), me = H(a); kuyruk.Clear(); kuyruk.Enqueue(s); uzak[s] = 0;
            while (kuyruk.Count > 0 && uzak[me] < 0) { int c = kuyruk.Dequeue(), x = c % G, y = c / G; void K(int nx, int ny) { if (nx < 0 || ny < 0 || nx >= G || ny >= Y) return; int n = ny * G + nx; if (uzak[n] >= 0 || dolu[n] && n != me) return; uzak[n] = uzak[c] + 1; kuyruk.Enqueue(n); } K(x + 1, y); K(x - 1, y); K(x, y + 1); K(x, y - 1); }
            if (uzak[me] <= 0) return b; int en = me, ax = me % G, ay = me / G; foreach ((int x, int y) q in new[] { (1, 0), (-1, 0), (0, 1), (0, -1) }) { int nx = ax + q.x, ny = ay + q.y; if (nx < 0 || ny < 0 || nx >= G || ny >= Y) continue; int n = ny * G + nx; if (uzak[n] >= 0 && uzak[n] < uzak[en]) en = n; } return new Vector2(en % G + .5f, en / G + .5f);
        }
        private void At(Er e, float sapma) { if (e.bekle > 0) return; e.bekle = e == Ben ? .14f : R(.22f, .4f); float a = Mathf.Atan2(e.bak.y, e.bak.x) + R(-sapma, sapma); Vector2 d = new Vector2(Mathf.Cos(a), Mathf.Sin(a)); mermi.Add(new Mermi { p = e.p + d * .7f, v = d * 24, takim = e.takim, omur = 1.1f, kim = e }); }
        private void Vur(Er h, Er kim, float g)
        {
            if (!h.Sag) return; h.can -= g; if (h == Ben) vuruldu = true; if (h.can > 0) return; h.can = 0; h.dogus = 2.5f; if (kim != null) { kim.vur++; if (kim == Ben) vurdu = true; } if (!gece) skor[1 - h.takim]++; else if (h != Ben) skor[0]++;
        }
        public void Adim(Vector2 yuru, Vector2 nisan, bool ates, float dt)
        {
            if (bitti) return; vurdu = vuruldu = false; if (!gece && (sure -= dt) <= 0 || !gece && (skor[0] >= Bitis || skor[1] >= Bitis)) { sure = Mathf.Max(0, sure); bitti = true; return; }
            if (gece)
            {
                if (!Ben.Sag) { bitti = true; return; } er.RemoveAll(e => e != Ben && !e.Sag);
                if (er.Count == 1 && (ara -= dt) <= 0) { dalga++; ara = 3; Ben.can = Mathf.Min(100, Ben.can + 35); for (int i = 0; i < 3 + dalga; i++) { bool sol = z.Next(2) == 0; er.Add(new Er { takim = 1, dron = i % 3 != 2, can = i % 3 != 2 ? 45 : 70, p = new Vector2(sol ? 1 : G - 1, R(1, Y - 1)), bekle = 1 }); } }
            }
            for (int i = 0; i < er.Count; i++)
            {
                Er e = er[i]; e.bekle -= dt; if (!e.Sag) { if (!gece && (e.dogus -= dt) <= 0) Dogur(e, i % 5); continue; }
                if (e == Ben) { Vector2 d = nisan - e.p; if (d.sqrMagnitude > .01f) e.bak = d.normalized; Yuru(e, yuru, 6.2f, dt); if (ates) At(e, .035f); continue; }
                Er h = null; float en = 1e9f; foreach (Er q in er) if (q.Sag && q.takim != e.takim) { float u = (q.p - e.p).sqrMagnitude; if (u < en) { en = u; h = q; } } if (h == null) continue; float m = Mathf.Sqrt(en); bool gor = Gorur(e.p, h.p);
                if (e.dron) { if ((e.plan -= dt) <= 0) { e.plan = .2f; e.git = m < 9 && Gorur(e.p, h.p, .48f) ? h.p : Yol(e.p, h.p); } Vector2 d = e.git - e.p; e.bak = d.sqrMagnitude > .001f ? d.normalized : e.bak; Yuru(e, e.bak, 3f + Mathf.Min(2f, dalga * .16f), dt); if (m < 1.25f && e.bekle <= 0) { e.bekle = 1; Vur(h, e, 9); } continue; }
                if ((e.plan -= dt) <= 0) { e.plan = R(.25f, .5f); if (z.Next(4) == 0) e.yan = -e.yan; Vector2 d = (h.p - e.p) / Mathf.Max(.01f, m); e.git = gor && m < 13 ? e.p + new Vector2(-d.y, d.x) * e.yan * 2 + d * (m < 5 ? -1.5f : .5f) : Yol(e.p, h.p); }
                { Vector2 d = e.git - e.p; if (d.sqrMagnitude > .02f) Yuru(e, d.normalized, 4.6f, dt); e.bak = gor ? (h.p - e.p).normalized : d.sqrMagnitude > .02f ? d.normalized : e.bak; if (gor && m < 20) At(e, gece ? .16f : .115f); }
            }
            for (int i = mermi.Count - 1; i >= 0; i--)
            {
                Mermi k = mermi[i]; k.omur -= dt; bool yok = k.omur <= 0; int n = Mathf.Max(1, Mathf.CeilToInt(k.v.magnitude * dt / .4f)); for (int a = 0; a < n && !yok; a++) { k.p += k.v * (dt / n); if (Engel(k.p, .05f)) { yok = true; break; } foreach (Er e in er) if (e.Sag && e.takim != k.takim && (e.p - k.p).sqrMagnitude < .36f) { Vur(e, k.kim, k.kim == Ben ? 26 : gece ? 6 : e == Ben ? 18 : 20); yok = true; break; } }
                if (yok) mermi.RemoveAt(i);
            }
        }
    }

    /// <summary>Yarış koltuğu: üç şeritli gece otobanı, süre dolmadan bitişe var. Çizimden bağımsız.</summary>
    public class NHPist
    {
        public const float Hedef = 3600, Azami = 78; public class Araba { public float z, x, hiz; public int renk; }
        public float x, hiz, yol, sure = 65, sars, donus; public int kaza; public bool bitti; public bool Kazandi => yol >= Hedef; public readonly List<Araba> araba = new List<Araba>(); private readonly System.Random r; private float sonra = 90; public bool carpti;
        public NHPist(int tohum) { r = new System.Random(tohum); }
        public static float Viraj(float z) => Mathf.Sin(z * .0021f) * .75f + Mathf.Sin(z * .0053f + 1.3f) * .45f;
        public void Adim(float yon, float gaz, float dt)
        {
            if (bitti) return; carpti = false; sure -= dt; if (sure <= 0 || yol >= Hedef) { sure = Mathf.Max(0, sure); bitti = true; return; } sars = Mathf.Max(0, sars - dt);
            bool dis = Mathf.Abs(x) > 1.05f; float tavan = dis ? 28 : Azami; hiz += (gaz > 0 ? 20 * (1 - hiz / (Azami * 1.15f)) : gaz < 0 ? -46 : -9) * dt; if (hiz > tavan) hiz = Mathf.MoveTowards(hiz, tavan, 60 * dt); hiz = Mathf.Max(0, hiz); donus = Mathf.MoveTowards(donus, yon, dt * 6);
            float o = hiz / Azami; x = Mathf.Clamp(x + (donus * 1.55f * Mathf.Min(1, o * 2) - Viraj(yol) * o * o * .8f) * dt, -1.5f, 1.5f); yol += hiz * dt;
            while (sonra < yol + 420) { sonra += 34 + (float)r.NextDouble() * 38 - Mathf.Min(16, yol / 200); araba.Add(new Araba { z = sonra, x = (r.Next(3) - 1) * .66f, hiz = 20 + (float)r.NextDouble() * 14, renk = r.Next(5) }); }
            for (int i = araba.Count - 1; i >= 0; i--) { Araba a = araba[i]; a.z += a.hiz * dt; float d = a.z - yol; if (d < -12) { araba.RemoveAt(i); continue; } if (d > 0 && d < 4.6f && Mathf.Abs(a.x - x) < .42f && hiz > a.hiz) { hiz = a.hiz * .55f; a.z += 9; kaza++; sars = .5f; carpti = true; } }
        }
    }
}
