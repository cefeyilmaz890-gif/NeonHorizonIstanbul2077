using System.Collections.Generic;
using UnityEngine;

namespace NeonHorizon
{
    public enum NHVenueType { Doner, Cafe5, Hotel, HotelClub, Kahve, NetCafe5, Mall, CityLife, Petrol, Police, Hospital, Fire, Gun, Furniture, Gallery, Mod, Club }

    /// <summary>İçine girilebilen mekanların listesi ve yer seçimi. Yeni mekan eklemek için Defs'e satır ekle.</summary>
    public static class NHVenues
    {
        public class Venue { public string name, sign; public NHVenueType type; public Vector2 km, c, half; public float yaw; public int icon, bi = -1, bj; public bool free; }
        /// <summary>face: ön cephe yönü 0 güney, 1 batı, 2 kuzey, 3 doğu. free: konum birebir (blok ızgarasına oturmaz).</summary>
        private static Venue D(string n, string sign, NHVenueType t, float x, float z, int face, int icon, float hx = 0, float hz = 0) =>
            new Venue { name = n, sign = sign, type = t, km = new Vector2(x, z), yaw = face * 90f, icon = icon, free = hx > 0, half = hx > 0 ? new Vector2(hx, hz) : new Vector2(36, 36) };
        public static readonly List<Venue> All = new List<Venue>();
        public static string ZiverbeyKey = "";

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

        private static float RoadGap(Vector2 p)
        {
            float b = 1e9f; foreach (NHMapData.RoadDef r in NHMapData.Roads) for (int i = 0; i < r.pts.Length - 1; i++) { Vector2 a = NHWorld.ToWorld(r.pts[i]), d = NHWorld.ToWorld(r.pts[i + 1]) - a; float t = Mathf.Clamp01(Vector2.Dot(p - a, d) / Mathf.Max(1, d.sqrMagnitude)); b = Mathf.Min(b, (a + d * t - p).magnitude - r.width * .5f); } return b;
        }
        /// <summary>NHWorld.BuildReserves içinde, yollardan önce çağrılır.</summary>
        public static void Resolve(List<NHWorld.Reserve> res)
        {
            All.Clear(); int zj = -1; foreach (Venue v in Defs())
            {
                Vector2 w = NHWorld.ToWorld(v.km); if (v.free) v.c = w;
                else
                {
                    int ci = Mathf.FloorToInt((w.x + NHWorld.Half) / NHWorld.CellSize), cj = Mathf.FloorToInt((w.y + NHWorld.Half) / NHWorld.CellSize), row = v.type == NHVenueType.Gallery ? 0 : 5; float best = 1e18f; if (v.type == NHVenueType.Gallery && zj >= 0) cj = zj;
                    for (int j = cj - row; j <= cj + row; j++) for (int i = ci - 5; i <= ci + 5; i++)
                    {
                        if (i < 1 || j < 1 || i >= NHWorld.Cells - 1 || j >= NHWorld.Cells - 1) continue; Vector2 p = (NHWorld.NodeAt(i, j) + NHWorld.NodeAt(i + 1, j) + NHWorld.NodeAt(i, j + 1) + NHWorld.NodeAt(i + 1, j + 1)) * .25f; float q = (p - w).sqrMagnitude; if (q >= best) continue;
                        bool ok = NHWorld.Sample(NHWorld.Coast, p.x, p.y) > 62f && NHWorld.Sample(NHWorld.Density, p.x, p.y) > .3f && RoadGap(p) > 62f; foreach (NHWorld.Reserve r in res) if (Mathf.Abs(p.x - r.c.x) < r.h.x + 48 && Mathf.Abs(p.y - r.c.y) < r.h.y + 48) ok = false; if (!ok) continue; best = q; v.c = p; v.bi = i; v.bj = j;
                    }
                    if (best > 1e17f) continue; if (v.type == NHVenueType.Gallery) { zj = v.bj; ZiverbeyKey = "X" + v.bj; } Vector2 dx = NHWorld.NodeAt(v.bi + 1, v.bj) - NHWorld.NodeAt(v.bi, v.bj); v.yaw += NHCity.Yaw(dx.normalized);
                }
                All.Add(v); res.Add(new NHWorld.Reserve { name = "VENUE_" + v.name, c = v.c, h = v.half });
            }
        }
        /// <summary>Bostancı Oto Sanayi: D100 ile TEM arasındaki bölge (km).</summary>
        public static bool Industrial(Vector2 w) { Vector2 k = new Vector2(w.x / 1000f + 5f, w.y / 1000f + 5f); return k.x > 7.72f && k.x < 9.02f && k.y > 3.98f && k.y < 4.98f; }
        public static bool IsBlock(int i, int j) { foreach (Venue v in All) if (v.bi == i && v.bj == j) return true; return false; }
        public static Venue Find(NHVenueType t) { foreach (Venue v in All) if (v.type == t) return v; return null; }

        // ------------------------------------------------------------ SOKAK / GÜZERGAH ADLARI
        private static readonly string[] St = { "Çınar", "Lale", "Söğüt", "Akasya", "Zümrüt", "Bahariye", "Karanfil", "Hasırcı", "Balıkçı", "Fener", "Sakız Gülü", "Dalga", "Martı", "Kuşdili", "Yelkenci", "Rıhtım", "Ihlamur", "Neşet", "Kırlangıç", "Osmanağa", "Tellal", "Mühürdar", "Papatya", "Çeşme", "Kadife", "Nergis", "Ay Işığı", "Gökkuşağı", "Pınar", "Defne", "Zeytin", "Ceviz", "Poyraz", "Lodos", "Yakamoz", "Mercan", "İnci", "Kaptan", "Dümen", "Pusula", "Bostan", "Değirmen", "Tütüncü", "Nalbant", "Saatçi", "Kitapçı", "Neon", "Devre", "Sinyal", "Kristal", "Gümüş", "Bakır", "Hilal", "Yıldız", "Şafak", "Seher", "Turna", "Leylak", "Manolya", "Menekşe" };
        public static string StreetName(bool xLine, int i, int j)
        {
            if (xLine && ZiverbeyKey == "X" + j && i > 22 && i < 34) return "Ziverbey Cd."; int line = xLine ? j : i, part = (xLine ? i : j) / 7; NHRng r = NHRng.At(line * 2 + (xLine ? 0 : 1), part, 555); return St[r.Int(0, St.Length)] + (r.Chance(.14f) ? " Cd." : " Sk.");
        }
        public static string RoadName(string k)
        {
            switch (k) { case "O7_BATI_KOPRU": return "Boğaz Köprüsü"; case "O7_KUZEY_CEVRE": return "O-7 Kuzey Çevre Otoyolu"; case "BOGAZ_SAHIL": return "Boğaz Sahil Yolu"; case "O7_DOGU_INIS": return "D100 / E-5"; case "TEM_DOGU": return "TEM Otoyolu"; case "TEM_BAGLANTI": return "TEM Bağlantı Yolu"; case "KUZEY_ARTER": return "Şile Otoyolu"; case "BAGDAT_CADDESI": return "Bağdat Caddesi"; case "KADIKOY_ARTER": return "Söğütlüçeşme Cd."; case "GUNEY_ARTER_1": return "Kalamış Cd."; case "GUNEY_ARTER_2": return "Göztepe Cd."; case "SAHIL_YOLU_1": return "Moda Sahil Yolu"; case "SAHIL_YOLU_2": return "Caddebostan Sahil Yolu"; case "TEKNO_ARTER": return "Teknoloji Bulvarı"; case "TEKNO_ARTER_2": return "Sanayi Bulvarı"; case "TEKNO_YATAY": return "İnönü Cd."; case "TEKNO_YATAY_2": return "Fikirtepe Bulvarı"; default: return "Kayışdağı Cd."; }
        }
        public static string StreetAt(Vector3 p)
        {
            if (NHWorld.Sample(NHWorld.MajorDist, p.x, p.z) < 3f) { float b = 1e9f; string n = ""; foreach (NHWorld.Road R in NHWorld.Roads) for (int k = 0; k < R.p.Length; k += 3) { float d = (R.p[k].x - p.x) * (R.p[k].x - p.x) + (R.p[k].z - p.z) * (R.p[k].z - p.z); if (d < b) { b = d; n = R.name; } } return RoadName(n); }
            int ci = Mathf.FloorToInt((p.x + NHWorld.Half) / NHWorld.CellSize), cj = Mathf.FloorToInt((p.z + NHWorld.Half) / NHWorld.CellSize); Vector2 q = new Vector2(p.x, p.z); float best = 22f; string o = "";
            for (int j = Mathf.Max(0, cj - 1); j <= Mathf.Min(NHWorld.Cells, cj + 2); j++) for (int i = Mathf.Max(0, ci - 1); i <= Mathf.Min(NHWorld.Cells, ci + 2); i++) for (int e = 0; e < 2; e++) { if (!(e == 0 ? NHWorld.EdgeX[i, j] : NHWorld.EdgeZ[i, j])) continue; Vector2 a = NHWorld.Nodes[i, j], d = (e == 0 ? NHWorld.Nodes[i + 1, j] : NHWorld.Nodes[i, j + 1]) - a; float t = Mathf.Clamp01(Vector2.Dot(q - a, d) / d.sqrMagnitude), l = (a + d * t - q).magnitude; if (l < best) { best = l; o = StreetName(e == 0, i, j); } } return o;
        }
    }
}
