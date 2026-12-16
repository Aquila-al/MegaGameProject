using UnityEngine;
using Biobreach.CreatureLab;

namespace Biobreach.LV1
{
    public sealed class EnemyPool
    {
        readonly LabSession world;
        readonly LevelRoute route;
        readonly SupplyPool loot;
        readonly Augments aug;
        public int Alive {get; private set;}
        public int Kills {get; private set;}
        const int Capacity=12;
        public void Signal(int type,Vector3 point)
        {
            world.effects.Flash(world.actors[type*Capacity].profile.cast,point+Vector3.up,2.4f);
        }
        public EnemyPool(Augments aug,LabSession world, LevelRoute route, SupplyPool loot)
        {
            this.aug=aug;this.world=world; this.route=route; this.loot=loot;
        }
        public void Setup()
        {
            var templates=world.actors;
            var pool=new LabSpecimen[templates.Length*Capacity];
            for(int i=0;i<pool.Length;i++)
            {
                var a=Object.Instantiate(templates[i/Capacity],world.transform);
                a.Killed+=OnKilled; a.Navigate=route.Next;
                pool[i]=a;
            }
            world.actors=pool;
        }
        void OnKilled(LabSpecimen enemy)
        {
            Alive--; Kills++;
            aug.Drop(enemy.transform.position);
            loot.Roll(enemy.transform.position);
        }
        public void Reset(int kills)
        {
            foreach(var a in world.actors)a.gameObject.SetActive(false);
            world.effects.Clear(); Alive=0; Kills=kills;
        }
        public bool Spawn(int type,Vector3 where)
        {
            if(!StageGeometry.Free(world,where))
            {
                bool found=false;
                for(int j=0;j<8;j++)
                {
                    var p=where+Quaternion.Euler(0,45*j,0)*Vector3.forward*2.15f;
                    if(!StageGeometry.Free(world,p))continue;
                    where=p; found=true; break;
                }
                if(!found)return false;
            }
            for(int i=type*Capacity;i<(type+1)*Capacity;i++)
            {
                var a=world.actors[i];
                if(a.gameObject.activeSelf)continue;
                a.SpawnAt(where); Alive++; return true;
            }
            return false;
        }
    }
}
