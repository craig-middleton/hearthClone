// Direct algebraic translation of original Custom/Selection/Highlight DXBC.
// Register/instruction evidence: Docs/Recovery/Green-highlight-source.
// Original ShaderTime accumulates scaled deltaTime / 20; Unity's scaled _Time.y
// supplies the same rate here, with the local Play session as phase origin.
float SourceHighlightMask(float sampleValue)
{
    return sampleValue * _Intensity * 1.2;
}
float2 SourceHighlightFlareUV(float2 perimeterUV, float mask, float shaderTime)
{
    float time = _Seed + shaderTime;
    return float2(_UflareScale * perimeterUV.x + 0.05 * time,
                  _VflareSpeed * time + _VflareScale * mask);
}
float4 SourceHighlightColor(float mask, float flare, float vertexRed)
{
    float t = 2.0 * _FlareIntensity * mask * (mask + flare * vertexRed);
    float3 rgb = (_Color.rgb + t * (_HiColor.rgb * t - _Color.rgb)) * _ColorIntensity;
    float alpha = t * (1.0 + _ColorAlphaWeight * (vertexRed - 1.0));
    return float4(rgb, alpha) * _Colorize;
}
