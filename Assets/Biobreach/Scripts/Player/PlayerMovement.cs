using UnityEngine;

namespace Biobreach.Player
{
    // Отвечает только за физическое перемещение персонажа.
    [RequireComponent(typeof(CharacterController))]
    public sealed class PlayerMovement : MonoBehaviour
    {
        [SerializeField] private PlayerInputReader input;
        [SerializeField, Min(0f)] private float moveSpeed = 9f;
        [SerializeField, Min(0.1f)] private float jumpHeight = 1.8f;
        [SerializeField] private float gravity = -20f;

        private CharacterController characterController;
        private float verticalVelocity;

        private void Awake()
        {
            characterController = GetComponent<CharacterController>();
        }

        public void Configure(PlayerInputReader inputReader)
        {
            input = inputReader;
        }

        private void Update()
        {
            if (input == null || characterController == null)
                return;

            Vector2 moveInput = Vector2.ClampMagnitude(input.Move, 1f);
            Vector3 move = transform.right * moveInput.x +
                           transform.forward * moveInput.y;

            if (characterController.isGrounded)
            {
                if (verticalVelocity < 0f)
                    verticalVelocity = -2f;

                if (input.JumpPressed)
                    verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
            }

            verticalVelocity += gravity * Time.deltaTime;

            Vector3 velocity = move * moveSpeed;
            velocity.y = verticalVelocity;

            characterController.Move(velocity * Time.deltaTime);
        }
    }
}
