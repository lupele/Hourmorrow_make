using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;
using UnityEngine.UI;
using Label=UnityEngine.UI.Text;

namespace Hourmorrow.Temple
{
    // A small, resolution-independent overlay. Navigation belongs entirely to TempleGame.
    public sealed class TempleOverlay : MonoBehaviour
    {
        TempleGame game;
        public Font engraved, brush;
        public bool BrushTitle { get; set; }
        Canvas canvas;
        int sprites,lines,order;
        readonly List<RawImage> tiles=new();
        readonly List<Label> labels=new();
        Texture2D wash, seal, porch, tree, keyhole;
        float scale, left, top, opacity;
        readonly Color gold=new(1f,.82f,.52f,1f);
        readonly Color paper=new(1f,.953f,.82f,1f);
        readonly Color dim=new(.788f,.788f,.745f,1f);
        readonly Color ink=new(.062f,.087f,.126f,1f);
        readonly Color celadon=new(.637f,.884f,.812f,1f);
        static readonly Rect[] Chapters={new(1016,272,485,139), new(1016,429,485,139)};
        static readonly Rect Back=new(1347,726,160,72), Open=new(665,770,270,69);

        void Awake()
        {
            game=GetComponent<TempleGame>();
            var root=new GameObject("Temple | chapter selection",typeof(RectTransform),typeof(Canvas)){layer=5};
            root.transform.SetParent(transform,false);
            canvas=root.GetComponent<Canvas>();
            canvas.renderMode=RenderMode.ScreenSpaceCamera;
            canvas.worldCamera=game.view.GetComponent<Camera>();
            canvas.planeDistance=.152f;
            canvas.sortingOrder=1000;
            canvas.pixelPerfect=true;
            BrushTitle=TempleGame.Flag("--temple-brush");
            wash=new Texture2D(256,1,TextureFormat.RGBA32,false){wrapMode=TextureWrapMode.Clamp};
            for(int x=0;x<256;x++)wash.SetPixel(x,0,new Color(1,1,1,Mathf.SmoothStep(0,1,x/255f)));
            wash.Apply(false,true);
            seal=Insignia(0);porch=Insignia(1);tree=Insignia(2);keyhole=Insignia(3);
        }

        void OnDestroy()
        {
            Destroy(wash);Destroy(seal);Destroy(porch);Destroy(tree);Destroy(keyhole);
        }

        // Engraved motifs, painted to coverage masks once rather than rendered line by line every frame.
        static Texture2D Insignia(int mode)
        {
            const int n=288;
            var mask=new Color32[n*n];
            void Stroke(float x,float y,float a,float b,float w=1.15f,float alpha=1)
            {
                int x0=Mathf.Max(0,Mathf.FloorToInt(3*(Mathf.Min(x,a)-w-1)));
                int x1=Mathf.Min(n,Mathf.CeilToInt(3*(Mathf.Max(x,a)+w+1)));
                int y0=Mathf.Max(0,Mathf.FloorToInt(3*(Mathf.Min(y,b)-w-1)));
                int y1=Mathf.Min(n,Mathf.CeilToInt(3*(Mathf.Max(y,b)+w+1)));
                var start=new Vector2(x,y);
                var delta=new Vector2(a,b)-start;
                float lensq=Mathf.Max(.0001f,delta.sqrMagnitude);
                for(int j=y0;j<y1;j++)for(int i=x0;i<x1;i++){
                    var q=new Vector2((i+.5f)/3,(j+.5f)/3)-start;
                    float d=(q-delta*Mathf.Clamp01(Vector2.Dot(q,delta)/lensq)).magnitude;
                    byte t=(byte)(255*alpha*Mathf.Clamp01((w*.5f-d)*3+.5f));
                    int index=j*n+i;
                    if(mask[index].a<t)mask[index]=new Color32(255,255,255,t);
                }
            }
            void Arc(float x,float y,float r,float from,float to,float w=1,float alpha=1)
            {
                int count=Mathf.Max(5,Mathf.CeilToInt(r*(to-from)/142f));
                Vector2 p=new(x+r*Mathf.Cos(from*Mathf.Deg2Rad),y+r*Mathf.Sin(from*Mathf.Deg2Rad));
                for(int i=1;i<=count;i++){
                    float angle=Mathf.Lerp(from,to,i/(float)count)*Mathf.Deg2Rad;
                    Vector2 q=new(x+r*Mathf.Cos(angle),y+r*Mathf.Sin(angle));
                    Stroke(p.x,p.y,q.x,q.y,w,alpha);p=q;
                }
            }
            void Gem(float x,float y,float s){
                for(int i=0;i<4;i++){
                    float angle=i*Mathf.PI*.5f;
                    Stroke(x+s*Mathf.Cos(angle),y+s*Mathf.Sin(angle),x,y,s*.18f+.69f);
                }
                Stroke(x,y,x,y,s*.73f);
            }
            if(mode!=3){
                Arc(48,48,40,0,360,.97f,.8f);
                Arc(48,48,43,38,142,.8f,.67f);
                Arc(48,48,43,218,322,.8f,.67f);
                for(int i=0;i<4;i++){
                    float angle=i*Mathf.PI*.5f;
                    Gem(48+40*Mathf.Cos(angle),48+40*Mathf.Sin(angle),5);
                }
            }
            if(mode==0){
                Stroke(48,10,48,86,.78f,.65f);Stroke(16,48,80,48,.78f,.65f);
                Arc(48,48,28,58,263,2);
                for(int i=0;i<9;i++){
                    float angle=(60+i*24)*Mathf.Deg2Rad;
                    Stroke(48+27*Mathf.Cos(angle),48+27*Mathf.Sin(angle),
                        48+23*Mathf.Cos(angle),48+23*Mathf.Sin(angle),1.5f);
                }
                Stroke(37,64,59,64,2.2f);Stroke(37,32,59,32,2.2f);
                for(int a=-1;a<=1;a+=2){
                    Stroke(48+a*9,62,48,48,1.6f);Stroke(48+a*9,34,48,48,1.6f);
                }
                Gem(48,48,7);Gem(71,58,4);
            }else if(mode==1){
                for(int i=0;i<3;i++){
                    float r=21-i*4;
                    Arc(48,51,r,0,180,i==0?2.4f:1.25f);
                    for(int sign=-1;sign<=1;sign+=2){
                        Stroke(48+r*sign,51,48+r*sign,30,i==0?2.15f:1.34f);
                        Stroke(48+r*sign-2,52,48+r*sign+2,52,2);
                    }
                }
                Gem(48,48,7);Gem(48,71,3);
                for(int i=0;i<4;i++)Stroke(25+i*3,30-i*3,71-i*3,30-i*3,1.25f,1-i*.16f);
            }else if(mode==2){
                Gem(48,73,4);
                for(int sign=-1;sign<=1;sign+=2){
                    for(int i=0;i<3;i++){
                        float y=60-9*i,dx=sign*(14+5*i);
                        Stroke(48,y+6,48+dx,y-7,1.95f);
                        Stroke(48+dx,y-7,48+dx*.35f,y-5,1.09f);
                        Stroke(48+dx*.67f,y-5,48+dx*.76f,y-1,1.46f);
                    }
                    Stroke(48+sign,41,48+sign*3,29,1.9f);
                    Stroke(48+3*sign,29,48+13*sign,25,1.54f);
                    Gem(48+21*sign,64,2);
                }
                Stroke(48,65,48,23,1.22f);
            }else{
                Arc(48,58,16,0,180,6);Stroke(32,58,32,49,6);Stroke(64,58,64,49,6);
                Stroke(25,49,71,49,5);Stroke(25,18,71,18,5);
                Stroke(25,49,25,18,5);Stroke(71,49,71,18,5);Stroke(48,38,48,29,6);
            }
            var tex=new Texture2D(n,n,TextureFormat.RGBA32,true){filterMode=FilterMode.Trilinear};
            tex.SetPixels32(mask);tex.Apply(true,true);return tex;
        }

        void Fit()
        {
            scale=Mathf.Min(Screen.width/1600f,Screen.height/900f);
            left=(Screen.width-scale*1600)*.5f;
            top=(Screen.height-scale*900)*.5f;
        }

        public int Hit(Vector2 point)
        {
            Fit();
            point=new((point.x-left)/scale,(Screen.height-point.y-top)/scale);
            if(game.InMenu){
                if(Back.Contains(point))return 2;
                for(int i=0;i<2;i++)if(Chapters[i].Contains(point))return i;
            }else if(!game.HideHints&&!game.HelpVisible&&game.InRange&&Open.Contains(point))return 3;
            return -1;
        }

        Rect ToPixels(Rect rect)=>new(left+rect.x*scale,top+rect.y*scale,rect.width*scale,rect.height*scale);
        T Element<T>(List<T> pool,int number,Rect rect) where T:Graphic
        {
            if(number>=pool.Count){
                var item=new GameObject(typeof(T).Name,typeof(RectTransform),typeof(CanvasRenderer),typeof(T)){layer=5};
                item.transform.SetParent(canvas.transform,false);
                var ui=item.GetComponent<T>();
                ui.raycastTarget=false;
                ui.rectTransform.anchorMin=ui.rectTransform.anchorMax=ui.rectTransform.pivot=Vector2.up;
                pool.Add(ui);
            }
            var element=pool[number];
            if(!element.gameObject.activeSelf)element.gameObject.SetActive(true);
            var t=element.rectTransform;
            if(t.GetSiblingIndex()!=order)t.SetSiblingIndex(order);
            order++;
            var p=ToPixels(rect);
            if(element is Label){
                p.x=Mathf.Round(p.x);p.y=Mathf.Round(p.y);
                p.width=Mathf.Round(p.width);p.height=Mathf.Round(p.height*.5f)*2;
            }
            var offset=new Vector2(p.x,-p.y);
            if(t.anchoredPosition!=offset)t.anchoredPosition=offset;
            if(t.sizeDelta!=p.size)t.sizeDelta=p.size;
            return element;
        }

        void Paint(Rect rect,Color color,float alpha=1,Texture2D image=null)
        {
            color.a*=alpha*opacity;
            var slot=Element(tiles,sprites++,rect);
            slot.texture=image?image:Texture2D.whiteTexture;
            slot.color=color;
        }

        void Text(Rect area,string message,float size,Color color,bool calligraphy=false,TextAnchor anchor=TextAnchor.MiddleLeft)
        {
            var slot=Element(labels,lines++,area);
            color.a*=opacity;
            slot.font=calligraphy&&BrushTitle?brush:engraved;
            if(calligraphy&&BrushTitle)size*=1.05f;
            if(!slot.TryGetComponent<TempleLettering>(out var lettering))
                lettering=slot.gameObject.AddComponent<TempleLettering>();
            lettering.Configure(calligraphy,size*scale);
            slot.fontSize=Mathf.Max(11,Mathf.RoundToInt(size*scale));
            slot.alignment=anchor;
            slot.alignByGeometry=true;
            slot.horizontalOverflow=HorizontalWrapMode.Overflow;
            slot.verticalOverflow=VerticalWrapMode.Overflow;
            slot.color=color;
            slot.text=message;
        }

        void LateUpdate()
        {
            if(!game||!canvas)return;
            Fit();
            sprites=lines=order=0;
            opacity=1;
            int hover=Mouse.current!=null?Hit(Mouse.current.position.ReadValue()):-1;
            if(game.InMenu)ChaptersUI(hover);
            else if(game.HelpVisible)Help();
            else if(game.HideHints){ }
            else if(game.InRange){
                Paint(Open,ink,hover==3?.98f:.84f);
                Paint(new(Open.x,Open.y,Open.width,1.3f),gold,.84f);
                Paint(new(Open.x,Open.yMax,Open.width,1.3f),gold,.84f);
                Paint(new(686,779,49,49),gold,1,seal);
                Text(new(750,770,40,69),"E",26,gold);
                Text(new(786,770,142,69),"选择关卡",27,paper,true);
            }
            else{
                opacity=1-Mathf.SmoothStep(0,1,Mathf.Clamp01((game.Seconds-6)/1.45f));
                if(opacity>.002f){
                    Paint(new(991,796,572,64),ink,.75f,wash);
                    Text(new(1075,795,464,62),"绕过水池，前往左侧亮起的拱门     F1  操作",21,paper,false,TextAnchor.MiddleRight);
                }
            }
            for(int i=sprites;i<tiles.Count;i++)if(tiles[i].gameObject.activeSelf)tiles[i].gameObject.SetActive(false);
            for(int i=lines;i<labels.Count;i++)if(labels[i].gameObject.activeSelf)labels[i].gameObject.SetActive(false);
        }

        void Help()
        {
            Paint(new(1028,146,498,603),ink,.936f);
            Paint(new(1060,296,434,1.3f),gold,.51f);
            Paint(new(1063,221,55,55),gold,1,seal);
            Text(new(1134,211,300,70),"庭 院 漫 游",34,paper,true);
            void HelpRow(int i,string key,string action){
                Text(new(1077,314+54*i,194,50),key,21,gold);
                Text(new(1288,314+54*i,215,50),action,21,paper);
            }
            HelpRow(0,"W A S D","移动");
            HelpRow(1,"方向键","前后走、转身");
            HelpRow(2,"右键拖动  /  Q R","环视");
            HelpRow(3,"滚轮  /  C","远近、复位");
            HelpRow(4,"E  /  Enter","选关、查看");
            HelpRow(5,"F2","隐藏或显示提示");
            HelpRow(6,"Esc  /  F1","收起帮助");
        }

        void ChaptersUI(int hover)
        {
            opacity=Mathf.SmoothStep(0,1,Mathf.Clamp01(game.TimeInMenu*6));
            float edgeY=top/scale, edgeX=left/scale;
            Paint(new(-edgeX,-edgeY,1600+2*edgeX,900+2*edgeY),ink,.092f);
            Paint(new(553,-edgeY,462,900+2*edgeY),ink,1f,wash);
            Paint(new(1015,-edgeY,586+edgeX,900+2*edgeY),ink,1f);
            Paint(new(1009,107,96,96),gold,1,seal);
            Text(new(1125,108,330,94),"选择关卡",54,paper,true);
            Paint(new(1423,154,74,1.2f),gold,.73f);
            Paint(new(1020,224,477,1.15f),gold,.4f);
            for(int i=0;i<2;i++){
                var rect=Chapters[i];
                bool focus=i==game.Selected;
                bool closed=i==1&&!game.SecondUnlocked;
                var tint=focus?gold:dim;
                Paint(rect,focus?gold:paper,focus?.078f:hover==i?.063f:.019f);
                Paint(new(rect.x,rect.y,rect.width,1.43f),tint,focus?.91f:.24f);
                Paint(new(rect.x,rect.yMax,rect.width,1.43f),tint,focus?.91f:.24f);
                if(focus)Paint(new(rect.x,rect.y,3.57f,rect.height),gold);
                Paint(new(rect.x+17,rect.y+24,91,91),tint,focus?1:.83f,i==0?porch:tree);
                float x=rect.x+127,y=rect.y;
                Text(new(x,y+20,315,37),i==0?"序章   ·   时烬之庭":"第一章   ·   永恒之森",22,tint);
                Text(new(x-2,y+56,238,60),i==0?"镜影门廊":"永恒树阶",40,focus?paper:dim,true);
                if(closed)Paint(new(x+227,y+68,35,35),dim,1,keyhole);
                Text(new(x+264,y+63,88,44),closed?"锁定":"已解锁",23,closed?dim:celadon);
            }
            bool locked=game.Locked;
            Text(new(1020,598,490,55),locked?"需先完成序章「镜影门廊」":
                game.ShowingNotice?"已解锁，暂未开放出发。":
                game.Selected==0?"第一道门，通向钟声响起的长廊。":"循着树影，踏上通往森林的石阶。",24,locked?gold:paper);
            if(locked&&game.ShowingNotice)
                Text(new(1020,651,475,40),"完成序章后，永恒树阶将为你开启。",20,dim);
            Paint(new(1020,706,477,1.15f),gold,.4f);
            Text(new(1020,728,300,70),"↑  ↓    切换         E    查看",22,dim);
            if(hover==2)Paint(Back,gold,.115f);
            Text(Back,"Esc    取消",24,gold,false,TextAnchor.MiddleCenter);
        }
    }
}
