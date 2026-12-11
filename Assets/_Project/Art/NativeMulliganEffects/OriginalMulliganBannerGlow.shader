Shader "HearthClone/Original Mulligan Banner Glow"
{
 Properties
 {
  _MainTex("Original banner atlas",2D)="white"{}
  _FxTex("Original cloud paint",2D)="white"{}
  _Color("Original colour",Color)=(.06415994,.18876508,.58431375,1)
  _Intensity("Original intensity",Float)=1
  _FxIntensity("Original FX intensity",Float)=2.22
  _ScrollX("Original scroll X",Float)=1
  _ScrollY("Original scroll Y",Float)=1
  _ScaleX("Original scale X",Float)=1
  _ScaleY("Original scale Y",Float)=1
 }
 SubShader
 {
  Pass
  {
   Cull Off ZWrite Off ZTest LEqual Blend One OneMinusSrcAlpha
   CGPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #include "UnityCG.cginc"
   sampler2D _MainTex,_FxTex;float4 _MainTex_ST,_Color;
   float _Intensity,_FxIntensity,_ScrollX,_ScrollY,_ScaleX,_ScaleY;
   struct input{float4 vertex:POSITION;float2 uv:TEXCOORD0;float4 color:COLOR;};
   struct output{float4 pos:SV_POSITION;float4 uv:TEXCOORD0;float4 color:COLOR;};
   output vert(input i){output o;o.pos=UnityObjectToClipPos(i.vertex);o.uv.xy=i.uv*_MainTex_ST.xy+_MainTex_ST.zw;o.uv.zw=i.uv*float2(_ScaleX,_ScaleY)+_Time.x*float2(_ScrollX,_ScrollY);o.color=2*i.color*_Intensity*_Color.a*_FxIntensity;return o;}
   float4 frag(output i):SV_Target{float4 b=tex2D(_MainTex,i.uv.xy);return saturate(tex2D(_FxTex,i.uv.zw)*float4(b.rgb*_Color.rgb,b.a*(_Color.a-b.a))*i.color);}
   ENDCG
  }
 }
}
