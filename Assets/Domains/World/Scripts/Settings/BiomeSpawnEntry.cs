using System;
using UnityEngine;

namespace Valhail.World.Settings
{
    [Serializable]
    public struct BiomeSpawnEntry
    {
        public GameObject Prefab;
        [Min(0)] public int DensityPerZone;
        [Min(0.1f)] public float MinSeparation;
        [Range(0f, 1f)] public float MinHeight;
        [Range(0f, 1f)] public float MaxHeight;
        [Range(0f, 90f)] public float MaxSlopeDegrees;
    }
}
