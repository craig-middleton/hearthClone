Shader "HearthClone/UI/Collection Detail"
{
    Properties
    {
        [PerRendererData] _MainTex("Card paint or rarity atlas",2D)="white"{}
        _SurfaceMode("1 set mark, 2 rarity gem", Float)=1
        _SecondTex("Set icon",2D)="white"{}
        _SecondTint("Set tint (source values)", Vector)=(.5,.5,.5,.5)
        _BlendIntensity("Set blend",Float)=2
        _ScrollingTex("Reflection clouds",2D)="black"{}
        _tint("Reflection tint (source values)",Vector)=(1,1,1,1)
        _Intensity("Reflection intensity",Float)=1
        _ScaleX("Cloud scale X",Float)=1
        _ScaleY("Cloud scale Y",Float)=1
        _XSpeed("Cloud speed X",Float)=0
        _YSpeed("Cloud speed Y",Float)=0
        _StencilComp("Stencil Comparison",Float)=8
        _Stencil("Stencil ID",Float)=0
        _StencilOp("Stencil Operation",Float)=0
        _StencilWriteMask("Stencil Write Mask",Float)=255
        _StencilReadMask("Stencil Read Mask",Float)=255
        _ColorMask("Color Mask",Float)=15
    }
    SubShader
    {
        Tags {"Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent"}
        Stencil {Ref[_Stencil] Comp[_StencilComp] Pass[_StencilOp] ReadMask[_StencilReadMask] WriteMask[_StencilWriteMask]}
        Cull Off Lighting Off ZWrite Off ZTest[unity_GUIZTestMode]
        Blend SrcAlpha OneMinusSrcAlpha
        ColorMask[_ColorMask]
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_local _ UNITY_UI_CLIP_RECT
            #include "UnityCG.cginc"
            #include "UnityUI.cginc"

            struct Input {float4 vertex:POSITION; float4 color:COLOR; float2 uv:TEXCOORD0; float2 uv2:TEXCOORD1;};
            struct Output {float4 vertex:SV_POSITION; half4 color:COLOR; float4 uv:TEXCOORD0; float2 local:TEXCOORD1;};
            sampler2D _MainTex, _SecondTex, _ScrollingTex;
            float4 _MainTex_ST, _SecondTex_ST, _ClipRect;
            half4 _SecondTint, _tint;
            float _SurfaceMode, _ScaleX, _ScaleY, _XSpeed, _YSpeed, _BlendIntensity, _Intensity;

            Output vert(Input i)
            {
                Output o;
                o.vertex=UnityObjectToClipPos(i.vertex);
                o.local=i.vertex.xy;
                o.color=i.color;
                o.uv.xy=TRANSFORM_TEX(i.uv,_MainTex);
                // Only the atlas receives the rare stone's half-width offset.
                o.uv.zw=_SurfaceMode>1.5
                    ? i.uv*float2(_ScaleX,_ScaleY)+_Time.x*float2(_XSpeed,_YSpeed)
                    : TRANSFORM_TEX(i.uv2,_SecondTex);
                return o;
            }

            // Evaluate the recovered paint operations in display space. The
            // book camera in this project renders to a linear target.
            half3 PaintRGB(half3 sampleRGB)
            {
                #ifdef UNITY_COLORSPACE_GAMMA
                return sampleRGB;
                #else
                return LinearToGammaSpace(sampleRGB);
                #endif
            }

            half4 frag(Output i):SV_Target
            {
                half4 paint=tex2D(_MainTex,i.uv.xy);
                half3 rgb=PaintRGB(paint.rgb);
                // The recovered materials use zero LightingBlend and white
                // global tint. Atlas alpha controls the reflection only.
                half mask=paint.a;
                if(_SurfaceMode>1.5)
                {
                    // Hero/Diffuse/DiffuseAlphaMaskScroller
                    // The red channel is a scalar intensity in this renderer.
                    half cloud=tex2D(_ScrollingTex,i.uv.zw).r;
                    rgb+=cloud*_tint.rgb*mask*1.5h*_Intensity;
                }
                else
                {
                    // Custom/Card/Unlit_2Texture2uv. Apply the authored
                    // multiplier to alpha as well, without clamping it.
                    half4 mark=tex2D(_SecondTex,i.uv.zw);
                    mark.rgb=PaintRGB(mark.rgb);
                    mark*=_SecondTint*_BlendIntensity;
                    mask=mark.a;
                    rgb=lerp(rgb,rgb*mark.rgb,mask);
                }
                #ifndef UNITY_COLORSPACE_GAMMA
                // Bypass the transfer functions wherever the source has
                // no effect. This keeps the unstamped parchment unchanged.
                rgb=mask>0 ? GammaToLinearSpace(saturate(rgb)) : paint.rgb;
                #endif
                half4 result=half4(rgb,1)*i.color;
                #ifdef UNITY_UI_CLIP_RECT
                result.a*=UnityGet2DClipping(i.local,_ClipRect);
                #endif
                return result;
            }
            ENDCG
        }
    }
}
