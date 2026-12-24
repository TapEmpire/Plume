Shader "PlumeAnd/URPSimpleLit"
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
        //  Pass 0 - ForwardLit  (custom stylized surface + paint-reveal blend)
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

            // Universal Pipeline keywords (standard set; the shipped variants are
            // all pipeline keywords). The only one that changes this shader's code
            // is _CLUSTER_LIGHT_LOOP (switches the additional-light iteration). The
            // rest are inert here because the custom lighting does not call URP's
            // main-light shadow / cookie / lightmap paths.
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile _ _CLUSTER_LIGHT_LOOP
            #pragma multi_compile_fragment _ _SHADOWS_SOFT
            #pragma multi_compile_fragment _ _LIGHT_COOKIES
            #pragma multi_compile _ LIGHTMAP_SHADOW_MIXING
            #pragma multi_compile _ SHADOWS_SHADOWMASK

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _Color;
                float4 _Color_1;
                float  _Metallic;    // declared by material; unused by the shader
                float  _Metallic_1;  // declared by material; unused by the shader
                float  _Smoothness;  // declared by material; unused by the shader
                float  _Smoothness_1;// declared by material; unused by the shader
                float4 _Emission;
                float4 _Emission_1;
                float4 _worldpoint;
                float  _emissionscale;
            CBUFFER_END

            TEXTURE2D(_tsurface);        SAMPLER(sampler_tsurface);

            // Custom globals set from game script (NOT material properties):
            //   _CustomShadowMap    : the game's projected sun-shadow depth map
            //   _CustomShadowMatrix : world -> shadow-clip matrix for that map
            // If the game never sets them, the default white texture yields depth
            // 1.0 everywhere -> fully lit (no shadow), a safe fallback.
            TEXTURE2D(_CustomShadowMap); SAMPLER(sampler_CustomShadowMap);
            float4x4 _CustomShadowMatrix;

            static const float3 kLuma = float3(0.212599993, 0.715200007, 0.0722000003);

            // Full L0+L1+L2 SH, matching Unity SampleSH9 but WITHOUT the max(0)
            // clamp (the shipped shader does not clamp the probe result).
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
                half3  sh         : TEXCOORD2;
                float2 uvTri      : TEXCOORD3;
                float4 color      : COLOR0;
            };

            Varyings vert (Attributes input)
            {
                Varyings o = (Varyings)0;

                float3 positionWS = TransformObjectToWorld(input.positionOS.xyz);
                float3 normalWS   = TransformObjectToWorldNormal(input.normalOS); // normalized

                o.positionCS = TransformWorldToHClip(positionWS);
                o.positionWS = positionWS;
                o.normalWS   = normalWS;

                // Sharp (n^64) triplanar blend weights, normalized to sum ~1.
                float3 a = normalWS * normalWS; // n^2
                a = a * a;                       // n^4
                a = a * a;                       // n^8
                a = a * a;                       // n^16
                a = a * a;                       // n^32
                float wx = a.x * a.x;            // nx^64
                float wy = a.y * a.y;            // ny^64
                float wz = a.z * a.z;            // nz^64
                float wsum3 = (wy + wx) + wz;
                float3 wgt = float3(wx, wy, wz) / wsum3;
                float weightSum = (wgt.y + wgt.x) + wgt.z; // ~1.0

                // World-space triplanar projection UV for _tsurface.
                o.uvTri.x = positionWS.x * wgt.z + positionWS.x * wgt.y + positionWS.z * wgt.x;
                o.uvTri.y = positionWS.y * wgt.z + positionWS.z * wgt.y + positionWS.y * wgt.x;

                o.sh = EvaluateSH_NoClamp(normalWS);

                // Vertex colour, with .z repurposed to carry the triplanar weight sum
                // (exactly as the shipped vertex stage did).
                o.color = float4(input.color.x, input.color.y, weightSum, input.color.w);
                return o;
            }

            half4 frag (Varyings i) : SV_TARGET
            {
                float3 positionWS = i.positionWS;
                float4 vcolor = i.color;

                // Camera-distance fade factor (0 near .. 1 beyond ~5.5 units).
                float3 camToPos = _WorldSpaceCameraPos.xyz - positionWS;
                float distFactor = min(dot(camToPos, camToPos) * 0.0333333351, 1.0);

                // Raw view vector (unnormalized under perspective), orthographic-aware.
                // Matches URP GetWorldSpaceViewDir: perspective -> camPos-pos, ortho -> V row 2.
                float3 viewVecRaw = (unity_OrthoParams.w == 0.0) ? camToPos : UNITY_MATRIX_V[2].xyz;

                // Paint-reveal mask: 1 inside _worldpoint radius, 0 outside (sharp edge).
                float paint = saturate((_worldpoint.w - distance(positionWS, _worldpoint.xyz)) * 1000.0);

                // Vertex-colour driven AO-like term, lerped by camera distance.
                float t0 = vcolor.x * 0.7 + 0.3;
                float t1 = vcolor.x * 0.3 + 0.7;
                float aoTerm = distFactor * ((t1 * t1) * (t1 * t1) - t0) + t0;

                // Specular mask from vertex-colour green.
                float specMask = saturate(pow(vcolor.y, 2.2) - 0.5);

                // Triplanar surface texture, lifted by (1 - weightSum) (~0).
                float3 surfTex = SAMPLE_TEXTURE2D(_tsurface, sampler_tsurface, i.uvTri).xyz;
                float3 surf = saturate((1.0 - vcolor.z) + surfTex);

                float specBias = specMask * specMask - 0.001;

                // Two-surface base-colour blend (paint reveal) scaled by the AO term.
                float3 baseColor = aoTerm * lerp(_Color.xyz, _Color_1.xyz, paint);

                // Albedo = saturation-adjusted (baseColor * surf^2) + a specular lift.
                float3 surf2 = surf * surf;
                float3 bc2 = baseColor * surf2;
                float bcLuma = dot(bc2, kLuma);
                float3 albedo = (specBias * 7.0 + 1.0) * (bc2 - bcLuma) + bcLuma;
                albedo = specMask * 0.25 + albedo;

                // Emission (paint-reveal blended), dimmed by the AO term.
                float3 emission = (1.0 - aoTerm * 0.5) * lerp(_Emission.xyz, _Emission_1.xyz, paint);

                // Normalized shading normal.
                float3 nrm = normalize(i.normalWS);

                // ---- Custom projected shadow map : 5x5 rotated PCF ------------
                // Per-pixel kernel rotation hash. The shipped vertex stage left the
                // world-position .w unwritten and it fed only this hash; reconstructed
                // with that term = 0 (affects only the sub-pixel noise orientation).
                float2 jxy;
                jxy.x = 0.5 * positionWS.x;
                jxy.y = 0.5 * (positionWS.y * _ProjectionParams.x);
                float3 pseudoWS = TransformObjectToWorld(float3(jxy.x, jxy.y, positionWS.z));
                float2 pseudoClip = TransformWorldToHClip(pseudoWS).xy;
                float seed = dot(pseudoClip, float2(0.0671105608, 0.00583714992));
                seed = frac(seed);
                seed = frac(seed * 52.9829178);
                float ang = seed * 6.28318501;
                float cosA = cos(ang);
                float sinA = sin(ang);

                float4 shadowClip = mul(_CustomShadowMatrix, float4(positionWS, 1.0));
                float3 shadowNDC = shadowClip.xyz / shadowClip.w;
                float2 shadowUV = float2(shadowNDC.x * 0.5 + 0.5, 1.0 - (shadowNDC.y * 0.5 + 0.5));
                float fragShadowDepth = shadowNDC.z;

                float litCount = 0.0;
                [unroll] for (int yy = -2; yy <= 2; yy++)
                {
                    [unroll] for (int xx = -2; xx <= 2; xx++)
                    {
                        float2 off = float2(xx, yy) * 0.001953125; // 1/512
                        float2 roff;
                        roff.x = off.y * cosA - off.x * sinA;
                        roff.y = off.x * cosA + off.y * sinA;
                        float d = SAMPLE_TEXTURE2D(_CustomShadowMap, sampler_CustomShadowMap, shadowUV + roff).x;
                        litCount += (d + 0.002 >= fragShadowDepth) ? 1.0 : 0.0;
                    }
                }
                float shadowLit = litCount * 0.04;                   // /25
                float shadowBase = distFactor * -0.3 + 0.3;          // 0.3*(1-distFactor)
                float shadow = shadowLit * ((-shadowBase) + 1.0) + shadowBase; // lerp(base,1,lit)

                // ---- Main light (custom tone-shaped colour + stylized spec) ---
                float3 mainDir = _MainLightPosition.xyz;
                float3 mainColRaw = _MainLightColor.rgb;
                float3 mainColShaped = mainColRaw * (5.0 / (0.2 * mainColRaw + 5.0));

                float NdotL = saturate(dot(nrm, mainDir));
                float3 mainDiffuse = NdotL * mainColShaped;

                float specAtten = saturate(specBias * 10.0 + aoTerm);
                float specPower = specAtten * 40.0;
                float3 surf5 = surf * surf2 * surf2; // surf^5

                float3 Hm = normalize(viewVecRaw + mainDir);
                float NdotHm = max(dot(nrm, Hm), 0.0);
                float3 specMain = surf5 * mainColShaped * pow(NdotHm, specPower);
                specMain = specMain * specAtten * shadow * 0.04;

                // ---- Additional (clustered) punctual lights -------------------
                float3 addDiffuse = float3(0.0, 0.0, 0.0);
                float3 addSpec    = float3(0.0, 0.0, 0.0);

                InputData inputData = (InputData)0;
                inputData.positionWS = positionWS;
                inputData.normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(i.positionCS);

                // Additional-light shadows are not in the shipped variant set and this
                // shader never reads light.shadowAttenuation, so a fully-unoccluded mask
                // is correct. The 3-arg GetAdditionalLight is used so that, under
                // _LIGHT_COOKIES, light.color is cookie-modulated (as the shipped
                // cookie variants do); without that keyword it returns the raw colour.
                half4 shadowMask = half4(1.0, 1.0, 1.0, 1.0);

                uint addLightCount = GetAdditionalLightsCount();
                LIGHT_LOOP_BEGIN(addLightCount)
                    Light light = GetAdditionalLight(lightIndex, positionWS, shadowMask);
                    float  atten = light.distanceAttenuation; // distance * spot, URP-exact
                    float3 Lcol  = light.color;                // cookie-modulated under _LIGHT_COOKIES
                    float3 Ldir  = light.direction;

                    float shapedAtten = atten * (5.0 / (0.2 * atten + 5.0));

                    float nl = saturate(dot(nrm, Ldir));
                    addDiffuse += (nl * Lcol) * shapedAtten;

                    float3 Ha = normalize(Ldir + viewVecRaw);
                    float NdotHa = max(dot(nrm, Ha), 0.0);
                    float3 s = (surf5 * Lcol) * pow(NdotHa, specPower);
                    s = s * specAtten * shapedAtten;
                    addSpec += s * 0.04;
                LIGHT_LOOP_END

                // ---- Combine --------------------------------------------------
                float3 diffuseLight = (mainDiffuse * shadow + i.sh + addDiffuse) * 0.96;

                float albLuma = dot(albedo, kLuma);
                float3 albBoost = (albedo - albLuma) * 3.0 + albLuma;   // x3 saturation
                float3 albedoFinal = lerp(albedo, albBoost, saturate(1.0 - aoTerm));

                float3 col = albedoFinal * diffuseLight + specMain + addSpec + emission * _emissionscale;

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

            // Set by UnityEngine.Rendering.Universal.ShadowUtils during shadow render.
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
