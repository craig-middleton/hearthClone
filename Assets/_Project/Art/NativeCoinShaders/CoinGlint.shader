Shader "HearthClone/Original Coin Glint"
{
 Properties { _MainTex("Original gradient",2D)="white"{} _FxTex("Original FX",2D)="white"{} _Color("Original color",Color)=(.5,.5,.5,.5) _Intensity("Intensity",Float)=1 _FxIntensity("FX intensity",Float)=1 _ScrollX("Manual X",Float)=0 _ScrollY("Manual Y",Float)=0 _ScaleX("Scale X",Float)=1 _ScaleY("Scale Y",Float)=1 }
 SubShader { Pass { Cull Off ZWrite Off ZTest LEqual Blend One OneMinusSrcAlpha
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "UnityCG.cginc"
 sampler2D _MainTex,_FxTex;float4 _MainTex_ST,_Color;float _Intensity,_FxIntensity,_ScrollX,_ScrollY,_ScaleX,_ScaleY;
 struct app{float4 vertex:POSITION;float2 uv:TEXCOORD0;float4 color:COLOR;};struct vary{float4 position:SV_POSITION;float2 uv:TEXCOORD0;float2 fx:TEXCOORD1;float4 color:COLOR;};
 vary vert(app v){vary o;o.position=UnityObjectToClipPos(v.vertex);o.uv=v.uv*_MainTex_ST.xy+_MainTex_ST.zw;o.fx=o.uv*float2(_ScaleX,_ScaleY)+float2(_ScrollX,_ScrollY);o.color=2*v.color*_Intensity*_FxIntensity;return o;}
 float4 frag(vary i):SV_Target{float4 b=tex2D(_MainTex,i.uv);return tex2D(_FxTex,i.fx)*float4(b.rgb*_Color.rgb,b.a*(_Color.a-b.a))*i.color;}
 ENDCG
 } }
}
