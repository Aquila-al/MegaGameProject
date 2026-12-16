using UnityEngine;

namespace Biobreach.Player
{
    // Единственное место, где читаются клавиатура и мышь.
    [DefaultExecutionOrder(-100)]
    public sealed class PlayerInputReader : MonoBehaviour
    {
        public Vector2 Move { get; private set; }
        public bool MovementHeld { get; private set; }
        public Vector2 Look { get; private set; }
        public bool JumpPressed { get; private set; }
        public bool WalkHeld { get; private set; }
        // Спринт включается автоматически при движении вперед.
        public bool SprintHeld => Move.y > 0.2f && !WalkHeld;
        public bool CrouchHeld { get; private set; }
        public bool CrouchPressed { get; private set; }
        public bool DashPressed { get; private set; }
        public bool ResetPressed { get; private set; }
        public bool FireHeld { get; private set; }
        public bool ReloadPressed { get; private set; }

        private void Update()
        {
            Move = new Vector2(
                Input.GetAxisRaw("Horizontal"),
                Input.GetAxisRaw("Vertical"));

            MovementHeld = Move.sqrMagnitude > 0.01f || Input.GetKey(KeyCode.W) ||
                Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.D);

            Look = new Vector2(
                Input.GetAxisRaw("Mouse X"),
                Input.GetAxisRaw("Mouse Y"));

            JumpPressed = Input.GetKeyDown(KeyCode.Space);
            WalkHeld = Input.GetKey(KeyCode.LeftAlt);
            CrouchHeld = Input.GetKey(KeyCode.LeftControl);
            CrouchPressed = Input.GetKeyDown(KeyCode.LeftControl);
            DashPressed = Input.GetKeyDown(KeyCode.LeftShift) || Input.GetKeyDown(KeyCode.RightShift);
            ResetPressed = Input.GetKeyDown(KeyCode.T);
            FireHeld = Input.GetMouseButton(0);
            ReloadPressed = Input.GetKeyDown(KeyCode.R);
        }
    }
}
