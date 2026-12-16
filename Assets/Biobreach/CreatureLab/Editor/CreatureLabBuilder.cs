using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Biobreach.Player;
using Biobreach.UI;
using Biobreach.Weapons;
using Object=UnityEngine.Object;
using static Biobreach.CreatureLab.EditorTools.CreatureLabAssets;

namespace Biobreach.CreatureLab.EditorTools
{
    public static class CreatureLabBuilder
    {
        const string ScenePath="Assets/Biobreach/Scenes/CreatureLab.unity";
        const string PlayerDir="Assets/Biobreach/Prefabs/Player/";
        [MenuItem("BIOBREACH/Enemies/Build Creature Lab")]
        public static void Build()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode)return;
            if(File.Exists(ScenePath)) { Debug.LogWarning("Already saved: "+ScenePath);return; }
            var player=AssetDatabase.LoadAssetAtPath<GameObject>(PlayerDir+"Player.prefab");
            var hud=AssetDatabase.LoadAssetAtPath<GameObject>(PlayerDir+"PlayerHUD.prefab");
            if(!player || !player.GetComponent<PlayerMovement>() || !player.GetComponent<CharacterController>()
                || !player.GetComponentInChildren<Camera>() || !player.GetComponentInChildren<WeaponController>())
            { Debug.LogError("Check MovementLab prefab: "+PlayerDir+"Player.prefab");return; }
            if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
            Prepare();
            var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
            var root=new GameObject("Arena").transform;
            var floor=Mat("Floor",new Color(.095f,.13f,.15f));
            var wall=Mat("Walls",new Color(.2f,.25f,.28f));
            var lightStrip=Mat("Strip",new Color(.31f,.8f,.83f),"Unlit/Color");
            var orange=Mat("Warning",new Color(1,.35f,.08f),"Sprites/Default");
            var dummyMat=Mat("Target",new Color(.32f,.46f,.48f));
            Box(root,"Floor",0,-.5f,1,48,1,38,floor);
            for(int s=-1;s<=1;s+=2)
            {
                Box(root,"Barrier",s*24,3,1,1,6,38,wall);
                Box(root,"Backstop",0,3,1+s*19,48,6,1,wall);
                Box(root,"Light",0,4.9f,1+s*18.47f,47,.08f,.04f,lightStrip,false);
            }
            for(int x=-22;x<=22;x+=2)Box(root,"Floor grid",x,.004f,1,.022f,.005f,37,wall,false);
            for(int z=-16;z<=18;z+=2)Box(root,"Floor grid",0,.005f,z,47,.005f,.022f,wall,false);
            RenderSettings.ambientMode=UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight=new Color(.69f,.70f,.74f); RenderSettings.fog=false;
            var sun=new GameObject("Lab light").AddComponent<Light>();
            sun.type=LightType.Directional; sun.intensity=1.05f; sun.transform.rotation=Quaternion.Euler(46,-26,0);
            var go=(GameObject)PrefabUtility.InstantiatePrefab(player,scene);
            go.transform.SetPositionAndRotation(new Vector3(0,.06f,-10),Quaternion.identity);
            PrefabUtility.RecordPrefabInstancePropertyModifications(go.transform);
            var movement=go.GetComponent<PlayerMovement>(); movement.EnableTrainingReset();
            PrefabUtility.RecordPrefabInstancePropertyModifications(movement);
            if(hud)
            {
                var canvas=(GameObject)PrefabUtility.InstantiatePrefab(hud,scene);
                var ammo=canvas.GetComponentInChildren<AmmoHUD>(true);
                if(ammo) { ammo.Configure(go.GetComponentInChildren<WeaponController>()); PrefabUtility.RecordPrefabInstancePropertyModifications(ammo); }
                var text=canvas.GetComponentInChildren<MovementHUD>(true);
                if(text){text.Configure(movement); PrefabUtility.RecordPrefabInstancePropertyModifications(text);}
            }
            var session=new GameObject("Creature Lab").AddComponent<LabSession>();
            session.player=go.AddComponent<LabHealth>(); session.playerBody=go.GetComponent<CharacterController>();
            session.effects=session.gameObject.AddComponent<LabEffects>();
            session.effects.viewer=go.GetComponentInChildren<Camera>(); session.effects.player=session.player;
            session.effects.material=Mat("Sprite",Color.white,"Sprites/Default");
            session.actors=new LabSpecimen[5];
            for(int i=0;i<5;i++)
            {
                var profile=Profile(i);
                float x=(i-2)*8;
                var group=new GameObject((i+1)+" - "+Names[i]).transform;
                var paint=Mat("Stripe"+i,new[]{new Color(1,.52f,.2f),new Color(.97f,.25f,.44f),
                    new Color(.37f,.95f,.48f),new Color(.52f,.65f,1),new Color(1,.85f,.36f)}[i],"Unlit/Color");
                for(int side=-1;side<=1;side+=2)
                    Box(group,"Track",x+side*3.6f,.01f,7,.065f,.01f,20,paint,false);
                Box(group,"Entry",x,.01f,-3,7.25f,.01f,.09f,paint,false);
                var dummy=GameObject.CreatePrimitive(PrimitiveType.Capsule);
                dummy.name="DEMO target"; dummy.transform.SetParent(group,false);
                dummy.transform.localScale=new Vector3(.65f,.78f,.65f);dummy.transform.position=new Vector3(x,.78f,0);
                dummy.GetComponent<Renderer>().sharedMaterial=dummyMat;
                var unit=new GameObject((i+1)+" "+Names[i]);unit.transform.SetParent(group,false);
                unit.transform.SetPositionAndRotation(new Vector3(x,.04f,profile.range+3.1f),Quaternion.Euler(0,180,0));
                var actor=unit.AddComponent<LabSpecimen>(); session.actors[i]=actor;
                actor.session=session; actor.index=i; actor.profile=profile; actor.dummy=dummy.GetComponent<Collider>();
                var body=unit.AddComponent<CharacterController>(); actor.body=body;
                body.stepOffset=0; body.radius=i==4 ? .18f:i==0 ? .58f:.375f;
                body.height=Heights[i]; body.center=Vector3.up*body.height*.5f;
                body.skinWidth=i==4 ? .019f:.04f; body.minMoveDistance=0;
                var view=unit.AddComponent<SpecimenView>();actor.view=view;
                view.pivot=new GameObject("Visual pivot").transform;view.pivot.SetParent(unit.transform,false);
                BindRig(i,view,profile);
                view.marker=new GameObject("Warning").AddComponent<LineRenderer>();
                view.marker.transform.SetParent(unit.transform,false);view.marker.useWorldSpace=true;
                view.marker.sharedMaterial=orange;view.marker.startWidth=view.marker.endWidth=.06f;view.marker.enabled=false;
                var caption=new GameObject("Status").AddComponent<TextMesh>();view.caption=caption;
                caption.transform.SetParent(unit.transform,false); caption.transform.localPosition=Vector3.up*(body.height+.52f);
                caption.font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                caption.GetComponent<Renderer>().sharedMaterial=caption.font.material;
                caption.fontSize=64;caption.characterSize=.052f;caption.anchor=TextAnchor.MiddleCenter;
                caption.alignment=TextAlignment.Center;caption.text=unit.name;
            }
            EditorSceneManager.MarkSceneDirty(scene);
            if(!EditorSceneManager.SaveScene(scene,ScenePath))throw new IOException(ScenePath);
            AssetDatabase.SaveAssets();
            Debug.Log("BIOBREACH: saved "+ScenePath);
        }
        static void Box(Transform root,string name,float x,float y,float z,float w,float h,float d,Material m,bool solid=true)
        {
            var go=GameObject.CreatePrimitive(PrimitiveType.Cube);go.name=name;go.transform.SetParent(root,false);
            go.transform.position=new Vector3(x,y,z);go.transform.localScale=new Vector3(w,h,d);
            go.GetComponent<Renderer>().sharedMaterial=m;
            if(!solid) Object.DestroyImmediate(go.GetComponent<Collider>());
        }
    }
}
