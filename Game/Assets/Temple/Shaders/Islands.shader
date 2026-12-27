Shader "Hourmorrow/Sanctuary/Bell islands"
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
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent-300" "RenderType"="Transparent" }
        Pass
        {
            Name "FirstLight"
            Tags { "LightMode"="UniversalForward" }
            Cull Back
            ZWrite On
            Blend SrcAlpha OneMinusSrcAlpha
            HLSLPROGRAM
            #pragma vertex CourtVertex
            #pragma fragment Artwork
            #pragma target 4.5
            #include "TempleCommon.hlsl"
            half4 Artwork(CourtOutput i):SV_Target
            {
                float3 c=dusk(i.tint.rgb*1.191)*float3(.971,.958,1.024)+float3(.044,.027,.021);
                return half4(c*_Exposure,saturate(i.tint.a));
            }
            ENDHLSL
        }
    }
}