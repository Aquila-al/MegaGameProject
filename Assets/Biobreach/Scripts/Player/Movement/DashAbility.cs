using UnityEngine;

namespace Biobreach.Player
{
    public sealed class DashAbility
    {
        readonly PlayerMovementConfig config;
        float remaining, recharge;
        public int Charges { get; private set; }
        public bool Active => remaining > 0;
        public Vector3 Direction { get; private set; }

        public DashAbility(PlayerMovementConfig config) { this.config = config; Reset(); }
        public void Reset() { Charges = config.dashCharges; remaining = recharge = 0; }
        public void Cancel() { remaining = 0; }

        public void Recharge(float dt)
        {
            if (Charges >= config.dashCharges) { recharge = 0; return; }
            recharge += dt;
            while (recharge >= config.dashRecharge && Charges < config.dashCharges)
            { recharge -= config.dashRecharge; Charges++; }
            if (Charges >= config.dashCharges) recharge = 0;
        }

        public bool Start(Vector3 direction)
        {
            if (Active || Charges == 0) return false;
            Charges--; Direction = direction.normalized; remaining = config.dashDuration; return true;
        }

        public float Step(float dt)
        {
            float step = Mathf.Min(dt, remaining);
            remaining -= step;
            return step;
        }
    }
}
