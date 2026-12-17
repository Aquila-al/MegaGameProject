using System;
using System.IO;
using Biobreach.CreatureLab;
using Biobreach.Player;
using Biobreach.Weapons;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using Zenject;

namespace Biobreach.LV1.EditorTools
{
    public static class LevelBuild
    {
        const string PathToLevel="Assets/Biobreach/Scenes/LV1.unity";
        [MenuItem("BIOBREACH/LV1/Verify level")]
        public static void Verify()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode)
                throw new InvalidOperationException("Exit Play Mode first.");
            if(!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
            var scene=EditorSceneManager.OpenScene(PathToLevel);
            var map=UnityEngine.Object.FindObjectOfType<LevelInstaller>();
            if(!map || !map.GetComponent<SceneContext>() || !map.GetComponent<LevelHud>() ||
                !map.world || !map.world.playerBody || !map.world.player || !map.world.effects ||
                !map.terrain || map.targets.Length!=6 || map.doors.Length!=5 || map.world.actors.Length!=5 ||
                map.paint.Length!=5 || map.audioClips.Length!=3)throw new Exception("Invalid LV1 references");
            if(map.blaster==null || map.blaster.Length!=3 || !map.atlas || !map.crate || !map.crateAtlas)
                throw new Exception("Missing weapon or environment assets. Check Git LFS.");
            foreach(var gun in map.blaster)if(!gun)throw new Exception("Missing weapon model");
            foreach(string clip in new[]{"calisto","collect","dash","fault","gate","hit","lock","step"})
                if(!Resources.Load<AudioClip>("CalistoSound/"+clip))throw new Exception("Missing CalistoSound/"+clip);
            var weapon=map.world.playerBody.GetComponentInChildren<WeaponController>(true);
            if(!weapon || !weapon.transform.Find("Blaster Model") ||
                !map.world.playerBody.GetComponent<PlayerMovement>() || !map.world.playerBody.GetComponent<PlayerInputReader>())
                throw new Exception("Player prefab is incompatible");
            foreach(var obj in map.targets)if(!obj || !obj.GetComponentInChildren<BoxCollider>())throw new Exception("Broken target");
            foreach(var obj in map.doors)if(!obj)throw new Exception("Broken gate");
            foreach(var obj in map.paint)if(!obj)throw new Exception("Missing material");
            foreach(var obj in map.audioClips)if(!obj)throw new Exception("Missing OGG. Check Git LFS.");
            foreach(var root in scene.GetRootGameObjects())
                foreach(var t in root.GetComponentsInChildren<Transform>(true))
                    if(GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject)>0)
                        throw new Exception("Missing script on "+t.name);
            foreach(var a in map.world.actors)
            {
                if(!a || a.gameObject.activeSelf || !a.body || !a.profile || !a.view || !a.view.rig.runtimeAnimatorController)
                    throw new Exception("Invalid template");
                foreach(var c in a.view.clips)if(!c)throw new Exception("Missing animation. Check Git LFS.");
                foreach(var r in a.view.meshes)if(!r || !r.sharedMaterial || !r.sharedMaterial.mainTexture)
                    throw new Exception("Missing skin. Check Git LFS.");
            }
            var bag=new Inventory();bag.Reset(0);
            if(bag.Select(1) || !bag.Fire() || !bag.Reload())throw new Exception("Starting equipment");
            bag.Advance(3);
            if(bag.Current.Loaded!=12 || bag.Current.Reserve!=71)throw new Exception("Magazine transfer");
            bag.Unlock(1);bag.Unlock(2);
            if(bag.Current.Rays!=9 || !bag.Select(1) || bag.Current.Size!=32)throw new Exception("Equipment change");
            CalistoChecks.Check();
            Debug.Log("LV1 verification passed");
        }

        public static void Windows()
        {
            if(!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Standalone, BuildTarget.StandaloneWindows64))
                throw new Exception("Windows x64 build support is unavailable.");
            Verify();
            Directory.CreateDirectory("Build/LV1");
            var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions{
                scenes=new[]{PathToLevel},locationPathName="Build/LV1/BIOBREACH.exe",
                target=BuildTarget.StandaloneWindows64,options=BuildOptions.None});
            if(report.summary.result!=BuildResult.Succeeded)throw new Exception("LV1 build failed: "+report.summary.result);
        }
    }
}
