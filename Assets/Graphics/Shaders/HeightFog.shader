Shader "Custom/HeightFog"
{
    Properties
    {
        _FogColor("Fog Color", Color) = (0.72, 0.78, 0.84, 1)
        _FogBottom("Fog Bottom Height", Float) = 0
        _FogTop("Fog Top Height", Float) = 20
        _FogDensity("Fog Density", Range(0.001, 1)) = 0.08
        _SkyBlendAngle("Sky Blend Angle", Range(0.01, 0.5)) = 0.15
        _SkyFogStrength("Sky Fog Strength", Range(0, 1)) = 0.85
    }

    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" }

        Pass
        {
            Name "HeightFog"
            ZWrite Off
            ZTest Always
            Cull Off

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"
            #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _FogColor;
                float _FogBottom;
                float _FogTop;
                float _FogDensity;
                float _SkyBlendAngle;
                float _SkyFogStrength;
            CBUFFER_END

            float CalculateFogPath(float3 rayDirection, float maxDistance)
            {
                float cameraY = _WorldSpaceCameraPos.y;
                float directionY = rayDirection.y;

                if (abs(directionY) < 0.0001)
                {
                    if (cameraY >= _FogBottom && cameraY <= _FogTop)
                        return maxDistance;

                    return 0.0;
                }

                float bottomIntersection = (_FogBottom - cameraY) / directionY;
                float topIntersection = (_FogTop - cameraY) / directionY;

                float entry = max(min(bottomIntersection, topIntersection), 0.0);
                float exit = min(max(bottomIntersection, topIntersection), maxDistance);

                return max(exit - entry, 0.0);
            }

            half4 Frag(Varyings input) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);

                float2 uv = input.texcoord;
                half4 sceneColor = SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, uv);

                float rawDepth = SampleSceneDepth(uv);
                bool isSky;

                #if UNITY_REVERSED_Z
                    isSky = rawDepth <= 0.0001;
                    float depthNDC = rawDepth;
                    float farDepth = 0.0001;
                #else
                    isSky = rawDepth >= 0.9999;
                    float depthNDC = lerp(UNITY_NEAR_CLIP_VALUE, 1.0, rawDepth);
                    float farDepth = lerp(UNITY_NEAR_CLIP_VALUE, 1.0, 0.9999);
                #endif

                float3 cameraPosition = _WorldSpaceCameraPos;
                float3 worldPosition;

                if (isSky)
                    worldPosition = ComputeWorldSpacePosition(uv, farDepth, UNITY_MATRIX_I_VP);
                else
                    worldPosition = ComputeWorldSpacePosition(uv, depthNDC, UNITY_MATRIX_I_VP);

                float3 rayDirection = normalize(worldPosition - cameraPosition);
                float maxDistance = isSky ? 100000.0 : distance(cameraPosition, worldPosition);

                float fogPath = CalculateFogPath(rayDirection, maxDistance);
                float fogAmount = 1.0 - exp(-_FogDensity * fogPath);

                if (isSky)
                {
                    float horizonBlend = 1.0 - smoothstep(0.0, _SkyBlendAngle, max(rayDirection.y, 0.0));
                    fogAmount = max(fogAmount, horizonBlend * _SkyFogStrength);
                }

                fogAmount = saturate(fogAmount);

                return half4(lerp(sceneColor.rgb, _FogColor.rgb, fogAmount), sceneColor.a);
            }
            ENDHLSL
        }
    }
}