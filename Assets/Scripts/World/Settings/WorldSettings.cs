using System;
using UnityEngine;

namespace Valhail.World.Settings
{
    [CreateAssetMenu(fileName = "WorldSettings_Default", menuName = "Valhail/World/World Settings")]
    public class WorldSettings : ScriptableObject
    {
        [Header("World")]
        public int Seed = 12345;
        [Min(64f)] public float WorldRadius = 2000f;
        [Min(16)] public int ChunkSize = 64;

        [Header("Streaming (used by ChunkManager — Stage 3)")]
        [Min(1)] public int LoadRadiusInChunks = 3;

        [Header("Height Field — fbm")]
        public HeightFieldSettings Height = HeightFieldSettings.Default;

        [Header("Biome Map — warp noise")]
        [Min(1f)] public float BiomeNoiseAScale = 600f;
        [Min(1f)] public float BiomeNoiseBScale = 200f;
        [Min(0f)] public float BiomeNoiseAStrength = 0.25f;
        [Min(0f)] public float BiomeNoiseBStrength = 0.15f;

        [Header("Biome Decision Thresholds (normalised to WorldRadius / heightRange)")]
        [Range(0f, 1f)] public float SeaLevelHeight   = 0.32f;
        [Range(0f, 1f)] public float MountainHeight   = 0.78f;
        [Range(0f, 1f)] public float MeadowsRadius    = 0.20f;
        [Range(0f, 1f)] public float PlainsRadius     = 0.60f;
        [Range(0f, 1f)] public float RimRadius        = 0.95f;
        [Range(0f, 1f)] public float SwampThreshold   = 0.62f;

        [Header("Biome Library")]
        public BiomeDefinition[] Biomes;

        public BiomeDefinition GetBiomeDefinition(BiomeType type)
        {
            if (Biomes == null) return null;
            for (int i = 0; i < Biomes.Length; i++)
                if (Biomes[i] != null && Biomes[i].Type == type)
                    return Biomes[i];
            return null;
        }
    }

    [Serializable]
    public struct HeightFieldSettings
    {
        [Min(1)]   public int   Octaves;
        [Range(0f, 1f)] public float Persistence;
        [Min(1f)]  public float Lacunarity;
        [Min(1f)]  public float BaseScale;
        [Min(0f)]  public float Amplitude;
        [Min(0f)]  public float OceanFalloffWidth;

        public static HeightFieldSettings Default => new HeightFieldSettings
        {
            Octaves           = 5,
            Persistence       = 0.5f,
            Lacunarity        = 2.1f,
            BaseScale         = 800f,
            Amplitude         = 80f,
            OceanFalloffWidth = 200f,
        };
    }
}
