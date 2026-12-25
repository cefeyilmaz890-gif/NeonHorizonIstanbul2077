using System.Collections.Generic;
using UnityEngine;

namespace NeonHorizon
{
    /// <summary>Ana hikâye ve soygunlar. Bölümler Metin/hikaye.txt ve Metin/soygun.txt içinde, satır satır adım olarak durur; bu sınıf adımları sırayla oynatır.
    /// Adımlar: git, kat, is, disari, cete, kac, surus, ekip, para, itibar, mesaj, bilgi; "Kim: söz" konuşma, "? söz => bayrak" seçenek, "[bayrak]" ve "[!bayrak]" koşul.</summary>
    public class NHHikaye : MonoBehaviour
    {
        public class Bolum { public string no, ad; public bool soygun; public List<string> satir = new List<string>(); }
        private static List<Bolum> hepsi; private static NHHikaye me; private NHPlayer pl; private NHHud hud; private NHMap map; private Transform isaret, kok;
        private Bolum su; private int i; private string cmd = "", yazi = ""; private float sure, sureTam, bekle, t; private Vector3 hedef; private bool hedefVar, sordu; private NHHumanoid kisi; private string kisiAd = ""; private NHLootFight.Squad cete; private NHOda.Kapi kapi; private int katNo; private char kat; private readonly HashSet<string> yeni = new HashSet<string>(); private float sonrakiMesaj = 75; private static readonly Dictionary<string, float> soygunZaman = new Dictionary<string, float>();
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] private static void Sifirla() { me = null; hepsi = null; soygunZaman.Clear(); }
        private int kareJ = -1; public static bool Var => me != null && (me.su != null || me.kareJ == Time.frameCount); public static string Adim => me == null || me.su == null ? "" : me.su.no + ":" + me.i + " " + me.cmd + " " + me.yazi; public static Vector3 Hedef => me.hedef; public static string Komut => me.cmd; public static string KisiAd => me.kisiAd;
        public static (NHOda.Kapi k, int no, char kat) KatHedef => (me.kapi, me.katNo, me.kat); public static NHLootFight.Squad Cete => me.cete;

        public static void Kur(Transform k, NHPlayer p, NHHud h, NHMap m)
        {
            me = new GameObject("Hikaye").AddComponent<NHHikaye>(); me.transform.SetParent(k, false); me.pl = p; me.hud = h; me.map = m; me.kok = me.transform;
            NHMeshBuilder b = new NHMeshBuilder(); b.Cylinder(NHMat.Neon, new Vector3(0, .02f, 0), .8f, .8f, .02f, 28, NHCol.Magenta); b.Cylinder(NHMat.Neon, new Vector3(0, .02f, 0), .035f, .012f, 7, 8, NHCol.Magenta); me.isaret = b.ToObject("Isaret", me.transform, false).transform; me.isaret.gameObject.SetActive(false); Hepsi();
        }
        public static List<Bolum> Hepsi()
        {
            if (hepsi != null) return hepsi; hepsi = new List<Bolum>(); foreach (string f in new[] { "hikaye", "soygun" }) { TextAsset a = Resources.Load<TextAsset>("NeonHorizon/Metin/" + f); if (a == null) continue; Bolum b = null; foreach (string s0 in a.text.Split('\n')) { string s = s0.Trim(); if (s.Length == 0) continue; if (s[0] == '#') { string[] q = s.Substring(1).Split('|'); b = new Bolum { no = q[0].Trim(), ad = q[1].Trim(), soygun = f == "soygun" }; hepsi.Add(b); } else b?.satir.Add(s); } }
            return hepsi;
        }
        private static Bolum Siradaki() { foreach (Bolum b in Hepsi()) if (!b.soygun && !NHSave.GorevBitti("HK:" + b.no)) return b; return null; }
        /// <summary>İş menüsüne eklenecek satırlar.</summary>
        public static void Ilan(List<(string, System.Action)> o)
        {
            if (me == null) return; Bolum b = Siradaki(); if (b != null) o.Insert(0, ("HİKÂYE " + b.no + ": " + b.ad, () => me.Basla(b))); if (NHSave.GorevBitti("HK:2")) o.Insert(b != null ? 1 : 0, ("Soygunlar", () => { List<(string, System.Action)> sl = new List<(string, System.Action)>(); me.Soygunlar(sl); sl.Add(("Vazgeç", null)); NHSocial.Sor("Soygun masası", "Hangi iş?", sl.ToArray()); })); }
        private void Soygunlar(List<(string, System.Action)> o)
        {
            foreach (Bolum s in Hepsi()) { if (!s.soygun) continue; Bolum q = s; float kalan = soygunZaman.TryGetValue(s.no, out float z) ? z + 1500 - Time.time : 0; o.Add((s.ad + (kalan > 0 ? "  (ortalık " + Mathf.CeilToInt(kalan / 60) + " dk sonra soğur)" : ""), () => { if (kalan > 0) NHHud.Toast("Daha çok erken, herkes tetikte."); else me.Basla(q); })); }
        }
        public static bool BaslaNo(string no) { Bolum b = Hepsi().Find(q => q.no == no); if (me == null || b == null) return false; me.Basla(b); return true; }
        private void Basla(Bolum b) { Birak(null); su = b; i = -1; yeni.Clear(); NHHud.Toast((b.soygun ? "SOYGUN: " : "BÖLÜM " + b.no + ": ") + b.ad); NHSes.Cal("relay_click", .5f, .8f); bekle = 1.2f; Ileri(); }
        public static void Birak(string ne) { if (me == null) return; if (me.su != null && ne != null) NHHud.Toast(ne); me.Temizle(); me.su = null; }
        private void Temizle() { if (kisi != null) Destroy(kisi.gameObject); kisi = null; kisiAd = ""; if (cete != null && !cete.over) cete.Dismiss(); cete = null; if (hedefVar) map.ClearTarget(); hedefVar = false; isaret.gameObject.SetActive(false); cmd = ""; yazi = ""; sure = 0; sordu = false; }
        private bool Bayrak(string s) => yeni.Contains(s) || NHSave.GorevBitti("HB:" + s);
        /// <summary>Baştaki [bayrak] koşullarını soyar; koşul tutmuyorsa false.</summary>
        private bool Kosul(ref string s) { bool ok = true; while (s.Length > 0 && s[0] == '[') { int k = s.IndexOf(']'); string f = s.Substring(1, k - 1); s = s.Substring(k + 1).Trim(); if (f[0] == '!') ok &= !Bayrak(f.Substring(1)); else ok &= Bayrak(f); } return ok; }

        // ------------------------------------------------------------ ADIMLAR
        private void Ileri()
        {
            for (int guard = 0; guard < 80 && su != null; guard++)
            {
                i++; if (i >= su.satir.Count) { Bitir(); return; } string s = su.satir[i]; if (!Kosul(ref s) || s[0] == '?') continue;
                int iki = s.IndexOf(": ", System.StringComparison.Ordinal), bos = s.IndexOf(' '); string k = bos < 0 ? s : s.Substring(0, bos);
                switch (k)
                {
                    case "git": case "kat": case "is": case "disari": case "cete": case "kac": case "surus": break;
                    case "para": { long v = long.Parse(s.Substring(5)); NHSave.Earn(v); NHHud.Toast("Kazanç: " + NHSave.TL(v)); continue; }
                    case "itibar": for (int d = 0; d < NHMapData.Districts.Length; d++) NHSave.Rep(d, int.Parse(s.Substring(7)) / 5); continue;
                    case "mesaj": { string[] q = s.Substring(6).Split('|'); NHTelefon.Mesaj(q[0].Trim(), q[1].Trim()); continue; }
                    case "bilgi": NHSocial.Sor("Not", s.Substring(6), ("Devam", null)); cmd = "soz"; sordu = true; return;
                    case "ekip": if (!NHLootFight.EkipVar) NHLootFight.EkipCagir(int.Parse(s.Substring(5, 1))); NHHud.Toast("Ekip yanında. Emir için Y."); continue;
                    case "son_yazi": SonYazi(); return;
                    default: if (iki > 0) { Konus(s.Substring(0, iki), s.Substring(iki + 2)); return; } Debug.LogWarning("[Hikaye] anlaşılmadı: " + s); continue;
                }
                Kisikaldir(); string[] p = s.Split('|'); string[] a = p[0].Trim().Split(new[] { ' ' }, 3); yazi = p.Length > 1 ? p[1].Trim() : ""; cmd = k; t = 0; hedefVar = false; map.ClearTarget(); isaret.gameObject.SetActive(false);
                switch (k)
                {
                    case "git": if (!Yer(p[0].Trim().Substring(4), p.Length > 2 ? p[2].Trim() : "")) { Birak("Buluşma yeri bulunamadı"); return; } break;
                    case "surus": sure = sureTam = float.Parse(a[1]); if (!Yer(p[0].Trim().Substring(a[0].Length + a[1].Length + 2), "")) { Birak("Yer bulunamadı"); return; } break;
                    case "kat": katNo = int.Parse(a[1]); kat = a[2][0]; NHSirket.Kart.Add(katNo); kapi = NHOda.Kapilar().Find(q => q.tur == NHOda.Tur.Sirket && q.no == katNo); Isaret(new Vector3(kapi.p.x, NHWorld.SurfaceY(kapi.p.x, kapi.p.y), kapi.p.y)); isaret.gameObject.SetActive(!NHOda.Icerde); break;
                    case "is": sure = sureTam = float.Parse(a[1]); { Vector3 n = Nokta(3.5f, 8); hedef = n; hedefVar = true; isaret.position = n; isaret.gameObject.SetActive(true); } break;
                    case "cete": { Vector3 n = Nokta(NHOda.Icerde ? 6 : 13, NHOda.Icerde ? 11 : 20); cete = NHLootFight.Spawn(n, int.Parse(a[1]), NHTaraf.Cete, int.Parse(a[2]), true, true, NHOda.Icerde ? 2.5f : 4); if (cete == null) continue; hedef = n; break; }
                    case "kac": NHPolis.Ara(int.Parse(a[1]), "Hakkında ihbar var"); break;
                }
                if (yazi.Length > 0) NHHud.Toast(yazi); return;
            }
        }
        private void Isaret(Vector3 p) { hedef = p; hedefVar = true; isaret.position = p; isaret.gameObject.SetActive(true); map.SetTarget(new Vector2(p.x, p.z)); }
        private void Kisikaldir() { if (kisi != null) { Destroy(kisi.gameObject, 14); kisi = null; kisiAd = ""; } }
        private bool Yer(string s, string kim)
        {
            kapi = null; if (s.StartsWith("kapi:")) { string ad = s.Substring(5).Trim(); kapi = NHOda.Kapilar().Find(q => q.ad == ad); if (kapi == null) return false; Isaret(new Vector3(kapi.p.x, NHWorld.SurfaceY(kapi.p.x, kapi.p.y), kapi.p.y)); return true; }
            string semt = s.Substring(5).Trim(); if (!NHGorev.SemtYeri(semt, 31 + su.no[0] * 7 + su.no.Length * 13 + i, out Vector3 p, out float yaw)) return false; Isaret(p); if (kim.Length == 0) return true; kisiAd = kim; kisi = kim == "Defne" || kim == "Kerem" || kim == "Lara" ? NHRig.Make(kim, kok) : null; if (kisi == null) kisi = NHModels.MakeHuman(kim == "Yasli" ? 5 : kim == "Cirak" ? 3 : kim == "Isci" ? 9 : 8, kok); kisi.transform.SetPositionAndRotation(p, Quaternion.Euler(0, yaw, 0)); Vector3 f = Quaternion.Euler(0, yaw, 0) * Vector3.forward; isaret.position = p + f * 2; hedef = p + f * 1.2f; return true;
        }
        /// <summary>Oyuncunun çevresinde, arada duvar olmayan, üstünde durulabilen bir nokta.</summary>
        private Vector3 Nokta(float az, float cok)
        {
            Vector3 p = pl.WorldPos, en = p; float enU = 0; float a0 = Random.Range(0, 360f); for (int k = 0; k < 24; k++) { Vector3 d = Quaternion.Euler(0, a0 + k * 137.5f, 0) * Vector3.forward; float u = Mathf.Lerp(az, cok, (k * 7 % 24) / 24f); if (Physics.SphereCast(p + Vector3.up * 1.1f, .3f, d, out RaycastHit h, u + .5f, ~(1 << 2), QueryTriggerInteraction.Ignore)) u = h.distance - .8f; if (u <= enU) continue; Vector3 q = p + d * u; if (!Physics.Raycast(q + Vector3.up * 1.1f, Vector3.down, out RaycastHit z, 3, ~(1 << 2), QueryTriggerInteraction.Ignore) || !NHOda.Icerde && NHWorld.IsWater(q.x, q.z)) continue; en = z.point; enU = u; if (u >= az) break; } return en;
        }
        private void Konus(string kim, string soz)
        {
            List<(string, System.Action)> o = new List<(string, System.Action)>(); for (int k = i + 1; k < su.satir.Count; k++) { string s = su.satir[k]; bool ok = Kosul(ref s); if (s.Length == 0 || s[0] != '?') break; if (!ok) continue; int e = s.IndexOf("=>", System.StringComparison.Ordinal); string y = (e < 0 ? s.Substring(1) : s.Substring(1, e - 1)).Trim(), f = e < 0 ? "" : s.Substring(e + 2).Trim(); o.Add((y, () => { if (f.Length > 0) yeni.Add(f); })); }
            if (o.Count == 0) o.Add(("Devam", null)); NHSocial.Sor(kim, soz, o.ToArray()); cmd = "soz"; sordu = true;
        }
        private void Bitir()
        {
            Bolum b = su; foreach (string f in yeni) if (!b.soygun) NHSave.GorevBit("HB:" + f); if (b.soygun) { soygunZaman[b.no] = Time.time; NHGelisim.Kazan(NHDal.Kavga, 40); NHGelisim.Kazan(NHDal.Teknik, 40); } else NHSave.GorevBit("HK:" + b.no); Kisikaldir(); Temizle(); su = null; sonrakiMesaj = 240; NHAudio.Play(NHAudio.Sfx.Arrive, .8f); NHHud.Toast(b.soygun ? b.ad + ": iş tamam" : "Bölüm bitti: " + b.ad);
        }

        private void Update()
        {
            float dt = Mathf.Min(Time.deltaTime, .1f); if (dt <= 0 || !NHWorld.Ready || pl == null) return;
            if (su == null) { if (sonrakiMesaj > 0 && !NHOda.Icerde && (sonrakiMesaj -= dt) <= 0) { Bolum b = Siradaki(); if (b != null && NHPolis.Yildiz == 0) NHHud.Toast((b.no == "1" ? "Defne seni arıyor. " : "Hikâye devam ediyor: " + b.ad + ". ") + "Başlamak için yürürken J"); else if (b != null) sonrakiMesaj = 60; } return; }
            if (bekle > 0) { bekle -= dt; return; } if (cmd == "soz") { if (isaret.gameObject.activeSelf) isaret.gameObject.SetActive(false); if (sordu && !NHSocial.SozAcik) { sordu = false; Ileri(); } return; }
            if (pl.Frozen) return; if (NHInput.Down(NHKey.J)) { kareJ = Time.frameCount; Birak(su.soygun ? "Soygun bırakıldı" : "Bölüm bırakıldı, J ile yeniden başlatabilirsin"); return; } t += dt; Vector3 p = pl.WorldPos; float u = new Vector2(p.x - hedef.x, p.z - hedef.z).magnitude; NHOda.Kapi ic = NHOda.Simdi;
            if (kisi != null) { Vector3 d = p - kisi.transform.position; d.y = 0; if (d.sqrMagnitude < 100 && d.sqrMagnitude > .2f) kisi.transform.rotation = Quaternion.RotateTowards(kisi.transform.rotation, Quaternion.LookRotation(d), 160 * dt); }
            switch (cmd)
            {
                case "git": if (kapi != null ? ic != null && ic.ad == kapi.ad || kapi.tur == NHOda.Tur.Sirket && ic == null && u < 5 : ic == null && pl.Vehicle == null && u < 3 && pl.SpeedKmh < 14) Ileri(); break;
                case "surus": sure -= dt; if (ic == null && u < 14) { sure = 0; Ileri(); } else if (sure <= 0) { NHHud.Toast("Geç kaldın. Bir daha deniyoruz, bu sefer kestirmeden."); sure = sureTam = sureTam * 1.1f; } break;
                case "kat": isaret.gameObject.SetActive(ic == null); if (ic != null && ic.tur == NHOda.Tur.Sirket && ic.no == katNo && ic.esya == kat && t > .5f) Ileri(); break;
                case "is": if (u < 2.2f && pl.Vehicle == null && Mathf.Abs(p.y - hedef.y) < 2.5f) { sure -= dt; if ((int)(sure * 1.4f) != (int)((sure + dt) * 1.4f)) NHSes.Cal("relay_click", .12f, 1.5f); if (sure <= 0) { sure = 0; NHSes.Cal("relay_click", .5f); Ileri(); } } break;
                case "disari": if (ic == null) Ileri(); break;
                case "cete": if (cete == null || cete.over) { cete = null; Ileri(); } break;
                case "kac": if (t > 3 && NHPolis.Yildiz == 0) Ileri(); break;
            }
        }
        private static readonly string[] SonAd = { "son_yayin", "son_sessiz", "son_satis", "son_ev" }; private float son = -1;
        private void SonYazi() { son = 0; cmd = "son"; pl.Frozen = true; }
        private void OnGUI()
        {
            if (hud == null || !hud.done || Event.current.type != EventType.Repaint || su == null) return; hud.Styles(); float k = Screen.height / 1080f; Matrix4x4 m0 = GUI.matrix; GUI.matrix = Matrix4x4.Scale(new Vector3(k, k, 1)); float W = Screen.width / k;
            if (son >= 0)
            {
                son += Time.unscaledDeltaTime; int n = 0; for (int q = 0; q < 4; q++) if (Bayrak(SonAd[q])) n = q; hud.Box(new Rect(0, 0, W, 1080), new Color(.01f, .008f, .03f, Mathf.Clamp01(son / 2) * .93f)); GUIStyle o = new GUIStyle(hud.Big) { alignment = TextAnchor.MiddleCenter, fontSize = 62 }, c = new GUIStyle(hud.Mid) { alignment = TextAnchor.UpperCenter, wordWrap = true, fontSize = 30 }; float g = Mathf.Clamp01(son - 1.5f), g2 = Mathf.Clamp01(son - 3.5f), g3 = Mathf.Clamp01(son - 6);
                hud.Text(new Rect(0, 330, W, 100), new[] { "BÜTÜN KANALLAR AÇIK", "DENİZ DÜZ", "SATILIK SESSİZLİK", "EVE DÖNEN SES" }[n], o, new Color(1, .25f, .7f, g)); hud.Text(new Rect(W / 2 - 480, 470, 960, 200), new[] { "İki yüz on iki isim okundu. Şehir o sabah işe geç kaldı ve kimse özür dilemedi.", "Kimse alkışlamadı. O gece iki yüz on iki kişi yıllar sonra ilk kez kiralık olmayan bir uyku uyudu.", "Hesabındaki sayı uzadı. Kanal on altı o günden beri yalnızca cızırtı.", "Cızırtı'nın tezgâhında eski bir telsiz var. Her sabah altıda hava durumunu veriyor, kimse prize takmadı." }[n], c, new Color(.9f, .95f, 1, g2)); hud.Text(new Rect(0, 760, W, 110), "Neon Horizon: Düz Deniz\nŞehir seninle devam ediyor.", c, new Color(.4f, .9f, 1, g3)); GUI.matrix = m0; if (son > 13) { son = -1; pl.Frozen = false; Ileri(); } return;
            }
            if (hud.hidden || hud.MapOpen || NHTelefon.Acik || NHLootSystem.Open || NHSiberSistem.Acik || cmd == "soz" || NHSocial.SozAcik) { GUI.matrix = m0; return; }
            float m = hedefVar ? new Vector2(hedef.x - pl.WorldPos.x, hedef.z - pl.WorldPos.z).magnitude : 0; bool isde = cmd == "is" && m < 2.2f; Color r = NHHud.Mg; string b = cmd == "surus" ? "Kalan " + sure.ToString("0") + " sn    " + m.ToString("0") + " m" : cmd == "is" ? isde ? "Bekle  %" + (100 * (1 - sure / sureTam)).ToString("0") : "İşarete yaklaş    " + m.ToString("0") + " m" : cmd == "cete" ? "Kalan " + (cete == null ? 0 : cete.Active) : cmd == "kac" ? "Görüş alanından çık" : cmd == "kat" && NHOda.Icerde ? "Asansörü kullan" : hedefVar ? m.ToString("0") + " m" : ""; if (cmd == "surus" && sure < 25) r = new Color(1, .3f, .3f);
            Rect kq = new Rect(28, 690, 560, 84); hud.Box(kq, new Color(.02f, .015f, .05f, .82f)); hud.Box(new Rect(kq.x, kq.y, 4, kq.height), r); hud.Text(new Rect(kq.x + 20, kq.y + 8, 530, 34), yazi, hud.Mid, Color.white); hud.Text(new Rect(kq.x + 20, kq.y + 44, 420, 28), b, hud.Small, r); hud.Text(new Rect(kq.xMax - 90, kq.y + 44, 80, 28), "J bırak", hud.Small, new Color(.6f, .65f, .8f)); if (isde) hud.Box(new Rect(kq.x, kq.yMax - 5, kq.width * (1 - sure / sureTam), 5), NHHud.Ye); GUI.matrix = m0;
        }
        private void OnDestroy() { if (me == this) me = null; }
    }
}
