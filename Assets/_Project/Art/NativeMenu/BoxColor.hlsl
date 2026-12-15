#ifndef HEARTHCLONE_BOX_COLOR_INCLUDED
#define HEARTHCLONE_BOX_COLOR_INCLUDED
#include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"

// The recovered box programs use sRGB paint, tint and ambient values.
// Keep that arithmetic local to the box in a linear Unity project.
float4 BoxSourceColor(float4 c)
{
    #if !defined(UNITY_COLORSPACE_GAMMA)
        c.rgb=LinearToSRGB(c.rgb);
    #endif
    return c;
}

float4 BoxOutputColor(float4 c)
{
    #if !defined(UNITY_COLORSPACE_GAMMA)
        c.rgb=SRGBToLinear(saturate(c.rgb));
    #endif
    return c;
}
#endif
