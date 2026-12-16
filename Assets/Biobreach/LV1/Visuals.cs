using UnityEngine;

namespace Biobreach.LV1
{
    internal static class Visuals
    {
        public static GameObject Part(Transform root,Material mat,Vector3 position,Vector3 size)
        {
            var o=GameObject.CreatePrimitive(PrimitiveType.Cube);
            o.layer=2;
            var col=o.GetComponent<Collider>();col.enabled=false;Object.Destroy(col);
            o.transform.SetParent(root,false);
            o.transform.localPosition=position;o.transform.localScale=size;
            o.GetComponent<Renderer>().sharedMaterial=mat;
            return o;
        }
        // Три силуэта импульсного оружия. Начало координат — рукоять.
        public static GameObject Model(Transform parent,int kind,Material[] m)
        {
            var root=new GameObject("Emitter "+kind);
            var t=root.transform;t.SetParent(parent,false);
            var glow=m[kind==1?1:2];
            Part(t,m[0],new Vector3(0,0,.07f),new Vector3(.105f,.115f,.31f));
            Part(t,m[3],new Vector3(0,-.09f,.01f),new Vector3(.08f,.18f,.095f));
            Part(t,m[3],new Vector3(0,.067f,.05f),new Vector3(.08f,.025f,.24f));
            for(int i=-1;i<=1;i+=2)
            {
                Part(t,glow,new Vector3(.054f*i,.014f,.04f),new Vector3(.008f,.018f,.19f));
                Part(t,m[3],new Vector3(.032f*i,.086f,-.04f),new Vector3(.02f,.03f,.025f));
            }
            if(kind==1)
            {
                Part(t,m[3],new Vector3(0,0,.32f),new Vector3(.073f,.09f,.33f));
                Part(t,m[0],new Vector3(0,-.11f,.165f),new Vector3(.07f,.18f,.08f));
                for(int i=0;i<5;i++)Part(t,glow,new Vector3(0,.02f,.25f+i*.042f),new Vector3(.08f,.07f,.012f));
            }
            else for(int i=-1;i<=1;i+=2)
            {
                Part(t,m[3],new Vector3(.046f*i,0,.245f),new Vector3(.081f,.09f,.33f));
                Part(t,glow,new Vector3(.046f*i,0,.38f),new Vector3(.087f,.097f,.026f));
            }
            return root;
        }
    }
}
