using UnityEngine;
using Biobreach.Player;

namespace Biobreach.LV1
{
    // Навыки действуют только в текущем забеге. Баланс откатывается к началу волны.
    public sealed class Augments
    {
        public const int Price=6;
        public bool Dash => move.DashEnabled;
        public bool Jump => move.AirJumpEnabled;
        public int Organs {get;private set;}
        public int Nearby {get;private set;}=-1;
        public float NoticeEnd {get;private set;}
        public string Notice {get;private set;}
        readonly LevelInstaller map;
        public LevelInstaller Map=>map;
        readonly PlayerMovement move;
        readonly Vector3[] stations={new Vector3(-1.45f,0,33),new Vector3(1.45f,0,102)};
        readonly Renderer[] screens=new Renderer[2];
        readonly Transform[] samples=new Transform[48];
        Material red;
        int saved,count,sequence;
        public Augments(LevelInstaller map,PlayerMovement move){this.map=map;this.move=move;}
        public Vector3 Station(int i)=>stations[i]+Vector3.up*2.35f;
        public void Setup()
        {
            move.DashEnabled=move.AirJumpEnabled=false;
            move.GetComponent<PlayerLook>().GestureMode=true;
            var m=map.paint;
            red=new Material(m[1]){color=new Color(1,.17f,.36f)};
            for(int i=0;i<2;i++)
            {
                var t=new GameObject(i==0?"Augment - dash":"Augment - air jump").transform;
                t.SetParent(map.terrain,false);t.position=stations[i];
                var box=t.gameObject.AddComponent<BoxCollider>();box.center=Vector3.up;box.size=new Vector3(1.24f,2,.82f);
                Visuals.Part(t,m[3],new Vector3(0,.92f,0),new Vector3(1.1f,1.84f,.72f));
                Visuals.Part(t,m[0],new Vector3(0,.13f,0),new Vector3(1.24f,.26f,.82f));
                Visuals.Part(t,m[0],new Vector3(0,1.51f,0),new Vector3(1.23f,.98f,.79f));
                screens[i]=Visuals.Part(t,m[1],new Vector3(0,1.52f,-.41f),new Vector3(1.06f,.72f,.04f)).GetComponent<Renderer>();
                for(int s=-1;s<=1;s+=2)
                {
                    Visuals.Part(t,m[1],new Vector3(s*.47f,.67f,-.38f),new Vector3(.045f,.65f,.03f));
                    for(int j=0;j<2;j++)
                    {
                        var bar=Visuals.Part(t,m[3],new Vector3(i==0?j*.35f-.18f:s*.095f,1.52f+(i==0?s*.105f:j*.27f-.135f),-.45f),new Vector3(.3f,.065f,.02f));
                        bar.transform.localRotation=Quaternion.Euler(0,0,-s*44);
                    }
                }
            }
            for(int i=0;i<samples.Length;i++)
            {
                var t=samples[i]=new GameObject("Bio sample").transform;t.SetParent(map.transform,false);
                for(int j=-1;j<=1;j++)
                {
                    var o=GameObject.CreatePrimitive(PrimitiveType.Sphere);o.transform.SetParent(t,false);
                    o.layer=2;o.GetComponent<Collider>().enabled=false;
                    o.GetComponent<Renderer>().sharedMaterial=red;
                    o.transform.localPosition=new Vector3(j*.095f,j==0?-.08f:.055f,0);
                    o.transform.localScale=new Vector3(.21f,.27f,.22f);
                }
                Visuals.Part(t,m[0],Vector3.down*.27f,new Vector3(.44f,.055f,.32f));
                t.gameObject.SetActive(false);
            }
        }
        public void Save(){saved=Organs;sequence=0;}
        public void Restore()
        {
            Organs=saved;NoticeEnd=0;
            foreach(var t in samples)t.gameObject.SetActive(false);
        }
        public void Drop(Vector3 p)
        {
            if(++sequence%2!=0)return;
            var t=samples[count++%samples.Length];
            if(Physics.Raycast(p+Vector3.up*.25f,Vector3.down,out var hit,12,1,QueryTriggerInteraction.Ignore))p=hit.point;
            t.position=p+Vector3.up*.53f;t.gameObject.SetActive(true);
        }
        void Show(string msg){Notice=msg;NoticeEnd=Time.time+1.4f;}
        public void Step()
        {
            var player=move.transform.position;
#if UNITY_EDITOR
            if(Input.GetKeyDown(KeyCode.F7)){Organs+=Price;Show("ТЕСТ   +6 ОРГАНОВ");}
#endif
            Nearby=-1;
            foreach(var t in samples)
            {
                if(!t.gameObject.activeSelf)continue;
                t.Rotate(Vector3.up,80*Time.deltaTime);
                t.localScale=Vector3.one*(1+.07f*Mathf.Sin(6*Time.time));
                if((t.position-player).sqrMagnitude>5.3f)continue;
                t.gameObject.SetActive(false);Organs++;Show("+1   БИОМАТЕРИАЛ");
            }
            for(int i=0;i<2;i++)
            {
                if((stations[i]-player).sqrMagnitude>8.4f)continue;
                Nearby=i;
                if(!Input.GetKeyDown(KeyCode.E) || (i==0?Dash:Jump))continue;
                if(i==0)move.DashEnabled=true;
                else
                {
                    if(Organs<Price){Show("НЕ ХВАТАЕТ ОРГАНОВ");return;}
                    Organs-=Price; move.AirJumpEnabled=true;
                }
                screens[i].sharedMaterial=map.paint[4];
                Show(i==0?"МОДУЛЬ РЫВКА УСТАНОВЛЕН":"ДВОЙНОЙ ПРЫЖОК   /   ПРОБЕЛ");
            }
        }
        public void Dispose(){Object.Destroy(red);}
    }
}
