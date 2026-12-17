// CTIS level palette input. Mirrors URP SimpleLitInput so the stock SimpleLit forward/meta/shadow passes
// can be reused, and adds the palette/cutaway properties. Every pass includes this file, so the
// UnityPerMaterial layout is identical across passes (SRP Batcher compatible).
#ifndef UNIVERSAL_SIMPLE_LIT_INPUT_INCLUDED
#define UNIVERSAL_SIMPLE_LIT_INPUT_INCLUDED
#define CTIS_LEVEL_INPUT_INCLUDED

#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/SurfaceInput.hlsl"
#include "Packages/com.unity.render-pipelines.core/ShaderLibrary/DebugMipmapStreamingMacros.hlsl"
#include "Packages/com.unity.render-pipelines.universal/Shaders/Utils/SurfaceType.hlsl"

CBUFFER_START(UnityPerMaterial)
    float4 _BaseMap_ST;
    float4 _BaseMap_TexelSize;
    half4 _BaseColor;
    half4 _SpecColor;
    half4 _EmissionColor;
    half _Cutoff;
    half _TopLighten;      // multiplier for faces with normal.y > ~0.9 (wall tops)
    half _BaseDarkAmount;  // 0..1 darkening at the wall foot
    half _BaseDarkHeight;  // metres above _FloorY where darkening fades out
    half _FloorY;
    half _Cutaway;         // 1 = this material takes part in the player cutaway
    half _CutMinHeight;    // keep this much of the wall foot as an outline
    UNITY_TEXTURE_STREAMING_DEBUG_VARS;
CBUFFER_END

// Globals written by LevelCutawayFeeder on the local camera only (not per material).
float4 _CTIS_PlayerPos[4];
float _CTIS_PlayerCount;
float _CTIS_CutRadius;
float _CTIS_CutSoftness;
float _CTIS_CutStrength;
float _CTIS_CutDepthBias;

static float3 g_ctisPosWS;
static half3 g_ctisNormalWS;

static const float k_ctisBayer4[16] = { 0, 8, 2, 10, 12, 4, 14, 6, 3, 11, 1, 9, 15, 7, 13, 5 };

// Dithered cutaway: discards wall pixels that sit between the camera and any of the 4 players.
void CTISCutaway(float3 positionWS, float4 positionCS)
{
    if (_Cutaway < 0.5 || _CTIS_CutRadius <= 0.0 || positionWS.y < _FloorY + _CutMinHeight) return;
    float3 fragV = TransformWorldToView(positionWS);
    float cut = 0.0;
    int count = (int)_CTIS_PlayerCount;
    for (int i = 0; i < 4; i++)
    {
        if (i >= count) break;
        float3 pV = TransformWorldToView(_CTIS_PlayerPos[i].xyz);
        float dist = length(fragV.xy - pV.xy);
        float inFront = step(pV.z + _CTIS_CutDepthBias, fragV.z); // view space looks down -Z
        float m = saturate((_CTIS_CutRadius - dist) / max(_CTIS_CutSoftness, 1e-3)) * inFront;
        cut = max(cut, m);
    }
    uint2 q = (uint2)positionCS.xy % 4;
    float threshold = (k_ctisBayer4[q.y * 4 + q.x] + 0.5) / 16.0;
    clip(threshold - cut * _CTIS_CutStrength);
}

half4 SampleSpecularSmoothness(float2 uv, half alpha, half4 specColor, TEXTURE2D_PARAM(specMap, sampler_specMap))
{
    return half4(0, 0, 0, 1); // flat low-poly look: no specular
}

inline void InitializeSimpleLitSurfaceData(float2 uv, out SurfaceData outSurfaceData)
{
    outSurfaceData = (SurfaceData)0;
    half3 col = _BaseColor.rgb;
    half top = smoothstep(0.85, 0.95, g_ctisNormalWS.y);
    col = lerp(col, saturate(col * _TopLighten), top);
    half h = saturate((g_ctisPosWS.y - _FloorY) / max(_BaseDarkHeight, 1e-3));
    col *= lerp(1.0 - _BaseDarkAmount, 1.0, h);
    outSurfaceData.albedo = col;
    outSurfaceData.alpha = 1.0;
    outSurfaceData.specular = 0;
    outSurfaceData.smoothness = 0;
    outSurfaceData.normalTS = half3(0, 0, 1);
    outSurfaceData.occlusion = 1.0;
    outSurfaceData.emission = 0;
}

#endif
