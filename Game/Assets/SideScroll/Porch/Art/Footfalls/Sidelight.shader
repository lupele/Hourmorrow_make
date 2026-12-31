Shader "Hourmorrow/Keeper moonlight"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite", 2D) = "white" {}
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" }
        Cull Off ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
        Pass
        {
            Tags { "LightMode"="Universal2D" }
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);

            struct Varyings
            {
                float4 clip : SV_POSITION;
                float2 uv : TEXCOORD0;
                half4 tint : COLOR;
            };

            Varyings Vert(float4 position : POSITION, float2 uv : TEXCOORD0, half4 color : COLOR)
            {
                Varyings o;
                o.clip = TransformObjectToHClip(position.xyz);
                o.uv = uv;
                o.tint = color;
                return o;
            }

            // A narrow, cool reflected rim. The center keeps the warmth of the original drawing.
            half4 Frag(Varyings i) : SV_Target
            {
                float2 dx = ddx(i.uv) * 1.06;
                float2 dy = ddy(i.uv) * 1.06;
                half4 ink = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, i.uv);
                half top = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, i.uv + dy).a;
                half left = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, i.uv - dx).a;
                half right = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, i.uv + dx).a;
                half under = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, i.uv - dy).a;
                half rim = saturate(ink.a - min(min(left, right), min(top, under)));
                half warmth = smoothstep(.012, .16, ink.r - ink.b);
                half3 dyed = ink.rgb * lerp(half3(.77,.96,1.5), half3(1.34,1.22,1.17), warmth);
                half3 light = lerp(half3(.38,.60,.81), half3(.97,.70,.32), warmth);
                half3 color = dyed + light * rim * rim * .44;
                return half4(color * i.tint.rgb, ink.a * i.tint.a);
            }
            ENDHLSL
        }
    }
}
