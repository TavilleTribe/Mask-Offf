Shader "Unlit/MaskWorldEffect"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}

        _WorldMode ("World Mode", Int) = 0
        _MaskBlend ("Mask Blend", Range(0,1)) = 0

        _Distortion ("Distortion Strength", Range(0,0.05)) = 0.015
        _WaveStrength ("Wave Strength", Range(0,0.02)) = 0.006
        _CrackStrength ("Crack Strength", Range(0,0.05)) = 0.02

        _RedTint ("Red Tint", Range(0,0.6)) = 0.35
        _Darken ("Darken", Range(0,0.6)) = 0.25
    }

    SubShader
    {
        Tags { "RenderType"="Opaque" }
        Cull Off ZWrite Off ZTest Always

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "UnityCG.cginc"

            sampler2D _MainTex;
            float4 _MainTex_TexelSize;

            int _WorldMode;
            float _MaskBlend;
            float _Distortion;
            float _WaveStrength;
            float _CrackStrength;
            float _RedTint;
            float _Darken;

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float4 vertex : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }

            // 随机噪声
            float rand(float2 co)
            {
                return frac(sin(dot(co.xy, float2(12.9898,78.233))) * 43758.5453);
            }

            fixed4 frag (v2f i) : SV_Target
            {
                float2 uv = i.uv;
                float masked = _MaskBlend;

                // ===== 1️⃣ 波纹（纵向呼吸感）=====
                float wave =
                    sin((uv.y + _Time.y * 0.6) * 30)
                    * _WaveStrength
                    * masked;
                uv.x += wave;

                // ===== 2️⃣ 边缘扭曲（窥视感）=====
                float2 center = uv - 0.5;
                float edge = length(center);
                uv += center * edge * _Distortion * masked;

                // ===== 3️⃣ 裂屏 / 撕裂 =====
                if (_WorldMode == 1)
                {
                    float noise = rand(float2(uv.y * 25, floor(_Time.y * 5)));
                    if (noise > lerp(0.985, 0.88, masked))
                    {
                        uv.x += noise * _CrackStrength * masked;
                    }
                }

                // 采样
                fixed4 col = tex2D(_MainTex, uv);

                // ===== 4️⃣ 偏红 + 降饱和 =====
                col.r += masked * _RedTint;
                col.g *= 1 - masked * 0.35;
                col.b *= 1 - masked * 0.55;

                // ===== 5️⃣ 整体压暗 =====
                col.rgb *= 1 - masked * _Darken;

                return col;
            }
            ENDCG
        }
    }
}
