Shader "Hourmorrow/Gilded stone"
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
                float4 _GripRange;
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

            half4 Frag(Varyings i) : SV_Target
            {
                half4 ink = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, i.uv);
                half luminance = dot(ink.rgb, half3(.25,.63,.12));
                half chroma = max(ink.r - ink.b, 0.) / max(ink.r,.04);
                // Grade the carved stone toward slate, leaving saturated brass and its bevel intact.
                half brass = smoothstep(.73,.98,chroma) * smoothstep(.11,.6,ink.r);
                half3 slate = half3(.004,.009,.023) + half3(.154,.228,.35) * luminance;
                slate += half3(.16,.21,.25) * luminance * luminance;
                half3 surface = lerp(slate,ink.rgb * half3(.90,.78,.57),brass * .80);
                half grip = _GripRange.z * step(_GripRange.x,i.xy.x) * step(i.xy.x,_GripRange.y);
                half mark = grip * smoothstep(.18,.51,ink.r) * smoothstep(.11,.45,chroma);
                surface = lerp(surface, ink.rgb * half3(1.1,1.,.89), mark);
                return half4(surface,ink.a) * i.tint;
            }
            ENDHLSL
        }
    }
}
