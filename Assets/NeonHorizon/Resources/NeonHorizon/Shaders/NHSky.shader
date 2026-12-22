Shader "NeonHorizon/Sky"
{
    Properties { _Dummy ("Dummy", Float) = 0 }
    SubShader
    {
        Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" "RenderPipeline"="UniversalPipeline" }
        Cull Off ZWrite Off
        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            float4 _NH_SkyTop, _NH_SkyMid, _NH_SkyHor, _NH_SunDir, _NH_SunCol, _NH_MoonDir;
            float _NH_Night, _NH_Cloud, _NH_T;
            struct A { float4 p : POSITION; UNITY_VERTEX_INPUT_INSTANCE_ID };
            struct V { float4 p : SV_POSITION; float3 d : TEXCOORD0; UNITY_VERTEX_OUTPUT_STEREO };
            V vert (A i)
            {
                V o; UNITY_SETUP_INSTANCE_ID(i); UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.p = TransformObjectToHClip(i.p.xyz); o.d = i.p.xyz; return o;
            }
            float h21(float2 p) { p = frac(p * float2(123.34, 456.21)); p += dot(p, p + 45.32); return frac(p.x * p.y); }
            float vn(float2 p) { float2 i = floor(p), f = frac(p); f = f*f*(3.0-2.0*f); return lerp(lerp(h21(i), h21(i+float2(1,0)), f.x), lerp(h21(i+float2(0,1)), h21(i+float2(1,1)), f.x), f.y); }
            float fbm(float2 p) { float a = 0.5, r = 0.0; for (int k = 0; k < 5; k++) { r += a * vn(p); p = p * 2.03 + 17.1; a *= 0.5; } return r; }
            half4 frag (V i) : SV_Target
            {
                float3 d = normalize(i.d); float y = saturate(d.y);
                float3 c = lerp(_NH_SkyHor.rgb, _NH_SkyMid.rgb, smoothstep(0.0, 0.28, y));
                c = lerp(c, _NH_SkyTop.rgb, smoothstep(0.15, 0.85, y));
                float sd = saturate(dot(d, _NH_SunDir.xyz));
                // ufuk: gunese bakan taraf sicak, karsi taraf serin
                float low = saturate(1.0 - abs(_NH_SunDir.y) * 2.6) * (1.0 - _NH_Night), az = dot(normalize(d.xz + 1e-4), normalize(_NH_SunDir.xz + 1e-4));
                c *= lerp(float3(1, 1, 1), lerp(float3(0.62, 0.72, 0.98), float3(1.30, 1.02, 0.82), az * 0.5 + 0.5), low * smoothstep(0.7, 0.0, y));
                c += _NH_SunCol.rgb * (smoothstep(0.99985, 0.99996, sd) * 26.0 + pow(sd, 1400.0) * 5.0 + pow(sd, 90.0) * 0.30 + pow(sd, 12.0) * 0.16 + pow(sd, 3.0) * 0.07 * low);
                // yildizlar
                float2 su = d.xz / max(0.12, d.y + 0.35) * 95.0; float s = h21(floor(su)); float2 sf = frac(su) - 0.5;
                c += _NH_Night * step(0.985, s) * smoothstep(0.16, 0.0, length(sf)) * smoothstep(0.05, 0.4, d.y) * 0.9;
                // ay
                float md = dot(d, _NH_MoonDir.xyz); float disc = smoothstep(0.99955, 0.9997, md);
                c += _NH_Night * (disc * float3(1.5, 1.45, 1.6) * (0.65 + 0.35 * fbm(d.xy * 60.0)) + pow(saturate(md), 260.0) * float3(0.12, 0.10, 0.2));
                // bulutlar: sehir isigi alttan pembe/turkuaz vurur
                if (d.y > 0.02)
                {
                    float2 uv = d.xz / (d.y + 0.12) * 1.15 + _NH_T * float2(0.006, 0.003);
                    float n = fbm(uv * 1.6), m = smoothstep(1.0 - _NH_Cloud, 1.25 - _NH_Cloud * 0.6, n + 0.28) * smoothstep(0.02, 0.2, d.y);
                    // gunese dogru ikinci ornek: kalin taraf golgede kalir, kenar parlar
                    float2 su2 = _NH_SunDir.xz / max(0.25, _NH_SunDir.y + 0.25) * 0.16; float n2 = fbm((uv + su2) * 1.6);
                    float lit = saturate(0.62 + (n - n2) * 2.6), edge = pow(sd, 10.0) * (1.0 - smoothstep(0.35, 0.8, n));
                    float3 day = lerp(lerp(_NH_SkyMid.rgb, _NH_SkyHor.rgb, 0.45) * 0.72, _NH_SunCol.rgb * 0.95 + _NH_SkyHor.rgb * 0.30, lit) + _NH_SunCol.rgb * edge * 1.6;
                    float3 neon = lerp(float3(0.30, 0.05, 0.22), float3(0.03, 0.17, 0.24), vn(uv * 0.7 + 3.0)) * (0.35 + n);
                    c = lerp(c, lerp(day * (0.72 + 0.4 * n), neon, _NH_Night), m * 0.88);
                }
                c = lerp(c, _NH_SkyHor.rgb, smoothstep(0.03, -0.06, d.y));
                return half4(c, 1.0);
            }
            ENDHLSL
        }
    }
}
