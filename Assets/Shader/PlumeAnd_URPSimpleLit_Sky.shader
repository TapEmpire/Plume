Shader "PlumeAnd/URPSimpleLit_Sky"
{
    Properties
    {
        _Color ("Color", Vector) = (0.745283,0.745283,0.745283,0)
        _Color_1 ("Color_1", Vector) = (0.745283,0.745283,0.745283,0)
        _Metallic ("_Metallic", Float) = 0
        _Metallic_1 ("_Metallic_1", Float) = 0
        _Smoothness ("_Smoothness", Float) = 0
        _Smoothness_1 ("_Smoothness_1", Float) = 0
        _Emission ("_Emission", Vector) = (0,0,0,0)
        _Emission_1 ("_Emission_1", Vector) = (0,0,0,0)
        _worldpoint ("_worldpoint", Vector) = (0,0,0,0)
        _emissionscale ("_emissionscale", Float) = 1
        [NoScaleOffset] _tsurface ("_tsurface", 2D) = "white" {}
    }

    SubShader
    {
        Tags
        {
            "RenderType" = "Opaque"
            "RenderPipeline" = "UniversalPipeline"
            "Queue" = "Geometry"
            "IgnoreProjector" = "True"
        }
        LOD 100

        // =====================================================================
        //  Pass 0 - ForwardLit  (sky/background: ambient + main light only)
        // =====================================================================
        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }

            Blend One Zero
            ZTest LEqual
            ZWrite On
            Cull Back
            ColorMask RGBA

            HLSLPROGRAM
            #pragma target 2.0
            #pragma vertex vert
            #pragma fragment frag

            // Standard pipeline keywords for variant parity. The sky fragment uses
            // only the main light + SH probe, so none of these change its output;
            // they are present so the shipped variant set is reproduced.
            #pragma multi_compile _ _CLUSTER_LIGHT_LOOP
            #pragma multi_compile _ LIGHTMAP_SHADOW_MIXING
            #pragma multi_compile _ SHADOWS_SHADOWMASK

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _Color;
                float4 _Color_1;
                float  _Metallic;     // declared by material; unused by the shader
                float  _Metallic_1;   // declared by material; unused by the shader
                float  _Smoothness;   // declared by material; unused by the shader
                float  _Smoothness_1; // declared by material; unused by the shader
                float4 _Emission;
                float4 _Emission_1;
                float4 _worldpoint;
                float  _emissionscale;
            CBUFFER_END

            // Present for property/identity parity with the model shader; the sky
            // fragment does not sample it.
            TEXTURE2D(_tsurface); SAMPLER(sampler_tsurface);

            static const float3 kLuma = float3(0.212599993, 0.715200007, 0.0722000003);

            // Full L0+L1+L2 SH, matching Unity SampleSH9 but WITHOUT the max(0) clamp.
            half3 EvaluateSH_NoClamp(float3 N)
            {
                float3 x1, x2, x3;
                float4 nv = float4(N, 1.0);
                x1.r = dot(unity_SHAr, nv);
                x1.g = dot(unity_SHAg, nv);
                x1.b = dot(unity_SHAb, nv);
                float4 vB = N.xyzz * N.yzzx;
                x2.r = dot(unity_SHBr, vB);
                x2.g = dot(unity_SHBg, vB);
                x2.b = dot(unity_SHBb, vB);
                float vC = N.x * N.x - N.y * N.y;
                x3 = unity_SHC.rgb * vC;
                return half3(x1 + x2 + x3);
            }

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS   : NORMAL;
                float4 color      : COLOR;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float3 normalWS   : TEXCOORD1;
                float4 color      : COLOR0;
            };

            Varyings vert (Attributes input)
            {
                Varyings o = (Varyings)0;
                float3 positionWS = TransformObjectToWorld(input.positionOS.xyz);
                o.positionCS = TransformWorldToHClip(positionWS);
                o.positionWS = positionWS;
                o.normalWS   = TransformObjectToWorldNormal(input.normalOS); // normalized
                o.color      = input.color;
                return o;
            }

            half4 frag (Varyings i) : SV_TARGET
            {
                float4 vcolor = i.color;
                float3 N = normalize(i.normalWS);

                // Ambient probe (no clamp) + tone-shaped main light.
                float3 sh = EvaluateSH_NoClamp(N);
                float NdotL = saturate(dot(N, _MainLightPosition.xyz));
                float3 mainColRaw = _MainLightColor.rgb;
                float3 mainColShaped = mainColRaw * (1.5 / (0.666666687 * mainColRaw + 1.0));
                float3 lighting = mainColShaped * NdotL + sh;

                // Paint-reveal mask (same as the model shader).
                float paint = saturate((_worldpoint.w - distance(i.positionWS, _worldpoint.xyz)) * 1000.0);

                // Emission (paint-reveal blended), dimmed by vertex-colour red.
                float3 emissionLerp = lerp(_Emission.xyz, _Emission_1.xyz, paint);
                float emScale = 1.0 - 0.35 * (vcolor.x * vcolor.x + 0.3);
                float3 emission = emScale * emissionLerp;

                float3 top = lighting + emission * _emissionscale;

                // Two-surface albedo blend + the sky's custom saturation stylization.
                float3 a = lerp(_Color.xyz, _Color_1.xyz, paint);
                float g1 = a.z - a.y;
                float lum = dot(a, kLuma);
                float3 sb15  = (a - lum) * 1.5  + lum; // boosted saturation
                float3 sb005 = (a - lum) * 0.05 + lum; // near-grey
                float3 P = sb005 + (sb15 - abs(g1));
                float3 Q = (vcolor.x * vcolor.x) * (a - 0.75 * sb15) + 0.75 * sb15;
                float3 finalAlbedo = Q + (vcolor.z * vcolor.z * 0.75) * (P - Q);

                float3 col = top * finalAlbedo;
                return half4(col, 1.0);
            }
            ENDHLSL
        }

        // =====================================================================
        //  Pass 1 - ShadowCaster  (standard URP depth-only shadow output)
        // =====================================================================
        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode" = "ShadowCaster" }

            ZTest LEqual
            ZWrite On
            Cull Back
            ColorMask 0

            HLSLPROGRAM
            #pragma target 2.0
            #pragma vertex ShadowVert
            #pragma fragment ShadowFrag
            #pragma multi_compile_vertex _ _CASTING_PUNCTUAL_LIGHT_SHADOW

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"

            // Same UnityPerMaterial layout as the ForwardLit pass, for SRP Batcher
            // compatibility (unused in this pass).
            CBUFFER_START(UnityPerMaterial)
                float4 _Color;
                float4 _Color_1;
                float  _Metallic;
                float  _Metallic_1;
                float  _Smoothness;
                float  _Smoothness_1;
                float4 _Emission;
                float4 _Emission_1;
                float4 _worldpoint;
                float  _emissionscale;
            CBUFFER_END

            float3 _LightDirection;
            float3 _LightPosition;

            struct Attributes { float4 positionOS : POSITION; float3 normalOS : NORMAL; };
            struct Varyings   { float4 positionCS : SV_POSITION; };

            Varyings ShadowVert (Attributes input)
            {
                Varyings o;
                float3 positionWS = TransformObjectToWorld(input.positionOS.xyz);
                float3 normalWS   = TransformObjectToWorldNormal(input.normalOS);
            #if _CASTING_PUNCTUAL_LIGHT_SHADOW
                float3 lightDirectionWS = normalize(_LightPosition - positionWS);
            #else
                float3 lightDirectionWS = _LightDirection;
            #endif
                float4 positionCS = TransformWorldToHClip(ApplyShadowBias(positionWS, normalWS, lightDirectionWS));
                o.positionCS = ApplyShadowClamping(positionCS);
                return o;
            }

            half4 ShadowFrag (Varyings input) : SV_TARGET
            {
                return 0;
            }
            ENDHLSL
        }
    }

    Fallback "Hidden/Universal Render Pipeline/FallbackError"
}
