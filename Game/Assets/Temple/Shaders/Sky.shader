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
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Geometry+402" "RenderType"="Opaque" }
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
            // Below the painted horizon the camera can look almost straight down.
            // Intersect world-space cloud layers so moving along a parapet gives parallax.
            float puff(float2 p)
            {
                float3 q=float3(p.x,3.17,p.y);
                return grain(q)*.57+grain(q*2.146)*.255+grain(q*4.739)*.122+grain(q*9.791)*.053;
            }
            float3 belowCourt(float3 ray)
            {
                float3 eye=GetCameraPositionWS();
                float2 floorView=ray.xz/max(.129,-ray.y);
                float2 p=(eye.xz+floorView*(11.25+eye.y))*.204;
                p+=float2(.0091,-.0053)*_Time.y;
                float upper=puff(p*.69);
                p+=floorView*(.207-.443*upper);
                float density=puff(p);
                float slope=density-puff(p+SUNDIR.xz*.218);
                float2 uv=float2(.449+.321*sin(.231*p.x+.176*density),
                    .187+.166*sin(.521*p.y+.571*upper));
                float3 plume=SAMPLE_TEXTURE2D_LOD(_Clouds,sampler_Clouds,uv,.38).rgb;
                float lit=smoothstep(.245,.851,density+slope*.791);
                float3 cloud=lerp(float3(.137,.141,.327),float3(.954,.682,.528),lit);
                cloud=lerp(cloud,plume,.51);
                return lerp(float3(.351,.303,.482),cloud,.88);
            }

            half4 Artwork(CourtOutput i):SV_Target
            {
                float2 d=i.uv.xy-float2(.75038,.51116);
                d.x*=3.;
                float r=length(d);
                float3 c1=SAMPLE_TEXTURE2D(_Clouds,sampler_Clouds,i.uv.xy).rgb;
                // Two overlapping strips cover the reverse view. Neither strip stalls at a pole.
                float a=(i.uv.x-.5)*2.177;
                float t=a*(4./6.283185)+.784+.0064*sin(_Time.y*.073);
                float v=i.uv.w;
                float u=frac(t);
                float2 uvA=float2(.035+.64*u,v+.0055*sin(a*3.));
                float2 uvB=float2(.067+.536*frac(t+.5),v+.0118*cos(a*2.));
                float2 footprint=float2(.606*t,v);
                float3 cloudA=SAMPLE_TEXTURE2D_GRAD(_Clouds,sampler_Clouds,uvA,ddx(footprint),ddy(footprint)).rgb;
                float3 cloudB=SAMPLE_TEXTURE2D_GRAD(_Clouds,sampler_Clouds,uvB,ddx(footprint),ddy(footprint)).rgb;
                float3 c2=lerp(cloudB,cloudA,smoothstep(.077,.378,.5-abs(u-.5)));
                float3 c=lerp(c1,c2,i.tint.r);
                c=lerp(c,float3(.097,.207,.562),i.tint.g);
                float3 ray=normalize(i.world-GetCameraPositionWS());
                [branch] if(i.tint.b>.001) c=lerp(c,belowCourt(ray),i.tint.b);
                float luma=dot(c,float3(.222,.704,.074));
                c=lerp(luma.xxx,c,.771);
                c=dusk(c*1.498)*.866+float3(.052,.029,.026);
                c*=float3(1.016,1.002,.976);
                c+=float3(.371,.146,.033)*exp(-7.81*r)+float3(.51,.26,.082)*exp(-22.7*r);
                c+=float3(3.587,2.934,2.16)*(1-smoothstep(.011,.018,r));
                return half4(morning(c*_Exposure,i.world,i.position.xy),1);
            }
            ENDHLSL
        }
    }
}
