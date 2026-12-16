using UnityEngine;
using Biobreach.Weapons;

namespace Biobreach.CreatureLab
{
    public sealed class LabHealth : MonoBehaviour, IDamageable
    {
        public bool Campaign { get; set; }
        public bool Heal(float value)
        {
            if(HP<=0 || HP>=100 || value<=0)return false;
            HP=Mathf.Min(100,HP+value);
            return true;
        }
        public int Hits { get; private set; }
        public int Knockouts { get; private set; }
        public float HP { get; private set; } = 100;
        public float HitTime { get; private set; } = -10;
        public void TakeDamage(float amount)
        {
            if(amount<=0 || HP<=0) return;
            Hits++; HitTime=Time.time; HP=Mathf.Max(0,HP-amount);
            if(HP<=0) { Knockouts++; if(!Campaign)HP=100; }
        }
        public void Restore() { HP=100; Hits=Knockouts=0; HitTime=-10; }
    }
}
