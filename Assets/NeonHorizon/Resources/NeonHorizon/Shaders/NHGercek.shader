Shader "NeonHorizon/Gercek"
{
    // Şehir yüzeyleri: 16 gerçek fotoğraf doku (Poly Haven, CC0). _DetailAlbedoMapScale: 0 yol, 1 kaldırım, 2 beton, 3 arazi, 4 apartman, 5 ofis, 6 cam, 7 sanayi.
    // Eski 1024 dokular maske olarak kalır (şerit, pencere, dünya rengi). Köşe rengi g = binanın çeşidi.
    Properties
    {
        // Specular vs Metallic workflow
        _WorkflowMode("WorkflowMode", Float) = 1.0

        [MainTexture] _BaseMap("Albedo", 2D) = "white" {}
        [MainColor] _BaseColor("Color", Color) = (1,1,1,1)

        _Cutoff("Alpha Cutoff", Range(0.0, 1.0)) = 0.5

        _Smoothness("Smoothness", Range(0.0, 1.0)) = 0.5
        _SmoothnessTextureChannel("Smoothness texture channel", Float) = 0

        _Metallic("Metallic", Range(0.0, 1.0)) = 0.0
        _MetallicGlossMap("Metallic", 2D) = "white" {}

        _SpecColor("Specular", Color) = (0.2, 0.2, 0.2)
        _SpecGlossMap("Specular", 2D) = "white" {}

        [ToggleOff] _SpecularHighlights("Specular Highlights", Float) = 1.0
        [ToggleOff] _EnvironmentReflections("Environment Reflections", Float) = 1.0
        [ToggleOff] _ScreenSpaceReflections("Screen Space Reflections", Float) = 1.0
        [ToggleUI] _ScreenSpaceReflectionsContributeTransparent("Screen Space Reflections Contribute Transparent", Float) = 1.0

        _BumpScale("Scale", Float) = 1.0
        _BumpMap("Normal Map", 2D) = "bump" {}

        _Parallax("Scale", Range(0.005, 0.08)) = 0.005
        _ParallaxMap("Height Map", 2D) = "black" {}

        _OcclusionStrength("Strength", Range(0.0, 1.0)) = 1.0
        _OcclusionMap("Occlusion", 2D) = "white" {}

        [HDR] _EmissionColor("Color", Color) = (0,0,0)
        _EmissionMap("Emission", 2D) = "white" {}

        _DetailMask("Detail Mask", 2D) = "white" {}
        _DetailAlbedoMapScale("Scale", Range(0.0, 2.0)) = 1.0
        _DetailAlbedoMap("Detail Albedo x2", 2D) = "linearGrey" {}
        _DetailNormalMapScale("Scale", Range(0.0, 2.0)) = 1.0
        [Normal] _DetailNormalMap("Normal Map", 2D) = "bump" {}

        // SRP batching compatibility for Clear Coat (Not used in Lit)
        [HideInInspector] _ClearCoatMask("_ClearCoatMask", Float) = 0.0
        [HideInInspector] _ClearCoatSmoothness("_ClearCoatSmoothness", Float) = 0.0

        // Blending state
        _Surface("__surface", Float) = 0.0
        _Blend("__blend", Float) = 0.0
        _ReceiveFog("__receiveFog", Float) = 1.0
        _Cull("__cull", Float) = 2.0
        [ToggleUI] _AlphaClip("__clip", Float) = 0.0
        [HideInInspector] _SrcBlend("__src", Float) = 1.0
        [HideInInspector] _DstBlend("__dst", Float) = 0.0
        [HideInInspector] _SrcBlendAlpha("__srcA", Float) = 1.0
        [HideInInspector] _DstBlendAlpha("__dstA", Float) = 0.0
        [HideInInspector] _ZWrite("__zw", Float) = 1.0
        [HideInInspector] _BlendModePreserveSpecular("_BlendModePreserveSpecular", Float) = 1.0
        [HideInInspector] _AlphaToMask("__alphaToMask", Float) = 0.0
        [HideInInspector] _AddPrecomputedVelocity("_AddPrecomputedVelocity", Float) = 0.0
        [HideInInspector] _XRMotionVectorsPass("_XRMotionVectorsPass", Float) = 1.0

        [ToggleUI] _ReceiveShadows("Receive Shadows", Float) = 1.0
        // Editmode props
        _QueueOffset("Queue offset", Float) = 0.0

        // ObsoleteProperties
        [HideInInspector] _MainTex("BaseMap", 2D) = "white" {}
        [HideInInspector] _Color("Base Color", Color) = (1, 1, 1, 1)
        [HideInInspector] _GlossMapScale("Smoothness", Float) = 0.0
        [HideInInspector] _Glossiness("Smoothness", Float) = 0.0
        [HideInInspector] _GlossyReflections("EnvironmentReflections", Float) = 0.0

        [HideInInspector][NoScaleOffset]unity_Lightmaps("unity_Lightmaps", 2DArray) = "" {}
        [HideInInspector][NoScaleOffset]unity_LightmapsInd("unity_LightmapsInd", 2DArray) = "" {}
        [HideInInspector][NoScaleOffset]unity_ShadowMasks("unity_ShadowMasks", 2DArray) = "" {}
    }

    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" "UniversalMaterialType" = "Lit" "IgnoreProjector" = "True" }
        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }
            Blend One Zero
            ZWrite On
            Cull [_Cull]
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            // Universal Pipeline keywords
#if defined(UNITY_PLATFORM_META_QUEST)
            #pragma multi_compile _ META_QUEST_LIGHTUNROLL
#endif
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile _ _ADDITIONAL_LIGHTS_VERTEX
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHTS
            #pragma multi_compile _ _LIGHT_FALLOFF_QUADRATIC
            #pragma multi_compile _ EVALUATE_SH_MIXED EVALUATE_SH_VERTEX
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
            #pragma multi_compile_fragment _ _REFLECTION_PROBE_BLENDING
            #pragma multi_compile_fragment _ _REFLECTION_PROBE_BOX_PROJECTION
            #pragma multi_compile_fragment _ _REFLECTION_PROBE_ATLAS
            #pragma multi_compile_fragment _ _SCREEN_SPACE_REFLECTION
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #pragma multi_compile_fragment _ _SCREEN_SPACE_OCCLUSION
            #pragma multi_compile_fragment _ _SCREEN_SPACE_IRRADIANCE
            #pragma multi_compile_fragment _ _DBUFFER_MRT1 _DBUFFER_MRT2 _DBUFFER_MRT3
            #pragma multi_compile_fragment _ _LIGHT_COOKIES
            #pragma multi_compile_fragment _ _VOLUMETRIC_FOG
            #pragma multi_compile_fragment _FOG_ANALYTIC _FOG_VOLUMETRIC
            #pragma multi_compile_local _ _NORMALMAP
            #pragma multi_compile_local_fragment _ _EMISSION
            #pragma shader_feature_local_fragment _TRANSPARENT_RECEIVE_FOG
            #pragma multi_compile _ _LIGHT_LAYERS
            #pragma multi_compile_fragment _ _CLUSTER_LIGHT_LOOP
            #pragma multi_compile _ _EXPOSURE
#if defined(UNITY_PLATFORM_META_QUEST)
            #pragma multi_compile _ META_QUEST_ORTHO_PROJ
            #pragma multi_compile _ META_QUEST_NO_SPOTLIGHTS_LIGHT_LOOP
#endif
            #include_with_pragmas "Packages/com.unity.render-pipelines.core/ShaderLibrary/FoveatedRenderingKeywords.hlsl"
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/RenderingLayers.hlsl"


            // -------------------------------------
            // Unity defined keywords
            #pragma multi_compile _ LIGHTMAP_SHADOW_MIXING
            #pragma multi_compile _ SHADOWS_SHADOWMASK
            #pragma multi_compile _ DIRLIGHTMAP_COMBINED
            #pragma multi_compile _ LIGHTMAP_ON
            #pragma multi_compile _ DYNAMICLIGHTMAP_ON
            #pragma multi_compile_fragment _ LIGHTMAP_BICUBIC_SAMPLING
            #pragma multi_compile_fragment _ REFLECTION_PROBE_ROTATION
            #pragma multi_compile _ USE_LEGACY_LIGHTMAPS
            #pragma multi_compile _ LOD_FADE_CROSSFADE
            #pragma multi_compile_fragment _ DEBUG_DISPLAY
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/ProbeVolumeVariants.hlsl"

            //--------------------------------------
            // GPU Instancing
            #pragma multi_compile_instancing
            #pragma instancing_options renderinglayer
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DOTS.hlsl"

            #include "Packages/com.unity.render-pipelines.universal/Shaders/LitInput.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/Shaders/LitForwardPass.hlsl"
            TEXTURE2D_ARRAY(_NHGercekA); SAMPLER(sampler_NHGercekA); TEXTURE2D_ARRAY(_NHGercekN); float _NH_Wet;
            static const float3 ORT[16] = { float3(0.112, 0.110, 0.098), float3(0.241, 0.225, 0.213), float3(0.217, 0.178, 0.136), float3(0.317, 0.227, 0.155), float3(0.292, 0.249, 0.120), float3(0.171, 0.123, 0.028), float3(0.473, 0.264, 0.129), float3(0.228, 0.174, 0.110), float3(0.191, 0.165, 0.120), float3(0.407, 0.366, 0.351), float3(0.436, 0.392, 0.334), float3(0.270, 0.247, 0.185), float3(0.634, 0.499, 0.358), float3(0.155, 0.100, 0.083), float3(0.098, 0.093, 0.079), float3(0.403, 0.451, 0.428) };
            static const float3 BOYA[8] = { float3(.56,.48,.34), float3(.52,.30,.21), float3(.55,.42,.19), float3(.42,.43,.43), float3(.33,.42,.33), float3(.62,.60,.56), float3(.30,.40,.50), float3(.45,.34,.27) };
            struct A2 { Attributes a; float4 c : COLOR; };
            struct V2 { Varyings v; nointerpolation float g : TEXCOORD10; };
            V2 vert (A2 i) { V2 o; o.v = LitPassVertex(i.a); o.g = i.c.g; return o; }
            struct Kat { float3 a; float s; float2 n; float o; };
            Kat Al(float k, float2 uv) { Kat r; float4 a = SAMPLE_TEXTURE2D_ARRAY(_NHGercekA, sampler_NHGercekA, uv, k); float3 b = SAMPLE_TEXTURE2D_ARRAY(_NHGercekN, sampler_NHGercekA, uv, k).xyz; r.a = SRGBToLinear(a.rgb); r.s = a.a; r.n = b.xy * 2.0 - 1.0; r.o = b.z; return r; }
            Kat Kar(Kat x, Kat y, float t) { x.a = lerp(x.a, y.a, t); x.s = lerp(x.s, y.s, t); x.n = lerp(x.n, y.n, t); x.o = lerp(x.o, y.o, t); return x; }
            float h2(float2 p) { p = frac(p * float2(123.34, 456.21)); p += dot(p, p + 45.32); return frac(p.x * p.y); }
            float vn(float2 p) { float2 i = floor(p), f = frac(p); f = f * f * (3.0 - 2.0 * f); return lerp(lerp(h2(i), h2(i + float2(1, 0)), f.x), lerp(h2(i + float2(0, 1)), h2(i + float2(1, 1)), f.x), f.y); }
            float Lm(float3 c) { return dot(c, float3(.3, .59, .11)); }
            // Cam arkasındaki oda: ışın kutunun içinde ilerletilir, geometri yoktur. tip 0 ev, 1 raflı dükkân, 2 kafe, 3 giyim, 4 ofis.
            float3 Oda(float2 p, float3 d, float3 S, float3 r, int tip)
            {
                d.z = max(d.z, .02); float3 q = float3(p, 0), g = (step(0, d) * S - q) / (d + (step(0, d) * 2.0 - 1.0) * 1e-4); float t = min(g.x, min(g.y, g.z)); float3 h = q + d * t; float dx = h.z / S.z; float3 duv = lerp(float3(.62, .55, .46), lerp(float3(.45, .55, .58), float3(.60, .42, .38), r.y), r.x), c;
                if (t == g.z)
                {
                    c = duv * .75; float2 f = h.xy;
                    if (tip == 1 || tip == 3) { float2 k = f / float2(tip == 1 ? .26 : .17, .52), i = floor(k); k = frac(k); float hh = h2(i + r.xy * 31.0), boy = tip == 1 ? .45 + .42 * hh : .80; float3 u = lerp(float3(.75, .70, .62), .08 + .85 * float3(h2(i + 3.1), h2(i + 7.7), h2(i + 1.3)), .7); c = f.y < 2.4 && f.y > .25 ? (k.y < .09 ? float3(.30, .24, .19) : k.x > .08 && k.x < .92 && k.y < boy ? u : c * .32) : c; }
                    else if (tip == 0) { float2 e = f - float2(S.x * (.25 + .5 * r.z), 1.75); c = abs(e.x) < .42 && abs(e.y) < .3 ? (abs(e.x) < .37 && abs(e.y) < .25 ? float3(.25, .33, .36) + .3 * r.y : float3(.12, .09, .07)) : c; if (f.y < .85 && abs(f.x - S.x * .5) < 1.0) c = lerp(float3(.30, .20, .16), float3(.24, .28, .32), r.x) * (f.y > .45 && f.y < .5 ? .6 : 1); }
                    else if (tip == 2) { c = f.y < 1.1 ? float3(.25, .16, .10) : abs(f.y - 2.2) < .45 && frac(f.x / 1.3) < .86 ? float3(.06, .07, .06) + step(.6, h2(floor(f * float2(9, 14)))) * .32 : c; }
                    else c = frac(f.x / 1.2) < .04 ? c * .5 : f.y < .8 ? c * .55 : c;
                }
                else if (t == g.x) { c = duv * .82; if (tip == 1 || tip == 3) { float2 k = h.zy / float2(.3, .52), i = floor(k); k = frac(k); c = h.y < 2.4 && h.y > .25 ? (k.y < .09 ? float3(.26, .21, .17) : k.y < .45 + .4 * h2(i + r.yz * 17.0) ? .2 + .5 * float3(h2(i + 2.1), h2(i + 5.7), h2(i + 9.3)) : c * .3) : c; } }
                else if (h.y < 1) { float2 k = frac(h.xz / .6); c = (tip == 0 ? float3(.34, .23, .15) : float3(.40, .39, .37)) * (k.x < .03 || k.y < .03 ? .7 : 1); }
                else { float2 k = abs(frac(h.xz / float2(tip == 0 ? S.x : 1.8, tip == 0 ? S.z : 1.5)) - .5); c = tip == 0 ? .75 + 2.2 * smoothstep(.16, .06, length(k)) : k.x < .3 && k.y < .1 ? 3.2 : .55; }
                float isk = (.55 + .45 * saturate(h.y / S.y)) * lerp(1.0, .62, dx) * (.55 + .45 * saturate(min(min(h.x, S.x - h.x), min(h.y, S.y - h.y)) * 2.5 + step(S.z - .01, h.z))); c *= isk;
                // ön plan: masa, tezgâh, manken ya da koltuk; ayrı bir derinlikte durduğu için kamera yürüdükçe kayar
                float z = tip == 0 ? S.z * .55 : tip == 3 ? .7 : 1.5; float3 o = q + d * (z / d.z); if (z / d.z < t)
                {
                    if (tip == 1 && o.y < .95 && o.x > S.x * .12 && o.x < S.x * .55) c = float3(.42, .33, .25) * (o.y > .88 ? 1.4 : .7);
                    if (tip == 2) { float k = frac(o.x / 1.5) - .5; if (abs(o.y - .74) < .025 && abs(k) < .26 || o.y < .74 && abs(k) < .02) c = float3(.32, .20, .12); if (length(float2(k * 1.5, (o.y - 2.35))) < .13) c = float3(3.2, 2.3, 1.2); if (o.y > 2.45 && abs(k) < .006) c = .05; }
                    if (tip == 3) { float i = floor(o.x / 1.15), k = (frac(o.x / 1.15) - .5) * 1.15; float3 u = .15 + .6 * float3(h2(float2(i, r.x * 9)), h2(float2(i, r.y * 9 + 2)), h2(float2(i, r.z * 9 + 4))); float w = o.y > 1.42 ? .05 : o.y > 1.0 ? lerp(.15, .21, (o.y - 1.0) / .42) : o.y > .2 ? .16 : .02; if (abs(k) < w && o.y < 1.5) c = o.y > .75 ? u : u * .4; if (length(float2(k, o.y - 1.62)) < .1) c = .6; }
                    if (tip == 4 && o.y < .75 && frac(o.x / 1.6) < .8) c = float3(.30, .29, .28); if (tip == 4 && o.y > .75 && o.y < 1.12 && abs(frac(o.x / 1.6) - .4) < .16) c = float3(.03, .04, .05);
                }
                return c;
            }
            void frag (V2 i, out half4 outColor : SV_Target0
            #ifdef _WRITE_RENDERING_LAYERS
                , out uint outRenderingLayers : SV_Target1
            #endif
            )
            {
                Varyings input = i.v; UNITY_SETUP_INSTANCE_ID(input); UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
                SurfaceData s; InitializeStandardLitSurfaceData(input.uv, s);
                int mod = (int)(_DetailAlbedoMapScale + .5); float3 wp = input.positionWS, n = normalize(input.normalWS), nd = 0; float ao = 1, uzak = distance(wp, _WorldSpaceCameraPos);
                if (mod < 4)
                {
                    float3 an = abs(n); int ek = an.y > .6 ? 1 : an.x > an.z ? 0 : 2; float2 q = ek == 1 ? wp.xz : ek == 0 ? wp.zy : wp.xy; float mac = vn(q * .045), mic = vn(q * .31 + 7.0); float3 taban = s.albedo / max(_BaseColor.rgb, .05); Kat r;
                    if (mod == 0)
                    {
                        float lum = Lm(taban), cizgi = smoothstep(.17, .36, lum), orta = smoothstep(.035, .065, lum) * (1.0 - cizgi);
                        r = Al(0, q / 5.0); Kat b = Al(1, q.yx / 6.7 + .37); b.a *= .42; r = Kar(r, b, smoothstep(.38, .66, mac) * .75); r.a *= .62 + .3 * mic; r.a = lerp(r.a, Al(11, q / 4.0).a * .8, orta);
                        float asin = saturate(.35 + r.a.g * 7.0 + mic * .4); r.a = lerp(r.a, taban * .85, cizgi * asin); r.s = lerp(r.s * .75, .42, cizgi); r.a *= _BaseColor.rgb;
                    }
                    else if (mod == 1) { r = Al(2, q / 2.4); r.a = lerp(r.a, Lm(r.a).xxx, .45) * (.50 + .34 * mac) * (.9 + .2 * mic); r.s *= .8; r.a *= _BaseColor.rgb; }
                    else if (mod == 2) { r = Al(11, q / 4.5); Kat b = Al(9, q / 3.0); b.a *= .62; r = Kar(r, b, smoothstep(.45, .7, mac)); r.a = lerp(r.a, Lm(r.a).xxx, .4); }
                    else
                    {
                        float3 c = LinearToSRGB(taban); float yes = smoothstep(.038, .066, c.g - (c.r + c.b) * .5 + (mic - .5) * .02), top = smoothstep(.015, .06, c.r - c.b + (mac - .5) * .05), kum = smoothstep(.10, .14, c.r - c.b) * (1.0 - yes), koyu = smoothstep(.17, .13, c.g);
                        Kat cim = Al(4, q / 3.1); { Kat y = Al(4, q.yx / 11.0 + .5); cim.a = lerp(cim.a, y.a, .4); } cim.a *= float3(.27, .42, .22) * (.7 + .6 * mac); Kat orm = Al(5, q / 5.0); orm.a *= float3(.40, .62, .9); cim = Kar(cim, orm, koyu * .8);
                        Kat kir = Al(8, q / 4.0); Kat tp = Al(6, q / 3.6); tp.a *= float3(.48, .60, .72); kir = Kar(kir, tp, smoothstep(.40, .62, mac * .6 + mic * .4)); Kat km = Al(7, q / 4.0); km.a *= 1.35; r = Kar(Kar(kir, tp, top * .7), km, kum);
                        r = Kar(r, cim, saturate(yes + (1.0 - yes) * smoothstep(.60, .74, mac) * .7 * (1.0 - kum))); float sehir = smoothstep(.035, .012, abs(c.r - c.b)) * smoothstep(.022, .008, abs(c.g - c.r)) * smoothstep(.2, .26, c.g); Kat dos = Al(2, q / 2.4); dos.a = lerp(dos.a, Lm(dos.a).xxx, .5) * (.46 + .3 * mac); Kat bet = Al(11, q / 4.5); bet.a *= .62; dos = Kar(dos, bet, smoothstep(.52, .60, vn(q * .027 + 31.0))); dos.s *= 1.4; r = Kar(r, dos, sehir); r.a = lerp(r.a, taban * lerp(1.5, .62, sehir), saturate((uzak - 220.0) / 500.0)); r.s *= .55;
                    }
                    float guc = 1.0 - saturate(uzak / 140.0) * .7, su = 0, dik = smoothstep(.75, .95, n.y);
                    if (_NH_Wet > .01) { su = smoothstep(.50, .66, vn(q * .21 + 3.0) * .62 + vn(q * .83) * .38) * _NH_Wet * dik; r.a *= lerp(1.0, .62, su); r.s = lerp(r.s, lerp(mod == 3 ? .45 : .74, .97, su), _NH_Wet * lerp(.5, 1.0, dik)); guc *= 1.0 - su * .94; }
                    nd = (ek == 1 ? float3(r.n.x, 0, r.n.y) : ek == 0 ? float3(0, r.n.y, r.n.x) : float3(r.n.x, r.n.y, 0)) * guc; s.albedo = r.a; s.smoothness = saturate(r.s); ao = lerp(1.0, r.o, .8); s.normalTS = float3(0, 0, 1);
                }
                else if (mod == 8)
                {
                    float2 hu = input.uv * float2(8, 1), f = frac(hu); float ci = floor(hu.x), v = floor(i.g * 255.0 + .5); float3 r = float3(h2(float2(ci, v) + 1.7), h2(float2(v, ci) + 4.3), h2(float2(ci + v, v) + 8.9)); float ca = step(.03, f.x) * step(f.x, .675) * step(.075, f.y) * step(f.y, .727), ka = step(.725, f.x) * step(f.x, .945) * step(.02, f.y) * step(f.y, .70) * step(.006, abs(f.x - .835));
                    float dikme = min(abs(f.x - .245), abs(f.x - .46)); ca *= step(.0045, dikme); float cam = max(ca, ka); s.metallic = 0;
                    if (cam > .5)
                    {
                        float3 T = normalize(cross(n, float3(0, 1, 0))), b = normalize(wp - _WorldSpaceCameraPos); float3 y = float3(dot(b, T), b.y, -dot(b, n)); int tip = 1 + (int)(r.x * 2.999); float3 isk = lerp(float3(1.0, .80, .58), float3(.80, .92, 1.0), step(.55, r.y));
                        float3 c = Oda(f * float2(6, 4.2), y, float3(6, 3.35, 5.5), r, tip); float acik = r.z < .1 ? .06 : 1; s.emission = c * isk * _EmissionColor.rgb * .30 * acik; s.albedo = float3(.02, .022, .025); s.smoothness = .95; ao = 1;
                    }
                    else { s.smoothness = .45; if (f.y < .74) { s.emission = 0; s.albedo = lerp(float3(.05, .05, .055), float3(.20, .17, .14), step(.5, r.x)); s.metallic = .5; } }
                }
                else
                {
                    float2 m = input.uv * float2(24.0, 25.6); float v = floor(i.g * 255.0 + .5), h = frac(v * .6180), lum = Lm(s.albedo); bool eski = mod == 9; if (eski) mod = 4; float esik = eski ? .06 : mod == 4 ? .075 : mod == 5 ? .035 : .05;
                    float duvar = mod == 6 ? 0.0 : smoothstep(esik * .75, esik * 1.25, lum), kaba = mod == 4 ? .24 : mod == 5 ? .085 : .115;
                    [branch] if (duvar > .001 && eski)
                    {
                        float akma = vn(float2(m.x * 1.7, m.y * .12)) * .5 + vn(m * .16) * .5; float3 boya = BOYA[(uint)(frac(v * .3819) * 7.99)]; float tugla = smoothstep(.3, .7, s.alpha);
                        s.albedo = lerp(s.albedo, s.albedo * lerp(float3(1, 1, 1), boya * 2.1, tugla) * lerp(.68, 1.06, smoothstep(.25, .75, akma)), duvar); s.smoothness = lerp(s.smoothness, .16, duvar); s.metallic *= 1.0 - duvar;
                    }
                    else [branch] if (duvar > .001)
                    {
                        float k = mod == 5 ? (h < .5 ? 14.0 : 11.0) : mod == 7 ? 15.0 : h < .34 ? 9.0 : h < .68 ? 10.0 : h < .84 ? 12.0 : 13.0; Kat r = Al(k, m / (k == 13.0 ? 1.9 : 3.3)); uint bi = (uint)(frac(v * .3819) * 7.99);
                        float3 boya = mod == 5 ? lerp(float3(.16, .17, .19), float3(.42, .40, .37), frac(v * .27)) : mod == 7 ? lerp(float3(.22, .25, .27), BOYA[bi] * .6, .5) : BOYA[bi], det = r.a / ORT[(uint)k]; if (k == 12.0) det = lerp(1.0, det, .55);
                        float3 c = k == 13.0 ? r.a * lerp(float3(1, 1, 1), boya * 2.2, .35) : boya * det; float kir = saturate(lum / kaba); float akma = vn(float2(m.x * 1.7, m.y * .12)) * .5 + vn(m * .16) * .5; c *= lerp(.62, 1.05, kir) * lerp(.70, 1.08, smoothstep(.25, .75, akma));
                        s.albedo = lerp(s.albedo, c * .74, duvar); s.smoothness = lerp(s.smoothness, r.s * .6, duvar); s.metallic *= 1.0 - duvar; s.normalTS = normalize(s.normalTS + float3(r.n * duvar * (1.0 - saturate(uzak / 90.0) * .8), 0)); ao = lerp(1.0, r.o, duvar * .8);
                    }
                    float cam = 1.0 - duvar; if (cam > .01) { float2 pc = floor(input.uv * 16.0); s.smoothness = lerp(s.smoothness, .94, cam); s.metallic = lerp(s.metallic, mod == 6 ? .62 : .38, cam); s.albedo = lerp(s.albedo, s.albedo * 1.5 + float3(.035, .05, .065), cam); s.normalTS.xy += (float2(h2(pc + v), h2(pc.yx + v + 5.0)) - .5) * .035 * cam;
                        [branch] if (mod < 7 && uzak < 130.0)
                        {
                            float2 hu = input.uv * 8.0, id = floor(hu), f = hu - id; float3 r = float3(h2(id + v * .37), h2(id.yx + v * .71 + 3.1), h2(id + v * .13 + 9.4)); float yak = saturate((130.0 - uzak) / 40.0) * cam; float3 T = normalize(cross(n, float3(0, 1, 0))), b = normalize(wp - _WorldSpaceCameraPos), y = float3(dot(b, T), b.y, -dot(b, n));
                            float3 isk = SAMPLE_TEXTURE2D_LOD(_EmissionMap, sampler_EmissionMap, (id + .5) / 8.0, 5.0).rgb; float yan = smoothstep(.01, .03, Lm(isk)); isk = isk / max(max(isk.r, max(isk.g, isk.b)), .02) * .55 * yan; float3 oda = Oda(float2(f.x * 3.0, f.y * 3.2), y, float3(3, 3.0, 4.2), r, mod == 4 ? 0 : 4);
                            float w = mod == 4 ? saturate((f.x - .17) / .66) : f.x, kat = .82 + .18 * sin(w * 95.0 + r.y * 9.0), pd = 0; float3 kum = lerp(float3(.62, .60, .55), lerp(float3(.45, .30, .22), float3(.34, .40, .46), r.y), step(.6, r.z));
                            if (mod == 4) pd = r.x < .13 ? 1 : r.x < .66 ? step(.20 + .16 * r.z, abs(w - .5)) : r.x < .78 ? step(.38 + .3 * r.y, f.y) : 0; else if (mod == 5) pd = r.x < .5 ? step(.35 + .5 * r.y, f.y) : 0; if (mod != 4 || r.x >= .66) kat = .8 + .2 * step(.25, frac(f.y * 42.0));
                            float3 em = lerp(oda, kum * (.75 + .5 * f.y), pd) * (pd > .5 ? kat : 1) * isk * _EmissionColor.rgb * .8; s.emission = lerp(s.emission, em, yak); s.albedo = lerp(s.albedo, lerp(s.albedo * .45 + oda * .035, kum * kat * .42, pd * .85), yak); s.metallic = lerp(s.metallic, mod == 6 ? .5 : .06, yak);
                        }
                    }
                }
                s.occlusion = ao; InputData d; InitializeInputData(input, s.normalTS, d); d.normalWS = normalize(d.normalWS + nd);
                InitializeBakedGIData(input, d);
                half4 c = UniversalFragmentPBR(d, s, IsSpecularSetup(), UseSpecularHighlights(), UseAlphaPremultiply(), UseClearCoat() || UseClearCoatMap(), ReceiveShadows(), IsSurfaceTypeTransparent(), UseEnvironmentReflections());
                c.rgb = ClampExposed(d.preExposureMultiplier * BlendDistanceFog(c.rgb, input.positionCS)); c.a = 1; outColor = c;
            #ifdef _WRITE_RENDERING_LAYERS
                outRenderingLayers = EncodeMeshRenderingLayer();
            #endif
            }
            ENDHLSL
        }
        UsePass "Universal Render Pipeline/Lit/ShadowCaster"
        UsePass "Universal Render Pipeline/Lit/DepthOnly"
        UsePass "Universal Render Pipeline/Lit/DepthNormals"
    }
    FallBack "Universal Render Pipeline/Lit"
}
