using UnityEngine;
using Biobreach.Player;

namespace Biobreach.LV1
{
    // Два независимых канала на камере. Настройки не затрагивают другие сцены.
    public sealed class CalistoAudio
    {
        readonly LevelInstaller map;
        readonly PlayerMovement move;
        readonly SupplyPool loot;
        readonly Augments aug;
        AudioSource ambience, effects;
        PlayerLook look;
        AudioClip success,fault,collect,gate,hit,step,dash;
        int doorMask,oldDash;
        float lastDrop,lastNotice,stepDistance,hitAfter;
        bool dirty;
        const string Prefix="Biobreach.Calisto.";
        public float Master {get;private set;}
        public float Sfx {get;private set;}
        public float Background {get;private set;}
        public bool Paused {get;private set;}
        public float Sensitivity=>look.Sensitivity;

        public CalistoAudio(LevelInstaller map, PlayerMovement move, SupplyPool loot, Augments aug)
        {this.map=map;this.move=move;this.loot=loot;this.aug=aug;}

        AudioClip Clip(string name)=>Resources.Load<AudioClip>("CalistoSound/"+name);
        int Doors()
        {
            int mask=0;
            for(int i=0;i<map.doors.Length;i++)if(map.doors[i].activeSelf)mask|=1<<i;
            return mask;
        }
        public void Setup()
        {
            look=move.GetComponent<PlayerLook>();
            var go=map.world.effects.viewer.gameObject;
            effects=go.AddComponent<AudioSource>();effects.playOnAwake=false;
            ambience=go.AddComponent<AudioSource>();ambience.playOnAwake=false;
            ambience.loop=true; ambience.clip=Clip("calisto");
            success=Clip("lock");fault=Clip("fault");collect=Clip("collect");
            gate=Clip("gate");hit=Clip("hit");step=Clip("step");dash=Clip("dash");
            Apply(PlayerPrefs.GetFloat(Prefix+"look",look.Sensitivity),PlayerPrefs.GetFloat(Prefix+"master",.8f),
                PlayerPrefs.GetFloat(Prefix+"sfx",.8f),PlayerPrefs.GetFloat(Prefix+"background",.38f));
            dirty=false;
            if(ambience.clip)ambience.Play();
            oldDash=move.DashCharges;doorMask=Doors();
        }
        public void Apply(float speed,float main,float sounds,float bed)
        {
            look.Sensitivity=speed; Master=Mathf.Clamp01(main);Sfx=Mathf.Clamp01(sounds);
            Background=Mathf.Clamp01(bed);
            effects.volume=Master*Sfx;ambience.volume=Master*Background;
            dirty=true;
        }
        internal void Save()
        {
            if(!dirty || !look)return;
            PlayerPrefs.SetFloat(Prefix+"look",Sensitivity);
            PlayerPrefs.SetFloat(Prefix+"master",Master);
            PlayerPrefs.SetFloat(Prefix+"sfx",Sfx);
            PlayerPrefs.SetFloat(Prefix+"background",Background);
            PlayerPrefs.Save();dirty=false;
        }
        public void Toggle()
        {
            Paused=!Paused;
            Time.timeScale=Paused?0:1;
            Cursor.lockState=Paused?CursorLockMode.None:CursorLockMode.Locked;
            Cursor.visible=Paused;
            if(!Paused)Save();
        }
        public void Dispose(){Save();}
        void Play(AudioClip clip,float volume){if(clip && effects)effects.PlayOneShot(clip,volume);}
        public void Preview()=>Play(collect,.5f);
        public void Reload(bool passed)=>Play(passed?success:fault,.76f);
        public void Shot(int i)=>Play(map.audioClips[i],.42f);
        public void Hit()
        {
            if(Time.time<hitAfter)return;
            hitAfter=Time.time+.07f;Play(hit,.38f);
        }
        public void Step()
        {
            if(move.DashCharges<oldDash)Play(dash,.44f);
            oldDash=move.DashCharges;
            int mask=Doors();
            if(mask!=doorMask)Play(gate,.52f);
            doorMask=mask;
            if(loot.Until>lastDrop || aug.NoticeEnd>lastNotice)Play(collect,.42f);
            lastDrop=loot.Until;lastNotice=aug.NoticeEnd;
            if(!map.world.playerBody.isGrounded || move.CurrentSpeed<1){stepDistance=0;return;}
            stepDistance+=move.CurrentSpeed*Time.deltaTime;
            if(stepDistance>=2.65f){stepDistance=0;Play(step,.32f);}
        }
    }
}
