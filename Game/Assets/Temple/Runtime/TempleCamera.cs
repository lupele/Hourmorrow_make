using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Hourmorrow.Temple
{
    [RequireComponent(typeof(Camera))]
    public sealed class TempleCamera : MonoBehaviour
    {
        public int rendererIndex;
        public bool reflectWater=true;
        public float Yaw{get;private set;}=-.9694f;
        public float Pitch{get;private set;}=11.255f;
        public int OcclusionFrames{get;private set;}
        public float SightClearance{get;private set;}
        public float Distance=>clear;
        public int Reflections{get;private set;}
        public int Samples=>quality?quality.msaaSampleCount:1;
        UniversalRenderPipelineAsset quality;
        RenderPipelineAsset previous;
        float arrivalFov,detour;
        public bool Manual{get;private set;}
        public Vector3 Aim{get;private set;}
        Transform actor;
        Camera eye,reflection;
        RenderTexture water;
        UniversalRenderPipeline.SingleCameraRequest request;
        float length=4.383f,clear=4.383f,height,offset,sceneBlend;
        float lastReflection=-1;
        const int WaterLayer=4;
        const float WaterHeight=.055f;
        static readonly int ReflectionId=Shader.PropertyToID("_CourtReflection");
        Plane[] planes=new Plane[6];
        readonly Bounds basin=new(Vector3.up*WaterHeight,new Vector3(4.9f,.15f,4.9f));
        const int Mask=1<<TempleLayout.BlockerLayer;
        public void Initialize(Transform who)
        {
            actor=who;
            eye=GetComponent<Camera>();
            eye.nearClipPlane=.038f;
            eye.farClipPlane=205;
            height=actor.position.y;
            arrivalFov=2*Mathf.Rad2Deg*Mathf.Atan(.5f*(36f/26.242f)*9f/16f);
            eye.fieldOfView=arrivalFov;
            // A scene-local instance keeps the project and the 2D room's settings untouched.
            if(Application.isPlaying&&GraphicsSettings.currentRenderPipeline is UniversalRenderPipelineAsset shared){
                previous=QualitySettings.renderPipeline;
                quality=Instantiate(shared);
                quality.name="Temple | private quality";
                quality.hideFlags=HideFlags.DontSave;
                quality.shadowDistance=18f;
                quality.msaaSampleCount=TempleGame.Flag("--temple-lite")?1:
                    SystemInfo.graphicsMemorySize>=4096&&Screen.width*Screen.height<3100000?4:2;
                QualitySettings.renderPipeline=quality;
            }
            if(TempleGame.Flag("--no-pond"))reflectWater=false;
            Track(0,0,false);
        }

        public void Input(float dt, Mouse mouse, Gamepad pad, Keyboard kb)
        {
            Vector2 delta=Vector2.zero;
            if(mouse!=null)
            {
                if(mouse.rightButton.isPressed)delta+=mouse.delta.ReadValue()*.158f;
                float steps=Mathf.Clamp(mouse.scroll.y.ReadValue(),-1,1);
                if(steps!=0){length=Mathf.Clamp(length-steps*.339f,2.12f,6.07f);Manual=true;}
            }
            if(kb!=null){
                float x=(kb.rKey.isPressed?1:0)-(kb.qKey.isPressed?1:0);
                delta.x+=x*dt*88;
                if(kb.cKey.wasPressedThisFrame){Yaw=actor.eulerAngles.y;Pitch=14;Manual=true;length=4.383f;}
            }
            if(pad!=null)delta+=pad.rightStick.ReadValue()*dt*115;
            if(delta.sqrMagnitude>.00001f){
                Manual=true;Yaw=Mathf.Repeat(Yaw+delta.x+180,360)-180;Pitch=Mathf.Clamp(Pitch-delta.y,-3,45);
            }
        }

        static float Reach(Vector3 p,Vector3 d,float r,float max)
        {
            if(Physics.SphereCast(p,r,d,out var hit,max,Mask,QueryTriggerInteraction.Ignore))
                return Mathf.Clamp(hit.distance-.072f,.18f,max);
            return max;
        }

        public void Track(float dt,float travelled,bool inMenu)
        {
            if(!actor||!eye)return;
            float blend=1-Mathf.Exp(-dt*9.86f);
            height=Mathf.Lerp(height,actor.position.y,1-Mathf.Exp(-dt*18));
            sceneBlend=Mathf.Lerp(sceneBlend,inMenu?1:0,blend);
            float goal=Manual?1:Mathf.SmoothStep(0,1,Mathf.Clamp01(travelled/3.03f));
            offset=Mathf.Lerp(offset,goal,blend);
            float shotYaw=Yaw;
            float tilt=Mathf.Lerp(Pitch,16.7f,sceneBlend);
            // Slide to a three-quarter view while the player reads the dial.
            shotYaw=Mathf.LerpAngle(shotYaw,28,sceneBlend);
            var rotation=Quaternion.Euler(tilt,shotYaw,0);
            Vector3 center=actor.position;
            center.y=height+Mathf.Lerp(1.505f,1.12f,offset)-.089f*sceneBlend;
            Vector3 shoulder=rotation*Vector3.right*(1.255f*(1f-offset)+.537f*sceneBlend);
            if(shoulder.sqrMagnitude>.0001f){
                float side=Reach(center,shoulder.normalized,.157f,shoulder.magnitude);
                shoulder=shoulder.normalized*Mathf.Min(side,shoulder.magnitude);
            }
            var target=center+shoulder;
            var ray=-(rotation*Vector3.forward);
            float max=Mathf.Lerp(length,3.162f,sceneBlend);
            float margin=Mathf.Lerp(.198f,.451f,Mathf.SmoothStep(0,1,Mathf.InverseLerp(24,45,tilt)));
            float hit=Reach(target,ray,margin,max);
            if(hit<max-.02f)OcclusionFrames++;
            // Keep the movement basis fixed. Only the lens detours around a trunk or column.
            float correction=0;
            if(hit<1.81f){
                float best=Mathf.Min(2.64f,hit)-Mathf.Abs(detour)*.009f;
                for(int i=1;i<=13;i++){
                    foreach(int sign in Signs){
                        float angle=sign*12*i;
                        var trial=Quaternion.Euler(0,angle,0)*ray;
                        float reach=Reach(target,trial,margin,max);
                        float score=Mathf.Min(2.64f,reach)-Mathf.Abs(angle)*.005f-Mathf.Abs(angle-detour)*.006f;
                        if(score>best+.035f){correction=angle;best=score;}
                    }
                    if(best>=2.37f)break;
                }
            }
            if(Mathf.Abs(detour)+Mathf.Abs(correction)>.02f){
                float delta=Mathf.Min(273f*dt,Mathf.Abs(correction-detour)*(1-Mathf.Exp(-dt*15f)));
                detour=Mathf.MoveTowards(detour,correction,delta);
                var bend=Quaternion.Euler(0,detour,0);
                float adjusted=Reach(target,bend*ray,margin,max);
                if(adjusted<.92f&&Mathf.Abs(correction-detour)>1f){
                    // In the last few centimetres, the wall takes priority over easing.
                    detour=correction;
                    bend=Quaternion.Euler(0,detour,0);
                    adjusted=Reach(target,bend*ray,margin,max);
                }
                rotation=bend*rotation;
                ray=bend*ray;
                hit=adjusted;
            }
            else detour=0;
            clear=Mathf.Min(hit,Mathf.Lerp(clear,hit,1-Mathf.Exp(-dt*6.9f)));
            float wall=1f-Mathf.SmoothStep(0,1,Mathf.Clamp01((clear-1.34f)/1.72f));
            float angleOfView=arrivalFov+wall*19.5f;
            eye.fieldOfView=Mathf.Lerp(eye.fieldOfView,angleOfView,dt<=0?1:1-Mathf.Exp(-dt*17));
            target.y-=wall*.137f;
            var cameraPos=target+ray*clear;
            cameraPos.y=Mathf.Max(cameraPos.y,.85f+height);
            transform.SetPositionAndRotation(cameraPos,rotation);
            Aim=target;
            var focus=actor.position+Vector3.up*1.057f;
            SightClearance=Physics.Linecast(focus,cameraPos,out var block,Mask,QueryTriggerInteraction.Ignore)
                ? block.distance-Vector3.Distance(cameraPos,focus) : clear;
            if(reflectWater&&Application.isPlaying&&dt>0)Reflect();
        }
        static readonly int[] Signs={1,-1};

        void Reflect()
        {
            if(Time.unscaledTime-lastReflection<.027f)return;
            GeometryUtility.CalculateFrustumPlanes(eye,planes);
            if(!GeometryUtility.TestPlanesAABB(planes,basin))return;
            lastReflection=Time.unscaledTime;
            if(!reflection)
            {
                var go=new GameObject("Ripples | reflected camera"){hideFlags=HideFlags.HideAndDontSave};
                reflection=go.AddComponent<Camera>();
                reflection.enabled=false;
                var data=reflection.GetUniversalAdditionalCameraData();
                data.SetRenderer(rendererIndex);
                data.renderPostProcessing=false;
                data.volumeLayerMask=0;
                data.renderShadows=false;
                data.requiresDepthTexture=false;
                data.requiresColorTexture=false;
                water=new RenderTexture(576,324,24,RenderTextureFormat.ARGBHalf)
                {name="Court | half-light",wrapMode=TextureWrapMode.Clamp,filterMode=FilterMode.Bilinear};
                water.Create();
                request=new UniversalRenderPipeline.SingleCameraRequest{destination=water};
                Shader.SetGlobalTexture(ReflectionId,water);
            }
            reflection.CopyFrom(eye);
            reflection.enabled=false;
            reflection.allowMSAA=false;
            reflection.cullingMask=eye.cullingMask&~(1<<WaterLayer)&~(1<<5);
            reflection.targetTexture=water;
            reflection.aspect=eye.aspect;
            var p=transform.position;
            p.y=2*WaterHeight-p.y;
            var forward=transform.forward;forward.y=-forward.y;
            reflection.transform.SetPositionAndRotation(p,Quaternion.LookRotation(forward,Vector3.up));
            reflection.ResetProjectionMatrix();
            var mat=reflection.worldToCameraMatrix;
            var point=mat.MultiplyPoint(Vector3.up*(WaterHeight+.014f));
            var normal=mat.MultiplyVector(Vector3.up).normalized;
            var plane=new Vector4(normal.x,normal.y,normal.z,-Vector3.Dot(point,normal));
            reflection.projectionMatrix=reflection.CalculateObliqueMatrix(plane);
            if(RenderPipeline.SupportsRenderRequest(reflection,request)){
                RenderPipeline.SubmitRenderRequest(reflection,request);
                Reflections++;
            }
        }
        void OnDisable()
        {
            if(quality){
                if(QualitySettings.renderPipeline==quality)QualitySettings.renderPipeline=previous;
                Destroy(quality);
            }
            if(reflection)Destroy(reflection.gameObject);
            if(water){
                Shader.SetGlobalTexture(ReflectionId,Texture2D.blackTexture);
                water.Release();Destroy(water);
            }
        }
    }
}
