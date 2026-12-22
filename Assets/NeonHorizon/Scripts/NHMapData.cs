// OTOMATIK URETILDI (tools/mapdata.py). Elle degistirmeyin: haritadan alinan km koordinatlari.
using UnityEngine;

/// <summary>Kullanicinin 10x10 km haritasindan olculen veri. Koordinatlar km, (0,0)=sol-alt (guneybati).</summary>
public static class NHMapData
{
    public struct Island { public string name; public Vector2 c, r; public float rot, hill; }
    public struct District { public string name; public Vector2 c, h; public float rot, density, minH, maxH; public int style; public float neon; }
    public struct Campus { public string name; public Vector2 c, h; public int neon; }
    public struct Park { public string name; public Vector2 c, h; }
    public struct RoadDef { public string name; public char cls; public float width; public Vector2[] pts; public bool bridge; }
    public struct Route { public string name; public Vector2[] pts; }
    public struct PierDef { public string name; public Vector2 p; public float yaw; }

    public static readonly Vector2[] Sea = {
        new Vector2(3.639f, 10.000f),
        new Vector2(3.450f, 9.696f),
        new Vector2(3.127f, 9.195f),
        new Vector2(2.749f, 8.873f),
        new Vector2(2.372f, 8.694f),
        new Vector2(2.075f, 8.623f),
        new Vector2(1.914f, 8.372f),
        new Vector2(1.941f, 8.050f),
        new Vector2(2.102f, 7.835f),
        new Vector2(2.291f, 7.478f),
        new Vector2(2.453f, 7.191f),
        new Vector2(2.480f, 6.834f),
        new Vector2(2.264f, 6.547f),
        new Vector2(2.049f, 6.440f),
        new Vector2(1.779f, 6.404f),
        new Vector2(1.294f, 6.297f),
        new Vector2(1.240f, 6.118f),
        new Vector2(1.456f, 5.939f),
        new Vector2(1.456f, 5.689f),
        new Vector2(1.833f, 5.474f),
        new Vector2(2.102f, 5.259f),
        new Vector2(2.156f, 4.973f),
        new Vector2(2.049f, 4.687f),
        new Vector2(1.833f, 4.508f),
        new Vector2(1.752f, 4.329f),
        new Vector2(1.644f, 3.971f),
        new Vector2(1.698f, 3.614f),
        new Vector2(1.887f, 3.363f),
        new Vector2(2.049f, 3.256f),
        new Vector2(2.264f, 3.327f),
        new Vector2(2.480f, 3.435f),
        new Vector2(2.668f, 3.220f),
        new Vector2(2.803f, 3.005f),
        new Vector2(2.992f, 2.862f),
        new Vector2(3.208f, 2.898f),
        new Vector2(3.450f, 3.041f),
        new Vector2(3.693f, 3.327f),
        new Vector2(3.491f, 3.542f),
        new Vector2(3.396f, 3.864f),
        new Vector2(3.423f, 4.222f),
        new Vector2(3.639f, 4.347f),
        new Vector2(3.935f, 4.347f),
        new Vector2(4.151f, 4.186f),
        new Vector2(4.178f, 3.828f),
        new Vector2(4.070f, 3.542f),
        new Vector2(3.935f, 3.327f),
        new Vector2(4.151f, 3.113f),
        new Vector2(4.420f, 2.987f),
        new Vector2(5.067f, 3.166f),
        new Vector2(5.741f, 3.166f),
        new Vector2(6.712f, 3.220f),
        new Vector2(7.035f, 3.345f),
        new Vector2(7.520f, 3.256f),
        new Vector2(7.951f, 3.148f),
        new Vector2(8.221f, 2.898f),
        new Vector2(8.437f, 2.576f),
        new Vector2(8.706f, 2.218f),
        new Vector2(8.976f, 1.896f),
        new Vector2(9.245f, 1.538f),
        new Vector2(9.380f, 1.181f),
        new Vector2(9.326f, 0.859f),
        new Vector2(8.976f, 0.662f),
        new Vector2(8.652f, 0.465f),
        new Vector2(8.598f, 0.000f),
        new Vector2(0.000f, 0.000f),
        new Vector2(0.000f, 10.000f),
    };

    public static readonly Island[] Islands = {
        new Island{ name="KINALIADA", c=new Vector2(0.863f, 2.308f), r=new Vector2(0.674f,0.501f), rot=-8.0f, hill=32.0f },
        new Island{ name="BURGAZADA", c=new Vector2(1.698f, 1.288f), r=new Vector2(0.728f,0.555f), rot=6.0f, hill=38.0f },
        new Island{ name="HEYBELIADA", c=new Vector2(3.585f, 1.252f), r=new Vector2(0.970f,0.680f), rot=4.0f, hill=48.0f },
        new Island{ name="BUYUKADA", c=new Vector2(7.305f, 1.467f), r=new Vector2(1.240f,0.966f), rot=-12.0f, hill=62.0f },
        new Island{ name="SEDEF", c=new Vector2(5.418f, 0.912f), r=new Vector2(0.377f,0.304f), rot=0.0f, hill=22.0f },
        new Island{ name="KASIK", c=new Vector2(6.199f, 2.111f), r=new Vector2(0.216f,0.161f), rot=0.0f, hill=14.0f },
        new Island{ name="AVRUPA", c=new Vector2(0.000f, 6.225f), r=new Vector2(0.202f,0.215f), rot=0.0f, hill=6.0f },
        new Island{ name="KIZKULESI", c=new Vector2(0.970f, 4.365f), r=new Vector2(0.047f,0.063f), rot=0.0f, hill=4.0f },
    };

    /// <summary>-1 fakir, 0 orta, 1 zengin semt. Işık, bakım, fiyat ve sohbetler buna göre değişir.</summary>
    public static int Wealth(int d) { if (d < 0) return 0; switch (Districts[d].name) { case "UMRANIYE": case "FIKIRTEPE": case "KUCUKYALI": return -1; case "KALAMIS": case "KALAMIS_DOGU": case "CADDEBOSTAN": case "SUADIYE": case "BAGDAT_CADDESI": case "FENERBAHCE": case "MODA_BURNU": case "DRAGOS_SAHIL": return 1; default: return 0; } }
    public static readonly District[] Districts = {
        new District{ name="KADIKOY_MERKEZ", c=new Vector2(3.652f, 5.796f), h=new Vector2(0.95f,0.70f), rot=0.0f, density=0.95f, minH=14f, maxH=46f, style=1, neon=0.70f },
        new District{ name="HAYDARPASA", c=new Vector2(1.887f, 5.868f), h=new Vector2(0.55f,0.45f), rot=0.0f, density=0.80f, minH=8f, maxH=24f, style=3, neon=0.40f },
        new District{ name="MODA", c=new Vector2(2.776f, 4.329f), h=new Vector2(0.85f,0.55f), rot=0.0f, density=0.85f, minH=10f, maxH=26f, style=0, neon=0.60f },
        new District{ name="MODA_BURNU", c=new Vector2(3.208f, 3.649f), h=new Vector2(0.62f,0.42f), rot=0.0f, density=0.90f, minH=10f, maxH=28f, style=5, neon=0.80f },
        new District{ name="KALAMIS_DOGU", c=new Vector2(4.420f, 3.757f), h=new Vector2(0.30f,0.40f), rot=0.0f, density=0.80f, minH=10f, maxH=24f, style=5, neon=0.70f },
        new District{ name="DRAGOS_SAHIL", c=new Vector2(8.976f, 2.182f), h=new Vector2(0.45f,0.40f), rot=0.0f, density=0.60f, minH=8f, maxH=22f, style=5, neon=0.50f },
        new District{ name="KALAMIS", c=new Vector2(3.720f, 4.150f), h=new Vector2(0.55f,0.35f), rot=0.0f, density=0.75f, minH=8f, maxH=22f, style=5, neon=0.60f },
        new District{ name="BAGDAT_CADDESI", c=new Vector2(4.865f, 4.848f), h=new Vector2(3.40f,0.30f), rot=-1.0f, density=0.95f, minH=14f, maxH=38f, style=1, neon=0.90f },
        new District{ name="GOZTEPE", c=new Vector2(5.553f, 4.490f), h=new Vector2(0.90f,0.45f), rot=0.0f, density=0.85f, minH=12f, maxH=30f, style=0, neon=0.40f },
        new District{ name="ERENKOY", c=new Vector2(6.873f, 4.580f), h=new Vector2(0.90f,0.45f), rot=0.0f, density=0.80f, minH=12f, maxH=30f, style=0, neon=0.40f },
        new District{ name="FENERBAHCE", c=new Vector2(6.469f, 4.150f), h=new Vector2(0.55f,0.35f), rot=0.0f, density=0.60f, minH=8f, maxH=22f, style=1, neon=0.50f },
        new District{ name="CADDEBOSTAN", c=new Vector2(5.256f, 3.524f), h=new Vector2(0.90f,0.28f), rot=0.0f, density=0.85f, minH=14f, maxH=40f, style=5, neon=0.60f },
        new District{ name="SUADIYE", c=new Vector2(6.186f, 3.417f), h=new Vector2(0.70f,0.28f), rot=0.0f, density=0.80f, minH=10f, maxH=28f, style=5, neon=0.50f },
        new District{ name="BOSTANCI", c=new Vector2(7.628f, 3.560f), h=new Vector2(0.70f,0.32f), rot=0.0f, density=0.80f, minH=10f, maxH=30f, style=6, neon=0.50f },
        new District{ name="BOSTANCI_KUZEY", c=new Vector2(8.140f, 4.436f), h=new Vector2(0.85f,0.50f), rot=0.0f, density=0.70f, minH=10f, maxH=34f, style=1, neon=0.40f },
        new District{ name="KUCUKYALI", c=new Vector2(9.218f, 3.506f), h=new Vector2(0.60f,0.40f), rot=0.0f, density=0.60f, minH=8f, maxH=22f, style=4, neon=0.30f },
        new District{ name="DRAGOS", c=new Vector2(9.515f, 2.576f), h=new Vector2(0.45f,0.55f), rot=0.0f, density=0.55f, minH=8f, maxH=20f, style=4, neon=0.50f },
        new District{ name="BAYRAMOGLU", c=new Vector2(9.461f, 0.537f), h=new Vector2(0.60f,0.28f), rot=0.0f, density=0.45f, minH=6f, maxH=16f, style=4, neon=0.30f },
        new District{ name="FIKIRTEPE", c=new Vector2(3.881f, 7.013f), h=new Vector2(0.95f,0.70f), rot=0.0f, density=0.85f, minH=9f, maxH=26f, style=0, neon=0.16f },
        new District{ name="USKUDAR", c=new Vector2(2.534f, 8.157f), h=new Vector2(0.60f,0.80f), rot=0.0f, density=0.75f, minH=10f, maxH=34f, style=0, neon=0.40f },
        new District{ name="ACIBADEM", c=new Vector2(4.636f, 8.336f), h=new Vector2(0.80f,0.60f), rot=0.0f, density=0.70f, minH=12f, maxH=38f, style=1, neon=0.40f },
        new District{ name="CAMLICA", c=new Vector2(6.415f, 8.408f), h=new Vector2(0.60f,0.45f), rot=0.0f, density=0.40f, minH=6f, maxH=18f, style=4, neon=0.20f },
        new District{ name="ATASEHIR", c=new Vector2(7.574f, 7.800f), h=new Vector2(0.95f,0.65f), rot=0.0f, density=0.90f, minH=30f, maxH=140f, style=2, neon=1.00f },
        new District{ name="UMRANIYE", c=new Vector2(9.084f, 8.050f), h=new Vector2(0.85f,0.65f), rot=0.0f, density=0.85f, minH=8f, maxH=24f, style=0, neon=0.10f },
        new District{ name="KOZYATAGI", c=new Vector2(7.763f, 6.619f), h=new Vector2(0.85f,0.48f), rot=0.0f, density=0.95f, minH=55f, maxH=215f, style=2, neon=1.00f },
        new District{ name="TEKNO_SANAYI", c=new Vector2(5.849f, 7.084f), h=new Vector2(1.30f,0.35f), rot=0.0f, density=0.85f, minH=14f, maxH=44f, style=3, neon=0.80f },
        new District{ name="GUNEY_DOLGU", c=new Vector2(4.124f, 5.045f), h=new Vector2(3.60f,0.55f), rot=0.0f, density=0.60f, minH=8f, maxH=24f, style=0, neon=0.30f },
        new District{ name="ORTA_DOLGU", c=new Vector2(6.685f, 5.850f), h=new Vector2(1.80f,0.50f), rot=0.0f, density=0.55f, minH=10f, maxH=28f, style=1, neon=0.30f },
        new District{ name="BEYKOZ_KOY", c=new Vector2(7.871f, 9.123f), h=new Vector2(0.50f,0.30f), rot=0.0f, density=0.22f, minH=5f, maxH=10f, style=4, neon=0.10f },
        new District{ name="POLONEZ", c=new Vector2(9.569f, 9.052f), h=new Vector2(0.30f,0.25f), rot=0.0f, density=0.30f, minH=6f, maxH=14f, style=3, neon=0.10f },
        new District{ name="ISL_KINALIADA", c=new Vector2(0.863f, 2.308f), h=new Vector2(0.45f,0.30f), rot=0.0f, density=0.70f, minH=5f, maxH=11f, style=7, neon=0.40f },
        new District{ name="ISL_BURGAZADA", c=new Vector2(1.698f, 1.288f), h=new Vector2(0.50f,0.35f), rot=0.0f, density=0.70f, minH=5f, maxH=11f, style=7, neon=0.40f },
        new District{ name="ISL_HEYBELIADA", c=new Vector2(3.585f, 1.252f), h=new Vector2(0.70f,0.40f), rot=0.0f, density=0.60f, minH=5f, maxH=11f, style=7, neon=0.30f },
        new District{ name="ISL_BUYUKADA", c=new Vector2(7.305f, 1.467f), h=new Vector2(0.95f,0.55f), rot=0.0f, density=0.85f, minH=6f, maxH=14f, style=7, neon=0.60f },
        new District{ name="ISL_SEDEF", c=new Vector2(5.418f, 0.912f), h=new Vector2(0.22f,0.15f), rot=0.0f, density=0.60f, minH=5f, maxH=9f, style=7, neon=0.20f },
    };

    public static readonly Campus[] Campuses = {
        new Campus{ name="CEYBIOTECH", c=new Vector2(4.933f, 6.386f), h=new Vector2(0.55f,0.28f), neon=0 },
        new Campus{ name="ASEDEFENSE", c=new Vector2(6.173f, 6.297f), h=new Vector2(0.55f,0.28f), neon=1 },
        new Campus{ name="STARTECH", c=new Vector2(5.000f, 5.564f), h=new Vector2(0.55f,0.28f), neon=1 },
        new Campus{ name="ISTLOGISTICS", c=new Vector2(6.280f, 5.564f), h=new Vector2(0.60f,0.30f), neon=0 },
    };

    public static readonly Park[] Parks = {
        new Park{ name="FENERBAHCE_PARKI", c=new Vector2(1.941f, 3.721f), h=new Vector2(0.30f,0.28f) },
        new Park{ name="OZGURLUK_PARKI", c=new Vector2(4.420f, 4.025f), h=new Vector2(0.40f,0.26f) },
        new Park{ name="FENER_STAD_PARK", c=new Vector2(6.482f, 4.329f), h=new Vector2(0.38f,0.22f) },
        new Park{ name="KOZYATAGI_ORMAN", c=new Vector2(8.302f, 5.939f), h=new Vector2(0.26f,0.14f) },
        new Park{ name="YESIL_TEPE_1", c=new Vector2(8.302f, 5.224f), h=new Vector2(0.75f,0.35f) },
        new Park{ name="YESIL_TEPE_2", c=new Vector2(4.124f, 7.728f), h=new Vector2(0.45f,0.30f) },
        new Park{ name="YESIL_TEPE_3", c=new Vector2(2.911f, 6.565f), h=new Vector2(0.35f,0.35f) },
        new Park{ name="DRAGOS_ORMAN", c=new Vector2(8.976f, 2.898f), h=new Vector2(0.40f,0.30f) },
    };

    public static readonly RoadDef[] Roads = {
        new RoadDef{ name="O7_BATI_KOPRU", cls='H', width=44f, bridge=true, pts=new Vector2[]{ new Vector2(0.000f, 6.225f), new Vector2(0.620f, 6.225f), new Vector2(1.294f, 6.279f) } },
        new RoadDef{ name="O7_KUZEY_CEVRE", cls='H', width=44f, bridge=false, pts=new Vector2[]{ new Vector2(1.294f, 6.279f), new Vector2(1.779f, 6.404f), new Vector2(2.102f, 6.476f), new Vector2(2.695f, 6.512f), new Vector2(2.911f, 6.691f), new Vector2(3.208f, 7.013f), new Vector2(3.450f, 7.263f), new Vector2(3.774f, 7.442f), new Vector2(4.151f, 7.585f), new Vector2(5.067f, 7.692f), new Vector2(6.011f, 7.728f), new Vector2(6.954f, 7.746f), new Vector2(7.763f, 7.549f), new Vector2(8.302f, 7.406f), new Vector2(9.111f, 7.692f), new Vector2(10.000f, 7.943f) } },
        new RoadDef{ name="BOGAZ_SAHIL", cls='H', width=34f, bridge=false, pts=new Vector2[]{ new Vector2(3.747f, 9.982f), new Vector2(3.396f, 9.374f), new Vector2(2.992f, 8.766f), new Vector2(2.642f, 8.336f), new Vector2(2.426f, 7.943f), new Vector2(2.561f, 7.478f), new Vector2(2.749f, 7.084f), new Vector2(2.749f, 6.762f), new Vector2(2.668f, 6.512f) } },
        new RoadDef{ name="O7_DOGU_INIS", cls='H', width=38f, bridge=false, pts=new Vector2[]{ new Vector2(6.981f, 7.764f), new Vector2(7.116f, 7.281f), new Vector2(7.358f, 6.565f), new Vector2(7.466f, 5.760f), new Vector2(7.520f, 5.045f), new Vector2(7.709f, 4.419f), new Vector2(8.086f, 3.900f), new Vector2(8.437f, 3.435f), new Vector2(8.841f, 2.898f), new Vector2(9.111f, 2.397f), new Vector2(9.407f, 1.646f), new Vector2(9.650f, 1.109f) } },
        new RoadDef{ name="TEM_DOGU", cls='H', width=38f, bridge=false, pts=new Vector2[]{ new Vector2(8.302f, 7.406f), new Vector2(8.383f, 6.834f), new Vector2(8.571f, 5.939f), new Vector2(8.841f, 5.224f), new Vector2(8.976f, 4.687f), new Vector2(9.380f, 4.240f), new Vector2(10.000f, 3.971f) } },
        new RoadDef{ name="TEM_BAGLANTI", cls='H', width=34f, bridge=false, pts=new Vector2[]{ new Vector2(7.358f, 6.190f), new Vector2(8.032f, 6.297f), new Vector2(8.841f, 6.261f), new Vector2(9.515f, 6.440f), new Vector2(10.000f, 6.726f) } },
        new RoadDef{ name="KUZEY_ARTER", cls='H', width=34f, bridge=false, pts=new Vector2[]{ new Vector2(4.124f, 9.911f), new Vector2(4.690f, 9.517f), new Vector2(5.472f, 8.909f), new Vector2(6.415f, 8.265f), new Vector2(7.224f, 7.871f), new Vector2(7.763f, 7.585f) } },
        new RoadDef{ name="BAGDAT_CADDESI", cls='A', width=30f, bridge=false, pts=new Vector2[]{ new Vector2(2.022f, 4.794f), new Vector2(2.372f, 4.812f), new Vector2(3.720f, 4.830f), new Vector2(4.798f, 4.848f), new Vector2(5.876f, 4.902f), new Vector2(6.954f, 4.937f), new Vector2(7.628f, 4.991f), new Vector2(8.167f, 5.009f) } },
        new RoadDef{ name="KADIKOY_ARTER", cls='A', width=26f, bridge=false, pts=new Vector2[]{ new Vector2(2.075f, 4.687f), new Vector2(2.574f, 5.045f), new Vector2(3.046f, 5.546f), new Vector2(3.720f, 6.190f), new Vector2(4.259f, 6.834f), new Vector2(4.690f, 7.370f), new Vector2(5.121f, 7.621f) } },
        new RoadDef{ name="GUNEY_ARTER_1", cls='A', width=24f, bridge=false, pts=new Vector2[]{ new Vector2(4.326f, 4.830f), new Vector2(4.313f, 4.150f), new Vector2(4.259f, 3.184f) } },
        new RoadDef{ name="GUNEY_ARTER_2", cls='A', width=24f, bridge=false, pts=new Vector2[]{ new Vector2(5.553f, 4.902f), new Vector2(5.553f, 4.150f), new Vector2(5.472f, 3.184f) } },
        new RoadDef{ name="SAHIL_YOLU_1", cls='C', width=20f, bridge=false, pts=new Vector2[]{ new Vector2(2.075f, 4.651f), new Vector2(1.833f, 4.401f), new Vector2(1.725f, 4.061f), new Vector2(1.698f, 3.649f), new Vector2(1.887f, 3.381f), new Vector2(2.049f, 3.292f), new Vector2(2.291f, 3.363f), new Vector2(2.480f, 3.470f) } },
        new RoadDef{ name="SAHIL_YOLU_2", cls='C', width=22f, bridge=false, pts=new Vector2[]{ new Vector2(4.205f, 3.113f), new Vector2(4.420f, 3.041f), new Vector2(5.067f, 3.220f), new Vector2(5.741f, 3.220f), new Vector2(6.712f, 3.274f), new Vector2(7.035f, 3.399f), new Vector2(7.520f, 3.309f), new Vector2(7.951f, 3.202f) } },
        new RoadDef{ name="TEKNO_ARTER", cls='A', width=26f, bridge=false, pts=new Vector2[]{ new Vector2(5.566f, 7.692f), new Vector2(5.566f, 6.834f), new Vector2(5.566f, 5.939f), new Vector2(5.566f, 4.902f) } },
        new RoadDef{ name="TEKNO_ARTER_2", cls='A', width=26f, bridge=false, pts=new Vector2[]{ new Vector2(6.968f, 7.692f), new Vector2(6.968f, 6.744f), new Vector2(6.968f, 5.939f), new Vector2(6.968f, 4.937f) } },
        new RoadDef{ name="TEKNO_YATAY", cls='A', width=24f, bridge=false, pts=new Vector2[]{ new Vector2(3.585f, 5.957f), new Vector2(4.259f, 5.957f), new Vector2(5.606f, 5.957f), new Vector2(6.968f, 5.957f) } },
        new RoadDef{ name="TEKNO_YATAY_2", cls='A', width=24f, bridge=false, pts=new Vector2[]{ new Vector2(4.259f, 6.780f), new Vector2(5.606f, 6.780f), new Vector2(7.224f, 6.744f) } },
        new RoadDef{ name="ATASEHIR_YOLU", cls='A', width=26f, bridge=false, pts=new Vector2[]{ new Vector2(7.763f, 7.585f), new Vector2(7.601f, 6.905f), new Vector2(7.224f, 6.297f), new Vector2(6.981f, 5.725f) } },
    };

    public static readonly Route[] Routes = {
        new Route{ name="KALAMIS-HEYBELI", pts=new Vector2[]{ new Vector2(3.774f, 3.292f), new Vector2(3.774f, 2.719f), new Vector2(3.666f, 2.004f), new Vector2(3.585f, 1.610f) } },
        new Route{ name="KALAMIS-BUYUKADA", pts=new Vector2[]{ new Vector2(3.774f, 3.292f), new Vector2(4.124f, 2.719f), new Vector2(5.337f, 2.004f), new Vector2(6.685f, 2.004f), new Vector2(7.224f, 2.361f) } },
        new Route{ name="MODA-BURGAZ", pts=new Vector2[]{ new Vector2(1.779f, 4.401f), new Vector2(1.375f, 3.614f), new Vector2(1.375f, 2.540f), new Vector2(1.698f, 1.646f) } },
        new Route{ name="KADIKOY-KINALI", pts=new Vector2[]{ new Vector2(1.563f, 4.651f), new Vector2(1.429f, 4.150f), new Vector2(1.024f, 3.435f), new Vector2(0.889f, 2.683f) } },
        new Route{ name="CADDEBOSTAN-BUYUKADA", pts=new Vector2[]{ new Vector2(5.337f, 3.148f), new Vector2(6.011f, 2.719f), new Vector2(6.685f, 2.397f), new Vector2(7.116f, 2.326f) } },
        new Route{ name="BOSTANCI-BUYUKADA", pts=new Vector2[]{ new Vector2(7.574f, 3.184f), new Vector2(7.925f, 2.719f), new Vector2(7.763f, 2.433f) } },
        new Route{ name="DRAGOS-SEDEF", pts=new Vector2[]{ new Vector2(9.111f, 1.646f), new Vector2(8.504f, 0.841f), new Vector2(8.032f, 0.358f), new Vector2(6.146f, 0.394f), new Vector2(5.606f, 0.662f) } },
        new Route{ name="HAYDARPASA-KIZKULESI", pts=new Vector2[]{ new Vector2(1.321f, 5.653f), new Vector2(1.159f, 5.045f), new Vector2(0.997f, 4.508f) } },
    };

    public static readonly PierDef[] Piers = {
        new PierDef{ name="KADIKOY_ISKELE", p=new Vector2(2.049f, 4.723f), yaw=250f },
        new PierDef{ name="HAYDARPASA_ISKELE", p=new Vector2(1.482f, 5.796f), yaw=270f },
        new PierDef{ name="MODA_ISKELE", p=new Vector2(1.779f, 4.436f), yaw=260f },
        new PierDef{ name="CADDEBOSTAN_ISKELE", p=new Vector2(5.337f, 3.184f), yaw=180f },
        new PierDef{ name="BOSTANCI_ISKELE", p=new Vector2(7.574f, 3.327f), yaw=180f },
        new PierDef{ name="DRAGOS_ISKELE", p=new Vector2(9.218f, 1.574f), yaw=150f },
        new PierDef{ name="KINALI_ISKELE", p=new Vector2(0.889f, 2.612f), yaw=0f },
        new PierDef{ name="BURGAZ_ISKELE", p=new Vector2(1.698f, 1.646f), yaw=0f },
        new PierDef{ name="HEYBELI_ISKELE", p=new Vector2(3.585f, 1.610f), yaw=0f },
        new PierDef{ name="BUYUKADA_ISKELE", p=new Vector2(7.170f, 2.379f), yaw=0f },
        new PierDef{ name="SEDEF_ISKELE", p=new Vector2(5.418f, 1.181f), yaw=0f },
    };

    public static readonly Vector2 LM_KALAMIS_MARINA = new Vector2(3.787f, 3.936f);
    public static readonly Vector2 LM_CAMLICA_KULESI = new Vector2(6.388f, 9.159f);
    public static readonly Vector2 LM_KIZ_KULESI = new Vector2(0.970f, 4.365f);
    public static readonly Vector2 LM_HAVALIMANI = new Vector2(9.623f, 5.725f);
    public static readonly Vector2 LM_BOGAZ_FENERI = new Vector2(2.075f, 8.623f);
    public static readonly Vector2 LM_STADYUM = new Vector2(6.482f, 4.186f);
    public static readonly Vector2 LM_SPAWN = new Vector2(4.259f, 4.866f);
}
