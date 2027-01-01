Shader "HearthClone/Compatibility/In Play Ice"
{
    Properties
    {
        _MainTex ("Source paint", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
        _DiffuseColor ("Shell diffuse", Color) = (1,1,1,1)
        _SpecularColor ("Shell reflection", Color) = (0,0,0,0)
        _RimPower ("Shell rim exponent", Float) = 1
        _ReflectionPower ("Shell reflection weight", Float) = 0
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent" }
        Pass
        {
            Tags { "LightMode"="SRPDefaultUnlit" }
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);
            CBUFFER_START(UnityPerMaterial)
                float4 _MainTex_ST, _Color, _DiffuseColor, _SpecularColor;
                float _RimPower, _ReflectionPower;
            CBUFFER_END

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                float3 normalWS : TEXCOORD1;
                float3 viewWS : TEXCOORD2;
            };

            Varyings vert(float3 positionOS : POSITION, float3 normalOS : NORMAL, float2 uv : TEXCOORD0)
            {
                Varyings o;
                float3 world = TransformObjectToWorld(positionOS);
                o.positionCS = TransformWorldToHClip(world);
                o.uv = TRANSFORM_TEX(uv, _MainTex);
                o.normalWS = TransformObjectToWorldNormal(normalOS);
                o.viewWS = GetWorldSpaceViewDir(world);
                return o;
            }

            half4 frag(Varyings i) : SV_Target
            {
                half4 paint = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, i.uv) * _Color;
                // The supplied ice shell has opaque diffuse pixels. Approximate its
                // reflection with the exported rim and specular parameters. The two
                // interior materials use their texture alpha without a reflection.
                if (_ReflectionPower > 0)
                {
                    float facing = saturate(dot(normalize(i.normalWS), normalize(i.viewWS)));
                    float rim = _ReflectionPower * pow(1 - facing, _RimPower);
                    paint *= _DiffuseColor;
                    paint.rgb += rim * _SpecularColor.rgb;
                    paint.a = saturate(paint.a + rim);
                }
                return paint;
            }
            ENDHLSL
        }
    }
}
