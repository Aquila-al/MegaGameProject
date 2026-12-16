using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Biobreach.EditorTools
{
    // Обновляет только старые подписи, без пересоздания сцены и HUD.
    public static class MovementControlLabels
    {
        private const string HudPath = "Assets/Biobreach/Prefabs/Player/PlayerHUD.prefab";
        private const string NewControls = "WASD MOVE / AUTO RUN   ALT WALK   SPACE JUMP   SHIFT DASH   CTRL SLIDE   T RESET   R RELOAD";

        [MenuItem("BIOBREACH/Movement/Update Control Labels")]
        public static void Apply()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            Scene scene = SceneManager.GetActiveScene();
            if (!scene.IsValid() || !scene.isLoaded) return;
            int changed = 0;
            foreach (var root in scene.GetRootGameObjects())
                changed += UpdateLabels(root, true);
            if (changed > 0) EditorSceneManager.MarkSceneDirty(scene);

            if (AssetDatabase.LoadAssetAtPath<GameObject>(HudPath) != null)
            {
                GameObject prefab = PrefabUtility.LoadPrefabContents(HudPath);
                try
                {
                    if (UpdateLabels(prefab, false) > 0)
                    {
                        PrefabUtility.SaveAsPrefabAsset(prefab, HudPath);
                        AssetDatabase.SaveAssets();
                    }
                }
                finally { PrefabUtility.UnloadPrefabContents(prefab); }
            }

            Debug.Log("BIOBREACH: control labels updated. Scene changes: " + changed + ". Save scene (Ctrl+S).");
        }

        static int UpdateLabels(GameObject root, bool sceneObject)
        {
            int changed = 0;
            foreach (var label in root.GetComponentsInChildren<Text>(true))
            {
                if (label.name != "Controls" || !label.text.Contains("Q DASH")) continue;
                if (sceneObject) Undo.RecordObject(label, "Update movement controls");
                label.text = NewControls;
                EditorUtility.SetDirty(label);
                if (sceneObject) PrefabUtility.RecordPrefabInstancePropertyModifications(label);
                changed++;
            }
            foreach (var sign in root.GetComponentsInChildren<TextMesh>(true))
            {
                if (!sign.text.Contains("SHIFT / Q")) continue;
                if (sceneObject) Undo.RecordObject(sign, "Update movement sign");
                sign.text = sign.text.Replace("SHIFT / Q", "AUTO RUN / SHIFT DASH");
                EditorUtility.SetDirty(sign);
                if (sceneObject) PrefabUtility.RecordPrefabInstancePropertyModifications(sign);
                changed++;
            }
            return changed;
        }
    }
}
