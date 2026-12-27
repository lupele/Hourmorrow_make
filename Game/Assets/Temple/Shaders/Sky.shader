Shader "Hourmorrow/Sanctuary/Dawn sky"
{
    Properties
    {
        [NoScaleOffset] _Clouds ("First light", 2D) = "white" {}
        [NoScaleOffset] _SunDepth ("Sun depth", 2D) = "black" {}
        [NoScaleOffset] _GroundLight ("Courtyard occlusion", 2D) = "white" {}
        _Tint ("Linear pigment", Vector) = (1,1,1,1)
        _Surface ("Metal - roughness - radiance - surface", Vector) = (0,0.7,0,0)
        _Exposure ("Exposure", Range(0.4,2.5)) = 1
        _Actor ("Use skinned surface", Float) = 0
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Background" "RenderType"="Opaque" }
        Pass
        {
            Name "FirstLight"
            Tags { "LightMode"="UniversalForward" }
            Cull Off
            ZWrite Off
            
            HLSLPROGRAM
            #pragma vertex CourtVertex
            #pragma fragment Artwork
            #pragma target 4.5
            #include "TempleCommon.hlsl"
            half4 Artwork(CourtOutput i):SV_Target
            {
                float2 d=i.uv.xy-float2(.75038,.51116);
                d.x*=3.;
                float r=length(d);
                float3 c1=SAMPLE_TEXTURE2D(_Clouds,sampler_Clouds,i.uv.xy).rgb;
                float3 c2=SAMPLE_TEXTURE2D(_Clouds,sampler_Clouds,i.uv.zw).rgb;
                float3 c=lerp(c1,c2,i.tint.r);
                c=lerp(c,float3(.097,.207,.562),i.tint.g);
                c=lerp(c,float3(.31,.285,.529),i.tint.b);
                float luma=dot(c,float3(.222,.704,.074));
                c=lerp(luma.xxx,c,.797);
                c=dusk(c*1.372)*.876+float3(.039,.026,.032);
                c+=float3(.33,.129,.044)*exp(-8.55*r)+float3(.36,.21,.083)*exp(-29.3*r);
                c+=float3(3.587,2.934,2.16)*(1-smoothstep(.011,.018,r));
                return half4(c*_Exposure,1);
            }
            ENDHLSL
        }
    }
}