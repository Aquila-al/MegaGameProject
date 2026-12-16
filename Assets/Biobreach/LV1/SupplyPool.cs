using UnityEngine;
using Biobreach.CreatureLab;

namespace Biobreach.LV1
{
    public enum Supply { Med,Ammo,Rifle,Shotgun }
    public sealed class SupplyPool
    {
        class Drop
        {
            public GameObject go;
            public Supply kind;
            public Vector3 origin;
            public float birth;
        }
        readonly LevelInstaller map;
        readonly Inventory bag;
        readonly LabHealth hp;
        readonly Drop[] pool=new Drop[66];
        public string Message {get;private set;}
        public float Until {get;private set;}
        public SupplyPool(LevelInstaller map, Inventory bag, LabHealth hp)
        {this.map=map;this.bag=bag;this.hp=hp;}
        public void Setup()
        {
            var m=map.paint;
            for(int i=0;i<pool.Length;i++)
            {
                Supply k=i<24?Supply.Med:i<64?Supply.Ammo:i==64?Supply.Rifle:Supply.Shotgun;
                var go=new GameObject(k.ToString()); go.transform.SetParent(map.transform,false);
                var t=go.transform;
                if(i>=64)
                {
                    var model=Visuals.Model(t,i-63,m);
                    model.transform.localScale=Vector3.one*2.7f;
                    model.transform.localRotation=Quaternion.Euler(0,90,0);
                    Visuals.Part(t,m[i==64?1:2],new Vector3(0,-.56f,0),new Vector3(1.7f,.06f,1.7f));
                }
                else
                {
                    Visuals.Part(t,m[0],Vector3.zero,new Vector3(.72f,.55f,.34f));
                    if(k==Supply.Med)
                    {
                        Visuals.Part(t,m[4],Vector3.zero,new Vector3(.48f,.12f,.37f));
                        Visuals.Part(t,m[4],Vector3.zero,new Vector3(.12f,.45f,.37f));
                    }
                    else for(int j=-1;j<=1;j++)
                        Visuals.Part(t,m[1],Vector3.right*j*.18f,new Vector3(.1f,.36f,.37f));
                }
                go.SetActive(false);pool[i]=new Drop{go=go,kind=k};
            }
        }
        public void Clear(){foreach(var d in pool)d.go.SetActive(false);Until=0;}
        public void Roll(Vector3 pos)
        {
            float chance=Random.value;
            if(chance>=.52f)return;
            if(Physics.Raycast(pos+Vector3.up*.25f,Vector3.down,out var h,16,1<<0))pos=h.point;
            Place(chance<.12f ? Supply.Med : Supply.Ammo,pos);
        }
        public void Place(Supply k,Vector3 pos)
        {
            Drop slot=null;
            foreach(var d in pool)if(d.kind==k)
            {
                if(!d.go.activeSelf){slot=d;break;}
                if(slot==null || d.birth<slot.birth)slot=d;
            }
            if(slot==null)return;
            slot.birth=Time.time;slot.origin=pos+Vector3.up*.82f;
            slot.go.transform.position=slot.origin;slot.go.SetActive(true);
        }
        public void Step()
        {
            foreach(var d in pool)
            {
                if(!d.go.activeSelf)continue;
                bool weapon=d.kind==Supply.Rifle || d.kind==Supply.Shotgun;
                if(!weapon && Time.time-d.birth>65){d.go.SetActive(false);continue;}
                d.go.transform.SetPositionAndRotation(d.origin+Vector3.up*(Mathf.Sin(Time.time*3)*.1f),Quaternion.Euler(0,Time.time*68,0));
                var dist=(map.world.playerBody.bounds.center-d.origin).sqrMagnitude;
                if(dist>(weapon?5.76f:2.56f))continue;
                if(d.kind==Supply.Med){if(!hp.Heal(25))continue;Message="АПТЕЧКА";}
                else if(d.kind==Supply.Ammo){if(!bag.Supply())continue;Message="БОЕЗАПАС ПОПОЛНЕН";}
                else {bag.Unlock(d.kind==Supply.Rifle?1:2);Message=bag.Current.Name;}
                d.go.SetActive(false);Until=Time.time+1.6f;
            }
        }
    }
}
