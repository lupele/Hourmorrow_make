using UnityEngine;
using UnityEngine.UI;

namespace Hourmorrow.Temple
{
    // Four vertices per visible glyph. Only left-aligned display text receives tracking.
    [RequireComponent(typeof(Text))]
    public sealed class TempleLettering : BaseMeshEffect
    {
        bool raised;
        float step;
        public void Configure(bool display,float size)
        {
            float target=display?Mathf.Round(size*(size>=50?.184f:.112f)):0;
            if(raised==display&&Mathf.Approximately(step,target))return;
            raised=display;step=target;
            graphic.SetVerticesDirty();
        }

        public override void ModifyMesh(VertexHelper vertices)
        {
            if(!raised||!IsActive())return;
            UIVertex v=default;
            for(int i=0;i<vertices.currentVertCount;i++){
                vertices.PopulateUIVertex(ref v,i);
                v.position.x+=step*(i/4);
                var color=(Color)v.color;
                if(i%4>=2)color*=new Color(.978f,.812f,.586f);
                v.color=color;
                vertices.SetUIVertex(v,i);
            }
        }
    }
}
