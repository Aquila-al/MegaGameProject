using UnityEngine;
namespace Biobreach.LV1
{
    internal sealed class ReloadGesture
    {
        const float Window=.22f,Threshold=5.5f;
        float start,down,side;
        bool used;
        public float Progress=>Mathf.Clamp01(down/Threshold);
        public bool Held=>Input.GetMouseButton(1) && Cursor.lockState==CursorLockMode.Locked;
        public bool Read()
        {
            if(!Held){used=false;down=side=0;return false;}
            if(used)return false;
            float dy=-Input.GetAxisRaw("Mouse Y");
            if(Time.unscaledTime-start>Window || dy<-.25f)down=side=0;
            if(down<=0)start=Time.unscaledTime;
            down=Mathf.Max(0,down+dy);side+=Mathf.Abs(Input.GetAxisRaw("Mouse X"));
            if(down<Threshold || side>down*.85f)return false;
            used=true;return true;
        }
    }
}
