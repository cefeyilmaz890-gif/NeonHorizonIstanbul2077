Shader "NeonHorizon/Glow"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        [HDR] _Tint ("Tint", Color) = (1,1,1,1)
        _DayAmount ("Gunduz gorunurlugu", Float) = 0.0
        _Scan ("Hologram tarama", Float) = 0.0
    }
    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent" "RenderPipeline"="UniversalPipeline" "IgnoreProjector"="True" }
        Pass
        {
            Blend One One ZWrite Off Cull Back
            Offset -1, -1
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);
            CBUFFER_START(UnityPerMaterial)
                float4 _MainTex_ST; float4 _Tint; float _DayAmount; float _Scan;
            CBUFFER_END
            float _NH_Night, _NH_T, _NH_FogD;
            struct A { float4 p : POSITION; float2 uv : TEXCOORD0; float4 c : COLOR; UNITY_VERTEX_INPUT_INSTANCE_ID };
            struct V { float4 p : SV_POSITION; float2 uv : TEXCOORD0; float4 c : COLOR; float3 w : TEXCOORD1; UNITY_VERTEX_OUTPUT_STEREO };
            V vert (A i)
            {
                V o; UNITY_SETUP_INSTANCE_ID(i); UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.w = TransformObjectToWorld(i.p.xyz); o.p = TransformWorldToHClip(o.w); o.uv = i.uv; o.c = i.c * _Tint; return o;
            }
            half4 frag (V i) : SV_Target
            {
                float3 c = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, i.uv).rgb * i.c.rgb;
                float scan = 0.62 + 0.38 * sin(i.w.y * 5.0 - _NH_T * 6.0) + 0.25 * step(0.97, frac(i.w.y * 0.05 - _NH_T * 0.35)); c *= lerp(1.0, scan, _Scan);
                float d = distance(_WorldSpaceCameraPos, i.w);
                c *= lerp(_DayAmount, 1.0, _NH_Night) * exp(-d * _NH_FogD) * saturate(d * 0.6);
                return half4(c, 1.0);
            }
            ENDHLSL
        }
    }
}
