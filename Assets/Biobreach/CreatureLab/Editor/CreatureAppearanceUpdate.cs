using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Biobreach.CreatureLab.EditorTools
{
    public static class CreatureAppearanceUpdate
    {
        [MenuItem("BIOBREACH/Enemies/Apply Creature Update")]
        public static void Apply()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode)return;
            var scene=SceneManager.GetActiveScene();
            int count=0;
            foreach(var root in scene.GetRootGameObjects())
            foreach(var a in root.GetComponentsInChildren<LabSpecimen>(true))
            {
                if(!a.profile || !a.body || !a.view || !a.view.pivot || !a.view.caption ||
                   a.profile.skins==null || a.profile.skins.Length==0 || !a.profile.skins[0])continue;
                Undo.RecordObjects(new Object[]{a.view,a.body,a.view.pivot,a.view.caption.transform,a.profile},"Creature appearance");
                foreach(var mesh in a.view.meshes)Undo.RecordObject(mesh,"Creature material");
                a.profile.skins=new[]{a.profile.skins[0]};
                EditorUtility.SetDirty(a.profile);
                a.ApplyAppearance();
                count++;
            }
            if(count==0){Debug.LogWarning("Open CreatureLab.unity first.");return;}
            EditorSceneManager.MarkSceneDirty(scene);
            Debug.Log("Updated "+count+" creatures. Save the scene with Ctrl+S.");
        }
    }
}
