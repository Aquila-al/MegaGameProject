using UnityEngine;

namespace Biobreach.Player
{
    // Только визуальный эффект; направление движения остается горизонтальным.
    [DefaultExecutionOrder(100)]
    public sealed class MovementCameraEffects : MonoBehaviour
    {
        [SerializeField] PlayerMovement movement;
        Camera view;
        Vector3 standingPosition;
        float baseFov, roll;
        void Awake()
        {
            view = GetComponent<Camera>();
            if (movement == null) movement = GetComponentInParent<PlayerMovement>();
            standingPosition = transform.localPosition;
            if (view != null) baseFov = view.fieldOfView;
        }
        void LateUpdate()
        {
            if (movement == null || view == null) return;
            float blend = 1f - Mathf.Exp(-12f * Time.deltaTime);
            roll = Mathf.Lerp(roll, movement.Roll, blend);
            Vector3 angles = transform.localEulerAngles;
            transform.localRotation = Quaternion.Euler(angles.x, angles.y, roll);
            Vector3 target = standingPosition;
            target.y *= movement.HeightRatio;
            transform.localPosition = Vector3.Lerp(transform.localPosition, target, blend);
            view.fieldOfView = Mathf.Lerp(view.fieldOfView, baseFov + movement.FovBoost, blend);
        }
    }
}
