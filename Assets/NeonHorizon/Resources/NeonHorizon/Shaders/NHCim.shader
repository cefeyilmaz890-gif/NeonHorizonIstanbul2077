Shader "NeonHorizon/Cim"
{
    // Ot yaprakları: köşe rengi rgb=renk, a=uca yakınlık; uv.x=yaprak boyu. Uzakta yere gömülerek kaybolur.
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
        Tags { "RenderType" = "Opaque" "Queue" = "Geometry+40" "RenderPipeline" = "UniversalPipeline" "UniversalMaterialType" = "Lit" "IgnoreProjector" = "True" }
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
                V2 o; float3 w = TransformObjectToWorld(i.a.positionOS.xyz); float t = _Time.y, k = i.c.a, d = distance(w, _WorldSpaceCameraPos), dalga = sin(dot(w.xz, float2(.55, .38)) - t * 1.9) * .5 + sin(dot(w.xz, float2(-.21, .9)) - t * 3.1) * .25;
                w.xz += float2(.8, .55) * dalga * k * k * i.a.texcoord.x * .38; w.y -= k * i.a.texcoord.x * saturate((d - 26.0) / 9.0) + saturate((d - 33.0) / 3.0) * .06; i.a.positionOS.xyz = TransformWorldToObject(w); o.v = LitPassVertex(i.a); o.c = i.c; return o;
            }
            void frag (V2 i, FRONT_FACE_TYPE yuz : FRONT_FACE_SEMANTIC, out half4 outColor : SV_Target0
            #ifdef _WRITE_RENDERING_LAYERS
                , out uint outRenderingLayers : SV_Target1
            #endif
            )
            {
                Varyings input = i.v; UNITY_SETUP_INSTANCE_ID(input); UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
                SurfaceData s = (SurfaceData)0; s.alpha = 1; s.normalTS = float3(0, 0, 1); s.occlusion = lerp(.35, 1, i.c.a);
                s.albedo = SRGBToLinear(i.c.rgb) * lerp(.55, 1.25, i.c.a) * lerp(1.0, .78, _NH_Wet); s.smoothness = lerp(_Smoothness, .6, _NH_Wet * .7);
                InputData d; InitializeInputData(input, s.normalTS, d); InitializeBakedGIData(input, d);
                half4 c = UniversalFragmentPBR(d, s);
                Light L = GetMainLight(d.shadowCoord, d.positionWS, d.shadowMask); float nl = dot(d.normalWS, L.direction), vl = saturate(dot(d.viewDirectionWS, -L.direction));
                float ark = saturate(.45 - nl * .55) * (.35 + .65 * L.shadowAttenuation); c.rgb += s.albedo * float3(1.15, 1.25, .45) * L.color * ark * (.22 + 1.1 * pow(vl, 4.0)) * s.occlusion;   // yaprağın içinden geçen ışık
                c.rgb = ClampExposed(d.preExposureMultiplier * BlendDistanceFog(c.rgb, input.positionCS)); c.a = 1; outColor = c;
            #ifdef _WRITE_RENDERING_LAYERS
                outRenderingLayers = EncodeMeshRenderingLayer();
            #endif
            }
            ENDHLSL
        }
    }
    FallBack "Universal Render Pipeline/Lit"
}
