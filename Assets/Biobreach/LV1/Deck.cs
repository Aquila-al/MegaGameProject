using UnityEngine;
namespace Biobreach.LV1
{
    public static class Deck
    {
        static Material surface,metal;
        static GameObject Fit(GameObject source,Transform parent,Material mat,float length,bool gun)
        {
            var root=new GameObject(source.name);
            
            var obj=Object.Instantiate(source,root.transform,false);
            obj.transform.localPosition=Vector3.zero;
            if(gun)obj.transform.localRotation=Quaternion.Euler(0,180,0);
            foreach(var c in obj.GetComponentsInChildren<Collider>())c.enabled=false;
            var parts=obj.GetComponentsInChildren<Renderer>();
            var b=parts[0].bounds;
            foreach(var r in parts){r.sharedMaterial=mat;b.Encapsulate(r.bounds);}
            var offset=root.transform.InverseTransformPoint(b.center);
            float scale=length/Mathf.Max(.001f,b.size.x,b.size.y,b.size.z);
            obj.transform.localScale*=scale;
            obj.transform.localPosition=-offset*scale;
            root.transform.SetParent(parent,false);return root;
        }
        public static GameObject Gun(LevelInstaller map,Transform parent,int slot)
        {
            if(map.blaster==null || map.blaster.Length!=3 || !map.blaster[slot])
                return Visuals.Model(parent,slot,map.paint);
            var grip=new GameObject("Slot "+slot);
            grip.transform.SetParent(parent,false);
            var model=Fit(map.blaster[slot],grip.transform,surface,new[]{.28f,.46f,.49f}[slot],true);
            model.transform.localPosition=Vector3.forward*(slot==0 ? .04f:.12f);
            return grip;
        }
        public static void Build(LevelInstaller map)
        {
            surface=new Material(map.paint[0]){mainTexture=map.atlas,color=Color.white};
            metal=new Material(map.paint[0]){mainTexture=map.crateAtlas,color=Color.white};
            if(!map.crate)return;
            var t=new GameObject("Service bays").transform;t.SetParent(map.terrain,false);
            foreach(int s in new[]{-1,1})
            {
                foreach(var bay in new[]{new Vector2(8,-11),new Vector2(8,11),new Vector2(17,58),new Vector2(17,68),new Vector2(26,130),new Vector2(26,156)})
                {
                    var p=new Vector3(s*bay.x,0,bay.y);
                    var block=new GameObject("Cargo");
                    block.transform.SetParent(t,false);block.transform.position=p;
                    var col=block.AddComponent<BoxCollider>();col.size=new Vector3(2,2,2);col.center=Vector3.up;
                    Fit(map.crate,block.transform,metal,2,false).transform.localPosition=Vector3.up;
                    Visuals.Part(block.transform,map.paint[1],Vector3.up*2.03f,new Vector3(1.7f,.06f,.15f));
                }
                foreach(int z in new[]{30,36,90,104,108,178,184,190,196})
                {
                    StageGeometry.Solid(Visuals.Part(t,map.paint[3],new Vector3(s*3.1f,2.4f,z),new Vector3(.35f,4.8f,.86f)));
                    for(int i=0;i<4;i++)Visuals.Part(t,map.paint[z>174?4:1],new Vector3(s*2.9f,1.3f+i*.32f,z),new Vector3(.1f,.12f,.62f));
                }
                foreach(int z in new[]{63,143})
                for(int i=0;i<3;i++)
                    Visuals.Part(t,map.paint[i==1?2:3],new Vector3(s*(z==63?17:26),6+i*.48f,z),new Vector3(.43f,.43f,z==63?44:60));
            }
        }
        public static void Clear(){Object.Destroy(surface);Object.Destroy(metal);}
    }
}
