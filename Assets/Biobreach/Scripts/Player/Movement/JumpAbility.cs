using UnityEngine;

namespace Biobreach.Player
{
    public sealed class JumpAbility
    {
        readonly PlayerMovementConfig config;
        float coyote, buffer;
        int extras;
        bool groundSpent;
        public bool Buffered => buffer > 0;
        public bool CanGroundJump(bool grounded) => (grounded && !groundSpent) || coyote > 0;
        public int Extras => extras;
        public JumpAbility(PlayerMovementConfig config) { this.config = config; Reset(); }

        public void Reset() { coyote = buffer = 0; extras = config.extraJumps; groundSpent = false; }

        public void Tick(bool grounded, bool pressed, float dt)
        {
            buffer = pressed ? Mathf.Max(config.jumpBuffer, 0.001f) : Mathf.Max(0, buffer - dt);
            if (grounded)
            {
                if (!groundSpent) { coyote = config.coyoteTime; extras = config.extraJumps; }
            }
            else { coyote = Mathf.Max(0, coyote - dt); groundSpent = false; }
        }

        public bool TryNormal(bool grounded, out float velocity)
        {
            velocity = 0;
            if (!Buffered) return false;
            if (CanGroundJump(grounded))
            { groundSpent = true; coyote = 0; }
            else if (!grounded && extras > 0) extras--;
            else return false;
            buffer = 0; velocity = Mathf.Sqrt(2 * config.gravity * config.jumpHeight);
            return true;
        }

        public void ConsumeWallJump() { buffer = coyote = 0; groundSpent = true; }
        public void ConsumeBuffer() { buffer = 0; }
    }
}
