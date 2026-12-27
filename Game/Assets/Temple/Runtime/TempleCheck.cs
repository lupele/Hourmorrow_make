using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.Rendering;

namespace Hourmorrow.Temple
{
    // Opt in from the shared Boot player. Samples the live skin, never writes transforms or save data.
    [DefaultExecutionOrder(820)]
    public sealed class TempleCheck : MonoBehaviour
    {
        TempleGame game;
        Keyboard keys;
        string output,photo;
        bool snaps,done,started;
        readonly HashSet<string> clips=new();
        readonly HashSet<int> heights=new();
        readonly List<double> timings=new();
        readonly List<string> failures=new();
        float maxGap,slip,low,high,ankle,maxStep,priorY,minimumView=1000;
        int frames,bakes,hidden,skips;
        double origin,previous;
        Vector3 Position=>game.actor.position;
        TempleRigMotion Driver=>game.Motion;
        static bool Flag(string s)=>TempleGame.Flag(s);
        void Require(bool ok,string item)
        {
            if(!ok){failures.Add(item);Debug.LogError("[TempleCheck] FAIL "+item);}
            else Debug.Log("[TempleCheck] OK "+item);
        }
        void Snap(string name)
        {
            if(snaps)photo=name;
            Debug.Log($"[TempleShot] {name} t={game.Seconds:F3} at={Position:F4} yaw={game.TargetYaw:F1} eye={game.view.transform.position:F3} clip={Driver.CurrentClip} skin={Driver.SupportGap*1000:F3} mm");
        }
        // A hidden window can have no swapchain. Use the same camera, post stack and in-world UI.
        void Photograph()
        {
            if(string.IsNullOrEmpty(photo))return;
            string id=photo;photo=null;
            var eye=game.view.GetComponent<Camera>();
            int w=eye.pixelWidth,h=eye.pixelHeight;
            var target=RenderTexture.GetTemporary(w,h,24,RenderTextureFormat.ARGB32,RenderTextureReadWrite.sRGB);
            var pixels=new Texture2D(w,h,TextureFormat.RGB24,false);
            var previousTarget=RenderTexture.active;
            try{
                Canvas.ForceUpdateCanvases();
                var request=new RenderPipeline.StandardRequest{destination=target};
                RenderPipeline.SubmitRenderRequest(eye,request);
                RenderTexture.active=target;
                pixels.ReadPixels(new Rect(0,0,w,h),0,0,false);
                pixels.Apply(false,false);
                byte[] bytes=pixels.EncodeToPNG();
                if(bytes.Length<w*h/15)Require(false,"Empty camera capture "+id);
                File.WriteAllBytes(Path.Combine(output,id+".png"),bytes);
            }finally{
                RenderTexture.active=previousTarget;
                RenderTexture.ReleaseTemporary(target);
                Destroy(pixels);
            }
        }

        void Skin(string label)
        {
            var mesh=new Mesh();
            var sk=game.skin.GetComponentInChildren<SkinnedMeshRenderer>();
            sk.BakeMesh(mesh,true);
            float gap=100,top=-100;
            var m=sk.transform.localToWorldMatrix;
            foreach(var v in mesh.vertices){
                var p=m.MultiplyPoint3x4(v);
                gap=Mathf.Min(gap,p.y-TempleLayout.Floor(p));
                top=Mathf.Max(top,p.y-Position.y);
            }
            Destroy(mesh);
            low=Mathf.Min(low,gap);
            high=Mathf.Max(high,gap);
            bakes++;
            Debug.Log($"[TempleMesh] {label} gap={gap*1000:F3}mm top={top:F3}m at={Position:F4}");
        }
        void Set(params Key[] down)
        {
            keys.MakeCurrent();
            InputSystem.QueueStateEvent(keys,new KeyboardState(down));
        }
        IEnumerator Hold(float duration,params Key[] down)
        {
            Set(down);
            float end=game.Seconds+duration;
            do{yield return null;}while(game.Seconds+.0001f<end);
        }
        IEnumerator WalkTo(Key key,Func<bool> reached,float timeout=8)
        {
            Set(key);
            float end=game.Seconds+timeout;
            while(!reached()&&game.Seconds<end)yield return null;
            if(!reached()){Require(false,$"Route {key} timed out at {Position:F3}.");Finish();}
        }
        void LateUpdate()
        {
            if(!started||done)return;
            double now=Time.realtimeSinceStartupAsDouble;
            if(now-origin>95){Require(false,"Timed out");Finish();return;}
            if(frames>18)timings.Add((now-previous)*1000);
            previous=now;
            Photograph();
            frames++;
            clips.Add(Driver.CurrentClip);
            heights.Add(Mathf.RoundToInt(Position.y/.0512f));
            maxGap=Mathf.Max(maxGap,Mathf.Abs(Driver.SupportGap));
            ankle=Mathf.Max(ankle,Driver.AnkleError);
            if(frames>1)maxStep=Mathf.Max(maxStep,Mathf.Abs(Position.y-priorY));
            priorY=Position.y;
            minimumView=Mathf.Min(minimumView,game.view.Distance);
            if(game.view.SightClearance<-.001f)hidden++;
            if(Time.unscaledDeltaTime>.069f)skips++;
        }
        IEnumerator Start()
        {
            game=GetComponent<TempleGame>();
            InputSystem.settings.backgroundBehavior=InputSettings.BackgroundBehavior.IgnoreFocus;
            keys=InputSystem.AddDevice<Keyboard>();
            InputSystem.EnableDevice(keys);
            game.CheckKeys=keys;
            keys.MakeCurrent();
            snaps=Flag("--temple-capture");
            QualitySettings.vSyncCount=0;
            Application.targetFrameRate=Flag("--temple-30")?30:60;
            output=Path.GetFullPath(Path.Combine(Application.dataPath,"../Checks",
                game.SecondUnlocked?"Opened":"Sealed"));
            Directory.CreateDirectory(output);
            Debug.Log($"[TempleCheck] {Screen.width}x{Screen.height} {SystemInfo.graphicsDeviceName} {SystemInfo.graphicsDeviceType}, progress={(game.SecondUnlocked?1:0)}, capture={snaps}, rate={Application.targetFrameRate}");
            started=true;
            origin=previous=Time.realtimeSinceStartupAsDouble;
            yield return Hold(.52f);
            Require(SceneManager.GetActiveScene().path==Boot.Temple&&SceneManager.sceneCount==1&&
                SceneUtility.GetScenePathByBuildIndex(0)==Boot.Entry&&Application.CanStreamedLevelBeLoaded(Boot.Porch),
                "Boot, 2D porch and isolated temple");
            Require(Vector3.Distance(Position,TempleLayout.Spawn)<.0002f&&game.view.rendererIndex>0&&Camera.main&&Camera.allCamerasCount==1,
                "Spawn and one active 3D camera");
            Require(Driver.CurrentClip==game.idle.name&&Driver.SoleSamples>0,"Idle and sole markers");
            Snap("Arrival");Skin("Spawn");
            yield return Hold(.139f,Key.F2);
            yield return Hold(.196f);
            Snap("Dawn");
            if(Flag("--temple-still")){
                yield return Hold(.481f);
                Finish();
                yield break;
            }
            yield return Hold(.09f,Key.F2);
            yield return Hold(.25f,Key.LeftArrow);
            Require(Driver.CurrentClip==game.turn.name&&game.TargetYaw<27,"Left turn");
            yield return Hold(.25f,Key.RightArrow);
            Require(Driver.CurrentClip==game.turn.name&&game.TargetYaw>34,"Right turn");
            yield return Hold(.12f,Key.E);
            Require(!game.InMenu&&game.OpenCount==0,"No gate off the sigil");
            yield return WalkTo(Key.W,()=>Position.z> -5.69f);
            Skin("First riser");Snap("Step");
            yield return WalkTo(Key.W,()=>Position.z> -5.56f);
            Skin("Middle tread");
            yield return WalkTo(Key.W,()=>Position.z> -5.3f);
            Skin("Landing");
            yield return WalkTo(Key.W,()=>Position.z> -4.86f);
            yield return WalkTo(Key.A,()=>Position.x< -3.44f);
            yield return WalkTo(Key.W,()=>Position.z> -1.22f);
            Snap("Colonnade");
            yield return WalkTo(Key.W,()=>Position.z>1.08f);
            Skin("Beyond the dial");
            yield return WalkTo(Key.W,()=>Position.z>4.121f);
            Skin("Gate step up");
            yield return WalkTo(Key.W,()=>Position.z>4.28f);
            Skin("Gate tread");
            yield return WalkTo(Key.W,()=>Position.z>5.039f);
            yield return Hold(.46f);
            Skin("Door");Snap("Gate");
            Require(game.InRange&&Driver.CurrentClip==game.idle.name,"Reached lit gate on foot and stopped");

            var stand=Position;
            yield return Hold(1.049f,Key.E);
            Snap("Select");Skin("Selection");
            Require(game.InMenu&&game.OpenCount==1&&game.InspectCount==0&&game.Selected==0&&!game.Locked&&
                game.LevelId==TempleGame.DoorId&&Driver.CurrentClip==game.salute.name,
                "Held E opens once, unlocked prologue, selection clip");
            yield return Hold(.352f,Key.DownArrow);
            Require(game.Selected==1&&game.NavigationCount==1&&game.LevelId==TempleGame.GroveId&&
                game.Locked==!Flag("--temple-progress=1"),"Second level and expected lock state");
            Snap(game.Locked?"Locked":"Unlocked");
            yield return Hold(.497f,Key.Enter);
            Require(game.InMenu&&game.InspectCount==1&&game.ShowingNotice&&SceneManager.GetActiveScene().path==Boot.Temple,
                "Inspect once, no level transition");
            Snap("Reason");
            yield return Hold(.18f,Key.S);
            yield return Hold(.25f,Key.S,Key.Escape);
            yield return Hold(.17f,Key.S);
            slip=Vector3.Distance(Position,stand);
            Require(!game.InMenu&&game.CloseCount==1&&game.OpenCount==1&&slip<.00001f,
                "Cancel at the same point, held navigation consumed");
            Snap("Cancel");
            yield return Hold(.132f,Key.S,Key.W);
            Require(Vector3.Distance(Position,stand)>.082f,"A new direction works without releasing the old direction");
            yield return Hold(.22f);
            for(int i=0;i<3;i++){
                int expected=i+2;
                var wait=Position;
                yield return Hold(.159f,Key.E);
                yield return Hold(.124f,Key.E,Key.Escape);
                yield return Hold(.156f,Key.E);
                Require(!game.InMenu&&game.OpenCount==expected&&game.CloseCount==expected&&
                    game.InspectCount==1&&Vector3.Distance(wait,Position)<.00001f,
                    "Close consumes held confirm "+expected);
                yield return Hold(.08f);
            }
            yield return WalkTo(Key.W,()=>Position.z>7.213f);
            yield return Hold(.42f);
            Require(!game.InRange&&game.CloseCount==4&&Position.y>.1f,"Passed under the gate and out of range");
            Snap("Cross");
            yield return Hold(.579f,Key.R);
            yield return Hold(.218f);
            Snap("Column");
            Require(game.view.OcclusionFrames>0&&game.view.SightClearance>0,"Camera pulls forward at the column");
            yield return Hold(.09f,Key.C);
            yield return Hold(.486f);
            yield return WalkTo(Key.S,()=>Position.z<4.37f);
            Skin("Gate down high");
            yield return WalkTo(Key.S,()=>Position.z<4.23f);
            Skin("Gate down tread");Snap("Return");
            yield return WalkTo(Key.S,()=>Position.z<3.855f);
            Skin("Gate down low");
            yield return Hold(.39f,Key.E);
            Require(!game.InMenu&&!game.InRange&&game.OpenCount==4&&SceneManager.GetActiveScene().path==Boot.Temple,
                "Left trigger, no reopen outside");
            yield return Hold(.31f);
            Require(heights.IsSupersetOf(new[]{-2,-1,0,1,2})&&maxStep<.052f,"Both stair flights and all tread heights");
            Require(clips.IsSupersetOf(new[]{game.idle.name,game.walk.name,game.turn.name,game.salute.name}),
                "Four live motion states");
            Require(low>-.003f&&high<.003f&&maxGap<.003f&&ankle<.001f,"Independent skin samples and sole contact within 3 mm");
            Require(hidden==0,"Unobstructed camera throughout");
            Require(!game.view.reflectWater||game.view.Reflections>0,"Live reflection pass");
            yield return Hold(.28f);
            Finish();
        }
        void Finish()
        {
            if(done)return;
            done=true;
            timings.Sort();
            double At(float t)=>timings.Count==0?0:timings[Mathf.FloorToInt((timings.Count-1)*t)];
            Debug.Log($"[TempleQA] frames={frames} measured={timings.Count} frame_ms_median={At(.50f):F2} p95={At(.95f):F2} p99={At(.99f):F2} frames_over_69ms={skips}");
            Debug.Log($"[TempleQA] distance={game.Travelled:F3}m max_rise={maxStep:F4}m skin_samples={bakes} mesh_gap_mm=[{low*1000:F4},{high*1000:F4}] support_max_mm={maxGap*1000:F4} ankle_max_mm={ankle*1000:F4} cancel_mm={slip*1000:F4}");
            Debug.Log($"[TempleQA] clips={string.Join(",",clips.OrderBy(c=>c))} opens={game.OpenCount} closes={game.CloseCount} inspect={game.InspectCount} nav={game.NavigationCount} occlusionFrames={game.view.OcclusionFrames} hidden={hidden} closest={minimumView:F3} reflectionPasses={game.view.Reflections}");
            Debug.Log($"[TempleCheck] {(failures.Count==0?"PASS":"FAIL")} {failures.Count} failures");
            if(keys!=null)InputSystem.RemoveDevice(keys);
            Application.Quit(failures.Count==0?0:1);
        }
    }
}
