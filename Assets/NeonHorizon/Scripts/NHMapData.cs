// OTOMATİK ÜRETİLDİ (BLENDER_ASSETS/harita/7_yaz.py). Elle değiştirmeyin. Harita verisi © OpenStreetMap katkıcıları (ODbL).
using UnityEngine;

/// <summary>Gerçek İstanbul (Kadıköy-Üsküdar-Ataşehir) haritasından ölçülen sabitler. Koordinatlar km, (0,0)=sol-alt (güneybatı).</summary>
public static class NHMapData
{
    public struct District { public string name, title; public Vector2 c, h; public float density, minH, maxH; public int style, wealth; public float neon; }
    public struct Campus { public string name; public Vector2 c, h; public float yaw; public int neon; }
    public struct Route { public string name; public Vector2[] pts; }
    public struct PierDef { public string name, title; public Vector2 p; public float yaw; }

    /// <summary>-1 fakir, 0 orta, 1 zengin semt. Işık, bakım, fiyat ve sohbetler buna göre değişir.</summary>
    public static int Wealth(int d) => d < 0 ? 0 : Districts[d].wealth;
    public static readonly District[] Districts = {
        new District{ name="KADIKOY_MERKEZ", title="KADIKÖY MERKEZ", c=new Vector2(2.4073f, 3.5591f), h=new Vector2(0.54f,0.54f), density=.85f, minH=16f, maxH=25f, style=1, neon=0.75f, wealth=0 },
        new District{ name="MODA", title="MODA", c=new Vector2(2.3402f, 2.8763f), h=new Vector2(0.41f,0.41f), density=.85f, minH=16f, maxH=22f, style=0, neon=0.55f, wealth=1 },
        new District{ name="YELDEGIRMENI", title="YELDEĞİRMENİ", c=new Vector2(2.6321f, 4.4980f), h=new Vector2(0.54f,0.54f), density=.85f, minH=16f, maxH=22f, style=0, neon=0.45f, wealth=0 },
        new District{ name="HAYDARPASA", title="HAYDARPAŞA", c=new Vector2(1.5947f, 5.0102f), h=new Vector2(0.45f,0.45f), density=.85f, minH=10f, maxH=16f, style=3, neon=0.35f, wealth=0 },
        new District{ name="KALAMIS", title="KALAMIŞ", c=new Vector2(3.5985f, 2.3045f), h=new Vector2(0.39f,0.39f), density=.85f, minH=16f, maxH=22f, style=5, neon=0.50f, wealth=1 },
        new District{ name="KIZILTOPRAK", title="KIZILTOPRAK", c=new Vector2(3.4197f, 3.2314f), h=new Vector2(0.41f,0.41f), density=.85f, minH=19f, maxH=28f, style=1, neon=0.45f, wealth=0 },
        new District{ name="FENERBAHCE", title="FENERBAHÇE", c=new Vector2(3.4488f, 1.4445f), h=new Vector2(0.37f,0.37f), density=.85f, minH=16f, maxH=22f, style=5, neon=0.40f, wealth=1 },
        new District{ name="FENERYOLU", title="FENERYOLU", c=new Vector2(4.3559f, 2.4868f), h=new Vector2(0.59f,0.59f), density=.85f, minH=19f, maxH=31f, style=1, neon=0.40f, wealth=1 },
        new District{ name="CIFTEHAVUZLAR", title="ÇİFTEHAVUZLAR", c=new Vector2(4.8492f, 1.8393f), h=new Vector2(0.46f,0.46f), density=.85f, minH=22f, maxH=40f, style=5, neon=0.45f, wealth=1 },
        new District{ name="ZIVERBEY", title="ZİVERBEY", c=new Vector2(4.0242f, 3.6213f), h=new Vector2(0.47f,0.47f), density=.85f, minH=19f, maxH=28f, style=1, neon=0.45f, wealth=0 },
        new District{ name="HASANPASA", title="HASANPAŞA", c=new Vector2(3.7408f, 4.4925f), h=new Vector2(0.47f,0.47f), density=.85f, minH=16f, maxH=22f, style=0, neon=0.35f, wealth=0 },
        new District{ name="FIKIRTEPE", title="FİKİRTEPE", c=new Vector2(4.8992f, 4.2241f), h=new Vector2(0.58f,0.58f), density=.85f, minH=19f, maxH=64f, style=0, neon=0.30f, wealth=-1 },
        new District{ name="GOZTEPE", title="GÖZTEPE", c=new Vector2(5.6954f, 3.0296f), h=new Vector2(0.85f,0.85f), density=.85f, minH=19f, maxH=34f, style=1, neon=0.40f, wealth=0 },
        new District{ name="CADDEBOSTAN", title="CADDEBOSTAN", c=new Vector2(5.4294f, 1.1976f), h=new Vector2(0.53f,0.53f), density=.85f, minH=22f, maxH=40f, style=5, neon=0.60f, wealth=1 },
        new District{ name="SUADIYE", title="SUADİYE", c=new Vector2(6.9088f, 0.6351f), h=new Vector2(0.71f,0.71f), density=.85f, minH=22f, maxH=37f, style=5, neon=0.50f, wealth=1 },
        new District{ name="ERENKOY", title="ERENKÖY", c=new Vector2(6.8140f, 2.2585f), h=new Vector2(0.84f,0.84f), density=.85f, minH=19f, maxH=37f, style=1, neon=0.40f, wealth=1 },
        new District{ name="BOSTANCI", title="BOSTANCI", c=new Vector2(8.3402f, 0.5191f), h=new Vector2(0.56f,0.56f), density=.85f, minH=19f, maxH=31f, style=6, neon=0.45f, wealth=0 },
        new District{ name="KOZYATAGI", title="KOZYATAĞI", c=new Vector2(7.9493f, 1.9951f), h=new Vector2(0.72f,0.72f), density=.85f, minH=25f, maxH=46f, style=1, neon=0.60f, wealth=1 },
        new District{ name="ICERENKOY", title="İÇERENKÖY", c=new Vector2(9.1994f, 2.2404f), h=new Vector2(0.83f,0.83f), density=.85f, minH=16f, maxH=25f, style=0, neon=0.30f, wealth=0 },
        new District{ name="OTO_SANAYI", title="BOSTANCI OTO SANAYİ", c=new Vector2(9.4109f, 0.6158f), h=new Vector2(0.58f,0.58f), density=.85f, minH=7f, maxH=13f, style=3, neon=0.25f, wealth=-1 },
        new District{ name="ATASEHIR", title="ATAŞEHİR", c=new Vector2(9.3446f, 4.3876f), h=new Vector2(1.03f,1.03f), density=.85f, minH=34f, maxH=76f, style=2, neon=0.90f, wealth=1 },
        new District{ name="YENISAHRA", title="YENİSAHRA", c=new Vector2(7.1194f, 4.0615f), h=new Vector2(0.88f,0.88f), density=.85f, minH=16f, maxH=28f, style=0, neon=0.30f, wealth=0 },
        new District{ name="UNALAN", title="ÜNALAN", c=new Vector2(6.9348f, 5.1401f), h=new Vector2(0.99f,0.99f), density=.85f, minH=13f, maxH=22f, style=0, neon=0.20f, wealth=-1 },
        new District{ name="ACIBADEM", title="ACIBADEM", c=new Vector2(3.8950f, 5.5839f), h=new Vector2(0.95f,0.95f), density=.85f, minH=16f, maxH=28f, style=1, neon=0.40f, wealth=0 },
        new District{ name="USKUDAR", title="ÜSKÜDAR", c=new Vector2(2.0345f, 6.8918f), h=new Vector2(1.16f,1.16f), density=.85f, minH=16f, maxH=22f, style=0, neon=0.35f, wealth=0 },
        new District{ name="SALACAK", title="SALACAK", c=new Vector2(1.1592f, 6.4820f), h=new Vector2(0.33f,0.33f), density=.85f, minH=13f, maxH=19f, style=0, neon=0.30f, wealth=0 },
        new District{ name="KUZGUNCUK", title="KUZGUNCUK", c=new Vector2(3.2637f, 8.3623f), h=new Vector2(0.63f,0.63f), density=.85f, minH=13f, maxH=16f, style=4, neon=0.30f, wealth=0 },
        new District{ name="BEYLERBEYI", title="BEYLERBEYİ", c=new Vector2(4.4252f, 8.5749f), h=new Vector2(0.96f,0.96f), density=.85f, minH=10f, maxH=16f, style=4, neon=0.25f, wealth=1 },
        new District{ name="ALTUNIZADE", title="ALTUNİZADE", c=new Vector2(3.7314f, 7.0061f), h=new Vector2(0.68f,0.68f), density=.85f, minH=16f, maxH=28f, style=1, neon=0.45f, wealth=1 },
        new District{ name="CAMLICA", title="ÇAMLICA", c=new Vector2(6.1718f, 7.9599f), h=new Vector2(1.57f,1.57f), density=.85f, minH=10f, maxH=19f, style=4, neon=0.20f, wealth=0 },
        new District{ name="UMRANIYE", title="ÜMRANİYE", c=new Vector2(8.5972f, 7.8108f), h=new Vector2(1.68f,1.68f), density=.85f, minH=16f, maxH=22f, style=0, neon=0.20f, wealth=-1 },
        new District{ name="BESIKTAS", title="BEŞİKTAŞ", c=new Vector2(0.7254f, 9.6723f), h=new Vector2(0.52f,0.52f), density=.85f, minH=16f, maxH=25f, style=1, neon=0.60f, wealth=0 },
    };

    public static readonly Campus[] Campuses = {
        new Campus{ name="CEYBIOTECH", c=new Vector2(4.1416f, 6.6030f), h=new Vector2(0.140f,0.112f), yaw=-159.3f, neon=0 },
        new Campus{ name="ASEDEFENSE", c=new Vector2(4.2631f, 5.4395f), h=new Vector2(0.140f,0.112f), yaw=90.1f, neon=1 },
        new Campus{ name="STARTECH", c=new Vector2(9.1904f, 5.1880f), h=new Vector2(0.140f,0.112f), yaw=-134.4f, neon=1 },
        new Campus{ name="ISTLOGISTICS", c=new Vector2(1.3304f, 5.0111f), h=new Vector2(0.088f,0.118f), yaw=-97.0f, neon=0 },
    };

    public static readonly Route[] Routes = {
        new Route{ name="KADIKOY-BESIKTAS", pts=new Vector2[]{ new Vector2(2.0000f, 4.0000f), new Vector2(1.9200f, 4.0400f), new Vector2(1.6400f, 4.0400f), new Vector2(1.4000f, 4.2000f), new Vector2(1.1200f, 4.2000f), new Vector2(0.7200f, 4.6000f), new Vector2(0.4000f, 5.2800f), new Vector2(0.1200f, 5.7200f), new Vector2(0.1200f, 7.1600f), new Vector2(0.3200f, 7.3600f), new Vector2(0.3200f, 8.6800f), new Vector2(0.8400f, 9.2000f), new Vector2(0.8400f, 9.3200f) } },
        new Route{ name="USKUDAR-BESIKTAS", pts=new Vector2[]{ new Vector2(1.3600f, 8.0000f), new Vector2(1.2800f, 8.0800f), new Vector2(1.2800f, 8.2000f), new Vector2(1.2400f, 8.2400f), new Vector2(1.2000f, 8.8400f), new Vector2(0.8400f, 9.2000f), new Vector2(0.8400f, 9.3200f) } },
        new Route{ name="KADIKOY-EMINONU", pts=new Vector2[]{ new Vector2(2.0000f, 4.0000f), new Vector2(1.9200f, 4.0400f), new Vector2(1.6400f, 4.0400f), new Vector2(1.4000f, 4.2000f), new Vector2(1.1200f, 4.2000f), new Vector2(0.7200f, 4.6000f), new Vector2(0.4000f, 5.2800f), new Vector2(0.0800f, 5.6000f) } },
        new Route{ name="KADIKOY-ADALAR", pts=new Vector2[]{ new Vector2(2.0000f, 4.0000f), new Vector2(1.9200f, 4.0400f), new Vector2(1.6400f, 4.0400f), new Vector2(1.4800f, 4.1600f), new Vector2(1.2800f, 4.1600f), new Vector2(1.2000f, 4.0800f), new Vector2(1.2400f, 2.0000f), new Vector2(2.4000f, 0.8400f), new Vector2(2.4000f, 0.0800f) } },
        new Route{ name="MODA-ADALAR", pts=new Vector2[]{ new Vector2(2.3200f, 2.4400f), new Vector2(2.3600f, 2.4000f), new Vector2(2.3600f, 1.2400f), new Vector2(3.5200f, 0.0800f) } },
        new Route{ name="BOSTANCI-ADALAR", pts=new Vector2[]{ new Vector2(6.0400f, 0.3200f), new Vector2(5.9200f, 0.3200f), new Vector2(5.8800f, 0.2000f), new Vector2(6.0400f, 0.0400f), new Vector2(6.1600f, 0.0400f), new Vector2(6.2000f, 0.0800f) } },
        new Route{ name="HAYDARPASA-KIZKULESI", pts=new Vector2[]{ new Vector2(1.6000f, 4.3200f), new Vector2(1.5200f, 4.4400f), new Vector2(1.5200f, 4.5200f), new Vector2(1.2800f, 4.7600f), new Vector2(1.0800f, 4.7600f), new Vector2(0.9600f, 4.8800f), new Vector2(0.8400f, 5.1200f), new Vector2(0.8400f, 5.2000f), new Vector2(0.7200f, 5.3200f), new Vector2(0.5600f, 5.6000f), new Vector2(0.5600f, 5.9600f), new Vector2(0.5200f, 6.0000f), new Vector2(0.5200f, 6.8000f), new Vector2(0.4400f, 6.8800f) } },
    };

    public static readonly PierDef[] Piers = {
        new PierDef{ name="KADIKOY_ISKELE", title="Kadıköy", p=new Vector2(2.0600f, 4.0300f), yaw=240.0f },
        new PierDef{ name="HAYDARPASA_ISKELE", title="Haydarpaşa", p=new Vector2(1.6300f, 4.4000f), yaw=200.0f },
        new PierDef{ name="MODA_ISKELE", title="Moda", p=new Vector2(2.2400f, 2.5000f), yaw=130.0f },
        new PierDef{ name="KALAMIS_ISKELE", title="Kalamış", p=new Vector2(3.1900f, 2.2600f), yaw=160.0f },
        new PierDef{ name="CADDEBOSTAN_ISKELE", title="Caddebostan", p=new Vector2(5.4800f, 0.6600f), yaw=150.0f },
        new PierDef{ name="BOSTANCI_ISKELE", title="Bostancı", p=new Vector2(6.1200f, 0.2700f), yaw=310.0f },
        new PierDef{ name="USKUDAR_ISKELE", title="Üsküdar", p=new Vector2(1.4100f, 7.9600f), yaw=310.0f },
        new PierDef{ name="BESIKTAS_ISKELE", title="Beşiktaş", p=new Vector2(0.7600f, 9.3900f), yaw=130.0f },
    };

    public static readonly Vector2 LM_KALAMIS_MARINA = new Vector2(3.2526f, 2.1904f);
    public static readonly Vector2 LM_KIZ_KULESI = new Vector2(0.4751f, 7.1755f);
    public static readonly Vector2 LM_SPAWN = new Vector2(5.4201f, 1.3353f);
    public static readonly Vector2 LM_BALIKCI = new Vector2(1.9336f, 4.0005f);
    public static readonly Vector2 LM_SAHIL = new Vector2(5.1680f, 0.7690f);
    public static readonly Vector2 LM_OPTIMUM = new Vector2(7.3347f, 3.5852f);
}
