using UnityEngine;
namespace Biobreach.LV1
{
    // Мир и предмет в руках используют разные буферы глубины.
    internal sealed class ShotFeedback
    {
        const int Layer=30;
        readonly Camera world;
        readonly Transform grip;
        readonly LineRenderer[] streaks=new LineRenderer[9];
        readonly Vector3[] from=new Vector3[9],to=new Vector3[9];
        readonly float[] born=new float[9];
        readonly SpriteRenderer[] sparks=new SpriteRenderer[20];
        readonly float[] impactTime=new float[20];
        readonly bool[] crit=new bool[20];
        readonly SpriteRenderer flash;
        readonly Sprite star;
        readonly Texture2D pixels,edge;
        readonly Material streakMat;
        readonly Camera view;
        int next;
        float flashAt=-1;

        static SpriteRenderer Billboard(Transform parent,Material mat,Sprite star)
        {
            var obj=new GameObject("Burst");
            obj.transform.SetParent(parent,false);
            var sr=obj.AddComponent<SpriteRenderer>();
            sr.sharedMaterial=mat;sr.sprite=star;sr.enabled=false;return sr;
        }
        public ShotFeedback(LevelInstaller map,Transform grip)
        {
            this.grip=grip; world=map.world.effects.viewer;
            var t=new GameObject("LV1 View").transform;t.SetParent(world.transform,false);
            view=t.gameObject.AddComponent<Camera>();view.CopyFrom(world);
            view.clearFlags=CameraClearFlags.Depth;view.depth=world.depth+1;
            view.cullingMask=1<<Layer;world.cullingMask&=~(1<<Layer);
            view.nearClipPlane=.012f;view.farClipPlane=2.2f;
            view.useOcclusionCulling=false;
            foreach(var part in grip.GetComponentsInChildren<Transform>(true))
            {
                part.gameObject.layer=Layer;
                var r=part.GetComponent<Renderer>();
                if(r)r.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
            }
            pixels=new Texture2D(64,64,TextureFormat.RGBA32,false);
            for(int i=0;i<64;i++)for(int j=0;j<64;j++)
            {
                float x=(i-31.5f)/32,y=(j-31.5f)/32;
                float r=Mathf.Sqrt(x*x+y*y),a=Mathf.Atan2(y,x);
                float arms=Mathf.Pow(Mathf.Abs(Mathf.Cos(3*a)),14);
                float alpha=Mathf.Clamp01(1-r/(.27f+.73f*arms));
                pixels.SetPixel(i,j,new Color(1,1,1,Mathf.Max(alpha,Mathf.Exp(-r*r*14)*.92f)));
            }
            pixels.Apply();star=Sprite.Create(pixels,new Rect(0,0,64,64),Vector2.one*.5f,64);
            var mat=map.world.effects.material;
            flash=Billboard(grip,mat,star);flash.gameObject.layer=Layer;
            flash.color=new Color(1,.84f,.44f,.98f);
            for(int i=0;i<sparks.Length;i++)sparks[i]=Billboard(map.transform,mat,star);
            edge=new Texture2D(4,16,TextureFormat.RGBA32,false);
            edge.wrapMode=TextureWrapMode.Clamp;
            for(int y=0;y<16;y++)for(int x=0;x<4;x++)
                edge.SetPixel(x,y,new Color(1,1,1,Mathf.Sin(Mathf.PI*y/15)));
            edge.Apply();streakMat=new Material(mat){mainTexture=edge};
            var g=new Gradient();
            var tint=new Color(1,.92f,.63f);
            g.SetKeys(new[]{new GradientColorKey(tint,0),new GradientColorKey(tint,1)},
                new[]{new GradientAlphaKey(0,0),new GradientAlphaKey(.73f,.6f),new GradientAlphaKey(0,1)});
            for(int i=0;i<9;i++)
            {
                var obj=new GameObject("Micro tracer");obj.transform.SetParent(map.transform,false);
                var l=streaks[i]=obj.AddComponent<LineRenderer>();
                l.sharedMaterial=streakMat;l.colorGradient=g;l.positionCount=2;
                l.startWidth=.012f;l.endWidth=.019f;l.numCapVertices=2;l.enabled=false;
            }
        }
        public void Burst(int slot)
        {
            flashAt=Time.time;flash.enabled=true;
            flash.transform.localPosition=new Vector3(0,.026f,slot==0 ? .19f : .37f);
            flash.transform.localScale=Vector3.one*(slot==2 ? .28f : .17f);
            flash.transform.localRotation=Quaternion.Euler(0,0,Random.Range(-45f,45f));
        }
        public void Trace(int i,Vector3 end,bool impact,bool critical)
        {
            var start=flash.transform.position;
            if(impact)
            {
                int k=next++%sparks.Length;
                var sr=sparks[k];sr.enabled=true;crit[k]=critical;impactTime[k]=Time.time;
                sr.transform.position=Vector3.MoveTowards(end,world.transform.position,.075f);
                sr.transform.rotation=world.transform.rotation;
                sr.color=critical ? new Color(1,.38f,.19f) : new Color(1,.91f,.65f);
                sr.transform.localScale=Vector3.one*(critical ? .55f : .32f);
            }
            if(Vector3.Dot(end-start,world.transform.forward)<.12f ||
               Physics.Linecast(world.transform.position,start,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore))return;
            from[i]=start;to[i]=end;born[i]=Time.time;streaks[i].enabled=true;Draw(i,0);
        }
        void Draw(int i,float age)
        {
            float d=Vector3.Distance(from[i],to[i]);
            float u=Mathf.Min(.27f,.95f/d);
            float head=u+age*(1-u);
            streaks[i].SetPosition(0,Vector3.Lerp(from[i],to[i],head-u));
            streaks[i].SetPosition(1,Vector3.Lerp(from[i],to[i],head));
        }
        public void Tick()
        {
            view.fieldOfView=world.fieldOfView;
            if(Time.time-flashAt>.045f)flash.enabled=false;
            for(int i=0;i<9;i++)if(streaks[i].enabled)
            {
                float t=(Time.time-born[i])/.052f;
                if(t>=1)streaks[i].enabled=false;
                else Draw(i,t);
            }
            for(int i=0;i<sparks.Length;i++)if(sparks[i].enabled)
            {
                float t=(Time.time-impactTime[i])/.125f;
                if(t>=1){sparks[i].enabled=false;continue;}
                var sr=sparks[i];var c=sr.color;c.a=1-t;sr.color=c;
                sr.transform.rotation=world.transform.rotation*Quaternion.Euler(0,0,t*65);
                sr.transform.localScale=Vector3.one*((crit[i] ? .55f : .32f)+t*.5f);
            }
        }
        public void Dispose()
        {
            Object.Destroy(star);Object.Destroy(pixels);Object.Destroy(edge);Object.Destroy(streakMat);
        }
    }
}
