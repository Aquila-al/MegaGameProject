using UnityEngine;
using Biobreach.Player;
using Biobreach.CreatureLab;

namespace Biobreach.LV1
{
    public sealed class Mission
    {
        public enum Phase { Training, Passage, Contact, Armoury, Arena, Exit, Victory }
        public Phase Stage {get;private set;}
        public int Wave {get;private set;}
        public int Sent {get;private set;}
        public float Elapsed {get;private set;}
        public int Targets {get;private set;}
        public bool Stopped => Stage==Phase.Victory || hp.HP<=0;
        readonly LabSession world;
        readonly Augments aug;
        readonly LabHealth hp;
        readonly Inventory bag;
        readonly PlayerMovement move;
        readonly LevelInstaller map;
        readonly EnemyPool pool;
        readonly SupplyPool loot;
        readonly PlayerInputReader input;
        readonly Transform hero;
        int savedKills,port,groupLeft;
        float groupEnd;
        bool walked,jumped,crouched,paused,armed;
        float next,emergency;
        Vector3 pending;
        // 0 — громила, 1 — охотник, 2 — яд, 3 — плазма, 4 — паразит.
        public readonly WavePlan[] Plans={
            new WavePlan("ПЕРВЫЙ КОНТАКТ",32,5,6.4f,"114121412410"),
            new WavePlan("РАЗВЕДКА",44,7,4.9f,"1412142140"),
            new WavePlan("ПРОРЫВ",62,11,4.1f,"302143120341"),
            new WavePlan("РОЙ",88,9,2.7f,"414414142441"),
            new WavePlan("ОСАДА",70,10,3.8f,"214013421041"),
            new WavePlan("ПЕРЕГРУЗКА",92,14,3.4f,"30213401302143")
        };
        public WavePlan Plan=>Plans[Wave];
        public int Left=>Plan.Count-Sent+pool.Alive;
        public float Break=>paused ? Mathf.Max(0,next-Time.time) : 0;
        public string Objective
        {
            get
            {
                switch(Stage)
                {
                    case Phase.Training:
                        if(!walked)return "W A S D   /   Пройдите вперёд";
                        if(!jumped)return "ПРОБЕЛ   /   Перепрыгните барьер";
                        if(!crouched)return "ЛЕВЫЙ CTRL   /   Присядьте и пройдите под створкой";
                        return "ЛКМ   /   Сбейте 6 мишеней     •     ПКМ + мышь вниз";
                    case Phase.Passage:return aug.Dash?"Войдите в зал 02":"Терминал слева   /   E   Получить рывок";
                    case Phase.Armoury:return bag.Slots[1].Owned?(aug.Jump?"Двойной прыжок готов   /   На арену":"Терминал справа   /   Двойной прыжок за 6 органов"):"Подберите автомат в центре перехода";
                    case Phase.Exit:return "Сектор чист   /   Пройдите в зелёный шлюз";
                    default:
                        if(paused)return "Передышка   /   ENTER   начать раньше";
                        if(Wave>=2 && !bag.Slots[2].Owned)return "Дробовик на оранжевой площадке в центре";
                        return Wave==0?"Соберите 6 органов   /   Розовые образцы":"Уничтожьте противников";
                }
            }
        }
        public Mission(Augments aug,LabSession world, LabHealth hp, Inventory bag, PlayerMovement move,
            LevelInstaller map, EnemyPool pool, SupplyPool loot, PlayerInputReader input)
        {
            this.aug=aug;this.world=world; this.hp=hp; this.bag=bag;this.move=move;this.map=map;
            this.pool=pool;this.loot=loot;this.input=input;hero=world.playerBody.transform;
        }
        public void Begin()
        {
            Time.timeScale=1; bag.Reset(0); pool.Setup();
            foreach(var gate in map.doors)gate.SetActive(true);
            map.doors[1].SetActive(true);
            loot.Place(Supply.Ammo,new Vector3(-3,0,13));
        }
        public bool HitTarget(GameObject go)
        {
            if(Stage!=Phase.Training)return false;
            foreach(var t in map.targets)
                if(t.activeSelf && (go==t || go.transform.IsChildOf(t.transform)))
                { t.SetActive(false);Targets++;return true; }
            return false;
        }
        void Fight(int wave)
        {
            Wave=wave; Stage=wave==0 ? Phase.Contact : Phase.Arena;
            Sent=0; groupLeft=0; paused=armed=false; next=Time.time+.5f; port=0;
            savedKills=pool.Kills;aug.Save();
            if(wave==2 && !bag.Slots[2].Owned)loot.Place(Supply.Shotgun,new Vector3(0,0,143));
            float z=wave==0?49:121;
            loot.Place(Supply.Ammo,new Vector3(4,0,z));
            loot.Place(Supply.Med,new Vector3(-4,0,z));
        }
        void Retry()
        {
            Time.timeScale=1; hp.Restore();
            // Ошибка перезарядки возможна в безопасных зонах до первой волны.
            if(Stage!=Phase.Contact && Stage!=Phase.Arena)
            {
                float checkpoint=Stage==Phase.Training ? -10 : Stage==Phase.Passage ? 28 : Stage==Phase.Armoury ? 89 : 178;
                move.RespawnAt(new Vector3(0,.08f,checkpoint));
                return;
            }
            pool.Reset(savedKills);aug.Restore();loot.Clear();
            int last=bag.Slots[2].Owned?2:Wave>0?1:0;
            bag.Reset(last);
            move.RespawnAt(new Vector3(0,.08f,Wave==0?46:118));
            Fight(Wave);
        }
        void FinishWave()
        {
            world.effects.Clear(); bag.Supply(); hp.Heal(20);
            if(Wave==0)
            {
                Stage=Phase.Armoury; map.doors[2].SetActive(false);
                loot.Place(Supply.Rifle,new Vector3(0,0,98));
                loot.Place(Supply.Med,new Vector3(2,0,93));
            }
            else if(Wave==5){Stage=Phase.Exit;map.doors[4].SetActive(false);}
            else { paused=true;next=Time.time+14; }
        }
        Vector3 Port()
        {
            float x=Wave==0?15:25, mid=Wave==0?63:143, dz=Wave==0?18:26;
            Vector3 point;
            do
            {
                int n=(port++*3)%8;
                point=new Vector3(n<3?-x:n<6?x:0,.08f,mid+(n<6?n%3-1:n==6?-1:1)*dz);
            } while((point-hero.position).sqrMagnitude<100);
            return point;
        }
        void Combat()
        {
            if(paused)
            {
                if(Time.time>=next || Input.GetKeyDown(KeyCode.Return)) Fight(Wave+1);
                return;
            }
            if(Sent==Plan.Count){if(pool.Alive==0)FinishWave();return;}
            if(!armed && groupLeft==0 && pool.Alive==0 && next>Time.time+3f)next=Time.time+3f;
            if(pool.Alive>=Plan.Limit || Time.time<next)return;
            int type=Plan.Order[Sent%Plan.Order.Length]-'0';
            if(!armed)
            {
                if(groupLeft==0)
                {
                    int size=new[]{3,4,7,6,6,9}[Wave];
                    groupLeft=Mathf.Min(size,Plan.Count-Sent);
                    groupEnd=Time.time+groupLeft*Plan.Interval;
                }
                pending=Port(); armed=true;
                pool.Signal(type,pending);
                next=Time.time+.65f;return;
            }
            if(!pool.Spawn(type,pending))return;
            armed=false;Sent++;
            groupLeft--;
            next=groupLeft>0 ? Time.time+.09f : groupEnd;
        }
        #if UNITY_EDITOR
        void Skip(bool room)
        {
            if(Stage==Phase.Training)
            {
                foreach(var target in map.targets)target.SetActive(false);
                Targets=map.targets.Length;walked=jumped=crouched=true;
                return;
            }
            if(Stage!=Phase.Contact && Stage!=Phase.Arena)return;
            pool.Reset(pool.Kills);
            armed=paused=false;
            if(room && Stage==Phase.Arena)Wave=5;
            Sent=Plan.Count;
            FinishWave();
        }
#endif
        public void Step()
        {
            if(Stopped)
            {
                Time.timeScale=0;
                if(hp.HP<=0 && Input.GetKeyDown(KeyCode.Return))Retry();
                return;
            }
            #if UNITY_EDITOR
            if(Input.GetKeyDown(KeyCode.F9))Skip(true);
            else if(Input.GetKeyDown(KeyCode.F8))
            {
                if(paused)Fight(Wave+1);
                else Skip(false);
            }
#endif
            Elapsed+=Time.deltaTime;
            if(bag.Empty && Time.time>=emergency){bag.Slots[0].Reserve=12; emergency=Time.time+5;}
            float z=hero.position.z;
            switch(Stage)
            {
                case Phase.Training:
                    walked|=input.MovementHeld;
                    jumped|=input.JumpPressed;
                    crouched|=input.CrouchHeld && move.HeightRatio<.85f;
                    if(walked && jumped && crouched && Targets==map.targets.Length)
                    {Stage=Phase.Passage;map.doors[0].SetActive(false);}
                    break;
                case Phase.Passage:
                    if(!aug.Dash)break;
                    map.doors[1].SetActive(false);
                    if(z>43){map.doors[1].SetActive(true);Fight(0);}
                    break;
                case Phase.Armoury:
                    if(bag.Slots[1].Owned)map.doors[3].SetActive(false);
                    if(z>115 && bag.Slots[1].Owned){map.doors[3].SetActive(true);Fight(1);}
                    break;
                case Phase.Contact: case Phase.Arena: Combat();break;
                case Phase.Exit:
                    if(z>=193){Stage=Phase.Victory;Time.timeScale=0;}
                    break;
            }
        }
    }
    public sealed class WavePlan
    {
        public readonly string Name,Order;
        public readonly int Count,Limit;
        public readonly float Interval;
        public WavePlan(string name,int count,int limit,float interval,string order)
        {Name=name;Count=count;Limit=limit;Interval=interval;Order=order;}
    }
}
