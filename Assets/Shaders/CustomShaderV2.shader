

Shader "Custom/CustomShaderV2"
{

	Properties
	{
		

		_tint("Tint", Color) = (1,1,1,1)
		_mainTex("Texture", 2D) = "white" {}
		_alphaCutoff("Alpha Cutoff", Range(0,1)) = 0.5

		[Header(LightProperties)]
		_smoothness("Smoothness", Range(0, 1)) = 0.5
		_specularStrength("Specular Strength", Range(0, 1)) = 0.5
		

		[Header(NormalMap)]
		[ToggleUI] _useNormalMap("Use Normal Map", Float) = 0
		[Normal][NoScaleOffset] _normalMap("Normal Map", 2D) = "bump" {}
		_normalStrength("Normal Strength", Range(0, 2)) = 1
		[ToggleUI] _flipNormalGreen("Flip Green (DirectX)", Float) = 0

		[Header(Surface)]
		[ToggleUI] _useAlphaClip("Use Alpha Clip", Float) = 1
		[ToggleUI] _alphaFromRed("Mask Alpha From Red", Float) = 0
		[Enum(UnityEngine.Rendering.BlendMode)] _SrcBlend("Src Blend", Float) = 1
		[Enum(UnityEngine.Rendering.BlendMode)] _DstBlend("Dst Blend", Float) = 0
		[Enum(Off, 0, On, 1)] _ZWrite("ZWrite", Float) = 1
		[Enum(UnityEngine.Rendering.CullMode)] _Cull("Cull", Float) = 2

		[Header(Toon)]
		_shadowThreshold("Shadow Threshold", Range(0, 1)) = 0.5
		_shadowSoftness("Shadow Softness", Range(0.001, 0.5)) = 0.03
		_shadowTint("Shadow Tint", Color) = (0.75, 0.65, 0.8, 1)
		[ToggleUI] _useShadowLut("Use Shadow LUT", Float) = 0
		[NoScaleOffset] _shadowLut("Shadow LUT ", 2D) = "white" {}

		[Header(Face SDF)]
		[ToggleUI] _useFaceSdf("Use Face SDF", Float) = 0
		[NoScaleOffset] _faceSdf("Face SDF", 2D) = "white" {}
		_faceSdfSoftness("Face Shadow Softness", Range(0.001, 0.2)) = 0.02
		[ToggleUI] _faceSdfFlip("Flip SDF Side", Float) = 0
		[ToggleUI] _faceReceiveCastShadow("Face Receives Cast Shadow", Float) = 0
		[Enum(R, 0, G, 1, B, 2, RG Average, 3)] _faceSdfChannel("SDF Channel", Float) = 2

		[Header(Rim Light)]
		_rimColor("Rim Color", Color) = (1,1,1,1)
		_rimWidth("Rim Width", Range(0, 1)) = 0.3
		_rimSoftness("Rim Softness", Range(0.001, 0.5)) = 0.02
		_rimStrength("Rim Strength", Range(0, 2)) = 1

		[Header(Outline)]
		_outlineColor("Outline Color", Color) = (0,0,0,1)
		_outlineWidth("Outline Width", Range(0, 0.05)) = 0.005

	}
	SubShader
	{
		
		Tags{"RenderPipeline" = "UniversalPipeline" "Queue" = "Geometry" "RenderType" = "Opaque"}
		Blend [_SrcBlend] [_DstBlend]
		ZWrite [_ZWrite]
		Cull [_Cull]
		HLSLINCLUDE
			#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
			CBUFFER_START(UnityPerMaterial)
			
			uniform float _alphaCutoff;
			uniform float4 _mainTex_ST;
			uniform float4 _tint;

			uniform float _smoothness;
			uniform float _specularStrength;

			uniform float _useAlphaClip;

			uniform float _alphaFromRed;

			uniform float _shadowThreshold;
			uniform float _shadowSoftness;
			uniform float4 _shadowTint;
			uniform float _useShadowLut;

			uniform float _useNormalMap;
			uniform float _normalStrength;
			uniform float _flipNormalGreen;

			uniform float _useFaceSdf;
			uniform float _faceSdfSoftness;
			uniform float _faceSdfFlip;
			uniform float _faceReceiveCastShadow;

			uniform float _faceSdfChannel;

			uniform float4 _rimColor;
			uniform float _rimWidth;
			uniform float _rimSoftness;
			uniform float _rimStrength;

			uniform float4 _outlineColor;
			uniform float _outlineWidth;
			
			CBUFFER_END

			TEXTURE2D(_mainTex);
			SAMPLER(sampler_mainTex);

			float2 TransformUV(float2 uv, float4 st)
			{
				return uv * st.xy + st.zw;
			}
		ENDHLSL
		Pass
		{
			Tags { "LightMode" = "UniversalForward" }
			HLSLPROGRAM


			#pragma vertex MyVertexShader
			#pragma fragment MyFragmentShader



			TEXTURE2D(_shadowLut);
			SAMPLER(sampler_shadowLut);

			TEXTURE2D(_normalMap);
			SAMPLER(sampler_normalMap);

			TEXTURE2D(_faceSdf);
			SAMPLER(sampler_faceSdf);

			#define MAX_CUSTOM_LIGHTS 4
			float _customLightCount;
			float4 _lightPositions[MAX_CUSTOM_LIGHTS];
			float4 _lightDirections[MAX_CUSTOM_LIGHTS];
			float4 _lightColors[MAX_CUSTOM_LIGHTS];
			float4 _lightAttenuations[MAX_CUSTOM_LIGHTS];
			float4 _spotLightParams[MAX_CUSTOM_LIGHTS];

			#define MAX_SHADOWS 4
			TEXTURE2D_ARRAY(_shadowMapArray); 
			SAMPLER(sampler_shadowMapArray);
			float4x4 _shadowViews[MAX_SHADOWS];
			float4 _shadowCamPositions[MAX_SHADOWS];
			float4 _shadowCamForwards[MAX_SHADOWS];
			float4 _shadowNearFars[MAX_SHADOWS];
			float4 _shadowSettingsArr[MAX_SHADOWS];
			float4 _shadowTexelSizes[MAX_SHADOWS];

			float _shadowPcfRadius;
            float _shadowPcfSpread;

			float _shadowMode;
            float _pcssLightSize;
            float _pcssSearchTexels;
            float _pcssMaxTexels;

			float3 _headForward;
			float3 _headRight;

			struct vertexData
			{
				float4 position : POSITION;
				float4 uv : TEXCOORD0;
				float3 normal : NORMAL;
				float4 tangent : TANGENT;
			};

			struct vertex2Fragment
			{
				float4 position : SV_POSITION;
				float2 uv : TEXCOORD0;
				float3 normal : NORMAL;
				float3 worldPosition : POSITION1;
				float4 tangent : TEXCOORD2; 
			};


			vertex2Fragment MyVertexShader(vertexData vd)
			{
				vertex2Fragment v2f;
				v2f.position = TransformObjectToHClip(vd.position.xyz);
				v2f.worldPosition = TransformObjectToWorld(vd.position.xyz);
				v2f.uv = TransformUV(vd.uv.xy, _mainTex_ST);
				v2f.normal = TransformObjectToWorldNormal(vd.normal);
				v2f.normal = normalize(v2f.normal);
				v2f.tangent = float4(TransformObjectToWorldDir(vd.tangent.xyz), vd.tangent.w * GetOddNegativeScale());
				return v2f;
			}

			float SampleShadowPCF(int slot, float bias, float2 uv, float currentDepth, int radius, float2 stepUV)
            {
                float litSamples = 0.0;
                float totalSamples = 0.0;

                [loop]
                for (int x = -radius; x <= radius; x++)
                {
                    [loop]
                    for (int y = -radius; y <= radius; y++)
                    {
                        float closestDepth = SAMPLE_TEXTURE2D_ARRAY_LOD(_shadowMapArray, sampler_shadowMapArray, uv + float2(x, y) * stepUV, slot, 0).r;
                        litSamples += (currentDepth - bias > closestDepth) ? 0.0 : 1.0;
                        totalSamples += 1.0;
                    }
                }
                return litSamples / totalSamples;
            }

			float FindAverageBlockerDepth(int slot, float bias, float2 uv, float currentDepth, int radius, float2 stepUV, out float blockerCount)
            {
                float depthSum = 0.0;
                blockerCount = 0.0;

                [loop]
                for (int x = -radius; x <= radius; x++)
                {
                    [loop]
                    for (int y = -radius; y <= radius; y++)
                    {
                        float d = SAMPLE_TEXTURE2D_ARRAY_LOD(_shadowMapArray, sampler_shadowMapArray, uv + float2(x, y) * stepUV, slot, 0).r;
                        if (d < currentDepth - bias)
                        {
                            depthSum += d;
                            blockerCount += 1.0;
                        }
                    }
                }
                return (blockerCount > 0.0) ? depthSum / blockerCount : 0.0;
            }

			float CalculateShadowVisibility(int slot, float3 positionWS)
            {
				float4x4 shadowView = _shadowViews[slot];
				float3 camPos = _shadowCamPositions[slot].xyz;
				float3 camFwd = _shadowCamForwards[slot].xyz;
				float4 nearFar = _shadowNearFars[slot].xyzw;
				float3 settings = _shadowSettingsArr[slot].xyz;
				float3 texelSize = _shadowTexelSizes[slot].xyz;
				float enabled = _shadowSettingsArr[slot].w;
				float size = settings.x;

                if(enabled < 0.5)
                {
                    return 1.0;
                }

                float3 viewPos = mul(shadowView, float4(positionWS, 1.0)).xyz;
                float2 shadowUV = viewPos.xy / max(settings.x, 0.0001) + 0.5;

                if(settings.z > 0.5)
                {
                    shadowUV.y = 1.0 - shadowUV.y;
                }

                if(any(shadowUV < 0.0) || any(shadowUV > 1.0))
                {
                    return 1.0;
                }

                float distanceAlongLight = dot(positionWS - camPos, normalize(camFwd));

                if(distanceAlongLight < nearFar.x || distanceAlongLight > nearFar.y)
                {
                    return 1.0;
                }

                float currentDepth = saturate((distanceAlongLight - nearFar.x) / max(nearFar.y - nearFar.x, 0.0001));

                int radius = max((int)_shadowPcfRadius, 1);

                // Hard
                if (_shadowMode < 0.5)
                {
                    return SampleShadowPCF(slot, settings.y, shadowUV, currentDepth, 0, float2(0, 0));
                }

                // PCF fixed blur
                if (_shadowMode < 1.5)
                {
                    return SampleShadowPCF(slot, settings.y, shadowUV, currentDepth, radius, texelSize.xy * _shadowPcfSpread);
                }

                // PCSS blocker scan
                const int SEARCH_RADIUS = 3;
                float2 searchStep = texelSize.xy * (_pcssSearchTexels / SEARCH_RADIUS);
                float blockerCount;
                float avgBlockerDepth = FindAverageBlockerDepth(slot, settings.y, shadowUV, currentDepth, SEARCH_RADIUS, searchStep, blockerCount);

                if (blockerCount < 1.0)
                {
                    return 1.0;
                }

                // PCSS penumbra 
                float gapWorld = (currentDepth - avgBlockerDepth) * (nearFar.y - nearFar.x);
                float texelsPerUnit = texelSize.z / max(size, 0.0001);
                float penumbraTexels = clamp(gapWorld * _pcssLightSize * texelsPerUnit, 1.0, _pcssMaxTexels);

                // pcf + penumbra width
                float2 pcfStep = texelSize.xy * (penumbraTexels / radius);

                return SampleShadowPCF(slot, settings.y, shadowUV, currentDepth, radius, pcfStep);
            }

			

			float3 ApplyShadowLut(float3 colorLinear)
			{
				const float size = 32.0;
				float3 c = saturate(pow(saturate(colorLinear), 1.0 / 2.2)); 

				float blue = c.b * (size - 1.0);
				float slice0 = floor(blue);
				float slice1 = min(slice0 + 1.0, size - 1.0);

				float x = c.r * (size - 1.0) + 0.5;
				float y = (c.g * (size - 1.0) + 0.5) / size;

				float2 uv0 = float2((slice0 * size + x) / (size * size), y);
				float2 uv1 = float2((slice1 * size + x) / (size * size), y);

				float3 a = SAMPLE_TEXTURE2D(_shadowLut, sampler_shadowLut, uv0).rgb;
				float3 b = SAMPLE_TEXTURE2D(_shadowLut, sampler_shadowLut, uv1).rgb;

				return lerp(a, b, blue - slice0);
			}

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

			float4 MyFragmentShader(vertex2Fragment v2f) : SV_TARGET
			{
				
				float3 N = normalize(v2f.normal);
				if (_useNormalMap > 0.5)
				{
					float4 packedNormal = SAMPLE_TEXTURE2D(_normalMap, sampler_normalMap, v2f.uv);
					float3 normalTS = UnpackNormalScale(packedNormal, _normalStrength);
					if (_flipNormalGreen > 0.5)
					{
						normalTS.y = -normalTS.y;
					}

					float3 T = normalize(v2f.tangent.xyz);
					T = normalize(T - N * dot(N, T));
					float3 B = cross(N, T) * v2f.tangent.w;
					N = normalize(T * normalTS.x + B * normalTS.y + N * normalTS.z);

				}

				float3 finalColor = 0;
				int lightCount = min((int)_customLightCount, MAX_CUSTOM_LIGHTS);
				
				float3 L; 
				float3 lightColor; 
				float attenuation;
				float shininess = lerp(1.0, 100.0, _smoothness);
				
				float4 texSample = SAMPLE_TEXTURE2D(_mainTex, sampler_mainTex, v2f.uv);
				float4 albedo = texSample * _tint;
				float3 V = normalize(_WorldSpaceCameraPos.xyz - v2f.worldPosition);
				 
				float rimThreshold = 1.0 - _rimWidth;
				float NdotV = saturate(dot(N, V));
				float rimRaw = 1.0 - NdotV;
				float rim = smoothstep(rimThreshold - _rimSoftness, rimThreshold + _rimSoftness, rimRaw);
				

				if (_alphaFromRed > 0.5)
				{
					albedo = float4(_tint.rgb, texSample.r * _tint.a);
				}
				if (_useAlphaClip > 0.5)
				{
					clip(albedo.a - _alphaCutoff);
				}

				float3 litColor = albedo.rgb;
				float3 shadowColor = (_useShadowLut > 0.5) ? ApplyShadowLut(albedo.rgb) : albedo.rgb * _shadowTint.rgb;

				[loop]
				for (int i = 0; i < lightCount; i++)
				{
					
					

				    GetCustomLight(i, v2f.worldPosition, L, lightColor, attenuation);

					float castShadow = 1;
					float NdotL = dot(N, L);
					float halfLambert = NdotL * 0.5 + 0.5;
					float3 H = normalize(L + V);
					float specular = (NdotL > 0.0) ? pow(saturate(dot(N, H)), shininess) : 0.0;
					
					if(_spotLightParams[i].z > 0.5)
					{
						castShadow = CalculateShadowVisibility((int)(_spotLightParams[i].z - 0.5), v2f.worldPosition);
					}

					
					float selfShadowMask = smoothstep(_shadowThreshold - _shadowSoftness, _shadowThreshold + _shadowSoftness, halfLambert);
					float litMask = selfShadowMask * castShadow; 


					if (_useFaceSdf > 0.5)
					{
						float3 headFwd = normalize(_headForward);
						float3 headRight = normalize(_headRight);
						float3 headUp = normalize(cross(headFwd, headRight));

						float3 LflatRaw = L - headUp * dot(L, headUp);
						float horizLen = length(LflatRaw);
						float3 Lflat = horizLen > 1e-4 ? LflatRaw / horizLen : headFwd;

						float FdotL = dot(headFwd, Lflat);
						float RdotL = dot(headRight, Lflat);


						float2 sdfUV = v2f.uv;
						bool mirror = (RdotL > 0.0) != (_faceSdfFlip > 0.5);
						if (mirror)
						{
							sdfUV.x = 1.0 - sdfUV.x;
						}

						float4 sdfSample = SAMPLE_TEXTURE2D_LOD(_faceSdf, sampler_faceSdf, sdfUV, 0);
						float sdf = (_faceSdfChannel < 0.5) ? sdfSample.r : (_faceSdfChannel < 1.5) ? sdfSample.g : (_faceSdfChannel < 2.5) ? sdfSample.b : (sdfSample.r + sdfSample.g) * 0.5;

						float threshold = acos(clamp(FdotL, -1.0, 1.0)) / PI;  
						float faceLit = smoothstep(threshold - _faceSdfSoftness, threshold + _faceSdfSoftness, sdf);
						

						float sdfWeight = smoothstep(0.1, 0.5, horizLen);
						faceLit = lerp(1.0, faceLit, sdfWeight);

						litMask = (_faceReceiveCastShadow > 0.5) ? faceLit * castShadow : faceLit;
					}

					float3 rimColor = rim * litMask * _rimColor.rgb * _rimStrength * lightColor;

					float3 baseColor = lerp(shadowColor, litColor, litMask) * lightColor;
					float3 specularColor = specular * _specularStrength * lightColor * litMask;
					
					if (i == 0)
					    finalColor += lerp(shadowColor, litColor, litMask) * lightColor * attenuation;
					else
					    finalColor += litColor * litMask * lightColor * attenuation;

					finalColor += specularColor * attenuation;
					finalColor += rimColor * attenuation;
				}

				
				return float4(finalColor, albedo.a);
			}
			ENDHLSL
		}

		Pass
		{
		    Name "Outline"
		    Cull Front
		    ZWrite On
		    Blend One Zero
		
		    HLSLPROGRAM
		        #pragma vertex OutlineVertex
				#pragma fragment OutlineFragment

				struct outlineInput {
					float4 position : POSITION;
					float3 normal : NORMAL;
					float2 uv : TEXCOORD0;
				};

				struct outlineOutput {
					float4 position : SV_POSITION;
					float2 uv : TEXCOORD0;
				};

				outlineOutput OutlineVertex(outlineInput input){
					float3 positionWS = TransformObjectToWorld(input.position.xyz);
					float3 normalWS = TransformObjectToWorldNormal(input.normal);

					positionWS += normalWS * _outlineWidth;

					outlineOutput o;
					o.position = TransformWorldToHClip(positionWS);
					o.uv = TransformUV(input.uv, _mainTex_ST);
					return o;
				}

				float4 OutlineFragment(outlineOutput input) : SV_TARGET {
				clip(_outlineWidth - 0.00001);
				float4 texSample = SAMPLE_TEXTURE2D(_mainTex, sampler_mainTex, input.uv);
				float alpha = texSample.a * _tint.a;
				if (_alphaFromRed > 0.5)
				{
					alpha = texSample.r * _tint.a;
				}
				if (_useAlphaClip > 0.5)
				{
					clip(alpha - _alphaCutoff);
				}

					return _outlineColor;
				}

		    ENDHLSL
		}
	}
}