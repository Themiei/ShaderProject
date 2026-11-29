Shader "Custom/ShadowDepth"
{
    Properties
    {
        _mainTexture("Albedo", 2D) = "white" {}
        _tint("Tint Color", Color) = (1,1,1,1)
        _alphaCutOff("Alpha CutOff", Range(0, 1)) = 0.5
    }

    SubShader
    {
        Tags
        {
            "RenderPipeline" = "UniversalPipeline"
            "RenderType" = "Opaque"


        }

        Pass
        {
            Name "ShadowDepth"
            Tags { "LightMode" = "UniversalForward" }

            Cull Back
            ZWrite On
            ZTest LEqual
            Blend Off

            HLSLPROGRAM

            #pragma vertex Vert
            #pragma fragment Frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            TEXTURE2D(_mainTexture);
            SAMPLER(sampler_mainTexture);

            CBUFFER_START(UnityPerMaterial)
                float4 _mainTexture_ST;
                float4 _tint;
                float _alphaCutOff;
            CBUFFER_END

            float3 _shadowCameraPosition;
            float3 _shadowCameraForward;
            float4 _shadowNearFar;


            struct Attributes
            {
                float3 positionOS : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float2 uv : TEXCOORD1;
            };

            Varyings Vert(Attributes input)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS);
                output.positionWS = TransformObjectToWorld(input.positionOS);
                output.uv = input.uv * _mainTexture_ST.xy + _mainTexture_ST.zw;
                return output;
            }

            float4 Frag(Varyings input) : SV_TARGET
            {
                float alpha = SAMPLE_TEXTURE2D(_mainTexture, sampler_mainTexture, input.uv).a * _tint.a;
                clip(alpha - _alphaCutOff);
                float lightDistance = dot(input.positionWS - _shadowCameraPosition, normalize(_shadowCameraForward));
                float depth = saturate((lightDistance - _shadowNearFar.x) / max(_shadowNearFar.y - _shadowNearFar.x, 0.0001));
                return float4(depth, depth, depth, 1.0);
            }

            ENDHLSL
        }
    }
}
