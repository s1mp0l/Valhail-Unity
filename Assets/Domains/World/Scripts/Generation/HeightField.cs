using Unity.Mathematics;
using Valhail.World.Settings;
using Random = Unity.Mathematics.Random;

namespace Valhail.World.Generation
{
    public sealed class HeightField
    {
        readonly HeightFieldSettings _settings;
        readonly float2[] _octaveOffsets;
        readonly float _worldRadius;
        readonly float _maxAmplitude;

        public HeightField(int seed, HeightFieldSettings settings, float worldRadius)
        {
            _settings = settings;
            _worldRadius = worldRadius;

            uint h = HashSeed.Combine(seed, "height");
            if (h == 0u) h = 1u;
            var rng = new Random(h);

            int oct = math.max(1, settings.Octaves);
            _octaveOffsets = new float2[oct];
            for (int i = 0; i < oct; i++)
                _octaveOffsets[i] = rng.NextFloat2(-10000f, 10000f);

            float amp = 1f, sum = 0f;
            for (int i = 0; i < oct; i++)
            {
                sum += amp;
                amp *= settings.Persistence;
            }
            _maxAmplitude = sum > 0f ? sum : 1f;
        }

        public float SampleNormalised(float2 worldPos)
        {
            float total = 0f;
            float amp = 1f;
            float freq = 1f / math.max(1f, _settings.BaseScale);
            int oct = _octaveOffsets.Length;

            for (int i = 0; i < oct; i++)
            {
                float2 p = worldPos * freq + _octaveOffsets[i];
                total += amp * noise.cnoise(p);
                amp *= _settings.Persistence;
                freq *= _settings.Lacunarity;
            }

            float n = total / _maxAmplitude;
            n = n * 0.5f + 0.5f;

            float dist = math.length(worldPos);
            float falloffWidth = math.max(1f, _settings.OceanFalloffWidth);
            float falloff = math.saturate((_worldRadius - dist) / falloffWidth);
            n *= falloff;

            return math.saturate(n);
        }

        public float SampleMeters(float2 worldPos) => SampleNormalised(worldPos) * _settings.Amplitude;
    }
}
