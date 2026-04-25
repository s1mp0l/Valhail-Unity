using UnityEngine;

namespace Valhail.Entity
{
    public enum DamageType { Physical, Fire, Poison, True }

    public struct DamageInfo
    {
        public float Amount;
        public DamageType Type;
        public Vector3 Direction;
        public float Knockback;
        public GameObject Source;
    }
}
