using UnityEngine;

namespace Biobreach.Player
{
    // Единственное место, где читаются клавиатура и мышь.
    [DefaultExecutionOrder(-100)]
    public sealed class PlayerInputReader : MonoBehaviour
    {
        public Vector2 Move { get; private set; }
        public Vector2 Look { get; private set; }
        public bool JumpPressed { get; private set; }
        public bool SprintHeld { get; private set; }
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

            Look = new Vector2(
                Input.GetAxisRaw("Mouse X"),
                Input.GetAxisRaw("Mouse Y"));

            JumpPressed = Input.GetKeyDown(KeyCode.Space);
            SprintHeld = Input.GetKey(KeyCode.LeftShift);
            CrouchHeld = Input.GetKey(KeyCode.LeftControl);
            CrouchPressed = Input.GetKeyDown(KeyCode.LeftControl);
            DashPressed = Input.GetKeyDown(KeyCode.Q);
            ResetPressed = Input.GetKeyDown(KeyCode.T);
            FireHeld = Input.GetMouseButton(0);
            ReloadPressed = Input.GetKeyDown(KeyCode.R);
        }
    }
}
