

Shader "Custom/CustomShaderV2"
{

	Properties
	{
		

		_tint("Tint", Color) = (1,1,1,1)
		_mainTex("Texture", 2D) = "white" {}
		_alphaCutoff("Alpha Cutoff", Range(0,1)) = 0.5

		_lightPosition("Light Position", Vector) = (0, 0, 0)
		_lightDirection("Light Direction", Vector) = (0, 0, 0)
		_lightColor("Light Color", Color) = (1, 1, 1, 1)
		_smoothness("Smoothness", Range(0, 1)) = 0.5
		_specularStrength("Specular Strength", Range(0, 1)) = 0.5
		_lightType("Light Type", Integer) = 0
		_lightIntensity("Light Intensity", float) = 1
		_attenuation("_attenuation", Vector) = (1.0, 0.09, 0.032)
		_spotLightCutOff("Spot Light Cut Off", Range(0, 360)) = 20.0
		_spotLightInnerCutOff("Spot Light Inner Cut Off", Range(0, 360)) = 25.0
		_lightRange("Light Range", Range(0.01, 100)) = 0.01

	}
	SubShader
	{
		Tags{"Queue" = "Transparent" "RenderType" = "Transparent"}
		Blend SrcAlpha OneMinusSrcAlpha
		ZWrite On
		Pass
		{
			HLSLPROGRAM

			#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"


			#pragma vertex MyVertexShader
			#pragma fragment MyFragmentShader

			CBUFFER_START(UnityPerMaterial)
			
			uniform float _alphaCutoff;
			uniform float4 _mainTex_ST;
			uniform float4 _tint;

			uniform float3 _lightPosition;
			uniform float3 _lightDirection;
			uniform float4 _lightColor;
			uniform float _smoothness;
			uniform float _specularStrength;
			uniform int _lightType;
			uniform float _lightIntensity;
			uniform float3 _attenuation;
			uniform float _spotLightCutOff;
			uniform float _spotLightInnerCutOff;
			uniform float _lightRange;
			
			CBUFFER_END



			TEXTURE2D(_mainTex);
			SAMPLER(sampler_mainTex);


			struct vertexData
			{
				float4 position : POSITION;
				float4 uv : TEXCOORD0;
				float3 normal : NORMAL;
			};

			struct vertex2Fragment
			{
				float4 position : SV_POSITION;
				float2 uv : TEXCOORD0;
				float3 normal : NORMAL;
				float3 worldPosition : POSITION1;
			};

			float2 TransformUV(float2 uv, float4 st)
			{
				return uv * st.xy + st.zw;
			}

			vertex2Fragment MyVertexShader(vertexData vd)
			{
				vertex2Fragment v2f;
				v2f.position = TransformObjectToHClip(vd.position.xyz);
				v2f.worldPosition = TransformObjectToWorld(vd.position.xyz);
				v2f.uv = TransformUV(vd.uv, _mainTex_ST);
				v2f.normal = TransformObjectToWorldNormal(vd.normal);
				v2f.normal = normalize(v2f.normal);
				return v2f;
			}

			

			float4 MyFragmentShader(vertex2Fragment v2f) : SV_TARGET
			{
				
				float3 N = normalize(v2f.normal);
				float attenuation = 1.0;
				float3 L;
				if(_lightType == 0)
				{
					L = normalize(-_lightDirection);
				} else
				{
					L = normalize(_lightPosition - v2f.worldPosition);
					float distance = length(v2f.worldPosition - _lightPosition);
					float denominator = _attenuation.x + _attenuation.y * distance + _attenuation.z * distance * distance;
					attenuation = 1.0 / max(denominator, 0.0001);

					float rangeFactor = 1.0 -smoothstep(_lightRange * 0.8, _lightRange, distance);
					attenuation *= rangeFactor;
					
					if(_lightType == 2)
					{
						float theta = dot(L, -normalize(_lightDirection));
						
						float outer = cos(radians(_spotLightCutOff));
						float inner = cos(radians(_spotLightInnerCutOff));

						float epsilon = max(inner - outer, 0.0001);

						float intensity = saturate((theta - outer) / epsilon);

						attenuation *= intensity;
					}
				}
				float3 V = normalize(_WorldSpaceCameraPos.xyz - v2f.worldPosition);
				float3 H = normalize(L + V);
				float4 albedo = SAMPLE_TEXTURE2D(_mainTex, sampler_mainTex, v2f.uv) * _tint;
				float shininess = lerp(1.0, 100.0, _smoothness);
				float NdotL = dot(N, L);
				float halfLambert = NdotL * 0.5 + 0.5;
				
				float3 diffuse = albedo.rgb * _lightColor.rgb * halfLambert;
				
				float specular = 0;
				if (NdotL > 0.0)
				{
				    specular = pow(saturate(dot(N, H)), shininess);
				}

				float3 specularColor = specular * _specularStrength * _lightColor.rgb;
				
				float3 ambient = albedo.rgb * 0.25;

				float3 finalColor = (ambient + diffuse + specularColor) * _lightIntensity * attenuation;
				return float4(finalColor, albedo.a);	
			}
			ENDHLSL
		}
	}
}