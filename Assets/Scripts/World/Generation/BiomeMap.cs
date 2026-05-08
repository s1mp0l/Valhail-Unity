using Unity.Mathematics;
using Valhail.World.Settings;
using Random = Unity.Mathematics.Random;

namespace Valhail.World.Generation
{
    public sealed class BiomeMap
    {
        readonly WorldSettings _settings;
        readonly HeightField _height;
        readonly float2 _offsetA;
        readonly float2 _offsetB;

        public BiomeMap(WorldSettings settings, HeightField height)
        {
            _settings = settings;
            _height = height;

            uint hA = HashSeed.Combine(settings.Seed, "biomeA");
            uint hB = HashSeed.Combine(settings.Seed, "biomeB");
            if (hA == 0u) hA = 1u;
            if (hB == 0u) hB = 1u;
            var rngA = new Random(hA);
            var rngB = new Random(hB);
            _offsetA = rngA.NextFloat2(-10000f, 10000f);
            _offsetB = rngB.NextFloat2(-10000f, 10000f);
        }

        public BiomeType GetBiome(float2 worldPos)
        {
            float radius = math.max(1f, _settings.WorldRadius);
            float dist = math.length(worldPos) / radius;
            float h = _height.SampleNormalised(worldPos);

            if (h < _settings.SeaLevelHeight) return BiomeType.Ocean;
            if (dist >= 1f) return BiomeType.Ocean;

            float scaleA = math.max(1f, _settings.BiomeNoiseAScale);
            float scaleB = math.max(1f, _settings.BiomeNoiseBScale);
            float nA = noise.cnoise(worldPos / scaleA + _offsetA) * 0.5f + 0.5f;
            float nB = noise.cnoise(worldPos / scaleB + _offsetB) * 0.5f + 0.5f;

            if (dist > _settings.RimRadius)
                return nA > 0.5f ? BiomeType.Ashlands : BiomeType.DeepNorth;

            if (dist > _settings.PlainsRadius && nA > 0.55f)
                return BiomeType.Plains;

            if (h > _settings.MountainHeight)
                return BiomeType.Mountain;

            if (dist > _settings.MeadowsRadius && nB > _settings.SwampThreshold)
                return BiomeType.Swamp;

            if (dist < _settings.MeadowsRadius)
                return BiomeType.Meadows;

            return BiomeType.BlackForest;
        }
    }
}
