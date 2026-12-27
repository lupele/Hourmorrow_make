Shader "Hourmorrow/Gold Echo"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite", 2D) = "white" {}
        _Age ("Age", Range(0,1)) = 0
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
                float _Age;
            CBUFFER_END
            struct Varyings { float4 clip : SV_POSITION; float2 uv : TEXCOORD0; };
            Varyings Vert(float4 position : POSITION, float2 uv : TEXCOORD0)
            {
                Varyings o;
                o.clip = TransformObjectToHClip(position.xyz);
                o.uv = uv;
                return o;
            }
            half4 Frag(Varyings i) : SV_Target
            {
                half4 tex = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, i.uv);
                half light = saturate(dot(tex.rgb, half3(.72, 1.85, .43)) + .15);
                half3 hue = lerp(half3(.85,.18,.003), half3(1,.84,.27), light);
                float2 pixel = floor(i.clip.xy * .45);
                half grain = frac(52.982 * frac(dot(pixel, float2(.0671,.00584))));
                half fade = (1 - smoothstep(.26,1.,_Age)) * smoothstep(-.14,.12,grain - _Age * _Age * _Age);
                return half4(hue, tex.a * .93 * fade);
            }
            ENDHLSL
        }
    }
}
