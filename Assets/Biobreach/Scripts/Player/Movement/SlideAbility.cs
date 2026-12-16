using UnityEngine;

namespace Biobreach.Player
{
    public sealed class SlideAbility
    {
        readonly PlayerMovementConfig config;
        float remaining;
        Vector3 direction;
        float initialSpeed;
        public bool Active => remaining > 0;
        public SlideAbility(PlayerMovementConfig config) { this.config = config; }
        public void Cancel() { remaining = 0; }
        public void Start(Vector3 horizontal)
        {
            direction = horizontal.normalized;
            initialSpeed = Mathf.Max(horizontal.magnitude, config.slideSpeed);
            remaining = config.slideTime;
        }
        public Vector3 Step(float dt)
        {
            float t = Mathf.Clamp01(remaining / config.slideTime);
            remaining = Mathf.Max(0, remaining - dt);
            return direction * Mathf.Lerp(config.crouchSpeed, initialSpeed, t);
        }
    }
}
