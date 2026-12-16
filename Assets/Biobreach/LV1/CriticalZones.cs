using System.Collections.Generic;
using UnityEngine;
using Biobreach.CreatureLab;

namespace Biobreach.LV1
{
    internal sealed class CriticalZones
    {
        readonly Dictionary<LabSpecimen,Transform> bones=new Dictionary<LabSpecimen,Transform>();
        public bool Test(LabSpecimen actor, Vector3 start,Vector3 dir,out float distance)
        {
            bool small=actor.profile.style==Style.Leap;
            if(!bones.TryGetValue(actor,out var bone))
            {
                foreach(var t in actor.view.rig.GetComponentsInChildren<Transform>(true))
                    if(t.name==(small?"Mouth":"head.x")){bone=t;break;}
                bones[actor]=bone;
            }
            var b=actor.body.bounds;
            float radius=small ? .18f : Mathf.Clamp(actor.body.height*.122f,.19f,.32f);
            Vector3 center=bone ? bone.position+Vector3.up*(radius*.32f) : b.center+Vector3.up*(b.extents.y*.72f);
            Vector3 offset=center-start;
            float along=Vector3.Dot(offset,dir);
            float inside=radius*radius-(offset-dir*along).sqrMagnitude;
            distance=along-Mathf.Sqrt(Mathf.Max(0,inside));
            return inside>=0 && distance>0;
        }
    }
}
