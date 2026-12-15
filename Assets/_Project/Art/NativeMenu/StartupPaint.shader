Shader "HearthClone/Startup/Box Paint"
{
    Properties
    {
        _MainTex("Paint",2D)="white"{}
        _Color("Tint",Color)=(1,1,1,1)
        _LightTex("Ring lighting",2D)="white"{}
        _Frame("Unlit frame",Float)=0
        _Ring("BoxRing",Float)=0
        _RotAngle("Ring angle",Float)=0
        _RotSpeed("Ring rate",Float)=0
        _RotOffsetX("Ring pivot X",Float)=0
        _RotOffsetY("Ring pivot Y",Float)=0
        _Fill("Fill RGB and inverse range squared",Vector)=(0,0,0,0)
        _Key("Key RGB and inverse range squared",Vector)=(0,0,0,0)
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
        Pass
        {
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "BoxColor.hlsl"

            TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);
            TEXTURE2D(_LightTex); SAMPLER(sampler_LightTex);
            CBUFFER_START(UnityPerMaterial)
                float4 _MainTex_ST, _Color, _Fill, _Key;
                float3 _FillPosition, _KeyPosition;
                float _Frame, _Ring, _RotAngle, _RotSpeed, _RotOffsetX, _RotOffsetY;
            CBUFFER_END
            struct Mesh {float4 pos:POSITION; float3 normal:NORMAL; float2 uv:TEXCOORD0; float4 color:COLOR;};
            struct Varying {float4 pos:SV_POSITION; float4 uv:TEXCOORD0; float3 world:TEXCOORD1; float3 normal:TEXCOORD2; float4 tint:COLOR;};
            Varying Vert(Mesh v)
            {
                Varying o;
                o.world=TransformObjectToWorld(v.pos.xyz);
                o.pos=TransformWorldToHClip(o.world);
                o.normal=TransformObjectToWorldNormal(v.normal);
                o.uv.xy=TRANSFORM_TEX(v.uv,_MainTex);
                o.uv.zw=v.uv;
                o.tint=BoxSourceColor(_Color);
                if(_Frame>0 || _Ring>0)o.tint*=v.color;
                if(_Ring>0)
                {
                    float s,c;
                    sincos(_RotAngle+_Time.x*_RotSpeed,s,c);
                    float2 p=v.uv-0.5-float2(_RotOffsetX,_RotOffsetY);
                    o.uv.xy=mul(float2x2(c,s,-s,c),p)+0.5;
                }
                return o;
            }
            float3 PointDiffuse(float3 delta,float3 normal,float4 light)
            {
                float d2=max(dot(delta,delta),6.10351562e-5);
                return light.rgb*saturate(dot(normal,delta*rsqrt(d2)))/(1+25*d2*light.w);
            }
            float4 Frag(Varying i):SV_Target
            {
                float4 paint=BoxSourceColor(SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,i.uv.xy));
                if(_Frame>0)return BoxOutputColor(paint*i.tint);
                if(_Ring>0)
                {
                    // BoxRing rotates the base UV only. The light texture selects
                    // the overlay branch by luminance, not per colour channel.
                    float4 light=BoxSourceColor(SAMPLE_TEXTURE2D(_LightTex,sampler_LightTex,i.uv.zw));
                    float4 base=paint*i.tint;
                    return BoxOutputColor(dot(light.rgb,float3(.30,.59,.11))<.5 ?
                        2*base*light : 1-2*(1-base)*(1-light));
                }
                // Self-Illumin_Diffuse with DEFAULT white ambient, zero direct
                // intensity and _LightingBlend=0. No scene-wide lighting edits.
                float3 n=normalize(i.normal);
                float3 lit=PointDiffuse(_FillPosition-i.world,n,_Fill)
                          +PointDiffuse(_KeyPosition-i.world,n,_Key);
                return BoxOutputColor(float4(paint.rgb*i.tint.rgb*(2+lit),1));
            }
            ENDHLSL
        }
    }
}
