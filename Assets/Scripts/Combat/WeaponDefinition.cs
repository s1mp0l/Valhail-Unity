using UnityEngine;
using Valhail.Entity;
using Valhail.Inventory;

namespace Valhail.Combat
{
    [CreateAssetMenu(fileName = "Weapon_New", menuName = "Valhail/Combat/Weapon Definition")]
    public class WeaponDefinition : ItemDefinition
    {
        [Header("Combat")]
        [Min(0f)] public float Damage = 20f;
        [Min(0f)] public float StaminaCost = 15f;
        [Min(0f)] public float KnockbackForce = 3f;
        public DamageType DamageType = DamageType.Physical;

        [Header("Visuals")]
        public GameObject Prefab;
        public Vector3 GripOffset;
        public Vector3 GripRotation;

        [Header("Hitbox (fallback if prefab has no HitboxComponent)")]
        public Vector3 HitboxSize   = new Vector3(0.15f, 0.7f, 0.15f);
        public Vector3 HitboxOffset = new Vector3(0f,    0.35f, 0f);
    }
}
