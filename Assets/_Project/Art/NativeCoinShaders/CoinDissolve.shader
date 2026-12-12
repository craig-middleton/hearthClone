Shader "HearthClone/Original Coin Dissolve"
{
 Properties { _Color("Original color",Color)=(1,1,1,1) _MainTex("Original coin",2D)="white"{} _DissolveTex("Original dissolve",2D)="white"{} _EdgeDetailTex("Original default white",2D)="white"{} _ScrollX("Scroll X",Float)=0 _ScrollY("Scroll Y",Float)=0 _Scale("Scale",Float)=1 _Dissolve("Dissolve",Float)=1 _EdgeColor("Edge",Color)=(1,1,1,1) _EdgeIntensity("Edge intensity",Float)=1 _EdgeSize("Edge size",Float)=.1 _DarkenSize("Darken size",Float)=1 _DarkenIntensity("Darken intensity",Float)=1 _Cutout("Cutout",Float)=40 _SequenceTime("Scaled time / 20",Float)=0 }
 SubShader { Pass { Cull Back ZWrite Off ZTest LEqual Blend SrcAlpha OneMinusSrcAlpha, One OneMinusSrcAlpha
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "UnityCG.cginc"
 sampler2D _MainTex,_DissolveTex,_EdgeDetailTex;float4 _MainTex_ST,_Color,_EdgeColor;float _ScrollX,_ScrollY,_Scale,_Dissolve,_EdgeIntensity,_EdgeSize,_DarkenSize,_DarkenIntensity,_Cutout,_SequenceTime;
 struct app{float4 vertex:POSITION;float2 uv:TEXCOORD0;float4 color:COLOR;};struct vary{float4 position:SV_POSITION;float2 uv:TEXCOORD0;float2 edge:TEXCOORD1;float4 color:COLOR;};
 vary vert(app v){vary o;o.position=UnityObjectToClipPos(v.vertex);o.uv=v.uv*_MainTex_ST.xy+_MainTex_ST.zw;o.edge=(v.uv+_SequenceTime*float2(_ScrollX,_ScrollY))*_Scale;o.color=v.color;return o;}
 float4 frag(vary i):SV_Target{float4 b=tex2D(_MainTex,i.uv);float d=tex2D(_DissolveTex,i.uv).r;float alpha=b.a*_Color.a*(1-pow(saturate(1-d+_Dissolve),_Cutout));float p=d-_Dissolve;float3 baseColor=saturate(_EdgeSize*_DarkenSize+p)*(b.rgb*_Color.rgb+_DarkenIntensity)-_DarkenIntensity;float3 edge=tex2D(_EdgeDetailTex,i.edge).r*_EdgeColor.rgb*_EdgeIntensity;return float4(saturate(2*_EdgeSize+p)*(baseColor-edge)+edge,alpha)*i.color;}
 ENDCG
 } }
}
