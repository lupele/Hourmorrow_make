Shader "Hourmorrow/Sanctuary/Stone and silk"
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
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry" "UniversalMaterialType"="Lit" }
        Pass
        {
            Name "Dawn"
            Tags { "LightMode"="UniversalForward" }
            Cull Off
            ZWrite On
            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex CourtVertex
            #pragma fragment ShadeCourt
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #include "TempleCommon.hlsl"

            float3 lantern(float3 p, float3 n, float3 loc, float r)
            {
                float3 d=loc-p;
                float ndl=.17+.83*saturate(dot(n,normalize(d)));
                return HONEY*ndl*(r*r/(dot(d,d)+.065));
            }
            half4 ShadeCourt(CourtOutput i, FRONT_FACE_TYPE facing: FRONT_FACE_SEMANTIC):SV_Target
            {
                float3 p=i.world;
                float3 v=SafeNormalize(GetCameraPositionWS()-p);
                float3 n=normalize(i.n.xyz)*IS_FRONT_VFACE(facing,1,-1);
                float3 base=i.tint.rgb;
                float metal=i.data.x;
                float rough=i.data.y;
                float emit=i.data.z;
                int k=(int)round(i.data.w);
                float ao=i.n.w;
                float3 sun=normalize(SUNDIR);
                float dist=distance(p,GetCameraPositionWS());
                // Keep a clear sight line through soft foreground foliage, including the
                // hanging tips above the stone collider when the camera tilts down.
                if(_Actor<.5 && (k==3||k==4) && dist<2.41){
                    float3 focus=_TempleFoot.xyz+float3(0,1.064,0);
                    float3 target=focus-GetCameraPositionWS();
                    float along=dot(p-GetCameraPositionWS(),normalize(target));
                    float gap=length((p-GetCameraPositionWS())-normalize(target)*along);
                    float beam=smoothstep(.21,.56,gap)*(1.-step(length(target)-.72,along));
                    float visible=smoothstep(.52,.87,dist);
                    visible*=max(beam,max(step(length(target)-.72,along),smoothstep(1.56,2.41,dist)));
                    float noise=frac(52.982*frac(dot(floor(i.position.xy),float2(.06711056,.00583715))));
                    clip(visible-noise-.00001);
                }
                float close=saturate(1.53-dist*.121);
                float3 dx=ddx(p),dy=ddy(p);
                float3 tangent=cross(dy,n);
                float3 bitangent=cross(n,dx);
                float grainHeight=0;
                float footprint=max(length(dx),length(dy));
                float fine=(1.-smoothstep(.0032,.0175,footprint))*close;
                float mid=(1.-smoothstep(.011,.047,footprint))*close;
                [branch] if(k==1){
                    float3 s=p*float3(1.44,3.9,1.28);
                    float stone=grain(s)*.54+grain(s*3.81)*.26+grain(s*8.4)*.20;
                    float grit=grain(p*21.79);
                    float pores=grain(p*76.46);
                    float strata=grain(p*float3(.783,18.46,2.64)+1.8*stone);
                    float age=lerp(.87,.64,1.-smoothstep(.016,.29,abs(p.y-groundAt(p.xz))));
                    float wear=.814+.438*(stone-.477)+.106*(grit-.49)*mid+.136*(strata-.522);
                    float crust=(1.-smoothstep(.102,.346,pores))*fine;
                    base*=lerp(float3(.858,.742,.658),float3(1.093,1.075,1.064),saturate(stone*1.37-.17));
                    base*=max(.23,wear-.166*crust);
                    float discolour=saturate((grain(s*1.89+float3(3,9,7))-.637)*4.);
                    base=lerp(base,base*float3(.873,.838,.731),discolour*age);
                    // Sawn layers follow the flags, while moisture and lichen creep up from the soil.
                    float bottom=1.-smoothstep(.021,.302+.112*stone,abs(p.y-groundAt(p.xz)));
                    float waterline=bottom*saturate(1.-abs(n.y)*1.52);
                    float capillary=smoothstep(.50,.723,discolour*.17+stone*.64+grit*.36);
                    float stains=saturate(waterline*(.25+.96*capillary)+bottom*(1.-ao)*.57);
                    base=lerp(base,base*float3(.471,.563,.271),stains);
                    float vein=abs(stone+.041*strata+.017*grit-.516);
                    float flake=1.-smoothstep(.0006,.0047+fwidth(vein)*.29,vein);
                    base+=float3(.052,.035,.016)*flake*discolour*mid;
                    base*=lerp(.97,1.01,pores);
                    rough=.756-.153*grit+.1*stains;
                    grainHeight=(.00139*grit+.00089*strata)*mid+(.000247*pores-.00025*crust)*fine;
                }
                [branch] if(k==2){
                    float salt=grain(p*8.07)*.818+.182*grain(p*41.);
                    float grit=grain(p*134.);
                    base=lerp(float3(.065,.109,.089),base*(.786+salt*.416),smoothstep(.066,.319,salt));
                    rough=clamp(rough+.074-.158*salt,.136,.58);
                    grainHeight=.000091*grit*fine;
                }
                [branch] if(k==3&&i.uv.z>.5){
                    float lateral=abs(i.uv.x);
                    float blade=saturate(i.uv.y);
                    int form=(int)round(i.uv.z);
                    float dVein=max(fwidth(i.uv.x),.007);
                    float primary=1.-smoothstep(.008,.026+dVein*.73,lateral);
                    float arch=sqrt(lateral+.013)*(.228+blade*.119);
                    float side=blade-arch+sin(blade*11.4)*lateral*.036;
                    float fan=atan2(i.uv.x,blade+.167)*2.673;
                    float ridgeLine=form==3?fan:form==2?i.uv.x*2.73:side*(3.61+i.uv.w*1.424);
                    float edge=abs(frac(ridgeLine+.5)-.5);
                    float rib=(1.-smoothstep(.012,.044+fwidth(ridgeLine)*.5,edge))*saturate(1.-lateral*.82);
                    float e=1.-smoothstep(.066,.243,dVein);
                    float streak=saturate(primary+rib*.658)*e;
                    float mottled=grain(float3(i.uv.xy*11.2,i.uv.w*7.));
                    float pigmentMix=lerp(.86,1.15,mottled);
                    if(form==2){
                        base*=lerp(float3(.883,.664,.282),float3(1.,1.,1.),smoothstep(0.,.516,blade));
                        base*=.97+.066*pigmentMix+.06*streak;
                    }else{
                        base*=lerp(1.,pigmentMix,e)*lerp(.875,1.158,saturate(lateral*.47+blade*.56));
                        base+=float3(.123,.114,.038)*streak*(.99-.45*blade);
                    }
                    grainHeight=.000384*streak+.000146*mottled*e;
                }
                [branch] if(k==4){
                    float3 uv=float3(i.uv.x*32.,i.uv.y*4.67,1.18);
                    float stria=grain(uv+grain(uv*.39)*1.7)+.284*grain(uv*2.34);
                    float seam=abs(frac(stria*3.6+uv.x*.33)-.5);
                    float cut=(1.-smoothstep(.012,.061+fwidth(seam)*.61,seam))*mid;
                    float furrow=1.-smoothstep(.266,.568,stria);
                    float grainFine=grain(p*float3(33.57,8.29,35.64));
                    base*=.638+.618*stria-.079*cut-.066*furrow;
                    base*=lerp(float3(.852,.807,.745),float3(1.173,1.186,1.218),grainFine);
                    grainHeight=(.00461*stria-.000916*cut-.00197*furrow)*mid+.00136*grainFine*fine;
                }
                [branch] if(k==5){
                    float3 axis=p*float3(4.47,73.2,35.1);
                    float pat=grain(axis+1.37*grain(p*3.97));
                    float ring=grain(axis*.39+.405*sin(axis*1.2+pat));
                    float fibre=sin(54.*ring+39.*pat+axis.y+axis.z);
                    float bands=.51*pat+.49*ring;
                    base*=.597+.429*ring+.451*pat+.061*fibre*fine;
                    base=lerp(base,base*float3(1.127,.984,.897),smoothstep(.475,.745,bands));
                    grainHeight=.00116*pat*mid+.00016*fibre*fine;
                }
                if(k==6){
                    float nap=grain(p*123.2);
                    base*=.94+.102*nap;
                    grainHeight=.000162*nap*fine;
                }
                if(k==7){
                    float dust=lerp(.5,grain(p*196.7),fine);
                    float core=1.-smoothstep(.05,.209,abs(p.x-.167));
                    float salt=.43*dust+.25*grain(p*27.)+.32*core;
                    float edge=pow(saturate(1.-abs(dot(n,v))),1.6);
                    base=lerp(float3(1,.214,.029),float3(1,.479,.098),saturate(salt+.427*edge));
                    emit*=.494+.222*salt+.467*edge;
                    rough=.671;
                }
                if(k==8)emit*=.922+.313*sin(_Time.y*1.151+p.y*637.);
                if(k==9){
                    float flutter=1.+.055*sin(p.y*5.+_Time.y*5.)+.03*sin(_Time.y*9.17);
                    emit*=flutter*(.59+.24*abs(dot(n,v)));
                }
                if(k==11)emit*=.81+.101*sin(_Time.y*2.)+_TempleResonance;
                float det=dot(dx,tangent);
                float3 grad=sign(det)*(ddx(grainHeight)*tangent+ddy(grainHeight)*bitangent);
                float3 surfaceN=normalize(n-grad/max(abs(det),1e-7));
                float nl=saturate(dot(surfaceN,sun));
                float nv=saturate(dot(surfaceN,v));
                float shadow=0.;
                bool floorPatch=abs(p.y-groundAt(p.xz))<.019&&n.y>.66&&_Actor<.5;
                if(floorPatch){
                    float2 light=SAMPLE_TEXTURE2D(_GroundLight,sampler_GroundLight,p.xz*.05+.5).rg;
                    shadow=light.y;
                    ao=light.x*lerp(.844,1.,saturate(i.n.w*1.127));
                }
                else shadow=staticLight(p,n);
                #if defined(_MAIN_LIGHT_SHADOWS) || defined(_MAIN_LIGHT_SHADOWS_CASCADE)
                    if(_Actor<.5){
                        float4 pos=TransformWorldToShadowCoord(p+n*.019);
                        float dynamicLight=MainLightRealtimeShadow(pos);
                        shadow*=lerp(.14,1.,dynamicLight);
                    }
                #endif
                ao=saturate(ao);
                float3 pigment=base;
                float3 sky=lerp(float3(.189,.123,.114),SKYLIGHT*1.534,.55+.45*n.y);
                float3 lighting=sky*(.89+.19*n.y)*ao;
                lighting+=float3(1.,.578,.273)*3.32*nl*shadow;
                lighting+=float3(.196,.104,.054)*ao*(.56+.44*dot(-sun,surfaceN));
                float3 lamps=lantern(p,n,float3(-4.977,2.6274,5.27),.456);
                lamps+=lantern(p,n,float3(-2.303,2.6274,5.27),.456);
                lamps+=lantern(p,n,float3(-6.835,2.976,.937),.221);
                lamps+=lantern(p,n,float3(6.649,3.116,1.801),.221);
                lamps+=lantern(p,n,float3(1.136,.861,-6.445),.171);
                lamps+=lantern(p,n,float3(.167,1.408,0),.331);
                lamps+=float3(1,.41,.097)*.68*poolLight(p,float3(.167,1.395,0),.396);
                lighting+=lamps*1.16;
                lighting+=float3(1,.514,.197)*poolLight(p,float3(1.43,.911,-6.41),.475)*.819;
                lighting+=float3(1,.699,.402)*poolLight(p,float3(-1.182,1.19,-6.14),1.086)*.119;
                lighting+=float3(1,.56,.168)*poolLight(p,float3(.16,1.421,.12),.991)*.2;
                float3 color=base*lighting*(1.-.716*metal);
                if(k==5)color*=1.207;
                float exponent=clamp(2./max(rough*rough*rough*rough,.002)-2.,4.,846.);
                float3 spec=lerp(.028.xxx,base,metal);
                float3 mirrorDir=reflect(-v,surfaceN);
                float3 reflectColor=lerp(float3(.252,.146,.084),float3(.583,.583,.694),smoothstep(-.515,.747,mirrorDir.y));
                if(metal>.36){
                    float h=mirrorDir.y;
                    float3 goldSky=softSky(mirrorDir);
                    float3 apron=float3(.091,.047,.032)+float3(.524,.318,.168)*(1.-smoothstep(-.85,-.131,h));
                    float3 reflected=lerp(apron,goldSky*1.27+.111,smoothstep(-.11,.12,h));
                    float az=dot(mirrorDir,normalize(float3(-.789,.18,.419)));
                    float band=smoothstep(.657,.869,az)+.46*pow(saturate(dot(mirrorDir,normalize(float3(.024,.29,.971)))),11.);
                    reflected+=WARMWHITE*band*1.45;
                    reflected+=float3(1.,.636,.221)*pow(saturate(dot(mirrorDir,sun)),35.)*5.;
                    reflectColor=lerp(reflectColor,reflected,1.-.472*rough);
                }
                if(k==2)spec*=float3(1.122,.828,.494);
                color+=spec*reflectColor*(.094+.934*metal)*ao;
                float hd=glint(surfaceN,v,sun,exponent);
                color+=spec*SUNCOLOR*hd*shadow*(.801+.048*exponent)*nl;
                float fres=pow(1.-nv,3.);
                color+=lerp(float3(.099,.081,.063),reflectColor*.652,metal)*fres*ao*(1.-rough*.834);
                if(k==3){
                    float leaf=saturate(dot(-surfaceN,sun));
                    float bloom=step(.66,base.b);
                    color*=lerp(float3(.746,.782,.705),float3(1.278,1.244,1.202),bloom);
                    color+=base*(.109+leaf*shadow*2.33)*float3(1,.743,.318);
                    color+=base*fres*.189;
                    color+=base*float3(.493,.351,.253)*bloom*(.226+.774*ao);
                }
                if(_Actor>.5){
                    float rim=pow(saturate(1.-nv),2.83)*saturate(dot(n,sun)*.69+.438);
                    color=lerp(color,color*float3(.846,.902,1.027),saturate(1.-metal));
                    color+=float3(.572,.318,.111)*rim*(.501+.768*shadow);
                    color+=base*(.16+.25*saturate(1.-nv))*(1.-metal);
                    // A warm filament along the black wool, strongest on the sunward shoulder.
                    float wool=pow(saturate(1.-nv),4.)*(1.-metal);
                    color+=float3(.213,.141,.082)*wool*saturate(n.y+.34);
                    float bounce=pow(saturate(dot(-n,sun)),2.);
                    color+=float3(.023,.026,.047)*bounce*pow(1.-nv,1.39)*(1.-metal);
                    color+=float3(.033,.015,.005)*exp(-2.83*abs(p.y-_TempleFoot.y-.24))*(1.-metal);
                }
                else{
                    float3 d=p-_TempleFoot.xyz;
                    float reach=length(float2(d.x*.989,d.z*1.083));
                    color*=1.-.51*(1.-smoothstep(.02,.434,reach))*(1.-smoothstep(0,.207,abs(d.y)));
                }
                color=dusk(color*_Exposure)+pigment*max(0.,emit);
                if(k==10)color=lerp(float3(6.82,3.23,.901),float3(4.739,2.911,1.269),_Actor);
                if(k==1)color=lerp(color*float3(.96,.947,1.025),color*float3(1.065,1.028,.946),shadow);
                float haze=1.-exp(-.0019*dist);
                color=lerp(color,float3(.561,.413,.381),haze*.757);
                color=morning(color,p,i.position.xy);
                return half4(max(color,0),1);
            }
            ENDHLSL
        }
        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode"="ShadowCaster" }
            ZWrite On ColorMask 0 Cull Off
            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex ShadowVertex
            #pragma fragment ShadowFragment
            #include "TempleCommon.hlsl"
            float3 _LightDirection;
            float4 ShadowVertex(CourtInput i):SV_POSITION
            {
                float3 p=TransformObjectToWorld(i.vertex.xyz);
                float3 n=TransformObjectToWorldNormal(i.normal.xyz);
                float4 c=TransformWorldToHClip(ApplyShadowBias(p,n,_LightDirection));
                #if UNITY_REVERSED_Z
                    c.z=min(c.z,UNITY_NEAR_CLIP_VALUE*c.w);
                #else
                    c.z=max(c.z,UNITY_NEAR_CLIP_VALUE*c.w);
                #endif
                return c;
            }
            half4 ShadowFragment():SV_Target{return 0;}
            ENDHLSL
        }
    }
}
