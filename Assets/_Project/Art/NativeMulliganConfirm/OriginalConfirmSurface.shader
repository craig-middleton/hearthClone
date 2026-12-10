Shader "HearthClone/Original Confirm Surface"
{
 Properties
 {
  _MainTex("Original paint",2D)="white"{}
  _BodyTextureST("Original body texture transform",Vector)=(.95,.95,.025,.025)
  _TintColor("Original settled glow tint",Color)=(.053825453,.11775625,.27450982,.7019608)
 }
 SubShader
 {
  CGINCLUDE
  #include "UnityCG.cginc"
  sampler2D _MainTex;
  float4 _BodyTextureST, _TintColor;
  struct appdata {float4 vertex:POSITION;float2 uv:TEXCOORD0;};
  struct v2f {float4 position:SV_POSITION;float2 uv:TEXCOORD0;};
  v2f vert(appdata v){v2f o;o.position=UnityObjectToClipPos(v.vertex);o.uv=v.uv;return o;}
  float4 body(v2f i):SV_Target{return float4(tex2D(_MainTex,i.uv*_BodyTextureST.xy+_BodyTextureST.zw).rgb,1);}
  // Original additive pass: 2*vertexWhite*Tint*texture, then SrcAlpha/One.
  float4 glow(v2f i):SV_Target{return tex2D(_MainTex,i.uv)*2*_TintColor;}
  ENDCG
  Pass
  {
   Name "Source opaque body"
   Cull Back ZWrite On ZTest LEqual Blend One Zero
   CGPROGRAM
   #pragma vertex vert
   #pragma fragment body
   ENDCG
  }
  Pass
  {
   Name "Source settled additive glow"
   Cull Off ZWrite Off ZTest LEqual
   // Keep body coverage in alpha; RGB retains the original additive blend.
   Blend SrcAlpha One, Zero One
   CGPROGRAM
   #pragma vertex vert
   #pragma fragment glow
   ENDCG
  }
 }
}
