using UnityEngine;

namespace Biobreach.Player
{
    public sealed class SlideAbility
    {
        readonly PlayerMovementConfig config;
        float remaining, slowTime, initialSpeed;
        Vector3 direction;
        public bool Active => remaining > 0f;
        public bool FullBoostReady { get; private set; } = true;

        public SlideAbility(PlayerMovementConfig config) { this.config = config; }
        public void Cancel() { remaining = 0f; }

        public void Reset()
        {
            Cancel();
            slowTime = 0f;
            FullBoostReady = true;
        }

        // Заряд восстанавливается после реального замедления на земле вне подката.
        public void ObserveSpeed(float actualSpeed, bool grounded, float dt)
        {
            if (FullBoostReady) return;
            if (Active || !grounded || actualSpeed >= config.slideResetSpeed)
            {
                slowTime = 0f;
                return;
            }

            slowTime += dt;
            if (slowTime >= config.slideResetHoldTime)
            {
                FullBoostReady = true;
                slowTime = 0f;
            }
        }

        public bool Start(Vector3 horizontal)
        {
            float speed = horizontal.magnitude;
            if (Active || speed < config.walkSpeed * 0.85f) return false;

            float maxSpeed = config.slideSpeed;
            float referenceSpeed = Mathf.Min(config.slideResetSpeed, maxSpeed);
            float repeatTarget = Mathf.Lerp(referenceSpeed, maxSpeed, config.slideRepeatBoostFactor);
            float targetSpeed = FullBoostReady ? maxSpeed : repeatTarget;

            // Повторный подкат не суммирует бонусы. Уже имеющийся импульс сохраняется
            // в пределах абсолютного лимита; превышение 14 м/с за счет Ctrl невозможно.
            initialSpeed = Mathf.Min(maxSpeed, Mathf.Max(speed, targetSpeed));
            direction = horizontal.normalized;
            remaining = config.slideTime;
            FullBoostReady = false;
            slowTime = 0f;
            return true;
        }

        public Vector3 Step(float dt)
        {
            float t = Mathf.Clamp01(remaining / Mathf.Max(0.01f, config.slideTime));
            remaining = Mathf.Max(0f, remaining - dt);
            return direction * Mathf.Lerp(Mathf.Min(config.crouchSpeed, initialSpeed), initialSpeed, t);
        }
    }
}
