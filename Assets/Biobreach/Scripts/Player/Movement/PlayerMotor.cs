using UnityEngine;

namespace Biobreach.Player
{
    // Единственный объект, изменяющий позицию CharacterController.
    public sealed class PlayerMotor
    {
        readonly CharacterController body;
        public Vector3 Horizontal;
        // Реальное смещение после столкновений, не заданная скорость.
        public Vector3 ActualHorizontal { get; private set; }
        public float Vertical;
        public float StandingHeight { get; }
        public Vector3 Feet => body.transform.TransformPoint(body.center) - Vector3.up * body.height * 0.5f;
        public bool Grounded => body.isGrounded;
        public CollisionFlags LastCollision { get; private set; }
        readonly Vector3 standingCenter;
        readonly float stepOffset;

        public PlayerMotor(CharacterController body)
        {
            this.body = body;
            StandingHeight = body.height; standingCenter = body.center;
            stepOffset = body.stepOffset;
        }

        public void SetHeight(float height)
        {
            height = Mathf.Clamp(height, body.radius * 2f, StandingHeight);
            if (Mathf.Abs(body.height - height) < 0.001f) return;
            body.stepOffset = 0f;
            body.height = height;
            body.center = standingCenter + Vector3.up * ((height - StandingHeight) * 0.5f);
        }

        public void DisableStepOffset() { if (body.stepOffset > 0f) body.stepOffset = 0f; }

        public void Move(Vector3 displacement, float dt)
        {
            Vector3 start = body.transform.position;
            LastCollision = body.Move(displacement);
            Vector3 actual = body.transform.position - start;
            actual.y = 0f;
            ActualHorizontal = dt > 0.00001f ? actual / dt : Vector3.zero;
            if ((LastCollision & CollisionFlags.Above) != 0 && Vertical > 0) Vertical = 0;
            if ((LastCollision & CollisionFlags.Below) != 0 && Vertical < 0) Vertical = -2f;
        }

        public void Tick(float dt)
        {
            // Не позволяем CharacterController автоматически зашагивать на стенку в воздухе.
            float desiredStep = Grounded && Vertical <= 0f
                ? Mathf.Min(stepOffset, body.height * 0.3f) : 0f;
            if (Mathf.Abs(body.stepOffset - desiredStep) > 0.001f)
                body.stepOffset = desiredStep;
            Move((Horizontal + Vector3.up * Vertical) * dt, dt);
        }

        public void Reset(Vector3 position, Quaternion rotation)
        {
            body.enabled = false;
            body.transform.SetPositionAndRotation(position, rotation);
            SetHeight(StandingHeight);
            body.enabled = true;
            Horizontal = ActualHorizontal = Vector3.zero; Vertical = -2f; LastCollision = CollisionFlags.None;
        }
    }
}
