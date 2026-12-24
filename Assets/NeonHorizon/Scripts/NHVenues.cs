using System.Collections.Generic;
using UnityEngine;

namespace NeonHorizon
{
    public enum NHVenueType { Doner, Cafe5, Hotel, HotelClub, Kahve, NetCafe5, Mall, CityLife, Petrol, Police, Hospital, Fire, Gun, Furniture, Gallery, Mod, Club }

    /// <summary>İçine girilebilen mekanların listesi ve yer seçimi. Yeni mekan eklemek için Defs'e satır ekle.</summary>
    public static class NHVenues
    {
        /// <summary>Tek binalı küçük dükkânlar: arsalarının arkası bahçedir.</summary>
        /// <summary>Küçük dükkânın arsasında, öndeki yolun kaldırımının bittiği yerel z. Dükkân bunun önüne taşmaz.</summary>
        public static float OnKenar(Venue v)
        {
            if (v.on < 0) return v.on; Quaternion q = Quaternion.Euler(0, v.yaw, 0);
            for (float z = 0; z > -v.half.y; z -= .25f) for (int k = -1; k <= 1; k++)
            {
                Vector3 w = q * new Vector3(k * 10, 0, z); NHWorld.Edge e = NHWorld.Nearest(v.c.x + w.x, v.c.y + w.z, 40, 0x7F, out float d, out _);
                if (e != null && d - e.w * .5f - e.Walk < .1f) return v.on = Mathf.Min(z + .25f, -.01f);
            }
            return v.on = -v.half.y;
        }
        /// <summary>Küçük dükkânın orta z'si: önündeki tente ve masalar kaldırımın gerisinde kalır.</summary>
        public static float OrtaZ(Venue v) => v.type == NHVenueType.Doner ? -14.5f : OnKenar(v) + (v.type == NHVenueType.Kahve ? 12.1f : v.type == NHVenueType.Gun ? 9 : 13);
        /// <summary>Küçük dükkânın arka duvarının z'si; bahçe buradan başlar.</summary>
        public static float ArkaZ(Venue v) => OrtaZ(v) + (v.type == NHVenueType.Doner ? 8.5f : v.type == NHVenueType.Kahve ? 7.5f : v.type == NHVenueType.Gun ? 7 : 11);
        public static bool Kucuk(NHVenueType t) => t == NHVenueType.Gun || t == NHVenueType.Furniture || t == NHVenueType.Doner || t == NHVenueType.Kahve;
        public class Venue { public string name, sign; public NHVenueType type; public Vector2 km, c, half; public float yaw, on; public int icon; public bool free; }
        /// <summary>face: ön cephe yönü 0 güney, 1 batı, 2 kuzey, 3 doğu. free: konum birebir (blok ızgarasına oturmaz).</summary>
        private static Venue D(string n, string sign, NHVenueType t, float x, float z, int face, int icon, float hx = 0, float hz = 0) =>
            new Venue { name = n, sign = sign, type = t, km = new Vector2(x, z), yaw = face * 90f, icon = icon, free = hx > 0, half = hx > 0 ? new Vector2(hx, hz) : new Vector2(36, 36) };
        public static readonly List<Venue> All = new List<Venue>();

        private static List<Venue> Defs() => new List<Venue>
        {
            D("Wyndham Grand Kalamış", "WYNDHAM GRAND KALAMIŞ", NHVenueType.HotelClub, 3.90f, 4.50f, 0, 18, 56, 36),
            D("BeforeLife", "BeforeLife", NHVenueType.Club, 3.355f, 4.14f, 3, 19, 30, 34),
            D("Optimum Outlet", "OPTIMUM OUTLET", NHVenueType.Mall, 7.625f, 5.60f, 1, 21, 70, 62),
            D("Hilton Kozyatağı", "HILTON KOZYATAĞI", NHVenueType.Hotel, 7.355f, 5.60f, 3, 18, 42, 48),
            D("Petrol Ofisi", "PETROL OFİSİ", NHVenueType.Petrol, 7.615f, 5.79f, 1, 22, 34, 30),
            D("City's İstanbul", "CITY'S İSTANBUL", NHVenueType.CityLife, 7.80f, 6.62f, 0, 21, 105, 70),
            D("Kızılkayalar", "KIZILKAYALAR", NHVenueType.Doner, 5.05f, 4.55f, 0, 17),
            D("Buckstar Coffee", "BUCKSTAR COFFEE", NHVenueType.Cafe5, 2.17f, 5.05f, 1, 16),
            D("Bayramefendi Osmanlı Kahvecisi", "BAYRAMEFENDİ OSMANLI KAHVECİSİ", NHVenueType.Kahve, 9.10f, 8.40f, 0, 16),
            D("Ejutsu Internet Cafe", "EJUTSU INTERNET CAFE", NHVenueType.NetCafe5, 9.38f, 8.40f, 0, 20),
            D("Kadıköy Polis Karakolu", "POLİS", NHVenueType.Police, 3.10f, 5.85f, 0, 23), D("Üsküdar Polis Karakolu", "POLİS", NHVenueType.Police, 2.60f, 7.60f, 0, 23), D("Ataşehir Polis Karakolu", "POLİS", NHVenueType.Police, 7.95f, 7.95f, 0, 23), D("Bostancı Polis Karakolu", "POLİS", NHVenueType.Police, 8.50f, 4.60f, 0, 23), D("Büyükada Polis Karakolu", "POLİS", NHVenueType.Police, 7.20f, 1.60f, 0, 23),
            D("Kadıköy Devlet Hastanesi", "HASTANE", NHVenueType.Hospital, 4.10f, 6.20f, 0, 24), D("Göztepe Hastanesi", "HASTANE", NHVenueType.Hospital, 5.80f, 4.45f, 0, 24), D("Ümraniye Hastanesi", "HASTANE", NHVenueType.Hospital, 8.75f, 8.30f, 0, 24), D("Acıbadem Hastanesi", "HASTANE", NHVenueType.Hospital, 4.55f, 8.40f, 0, 24),
            D("Kadıköy İtfaiyesi", "İTFAİYE", NHVenueType.Fire, 2.50f, 5.65f, 0, 25), D("Erenköy İtfaiyesi", "İTFAİYE", NHVenueType.Fire, 6.75f, 4.45f, 0, 25), D("Ümraniye İtfaiyesi", "İTFAİYE", NHVenueType.Fire, 9.35f, 7.95f, 0, 25),
            D("Silah Dünyası Kadıköy", "SİLAH DÜNYASI", NHVenueType.Gun, 3.80f, 6.05f, 0, 26), D("Silah Dünyası Ümraniye", "SİLAH DÜNYASI", NHVenueType.Gun, 8.95f, 7.85f, 0, 26), D("Silah Dünyası Bostancı", "SİLAH DÜNYASI", NHVenueType.Gun, 8.05f, 4.55f, 0, 26),
            D("Mobilya Sarayı Göztepe", "MOBİLYA SARAYI", NHVenueType.Furniture, 5.45f, 4.55f, 0, 27), D("Mobilya Sarayı Ataşehir", "MOBİLYA SARAYI", NHVenueType.Furniture, 7.65f, 7.95f, 0, 27),
            D("Ziverbey Oto Galeri", "ZİVERBEY OTO GALERİ", NHVenueType.Gallery, 3.30f, 6.50f, 0, 28), D("Yıldız Otomotiv", "YILDIZ OTOMOTİV", NHVenueType.Gallery, 3.42f, 6.50f, 0, 28), D("Kral Motors", "KRAL MOTORS", NHVenueType.Gallery, 3.55f, 6.50f, 0, 28), D("Boğaz Auto", "BOĞAZ AUTO", NHVenueType.Gallery, 3.68f, 6.50f, 0, 28), D("2077 Prestij Oto", "2077 PRESTİJ OTO", NHVenueType.Gallery, 3.80f, 6.50f, 0, 28), D("Kadıköy Oto Center", "KADIKÖY OTO CENTER", NHVenueType.Gallery, 3.92f, 6.50f, 0, 28),
            D("Underground Garaj Kadıköy", "UNDERGROUND GARAJ", NHVenueType.Mod, 3.05f, 6.35f, 0, 29), D("Underground Garaj Ataşehir", "UNDERGROUND GARAJ", NHVenueType.Mod, 8.15f, 8.10f, 0, 29), D("Underground Garaj Oto Sanayi", "UNDERGROUND GARAJ", NHVenueType.Mod, 8.30f, 4.35f, 0, 29)
        };

        /// <summary>Yerleri haritadan (VENUE_ arsaları) alır; haritada arsası olmayan mekân açılmaz.</summary>
        public static void Resolve(List<NHWorld.Reserve> res)
        {
            All.Clear(); foreach (Venue v in Defs()) foreach (NHWorld.Reserve q in res) if (q.name == "VENUE_" + v.name) { v.c = q.c; v.half = q.h; v.yaw = q.yaw; All.Add(v); break; }
        }
        public static bool Industrial(Vector2 w) { foreach (NHWorld.Reserve q in NHWorld.Reserves) if (q.name.StartsWith("SANAYI") && (q.c - w).sqrMagnitude < 3600) return true; return false; }
        public static Venue Find(NHVenueType t) { foreach (Venue v in All) if (v.type == t) return v; return null; }

        // ------------------------------------------------------------ SOKAK / GÜZERGAH ADLARI
        public static string StreetAt(Vector3 p) { NHWorld.Edge e = NHWorld.Nearest(p.x, p.z, 26f, 0x7F, out _, out _); return e == null ? "" : e.name.Length > 0 ? e.name : e.cls == 0 ? "Bağlantı Yolu" : ""; }
    }
}
