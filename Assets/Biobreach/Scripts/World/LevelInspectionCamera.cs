using UnityEngine;
namespace Biobreach.World
{
    // Свободная камера для проверки геометрии уровня без игрового персонажа.
    public sealed class LevelInspectionCamera : MonoBehaviour
    {
        [SerializeField] float speed = 7f;
        float yaw, pitch;
        void Start(){yaw=transform.eulerAngles.y;pitch=0;}
        void Update()
        {
#if ENABLE_LEGACY_INPUT_MANAGER
            if(Input.GetMouseButton(1)){yaw+=Input.GetAxisRaw("Mouse X")*2;pitch=Mathf.Clamp(pitch-Input.GetAxisRaw("Mouse Y")*2,-85,85);transform.rotation=Quaternion.Euler(pitch,yaw,0);}
            Vector3 move=transform.right*Input.GetAxisRaw("Horizontal")+transform.forward*Input.GetAxisRaw("Vertical");
            if(Input.GetKey(KeyCode.E))move+=Vector3.up;if(Input.GetKey(KeyCode.Q))move-=Vector3.up;
            transform.position+=Vector3.ClampMagnitude(move,1)*speed*(Input.GetKey(KeyCode.LeftShift)?2:1)*Time.unscaledDeltaTime;
#endif
        }
    }
}
