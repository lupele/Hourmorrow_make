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
                float close=saturate(1.53-dist*.121);
                float3 dx=ddx(p),dy=ddy(p);
                float3 tangent=cross(dy,n);
                float3 bitangent=cross(n,dx);
                float grainHeight=0;
                [branch] if(k==1){
                    float3 s=p*float3(1.44,3.9,1.28);
                    float stone=grain(s)*.54+grain(s*3.81)*.26+grain(s*8.4)*.20;
                    float grit=grain(p*21.79);
                    float pores=grain(p*97.6);
                    float age=lerp(.87,.64,1.-smoothstep(.016,.29,abs(p.y-groundAt(p.xz))));
                    float wear=.734+.51*(stone-.45)+.21*(grit-.49)*close;
                    float crust=(1.-smoothstep(.15,.385,pores))*close;
                    base*=lerp(float3(.858,.742,.658),float3(1.093,1.075,1.064),saturate(stone*1.37-.17));
                    base*=max(.23,wear-.182*crust);
                    float discolour=saturate((grain(s*1.89+float3(3,9,7))-.637)*4.);
                    base=lerp(base,base*float3(.873,.838,.731),discolour*age);
                    rough=.734-.176*grit;
                    grainHeight=(.00347*grit+.00094*pores-.00089*crust)*close;
                }
                [branch] if(k==2){
                    float salt=grain(p*8.07)*.754+.246*grain(p*41.);
                    float grit=grain(p*134.);
                    base=lerp(float3(.065,.109,.089),base*(.786+salt*.416),smoothstep(.066,.319,salt));
                    rough=clamp(rough+.074-.158*salt,.136,.58);
                    grainHeight=.000237*grit*close;
                }
                [branch] if(k==4){
                    float3 uv=float3(i.uv.x*32.,i.uv.y*4.67,1.18);
                    float stria=grain(uv+grain(uv*.39)*1.7)+.284*grain(uv*2.34);
                    base*=.691+.592*stria;
                    grainHeight=(.00691*stria+.0016*grain(p*49.))*close;
                }
                [branch] if(k==5){
                    float3 axis=p*float3(4.47,73.2,35.1);
                    float pat=grain(axis+1.37*grain(p*3.97));
                    float ring=grain(axis*.39+.405*sin(axis*1.2+pat));
                    base*=.685+.397*ring+.335*pat;
                    grainHeight=.00169*pat*close;
                }
                if(k==6){
                    float nap=grain(p*123.2);
                    base*=.94+.102*nap;
                    grainHeight=.000626*nap*close;
                }
                if(k==7){
                    float sand=grain(p*246.);
                    base=lerp(float3(1,.193,.004),float3(1,.757,.097),saturate(1.6*sand-.45));
                    emit*=1.01+.56*sand;
                }
                if(k==8)emit*=.922+.313*sin(_Time.y*1.151+p.y*637.);
                if(k==9)emit*=1.+.055*sin(p.y*5.+_Time.y*5.)+.03*sin(_Time.y*9.17);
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
                float3 pigment=base;
                float3 sky=lerp(float3(.222,.143,.115),SKYLIGHT*1.427,.55+.45*n.y);
                float3 lighting=sky*(.89+.19*n.y)*ao;
                lighting+=SUNCOLOR*3.207*nl*shadow;
                lighting+=float3(.196,.104,.054)*ao*(.56+.44*dot(-sun,surfaceN));
                float3 lamps=lantern(p,n,float3(-4.977,2.6274,5.27),.456);
                lamps+=lantern(p,n,float3(-2.303,2.6274,5.27),.456);
                lamps+=lantern(p,n,float3(-6.835,2.976,.937),.221);
                lamps+=lantern(p,n,float3(6.649,3.116,1.801),.221);
                lamps+=lantern(p,n,float3(1.136,.861,-6.445),.171);
                lamps+=lantern(p,n,float3(.167,1.408,0),.331);
                lighting+=lamps;
                lighting+=float3(1,.552,.267)*poolLight(p,float3(1.43,.911,-6.41),.587)*.43;
                lighting+=float3(1,.699,.402)*poolLight(p,float3(-1.182,1.19,-6.14),1.086)*.119;
                lighting+=float3(1,.56,.168)*poolLight(p,float3(.16,1.421,.12),.991)*.2;
                float3 color=base*lighting*(1.-.69*metal);
                float exponent=clamp(2./max(rough*rough*rough*rough,.002)-2.,4.,846.);
                float3 spec=lerp(.028.xxx,base,metal);
                float3 mirrorDir=reflect(-v,surfaceN);
                float3 reflectColor=lerp(float3(.252,.146,.084),float3(.583,.583,.694),smoothstep(-.515,.747,mirrorDir.y));
                if(metal>.36&&close>.05){
                    reflectColor=lerp(reflectColor,softSky(mirrorDir),.269+.28*(1.-rough));
                    reflectColor+=WARMWHITE*pow(saturate(dot(mirrorDir,normalize(float3(.08,.43,.983)))),28.)*.776;
                }
                color+=spec*reflectColor*(.12+.833*metal)*ao;
                float hd=glint(surfaceN,v,sun,exponent);
                color+=spec*SUNCOLOR*hd*shadow*(.801+.048*exponent)*nl;
                float fres=pow(1.-nv,3.);
                color+=lerp(float3(.099,.081,.063),reflectColor*.652,metal)*fres*ao*(1.-rough*.834);
                if(k==3){
                    float leaf=saturate(dot(-surfaceN,sun));
                    color+=base*(.104+leaf*shadow*1.76)*float3(1,.697,.255);
                    color+=base*fres*.171;
                }
                if(_Actor>.5){
                    float rim=pow(saturate(1.-nv),2.83)*saturate(dot(n,sun)*.69+.438);
                    color=lerp(color,color*float3(.89,.939,1.149),saturate(1.-metal));
                    color+=float3(.516,.264,.095)*rim*(.437+.719*shadow);
                    color+=base*(.176+.265*saturate(1.-nv));
                }
                else{
                    float3 d=p-_TempleFoot.xyz;
                    float reach=length(float2(d.x*.989,d.z*1.083));
                    color*=1.-.51*(1.-smoothstep(.02,.434,reach))*(1.-smoothstep(0,.207,abs(d.y)));
                }
                color=dusk(color*_Exposure)+pigment*max(0.,emit);
                if(k==10)color=max(color,float3(4.43,2.474,.616));
                float haze=1.-exp(-.0019*dist);
                color=lerp(color,float3(.575,.451,.401),haze);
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