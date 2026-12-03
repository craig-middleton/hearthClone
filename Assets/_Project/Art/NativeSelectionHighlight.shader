Shader "HearthClone/Compatibility/Source Selection Highlight"
{
 Properties
 {
  _MainTex("Original silhouette",2D)="black"{}
  _FlareTex("Original GenFX lines",2D)="black"{}
  _Color("Source base vector",Vector)=(0.043137256,0.8117647,0,1)
  _HiColor("Source hot vector",Vector)=(0.3764706,0.7294118,0.32941177,1)
  _Colorize("Source colorize vector",Vector)=(0.25882354,0.7294118,0.1882353,1)
  _ColorIntensity("Source color intensity",Float)=1.5
  _Intensity("Source intensity",Float)=1.3
  _FlareIntensity("Source flare intensity",Float)=0.6
  _UflareScale("Source flare U scale",Float)=0.15
  _VflareScale("Source flare V scale",Float)=0.2
  _VflareSpeed("Source flare V speed",Float)=2.7
  _Seed("Source seed",Float)=0
  _ColorAlphaWeight("Source vertex alpha weight",Float)=1
  _TexCoordTwoWeight("Source perimeter UV weight",Float)=1
 }
 SubShader
 {
  Tags{"RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent"}
  Pass
  {
   Tags{"LightMode"="SRPDefaultUnlit"}
   Blend SrcAlpha OneMinusSrcAlpha
   Cull Off ZWrite Off
   HLSLPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
   TEXTURE2D(_MainTex);SAMPLER(sampler_MainTex);
   TEXTURE2D(_FlareTex);SAMPLER(sampler_FlareTex);
   CBUFFER_START(UnityPerMaterial)
   float4 _MainTex_ST,_Color,_HiColor,_Colorize;
   float _ColorIntensity,_Intensity,_FlareIntensity,_UflareScale,_VflareScale,_VflareSpeed;
   float _Seed,_ColorAlphaWeight,_TexCoordTwoWeight;
   CBUFFER_END
   #include "SourceSelectionHighlight.hlsl"
   struct Input{float4 positionOS:POSITION;float4 color:COLOR;float2 uv:TEXCOORD0;float2 uv2:TEXCOORD1;};
   struct Output{float4 positionCS:SV_POSITION;float2 uv:TEXCOORD0;float2 perimeterUV:TEXCOORD1;float red:COLOR;};
   Output vert(Input i)
   {
    Output o;o.positionCS=TransformObjectToHClip(i.positionOS.xyz);
    o.uv=TRANSFORM_TEX(i.uv,_MainTex);
    o.perimeterUV=lerp(o.uv,TRANSFORM_TEX(i.uv2,_MainTex),_TexCoordTwoWeight);
    o.red=i.color.r;return o;
   }
   float4 frag(Output i):SV_Target
   {
    float mask=SourceHighlightMask(SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,i.uv).r);
    float2 flareUV=SourceHighlightFlareUV(i.perimeterUV,mask,_Time.y/20.0);
    float flare=SAMPLE_TEXTURE2D(_FlareTex,sampler_FlareTex,flareUV).r;
    return SourceHighlightColor(mask,flare,i.red);
   }
   ENDHLSL
  }
 }
}
