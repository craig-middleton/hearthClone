Shader "HearthClone/UI/Source Hand Silhouette"
{
 Properties
 {
  [PerRendererData] _MainTex("Original card silhouette",2D)="black"{}
  _FlareTex("Original GenFX lines",2D)="black"{}
  _Color("Source base vector",Vector)=(0.043137256,0.8117647,0,1)
  _HiColor("Source hot vector",Vector)=(0.3764706,0.7294118,0.32941177,1)
  _Colorize("Source colorize vector",Vector)=(0.25882354,0.7294118,0.1882353,1)
  _ColorIntensity("Source color intensity",Float)=1.5
  _Intensity("Source intensity",Float)=1.3
  _FlareIntensity("Source flare intensity",Float)=0.6
  _UflareScale("Source flare U scale",Float)=0.35
  _VflareScale("Source flare V scale",Float)=0.2
  _VflareSpeed("Source flare V speed",Float)=2.7
  _Seed("Source seed",Float)=0
  _ColorAlphaWeight("Source vertex alpha weight",Float)=1
  _TexCoordTwoWeight("Source perimeter UV weight",Float)=1
  _StencilComp("Stencil Comparison",Float)=8
  _Stencil("Stencil ID",Float)=0
  _StencilOp("Stencil Operation",Float)=0
  _StencilWriteMask("Stencil Write Mask",Float)=255
  _StencilReadMask("Stencil Read Mask",Float)=255
  _ColorMask("Color Mask",Float)=15
 }
 SubShader
 {
  Tags{"Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent"}
  Stencil{Ref[_Stencil] Comp[_StencilComp] Pass[_StencilOp] ReadMask[_StencilReadMask] WriteMask[_StencilWriteMask]}
  Cull Off ZWrite Off ZTest[unity_GUIZTestMode]
  Blend SrcAlpha OneMinusSrcAlpha
  ColorMask[_ColorMask]
  Pass
  {
   CGPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #pragma multi_compile_local _ UNITY_UI_CLIP_RECT
   #include "UnityCG.cginc"
   #include "UnityUI.cginc"
   struct Input{float4 vertex:POSITION;float4 color:COLOR;float2 uv:TEXCOORD0;float3 uv2:TEXCOORD1;};
   struct Output{float4 pos:SV_POSITION;float2 uv:TEXCOORD0;float2 perimeterUV:TEXCOORD1;float4 local:TEXCOORD2;float3 color:COLOR;};
   sampler2D _MainTex,_FlareTex;
   float4 _MainTex_ST,_Color,_HiColor,_Colorize,_ClipRect;
   float _Intensity,_ColorIntensity,_FlareIntensity,_UflareScale,_VflareScale,_VflareSpeed;
   float _Seed,_ColorAlphaWeight,_TexCoordTwoWeight;
   #include "SourceSelectionHighlight.hlsl"
   Output vert(Input i)
   {
    Output o;o.pos=UnityObjectToClipPos(i.vertex);o.local=i.vertex;
    o.uv=TRANSFORM_TEX(i.uv,_MainTex);
    o.perimeterUV=lerp(o.uv,TRANSFORM_TEX(i.uv2.xy,_MainTex),_TexCoordTwoWeight);
    o.color=float3(i.color.ra,i.uv2.z);return o;
   }
   float4 frag(Output i):SV_Target
   {
    float mask=SourceHighlightMask(tex2D(_MainTex,i.uv).r);
    float flare=tex2D(_FlareTex,SourceHighlightFlareUV(i.perimeterUV,mask,_Time.y/20.0+i.color.z)).r;
    float4 c=SourceHighlightColor(mask,flare,i.color.x);c.a*=i.color.y;
    #ifdef UNITY_UI_CLIP_RECT
    c.a*=UnityGet2DClipping(i.local.xy,_ClipRect);
    #endif
    return c;
   }
   ENDCG
  }
 }
}
