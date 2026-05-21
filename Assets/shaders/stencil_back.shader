HEADER
{
    Description = "Clears stencil bit 0 written by the stencil mask shader.";
}

FEATURES
{
#include "common/features.hlsl"
}

MODES
{
    VrForward();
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

#define S_UV2 1
#define CUSTOM_MATERIAL_INPUTS
}

struct VertexInput
{
#include "common/vertexinput.hlsl"
};

struct PixelInput
{
#include "common/pixelinput.hlsl"
    float3 vPositionOs : TEXCOORD14;
};

VS
{
#include "common/vertex.hlsl"

    PixelInput MainVs(VertexInput v)
    {
        PixelInput i = ProcessVertex(v);
        i.vPositionOs = v.vPositionOs.xyz;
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

    RenderState(BlendEnable, true);
    RenderState(SrcBlend, ZERO);
    RenderState(DstBlend, ONE);
    RenderState(CullMode, FRONT); // back faces only
    RenderState(DepthEnable, true);
    RenderState(DepthWriteEnable, false);
    RenderState(DepthFunc, GREATER_EQUAL);

    RenderState(StencilEnable, true);
    RenderState(StencilFunc, ALWAYS);
    RenderState(StencilPassOp, REPLACE);
    RenderState(StencilRef, 0);
    RenderState(StencilWriteMask, 1);

    PixelOutput MainPs(PixelInput i)
    {
        PixelOutput o;
        o.vColor = float4(0, 0, 0, 0);
        return o;
    }
}
