using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace NeonHorizon
{
    /// <summary>Gece-gündüz döngüsü, gökyüzü, sis, yağmur, post-process, ışık havuzu ve ıslak zemin yansımaları.</summary>
    public class NHAtmosphere : MonoBehaviour
    {
        public static float Night { get; private set; }
        [Range(0, 24)] public float hour = 21.5f; public float dayMinutes = 24f; public bool autoWeather = true; public bool raining = true; public int lightCount = 36; public bool reflections = true;
        public Transform focus; public NHStreamer streamer; public bool Fast;
        private Light sun; private readonly List<Light> pool = new List<Light>(); private readonly List<NHChunkData.L> cand = new List<NHChunkData.L>(); /// <summary>Oyuncu içerideyse 1: iç mekân ışıkları gündüz de yanar.</summary>
        public static float Ic { get; private set; }
        private ChannelMixer karis; private int karisSu = -1; /// <summary>Renk körlüğü düzeltmesi: kaybolan ton farkı, görülen kanallara taşınır (Machado benzetimi üstünden).</summary>
        private void RenkKor()
        {
            int k = NHSettings.RenkKor; if (karis == null || k == karisSu) return; karisSu = k; float[,] c = { { 1, 0, 0 }, { 0, 1, 0 }, { 0, 0, 1 } }; if (k > 0)
            {
                float[][] b = { new[] { .152286f, 1.052583f, -.204868f, .114503f, .786281f, .099216f, -.003882f, -.048116f, 1.051998f }, new[] { .367322f, .860646f, -.227968f, .280085f, .672501f, .047413f, -.01182f, .04294f, .968881f }, new[] { 1.255528f, -.076749f, -.178779f, -.078411f, .930809f, .147602f, .004733f, .691367f, .3039f } }; float[] s = b[k - 1]; float[,] kay = k < 3 ? new float[,] { { 0, 0, 0 }, { .7f, 1, 0 }, { .7f, 0, 1 } } : new float[,] { { 1, 0, .7f }, { 0, 1, .7f }, { 0, 0, 0 } };
                for (int i = 0; i < 3; i++) for (int j = 0; j < 3; j++) for (int m = 0; m < 3; m++) c[i, j] += kay[i, m] * ((m == j ? 1 : 0) - s[m * 3 + j]);
            }
            float Y(int i, int j) => Mathf.Clamp(c[i, j] * 100, -200, 200); karis.redOutRedIn.Override(Y(0, 0)); karis.redOutGreenIn.Override(Y(0, 1)); karis.redOutBlueIn.Override(Y(0, 2)); karis.greenOutRedIn.Override(Y(1, 0)); karis.greenOutGreenIn.Override(Y(1, 1)); karis.greenOutBlueIn.Override(Y(1, 2)); karis.blueOutRedIn.Override(Y(2, 0)); karis.blueOutGreenIn.Override(Y(2, 1)); karis.blueOutBlueIn.Override(Y(2, 2));
        }
        private float icK; private float wet, rain, weatherT = 90f, pickT, probeT, matT; private ParticleSystem ps; private ReflectionProbe probe; private Bloom bloom; private ColorAdjustments color; private WhiteBalance white; private ShadowsMidtonesHighlights smh; private DepthOfField dof; private ScreenSpaceReflectionVolumeSettings ssr; private float talk;
        /// <summary>Sohbette arka planı yumuşatmak için.</summary>
        public System.Func<bool> Talking;
        private static readonly Vector4[] haloP = new Vector4[24], haloC = new Vector4[24]; private Transform holoRoot;
        private const float LightScale = 11f;
        private static readonly int ITop = Shader.PropertyToID("_NH_SkyTop"), IMid = Shader.PropertyToID("_NH_SkyMid"), IHor = Shader.PropertyToID("_NH_SkyHor"), ISunD = Shader.PropertyToID("_NH_SunDir"), ISunC = Shader.PropertyToID("_NH_SunCol"), IMoon = Shader.PropertyToID("_NH_MoonDir"), INight = Shader.PropertyToID("_NH_Night"), ICloud = Shader.PropertyToID("_NH_Cloud"), IRain = Shader.PropertyToID("_NH_Rain"), IT = Shader.PropertyToID("_NH_T"), IFog = Shader.PropertyToID("_NH_FogD");

        private static Gradient G(params object[] a) { GradientColorKey[] k = new GradientColorKey[a.Length / 2]; for (int i = 0; i < k.Length; i++) k[i] = new GradientColorKey((Color)a[i * 2 + 1], (float)a[i * 2] / 24f); return new Gradient { colorKeys = k, alphaKeys = new[] { new GradientAlphaKey(1, 0), new GradientAlphaKey(1, 1) } }; }
        private static Color C(float r, float g, float b) => new Color(r, g, b);
        private readonly Gradient top = G(0f, C(.010f, .012f, .035f), 5f, C(.03f, .03f, .09f), 7f, C(.13f, .24f, .46f), 12f, C(.12f, .32f, .66f), 17f, C(.14f, .22f, .48f), 19.3f, C(.07f, .04f, .16f), 21f, C(.012f, .012f, .04f), 24f, C(.010f, .012f, .035f));
        private readonly Gradient mid = G(0f, C(.026f, .026f, .080f), 5f, C(.10f, .06f, .16f), 7f, C(.50f, .44f, .50f), 12f, C(.36f, .56f, .78f), 17f, C(.52f, .45f, .48f), 19.3f, C(.32f, .10f, .28f), 21f, C(.034f, .028f, .092f), 24f, C(.026f, .026f, .080f));
        private readonly Gradient hor = G(0f, C(.115f, .038f, .112f), 5f, C(.26f, .10f, .20f), 6.8f, C(.95f, .55f, .36f), 12f, C(.66f, .76f, .82f), 17.3f, C(.92f, .60f, .38f), 19.3f, C(.70f, .20f, .30f), 21f, C(.145f, .045f, .130f), 24f, C(.115f, .038f, .112f));

        public void Setup(Camera cam)
        {
            GameObject s = new GameObject("Gunes_Ay"); s.transform.SetParent(transform, false); sun = s.AddComponent<Light>(); sun.type = LightType.Directional; sun.shadows = LightShadows.Soft; sun.shadowStrength = 1f; RenderSettings.sun = sun; RenderSettings.skybox = NHMaterials.Sky; RenderSettings.ambientMode = AmbientMode.Trilight; RenderSettings.fog = true; RenderSettings.fogMode = FogMode.ExponentialSquared;
            foreach (Light l in FindObjectsByType<Light>(FindObjectsSortMode.None)) if (l != sun && l.type == LightType.Directional) l.enabled = false;
            Transform pr = new GameObject("Neon_Isik_Havuzu").transform; pr.SetParent(transform, false); for (int i = 0; i < lightCount; i++) { Light l = new GameObject("L" + i).AddComponent<Light>(); l.transform.SetParent(pr, false); l.type = LightType.Point; l.shadows = LightShadows.None; l.enabled = false; pool.Add(l); }
            // Post-process
            GameObject v = new GameObject("PostProcess"); v.transform.SetParent(transform, false); Volume vol = v.AddComponent<Volume>(); vol.isGlobal = true; vol.priority = 100; VolumeProfile pf = ScriptableObject.CreateInstance<VolumeProfile>(); vol.sharedProfile = pf;
            bloom = pf.Add<Bloom>(true); bloom.threshold.Override(.95f); bloom.intensity.Override(.9f); bloom.scatter.Override(.72f); bloom.highQualityFiltering.Override(true); bloom.tint.Override(new Color(1f, .93f, 1f));
            karis = pf.Add<ChannelMixer>(true); Tonemapping tm = pf.Add<Tonemapping>(true); tm.mode.Override(TonemappingMode.ACES); color = pf.Add<ColorAdjustments>(true); color.contrast.Override(9f); color.saturation.Override(6f); color.postExposure.Override(.3f);
            Vignette vg = pf.Add<Vignette>(true); vg.intensity.Override(.24f); vg.smoothness.Override(.45f); ChromaticAberration ca = pf.Add<ChromaticAberration>(true); ca.intensity.Override(.05f); FilmGrain fg = pf.Add<FilmGrain>(true); fg.type.Override(FilmGrainLookup.Medium1); fg.intensity.Override(.13f);
            white = pf.Add<WhiteBalance>(true); white.temperature.Override(0f); white.tint.Override(0f); smh = pf.Add<ShadowsMidtonesHighlights>(true); smh.shadows.Override(new Vector4(1, 1, 1, 0)); smh.midtones.Override(new Vector4(1, 1, 1, 0)); smh.highlights.Override(new Vector4(1, 1, 1, 0));
            dof = pf.Add<DepthOfField>(true); dof.mode.Override(DepthOfFieldMode.Off); dof.gaussianStart.Override(7f); dof.gaussianEnd.Override(34f); dof.gaussianMaxRadius.Override(1f); dof.highQualitySampling.Override(true);
            ssr = pf.Add<ScreenSpaceReflectionVolumeSettings>(false); Reflect(reflections); ssr.minimumSmoothness.Override(.45f); ssr.smoothnessFadeStart.Override(.62f); ssr.resolution.Override(ScreenSpaceReflectionVolumeSettings.Resolution.Half); ssr.maxRayLength.Override(60f); ssr.rayLengthFade.Override(15f);
            UniversalAdditionalCameraData cd = cam.GetUniversalAdditionalCameraData(); cd.renderPostProcessing = true; cd.stopNaN = true; cd.antialiasing = AntialiasingMode.SubpixelMorphologicalAntiAliasing; cd.volumeLayerMask = ~0; cam.allowHDR = true;
            SetupRain(); Holograms(); if (raining) { rain = .7f; wet = 1f; }
            { GameObject r = new GameObject("Yansima"); r.transform.SetParent(transform, false); probe = r.AddComponent<ReflectionProbe>(); probe.mode = ReflectionProbeMode.Realtime; probe.refreshMode = ReflectionProbeRefreshMode.ViaScripting; probe.timeSlicingMode = ReflectionProbeTimeSlicingMode.IndividualFaces; probe.resolution = 128; probe.hdr = true; probe.size = Vector3.one * 24000f; probe.nearClipPlane = .4f; probe.farClipPlane = 900f; probe.shadowDistance = 0; probe.intensity = 1f; probe.enabled = reflections; }
            Apply(0);
        }

        private void Reflect(bool on) => ssr.mode.Override(on ? ScreenSpaceReflectionVolumeSettings.ReflectionMode.OpaquesOnly : ScreenSpaceReflectionVolumeSettings.ReflectionMode.Disabled);
        private void OnDestroy() => Shader.SetGlobalVector("_NHF_Sun", Vector4.zero);

        private void SetupRain()
        {
            GameObject g = new GameObject("Yagmur"); g.transform.SetParent(transform, false); ps = g.AddComponent<ParticleSystem>(); ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear); ParticleSystem.MainModule m = ps.main; m.loop = true; m.startLifetime = .95f; m.startSpeed = 0; m.startSize = .022f; m.maxParticles = 6000; m.simulationSpace = ParticleSystemSimulationSpace.World; m.startColor = new Color(.16f, .19f, .24f, 1f);
            ParticleSystem.EmissionModule e = ps.emission; e.rateOverTime = 0; ParticleSystem.ShapeModule sh = ps.shape; sh.shapeType = ParticleSystemShapeType.Box; sh.scale = new Vector3(44, 1, 44); ParticleSystem.VelocityOverLifetimeModule vl = ps.velocityOverLifetime; vl.enabled = true; vl.space = ParticleSystemSimulationSpace.World; vl.x = new ParticleSystem.MinMaxCurve(1.6f); vl.y = new ParticleSystem.MinMaxCurve(-21f); vl.z = new ParticleSystem.MinMaxCurve(.6f);
            ParticleSystemRenderer r = g.GetComponent<ParticleSystemRenderer>(); r.renderMode = ParticleSystemRenderMode.Stretch; r.velocityScale = .035f; r.lengthScale = 1f; r.sharedMaterial = NHMaterials.Rain; r.shadowCastingMode = ShadowCastingMode.Off; ps.Play();
        }

        /// <summary>Kampüs ve meydan üstünde dönen hologram halkaları + hologram balık.</summary>
        private void Holograms()
        {
            holoRoot = new GameObject("Hologramlar").transform; holoRoot.SetParent(transform, false); int k = 0;
            foreach (Vector4 h in NHLandmarks.Holos)
            {
                NHMeshBuilder b = new NHMeshBuilder(); Color32 c1 = k % 2 == 0 ? new Color32(20, 190, 255, 255) : new Color32(255, 30, 160, 255), c2 = k % 2 == 0 ? new Color32(150, 60, 255, 255) : new Color32(255, 120, 40, 255); const int S = 48; Vector2 uv = new Vector2(.25f, .75f);
                NHMeshBuilder.Sub s = b.Get(NHMat.Glow); void Tri(Vector3 p, Vector3 q, Vector3 r, Color32 c) { foreach (Vector3 v in new[] { p, q, r, p, r, q }) s.i.Add(b.Vert(s, v, Vector3.up, uv, Vector3.right, c)); }
                for (int i = 0; i < S; i++) { float a = i * Mathf.PI * 2 / S, d = (i + .7f) * Mathf.PI * 2 / S; Vector3 P(float t, float r, float y) => new Vector3(Mathf.Cos(t) * r, y, Mathf.Sin(t) * r); Tri(P(a, 1, -.06f), P(a, 1, .06f), P(d, 1, .06f), c1); Tri(P(a, 1, -.06f), P(d, 1, .06f), P(d, 1, -.06f), c1); if (i % 3 == 0) { Tri(P(a, 1.12f, -.16f), P(a, 1.12f, .16f), P(d, 1.12f, .16f), c2); } }
                // balık gövdesi: x ekseni boyunca
                const int L = 14, R = 10; Vector3 F(int i, int j) { float t = i / (float)L, w = Mathf.Sin(Mathf.PI * Mathf.Pow(t, .75f)) * .24f + .012f, a = j * Mathf.PI * 2 / R; return new Vector3(t * 1.5f - .75f, Mathf.Cos(a) * w * 1.25f, Mathf.Sin(a) * w + Mathf.Sin(t * 5f) * .09f); }
                for (int i = 0; i < L; i++) for (int j = 0; j < R; j++) { Color32 c = Color32.Lerp(c2, c1, (Mathf.Cos(j * Mathf.PI * 2 / R) + 1) * .5f); c = Color32.Lerp(new Color32(0, 0, 0, 255), c, .5f); Tri(F(i, j), F(i + 1, j), F(i + 1, j + 1), c); Tri(F(i, j), F(i + 1, j + 1), F(i, j + 1), c); }
                Vector3 tb = F(L, 0); Tri(tb, tb + new Vector3(.42f, .34f, .05f), tb + new Vector3(.24f, 0, 0), c1); Tri(tb, tb + new Vector3(.42f, -.34f, .05f), tb + new Vector3(.24f, 0, 0), c1); Tri(new Vector3(-.2f, .28f, 0), new Vector3(.12f, .62f, .04f), new Vector3(.25f, .24f, 0), c2);
                GameObject g = b.ToObject("Holo_" + k, holoRoot, false); g.GetComponent<MeshRenderer>().sharedMaterial = NHMaterials.Holo; g.transform.localPosition = new Vector3(h.x, h.y, h.z); g.transform.localScale = Vector3.one * h.w; k++;
            }
        }

        private int saatDk = -1; private string saatY = "";
        public string Clock { get { int h = (int)hour, m = (int)((hour - h) * 60); if (saatDk != h * 60 + m) { saatDk = h * 60 + m; saatY = h.ToString("00") + ":" + m.ToString("00"); } return saatY; } }   // yazı dakikada bir kurulur
        public float RainAmount => rain;
        public void Configure(int lights, bool refl)
        {
            Transform pr = pool.Count > 0 ? pool[0].transform.parent : transform; while (pool.Count > lights) { Light l = pool[pool.Count - 1]; pool.RemoveAt(pool.Count - 1); Destroy(l.gameObject); } while (pool.Count < lights) { Light l = new GameObject("L" + pool.Count).AddComponent<Light>(); l.transform.SetParent(pr, false); l.type = LightType.Point; l.shadows = LightShadows.None; l.enabled = false; pool.Add(l); } lightCount = lights; if (probe != null) probe.enabled = refl; reflections = refl; if (ssr != null) Reflect(refl);
        }
        public string Weather => rain > .1f ? "ASİT YAĞMURU" : wet > .3f ? "ISLAK / PUSLU" : "AÇIK";
        public void ToggleRain() { raining = !raining; autoWeather = false; }
        public void NextPreset() { float[] p = { 6.6f, 12f, 18.9f, 22f }; foreach (float h in p) if (h > hour + .2f) { hour = h; return; } hour = p[0]; }

        private static readonly Unity.Profiling.ProfilerMarker olcIsaret = new Unity.Profiling.ProfilerMarker("NH NHAtmosphere");
        public void Tick(float dt)
        { RenkKor(); using Unity.Profiling.ProfilerMarker.AutoScope olcum = olcIsaret.Auto();
            hour = (hour + dt * 24f / Mathf.Max(.5f, dayMinutes * 60f) * (Fast ? 60f : 1f)) % 24f; if (autoWeather && (weatherT -= dt) < 0) { raining = !raining; weatherT = raining ? 150f : 260f; } rain = Mathf.MoveTowards(rain, raining ? 1f : 0f, dt * .12f); wet = Mathf.MoveTowards(wet, raining ? 1f : 0f, dt * (raining ? .09f : .014f)); Apply(dt);
        }

        private void Apply(float dt)
        {
            float t = hour / 24f, a = (hour - 6f) / 24f * 360f; Quaternion sq = Quaternion.Euler(a, 208f, 0); Vector3 sd = -(sq * Vector3.forward); float el = sd.y; Night = 1f - Mathf.SmoothStep(0, 1, Mathf.InverseLerp(-.10f, .16f, el)); Quaternion mq = Quaternion.Euler(48f, 152f, 0); Vector3 md = -(mq * Vector3.forward); float grey = rain * .55f;
            Color ct = top.Evaluate(t), cm = mid.Evaluate(t), ch = hor.Evaluate(t); Color Dull(Color c, float k) { float l = c.r * .3f + c.g * .5f + c.b * .2f; return Color.Lerp(c, new Color(l, l * 1.02f, l * 1.08f) * .8f, k * (1f - Night)); } ct = Dull(ct, grey * 1.5f); cm = Dull(cm, grey * 1.5f); ch = Dull(ch, grey * 1.5f);
            float day = 1f - Night; Color sc = Color.Lerp(new Color(1f, .46f, .2f), new Color(1f, .95f, .86f), Mathf.InverseLerp(0, .42f, el)); bool isSun = day > .04f; sun.transform.rotation = isSun ? (el < .05f ? Quaternion.Euler(3f, 208f, 0) : sq) : mq; sun.color = isSun ? sc : new Color(.42f, .5f, .86f); sun.intensity = isSun ? 3.1f * Mathf.SmoothStep(0, 1, day) * (1f - rain * .75f) : .22f * (1f - rain * .5f);
            RenderSettings.ambientSkyColor = Color.Lerp(Color.Lerp(cm, new Color(cm.grayscale, cm.grayscale, cm.grayscale), .5f) * 1.75f, new Color(.20f, .165f, .33f), Night); RenderSettings.ambientEquatorColor = Color.Lerp(Color.Lerp(ch, cm, .15f) * 1.4f, new Color(.21f, .125f, .21f), Night); RenderSettings.ambientGroundColor = Color.Lerp(sc * (.62f * Mathf.Clamp01(el * 2.5f + .25f) * (1f - rain * .5f)), new Color(.095f, .06f, .10f), Night); RenderSettings.reflectionIntensity = 1f;
            float fd = Mathf.Lerp(.000145f, .00019f, Night) + rain * .00022f; RenderSettings.fogColor = Color.Lerp(ch, cm, .25f); RenderSettings.fogDensity = fd;
            Shader.SetGlobalVector(ITop, ct); Shader.SetGlobalVector(IMid, cm); Shader.SetGlobalVector(IHor, Color.Lerp(ch, cm, .12f)); Shader.SetGlobalVector(ISunD, sd); Shader.SetGlobalVector(ISunC, sc * Mathf.SmoothStep(0, 1, Mathf.InverseLerp(-.12f, .02f, el)) * (1f - rain * .85f)); Shader.SetGlobalVector(IMoon, md); Shader.SetGlobalFloat(INight, Night); Shader.SetGlobalFloat(ICloud, Mathf.Lerp(.30f, .95f, Mathf.Max(rain, wet * .4f))); Shader.SetGlobalFloat(IRain, rain); Shader.SetGlobalFloat(IT, Time.time % 7200f); Shader.SetGlobalFloat(IFog, fd * 2.2f);
            float gold = day * (1f - Mathf.InverseLerp(.12f, .55f, el)) * (1f - rain * .8f); Color hs = sun.color * sun.intensity;
            Shader.SetGlobalVector("_NHF_Sun", new Vector4(hs.r, hs.g, hs.b, 1f)); Shader.SetGlobalVector("_NHF_Par", new Vector4(Mathf.Lerp(.0011f, .0042f, gold) + rain * .0016f + Night * .0006f, 38f, (.0011f + .0012f * Mathf.Max(rain, wet * .5f)) * Night, .68f));
            if ((matT -= dt) <= 0) { matT = .1f; icK = Ic = Mathf.MoveTowards(icK, NHLife.IcMekan ? 1 : 0, .08f); NHMaterials.SetTime(Night, wet); bloom.intensity.value = Mathf.Lerp(.28f - .1f * gold, .95f, Night) * (1 - .72f * icK); color.postExposure.value = Mathf.Lerp(.28f, .42f, Night) - gold * .16f - .3f * icK; white.temperature.value = gold * 14f - Night * 6f - rain * day * 8f; color.saturation.value = Mathf.Lerp(4f, 12f, Night);
                Vector4 V(float r, float g, float b, float w) => new Vector4(r, g, b, w); smh.shadows.value = Vector4.Lerp(V(.94f, .98f, 1.06f, .015f), V(.95f, .96f, 1.08f, 0), Night); smh.highlights.value = Vector4.Lerp(V(1.03f, 1f, .95f, 0), V(1f, .98f, 1.02f, 0), Night); }
            talk = Mathf.MoveTowards(talk, Talking != null && Talking() ? 1f : 0f, dt * 2.5f); dof.mode.value = talk > .01f ? DepthOfFieldMode.Gaussian : DepthOfFieldMode.Off; dof.gaussianMaxRadius.value = Mathf.Lerp(.5f, 1.2f, talk); dof.gaussianStart.value = Mathf.Lerp(40f, 6f, talk); dof.gaussianEnd.value = Mathf.Lerp(120f, 32f, talk);
            if (focus == null) return;
            ps.transform.position = focus.position + Vector3.up * 11f; ParticleSystem.EmissionModule em = ps.emission; em.rateOverTime = NHKiraat.Icerde || NHOda.Icerde ? 0 : rain * 5200f; if ((pickT -= dt) <= 0) { pickT = .2f; Pick(); }
            if (probe != null && probe.enabled) { probe.transform.position = focus.position + Vector3.up * 3.5f; if ((probeT -= dt) <= 0) { probeT = 3.5f; probe.RenderProbe(); } }
            for (int i = 0; i < holoRoot.childCount; i++) { Transform h = holoRoot.GetChild(i); h.localRotation = Quaternion.Euler(0, Time.time * (12f + i * 2f), 0); }
        }

        private void Pick()
        {
            float on = Mathf.Max(Mathf.SmoothStep(0, 1, Night), Ic) * (1 - NHMaterials.Kesinti); if (on < .02f) { foreach (Light l in pool) l.enabled = false; Shader.SetGlobalInt("_NHF_N", 0); return; } Vector3 f = focus.position + focus.forward * 14f; const float Max = 130f; cand.Clear();
            void Scan(List<NHChunkData.L> s) { foreach (NHChunkData.L l in s) if ((l.p - f).sqrMagnitude < Max * Max) cand.Add(l); }
            Scan(NHLandmarks.Lights); foreach (List<NHChunkData.L> s in streamer.ActiveLights()) Scan(s); cand.Sort((x, y) => ((x.p - f).sqrMagnitude / (x.r + 12f)).CompareTo((y.p - f).sqrMagnitude / (y.r + 12f))); float edge = cand.Count > pool.Count ? Mathf.Sqrt((cand[pool.Count].p - f).sqrMagnitude / (cand[pool.Count].r + 12f)) : 1e9f;
            const int Cast = 2; float lim = cand.Count > Cast ? Mathf.Sqrt((cand[Cast].p - f).sqrMagnitude / (cand[Cast].r + 12f)) : 1e9f; int halo = 0;
            for (int i = 0; i < pool.Count; i++) { Light l = pool[i]; if (i >= cand.Count) { l.enabled = false; continue; } NHChunkData.L c = cand[i]; float k = Mathf.Sqrt((c.p - f).sqrMagnitude / (c.r + 12f)); l.enabled = true; l.transform.position = c.p; l.color = c.c; l.range = c.r; l.intensity = c.i * LightScale * on * Mathf.Clamp01((edge - k) / Mathf.Max(.01f, edge * .18f));
                bool cast = i < Cast && reflections; l.shadows = cast ? LightShadows.Soft : LightShadows.None; if (cast) { l.shadowStrength = Mathf.Clamp01((lim - k) / Mathf.Max(.01f, lim * .25f)); l.shadowNearPlane = .7f; }
                if (halo < haloP.Length) { haloP[halo] = new Vector4(c.p.x, c.p.y, c.p.z, c.r); Color q = c.c * l.intensity; haloC[halo++] = q; } }
            Shader.SetGlobalVectorArray("_NHF_P", haloP); Shader.SetGlobalVectorArray("_NHF_C", haloC); Shader.SetGlobalInt("_NHF_N", halo);
        }
    }
}
