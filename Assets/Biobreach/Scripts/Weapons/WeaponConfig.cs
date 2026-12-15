using UnityEngine;

namespace Biobreach.Weapons
{
    // Настройки конкретного оружия хранятся отдельно от логики стрельбы.
    [CreateAssetMenu(menuName = "BIOBREACH/Weapons/Weapon Config", fileName = "PistolConfig")]
    public sealed class WeaponConfig : ScriptableObject
    {
        [Min(1)] public int magazineSize = 12;
        [Min(0.1f)] public float damage = 20f;
        [Min(0.1f)] public float shotsPerSecond = 4f;
        [Min(0.1f)] public float reloadDuration = 1.2f;
        [Min(1f)] public float range = 80f;
    }
}
