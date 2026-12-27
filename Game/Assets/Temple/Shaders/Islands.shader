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
                float3 p=i.world;
                float3 view=normalize(GetCameraPositionWS()-p);
                float3 n=normalize(i.n.xyz);
                float falloff=saturate((78.-distance(GetCameraPositionWS(),p))*.023);
                float sun=saturate(dot(n,SUNDIR));
                float rim=pow(1.-saturate(dot(view,n)),2.)*saturate(dot(n,SUNDIR)+.29);
                float grit=grain(p*float3(3.79,11.79,3.79));
                float facing=pow(saturate(dot(-view,normalize(float3(.686,.106,.692)))),8.);
                float rock=saturate(1.-n.y);
                float crystals=pow(saturate((grit-.34)*2.),3.)*rock;
                c*=1.+falloff*(.134*(grit-.53)+.27*(sun-.24));
                c+=float3(1.,.548,.21)*falloff*(.191*sun+.091*crystals+.235*rim)*(.64+facing);
                // Low wind-swept mist hides the roots, with height and parallax in world space.
                float3 q=p*float3(.257,.354,.205);
                q.x+=_Time.y*.039;
                float w=grain(q+float3(0,0,3.9))*.68+grain(q*2.7)*.32;
                float steam=1.-smoothstep(-3.88,-.356,p.y-2.25*(w-.5));
                c=lerp(c,float3(.519,.416,.514)+float3(.237,.143,.046)*facing,steam*.49);
                return half4(c*_Exposure,saturate(i.tint.a*(1.-steam*.619)));
            }
            ENDHLSL
        }
    }
}
