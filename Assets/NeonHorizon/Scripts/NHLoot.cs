using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

namespace NeonHorizon
{
    public enum NHLootCat { Silah, Mermi, Saglik, Yiyecek, Giyim, Parca, Hurda, Nakit }
    /// <summary>Ganimetin çıktığı yer; tür dağılımını ve boş çıkma olasılığını belirler, kademe yüzdelerini değiştirmez.</summary>
    public enum NHLootSource { Cop, Sandik, Dolap, Bagaj, Depo, Tekne, Cati, Sivil, Cete, Polis, Sirket }
    public enum NHZorluk { Kolay, Normal, Zor, Efsane }

    public class NHLootDef
    {
        public string id, name, desc; public NHLootCat cat;
        /// <summary>Çıkabileceği kademe aralığı (0 Hurda .. 4 Efsane).</summary>
        public int lo, hi;
        /// <summary>Satış fiyatı (lo kademesinde, tane başına, TL). Silahta kullanılmaz.</summary>
        public long value; public int stack = 1;
        /// <summary>Silah/mermi: NHWeapons.All sırası. Giyim: 0 gövde, 1 baş, 2 ayak, 3 uğur.</summary>
        public int slot = -1;
        /// <summary>Sağlık/yiyecek: can. Giyim: zırh; uğurda yüzde şans.</summary>
        public float power; public float armor;
    }

    /// <summary>Çantadaki ya da yerdeki tek yığın. Silah ve giyim değerleri tohumdan türer, bu yüzden kayıtta yalnız tohum durur.</summary>
    public class NHLootItem
    {
        public NHLootDef def; public int tier, n = 1; public int seed; public bool eq; private string label;
        public string Name => label ?? (label = NHLoot.NameOf(this));
        public bool Unique => def.cat == NHLootCat.Silah || def.cat == NHLootCat.Giyim;
        public bool Same(NHLootItem o) => !Unique && o.def == def && o.tier == tier;
        public NHLootItem Copy(int count) => new NHLootItem { def = def, tier = tier, seed = seed, n = count };
    }

    /// <summary>Silahın temel değerlerine uygulanan çarpanlar (1 = NHWeapons.All'daki değer).</summary>
    public struct NHLootStats { public float dmg, rate, spread, reload, mag, kick; }

    /// <summary>Kademeler, eşya kataloğu ve tohumla belirlenen atış. Unity sahnesine ihtiyaç duymaz.</summary>
    public static class NHLoot
    {
        public const int Tiers = 5;
        public static readonly string[] TierName = { "Hurda", "Esnaf İşi", "Usta İşi", "Holding Malı", "Efsane" };
        public static readonly float[] Base = { .50f, .27f, .14f, .07f, .02f };
        public static readonly Color[] TierColor = { new Color(.66f, .68f, .72f), new Color(.3f, .92f, .42f), new Color(.25f, .6f, 1f), new Color(.74f, .36f, 1f), new Color(1f, .77f, .2f) };
        /// <summary>Vuruş başına temel hasar (NHWeapons.All sırası; pompalıda saçma başına, bomba ve rokette merkezde).</summary>
        public static readonly float[] GunDamage = { 27, 18, 14, 31, 58, 150, 28, 170, 260 };
        private static readonly float[] sellGun = { .06f, .11f, .19f, .32f, .55f }, sellUp = { 1, 1.6f, 2.6f, 4.5f, 9f };

        private static NHLootDef Gun(int i, string id, string name, int lo, string desc) => new NHLootDef { id = id, cat = NHLootCat.Silah, slot = i, name = name, lo = lo, hi = 4, desc = desc };
        private static NHLootDef Ammo(int i, string id, string name, int lo, int hi, int stack, string desc) => new NHLootDef { id = id, cat = NHLootCat.Mermi, slot = i, name = name, lo = lo, hi = hi, stack = stack, desc = desc };
        private static NHLootDef Use(NHLootCat c, string id, string name, int lo, int hi, long v, float heal, string desc, float armor = 0) => new NHLootDef { id = id, cat = c, name = name, lo = lo, hi = hi, value = v, stack = 10, power = heal, armor = armor, desc = desc };
        private static NHLootDef Wear(int slot, string id, string name, int lo, int hi, long v, float p, string desc) => new NHLootDef { id = id, cat = NHLootCat.Giyim, slot = slot, name = name, lo = lo, hi = hi, value = v, power = p, desc = desc };
        private static NHLootDef Misc(NHLootCat c, string id, string name, int t, long v, string desc) => new NHLootDef { id = id, cat = c, name = name, lo = t, hi = t, value = v, stack = c == NHLootCat.Parca ? 50 : 10, desc = desc };

        /// <summary>Kayıtta id yazılır: id'leri değiştirme, sıra serbest.</summary>
        public static readonly NHLootDef[] Defs =
        {
            Gun(0, "s_tabanca", "Neon-9", 0, "Beline tak, montu kapat, kimseye gösterme. Zaten herkeste var."),
            Gun(1, "s_smg", "Poyraz", 0, "Adı gibi: birden eser, şarjörü götürür."),
            Gun(2, "s_pompali", "Lodos", 0, "Yakından tartışmaya nokta koyar. Uzaktan sadece gürültü."),
            Gun(3, "s_tufek", "Boğaz-77", 1, "İki yakayı da görür, ikisine de yetişir."),
            Gun(4, "s_agir", "Kartal", 1, "Bileği zayıf olana verme, dişini kırar."),
            Gun(5, "s_keskin", "Ayaz", 2, "Karşı kıyıdaki çaycının bardağını sayar."),
            Gun(6, "s_makineli", "Fırtına", 2, "Komşular şikâyetçi. Şikâyetler de delik deşik."),
            Gun(8, "s_roket", "Kasırga", 3, "Park yeri kavgası için fazla, holding kapısı için tam."),

            Ammo(0, "m_tabanca", "Tabanca Mermisi", 0, 2, 240, "Poşette satılıyor. Poşet ayrıca ücretli."),
            Ammo(1, "m_smg", "Poyraz Mermisi", 0, 3, 320, "Kiloyla alınır, saniyeyle biter."),
            Ammo(2, "m_pompali", "Lodos Fişeği", 0, 3, 80, "İçinde saçma var. Tam anlamıyla saçma."),
            Ammo(3, "m_tufek", "Boğaz Mermisi", 1, 4, 300, "Usta sayarak vermiş, yine de iki eksik."),
            Ammo(4, "m_agir", "Kartal Mermisi", 1, 4, 90, "Tanesi çay parası. Demli çay."),
            Ammo(5, "m_keskin", "Ayaz Mermisi", 2, 4, 50, "Tek tek kâğıda sarılmış, bayram şekeri gibi."),
            Ammo(6, "m_makineli", "Fırtına Şeridi", 2, 4, 500, "Metreyle satılır. Kumaşçıdan değil."),
            Ammo(7, "m_bomba", "El Bombası", 1, 4, 12, "Pimi çektikten sonra elinde tutma. Yazıyor üstünde."),
            Ammo(8, "m_roket", "Kasırga Roketi", 3, 4, 6, "Kargoya verme, soruyorlar."),

            Use(NHLootCat.Saglik, "h_bant", "Yara Bandı", 0, 0, 60, 12, "Çizgi filmli. Kanı durdurmuyor ama moral veriyor."),
            Use(NHLootCat.Saglik, "h_kolonya", "Limon Kolonyası", 0, 1, 90, 18, "Yaraya da dökülür, misafire de tutulur."),
            Use(NHLootCat.Saglik, "h_merhem", "Anneanne Merhemi", 1, 2, 280, 35, "İçinde ne var kimse bilmiyor. İşe yarıyor, sorma."),
            Use(NHLootCat.Saglik, "h_dikis", "Dikiş Tabancası", 2, 3, 900, 60, "Terzi Hayri'nin icadı. Paça da yapar."),
            Use(NHLootCat.Saglik, "h_holding", "Yönetici Sağlık Paketi", 3, 4, 2600, 100, "Kapağında poliçe numarası var. Sahibi artık sigortasız.", 25),
            Use(NHLootCat.Saglik, "h_serum", "İkinci Şans Serumu", 4, 4, 9000, 100, "Etiketinde 'iade edilmez' yazıyor. Neyin iadesi, belirsiz.", 75),

            Use(NHLootCat.Yiyecek, "y_simit", "Dünkü Simit", 0, 0, 15, 14, "Sert ama sadık. Gerekirse atılır."),
            Use(NHLootCat.Yiyecek, "y_cay", "İnce Belli Çay", 0, 1, 25, 16, "Çatışma arasında bile demlenir. Şeker sorma, ayıp."),
            Use(NHLootCat.Yiyecek, "y_midye", "Midye Dolma", 1, 1, 90, 24, "Saymayı bırakınca fiyatı öğreniyorsun."),
            Use(NHLootCat.Yiyecek, "y_balik", "Balık Ekmek", 1, 2, 160, 34, "Kılçığı ayıklanmış diyorlar. Diyorlar."),
            Use(NHLootCat.Yiyecek, "y_kumpir", "Tam Dolu Kumpir", 2, 3, 320, 48, "İçinde patates de var, ararsan."),
            Use(NHLootCat.Yiyecek, "y_baklava", "Yarım Kilo Baklava", 3, 3, 1100, 70, "Gerçek fıstık. 2077'de bunun adı servet."),
            Use(NHLootCat.Yiyecek, "y_kofte", "Anne Köftesi", 4, 4, 3500, 100, "Saklama kabını geri götürmezsen asıl belayı o zaman gör.", 20),

            Wear(0, "g_esofman", "Pazar Eşofmanı", 0, 0, 180, 5, "Dizleri çıkmış, hatıraları içinde kalmış."),
            Wear(1, "g_bere", "Hala Örgüsü Bere", 0, 1, 120, 3, "Kurşun geçirir, laf geçirmez."),
            Wear(2, "g_terlik", "Taşlı Terlik", 0, 0, 90, 1, "Hem ayakkabı hem uzaktan müdahale aracı."),
            Wear(0, "g_kurye", "Kurye Montu", 1, 1, 900, 12, "Cebinde teslim edilmemiş bir lahmacun faturası."),
            Wear(3, "g_nazar", "Nazar Boncuğu", 1, 2, 700, 7, "Çatlarsa görevini yapmış demektir."),
            Wear(1, "g_kask", "Motorcu Kaskı", 2, 2, 1900, 11, "Dirsekte değil başta taşıyınca çalışıyor."),
            Wear(0, "g_deri", "Astarı Zırhlı Deri Ceket", 2, 2, 5200, 24, "Terzi 'biraz ağır durur' dedi. Beş kilo."),
            Wear(2, "g_bot", "Çelik Burun Bot", 2, 3, 1500, 8, "Sehpa kenarına karşı kesin çözüm."),
            Wear(0, "g_takim", "Kurumsal Zırhlı Takım", 3, 3, 21000, 40, "Toplantıda şık, çatışmada daha şık."),
            Wear(1, "g_vizor", "Güvenlik Vizörü", 3, 4, 9000, 18, "Yemekhane menüsü hâlâ köşede akıyor."),
            Wear(0, "g_zirh", "Kapalıçarşı Zırhı", 4, 4, 90000, 60, "Dört yüz yıllık desen, bu sabahki alaşım. Pazarlık yok."),
            Wear(3, "g_muska", "Muska 2.0", 4, 4, 48000, 28, "Hoca yazmış, torunu derlemiş."),

            Misc(NHLootCat.Parca, "p_vida", "Vida Kavanozu", 0, 40, "Hepsi farklı boy. Aradığın yok."),
            Misc(NHLootCat.Parca, "p_yay", "Sağlam Yay", 1, 160, "Kalemden çıkma değil. Galiba."),
            Misc(NHLootCat.Parca, "p_namlu", "Torna İşi Namlu", 2, 700, "Ümraniye sanayide, öğle paydosunda yapılmış."),
            Misc(NHLootCat.Parca, "p_cip", "Zimmetli Nişan Çipi", 3, 3200, "Seri numarası kazınmış, vicdanı da."),
            Misc(NHLootCat.Parca, "p_cekirdek", "Prototip Çekirdek", 4, 24000, "Sıcak. Kimse neden sıcak olduğunu söylemiyor."),

            Misc(NHLootCat.Hurda, "j_corap", "Tek Çorap", 0, 10, "Diğer teki makinede kaldı, 2061'den beri."),
            Misc(NHLootCat.Hurda, "j_kumanda", "Pilsiz Kumanda", 0, 35, "Arkası bantlı. Her evde bir tane."),
            Misc(NHLootCat.Hurda, "j_semsiye", "Lodos Yemiş Şemsiye", 0, 25, "Beş saniye şemsiye, ömür boyu heykel."),
            Misc(NHLootCat.Hurda, "j_semaver", "Semaver Kapağı", 1, 140, "Semaveri kim aldıysa hâlâ bunu arıyor."),
            Misc(NHLootCat.Hurda, "j_okey", "Eksik Okey Takımı", 1, 190, "Kırmızı on üç yok. Masada bir suskunluk var."),
            Misc(NHLootCat.Hurda, "j_plak", "Çizik Taş Plak", 2, 750, "Aynı yerde takılıyor ama güzel yerde."),
            Misc(NHLootCat.Hurda, "j_jeton", "Antika Vapur Jetonu", 2, 620, "Turnike çoktan yok, jeton hâlâ umutlu."),
            Misc(NHLootCat.Hurda, "j_hisse", "Batık Holding Hissesi", 3, 3400, "Kâğıdı kaliteli. Teselli bu."),
            Misc(NHLootCat.Hurda, "j_top", "İmzalı Derbi Topu", 3, 4100, "İmza kimin diye sorma, kavga çıkıyor."),
            Misc(NHLootCat.Hurda, "j_muhur", "Padişah Mührü (Belki)", 4, 30000, "Satıcı yemin etti. İki kere etti, o şüpheli."),

            new NHLootDef { id = "nakit", cat = NHLootCat.Nakit, name = "Nakit", lo = 0, hi = 4, value = 1, stack = 1 << 30, desc = "Dijital çağda hâlâ iz bırakmayan tek şey." }
        };

        // Silah, Mermi, Saglik, Yiyecek, Giyim, Parca, Hurda ağırlıkları + boş çıkma olasılığı
        private static readonly float[][] src =
        {
            new[] { 1f, 3, 2, 14, 8, 14, 58, .45f }, new[] { 16f, 24, 14, 6, 14, 16, 10, 0 }, new[] { 4f, 8, 16, 16, 30, 6, 20, .25f }, new[] { 8f, 14, 10, 8, 14, 28, 18, .2f }, new[] { 12f, 22, 8, 4, 8, 34, 12, .1f }, new[] { 10f, 16, 14, 26, 14, 10, 10, .15f }, new[] { 14f, 20, 12, 12, 10, 16, 16, .2f },
            new[] { 2f, 3, 8, 28, 12, 7, 40, .55f }, new[] { 14f, 34, 12, 10, 10, 10, 10, .2f }, new[] { 10f, 40, 26, 8, 10, 4, 2, .3f }, new[] { 14f, 28, 20, 3, 12, 20, 3, .1f }
        };
        private static Dictionary<string, NHLootDef> byId;
        public static NHLootDef Find(string id)
        {
            if (byId == null) { Dictionary<string, NHLootDef> m = new Dictionary<string, NHLootDef>(Defs.Length); foreach (NHLootDef d in Defs) m.Add(d.id, d); byId = m; }
            return byId.TryGetValue(id, out NHLootDef r) ? r : null;
        }

        // ------------------------------------------------------------ ATIŞ
        /// <summary>Kademe çarpanı: 1 = tablo aynen. Şans -1..1 (uğur eşyası, siber donanım).</summary>
        public static float Bias(float luck, NHZorluk z) => (1 + .6f * Mathf.Clamp(luck, -1, 1)) * (z == NHZorluk.Kolay ? .9f : z == NHZorluk.Zor ? 1.15f : z == NHZorluk.Efsane ? 1.3f : 1f);
        /// <summary>Kademe olasılıkları (toplam 1). Her üst kademenin payı bir çarpan daha alır, sonra yeniden bölüştürülür. dst en az 5 uzunlukta.</summary>
        public static void Chances(float luck, NHZorluk z, float[] dst)
        {
            float b = Bias(luck, z), k = 1, sum = 0; for (int i = 0; i < Tiers; i++) { dst[i] = Base[i] * k; sum += dst[i]; k *= b; } for (int i = 0; i < Tiers; i++) dst[i] /= sum;
        }
        /// <summary>Aynı rng durumu + aynı şans + aynı zorluk = aynı kademe. Bellek ayırmaz.</summary>
        public static int RollTier(ref NHRng rng, float luck = 0, NHZorluk z = NHZorluk.Normal)
        {
            float b = Bias(luck, z), k = 1, sum = 0; for (int i = 0; i < Tiers; i++) { sum += Base[i] * k; k *= b; }
            float v = rng.Value * sum; k = 1; for (int i = 0; i < Tiers - 1; i++) { v -= Base[i] * k; if (v < 0) return i; k *= b; } return Tiers - 1;
        }
        private static NHLootCat RollCat(ref NHRng rng, NHLootSource s) { float[] w = src[(int)s]; float t = 0; for (int i = 0; i < 7; i++) t += w[i]; t *= rng.Value; for (int i = 0; i < 6; i++) if ((t -= w[i]) < 0) return (NHLootCat)i; return NHLootCat.Hurda; }
        /// <summary>Yerin boş çıkma payını da uygular; boşsa null.</summary>
        public static NHLootItem TryRoll(ref NHRng rng, NHLootSource s, float luck = 0, NHZorluk z = NHZorluk.Normal) => rng.Chance(src[(int)s][7]) ? null : Roll(ref rng, s, luck, z);
        /// <summary>Kesin bir eşya: önce kademe, sonra tür, sonra o kademede çıkabilen tanımlardan biri.</summary>
        public static NHLootItem Roll(ref NHRng rng, NHLootSource s, float luck = 0, NHZorluk z = NHZorluk.Normal) { int t = RollTier(ref rng, luck, z); return Make(ref rng, RollCat(ref rng, s), t); }
        public static NHLootItem Make(ref NHRng rng, NHLootCat c, int tier)
        {
            int n = 0; foreach (NHLootDef d in Defs) if (d.cat == c && d.lo <= tier && tier <= d.hi) n++;
            int k = rng.Int(0, n); foreach (NHLootDef d in Defs) if (d.cat == c && d.lo <= tier && tier <= d.hi && k-- == 0) return Make(ref rng, d, tier); return null;
        }
        public static NHLootItem Make(ref NHRng rng, NHLootDef d, int tier)
        {
            NHLootItem i = new NHLootItem { def = d, tier = Mathf.Clamp(tier, d.lo, d.hi), seed = rng.Int(1, 1 << 24) };
            if (d.cat == NHLootCat.Mermi) i.n = Mathf.Max(1, Mathf.RoundToInt(AmmoPack[d.slot] * (1 + .35f * (tier - d.lo)) * rng.Range(.7f, 1.3f))); else if (d.stack > 1 && d.cat != NHLootCat.Nakit && tier < 2) i.n = rng.Int(1, 4); return i;
        }
        private static readonly int[] AmmoPack = { 24, 40, 10, 36, 10, 6, 80, 2, 1 };
        public static NHLootItem Cash(int amount) => new NHLootItem { def = Find("nakit"), tier = amount >= 20000 ? 3 : amount >= 5000 ? 2 : amount >= 1000 ? 1 : 0, n = Mathf.Max(1, amount) };

        // ------------------------------------------------------------ DEĞERLER
        /// <summary>Silahın çarpanları: kademe tabanı + tohumdan gelen kişisel sapma.</summary>
        public static NHLootStats Stats(NHLootItem i)
        {
            NHRng r = new NHRng(i.seed); float q = i.tier * .11f; float R(float w) => (r.Value * 2 - 1) * w;
            return new NHLootStats { dmg = .85f + q * 1.35f + R(.08f), rate = 1 / (.94f + q * .5f + R(.06f)), spread = Mathf.Max(.35f, 1.2f - q * 1.1f + R(.12f)), reload = Mathf.Max(.45f, 1.12f - q * .8f + R(.08f)), mag = i.tier == 0 ? 1 : 1 + q * .9f + R(.1f), kick = Mathf.Max(.4f, 1.12f - q * .9f + R(.1f)) };
        }
        public static float Armor(NHLootItem i) => i.def.cat != NHLootCat.Giyim || i.def.slot == 3 ? 0 : Mathf.Round(i.def.power * (1 + .3f * (i.tier - i.def.lo)) * (.9f + new NHRng(i.seed).Value * .25f));
        public static float Luck(NHLootItem i) => i.def.cat != NHLootCat.Giyim || i.def.slot != 3 ? 0 : i.def.power * (1 + .3f * (i.tier - i.def.lo)) * .01f;
        public static float Heal(NHLootItem i) => Mathf.Min(100, i.def.power * (1 + .3f * (i.tier - i.def.lo)));
        /// <summary>Tane başına satış fiyatı (TL).</summary>
        public static long Price(NHLootItem i, long gunPrice = 0, long ammoPrice = 0, int mag = 1)
        {
            if (i.def.cat == NHLootCat.Nakit) return 0; if (i.def.cat == NHLootCat.Silah) return (long)(gunPrice * (double)(sellGun[i.tier] * (.9f + new NHRng(i.seed).Value * .2f))); if (i.def.cat == NHLootCat.Mermi) return System.Math.Max(1, ammoPrice / System.Math.Max(1, mag) / 6);
            return (long)(i.def.value * (double)(sellUp[i.tier] / sellUp[i.def.lo]));
        }
        private static readonly string[][] pre =
        {
            new[] { "Paslı", "Bantlı", "Emanet", "Üçüncü El" }, new[] { "Dükkân Tipi", "Pazarlıklı", "Veresiye" }, new[] { "Usta Ayarlı", "Sanayi Çıkması", "Tornadan Geçmiş" }, new[] { "Zimmetli", "Yönetim Kurulu", "İhale Fazlası" }
        };
        private static readonly string[] legend = { "Dede Yadigârı", "Karayel", "Kapı Çalan", "İki Yaka", "Son Söz", "Kız Kulesi Bekçisi", "Mahşer Günü", "", "Yıkım Kararı" };
        internal static string NameOf(NHLootItem i)
        {
            if (i.def.cat != NHLootCat.Silah) return i.def.name; if (i.tier == 4) return "\"" + legend[i.def.slot] + "\" " + i.def.name; string[] p = pre[i.tier]; return p[i.seed % p.Length] + " " + i.def.name;
        }

        // ------------------------------------------------------------ KENDİNİ SINAMA
        /// <summary>n atış yapar, ölçülen yüzdeleri döndürür (toplam 100). Aynı tohum her zaman aynı sonucu verir.</summary>
        public static float[] SelfTest(int n = 100000, int seed = 2077, float luck = 0, NHZorluk z = NHZorluk.Normal)
        {
            int[] c = new int[Tiers]; NHRng r = new NHRng(seed); for (int i = 0; i < n; i++) c[RollTier(ref r, luck, z)]++; float[] o = new float[Tiers]; for (int i = 0; i < Tiers; i++) o[i] = c[i] * 100f / n; return o;
        }
        /// <summary>Okunur sınama: katalog bütünlüğü, eşya atışında kademe korunuyor mu, ölçülen / beklenen yüzdeler. Hata yoksa "TAMAM" ile başlar.</summary>
        public static string SelfTestReport(int n = 100000, int seed = 2077)
        {
            System.Text.StringBuilder sb = new System.Text.StringBuilder(); bool ok = true; float[] want = new float[Tiers];
            for (int c = 0; c < 7; c++) for (int t = 0; t < Tiers; t++) { bool has = false; foreach (NHLootDef d in Defs) if ((int)d.cat == c && d.lo <= t && t <= d.hi) has = true; if (!has) { ok = false; sb.Append("Boş: ").Append((NHLootCat)c).Append(" / ").Append(TierName[t]).Append('\n'); } }
            for (int z = 0; z < 4; z++) for (int l = 0; l < 2; l++)
            {
                float luck = l * .5f; float[] m = SelfTest(n, seed + z * 10 + l, luck, (NHZorluk)z); Chances(luck, (NHZorluk)z, want); sb.Append((NHZorluk)z).Append(" şans ").Append(luck.ToString("0.0", CultureInfo.InvariantCulture)).Append(": ");
                for (int t = 0; t < Tiers; t++) { float p = want[t], tol = 5 * Mathf.Sqrt(p * (1 - p) / n) * 100; if (Mathf.Abs(m[t] - p * 100) > tol) ok = false; sb.Append(TierName[t]).Append(' ').Append(m[t].ToString("0.00", CultureInfo.InvariantCulture)).Append(" (").Append((p * 100).ToString("0.00", CultureInfo.InvariantCulture)).Append(")  "); } sb.Append('\n');
            }
            NHRng r = new NHRng(seed); for (int i = 0; i < 20000; i++) { NHRng a = r; int t = RollTier(ref a); NHLootItem x = Roll(ref r, (NHLootSource)(i % src.Length)); if (x == null || x.tier != t || x.n < 1 || x.n > x.def.stack) { ok = false; sb.Append("Bozuk atış ").Append(i).Append('\n'); break; } }
            return (ok ? "TAMAM\n" : "HATA\n") + sb;
        }
    }
}
