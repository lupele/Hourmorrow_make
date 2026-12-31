Shader "Hourmorrow/Study ledges"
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
                float4 _StudyEdge; // authored edge, direction into the bank, study number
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

            float grain(float2 p)
            {
                float3 q = frac(float3(p.xyx) * float3(.1031,.1030,.0973));
                q += dot(q, q.yzx + 33.33);
                return frac((q.x+q.y)*q.z);
            }

            half4 Frag(Varyings i) : SV_Target
            {
                float2 d = (i.xy - _StudyEdge.xy) * float2(_StudyEdge.z,-1);
                float x = max(0.,d.x), y = d.y;
                clip(y + .006);
                float n = grain(floor(d * 48.));
                int style = (int)_StudyEdge.w;
                half3 light = half3(1.,.78,.37);
                half3 color = half3(.013,.025,.05);
                half alpha = 1.;
                half4 stone = SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,i.uv);
                if (style == 0)
                {
                    // Cut-paper skyline in negative. Keep the top a single continuous rule.
                    float col = floor(x * 2.2);
                    float depth = grain(float2(col,42.));
                    float2 panel = frac(d * float2(5.1,6.6));
                    float window = step(.29,panel.x)*step(.32,panel.y);
                    float print = step(.57,grain(floor(d * float2(5.1,6.6))));
                    color = lerp(half3(.007,.012,.052),half3(.025,.021,.29),depth);
                    color += half3(.30,.31,.46) * window * (.065 + .55 * print) * step(.33,y);
                    color = lerp(color,half3(.90,.84,.79),step(y,.19 + n*.049));
                    color += step(.96,frac(x*2.2)) * half3(.15,.14,.34);
                    alpha = 1. - smoothstep(0.,.036,y - 1.05 - 3.8*depth);
                }
                else if (style == 1)
                {
                    float2 p = frac(d * float2(.86,1.06));
                    float cavity = step(.234,p.x)*step(p.x,.766)*step(.29,p.y);
                    float wall = step(.766,p.x)*.56;
                    color = lerp(half3(.223,.038,.125),half3(.59,.86,.59),step(y,.944));
                    color *= (1.-wall)*(1. - .87*cavity);
                    color = lerp(color,half3(1.,.126,.036),step(abs(y-.16),.032));
                    alpha = lerp(1.,.25,cavity);
                    light = half3(.92,1.,.74);
                }
                else if (style == 2)
                {
                    float cut = frac(x*.31-y*.43);
                    float dotMask = step(length(frac(d*9.)-.5),.265);
                    color = lerp(half3(.008,.006,.006),half3(.96,.73,.44),step(cut,.41));
                    color = lerp(color,half3(.8,.015,.006),step(cut,.305));
                    color *= 1.- .79 * dotMask * step(.06,cut);
                    color = lerp(color,half3(.013,.01,.008),step(y,.23));
                    alpha = step(y,1.3+x*.53);
                    light = half3(1.,.85,.60);
                }
                else if (style == 3)
                {
                    float2 p = abs(frac(d*float2(.73,1.12))-.5);
                    float concrete = .35 + .24*grain(floor(d*float2(115.,5.))) + .32*n;
                    float hole = 1.-smoothstep(.022,.038,length(p-.33));
                    color = half3(.076,.113,.135)*concrete*(1.-.81*hole);
                    color *= 1.-.71*step(.49,max(p.x,p.y));
                    color = lerp(color,half3(1.,.234,.025),step(abs(x-.20),.023)*step(y,1.54));
                    light = half3(.78,.94,1.);
                }
                else if (style == 4 || style == 8)
                {
                    float2 panel = frac(d * float2(1.66,1.28))-.5;
                    float window = 1.-smoothstep(.21,.25,length(panel * float2(1.52,1.)));
                    half3 frame = style == 4 ? half3(.018,.014,.096) : half3(.285,.417,.472);
                    color = frame*(1. + .33*cos(41.*y)) + half3(.15,.27,.43)*window;
                    color += half3(.08,.72,.93)*step(abs(y-.19),.02);
                    color += half3(.97,.05,.13)*step(abs(y-.62),.024);
                    color += step(y,.122)*half3(.44,.52,.50);
                    alpha = step(y,.763 + .46 * x);
                    light = half3(.48,1.,1.);
                }
                else
                {
                    // Sea arches and the two observatory settings retain the hand-drawn stone.
                    color = stone.rgb;
                    alpha = stone.a;
                    if (style == 5) color *= half3(.36,1.12,1.46);
                    if (style == 6) color *= half3(.55,.64,.65);
                    if (style == 7) color = color * half3(1.72,1.6,1.14) + half3(.09,.071,.04);
                }
                color *= (.84 + n * .30) * (1. - .43*smoothstep(.23,3.1,y));
                color = lerp(color,light,1.-smoothstep(.045,.074,y));
                return half4(color,alpha);
            }
            ENDHLSL
        }
    }
}
