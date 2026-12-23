using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace NeonHorizon
{
    public enum NHYuva { Goz, Isletim, Beyin, Kol, Bacak, Govde, Deri, Adet }
    public enum NHSiberId { SahinGoz, Baykus, Falci, CirakCip, Poyraz, DeliDumrul, Tercuman, Pehlivan, Yatagan, Lodos, Olta, Cekirge, Tazi, KediPati, Kaplumbaga, IkinciKalp, Solungac, Bukalemun, DovmeNeon, Adet, Yok = -1 }
    /// <summary>Çarpan olanların tabanı 1, eklenenlerin tabanı 0'dır (NHSiber.Taban).</summary>
    public enum NHStat
    {
        Hiz, YuzmeHiz, Zipla, HavaZipla, Zirh, Can, YakinHasar, Sarjor, Tepme, Dagilma, Kritik, Sessizlik, DususHasari, Nefes,
        HackBellek, HackDolum, HackYukleme, HackBekleme, HackGuc, HackDirenc, TaramaMenzil, GeceGorus, Gizlenme, Pazarlik, Itibar, IkinciHayat, Adet
    }

    /// <summary>
    /// Siber donanım: katalog, takılı parçalar, kapasite, özellikler ve işletim sisteminin etkin gücü.
    /// Diğer sistemler yalnız Get / Hiz / Zipla / HasarSuz gibi üyeleri okur; hesap değişiklik olduğunda bir kez yapılır.
    /// </summary>
    public static class NHSiber
    {
        public struct Etki { public NHStat s; public float ilk, adim; }
        public class Parca { public NHSiberId id; public NHYuva yuva; public string ad, soz, kisa; public long fiyat; public int yuk, yukAdim; public Etki[] e; }
        public static readonly string[] YuvaAd = { "GÖZ", "İŞLETİM SİSTEMİ", "BEYİN", "KOL", "BACAK", "GÖVDE", "DERİ" }; public static readonly int[] YuvaYer = { 1, 1, 1, 1, 1, 2, 2 };
        public static readonly string[] KademeAd = { "", "Hurda", "Esnaf İşi", "Usta İşi", "Holding Malı", "Efsane" };
        public static readonly Color[] KademeRenk = { Color.gray, new Color(.66f, .68f, .7f), new Color(.35f, .85f, .4f), new Color(.3f, .6f, 1f), new Color(.75f, .4f, 1f), new Color(1f, .78f, .25f) };
        private static readonly float[] KademeKat = { 0, 1f, 1.9f, 3.4f, 6f, 10.5f };
        public const int KapasiteTaban = 30, KapasiteAdim = 6, KapasiteEnCok = 6; private static readonly long[] KapasiteFiyat = { 24000, 48000, 90000, 160000, 280000, 460000 };

        private static Etki E(NHStat s, float ilk, float adim) => new Etki { s = s, ilk = ilk, adim = adim };
        private static Parca P(NHSiberId id, NHYuva y, string ad, long fiyat, int yuk, int adim, string kisa, string soz, params Etki[] e) => new Parca { id = id, yuva = y, ad = ad, fiyat = fiyat, yuk = yuk, yukAdim = adim, kisa = kisa, soz = soz, e = e };
        /// <summary>Sıra NHSiberId ile aynıdır.</summary>
        public static readonly Parca[] Hepsi =
        {
            P(NHSiberId.SahinGoz, NHYuva.Goz, "Şahin Göz", 34000, 5, 1, "Uzağı tarar, nişanı toplar", "Karşı kıyıdaki simitçinin kaç simidi kaldığını buradan sayarsın.", E(NHStat.TaramaMenzil, 14, 9), E(NHStat.Dagilma, -.10f, -.05f)),
            P(NHSiberId.Baykus, NHYuva.Goz, "Baykuş", 28000, 4, 1, "Taramada karanlığı aydınlatır", "Elektrik kesilince mahallede bir tek sen ve kediler yürür.", E(NHStat.GeceGorus, .4f, .15f), E(NHStat.TaramaMenzil, 6, 3), E(NHStat.Sessizlik, .05f, .02f)),
            P(NHSiberId.Falci, NHYuva.Goz, "Falcı", 46000, 6, 1, "Zayıf noktayı görür", "Karşındakinin ne yapacağını fincandan değil, omzunun duruşundan okur. Arada bir yol da çıkar.", E(NHStat.Kritik, .08f, .05f), E(NHStat.HackDirenc, .05f, .04f)),
            P(NHSiberId.CirakCip, NHYuva.Isletim, "Çırak Çip", 30000, 8, 2, "Hacker sistemi. Z: Usta Eli", "Ustasından ne gördüyse ezberlemiş. Bütün hackler bununla açılır; Usta Eli belleği doldurur, yüklemeyi ikiye katlar.", E(NHStat.HackBellek, 3, 2), E(NHStat.HackDolum, .06f, .04f), E(NHStat.HackYukleme, -.10f, -.06f), E(NHStat.HackGuc, .1f, .1f)),
            P(NHSiberId.Poyraz, NHYuva.Isletim, "Poyraz", 58000, 11, 2, "Refleks sistemi. Z: şehir yavaşlar", "Poyraz bir esti mi herkes yakasını kaldırırken sen köşeyi dönmüş olursun.", E(NHStat.Hiz, .04f, .02f), E(NHStat.Sarjor, -.08f, -.04f), E(NHStat.Tepme, -.08f, -.04f)),
            P(NHSiberId.DeliDumrul, NHYuva.Isletim, "Deli Dumrul", 52000, 12, 2, "Bilek sistemi. Z: Dumrul damarı", "Kuru çayın üstüne köprü kurup geçenden de geçmeyenden de haraç alacak cesareti verir. Akıl vermez.", E(NHStat.YakinHasar, .35f, .2f), E(NHStat.Can, 20, 12), E(NHStat.Zirh, .04f, .02f)),
            P(NHSiberId.Tercuman, NHYuva.Beyin, "Tercüman", 26000, 4, 1, "Pazarlıkta ve hackte dil bilir", "Yetmiş iki millete dert anlatır, esnafa da indirim yaptırır.", E(NHStat.Pazarlik, .05f, .025f), E(NHStat.HackDolum, .02f, .015f), E(NHStat.HackBekleme, -.05f, -.04f)),
            P(NHSiberId.Pehlivan, NHYuva.Kol, "Pehlivan", 38000, 8, 1, "Güçlü kol. B: elense", "Kırkpınar'da yasak, mahallede serbest. Buzdolabını dördüncü kata tek başına çıkarır.", E(NHStat.YakinHasar, .5f, .3f), E(NHStat.Tepme, -.12f, -.06f)),
            P(NHSiberId.Yatagan, NHYuva.Kol, "Yatağan", 64000, 9, 2, "Koldan çıkan bıçak. B: savur", "Şirketinkiyle adaş, akraba değil. Bileğinde katlı durur, açılınca sohbet biter.", E(NHStat.YakinHasar, .9f, .4f), E(NHStat.Kritik, .04f, .03f)),
            P(NHSiberId.Lodos, NHYuva.Kol, "Lodos", 72000, 11, 2, "Hava topu. B: önündekileri savurur", "Kiremit uçuran cinsinden. Önce kulakların tıkanır, sonra sokak boşalır.", E(NHStat.YakinHasar, .2f, .1f), E(NHStat.Zirh, .02f, .01f)),
            P(NHSiberId.Olta, NHYuva.Kol, "Olta", 44000, 7, 1, "Çelik misina. B: baktığın yere çeker", "Balık tutmaz, seni tutar. Çatıya, balkona, vapurun güvertesine.", E(NHStat.DususHasari, -.15f, -.08f)),
            P(NHSiberId.Cekirge, NHYuva.Bacak, "Çekirge", 40000, 7, 1, "Yüksek zıplama, havada ikinci adım", "Bir sıçrarsın, iki sıçrarsın. Üçüncüsü için garanti yok.", E(NHStat.Zipla, .16f, .06f), E(NHStat.HavaZipla, 1, 0), E(NHStat.DususHasari, -.2f, -.1f)),
            P(NHSiberId.Tazi, NHYuva.Bacak, "Tazı", 42000, 7, 1, "Hızlı koşu", "Son vapura hep yetişirsin. Bahanen kalmaz.", E(NHStat.Hiz, .12f, .05f)),
            P(NHSiberId.KediPati, NHYuva.Bacak, "Kedi Pati", 30000, 5, 1, "Adım sesini siler", "Gece mutfağa su içmeye kalkarsın, kedi bile duymaz. Kedi buna bozulur.", E(NHStat.Sessizlik, .35f, .12f), E(NHStat.Hiz, .02f, .01f)),
            P(NHSiberId.Kaplumbaga, NHYuva.Govde, "Kaplumbağa", 48000, 9, 2, "Deri altı zırh", "Yavaş ama eve sağlam varan soydan. Mermi seker, laf sekmez.", E(NHStat.Zirh, .12f, .06f), E(NHStat.Can, 10, 8), E(NHStat.Hiz, -.02f, 0)),
            P(NHSiberId.IkinciKalp, NHYuva.Govde, "İkinci Kalp", 95000, 10, 2, "Biri durursa öbürü sürdürür", "Biri sevdiğine, biri sana. Hangisinin önce yorulacağını kimse bilmez.", E(NHStat.IkinciHayat, 1, 0), E(NHStat.Can, 15, 10)),
            P(NHSiberId.Solungac, NHYuva.Govde, "Solungaç", 32000, 5, 1, "Suda hız ve uzun nefes", "Kız Kulesi'ne yüzerek gidene çay bedava derler. Doğruysa haber ver.", E(NHStat.YuzmeHiz, .35f, .2f), E(NHStat.Nefes, 1.5f, 1f)),
            P(NHSiberId.Bukalemun, NHYuva.Deri, "Bukalemun", 68000, 8, 2, "Eğilip durunca silikleşirsin", "Duvarın önünde duvar, çöp konteynerinin yanında... neyse. Kıpırdama yeter.", E(NHStat.Gizlenme, .35f, .12f)),
            P(NHSiberId.DovmeNeon, NHYuva.Deri, "Dövme Neon", 18000, 3, 0, "Işıklı dövme: saygı ve hack direnci", "Kolunda vapur, vapurda ışık. Mahallede selam veren çoğalır, sinyal karıştıran azalır.", E(NHStat.Itibar, 2, 2), E(NHStat.HackDirenc, .08f, .06f)),
        };

        // ------------------------------------------------------------ DURUM
        private static readonly int[] kademe = new int[(int)NHSiberId.Adet]; private static readonly bool[] takili = new bool[(int)NHSiberId.Adet]; private static readonly float[] deger = new float[(int)NHStat.Adet];
        private static int kapEk, tanis; private static bool yuklendi;
        /// <summary>Takma, sökme, alma ya da yüklemeden sonra.</summary>
        public static event Action Degisti;
        private static Func<string> oku; private static Action<string> yaz;
        /// <summary>Kaydı oyunun kendi kaydına bağlar. Bağlanmazsa PlayerPrefs "NH_siber" kullanılır.</summary>
        public static void Bagla(Func<string> o, Action<string> y) { oku = o; yaz = y; Yukle(oku()); }
        private static void Kaydet() { if (yaz != null) yaz(Seri()); else { PlayerPrefs.SetString("NH_siber", Seri()); PlayerPrefs.Save(); } }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Bastan() { Degisti = null; oku = null; yaz = null; yuklendi = false; kapEk = tanis = 0; Array.Clear(kademe, 0, kademe.Length); Array.Clear(takili, 0, takili.Length); gucKalan = gucBekle = kalpBekle = 0; havaHak = 0; Gorunurluk = 1; Hesapla(); }
        private static void Hazir() { if (!yuklendi) Yukle(PlayerPrefs.GetString("NH_siber", "")); }

        public static float Taban(NHStat s)
        {
            switch (s)
            {
                case NHStat.HavaZipla: case NHStat.Zirh: case NHStat.Can: case NHStat.Kritik: case NHStat.Sessizlik: case NHStat.HackDirenc: case NHStat.GeceGorus: case NHStat.Gizlenme: case NHStat.Pazarlik: case NHStat.Itibar: case NHStat.IkinciHayat: return 0;
                case NHStat.HackBellek: return 4; case NHStat.HackDolum: return .16f; case NHStat.TaramaMenzil: return 32; default: return 1;
            }
        }
        private static void Hesapla()
        {
            for (int i = 0; i < deger.Length; i++) deger[i] = Taban((NHStat)i);
            for (int i = 0; i < takili.Length; i++) if (takili[i]) foreach (Etki e in Hepsi[i].e) deger[(int)e.s] += e.ilk + e.adim * (kademe[i] - 1);
            void Sinir(NHStat s, float a, float b) => deger[(int)s] = Mathf.Clamp(deger[(int)s], a, b);
            Sinir(NHStat.Zirh, 0, .75f); Sinir(NHStat.Sarjor, .3f, 1); Sinir(NHStat.Tepme, .25f, 1); Sinir(NHStat.Dagilma, .3f, 1); Sinir(NHStat.HackYukleme, .3f, 1); Sinir(NHStat.HackBekleme, .4f, 1); Sinir(NHStat.DususHasari, .1f, 1); Sinir(NHStat.Gizlenme, 0, .9f); Sinir(NHStat.Sessizlik, 0, .95f); Sinir(NHStat.Pazarlik, 0, .3f); Sinir(NHStat.HackDirenc, 0, .8f); Sinir(NHStat.GeceGorus, 0, 1);
        }

        // ------------------------------------------------------------ SORGU
        /// <summary>Takılı donanımla birlikte özelliğin son değeri. Kare başına çağrılabilir.</summary>
        public static float Get(NHStat s) { Hazir(); return deger[(int)s]; }
        public static bool Takili(NHSiberId id) { Hazir(); return id != NHSiberId.Yok && takili[(int)id]; }
        /// <summary>Sahip olunan kademe; 0 yok.</summary>
        public static int Kademe(NHSiberId id) { Hazir(); return id == NHSiberId.Yok ? 0 : kademe[(int)id]; }
        /// <summary>Yuvadaki parça; sira aynı yuvadaki kaçıncı parça olduğudur.</summary>
        public static NHSiberId Yuvada(NHYuva y, int sira = 0) { Hazir(); for (int i = 0; i < takili.Length; i++) if (takili[i] && Hepsi[i].yuva == y && sira-- == 0) return (NHSiberId)i; return NHSiberId.Yok; }
        public static NHSiberId Isletim => Yuvada(NHYuva.Isletim);
        public static int Yuk(NHSiberId id, int k) { Parca p = Hepsi[(int)id]; return p.yuk + p.yukAdim * (Mathf.Max(1, k) - 1); }
        public static int Kapasite { get { Hazir(); return KapasiteTaban + kapEk * KapasiteAdim; } }
        public static int KapasiteDuzey { get { Hazir(); return kapEk; } }
        public static int Kullanilan { get { Hazir(); int s = 0; for (int i = 0; i < takili.Length; i++) if (takili[i]) s += Yuk((NHSiberId)i, kademe[i]); return s; } }
        /// <summary>Elindeki kademeden istenen kademeye çıkmanın liste fiyatı.</summary>
        public static long Fiyat(NHSiberId id, int k) => (long)(Hepsi[(int)id].fiyat * (KademeKat[k] - KademeKat[Kademe(id)] * .7f) / 100) * 100;
        public static long SiradakiKapasite => KapasiteDuzey >= KapasiteEnCok ? 0 : KapasiteFiyat[kapEk];

        // ------------------------------------------------------------ DEĞİŞİKLİK
        public enum Sonuc { Oldu, Yok, YuvaDolu, KapasiteDolu }
        /// <summary>Parçayı takar. Tek yerlik yuvada eskisini söküp yerine geçer; iki yerlik yuva doluysa YuvaDolu döner.</summary>
        public static Sonuc Tak(NHSiberId id)
        {
            int i = (int)id; if (Kademe(id) == 0) return Sonuc.Yok; if (takili[i]) return Sonuc.Oldu; NHYuva y = Hepsi[i].yuva; NHSiberId eski = NHSiberId.Yok; if (YuvaYer[(int)y] == 1) eski = Yuvada(y); else if (Yuvada(y, YuvaYer[(int)y] - 1) != NHSiberId.Yok) return Sonuc.YuvaDolu;
            int bos = Kapasite - Kullanilan + (eski == NHSiberId.Yok ? 0 : Yuk(eski, kademe[(int)eski])); if (Yuk(id, kademe[i]) > bos) return Sonuc.KapasiteDolu; if (eski != NHSiberId.Yok) takili[(int)eski] = false; takili[i] = true; Bildir(); return Sonuc.Oldu;
        }
        public static bool Sok(NHSiberId id) { if (!Takili(id)) return false; takili[(int)id] = false; Bildir(); return true; }
        /// <summary>Kademeyi verir (dükkân, ganimet, görev ödülü). Takılıyken yükselen parça sığmazsa sökülür. Sökülürse false.</summary>
        public static bool Ver(NHSiberId id, int k) { Hazir(); int i = (int)id; if (k <= kademe[i]) return true; kademe[i] = Mathf.Min(k, 5); bool sigar = true; if (takili[i] && Kullanilan > Kapasite) { takili[i] = false; sigar = false; } Bildir(); return sigar; }
        public static void KapasiteArtir() { Hazir(); if (kapEk < KapasiteEnCok) { kapEk++; Bildir(); } }
        public static bool Tanisti(int cipci) { Hazir(); return (tanis & 1 << cipci) != 0; } public static void Tanis(int cipci) { Hazir(); tanis |= 1 << cipci; Kaydet(); }
        private static void Bildir() { if (gucKalan > 0) GucBitir(); Hesapla(); Kaydet(); Degisti?.Invoke(); }

        // ------------------------------------------------------------ KAYIT
        /// <summary>Biçim: sürüm;kapasite;tanışılanlar;Ad:kademe:takılı,...  Adla yazıldığı için liste sırası değişse de bozulmaz.</summary>
        public static string Seri()
        {
            Hazir(); StringBuilder b = new StringBuilder("1;").Append(kapEk).Append(';').Append(tanis).Append(';'); bool ilk = true;
            for (int i = 0; i < kademe.Length; i++) if (kademe[i] > 0) { if (!ilk) b.Append(','); ilk = false; b.Append((NHSiberId)i).Append(':').Append(kademe[i]).Append(':').Append(takili[i] ? 1 : 0); } return b.ToString();
        }
        /// <summary>Kaydı okur. Boş ya da bozuk kayıtta Ceyhun'un standart implantı (Çırak Çip, Hurda) takılı gelir.</summary>
        public static void Yukle(string s)
        {
            yuklendi = true; if (gucKalan > 0) GucBitir(); gucBekle = kalpBekle = 0; Array.Clear(kademe, 0, kademe.Length); Array.Clear(takili, 0, takili.Length); kapEk = tanis = 0; string[] a = (s ?? "").Split(';');
            if (a.Length >= 4 && a[0] == "1")
            {
                int.TryParse(a[1], out kapEk); kapEk = Mathf.Clamp(kapEk, 0, KapasiteEnCok); int.TryParse(a[2], out tanis);
                foreach (string q in a[3].Split(',')) { string[] p = q.Split(':'); if (p.Length < 3 || !Enum.TryParse(p[0], out NHSiberId id) || id < 0 || id >= NHSiberId.Adet || !int.TryParse(p[1], out int k)) continue; kademe[(int)id] = Mathf.Clamp(k, 0, 5); if (p[2] != "1" || kademe[(int)id] == 0) continue; NHYuva y = Hepsi[(int)id].yuva; if (Yuvada(y, YuvaYer[(int)y] - 1) == NHSiberId.Yok && Kullanilan + Yuk(id, k) <= Kapasite) takili[(int)id] = true; }
            }
            else { kademe[(int)NHSiberId.CirakCip] = 1; takili[(int)NHSiberId.CirakCip] = true; }
            Hesapla(); Degisti?.Invoke();
        }

        // ------------------------------------------------------------ İŞLETİM SİSTEMİ GÜCÜ
        private static float gucKalan, gucBekle, gucSure = 1, kalpBekle; private static NHSiberId gucId = NHSiberId.Yok; private static int havaHak;
        public static bool PoyrazAcik => gucKalan > 0 && gucId == NHSiberId.Poyraz; public static bool DumrulAcik => gucKalan > 0 && gucId == NHSiberId.DeliDumrul; public static bool UstaAcik => gucKalan > 0 && gucId == NHSiberId.CirakCip;
        /// <summary>1 dolu, 0 boş: güç açıkken kalan süre, kapalıyken dolum.</summary>
        public static float GucDoluluk => gucKalan > 0 ? gucKalan / gucSure : 1 - Mathf.Clamp01(gucBekle / GucBekleme); private static float GucBekleme => 30 - 2 * Kademe(Isletim);
        public static float ZamanHizi => PoyrazAcik ? .5f - .04f * Kademe(NHSiberId.Poyraz) : 1;
        public static bool GucAc() { NHSiberId i = Isletim; if (i == NHSiberId.Yok || gucKalan > 0 || gucBekle > 0) return false; gucId = i; gucSure = gucKalan = (i == NHSiberId.Poyraz ? 4 : 7) + Kademe(i); return true; }
        public static void GucBitir() { if (gucKalan <= 0) return; bool p = PoyrazAcik; gucKalan = 0; gucBekle = GucBekleme; if (p && Time.timeScale > 0) Time.timeScale = 1; }
        /// <summary>Sistem nesnesi çağırır. dt ölçeksiz zamandır.</summary>
        internal static void Tick(float dt) { if (gucKalan > 0) { gucKalan -= dt; if (gucKalan <= 0) { gucKalan = .001f; GucBitir(); } else if (PoyrazAcik && Time.timeScale > 0) Time.timeScale = ZamanHizi; } else if (gucBekle > 0) gucBekle -= dt; if (kalpBekle > 0) kalpBekle -= dt; }

        // ------------------------------------------------------------ OYUNCU, SİLAH VE HASAR İÇİN HAZIR ÇARPANLAR
        /// <summary>Yürüme/koşma ya da yüzme hızı çarpanı. Poyraz açıkken zaman yavaşlığının çoğunu geri verir.</summary>
        public static float Hiz(bool yuzme) => Get(yuzme ? NHStat.YuzmeHiz : NHStat.Hiz) * (PoyrazAcik ? .8f / ZamanHizi : 1) * (DumrulAcik ? 1.1f : 1);
        public static float Zipla => Get(NHStat.Zipla) * (DumrulAcik ? 1.1f : 1);
        /// <summary>Yerdeyken her kare: havadaki zıplama hakkını yeniler.</summary>
        public static void YerdeBas() => havaHak = Mathf.RoundToInt(Get(NHStat.HavaZipla));
        public static bool HavadaZipla() { if (havaHak <= 0) return false; havaHak--; return true; }
        public static float YakinHasar => Get(NHStat.YakinHasar) * (DumrulAcik ? 2 : 1);
        /// <summary>Oyuncunun sağlık sistemi hasarı buradan geçirir.</summary>
        public static float HasarSuz(float hasar) => hasar * (1 - Get(NHStat.Zirh)) * (DumrulAcik ? .4f : 1);
        public static float DususSuz(float hasar) => HasarSuz(hasar) * Get(NHStat.DususHasari);
        /// <summary>Ölüm anında: İkinci Kalp hazırsa true döner ve üç dakikaya yakın dinlenmeye geçer.</summary>
        public static bool OlumdenDon() { if (Get(NHStat.IkinciHayat) < 1 || kalpBekle > 0) return false; kalpBekle = 200 - 20 * Kademe(NHSiberId.IkinciKalp); return true; }
        /// <summary>1 görünür, 0 görünmez (Bukalemun). Düşman ve polis görüşü bununla çarpılır.</summary>
        public static float Gorunurluk { get; internal set; } = 1;
        /// <summary>Adım sesinin duyulma mesafesi çarpanı.</summary>
        public static float AdimSesi => 1 - Get(NHStat.Sessizlik);
    }
}
