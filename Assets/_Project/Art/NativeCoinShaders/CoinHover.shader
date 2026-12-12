Shader "HearthClone/Original Coin Hover"
{
 Properties { _Color("Original color",Color)=(.5,.5,.5,.5) _MainTex("Original coin",2D)="white"{} }
 SubShader { Pass { Cull Off ZWrite Off ZTest LEqual Blend SrcAlpha One, Zero One
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "UnityCG.cginc"
 sampler2D _MainTex;float4 _MainTex_ST,_Color;
 struct app{float4 vertex:POSITION;float2 uv:TEXCOORD0;float4 color:COLOR;};struct vary{float4 position:SV_POSITION;float2 uv:TEXCOORD0;float4 color:COLOR;};
 vary vert(app v){vary o;o.position=UnityObjectToClipPos(v.vertex);o.uv=v.uv*_MainTex_ST.xy+_MainTex_ST.zw;o.color=2*v.color*_Color;return o;}
 float4 frag(vary i):SV_Target{return tex2D(_MainTex,i.uv)*i.color;}
 ENDCG
 } }
}
