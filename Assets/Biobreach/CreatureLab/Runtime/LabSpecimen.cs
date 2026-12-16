using UnityEngine;
using Biobreach.Weapons;

namespace Biobreach.CreatureLab
{
    public sealed class LabSpecimen : MonoBehaviour, IDamageable
    {
        enum Phase { Idle, Approach, Windup, Leap, Recover, Return, Hit, Dead }
        public LabSession session;
        public SpecimenProfile profile;
        public SpecimenView view;
        public CharacterController body;
        public Collider dummy;
        public int index;
        Vector3 home;
        Phase phase;
        float hp,timer,clock;
        int cycle;
        SpecimenAttack attack;
        Collider Target => session.Live ? (Collider)session.playerBody : dummy;
        bool Crawler => profile.style==Style.Leap;
        // Абсолютные значения позволяют повторно применить настройки в сохранённой сцене.
        public void ApplyAppearance()
        {
            view.Skin(profile,0);
            if(!Crawler)return;
            body.height=1.05f;
            body.radius=.45f;
            body.center=Vector3.up*.525f;
            body.skinWidth=.0475f;
            view.pivot.localScale=Vector3.one*2.5f;
            view.caption.transform.localPosition=Vector3.up*1.57f;
        }
        void Awake()
        {
            ApplyAppearance();
            home=transform.position; attack=new SpecimenAttack(this); hp=profile.hp;
        }
        void Start() { Restart(session.Live); }

        void Enter(Phase state,float duration=0)
        {
            phase=state; timer=duration;
            switch(state)
            {
                case Phase.Idle: view.Play(!Crawler && cycle%2==1?"Idle_v02":"Idle",true); break;
                case Phase.Approach: view.Play(session.Live?"Run":"Walk",true); break;
                case Phase.Return: view.Play("Run",true); break;
                case Phase.Windup: timer=attack.Prepare(Target); break;
                case Phase.Dead: if(!Crawler)view.Play("Die");break;
                case Phase.Hit: if(!Crawler)view.Play("GetHit");break;
            }
        }
        void Home()
        {
            body.enabled=false;
            transform.SetPositionAndRotation(home,Quaternion.Euler(0,180,0));
            body.enabled=true; session.IgnorePairs();
        }
        public void Restart(bool live)
        {
            attack.Cancel(); view.ResetPose(); cycle=0; clock=0; hp=profile.hp;
            Home();
            if(live)Enter(Phase.Approach);
            else Enter(Phase.Idle,.8f+index*.17f);
        }
        public void TakeDamage(float amount)
        {
            if(phase==Phase.Dead || amount<=0)return;
            attack.Cancel(); hp=Mathf.Max(0,hp-amount);
            session.effects.Flash(profile.impact,body.bounds.center,.72f);
            if(hp<=0)
            { body.enabled=false; Enter(Phase.Dead,2.5f); }
            else Enter(Phase.Hit,.38f);
        }
        bool Go(Vector3 point,float stop,float dt,bool run)
        {
            Vector3 delta=Vector3.ProjectOnPlane(point-transform.position,Vector3.up);
            float d=delta.magnitude;
            if(d>.001f)transform.rotation=Quaternion.LookRotation(delta);
            if(d<=stop+.035f)return true;
            float pace=profile.MoveSpeed*(run?1f:.52f);
            if(Crawler && session.Live && d>profile.range+1)
            {
                delta+=transform.right*(Mathf.Sin(clock*7f)*d*.45f);
            }
            body.Move(delta.normalized*Mathf.Min(pace*dt,d-stop));
            return false;
        }
        void OnControllerColliderHit(ControllerColliderHit hit)
        {
            if(phase==Phase.Leap) attack.Contact(hit.collider);
        }
        void Update()
        {
            float dt=Time.deltaTime;
            if(dt<=0)return;
            timer-=dt; clock+=dt;
            if(phase!=Phase.Dead && phase!=Phase.Leap && !body.isGrounded)
                body.Move(Vector3.down*(9f*dt));
            switch(phase)
            {
                case Phase.Idle:
                    if(timer<=0)Enter(Phase.Approach);
                    break;
                case Phase.Approach:
                    // В демонстрации стрелки чередуют дальний и ближний бой.
                    bool demoClose=!session.Live && profile.Ranged && cycle%2==1;
                    float stop=demoClose ? profile.closeReach*.8f : profile.range;
                    if(Go(Target.bounds.center,stop,dt,session.Live))
                        Enter(Phase.Windup);
                    break;
                case Phase.Windup:
                    if(timer<=0)
                    {
                        bool leap=attack.Release();
                        Enter(leap?Phase.Leap:Phase.Recover,profile.recovery);
                    }
                    break;
                case Phase.Leap:
                    if(attack.Leap(dt)) Enter(Phase.Recover,profile.recovery);
                    break;
                case Phase.Recover:
                    if(timer<=0)Enter(session.Live?Phase.Approach:Phase.Return,6f);
                    break;
                case Phase.Return:
                    if(Go(home,.03f,dt,true) || timer<=0)
                    {
                        transform.rotation=Quaternion.Euler(0,180,0); cycle++;
                        Enter(Phase.Idle,1.15f);
                    }
                    break;
                case Phase.Hit:
                    if(timer<=0)Enter(Phase.Approach);
                    break;
                case Phase.Dead:
                    if(Crawler)view.pivot.localRotation=Quaternion.Euler(0,0,Mathf.Min(170,(2.5f-timer)*500));
                    if(timer<=0)Restart(session.Live);
                    break;
            }
            view.caption.gameObject.SetActive(!session.Live);
            if(!session.Live)
                view.caption.text=string.Format("{0}   {1:0} HP\n{2} / {3}",name,hp,phase,session.Live?"PLAYER":"DEMO");
        }
    }
}
