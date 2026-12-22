Shader "NeonHorizon/Sis"
{
    // Tam ekran: golge haritasindan gunes huzmesi + sokak isiklarinin havadaki halesi.
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" }
        ZWrite Off ZTest Always Cull Off Blend One SrcAlpha
        Pass
        {
            Name "NHSis"
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment frag
            #pragma target 4.5
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS_CASCADE
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"
            float4 _NHF_Sun, _NHF_Par; // Sun: renk, a = acik; Par: yogunluk, yukseklik, hale, g
            float4 _NHF_P[24], _NHF_C[24]; int _NHF_N;
            half4 frag (Varyings i) : SV_Target
            {
                if (_NHF_Sun.a < 0.5) return half4(0, 0, 0, 1);
                float2 uv = i.texcoord; float z = SampleSceneDepth(uv);
                float3 w = ComputeWorldSpacePosition(uv, z, UNITY_MATRIX_I_VP), o = _WorldSpaceCameraPos, d = w - o; float L = length(d); d /= max(L, 1e-4);
                float n = frac(52.9829189 * frac(dot(i.positionCS.xy, float2(0.06711056, 0.00583715))));
                float R = min(L, 180.0), tr = 1.0; float3 c = 0;
                float g = _NHF_Par.w, cs = dot(d, _MainLightPosition.xyz), ph = (1.0 - g * g) / pow(max(1.0 + g * g - 2.0 * g * cs, 1e-3), 1.5) * 0.25 + 0.12;
                const int S = 18; float a = 0.0;
                for (int k = 0; k < S; k++)
                {
                    float q = (k + n) / S, t = q * q * R, q1 = (k + 1.0) / S, b = q1 * q1 * R, st = b - a; a = b;
                    float3 p = o + d * t; float den = _NHF_Par.x * exp(-max(p.y, 0.0) / _NHF_Par.y), at = exp(-den * st);
                    float sh = MainLightRealtimeShadow(TransformWorldToShadowCoord(p));
                    c += tr * (1.0 - at) * sh * ph * _NHF_Sun.rgb; tr *= at;
                }
                // Nokta isik icin kapali cozum: 1/(x^2+h^2) integrali
                for (int j = 0; j < _NHF_N; j++)
                {
                    float3 v = _NHF_P[j].xyz - o; float b = dot(v, d), h2 = max(dot(v, v) - b * b, 0.0), r = _NHF_P[j].w; if (h2 > r * r) continue;
                    float h = sqrt(h2 + 0.09), f = (atan((L - b) / h) + atan(b / h)) / h, e = 1.0 - h2 / (r * r);
                    c += _NHF_C[j].rgb * max(f, 0.0) * e * e * _NHF_Par.z;
                }
                return half4(c, tr);
            }
            ENDHLSL
        }
    }
}
