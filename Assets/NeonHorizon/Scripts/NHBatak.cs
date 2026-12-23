using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace NeonHorizon
{
    /// <summary>Koz ihaleli dört kişilik batak kuralları. Kâğıt: renk*13 + değer (0 = 2, 12 = As). Renk 0 maça 1 kupa 2 sinek 3 karo.</summary>
    public class NHBatakEl
    {
        public readonly List<int>[] el = { new List<int>(), new List<int>(), new List<int>(), new List<int>() }; public readonly int[] soz = { -1, -1, -1, -1 }, aldi = new int[4]; public readonly List<(int o, int k)> orta = new List<(int, int)>(); public int ihale, sahip = -1, koz = -1, sira, bas; public bool kozAcik; public int asama;   // 0 ihale 1 koz 2 oyun 3 bitti
        public NHBatakEl(int b) { bas = sira = b; List<int> d = Enumerable.Range(0, 52).ToList(); for (int i = 51; i > 0; i--) { int j = Random.Range(0, i + 1); (d[i], d[j]) = (d[j], d[i]); } for (int i = 0; i < 52; i++) el[i % 4].Add(d[i]); foreach (List<int> l in el) l.Sort((x, y) => Sirala(x) - Sirala(y)); }
        private static int Sirala(int k) => k / 13 * 13 + 12 - k % 13;
        /// <summary>0 pas; yoksa öncekinden yüksek olmalı (5-13). Herkes pas derse ilk konuşan 5'e kalır.</summary>
        public bool Soyle(int o, int n) { if (asama != 0 || sira != o || n != 0 && (n < 5 || n > 13 || n <= ihale)) return false; soz[o] = n; if (n > 0) { ihale = n; sahip = o; } sira = (o + 1) % 4; if (sira == bas || ihale == 13) { if (sahip < 0) { sahip = bas; ihale = 5; } sira = sahip; asama = 1; } return true; }
        public bool KozSec(int o, int r) { if (asama != 1 || o != sahip) return false; koz = r; asama = 2; return true; }
        private bool Yener(int a, int b) => a / 13 == b / 13 ? a % 13 > b % 13 : a / 13 == koz; public int EnIyi { get { int e = 0; for (int i = 1; i < orta.Count; i++) if (Yener(orta[i].k, orta[e].k)) e = i; return e; } }
        /// <summary>Oynanabilen kâğıtlar: renge uy, uyabiliyorsan büyüt; renk yoksa koz çak. Koz çıkmadan kozla başlanmaz.</summary>
        public List<int> Olur(int o)
        {
            List<int> h = el[o]; if (asama != 2 || sira != o || orta.Count == 4) return new List<int>(); if (orta.Count == 0) { List<int> q = kozAcik ? h : h.Where(k => k / 13 != koz).ToList(); return q.Count > 0 ? new List<int>(q) : new List<int>(h); }
            int r = orta[0].k / 13, e = orta[EnIyi].k; List<int> u = h.Where(k => k / 13 == r).ToList(); if (u.Count == 0) { u = h.Where(k => k / 13 == koz).ToList(); if (u.Count == 0) return new List<int>(h); } List<int> b = u.Where(k => Yener(k, e)).ToList(); return b.Count > 0 ? b : u;
        }
        public bool Oyna(int o, int k) { if (!Olur(o).Contains(k)) return false; el[o].Remove(k); orta.Add((o, k)); if (k / 13 == koz) kozAcik = true; sira = (o + 1) % 4; return true; }
        /// <summary>Dört kâğıt tamamsa eli toplar, alanı döndürür.</summary>
        public int Topla() { if (orta.Count < 4) return -1; int o = orta[EnIyi].o; aldi[o]++; orta.Clear(); sira = o; if (el[0].Count == 0) asama = 3; return o; }
        public int Puan(int o) => o == sahip ? aldi[o] >= ihale ? aldi[o] : -ihale : aldi[o] > 0 ? aldi[o] : -ihale;

        // ---- Yapay oyuncu. huy: 0 hesaplı 1 riskli 2 sabırlı
        private float Tahmin(int o, out int r) { r = 0; float en = -1; for (int z = 0; z < 4; z++) { float t = 0; for (int s = 0; s < 4; s++) { List<int> l = el[o].Where(k => k / 13 == s).Select(k => k % 13).ToList(); int n = l.Count; if (l.Contains(12)) t += .95f; if (l.Contains(11) && n > 1) t += .75f; if (l.Contains(10) && n > 2) t += s == z ? .7f : .35f; if (s == z) t += Mathf.Max(0, n - 3) * .9f; else if (n < 2) t += (2 - n) * .45f; } if (t > en) { en = t; r = z; } } return en; }
        public int Teklif(int o, int huy) { float t = Tahmin(o, out _) + 1.2f + (huy == 1 ? .9f : huy == 2 ? -.5f : 0); int n = Mathf.Min(13, Mathf.FloorToInt(t)); return n > ihale && n >= 5 ? Mathf.Max(5, ihale + 1) : 0; }
        public int KozTeklif(int o) { Tahmin(o, out int r); return r; }
        public int Sec(int o, int huy)
        {
            List<int> l = Olur(o); if (orta.Count == 0) { List<int> a = l.Where(k => k % 13 == 12 && k / 13 != koz).ToList(); if (a.Count > 0) return a[0]; if (o == sahip && kozAcik) { List<int> z = l.Where(k => k / 13 == koz).ToList(); if (z.Count > 2) return z.OrderByDescending(k => k % 13).First(); } return l.OrderBy(k => (k / 13 == koz ? 20 : 0) + k % 13 + (huy == 1 ? Random.Range(0, 5) : 0)).First(); }
            if (orta.Count < 3 && l[0] / 13 == orta[0].k / 13 && Yener(l.OrderByDescending(k => k % 13).First(), orta[EnIyi].k)) { int b = l.OrderByDescending(k => k % 13).First(); if (b % 13 >= 11) return b; } return l.OrderBy(k => (k / 13 == koz ? 20 : 0) + k % 13).First();
        }
        public string Adim(int huy) { int o = sira; if (asama == 0) { int n = Teklif(o, huy); Soyle(o, n); return n > 0 ? "ihale" : ""; } if (asama == 1) { KozSec(o, KozTeklif(o)); return "koz"; } if (asama == 2 && orta.Count < 4) Oyna(o, Sec(o, huy)); return ""; }
        public static string Dene(int n) { int boz = 0, batti = 0, top = 0; for (int i = 0; i < n; i++) { NHBatakEl e = new NHBatakEl(i % 4); int g = 0; while (e.asama < 3 && g++ < 200) { if (e.orta.Count == 4) e.Topla(); else e.Adim(e.sira % 3); } if (e.asama != 3 || e.aldi.Sum() != 13) boz++; if (e.Puan(e.sahip) < 0) batti++; top += e.ihale; } return n + " el, ihale ort " + (top / (float)n).ToString("0.0") + " batan " + batti + " bozuk " + boz; }
    }

    /// <summary>Kıraathanede batak: Ceyhun, Lara, Kerem, Defne. Üç el, en yüksek puan kazanır.</summary>
    public class NHBatak : MonoBehaviour
    {
        private static NHBatak me; public static bool Acik => me != null; private static string[] Ad => NHOkey.Ad; private static readonly int[] Huy = { 0, 0, 1, 2 }; private static readonly string[] Isaret = { "♠", "♥", "♣", "♦" }, RenkAd = { "Maça", "Kupa", "Sinek", "Karo" }, Deger = { "2", "3", "4", "5", "6", "7", "8", "9", "10", "V", "K", "P", "A" };
        private NHHud hud; private NHBatakEl e; private readonly int[] puan = new int[4]; private int elNo; private float bekle; private long bahis; private bool son; private string soz = "", bilgi = ""; private Color sozR = Color.white;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] private static void Sifirla() => me = null;
        public static void Ac(NHHud h, long b) { if (me != null || !NHSave.Pay(b)) return; me = new GameObject("Batak").AddComponent<NHBatak>(); me.hud = h; me.bahis = b; me.Yeni(); }
        public static void Kapat() { if (me == null) return; if (!me.son) NHHud.Toast("Masadan kalktın, bahis yandı"); Destroy(me.gameObject); me = null; } private void OnDestroy() { if (me == this) me = null; }
        private void Soyle(int o, string d) { if (o <= 0) return; string s = NHMetin.Sec("batak", Ad[o] + "-" + d); if (s == null) return; soz = Ad[o] + ": \"" + s + "\""; sozR = o == 1 ? new Color(1, .55f, .85f) : o == 2 ? new Color(.55f, .9f, 1) : new Color(.7f, 1, .6f); }
        private void Yeni() { e = new NHBatakEl(elNo % 4); elNo++; bekle = 1; bilgi = ""; }
        private void Update()
        {
            if (e.asama == 3) { if (bilgi == "") ElBitti(); return; } if ((bekle -= Time.unscaledDeltaTime) > 0) return; if (e.orta.Count == 4) { int k = e.Topla(); if (Random.value < .16f) Soyle(k, "el alınca"); NHAudio.Play(NHAudio.Sfx.Click, .8f, .8f); bekle = .5f; return; }
            if (e.sira == 0) return; int o = e.sira; string r = e.Adim(Huy[o]); if (r == "koz") Soyle(o, "koz"); NHAudio.Play(NHAudio.Sfx.Click, .8f, 1 + o * .08f); bekle = e.orta.Count == 4 ? 1.3f : Random.Range(.55f, 1f);
        }
        private void ElBitti()
        {
            for (int i = 0; i < 4; i++) puan[i] += e.Puan(i); son = elNo >= 3; bool batti = e.aldi[e.sahip] < e.ihale; int kaz = System.Array.IndexOf(puan, puan.Max()); bilgi = Ad[e.sahip] + " " + e.ihale + " dedi, " + e.aldi[e.sahip] + " aldı" + (batti ? ": battı" : ""); if (son) { Soyle(kaz, "kazanınca"); bilgi += ".  Oyunu " + Ad[kaz] + " kazandı"; if (kaz == 0) { NHSave.Earn(bahis * 4); bilgi += ": " + NHSave.TL(bahis * 4); NHGelisim.Kazan(NHDal.Muhabbet, 12); } NHSave.Bond(true, 1); NHSave.Bond(false, 1); } else if (batti) Soyle(e.sahip, "batınca");
        }
        private void Kart(Rect r, int k, bool acik = true, bool sec = false)
        {
            hud.Box(new Rect(r.x + 2, r.y + 3, r.width, r.height), new Color(0, 0, 0, .45f)); hud.Box(r, sec ? new Color(1, .97f, .7f) : new Color(.97f, .96f, .93f)); Color c = k / 13 % 2 == 1 ? new Color(.85f, .05f, .12f) : new Color(.06f, .06f, .1f); int f = (int)(r.height * .23f); hud.Text(new Rect(r.x + 5, r.y + 2, r.width, f * 1.4f), Deger[k % 13], new GUIStyle(hud.Center) { fontSize = f, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleLeft }, c); hud.Text(new Rect(r.x + 5, r.y + f * 1.15f, r.width, f * 1.4f), Isaret[k / 13], new GUIStyle(hud.Center) { fontSize = f, alignment = TextAnchor.MiddleLeft }, c); hud.Text(new Rect(r.x, r.y + r.height * .38f, r.width, r.height * .55f), Isaret[k / 13], new GUIStyle(hud.Center) { fontSize = (int)(r.height * .42f), alignment = TextAnchor.MiddleCenter }, c); if (!acik) hud.Box(r, new Color(0, 0, .05f, .5f));
        }
        private bool Dugme(Rect r, string s) { bool u = r.Contains(Event.current.mousePosition); hud.Box(r, u ? new Color(.95f, .15f, .6f, .95f) : new Color(.12f, .08f, .2f, .95f)); hud.Box(new Rect(r.x, r.y, 3, r.height), NHHud.Cy); hud.Text(new Rect(r.x + 4, r.y, r.width - 8, r.height), s, new GUIStyle(hud.Center) { alignment = TextAnchor.MiddleCenter, fontSize = 22 }, Color.white); if (u && Event.current.type == EventType.MouseDown) { Event.current.Use(); NHAudio.Play(NHAudio.Sfx.Click); return true; } return false; }
        private void OnGUI()
        {
            if (hud == null) return; hud.Styles(); GUI.depth = -6; float s = Screen.height / 1080f; Matrix4x4 m0 = GUI.matrix; GUI.matrix = Matrix4x4.Scale(new Vector3(s, s, 1)); float X = Screen.width / s * .5f; bool ben = e.sira == 0 && e.asama < 3 && e.orta.Count < 4;
            Rect ma = new Rect(X - 560, 150, 1120, 540); hud.Box(new Rect(ma.x - 10, ma.y - 10, ma.width + 20, ma.height + 20), new Color(.2f, .1f, .05f, .96f)); hud.Box(ma, new Color(.03f, .2f, .16f, .96f)); hud.Text(new Rect(ma.x, 60, 1100, 40), soz, hud.Mid, sozR);
            hud.Text(new Rect(ma.x, 104, 1100, 34), "BATAK   El " + elNo + "/3    " + (e.asama == 3 ? bilgi : ben ? e.asama == 0 ? "Kaç el alırsın?" : e.asama == 1 ? "Kozu seç" : "Kâğıt at" : e.orta.Count == 4 ? Ad[e.orta[e.EnIyi].o] + " aldı" : Ad[e.sira] + (e.asama == 0 ? " düşünüyor" : " oynuyor")), hud.Mid, ben ? NHHud.Ye : Color.white); if (e.koz >= 0) hud.Text(new Rect(ma.x + 20, ma.y + 14, 300, 34), "Koz: " + RenkAd[e.koz] + "   İhale: " + Ad[e.sahip] + " " + e.ihale, hud.Small, NHHud.Ye);
            Vector2 o0 = ma.center; Vector2[] yer = { new Vector2(0, 195), new Vector2(430, 0), new Vector2(0, -200), new Vector2(-430, 0) }, at = { new Vector2(0, 74), new Vector2(120, 0), new Vector2(0, -74), new Vector2(-120, 0) };
            for (int i = 0; i < 4; i++) { Rect k = new Rect(o0.x + yer[i].x - 105, o0.y + yer[i].y - 38, 210, 76); hud.Box(k, e.sira == i && e.asama < 3 ? new Color(.95f, .15f, .6f, .35f) : new Color(0, 0, 0, .4f)); hud.Text(new Rect(k.x + 10, k.y + 6, 190, 30), Ad[i] + (e.asama == 0 && e.soz[i] >= 0 ? e.soz[i] == 0 ? ": pas" : ": " + e.soz[i] : ""), hud.Small, Color.white); hud.Text(new Rect(k.x + 10, k.y + 38, 190, 30), "Aldığı " + e.aldi[i] + "   Puan " + puan[i], hud.Small, NHHud.Ye); }
            foreach ((int o, int k) q in e.orta) Kart(new Rect(o0.x + at[q.o].x - 41, o0.y + at[q.o].y - 58, 82, 116), q.k, true, e.orta.Count == 4 && e.orta[e.EnIyi].k == q.k);
            if (ben && e.asama == 0) { if (Dugme(new Rect(X - 450, 712, 120, 50), "Pas")) e.Soyle(0, 0); for (int n = 5; n <= 13 && e.asama == 0 && e.sira == 0; n++) if (n > e.ihale && Dugme(new Rect(X - 320 + (n - 5) * 86, 712, 78, 50), n.ToString())) { e.Soyle(0, n); bekle = .6f; } }
            else if (ben && e.asama == 1) { for (int r = 0; r < 4; r++) if (Dugme(new Rect(X - 340 + r * 172, 712, 160, 50), Isaret[r] + " " + RenkAd[r])) e.KozSec(0, r); } else if (e.asama == 3 && Dugme(new Rect(X - 150, 712, 300, 50), son ? "Masadan kalk" : "Sonraki el")) { if (son) NHKiraat.Kalk(); else Yeni(); }
            List<int> el = e.el[0], ol = e.Olur(0); float w = 84, x0 = X - (el.Count * w + 34) * .5f; int tik = -1; for (int i = 0; i < el.Count; i++) { bool ok = !ben || e.asama < 2 || ol.Contains(el[i]); Rect q = new Rect(x0 + i * w, 800, 112, 158); bool u = ok && ben && e.asama == 2 && new Rect(q.x, q.y, i == el.Count - 1 ? 112 : w, 158).Contains(Event.current.mousePosition); if (u) q.y -= 18; Kart(q, el[i], ok, u); if (u && Event.current.type == EventType.MouseDown) { tik = el[i]; Event.current.Use(); } } if (tik >= 0) { e.Oyna(0, tik); NHAudio.Play(NHAudio.Sfx.Click); bekle = e.orta.Count == 4 ? 1.3f : .5f; }
            hud.Text(new Rect(X - 560, 985, 1120, 28), "Renge uy, büyütebiliyorsan büyüt; renk yoksa koz çak. Hiç el almayan ihale kadar eksi yazar. Esc: kalk", hud.Small, new Color(.75f, .8f, .95f)); GUI.matrix = m0;
        }
        public static string TestAdim() { if (me == null) return "kapalı"; NHBatakEl e = me.e; if (e.asama == 3) { if (me.bilgi == "") me.ElBitti(); if (me.son) return me.bilgi + " | " + string.Join(" ", me.puan); me.Yeni(); return ""; } me.bekle = 99; if (e.orta.Count == 4) e.Topla(); else e.Adim(Huy[e.sira]); return ""; }
    }
}
