// Orthographic visibility baking for the static courtyard. The actor casts its own runtime shadow.
using System;
using System.IO;
using System.Collections.Generic;
using System.Numerics;

public sealed class Daybreak
{
    const float Extent=11.0f;
    const int Field=1792, Survey=1792, Sun=3584;
    struct Point { public Vector3 p,n; public float total, free; }
    struct Coords { public float x,y,z; }
    Point[] vertices;
    int[] indices;
    Coords[] screen;
    float[] depth;
    Vector3 right,up,light;
    int resolution;
    float[] ambient=new float[Field*Field], direct=new float[Field*Field];
    void Read(string folder) {
        var vv=new List<Point>(1800000);
        var tt=new List<int>(5600000);
        using (var r=new BinaryReader(File.OpenRead(Path.Combine(folder,"Dawn.meshdata")))) {
            while(r.BaseStream.Position<r.BaseStream.Length){
                int nv=r.ReadInt32(),ni=r.ReadInt32(),offset=vv.Count;
                byte[] vb=r.ReadBytes(nv*24); float[] f=new float[nv*6];
                Buffer.BlockCopy(vb,0,f,0,vb.Length);
                for(int i=0;i<nv;i++){
                    int k=i*6;
                    vv.Add(new Point{ p=new Vector3(f[k],f[k+1],f[k+2]),
                        n=new Vector3(f[k+3],f[k+4],f[k+5])});
                }
                byte[] ib=r.ReadBytes(ni*4); int[] ix=new int[ni];
                Buffer.BlockCopy(ib,0,ix,0,ib.Length);
                for(int k=0;k<ni;k++)tt.Add(ix[k]+offset);
            }
        }
        vertices=vv.ToArray();indices=tt.ToArray();screen=new Coords[vv.Count];
        depth=new float[Sun*Sun];
    }
    void Project(Vector3 dir,int res) {
        light=Vector3.Normalize(dir);
        resolution=res;
        float factor=res/(2*Extent);
        right=Vector3.Normalize(Vector3.Cross(Vector3.UnitY,light));
        up=Vector3.Cross(light,right)*factor;
        right*=factor;
        float mid=res*.5f-.5f;
        for(int i=0;i<vertices.Length;i++){
            Vector3 p=vertices[i].p;
            screen[i]=new Coords{x=Vector3.Dot(p,right)+mid,y=Vector3.Dot(p,up)+mid,z=Vector3.Dot(p,light)};
        }
        for(int i=0;i<res*res;i++)depth[i]=-15;
        for(int k=0;k<indices.Length;k+=3) {
            Coords a=screen[indices[k]],b=screen[indices[k+1]],c=screen[indices[k+2]];
            int x0=(int)Math.Ceiling(Math.Min(a.x,Math.Min(b.x,c.x)));
            int x1=(int)Math.Floor(Math.Max(a.x,Math.Max(b.x,c.x)));
            int y0=(int)Math.Ceiling(Math.Min(a.y,Math.Min(b.y,c.y)));
            int y1=(int)Math.Floor(Math.Max(a.y,Math.Max(b.y,c.y)));
            if(y0>y1||x0>x1)continue;
            if(x0<0)x0=0;if(y0<0)y0=0;if(x1>=res)x1=res-1;if(y1>=res)y1=res-1;
            float bx=b.x-a.x, by=b.y-a.y, cx=c.x-a.x,cy=c.y-a.y;
            float det=bx*cy-by*cx;
            if(Math.Abs(det)<.0000001f)continue;
            float r=1/det; float du=cy*r,dv=-by*r,dz1=b.z-a.z,dz2=c.z-a.z;
            for(int y=y0;y<=y1;y++){
                float u=((x0-a.x)*cy-(y-a.y)*cx)*r,v=((y-a.y)*bx-(x0-a.x)*by)*r;
                for(int x=x0;x<=x1;x++,u+=du,v+=dv){
                    if(u<-.00001f||v<-.00001f||u+v>1.00001f)continue;
                    float z=a.z+u*dz1+v*dz2;
                    int at=y*res+x;if(z>depth[at])depth[at]=z;
                }
            }
        }
    }
    static float Floor(float x,float z) {
        if(z< -5.61f)return -.1024f;
        if(z< -5.354f)return -.0512f;
        if(z>4.09f && x> -6.1f && x< -1.18f)return z<4.346f?.0512f:.1024f;
        return 0;
    }
    void Shade(bool sun,float factor) {
        int dim=resolution;float scale=dim/(2*Extent);
        if(!sun){
            for(int i=0;i<vertices.Length;i++){
                Vector3 n=vertices[i].n;
                float w=Vector3.Dot(n,light);
                if(w<=.01f)continue;
                w*=.5f+.5f*light.Y;
                var p=screen[i];
                float dz=.0078f;
                int x=(int)(p.x+.5f+Vector3.Dot(n,right)*dz);
                int y=(int)(p.y+.5f+Vector3.Dot(n,up)*dz);
                if(x<0||x>=dim||y<0||y>=dim)continue;
                float delta=depth[y*dim+x]-p.z;
                vertices[i].total+=w;
                if(delta<.011f+.0072f/Math.Max(w,.11f))vertices[i].free+=w;
                else vertices[i].free+=w*(.51f-.51f/(1+delta*.34f));
            }
        }
        for(int z=0;z<Field;z++){
            float wz=((z+.5f)/Field-.5f)*20;
            for(int x=0;x<Field;x++){
                float wx=((x+.5f)/Field-.5f)*20;
                if(wz*wz+wx*wx>112)continue;
                Vector3 p=new Vector3(wx,Floor(wx,wz)+.002f,wz);
                int sx=(int)(Vector3.Dot(p,right)+dim*.5f),sy=(int)(Vector3.Dot(p,up)+dim*.5f);
                if(sx<0||sy<0||sx>=dim||sy>=dim)continue;
                float delta=depth[sy*dim+sx]-Vector3.Dot(p,light);
                int idx=z*Field+x;
                if(sun){
                    if(delta<.035f)direct[idx]+=factor;
                }else{
                    if(delta<.007f+.009f/light.Y)ambient[idx]+=factor;
                    else ambient[idx]+=factor*(.57f-.57f/(1+delta*.534f));
                }
            }
        }
    }
    static byte Value(float a){return (byte)Math.Min(255,Math.Max(0,(int)(a*255+.5f)));}
    void Run(string folder,int count,int solar){
        Read(folder);
        float sum=0;
        for(int j=0;j<count;j++)sum+=(j+.5f)/count;
        for(int j=0;j<count;j++){
            double y=(j+.5)/count,r=Math.Sqrt(1-y*y),theta=2.399963229728653*j;
            Project(new Vector3((float)(r*Math.Cos(theta)),(float)y,(float)(r*Math.Sin(theta))),Survey);
            Shade(false,(float)y/sum);
        }
        byte[] occlusion=new byte[vertices.Length];
        for(int i=0;i<vertices.Length;i++){
            Point p=vertices[i];
            float v=p.total>.02f?p.free/p.total:.384f;
            occlusion[i]=Value(.23f+.77f*v);
        }
        File.WriteAllBytes(Path.Combine(folder,"Dawn.ao"),occlusion);
        double a=56.6*Math.PI/180.0;
        Vector3 direction=Vector3.Normalize(new Vector3((float)Math.Sin(a),.3374f,(float)Math.Cos(a)));
        Vector3 side=Vector3.Normalize(Vector3.Cross(Vector3.UnitY,direction));
        Vector3 vert=Vector3.Cross(direction,side);
        for(int j=0;j<solar;j++){
            double theta=2.399963229728653*j;
            float r=(float)Math.Sqrt((j+.5)/solar)*.0176f;
            Project(direction+r*(side*(float)Math.Cos(theta)+vert*(float)Math.Sin(theta)),1792);
            Shade(true,1f/solar);
        }
        byte[] ground=new byte[Field*Field*2];
        for(int i=0;i<ambient.Length;i++){
            int x=i%Field,y=i/Field;
            float ao=0,sun=0,weight=0;
            for(int z=Math.Max(y-2,0);z<=Math.Min(y+2,Field-1);z++)
            for(int u=Math.Max(x-2,0);u<=Math.Min(x+2,Field-1);u++){
                float d=(z-y)*(z-y)+(u-x)*(u-x);
                float fac=1/(1+d*1.37f);
                ao+=ambient[z*Field+u]*fac;
                sun+=direct[z*Field+u]*fac;
                weight+=fac;
            }
            ground[2*i]=Value(.155f+.845f*ao/weight);
            ground[2*i+1]=Value(sun/weight);
        }
        File.WriteAllBytes(Path.Combine(folder,"Dawn.floor"),ground);
        Project(direction,Sun);
        ushort[] tex=new ushort[Sun*Sun];
        for(int i=0;i<tex.Length;i++)tex[i]=(ushort)Math.Min(65535,Math.Max(0,(int)(32768+depth[i]*2730.0f)));
        byte[] raw=new byte[tex.Length*2];Buffer.BlockCopy(tex,0,raw,0,raw.Length);
        File.WriteAllBytes(Path.Combine(folder,"Dawn.sun"),raw);
    }
    public static void Bake(string folder,int directions,int diskSamples){
        new Daybreak().Run(folder,directions,diskSamples);
    }
}
