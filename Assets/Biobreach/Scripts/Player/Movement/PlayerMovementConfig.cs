using UnityEngine;

namespace Biobreach.Player
{
    [CreateAssetMenu(menuName = "BIOBREACH/Movement Config")]
    public sealed class PlayerMovementConfig : ScriptableObject
    {
        [Min(0.1f)] public float walkSpeed = 7f;
        [Min(0.1f)] public float sprintSpeed = 11f;
        [Min(0.1f)] public float crouchSpeed = 3.2f;
        [Min(0.1f)] public float groundAcceleration = 65f;
        [Min(0.1f)] public float airAcceleration = 18f;
        [Min(0.1f)] public float gravity = 22f;
        [Min(0.1f)] public float jumpHeight = 1.8f;
        [Min(0)] public int extraJumps = 1;
        [Min(0)] public float coyoteTime = 0.12f;
        [Min(0)] public float jumpBuffer = 0.12f;
        [Min(1)] public int dashCharges = 2;
        [Min(0.1f)] public float dashSpeed = 25f;
        [Min(0.05f)] public float dashDuration = 0.2f;
        [Min(0.1f)] public float dashRecharge = 1f;
        [Min(0.1f)] public float wallRunSpeed = 10f;
        [Min(0.1f)] public float wallRunTime = 2f;
        [Min(0.01f)] public float wallEntryFallSpeed = 0.5f;
        [Min(0.1f)] public float wallSlideFallSpeed = 1.2f;
        [Tooltip("Total angle of the sector away from the wall (degrees).")]
        [Range(10f, 170f)] public float wallDetachSector = 90f;
        [Min(0.1f)] public float wallReach = 0.85f;
        [Min(0.1f)] public float wallJumpOut = 8f;
        [Min(0.1f)] public float wallJumpUp = 8f;
        [Min(0.1f)] public float slideSpeed = 14f;
        [Min(0.1f)] public float slideTime = 0.8f;
        [Min(0.1f)] public float slideResetSpeed = 8f;
        [Range(0f, 1f)] public float slideRepeatBoostFactor = 0.6f;
        [Min(0f)] public float slideResetHoldTime = 0.12f;
        [Min(0.1f)] public float crouchHeight = 0.95f;
        [Min(0.1f)] public float mantleReach = 1.05f;
        [Min(0.3f)] public float mantleHeight = 2.1f;
        [Min(0.1f)] public float mantleSpeed = 7f;
        [Min(0)] public float cameraRoll = 12f;
        [Min(0)] public float speedFov = 10f;
        public LayerMask environment = ~0;
    }
}
