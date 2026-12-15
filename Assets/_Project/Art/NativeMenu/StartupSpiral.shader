Shader "HearthClone/Startup/Box Spiral"
{
    Properties
    {
        _MainTex("Box atlas",2D)="white"{}
        _FxTex("Cloud",2D)="white"{}
        _Color("Source tint",Color)=(1,1,1,1)
        _Intensity("Intensity",Float)=1
        _FxIntensity("Cloud intensity",Float)=1
        _ScrollX("Scroll X",Float)=0
        _ScrollY("Scroll Y",Float)=0
        _ScaleX("Scale X",Float)=1
        _ScaleY("Scale Y",Float)=1
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" }
        Pass
        {
            Cull Off ZWrite Off ZTest LEqual Blend One OneMinusSrcAlpha
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "BoxColor.hlsl"

            TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);
            TEXTURE2D(_FxTex); SAMPLER(sampler_FxTex);
            CBUFFER_START(UnityPerMaterial)
                float4 _MainTex_ST, _Color;
                float _Intensity, _FxIntensity, _ScaleX, _ScaleY, _ScrollX, _ScrollY;
            CBUFFER_END
            struct Mesh {float4 pos:POSITION; float2 uv:TEXCOORD0; float4 color:COLOR;};
            struct Varying {float4 pos:SV_POSITION; float4 uv:TEXCOORD0; float4 tint:TEXCOORD1;};

            // Hero/AddMultiply/AddMultiplyFXScrolling, TheBox_Top_HearthGlow.
            // Only the primary pass contributes with the source _GlowIntensity of zero.
            Varying Vert(Mesh v)
            {
                Varying o;
                o.pos=TransformObjectToHClip(v.pos.xyz);
                o.uv.xy=TRANSFORM_TEX(v.uv,_MainTex);
                o.uv.zw=v.uv*float2(_ScaleX,_ScaleY)+_Time.x*float2(_ScrollX,_ScrollY);
                o.tint=2*v.color*_Intensity*_Color.a*_FxIntensity;
                o.tint.rgb*=BoxSourceColor(_Color).rgb;
                return o;
            }
            float4 Frag(Varying i):SV_Target
            {
                float4 paint=SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,i.uv.xy);
                float4 cloud=SAMPLE_TEXTURE2D(_FxTex,sampler_FxTex,i.uv.zw);
                paint=BoxSourceColor(paint);
                cloud=BoxSourceColor(cloud);
                paint.a*=_Color.a-paint.a;
                float4 glow=saturate(paint*cloud*i.tint);
                return BoxOutputColor(glow);
            }
            ENDHLSL
        }
    }
}
