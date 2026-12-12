Shader "HearthClone/UI/Mulligan Ambient Adapter"
{
 Properties
 {
  _AmbientRGB ("Recovered mulligan ambient in current linear colour space", Vector) = (.0221739,.0307134,.0648033,1)
  _OpeningBlend ("Source timed lighting adapter", Float) = 1
  _StencilComp ("Stencil Comparison", Float) = 8
  _Stencil ("Stencil ID", Float) = 0
  _StencilOp ("Stencil Operation", Float) = 0
  _StencilWriteMask ("Stencil Write Mask", Float) = 255
  _StencilReadMask ("Stencil Read Mask", Float) = 255
  _ColorMask ("Color Mask", Float) = 15
 }
 SubShader
 {
  Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" }
  Stencil { Ref [_Stencil] Comp [_StencilComp] Pass [_StencilOp] ReadMask [_StencilReadMask] WriteMask [_StencilWriteMask] }
  Cull Off Lighting Off ZWrite Off ZTest [unity_GUIZTestMode]
  // Current board/hero adapters are unlit. Apply the source ambient colour to
  // their existing paint; no replacement board image or arbitrary black opacity.
  Blend DstColor Zero
  ColorMask [_ColorMask]
  Pass
  {
   CGPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #pragma multi_compile_local _ UNITY_UI_CLIP_RECT
   #include "UnityCG.cginc"
   #include "UnityUI.cginc"
   struct input { float4 vertex:POSITION; };
   struct output { float4 vertex:SV_POSITION; float4 local:TEXCOORD0; };
   float4 _AmbientRGB, _ClipRect;float _OpeningBlend;
   output vert(input i){output o;o.local=i.vertex;o.vertex=UnityObjectToClipPos(i.vertex);return o;}
   float4 frag(output i):SV_Target
   {
    float coverage=1;
    #ifdef UNITY_UI_CLIP_RECT
    coverage=UnityGet2DClipping(i.local.xy,_ClipRect);
    #endif
    return float4(lerp(float3(1,1,1),_AmbientRGB.rgb,coverage*_OpeningBlend),1);
   }
   ENDCG
  }
 }
}
