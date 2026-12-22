Shader "NeonHorizon/MapGL"
{
    Properties { _MainTex ("Texture", 2D) = "white" {} }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" }
        Pass
        {
            Blend SrcAlpha OneMinusSrcAlpha, One OneMinusSrcAlpha
            Cull Off ZWrite Off ZTest Always
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            sampler2D _MainTex;
            struct A { float4 p : POSITION; float2 uv : TEXCOORD0; fixed4 c : COLOR; };
            struct V { float4 p : SV_POSITION; float2 uv : TEXCOORD0; fixed4 c : COLOR; };
            V vert (A i) { V o; o.p = UnityObjectToClipPos(i.p); o.uv = i.uv; o.c = i.c; return o; }
            fixed4 frag (V i) : SV_Target { return tex2D(_MainTex, i.uv) * i.c; }
            ENDCG
        }
        // Mini harita maskesi: yalniz alfayi carpar (daire + saydamlik)
        Pass
        {
            Blend Zero SrcAlpha
            ColorMask A
            Cull Off ZWrite Off ZTest Always
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            struct A { float4 p : POSITION; float2 uv : TEXCOORD0; fixed4 c : COLOR; };
            struct V { float4 p : SV_POSITION; float2 uv : TEXCOORD0; fixed4 c : COLOR; };
            V vert (A i) { V o; o.p = UnityObjectToClipPos(i.p); o.uv = i.uv; o.c = i.c; return o; }
            fixed4 frag (V i) : SV_Target { float d = length(i.uv * 2.0 - 1.0); return fixed4(0, 0, 0, i.c.a * smoothstep(0.985, 0.965, d)); }
            ENDCG
        }
    }
}
