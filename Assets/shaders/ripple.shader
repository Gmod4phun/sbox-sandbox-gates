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

    BoolAttribute(bWantsFBCopyTexture, true);

    Texture2D g_tFrameBufferCopyTexture < Attribute("FrameBufferCopyTexture");
    SrgbRead(false);
    > ;

    Texture2D g_tRippleNormal < Attribute("RippleNormal");
    SrgbRead(false);
    > ;

#include "common/pixel.hlsl"
    RenderState(CullMode, NONE);
    RenderState(BlendEnable, true);

    float4 MainPs(PixelInput i) : SV_Target0
    {

        float2 uv = i.vTextureCoords.xy;

        // float3 normal = g_tRippleNormal.Sample(g_sAniso, uvCoords, 0).xyz;

        float3 normal = DecodeNormal(g_tRippleNormal.Sample(g_sAniso, uv).rgb);
        float3 NormalTransformed = TransformNormal(normal, i.vNormalWs, i.vTangentUWs, i.vTangentVWs);

        float2 ViewportUv = CalculateViewportUv(i.vPositionSs.xy);
        // offset viewport UV for sampling the framebuffer copy texture
        ViewportUv += normal.xy * 0.05;

        float3 frame = g_tFrameBufferCopyTexture.Sample(g_sAniso, ViewportUv).rgb;

        Material mat = Material::Init();

        // Re-implements albedo tint from previous unlit shader
        mat.Albedo = frame * 0.5;
        mat.Normal = NormalTransformed;
        mat.Roughness = 0.05;
        mat.Metalness = 0;
        mat.AmbientOcclusion = 0.2;
        mat.TintMask = 0;

        return ShadingModelStandard::Shade(i, mat);
    }
}
