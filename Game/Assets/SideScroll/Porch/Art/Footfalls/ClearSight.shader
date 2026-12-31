Shader "Hourmorrow/Porch foreground"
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
            CBUFFER_START(UnityPerMaterial)
                float4 _Keeper;
                float4 _Start;
                float4 _Step;
                float4 _Goal;
                float4 _Wall;
            CBUFFER_END
            struct Varyings
            {
                float4 clip : SV_POSITION;
                float2 uv : TEXCOORD0;
                half4 tint : COLOR;
                float2 xy : TEXCOORD1;
            };

            Varyings Vert(float4 position : POSITION, float2 uv : TEXCOORD0, half4 color : COLOR)
            {
                Varyings o;
                o.clip = TransformObjectToHClip(position.xyz);
                o.uv = uv;
                o.tint = color;
                o.xy = TransformObjectToWorld(position.xyz).xy;
                return o;
            }

            // Each rectangle stores center.xy and half size.zw in room space.
            float clearance(float2 p, float4 box)
            {
                float2 d = max(abs(p - box.xy) - box.zw, 0.);
                return dot(d, d);
            }

            half4 Frag(Varyings i) : SV_Target
            {
                half4 ink = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, i.uv) * i.tint;
                float ledge = min(clearance(i.xy, _Start), clearance(i.xy, _Step));
                ledge = min(ledge, min(clearance(i.xy, _Goal), clearance(i.xy, _Wall)));
                float empty = min(ledge, clearance(i.xy, _Keeper));
                ink.a *= smoothstep(.001, .58, empty);
                return ink;
            }
            ENDHLSL
        }
    }
}
