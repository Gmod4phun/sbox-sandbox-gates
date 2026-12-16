// stencil_clear: a standalone module, the whole shader for Borealis.Vulkan (docs/reference/borealis-standalone-modules.md).
// HEADER: Description = "Clears stencil bit 0 written by the stencil mask shader.";

#include "sbox/pass.slangh"

Mode( Forward );
Mode( Depth );
#include "common/features.hlsl"

#ifndef S_ALPHA_TEST
#define S_ALPHA_TEST 0
#endif
#ifndef S_TRANSLUCENT
#define S_TRANSLUCENT 0
#endif

#include "common/shared.hlsl"

#define S_UV2 1
#define CUSTOM_MATERIAL_INPUTS

struct VertexInput
{
#include "common/vertexinput.hlsl"
};

struct PixelInput
{
#include "common/pixelinput.hlsl"
    float3 vPositionOs : TEXCOORD14;
};

#if ( PROGRAM == VFX_PROGRAM_VS )
#include "common/vertex.hlsl"

    [shader( "vertex" )] PixelInput MainVs(VertexInput v)
    {
        PixelInput i = ProcessVertex(v);
        i.vPositionOs = v.vPositionOs.xyz;
        return FinalizeVertex(i);
    }

#endif // VS

#if ( PROGRAM == VFX_PROGRAM_PS )
#define STENCIL_ALREADY_SET
#define BLEND_MODE_ALREADY_SET
#define DEPTH_STATE_ALREADY_SET
#define CULL_MODE_ALREADY_SET

#include "common/pixel.hlsl"
    // Write nothing to color buffer
    RenderState(BlendEnable, true);
    RenderState(SrcBlend, ZERO);
    RenderState(DstBlend, ONE);

    RenderState(CullMode, NONE);

    RenderState(DepthEnable, true);
    RenderState(DepthFunc, GREATER_EQUAL);
    RenderState(DepthWriteEnable, false);

    // Only clear pixels where stencil=1 was written (NOT_EQUAL against 0 = fires where stencil != 0)
    RenderState(StencilEnable, true);
    RenderState(StencilFunc, NOT_EQUAL);
    RenderState(StencilPassOp, REPLACE);
    RenderState(BackStencilFunc, NOT_EQUAL);
    RenderState(BackStencilPassOp, REPLACE);
    // RenderState(StencilDepthFailOp, REPLACE);
    RenderState(StencilRef, 0);
    RenderState(StencilReadMask, 5);
    RenderState(StencilWriteMask, 5);

    [shader( "pixel" )] PixelOutput MainPs(PixelInput i)
    {
        PixelOutput o;
        o.vColor = float4(1, 0, 0, 1);
        return o;
    }

#endif // PS

