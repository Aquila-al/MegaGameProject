using UnityEngine;

namespace Biobreach.Player
{
    // Находим верхнюю плоскость уступа и двигаемся вверх, затем вперед без телепортации.
    public sealed class MantleAbility
    {
        readonly PlayerMovementConfig config;
        readonly MovementSensors sensors;
        readonly PlayerMotor motor;
        Vector3 raised, destination;
        bool goingUp;
        float timeout;
        public bool Active { get; private set; }

        public MantleAbility(PlayerMovementConfig config, MovementSensors sensors, PlayerMotor motor)
        { this.config = config; this.sensors = sensors; this.motor = motor; }

        public bool CanStart(Vector3 forward)
        {
            Vector3 feet = sensors.Feet;
            if (!sensors.Ray(feet + Vector3.up * 0.65f, forward, config.mantleReach, out RaycastHit face) &&
                !sensors.Ray(feet + Vector3.up * 0.20f, forward, config.mantleReach, out face)) return false;
            if (Mathf.Abs(face.normal.y) > 0.2f) return false;
            Vector3 inward = -face.normal; inward.y = 0; inward.Normalize();
            Vector3 probe = face.point + inward * (sensors.Radius + 0.15f);
            probe.y = feet.y + config.mantleHeight + 0.08f;
            if (!sensors.Ray(probe, Vector3.down, config.mantleHeight, out RaycastHit top)
                || top.normal.y < 0.85f) return false;
            float delta = top.point.y - feet.y;
            if (delta < 0.25f || delta > config.mantleHeight) return false;
            destination = top.point + Vector3.up * 0.07f;
            raised = new Vector3(feet.x, destination.y, feet.z);
            return sensors.ClearCapsule(raised, motor.StandingHeight) &&
                sensors.ClearCapsule(destination, motor.StandingHeight);
        }

        public void Start()
        {
            Active = true; goingUp = true; timeout = 1.2f;
            motor.Horizontal = Vector3.zero; motor.Vertical = 0; motor.DisableStepOffset();
        }

        public void Cancel() { Active = false; }

        public void Step(float dt)
        {
            timeout -= dt;
            if (timeout <= 0) { Cancel(); return; }
            Vector3 target = goingUp ? raised : destination;
            Vector3 delta = target - sensors.Feet;
            if (delta.magnitude <= 0.045f)
            {
                if (goingUp) goingUp = false;
                else Cancel();
                return;
            }
            motor.Move(Vector3.ClampMagnitude(delta, config.mantleSpeed * dt), dt);
            if ((motor.LastCollision & CollisionFlags.Above) != 0 ||
                (!goingUp && (motor.LastCollision & CollisionFlags.Sides) != 0))
                Cancel();
        }
    }
}
