using System.Threading.Tasks;
using UnityEngine;

namespace NeonHorizon
{
    /// <summary>Tüm malzemeler: PNG texture setleri Resources'tan, palet ve dünya haritası kod ile üretilir.</summary>
    public static class NHMaterials
    {
        private static Material[] m = new Material[(int)NHMat.Count];
        private static Color[] emis = new Color[(int)NHMat.Count];
        /// <summary>Duman ve köpük için yumuşak, lekeli yuvarlak doku.</summary>
        private static Texture2D Puff()
        {
            const int N = 64; Texture2D t = new Texture2D(N, N, TextureFormat.RGBA32, true) { name = "NH_Puf", wrapMode = TextureWrapMode.Clamp }; Color32[] c = new Color32[N * N];
            for (int y = 0; y < N; y++) for (int x = 0; x < N; x++) { float u = (x + .5f) / N * 2 - 1, v = (y + .5f) / N * 2 - 1, r = Mathf.Sqrt(u * u + v * v), n = Mathf.PerlinNoise(x * .09f + 3, y * .09f + 7) * .65f + Mathf.PerlinNoise(x * .21f, y * .21f + 40) * .35f, a = Mathf.Clamp01(1f - r); a = a * a * (3 - 2 * a) * Mathf.Clamp01(n * 1.7f - .15f); byte b = (byte)(a * 255); c[y * N + x] = new Color32(b, b, b, b); }
            t.SetPixels32(c); t.Apply(true, true); return t;
        }
        public static Material Water, Sky, Holo, Rain; public static Material Smoke;
        public static Texture2D Palette, World, WorldE;
        private static Material litBase, litEmis;
        public static Material Get(NHMat k) => m[(int)k];
        private static readonly int EmissionColor = Shader.PropertyToID("_EmissionColor"), Smooth = Shader.PropertyToID("_Smoothness");

        private static Texture2D T(string n)
        {
            Texture2D t = Resources.Load<Texture2D>("NeonHorizon/Tex/" + n);
            if (t == null) { Debug.LogWarning("NEON HORIZON: texture bulunamadı: " + n); return Texture2D.whiteTexture; }
            t.wrapMode = TextureWrapMode.Repeat; t.anisoLevel = 8; return t;
        }
        private static Shader Sh(string res, string name)
        {
            Shader s = Resources.Load<Shader>("NeonHorizon/Shaders/" + res); if (s == null) s = Shader.Find(name); return s;
        }

        private static Material Lit(string name, Texture2D tex, Texture2D nrm, Texture2D em, Color emC, float smooth, float metal, float bump = 1f)
        {
            // Build'de shader varyantı silinmesin diye şablon materyaller Resources'tadır (editör menüsü üretir).
            Material tpl = em != null ? litEmis : litBase; Material a;
            if (tpl != null) a = new Material(tpl); else a = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            a.name = "NH_" + name; a.SetTexture("_BaseMap", tex); a.SetColor("_BaseColor", Color.white); a.SetFloat(Smooth, smooth); a.SetFloat("_Metallic", metal);
            if (nrm != null) { a.SetTexture("_BumpMap", nrm); a.SetFloat("_BumpScale", bump); a.EnableKeyword("_NORMALMAP"); } else a.DisableKeyword("_NORMALMAP");
            if (em != null) { a.SetTexture("_EmissionMap", em); a.SetColor(EmissionColor, emC); a.EnableKeyword("_EMISSION"); a.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None; }
            a.enableInstancing = true; return a;
        }
        /// <summary>Paletli malzemeye renge göre doku veren gölgelendirici takar (Blender'da üretilen 14 doku). Dosya yoksa düz renk kalır.</summary>
        private static void Detail(NHMat k, float mode)
        {
            Shader s = Resources.Load<Shader>("NeonHorizon/Shaders/NHDoku"); Texture a = Resources.Load<Texture>("NeonHorizon/Tex/NH_DokuA"), n = Resources.Load<Texture>("NeonHorizon/Tex/NH_DokuN"); if (s == null || !s.isSupported || a == null || n == null || a.dimension != UnityEngine.Rendering.TextureDimension.Tex2DArray) return;
            Material q = m[(int)k]; q.shader = s; q.SetFloat("_DetailAlbedoMapScale", mode); Shader.SetGlobalTexture("_NHDokuA", a); Shader.SetGlobalTexture("_NHDokuN", n);
        }
        /// <summary>Yol, zemin ve cephelere fotoğraf dokular (Poly Haven CC0). Dosya yoksa eski doku kalır.</summary>
        private static void Real(NHMat k, float mode)
        {
            Shader s = Sh("NHGercek", "NeonHorizon/Gercek"); Texture a = Resources.Load<Texture>("NeonHorizon/Tex/NH_GercekA"), n = Resources.Load<Texture>("NeonHorizon/Tex/NH_GercekN"); if (s == null || !s.isSupported || a == null || n == null || a.dimension != UnityEngine.Rendering.TextureDimension.Tex2DArray) return;
            Material q = m[(int)k]; q.shader = s; q.DisableKeyword("_DETAIL_MULX2"); q.SetFloat("_DetailAlbedoMapScale", mode); Shader.SetGlobalTexture("_NHGercekA", a); Shader.SetGlobalTexture("_NHGercekN", n);
        }
        private static void Put(NHMat k, Material a, Color baseEmission) { m[(int)k] = a; emis[(int)k] = baseEmission; }

        public static void Create()
        {
            m = new Material[(int)NHMat.Count]; emis = new Color[(int)NHMat.Count];
            litBase = Resources.Load<Material>("NeonHorizon/NH_LitBase"); litEmis = Resources.Load<Material>("NeonHorizon/NH_LitEmissive");
            BuildPalette(); BuildWorldMaps();
            Color w = Color.white;
            Material ter = Lit("Terrain", World, null, null, w, .12f, 0); ter.SetTexture("_DetailAlbedoMap", T("Detail")); ter.SetTexture("_DetailNormalMap", T("Detail_N")); ter.SetTextureScale("_DetailAlbedoMap", new Vector2(1600, 1600)); ter.SetFloat("_DetailAlbedoMapScale", 1f); ter.SetFloat("_DetailNormalMapScale", .9f); ter.EnableKeyword("_DETAIL_MULX2");
            Put(NHMat.Terrain, ter, Color.black);
            Put(NHMat.TerrainFar, Lit("TerrainFar", World, null, WorldE, w, .1f, 0), w * 2.2f);
            Put(NHMat.Pave, Lit("Pave", T("Pave"), T("Pave_N"), null, w, .35f, 0), Color.black);
            Material Road(string n) { Material r = Lit(n, T(n), T("Asphalt_N"), null, w, .5f, 0, .6f); return r; }
            Put(NHMat.Street, Road("Street"), Color.black); Put(NHMat.Avenue, Road("Avenue"), Color.black); Put(NHMat.Highway, Road("Highway"), Color.black);
            Material Fac(string n, float s, float me) => Lit(n, T(n), T(n + "_N"), T(n + "_E"), w, s, me);
            Put(NHMat.FacadeApt, Fac("FacadeApt", .22f, 0), w * 2.1f); Put(NHMat.FacadeOffice, Fac("FacadeOffice", .4f, .1f), w * 1.9f); Put(NHMat.FacadeGlass, Fac("FacadeGlass", .86f, .55f), w * 1.7f); Put(NHMat.FacadeInd, Fac("FacadeInd", .35f, .3f), w * 2.4f);
            Put(NHMat.Shop, Lit("Shop", T("Shop"), null, T("Shop_E"), w, .55f, 0), w * 2.3f);
            Put(NHMat.Concrete, Lit("Concrete", T("Concrete"), T("Concrete_N"), null, w, .22f, 0), Color.black);
            Put(NHMat.Solid, Lit("Solid", Palette, null, null, w, .2f, 0), Color.black);
            Put(NHMat.Paint, Lit("Paint", Palette, null, null, w, .88f, .35f), Color.black);
            Put(NHMat.PaintMatte, Lit("PaintMatte", Palette, null, null, w, .32f, 0), Color.black); Put(NHMat.PaintChrome, Lit("PaintChrome", Palette, null, null, w, .97f, .95f), Color.black);
            Detail(NHMat.Solid, 0); Detail(NHMat.Paint, 1); Detail(NHMat.PaintMatte, 1); Detail(NHMat.PaintChrome, 2);
            Real(NHMat.Street, 0); Real(NHMat.Avenue, 0); Real(NHMat.Highway, 0); Real(NHMat.Pave, 1); Real(NHMat.Concrete, 2); Real(NHMat.Terrain, 3); Real(NHMat.FacadeApt, 4); Real(NHMat.FacadeOffice, 5); Real(NHMat.FacadeGlass, 6); Real(NHMat.FacadeInd, 7); Real(NHMat.Shop, 8);
            Shader ys = Resources.Load<Shader>("NeonHorizon/Shaders/NHYaprak"); Texture2D yt = Resources.Load<Texture2D>("NeonHorizon/Tex/NH_Yaprak"); Material ym = ys != null && yt != null ? new Material(ys) { name = "NH_Yaprak", enableInstancing = true } : new Material(m[(int)NHMat.Solid]); if (ys != null && yt != null) { ym.SetTexture("_BaseMap", yt); ym.SetFloat("_Cutoff", .4f); ym.SetFloat("_Cull", 0); ym.EnableKeyword("_ALPHATEST_ON"); ym.doubleSidedGI = true; } Put(NHMat.Yaprak, ym, Color.black); for (NHMat ik = NHMat.IcMermerBeyaz; ik < NHMat.FacadeEski; ik++) Put(ik, Resources.Load<Material>("NeonHorizon/Ic/Mat/" + ik) ?? m[(int)NHMat.Concrete] ?? m[(int)NHMat.Solid], Color.black);
            { Shader rs = Resources.Load<Shader>("NeonHorizon/Shaders/NHAraba"); Texture2D ra = Resources.Load<Texture2D>("NeonHorizon/Tex/NH_ArabaA"); Material rm = rs != null && ra != null ? new Material(rs) { name = "NH_Araba", enableInstancing = true } : new Material(m[(int)NHMat.Paint]); if (rs != null && ra != null) { rm.SetTexture("_BaseMap", ra); Shader.SetGlobalTexture("_NHArabaN", Resources.Load<Texture2D>("NeonHorizon/Tex/NH_ArabaN")); Shader.SetGlobalTexture("_NHArabaM", Resources.Load<Texture2D>("NeonHorizon/Tex/NH_ArabaM")); } Put(NHMat.ArabaDoku, rm, Color.black); }
            foreach (NHMat ik in new[] { NHMat.IcRevzen, NHMat.IcKundekari, NHMat.IcAfis }) Put(ik, Resources.Load<Material>("NeonHorizon/Ic/Mat/" + ik) ?? m[(int)NHMat.Solid], Color.black);
            Put(NHMat.FacadeEski, Fac("FacadeEski", .2f, 0), w * 2.1f); Real(NHMat.FacadeEski, 9);
            Texture2D s2 = T("Signs2"); Put(NHMat.Sign2, Lit("Sign2", s2, null, s2, w, .4f, 0), w * 3.2f);
            Put(NHMat.Neon, Lit("Neon", Palette, null, Palette, w, .3f, 0), w * 6.5f);
            Put(NHMat.VitrayCam, Lit("VitrayCam", Palette, null, Palette, w, .7f, 0), w * 1.1f);
            Put(NHMat.Lamp, Lit("Lamp", Palette, null, Palette, w, .3f, 0), w * 7f);
            Texture2D sg = T("Signs"), ad = T("Ads"); Put(NHMat.Sign, Lit("Sign", sg, null, sg, w, .4f, 0), w * 3.4f); Put(NHMat.Ad, Lit("Ad", ad, null, ad, w, .5f, 0), w * 2.6f);
            Put(NHMat.SignalA, Lit("SignalA", Texture2D.whiteTexture, null, Texture2D.whiteTexture, w, .3f, 0), Color.black); Put(NHMat.SignalB, Lit("SignalB", Texture2D.whiteTexture, null, Texture2D.whiteTexture, w, .3f, 0), Color.black);
            Material gl = new Material(Sh("NHGlow", "NeonHorizon/Glow")) { name = "NH_Glow" }; gl.SetTexture("_MainTex", T("Glow")); Put(NHMat.Glow, gl, Color.black);
            Holo = new Material(gl) { name = "NH_Holo" }; Holo.SetFloat("_Scan", 1f); Holo.SetFloat("_DayAmount", .35f); Holo.SetColor("_Tint", w * .55f);
            Rain = new Material(gl) { name = "NH_Rain" }; Rain.SetTexture("_MainTex", Texture2D.whiteTexture); Rain.SetFloat("_DayAmount", 1f);
            Smoke = new Material(gl) { name = "NH_Duman" }; Smoke.SetTexture("_MainTex", Puff()); Smoke.SetFloat("_DayAmount", 1f);
            Water = new Material(Sh("NHWater", "NeonHorizon/Water")) { name = "NH_Water" }; Water.SetTexture("_BumpMap", T("Water_N"));
            Sky = new Material(Sh("NHSky", "NeonHorizon/Sky")) { name = "NH_Sky" };
        }

        /// <summary>night 0..1, wet 0..1: pencere/lamba emisyonu ve ıslak asfalt.</summary>
        public static float Kesinti;
        public static void SetTime(float night, float wet)
        {
            Shader.SetGlobalFloat("_NH_Wet", wet);
            void E(NHMat k, float f) => m[(int)k].SetColor(EmissionColor, emis[(int)k] * (f * (1 - .97f * Kesinti)));
            float win = Mathf.SmoothStep(0, 1, night); E(NHMat.TerrainFar, win); E(NHMat.FacadeApt, win); E(NHMat.FacadeEski, win); E(NHMat.FacadeOffice, Mathf.Lerp(.06f, 1, win)); E(NHMat.FacadeGlass, Mathf.Lerp(.05f, 1, win)); E(NHMat.FacadeInd, Mathf.Lerp(.06f, 1, win));
            E(NHMat.Shop, Mathf.Lerp(.3f, 1, win)); float ic = Mathf.Max(win, Mathf.Max(NHKulup.Gece, NHAtmosphere.Ic)); E(NHMat.Neon, Mathf.Lerp(.28f, 1, ic)); E(NHMat.Lamp, Mathf.Lerp(.12f, 1, ic)); E(NHMat.VitrayCam, Mathf.Lerp(.3f, 1, ic)); E(NHMat.Sign, Mathf.Lerp(.35f, 1, ic)); E(NHMat.Sign2, Mathf.Lerp(.4f, 1, ic)); E(NHMat.Ad, Mathf.Lerp(.45f, 1, win));
            void S(NHMat k, float dry, float w) => m[(int)k].SetFloat(Smooth, Mathf.Lerp(dry, w, wet));
            S(NHMat.Street, .42f, .93f); S(NHMat.Avenue, .42f, .93f); S(NHMat.Highway, .4f, .9f); S(NHMat.Pave, .3f, .86f); S(NHMat.Terrain, .1f, .32f);
            Color wc = Color.white * Mathf.Lerp(1f, .62f, wet); wc.a = 1; foreach (NHMat k in new[] { NHMat.Street, NHMat.Avenue, NHMat.Highway, NHMat.Pave }) m[(int)k].SetColor("_BaseColor", wc);
        }
        public static void SetSignals(Color a, Color b)
        {
            m[(int)NHMat.SignalA].SetColor(EmissionColor, a * 5f); m[(int)NHMat.SignalB].SetColor(EmissionColor, b * 5f); m[(int)NHMat.SignalA].SetColor("_BaseColor", a); m[(int)NHMat.SignalB].SetColor("_BaseColor", b);
        }

        public static readonly Color32[] Pal =
        {
            C(14,14,18),C(48,50,56),C(104,106,110),C(168,170,172),C(228,228,226),C(136,132,126),C(142,74,56),C(132,94,58),C(78,54,36),C(192,170,128),C(38,72,34),C(54,92,40),C(30,58,36),C(74,54,38),C(214,24,28),C(226,104,26),
            C(238,186,28),C(44,150,66),C(28,128,128),C(34,84,190),C(24,36,78),C(84,40,128),C(255,16,150),C(255,56,104),C(0,214,255),C(255,140,34),C(142,62,255),C(150,255,60),C(232,190,160),C(190,136,102),C(118,78,54),C(44,30,24),
            C(48,62,92),C(56,46,52),C(28,26,28),C(14,22,30),C(128,72,42),C(222,212,188),C(122,120,114),C(84,96,104),C(255,206,148),C(206,226,255),C(255,30,24),C(40,255,90),C(30,34,44),C(164,122,78),C(20,20,22),C(196,200,206),
            C(150,60,24),C(90,8,20),C(170,16,70),C(186,140,40),C(12,60,44),C(110,190,30),C(20,110,120),C(110,190,226),C(16,30,120),C(70,20,150),C(190,90,220),C(240,120,170),C(120,96,72),C(200,190,170),C(70,84,60),C(236,236,240)
        };
        private static Color32 C(byte r, byte g, byte b) => new Color32(r, g, b, 255);

        private static void BuildPalette()
        {
            Color32[] px = new Color32[64 * 64];
            for (int y = 0; y < 64; y++) for (int x = 0; x < 64; x++) { int i = y / 4 * 16 + x / 4; px[y * 64 + x] = i < Pal.Length ? Pal[i] : C(255, 0, 255); }
            Palette = new Texture2D(64, 64, TextureFormat.RGBA32, false) { name = "NH_Palette", filterMode = FilterMode.Point }; Palette.SetPixels32(px); Palette.Apply(false);
        }

        /// <summary>Dünyanın kuşbakışı renk + gece ışığı haritası (uzak arazi, minimap).</summary>
        private static void BuildWorldMaps()
        {
            const int S = 2048; Color32[] a = new Color32[S * S], e = new Color32[S * S]; float mpp = NHWorld.Size / S;
            Parallel.For(0, S, y =>
            {
                for (int x = 0; x < S; x++)
                {
                    float wx = (x + .5f) * mpp - NHWorld.Half, wz = (y + .5f) * mpp - NHWorld.Half, h = NHWorld.HeightAt(wx, wz), d = NHWorld.Sample(NHWorld.Density, wx, wz), md = NHWorld.Sample(NHWorld.MajorDist, wx, wz), co = NHWorld.Sample(NHWorld.Coast, wx, wz);
                    float n = NHNoise.Perlin(wx * .02f + 90f, wz * .02f + 40f), n2 = NHNoise.Perlin(wx * .11f + 9f, wz * .11f + 4f); Color c;
                    if (h < -.4f) c = Color.Lerp(new Color(.09f, .22f, .24f), new Color(.015f, .05f, .075f), Mathf.Clamp01(-h / 10f));
                    else
                    {
                        Color grass = Color.Lerp(new Color(.13f, .20f, .075f), new Color(.21f, .26f, .11f), n), forest = Color.Lerp(new Color(.055f, .12f, .05f), new Color(.10f, .16f, .06f), n2);
                        c = Color.Lerp(forest, grass, Mathf.Clamp01(d * 3f + n * .5f)); c = Color.Lerp(c, new Color(.30f, .27f, .21f), Mathf.Clamp01((n2 - .62f) * 2.2f));
                        c = Color.Lerp(c, new Color(.30f, .30f, .31f), Mathf.Clamp01((d - .2f) * 5f) * .82f); int cv = NHWorld.CoverAt(wx, wz); if (cv == 9) c = new Color(.27f, .27f, .275f); else if (cv <= 1) { float bahce = Mathf.Clamp01((n2 * .7f + n * .3f + (cv == 0 ? .09f : 0) - .55f) * 18f); c = Color.Lerp(new Color(.30f, .30f, .30f), grass, bahce); } else if (cv == 2) c = Color.Lerp(grass, new Color(.16f, .24f, .08f), .5f); else if (cv == 3 || cv == 5) c = forest; else if (cv == 4) c = new Color(.12f, .28f, .10f); else if (cv == 6) c = new Color(.46f, .41f, .31f); else if (cv == 8) c = new Color(.16f, .16f, .17f); else if (cv == 9) c = new Color(.27f, .26f, .25f); else if (cv == 10) c = new Color(.03f, .12f, .15f); if (co < 16f && cv != 1) c = Color.Lerp(new Color(.46f, .41f, .31f), c, Mathf.Clamp01((co - 5f) / 11f));
                        if (md < 0) c = new Color(.10f, .10f, .115f);
                    }
                    a[y * S + x] = c; Color g = Color.black;
                    if (h > 0) { if (md < 6f) g = md < 0 ? new Color(.42f, .24f, .07f) : new Color(.16f, .08f, .03f); else if (d > .2f) g = new Color(.045f, .026f, .04f) * (d * n2 * 2f); if (co < 30f && co > 2f && d > .15f) g += new Color(.22f, .02f, .12f); }
                    e[y * S + x] = g;
                }
            });
            void Line(Vector2 p, Vector2 q)
            {
                int k = Mathf.Max(1, Mathf.CeilToInt(Vector2.Distance(p, q) / mpp));
                for (int i = 0; i <= k; i++) { Vector2 r = Vector2.Lerp(p, q, i / (float)k); int x = (int)((r.x + NHWorld.Half) / mpp), y = (int)((r.y + NHWorld.Half) / mpp); for (int o = 0; o < 4; o++) { int X = Mathf.Clamp(x + o % 2, 0, S - 1), Y = Mathf.Clamp(y + o / 2, 0, S - 1); a[Y * S + X] = new Color32(34, 34, 38, 255); e[Y * S + X] = i % 6 < 2 ? new Color32(150, 96, 60, 255) : new Color32(52, 32, 30, 255); } }
            }
            foreach (NHWorld.Edge q in NHWorld.Edges) if (q.cls < 6 && !(q.bridge && NHWorld.HeightAt(q.Mid.x, q.Mid.z) < 0)) for (int i = 0; i < q.p.Length - 1; i++) Line(new Vector2(q.p[i].x, q.p[i].z), new Vector2(q.p[i + 1].x, q.p[i + 1].z));
            World = Tex(S, a, "NH_World"); WorldE = Tex(S, e, "NH_WorldE");
        }
        private static Texture2D Tex(int s, Color32[] p, string n) { Texture2D t = new Texture2D(s, s, TextureFormat.RGBA32, true) { name = n, wrapMode = TextureWrapMode.Clamp, anisoLevel = 4 }; t.SetPixels32(p); t.Apply(true); return t; }
    }
}
