using UnityEngine;

namespace Hourmorrow.Temple
{
    // Distances in metres, measured in the Blender court. XY on its plan is XZ in the player.
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public static class TempleLayout
    {
        public static readonly Vector3 Spawn=new(-1.78f,-.1024f,-6.64f);
        public static readonly Vector3 Dial=new(-3.64f,.1024f,5.10f);
        public const float Radius=.224f;
        public const int BlockerLayer=30;
        public const float WalkRadius=8.106f-Radius;

        public static float Floor(Vector3 p)
        {
            if(p.z< -5.61f)return -.1024f;
            if(p.z< -5.354f)return -.0512f;
            if(p.z>=4.09f&&p.x>= -6.10f&&p.x<= -1.18f)
                return p.z<4.346f?.0512f:.1024f;
            return 0;
        }

        public static bool AtDoor(Vector3 p) =>
            p.z>=4.09f && p.z<=6.41f && Mathf.Abs(p.x-Dial.x)<=1.238f &&
            (new Vector2(p.x-Dial.x,p.z-Dial.z)).sqrMagnitude<=1.31f*1.31f;

        public readonly struct Solid
        {
            public readonly string Name;
            public readonly Vector2 Center, Half;
            public readonly float Yaw, Height;
            public readonly bool Round;
            readonly float cos,sin;
            public Solid(string name,float x,float z,float r,float h) : this(name,x,z,r,r,0,h,true){}
            public Solid(string name,float x,float z,float hx,float hz,float yaw,float h,bool round=false)
            {
                Name=name;Center=new Vector2(x,z);Half=new Vector2(hx,hz);Yaw=yaw;Height=h;Round=round;
                float t=yaw*Mathf.Deg2Rad;
                cos=Mathf.Cos(t);sin=Mathf.Sin(t);
            }
            public Vector2 Constrain(Vector2 position)
            {
                Vector2 d=position-Center;
                if(Round){
                    float sum=Half.x+Radius;
                    if(d.sqrMagnitude>=sum*sum)return position;
                    return Center+(d.sqrMagnitude<1e-10f?Vector2.down:d.normalized)*sum;
                }
                var q=new Vector2(d.x*cos-d.y*sin,d.x*sin+d.y*cos);
                var nearest=new Vector2(Mathf.Clamp(q.x,-Half.x,Half.x),Mathf.Clamp(q.y,-Half.y,Half.y));
                var normal=q-nearest;
                if(normal.sqrMagnitude>=Radius*Radius)return position;
                if(normal.sqrMagnitude<1e-10f){
                    if(Half.x-Mathf.Abs(q.x)<Half.y-Mathf.Abs(q.y)){
                        normal=new Vector2(Mathf.Sign(q.x),0);nearest.x=normal.x*Half.x;
                    }else{
                        normal=new Vector2(0,Mathf.Sign(q.y));nearest.y=normal.y*Half.y;
                    }
                }
                q=nearest+normal.normalized*Radius;
                return Center+new Vector2(q.x*cos+q.y*sin,-q.x*sin+q.y*cos);
            }
        }
        public static readonly Solid[] Solids = {
            new("Basin",0,0,2.64f,.15f),
            new("Ginkgo",3.65f,3.83f,1.207f,.62f),
            new("Old roots",-6.31f,3.88f,.85f,.62f),
            new("South west",-5.49f,-4.38f,1.08f,.54f),
            new("South east",4.12f,-4.64f,1.12f,.54f),
            new("Dial window",-6.74f,-1.62f,.741f,.47f),
            new("Wick | worktable",1.315f,-6.324f,1.268f,.497f,6.5f,.936f),
            new("Wick | stool",1.09669f,-7.02507f,.29f,.24f,6.5f,.469f),
            new("Wick | flower trough",-.20287f,-6.04206f,.237f,.438f,6.5f,.47f),
            new("Bench",1.664f,7.259f,.978f,.293f,12,.63f),
            new("Daffodils",-2.966f,-7.293f,.887f,.235f,22,.53f),
            new("Gate L",-5.52f,5.72f,.404f,.493f,0,3.23f),
            new("Gate R",-1.76f,5.72f,.404f,.493f,0,3.23f),
            new("Return L",-5.52f,8.46f,.404f,.493f,0,3.09f),
            new("Return R",-1.76f,8.46f,.404f,.493f,0,3.09f),
            new("West L",-7.385f,.091f,.412f,.484f,-57,3.084f),
            new("West R",-5.555f,2.909f,.412f,.484f,-57,3.084f),
            new("East L",4.817f,3.633f,.412f,.484f,45,3.084f),
            new("East R",7.363f,1.087f,.412f,.484f,45,3.084f),
            new("Bridge L",-5.982f,6.88f,.158f,2.489f,0,.99f),
            new("Bridge R",-1.298f,6.88f,.158f,2.489f,0,.99f),
            new("The end of the bridge",-3.64f,9.183f,2.342f,.162f,0,.547f)
        };
        public static Vector3 Move(Vector3 start,Vector3 displacement)
        {
            var q=new Vector2(start.x,start.z);
            var delta=new Vector2(displacement.x,displacement.z);
            int steps=Mathf.Max(1,Mathf.CeilToInt(delta.magnitude/.063f));
            for(int i=0;i<steps;i++){
                q+=delta/steps;
                for(int pass=0;pass<3;pass++){
                    // The rear loggia extends beyond the circular paving.
                    if(q.y>4.16f&&q.x> -5.81f&&q.x< -1.466f)
                        q.y=Mathf.Min(q.y,8.796f);
                    else q=Vector2.ClampMagnitude(q,WalkRadius);
                    foreach(var solid in Solids)q=solid.Constrain(q);
                }
            }
            var p=new Vector3(q.x,0,q.y);p.y=Floor(p);
            return p;
        }
    }
}