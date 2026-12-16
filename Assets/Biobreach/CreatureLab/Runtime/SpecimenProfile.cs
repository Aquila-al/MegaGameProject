using UnityEngine;

namespace Biobreach.CreatureLab
{
    public enum Style { Slam, Claws, Venom, Plasma, Leap }

    [CreateAssetMenu(menuName="BIOBREACH/Specimen")]
    public sealed class SpecimenProfile : ScriptableObject
    {
        public Style style;
        public float hp, damage, speed, range, warning, recovery, radius;
        [Min(.1f)] public float shotSpeed = 7f;
        [Range(.2f,.85f)] public float contact = .5f;
        public Material[] skins;
        public Sprite[] cast, impact, flight;
        [Min(.1f)] public float meleeSpeedMultiplier = 2f;
        [Min(.1f)] public float closeReach = 2.35f;
        [Min(.1f)] public float closeWarning = .55f;
        [Min(0)] public float closeDamage = 12f;
        public float MoveSpeed => Ranged ? speed : speed*meleeSpeedMultiplier;
        public bool Ranged => style == Style.Venom || style == Style.Plasma;
    }
}
