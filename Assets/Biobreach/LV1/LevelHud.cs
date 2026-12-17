using UnityEngine;
using Zenject;
using Biobreach.CreatureLab;

namespace Biobreach.LV1
{
    public sealed class LevelHud : MonoBehaviour
    {
        [Inject] Mission mission;
        [Inject] SessionMenu menu;
        [Inject] CalistoAudio mix;
        [Inject] Augments aug;
        [Inject] Biobreach.Player.PlayerMovement movement;
        readonly Color coral=new Color(1,.34f,.45f);
        readonly Color muted=new Color(.64f,.76f,.83f);
        [Inject] LabHealth health;
        [Inject] Inventory bag;
        [Inject] SupplyPool loot;
        [Inject] EnemyPool enemies;
        [Inject] BeamSystem beams;
        [Inject] LevelInstaller level;
        GUIStyle style;
        readonly Color dark=new Color(.024f,.052f,.085f,.84f);
        readonly Color ice=new Color(.38f,1,.85f);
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
            RectFill(x+6,y,width-12,height,dark);
            RectFill(x,y+6,6,height-6,dark);
            RectFill(x+width-6,y,6,height-6,dark);
            RectFill(x+6,y,width*.27f,2,accent);RectFill(x,y+6,2,12,accent);
            RectFill(x+width-36,y+height-2,36,2,accent);
            RectFill(x+width-3,y+height-14,3,14,accent);
            for(int i=1;i<=5;i++)RectFill(x+width-i*7,y,4,4,accent);
        }
        void Radar(float w)
        {
            float x=w-92,y=90;
            Panel(x-70,y-70,140,165,ice);
            RectFill(x-60,y,120,1,new Color(.3f,.6f,.68f,.4f));RectFill(x,y-60,1,120,new Color(.3f,.6f,.68f,.4f));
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
            Label(x-70,y+59,140,"ЦЕЛИ   "+enemies.Alive+" / "+mission.Plan.Limit,14,ice,TextAnchor.MiddleCenter);
        }
        void Mid(float x,float y,float width,string text,int size,Color color)
        { Label(x-width/2,y,width,text,size,color,TextAnchor.MiddleCenter); }

        void Beacon(Vector3 point,string title, Color tint,float w,float h)
        {
            var cam=level.world.effects.viewer;
            var v=cam.WorldToViewportPoint(point);
            float sx=v.z>0?v.x*w:(cam.transform.InverseTransformPoint(point).x>0?w:0);
            float sy=v.z>0?v.y*h:h/2;
            sx=Mathf.Clamp(sx,105,w-105);sy=Mathf.Clamp(h-sy,140,h-180);
            Icon(waypoint,sx-17,sy-36,34);Panel(sx-86,sy,172,30,tint);
            Mid(sx,sy,170,title+"   "+Mathf.RoundToInt(Vector3.Distance(point,cam.transform.position))+" м",14,tint);
        }
        void Vitals(float h)
        {
            Color c=health.HP<=30?coral:ice;
            Panel(24,h-112,272,88,c);
            Icon(shield,35,h-100,48);
            Label(89,h-106,92,Mathf.CeilToInt(health.HP).ToString("D3"),33,Color.white);
            Label(177,h-95,108,"/ 100   HP",15,c);
            for(int i=0;i<20;i++)
            {
                RectFill(40+12*i,h-50,10,10,new Color(.22f,.33f,.36f));
                RectFill(40+12*i,h-50,10*Mathf.Clamp01(health.HP/5-i),10,c);
            }
            Panel(24,h-154,168,34,coral);
            Mid(108,h-152,164,"ОРГАНЫ     "+aug.Organs.ToString("D2"),16,coral);
        }
        void Arsenal(float w,float h)
        {
            var s=bag.Current;
            Color c=s.Loaded<=s.Size*.25f?amber:ice;
            Panel(w-318,h-112,294,88,c);
            Label(w-300,h-110,256,(bag.Index+1)+"   /   "+s.Name,14,c);
            Label(w-300,h-86,80,s.Loaded.ToString("D2"),30,Color.white);
            Label(w-235,h-78,116,"/   "+s.Reserve.ToString("D3"),18,muted);
            Icon(cell,w-87,h-90,44);
            for(int i=0;i<s.Size;i++)
            {
                float step=254f/s.Size;
                RectFill(w-298+step*i,h-41,step-2,6,i<s.Loaded?c:new Color(.24f,.33f,.38f));
            }
            for(int i=0;i<3;i++)
            {
                float x=w-150+i*44;
                RectFill(x,h-146,38,27,bag.Index==i?ice:dark);
                Mid(x+19,h-147,38,bag.Slots[i].Owned?(i+1).ToString():"–",14,bag.Index==i?Color.black:muted);
            }
        }
        void Status(float x,float h)
        {
            var d=aug.Dash?"РЫВОК   "+movement.DashCharges:"РЫВОК    —";
            var jump=aug.Jump?"ПРЫЖОК   "+movement.ExtraJumps:"ПРЫЖОК    —";
            Panel(x-170,h-70,164,42,aug.Dash?ice:muted);
            Panel(x+6,h-70,164,42,aug.Jump?ice:muted);
            Mid(x-88,h-65,160,d,14,aug.Dash && movement.DashCharges>0?ice:muted);
            Mid(x+88,h-65,160,jump,14,aug.Jump && movement.ExtraJumps>0?ice:muted);
            if(Time.time<aug.NoticeEnd)Mid(x,h-117,480,aug.Notice,17,coral);
            else if(Time.time<loot.Until)Mid(x,h-117,480,loot.Message,16,ice);
        }
        void Interaction(float x,float y)
        {
            if(aug.Nearby>=0)
            {
                bool first=aug.Nearby==0, done=first?aug.Dash:aug.Jump;
                bool can=first || aug.Organs>=Augments.Price;
                var tint=done?ice:can?amber:coral;
                Panel(x-195,y+85,390,100,tint);
                Mid(x,y+89,370,first?"01    /    РЫВОК":"02    /    ДВОЙНОЙ ПРЫЖОК",18,Color.white);
                Mid(x,y+119,370,done?"МОДУЛЬ УСТАНОВЛЕН":first?"БЕСПЛАТНО":"СТОИМОСТЬ    6   /   В НАЛИЧИИ    "+aug.Organs,14,muted);
                Mid(x,y+149,370,done?(first?"АКТИВНО":"ПРОБЕЛ В ВОЗДУХЕ"):can?"[ E ]    УСТАНОВИТЬ":"НУЖНО ЕЩЁ   "+(6-aug.Organs),16,tint);
            }
            else if(mission.Stage==Mission.Phase.Passage && !aug.Dash)Beacon(aug.Station(0),"РЫВОК",ice,x*2,y*2);
            else if(mission.Stage==Mission.Phase.Armoury && !bag.Slots[1].Owned)Beacon(new Vector3(0,1.9f,98),"ИОН",amber,2*x,2*y);
            else if(mission.Stage==Mission.Phase.Armoury && !aug.Jump)Beacon(aug.Station(1),"ПРЫЖОК",ice,2*x,2*y);
            else if(mission.Stage==Mission.Phase.Arena && mission.Wave>=2 && !bag.Slots[2].Owned)Beacon(new Vector3(0,1.9f,143),"НОВА",amber,2*x,2*y);
        }
        void Aim(float x,float y)
        {
            var c=Time.time<beams.CriticalUntil?coral:Time.time<beams.HitUntil?amber:Color.white;
            float radius=bag.Index==2?17:8;
            for(int s=-1;s<=1;s+=2)
            {
                RectFill(x+s*radius-3,y-1,6,2,c);RectFill(x-1,y+s*radius-3,2,6,c);
            }
            RectFill(x-1,y-1,2,2,c);
            if(Time.time<beams.CriticalUntil)Mid(x,y-58,240,"В ГОЛОВУ   ×2",15,coral);
            var state=beams.PullStateNow;
            bool loading=bag.Remaining>0;
            if(state!=PullState.Idle)
            {
                bool bad=state==PullState.Failed, ok=state==PullState.Success;
                Color shade=bad?new Color(1,.12f,.18f):ok?new Color(.23f,1,.36f):amber;
                float px=x+65,top=y-86;
                float u=ok?1:beams.Pull;
                Panel(px-16,top-12,32,196,shade);
                RectFill(px-4,top,8,172,new Color(.17f,.25f,.31f));
                RectFill(px-4,top,8,172*u,shade);
                for(int j=0;j<=8;j++) RectFill(px+7,top+21.5f*j,5,1,muted);
                RectFill(px-11,top+u*172-3,22,6,Color.white);
                string msg=bad?"МЕДЛЕННО    −5 HP":ok?"УСПЕХ":
                    state==PullState.Full?"МАГАЗИН ПОЛОН":
                    state==PullState.Empty?"НЕТ ПАТРОНОВ":"РЕЗКО ВНИЗ";
                Mid(px,top+185,215,msg,14,shade);
            }
            if(loading)
            {
                RectFill(x-55,y+32,110,4,dark);
                RectFill(x-55,y+32,110*(1-bag.Remaining/bag.Current.ReloadTime),4,ice);
            }
            else if(state==PullState.Idle && bag.Current.Loaded==0)
                Mid(x,y+30,340,bag.Current.Reserve>0?"ПКМ  +  МЫШЬ ВНИЗ":"СМЕНИТЕ ОРУЖИЕ",14,amber);
        }
        float Slider(float x,float y,string name,float value,float min,float max)
        {
            Label(x-211,y,285,name,16,Color.white);
            Mid(x+175,y,86,max==1?Mathf.RoundToInt(value*100)+"%":value.ToString("0.00"),16,ice);
            float result=GUI.HorizontalSlider(new Rect(x-207,y+32,414,23),value,min,max);
            float amount=Mathf.InverseLerp(min,max,result);
            RectFill(x-212,y+29,424,23,new Color(.04f,.09f,.12f));
            RectFill(x-201,y+39,402,4,new Color(.17f,.27f,.32f));
            RectFill(x-201,y+39,402*amount,4,ice);
            RectFill(x-205+402*amount,y+32,8,18,Color.white);
            return result;
        }
        bool MenuButton(float x,float y,float width,string title,Color accent)
        {
            var bounds=new Rect(x,y,width,40);
            bool hover=bounds.Contains(Event.current.mousePosition);
            bool clicked=GUI.Button(bounds,GUIContent.none,GUIStyle.none);
            RectFill(x,y,width,40,hover?accent:new Color(.075f,.15f,.19f));
            RectFill(x,y,3,40,accent);
            Mid(x+width/2,y+5,width-4,title,16,hover?dark:accent);
            return clicked;
        }
        void Options(float x,float y)
        {
            RectFill(0,0,x*2,y*2,new Color(.01f,.025f,.04f,.84f));
            Panel(x-245,y-239,490,478,ice);
            Mid(x,y-223,460,"CALISTO    /    НАСТРОЙКИ",23,Color.white);
            float look=Slider(x,y-163,"Чувствительность мыши",mix.Sensitivity,.2f,8f);
            float master=Slider(x,y-96,"Общая громкость",mix.Master,0,1);
            float fx=Slider(x,y-29,"Эффекты",mix.Sfx,0,1);
            float ambience=Slider(x,y+38,"Атмосфера",mix.Background,0,1);
            if(GUI.changed)mix.Apply(look,master,fx,ambience);
            if(MenuButton(x-210,y+110,202,"ПРОВЕРИТЬ ЗВУК",Color.white))mix.Preview();
            if(MenuButton(x+8,y+110,202,"ПРОДОЛЖИТЬ",ice))mix.Toggle();
            if(MenuButton(x-210,y+158,420,"ВЫЙТИ ИЗ ИГРЫ",coral))menu.Quit();
            Mid(x,y+204,460,"ESC   /   F1      Сохранить и вернуться",14,muted);
        }
        void OnGUI()
        {
            if(mission==null || mix==null || (!mix.Paused && !mission.Stopped && Event.current.type!=EventType.Repaint))return;
            if(style==null)style=new GUIStyle(GUI.skin.label){fontStyle=FontStyle.Bold};
            var matrix=GUI.matrix;
            float scale=Mathf.Min(Screen.width/1280f,Screen.height/720f);
            float w=Screen.width/scale,h=Screen.height/scale,x=w/2,y=h/2;
            GUI.matrix=Matrix4x4.Scale(new Vector3(scale,scale,1));
            if(mix.Paused){Options(x,y);GUI.matrix=matrix;return;}
            bool fight=mission.Stage==Mission.Phase.Contact || mission.Stage==Mission.Phase.Arena;
            string time=System.TimeSpan.FromSeconds(mission.Elapsed).ToString(@"mm\:ss");
            if(mission.Stopped)
            {
                bool win=mission.Stage==Mission.Phase.Victory;
                RectFill(0,0,w,h,new Color(0,.02f,.045f,.84f));
                Panel(x-336,y-144,672,288,win?ice:coral);
                Mid(x,y-127,620,"BIOBREACH     /     CALISTO     /     01",16,muted);
                Mid(x,y-87,620,win?"СЕКТОР ЗАЧИЩЕН":"СИГНАЛ ПОТЕРЯН",37,Color.white);
                Mid(x,y-21,630,win?"УБИЙСТВ    "+enemies.Kills+"      /      "+time:
                    (fight?"Повторить текущую волну":"Вернуться в сектор"),18,ice);
                if(MenuButton(x-282,y+35,274,win?"НАЧАТЬ СНАЧАЛА":"ПОВТОРИТЬ",ice))menu.Continue();
                if(MenuButton(x+8,y+35,274,"ВЫЙТИ ИЗ ИГРЫ",coral))menu.Quit();
                Mid(x,y+90,600,win?"ENTER    /    Новый забег":"ENTER    /    Повторить",14,muted);
            }
            else
            {
                Label(30,86,216,"ESC   /   НАСТРОЙКИ",12,muted);
                Panel(24,22,222,62,ice); Icon(orbit,34,29,44);
                Label(86,24,156,"CALISTO    /    01",16,ice);
                Label(86,48,156,time+"    ·    "+enemies.Kills.ToString("D3"),15,muted);
                string title=mission.Stage==Mission.Phase.Training?"ПОДГОТОВКА     "+mission.Targets+" / 6":
                    fight?(mission.Wave>0?"ВОЛНА  "+mission.Wave+" / 5     ":"")+mission.Plan.Name+"     ·     "+mission.Left:"МАРШРУТ    /    01";
                Panel(x-303,22,606,62,ice);
                Mid(x,23,596,title,14,ice);
                Mid(x,46,600,mission.Objective+(mission.Break>0?"   "+Mathf.CeilToInt(mission.Break):""),16,Color.white);
                if(fight){Radar(w);RectFill(x-302,82,604*(1f-(float)mission.Left/mission.Plan.Count),2,amber);}
                Vitals(h);Arsenal(w,h);Status(x,h);Aim(x,y);Interaction(x,y);
                if(Time.time-health.HitTime<.2f){RectFill(0,0,w,5,coral);RectFill(0,h-5,w,5,coral);}
            }
            GUI.matrix=matrix;
        }
    }
}
