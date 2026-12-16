using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using Biobreach.CreatureLab;

namespace Biobreach.LV1
{
    // Навигация строится по коллайдерам уровня и не требует запечённого файла.
    public sealed class LevelRoute
    {
        readonly LevelInstaller map;
        NavMeshDataInstance instance;
        NavMeshData data;
        class PathState
        {
            public float retry;
            public Vector3 point;
            public bool detour;
            public readonly NavMeshPath path=new NavMeshPath();
        }
        readonly Dictionary<LabSpecimen,PathState> cache=new Dictionary<LabSpecimen,PathState>();
        public LevelRoute(LevelInstaller map){this.map=map;}
        public void Build()
        {
            var boxes=new List<NavMeshBuildSource>();
            foreach(var b in map.terrain.GetComponentsInChildren<BoxCollider>())
                if(b.enabled && b.gameObject.layer==0)boxes.Add(new NavMeshBuildSource{
                    shape=NavMeshBuildSourceShape.Box,transform=Matrix4x4.TRS(b.transform.TransformPoint(b.center),b.transform.rotation,Vector3.one),
                    size=Vector3.Scale(b.size,b.transform.lossyScale),area=0});
            var config=NavMesh.GetSettingsByIndex(0);
            config.agentRadius=.7f;config.agentHeight=2.6f;config.agentClimb=.35f;
            data=NavMeshBuilder.BuildNavMeshData(config,boxes,new Bounds(new Vector3(0,3,106),new Vector3(80,24,150)),Vector3.zero,Quaternion.identity);
            if(data)instance=NavMesh.AddNavMeshData(data);
            else Debug.LogError("LV1 navigation unavailable");
        }
        public void Clear(){if(instance.valid)instance.Remove();if(data)Object.Destroy(data);}
        public Vector3 Next(LabSpecimen enemy,Vector3 goal)
        {
            if(!cache.TryGetValue(enemy,out var entry))cache[enemy]=entry=new PathState();
            Vector3 from=enemy.transform.position;
            if(Time.time>=entry.retry || (entry.point-from).sqrMagnitude<.36f)
            {
                entry.retry=Time.time+.22f;
                entry.detour=false;
                if(NavMesh.SamplePosition(from,out var a,3,NavMesh.AllAreas) &&
                   NavMesh.SamplePosition(goal,out var b,9,NavMesh.AllAreas) &&
                   NavMesh.CalculatePath(a.position,b.position,NavMesh.AllAreas,entry.path))
                {
                    var corners=entry.path.corners;
                    for(int i=1;i<corners.Length-1;i++)
                    {
                        if(Vector3.ProjectOnPlane(corners[i]-from,Vector3.up).sqrMagnitude<.18f)continue;
                        entry.point=corners[i]; entry.detour=true; break;
                    }
                }
            }
            return entry.detour ? entry.point : goal;
        }
    }
}
