// ripple_compute: a standalone module, the whole shader for Borealis.Vulkan (docs/reference/borealis-standalone-modules.md).
// HEADER: Description = "Ripple Test Compute Shader";

#include "sbox/pass.slangh"

Mode( Default );

#include "common/shared.hlsl"

#if ( PROGRAM == VFX_PROGRAM_CS )
    // RWTexture2D<float4> StateCur < Attribute("StateCur");
    // > ;
    // RWTexture2D<float4> StatePrev < Attribute("StatePrev");
    // > ;
    // RWTexture2D<float4> StateNext < Attribute("StateNext");
    // > ;

    // current state R, previous state G, next state B
    RWTexture2D<float4> State < Attribute("State");
    > ;

    // debug output texture
    RWTexture2D<float4> DebugOutput < Attribute("DebugOutput");
    > ;

    float Resolution < Attribute("Resolution");
    > ;

    float CurTime < Attribute("CurTime");
    > ;

    float2 RipplePosition < Attribute("RipplePosition");
    > ;

    bool RippleActive < Attribute("RippleActive");
    > ;

    float Dispersion < Attribute("Dispersion");
    > ;

    float rand(in float2 uv)
    {
        float2 noise = (frac(sin(dot(uv, float2(12.9898, 78.233) * 2.0)) * 43758.5453));
        return abs(noise.x + noise.y) * 0.5;
    }

    float3 HeightToNormal(float hRight, float hLeft, float hUp, float hDown, float strength)
    {
        // Build tangent vectors from height differences
        float3 normal = normalize(float3(hLeft - hRight, hDown - hUp, strength));
        return normal * 0.5 + 0.5; // Remap [-1,1] to [0,1] for texture storage
    }

    [numthreads(16, 16, 1)]
    [shader( "compute" )] void MainCs(uint3 id: SV_DispatchThreadID)
    {
        // current state
        float Hcur = State[id.xy].x;
        // previous state
        float Hprev = State[id.xy].y;

        // neighboring current states
        float Hcur_right = State[id.xy + uint2(1, 0)].x;
        float Hcur_up = State[id.xy + uint2(0, 1)].x;
        float Hcur_left = State[id.xy - uint2(1, 0)].x;
        float Hcur_down = State[id.xy - uint2(0, 1)].x;

        // calculate new value
        float Hnew = Hcur * 2 - Hprev + 0.25 * (Hcur_right + Hcur_up + Hcur_left + Hcur_down - 4 * Hcur);

        // Apply dispersion factor to the new wave height
        float randomizedDispersion = Dispersion + (rand(id.xy) - 0.5) * 0.05; // Randomize dispersion slightly
        Hnew *= randomizedDispersion;

        // Check if the current pixel is the ripple position and if the ripple is active, set wave to 1
        if (RippleActive && id.x == floor(RipplePosition.x * Resolution) && id.y == floor(RipplePosition.y * Resolution))
        {
            Hnew = 10;
        }

        State[id.xy].z = Hnew;

        // update state for next frame
        State[id.xy].y = State[id.xy].x; // current state becomes previous state
        State[id.xy].x = State[id.xy].z; // next state becomes current state
        State[id.xy].w = 1;              // alpha channel

        // float p = Hnew * 0.5 + 0.5; // Normalize to [0, 1] for visualization

        float3 normal = HeightToNormal(Hcur_right, Hcur_left, Hcur_up, Hcur_down, 1.0);

        // set the debug output to visualize the wave height
        DebugOutput[id.xy] = float4(normal, 1);
    }

#endif // CS

