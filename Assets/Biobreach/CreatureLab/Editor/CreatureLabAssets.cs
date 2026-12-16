using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;
using Object=UnityEngine.Object;

namespace Biobreach.CreatureLab.EditorTools
{
    internal static class CreatureLabAssets
    {
        internal const string Root="Assets/Biobreach/CreatureLab";
        internal const string Art=Root+"/Art/";
        internal const string Output=Root+"/Generated/";
        internal static readonly string[] Ids={"Monster02","Monster03","Monster04","Monster05","Crawler"};
        internal static readonly string[] Names={"BRUTE","RAZOR","VENOM","WRAITH","PARASITE"};
        internal static readonly float[] Heights={2.55f,1.8f,1.95f,2.1f,.42f};
        static readonly string[] Common={"Idle","Idle_v02","Walk","Run","Attack01","Attack02","Attack03","GetHit","Stunned","Die"};
        internal static string ModelPath(int i)=>Art+Ids[i]+"/"+Ids[i]+".fbx";
        internal static string[] Keys(int i)
        {
            if(i==4)return new[]{"Idle","Walk","Run","Attack","AttackJump"};
            return i==0?Common:Common.Concat(new[]{"Shoot"}).ToArray();
        }
        internal static AnimationClip[] ReadClips(int i)
        {
            string path=ModelPath(i);
            var all=AssetDatabase.LoadAllAssetsAtPath(path).OfType<AnimationClip>()
                .Where(c=>!c.name.StartsWith("__") && c.length>.001f).ToArray();
            return Keys(i).Select(key=>{
                var clip=all.FirstOrDefault(c=>c.name==key || c.name.EndsWith("|"+key,StringComparison.OrdinalIgnoreCase)
                    || c.name.EndsWith("_"+key,StringComparison.OrdinalIgnoreCase));
                if(!clip || clip.legacy)throw new InvalidOperationException(path+" / missing Generic clip "+key+
                    ". Imported: "+string.Join(", ",all.Select(c=>c.name)));
                return clip;
            }).ToArray();
        }
        internal static void Prepare()
        {
            Directory.CreateDirectory(Output);
            Directory.CreateDirectory("Assets/Biobreach/Scenes");
            AssetDatabase.Refresh();
            for(int i=0;i<5;i++)
            {
                var imp=AssetImporter.GetAtPath(ModelPath(i)) as ModelImporter;
                if(!imp)throw new FileNotFoundException(ModelPath(i));
                if(imp.animationType!=ModelImporterAnimationType.Generic || !imp.importAnimation)
                {
                    imp.animationType=ModelImporterAnimationType.Generic;
                    imp.importAnimation=true; imp.SaveAndReimport();
                }
                var clips=ReadClips(i);
                Debug.Log(Ids[i]+" | "+string.Join(" / ",clips.Select(c=>c.name)));
            }
            foreach(string path in Directory.GetFiles(Art+"FX","*.png",SearchOption.AllDirectories))
            {
                var imp=AssetImporter.GetAtPath(path.Replace('\\','/')) as TextureImporter;
                if(!imp)throw new FileNotFoundException(path);
                if(imp.textureType==TextureImporterType.Sprite && imp.spritePixelsPerUnit==32 && imp.filterMode==FilterMode.Point) continue;
                imp.textureType=TextureImporterType.Sprite; imp.spriteImportMode=SpriteImportMode.Single;
                imp.spritePixelsPerUnit=32;
                imp.mipmapEnabled=false; imp.alphaIsTransparency=true; imp.filterMode=FilterMode.Point;
                imp.textureCompression=TextureImporterCompression.Uncompressed;
                imp.SaveAndReimport();
            }
        }
        static Sprite[] Frames(string effect)
        {
            var frames=Directory.GetFiles(Art+"FX/"+effect,"*.png").OrderBy(p=>p,StringComparer.Ordinal)
                .Select(p=>AssetDatabase.LoadAssetAtPath<Sprite>(p.Replace('\\','/'))).ToArray();
            if(frames.Length==0 || frames.Any(s=>!s))throw new InvalidOperationException("Sprite import: "+effect);
            return frames;
        }
        internal static Material Mat(string id,Color color,string shader="Standard",Texture tex=null)
        {
            string path=Output+id+".mat";
            var m=AssetDatabase.LoadAssetAtPath<Material>(path);
            if(m)return m;
            var sh=Shader.Find(shader);
            if(!sh)throw new InvalidOperationException("Shader missing: "+shader);
            m=new Material(sh); m.color=color;
            if(tex)m.mainTexture=tex;
            if(m.HasProperty("_Glossiness"))m.SetFloat("_Glossiness",.15f);
            AssetDatabase.CreateAsset(m,path);return m;
        }
        internal static SpecimenProfile Profile(int i)
        {
            string path=Output+Ids[i]+".asset";
            var p=AssetDatabase.LoadAssetAtPath<SpecimenProfile>(path);
            if(p)return p;
            p=ScriptableObject.CreateInstance<SpecimenProfile>();
            p.style=(Style)i;
            p.hp=new float[]{180,60,90,130,20}[i];
            p.damage=new float[]{28,15,20,10,7}[i];
            p.speed=new float[]{3,5,3.8f,3.4f,7.6f}[i];
            p.range=new float[]{2.4f,1.65f,10,12,4.2f}[i];
            p.warning=new float[]{1f,.6f,.8f,1f,.4f}[i];
            p.recovery=new float[]{1.1f,.85f,1.25f,1.5f,.8f}[i];
            p.radius=new float[]{3.1f,2.25f,.2f,.2f,1.25f}[i];
            p.shotSpeed=i==3?8:7;
            p.contact=i==4 ? .36f:.48f;
            p.cast=Frames(new[]{"Heavy Hit","Triple Claw","Poison Cloud","Charge Up","Landing Dust"}[i]);
            p.impact=Frames(new[]{"Shockwave","Triple Claw","Poison Hit","Plasma Blast","Small Pop"}[i]);
            if(p.Ranged)p.flight=Frames(i==2?"Poison Cloud":"Plasma Orb");
            p.skins=new Material[i==4?1:3];
            for(int k=0;k<p.skins.Length;k++)
            {
                var tex=AssetDatabase.LoadAssetAtPath<Texture2D>(Art+Ids[i]+"/Skin"+k+".png");
                if(!tex)throw new FileNotFoundException(Ids[i]+" skin "+k);
                p.skins[k]=Mat(Ids[i]+"Skin"+k,Color.white,"Standard",tex);
            }
            AssetDatabase.CreateAsset(p,path);return p;
        }
        internal static void BindRig(int i,SpecimenView view,SpecimenProfile profile)
        {
            var prefab=AssetDatabase.LoadAssetAtPath<GameObject>(ModelPath(i));
            var go=Object.Instantiate(prefab,view.pivot,false);
            go.name=Ids[i]+" model";
            var t=go.transform; t.localPosition=Vector3.zero;
            view.meshes=go.GetComponentsInChildren<Renderer>(true);
            if(view.meshes.Length==0) throw new InvalidOperationException("Empty mesh: "+Ids[i]);
            var bounds=view.meshes[0].bounds;
            foreach(var r in view.meshes)bounds.Encapsulate(r.bounds);
            if(bounds.size.y<.001f)throw new InvalidOperationException("Zero height: "+Ids[i]);
            float scale=Heights[i]/bounds.size.y;
            Vector3 foot=new Vector3(bounds.center.x,bounds.min.y,bounds.center.z);
            Vector3 localFoot=t.parent.InverseTransformPoint(foot);
            t.localScale*=scale; t.localPosition=-localFoot*scale;
            foreach(var c in go.GetComponentsInChildren<Collider>(true))c.enabled=false;
            view.Skin(profile,0);
            view.rig=go.GetComponent<Animator>();
            if(!view.rig)view.rig=go.AddComponent<Animator>();
            if(!view.rig.avatar)view.rig.avatar=AssetDatabase.LoadAllAssetsAtPath(ModelPath(i)).OfType<Avatar>().FirstOrDefault(a=>a.isValid);
            view.keys=Keys(i); view.clips=ReadClips(i);
            string path=Output+Ids[i]+".controller";
            var controller=AssetDatabase.LoadAssetAtPath<AnimatorController>(path);
            if(!controller)
            {
                controller=AnimatorController.CreateAnimatorControllerAtPath(path);
                var machine=controller.layers[0].stateMachine;
                for(int k=0;k<view.keys.Length;k++)
                {
                    var state=machine.AddState(view.keys[k],new Vector3(250+240*(k/6),k%6*62,0));
                    state.motion=view.clips[k]; if(k==0)machine.defaultState=state;
                }
                EditorUtility.SetDirty(controller);
            }
            view.rig.runtimeAnimatorController=controller;
            view.rig.applyRootMotion=false; view.rig.cullingMode=AnimatorCullingMode.AlwaysAnimate;
        }
    }
}
