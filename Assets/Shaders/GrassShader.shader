Shader "Custom/GrassShader"
{
    Properties
    {
       _bottomColor("Bottom Color", Color) = (0,0,0,1)
       _topColor("Top Color", Color) = (1,1,1,1)
       _Cutoff("Alpha Cutoff", Range(0, 1)) = 0.5
       _BaseMap("Base Map", 2D) = "white" {}
       _windDirection("Wind Direction", Vector) = (1, 0, 0, 0)
       _windStrength("Wind Strength", Range(0, 3)) = 0.3
       _windSpeed("Wind Speed", Range(0, 10)) = 3
       _windFrequency("Wind Frequency", Range(0, 1)) = 0.5
       _ambientColor("Ambient Color", Color) = (0.2, 0.25, 0.3, 1)
       _normalUpBlend("Normal Blend", Range(0, 1)) = 0.5
    }

    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline"  }

        Pass
        {
            Cull Off
            Tags {"LightMode" = "UniversalForward"}

            HLSLPROGRAM

            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)

            uniform float4 _topColor;
            uniform float4 _bottomColor;
            uniform float4 _BaseMap_ST;
            uniform float _Cutoff;

            uniform float4 _windDirection;
            uniform float _windSpeed;
            uniform float _windFrequency;
            uniform float _windStrength;

            uniform float4 _ambientColor;
            uniform float _normalUpBlend;

            CBUFFER_END

            #define MAX_CUSTOM_LIGHTS 4
			float _customLightCount;
			float4 _lightPositions[MAX_CUSTOM_LIGHTS];
			float4 _lightDirections[MAX_CUSTOM_LIGHTS];
			float4 _lightColors[MAX_CUSTOM_LIGHTS];
			float4 _lightAttenuations[MAX_CUSTOM_LIGHTS];
			float4 _spotLightParams[MAX_CUSTOM_LIGHTS];

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
                float3 normalOS : NORMAL;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                float height : TEXCOORD1;
                float3 normalWS : TEXCOORD2;
                float3 positionWS : TEXCOORD3;
                
            };

            TEXTURE2D(_BaseMap);
            SAMPLER(sampler_BaseMap);

            void GetCustomLight(int i, float3 positionWS, out float3 L, out float3 color, out float attenuation)
			{
			    color = _lightColors[i].rgb;
			    attenuation = 1.0;
			
			    int type = (int)round(_lightPositions[i].w);
			
			    if (type == 0)
			    {
			        L = normalize(-_lightDirections[i].xyz);
			        return;
			    }
			
			    float3 toLight = _lightPositions[i].xyz - positionWS;
			    float distance = length(toLight);
			    L = toLight / max(distance, 0.0001);
			
			    float3 k = _lightAttenuations[i].xyz;
			    attenuation = 1.0 / max(k.x + k.y * distance + k.z * distance * distance, 0.0001);
			    attenuation *= 1.0 - smoothstep(_lightDirections[i].w * 0.8, _lightDirections[i].w, distance);
			
			    if (type == 2)
			    {
			        float theta = dot(L, -normalize(_lightDirections[i].xyz));
			        float outer = cos(radians(_spotLightParams[i].x));
			        float inner = cos(radians(_spotLightParams[i].y));
			        attenuation *= saturate((theta - outer) / max(inner - outer, 0.0001));
			    }
			}

            void ApplyWind(inout float3 positionWS,float height){
                float2 dir = normalize(_windDirection.xz);

                float heightMask = height * height;
                float wave = sin(_Time.y * _windSpeed - dot(positionWS.xz, dir) * _windFrequency);
                positionWS.xz += dir * wave * _windStrength * heightMask;
            }

            Varyings vert(Attributes IN)
            {
                UNITY_SETUP_INSTANCE_ID(IN);
                Varyings OUT;
                float3 positionWS = TransformObjectToWorld(IN.positionOS.xyz);

                ApplyWind(positionWS, IN.uv.y);

                OUT.positionHCS = TransformWorldToHClip(positionWS);
                OUT.uv = TRANSFORM_TEX(IN.uv, _BaseMap);
                OUT.height = IN.uv.y;
                OUT.normalWS = TransformObjectToWorldNormal(IN.normalOS);
                OUT.positionWS = positionWS;

                return OUT;
            }

            half4 frag(Varyings IN, bool isFrontFace : SV_IsFrontFace) : SV_Target
            {
                
                
                float4 tex = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, IN.uv);
                clip(tex.a - _Cutoff);

                float3 albedo = lerp(_bottomColor.rgb, _topColor.rgb, IN.height) * tex.rgb;

                int lightCount = min((int)_customLightCount, MAX_CUSTOM_LIGHTS);
                float3 finalColor = 0;

                float3 L; 
				float3 lightColor; 
				float attenuation;

                float3 N = normalize(IN.normalWS);

                if(!isFrontFace)
                    N = -N;

                N = normalize(lerp(N, float3(0, 1, 0), _normalUpBlend));

                [loop]
                for (int i = 0; i < lightCount; i++)
                {
                    GetCustomLight(i, IN.positionWS, L, lightColor, attenuation);
                    float wrap = dot(N, L) * 0.5 + 0.5;

                    finalColor += albedo * lightColor * wrap * attenuation;

                }

                finalColor += albedo * _ambientColor.rgb;
                
                return half4(finalColor, 1);
				
            }
            ENDHLSL
        }
    }
}
