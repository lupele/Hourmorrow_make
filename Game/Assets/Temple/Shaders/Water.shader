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
                float2 xy=p.xz-float2(.167,0);
                float r=max(.001,length(xy));
                float edge=smoothstep(2.06,2.42,length(p.xz));
                float t=_Time.y;
                float2 uv=i.screen.xy/i.screen.w;
                uv.y=1.-uv.y;
                // Wind moves across the old ripples. A secondary wave breaks their circular outline.
                float2 wind=float2(.163,-.102);
                float2 q=xy+wind*t*.311;
                float current=grain(float3(q*3.41,t*.14));
                float2 dir2=xy/r;
                float curl=sin(dot(q,float2(12.9,16.1))+1.9*current+.713*t);
                float ring=sin(r*27.23-t*2.12+current*2.719+curl*.41);
                float echo=sin(length(xy-float2(.564,.711))*19.723-1.287*t+current*3.219);
                float stipple=grain(float3(q*float2(14.65,42.36),t*.615));
                float wave=ring*exp(-.941*r)+.218*echo+.184*curl;
                float2 lift=dir2*(.059*wave)+float2(.012*curl+.011*echo,.009*ring+.012*curl);
                lift+=float2(.008,.023)*(stipple-.5);
                n=normalize(lerp(n,float3(lift.x,1.,lift.y),.89));
                float2 offset=lift*float2(.162,.372);
                float3 dir=reflect(-eye,n);
                float3 mirror=SAMPLE_TEXTURE2D(_CourtReflection,sampler_CourtReflection,saturate(uv+offset)).rgb;
                float3 below=lerp(float3(.031,.054,.061),float3(.047,.077,.089),saturate(current+.132));
                float sun=staticLight(p,n);
                float fresnel=pow(saturate(1.-dot(eye,n)),3.);
                float3 env=softSky(dir);
                float3 surface=lerp(env*.197,mirror,.873);
                surface=lerp(surface,dot(surface,float3(.24,.71,.05)).xxx,.186);
                float3 c=below*(.483+.243*sun)*(.865+.106*stipple);
                c+=surface*float3(1.154,1.036,.913)*(.278+.543*fresnel);
                float3 inlet=normalize(float3(.167,1.408,0)-p);
                float proximity=saturate(dot(dir,inlet));
                float dist2=length(xy);
                float glimmer=pow(proximity,35.)*exp(-dist2*.53);
                float fire=pow(saturate(dot(dir,normalize(SUNDIR))),219.)*sun;
                float3 shaft=normalize(float3(.167,.525,0)-p);
                float lampLine=pow(saturate(dot(dir,shaft)),224.)*saturate(1.-edge*.9);
                c+=HONEY*(.032*abs(wave)+.049*abs(stipple-.31))*(1.+.154*sun);
                c+=float3(1.,.613,.239)*(glimmer*1.8+lampLine*(.427+abs(wave)*2.9));
                c+=WARMWHITE*fire*3.92;
                c+=HONEY*.095*exp(-r*2.3);
                // Interleaved, short wave fronts catch the lip's reflected gold.
                float concentric=sin(47.3*r-3.932*t+current*1.34);
                float nearSide=exp(-2.11*abs(r-.61));
                float crest=pow(saturate(.43+.57*concentric),8.);
                c+=float3(.606,.366,.165)*crest*nearSide*(.1+.883*glimmer);
                c*=1.-.521*edge;
                return half4(c*_Exposure,1);
            }
            ENDHLSL
        }
    }
}
