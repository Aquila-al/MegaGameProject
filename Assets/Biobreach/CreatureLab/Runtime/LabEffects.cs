using UnityEngine;

namespace Biobreach.CreatureLab
{
    // Один заранее выделенный пул для спрайтов и летящих снарядов.
    public sealed class LabEffects : MonoBehaviour
    {
        sealed class Item
        {
            public SpriteRenderer sprite;
            public Sprite[] frames, burst;
            public Vector3 velocity;
            public Collider target;
            public float age, damage, radius;
            public bool shot;
        }
        public Material material;
        public Camera viewer;
        public LabHealth player;
        readonly Item[] slots=new Item[80];
        readonly RaycastHit[] hits=new RaycastHit[32];
        void Awake()
        {
            for(int i=0;i<slots.Length;i++)
            {
                var go=new GameObject("FX "+i); go.transform.SetParent(transform,false);
                var sr=go.AddComponent<SpriteRenderer>(); sr.sharedMaterial=material; sr.enabled=false;
                slots[i]=new Item{sprite=sr};
            }
        }
        public void Clear()
        {
            foreach(var s in slots) if(s!=null) s.sprite.enabled=false;
        }
        Item Rent(Sprite[] frames,Vector3 pos,float scale)
        {
            if(frames==null || frames.Length==0) return null;
            foreach(var s in slots)
            {
                if(s.sprite.enabled) continue;
                s.frames=frames; s.age=0; s.shot=false; s.radius=0;
                var t=s.sprite.transform; t.position=pos; t.localScale=Vector3.one*scale;
                t.rotation=viewer.transform.rotation;
                s.sprite.sprite=frames[0]; s.sprite.enabled=true; return s;
            }
            return null;
        }
        public void Flash(Sprite[] frames,Vector3 pos,float scale) { Rent(frames,pos,scale); }
        public void Fire(SpecimenProfile p,Vector3 from,Vector3 dir,Collider target)
        {
            var s=Rent(p.flight,from,.76f); if(s==null)return;
            s.shot=true; s.radius=p.radius; s.burst=p.impact; s.velocity=dir.normalized*p.shotSpeed;
            s.damage=p.damage; s.target=target;
        }
        void Update()
        {
            float dt=Time.deltaTime;
            if(dt<=0) return;
            foreach(var s in slots)
            {
                if(!s.sprite.enabled)continue;
                s.age+=dt;
                int frame=(int)(s.age*16);
                if((!s.shot && frame>=s.frames.Length) || s.age>6f)
                { s.sprite.enabled=false; continue; }
                var t=s.sprite.transform; t.rotation=viewer.transform.rotation;
                s.sprite.sprite=s.frames[frame%s.frames.Length];
                if(!s.shot)continue;
                float length=s.velocity.magnitude*dt;
                Vector3 dir=s.velocity.normalized;
                int n=Physics.SphereCastNonAlloc(t.position,s.radius,dir,hits,length,~0,QueryTriggerInteraction.Ignore);
                Collider first=null; float nearest=float.MaxValue;
                for(int i=0;i<n;i++)
                {
                    var c=hits[i].collider;
                    if(c.GetComponentInParent<LabSpecimen>()!=null || hits[i].distance>=nearest)continue;
                    if(c==player.GetComponent<Collider>() && c!=s.target)continue;
                    first=c; nearest=hits[i].distance;
                }
                if(s.target && s.target.enabled && (s.target.bounds.ClosestPoint(t.position)-t.position).sqrMagnitude<=s.radius*s.radius)
                { first=s.target; nearest=0; }
                if(first!=null)
                {
                    if(first==s.target && first.gameObject==player.gameObject)player.TakeDamage(s.damage);
                    Vector3 pos=t.position+dir*nearest;
                    s.sprite.enabled=false; Flash(s.burst,pos,1.3f);
                }
                else t.position+=dir*length;
            }
        }
    }
}
