using UnityEngine;

namespace Biobreach.Player
{
    // Единственный объект, изменяющий позицию CharacterController.
    public sealed class PlayerMotor
    {
        readonly CharacterController body;
        public Vector3 Horizontal;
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
            body.stepOffset = Mathf.Min(stepOffset, height * 0.3f);
            body.height = height;
            body.center = standingCenter + Vector3.up * ((height - StandingHeight) * 0.5f);
        }

        public void Move(Vector3 displacement)
        {
            LastCollision = body.Move(displacement);
            if ((LastCollision & CollisionFlags.Above) != 0 && Vertical > 0) Vertical = 0;
            if ((LastCollision & CollisionFlags.Below) != 0 && Vertical < 0) Vertical = -2f;
        }

        public void Tick(float dt) => Move((Horizontal + Vector3.up * Vertical) * dt);

        public void Reset(Vector3 position, Quaternion rotation)
        {
            body.enabled = false;
            body.transform.SetPositionAndRotation(position, rotation);
            SetHeight(StandingHeight);
            body.enabled = true;
            Horizontal = Vector3.zero; Vertical = -2f; LastCollision = CollisionFlags.None;
        }
    }
}
