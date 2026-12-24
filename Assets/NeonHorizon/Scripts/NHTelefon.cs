using System;
using System.Collections.Generic;
using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace NeonHorizon
{
    /// <summary>
    /// Telefon: mesajlar (zamanla gelen, cevap seçmeli), rehber ve aramalar, haberler, banka, harita kısayolu; oyunu durdurmayan bildirimler.
    /// Oynanış yalnız alttaki statik yöntemleri çağırır: Olay, Mesaj, KonusmaBaslat, Haber, HaberYayinla, Bildir, Dekont, GelenArama.
    /// </summary>
    public class NHTelefon : MonoBehaviour
    {
        // ------------------------------------------------------------ GENEL API
        private static NHTelefon ben; private static int kapandi = -1; public static bool Kirli;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] private static void Sifirla() { ben = null; kapandi = -1; Kirli = false; }
        public static bool Acik => ben != null && ben.acik; /// <summary>Açık ya da bu karede kapandı: oyun tuşları (Esc, T, R...) işlenmesin.</summary>
        public static bool Mesgul => ben != null && (ben.acik || kapandi == Time.frameCount);
        public static int Okunmamis { get { if (ben == null) return 0; int n = 0; for (int i = 0; i < ben.v.sohbet.Count; i++) n += ben.v.sohbet[i].yeni; return n; } }
        /// <summary>Telefonu açar; çalıyorsa aramayı cevaplar. Kurulu değilse false.</summary>
        public static bool Ac() { if (ben == null) return false; if (!ben.acik && kapandi != Time.frameCount) ben.Tus(); return true; }
        /// <summary>
        /// Oynanış olayı. Hazır içerikli kimlikler: siddet, araba, silah, zengin, balik, hastane, efsane, kesinti (mesaj); siddet, kesinti, kaza, balik, soygun, konvoy, efsane (haber).
        /// Diyalog koşullarında "olay_kimlik" sayacı olarak da görünür. Aynı olay 60 saniyede bir sayılır.
        /// </summary>
        public static void Olay(string id) => ben?.OlayIsle(id);
        /// <summary>Tek yönlü mesaj. Para, görev, uyarı gibi hazır diyaloğu olmayan durumlar için.</summary>
        public static void Mesaj(string kisi, string metin) { if (ben != null) ben.Al(ben.Bul(kisi), kisi, metin, true); }
        /// <summary>Diyalog grafiğindeki bir düğümü mesaj olarak başlatır; cevap seçenekleri telefonda çıkar.</summary>
        public static bool KonusmaBaslat(string dugum, float gecikme = 2) { NHDugum d = NHDefne.Graf.Bul(dugum); if (ben == null || d == null) return false; ben.Sirala(d, gecikme); return true; }
        public static void Haber(string kaynak, string baslik, string metin) => ben?.HaberEkle(kaynak, baslik, metin);
        /// <summary>NHTelefonMetin.Haberler içindeki bir haberi kimliğiyle yayınlar.</summary>
        public static bool HaberYayinla(string id) { if (ben == null) return false; for (int i = 0; i < ben.havuz.Count; i++) if (ben.havuz[i].id == id) { ben.Yayinla(ben.havuz[i]); return true; } return false; }
        public static void Bildir(string baslik, string metin) => ben?.Bildirim(baslik, metin, null);
        /// <summary>Sıradaki para hareketine banka ekranında ad verir. Ödemeden hemen önce çağır.</summary>
        public static void Dekont(string aciklama) { if (ben != null) ben.dekont = aciklama; }
        /// <summary>Telefonu çaldırır; oyuncu açarsa düğüm konuşma ekranında oynar, açmazsa cevapsız düşer.</summary>
        public static bool GelenArama(string dugum) { NHDugum d = NHDefne.Graf.Bul(dugum); if (ben == null || d == null || ben.calan != null) return false; ben.calan = d; ben.calT = 14; ben.zilT = 0; ben.calB = new GUIContent(d.Kisi + " arıyor"); return true; }

        // ------------------------------------------------------------ KAYIT
        [Serializable] private class Msj { public string kim = "", metin = ""; public bool benden; [NonSerialized] public GUIContent c; [NonSerialized] public float h; }
        [Serializable] private class Kutu { public string kisi = ""; public List<Msj> m = new List<Msj>(); public int yeni; public string akis = ""; public List<string> kuyruk = new List<string>(); [NonSerialized] public NHAkis a; [NonSerialized] public float t; public bool bekle; }
        [Serializable] private class Hbr { public string kaynak = "", baslik = "", metin = "", saat = ""; }
        [Serializable] private class Har { public string ad = "", saat = ""; public long tutar; }
        [Serializable] private class Veri { public List<Kutu> sohbet = new List<Kutu>(); public List<Hbr> haber = new List<Hbr>(); public List<Har> hareket = new List<Har>(); public List<string> yayin = new List<string>(); public int yeniHaber; }
        private Veri v = new Veri();
        public static string Kaydet() { if (ben == null) return ""; foreach (Kutu k in ben.v.sohbet) k.akis = k.a != null ? k.a.Kaydet() : ""; return JsonUtility.ToJson(ben.v); }
        public static void Yukle(string s)
        {
            if (ben == null) return; Veri y = null; if (!string.IsNullOrEmpty(s)) try { y = JsonUtility.FromJson<Veri>(s); } catch (ArgumentException) { } ben.v = y ?? new Veri(); foreach (Kutu k in ben.v.sohbet) if (!string.IsNullOrEmpty(k.akis)) { k.a = NHDefne.Akis(); if (!k.a.Surdur(k.akis)) { k.a = null; k.bekle = false; } k.t = 3; }
            ben.para = NHSave.Money; ben.arabaN = NHSave.Cars.Count; ben.silahN = NHSave.Guns; ben.kirliEkran = true; Kirli = false;
        }

        // ------------------------------------------------------------ KURULUM VE DÖNGÜ
        private sealed class Hvz { public string id, kaynak, baslik, metin, olay; public NHKosul k; }
        private struct Bld { public GUIContent b, m; public string kisi; }
        private NHPlayer player; private NHHud hud; private NHAtmosphere atmo; private NHMap map; private NHSocial social; private readonly List<Hvz> havuz = new List<Hvz>(); private readonly List<Bld> bildirim = new List<Bld>(); private readonly Dictionary<string, float> olayT = new Dictionary<string, float>();
        private float bilT, smsT = 45, haberT = 25, araT = 320, saniyeT, calT, zilT; private NHDugum calan; private GUIContent calB; private long para; private int arabaN, silahN, acildi = -1; private string dekont;
        public static void Kur(Transform kok, NHPlayer p, NHHud h, NHAtmosphere a, NHMap m, NHSocial s)
        {
            NHTelefon t = kok.gameObject.AddComponent<NHTelefon>(); t.useGUILayout = false; t.player = p; t.hud = h; t.atmo = a; t.map = m; t.social = s; ben = t;
            foreach (string l in NHTelefonMetin.Haberler.Split('\n')) { string[] q = l.Trim().Split('|'); if (q.Length != 6) { if (l.Trim().Length > 0) Debug.LogWarning("[Telefon] Haber satırı bozuk: " + l); continue; } t.havuz.Add(new Hvz { id = q[0], kaynak = q[1], baslik = q[2], metin = q[3], k = q[4].Length > 0 ? NHKosul.Oku(q[4].Replace('/', '|'), Debug.LogWarning) : null, olay = q[5] }); }
        }
        private void OnDestroy() { if (ben == this) ben = null; }
        private bool Oyunda => hud != null && hud.done && !hud.hidden && !hud.MapOpen;

        private void Update()
        {
            if (!Oyunda) return; float dt = Time.deltaTime; if (dt <= 0) return; bool rahat = !social.Open;
            for (int i = 0; i < v.sohbet.Count; i++) Yurut(v.sohbet[i], dt);
            if ((saniyeT -= dt) < 0) { saniyeT = 1; Yokla(); }
            if (rahat) { if ((smsT -= dt) < 0) { smsT = UnityEngine.Random.Range(110f, 220f); NHDugum d = NHDefne.Graf.Giris("sms", NHDefne.Bag, NHDefne.Durum, true); if (d != null) Sirala(d, 1); } if ((haberT -= dt) < 0) { haberT = UnityEngine.Random.Range(150f, 280f); string mh = UnityEngine.Random.value < .5f ? NHMetin.Sec("haber") : null; int mi = mh == null ? -1 : mh.IndexOf(": "); if (mi > 0) HaberEkle("Mahalle Postası", mh.Substring(0, mi), mh.Substring(mi + 2)); else HaberSec(""); } if (!acik && calan == null && (araT -= dt) < 0) { araT = UnityEngine.Random.Range(420f, 800f); NHDugum d = NHDefne.Graf.Giris("gelen", NHDefne.Bag, NHDefne.Durum, true); if (d != null) GelenArama(d.id); } }
            if (calan != null) { if ((zilT -= dt) < 0 && rahat) { zilT = 1.6f; NHAudio.Play(NHAudio.Sfx.Click, .5f, 1.9f); } if (rahat && (calT -= dt) < 0) { string k = calan.Kisi; NHDefne.Durum.Gor(calan.id); calan = null; Al(Bul(k), k, "Cevapsız arama", true); } }
            if (bildirim.Count > 0 && (bilT -= dt) < 0) { bildirim.RemoveAt(0); bilT = 5; }
            if (acik) { hud.Cool(dt); if (acildi != Time.frameCount) Gezin(dt); }
        }
        /// <summary>Kendi kendine görebildiği olaylar: para hareketi, yeni araba, yeni silah.</summary>
        private void Yokla()
        {
            long p = NHSave.Money; if (p != para) { long f = p - para; para = p; v.hareket.Insert(0, new Har { ad = dekont ?? (f > 0 ? "Gelen para" : "Harcama") + ", " + NHWorld.DistrictName(player.WorldPos), saat = atmo.Clock, tutar = f }); if (v.hareket.Count > 30) v.hareket.RemoveAt(30); dekont = null; Kirli = true; kirliEkran = true; if (f >= 250000) Olay("zengin"); }
            if (NHSave.Cars.Count != arabaN) { if (NHSave.Cars.Count > arabaN) Olay("araba"); arabaN = NHSave.Cars.Count; } if (NHSave.Guns != silahN) { silahN = NHSave.Guns; Olay("silah"); }
        }
        private void OlayIsle(string id)
        {
            if (olayT.TryGetValue(id, out float t) && Time.time - t < 60) return; olayT[id] = Time.time; string g = "olay_" + id; NHDefne.Durum.Yaz(g, NHDefne.Durum.Al(g) + 1); NHDugum d = NHDefne.Graf.Giris(g, NHDefne.Bag, NHDefne.Durum); if (d != null) Sirala(d, UnityEngine.Random.Range(8f, 18f)); HaberSec(id);
        }

        // ------------------------------------------------------------ MESAJ AKIŞI
        private Kutu Bul(string kisi) { for (int i = 0; i < v.sohbet.Count; i++) if (v.sohbet[i].kisi == kisi) return v.sohbet[i]; Kutu k = new Kutu { kisi = kisi }; v.sohbet.Add(k); return k; }
        private void Sirala(NHDugum d, float gecikme) { Kutu k = Bul(d.Kisi); if (k.a != null) { if (k.kuyruk.Count < 4 && !k.kuyruk.Contains(d.id)) k.kuyruk.Add(d.id); } else { k.a = NHDefne.Akis().Basla(d); k.t = gecikme; k.bekle = false; } Kirli = true; }
        private void Yurut(Kutu k, float dt)
        {
            if (k.a == null) { if (k.kuyruk.Count > 0) { NHDugum d = NHDefne.Graf.Bul(k.kuyruk[0]); k.kuyruk.RemoveAt(0); if (d != null) Sirala(d, 10); } return; }
            if (k.bekle || (k.t -= dt) > 0) return; string kim = k.a.Kim; if (kim == "Ceyhun") Ekle(k, new Msj { kim = kim, metin = k.a.Metin, benden = true }); else Al(k, kim, k.a.Metin, k.yeni == 0);
            if (k.a.SecimVar) { k.bekle = true; kirliEkran = true; return; } k.a.Ilerle(); Sonraki(k);
        }
        private void Sonraki(Kutu k) { if (k.a.Bitti) k.a = null; else k.t = Mathf.Clamp(.9f + k.a.Metin.Length * .035f, 1.2f, 4.5f); k.bekle = false; kirliEkran = true; Kirli = true; }
        private void Cevapla(Kutu k, int i) { if (k.a == null || !k.bekle || i >= k.a.Secenekler.Count) return; string s = k.a.Secenekler[i].metin; if (!k.a.Sec(i)) return; Ekle(k, new Msj { kim = "Ceyhun", metin = s, benden = true }); Sonraki(k); sel = 0; }
        private void Al(Kutu k, string kim, string metin, bool bildir) { Ekle(k, new Msj { kim = kim, metin = metin }); if (acik && ekran == Ekran.Sohbet && acikKutu == k) return; k.yeni++; if (bildir) Bildirim(k.kisi == kim || kim == "" ? k.kisi : k.kisi + ": " + kim, metin, k.kisi); }
        private void Ekle(Kutu k, Msj m) { k.m.Add(m); if (k.m.Count > 60) k.m.RemoveAt(0); v.sohbet.Remove(k); v.sohbet.Insert(0, k); kaydir = 0; kirliEkran = true; Kirli = true; }

        // ------------------------------------------------------------ HABER VE BİLDİRİM
        private void HaberSec(string olay)
        {
            int n = 0; Hvz s = null; for (int i = 0; i < havuz.Count; i++) { Hvz h = havuz[i]; if (h.olay != olay || v.yayin.Contains(h.id) || h.k != null && !h.k.Tut(NHDefne.Bag)) continue; if (UnityEngine.Random.Range(0, ++n) == 0) s = h; }
            if (s != null) Yayinla(s); else if (olay == "" && v.yayin.Count > 20) v.yayin.RemoveRange(0, 10); else if (olay != "") for (int i = 0; i < havuz.Count; i++) if (havuz[i].olay == olay) v.yayin.Remove(havuz[i].id);
        }
        private void Yayinla(Hvz h) { if (!v.yayin.Contains(h.id)) v.yayin.Add(h.id); HaberEkle(h.kaynak, h.baslik, h.metin); }
        private void HaberEkle(string kaynak, string baslik, string metin) { v.haber.Insert(0, new Hbr { kaynak = kaynak, baslik = baslik, metin = metin, saat = atmo.Clock }); if (v.haber.Count > 25) v.haber.RemoveAt(25); v.yeniHaber++; Kirli = true; kirliEkran = true; Bildirim(kaynak, baslik, "#haber"); }
        private void Bildirim(string b, string m, string kisi) { if (bildirim.Count == 0) { bilT = 5; if (!social.Open) { if (!NHSes.Cal("phone_vibrate", .35f)) NHAudio.Play(NHAudio.Sfx.Click, .35f, 1.7f); } } else if (bildirim.Count > 3) bildirim.RemoveAt(1); bildirim.Add(new Bld { b = new GUIContent(b), m = new GUIContent(m.Length > 58 ? m.Substring(0, 56).TrimEnd() + "..." : m), kisi = kisi }); }

        // ------------------------------------------------------------ AÇ / KAPAT / GEZİN
        private enum Ekran { Ana, Mesajlar, Sohbet, Rehber, Kisi, Haberler, Haber, Banka }
        private sealed class Sira { public GUIContent a, b; public string rozet; public Action is_; public Color renk = Color.white; public float h; }
        private bool acik, kirliEkran = true; private Ekran ekran; private Kutu acikKutu; private string kisi = ""; private int sel, haberNo; private float rep, kaydir, kaydirMax; private readonly List<Sira> sira = new List<Sira>();
        private void Tus()
        {
            if (!Oyunda) return; if (calan != null) { NHDugum d = calan; calan = null; NHDefne.Oynat(d.id, true); return; }
            acik = true; acildi = Time.frameCount; player.Frozen = true; NHInput.Lock(false); NHAudio.Play(NHAudio.Sfx.Click, .5f, 1.3f); string k = bildirim.Count > 0 ? bildirim[0].kisi : null; bildirim.Clear(); if (k == "#haber") Git(Ekran.Haberler); else if (k != null) SohbetAc(k); else Git(Ekran.Ana);
        }
        private void Kapat() { if (!acik) return; acik = false; kapandi = Time.frameCount; player.Frozen = false; player.Hush = Time.frameCount; NHInput.Lock(true); }
        private void Git(Ekran e) { ekran = e; sel = 0; kaydir = 0; kirliEkran = true; }
        private void SohbetAc(string k) { acikKutu = Bul(k); acikKutu.yeni = 0; Kirli = true; Git(Ekran.Sohbet); }
        private void Geri() { NHAudio.Play(NHAudio.Sfx.Click, .3f, .9f); switch (ekran) { case Ekran.Ana: Kapat(); break; case Ekran.Sohbet: Git(Ekran.Mesajlar); break; case Ekran.Kisi: Git(Ekran.Rehber); break; case Ekran.Haber: Git(Ekran.Haberler); sel = haberNo; break; default: Git(Ekran.Ana); break; } }
        private void Gezin(float dt)
        {
            if (kirliEkran) Doldur(); bool yuk = false, as_ = false, tamam = NHInput.Down(NHKey.F) || NHInput.Down(NHKey.E) || NHInput.Down(NHKey.Space), geri = NHInput.Down(NHKey.Esc) || NHInput.Down(NHKey.X), kap = NHInput.Down(NHKey.P); float tek = NHInput.Scroll, my = NHInput.Move.y;
#if ENABLE_INPUT_SYSTEM
            Gamepad g = Gamepad.current; if (g != null) { yuk = g.dpad.up.wasPressedThisFrame; as_ = g.dpad.down.wasPressedThisFrame; if (ekran == Ekran.Sohbet || ekran == Ekran.Haber) kaydir += g.rightStick.ReadValue().y * 900 * dt; } Keyboard kb = Keyboard.current; if (kb != null) { tamam |= kb.enterKey.wasPressedThisFrame; geri |= kb.backspaceKey.wasPressedThisFrame; }
#endif
            if (kap) { Kapat(); return; } if (geri) { Geri(); return; }
            rep -= dt; if (Mathf.Abs(my) < .4f) rep = Mathf.Min(rep, 0); else if (rep <= 0 && !yuk && !as_) { rep = .2f; if (my > 0) yuk = true; else as_ = true; }
            if (tek != 0) { if (ekran == Ekran.Sohbet) kaydir += tek * 60; else { yuk |= tek > 0; as_ |= tek < 0; } } kaydir = Mathf.Clamp(kaydir, 0, kaydirMax);
            if (sira.Count == 0) return; if (yuk || as_) { sel = (sel + (yuk ? -1 : 1) + sira.Count) % sira.Count; NHAudio.Play(NHAudio.Sfx.Click, .2f, 1.5f); } int r = NHInput.Digit; if (r > 0 && r <= sira.Count) { sel = r - 1; tamam = true; } if (tamam) Sec(sel);
        }
        private void Sec(int i) { if (i < 0 || i >= sira.Count || sira[i].is_ == null) return; NHAudio.Play(NHAudio.Sfx.Click, .5f); kirliEkran = true; sira[i].is_(); }
        private void Aramak(string k)
        {
            Kapat(); if (k == "Kerem" || k == "Lara") { if (NHDefne.Ara != null) NHDefne.Ara(k); return; } string g = k == "Defne" ? "ara_defne" : k == "Rıza Reis" ? "ara_riza" : "ara_muhtar"; if (!NHDefne.Basla(g, true)) NHHud.Toast(k + " cevap vermiyor");
        }

        // ------------------------------------------------------------ EKRAN İÇERİĞİ (yalnız değişince kurulur)
        private GUIContent baslik = new GUIContent(""), saatC = new GUIContent(""), haberMetin, bakiye; private int saatDk = -1; private float haberH;
        private Sira S(string a, string b, Action i, string r = null) { Sira s = new Sira { a = new GUIContent(a), b = b != null ? new GUIContent(b) : null, is_ = i, rozet = r }; sira.Add(s); return s; }
        private static string Kisa(string s, int n) => s.Length > n ? s.Substring(0, n - 2).TrimEnd() + "..." : s;
        private static string Sayi(int n) => n > 0 ? n.ToString() : null;
        private static string Durumu(int b) => b >= 85 ? "çok yakın" : b >= 60 ? "yakın" : b >= 35 ? "iyi" : b >= 15 ? "mesafeli" : "soğuk";
        private void Doldur()
        {
            kirliEkran = false; sira.Clear(); haberMetin = null; bakiye = null;
            switch (ekran)
            {
                case Ekran.Ana: baslik.text = "Telefon"; S("Mesajlar", v.sohbet.Count > 0 && v.sohbet[0].m.Count > 0 ? Kisa(v.sohbet[0].kisi + ": " + v.sohbet[0].m[v.sohbet[0].m.Count - 1].metin, 40) : "Henüz mesaj yok", () => Git(Ekran.Mesajlar), Sayi(Okunmamis)); S("Rehber", "Ara, konuş, buluş", () => Git(Ekran.Rehber)); S("Haberler", v.haber.Count > 0 ? Kisa(v.haber[0].baslik, 40) : "Şehirde yaprak kımıldamıyor", () => { v.yeniHaber = 0; Git(Ekran.Haberler); }, Sayi(v.yeniHaber)); S("Harita", "Haritayı aç", () => { Kapat(); hud.OpenMap(); }); S("Boğazbank", NHSave.TL(NHSave.Money), () => Git(Ekran.Banka)); S("Kapat", null, Kapat); break;
                case Ekran.Mesajlar: baslik.text = "Mesajlar"; foreach (Kutu k in v.sohbet) { if (k.m.Count == 0) continue; string ad = k.kisi; S(ad, Kisa(k.m[k.m.Count - 1].metin, 40), () => SohbetAc(ad), Sayi(k.yeni)).renk = Renk(ad); } if (sira.Count == 0) S("Henüz mesaj yok", "Birazdan biri yazar, İstanbul burası", null); break;
                case Ekran.Sohbet: baslik.text = acikKutu.kisi; for (int i = Mathf.Max(0, acikKutu.m.Count - 4); i < acikKutu.m.Count; i++) if (acikKutu.m[i].metin.Contains(NHDefne.Dukkan)) { S("Yol tarifi: " + NHDefne.Dukkan, null, () => { NHDefne.HaritadaGoster(); Kapat(); }); break; } if (acikKutu.a != null && acikKutu.bekle) for (int i = 0; i < acikKutu.a.Secenekler.Count; i++) { int n = i; Kutu k = acikKutu; S(k.a.Secenekler[i].Etiket, null, () => Cevapla(k, n)); } break;
                case Ekran.Rehber: baslik.text = "Rehber"; R("Kerem", "Kardeş, " + Durumu(NHSave.Kerem)); R("Lara", "Şehrin sesi, " + Durumu(NHSave.Lara)); if (NHDefne.Durum.Al("def_tanis") != 0) R("Defne", "Cızırtı, " + Durumu(NHDefne.Durum.Al("defne"))); R("Rıza Reis", "Balıkçı İskelesi"); R("Muhtar Şükran", "Muhtarlık"); break;
                case Ekran.Kisi: string c = kisi; baslik.text = c; S("Ara", null, () => Aramak(c)); S("Mesajları aç", null, () => SohbetAc(c)); if (c == "Defne") S("Dükkânı haritada göster", null, () => { NHDefne.HaritadaGoster(); Kapat(); }); if (c == "Rıza Reis") S("İskeleyi haritada göster", null, () => { map.SetTarget(new Vector2(NHLandmarks.FishSpot.x, NHLandmarks.FishSpot.z)); NHHud.Toast("İskele haritada işaretlendi"); Kapat(); }); break;
                case Ekran.Haberler: baslik.text = "Haberler"; for (int i = 0; i < v.haber.Count; i++) { int n = i; Hbr h = v.haber[i]; S(Kisa(h.baslik, 38), h.kaynak + "  " + h.saat, () => { haberNo = n; Git(Ekran.Haber); }); } if (sira.Count == 0) S("Henüz haber yok", "Şehirde yaprak kımıldamıyor", null); break;
                case Ekran.Haber: if (haberNo >= v.haber.Count) { Git(Ekran.Haberler); Doldur(); return; } baslik.text = v.haber[haberNo].kaynak; haberMetin = new GUIContent(v.haber[haberNo].baslik + "\n\n" + v.haber[haberNo].metin); haberH = 0; S("Geri", null, Geri); break;
                case Ekran.Banka: baslik.text = "Boğazbank"; bakiye = new GUIContent(NHSave.TL(NHSave.Money)); foreach (Har h in v.hareket) S((h.tutar > 0 ? "+" : "") + NHSave.TL(h.tutar), Kisa(h.ad, 34) + "  " + h.saat, null).renk = h.tutar > 0 ? new Color(.5f, 1f, .6f) : new Color(1f, .75f, .7f); if (sira.Count == 0) S("Hareket yok", "Para yerinde duruyor, nadir görülür", null); break;
            }
            sel = Mathf.Clamp(sel, 0, Mathf.Max(0, sira.Count - 1));
        }
        private void R(string ad, string alt) => S(ad, alt, () => { kisi = ad; Git(Ekran.Kisi); }).renk = Renk(ad);
        private static Color Renk(string k) => k == "Lara" ? NHHud.Cy : k == "Kerem" ? new Color(1, .6f, .2f) : k == "Defne" ? new Color(1f, .55f, .7f) : Color.white;

        // ------------------------------------------------------------ ÇİZİM
        private GUIStyle ad_, alt_, balon, cevap; private const float G = 460, Y = 840; private static readonly GUIContent yaziyor = new GUIContent("yazıyor..."), ipucu = new GUIContent("F seç     Esc geri     P kapat"), acTus = new GUIContent("Aç"), okuTus = new GUIContent("Oku");
        private void Stil() { if (balon != null) return; hud.Styles(); GUIStyle M(GUIStyle s, int f, bool wrap) => new GUIStyle(s) { fontSize = f, wordWrap = wrap, richText = false, alignment = wrap ? TextAnchor.UpperLeft : TextAnchor.MiddleLeft }; ad_ = M(hud.Pick, 22, false); alt_ = M(hud.Pick, 16, false); balon = M(hud.Sub, 18, true); cevap = M(hud.Sub, 19, true); }
        private static void Yazi(Rect r, GUIContent c, GUIStyle s, Color k) { Color e = GUI.color; GUI.color = k; GUI.Label(r, c, s); GUI.color = e; }
        private void OnGUI()
        {
            if (!acik && bildirim.Count == 0 && calan == null || !Oyunda) return; Stil(); float k = Screen.height / 1080f; Matrix4x4 m0 = GUI.matrix; GUI.matrix = Matrix4x4.Scale(new Vector3(k, k, 1)); float W = Screen.width / k;
            if (calan != null && !social.Open) Kart(W, calB, null, acTus); else if (!acik && bildirim.Count > 0) Kart(W, bildirim[0].b, bildirim[0].m, okuTus); if (acik) Govde(new Rect(W - G - 28, 120, G, Y)); GUI.matrix = m0;
        }
        /// <summary>Oyunu durdurmayan bildirim: sağda, saat kutusunun altında.</summary>
        private void Kart(float W, GUIContent b, GUIContent m, GUIContent t) { Rect r = new Rect(W - 468, NHPolis.Yildiz > 0 ? 272 : 200, 440, m != null ? 84 : 60); hud.Box(r, NHHud.Bg); hud.Box(new Rect(r.x, r.y, 4, r.height), NHHud.Mg); Yazi(new Rect(r.x + 18, r.y + 10, 320, 30), b, ad_, NHHud.Cy); if (m != null) Yazi(new Rect(r.x + 18, r.y + 46, 416, 26), m, alt_, Color.white); hud.KeyCap(new Rect(r.xMax - 92, r.y + 12, 28, 28), "P", NHHud.Ye); Yazi(new Rect(r.xMax - 56, r.y + 12, 54, 28), t, alt_, NHHud.Ye); }
        private void Govde(Rect r)
        {
            if (kirliEkran) Doldur(); int dk = (int)(atmo.hour * 60); if (dk != saatDk) { saatDk = dk; saatC.text = atmo.Clock; }
            hud.Box(r, new Color(.02f, .015f, .05f, .95f)); hud.Box(new Rect(r.x, r.y, r.width, 3), NHHud.Mg); hud.Box(new Rect(r.x, r.yMax - 3, r.width, 3), NHHud.Cy); Yazi(new Rect(r.x + 22, r.y + 14, 320, 40), baslik, hud.Mid, NHHud.Cy); Yazi(new Rect(r.xMax - 80, r.y + 14, 70, 40), saatC, alt_, Color.white); Yazi(new Rect(r.x + 22, r.yMax - 40, r.width - 40, 28), ipucu, alt_, new Color(.6f, .65f, .8f));
            Rect ic = new Rect(r.x + 14, r.y + 66, r.width - 28, r.height - 116); if (bakiye != null) { Yazi(new Rect(ic.x + 8, ic.y, ic.width, 60), bakiye, hud.Big, new Color(.5f, 1f, .6f)); ic.yMin += 76; }
            if (haberMetin != null) { if (haberH == 0) haberH = cevap.CalcHeight(haberMetin, ic.width - 16); Yazi(new Rect(ic.x + 8, ic.y, ic.width - 16, haberH + 4), haberMetin, cevap, Color.white); ic.yMin += haberH + 24; }
            if (ekran == Ekran.Sohbet) Yazisma(ic); else Liste(ic);
        }
        private void Liste(Rect a)
        {
            const float H = 68; int sig = Mathf.Max(1, (int)(a.height / H)), bas = Mathf.Clamp(sel - sig + 1, 0, Mathf.Max(0, sira.Count - sig));
            for (int i = bas; i < sira.Count && i < bas + sig; i++)
            {
                Sira s = sira[i]; Rect q = new Rect(a.x, a.y + (i - bas) * H, a.width, H - 6); if (Tikla(q, i)) return; Satir(q, i == sel);
                if (s.b == null) Yazi(new Rect(q.x + 16, q.y, q.width - 60, q.height), s.a, ad_, s.renk); else { Yazi(new Rect(q.x + 16, q.y + 4, q.width - 60, 30), s.a, ad_, s.renk); Yazi(new Rect(q.x + 16, q.y + 32, q.width - 24, 24), s.b, alt_, new Color(.72f, .77f, .9f)); }
                if (s.rozet != null) { hud.Box(new Rect(q.xMax - 40, q.y + 8, 30, 24), NHHud.Mg); hud.Glyph(new Rect(q.xMax - 40, q.y + 8, 30, 24), s.rozet, hud.Cap, Color.white); }
            }
        }
        private void Satir(Rect q, bool on) { hud.Box(q, on ? new Color(1f, .1f, .6f, .3f) : new Color(1, 1, 1, .05f)); if (on) hud.Box(new Rect(q.x, q.y, 4, q.height), NHHud.Ye); }
        private bool Tikla(Rect q, int i) { Event e = Event.current; if (!q.Contains(e.mousePosition)) return false; if (e.type == EventType.MouseDown && e.button == 0) { e.Use(); sel = i; Sec(i); return true; } if (e.type == EventType.Repaint && (e.mousePosition - fare).sqrMagnitude > 4) { fare = e.mousePosition; sel = i; } return false; }
        private Vector2 fare;
        private void Yazisma(Rect a)
        {
            float w = a.width - 32, alt = a.yMax; for (int i = sira.Count - 1; i >= 0; i--) { Sira s = sira[i]; if (s.h == 0) s.h = cevap.CalcHeight(s.a, w) + 20; alt -= s.h + 6; } float y = alt;
            for (int i = 0; i < sira.Count; i++) { Rect q = new Rect(a.x, y, a.width, sira[i].h); y += sira[i].h + 6; if (Tikla(q, i)) return; Satir(q, i == sel); Yazi(new Rect(q.x + 16, q.y + 10, w, q.height - 14), sira[i].a, cevap, i == sel ? new Color(1, .93f, .6f) : Color.white); }
            if (acikKutu.a != null && !acikKutu.bekle && acikKutu.t < 2.4f && acikKutu.m.Count > 0) { alt -= 28; Yazi(new Rect(a.x + 8, alt, 200, 26), yaziyor, alt_, new Color(.6f, .65f, .8f)); }
            alt -= 10; Rect c = new Rect(a.x, a.y, a.width, alt - a.y); GUI.BeginClip(c); float b = c.height + kaydir, top = 0; bool grup = acikKutu.kisi == "Tayfa"; const float BW = 330;
            for (int i = acikKutu.m.Count - 1; i >= 0; i--)
            {
                Msj m = acikKutu.m[i]; if (m.h == 0) { m.c = new GUIContent(grup && !m.benden && m.kim != "" ? m.kim + "\n" + m.metin : m.metin); m.h = balon.CalcHeight(m.c, BW - 24) + 18; } b -= m.h + 8; top += m.h + 8; if (b > c.height || b + m.h < 0) continue;
                Rect q = new Rect(m.benden ? c.width - BW : 0, b, BW, m.h); hud.Box(q, m.benden ? new Color(.1f, .45f, .55f, .55f) : new Color(1, 1, 1, .09f)); if (!m.benden) hud.Box(new Rect(q.x, q.y, 3, q.height), Renk(m.kim)); Yazi(new Rect(q.x + 12, q.y + 8, BW - 24, m.h - 10), m.c, balon, Color.white);
            }
            GUI.EndClip(); kaydirMax = Mathf.Max(0, top - c.height);
        }
    }
}
