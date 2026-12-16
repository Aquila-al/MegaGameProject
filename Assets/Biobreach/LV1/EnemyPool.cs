using UnityEngine;
using Biobreach.CreatureLab;

namespace Biobreach.LV1
{
    public sealed class EnemyPool
    {
        readonly LabSession world;
        readonly LevelRoute route;
        readonly SupplyPool loot;
        public int Alive {get; private set;}
        public int Kills {get; private set;}
        const int Capacity=12;
        public void Signal(int type,Vector3 point)
        {
            world.effects.Flash(world.actors[type*Capacity].profile.cast,point+Vector3.up,2.4f);
        }
        public EnemyPool(LabSession world, LevelRoute route, SupplyPool loot)
        {
            this.world=world; this.route=route; this.loot=loot;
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
            loot.Roll(enemy.transform.position);
        }
        public void Reset(int kills)
        {
            foreach(var a in world.actors)a.gameObject.SetActive(false);
            world.effects.Clear(); Alive=0; Kills=kills;
        }
        public bool Spawn(int type,Vector3 where)
        {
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
