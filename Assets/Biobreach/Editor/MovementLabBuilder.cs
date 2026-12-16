using System;
using System.IO;
using System.Linq;
using Biobreach.Player;
using Biobreach.UI;
using Biobreach.Weapons;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Biobreach.EditorTools
{
    // Одноразовый инструмент. Ничего не выполняет автоматически при импорте или запуске.
    public static class MovementLabBuilder
    {
        const string Root = "Assets/Biobreach";
        const string ScenePath = Root + "/Scenes/MovementLab.unity";
        const string PlayerPath = Root + "/Prefabs/Player/Player.prefab";
        const string HudPath = Root + "/Prefabs/Player/PlayerHUD.prefab";
        const string ConfigPath = Root + "/Data/AdvancedMovement.asset";

        [MenuItem("BIOBREACH/Movement/Build Movement Lab From Open Scene")]
        public static void Build()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            Scene source = SceneManager.GetActiveScene();
            if (string.IsNullOrEmpty(source.path))
            { Debug.LogError("Save the working player scene first."); return; }
            if (File.Exists(ScenePath))
            { Debug.LogWarning("MovementLab already exists. Open it; no scene was overwritten."); return; }
            var players = source.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<PlayerMovement>(true)).ToArray();
            if (players.Length != 1)
            { Debug.LogError("Open the working Update1 scene with exactly one PlayerMovement."); return; }
            PlayerMovement sourcePlayer = players[0];
            var sourceWeapon = sourcePlayer.GetComponentInChildren<WeaponController>(true);
            var sourceCamera = sourcePlayer.GetComponentInChildren<Camera>(true);
            if (sourceWeapon == null || sourceCamera == null || sourcePlayer.GetComponent<CharacterController>() == null)
            { Debug.LogError("Working player must have WeaponController, Camera and CharacterController."); return; }
            if (!EditorUtility.DisplayDialog("BIOBREACH", "Save working player and HUD, update Player.prefab, and create a NEW MovementLab scene? Existing scene geometry will not be changed. The obsolete PlayerWeaponTestSceneBuilder script will be removed after successful save.", "Build", "Cancel")) return;
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            try
            {
                EnsureFolders();
                var config = AssetDatabase.LoadAssetAtPath<PlayerMovementConfig>(ConfigPath);
                if (config == null)
                {
                    config = ScriptableObject.CreateInstance<PlayerMovementConfig>();
                    AssetDatabase.CreateAsset(config, ConfigPath);
                }
                ConfigurePlayer(sourcePlayer, config);
                RepairSourceHud(source, sourceWeapon);
                EditorSceneManager.MarkSceneDirty(source);
                if (!EditorSceneManager.SaveScene(source)) throw new IOException("Unable to save source scene.");

                var clone = UnityEngine.Object.Instantiate(sourcePlayer.gameObject);
                clone.name = "Player";
                try
                {
                    if (PrefabUtility.IsPartOfPrefabInstance(clone))
                        PrefabUtility.UnpackPrefabInstance(clone, PrefabUnpackMode.OutermostRoot, InteractionMode.AutomatedAction);
                    // HUD is a separate prefab; do not copy any old world/screen-space UI.
                    foreach (var canvas in clone.GetComponentsInChildren<Canvas>(true))
                        UnityEngine.Object.DestroyImmediate(canvas.gameObject);
                    clone.transform.SetParent(null); clone.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
                    if (PrefabUtility.SaveAsPrefabAsset(clone, PlayerPath) == null)
                        throw new IOException("Unable to save Player prefab.");
                }
                finally { UnityEngine.Object.DestroyImmediate(clone); }

                Scene lab = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                MovementLabGeometry.Build();
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PlayerPath);
                var player = (GameObject)PrefabUtility.InstantiatePrefab(prefab, lab);
                player.transform.SetPositionAndRotation(new Vector3(0, 0.08f, -23), Quaternion.identity);
                var movement = player.GetComponent<PlayerMovement>();
                movement.EnableTrainingReset();
                PrefabUtility.RecordPrefabInstancePropertyModifications(movement);
                var weapon = player.GetComponentInChildren<WeaponController>(true);
                var hudPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(HudPath);
                if (hudPrefab == null)
                {
                    var hud = CreateHud();
                    try
                    {
                        if (PrefabUtility.SaveAsPrefabAsset(hud, HudPath) == null) throw new IOException("Unable to save HUD prefab.");
                    }
                    finally { UnityEngine.Object.DestroyImmediate(hud); }
                    hudPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(HudPath);
                }
                var hudInstance = (GameObject)PrefabUtility.InstantiatePrefab(hudPrefab, lab);
                var ammo = hudInstance.GetComponentInChildren<AmmoHUD>();
                ammo.Configure(weapon);
                PrefabUtility.RecordPrefabInstancePropertyModifications(ammo);
                var status = hudInstance.GetComponentInChildren<MovementHUD>();
                status.Configure(movement);
                PrefabUtility.RecordPrefabInstancePropertyModifications(status);
                EditorSceneManager.MarkSceneDirty(lab);
                if (!EditorSceneManager.SaveScene(lab, ScenePath)) throw new IOException("Unable to save MovementLab.");
                AssetDatabase.SaveAssets();
                Selection.activeGameObject = player;
                const string oldBuilder = Root + "/Editor/PlayerWeaponTestSceneBuilder.cs";
                if (File.Exists(oldBuilder) && !AssetDatabase.DeleteAsset(oldBuilder))
                    Debug.LogWarning("Old builder could not be deleted. Delete PlayerWeaponTestSceneBuilder.cs manually in the Project window.");
                Debug.Log("BIOBREACH Movement Lab saved. You may now remove the two MovementLab editor scripts; scenes and prefabs are persistent.");
            }
            catch (Exception ex) { Debug.LogException(ex); }
        }

        static void ConfigurePlayer(PlayerMovement movement, PlayerMovementConfig config)
        {
            var player = movement.gameObject;
            var input = player.GetComponent<PlayerInputReader>();
            movement.Configure(input); movement.ConfigureMovement(config);
            PrefabUtility.RecordPrefabInstancePropertyModifications(movement);
            EditorUtility.SetDirty(movement);
            var camera = player.GetComponentInChildren<Camera>(true);
            if (camera.GetComponent<MovementCameraEffects>() == null)
                camera.gameObject.AddComponent<MovementCameraEffects>();
            var weapon = player.GetComponentInChildren<WeaponController>(true);
            weapon.transform.localPosition = new Vector3(0.15f, -0.16f, 0.28f);
            var line = weapon.GetComponent<LineRenderer>();
            if (line == null) line = weapon.gameObject.AddComponent<LineRenderer>();
            const string tracerPath = Root + "/Materials/MovementLab/ShotTracer.mat";
            var mat = AssetDatabase.LoadAssetAtPath<Material>(tracerPath);
            if (mat == null)
            {
                Shader shader = Shader.Find("Sprites/Default") ?? Shader.Find("Unlit/Color");
                if (shader == null) throw new InvalidOperationException("Tracer shader not found.");
                mat = new Material(shader); mat.color = Color.white;
                AssetDatabase.CreateAsset(mat, tracerPath);
            }
            // Preserve a previously assigned persistent custom material.
            if (line.sharedMaterial == null || !EditorUtility.IsPersistent(line.sharedMaterial))
                line.sharedMaterial = mat;
            var tracer = weapon.GetComponent<ShotTracer>();
            if (tracer == null) tracer = weapon.gameObject.AddComponent<ShotTracer>();
            tracer.Configure(line);
            foreach (var obj in new UnityEngine.Object[] {weapon.transform, line, tracer})
            { EditorUtility.SetDirty(obj); PrefabUtility.RecordPrefabInstancePropertyModifications(obj); }
        }

        static void RepairSourceHud(Scene scene, WeaponController weapon)
        {
            var labels = scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<Text>(true));
            var ammoLabel = labels.FirstOrDefault(t => t.name == "Ammo Text" || t.GetComponent<AmmoHUD>() != null);
            if (ammoLabel == null)
            {
                Debug.LogWarning("No existing Ammo Text found in source scene. New lab HUD will still be created.");
                return;
            }
            var hud = ammoLabel.GetComponent<AmmoHUD>();
            if (hud == null) hud = ammoLabel.gameObject.AddComponent<AmmoHUD>();
            hud.Configure(weapon);
            EditorUtility.SetDirty(hud);
            PrefabUtility.RecordPrefabInstancePropertyModifications(hud);
        }

        static GameObject CreateHud()
        {
            var canvas = new GameObject("PlayerHUD", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvas.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvas.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;
            Text ammo = Label(canvas.transform, "Ammo Text", "AMMO -- / --", new Vector2(1,1),
                new Vector2(-32,-28), new Vector2(400,60), 30, TextAnchor.UpperRight);
            ammo.gameObject.AddComponent<AmmoHUD>();
            Text movement = Label(canvas.transform, "Movement Text", "", new Vector2(0,1),
                new Vector2(32,-28), new Vector2(590,100), 25, TextAnchor.UpperLeft);
            movement.gameObject.AddComponent<MovementHUD>();
            Label(canvas.transform, "Crosshair", "+", new Vector2(.5f,.5f), Vector2.zero,
                new Vector2(44,44), 24, TextAnchor.MiddleCenter);
            Label(canvas.transform, "Controls", "WASD MOVE   SHIFT SPRINT   SPACE JUMP   Q DASH   CTRL SLIDE   T RESET   R RELOAD",
                new Vector2(.5f,0), new Vector2(0,18), new Vector2(1550,42), 21, TextAnchor.MiddleCenter);
            return canvas;
        }

        static Text Label(Transform parent, string name, string content, Vector2 anchor, Vector2 pos,
            Vector2 size, int fontSize, TextAnchor align)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Text));
            go.transform.SetParent(parent,false);
            var rect = go.GetComponent<RectTransform>();
            rect.anchorMin = rect.anchorMax = rect.pivot = anchor;
            rect.anchoredPosition = pos; rect.sizeDelta = size;
            var text = go.GetComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.text = content; text.fontSize = fontSize;
            text.alignment = align; text.color = Color.white; text.raycastTarget = false;
            var outline = go.AddComponent<Outline>(); outline.effectColor = new Color(0,0,0,0.8f);
            return text;
        }

        static void EnsureFolders()
        {
            foreach (string path in new[] {"/Scenes", "/Data", "/Materials", "/Materials/MovementLab", "/Prefabs", "/Prefabs/Player"})
            {
                string full = Root + path;
                if (!AssetDatabase.IsValidFolder(full))
                    AssetDatabase.CreateFolder(Path.GetDirectoryName(full).Replace('\\','/'), Path.GetFileName(full));
            }
        }
    }
}
