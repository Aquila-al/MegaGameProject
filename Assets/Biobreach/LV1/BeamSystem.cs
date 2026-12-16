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
        readonly LineRenderer[] lines=new LineRenderer[9];
        readonly GameObject[] models=new GameObject[3];
        readonly RaycastHit[] hits=new RaycastHit[48];
        Camera cam;
        AudioSource sound;
        Transform grip;
        Vector3 position;
        float hide,kick;
        public float HitUntil {get;private set;}
        public BeamSystem(LevelInstaller map, Mission mission,Inventory bag, PlayerInputReader input)
        {this.map=map; this.mission=mission; this.bag=bag;this.input=input;}
        public void PrepareDeck(){ Deck.Build(map); }
        public void Setup()
        {
            cam=map.world.effects.viewer;
            sound=cam.gameObject.AddComponent<AudioSource>();sound.playOnAwake=false;
            var old=cam.GetComponentInChildren<WeaponController>(true);
            old.enabled=false;
            grip=old.transform;position=grip.localPosition;
            grip.Find("Blaster Model").gameObject.SetActive(false);
            for(int i=0;i<3;i++){models[i]=Deck.Gun(map,grip,i);models[i].SetActive(i==0);}
            for(int i=0;i<lines.Length;i++)
            {
                var t=new GameObject("Beam "+i); t.transform.SetParent(map.transform,false);
                var l=lines[i]=t.AddComponent<LineRenderer>();
                l.sharedMaterial=map.world.effects.material;l.positionCount=2;l.useWorldSpace=true;
                l.startWidth=.022f;l.endWidth=.008f;l.enabled=false;
            }
        }
        public void Step()
        {
            if(Time.time>=hide)foreach(var l in lines)l.enabled=false;
            bag.Advance(Time.deltaTime);
            for(int i=0;i<3;i++)if(Input.GetKeyDown((KeyCode)((int)KeyCode.Alpha1+i)))bag.Select(i);
            float wheel=Input.mouseScrollDelta.y;
            if(wheel!=0)for(int j=1;j<=2;j++)if(bag.Select((bag.Index+(wheel>0?j:-j)+3)%3))break;
            for(int i=0;i<3;i++)models[i].SetActive(i==bag.Index);
            if(input.ReloadPressed || (bag.Current.Loaded==0 && input.FireHeld))bag.Reload();
            kick=Mathf.MoveTowards(kick,0,Time.deltaTime*6);
            if(input.FireHeld && Cursor.lockState==CursorLockMode.Locked && bag.Fire())
            {
                kick=1;hide=Time.time+.055f;
                if(map.audioClips[bag.Index])sound.PlayOneShot(map.audioClips[bag.Index],.32f);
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
            float distance=125; Collider closest=null;
            for(int j=0;j<n;j++)
            {
                var h=hits[j];if(h.distance>=distance || h.collider.transform.IsChildOf(input.transform))continue;
                closest=h.collider;distance=h.distance;
            }
            if(closest)
            {
                var enemy=closest.GetComponentInParent<LabSpecimen>();
                if(enemy){enemy.TakeDamage(bag.Current.Damage); HitUntil=Time.time+.12f;}
                else if(mission.HitTarget(closest.gameObject))HitUntil=Time.time+.12f;
            }
            var line=lines[i];line.enabled=true;
            line.startColor=line.endColor=bag.Index==2?new Color(1,.48f,.13f):Color.cyan;
            line.SetPosition(0,grip.position+grip.forward*.22f);line.SetPosition(1,start+dir*distance);
        }
    }
}
