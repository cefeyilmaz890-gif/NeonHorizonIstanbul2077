Shader "NeonHorizon/Yazi"
{
    // Mekân tabelaları: uv.x < 0 pano yüzeyi, değilse yazı tipi atlasından harf.
    Properties { _MainTex ("Yazi", 2D) = "white" {} }
    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent-50" "RenderPipeline"="UniversalPipeline" "IgnoreProjector"="True" }
        Pass
        {
            Blend SrcAlpha OneMinusSrcAlpha ZWrite On Cull Back
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"
            TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);
            CBUFFER_START(UnityPerMaterial)
                float4 _MainTex_ST;
            CBUFFER_END
            float _NH_Night;
            struct A { float4 p : POSITION; float2 uv : TEXCOORD0; float4 c : COLOR; };
            struct V { float4 p : SV_POSITION; float2 uv : TEXCOORD0; float4 c : COLOR; };
            V vert (A i) { V o; o.p = TransformObjectToHClip(i.p.xyz); o.uv = i.uv; o.c = i.c; return o; }
            half4 frag (V i) : SV_Target
            {
                float yazi = step(0, i.uv.x), a = 1; if (yazi > .5) { a = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, i.uv).a; clip(a - .03); }
                float3 c = SRGBToLinear(i.c.rgb) * lerp(.62, yazi > .5 ? 2.4 : .42, _NH_Night); return half4(c, a);
            }
            ENDHLSL
        }
    }
}
