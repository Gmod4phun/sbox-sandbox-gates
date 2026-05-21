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

    float3 g_vClipPlaneNormal < Default3(0, 0, 1);
    > ;
    float3 g_vClipPlanePoint < Default3(0, 0, 0);
    > ;

    // No color write
    RenderState(BlendEnable, true);
    RenderState(SrcBlend, ZERO);
    RenderState(DstBlend, ONE);

    // Only hidden side — visible side is left untouched (depth prepass already correct there)
    RenderState(CullMode, BACK);

    RenderState(DepthEnable, true);
    RenderState(DepthFunc, EQUAL); // must overwrite the prepass value unconditionally
    RenderState(DepthWriteEnable, true);

    RenderState(StencilEnable, false);

    float4 MainPs(PixelInput i, out float flDepth: SV_Depth) : SV_Target0
    {
        // Assign before clip() so the out param is always initialized
        flDepth = 0.0f;

        float3 vWorldPos = i.vPositionWithOffsetWs.xyz + g_vHighPrecisionLightingOffsetWs.xyz;
        float dist = dot(vWorldPos - g_vClipPlanePoint, g_vClipPlaneNormal);

        // Discard visible side — the depth prepass is already correct there.
        // Only hidden-side pixels survive and write 0.0 (far in reversed-Z),
        // clearing the prepass depth so sky/background can render through.
        clip(-dist);

        return float4(0, 0, 0, 0);
    }
}
