

Shader "Custom/RGBAssignmentShader"
{

	Properties
	{
		

		_tint("Tint", Color) = (1,1,1,1)
		_alphaCutoff("Alpha Cutoff", Range(0,1)) = 0.5
		_redTex("Red_Texture", 2D) = "white" {}
		_blueTex("Blue_Texture", 2D) = "white" {}
		_greenTex("Green_Texture", 2D) = "white" {}
		_comparisonTex("Comparison_Texture", 2D) = "white" {}
	}
	SubShader
	{
		Tags{"Queue" = "Transparent" "RenderType" = "Transparent"}
		Blend SrcAlpha OneMinusSrcAlpha
		ZWrite Off
		Pass
		{
			HLSLPROGRAM

			#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"


			#pragma vertex MyVertexShader
			#pragma fragment MyFragmentShader

			CBUFFER_START(UnityPerMaterial)
			
			uniform float _alphaCutoff;
			uniform float4 _comparisonTex_ST;
			uniform float4 _redTex_ST;
			uniform float4 _greenTex_ST;
			uniform float4 _blueTex_ST;
			float4 _tint;
			
			CBUFFER_END

			TEXTURE2D(_comparisonTex);
			TEXTURE2D(_redTex);
			TEXTURE2D(_greenTex);
			TEXTURE2D(_blueTex);
			SAMPLER(sampler_comparisonTex);
			SAMPLER(sampler_redTex);
			SAMPLER(sampler_greenTex);
			SAMPLER(sampler_blueTex);

			struct vertexData
			{
				float4 position : POSITION;
				float4 uv : TEXCOORD0;
			};

			struct vertex2Fragment
			{
				float4 position : SV_POSITION;
				float2 uv : TEXCOORD0;
			};

			float2 TransformUV(float2 uv, float4 st)
			{
				return uv * st.xy + st.zw;
			}

			vertex2Fragment MyVertexShader(vertexData vd)
			{
				vertex2Fragment v2f;
				v2f.position = TransformObjectToHClip(vd.position.xyz);
				v2f.uv = vd.uv;
				return v2f;
			}

			

			float4 MyFragmentShader(vertex2Fragment v2f) : SV_TARGET
			{

				float4 _comparisonTexture = _tint * SAMPLE_TEXTURE2D(_comparisonTex, sampler_comparisonTex, TRANSFORM_TEX(v2f.uv, _comparisonTex));
				float maxVal = max(_comparisonTexture.r, max(_comparisonTexture.g, _comparisonTexture.b));

				float r = step(maxVal, _comparisonTexture.r);
				float g = step(maxVal, _comparisonTexture.g) * (1.0 - r);
				float b = 1.0 - (r + g);

				float channelID = (g * 1.0) + (b * 2.0);
				float4 result;
				if(channelID == 0.0)
				{
					result = _tint * SAMPLE_TEXTURE2D(_redTex, sampler_redTex, TRANSFORM_TEX(v2f.uv, _redTex));
				}
				else if(channelID == 1.0)
				{
					result = _tint * SAMPLE_TEXTURE2D(_greenTex, sampler_greenTex, TRANSFORM_TEX(v2f.uv, _greenTex));
				}
				else
				{
					result = _tint * SAMPLE_TEXTURE2D(_blueTex, sampler_blueTex, TRANSFORM_TEX(v2f.uv, _blueTex));
				}

				
				clip(result.a - _alphaCutoff);
				return result;
			}
			ENDHLSL
		}
	}
}