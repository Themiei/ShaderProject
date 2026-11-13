Shader "Custom/DitheringAttempt"
{   

    Properties
    {
        _Levels     ("Color Levels", Range(2, 32)) = 4
        _Spread     ("Dither", Range(0, 1)) = 0.5
        _PixelSize  ("Pixel", Range(1, 16)) = 2
        [Toggle(_PALETTE_MODE)] _PaletteMode ("Palette Mode", Float) = 0
        _DarkColor  ("Dark", Color) = (0.06, 0.08, 0.12, 1)
        _LightColor ("Light", Color) = (0.90, 0.87, 0.75, 1)
    }
    SubShader
    {
        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"
        #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"
        ENDHLSL

        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" }
        ZWrite Off Cull Off ZTest Always

        
        Pass
        {
            Name "DitheringAttempt"

            HLSLPROGRAM
            
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma shader_feature_local _PALETTE_MODE

            float  _Levels;
            float  _Spread;
            float  _PixelSize;
            float4 _DarkColor;
            float4 _LightColor;

            static const float bayer4x4[16] =
            {
                 0,  8,  2, 10,
                12,  4, 14,  6,
                 3, 11,  1,  9,
                15,  7, 13,  5
            };

            float GetBayer(uint2 pixel)
            {
                uint i = (pixel.x % 4) + (pixel.y % 4) * 4;
                return (bayer4x4[i] + 0.5) / 16.0;  
            }
            
            float4 Frag (Varyings input) : SV_Target
            {
                float2 screenSize = _ScreenParams.xy;
                float2 pixel = floor(input.texcoord * screenSize / _PixelSize);
                float2 uv = (pixel + 0.5) * _PixelSize / screenSize;
                
                float4 color = SAMPLE_TEXTURE2D(_BlitTexture, sampler_PointClamp, uv).rgba;
                float3 c = LinearToSRGB(color.rgb);
                float threshold = GetBayer(uint2(pixel)) - 0.5f;

                #if defined(_PALETTE_MODE)
                    float lumin = dot(c,float3(0.299, 0.587, 0.114));
                    lumin += threshold * _Spread;
                    float t = step(0.5, lumin);
                    return float4(lerp(_DarkColor.rgb, _LightColor.rgb, t), 1);
                #else
                    float steps = _Levels - 1.0;
                    c += threshold * _Spread / steps;          
                    c  = floor(c * steps + 0.5) / steps;
                    return float4(SRGBToLinear(saturate(c)), color.a);
                #endif
            
            }
            
            ENDHLSL
        }
    }
}
