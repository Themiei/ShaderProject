Shader "Custom/ShadowDepth"
{
    Properties
    {
        _mainTex("Albedo", 2D) = "white" {}
        _tint("Tint Color", Color) = (1,1,1,1)
        _alphaCutoff("Alpha CutOff", Range(0, 1)) = 0.5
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

            TEXTURE2D(_mainTex);
            SAMPLER(sampler_mainTex);

           

            CBUFFER_START(UnityPerMaterial)
                float4 _mainTex_ST;
                float4 _tint;
                float _alphaCutoff;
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
                output.uv = input.uv * _mainTex_ST.xy + _mainTex_ST.zw;
                return output;
            }

            float4 Frag(Varyings input) : SV_TARGET
            {
                float alpha = SAMPLE_TEXTURE2D(_mainTex, sampler_mainTex, input.uv).a * _tint.a;
                clip(alpha - _alphaCutoff);
                float lightDistance = dot(input.positionWS - _shadowCameraPosition, normalize(_shadowCameraForward));
                float depth = saturate((lightDistance - _shadowNearFar.x) / max(_shadowNearFar.y - _shadowNearFar.x, 0.0001));
                return float4(depth, depth, depth, 1.0);

            }

            ENDHLSL
        }
    }
}
