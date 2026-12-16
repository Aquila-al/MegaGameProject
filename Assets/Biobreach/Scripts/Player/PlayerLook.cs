using UnityEngine;

namespace Biobreach.Player
{
    // Отвечает только за поворот персонажа и камеры.
    public sealed class PlayerLook : MonoBehaviour
    {
        [SerializeField] private PlayerInputReader input;
        [SerializeField] private Transform cameraPivot;
        [SerializeField, Min(0.01f)] private float sensitivity = 2f;
        [SerializeField, Range(45f, 89f)] private float pitchLimit = 85f;

        private float pitch;
        public bool GestureMode {get;set;}
        public float Sensitivity {get => sensitivity; set => sensitivity=Mathf.Clamp(value,.2f,8f);}

        public void Configure(PlayerInputReader inputReader, Transform pivot)
        {
            input = inputReader;
            cameraPivot = pivot;
        }

        private void Start()
        {
            if (cameraPivot != null)
            {
                pitch = cameraPivot.localEulerAngles.x;
                if (pitch > 180f)
                    pitch -= 360f;
            }

            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        private void Update()
        {
            if (input == null || cameraPivot == null ||
                Cursor.lockState != CursorLockMode.Locked)
                return;

            if (GestureMode && (Input.GetMouseButton(1) || Input.GetMouseButtonUp(1) || Time.timeScale==0))return;
            Vector2 look = input.Look * sensitivity;

            transform.Rotate(Vector3.up, look.x, Space.Self);

            pitch = Mathf.Clamp(pitch - look.y, -pitchLimit, pitchLimit);
            cameraPivot.localRotation = Quaternion.Euler(pitch, 0f, 0f);
        }
    }
}
