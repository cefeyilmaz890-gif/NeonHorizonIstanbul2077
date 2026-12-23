using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace NeonHorizon
{
    /// <summary>Masaya açılmış dizi: grup (aynı sayı, farklı renk) ya da seri (aynı renk, ardışık).</summary>
    public class NHPer { public bool grup; public int renk, bas; public List<int> tas = new List<int>(); public bool cift; public int Toplam(NHOkeyEl e) { int t = 0; for (int i = 0; i < tas.Count; i++) t += grup || cift ? bas : bas + i; return t; } }

    /// <summary>101 okey kuralları. Taş 0-103: renk*26 + (sayı-1)*2 + kopya; 104-105 sahte okey.</summary>
    public class NHOkeyEl
    {
        public int gosterge, okRenk, okSayi, sira, tur; public readonly List<int> deste = new List<int>(); public readonly List<int>[] el = { new List<int>(), new List<int>(), new List<int>(), new List<int>() }, atik = { new List<int>(), new List<int>(), new List<int>(), new List<int>() }; public readonly List<NHPer> masa = new List<NHPer>(); public readonly bool[] acti = new bool[4], cift = new bool[4]; public readonly int[] ceza = new int[4]; public bool cekti, bitti; public int bitiren = -1; public bool okeyle;
        public int Renk(int t) => t >= 104 ? okRenk : t / 26; public int Sayi(int t) => t >= 104 ? okSayi : t % 26 / 2 + 1; public bool Okey(int t) => t < 104 && t / 26 == okRenk && t % 26 / 2 + 1 == okSayi;
        public NHOkeyEl(int baslayan)
        {
            for (int i = 0; i < 106; i++) deste.Add(i); for (int i = 105; i > 0; i--) { int j = Random.Range(0, i + 1); (deste[i], deste[j]) = (deste[j], deste[i]); } int g = deste.FindIndex(t => t < 104); gosterge = deste[g]; deste.RemoveAt(g); okRenk = gosterge / 26; okSayi = gosterge % 26 / 2 + 2; if (okSayi > 13) okSayi = 1;
            for (int p = 0; p < 4; p++) for (int k = 0; k < (p == baslayan ? 22 : 21); k++) el[p].Add(Cek()); sira = baslayan; cekti = true;
        }
        private int Cek() { int t = deste[deste.Count - 1]; deste.RemoveAt(deste.Count - 1); return t; }

        // ---- En iyi açılış: sayımla arama
        private int[,] c; private int jok, enP, dugum, kalanT; private bool adet; private List<NHPer> enL; private List<NHPer> yol;
        /// <summary>Taşlardan kurulabilecek en değerli dizi kümesi. adetce: toplam yerine taş sayısını büyütür.</summary>
        public List<NHPer> Coz(List<int> l, bool adetce, out int puan)
        {
            c = new int[14, 4]; jok = 0; kalanT = 0; adet = adetce; foreach (int t in l) if (Okey(t)) jok++; else { c[Sayi(t), Renk(t)]++; kalanT += adet ? 1 : Sayi(t); } enP = 0; dugum = 0; enL = new List<NHPer>(); yol = new List<NHPer>(); Ara(1, 0, 0);
            List<int> h = new List<int>(l); foreach (NHPer p in enL) { for (int i = 0; i < p.tas.Count; i++) { int w = p.tas[i], k = w < 0 ? h.FindIndex(Okey) : h.FindIndex(t => !Okey(t) && Sayi(t) == w / 4 && Renk(t) == w % 4); p.tas[i] = h[k]; h.RemoveAt(k); } } puan = enP; return enL;
        }
        private void Ara(int s, int r, int p)
        {
            if (p > enP) { enP = p; enL = yol.Select(x => new NHPer { grup = x.grup, renk = x.renk, bas = x.bas, tas = new List<int>(x.tas) }).ToList(); } if (++dugum > 40000 || p + kalanT + jok * (adet ? 1 : 13) <= enP) return; while (s <= 13 && c[s, r] == 0) if (++r > 3) { r = 0; s++; } if (s > 13) return;
            for (int b = s; b >= Mathf.Max(1, s - jok); b--) for (int u = 5; u >= 3; u--)   // seri: ilk gerçek taş (s, r)
            {
                if (b + u - 1 > 13 || b + u - 1 < s) continue; int j = 0, top = 0; for (int i = 0; i < u; i++) { int v = b + i; top += v; if (v < s || c[v, r] == 0) j++; } if (j > jok || u - j < 1) continue; NHPer q = new NHPer { renk = r, bas = b }; int dus = 0; for (int i = 0; i < u; i++) { int v = b + i; if (v < s || c[v, r] == 0) q.tas.Add(-1); else { q.tas.Add(v * 4 + r); c[v, r]--; dus += adet ? 1 : v; } }
                jok -= j; kalanT -= dus; yol.Add(q); Ara(s, r, p + (adet ? u - j : top)); yol.RemoveAt(yol.Count - 1); jok += j; kalanT += dus; foreach (int w in q.tas) if (w >= 0) c[w / 4, w % 4]++;
            }
            for (int m = 0; m < 8; m++)   // grup: r ve ondan büyük renkler
            {
                int n = 1, x = 0; bool ok = true; for (int k = 0; k < 3; k++) if ((m >> k & 1) != 0) { if (r + 1 + k > 3 || c[s, r + 1 + k] == 0) { ok = false; break; } n++; x |= 1 << r + 1 + k; } if (!ok) continue; for (int j = Mathf.Max(0, 3 - n); j <= Mathf.Min(jok, 4 - n); j++) { NHPer q = new NHPer { grup = true, bas = s, renk = r }; q.tas.Add(s * 4 + r); for (int k = 0; k < 4; k++) if ((x >> k & 1) != 0) q.tas.Add(s * 4 + k); foreach (int w in q.tas) c[s, w % 4]--; int dus = n * (adet ? 1 : s); for (int k = 0; k < j; k++) q.tas.Add(-1); jok -= j; kalanT -= dus; yol.Add(q); Ara(s, r, p + (adet ? n : s * (n + j))); yol.RemoveAt(yol.Count - 1); jok += j; kalanT += dus; foreach (int w in q.tas) if (w >= 0) c[s, w % 4]++; }
            }
            int b0 = adet ? 1 : s; c[s, r]--; kalanT -= b0; Ara(s, r, p); c[s, r]++; kalanT += b0;
        }
        public List<NHPer> Ciftler(List<int> l) { List<NHPer> o = new List<NHPer>(); List<int> h = new List<int>(l.Where(t => !Okey(t))), j = l.Where(Okey).ToList(); foreach (IGrouping<int, int> g in h.GroupBy(t => Sayi(t) * 4 + Renk(t)).ToList()) if (g.Count() >= 2) { List<int> q = g.Take(2).ToList(); o.Add(new NHPer { cift = true, bas = g.Key / 4, renk = g.Key % 4, tas = q }); foreach (int t in q) h.Remove(t); } foreach (int k in j) { if (h.Count == 0) break; int t = h.OrderByDescending(Sayi).First(); h.Remove(t); o.Add(new NHPer { cift = true, bas = Sayi(t), renk = Renk(t), tas = new List<int> { t, k } }); } return o; }

        // ---- İşleme
        /// <summary>Taş bu diziye eklenebilir mi? yer: 0 başa, 1 sona, -1 olmaz.</summary>
        public int Yer(NHPer p, int t) { if (p.cift) return -1; if (Okey(t)) return p.grup ? p.tas.Count < 4 ? 1 : -1 : p.bas + p.tas.Count <= 13 ? 1 : p.bas > 1 ? 0 : -1; if (p.grup) return p.tas.Count < 4 && Sayi(t) == p.bas && !p.tas.Any(x => !Okey(x) && Renk(x) == Renk(t)) ? 1 : -1; if (Renk(t) != p.renk) return -1; return Sayi(t) == p.bas - 1 ? 0 : Sayi(t) == p.bas + p.tas.Count ? 1 : -1; }
        public bool Islek(int t) => masa.Any(p => Yer(p, t) >= 0);
        public bool Isle(int o, int t) { if (!acti[o] || !cekti || el[o].Count < 2) return false; foreach (NHPer p in masa) { int y = Yer(p, t); if (y < 0) continue; if (y == 0) { p.tas.Insert(0, t); p.bas--; } else p.tas.Add(t); el[o].Remove(t); return true; } return false; }

        // ---- Hamleler
        public bool DestedenCek(int o) { if (sira != o || cekti || bitti) return false; if (deste.Count == 0) { Bitir(-1, false); return false; } el[o].Add(Cek()); cekti = true; return true; }
        /// <summary>Yandaki taş ancak bu elde işe yarayacaksa alınır: elini açmışsan işlenmeli ya da per kurmalı, açmamışsan açtırmalı.</summary>
        public bool YandanOlur(int o) { int s = (o + 3) % 4; if (sira != o || cekti || atik[s].Count == 0) return false; int t = atik[s][atik[s].Count - 1]; List<int> l = new List<int>(el[o]) { t }; if (acti[o]) { if (Islek(t)) return true; if (cift[o]) return false; return Coz(l, true, out _).Any(p => p.tas.Contains(t)); } List<NHPer> q = Coz(l, false, out int pu); if (pu >= 101 && q.Any(p => p.tas.Contains(t))) return true; List<NHPer> cf = Ciftler(l); return cf.Count >= 5 && cf.Any(p => p.tas.Contains(t)); }
        public bool YandanAl(int o) { if (!YandanOlur(o)) return false; List<int> a = atik[(o + 3) % 4]; el[o].Add(a[a.Count - 1]); a.RemoveAt(a.Count - 1); cekti = true; return true; }
        public bool Ac(int o, bool cifte)
        {
            if (sira != o || !cekti || bitti) return false; List<NHPer> l; if (cifte) { if (acti[o]) return false; l = Ciftler(el[o]); if (l.Count < 5) return false; } else { if (acti[o] && cift[o]) return false; l = Coz(el[o], acti[o], out int pu); if (l.Count == 0 || !acti[o] && pu < 101) return false; }
            int kalan = el[o].Count - l.Sum(p => p.tas.Count); if (kalan == 0) { NHPer s = l[l.Count - 1]; if (l.Count == 1 && acti[o] || !acti[o] && !cifte && l.Sum(p => p.Toplam(this)) - s.Toplam(this) < 101 && s.tas.Count == 3 || cifte && l.Count == 5) return false; if (s.tas.Count > 3 && !s.cift) s.tas.RemoveAt(s.tas.Count - 1); else l.Remove(s); } foreach (NHPer p in l) { masa.Add(p); foreach (int t in p.tas) el[o].Remove(t); } acti[o] = true; if (cifte) cift[o] = true; return true;
        }
        /// <summary>Taş atar. Ceza yazıldıysa true: işlek taş ya da okey atmak 101.</summary>
        public bool At(int o, int t) { if (sira != o || !cekti || bitti || !el[o].Contains(t)) return false; bool son = el[o].Count == 1, cz = !son && (Okey(t) || Islek(t)); el[o].Remove(t); atik[o].Add(t); if (cz) ceza[o] += 101; cekti = false; if (son) Bitir(o, Okey(t)); else { sira = (o + 1) % 4; tur++; } return cz; }
        private void Bitir(int o, bool ok) { bitti = true; bitiren = o; okeyle = ok; }
        public int Puan(int o) { int k = okeyle ? 2 : 1; if (o == bitiren) return ceza[o] - 101 * k * (cift[o] ? 2 : 1); int s = !acti[o] ? 202 : el[o].Sum(t => Okey(t) ? 101 : Sayi(t)) * (cift[o] ? 2 : 1); return ceza[o] + s * k; }

        // ---- Yapay oyuncu. huy: 0 hesaplı, 1 riskli, 2 sabırlı
        private float Deger(List<int> l, int t, bool cifte) { if (Okey(t)) return 999; float v = 0; int s = Sayi(t), r = Renk(t); foreach (int x in l) { if (x == t || Okey(x)) continue; int ds = Mathf.Abs(Sayi(x) - s); bool ay = Renk(x) == r; if (cifte) { if (ds == 0 && ay) v += 20; continue; } if (ds == 0 && !ay) v += 5; else if (ay && ds == 1) v += 6; else if (ay && ds == 2) v += 3; } return v; }
        public string Oyna(int o, int huy)
        {
            string ne = ""; if (!cekti) { if (YandanOlur(o) && (huy != 2 || acti[o] || tur > 16)) { YandanAl(o); ne = "yan"; } else if (!DestedenCek(o)) return "bitti"; } bool cifte = Ciftler(el[o]).Count >= (huy == 1 ? 4 : 5);
            if (!acti[o]) { if (Ac(o, false)) ne = "ac"; else if (Ciftler(el[o]).Count >= 5 && (huy == 1 || tur > 20 || ne == "yan") && Ac(o, true)) ne = "ac"; } else Ac(o, false); if (acti[o]) { bool d = true; while (d && el[o].Count > 1) { d = false; foreach (int t in el[o].OrderByDescending(Sayi).ToList()) if ((!Okey(t) || el[o].Count == 2) && Isle(o, t)) { d = true; break; } } }
            HashSet<int> per = new HashSet<int>(acti[o] || cifte ? new List<int>() : Coz(el[o], false, out _).SelectMany(p => p.tas)); int at = -1; float en = 1e9f; foreach (int t in el[o]) { float v = Deger(el[o], t, cifte || cift[o]) + (per.Contains(t) ? 60 : 0); v += acti[o] ? -Sayi(t) * 2 : -Sayi(t) * (huy == 1 ? .1f : .2f); if (el[o].Count > 1 && Islek(t)) v += 400; if (v < en) { en = v; at = t; } } return At(o, at) ? "ceza" : ne;
        }
        public static string Dene(int n) { int bt = 0, ac = 0, boz = 0, tr = 0, cz = 0; for (int i = 0; i < n; i++) { NHOkeyEl e = new NHOkeyEl(i % 4); int g = 0; while (!e.bitti && g++ < 400) { e.Oyna(e.sira, e.sira % 3); int s = e.deste.Count + 1 + e.masa.Sum(p => p.tas.Count) + e.el.Sum(x => x.Count) + e.atik.Sum(x => x.Count); if (s != 106) boz++; } foreach (NHPer p in e.masa) if (!e.Gecerli(p)) boz++; if (e.bitiren >= 0) bt++; ac += e.acti.Count(x => x); tr += e.tur; cz += e.ceza.Sum() / 101; if (!e.bitti) boz++; } return n + " el, biten " + bt + " açan/el " + (ac / (float)n).ToString("0.0") + " tur " + tr / n + " ceza " + cz + " bozuk " + boz; }
        public bool Gecerli(NHPer p) { for (int i = 0; i < p.tas.Count; i++) { int t = p.tas[i]; if (Okey(t)) continue; if (Sayi(t) != (p.grup || p.cift ? p.bas : p.bas + i) || !p.grup && Renk(t) != p.renk) return false; } return p.cift ? p.tas.Count == 2 : p.tas.Count >= 3 && (!p.grup || p.tas.Count <= 4); }
    }

    /// <summary>Kıraathanede 101 okey: Ceyhun, Lara, Kerem, Defne. Üç el oynanır, en düşük puan kazanır.</summary>
    public class NHOkey : MonoBehaviour
    {
        private static NHOkey me; public static bool Acik => me != null; public static readonly string[] Ad = { "Ceyhun", "Lara", "Kerem", "Defne" }; private static readonly int[] Huy = { 0, 0, 1, 2 }; private static readonly Color[] Renkler = { new Color(.85f, .1f, .12f), new Color(.85f, .55f, .02f), new Color(.1f, .3f, .85f), new Color(.08f, .08f, .1f) };
        private NHHud hud; private NHOkeyEl e; private readonly int[] puan = new int[4]; private int elNo, secili = -1; private readonly int[] raf = new int[30]; private float bekle; private long bahis; private bool son; private string soz = "", bilgi = ""; private Color sozR = Color.white;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] private static void Sifirla() => me = null;
        public static void Ac(NHHud h, long b) { if (me != null || !NHSave.Pay(b)) return; me = new GameObject("Okey").AddComponent<NHOkey>(); me.hud = h; me.bahis = b; me.Yeni(); me.Soyle(Random.Range(1, 4), "başlarken"); }
        public static void Kapat() { if (me == null) return; if (!me.son) NHHud.Toast("Masadan kalktın, bahis yandı"); Destroy(me.gameObject); me = null; } private void OnDestroy() { if (me == this) me = null; }
        private void Soyle(int o, string d) { if (o == 0) return; string s = NHMetin.Sec("okey", Ad[o] + "-" + d); if (s == null) return; soz = Ad[o] + ": \"" + s + "\""; sozR = o == 1 ? new Color(1, .55f, .85f) : o == 2 ? new Color(.55f, .9f, 1) : new Color(.7f, 1, .6f); }
        private void Yeni() { e = new NHOkeyEl(elNo % 4); elNo++; for (int i = 0; i < 30; i++) raf[i] = -1; Diz(false); secili = -1; bekle = 1; bilgi = ""; }
        private void Esitle() { for (int i = 0; i < 30; i++) if (raf[i] >= 0 && !e.el[0].Contains(raf[i])) raf[i] = -1; foreach (int t in e.el[0]) if (System.Array.IndexOf(raf, t) < 0) { int k = System.Array.IndexOf(raf, -1); if (k >= 0) raf[k] = t; } }
        private void Diz(bool cifte) { for (int i = 0; i < 30; i++) raf[i] = -1; List<NHPer> l = cifte ? e.Ciftler(e.el[0]) : e.Coz(e.el[0], false, out _); int k = 0; HashSet<int> kul = new HashSet<int>(); int bos = 30 - e.el[0].Count; foreach (NHPer p in l) { if (k < 15 && k + p.tas.Count > 15 && bos >= 15 - k) { bos -= 15 - k; k = 15; } foreach (int t in p.tas) { raf[k++] = t; kul.Add(t); } if (bos > 0 && k < 29) { k++; bos--; } } foreach (int t in e.el[0].Where(t => !kul.Contains(t)).OrderBy(t => e.Okey(t) ? 99 : e.Renk(t)).ThenBy(e.Sayi)) { while (k < 30 && raf[k] >= 0) k++; if (k < 30) raf[k++] = t; } }
        private void Update()
        {
            if (e.bitti) { if (!son && bilgi == "") ElBitti(); return; } if ((bekle -= Time.unscaledDeltaTime) > 0 || e.sira == 0) return; int o = e.sira; string r = e.Oyna(o, Huy[o]); NHAudio.Play(NHAudio.Sfx.Click, 1, .9f + o * .1f); bekle = Random.Range(.8f, 1.5f); if (r == "ac") Soyle(o, "el açınca"); else if (r == "ceza") Soyle(o, "ceza yiyince"); else if (Random.value < .1f) Soyle(o, "taş çekince");
        }
        private void ElBitti()
        {
            for (int i = 0; i < 4; i++) puan[i] += e.Puan(i); son = elNo >= 3; int kaz = System.Array.IndexOf(puan, puan.Min()); if (e.bitiren > 0) Soyle(e.bitiren, "kazanınca"); else Soyle(Random.Range(1, 4), "kaybedince"); bilgi = e.bitiren < 0 ? "Deste bitti, eli bitiren yok" : Ad[e.bitiren] + " bitti" + (e.okeyle ? ", okeyle! (iki kat)" : ""); if (son) { bilgi += ".  Oyunu " + Ad[kaz] + " kazandı"; if (kaz == 0) { NHSave.Earn(bahis * 4); bilgi += ": " + NHSave.TL(bahis * 4); NHGelisim.Kazan(NHDal.Muhabbet, 12); } NHSave.Bond(true, 1); NHSave.Bond(false, 1); }
        }

        private void Tas(Rect r, int t, bool sec = false, bool arka = false)
        {
            hud.Box(new Rect(r.x + 2, r.y + 3, r.width, r.height), new Color(0, 0, 0, .45f)); hud.Box(r, arka ? new Color(.75f, .68f, .52f) : sec ? new Color(1, .97f, .62f) : new Color(.96f, .92f, .82f)); if (arka) return; bool sahte = t >= 104, ok = e.Okey(t); Color c = sahte ? new Color(.45f, .2f, .6f) : Renkler[t / 26]; int fs = (int)(r.height * .5f); hud.Text(new Rect(r.x, r.y + r.height * .02f, r.width, r.height * .62f), sahte ? "★" : (t % 26 / 2 + 1).ToString(), new GUIStyle(hud.Center) { fontSize = fs, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter }, c); hud.Box(new Rect(r.center.x - r.width * .13f, r.y + r.height * .7f, r.width * .26f, r.width * .26f), c); if (ok) hud.Box(new Rect(r.x, r.yMax - 4, r.width, 4), new Color(1, .1f, .6f));
        }
        private bool Dugme(Rect r, string s, bool acik) { bool u = acik && r.Contains(Event.current.mousePosition); hud.Box(r, acik ? u ? new Color(.95f, .15f, .6f, .95f) : new Color(.12f, .08f, .2f, .95f) : new Color(.06f, .05f, .08f, .7f)); hud.Box(new Rect(r.x, r.y, 3, r.height), acik ? NHHud.Cy : Color.gray); hud.Text(new Rect(r.x + 4, r.y, r.width - 8, r.height), s, new GUIStyle(hud.Center) { alignment = TextAnchor.MiddleCenter, fontSize = 20 }, acik ? Color.white : new Color(.5f, .5f, .55f)); if (u && Event.current.type == EventType.MouseDown) { Event.current.Use(); NHAudio.Play(NHAudio.Sfx.Click); return true; } return false; }
        private void OnGUI()
        {
            if (hud == null) return; hud.Styles(); GUI.depth = -6; float s = Screen.height / 1080f; Matrix4x4 m0 = GUI.matrix; GUI.matrix = Matrix4x4.Scale(new Vector3(s, s, 1)); float W = Screen.width / s, X = W * .5f; Event ev = Event.current; bool ben = e.sira == 0 && !e.bitti; Esitle();
            Rect ma = new Rect(X - 600, 150, 1200, 520); hud.Box(new Rect(ma.x - 10, ma.y - 10, ma.width + 20, ma.height + 20), new Color(.2f, .1f, .05f, .96f)); hud.Box(ma, new Color(.03f, .2f, .16f, .96f)); hud.Text(new Rect(ma.x, 60, 1100, 40), soz, hud.Mid, sozR); hud.Text(new Rect(ma.x, 104, 1100, 34), "101 OKEY   El " + elNo + "/3    " + (e.bitti ? bilgi : ben ? e.cekti ? "Elini aç, işle ya da bir taş at" : "Taş çek" : Ad[e.sira] + " oynuyor"), hud.Mid, ben ? NHHud.Ye : Color.white);
            // açılan diziler
            float x = ma.x + 14, y = ma.y + 14; foreach (NHPer p in e.masa) { float w = p.tas.Count * 28 + 12; if (x + w > ma.xMax - 210) { x = ma.x + 14; y += 48; } foreach (int t in p.tas) { Tas(new Rect(x, y, 27, 40), t); x += 28; } x += 12; }
            // oyuncular, atıklar, deste
            for (int i = 1; i < 5; i++) { int o = i % 4; Rect k = new Rect(ma.xMax - 196, ma.y + 12 + (i - 1) * 92, 184, 84); hud.Box(k, e.sira == o && !e.bitti ? new Color(.95f, .15f, .6f, .35f) : new Color(0, 0, 0, .4f)); hud.Text(new Rect(k.x + 10, k.y + 4, 130, 28), Ad[o], hud.Small, Color.white); hud.Text(new Rect(k.x + 10, k.y + 30, 130, 26), e.el[o].Count + " taş" + (e.acti[o] ? e.cift[o] ? ", çift açtı" : ", açtı" : ""), hud.Small, new Color(.7f, .85f, .9f)); hud.Text(new Rect(k.x + 10, k.y + 55, 130, 26), "Puan " + (puan[o] + (e.bitti ? 0 : e.ceza[o])), hud.Small, NHHud.Ye); if (e.atik[o].Count > 0) Tas(new Rect(k.xMax - 48, k.y + 14, 38, 56), e.atik[o][e.atik[o].Count - 1]); }
            Rect ds = new Rect(ma.xMax - 190, ma.yMax - 134, 44, 64); Tas(ds, 0, false, true); hud.Text(new Rect(ds.x - 10, ds.yMax + 4, 64, 26), e.deste.Count.ToString(), hud.Center, Color.white); Tas(new Rect(ds.x + 66, ds.y, 44, 64), e.gosterge); hud.Text(new Rect(ds.x + 46, ds.yMax + 4, 130, 26), "gösterge", hud.Small, new Color(.8f, .9f, .85f));
            // ıstaka
            Rect ra = new Rect(X - 600, 700, 1200, 206); hud.Box(ra, new Color(.32f, .17f, .08f, .98f)); hud.Box(new Rect(ra.x, ra.y + 100, ra.width, 6), new Color(.5f, .3f, .14f)); for (int i = 0; i < 30; i++) { Rect q = new Rect(ra.x + 14 + i % 15 * 78.4f, ra.y + 8 + i / 15 * 102, 66, 88); if (raf[i] >= 0) Tas(q, raf[i], secili == i); if (ev.type == EventType.MouseDown && new Rect(q.x - 6, q.y - 4, 78, 98).Contains(ev.mousePosition)) { if (secili >= 0 && secili != i) { (raf[i], raf[secili]) = (raf[secili], raf[i]); secili = -1; } else secili = secili == i || raf[i] < 0 ? -1 : i; ev.Use(); } }
            float bx = ra.x, by = 922; if (e.bitti) { if (Dugme(new Rect(bx, by, 300, 50), son ? "Masadan kalk" : "Sonraki el", true)) { if (son) NHKiraat.Kalk(); else Yeni(); } }
            else
            {
                int st = secili >= 0 ? raf[secili] : -1; if (Dugme(new Rect(bx, by, 140, 50), "Taş çek", ben && !e.cekti)) { if (e.DestedenCek(0)) Esitle(); } if (Dugme(new Rect(bx + 148, by, 140, 50), "Yandan al", ben && !e.cekti && yanda)) { e.YandanAl(0); Esitle(); } if (Dugme(new Rect(bx + 296, by, 130, 50), "Seri diz", true)) Diz(false); if (Dugme(new Rect(bx + 434, by, 130, 50), "Çift diz", true)) Diz(true);
                if (Dugme(new Rect(bx + 572, by, 190, 50), e.acti[0] ? "Per aç" : "Seri aç (" + acPuan + ")", ben && e.cekti && !e.cift[0] && (e.acti[0] ? acPuan > 0 : acPuan >= 101))) { if (!e.Ac(0, false)) NHHud.Toast("Atacak taşın kalmalı"); } if (Dugme(new Rect(bx + 770, by, 150, 50), "Çift aç (" + acCift + ")", ben && e.cekti && !e.acti[0] && acCift >= 5)) e.Ac(0, true); if (Dugme(new Rect(bx + 928, by, 120, 50), "İşle", ben && e.cekti && st >= 0 && e.acti[0] && e.Islek(st))) { e.Isle(0, st); secili = -1; } if (Dugme(new Rect(bx + 1056, by, 144, 50), "Taşı at", ben && e.cekti && st >= 0)) { if (e.At(0, st)) { NHHud.Toast("İşlek taş ya da okey attın: 101 ceza"); } secili = -1; bekle = .8f; }
            }
            hud.Text(new Rect(bx, by + 60, 1200, 28), "Taşa tıkla, sonra boş yere ya da başka taşa tıkla: yer değiştirir. Pembe çizgili taş okeydir. En düşük puan kazanır. Esc: kalk", hud.Small, new Color(.75f, .8f, .95f)); GUI.matrix = m0; if (ev.type == EventType.Repaint) Hesapla();
        }
        private int acPuan, acCift, izEl = -1; private bool yanda;
        /// <summary>Düğmelerde yazan değerler yalnız el değişince hesaplanır.</summary>
        private void Hesapla() { int iz = e.sira * 7 + (e.cekti ? 3 : 0) + e.masa.Count * 101 + e.tur * 1009 + elNo * 100003; foreach (int t in e.el[0]) iz = iz * 31 + t; if (iz == izEl) return; izEl = iz; e.Coz(e.el[0], e.acti[0], out acPuan); acCift = e.Ciftler(e.el[0]).Count; yanda = e.YandanOlur(0); }
        public static string TestAdim() { if (me == null) return "kapalı"; if (me.e.bitti) { if (me.bilgi == "") me.ElBitti(); if (me.son) return me.bilgi + " | " + string.Join(" ", me.puan); me.Yeni(); return ""; } me.bekle = 99; me.e.Oyna(me.e.sira, Huy[me.e.sira]); return ""; }
    }
}
