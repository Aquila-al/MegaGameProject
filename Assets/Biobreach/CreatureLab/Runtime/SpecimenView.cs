using UnityEngine;

namespace Biobreach.CreatureLab
{
    public sealed class SpecimenView : MonoBehaviour
    {
        public Animator rig;
        public Transform pivot;
        public Renderer[] meshes;
        public string[] keys;
        public AnimationClip[] clips;
        public TextMesh caption;
        public LineRenderer marker;
        public int skin;
        string playing;
        bool repeat;
        float start;
        AnimationClip clip;
        int hash;
        public void Skin(SpecimenProfile p,int index)
        {
            skin=0;
            foreach(var mesh in meshes)
            {
                var slots=mesh.sharedMaterials;
                for(int i=0;i<slots.Length;i++) slots[i]=p.skins[skin];
                mesh.sharedMaterials=slots;
            }
        }
        public void Play(string key,bool loop=false,float duration=0)
        {
            int index=System.Array.IndexOf(keys,key);
            if(index<0) { Debug.LogError(name+" missing "+key,this); return; }
            if(loop && playing==key && repeat) return;
            playing=key; repeat=loop; clip=clips[index]; start=Time.time;
            hash=Animator.StringToHash("Base Layer."+key);
            rig.speed=duration>0 ? clip.length/duration : 1f;
            rig.Play(hash,0,0);
        }
        public void ResetPose() { pivot.localRotation=Quaternion.identity; pivot.localPosition=Vector3.zero; playing=null; }
        void LateUpdate()
        {
            if(clip!=null && rig.enabled && !clip.isLooping && repeat &&
                rig.GetCurrentAnimatorStateInfo(0).normalizedTime>=1f)
            {
                float progress=rig.GetCurrentAnimatorStateInfo(0).normalizedTime;
                rig.Play(hash,0,Mathf.Repeat(progress,1f));
            }
            if(!repeat && clip!=null && clip.isLooping && (Time.time-start)*rig.speed>=clip.length)
            { rig.Play(hash,0,.998f); rig.speed=0; }
            if(caption && Camera.main) caption.transform.rotation=Camera.main.transform.rotation;
        }
        public void Signal(Vector3 from,Vector3 to,float radius,bool round)
        {
            marker.enabled=true;
            if(!round)
            {
                marker.positionCount=2; marker.SetPosition(0,from); marker.SetPosition(1,to); return;
            }
            marker.positionCount=41;
            for(int i=0;i<=40;i++)
                marker.SetPosition(i,from+Quaternion.Euler(0,i*9f,0)*Vector3.forward*radius);
        }
    }
}
