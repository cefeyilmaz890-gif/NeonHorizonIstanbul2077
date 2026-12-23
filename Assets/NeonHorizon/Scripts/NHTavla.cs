using System.Collections.Generic;
using UnityEngine;

namespace NeonHorizon
{
    /// <summary>Tavla kuralları. Her oyuncu tahtayı kendi gözünden tutar: 24'ten 1'e yürür, 25 kırık, 0 toplanan. Rakibin hanesi 25 - i.</summary>
    public class NHTavlaTahta
    {
        public int[][] a = { new int[26], new int[26] };
        public NHTavlaTahta() { foreach (int[] q in a) { q[24] = 2; q[13] = 5; q[8] = 3; q[6] = 5; } }
        private NHTavlaTahta(NHTavlaTahta t) { a = new[] { (int[])t.a[0].Clone(), (int[])t.a[1].Clone() }; }
        public NHTavlaTahta Kopya() => new NHTavlaTahta(this);
        private int EnGeri(int p) { for (int i = 25; i > 0; i--) if (a[p][i] > 0) return i; return 0; }
        public bool Olur(int p, int i, int z) { if (i < 1 || a[p][i] == 0 || a[p][25] > 0 && i != 25) return false; int h = i - z; if (h >= 1) return a[1 - p][25 - h] < 2; int g = EnGeri(p); return g <= 6 && (h == 0 || g == i); }
        /// <summary>Oynar; rakibi kırdıysa true.</summary>
        public bool Oyna(int p, int i, int z) { a[p][i]--; int h = Mathf.Max(0, i - z); a[p][h]++; if (h > 0 && a[1 - p][25 - h] == 1) { a[1 - p][25 - h] = 0; a[1 - p][25]++; return true; } return false; }
        public bool Bitti(int p) => a[p][0] == 15;
        /// <summary>Bu zarlarla en çok kaç pul oynanabilir?</summary>
        public int Uzun(int p, List<int> zar)
        {
            int en = 0; for (int k = 0; k < zar.Count; k++) { if (zar.IndexOf(zar[k]) != k) continue; for (int i = 25; i > 0; i--) { if (!Olur(p, i, zar[k])) continue; NHTavlaTahta t = Kopya(); t.Oyna(p, i, zar[k]); List<int> z = new List<int>(zar); z.RemoveAt(k); en = Mathf.Max(en, 1 + t.Uzun(p, z)); if (en == zar.Count) return en; } } return en;
        }
        /// <summary>Kurala uygun mu: hamle mümkün ve zarların en çoğunu oynamaya engel değil.</summary>
        public bool Kuralli(int p, int i, int z, List<int> zar) { if (!zar.Contains(z) || !Olur(p, i, z)) return false; NHTavlaTahta t = Kopya(); t.Oyna(p, i, z); List<int> q = new List<int>(zar); q.Remove(z); return 1 + t.Uzun(p, q) >= Uzun(p, zar); }
        private float Puan(int p)
        {
            float s = 0; int[] b = a[p], r = a[1 - p]; for (int i = 1; i <= 25; i++) { s -= b[i] * i; s += r[i] * i * .9f; } s += b[0] * 3; s += r[25] * 6; int enUzak = 0; for (int i = 25; i > 0; i--) if (r[i] > 0) { enUzak = i; break; }
            for (int i = 1; i <= 24; i++) { if (b[i] == 1) { int tehdit = 0; for (int d = 1; d <= 11; d++) { int j = 25 - i + d; if (j <= 25 && r[j] > 0) tehdit += d <= 6 ? 2 : 1; } s -= tehdit * (1.2f + (25 - i) * .12f); } else if (b[i] >= 2 && 25 - i <= enUzak) s += i <= 8 ? 5 : 2.5f; } return s;
        }
        /// <summary>Rakibin (ya da testin) en iyi hamle dizisi.</summary>
        public List<Vector2Int> EnIyi(int p, List<int> zar) { List<Vector2Int> iyi = new List<Vector2Int>(); float en = -1e9f; int uz = Uzun(p, zar); HashSet<string> gor = new HashSet<string>(); Ara(p, zar, uz, new List<Vector2Int>(), ref iyi, ref en, gor); return iyi; }
        private void Ara(int p, List<int> zar, int kalan, List<Vector2Int> yol, ref List<Vector2Int> iyi, ref float en, HashSet<string> gor)
        {
            if (kalan == 0) { float s = Puan(p); if (s > en) { en = s; iyi = new List<Vector2Int>(yol); } return; } if (!gor.Add(string.Join(",", a[p]) + "|" + string.Join(",", zar))) return;
            for (int k = 0; k < zar.Count; k++) { if (zar.IndexOf(zar[k]) != k) continue; for (int i = 25; i > 0; i--) { if (!Olur(p, i, zar[k])) continue; NHTavlaTahta t = Kopya(); t.Oyna(p, i, zar[k]); List<int> z = new List<int>(zar); z.RemoveAt(k); if (t.Uzun(p, z) < kalan - 1) continue; yol.Add(new Vector2Int(i, zar[k])); t.Ara(p, z, kalan - 1, yol, ref iyi, ref en, gor); yol.RemoveAt(yol.Count - 1); } }
        }
        public static List<int> ZarAt() { int x = Random.Range(1, 7), y = Random.Range(1, 7); return x == y ? new List<int> { x, x, x, x } : new List<int> { x, y }; }
        /// <summary>Kendi kendine oynar: biten el sayısı ve pul sayısı bozulan durum sayısı.</summary>
        public static string Dene(int el) { int biten = 0, bozuk = 0, mars = 0, hamle = 0; for (int e = 0; e < el; e++) { NHTavlaTahta t = new NHTavlaTahta(); int p = e % 2; for (int n = 0; n < 600; n++) { List<int> z = ZarAt(); foreach (Vector2Int m in t.EnIyi(p, z)) { if (!t.Olur(p, m.x, m.y)) bozuk++; t.Oyna(p, m.x, m.y); hamle++; } for (int q = 0; q < 2; q++) { int s = 0; foreach (int v in t.a[q]) { s += v; if (v < 0) bozuk++; } if (s != 15) bozuk++; } if (t.Bitti(p)) { biten++; if (t.a[1 - p][0] == 0) mars++; break; } p = 1 - p; } } return "biten " + biten + "/" + el + " bozuk " + bozuk + " mars " + mars + " hamle " + hamle; }
    }

    /// <summary>Kahvede bahisli tavla. Pula tıkla, gideceği haneye tıkla. Mars iki kat öder.</summary>
    public class NHTavla : MonoBehaviour
    {
        private static NHTavla me; public static bool Acik => me != null; private NHHud hud; private NHTavlaTahta t; private List<int> zar = new List<int>(); private int sira, secili = -1; private int[] atilan = new int[2]; private long bahis; private float bekle; private bool bitti; private string soz = "", bilgi = ""; private List<Vector2Int> plan; private Texture2D pul; private static readonly string[] Adlar = { "Emekli Hüsnü", "Balıkçı Recep", "Kahveci Nuri", "Tesisatçı Orhan" }; private string rakip;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] private static void Sifirla() => me = null;
        public static void Ac(NHHud h, long b) { if (me != null || !NHSave.Pay(b)) return; NHTavla o = new GameObject("Tavla").AddComponent<NHTavla>(); me = o; o.hud = h; o.bahis = b; o.t = new NHTavlaTahta(); o.rakip = Adlar[Random.Range(0, Adlar.Length)]; o.pul = new Texture2D(64, 64, TextureFormat.RGBA32, false); for (int y = 0; y < 64; y++) for (int x = 0; x < 64; x++) { float d = Mathf.Sqrt((x - 31.5f) * (x - 31.5f) + (y - 31.5f) * (y - 31.5f)), v = d > 25 ? .7f : d > 21 ? .5f : .95f; o.pul.SetPixel(x, y, new Color(v, v, v, Mathf.Clamp01(31 - d))); } o.pul.Apply(); o.Soyle("başlarken"); o.sira = Random.Range(0, 2); o.At(); }
        public static void Kapat() { if (me == null) return; if (!me.bitti) NHHud.Toast("Masadan kalktın, bahis yandı"); Destroy(me.pul); Destroy(me.gameObject); me = null; }
        private void OnDestroy() { if (me == this) me = null; }
        private void Soyle(string tur) { string s = NHMetin.Sec("tavla", tur); if (s != null) soz = s; }
        private void At()
        {
            zar = NHTavlaTahta.ZarAt(); atilan[0] = zar[0]; atilan[1] = zar[1]; secili = -1; plan = null; bekle = 1.1f; NHAudio.Play(NHAudio.Sfx.Click, 1, .7f);
            if (sira == 1) { plan = t.EnIyi(1, zar); if (zar.Count == 4 || zar[0] + zar[1] >= 10) Soyle("iyi zar"); else if (plan.Count == 0 || zar[0] + zar[1] <= 3) Soyle("kötü zar"); bilgi = plan.Count == 0 ? rakip + " oynayamıyor" : rakip + " oynuyor"; } else bilgi = t.Uzun(0, zar) == 0 ? "Oynayacak yerin yok" : "Sıra sende";
        }
        private void Yap(int p, int i, int z) { bool kir = t.Oyna(p, i, z); zar.Remove(z); NHAudio.Play(NHAudio.Sfx.Click, 1, kir ? .6f : 1.2f); if (kir && p == 1 && Random.value < .4f) Soyle("iyi zar"); if (!t.Bitti(p)) return; bitti = true; bool mars = t.a[1 - p][0] == 0; if (p == 0) { long k = bahis * (mars ? 3 : 2); NHSave.Earn(k); Soyle("kaybedince"); bilgi = (mars ? "MARS! " : "Kazandın! ") + NHSave.TL(k); NHGelisim.Kazan(NHDal.Muhabbet, 8); } else { if (mars && NHSave.Money >= bahis) NHSave.Pay(bahis); Soyle("kazanınca"); bilgi = mars ? "Mars oldun, iki kat ödedin" : "Kaybettin"; } }
        private void Update()
        {
            if (bitti || (bekle -= Time.unscaledDeltaTime) > 0) return;
            if (sira == 1) { if (plan != null && plan.Count > 0) { Vector2Int m = plan[0]; plan.RemoveAt(0); Yap(1, m.x, m.y); bekle = .65f; } else { sira = 0; At(); } } else if (zar.Count == 0 || t.Uzun(0, zar) == 0) { sira = 1; At(); }
        }

        // Tahta: 0. oyuncunun 1-12 haneleri altta (sağdan sola), 13-24 üstte (soldan sağa).
        private Rect tah; private const float H = 58, B = 300;
        private Rect Hane(int i) { bool alt = i <= 12; int k = alt ? 12 - i : i - 13; float x = tah.x + 24 + k * H + (k >= 6 ? 62 : 0); return new Rect(x, alt ? tah.yMax - 24 - B : tah.y + 24, H, B); }
        private void Pullar(Rect r, bool alt, int n, bool ben, bool sec) { for (int k = 0; k < n; k++) { float ad = Mathf.Min(50, (B - 52) / Mathf.Max(1, n - 1)); Rect q = new Rect(r.x + 4, alt ? r.yMax - 52 - k * ad : r.y + k * ad, 50, 50); GUI.color = sec && k == n - 1 ? new Color(1, .95f, .4f) : ben ? new Color(.15f, .9f, 1) : new Color(1, .2f, .62f); GUI.DrawTexture(q, pul); GUI.color = Color.white; } }
        private void OnGUI()
        {
            if (hud == null) return; hud.Styles(); GUI.depth = -6; float s = Screen.height / 1080f; Matrix4x4 m0 = GUI.matrix; GUI.matrix = Matrix4x4.Scale(new Vector3(s, s, 1)); float W = Screen.width / s; tah = new Rect(W * .5f - 460, 170, 48 + H * 12 + 62, 700); Rect dis = new Rect(tah.xMax + 14, tah.y, 100, tah.height); Color ah = new Color(.16f, .085f, .045f, .98f), koyu = new Color(.075f, .035f, .03f, 1);
            hud.Box(new Rect(0, 0, W, 1080), new Color(0, 0, 0, .55f)); hud.Box(new Rect(tah.x - 14, tah.y - 14, tah.width + 142, tah.height + 28), ah); hud.Box(tah, koyu); hud.Box(new Rect(tah.x + 24 + H * 6, tah.y, 62, tah.height), ah); hud.Box(dis, koyu);
            Event e = Event.current; bool ben = sira == 0 && !bitti && bekle <= 0; int tik = -1; if (ben && t.a[0][25] > 0) secili = 25;
            for (int i = 1; i <= 24; i++) { Rect r = Hane(i); bool alt = i <= 12; Color c = i % 2 == 0 ? new Color(.62f, .38f, .16f) : new Color(.32f, .2f, .13f); for (int k = 0; k < 12; k++) { float g = (H - 8) * (1 - k / 12f), hh = 250 / 12f; hud.Box(new Rect(r.center.x - g * .5f, alt ? r.yMax - (k + 1) * hh : r.y + k * hh, g, hh + .5f), c); } bool hed = false; if (ben && secili > 0) foreach (int z in zar) if (secili - z == i && t.Kuralli(0, secili, z, zar)) hed = true; if (hed) hud.Box(new Rect(r.x + 4, alt ? r.yMax + 4 : r.y - 12, H - 8, 8), new Color(.4f, 1, .5f)); Pullar(r, alt, t.a[0][i], true, secili == i); Pullar(r, alt, t.a[1][25 - i], false, false); if (e.type == EventType.MouseDown && r.Contains(e.mousePosition)) tik = i; }
            float ox = tah.x + 24 + H * 6 + 2; Pullar(new Rect(ox, tah.center.y + 10, H, B), false, t.a[0][25], true, secili == 25); Pullar(new Rect(ox, tah.center.y - 10 - B, H, B), true, t.a[1][25], false, false);
            for (int p = 0; p < 2; p++) for (int k = 0; k < t.a[p][0]; k++) hud.Box(new Rect(dis.x + 14, p == 0 ? dis.yMax - 24 - k * 18 : dis.y + 10 + k * 18, 72, 14), p == 0 ? new Color(.15f, .9f, 1) : new Color(1, .2f, .62f)); bool topla = false; if (ben && secili > 0) foreach (int z in zar) if (secili - z <= 0 && t.Kuralli(0, secili, z, zar)) topla = true; if (topla) hud.Box(new Rect(dis.x, dis.yMax + 4, dis.width, 8), new Color(.4f, 1, .5f)); if (e.type == EventType.MouseDown && dis.Contains(e.mousePosition)) tik = 0;
            for (int k = 0; k < 2; k++) Zar(new Rect(tah.x + 24 + H * (sira == 0 ? 8.3f : 2f) + k * 74 + (sira == 0 ? 62 : 0), tah.center.y - 30, 60, 60), atilan[k]);
            hud.Text(new Rect(tah.x, 60, 800, 50), rakip + ": \"" + soz + "\"", hud.Mid, new Color(1, .55f, .8f)); hud.Text(new Rect(tah.x, 106, 700, 34), bilgi, hud.Mid, bitti ? NHHud.Ye : Color.white); hud.Text(new Rect(tah.x, tah.yMax + 28, 900, 30), bitti ? "Esc: masadan kalk" : "Pula tıkla, yeşil çizgili haneye tıkla. Bahis " + NHSave.TL(bahis) + ", mars iki kat. Esc: kalk (bahis yanar)", hud.Small, new Color(.75f, .8f, .95f));
            if (ben && tik >= 0) { Tikla(tik); e.Use(); } GUI.matrix = m0;
        }
        private void Tikla(int tik) { if (secili > 0) { int en = 99; foreach (int z in zar) if (Mathf.Max(0, secili - z) == tik && z < en && t.Kuralli(0, secili, z, zar)) en = z; if (en < 99) { Yap(0, secili, en); secili = -1; bekle = .15f; return; } } secili = tik > 0 && t.a[0][tik] > 0 ? tik : -1; }
        private void Zar(Rect r, int n) { hud.Box(r, new Color(.96f, .94f, .88f)); void N(float x, float y) => hud.Box(new Rect(r.x + r.width * x - 5, r.y + r.height * y - 5, 10, 10), new Color(.1f, .05f, .08f)); if (n % 2 == 1) N(.5f, .5f); if (n > 1) { N(.24f, .24f); N(.76f, .76f); } if (n > 3) { N(.76f, .24f); N(.24f, .76f); } if (n == 6) { N(.24f, .5f); N(.76f, .5f); } }
        /// <summary>Otomatik test: sıra bendeyken en iyi hamleyi oynar.</summary>
        public static string TestAdim() { if (me == null) return "kapalı"; if (me.bitti) return "bitti: " + me.bilgi; if (me.sira == 1 || me.zar.Count == 0) { me.bekle = 0; me.Update(); return ""; } List<Vector2Int> p = me.t.EnIyi(0, me.zar); if (p.Count == 0) { me.bekle = 0; me.Update(); return ""; } me.secili = p[0].x; me.Tikla(Mathf.Max(0, p[0].x - p[0].y)); return ""; }
    }
}
