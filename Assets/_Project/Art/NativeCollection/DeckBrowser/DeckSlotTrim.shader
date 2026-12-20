Shader "HearthClone/UI/Deck Slot Trim"
{
    Properties
    {
        [PerRendererData] _MainTex("Deck tray trim", 2D)="white"{}
    }
    SubShader
    {
        Tags {"Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True"}
        Cull Off Lighting Off ZWrite Off ZTest [unity_GUIZTestMode]
        Blend SrcAlpha OneMinusSrcAlpha
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_local _ UNITY_UI_CLIP_RECT
            #include "UnityCG.cginc"
            #include "UnityUI.cginc"

            struct Input {float4 position:POSITION; half4 color:COLOR; float2 uv:TEXCOORD0;};
            struct Output {float4 position:SV_POSITION; half4 color:COLOR; float2 uv:TEXCOORD0; float2 local:TEXCOORD1;};
            sampler2D _MainTex;
            float4 _ClipRect;

            Output vert(Input i)
            {
                Output o;
                o.position=UnityObjectToClipPos(i.position);
                o.local=i.position.xy;
                o.uv=i.uv;
                o.color=i.color;
                return o;
            }

            half4 frag(Output i):SV_Target
            {
                half4 trim=tex2D(_MainTex,i.uv);
                // Reduce the soft fringe of the original gold imprint in the
                // linear UI pass. Keep the opaque strokes and transparent gaps.
                trim.a=smoothstep(.25h,1.0h,trim.a);
                #ifdef UNITY_UI_CLIP_RECT
                trim.a*=UnityGet2DClipping(i.local,_ClipRect);
                #endif
                return trim*i.color;
            }
            ENDCG
        }
    }
}
