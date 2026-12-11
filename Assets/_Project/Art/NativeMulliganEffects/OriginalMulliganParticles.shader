Shader "HearthClone/Original Mulligan Particles"
{
 Properties
 {
  _MainTex("Original texture",2D)="white"{}
  _Color("Original color",Color)=(1,1,1,1)
  _TintColor("Original tint",Color)=(.5,.5,.5,.5)
  _ColorMul("Original multiplier",Float)=2
  _Intensity("Original intensity",Float)=1
  _Alpha("Original alpha",Float)=1
  _Kind("0 motes, 1 additive, 2 transparent",Float)=0
  _DstBlend("Original RGB destination factor",Float)=1
  _CoverageSrc("Surface coverage source factor",Float)=0
  _CoverageDst("Surface coverage destination factor",Float)=1
 }
 SubShader
 {
  Pass
  {
   Cull Off ZWrite Off ZTest LEqual
   Blend SrcAlpha [_DstBlend], [_CoverageSrc] [_CoverageDst]
   CGPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #include "UnityCG.cginc"
   sampler2D _MainTex;float4 _MainTex_ST,_Color,_TintColor;
   float _Kind,_ColorMul,_Intensity,_Alpha;
   struct input{float4 vertex:POSITION;float2 uv:TEXCOORD0;float4 color:COLOR;};
   struct output{float4 pos:SV_POSITION;float2 uv:TEXCOORD0;float4 color:COLOR;};
   output vert(input i)
   {
    output o;o.pos=UnityObjectToClipPos(i.vertex);
    // The original motes shader deliberately ignores MainTexST.
    o.uv=_Kind<.5?i.uv:i.uv*_MainTex_ST.xy+_MainTex_ST.zw;
    o.color=_Kind<.5?i.color*_Color*_ColorMul:2*i.color*_TintColor;return o;
   }
   float4 frag(output i):SV_Target
   {
    float4 c=tex2D(_MainTex,i.uv)*i.color;
    if(_Kind>1.5)c*=float4(_Intensity,_Intensity,_Intensity,_Alpha);
    return c;
   }
   ENDCG
  }
 }
}
