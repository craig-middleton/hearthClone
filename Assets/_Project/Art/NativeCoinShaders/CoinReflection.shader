Shader "HearthClone/Original Coin Reflection"
{
 Properties { _MainTex("Original coin",2D)="white"{} _SpecTex("Original specular",2D)="white"{} _ReflTex("Original reflection",2D)="white"{} _ReflectionIntensity("Intensity",Float)=1 _ReflectionRotation("Scroll",Float)=1 _SequenceTime("Scaled time / 20",Float)=0 }
 SubShader { Pass { Cull Back ZWrite On ZTest LEqual Blend One Zero
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "UnityCG.cginc"
 sampler2D _MainTex,_SpecTex,_ReflTex;float4 _MainTex_ST;float _ReflectionIntensity,_ReflectionRotation,_SequenceTime;
 struct app {float4 vertex:POSITION;float3 normal:NORMAL;float2 uv:TEXCOORD0;};
 struct vary {float4 position:SV_POSITION;float2 uv:TEXCOORD0;float2 reflection:TEXCOORD1;};
 vary vert(app v){vary o;o.position=UnityObjectToClipPos(v.vertex);o.uv=v.uv*_MainTex_ST.xy+_MainTex_ST.zw;float3 w=mul(unity_ObjectToWorld,v.vertex).xyz;float3 n=mul((float3x3)unity_ObjectToWorld,v.normal);o.reflection=2*((w.xz-o.uv.x*n.xz*.3)*.07+2*_SequenceTime*_ReflectionRotation);return o;}
 float4 frag(vary i):SV_Target{return saturate(tex2D(_MainTex,i.uv)+.5*_ReflectionIntensity*tex2D(_SpecTex,i.uv)*tex2D(_ReflTex,i.reflection));}
 ENDCG
 } }
}
