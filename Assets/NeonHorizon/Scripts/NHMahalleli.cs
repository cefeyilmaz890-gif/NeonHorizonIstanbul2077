using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace NeonHorizon
{
    /// <summary>Mahalleli: adı, mesleği ve günlük düzeni olan 32 kişi. Sabah işe, akşam kahveye, gece eve gider. Oyuncuyu ve yaptıklarını hatırlar: kaç kez konuştuğunu, çay ısmarladığını, peşinde polis görünüp görünmediğini, semtin kurtulduğunu.</summary>
    public class NHMahalleli : MonoBehaviour
    {
        private class Kisi { public int no, v, arS, arK; public string ad, semt, bolge, meslek, tanis, isl, aksam, sir; public float isB, isS, evS; public readonly Vector3[] yer = new Vector3[3]; public readonly float[] yon = new float[3]; public bool hazir, yok; public int bag, kez, gun = -1; public bool polis, sirri, kurtuldu, ceteli; public NHHumanoid h; public Vector3 p; public float yaw, t, laf; public int hedef = -1; public List<Vector2> yol; public int i; public System.Threading.Tasks.Task<(bool, Vector3, float)[]> ara; public System.Threading.Tasks.Task<List<Vector2>> yolIs; }
        private static NHMahalleli me; private readonly List<Kisi> hepsi = new List<Kisi>(); private NHPlayer pl; private NHAtmosphere atmo; private float tara; private Kisi yakin; private int gunNo; private float eskiSaat = -1; private const float Gor = 85; private const int EnCok = 5;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] private static void Sifirla() => me = null;
        public static void Kur(Transform k, NHPlayer p, NHAtmosphere a)
        {
            me = new GameObject("Mahalleli").AddComponent<NHMahalleli>(); me.transform.SetParent(k, false); me.pl = p; me.atmo = a; TextAsset f = Resources.Load<TextAsset>("NeonHorizon/Metin/mahalleli"); if (f == null) return; int n = 0;
            foreach (string s in f.text.Split('\n')) { string[] q = s.Trim().Split('|'); if (q.Length < 8 || q[0].StartsWith("#")) continue; for (int i = 0; i < q.Length; i++) q[i] = q[i].Trim(); if (!int.TryParse(q[1], out int v)) continue; Kisi c = new Kisi { no = n, ad = q[0], v = v, semt = q[2], meslek = q[3], tanis = q[4], isl = q[5], aksam = q[6], sir = q[7] }; bool gece = c.meslek == "gece bekçisi"; c.isB = gece ? 20 : 7.5f + n % 4 * .5f; c.isS = gece ? 29 : 17 + n % 3 * .5f; c.evS = gece ? 30 : 21.5f + n % 4 * .5f; me.hepsi.Add(c); n++; }
            me.Yukle();
        }
        private void Yukle() { foreach (string s in (NHSave.Mahalleli ?? "").Split(';')) { string[] q = s.Split(':'); if (q.Length == 2 && q[0] == "G") { int.TryParse(q[1], out gunNo); continue; } if (q.Length < 5 || !int.TryParse(q[1], out int b) || !int.TryParse(q[2], out int k) || !int.TryParse(q[3], out int g) || !int.TryParse(q[4], out int f)) continue; Kisi c = hepsi.Find(x => x.ad == q[0]); if (c == null) continue; c.bag = b; c.kez = k; c.gun = g; c.polis = (f & 1) != 0; c.sirri = (f & 2) != 0; c.kurtuldu = (f & 4) != 0; c.ceteli = (f & 8) != 0; } }
        private void Kaydet() { StringBuilder b = new StringBuilder("G:" + gunNo + ";"); foreach (Kisi c in hepsi) if (c.kez > 0) b.Append(c.ad).Append(':').Append(c.bag).Append(':').Append(c.kez).Append(':').Append(c.gun).Append(':').Append((c.polis ? 1 : 0) + (c.sirri ? 2 : 0) + (c.kurtuldu ? 4 : 0) + (c.ceteli ? 8 : 0)).Append(';'); NHSave.Mahalleli = b.ToString(); NHSave.Write(); }
        /// <summary>Kişinin bu saatte olması gereken yer: 0 iş, 1 akşam, 2 ev önü, -1 evde.</summary>
        private static int Nerede(Kisi c, float s) { if (s < c.isB && c.isS > 24) s += 24; return s < c.isB - .5f ? -1 : s < c.isB ? 2 : s < c.isS ? 0 : s < c.evS ? 1 : s < c.evS + .4f ? 2 : -1; }
        private int butce;   // yer aramak pahalı (deneme başına 3 ms): 40 deneme arka planda yapılır, ana döngü yalnız sonucu okur
        private bool Yerlestir(Kisi c)
        {
            if (c.hazir) return !c.yok; if (c.bolge == null) foreach (NHMapData.District d in NHMapData.Districts) if (NHNames.Pretty(d.name) == c.semt || d.title == c.semt) { c.bolge = d.title; break; } if (c.bolge == null) { c.hazir = c.yok = true; Debug.LogWarning("NEON HORIZON: mahalleli semti yok " + c.semt); return false; }
            if (c.ara == null) { string bolge = c.bolge; int no = c.no; c.ara = System.Threading.Tasks.Task.Run(() => { (bool, Vector3, float)[] r = new (bool, Vector3, float)[40]; for (int s = 0; s < 40; s++) { bool v = NHGorev.SemtYeri(bolge, 7 + no * 41 + s * 13, out Vector3 yp, out float yy); r[s] = (v, yp, yy); } return r; }); } if (!c.ara.IsCompleted && butce < 1000) { tara = .1f; return false; } (bool, Vector3, float)[] aday = c.ara.Result; int k; for (; c.arS < 40 && c.arK < 3; c.arS++) { int s = c.arS; k = c.arK; if (!aday[s].Item1) continue; Vector3 p = aday[s].Item2; float y = aday[s].Item3; if (k > 0) { float u = (p - c.yer[0]).magnitude; if (u < 25 || u > (s < 25 ? 170 : 320)) continue; } p += Quaternion.Euler(0, y, 0) * new Vector3(1.3f, 0, .5f); c.yer[k] = Zemin(p); c.yon[k] = y; c.arK++; } c.hazir = true; k = c.arK; c.yok = k == 0; for (; k < 3; k++) { c.yer[k] = c.yer[0]; c.yon[k] = c.yon[0]; } return !c.yok;
        }
        private static Vector3 Zemin(Vector3 p) { float y = NHWorld.SurfaceY(p.x, p.z); if (Physics.Raycast(new Vector3(p.x, y + 2.2f, p.z), Vector3.down, out RaycastHit h, 5, ~(1 << 2), QueryTriggerInteraction.Ignore)) y = h.point.y; p.y = y; return p; }
        private void Update()
        {
            float dt = Time.deltaTime; if (dt <= 0 || pl == null || !NHWorld.Ready) return; float saat = atmo.hour; if (eskiSaat >= 0 && saat < eskiSaat - 12) gunNo++; eskiSaat = saat; Vector3 o = pl.WorldPos; if ((tara -= dt) <= 0) { tara = .6f; Tara(o, saat); }
            foreach (Kisi c in hepsi) if (c.h != null) Yuru(c, dt, o, saat);
        }
        private void Tara(Vector3 o, float saat)
        {
            butce = 1; int su = NHWorld.DistrictAt(o.x, o.z), acik = 0; string semt = su >= 0 && su < NHMapData.Districts.Length ? NHNames.Pretty(NHMapData.Districts[su].name) : ""; foreach (Kisi c in hepsi) if (c.h != null) { if ((c.p - o).sqrMagnitude > (Gor + 25) * (Gor + 25) || NHOda.Icerde || Nerede(c, saat) < 0 && c.yol == null && (c.p - o).sqrMagnitude > 400) Kaldir(c); else acik++; } if (NHOda.Icerde) return;
            foreach (Kisi c in hepsi) { if (acik >= EnCok) return; if (c.h != null || !c.hazir && c.semt != semt || !Yerlestir(c)) continue; int n = Nerede(c, saat); if (n < 0) continue; float u = (c.yer[n] - o).magnitude; if (u > Gor || u < 14) continue; c.p = Zemin(c.yer[n]); c.yaw = c.yon[n]; c.hedef = n; c.yol = null; c.h = NHModels.MakeHuman(c.v, transform); c.h.transform.SetPositionAndRotation(c.p, Quaternion.Euler(0, c.yaw, 0)); acik++; return; }
        }
        private static void Kaldir(Kisi c) { if (c.h != null) Destroy(c.h.gameObject); c.h = null; c.yol = null; c.yolIs = null; c.hedef = -1; }
        private void Yuru(Kisi c, float dt, Vector3 o, float saat)
        {
            c.t += dt; if (c.laf > 0) c.laf -= dt; int n = Nerede(c, saat); if (n < 0) n = 2; if (n != c.hedef) { c.hedef = n; c.yol = null; c.i = 0; Vector2 a0 = new Vector2(c.p.x, c.p.z), b0 = new Vector2(c.yer[n].x, c.yer[n].z); c.yolIs = System.Threading.Tasks.Task.Run(() => { List<Vector2> l = NHNav.Route(a0, b0); if (l != null) { Kaldirim(l); l.Add(b0); } return l; }); }
            if (c.yolIs != null && c.yolIs.IsCompleted) { if (c.yolIs.IsFaulted) Debug.LogException(c.yolIs.Exception); else { c.yol = c.yolIs.Result; c.i = 0; } c.yolIs = null; }
            float u = (o - c.p).magnitude; bool dur = u < 3.4f && pl.Vehicle == null; if (c.yol != null && !dur)
            {
                Vector2 m = new Vector2(c.p.x, c.p.z); while (c.i < c.yol.Count && (c.yol[c.i] - m).sqrMagnitude < 1.4f) c.i++; if (c.i >= c.yol.Count) { c.yol = null; c.yaw = c.yon[n]; } else { Vector2 d = (c.yol[c.i] - m).normalized; c.yaw = Mathf.MoveTowardsAngle(c.yaw, Mathf.Atan2(d.x, d.y) * Mathf.Rad2Deg, 240 * dt); c.p = Zemin(c.p + new Vector3(d.x, 0, d.y) * (1.35f * dt)); c.h.Animate(1.35f, true, dt); }
            }
            else { Vector3 b = o - c.p; if (dur) c.yaw = Mathf.MoveTowardsAngle(c.yaw, Mathf.Atan2(b.x, b.z) * Mathf.Rad2Deg, 220 * dt); else if (c.yol == null) c.yaw = Mathf.MoveTowardsAngle(c.yaw, c.yon[c.hedef], 120 * dt); c.h.Animate(0, true, dt); c.h.Pose(0, c.t); if (dur && c.h is NHRig r) r.LookAt(o + Vector3.up * 1.6f); }
            c.h.transform.SetPositionAndRotation(c.p, Quaternion.Euler(0, c.yaw, 0)); if (u < 11 && u > 4 && c.kez > 1 && c.laf <= 0 && pl.Vehicle == null && NHLootFight.Fighting == 0) { c.laf = 180; NHHud.Toast(c.ad + ": " + Seslen(c)); } if (u < 40 && NHPolis.Yildiz > 1) c.polis = true;
        }
        private static void Kaldirim(List<Vector2> y) { for (int i = 0; i < y.Count; i++) { NHWorld.Edge e = NHWorld.Nearest(y[i].x, y[i].y, 9, 0x3F, out _, out float s); if (e == null) continue; Vector2 d = (i + 1 < y.Count ? y[i + 1] - y[i] : i > 0 ? y[i] - y[i - 1] : Vector2.up).normalized; Vector3 q = e.At(s, out _); y[i] = new Vector2(q.x, q.z) + new Vector2(d.y, -d.x) * (e.w * .5f + 1.1f); } }
        private static string Seslen(Kisi c) => c.polis ? "Şşt, peşindekiler gitti mi?" : c.bag >= 8 ? "Ooo, C! Gel gel, seni anlatıyordum." : c.bag >= 4 ? "C! Çay hazır, oturmaz mısın?" : c.bag < 0 ? "Yine mi sen..." : "Selam C, buralardasın yine.";
        public static bool Yakin(Vector3 p, out string s) { s = ""; if (me == null) return false; me.yakin = null; float en = 2.8f * 2.8f; foreach (Kisi c in me.hepsi) if (c.h != null) { float u = (c.p - p).sqrMagnitude; if (u < en) { en = u; me.yakin = c; } } if (me.yakin == null) return false; s = "[C] " + (me.yakin.kez > 0 ? me.yakin.ad + " ile konuş" : "Selam ver"); return true; }
        public static void Konus() { if (me != null && me.yakin != null) me.Ac(me.yakin); }
        /// <summary>Selam: son görüşmeden beri olanları hatırlar.</summary>
        private string Selam(Kisi c, float saat)
        {
            if (c.kez == 0) return c.tanis; bool cete = NHBolge.HaritaAlt(Kod(c)).Length > 0; if (c.polis) { c.polis = false; return "Geçen gün peşinde polis vardı, perdenin arkasından baktım. Sormuyorum. Ama saçın dağılmıştı."; } if (c.ceteli && !cete && !c.kurtuldu) { c.kurtuldu = true; c.bag += 3; return c.semt + " kurtuldu, sen yapmışsın. Kepengi yarıya indirmeden kapattık dün, ilk kez."; }
            int f = gunNo - c.gun; if (f >= 4) return f + " gündür yoksun. Ben de merak ettim, belli etme."; string h = atmo.RainAmount > .3f && c.no % 2 == 0 ? "Bu yağmur saçı yakar, saçağın altına gel. " : ""; if (cete && c.kez % 3 == 1) return h + NHBolge.HaritaAlt(Kod(c)) + " yine haraç için uğradı. Yavaş konuş, köşede duruyorlar."; return h + (Nerede(c, saat) == 0 ? c.isl : c.aksam);
        }
        private static string Kod(Kisi c) { foreach (NHMapData.District d in NHMapData.Districts) if (d.title == c.bolge) return d.name; return ""; }
        private void Ac(Kisi c)
        {
            float saat = atmo.hour; string s = Selam(c, saat); bool ilk = c.kez == 0, yeni = c.gun != gunNo; c.ceteli |= NHBolge.HaritaAlt(Kod(c)).Length > 0; c.kez++; if (yeni) { c.bag++; c.gun = gunNo; } Kaydet(); List<(string, System.Action)> o = new List<(string, System.Action)>();
            if (c.bag >= 7 && !c.sirri) o.Add(("Bir derdin mi var?", () => { c.sirri = true; c.bag += 2; long h = 2500 + c.no % 4 * 1000; NHSave.Earn(h); Kaydet(); NHSocial.Sor(c.ad, c.sir, ("Aramızda kalır", () => NHHud.Toast(c.ad + " cebine bir zarf sıkıştırdı: " + NHSave.TL(h)))); }));
            if (yeni) o.Add(("Çay ısmarla (40 TL)", () => { if (!NHSave.Pay(40)) return; c.bag += 2; Kaydet(); NHSocial.Sor(c.ad, c.bag >= 7 ? "Sen artık bu sokağın adamı sayılırsın. İtiraz istemem." : c.no % 3 == 0 ? "İki şekerli. Hatırla, bir daha sormam." : c.no % 3 == 1 ? "Sağ ol. Bu şehirde çay ısmarlayan kalmadı." : "Demini almış. Sen de öyle, yavaş yavaş.", ("Afiyet olsun", null)); }));
            o.Add(("Ne var ne yok?", () => NHSocial.Sor(c.ad, Haber(c), ("Sağ ol", null)))); if (ilk) o.Add(("Ben C. Memnun oldum", () => NHSocial.Sor(c.ad, "Buralarda " + c.meslek + " deyince beni gösterirler. Uğra yine.", ("Uğrarım", null)))); else o.Add(("Görüşürüz", null)); NHSocial.Sor(c.ad + (ilk ? "" : ", " + c.meslek), s, o.ToArray());
        }
        /// <summary>Dedikodu: oyundaki gerçek duruma göre işe yarar bilgi.</summary>
        private string Haber(Kisi c)
        {
            string ce = NHBolge.HaritaAlt(Kod(c)); switch ((c.kez + c.no) % 5) { case 0: if (ce.Length > 0) return ce + " bu semtin köşelerini tutmuş. Nöbetçilerini üç dört kez dağıtan olursa reisleri de ortaya çıkar."; return "Semt sakin. Sakinlik de haber artık."; case 1: { List<NHOda.Kapi> l = NHOda.Kapilar(); Vector2 p = new Vector2(c.p.x, c.p.z); NHOda.Kapi en = null; float u = 1e9f; foreach (NHOda.Kapi k in l) { float q = (k.p - p).sqrMagnitude; if (k.ad != null && k.ad.Length > 0 && q < u && q > 900) { u = q; en = k; } } return en == null ? "Pek bir şey yok." : en.ad + " açık, gitmediysen bir uğra. " + Mathf.RoundToInt(Mathf.Sqrt(u) / 10) * 10 + " metre ötede."; } case 2: return NHBolge.Serbest > 7 ? "Çetelerden kurtulan semt sayısı " + NHBolge.Serbest + " oldu. Adını duyan da oldu, haberin olsun." : "Çeteler semtleri paylaşmış, haritaya baksan renk renk."; case 3: { Kisi b = hepsi[(c.no * 7 + 5) % hepsi.Count]; return b.kez > 0 ? b.ad + " seni sordu geçen gün. İyi sordu, merak etme." : b.semt + " tarafında " + b.ad + " vardır, " + b.meslek + ". Selamımı söyle."; } default: return "Metro girişindeki direkten taksi çağırabiliyorsun artık. Yolda el kaldırınca da duruyorlar, bazen."; }
        }
        // Test
        public static int Say => me == null ? 0 : me.hepsi.Count; public static string Kontrol() { if (me == null) return "yok"; me.butce = int.MaxValue; int k = 0, ay = 0; string kotu = ""; foreach (Kisi c in me.hepsi) { if (!me.Yerlestir(c)) { kotu += c.semt + " "; continue; } k++; if (c.yer[0] != c.yer[1] && c.yer[1] != c.yer[2]) ay++; } return k + " yerleşti, üç ayrı yeri olan " + ay + " " + kotu; } public static Vector3 YerOf(int no, int k) { me.Yerlestir(me.hepsi[no]); return me.hepsi[no].yer[k]; } public static string Hal(int no) { Kisi c = me.hepsi[no]; return c.ad + " " + (c.h == null ? "görünmüyor" : "yerinde " + c.hedef + (c.yol != null ? " yürüyor" : "") + " " + (c.p - c.yer[Mathf.Max(0, c.hedef)]).magnitude.ToString("0.0") + " m") + " bağ " + c.bag + " kez " + c.kez; } public static void TestKonus(int no) { me.Ac(me.hepsi[no]); }
        private void OnDestroy() { if (me == this) me = null; }
    }
}
