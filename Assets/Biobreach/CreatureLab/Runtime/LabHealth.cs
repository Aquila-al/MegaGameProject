using UnityEngine;
using Biobreach.Weapons;

namespace Biobreach.CreatureLab
{
    public sealed class LabHealth : MonoBehaviour, IDamageable
    {
        public int Hits { get; private set; }
        public int Knockouts { get; private set; }
        public float HP { get; private set; } = 100;
        public float HitTime { get; private set; } = -10;
        public void TakeDamage(float amount)
        {
            if(amount<=0) return;
            Hits++; HitTime=Time.time; HP-=amount;
            if(HP<=0) { Knockouts++; HP=100; }
        }
        public void Restore() { HP=100; Hits=Knockouts=0; HitTime=-10; }
    }
}
