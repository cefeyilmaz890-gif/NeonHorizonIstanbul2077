Shader "NeonHorizon/Yaprak"
{
    // Yaprak kartları: köşe rengi rgb=ton ve iç gölge, a=rüzgâr payı. Işık yaprağın arkasından da geçer.
    Properties
    {
        [MainTexture] _BaseMap("Yaprak", 2D) = "white" {}
        [MainColor] _BaseColor("Color", Color) = (1,1,1,1)
        _Cutoff("Alpha Cutoff", Range(0.0, 1.0)) = 0.4
        _Smoothness("Smoothness", Range(0.0, 1.0)) = 0.25
        _Metallic("Metallic", Range(0.0, 1.0)) = 0.0
        _BumpScale("Scale", Float) = 1.0
        _BumpMap("Normal Map", 2D) = "bump" {}
        [HDR] _EmissionColor("Color", Color) = (0,0,0)
        _EmissionMap("Emission", 2D) = "white" {}
        _MetallicGlossMap("Metallic", 2D) = "white" {}
        _SpecColor("Specular", Color) = (0.2, 0.2, 0.2)
        _SpecGlossMap("Specular", 2D) = "white" {}
        _OcclusionStrength("Occlusion", Range(0.0, 1.0)) = 1.0
        _OcclusionMap("Occlusion", 2D) = "white" {}
        _Cull("__cull", Float) = 0.0
        [ToggleUI] _AlphaClip("__clip", Float) = 1.0
        [HideInInspector] _AlphaToMask("__alphaToMask", Float) = 0.0
        [ToggleUI] _ReceiveShadows("Receive Shadows", Float) = 1.0
        [HideInInspector] _MainTex("BaseMap", 2D) = "white" {}
    }
    SubShader
    {
        Tags { "RenderType" = "TransparentCutout" "Queue" = "AlphaTest" "RenderPipeline" = "UniversalPipeline" "UniversalMaterialType" = "Lit" "IgnoreProjector" = "True" }
        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }
            Blend One Zero
            ZWrite On
            Cull Off
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHTS
            #pragma multi_compile _ _LIGHT_FALLOFF_QUADRATIC
            #pragma multi_compile _ EVALUATE_SH_MIXED EVALUATE_SH_VERTEX
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #pragma multi_compile_fragment _ _SCREEN_SPACE_OCCLUSION
            #pragma multi_compile_fragment _ _VOLUMETRIC_FOG
            #pragma multi_compile_fragment _FOG_ANALYTIC _FOG_VOLUMETRIC
            #pragma multi_compile _ _LIGHT_LAYERS
            #pragma multi_compile_fragment _ _CLUSTER_LIGHT_LOOP
            #pragma multi_compile _ _EXPOSURE
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/RenderingLayers.hlsl"
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/ProbeVolumeVariants.hlsl"
            #pragma multi_compile_instancing
            #pragma instancing_options renderinglayer
            #define _ALPHATEST_ON 1
            #include "Packages/com.unity.render-pipelines.universal/Shaders/LitInput.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/Shaders/LitForwardPass.hlsl"
            float _NH_Wet, _NH_T;
            struct A2 { Attributes a; float4 c : COLOR; };
            struct V2 { Varyings v; float4 c : TEXCOORD10; };
            V2 vert (A2 i)
            {
                V2 o; float3 w = TransformObjectToWorld(i.a.positionOS.xyz); float t = _Time.y, f = dot(w.xz, float2(.21, .17));
                float3 s = float3(sin(t * 1.3 + f), sin(t * 2.1 + f * 1.7) * .35, cos(t * 1.1 + f * 1.3)) * .055 + float3(sin(t * 5.3 + w.x * 2.1), cos(t * 4.7 + w.z * 2.3), sin(t * 6.1 + w.y * 1.9)) * .014;
                i.a.positionOS.xyz = TransformWorldToObject(w + s * i.c.a); o.v = LitPassVertex(i.a); o.c = i.c; return o;
            }
            void frag (V2 i, FRONT_FACE_TYPE yuz : FRONT_FACE_SEMANTIC, out half4 outColor : SV_Target0
            #ifdef _WRITE_RENDERING_LAYERS
                , out uint outRenderingLayers : SV_Target1
            #endif
            )
            {
                Varyings input = i.v; UNITY_SETUP_INSTANCE_ID(input); UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
                float4 t = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, input.uv); float3 gn = normalize(cross(ddx(input.positionWS), ddy(input.positionWS))); float yan = abs(dot(gn, normalize(GetWorldSpaceViewDir(input.positionWS)))); clip(t.a - _Cutoff); float gr = frac(52.9829 * frac(dot(input.positionCS.xy, float2(.06711, .00584)))); clip(yan - .16 - .12 * gr); clip(saturate((distance(input.positionWS, _WorldSpaceCameraPos) - 1.5) / 3.5) - gr * .97 - .02);   // yandan görünen kart çizgiye dönmesin
                SurfaceData s = (SurfaceData)0; s.alpha = 1; s.normalTS = float3(0, 0, 1); float ic = saturate(max(i.c.r, max(i.c.g, i.c.b))); s.occlusion = lerp(.45, 1, ic);
                s.albedo = (i.c.r > i.c.g * 1.6 ? dot(t.rgb, 1).xxx * 1.25 : t.rgb) * i.c.rgb * _BaseColor.rgb * lerp(1.0, .78, _NH_Wet); s.smoothness = lerp(_Smoothness, .6, _NH_Wet * .7);
                InputData d; InitializeInputData(input, s.normalTS, d); InitializeBakedGIData(input, d);
                half4 c = UniversalFragmentPBR(d, s);
                Light L = GetMainLight(d.shadowCoord, d.positionWS, d.shadowMask); float nl = dot(d.normalWS, L.direction), vl = saturate(dot(d.viewDirectionWS, -L.direction));
                float ark = saturate(.45 - nl * .55) * (.35 + .65 * L.shadowAttenuation); c.rgb += s.albedo * float3(1.15, 1.25, .45) * L.color * ark * (.22 + 1.1 * pow(vl, 4.0)) * s.occlusion;   // yaprağın içinden geçen ışık
                if (s.albedo.r > s.albedo.g * 1.6) c.rgb += s.albedo * .1;   // çiçekli ağaç geceleri de seçilsin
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
