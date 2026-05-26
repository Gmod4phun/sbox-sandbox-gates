HEADER
{
    Description = "";
}

FEATURES
{
#include "common/features.hlsl"
}

MODES
{
    Forward();
    Depth();
}

COMMON
{
#ifndef S_ALPHA_TEST
#define S_ALPHA_TEST 0
#endif
#ifndef S_TRANSLUCENT
#define S_TRANSLUCENT 0
#endif

#include "common/shared.hlsl"
#include "procedural.hlsl"

#define S_UV2 1
#define CUSTOM_MATERIAL_INPUTS
}

struct VertexInput
{
#include "common/vertexinput.hlsl"
    float4 vColor : COLOR0 < Semantic(Color);
    > ;
};

struct PixelInput
{
#include "common/pixelinput.hlsl"
    float3 vPositionOs : TEXCOORD14;
    float3 vNormalOs : TEXCOORD15;
    float4 vTangentUOs_flTangentVSign : TANGENT < Semantic(TangentU_SignV);
    > ;
    float4 vColor : COLOR0;
};

VS
{
#include "common/vertex.hlsl"

    PixelInput MainVs(VertexInput v)
    {
        PixelInput i = ProcessVertex(v);
        i.vPositionOs = v.vPositionOs.xyz;
        i.vColor = v.vColor;

        VS_DecodeObjectSpaceNormalAndTangent(v, i.vNormalOs, i.vTangentUOs_flTangentVSign);

        return FinalizeVertex(i);
    }
}

PS
{
#define STENCIL_ALREADY_SET
#define BLEND_MODE_ALREADY_SET
#define DEPTH_STATE_ALREADY_SET
#define CULL_MODE_ALREADY_SET

#include "common/pixel.hlsl"

    // World-space clip plane
    float3 g_vClipPlaneNormal < Default3(0, 0, 1);
    > ;
    float3 g_vClipPlanePoint < Default3(0, 0, 0);
    > ;

    // Write nothing to color buffer; only update stencil
    RenderState(BlendEnable, true);
    RenderState(SrcBlend, ZERO);
    RenderState(DstBlend, ONE);

    RenderState(CullMode, NONE);

    RenderState(DepthEnable, true);
    RenderState(DepthFunc, GREATER_EQUAL);
    RenderState(DepthWriteEnable, true);

    RenderState(StencilEnable, true);
    RenderState(StencilFunc, ALWAYS);
    RenderState(StencilPassOp, KEEP);
    RenderState(BackStencilFunc, ALWAYS);
    RenderState(BackStencilPassOp, KEEP);
    // RenderState(StencilRef, 1);
    // RenderState(StencilWriteMask, 1);

    PixelOutput MainPs(PixelInput i)
    {
        PixelOutput o;

        float3 vWorldPos = i.vPositionWithOffsetWs.xyz + g_vHighPrecisionLightingOffsetWs.xyz;
        float dist = dot(vWorldPos - g_vClipPlanePoint, g_vClipPlaneNormal);
        clip(dist);

        float time = g_flTime;

        float sinTime = sin(time * 2) * 0.15 + 0.5;

        clip(-dist + sinTime);

        o.vColor = float4(0, 0.5, 1, 1);
        return o;
    }
}
