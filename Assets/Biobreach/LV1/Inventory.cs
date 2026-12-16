using UnityEngine;

namespace Biobreach.LV1
{
    public sealed class WeaponSlot
    {
        public readonly string Name;
        public readonly int Size, Supply, Rays;
        public readonly float Damage, Cooldown, ReloadTime;
        public int Loaded, Reserve;
        public bool Owned;
        public WeaponSlot(string name,int size,int supply,float damage,float interval,float reload,int rays=1)
        {
            Name=name; Size=size; Supply=supply; Damage=damage;
            Cooldown=interval; ReloadTime=reload; Rays=rays;
        }
        public void Fill(){ Loaded=Size; Reserve=Supply*3; }
    }

    public sealed class Inventory
    {
        public readonly WeaponSlot[] Slots={
            new WeaponSlot("ВЕКТОР   ·   ПИСТОЛЕТ",12,24,25,.245f,1.15f),
            new WeaponSlot("ИОН   ·   АВТОМАТ",32,48,17,.096f,1.65f),
            new WeaponSlot("НОВА   ·   ДРОБОВИК",6,10,16,.79f,2.05f,9)
        };
        public int Index {get; private set;}
        public WeaponSlot Current => Slots[Index];
        public float Remaining {get; private set;}
        float delay;
        public void Reset(int last)
        {
            for(int i=0;i<Slots.Length;i++){Slots[i].Owned=i<=last;Slots[i].Fill();}
            Index=last; Remaining=delay=0;
        }
        public bool Select(int i)
        {
            if(!Slots[i].Owned || i==Index)return false;
            Index=i; Remaining=0; delay=Mathf.Max(delay,.18f);
            return true;
        }
        public void Unlock(int i){ Slots[i].Owned=true; Slots[i].Fill(); Select(i); }
        public bool Supply()
        {
            bool added=false;
            foreach(var s in Slots)if(s.Owned && s.Reserve<6*s.Supply)
            {
                added=true; s.Reserve=Mathf.Min(6*s.Supply,s.Reserve+s.Supply);
            }
            return added;
        }
        public bool Empty
        {
            get {foreach(var s in Slots)if(s.Owned && s.Loaded+s.Reserve>0)return false; return true;}
        }
        public void Advance(float dt)
        {
            delay-=dt;
            if(Remaining<=0)return;
            Remaining=Mathf.Max(0,Remaining-dt);
            if(Remaining>0)return;
            int n=Mathf.Min(Current.Size-Current.Loaded,Current.Reserve);
            Current.Loaded+=n; Current.Reserve-=n;
        }
        public bool Reload()
        {
            if(Remaining>0 || Current.Loaded==Current.Size || Current.Reserve==0)return false;
            Remaining=Current.ReloadTime;return true;
        }
        public bool Fire()
        {
            if(Remaining>0 || delay>0 || Current.Loaded==0)return false;
            Current.Loaded--; delay=Current.Cooldown;return true;
        }
    }
}
