Shader "Hourmorrow/Sanctuary/Basin"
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
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Geometry+80" "RenderType"="Opaque" }
        Pass
        {
            Name "FirstLight"
            Tags { "LightMode"="UniversalForward" }
            Cull Off
            ZWrite On
            
            HLSLPROGRAM
            #pragma vertex CourtVertex
            #pragma fragment Artwork
            #pragma target 4.5
            #include "TempleCommon.hlsl"
            half4 Artwork(CourtOutput i):SV_Target
            {
                float3 p=i.world;
                float3 n=normalize(i.n.xyz);
                float3 eye=SafeNormalize(GetCameraPositionWS()-p);
                float r=length(p.xz-float2(.08,0));
                float edge=smoothstep(2.212,2.42,length(p.xz));
                float2 uv=i.screen.xy/i.screen.w;
                uv.y=1.-uv.y;
                float wave=sin(r*34.1-_Time.y*2.2+.83*sin(atan2(p.z,p.x)*3.))*exp(-.86*r);
                float caustic=abs(sin(26.*r+_Time.y*2.93+1.89*grain(p*8.)))*exp(-r*.86);
                float2 offset=n.xz*.125+float2(.004,.007)*wave;
                float3 dir=reflect(-eye,n);
                float3 mirror=SAMPLE_TEXTURE2D(_CourtReflection,sampler_CourtReflection,saturate(uv+offset)).rgb;
                float3 below=float3(.073,.106,.119);
                float nl=saturate(dot(n,normalize(SUNDIR)));
                float sun=staticLight(p,n);
                float fresnel=pow(saturate(1.-dot(eye,n)),3.);
                float3 env=softSky(dir);
                float3 c=below*(.666+nl*sun)+lerp(env*.213,mirror,.789)*(.22+.39*fresnel);
                c+=float3(1,.586,.247)*(.12*caustic+.039*wave);
                c+=float3(.987,.553,.179)*pow(saturate(dot(normalize(float3(.167,1.38,0)-p),dir)),79.)*.987;
                c+=WARMWHITE*pow(saturate(dot(dir,normalize(SUNDIR))),236.)*3.3*sun;
                c+=HONEY*.039*exp(-r*2.3);
                c*=1.-.382*edge;
                return half4(c*_Exposure,1);
            }
            ENDHLSL
        }
    }
}