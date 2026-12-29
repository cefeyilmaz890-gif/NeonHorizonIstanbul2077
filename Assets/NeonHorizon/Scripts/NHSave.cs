using System.Collections.Generic;
using UnityEngine;

namespace NeonHorizon
{
    /// <summary>Bir aracın bütün modifiye bilgisi (kaydedilir).</summary>
    [System.Serializable]
    public class NHCarSpec
    {
        public int type, paint = 1, finish, front, rear, skirt, hood, spoiler, rim, rimCol, rimSize, tint, neon, vinyl, vinylCol, ride, exhaust, engine, turbo, tires, brakes, nitro; public string id = ""; public bool owned;
        public NHCarSpec Copy() => (NHCarSpec)MemberwiseClone();
        public int Get(int k) { switch (k) { case 0: return paint; case 1: return finish; case 2: return front; case 3: return rear; case 4: return skirt; case 5: return hood; case 6: return spoiler; case 7: return rim; case 8: return rimCol; case 9: return rimSize; case 10: return tint; case 11: return neon; case 12: return vinyl; case 13: return vinylCol; case 14: return ride; case 15: return exhaust; case 16: return engine; case 17: return turbo; case 18: return tires; case 19: return brakes; default: return nitro; } }
        public void Set(int k, int v) { switch (k) { case 0: paint = v; break; case 1: finish = v; break; case 2: front = v; break; case 3: rear = v; break; case 4: skirt = v; break; case 5: hood = v; break; case 6: spoiler = v; break; case 7: rim = v; break; case 8: rimCol = v; break; case 9: rimSize = v; break; case 10: tint = v; break; case 11: neon = v; break; case 12: vinyl = v; break; case 13: vinylCol = v; break; case 14: ride = v; break; case 15: exhaust = v; break; case 16: engine = v; break; case 17: turbo = v; break; case 18: tires = v; break; case 19: brakes = v; break; default: nitro = v; break; } }
        public static readonly NHCol[] Paints = { NHCol.Black, NHCol.DarkGrey, NHCol.LightGrey, NHCol.White, NHCol.Red, NHCol.Navy, NHCol.Purple, NHCol.Teal, NHCol.Orange, NHCol.Blue, NHCol.Yellow, NHCol.Green, NHCol.P0, NHCol.P1, NHCol.P2, NHCol.P3, NHCol.P4, NHCol.P5, NHCol.P6, NHCol.P7, NHCol.P8, NHCol.P9, NHCol.P10, NHCol.P11, NHCol.P12, NHCol.P13, NHCol.P14, NHCol.P15 };
        public static readonly NHCol[] Neons = { NHCol.Black, NHCol.Cyan, NHCol.Magenta, NHCol.Blue, NHCol.Lime, NHCol.Violet, NHCol.Red, NHCol.Amber, NHCol.White };
        public static readonly NHCol[] Rims = { NHCol.Chrome, NHCol.Black, NHCol.White, NHCol.P3, NHCol.Red, NHCol.Blue, NHCol.P0, NHCol.Yellow };
        public static int PaintIndex(NHCol c) { int i = System.Array.IndexOf(Paints, c); return i < 0 ? 1 : i; }
    }

    /// <summary>Cüzdan, garaj, silahlar, ev eşyaları. Para birimi: Türk Lirası.</summary>
    public static class NHSave
    {
        [System.Serializable] private class Data { public long money = 250000; public List<NHCarSpec> cars = new List<NHCarSpec>(); public int guns, furn; public int[] ammo = new int[16]; public int lara = 30, kerem = 65; public bool love, met; public int[] rep = new int[64]; public float[] xp = new float[4]; public string otel = "", last = "", loot = "", siber = "", diyalog = "", isaret = ""; public bool egitim, getz; public List<string> gorev = new List<string>(); public int sac; public List<string> haber = new List<string>(); public int surum; public float saat = -1, kx, kz; public string bolge = "", mahalleli = ""; public bool konum; }
        private static Data d = new Data(); private static System.Globalization.NumberFormatInfo nf;
        public static readonly string[] CarNames = { "Martı Sedan", "Çakır Hatch", "Boğaz SUV", "Yıldırım GT", "Sarı Taksi", "Dolmuş", "Şimşek HX", "Lodos S", "Poyraz V8", "Simit Kombi", "Polis Devriye", "Gezgin 1.5 VGT", "Yayla Minibüs", "Hamal Panelvan", "Toros Kamyonet", "Ambulans", "Belediye Otobüsü", "Beton Mikseri", "Levrek Elektro", "Sardalya Hatch", "Kasırga RS", "Fırtına 77", "Çamurcu Ralli", "Ağa 78", "Karabatak L", "Alev GT" }; public static readonly long[] CarPrice = { 850000, 620000, 1450000, 3200000, 700000, 980000, 9500000, 4100000, 2300000, 540000, 1900000, 390000, 890000, 1250000, 1350000, 2400000, 5200000, 3800000, 2650000, 780000, 3400000, 8200000, 2900000, 3100000, 4600000, 7400000 };
        public static float[] Xp => d.xp; public static long Money => d.money; public static List<NHCarSpec> Cars => d.cars; public static int Guns => d.guns; public static int Furn => d.furn;
        private static bool kilit; public const int YuvaSayisi = 3;
        /// <summary>Etkin kayıt yuvası (0-2). İlk yuva eski sürümlerin kaydıdır.</summary>
        public static int Yuva => Mathf.Clamp(PlayerPrefs.GetInt("NH_yuva", 0), 0, YuvaSayisi - 1); private static string Ad(int i) => i == 0 ? "NH_save" : "NH_save_" + i; private static string Anahtar => Ad(Yuva); public static bool Var => PlayerPrefs.HasKey(Anahtar);
        public static string Ozet(int i) { string s = PlayerPrefs.GetString(Ad(i), ""); if (s.Length < 3) return "Boş. Yeni bir hayat başlar"; Data q = Coz(s); return q == null ? "Okunamadı" : TL(q.money) + ", " + (q.cars == null ? 0 : q.cars.Count) + " araç"; }
        /// <summary>Yuva değiştirir. Şehir yeniden yüklenene kadar yazma kapalıdır.</summary>
        public static void YuvaSec(int i) { Write(); NHSirket.Sifirla(); kilit = true; PlayerPrefs.SetInt("NH_yuva", i); PlayerPrefs.Save(); }
        public static string Mahalleli { get => d.mahalleli; set => d.mahalleli = value; } public static string Bolge { get => d.bolge; set => d.bolge = value; }
        public static IEnumerable<string> Gorevler => d.gorev ?? new List<string>(); public static bool GorevBitti(string ad) => d.gorev != null && d.gorev.Contains(ad); public static void GorevBit(string ad) { if (d.gorev == null) d.gorev = new List<string>(); if (!d.gorev.Contains(ad)) d.gorev.Add(ad); Write(); } public static int Sac { get => d.sac; set { d.sac = value; Write(); } }
        /// <summary>Yarının bültenini bekleyen olaylar.</summary>
        public static List<string> Haber => d.haber ??= new List<string>();
        public static bool Egitim { get => d.egitim; set { d.egitim = value; Write(); } } public static string Otel { get => d.otel ?? ""; set { d.otel = value; Write(); } } public static string Isaret { get => d.isaret ?? ""; set { d.isaret = value; Write(); } }
        /// <summary>Sıfırdan başlar. Eski kayıt aynı anahtarın _eski halinde durur. Şehir yeniden yüklenene kadar yazma kapalıdır; kapanan sistemler eski veriyi geri yazamaz.</summary>
        public static void YeniOyun() { string s = PlayerPrefs.GetString(Anahtar, ""); if (s.Length > 2) PlayerPrefs.SetString(Anahtar + "_eski", s); NHKayit.Ayir(Yuva); NHSirket.Sifirla(); d = new Data(); PlayerPrefs.DeleteKey(Anahtar); PlayerPrefs.SetInt(Anahtar + "_yeni", 1); PlayerPrefs.Save(); kilit = true; }
        public static void Load() { kilit = false; string s = PlayerPrefs.GetString(Anahtar, ""); d = s.Length > 0 ? Coz(s) : null; bool dondu = false; bool yeni = PlayerPrefs.GetInt(Anahtar + "_yeni", 0) == 1; if (yeni) PlayerPrefs.DeleteKey(Anahtar + "_yeni"); if (d == null && (s.Length > 0 || !yeni)) { Kurtar(ref s); dondu = d != null; } if (d == null) d = new Data(); else if (d.surum != Surum) NHKayit.Yedekle(Yuva, s, "surum" + d.surum); else NHKayit.Yedekle(Yuva, s); oto = yedek = 0; if (d.cars == null) d.cars = new List<NHCarSpec>(); if (!d.getz) { d.getz = true; if (!d.cars.Exists(c => c.type == NHModels.Getz)) d.cars.Insert(0, new NHCarSpec { type = NHModels.Getz, paint = 2, neon = 1, id = "CGETZ", owned = true }); }   // başlangıç arabası
            if (d.rep == null || d.rep.Length < 64) d.rep = new int[64]; if (d.xp == null || d.xp.Length < 4) d.xp = new float[4]; if (d.ammo == null || d.ammo.Length < 16) d.ammo = new int[16]; if (dondu) Write(); }   // yedekten dönen kayıt hemen ana kayda yazılır
        public static string Siber { get => d.siber ?? ""; set { d.siber = value; Write(); } } public static string Diyalog { get => d.diyalog ?? ""; set { d.diyalog = value; Write(); } } public static string Loot { get => d.loot ?? ""; set { d.loot = value; Write(); } } public static int Lara => d.lara; public static int Kerem => d.kerem; public static void Bond(bool l, int v) { if (l) d.lara = Mathf.Clamp(d.lara + v, 0, 100); else d.kerem = Mathf.Clamp(d.kerem + v, 0, 100); Write(); }
        public static bool Love { get => d.love; set { d.love = value; Write(); } } public static bool Met { get => d.met; set { d.met = value; Write(); } }
        /// <summary>Mahalle hafızası: iyi davranış artırır, olay çıkarmak düşürür.</summary>
        public static int Rep(int i) => i < 0 || i >= 64 ? 0 : d.rep[i]; public static void Rep(int i, int v) { if (i < 0 || i >= 64 || v == 0) return; if (v > 0) { float t = v * NHGelisim.Itibar; v = (int)t + (Random.value < t - (int)t ? 1 : 0); NHGelisim.Kazan(NHDal.Muhabbet, 1.5f); } d.rep[i] = Mathf.Clamp(d.rep[i] + v, -50, 100); Write(); }
        /// <summary>Deneme paketinden önceki kaydı bir kez saklar.</summary>
        public static void DenemeYedek() { if (kilit || PlayerPrefs.HasKey(Anahtar + "_denemeoncesi")) return; Write(); PlayerPrefs.SetString(Anahtar + "_denemeoncesi", PlayerPrefs.GetString(Anahtar, "")); PlayerPrefs.Save(); }
        public static bool DenemeGeri() { string a = Anahtar + "_denemeoncesi", s = PlayerPrefs.GetString(a, ""); if (s.Length < 3) return false; kilit = true; PlayerPrefs.SetString(Anahtar, s); PlayerPrefs.DeleteKey(a); PlayerPrefs.Save(); return true; }
        /// <summary>Kayıt biçiminin sürümü. Biçim değişince artırılır; eski kaydın kopyası "surumN" adıyla kalıcı saklanır.</summary>
        public const int Surum = 1; private static float oto, yedek; private static string uyari;
        private static Data Coz(string s) { if (string.IsNullOrEmpty(s) || s.Length < 3) return null; try { return JsonUtility.FromJson<Data>(s); } catch (System.Exception) { return null; } }
        /// <summary>Ana kayıt okunamadı ya da kayboldu: bozuk metni sakla, en yeni sağlam yedeğe dön.</summary>
        private static void Kurtar(ref string s)
        {
            bool bos = s.Length == 0; if (!bos) { PlayerPrefs.SetString(Anahtar + "_bozuk", s); PlayerPrefs.Save(); } foreach (string y in NHKayit.Yedekler(Yuva)) if ((d = Coz(y)) != null) { s = y; break; }   // bozuk metin yedeklenmesin
            uyari = d != null ? bos ? "Kaydın kaybolmuştu, son yedekten açıldı" : "Kaydın bozulmuştu, son yedekten açıldı" : bos ? null : "Kaydın okunamadı ve yedek yok; bozuk kayıt saklandı";
        }
        public static bool KonumVar(out Vector2 p) { p = new Vector2(d.kx, d.kz); return d.konum; } public static float Saat => d.saat;
        /// <summary>Otomatik kayıt: dakikada bir yer ve saat, on dakikada bir dosya yedeği.</summary>
        public static void Oto(Vector3 p, float saat, float dt, bool hemen = false)
        {
            if (uyari != null) { NHHud.Toast(uyari); uyari = null; } if (kilit) return; oto += dt; yedek += dt; if (oto < 60 && !hemen) return; oto = 0; d.saat = saat;
            if (p.y > -5 && p.y < 300 && !NHWorld.IsWater(p.x, p.z)) { d.konum = true; d.kx = p.x; d.kz = p.z; }   // iç mekân katları ve deniz başlangıç yeri olmaz
            Write(); if (yedek >= 600 || hemen) { yedek = 0; NHKayit.Yedekle(Yuva, PlayerPrefs.GetString(Anahtar, "")); }
        }
        public static void Write() { if (kilit) return; d.surum = Surum; PlayerPrefs.SetString(Anahtar, JsonUtility.ToJson(d)); PlayerPrefs.Save(); }
        public static string TL(long v) { if (nf == null) nf = new System.Globalization.NumberFormatInfo { NumberGroupSeparator = "." }; return v.ToString("#,0", nf) + " TL"; }
        public static bool Pay(long v) { if (d.money < v) { NHHud.Toast("Paran yetmiyor: " + TL(v) + " gerekli"); return false; } d.money -= v; Write(); NHSes.Cal("cash_register", .35f); NHAudio.Play(NHAudio.Sfx.Arrive, .5f, 1.3f); return true; }
        public static void Earn(long v) { d.money += v; Write(); NHAudio.Play(NHAudio.Sfx.Arrive, .7f); }
        public static void AddCar(NHCarSpec s) { s.owned = true; s.id = "C" + System.Guid.NewGuid().ToString("N"); d.cars.Add(s); Write(); }
        public static void RemoveCar(NHCarSpec s) { d.cars.RemoveAll(c => c.id == s.id); Write(); }
        public static int Ammo(int i) => d.ammo[i]; public static void AddAmmo(int i, int n) { d.ammo[i] = Mathf.Max(0, d.ammo[i] + n); Write(); }
        public static void AddGun(int i) { d.guns |= 1 << i; Write(); } public static bool HasGun(int i) => (d.guns & 1 << i) != 0 || NHLootSystem.HasGun(i); public static void AddFurn(int i) { d.furn |= 1 << i; Write(); } public static bool HasFurn(int i) => (d.furn & 1 << i) != 0;
        public static long Value(NHCarSpec s) { long v = CarPrice[s.type] * 60 / 100; for (int k = 0; k < NHGarage.Parts.Length; k++) v += NHGarage.Parts[k].Cost(s.Get(k)) / 2; return s.owned ? v : v * 35 / 100; }
    }

    /// <summary>Modifiye kataloğu.</summary>
    public static class NHGarage
    {
        public struct Part { public string cat, name; public string[] opt; public int step; public int Cost(int v) => v <= 0 ? 0 : step * (name == "Renk" || name == "Jant rengi" || name == "Vinil rengi" ? 1 : v); }
        private static Part P(string c, string n, int step, params string[] o) => new Part { cat = c, name = n, step = step, opt = o };
        private static string[] Num(int n, string p) { string[] a = new string[n]; for (int i = 0; i < n; i++) a[i] = p + " " + (i + 1); return a; }
        public static readonly string[] Cats = { "BOYA", "KAPORTA", "JANT", "NEON VE CAM", "PERFORMANS" };
        public static readonly Part[] Parts =
        {
            P("BOYA", "Renk", 18000, Num(28, "Renk")), P("BOYA", "Boya tipi", 22000, "Metalik", "Mat", "Krom"), P("KAPORTA", "Ön tampon", 14000, "Standart", "Sokak", "Yarış", "Agresif", "Siber"), P("KAPORTA", "Arka tampon", 13000, "Standart", "Sokak", "Difüzör", "Agresif", "Siber"), P("KAPORTA", "Yan etek", 9000, "Standart", "İnce", "Kanatlı", "Neon şeritli"), P("KAPORTA", "Kaput", 12000, "Standart", "Hava girişli", "Çift kepçe", "Karbon"), P("KAPORTA", "Rüzgarlık", 15000, "Yok", "Dudak", "Sokak", "GT kanat", "Çift kat", "Uçak kuyruğu"),
            P("JANT", "Jant modeli", 11000, "Çelik", "5 kollu", "10 kollu", "Yıldız", "Türbin", "Tam disk"), P("JANT", "Jant rengi", 6000, "Krom", "Siyah", "Beyaz", "Altın", "Kırmızı", "Mavi", "Bakır", "Sarı"), P("JANT", "Jant boyutu", 9000, "Standart", "+1 inç", "+2 inç", "+3 inç"), P("NEON VE CAM", "Cam filmi", 5000, "Açık", "Koyu"), P("NEON VE CAM", "Alt neon", 9000, "Yok", "Turkuaz", "Pembe", "Mavi", "Yeşil", "Mor", "Kırmızı", "Turuncu", "Beyaz"), P("BOYA", "Vinil", 8000, "Yok", "Çift şerit", "Yan şerit", "Alev", "Dama", "Tribal", "Yarış numarası"), P("BOYA", "Vinil rengi", 3000, Num(28, "Renk")),
            P("KAPORTA", "Süspansiyon", 10000, "Standart", "Alçak", "Çok alçak", "Yere yapışık"), P("KAPORTA", "Egzoz", 7000, "Standart", "Çift çıkış", "Top egzoz", "Dörtlü"), P("PERFORMANS", "Motor", 60000, "Stok", "Stage 1", "Stage 2", "Stage 3"), P("PERFORMANS", "Turbo", 45000, "Yok", "Küçük", "Büyük", "Çift turbo"), P("PERFORMANS", "Lastik", 25000, "Stok", "Sokak", "Yarış"), P("PERFORMANS", "Fren", 22000, "Stok", "Spor", "Yarış"), P("PERFORMANS", "Nitro", 40000, "Yok", "Sokak", "Yarış", "Siber")
        };
    }
}
