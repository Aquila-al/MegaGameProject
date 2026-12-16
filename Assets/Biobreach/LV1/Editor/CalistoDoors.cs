using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
namespace Biobreach.LV1.EditorTools
{
    public static class CalistoDoors
    {
        [MenuItem("BIOBREACH/LV1/Fix CALISTO doors")]
        public static void Fix()
        {
            var level=Object.FindObjectOfType<LevelInstaller>();
            if(!level || EditorApplication.isPlayingOrWillChangePlaymode)
            {Debug.LogWarning("Open LV1.unity outside Play Mode.");return;}
            Undo.RegisterFullObjectHierarchyUndo(level.terrain.gameObject,"CALISTO");
            foreach(var d in level.doors)Undo.RegisterFullObjectHierarchyUndo(d,"CALISTO");
            GateFit.Apply(level);
            EditorSceneManager.MarkSceneDirty(level.gameObject.scene);
            Debug.Log("CALISTO doors updated. Save with Ctrl+S.");
        }
    }
}
