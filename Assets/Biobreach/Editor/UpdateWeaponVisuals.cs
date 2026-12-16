using Biobreach.Weapons;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Biobreach.EditorTools
{
    // Обновляет уже созданную тестовую сцену, не пересоздавая ее.
    public static class UpdateWeaponVisuals
    {
        [MenuItem("BIOBREACH/Update Weapon Position And Shot Tracer")]
        public static void Apply()
        {
            GameObject player = GameObject.Find("Player");
            if (player == null)
            {
                EditorUtility.DisplayDialog(
                    "BIOBREACH",
                    "В открытой сцене не найден объект Player. Открой PlayerWeaponTest.unity.",
                    "OK");
                return;
            }

            Transform cameraTransform = player.transform.Find("PlayerCamera");
            if (cameraTransform == null)
            {
                EditorUtility.DisplayDialog(
                    "BIOBREACH",
                    "Не найден PlayerCamera внутри Player.",
                    "OK");
                return;
            }

            Transform weaponTransform = cameraTransform.Find("Weapon");
            if (weaponTransform == null)
            {
                EditorUtility.DisplayDialog(
                    "BIOBREACH",
                    "Не найден Weapon внутри PlayerCamera.",
                    "OK");
                return;
            }

            // Закрепляем оружие ближе к центру и камере.
            weaponTransform.localPosition = new Vector3(0.15f, -0.16f, 0.28f);

            LineRenderer line = weaponTransform.GetComponent<LineRenderer>();
            if (line == null)
                line = weaponTransform.gameObject.AddComponent<LineRenderer>();

            line.useWorldSpace = true;
            line.positionCount = 2;
            line.startWidth = 0.025f;
            line.endWidth = 0.008f;
            line.numCapVertices = 4;
            line.startColor = new Color(0.25f, 0.95f, 1f, 1f);
            line.endColor = new Color(0.25f, 0.95f, 1f, 0.15f);
            line.enabled = false;

            Shader shader = Shader.Find("Sprites/Default");
            if (shader == null)
                shader = Shader.Find("Unlit/Color");

            if (line.sharedMaterial == null && shader != null)
            {
                Material material = new Material(shader);
                material.name = "ShotTracerMaterial";
                material.color = new Color(0.25f, 0.95f, 1f, 1f);
                line.sharedMaterial = material;
            }

            ShotTracer tracer = weaponTransform.GetComponent<ShotTracer>();
            if (tracer == null)
                tracer = weaponTransform.gameObject.AddComponent<ShotTracer>();

            tracer.Configure(line);

            EditorUtility.SetDirty(weaponTransform);
            EditorUtility.SetDirty(line);
            EditorUtility.SetDirty(tracer);

            PrefabInstanceStatus status =
                PrefabUtility.GetPrefabInstanceStatus(player);

            if (status == PrefabInstanceStatus.Connected)
            {
                PrefabUtility.RecordPrefabInstancePropertyModifications(weaponTransform);
                PrefabUtility.RecordPrefabInstancePropertyModifications(line);
                PrefabUtility.RecordPrefabInstancePropertyModifications(tracer);
            }

            Scene scene = SceneManager.GetActiveScene();
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);

            EditorUtility.DisplayDialog(
                "BIOBREACH",
                "Положение оружия обновлено, трассер выстрела добавлен, сцена сохранена.\n\nЕсли Player является Prefab Instance, примени Overrides к префабу Player, чтобы сохранить изменения и там.",
                "OK");
        }
    }
}
