Shader "CTIS/TwoToneWall_URP"
{
    Properties
    {
        _LowerColor("Lower Sage Green (0.0-0.9m)", Color) = (0.541, 0.600, 0.565, 1.0)
        _UpperColor("Upper Off-White (0.9-2.0m)", Color) = (0.949, 0.949, 0.941, 1.0)
        _SkirtColor("Baseboard Skirting Color", Color) = (0.890, 0.895, 0.880, 1.0)
        _FloorY("Floor World Y", Float) = 0.0
        _SkirtHeight("Skirting Height (m)", Float) = 0.065
        _SplitHeight("Two-Tone Split Height (m)", Float) = 0.90
        _SmoothnessLower("Lower Smoothness", Range(0.0, 1.0)) = 0.16
        _SmoothnessUpper("Upper Smoothness", Range(0.0, 1.0)) = 0.11
        _Metallic("Metallic", Range(0.0, 1.0)) = 0.0
    }

    SubShader
    {
        Tags
        {
            "RenderType" = "Opaque"
            "RenderPipeline" = "UniversalPipeline"
            "UniversalMaterialType" = "Lit"
            "Queue" = "Geometry"
        }
        LOD 300

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }

            ZWrite On
            Cull Back

            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex Vert
            #pragma fragment Frag

            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile _ _ADDITIONAL_LIGHTS_VERTEX _ADDITIONAL_LIGHTS
            #pragma multi_compile _ EVALUATE_SH_MIXED EVALUATE_SH_VERTEX
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
            #pragma multi_compile_fragment _ _REFLECTION_PROBE_BLENDING
            #pragma multi_compile_fragment _ _REFLECTION_PROBE_BOX_PROJECTION
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #pragma multi_compile_fragment _ _SCREEN_SPACE_OCCLUSION
            #pragma multi_compile _ _LIGHT_LAYERS
            #pragma multi_compile _ _CLUSTER_LIGHT_LOOP
            #pragma multi_compile _ LIGHTMAP_ON
            #pragma multi_compile _ DYNAMICLIGHTMAP_ON
            #pragma multi_compile_fog
            #pragma multi_compile_instancing

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _LowerColor;
                half4 _UpperColor;
                half4 _SkirtColor;
                float _FloorY;
                float _SkirtHeight;
                float _SplitHeight;
                half _SmoothnessLower;
                half _SmoothnessUpper;
                half _Metallic;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS   : NORMAL;
                float2 texcoord   : TEXCOORD0;
                float2 staticLightmapUV : TEXCOORD1;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float3 normalWS   : TEXCOORD1;
                DECLARE_LIGHTMAP_OR_SH(staticLightmapUV, vertexSH, 2);
                half4 fogFactorAndVertexLight : TEXCOORD3;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            float Hash21(float2 p)
            {
                p = frac(p * float2(123.34, 456.21));
                p += dot(p, p + 45.32);
                return frac(p.x * p.y);
            }

            Varyings Vert(Attributes input)
            {
                Varyings output = (Varyings)0;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_TRANSFER_INSTANCE_ID(input, output);

                VertexPositionInputs posInputs = GetVertexPositionInputs(input.positionOS.xyz);
                VertexNormalInputs normInputs = GetVertexNormalInputs(input.normalOS);

                output.positionCS = posInputs.positionCS;
                output.positionWS = posInputs.positionWS;
                output.normalWS = normInputs.normalWS;

                OUTPUT_LIGHTMAP_UV(input.staticLightmapUV, unity_LightmapST, output.staticLightmapUV);
                OUTPUT_SH(output.normalWS, output.vertexSH);

                half3 vertexLight = VertexLighting(posInputs.positionWS, normInputs.normalWS);
                half fogFactor = ComputeFogFactor(posInputs.positionCS.z);
                output.fogFactorAndVertexLight = half4(fogFactor, vertexLight);
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(input);

                float relY = input.positionWS.y - _FloorY;
                if (relY < -0.02)
                {
                    relY = relY + 2.0;
                }

                float3 nWS = normalize(input.normalWS);
                float isTopCap = step(0.85, abs(nWS.y));

                float tSkirt = smoothstep(_SkirtHeight - 0.004, _SkirtHeight + 0.004, relY);
                float tSplit = smoothstep(_SplitHeight - 0.005, _SplitHeight + 0.005, relY);

                half3 wallCol = lerp(_SkirtColor.rgb, _LowerColor.rgb, tSkirt);
                wallCol = lerp(wallCol, _UpperColor.rgb, tSplit);

                float skirtGroove = 1.0 - 0.14 * exp(-pow((relY - _SkirtHeight) / 0.006, 2.0));
                float floorAO = lerp(0.88, 1.0, saturate(relY / 0.18));
                float ceilingAO = lerp(1.0, 0.92, saturate((relY - 1.82) / 0.18));

                float2 wallUV = abs(nWS.x) > 0.5 ? input.positionWS.zy : input.positionWS.xy;
                float grain = (Hash21(floor(wallUV * 85.0)) - 0.5) * 0.018;

                wallCol = saturate((wallCol + grain) * skirtGroove * lerp(floorAO * ceilingAO, 1.0, isTopCap));
                half smoothness = lerp(0.28, lerp(_SmoothnessLower, _SmoothnessUpper, tSplit), tSkirt);

                InputData inputData = (InputData)0;
                inputData.positionWS = input.positionWS;
                inputData.normalWS = nWS;
                inputData.viewDirectionWS = GetWorldSpaceNormalizeViewDir(input.positionWS);
                inputData.shadowCoord = TransformWorldToShadowCoord(input.positionWS);
                inputData.fogCoord = InitializeInputDataFog(float4(input.positionWS, 1.0), input.fogFactorAndVertexLight.x);
                inputData.vertexLighting = input.fogFactorAndVertexLight.yzw;
                inputData.bakedGI = SAMPLE_GI(input.staticLightmapUV, input.vertexSH, nWS);
                inputData.normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(input.positionCS);
                inputData.shadowMask = SAMPLE_SHADOWMASK(input.staticLightmapUV);

                SurfaceData surfaceData = (SurfaceData)0;
                surfaceData.albedo = wallCol;
                surfaceData.metallic = _Metallic;
                surfaceData.specular = half3(0, 0, 0);
                surfaceData.smoothness = smoothness;
                surfaceData.normalTS = half3(0, 0, 1);
                surfaceData.occlusion = 1.0;
                surfaceData.alpha = 1.0;

                half4 color = UniversalFragmentPBR(inputData, surfaceData);
                color.rgb = MixFog(color.rgb, inputData.fogCoord);
                return color;
            }
            ENDHLSL
        }

        UsePass "Universal Render Pipeline/Lit/ShadowCaster"
        UsePass "Universal Render Pipeline/Lit/DepthOnly"
        UsePass "Universal Render Pipeline/Lit/DepthNormals"
    }
    FallBack "Universal Render Pipeline/Simple Lit"
}