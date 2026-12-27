Shader "Hourmorrow/Sanctuary/Crystal"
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
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent" }
        Pass
        {
            Name "FirstLight"
            Tags { "LightMode"="UniversalForward" }
            Cull Off
            ZWrite Off
            Blend SrcAlpha OneMinusSrcAlpha
            HLSLPROGRAM
            #pragma vertex CourtVertex
            #pragma fragment Artwork
            #pragma target 4.5
            #include "TempleCommon.hlsl"
            half4 Artwork(CourtOutput i):SV_Target
            {
                float3 p=i.world;
                float3 n=normalize(i.n.xyz);
                float3 view=SafeNormalize(GetCameraPositionWS()-p);
                float f=pow(saturate(1.-abs(dot(n,view))),2.278);
                float3 dir=reflect(-view,n);
                float gleam=pow(saturate(dot(dir,normalize(SUNDIR))),132.)+pow(saturate(dot(dir,normalize(float3(.014,.783,.692)))),63.)*.622;
                float3 color=lerp(softSky(dir),float3(1,.822,.604),.518);
                float alpha=.041+.646*f+.831*gleam;
                int kind=(int)round(i.data.w);
                if(kind==34)return half4(WARMWHITE*1.35,i.tint.a*1.64);
                if(kind==35){
                    float y=p.y-(p.x<-6.?2.9761:p.x>0.?3.1157:2.6274);
                    float flicker=.922+.051*sin(_Time.y*4.16+3.*p.x)+.029*sin(_Time.y*10.7);
                    float warm=exp(-y*y*67.)*flicker;
                    float3 amber=float3(1,.418,.091)*(.689+1.546*warm);
                    return half4(amber+WARMWHITE*(1.197*gleam+.421*f),.206+.149*f);
                }
                if(kind==33&&abs(p.z)<.27&&abs(p.x-.167)<.27){
                    float waist=exp(-14.*abs(p.y-1.405));
                    float rim=pow(saturate(1.-abs(dot(n,view))),.721);
                    float3 honey=float3(1.,.469,.113);
                    color=lerp(color,honey,.17)+honey*(rim*.436+waist*1.82);
                    alpha+=.074+.139*waist;
                }
                return half4((color*(.79+.921*f)+WARMWHITE*gleam*3.12)*_Exposure,saturate(alpha));
            }
            ENDHLSL
        }
    }
}