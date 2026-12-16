using UnityEngine;
using Biobreach.CreatureLab;
namespace Biobreach.LV1
{
    internal static class StageGeometry
    {
        public static void Solid(GameObject obj)
        {
            obj.layer=0;
            obj.AddComponent<BoxCollider>();
        }
        public static void Prepare(LevelInstaller level)
        {
            var cam=level.world.effects.viewer;
            cam.nearClipPlane=.1f; cam.farClipPlane=235;
            foreach(Transform t in level.terrain.GetComponentsInChildren<Transform>())
            {
                switch(t.name)
                {
                    case "Column":case "Buttress":case "Trunk":case "Suspended bridge":
                    case "Truss":case "Core":
                        if(!t.GetComponent<Collider>())Solid(t.gameObject);
                        break;
                    case "Deck joint":case "Joint":case "Runway":case "Floor edge":
                    case "Arrow":case "Drop zone":case "Breach pad":case "Breach slit":
                        // Разметка должна иметь разную глубину и не пересекать пол.
                        float y=t.name=="Deck joint" ? .012f:t.name=="Joint" ? .021f:
                            t.name=="Arrow" ? .048f:t.name=="Breach slit" ? .064f:
                            t.name=="Breach pad" ? .052f:t.name=="Drop zone" ? .055f:.034f;
                        var pos=t.localPosition;
                        if(Mathf.Abs(pos.y)<.1f)
                        {
                            pos.y=y;t.localPosition=pos;
                            var scale=t.localScale;scale.y=.004f;t.localScale=scale;
                        }
                        break;
                    case "Reactor":
                        var box=t.GetComponent<BoxCollider>();
                        if(box)box.size=new Vector3(1.04f,1,1.04f);
                        break;
                }
            }
            foreach(var door in level.doors)
                foreach(var c in door.GetComponentsInChildren<BoxCollider>(true))
                    if(c.name=="Shutter")c.size=new Vector3(1,1,1.35f);
            Physics.SyncTransforms();
        }
        public static bool Free(LabSession session, Vector3 pos)
        {
            if((pos-session.playerBody.transform.position).sqrMagnitude<5)return false;
            return !Physics.CheckCapsule(pos+Vector3.up*.71f,pos+Vector3.up*1.94f,.65f,
                Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore);
        }
    }
}
