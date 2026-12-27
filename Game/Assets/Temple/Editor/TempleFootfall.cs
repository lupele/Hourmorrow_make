using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object=UnityEngine.Object;

namespace Hourmorrow.Temple.Editor
{
    /// <summary>Independent check on the imported skin. Never moves the actor in the saved scene.</summary>
    public static class TempleFootfall
    {
        [MenuItem("Hourmorrow/Temple/Measure stair contact")]
        public static void Measure()=>Debug.Log(Check());

        const string Rig="Assets/Temple/Hero/HM_TempleRig_Sanctuary.fbx";
        const float Tolerance=.003f;
        public static string Check()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode||EditorApplication.isCompiling||BuildPipeline.isBuildingPlayer)
                throw new InvalidOperationException("Run outside play mode after import and building finish.");
            var temp=EditorSceneManager.NewPreviewScene();
            var mesh=new Mesh();
            try{
                var source=AssetDatabase.LoadAssetAtPath<GameObject>(Rig);
                var actor=new GameObject("Step survey").transform;
                SceneManager.MoveGameObjectToScene(actor.gameObject,temp);
                var body=(GameObject)PrefabUtility.InstantiatePrefab(source,temp);
                body.transform.SetParent(actor,false);
                body.transform.localScale=Vector3.one*.32f;
                body.transform.SetLocalPositionAndRotation(Vector3.zero,Quaternion.identity);
                if(body.TryGetComponent<Animation>(out var legacy))legacy.enabled=false;
                var skin=body.GetComponentInChildren<SkinnedMeshRenderer>();
                var clips=AssetDatabase.LoadAllAssetsAtPath(Rig).OfType<AnimationClip>().ToArray();
                AnimationClip Clip(string id)=>clips.Single(c=>c.name.StartsWith(id,StringComparison.Ordinal));
                var motion=new TempleRigMotion(body,Clip("HM.01"),Clip("HM.03"),Clip("HM.04"),Clip("HM.05"));
                // Classify by dominant bone, not by the lowest point of a silhouette.
                // Bone weights are available to the editor even with runtime Read/Write disabled.
                var bones=skin.bones;
                var foot=skin.sharedMesh.boneWeights.Select(w=>{
                    string name=bones[w.boneIndex0].name;
                    return name.StartsWith("Foot.",StringComparison.Ordinal)||name.StartsWith("Shin.",StringComparison.Ordinal);
                }).ToArray();
                if(!foot.Contains(true)||!foot.Contains(false))throw new InvalidOperationException("Unknown skin groups");
                var vertices=new List<Vector3>(foot.Length);
                float min=100,max=-100,hem=100,lift=0,ankle=0;
                int count=0,shoes=0,drape=0;
                string detail="";
                void Inspect(int hz,string action)
                {
                    skin.BakeMesh(mesh,true);
                    mesh.GetVertices(vertices);
                    if(vertices.Count!=foot.Length)throw new InvalidOperationException("Skin vertex order changed.");
                    var m=skin.transform.localToWorldMatrix;
                    float sole=100,cloth=100;
                    for(int j=0;j<vertices.Count;j++){
                        var p=m.MultiplyPoint3x4(vertices[j]);
                        if(p.y>.366f)continue;
                        float delta=p.y-TempleLayout.Floor(p);
                        if(foot[j])sole=Mathf.Min(sole,delta);
                        else cloth=Mathf.Min(cloth,delta);
                    }
                    min=Mathf.Min(min,sole);max=Mathf.Max(max,sole);
                    hem=Mathf.Min(hem,cloth);
                    ankle=Mathf.Max(ankle,motion.AnkleError);
                    lift=Mathf.Max(lift,motion.HemLift);
                    count++;
                    if(Mathf.Abs(sole)>Tolerance)shoes++;
                    if(cloth< -Tolerance)drape++;
                    if(detail.Length==0&&(Mathf.Abs(sole)>Tolerance||cloth< -Tolerance))
                        detail=$" First violation {action} {hz}Hz, {actor.position:F4}, {actor.eulerAngles.y:F1} deg, {motion.CurrentClip} {motion.NormalizedTime:F4} sole={sole:F6}, cloth={cloth:F6}.";
                }

                Func<Vector3,float> floor=TempleLayout.Floor;
                foreach(var center in new[]{new Vector3(-3.613f,0,4.218f),new Vector3(-1.78f,0,-5.482f)}){
                    foreach(float yaw in new[]{-.9694f,24f,-41f}){
                        foreach(int direction in new[]{1,-1}){
                            actor.rotation=Quaternion.Euler(0,direction==1?yaw:yaw+180,0);
                            for(int pass=0;pass<9;pass++){
                                int hz=pass%2==0?30:60;
                                float dist=1.36f/hz;
                                float dz=dist*Mathf.Cos(yaw*Mathf.Deg2Rad);
                                for(int i=0;i<Mathf.RoundToInt(1.25f/dz);i++){
                                    float z=direction*(-.61f+dz*i+pass*.0029f);
                                    var loc=center+new Vector3(Mathf.Tan(yaw*Mathf.Deg2Rad)*z,0,z);
                                    loc.y=floor(loc);
                                    actor.position=loc;
                                    motion.Step(1f/hz,dist,0,false,0,floor);
                                    if(Mathf.Abs(z)<=.476f)Inspect(hz,direction==1?"up":"down");
                                }
                            }
                        }
                    }
                    foreach(float offset in new[]{-.154f,-.12f,-.073f,.111f,.163f}){
                        var standing=center+Vector3.forward*offset;
                        standing.y=floor(standing);
                        actor.position=standing;
                        for(int i=0;i<127;i++){
                            float turn=i<24||i>=114?0:4;
                            actor.rotation=Quaternion.Euler(0,actor.eulerAngles.y+turn,0);
                            motion.Step(1f/30f,0,turn,false,0,floor);
                            Inspect(30,turn==0?"still":"turn");
                        }
                    }
                }
                string report=string.Format(CultureInfo.InvariantCulture,
                    "bakes={0} vertices={1} sole_mm=[{2:F5},{3:F5}] hem_min_mm={4:F4} lift_max_mm={5:F4} ankle_mm={6:F4} bad_foot={7} bad_cloth={8}",
                    count,vertices.Count,1000*min,1000*max,1000*hem,1000*lift,1000*ankle,shoes,drape);
                if(shoes+drape>0||ankle>.001f)throw new InvalidOperationException(report+detail);
                return "PASS "+report;
            }finally{
                Object.DestroyImmediate(mesh);
                EditorSceneManager.ClosePreviewScene(temp);
            }
        }
    }
}
