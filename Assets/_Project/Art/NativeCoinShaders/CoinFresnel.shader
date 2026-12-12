Shader "HearthClone/Original Coin Fresnel"
{
 Properties { _Color("Original color",Color)=(1,1,1,1) _ElectricityBrightness("Original brightness",Float)=.5 _SourceCameraPosition("Projection camera",Vector)=(0,0,0,0) }
 SubShader { Pass { Cull Back ZWrite Off ZTest LEqual Blend SrcAlpha One, Zero One
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "UnityCG.cginc"
 float4 _Color,_SourceCameraPosition;float _ElectricityBrightness;
 struct app{float4 vertex:POSITION;float3 normal:NORMAL;};struct vary{float4 position:SV_POSITION;float facing:TEXCOORD0;};
 vary vert(app v){vary o;o.position=UnityObjectToClipPos(v.vertex);float3 world=mul(unity_ObjectToWorld,v.vertex).xyz;o.facing=saturate(1-dot(v.normal,normalize(_SourceCameraPosition.xyz-world)));return o;}
 float4 frag(vary i):SV_Target{return saturate((1-i.facing)*(1-i.facing)*_Color*_ElectricityBrightness);}
 ENDCG
 } }
}
