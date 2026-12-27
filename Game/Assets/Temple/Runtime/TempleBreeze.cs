using UnityEngine;
using UnityEngine.Rendering;

namespace Hourmorrow.Temple
{
    // A tiny, single-draw mesh of pleated, split ginkgo fans. The leaves start in the
    // crown, stall as the blade flips over, then settle on the paving or the basin.
    // A deterministic stream keeps the art direction independent of gameplay RNG.
    internal sealed class TempleBreeze
    {
        const int Leaves=19, Ribs=14;
        const int Stride=2*(Ribs+1)+5;
        readonly Mesh mesh;
        readonly Vector3[] shape=new Vector3[Stride];
        readonly Vector3[] normals=new Vector3[Stride];
        readonly Vector3[] points=new Vector3[Leaves*Stride];
        readonly Vector3[] axes=new Vector3[Leaves*Stride];
        readonly Leaf[] fans=new Leaf[Leaves];
        readonly Bounds bounds=new(new Vector3(2.4f,2.5f,2.5f),new Vector3(10,7,10));

        readonly struct Leaf
        {
            public readonly Vector3 branch;
            public readonly Vector2 current;
            public readonly float seconds, delta, twist, scale;
            public Leaf(int i)
            {
                float a=i*2.399963f, r=1.29f+.829f*Mathf.Sin(2.783f*i+.713f);
                branch=new Vector3(3.588f+r*Mathf.Cos(a),4.04f+.73f*Mathf.Sin(i*1.82f),
                    3.466f+r*Mathf.Sin(a));
                current=new Vector2(-1.482f+1.086f*Mathf.Cos(1.807f*i),-1.462f+.826f*Mathf.Sin(i*3.49f));
                seconds=11.8f+1.719f*Mathf.Cos(a*.809f);
                delta=Mathf.Repeat(i*.381966f+.112f,1);
                twist=31.361f*i;
                scale=.047f+.0127f*Mathf.Sin(4.831f*i);
            }
        }

        public TempleBreeze(Transform root,Material foliage)
        {
            var go=new GameObject("Breeze | drifting ginkgo");
            go.transform.SetParent(root,false);
            mesh=new Mesh{name="Split fans"};
            mesh.MarkDynamic();
            go.AddComponent<MeshFilter>().sharedMesh=mesh;
            var draw=go.AddComponent<MeshRenderer>();
            draw.sharedMaterial=foliage;
            draw.shadowCastingMode=ShadowCastingMode.Off;
            draw.lightProbeUsage=LightProbeUsage.Off;
            draw.reflectionProbeUsage=ReflectionProbeUsage.Off;

            var uv=new Vector4[points.Length];
            var traits=new Vector4[points.Length];
            var tint=new Color32[points.Length];
            var faces=new int[Leaves*(Ribs*9+6)];
            int cursor=0;
            void Face(int a,int b,int c)
            {
                faces[cursor++]=a; faces[cursor++]=b; faces[cursor++]=c;
            }

            for(int j=0;j<=Ribs;j++){
                float t=2f*j/Ribs-1, a=t*.989f;
                float flute=j%2==0?.027f:-.023f;
                float bowl=t*t*.135f;
                float cut=j==Ribs/2?.739f:1f-.097f*Mathf.Abs(t)+.033f*Mathf.Cos(j*2.824f);
                int v=j*2+1;
                shape[v]=new Vector3(Mathf.Sin(a)*.477f,flute*.61f+bowl*.48f,Mathf.Cos(a)*.51f);
                shape[v+1]=new Vector3(Mathf.Sin(a)*cut,flute+bowl+.03f,Mathf.Cos(a)*cut);
                normals[v]=normals[v+1]=new Vector3(-.21f*t+flute*4.1f,1,-.131f).normalized;
            }
            int tail=Stride-4;
            shape[tail]=new Vector3(-.014f,0,-.352f);
            shape[tail+1]=new Vector3(.012f,0,-.352f);
            shape[tail+2]=new Vector3(-.023f,0,.117f);
            shape[tail+3]=new Vector3(.023f,0,.117f);
            normals[0]=Vector3.up;
            for(int j=tail;j<Stride;j++) normals[j]=Vector3.up;

            for(int i=0;i<Leaves;i++){
                fans[i]=new Leaf(i);
                int a=i*Stride;
                for(int j=0;j<Stride;j++){
                    var p=shape[j];
                    float k=Mathf.Clamp01(p.z*.695f+.22f+.23f*Mathf.Cos(3.819f*i));
                    tint[a+j]=new Color32((byte)(171+80*k),(byte)(99+85*k),(byte)(19+34*k),255);
                    uv[a+j]=new Vector4(p.x,p.z,3,fans[i].delta);
                    // Same conventions as the packed foliage material, including normalized surface id.
                    traits[a+j]=new Vector4(.006f,.642f,.028f,3f/255f);
                }
                for(int j=0;j<Ribs;j++){
                    int v=a+2*j+1;
                    Face(a,v,v+2);
                    Face(v,v+1,v+2);Face(v+2,v+1,v+3);
                }
                Face(a+tail,a+tail+2,a+tail+1);
                Face(a+tail+1,a+tail+2,a+tail+3);
            }
            Move(0);
            mesh.colors32=tint;
            mesh.SetUVs(0,uv);
            mesh.SetUVs(1,traits);
            mesh.SetTriangles(faces,0,false);
            mesh.bounds=bounds;
        }

        public void Move(float seconds)
        {
            for(int i=0;i<Leaves;i++){
                ref readonly var f=ref fans[i];
                float t=Mathf.Repeat(seconds/f.seconds+f.delta,1f);
                float fwd=Mathf.Min(1,t*1.357f);
                float flight=1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(.869f,1,fwd));
                float a=seconds*2.154f+f.twist;
                float wobble=Mathf.Sin(a);
                float yaw=f.twist+Mathf.Sin(a*.69f)*52*flight+fwd*258;
                float pitch=flight*(37*wobble+9*Mathf.Cos(a*2.17f));
                float bank=flight*(Mathf.Sin(a*1.277f)*67+21);
                var rot=Quaternion.Euler(pitch,yaw,bank);
                Vector3 center=f.branch;
                center.x+=f.current.x*fwd+flight*(.267f*wobble+.158f*Mathf.Sin(.448f*a));
                center.z+=f.current.y*fwd+.214f*flight*Mathf.Cos(a*.846f);
                float y=TempleLayout.Floor(center);
                float radius=center.x*center.x+center.z*center.z;
                if(radius<6.81f)y=radius<5.52f?.056f:.142f;
                center.y=Mathf.Lerp(f.branch.y,y+.0023f,fwd)+flight*(.087f-.067f*Mathf.Cos(2*a));
                // The remaining leaves rest against the lip and fade back into the small leaf litter.
                float size=f.scale*Mathf.SmoothStep(0,1,Mathf.Clamp01(t*17))*
                    (1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(.9f,1,t)));
                int start=i*Stride;
                for(int j=0;j<Stride;j++){
                    points[start+j]=center+(rot*shape[j])*size;
                    axes[start+j]=rot*normals[j];
                }
            }
            mesh.SetVertices(points,0,points.Length,MeshUpdateFlags.DontRecalculateBounds);
            mesh.SetNormals(axes,0,axes.Length,MeshUpdateFlags.DontRecalculateBounds);
        }

        public void Dispose()=>Object.Destroy(mesh);
    }
}
