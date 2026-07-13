using UnityEngine;

namespace Valhail.World.Settings
{
    [CreateAssetMenu(fileName = "Biome_New", menuName = "Valhail/World/Biome Definition")]
    public class BiomeDefinition : ScriptableObject
    {
        [Header("Identity")]
        public BiomeType Type;
        public string DisplayName;
        public Color MinimapColor = Color.green;

        [Header("Terrain")]
        public AnimationCurve HeightCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);
        [Min(0f)] public float HeightAmplitudeMultiplier = 1f;
        public TerrainLayer[] TerrainLayers;

        [Header("Spawn Entries")]
        public BiomeSpawnEntry[] SpawnEntries;
    }
}
