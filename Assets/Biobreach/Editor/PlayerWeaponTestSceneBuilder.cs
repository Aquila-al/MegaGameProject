using System.IO;
using Biobreach.Player;
using Biobreach.Weapons;
using Biobreach.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Biobreach.EditorTools
{
    // Одноразово создает тестовую сцену и сохраняет префаб игрока.
    public static class PlayerWeaponTestSceneBuilder
    {
        private const string Root = "Assets/Biobreach";
        private const string ScenePath = Root + "/Scenes/PlayerWeaponTest.unity";
        private const string ConfigPath = Root + "/Data/PistolConfig.asset";
        private const string PlayerPrefabPath = Root + "/Prefabs/Player/Player.prefab";
        private const string BlasterPath =
            "Assets/ThirdParty/Weapons/kenney_blaster-kit_2.1/Models/FBX format/blaster-a.fbx";

        [MenuItem("BIOBREACH/Create Player And Weapon Test Scene")]
        public static void Build()
        {
            if (File.Exists(ScenePath) &&
                !EditorUtility.DisplayDialog(
                    "BIOBREACH",
                    "PlayerWeaponTest scene already exists. Replace it?",
                    "Replace", "Cancel"))
                return;

            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                return;

            CreateFolders();
            WeaponConfig config = LoadOrCreateConfig();

            Scene scene = EditorSceneManager.NewScene(
                NewSceneSetup.EmptyScene, NewSceneMode.Single);

            CreateMaterial("TestFloor", new Color(0.12f, 0.15f, 0.18f));
            CreateMaterial("TestWall", new Color(0.20f, 0.25f, 0.29f));
            CreateMaterial("TestTarget", new Color(0.75f, 0.18f, 0.12f));
            CreateMaterial("WeaponDark", new Color(0.08f, 0.10f, 0.12f));
            CreateMaterial("WeaponAccent", new Color(0.08f, 0.55f, 0.52f));

            BuildTestRoom();
            WeaponController weapon = BuildPlayer(config);
            BuildTargets();

            BuildHud(weapon);
            BuildLighting();

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log("BIOBREACH: PlayerWeaponTest scene created at " + ScenePath);
            EditorUtility.DisplayDialog(
                "BIOBREACH",
                "Test scene created. Press Play to test movement, aiming, shooting and reload.",
                "OK");
        }

        private static void CreateFolders()
        {
            EnsureFolder("Assets", "Biobreach");
            EnsureFolder(Root, "Scenes");
            EnsureFolder(Root, "Data");
            EnsureFolder(Root, "Materials");
            EnsureFolder(Root, "Prefabs");
            EnsureFolder(Root + "/Prefabs", "Player");
            EnsureFolder(Root + "/Scripts", "Player");
            EnsureFolder(Root + "/Scripts", "Weapons");
            EnsureFolder(Root + "/Scripts", "UI");
            EnsureFolder(Root, "Editor");
        }

        private static void EnsureFolder(string parent, string child)
        {
            string path = parent + "/" + child;
            if (!AssetDatabase.IsValidFolder(path))
                AssetDatabase.CreateFolder(parent, child);
        }

        private static WeaponConfig LoadOrCreateConfig()
        {
            WeaponConfig config = AssetDatabase.LoadAssetAtPath<WeaponConfig>(ConfigPath);
            if (config != null)
                return config;

            config = ScriptableObject.CreateInstance<WeaponConfig>();
            AssetDatabase.CreateAsset(config, ConfigPath);
            AssetDatabase.SaveAssets();
            return config;
        }

        private static void BuildTestRoom()
        {
            Material floor = LoadMaterial("TestFloor");
            Material wall = LoadMaterial("TestWall");

            CreateCube("Floor", new Vector3(0f, -0.5f, 5f),
                new Vector3(24f, 1f, 30f), floor);

            CreateCube("North Wall", new Vector3(0f, 2f, 20f),
                new Vector3(24f, 4f, 1f), wall);
            CreateCube("South Wall", new Vector3(0f, 2f, -10f),
                new Vector3(24f, 4f, 1f), wall);
            CreateCube("West Wall", new Vector3(-12f, 2f, 5f),
                new Vector3(1f, 4f, 30f), wall);
            CreateCube("East Wall", new Vector3(12f, 2f, 5f),
                new Vector3(1f, 4f, 30f), wall);
        }

        private static WeaponController BuildPlayer(WeaponConfig config)
        {
            GameObject player = new GameObject("Player");
            player.SetActive(false);
            player.tag = "Player";
            player.transform.position = new Vector3(0f, 0f, -5f);

            CharacterController character = player.AddComponent<CharacterController>();
            character.height = 1.8f;
            character.radius = 0.35f;
            character.center = new Vector3(0f, 0.9f, 0f);
            character.stepOffset = 0.3f;
            character.slopeLimit = 45f;

            PlayerInputReader input = player.AddComponent<PlayerInputReader>();
            PlayerMovement movement = player.AddComponent<PlayerMovement>();
            movement.Configure(input);

            GameObject cameraObject = new GameObject("PlayerCamera");
            cameraObject.transform.SetParent(player.transform, false);
            cameraObject.transform.localPosition = new Vector3(0f, 1.62f, 0f);

            Camera camera = cameraObject.AddComponent<Camera>();
            camera.tag = "MainCamera";
            camera.fieldOfView = 85f;
            camera.nearClipPlane = 0.05f;
            cameraObject.AddComponent<AudioListener>();

            PlayerLook look = player.AddComponent<PlayerLook>();
            look.Configure(input, cameraObject.transform);

            GameObject weaponRoot = new GameObject("Weapon");
            weaponRoot.transform.SetParent(cameraObject.transform, false);
            weaponRoot.transform.localPosition = new Vector3(0.28f, -0.24f, 0.48f);
            weaponRoot.transform.localRotation = Quaternion.identity;

            BuildWeaponVisual(weaponRoot.transform);

            WeaponController weapon = weaponRoot.AddComponent<WeaponController>();
            weapon.Configure(input, camera, config, player.transform);

            player.SetActive(true);

            PrefabUtility.SaveAsPrefabAsset(player, PlayerPrefabPath);
            return weapon;
        }

        private static void BuildWeaponVisual(Transform parent)
        {
            GameObject importedModel = AssetDatabase.LoadAssetAtPath<GameObject>(BlasterPath);

            if (importedModel != null)
            {
                GameObject model = PrefabUtility.InstantiatePrefab(importedModel) as GameObject;
                if (model != null)
                {
                    model.name = "Blaster Model";
                    model.transform.SetParent(parent, false);
                    model.transform.localPosition = Vector3.zero;
                    model.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
                    model.transform.localScale = Vector3.one * 0.25f;
                    RemoveColliders(model);
                    return;
                }
            }

            // Запасной вариант: простая геометрия, если модель еще не импортировалась.
            Material dark = LoadMaterial("WeaponDark");
            Material accent = LoadMaterial("WeaponAccent");

            CreateWeaponPart(parent, "Weapon Body", new Vector3(0f, 0f, 0f),
                new Vector3(0.16f, 0.13f, 0.34f), dark);
            CreateWeaponPart(parent, "Barrel", new Vector3(0f, 0.015f, 0.23f),
                new Vector3(0.075f, 0.075f, 0.24f), accent);
            CreateWeaponPart(parent, "Grip", new Vector3(0f, -0.105f, -0.015f),
                new Vector3(0.09f, 0.18f, 0.12f), dark);
            CreateWeaponPart(parent, "Sight", new Vector3(0f, 0.085f, 0.06f),
                new Vector3(0.045f, 0.035f, 0.07f), accent);
        }

        private static void CreateWeaponPart(
            Transform parent, string name, Vector3 position,
            Vector3 scale, Material material)
        {
            GameObject part = GameObject.CreatePrimitive(PrimitiveType.Cube);
            part.name = name;
            part.transform.SetParent(parent, false);
            part.transform.localPosition = position;
            part.transform.localScale = scale;
            part.GetComponent<Renderer>().sharedMaterial = material;
            Collider collider = part.GetComponent<Collider>();
            Object.DestroyImmediate(collider);
        }

        private static void RemoveColliders(GameObject root)
        {
            Collider[] colliders = root.GetComponentsInChildren<Collider>(true);
            foreach (Collider collider in colliders)
                Object.DestroyImmediate(collider);
        }

        private static void BuildTargets()
        {
            Material targetMaterial = LoadMaterial("TestTarget");
            Vector3[] positions =
            {
                new Vector3(-5f, 1f, 8f),
                new Vector3(0f, 1f, 10f),
                new Vector3(5f, 1f, 8f)
            };

            for (int i = 0; i < positions.Length; i++)
            {
                GameObject target = CreateCube(
                    "Test Target " + (i + 1),
                    positions[i],
                    new Vector3(1.2f, 2f, 0.5f),
                    targetMaterial);

                target.AddComponent<TargetDummy>();
            }
        }

        private static void BuildHud(WeaponController weapon)
        {
            GameObject canvasObject = new GameObject(
                "HUD", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));

            Canvas canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;

            CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);

            Text ammoText = CreateText(
                canvasObject.transform, "Ammo Text", "AMMO  12 / 12",
                new Vector2(1f, 1f), new Vector2(-40f, -35f),
                new Vector2(420f, 60f), TextAnchor.MiddleRight, 28);

            AmmoHUD ammoHud = ammoText.gameObject.AddComponent<AmmoHUD>();
            ammoHud.Configure(weapon);

            CreateText(
                canvasObject.transform, "Crosshair", "+",
                new Vector2(0.5f, 0.5f), Vector2.zero,
                new Vector2(40f, 40f), TextAnchor.MiddleCenter, 28);

            CreateText(
                canvasObject.transform, "Controls",
                "WASD - MOVE    MOUSE - LOOK    SPACE - JUMP    LMB - FIRE    R - RELOAD",
                new Vector2(0.5f, 0f), new Vector2(0f, 22f),
                new Vector2(1100f, 40f), TextAnchor.MiddleCenter, 18);
        }

        private static Text CreateText(
            Transform parent, string name, string content,
            Vector2 anchor, Vector2 anchoredPosition, Vector2 size,
            TextAnchor alignment, int fontSize)
        {
            GameObject textObject = new GameObject(name, typeof(RectTransform), typeof(Text));
            textObject.transform.SetParent(parent, false);

            RectTransform rect = textObject.GetComponent<RectTransform>();
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.pivot = new Vector2(anchor.x, anchor.y);
            rect.anchoredPosition = anchoredPosition;
            rect.sizeDelta = size;

            Text text = textObject.GetComponent<Text>();
            text.text = content;
            text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            text.fontSize = fontSize;
            text.alignment = alignment;
            text.color = Color.white;
            text.raycastTarget = false;
            return text;
        }

        private static void BuildLighting()
        {
            GameObject lightObject = new GameObject("Directional Light");
            Light light = lightObject.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.1f;
            lightObject.transform.rotation = Quaternion.Euler(50f, -30f, 0f);

            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.42f, 0.45f, 0.5f);
        }

        private static GameObject CreateCube(
            string name, Vector3 position, Vector3 scale, Material material)
        {
            GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
            cube.name = name;
            cube.transform.position = position;
            cube.transform.localScale = scale;

            Renderer renderer = cube.GetComponent<Renderer>();
            if (renderer != null)
                renderer.sharedMaterial = material;

            return cube;
        }

        private static Material CreateMaterial(string name, Color color)
        {
            string path = Root + "/Materials/" + name + ".mat";
            Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null)
            {
                Shader shader = Shader.Find("Standard");
                if (shader == null)
                    shader = Shader.Find("Universal Render Pipeline/Lit");
                if (shader == null)
                    shader = Shader.Find("Unlit/Color");

                material = new Material(shader);
                AssetDatabase.CreateAsset(material, path);
            }

            material.color = color;
            EditorUtility.SetDirty(material);
            return material;
        }

        private static Material LoadMaterial(string name)
        {
            return AssetDatabase.LoadAssetAtPath<Material>(
                Root + "/Materials/" + name + ".mat");
        }
    }
}
