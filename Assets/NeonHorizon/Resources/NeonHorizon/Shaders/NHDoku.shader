Shader "NeonHorizon/Doku"
{
    // Paletli yüzeylere (Solid, Paint...) renge göre doku verir: 14 katman, üç eksenden izdüşüm, köşe rengi r = gölge, g = katman (255: tablodan).
    // Özellikler ve anahtar sözcükler URP Lit ile aynıdır; betik/isle.py içindeki tablo ile eş tutulmalı.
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
            TEXTURE2D_ARRAY(_NHDokuA); SAMPLER(sampler_NHDokuA); TEXTURE2D_ARRAY(_NHDokuN);
            static const float KAT[64] = { 0, 0, 1, 11, 11, 1, 9, 2, 2, 13, 7, 7, 7, 12, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 10, 10, 10, 12, 4, 4, 5, 14, 6, 11, 8, 3, 14, 14, 0, 0, 0, 2, 5, 3, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 };
            static const float OLCEK[16] = { 0.6250, 0.4167, 0.6667, 0.8333, 3.5714, 2.0000, 0.6250, 0.7692, 0.4167, 0.5263, 2.0000, 0.3846, 3.3333, 0.6250, 1.0000, 1.0000 };
            struct A2 { Attributes a; float4 c : COLOR; };
            struct V2 { Varyings v; float3 po : TEXCOORD10; float3 no : TEXCOORD11; nointerpolation float k : TEXCOORD12; float g : TEXCOORD13; };
            V2 vert (A2 i) { V2 o; o.v = LitPassVertex(i.a); o.po = i.a.positionOS.xyz; o.no = i.a.normalOS; o.k = i.c.g * 255.0; o.g = i.c.r; return o; }
            void frag (V2 i, out half4 outColor : SV_Target0
            #ifdef _WRITE_RENDERING_LAYERS
                , out uint outRenderingLayers : SV_Target1
            #endif
            )
            {
                Varyings input = i.v; UNITY_SETUP_INSTANCE_ID(input); UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
                SurfaceData s; InitializeStandardLitSurfaceData(input.uv, s);
                // _DetailAlbedoMapScale: 0 renk tablosu, 1 araba boyası, 2 krom
                float mod = _DetailAlbedoMapScale; uint id = (uint)(floor(saturate(input.uv.x) * 16.0) + floor(saturate(input.uv.y) * 16.0) * 16.0);
                float k = i.k < 200.0 ? i.k : mod > 1.5 ? 3.0 : mod > .5 ? (id == 35u ? 14.0 : 0.0) : (id < 64u ? KAT[id] : 0.0); k = floor(k + .5);
                float3 n = normalize(i.no), nd = 0; float ao = i.g;
                if (k < 13.5)
                {
                    float3 q = i.po * OLCEK[(uint)k], w = pow(abs(n), 6.0); w /= w.x + w.y + w.z; float3 dx = ddx(q), dy = ddy(q); float4 a = 0; float3 e;
                    [branch] if (w.x > .02) { a += w.x * SAMPLE_TEXTURE2D_ARRAY_GRAD(_NHDokuA, sampler_NHDokuA, q.zy, k, dx.zy, dy.zy); e = SAMPLE_TEXTURE2D_ARRAY_GRAD(_NHDokuN, sampler_NHDokuA, q.zy, k, dx.zy, dy.zy).xyz * 2 - 1; nd += w.x * float3(0, e.y, e.x); }
                    [branch] if (w.y > .02) { a += w.y * SAMPLE_TEXTURE2D_ARRAY_GRAD(_NHDokuA, sampler_NHDokuA, q.xz, k, dx.xz, dy.xz); e = SAMPLE_TEXTURE2D_ARRAY_GRAD(_NHDokuN, sampler_NHDokuA, q.xz, k, dx.xz, dy.xz).xyz * 2 - 1; nd += w.y * float3(e.x, 0, e.y); }
                    [branch] if (w.z > .02) { a += w.z * SAMPLE_TEXTURE2D_ARRAY_GRAD(_NHDokuA, sampler_NHDokuA, q.xy, k, dx.xy, dy.xy); e = SAMPLE_TEXTURE2D_ARRAY_GRAD(_NHDokuN, sampler_NHDokuA, q.xy, k, dx.xy, dy.xy).xyz * 2 - 1; nd += w.z * float3(e.x, e.y, 0); }
                    a /= max(.2, w.x * (w.x > .02) + w.y * (w.y > .02) + w.z * (w.z > .02)); float guc = mod > .5 ? .35 : 1.0;
                    s.albedo *= lerp(1.0, a.rgb * 2.0, guc); s.smoothness = saturate(s.smoothness + (a.a - .5) * (mod > .5 ? .25 : .9)); nd *= mod > .5 ? .12 : 1.0;
                }
                s.albedo *= lerp(.55, 1.0, ao); s.occlusion = ao;
                InputData d; InitializeInputData(input, half3(0, 0, 1), d); d.normalWS = normalize(d.normalWS + TransformObjectToWorldDir(nd, false));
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
