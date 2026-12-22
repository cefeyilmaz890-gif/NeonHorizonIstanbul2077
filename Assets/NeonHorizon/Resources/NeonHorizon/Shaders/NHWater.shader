Shader "NeonHorizon/Water"
{
    Properties { _BumpMap ("Normal", 2D) = "bump" {} }
    SubShader
    {
        Tags { "RenderType"="Opaque" "Queue"="Geometry+10" "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            Name "Forward"
            Tags { "LightMode"="UniversalForward" }
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #pragma multi_compile_fog
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            TEXTURE2D(_BumpMap); SAMPLER(sampler_BumpMap);
            float4 _NH_SkyTop, _NH_SkyMid, _NH_SkyHor, _NH_SunDir, _NH_SunCol, _NH_MoonDir;
            float _NH_Night, _NH_Rain, _NH_T;
            struct A { float4 p : POSITION; UNITY_VERTEX_INPUT_INSTANCE_ID };
            struct V { float4 p : SV_POSITION; float3 w : TEXCOORD0; float fog : TEXCOORD1; UNITY_VERTEX_OUTPUT_STEREO };
            V vert (A i)
            {
                V o; UNITY_SETUP_INSTANCE_ID(i); UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.w = TransformObjectToWorld(i.p.xyz); o.p = TransformWorldToHClip(o.w); o.fog = ComputeFogFactor(o.p.z); return o;
            }
            float3 N(float2 uv) { return SAMPLE_TEXTURE2D(_BumpMap, sampler_BumpMap, uv).xyz * 2.0 - 1.0; }
            float h1(float x) { return frac(sin(x * 91.17) * 4373.13); }
            half4 frag (V i) : SV_Target
            {
                float t = _NH_T; float2 u = i.w.xz; float3 toCam = _WorldSpaceCameraPos - i.w; float dist = length(toCam); float3 v = toCam / dist;
                // Doku import ayarindan bagimsiz olsun diye normal dogrudan RGB'den okunur
                float3 n = N(u / 23.0 + t * float2(0.021, 0.013)) + N(u / 9.0 - t * float2(0.03, 0.017)) * 0.8 + N(u / 71.0 + t * float2(-0.006, 0.009)) * 1.2;
                float k = (0.16 + 0.10 * _NH_Rain) / (1.0 + dist * 0.0012);
                float3 nw = normalize(float3(n.x * k, 1.0, n.y * k));
                float3 r = reflect(-v, nw); r.y = abs(r.y);
                float f = 0.03 + 0.97 * pow(1.0 - saturate(dot(v, nw)), 5.0);
                float3 sky = lerp(_NH_SkyHor.rgb, _NH_SkyMid.rgb, smoothstep(0.0, 0.28, r.y)); sky = lerp(sky, _NH_SkyTop.rgb, smoothstep(0.15, 0.85, r.y));
                float3 deep = lerp(float3(0.010, 0.085, 0.11), float3(0.002, 0.011, 0.020), _NH_Night);
                float3 c = lerp(deep * (0.4 + 0.6 * saturate(_NH_SunDir.y + 0.25) * 1.6 + 0.4 * _NH_Night), sky, f);
                c += _NH_SunCol.rgb * pow(saturate(dot(r, _NH_SunDir.xyz)), 420.0) * 7.0;
                c += _NH_Night * float3(0.5, 0.5, 0.65) * pow(saturate(dot(r, _NH_MoonDir.xyz)), 500.0) * 3.0;
                // sehir neonunun suya dusen dikey yansimasi (yaklasik)
                float ang = atan2(r.x, r.z) * 38.0; float id = floor(ang), ff = frac(ang) - 0.5; float3 nc = h1(id) < 0.4 ? float3(1.0, 0.12, 0.6) : h1(id) < 0.75 ? float3(0.1, 0.75, 1.0) : float3(1.0, 0.55, 0.2);
                c += _NH_Night * nc * smoothstep(0.5, 0.0, abs(ff)) * step(0.35, h1(id + 7.0)) * smoothstep(0.16, 0.0, r.y) * f * 0.55 * step(-2600.0, i.w.z + r.z * 9000.0);
                float foam = smoothstep(0.62, 0.95, n.x * 0.5 + 0.5) * smoothstep(500.0, 40.0, dist); c += foam * 0.03 * (1.0 - _NH_Night * 0.6);
                c = MixFog(c, i.fog);
                return half4(c, 1.0);
            }
            ENDHLSL
        }
        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode"="DepthOnly" }
            ColorMask R
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            float4 vert (float4 p : POSITION) : SV_POSITION { return TransformObjectToHClip(p.xyz); }
            half4 frag () : SV_Target { return 0; }
            ENDHLSL
        }
        Pass
        {
            Name "DepthNormals"
            Tags { "LightMode"="DepthNormals" }
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            float4 vert (float4 p : POSITION) : SV_POSITION { return TransformObjectToHClip(p.xyz); }
            half4 frag () : SV_Target { return half4(0, 1, 0, 0); }
            ENDHLSL
        }
    }
}
