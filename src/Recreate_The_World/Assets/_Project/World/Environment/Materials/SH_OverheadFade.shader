Shader "Game/World/OverheadFade2D"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1, 1, 1, 1)
        _FadeRadius ("Fade Radius", Range(0.5, 6.0)) = 1.8
        _FadeSoftness ("Fade Softness", Range(0.1, 3.0)) = 0.9
        _MinAlpha ("Min Alpha", Range(0.05, 1.0)) = 0.35
    }

    SubShader
    {
        Tags
        {
            "Queue" = "Transparent"
            "IgnoreProjector" = "True"
            "RenderType" = "Transparent"
            "PreviewType" = "Plane"
            "CanUseSpriteAtlas" = "True"
            "RenderPipeline" = "UniversalPipeline"
        }

        Cull Off
        Lighting Off
        ZWrite Off
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            Tags { "LightMode" = "Universal2D" }

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float3 positionOS : POSITION;
                float4 color : COLOR;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                half4 color : COLOR;
                float2 uv : TEXCOORD0;
                float2 worldPos : TEXCOORD1;
            };

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);

            CBUFFER_START(UnityPerMaterial)
                half4 _Color;
                float _FadeRadius;
                float _FadeSoftness;
                half _MinAlpha;
            CBUFFER_END

            // Global set by OverheadOcclusionTracker: xy = player world pos, z = active (0 or 1)
            float4 _PlayerOcclusionPos;

            Varyings vert(Attributes input)
            {
                Varyings output;
                float3 posWS = TransformObjectToWorld(input.positionOS);
                output.positionCS = TransformWorldToHClip(posWS);
                output.worldPos = posWS.xy;
                output.uv = input.uv;
                output.color = input.color * _Color;
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                half4 tex = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, input.uv) * input.color;

                if (_PlayerOcclusionPos.z > 0.5)
                {
                    float dist = distance(input.worldPos, _PlayerOcclusionPos.xy);
                    float t = smoothstep(_FadeRadius, _FadeRadius + _FadeSoftness, dist);
                    half fadeFactor = lerp(_MinAlpha, (half)1.0, (half)t);
                    tex.a *= fadeFactor;
                }

                return tex;
            }
            ENDHLSL
        }
    }
}
