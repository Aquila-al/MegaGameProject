using UnityEngine;

namespace Biobreach.Player
{
    public sealed class WallAbility
    {
        readonly PlayerMovementConfig config;
        Vector3 jumpBlockedNormal, runBlockedNormal;
        float remaining, lockTime;
        public bool Active { get; private set; }
        public int Side { get; private set; }
        public Vector3 Normal { get; private set; }
        public WallAbility(PlayerMovementConfig config) { this.config = config; }
        public void Reset() { Active = false; Side = 0; jumpBlockedNormal = runBlockedNormal = Vector3.zero; remaining = lockTime = 0; }
        public void Tick(float dt) { lockTime = Mathf.Max(0, lockTime - dt); }
        bool Blocked(Vector3 normal, Vector3 blocked) => blocked != Vector3.zero && Vector3.Dot(normal, blocked) > 0.85f;
        public bool CanJump(Vector3 normal) => lockTime <= 0 && !Blocked(normal, jumpBlockedNormal);

        public void Jump(Vector3 normal)
        {
            jumpBlockedNormal = runBlockedNormal = normal; lockTime = 0.23f;
            Active = false; Side = 0;
        }

        public void Stop(bool block)
        {
            if (Active && block) runBlockedNormal = Normal;
            Active = false; Side = 0;
        }

        public bool Run(bool valid, RaycastHit hit, int side, Vector3 forward, float dt, out Vector3 velocity)
        {
            velocity = Vector3.zero;
            if (!valid || lockTime > 0 || (Blocked(hit.normal, runBlockedNormal) || Blocked(hit.normal, jumpBlockedNormal)))
            { Stop(true); return false; }
            Vector3 tangent = Vector3.ProjectOnPlane(forward, hit.normal);
            tangent.y = 0;
            if (tangent.sqrMagnitude < 0.25f) { Stop(true); return false; }
            if (!Active || Vector3.Dot(Normal, hit.normal) < 0.85f)
            { remaining = config.wallRunTime; Active = true; }
            Normal = hit.normal; Side = side;
            remaining -= dt;
            if (remaining <= 0) { Stop(true); return false; }
            velocity = tangent.normalized * config.wallRunSpeed - Normal * 1.5f;
            return true;
        }
    }
}
