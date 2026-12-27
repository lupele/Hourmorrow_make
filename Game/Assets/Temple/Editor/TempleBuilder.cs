using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Build.Reporting;

namespace Hourmorrow.Temple.Editor
{
    /// <summary>Assembly tools for the stand-alone temple scene. Nothing runs on domain reload.</summary>
    public static class TempleBuilder
    {
        const string Dir="Assets/Temple/";
        const string Hero=Dir+"Hero/HM_TempleRig_Sanctuary.fbx";
        const string Paints=Dir+"Materials/";
        const string Settings=Dir+"Settings/";
        const string U= "Packages/com.unity.render-pipelines.universal/";
        const string Stone="Stone and silk";

        [Serializable] sealed class Pigment { public string name=""; public float[] values=Array.Empty<float>(); }
        [Serializable] sealed class Book { public Pigment[] items=Array.Empty<Pigment>(); }

        static T Load<T>(string path) where T : UnityEngine.Object
        {
            T a=AssetDatabase.LoadAssetAtPath<T>(path);
            if(!a)throw new InvalidDataException("Required asset missing: "+path);
            return a;
        }

        static void EnsureSafe()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode||EditorApplication.isCompiling||BuildPipeline.isBuildingPlayer)
                throw new InvalidOperationException("Finish play, compilation and builds first.");
            for(int i=0;i<SceneManager.sceneCount;i++){
                var scene=SceneManager.GetSceneAt(i);
                if(scene.isDirty||scene.path==Boot.Temple)
                    throw new InvalidOperationException("Save pending changes and close the temple first.");
            }
            var scenes=EditorBuildSettings.scenes.Where(s=>s.enabled).Select(s=>s.path).ToArray();
            if(scenes.FirstOrDefault()!=Boot.Entry||!scenes.Contains(Boot.Porch))
                throw new InvalidOperationException("The shared boot scene must remain first with MirrorPorch enabled.");
        }

        // Only extend the list. Camera 0 and the shared 2D renderer are never replaced.
        static int Register()
        {
            var rp=GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
            if(!rp||AssetDatabase.GetAssetPath(rp)!="Assets/Settings/UniversalRP.asset")
                throw new InvalidOperationException("Unexpected render pipeline.");
            using var so=new SerializedObject(rp);
            var renderers=so.FindProperty("m_RendererDataList");
            if(renderers.arraySize<1||so.FindProperty("m_DefaultRendererIndex").intValue!=0||
                !(renderers.GetArrayElementAtIndex(0).objectReferenceValue is Renderer2DData))
                throw new InvalidOperationException("The existing 2D scene must keep renderer zero.");
            const string path=Settings+"Sanctuary.asset";
            var data=AssetDatabase.LoadAssetAtPath<UniversalRendererData>(path);
            if(!data){
                data=ScriptableObject.CreateInstance<UniversalRendererData>();
                data.postProcessData=Load<PostProcessData>(U+"Runtime/Data/PostProcessData.asset");
                AssetDatabase.CreateAsset(data,path);
            }
            if(!data.TryGetRendererFeature<ScreenSpaceAmbientOcclusion>(out var contact)){
                contact=ScriptableObject.CreateInstance<ScreenSpaceAmbientOcclusion>();
                contact.name="Contact | stone and silk";
                AssetDatabase.AddObjectToAsset(contact,data);
                data.rendererFeatures.Add(contact);
                using var serialized=new SerializedObject(data);
                var map=serialized.FindProperty("m_RendererFeatureMap");
                map.arraySize=data.rendererFeatures.Count;
                if(AssetDatabase.TryGetGUIDAndLocalFileIdentifier(contact,out _,out long id))
                    map.GetArrayElementAtIndex(map.arraySize-1).longValue=id;
                serialized.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(contact);
                data.SetDirty();EditorUtility.SetDirty(data);
                AssetDatabase.SaveAssetIfDirty(data);
            }
            for(int i=1;i<renderers.arraySize;i++)
                if(renderers.GetArrayElementAtIndex(i).objectReferenceValue==data)return i;
            int index=renderers.arraySize;
            renderers.arraySize=index+1;
            renderers.GetArrayElementAtIndex(index).objectReferenceValue=data;
            so.ApplyModifiedPropertiesWithoutUndo();
            AssetDatabase.SaveAssetIfDirty(rp);
            return index;
        }

        static VolumeProfile LensProfile()
        {
            const string path=Settings+"First Light.asset";
            var p=AssetDatabase.LoadAssetAtPath<VolumeProfile>(path);
            if(!p){
                p=ScriptableObject.CreateInstance<VolumeProfile>();
                AssetDatabase.CreateAsset(p,path);
            }
            T Find<T>() where T:VolumeComponent
            {
                if(p.TryGet<T>(out var component))return component;
                var c=p.Add<T>(false);
                c.name=typeof(T).Name;
                AssetDatabase.AddObjectToAsset(c,p);
                return c;
            }
            var ao=Find<ScreenSpaceAmbientOcclusionVolumeOverride>();
            ao.SetAllOverridesTo(true);
            ao.quality=ScreenSpaceAmbientOcclusionQuality.Custom;
            ao.mode=ScreenSpaceAmbientOcclusionMode.SSAO;
            ao.depthSource=ScreenSpaceAmbientOcclusionDepthSource.Depth;
            ao.normalQuality=ScreenSpaceAmbientOcclusionNormalQuality.High;
            ao.blurQuality=ScreenSpaceAmbientOcclusionBlurQuality.High;
            ao.sampleCount=ScreenSpaceAmbientOcclusionSampleCount.High;
            ao.method=ScreenSpaceAmbientOcclusionNoiseMethod.InterleavedGradient;
            ao.afterOpaque=true;
            ao.downsample=false;
            ao.intensity=1.74f;
            ao.radius=.137f;
            ao.falloffDistance=22f;
            EditorUtility.SetDirty(ao);
            var bloom=Find<Bloom>();
            bloom.intensity.Override(.653f);
            bloom.threshold.Override(.893f);
            bloom.scatter.Override(.721f);
            bloom.tint.Override(new Color(1,.881f,.697f));
            var vignette=Find<Vignette>();
            vignette.intensity.Override(.177f);
            vignette.smoothness.Override(.338f);
            vignette.color.Override(new Color(.089f,.041f,.093f));
            EditorUtility.SetDirty(bloom);EditorUtility.SetDirty(vignette);
            EditorUtility.SetDirty(p);AssetDatabase.SaveAssetIfDirty(p);
            return p;
        }

        public static string UpdateLight()
        {
            EnsureSafe();
            int i=Register();
            var profile=LensProfile();
            return $"Renderer {i} uses {profile.components.Count} volume overrides";
        }

        static Material Surface(string title,string effect,Pigment swatch=null)
        {
            var shader=Shader.Find("Hourmorrow/Sanctuary/"+effect);
            if(!shader||ShaderUtil.ShaderHasError(shader))throw new InvalidOperationException(effect);
            string path=Paints+title+".mat";
            var m=AssetDatabase.LoadAssetAtPath<Material>(path);
            if(!m){
                m=new Material(shader){name=title};
                AssetDatabase.CreateAsset(m,path);
            }
            m.shader=shader;
            m.SetTexture("_SunDepth",Load<Texture2D>(Dir+"Court/Sun.hmlight"));
            m.SetTexture("_GroundLight",Load<Texture2D>(Dir+"Court/Floor.hmlight"));
            m.SetTexture("_Clouds",Load<Texture2D>(Dir+"Court/FirstLight.png"));
            m.SetFloat("_Exposure",1);
            m.SetFloat("_Actor",swatch==null?0:1);
            if(swatch!=null){
                var v=swatch.values;
                float radiance=title.Contains("Hollow")?0:title.Contains("Candle pupils")?4.06f:v[6];
                int type=title.StartsWith("Dusk")?6:title.Contains("Candle pupils")?10:v[4]>.35f?2:0;
                m.SetVector("_Tint",new Vector4(v[0],v[1],v[2],v[3]));
                m.SetVector("_Surface",new Vector4(v[4],v[5],radiance,type));
            }
            EditorUtility.SetDirty(m);
            AssetDatabase.SaveAssetIfDirty(m);
            return m;
        }

        static GameObject Child(Transform parent,string name)
        {
            var obj=new GameObject(name);
            if(parent)obj.transform.SetParent(parent,false);
            return obj;
        }

        static long PlaceCourt(TempleGame game)
        {
            var stone=Surface("Sanctuary",Stone);
            var window=Surface("Opaline","Crystal");
            var pond=Surface("Cloud pool","Basin");
            var horizon=Surface("Horizon","Dawn sky");
            var spires=Surface("Chimes","Bell islands");
            long count=0;
            foreach(var pair in new[]{("Ground","Bench"),("Dial","Atelier"),("Trees","BlossomEN"),("Aerial","Islands")}){
                var group=Child(game.transform,pair.Item1);
                var pieces=AssetDatabase.LoadAllAssetsAtPath(Dir+"Court/"+pair.Item1+".hmregion").OfType<Mesh>();
                foreach(var mesh in pieces.OrderBy(m=>m.name,StringComparer.Ordinal)){
                    // Unity assigns the container name to the first imported mesh.
                    string tag=mesh.name==pair.Item1?pair.Item2:mesh.name;
                    var child=Child(group.transform,tag);
                    child.AddComponent<MeshFilter>().sharedMesh=mesh;
                    var mr=child.AddComponent<MeshRenderer>();
                    mr.sharedMaterial=tag switch{
                        "Sky"=>horizon,"Islands"=>spires,"Water"=>pond,
                        "Crystal" or "Steam" or "LensDesk" or "LensWest" or "Mica"=>window,
                        _=>stone
                    };
                    mr.shadowCastingMode=ShadowCastingMode.Off;
                    mr.lightProbeUsage=LightProbeUsage.Off;
                    mr.reflectionProbeUsage=ReflectionProbeUsage.Off;
                    if(tag=="Water")child.layer=4;
                    if(tag=="Wick")game.wick=child.transform;
                    if(tag=="Light")game.sparks=child.transform;
                    if(tag=="Orbit")game.orbit=child.transform;
                    count+=mesh.GetIndexCount(0)/3;
                }
            }
            if(count<1000000||!game.orbit||!game.wick||!game.sparks)throw new InvalidDataException("Incomplete temple.");
            return count;
        }

        static void PlaceTraveler(TempleGame game)
        {
            var palette=JsonUtility.FromJson<Book>(Load<TextAsset>(Dir+"Hero/Pigments.json").text);
            var paints=palette.items.ToDictionary(p=>p.name,p=>Surface(p.name.Replace(" · "," - "),
                p.name.Contains("honey glass")?"Crystal":Stone,p));
            var clips=AssetDatabase.LoadAllAssetsAtPath(Hero).OfType<AnimationClip>()
                .Where(c=>c.name.StartsWith("HM.")).ToDictionary(c=>c.name);
            game.idle=clips["HM.01_Idle"];
            game.walk=clips["HM.03_Walk"];
            game.turn=clips["HM.04_Turn"];
            game.salute=clips["HM.05_Select"];
            game.actor=Child(game.transform,"Traveler").transform;
            game.actor.SetPositionAndRotation(TempleLayout.Spawn,Quaternion.Euler(0,43,0));
            var model=UnityEngine.Object.Instantiate(Load<GameObject>(Hero),game.actor,false);
            model.name="HM | TempleRig";
            model.transform.localScale=Vector3.one*.32f;
            model.transform.SetLocalPositionAndRotation(Vector3.zero,Quaternion.identity);
            if(model.TryGetComponent<Animation>(out var a)){
                a.playAutomatically=false;a.enabled=false;
            }
            foreach(var sk in model.GetComponentsInChildren<SkinnedMeshRenderer>()){
                sk.sharedMaterials=sk.sharedMaterials.Select(m=>paints[m.name]).ToArray();
                sk.updateWhenOffscreen=true;
                sk.shadowCastingMode=ShadowCastingMode.TwoSided;
                sk.lightProbeUsage=LightProbeUsage.Off;
                sk.reflectionProbeUsage=ReflectionProbeUsage.Off;
            }
            game.skin=model;
        }

        static void PlaceCamera(TempleGame game,int rendererIndex)
        {
            var sunlight=Child(game.transform,"Sun | dawn").AddComponent<Light>();
            sunlight.type=LightType.Directional;
            sunlight.transform.rotation=Quaternion.LookRotation(-new Vector3(.791844f,.319715f,.521450f),Vector3.up);
            sunlight.color=new Color(1,.78f,.52f);
            sunlight.shadows=LightShadows.Hard;
            sunlight.shadowBias=.12f;
            sunlight.shadowNormalBias=.15f;
            RenderSettings.sun=sunlight;
            RenderSettings.skybox=null;
            RenderSettings.ambientMode=AmbientMode.Flat;
            RenderSettings.ambientLight=new Color(.59f,.56f,.66f);
            game.daylight=sunlight;
            var volume=Child(game.transform,"Lens | sun scatter").AddComponent<Volume>();
            volume.isGlobal=true;volume.priority=11;
            volume.sharedProfile=LensProfile();
            var cam=Child(game.transform,"Dawn | main").AddComponent<Camera>();
            cam.gameObject.tag="MainCamera";
            cam.gameObject.AddComponent<AudioListener>();
            cam.allowHDR=true;
            cam.clearFlags=CameraClearFlags.SolidColor;
            cam.backgroundColor=new Color(.641f,.615f,.762f);
            var data=cam.GetUniversalAdditionalCameraData();
            data.SetRenderer(rendererIndex);
            data.renderShadows=true;
            data.renderPostProcessing=true;
            data.antialiasing=AntialiasingMode.SubpixelMorphologicalAntiAliasing;
            data.antialiasingQuality=AntialiasingQuality.High;
            var view=cam.gameObject.AddComponent<TempleCamera>();
            view.rendererIndex=rendererIndex;
            game.view=view;
            view.Initialize(game.actor);
        }

        static void PlaceOccluders(TempleGame game)
        {
            var root=Child(game.transform,"Camera | solid architecture").transform;
            foreach(var s in TempleLayout.Solids.Where(s=>s.Height>1.3f)){
                var obj=Child(root,s.Name);
                obj.layer=TempleLayout.BlockerLayer;
                obj.transform.SetPositionAndRotation(
                    new Vector3(s.Center.x,s.Height*.5f,s.Center.y),Quaternion.Euler(0,s.Yaw,0));
                obj.AddComponent<BoxCollider>().size=new Vector3(s.Half.x*2,s.Height,s.Half.y*2);
            }
            void Stem(string name,float x,float z,float r,float h){
                var obj=Child(root,name);
                obj.layer=TempleLayout.BlockerLayer;
                obj.transform.position=new Vector3(x,h*.5f,z);
                var col=obj.AddComponent<CapsuleCollider>();
                col.height=h;col.radius=r;
            }
            // A pitched, zoomed-out view can hit the masonry above the straight jambs.
            // Keep the opening clear by following the curve instead of boxing the span.
            void Arch(string name,float x,float z,float y,float inner,float yaw)
            {
                var span=Child(root,name).transform;
                span.SetPositionAndRotation(new Vector3(x,y,z),Quaternion.Euler(0,yaw,0));
                const int count=14;
                float half=Mathf.PI*.5f/count;
                float r=inner+.275f;
                for(int i=0;i<count;i++){
                    float a=(i+.5f)*Mathf.PI/count;
                    var stone=Child(span,"Voussoir "+(i+1));
                    stone.layer=TempleLayout.BlockerLayer;
                    stone.transform.SetLocalPositionAndRotation(
                        new Vector3(r*Mathf.Cos(a),r*Mathf.Sin(a),0),
                        Quaternion.Euler(0,0,a*Mathf.Rad2Deg-90));
                    stone.AddComponent<BoxCollider>().size=new Vector3(
                        2*(r+.255f)*Mathf.Tan(half),.568f,.976f);
                }
            }
            Arch("Chapters",-3.64f,5.72f,3.0824f,1.61f,0);
            Arch("Passage",-3.64f,8.46f,2.9324f,1.61f,0);
            Arch("Western cloister",-6.47f,1.5f,2.77f,1.41f,-57);
            Arch("Eastern cloister",6.09f,2.36f,2.84f,1.53f,45);
            Stem("Ginkgo",3.84f,3.83f,.434f,4.79f);
            Stem("Trunk",-6.22f,3.96f,.413f,4.39f);
            Stem("Brass and crystal",.167f,0,.53f,2.785f);
        }

        [MenuItem("Hourmorrow/Temple/Create if missing")]
        public static void Create()=>Assemble(false);

        public static string Assemble(bool replace)
        {
            EnsureSafe();
            if(!replace&&File.Exists(Boot.Temple))
                throw new InvalidOperationException("Temple.unity already exists. Use the saved scene.");
            foreach(var path in new[]{"Materials","Settings","Scenes"})
                if(!AssetDatabase.IsValidFolder(Dir+path))AssetDatabase.CreateFolder("Assets/Temple",path);
            int renderer=Register();
            var old=SceneManager.GetActiveScene();
            var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Additive);
            try{
                SceneManager.SetActiveScene(scene);
                var root=Child(null,"Hourmorrow | Sanctuary");
                var game=root.AddComponent<TempleGame>();
                var script=root.AddComponent<TempleOverlay>();
                script.engraved=Load<Font>(Dir+"Fonts/ZCOOLXiaoWei-Regular.ttf");
                script.brush=Load<Font>(Dir+"Fonts/MaShanZheng-Regular.ttf");
                long triangles=PlaceCourt(game);
                PlaceTraveler(game);
                PlaceOccluders(game);
                PlaceCamera(game,renderer);
                if(!EditorSceneManager.SaveScene(scene,Boot.Temple))
                    throw new IOException("Could not save "+Boot.Temple);
                var list=EditorBuildSettings.scenes.ToList();
                if(!list.Any(s=>s.path==Boot.Temple)){
                    list.Add(new EditorBuildSettingsScene(Boot.Temple,true));
                    EditorBuildSettings.scenes=list.ToArray();
                }
                return $"Saved {Boot.Temple}, renderer {renderer}, {triangles} court triangles, {root.GetComponentsInChildren<Camera>().Length} camera";
            }finally{
                SceneManager.SetActiveScene(old);
                EditorSceneManager.CloseScene(scene,true);
            }
        }

        public static string Check()
        {
            EnsureSafe();
            var active=SceneManager.GetActiveScene();
            var scene=EditorSceneManager.OpenScene(Boot.Temple,OpenSceneMode.Additive);
            try{
                var objs=scene.GetRootGameObjects().SelectMany(go=>go.GetComponentsInChildren<Transform>()).ToArray();
                var game=objs.Select(t=>t.GetComponent<TempleGame>()).Single(g=>g);
                var render=objs.Select(t=>t.GetComponent<Renderer>()).Where(r=>r).ToArray();
                if(render.Any(r=>r.sharedMaterials.Any(m=>!m||!m.shader||ShaderUtil.ShaderHasError(m.shader))))
                    throw new InvalidDataException("Missing material or shader.");
                if(!game.GetComponent<TempleOverlay>().engraved||!game.GetComponent<TempleOverlay>().brush||game.view.rendererIndex<=0||!game.orbit||!game.wick||!game.sparks||!game.daylight)
                    throw new InvalidDataException("Missing assembly reference.");
                var motion=new TempleRigMotion(game.skin,game.idle,game.walk,game.turn,game.salute){GazeWeight=1};
                motion.Step(0,0,0,false,0,TempleLayout.Floor);
                if(motion.SoleSamples==0||Mathf.Abs(motion.SupportGap)>.004f)
                    throw new InvalidDataException("The hero is not grounded.");
                return $"{render.Length} renderers, {motion.CurrentClip}, {motion.SoleSamples} sole samples, gap {motion.SupportGap*1000:F3} mm, renderer {game.view.rendererIndex}, {game.view.transform.position:F3}";
            }finally{
                SceneManager.SetActiveScene(active);
                EditorSceneManager.CloseScene(scene,true);
            }
        }

        // The official CLI schedules this on the main thread, outside its eval callback.
        [MenuItem("Hourmorrow/Temple/Build Windows player")]
        public static void BuildWindows()=>QueueBuild("Temple42");
        public static string QueueBuild(string folder)
        {
            EnsureSafe();
            if(!System.Text.RegularExpressions.Regex.IsMatch(folder,@"^Temple[A-Za-z0-9_-]+$"))
                throw new ArgumentException("Use a dedicated temple build folder.");
            var files=EditorBuildSettings.scenes.Where(s=>s.enabled).Select(s=>s.path).ToArray();
            if(!files.Contains(Boot.Temple))throw new InvalidOperationException("Temple is missing from build settings.");
            var path=Path.GetFullPath("Builds/"+folder);
            Directory.CreateDirectory(path);
            string state=Path.Combine(path,"BuildStatus.txt");
            File.WriteAllText(state,"QUEUED");
            EditorApplication.delayCall+=()=>{
                try{
                    EnsureSafe();
                    File.WriteAllText(state,"BUILDING");
                    var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions{
                        scenes=files,locationPathName=Path.Combine(path,"Hourmorrow.exe"),
                        target=BuildTarget.StandaloneWindows64,
                        options=BuildOptions.CompressWithLz4
                    });
                    var info=report.summary;
                    var notes=report.steps.SelectMany(s=>s.messages).Where(m=>m.type!=LogType.Log)
                        .Select(m=>m.type+" "+m.content).Distinct();
                    string result=info.result==BuildResult.Succeeded?"PASS":"FAIL";
                    File.WriteAllText(state,$"{result} {info.totalSize} bytes, {info.totalTime.TotalSeconds:F2}s, {info.totalErrors} errors, {info.totalWarnings} warnings\n"+
                        string.Join("\n",files)+"\n"+string.Join("\n",notes.Take(48)));
                }
                catch(Exception e){File.WriteAllText(state,"FAIL "+e);Debug.LogException(e);}
            };
            return state;
        }
    }
}
