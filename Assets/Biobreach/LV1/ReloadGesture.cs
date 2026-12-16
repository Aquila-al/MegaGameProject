using UnityEngine;
namespace Biobreach.LV1
{
    public enum PullState { Idle, Ready, Moving, Success, Failed, Full, Empty }
    public sealed class ReloadGesture
    {
        const float Duration=.19f, Distance=5.5f, DeadZone=.7f;
        float start, down, resultEnd;
        int slot;
        bool resolved;
        public PullState State {get;private set;}
        public float Progress=>Mathf.Clamp01(down/Distance);
        public bool Held=>Input.GetMouseButton(1) && Cursor.lockState==CursorLockMode.Locked;
        public void Cancel(){ State=PullState.Idle;resolved=false;down=0;resultEnd=0; }
        // 1 и -1 возвращаются только в момент определения результата.
        public int Read(Inventory bag)
        {
            if(!Application.isFocused || Cursor.lockState!=CursorLockMode.Locked)
            {Cancel();return 0;}
            return Sample(bag,Time.unscaledTime,Input.GetMouseButtonDown(1),Held,
                Input.GetMouseButtonUp(1),-Input.GetAxisRaw("Mouse Y"));
        }
        public int Sample(Inventory bag,float now,bool press,bool held,bool up,float dy)
        {
            if(press)
            {
                Cancel();slot=bag.Index;
                if(bag.Remaining>0)return 0;
                State=bag.Current.Loaded==bag.Current.Size ? PullState.Full :
                    bag.Current.Reserve==0 ? PullState.Empty : PullState.Ready;
            }
            if(resolved)
            {
                if(!held && now>=resultEnd)Cancel();
                return 0;
            }
            if(slot!=bag.Index || (!held && !up)){Cancel();return 0;}
            if(State!=PullState.Ready && State!=PullState.Moving)
            {if(up)Cancel();return 0;}
            if(bag.Remaining>0 || bag.Current.Loaded>=bag.Current.Size || bag.Current.Reserve==0)
            {Cancel();return 0;}
            down=Mathf.Max(0,down+dy);
            if(State==PullState.Ready)
            {
                if(down<DeadZone){if(up)Cancel();return 0;}
                start=now; State=PullState.Moving;
            }
            bool fast=now-start<=Duration && down>=Distance;
            if(!fast && now-start<Duration && !up)return 0;
            resolved=true;resultEnd=now+.52f;
            State=fast ? PullState.Success : PullState.Failed;
            return fast ? 1 : -1;
        }
    }
}
