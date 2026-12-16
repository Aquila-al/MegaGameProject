using UnityEngine;

namespace Biobreach.CreatureLab
{
    // Координаты цели фиксируются на замахе. После выпуска наведения нет.
    public sealed class SpecimenAttack
    {
        readonly LabSpecimen actor;
        readonly SpecimenProfile p;
        readonly SpecimenView view;
        readonly CharacterController body;
        Collider target;
        Vector3 aim, forward;
        float leapTime, leapDistance, previousHeight;
        bool struck, close;
        int number;
        LabEffects FX => actor.session.effects;
        Vector3 Center => body.bounds.center;
        Vector3 Feet => actor.transform.position+Vector3.up*.055f;
        public SpecimenAttack(LabSpecimen actor)
        {
            this.actor=actor; p=actor.profile; view=actor.view; body=actor.body;
        }
        public void Cancel()
        {
            view.marker.enabled=false;
            target=null; leapTime=previousHeight=0; struck=false;
        }
        public float Prepare(Collider victim)
        {
            Cancel(); target=victim; aim=target.bounds.center;
            Vector3 flat=Vector3.ProjectOnPlane(aim-Center,Vector3.up);
            forward=flat.sqrMagnitude>.0001f?flat.normalized:actor.transform.forward;
            actor.transform.rotation=Quaternion.LookRotation(forward);
            bool jump=p.style==Style.Leap;
            leapDistance=Mathf.Min(p.range,flat.magnitude);
            // Выбранный тип атаки не меняется в середине замаха.
            close=p.Ranged && flat.magnitude<=p.closeReach;
            bool shooting=p.Ranged && !close;
            float warning=close ? p.closeWarning : p.warning;
            string key=shooting?"Shoot":jump?(leapDistance>1.1f?"AttackJump":"Attack"):"Attack0"+(1+number++%3);
            view.Play(key,false,warning/Mathf.Clamp(p.contact,.2f,.85f));
            FX.Flash(close ? p.impact : p.cast,Center+forward*(body.radius+.08f),jump ? .65f:1.15f);
            if(shooting) view.Signal(Center,aim,0,false);
            else if(jump)view.Signal(Feet,Feet+forward*leapDistance,0,false);
            else if(p.style==Style.Slam)view.Signal(Feet,Feet,p.radius,true);
            else view.Signal(Feet,Feet+forward*(close ? p.closeReach : p.radius),0,false);
            return warning;
        }
        bool ClearToTarget()
        {
            if(!target || !target.enabled)return false;
            Vector3 delta=target.bounds.center-Center;
            if(delta.sqrMagnitude<.0001f)return true;
            if(Physics.Raycast(Center,delta.normalized,out RaycastHit hit,delta.magnitude+.01f,~0,QueryTriggerInteraction.Ignore))
                return hit.collider==target;
            return true;
        }
        void Strike(bool valid,bool directContact=false)
        {
            if(!valid || struck || !target || !target.enabled || (!directContact && !ClearToTarget()))return;
            struck=true;
            if(target==actor.session.playerBody && actor.session.Live)actor.session.player.TakeDamage(close ? p.closeDamage : p.damage);
            FX.Flash(p.impact,target.bounds.center,.85f);
        }
        public bool Release()
        {
            view.marker.enabled=false;
            if(!target || !target.enabled) return false;
            if(p.Ranged && !close)
            {
                Vector3 from=Center+Vector3.up*(body.height*.16f);
                Vector3 dir=(aim-from).normalized;
                if(dir.sqrMagnitude<.01f)dir=forward;
                FX.Fire(p,from,dir,target);
                if(p.style==Style.Plasma)
                    foreach(float angle in new[]{-14f,14f})FX.Fire(p,from,Quaternion.Euler(0,angle,0)*dir,target);
                return false;
            }
            if(p.style==Style.Leap && leapDistance>1.1f) return true;
            Vector3 gap=target.bounds.center-Center;
            Vector3 flat=Vector3.ProjectOnPlane(gap,Vector3.up);
            bool slam=p.style==Style.Slam;
            FX.Flash(p.impact,slam?Feet+Vector3.up*.4f:Center+forward*body.radius,slam?3.5f:1.35f);
            Strike(flat.magnitude<=(close ? p.closeReach : p.radius) && Mathf.Abs(target.bounds.min.y-actor.transform.position.y)<(slam ? .55f:1.05f)
                && (slam || Vector3.Angle(flat,forward)<=55f));
            return false;
        }
        public void Contact(Collider other)
        {
            if(other==target && p.style==Style.Leap)Strike(true,true);
        }

        // Минимальная дистанция между вертикальными осями двух капсул.
        // Включает контакт сбоку и сверху, даже если контроллер остановил движение.
        bool Touching()
        {
            if(!target || !target.enabled || struck)return false;
            Bounds a=body.bounds, b=target.bounds;
            float ra=Mathf.Min(a.extents.x,a.extents.z);
            float rb=Mathf.Min(b.extents.x,b.extents.z);
            Vector3 gap=a.center-b.center;
            gap.y=Mathf.Max(0,Mathf.Abs(gap.y)-Mathf.Max(0,a.extents.y-ra)-Mathf.Max(0,b.extents.y-rb));
            float reach=ra+rb+.06f;
            return gap.sqrMagnitude<=reach*reach;
        }
        public bool Leap(float dt)
        {
            const float duration=.54f;
            float old=leapTime;
            leapTime=Mathf.Min(duration,leapTime+dt);
            float t=leapTime/duration;
            float height=4f*t*(1f-t)*1.12f;
            Strike(Touching());
            var flags=body.Move(forward*(leapDistance*(leapTime-old)/duration)+Vector3.up*(height-previousHeight));
            previousHeight=height;
            Strike(Touching());
            if(leapTime<duration && (flags&CollisionFlags.Above)==0)return false;
            FX.Flash(p.impact,Feet,.95f);
            return true;
        }
    }
}
