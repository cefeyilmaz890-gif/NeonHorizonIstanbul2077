using System;
using System.Collections.Generic;
using UnityEngine;

namespace NeonHorizon
{
    /// <summary>
    /// Defne'nin kendisi (Moda'daki dükkânının önünde, 10-02 arası) ve diyalog grafiğinin oyuna bağlandığı yer.
    /// NHSocial konuşma ekranını sağlar: Goster, Yaninda ve Ara kancalarını kurulumda doldurur.
    /// </summary>
    public class NHDefne : MonoBehaviour
    {
        public const string Dukkan = "Cızırtı Plak ve Kahve"; private const int Ac = 10, Kapa = 2;
        // ------------------------------------------------------------ KANCALAR (NHSocial.Setup doldurur)
        /// <summary>Bir akışı konuşma ekranında oynatır.</summary>
        public static Action<NHAkis> Goster; /// <summary>"Kerem" ya da "Lara" şu an oyuncunun yanında mı?</summary>
        public static Func<string, bool> Yaninda; /// <summary>Kerem ya da Lara'yı NHSocial üzerinden arar (buluşma, yanına çağırma orada).</summary>
        public static Action<string> Ara;
        /// <summary>Kaydın nereye yazılacağı; boşsa PlayerPrefs "NH_diyalog".</summary>
        public static Action<string> KayitYaz; public static Func<string> KayitOku;

        private static NHDefne ben; private static NHGraf graf; private static readonly NHDurum durum = new NHDurum(); private static Baglam bag; private static bool telefonda; private static System.Random zar = new System.Random();
        private NHPlayer player; private NHHud hud; private NHAtmosphere atmo; private NHMap map; private NHSocial social; private NHHumanoid govde; private Vector3 yer; private float yon, kayitT;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Sifirla() { ben = null; graf = null; bag = null; Goster = null; Yaninda = null; Ara = null; KayitYaz = null; KayitOku = null; telefonda = false; durum.Yukle(""); zar = new System.Random(); }

        public static bool Hazir => ben != null; public static NHGraf Graf => graf ?? (graf = Kur()); public static NHDurum Durum => durum;
        /// <summary>Kodun başlattığı gruplar; denetçi boş olanı bildirir.</summary>
        public static readonly string[] Gruplar = { "defne", "cift", "uclu", "ekip", "kerem", "lara", "sokak", "sms", "gelen", "ara_defne", "ara_riza", "ara_muhtar" };
        public static readonly string[] DisHedef = { "hedef:cizirti" };
        /// <summary>Metinlerden grafiği kurar. Unity olmadan da çalışır.</summary>
        public static NHGraf Kur() => new NHGraf().Ekle("Defne", NHDefneMetinDefne.Metin).Ekle("Arkadas", NHDefneMetinArkadas.Metin).Ekle("Sokak", NHDefneMetinSokak.Metin).Ekle("Telefon", NHTelefonMetin.Metin);
        /// <summary>Bütün diyalogları denetler; boş liste temiz demektir.</summary>
        public static List<string> Denetle() { HashSet<string> s = new HashSet<string>(); foreach (NHMapData.District d in NHMapData.Districts) s.Add(d.name); return Graf.Denetle(s, Gruplar, DisHedef); }

        public static NHDefne Kur(Transform kok, NHPlayer p, NHHud h, NHAtmosphere a, NHMap m, NHSocial s)
        {
            GameObject g = new GameObject("Defne_ve_Telefon"); g.transform.SetParent(kok, false); NHDefne d = g.AddComponent<NHDefne>(); ben = d; d.player = p; d.hud = h; d.atmo = a; d.map = m; d.social = s; bag = new Baglam();
            if (Application.isEditor) foreach (string e in Denetle()) Debug.LogWarning("[Diyalog] " + e);
            d.yer = NeonHorizonGame.SpawnPoint(NHWorld.ToWorld(new Vector2(2.55f, 2.95f)), out d.yon); 
            foreach (NHOda.Kapi q in NHOda.Kapilar()) if (q.tur == NHOda.Tur.Plak) { d.yer = new Vector3(q.p.x, NHWorld.SurfaceY(q.p.x, q.p.y), q.p.y); d.yon = q.yaw; } m.pois.Add(new NHMap.Poi { name = Dukkan, p = new Vector2(d.yer.x, d.yer.z), icon = 16, cat = 5 }); d.govde = NHRig.Make("Defne", g.transform); if (d.govde == null) d.govde = NHModels.MakeHuman(2, g.transform); d.govde.gameObject.SetActive(false);
            NHTelefon.Kur(g.transform, p, h, a, m, s); Yukle(KayitOku != null ? KayitOku() : PlayerPrefs.GetString("NH_diyalog", "")); return d;
        }

        // ------------------------------------------------------------ KAYIT
        [Serializable] private class Paket { public string durum = "", telefon = ""; }
        public static string Kaydet() => JsonUtility.ToJson(new Paket { durum = durum.Kaydet(), telefon = NHTelefon.Kaydet() });
        public static void Yukle(string s) { Paket p = null; if (!string.IsNullOrEmpty(s)) try { p = JsonUtility.FromJson<Paket>(s); } catch (ArgumentException) { Debug.LogWarning("[Diyalog] Kayıt okunamadı, boş başlıyor"); } durum.Yukle(p?.durum); if (durum.Al("defne") == 0) durum.Yaz("defne", 40); NHTelefon.Yukle(p?.telefon); durum.Kirli = false; }
        private static void Yaz() { durum.Kirli = false; NHTelefon.Kirli = false; string s = Kaydet(); if (KayitYaz != null) KayitYaz(s); else { PlayerPrefs.SetString("NH_diyalog", s); PlayerPrefs.Save(); } }
        private void OnDestroy() { if (ben != this) return; if (durum.Kirli || NHTelefon.Kirli) Yaz(); ben = null; }

        // ------------------------------------------------------------ SOHBET BAŞLATMA
        public static NHAkis Akis() => new NHAkis(Graf, bag, durum); public static INHBaglam Bag => bag;
        /// <summary>Gruptan uygun bir sohbeti başlatır; yoksa false (çağıran eski davranışına döner).</summary>
        public static bool Basla(string grup, bool tel = false)
        {
            if (ben == null || Goster == null) return false; telefonda = tel; NHDugum d = Graf.Giris(grup, bag, durum); if (d == null) { telefonda = false; return false; } Goster(Akis().Basla(d)); return true;
        }
        /// <summary>Belirli bir düğümden başlatır (görevler, gelen aramalar).</summary>
        public static bool Oynat(string dugum, bool tel = false) { NHDugum d = Graf.Bul(dugum); if (ben == null || Goster == null || d == null) return false; telefonda = tel; Goster(Akis().Basla(d)); return true; }
        /// <summary>Kerem ya da Lara ile sohbet. İkisi de yanındaysa bazen üçlü konuşma açılır.</summary>
        public static bool Sohbet(string ad, bool tel)
        {
            if (ben == null || Yaninda == null) return false; if (!tel && Yaninda("Kerem") && Yaninda("Lara") && zar.Next(100) < 45 && Basla("ekip")) return true;
            if (tel) { NHDugum d = Graf.Bul(ad == "Lara" ? "lar_tel_nasil" : "ker_tel_nasil"); if (d != null && durum.Gorulme(d.id) == 0) return Oynat(d.id, true); if (zar.Next(3) == 0 && d != null) return Oynat(d.id, true); }
            return Basla(ad == "Lara" ? "lara" : "kerem", tel);
        }
        /// <summary>10.00-02.00 açık. Tanışana kadar hep açık: oyun 21.30'da başlıyor, oyuncu onu kaçırmasın.</summary>
        public bool Acik => durum.Al("def_tanis") == 0 || atmo.hour >= Ac || atmo.hour < Kapa;
        private float davetT = 25; private bool davet;
        /// <summary>Kerem, Ceyhun'u Defne'yle tanışmaya çağırır ve dükkânı haritada işaretler. Tanışılana kadar her oturumda bir kez.</summary>
        private void Davet(float dt)
        {
            if (davet || !NHSave.Met || social.Open || NHTelefon.Mesgul || durum.Al("def_tanis") != 0 || player.Frozen || (davetT -= dt) > 0) return; davet = true;
            NHTelefon.Mesaj("Kerem", "C, Defne seni soruyor. Moda'daki dükkâna bir uğra, " + Dukkan + ". Kahvesi iyidir, plaklara dokunma, sayıyor."); if (!map.HasTarget) HaritadaGoster();
        }
        public static Vector3 Yer => ben != null ? ben.yer : Vector3.zero;
        /// <summary>Oyuncu Defne'nin yanında mı? İpucu yazısını da verir.</summary>
        public static bool Yakin(Vector3 p, out string ipucu) { ipucu = ""; if (ben == null || !ben.govde.gameObject.activeSelf || ben.icYer == null || (ben.icYer.Value - p).sqrMagnitude > 3.1f * 3.1f) return false; ipucu = durum.Al("def_tanis") != 0 ? "[C] Defne ile konuş" : "[C] Plakçıya selam ver"; return true; }
        /// <summary>Dükkânda konuşma: yanında kim varsa ona göre ikili, üçlü ya da baş başa.</summary>
        public static void Konus()
        {
            if (ben == null) return; if (ben.govde is NHRig r) r.LookAt(ben.player.transform.position + Vector3.up * 1.6f); bool k = Yaninda != null && Yaninda("Kerem"), l = Yaninda != null && Yaninda("Lara");
            if (durum.Al("def_tanis") != 0 && k && zar.Next(100) < 75 && Basla(l ? "uclu" : "cift")) return; Basla("defne");
        }
        public static void HaritadaGoster() { if (ben == null) return; ben.map.SetTarget(new Vector2(ben.yer.x, ben.yer.z)); NHHud.Toast(Dukkan + " haritada işaretlendi"); }

        private Vector3? icYer;
        /// <summary>Dükkâna girilince Defne tezgâhın arkasında durur; çıkınca (null) görünmez.</summary>
        public static void Ice(Vector3? p, float yaw = 180) { if (ben == null) return; ben.icYer = p; if (p == null) { ben.govde.gameObject.SetActive(false); return; } ben.yonIc = yaw; ben.govde.transform.SetPositionAndRotation(p.Value, Quaternion.Euler(0, yaw, 0)); }
        private float yonIc;
        private void Update()
        {
            if (hud == null || !hud.done || hud.hidden) return; float dt = Time.deltaTime; if (telefonda && !social.Open) telefonda = false; Davet(dt);
            Vector3 yer = icYer ?? this.yer; bool on = Acik && icYer != null; if (govde.gameObject.activeSelf != on) govde.gameObject.SetActive(on);
            if (on)
            {
                Vector3 d = player.WorldPos - yer; float hedef = d.x * d.x + d.z * d.z < 36 ? Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg : yonIc; float a = Mathf.MoveTowardsAngle(govde.transform.eulerAngles.y, hedef, 120 * dt); govde.transform.SetPositionAndRotation(yer, Quaternion.Euler(0, a, 0)); if (player.Dancing && d.sqrMagnitude < 64) govde.Pose(2, Time.time); else govde.Animate(0, true, dt);
            }
            if ((kayitT -= dt) < 0) { kayitT = 6; if ((durum.Kirli || NHTelefon.Kirli) && !social.Open) Yaz(); }
        }

        // ------------------------------------------------------------ OYUN BAĞLANTISI
        private sealed class Baglam : INHBaglam
        {
            private int Bolge => NHWorld.DistrictAt(ben.player.WorldPos.x, ben.player.WorldPos.z);
            public string Semt { get { int d = Bolge; return d < 0 ? "" : NHMapData.Districts[d].name; } }
            public int Al(string ad)
            {
                switch (ad)
                {
                    case "saat": return (int)ben.atmo.hour; case "gece": return ben.atmo.hour >= 20 || ben.atmo.hour < 6 ? 1 : 0; case "yagmur": return ben.atmo.RainAmount > .25f ? 1 : 0; case "para": return (int)Math.Min(NHSave.Money, int.MaxValue); case "itibar": return NHSave.Rep(Bolge); case "zengin": return NHMapData.Wealth(Bolge);
                    case "kerem": return NHSave.Kerem; case "lara": return NHSave.Lara; case "ask": return NHSave.Love ? 1 : 0; case "araba": return NHSave.Cars.Count; case "silah": return NHSave.Guns != 0 ? 1 : 0; case "telefonda": return telefonda ? 1 : 0; case "yaninda_kerem": return Yaninda != null && Yaninda("Kerem") ? 1 : 0; case "yaninda_lara": return Yaninda != null && Yaninda("Lara") ? 1 : 0; default: return durum.Al(ad);
                }
            }
            public void Etki(string ad, char op, int v, string arg)
            {
                if (op == ':') { if (ad == "hedef") HaritadaGoster(); else if (ad == "sms") NHTelefon.KonusmaBaslat(arg, 6); else if (ad == "haber") NHTelefon.HaberYayinla(arg); else if (ad == "olay") NHTelefon.Olay(arg); return; }
                int f = op == '-' ? -v : v;
                switch (ad)
                {
                    case "para": if (f > 0) NHSave.Earn(f); break; case "itibar": NHSave.Rep(Bolge, op == '=' ? v - NHSave.Rep(Bolge) : f); break; case "saat": ben.atmo.hour = ((op == '=' ? v : ben.atmo.hour + f) % 24 + 24) % 24; break; case "ask": NHSave.Love = f > 0; break;
                    case "kerem": NHSave.Bond(false, op == '=' ? v - NHSave.Kerem : f); break; case "lara": NHSave.Bond(true, op == '=' ? v - NHSave.Lara : f); break;
                    case "defne": durum.Yaz(ad, Mathf.Clamp(op == '=' ? v : durum.Al(ad) + f, 1, 100)); break; default: durum.Yaz(ad, op == '=' ? v : durum.Al(ad) + f); break;
                }
            }
            public bool Ode(int tl) => NHSave.Pay(tl); public int Rastgele(int n) => zar.Next(n);
        }
    }
}
