using UnityEngine;
using Zenject;
using Biobreach.CreatureLab;

namespace Biobreach.LV1
{
    public sealed class LevelHud : MonoBehaviour
    {
        [Inject] Mission mission;
        [Inject] LabHealth health;
        [Inject] Inventory bag;
        [Inject] SupplyPool loot;
        [Inject] EnemyPool enemies;
        [Inject] BeamSystem beams;
        [Inject] LevelInstaller level;
        GUIStyle style;
        readonly Color dark=new Color(.025f,.055f,.09f,.94f);
        readonly Color ice=new Color(.29f,.95f,1);
        readonly Color amber=new Color(1,.62f,.22f);
        void RectFill(float x,float y,float w,float h,Color c)
        {
            GUI.color=c; GUI.DrawTexture(new Rect(x,y,w,h),Texture2D.whiteTexture);GUI.color=Color.white;
        }
        void Label(float x,float y,float w,string text,int size,Color c,TextAnchor anchor=TextAnchor.MiddleLeft)
        {
            style.fontSize=size;style.alignment=anchor;style.normal.textColor=c;
            GUI.Label(new Rect(x,y,w,size+14),text,style);
        }
        Texture2D shield,cell,orbit,pulse,waypoint;
        void Awake()
        {
            shield=Resources.Load<Texture2D>("BBDeck/Icon06");
            cell=Resources.Load<Texture2D>("BBDeck/Icon07");
            orbit=Resources.Load<Texture2D>("BBDeck/Icon08");
            pulse=Resources.Load<Texture2D>("BBDeck/Icon04");
            waypoint=Resources.Load<Texture2D>("BBDeck/Icon09");
        }
        void Icon(Texture2D t,float x,float y,float s)
        {
            if(t)GUI.DrawTexture(new Rect(x,y,s,s),t,ScaleMode.ScaleToFit,true);
        }
        void Panel(float x,float y,float width,float height,Color accent)
        {
            RectFill(x,y,width,height,dark);
            RectFill(x,y,width*.4f,2,accent);RectFill(x,y,3,14,accent);
            RectFill(x+width-36,y+height-2,36,2,accent);
            RectFill(x+width-3,y+height-14,3,14,accent);
            for(int i=1;i<=5;i++)RectFill(x+width-i*7,y,4,4,accent);
        }
        void Radar(float w)
        {
            float x=w-92,y=90;
            Panel(x-70,y-70,140,165,ice);
            RectFill(x-60,y,120,1,Color.gray);RectFill(x,y-60,1,120,Color.gray);
            for(int j=0;j<40;j++)
            {
                float a=j*Mathf.PI/20;
                RectFill(x+Mathf.Sin(a)*58,y+Mathf.Cos(a)*58,2,2,ice);
            }
            var t=level.world.playerBody.transform;
            foreach(var a in level.world.actors)if(a.Alive)
            {
                var point=t.InverseTransformPoint(a.transform.position);
                var v=Vector2.ClampMagnitude(new Vector2(point.x,-point.z)*1.6f,55);
                RectFill(x+v.x-3,y+v.y-3,6,6,a.profile.Ranged?amber:new Color(1,.23f,.42f));
            }
            RectFill(x-3,y-3,6,6,ice);
            Label(x-70,y+59,140,"LIVE   "+enemies.Alive+" / "+mission.Plan.Limit,14,ice,TextAnchor.MiddleCenter);
        }
        void OnGUI()
        {
            if(mission==null || Event.current.type!=EventType.Repaint)return;
            if(style==null)style=new GUIStyle(GUI.skin.label){fontStyle=FontStyle.Bold};
            var matrix=GUI.matrix;
            float scale=Mathf.Min(Screen.width/1280f,Screen.height/720f);
            float w=Screen.width/scale,h=Screen.height/scale,x=w/2,y=h/2;
            GUI.matrix=Matrix4x4.Scale(new Vector3(scale,scale,1));
            bool fight=mission.Stage==Mission.Phase.Contact || mission.Stage==Mission.Phase.Arena;
            string time=System.TimeSpan.FromSeconds(mission.Elapsed).ToString(@"mm\:ss");
            Panel(22,20,260,65,ice);Icon(orbit,28,30,44);if(fight)Radar(w);
            Label(76,25,206,"LV 01   //   "+time,15,ice);
            Label(76,48,206,"EREBUS   /   "+enemies.Kills.ToString("D3"),18,Color.white);
            Panel(x-335,20,670,65,amber);
            string title=mission.Stage==Mission.Phase.Training?"ПОДГОТОВКА     "+mission.Targets+" / 6":
                fight?(mission.Wave>0?"ВОЛНА  "+mission.Wave+" / 5     ":"")+mission.Plan.Name+"     •     "+mission.Left:"МАРШРУТ    /    01";
            Label(x-330,23,660,title,16,amber,TextAnchor.MiddleCenter);
            Label(x-330,48,660,mission.Objective+(mission.Break>0?"   "+Mathf.CeilToInt(mission.Break):""),18,Color.white,TextAnchor.MiddleCenter);
            if(fight)RectFill(x-335,83,670*(1f-(float)mission.Left/mission.Plan.Count),3,amber);
            Panel(22,h-103,252,80,health.HP<31?Color.red:ice);Icon(shield,33,h-98,44);Label(84,h-99,185,""+Mathf.CeilToInt(health.HP)+"   /  100",26,Color.white);
            for(int i=0;i<10;i++)
            {
                RectFill(40+22*i,h-49,19,10,Color.gray);
                RectFill(40+22*i,h-49,19*Mathf.Clamp01(health.HP/10-i),10,health.HP<31?Color.red:ice);
            }
            Panel(w-322,h-103,300,80,ice);
            Icon(cell,w-87,h-94,53);
            Icon(pulse,w-367,h-83,40);
            for(int i=0;i<bag.Current.Size;i++)
            {
                float step=214f/bag.Current.Size;
                RectFill(w-305+step*i,h-33,step-2,5,i<bag.Current.Loaded?amber:Color.gray);
            }
            Label(w-305,h-101,278,(bag.Index+1)+"    "+bag.Current.Name,16,ice);
            Label(w-305,h-74,278,bag.Remaining>0?"RELOADING...":bag.Current.Loaded+"   /   "+bag.Current.Reserve,26,Color.white);
            if(bag.Remaining>0)RectFill(w-322,h-26,300*(1-bag.Remaining/bag.Current.ReloadTime),3,amber);
            if(!mission.Stopped && (mission.Stage==Mission.Phase.Armoury && !bag.Slots[1].Owned ||
               mission.Stage==Mission.Phase.Arena && mission.Wave>=2 && !bag.Slots[2].Owned))
            {
                bool rifle=mission.Stage==Mission.Phase.Armoury;
                var point=new Vector3(0,1.9f,rifle?98:143);
                var cam=level.world.effects.viewer;
                var v=cam.WorldToViewportPoint(point);
                float sx=v.z>0?v.x*w:(cam.transform.InverseTransformPoint(point).x>0?w:0);
                sx=Mathf.Clamp(sx,78,w-78);
                float sy=v.z>0?Mathf.Clamp((1-v.y)*h,112,h-144):y;
                Icon(waypoint,sx-20,sy-41,40); Panel(sx-68,sy,136,28,amber);
                Label(sx-68,sy,136,(rifle?"ION":"NOVA")+"   "+Mathf.RoundToInt(Vector3.Distance(point,cam.transform.position))+" м",15,amber,TextAnchor.MiddleCenter);
            }
            if(Time.time<loot.Until)Label(x-220,h-115,440,loot.Message,18,ice,TextAnchor.MiddleCenter);
            if(Time.time-health.HitTime<.22f)
            {
                RectFill(0,0,w,8,Color.red);RectFill(0,h-8,w,8,Color.red);
            }
            Color aim=Time.time<beams.HitUntil?amber:Color.white;
            for(int i=-1;i<=1;i+=2){RectFill(x+i*9-3,y-1,6,2,aim);RectFill(x-1,y+i*9-3,2,6,aim);}
            if(fight && mission.Left<=3)
                foreach(var a in level.world.actors)if(a.Alive)
                {
                    var v=level.world.effects.viewer.WorldToViewportPoint(a.transform.position+Vector3.up*(a.body.height+.4f));
                    if(v.z>0)Label(v.x*w-30,(1-v.y)*h,60,"▼",18,amber,TextAnchor.MiddleCenter);
                }
            if(mission.Stopped)
            {
                bool win=mission.Stage==Mission.Phase.Victory;
                RectFill(0,0,w,h,new Color(0,.02f,.045f,.8f));RectFill(x-310,y-90,620,3,win?ice:amber);
                Label(x-500,y-67,1000,win?"GRATZ!   /   ПОБЕДА":"СИГНАЛ ПОТЕРЯН",44,Color.white,TextAnchor.MiddleCenter);
                Label(x-490,y+14,980,win?"СЕКТОР ЗАЧИЩЕН     /     "+enemies.Kills+"     /     "+time:"ENTER    /    Повторить текущую волну",22,ice,TextAnchor.MiddleCenter);
            }
            GUI.matrix=matrix;
        }
    }
}
