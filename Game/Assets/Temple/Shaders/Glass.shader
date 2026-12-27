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
                float alpha=.023+.596*f+.831*gleam;
                if(i.data.w==34)return half4(WARMWHITE*.988,i.tint.a);
                return half4((color*(.64+.78*f)+WARMWHITE*gleam*2.7)*_Exposure,saturate(alpha));
            }
            ENDHLSL
        }
    }
}