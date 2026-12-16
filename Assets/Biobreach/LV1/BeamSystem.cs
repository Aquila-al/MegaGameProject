using UnityEngine;
using Biobreach.Player;
using Biobreach.CreatureLab;
using Biobreach.Weapons;

namespace Biobreach.LV1
{
    public sealed class BeamSystem
    {
        readonly LevelInstaller map;
        readonly Mission mission;
        readonly Inventory bag;
        readonly PlayerInputReader input;
        ShotFeedback fx;
        readonly CriticalZones zones=new CriticalZones();
        readonly ReloadGesture gesture=new ReloadGesture();
        public PullState PullStateNow=>gesture.State;
        public void CancelGesture()=>gesture.Cancel();
        public float Pull=>gesture.Progress;
        public float CriticalUntil {get;private set;}
        public void Dispose(){fx?.Dispose();}
        readonly GameObject[] models=new GameObject[3];
        readonly RaycastHit[] hits=new RaycastHit[48];
        Camera cam;
        readonly CalistoAudio audio;
        Transform grip;
        Vector3 position;
        float kick;
        public float HitUntil {get;private set;}
        public BeamSystem(CalistoAudio audio,LevelInstaller map, Mission mission,Inventory bag, PlayerInputReader input)
        {this.audio=audio;this.map=map; this.mission=mission; this.bag=bag;this.input=input;}
        public void PrepareDeck(){ Deck.Build(map); }
        public void Setup()
        {
            cam=map.world.effects.viewer;

            var old=cam.GetComponentInChildren<WeaponController>(true);
            old.enabled=false;
            grip=old.transform;position=grip.localPosition;
            grip.Find("Blaster Model").gameObject.SetActive(false);
            for(int i=0;i<3;i++){models[i]=Deck.Gun(map,grip,i);models[i].SetActive(i==0);}
            fx=new ShotFeedback(map,grip);
        }
        public void Step()
        {
            fx.Tick();
            bag.Advance(Time.deltaTime);
            for(int i=0;i<3;i++)if(Input.GetKeyDown((KeyCode)((int)KeyCode.Alpha1+i)))bag.Select(i);
            float wheel=Input.mouseScrollDelta.y;
            if(wheel!=0)for(int j=1;j<=2;j++)if(bag.Select((bag.Index+(wheel>0?j:-j)+3)%3))break;
            for(int i=0;i<3;i++)models[i].SetActive(i==bag.Index);
            int result=gesture.Read(bag);
            if(result>0 && bag.Reload())audio.Reload(true);
            if(result<0)
            {
                map.world.player.TakeDamage(5);
                audio.Reload(false);
                return;
            }
            kick=Mathf.MoveTowards(kick,0,Time.deltaTime*6);
            if(!gesture.Held && Input.GetMouseButton(0) && Cursor.lockState==CursorLockMode.Locked && bag.Fire())
            {
                kick=1;fx.Burst(bag.Index);
                audio.Shot(bag.Index);
                for(int i=0;i<bag.Current.Rays;i++)Cast(i);
            }
            float dip=Mathf.Sin(Mathf.PI*bag.Remaining/bag.Current.ReloadTime);
            grip.localPosition=position+Vector3.back*(kick*.035f)+Vector3.down*(dip*.13f);
            grip.localRotation=Quaternion.Euler(dip*28-kick*3,0,dip*20);
        }
        void Cast(int i)
        {
            Vector3 dir=cam.transform.forward;
            if(i>0)
            {
                float a=i*Mathf.PI/4;
                dir=(dir+.078f*(cam.transform.right*Mathf.Cos(a)+cam.transform.up*Mathf.Sin(a))).normalized;
            }
            Vector3 start=cam.transform.position;
            int n=Physics.RaycastNonAlloc(start,dir,hits,125,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore);
            float distance=125, wall=125;
            Collider closest=null;
            for(int j=0;j<n;j++)
            {
                var h=hits[j];
                if(h.collider.transform.IsChildOf(input.transform))continue;
                if(!h.collider.GetComponentInParent<LabSpecimen>())wall=Mathf.Min(wall,h.distance);
                if(h.distance>=distance)continue;
                closest=h.collider;distance=h.distance;
            }
            var enemy=closest ? closest.GetComponentInParent<LabSpecimen>() : null;
            bool critical=false;
            // Голова движется вместе со скелетом и может выходить за пределы капсулы.
            if(bag.Index!=2)
            {
                float best=wall;
                LabSpecimen candidate=null;
                foreach(var a in map.world.actors)
                {
                    if(!a.Alive || !zones.Test(a,start,dir,out var d) || d>=best)continue;
                    if(a!=enemy && d>=distance)continue;
                    best=d;candidate=a;
                }
                if(candidate){enemy=candidate;distance=best;critical=true;}
            }
            if(enemy)
            {
                audio.Hit();enemy.TakeDamage(bag.Current.Damage*(critical?2:1));
                HitUntil=Time.time+.12f;
                if(critical)CriticalUntil=Time.time+.38f;
            }
            else if(closest && mission.HitTarget(closest.gameObject)){audio.Hit();HitUntil=Time.time+.12f;}
            fx.Trace(i,start+dir*distance,enemy!=null || closest!=null,critical);
        }
    }
}
