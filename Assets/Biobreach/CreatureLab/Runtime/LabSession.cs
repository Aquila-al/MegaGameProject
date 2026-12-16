using UnityEngine;

namespace Biobreach.CreatureLab
{
    [DefaultExecutionOrder(-50)]
    public sealed class LabSession : MonoBehaviour
    {
        public LabHealth player;
        public CharacterController playerBody;
        public LabEffects effects;
        public LabSpecimen[] actors;
        public bool Live { get; private set; }
        public int Selection { get; private set; }
        public bool Selected(int i) => Selection==0 || Selection==i+1;
        public bool Campaign { get; private set; }
        public void BeginLevel()
        {
            Campaign=true; Live=true; player.Campaign=true;
            enabled=false; // Отключает переключатели и отладочный HUD полигона.
        }
        void Start() { IgnorePairs(); }
        public void IgnorePairs()
        {
            if(Campaign)return;
            for(int i=0;i<actors.Length;i++)
                for(int j=0;j<i;j++)
                    if(actors[i].body.enabled && actors[j].body.enabled &&
                        actors[i].gameObject.activeInHierarchy && actors[j].gameObject.activeInHierarchy)
                        Physics.IgnoreCollision(actors[i].body,actors[j].body,true);
        }
        void Switch(bool live,int selection)
        {
            Live=live; Selection=selection;
            effects.Clear();
            for(int i=0;i<actors.Length;i++)
            {
                bool on=Selected(i);
                actors[i].gameObject.SetActive(on);
                actors[i].dummy.gameObject.SetActive(on && !Live);
                if(on)actors[i].Restart(Live);
            }
            Physics.SyncTransforms(); IgnorePairs();
        }
        void Update()
        {
            if(Input.GetKeyDown(KeyCode.F))Switch(!Live,Selection);
            for(int i=0;i<=actors.Length;i++)
                if(Input.GetKeyDown((KeyCode)((int)KeyCode.Alpha0+i)))Switch(Live,i);
            if(Input.GetKeyDown(KeyCode.H))player.Restore();
            if(Input.GetKeyDown(KeyCode.T)) { player.Restore(); Switch(Live,Selection); }
        }
        void OnGUI()
        {
            float w=Mathf.Min(Screen.width-10,560);
            var box=new Rect((Screen.width-w)/2,8,w,75);
            GUI.Box(box,"");
            GUI.color=Live?new Color(1,.63f,.26f):Color.cyan;
            GUI.Label(new Rect(box.x+10,12,w-15,22),(Live?"LIVE / PLAYER":"DEMO / DUMMIES")+"     F: switch     1-5: solo     0: all");
            GUI.color=Time.time-player.HitTime<.3f?Color.red:Color.white;
            GUI.Label(new Rect(box.x+10,34,w-15,22),"HP "+player.HP+"     Hits "+player.Hits+"     KOs "+player.Knockouts+"     H: heal     T: reset");
            GUI.color=Color.white;
            GUI.Label(new Rect(box.x+10,55,w-15,22),Selection==0?"ALL SPECIMENS":actors[Selection-1].name);
        }
    }
}
