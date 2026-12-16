// draw_screen_uv: a standalone module, the whole shader for Borealis.Vulkan (docs/reference/borealis-standalone-modules.md).
// HEADER: Description = "";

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
#include "procedural.hlsl"

#define S_UV2 1
#define CUSTOM_MATERIAL_INPUTS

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

#if ( PROGRAM == VFX_PROGRAM_VS )
#include "common/vertex.hlsl"

    [shader( "vertex" )] PixelInput MainVs(VertexInput v)
    {
        PixelInput i = ProcessVertex(v);
        i.vPositionOs = v.vPositionOs.xyz;
        i.vColor = v.vColor;

        VS_DecodeObjectSpaceNormalAndTangent(v, i.vNormalOs, i.vTangentUOs_flTangentVSign);

        return FinalizeVertex(i);
    }

#endif // VS

#if ( PROGRAM == VFX_PROGRAM_PS )
    // #define STENCIL_ALREADY_SET
    // #define BLEND_MODE_ALREADY_SET
    // #define DEPTH_STATE_ALREADY_SET
    // #define CULL_MODE_ALREADY_SET

#include "common/pixel.hlsl"
    Texture2D g_tColorTexture < Attribute("ColorTexture");
    SrgbRead(true);
    > ;

    RenderState(CullMode, NONE);

    RenderState(DepthEnable, true);
    RenderState(DepthFunc, GREATER_EQUAL);
    RenderState(DepthWriteEnable, true);

    // RenderState(StencilEnable, true);
    // RenderState(StencilFunc, ALWAYS);
    // RenderState(StencilPassOp, REPLACE);
    // RenderState(BackStencilFunc, ALWAYS);
    // RenderState(BackStencilPassOp, REPLACE);
    // RenderState(StencilRef, 1);
    // RenderState(StencilWriteMask, 1);

    [shader( "pixel" )] PixelOutput MainPs(PixelInput i)
    {
        PixelOutput o;

        float2 screenUV = i.vPositionSs.xy / g_vViewportSize.xy;
        float3 sampledTexture = g_tColorTexture.Sample(g_sAniso, screenUV).xyz;

        // sampledTexture = float3(1, 0, 0);

        o.vColor = float4(sampledTexture, 1);
        return o;
    }

#endif // PS

