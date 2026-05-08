using NUnit.Framework;
using Unity.Mathematics;
using UnityEngine;
using Valhail.World.Generation;
using Valhail.World.Settings;

namespace Valhail.World.Tests
{
    public class WorldDeterminismTests
    {
        const int GridResolution = 64;

        WorldSettings CreateSettings(int seed)
        {
            var s = ScriptableObject.CreateInstance<WorldSettings>();
            s.Seed = seed;
            s.WorldRadius = 1024f;
            s.Height = HeightFieldSettings.Default;
            s.BiomeNoiseAScale = 600f;
            s.BiomeNoiseBScale = 200f;
            s.SeaLevelHeight = 0.32f;
            s.MountainHeight = 0.78f;
            s.MeadowsRadius = 0.20f;
            s.PlainsRadius = 0.60f;
            s.RimRadius = 0.95f;
            s.SwampThreshold = 0.62f;
            return s;
        }

        uint HashHeightGrid(WorldSettings s)
        {
            var h = new HeightField(s.Seed, s.Height, s.WorldRadius);
            uint acc = 2166136261u;
            float step = (s.WorldRadius * 2f) / GridResolution;
            for (int y = 0; y < GridResolution; y++)
            for (int x = 0; x < GridResolution; x++)
            {
                float wx = -s.WorldRadius + (x + 0.5f) * step;
                float wy = -s.WorldRadius + (y + 0.5f) * step;
                float v = h.SampleNormalised(new float2(wx, wy));
                acc = (acc ^ math.asuint(v)) * 16777619u;
            }
            return acc;
        }

        uint HashBiomeGrid(WorldSettings s)
        {
            var h = new HeightField(s.Seed, s.Height, s.WorldRadius);
            var b = new BiomeMap(s, h);
            uint acc = 2166136261u;
            float step = (s.WorldRadius * 2f) / GridResolution;
            for (int y = 0; y < GridResolution; y++)
            for (int x = 0; x < GridResolution; x++)
            {
                float wx = -s.WorldRadius + (x + 0.5f) * step;
                float wy = -s.WorldRadius + (y + 0.5f) * step;
                BiomeType bt = b.GetBiome(new float2(wx, wy));
                acc = (acc ^ (uint)bt) * 16777619u;
            }
            return acc;
        }

        [Test]
        public void HeightField_SameSeed_IdenticalGridHash()
        {
            var s1 = CreateSettings(42);
            var s2 = CreateSettings(42);
            Assert.AreEqual(HashHeightGrid(s1), HashHeightGrid(s2));
        }

        [Test]
        public void HeightField_DifferentSeed_DifferentGridHash()
        {
            var s1 = CreateSettings(42);
            var s2 = CreateSettings(43);
            Assert.AreNotEqual(HashHeightGrid(s1), HashHeightGrid(s2));
        }

        [Test]
        public void BiomeMap_SameSeed_IdenticalGridHash()
        {
            var s1 = CreateSettings(42);
            var s2 = CreateSettings(42);
            Assert.AreEqual(HashBiomeGrid(s1), HashBiomeGrid(s2));
        }

        [Test]
        public void BiomeMap_DifferentSeed_DifferentGridHash()
        {
            var s1 = CreateSettings(42);
            var s2 = CreateSettings(43);
            Assert.AreNotEqual(HashBiomeGrid(s1), HashBiomeGrid(s2));
        }

        [Test]
        public void HeightField_OutsideWorldRadius_IsZero()
        {
            var s = CreateSettings(42);
            var h = new HeightField(s.Seed, s.Height, s.WorldRadius);
            float v = h.SampleNormalised(new float2(s.WorldRadius * 1.5f, 0f));
            Assert.AreEqual(0f, v, 1e-5f);
        }

        [Test]
        public void BiomeMap_OutsideWorldRadius_IsOcean()
        {
            var s = CreateSettings(42);
            var h = new HeightField(s.Seed, s.Height, s.WorldRadius);
            var b = new BiomeMap(s, h);
            Assert.AreEqual(BiomeType.Ocean, b.GetBiome(new float2(s.WorldRadius * 1.5f, 0f)));
        }

        [Test]
        public void BiomeMap_NearOrigin_IsLandBiome()
        {
            var s = CreateSettings(42);
            var h = new HeightField(s.Seed, s.Height, s.WorldRadius);
            var b = new BiomeMap(s, h);
            int oceanCount = 0;
            int total = 0;
            float step = 16f;
            for (float y = -64f; y <= 64f; y += step)
            for (float x = -64f; x <= 64f; x += step)
            {
                if (b.GetBiome(new float2(x, y)) == BiomeType.Ocean) oceanCount++;
                total++;
            }
            Assert.Less(oceanCount, total / 2, "Spawn area should be mostly land");
        }
    }
}
