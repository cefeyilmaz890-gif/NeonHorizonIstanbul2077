Shader "NeonHorizon/Insan"
{
    // İnsan: _DetailAlbedoMapScale 0 ten, 1 giysi, 2 saç/kaş/kirpik, 3 göz, 4 eşarp/önlük, 5 sakal. _DetailAlbedoMap kumaş dokuma normali, _OcclusionStrength dokuma sıklığı.
    // Köşe rengi: giyside rgb=boya a=özgün renk payı, saçta rgb=renk, tende 1-a=sakal gölgesi, sakalda a=yoğunluk.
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

        _OcclusionStrength("Dokuma", Float) = 40.0
        _OcclusionMap("Occlusion", 2D) = "white" {}

        [HDR] _EmissionColor("Color", Color) = (0,0,0)
        _EmissionMap("Emission", 2D) = "white" {}

        _DetailMask("Detail Mask", 2D) = "white" {}
        _DetailAlbedoMapScale("Tur", Float) = 1.0
        _DetailAlbedoMap("Dokuma", 2D) = "bump" {}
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
            float _NH_Wet;
            struct A2 { Attributes a; float4 c : COLOR; };
            struct V2 { Varyings v; float4 c : TEXCOORD10; };
            V2 vert (A2 i) { V2 o; o.v = LitPassVertex(i.a); o.c = i.c; return o; }
            void frag (V2 i, FRONT_FACE_TYPE yuz : FRONT_FACE_SEMANTIC, out half4 outColor : SV_Target0
            #ifdef _WRITE_RENDERING_LAYERS
                , out uint outRenderingLayers : SV_Target1
            #endif
            )
            {
                Varyings input = i.v; UNITY_SETUP_INSTANCE_ID(input); UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
                int tur = (int)(_DetailAlbedoMapScale + .5); float2 uv = input.uv; float4 t = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, tur == 5 ? uv * 3.0 : uv);
                if (tur == 2) clip(t.a - _Cutoff); if (tur == 5) clip(i.c.a * .96 - t.a - .03);
                input.normalWS *= IS_FRONT_VFACE(yuz, 1.0, -1.0);
                SurfaceData s = (SurfaceData)0; s.alpha = 1; s.occlusion = 1; s.normalTS = float3(0, 0, 1); s.specular = 0; s.metallic = 0; s.smoothness = _Smoothness; float uzak = distance(input.positionWS, _WorldSpaceCameraPos);
                #if defined(_NORMALMAP)
                s.normalTS = UnpackNormalScale(SAMPLE_TEXTURE2D(_BumpMap, sampler_BumpMap, uv), _BumpScale);
                #endif
                if (tur == 0) { float g = saturate((1.0 - i.c.a) * 2.0); s.albedo = t.rgb * i.c.rgb * lerp(1.0, float3(.42, .45, .50), g * .75); s.smoothness = _Smoothness * lerp(1.0, .7, g) + saturate(t.r - t.g * 1.9) * .15; }
                else if (tur == 1 || tur == 4)
                {
                    s.albedo = tur == 4 ? i.c.rgb * t.rgb : lerp(i.c.rgb * t.a * 2.0, t.rgb, i.c.a); float yk = saturate(1.0 - uzak / 9.0); [branch] if (yk > .01) { float3 k = SAMPLE_TEXTURE2D(_DetailAlbedoMap, sampler_BaseMap, uv * _OcclusionStrength).xyz * 2.0 - 1.0; s.normalTS = normalize(s.normalTS + float3(k.xy * .55 * yk, 0)); s.albedo *= 1.0 - (1.0 - k.z) * 1.2 * yk; }
                    s.albedo *= lerp(1.0, .7, _NH_Wet); s.smoothness = lerp(s.smoothness, .55, _NH_Wet * .8);
                }
                else if (tur == 2) { s.albedo = i.c.rgb * t.r * 2.0; s.smoothness = lerp(s.smoothness, .7, _NH_Wet); }
                else if (tur == 3) s.albedo = t.rgb;
                else { float tel = frac(t.a * 37.0); s.albedo = i.c.rgb * lerp(1.2, 3.4, tel) + .006; s.normalTS = normalize(float3((tel - .5) * 1.1, (t.r - .6), 1)); }
                s.albedo *= _BaseColor.rgb; s.albedo = min(s.albedo, .88);
                // Implantlar: _Metallic 1 ise doku alfasi 1 ten, .5 metal, 0 isik
                float isik = 0; if (_Metallic > .5 && (tur == 0 || tur == 3)) { float mt = saturate((1.0 - t.a) * 2.5); isik = saturate(1.0 - t.a * 4.0); s.albedo = lerp(s.albedo, t.rgb, mt); s.metallic = .5 * mt * (1.0 - isik); s.smoothness = lerp(s.smoothness, .72, mt); }
                InputData d; InitializeInputData(input, s.normalTS, d); InitializeBakedGIData(input, d);
                half4 c = UniversalFragmentPBR(d, s, IsSpecularSetup(), UseSpecularHighlights(), UseAlphaPremultiply(), false, ReceiveShadows(), IsSurfaceTypeTransparent(), UseEnvironmentReflections()); c.rgb += t.rgb * isik * 7.0;
                Light L = GetMainLight(d.shadowCoord, d.positionWS, d.shadowMask); float nl = dot(d.normalWS, L.direction), vl = saturate(dot(d.viewDirectionWS, -L.direction));
                if (tur == 0) { float sar = saturate((nl + .4) / 1.4) - saturate(nl); c.rgb += s.albedo * L.color * float3(.62, .20, .11) * sar * (.35 + .65 * L.shadowAttenuation) * .8; }   // deri altı saçılma
                else if (tur == 2 || tur == 5) c.rgb += s.albedo * L.color * L.shadowAttenuation * pow(vl, 6.0) * .8;   // saç arasından geçen ışık
                else if (tur == 1 || tur == 4) c.rgb += s.albedo * d.bakedGI * pow(1.0 - saturate(dot(d.normalWS, d.viewDirectionWS)), 4.0) * .35;   // kumaş tüyü
                c.rgb = ClampExposed(d.preExposureMultiplier * BlendDistanceFog(c.rgb, input.positionCS)); c.rgb = min(max(c.rgb, 0.0), 24.0); c.a = 1; outColor = c;   // geçersiz piksel parlama efektinde patlamasın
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
