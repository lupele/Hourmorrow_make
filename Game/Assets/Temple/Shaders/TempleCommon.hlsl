#ifndef HOURMORROW_SANCTUARY
#define HOURMORROW_SANCTUARY
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

TEXTURE2D(_Clouds); SAMPLER(sampler_Clouds);
TEXTURE2D(_SunDepth); SAMPLER(sampler_SunDepth);
TEXTURE2D(_GroundLight); SAMPLER(sampler_GroundLight);
TEXTURE2D(_CourtReflection); SAMPLER(sampler_CourtReflection);
float4 _TempleFoot;
float _TempleResonance;
CBUFFER_START(UnityPerMaterial)
float4 _Tint;
float4 _Surface;
float _Actor;
float _Exposure;
CBUFFER_END

static const float3 SUNDIR=float3(.791844,.319715,.521450);
static const float3 SUNCOLOR=float3(1.0,.556,.235);
static const float3 SKYLIGHT=float3(.282,.283,.375);
static const float3 HONEY=float3(1,.421,.069);
static const float3 WARMWHITE=float3(1,.815,.571);

struct CourtInput
{
    float4 vertex:POSITION;
    float4 normal:NORMAL;
    float4 tint:COLOR;
    float4 uv:TEXCOORD0;
    float4 data:TEXCOORD1;
};
struct CourtOutput
{
    float4 position:SV_POSITION;
    float3 world:TEXCOORD0;
    float4 n:TEXCOORD1;
    float4 tint:TEXCOORD2;
    float4 uv:TEXCOORD3;
    float4 data:TEXCOORD4;
    float4 screen:TEXCOORD5;
};

float random1(float3 q)
{
    q=frac(q*.1031);
    q+=dot(q,q.yzx+33.33);
    return frac((q.x+q.y)*q.z);
}
float grain(float3 q)
{
    float3 a=floor(q), t=frac(q);
    t=t*t*(3.-2.*t);
    float4 near4=float4(random1(a),random1(a+float3(1,0,0)),random1(a+float3(0,1,0)),random1(a+float3(1,1,0)));
    a.z+=1.;
    float4 far4=float4(random1(a),random1(a+float3(1,0,0)),random1(a+float3(0,1,0)),random1(a+float3(1,1,0)));
    float4 b=lerp(near4,far4,t.z);
    float2 r=lerp(b.xz,b.yw,t.x);
    return lerp(r.x,r.y,t.y);
}
float2 drift(float3 p)
{
    return float2(sin(dot(p,float3(1.837,1.53,.711))+_Time.y*1.44),sin(dot(p,float3(.872,-1.611,1.414))+_Time.y*1.174));
}

CourtOutput CourtVertex(CourtInput i)
{
    CourtOutput o=(CourtOutput)0;
    float3 p=TransformObjectToWorld(i.vertex.xyz);
    float3 n=TransformObjectToWorldNormal(i.normal.xyz);
    bool actor=_Actor>.5;
    float4 data=actor?_Surface:float4(i.data.xy,i.data.z*i.data.z*16,round(i.data.w*255));
    float4 tint=actor?_Tint:float4(i.tint.rgb*i.tint.rgb,i.tint.a);
    float k=data.w;
    if(k==3){
        float height=smoothstep(.05,4.1,p.y);
        float2 flutter=drift(p);
        p.xz+=flutter*(.003+.031*height);
        p.y+=flutter.x*(.001+.008*height);
        n.xz+=flutter*(.02+.041*height);
        n=normalize(n);
    }
    if(k==8&&p.y>.1){
        float2 flutter=drift(p*2.6);
        float extent=smoothstep(.235,.64,length(p.xz-float2(.167,0)));
        p+=float3(flutter.x,flutter.y,flutter.x*.32)*extent*.031;
        data.z*=.76+.24*sin(_Time.y*2.1+dot(p,float3(178,389,271)));
    }
    if(k==34){
        float t=saturate((p.y-.888)*3.62);
        p.x+=.026*sin(t*7.2-1.7*_Time.y)*t;
        p.y+=.019*sin(_Time.y*2.1+t*4)*t;
        tint.a*=1.0-smoothstep(.55,1.,t);
    }
    if(k==32){
        float2 d=p.xz-float2(.08,0);
        float r=length(d);
        float fall=exp(-1.48*abs(r-.36));
        float a=r*38.82-3.4*_Time.y;
        p.y+=.0029*sin(a)*fall;
        n=normalize(lerp(n,float3(-d.x*.11*cos(a)/max(r,.05)*fall,1,-d.y*.11*cos(a)/max(r,.05)*fall),.53));
    }
    o.position=TransformWorldToHClip(p);
    o.world=p;
    o.n=float4(n,actor?1.:i.normal.w);
    o.tint=tint;
    o.uv=i.uv;
    o.data=data;
    o.screen=ComputeScreenPos(o.position);
    return o;
}

float groundAt(float2 p)
{
    if(p.y< -5.61)return -.1024;
    if(p.y< -5.354)return -.0512;
    if(p.x> -6.1&&p.x< -1.18&&p.y>4.09)return p.y<4.346?.0512:.1024;
    return 0;
}
// The projection exactly matches the orthographic sun survey used by Daybreak.cs.
float staticLight(float3 p,float3 n)
{
    float3 L=normalize(float3(sin(radians(56.6)),.3374,cos(radians(56.6))));
    float3 u=normalize(cross(float3(0,1,0),L)),v=cross(L,u);
    float ndl=abs(dot(L,n));
    p+=n*(.004+.005*(1.-ndl));
    float2 uv=float2(dot(p,u),dot(p,v))/22.+.5;
    float ref=dot(p,L)+.0078;
    float reach=0;
    const float2 offsets[10]={float2(.122,.186),float2(-.298,.083),float2(.177,-.374),float2(.226,.413),float2(-.49,-.11),
        float2(-.173,.617),float2(.679,-.349),float2(-.742,-.551),float2(.863,.413),float2(-.204,-.918)};
    float width=.00118;
    [unroll]for(int t=0;t<4;t++)
    {
        float h=(SAMPLE_TEXTURE2D_LOD(_SunDepth,sampler_SunDepth,uv+offsets[t]*width,0).r*65535.-32768.)/2730.;
        reach=max(reach,h-ref);
    }
    float radius=min(.00448,.00047+.00073*reach);
    float light=0;
    [unroll]for(int j=0;j<10;j++)
    {
        float2 off=offsets[j]*radius;
        float h=(SAMPLE_TEXTURE2D_LOD(_SunDepth,sampler_SunDepth,uv+off,0).r*65535.-32768.)/2730.;
        float bias=min(.052,radius*18.6*(1.-ndl));
        light+=smoothstep(-.006,.003,ref+bias-h);
    }
    return light*.1;
}
float glint(float3 n,float3 v,float3 l,float power)
{
    return pow(saturate(dot(n,normalize(l+v))),power);
}
float poolLight(float3 p,float3 q,float r)
{
    float3 d=p-q;
    return r*r/(r*r+dot(d,d));
}
float3 softSky(float3 d)
{
    float a=atan2(d.x,d.z);
    float e=asin(clamp(d.y,-1,1));
    float2 uv=float2(.5+a/2.177,.488+e/.717);
    float2 reverse=float2(.331+.312*sin(2.*a+.462),uv.y);
    float3 c=lerp(SAMPLE_TEXTURE2D_LOD(_Clouds,sampler_Clouds,uv,2).rgb,SAMPLE_TEXTURE2D_LOD(_Clouds,sampler_Clouds,reverse,2).rgb,smoothstep(.765,1.009,abs(a)));
    c=lerp(c,float3(.097,.207,.562),smoothstep(.202,.396,e));
    return lerp(c,float3(.31,.285,.529),smoothstep(.185,.374,-e));
}
// Integrate sunlight between the lens and the first surface. The light shaft
// narrows behind masonry and foliage because it uses the same measured sun depth.
float3 morning(float3 color,float3 pos,float2 pixel)
{
    float3 view=pos-GetCameraPositionWS();
    float len=max(.001,length(view));
    view/=len;
    float forwardLight=pow(saturate(dot(view,SUNDIR)),4.);
    float reach=min(16.2,len);
    float3 u=normalize(cross(float3(0,1,0),SUNDIR));
    float3 v=normalize(cross(SUNDIR,u));
    float3 d=view*(reach/16.);
    float jit=frac(52.982*frac(dot(floor(pixel),float2(.06711056,.00583715))));
    float3 q=GetCameraPositionWS()+d*(.21+.58*jit);
    float clear=0;
    [unroll]for(int j=0;j<16;j++){
        float2 uv=float2(dot(q,u),dot(q,v))/22.+.5;
        float z=SAMPLE_TEXTURE2D_LOD(_SunDepth,sampler_SunDepth,uv,0).r;
        float reference=(dot(q,SUNDIR)*2730.+32768.)/65535.;
        float range=1.-smoothstep(6.6,10.4,length(q.xz));
        float altitude=(1.-smoothstep(2.9,6.688,q.y))*smoothstep(-.353,.224,q.y);
        float sun=smoothstep(-.00128,.00118,reference-z);
        clear+=sun*range*altitude;
        q+=d;
    }
    clear*=reach/16.;
    float3 dust=float3(1.,.598,.251)*(.00239+.01289*forwardLight);
    return color+clear*dust*saturate(1.-color*.591);
}
float3 dusk(float3 c)
{
    // Roll off warm stone and shaded cloth separately from emissive glints.
    return c*(1.+c*.166)/(1.+c*.587);
}
#endif
