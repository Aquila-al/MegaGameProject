using UnityEngine;
namespace Biobreach.LV1
{
    // Размеры в локальных координатах исходных шлюзов LV1. Повторный запуск безопасен.
    public static class GateFit
    {
        public static void Apply(LevelInstaller level)
        {
            if(level.terrain.name=="EREBUS   /   LV1")level.terrain.name="CALISTO   /   LV1";
            foreach(Transform t in level.terrain.GetComponentsInChildren<Transform>(true))
            {
                if(t.name=="Frame")
                {
                    t.localPosition=new Vector3(Mathf.Sign(t.localPosition.x)*3.32f,2.415f,t.localPosition.z);
                    t.localScale=new Vector3(.75f,4.74f,1.30f);
                    if(!t.GetComponent<BoxCollider>())t.gameObject.AddComponent<BoxCollider>();
                }
                else if(t.name=="Lock guide")
                {
                    t.localPosition=new Vector3(t.localPosition.x,2.27f,t.localPosition.z);
                    t.localScale=new Vector3(.13f,4.30f,1.45f);
                }
                else if(t.name=="Joint" || t.name=="Truss")
                {
                    var deck=t.parent.Find("Deck");
                    if(!deck)continue;
                    var size=t.localScale;
                    size.x=Mathf.Max(.1f,deck.localScale.x-1.6f);
                    t.localScale=size;
                }
            }
            foreach(var door in level.doors)
            foreach(Transform t in door.GetComponentsInChildren<Transform>(true))
            {
                if(t.name=="Stop")t.localScale=new Vector3(2.42f,.18f,.64f);
                if(t.name=="Shutter")
                {
                    var col=t.GetComponent<BoxCollider>();
                    if(col)col.size=new Vector3(1,1,1.46f);
                }
            }
        }
    }
}
