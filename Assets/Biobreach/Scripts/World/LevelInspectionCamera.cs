
using UnityEngine;

namespace Biobreach.World
{
    // Свободная камера для осмотра игровой локации.
    public sealed class LevelInspectionCamera : MonoBehaviour
    {
        [SerializeField] private float speed = 7f;

        private float yaw;
        private float pitch;

        private void Start()
        {
            yaw = transform.eulerAngles.y;
            pitch = 0f;
        }

        private void Update()
        {
            if (Input.GetMouseButton(1))
            {
                yaw += Input.GetAxisRaw("Mouse X") * 2f;
                pitch -= Input.GetAxisRaw("Mouse Y") * 2f;

                pitch = Mathf.Clamp(pitch, -85f, 85f);

                transform.rotation =
                    Quaternion.Euler(pitch, yaw, 0f);
            }

            Vector3 move =
                transform.right * Input.GetAxisRaw("Horizontal") +
                transform.forward * Input.GetAxisRaw("Vertical");

            if (Input.GetKey(KeyCode.E))
                move += Vector3.up;

            if (Input.GetKey(KeyCode.Q))
                move -= Vector3.up;

            float multiplier =
                Input.GetKey(KeyCode.LeftShift) ? 2f : 1f;

            transform.position +=
                Vector3.ClampMagnitude(move, 1f) *
                speed * multiplier * Time.unscaledDeltaTime;
        }
    }
}
