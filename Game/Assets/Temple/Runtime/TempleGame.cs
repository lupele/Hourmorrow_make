using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Hourmorrow.Temple
{
    public sealed class TempleGame : MonoBehaviour
    {
        public Transform actor;
        public GameObject skin;
        public AnimationClip idle, walk, turn, salute;
        public TempleCamera view;
        public Transform orbit, sparks, wick;
        public Light daylight;
        public const string DoorId="mirror-porch", GroveId="eternal-stairs";
        public bool InMenu {get; private set;}
        public bool InRange => actor && TempleLayout.AtDoor(actor.position);
        public int Selected {get; private set;}
        public string LevelId=>Selected==0?DoorId:GroveId;
        public bool SecondUnlocked {get; private set;}
        public bool Locked=>Selected==1&&!SecondUnlocked;
        public int OpenCount{get; private set;}
        public int CloseCount{get; private set;}
        public int NavigationCount{get; private set;}
        public int InspectCount{get; private set;}
        public int MoveCount{get; private set;}
        public bool HelpVisible{get; private set;}
        public bool HideHints{get; private set;}
        public bool UnderTest {get; private set;}
        public bool ShowingNotice=>notice>0;
        public float TimeInMenu=>ritual;
        public float Seconds=>elapsed;
        public float Travelled{get; private set;}
        public float TargetYaw => yaw;
        public float Gaze=>motion.GazeWeight;
        public TempleRigMotion Motion=>motion;
        internal Keyboard CheckKeys;
        internal Mouse CheckMouse;
        internal Gamepad CheckPad;
        TempleRigMotion motion;
        TempleOverlay overlay;
        TempleBreeze breeze;
        float yaw, ritual, elapsed, notice, prompt, resonance;
        bool heldConfirm,heldCancel,heldLeft,heldRight,heldClick;
        bool ignoreStick,hasMoved;
        int originalRate,sync;
        readonly bool[] suppress=new bool[(int)Key.DownArrow+32];
        static readonly Key[] NavigationKeys={Key.W,Key.A,Key.S,Key.D,Key.UpArrow,Key.DownArrow,Key.LeftArrow,Key.RightArrow};
        Quaternion orbitRest,wickRest;
        Vector3 wickPosition;
        Func<Vector3,float> height;
        public static bool Flag(string name)=>Array.Exists(Environment.GetCommandLineArgs(),s=>s==name);
        static readonly int Foot=Shader.PropertyToID("_TempleFoot");
        static readonly int Resonance=Shader.PropertyToID("_TempleResonance");

        void Awake()
        {
            originalRate=Application.targetFrameRate;
            sync=QualitySettings.vSyncCount;
            if(!Application.isEditor)QualitySettings.vSyncCount=0;
            Application.targetFrameRate=60;
            UnderTest=Flag("--temple-qa");
            SecondUnlocked=Flag("--temple-progress=1");
            height=TempleLayout.Floor;
            if (skin.TryGetComponent<Animation>(out var a)) a.enabled=false;
            if (skin.TryGetComponent<Animator>(out var anim)) anim.enabled=false;
            motion=new TempleRigMotion(skin,idle,walk,turn,salute);
            yaw=actor.eulerAngles.y;
            motion.GazeWeight=1;
            motion.Step(0,0,0,false,0,height);
            overlay=GetComponent<TempleOverlay>();
            if(orbit)orbitRest=orbit.rotation;
            if(wick){wickRest=wick.rotation;wickPosition=wick.position;}
            if(sparks)breeze=new TempleBreeze(transform,sparks.GetComponent<MeshRenderer>().sharedMaterial);
            view.Initialize(actor);
            Shader.SetGlobalVector(Foot,actor.position);
            if(UnderTest&&!Application.isEditor)gameObject.AddComponent<TempleCheck>();
        }

        // Rising edges are sampled once per Input System update. A close consumes that same frame.
        void Update()
        {
            float dt=Mathf.Min(.05f,Time.deltaTime);
            elapsed+=dt;
            var kb=CheckKeys??Keyboard.current;
            var pad=CheckKeys==null?Gamepad.current:CheckPad;
            var mouse=CheckKeys==null?Mouse.current:CheckMouse;
            foreach(var k in NavigationKeys)if(kb==null||!kb[k].isPressed)suppress[(int)k]=false;
            bool IsHeld(Key k)=>kb!=null&&kb[k].isPressed&&!suppress[(int)k];
            bool confirm=IsHeld(Key.E)||IsHeld(Key.Enter)||
                IsHeld(Key.Space)||(pad!=null&&pad.buttonSouth.isPressed);
            bool cancel=IsHeld(Key.Escape)||IsHeld(Key.Backspace)||(pad!=null&&pad.buttonEast.isPressed);
            bool prev=IsHeld(Key.UpArrow)||IsHeld(Key.LeftArrow)||
                IsHeld(Key.W)||IsHeld(Key.A)||
                (pad!=null&&(pad.dpad.up.isPressed||pad.leftStick.y.ReadValue()>.6f));
            bool next=IsHeld(Key.DownArrow)||IsHeld(Key.RightArrow)||
                IsHeld(Key.S)||IsHeld(Key.D)||
                (pad!=null&&(pad.dpad.down.isPressed||pad.leftStick.y.ReadValue()<-.6f));
            bool click=mouse!=null&&mouse.leftButton.isPressed;
            bool accept=confirm&&!heldConfirm, back=cancel&&!heldCancel;
            bool up=prev&&!heldLeft, down=next&&!heldRight, pressed=click&&!heldClick;
            heldConfirm=confirm;heldCancel=cancel;heldClick=click;heldLeft=prev;heldRight=next;
            var cursor=mouse!=null?mouse.position.ReadValue():new Vector2(-1,-1);
            int hit=pressed?overlay.Hit(cursor):-1;
            float meters=0, turnDelta=0;
            bool wasMenu=InMenu;
            if(!InMenu&&kb!=null&&kb.f1Key.wasPressedThisFrame)HelpVisible=!HelpVisible;
            if(!InMenu&&kb!=null&&kb.f2Key.wasPressedThisFrame){HideHints=!HideHints;HelpVisible=false;}
            if(InMenu)
            {
                ritual+=dt;
                notice-=dt;
                if(back||hit==2){
                    InMenu=false;CloseCount++;
                    foreach(var k in NavigationKeys)suppress[(int)k]=kb!=null&&kb[k].isPressed;
                    ignoreStick=pad!=null&&pad.leftStick.ReadValue().sqrMagnitude>.04f;
                    notice=0;ritual=0;
                }else if(hit==0||hit==1){
                    if(Selected!=hit){Selected=hit;NavigationCount++;notice=0;}
                    else Inspect();
                }else if(down^up){
                    Selected=1-Selected;NavigationCount++;notice=0;
                }else if(accept)Inspect();
            }
            else if((accept||hit==3)&&InRange&&!back){
                InMenu=true;HelpVisible=false;OpenCount++;ritual=0;notice=0;
                hasMoved=true;
            }
            else{
                if(back)HelpVisible=false;
                if(ignoreStick&&(pad==null||pad.leftStick.ReadValue().sqrMagnitude<=.04f))ignoreStick=false;
                float K(Key k)=>IsHeld(k)?1:0;
                Vector2 stick=new(K(Key.D)-K(Key.A),K(Key.W)-K(Key.S));
                if(pad!=null&&!ignoreStick)stick+=pad.leftStick.ReadValue();
                float look=K(Key.RightArrow)-K(Key.LeftArrow);
                float forward=K(Key.UpArrow)-K(Key.DownArrow);
                view.Input(dt,mouse,pad,kb);
                Vector3 requested=Quaternion.Euler(0,view.Yaw,0)*new Vector3(stick.x,0,stick.y);
                if(Mathf.Abs(forward)>.1f)requested+=actor.forward*forward;
                float old=yaw;
                if (Mathf.Abs(look)>.1f)yaw+=look*123*dt;
                float speed=Mathf.Clamp01(requested.magnitude);
                if(speed>.091f)
                {
                    hasMoved=true;
                    requested.Normalize();
                    if(Mathf.Abs(look)<.1f&&stick.sqrMagnitude>.001f){
                        float dir=Mathf.Atan2(requested.x,requested.z)*Mathf.Rad2Deg;
                        yaw=Mathf.MoveTowardsAngle(yaw,dir,315*dt);
                    }
                    float facing=Mathf.Abs(forward)>.1f?1:Mathf.Clamp01(Vector3.Dot(Quaternion.Euler(0,yaw,0)*Vector3.forward,requested)*1.37f);
                    var original=actor.position;
                    var dest=TempleLayout.Move(original,requested*(1.36f*speed*facing*dt));
                    var delta=dest-original;
                    meters=Mathf.Sqrt(delta.x*delta.x+delta.z*delta.z);
                    if (meters>.000001f){MoveCount++;Travelled+=meters;}
                    actor.position=dest;
                }
                turnDelta=Mathf.DeltaAngle(old,yaw);
                if(Mathf.Abs(turnDelta)>.001f)hasMoved=true;
                actor.rotation=Quaternion.Euler(0,yaw,0);
            }
            if (wasMenu && !InMenu){meters=0;turnDelta=0;}
            motion.GazeWeight=Mathf.MoveTowards(motion.GazeWeight,hasMoved?0:1,dt*3.873f);
            motion.Step(dt,meters,turnDelta,InMenu,ritual,height);
            prompt=Mathf.MoveTowards(prompt,InRange?.29f:0f,dt*1.7f);
            float peak=InMenu?Mathf.Exp(-Mathf.Pow((ritual-26f/24f)*4.5f,2f)):0;
            resonance=Mathf.MoveTowards(resonance,prompt+(InMenu?.41f:0)+peak*1.58f,dt*6.9f);
            Shader.SetGlobalFloat(Resonance,resonance);
            Shader.SetGlobalVector(Foot,actor.position);
            if(orbit){
                var center=new Vector3(.167f,1.408f,0);
                var rotation=Quaternion.AngleAxis(Mathf.Sin(elapsed*.177f)*9,Vector3.up);
                orbit.rotation=rotation*orbitRest;
                orbit.position=center-rotation*center;
            }
            if(sparks){
                breeze.Move(elapsed);
                var center=new Vector3(.167f,1.408f,0);
                var rotation=Quaternion.AngleAxis(elapsed*4.3f,Vector3.up);
                sparks.rotation=rotation;sparks.position=center-rotation*center;
            }
            if(wick){
                var center=new Vector3(1.259f,.768f,-6.3f);
                float distance=(actor.position-center).magnitude;
                float amount=1-Mathf.SmoothStep(0,1,Mathf.Clamp01((distance-1.22f)/2.9f));
                var rotation=Quaternion.Euler(0,Mathf.Sin(elapsed*.931f)*3+amount*15,Mathf.Sin(elapsed*2.04f)*2);
                wick.rotation=rotation*wickRest;
                wick.position=wickPosition+center-rotation*center+Vector3.up*(.003f+.003f*Mathf.Sin(elapsed*2.46f));
            }
        }

        void Inspect(){ InspectCount++;notice=2.7f; }
        void LateUpdate()=>view.Track(Mathf.Min(.05f,Time.deltaTime),Travelled,InMenu);
        void OnDestroy()
        {
            breeze?.Dispose();
            Application.targetFrameRate=originalRate;
            if(!Application.isEditor)QualitySettings.vSyncCount=sync;
            Shader.SetGlobalVector(Foot,new Vector4(0,-100,0,0));
            Shader.SetGlobalFloat(Resonance,0);
        }
    }
}
