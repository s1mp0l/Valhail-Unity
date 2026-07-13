using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;
using Valhail.World.Settings;
using Random = Unity.Mathematics.Random;

namespace Valhail.World.Generation
{
    public sealed class ResourceScatter
    {
        readonly WorldSettings _settings;
        readonly List<float2> _points = new List<float2>(256);

        public ResourceScatter(WorldSettings settings) => _settings = settings;

        public void Scatter(BiomeDefinition biome, Vector2Int chunkCoord, Transform parent)
        {
            if (biome?.SpawnEntries == null) return;

            int size = _settings.ChunkSize;
            float ox = chunkCoord.x * size;
            float oz = chunkCoord.y * size;

            foreach (var entry in biome.SpawnEntries)
            {
                if (entry.Prefab == null || entry.DensityPerZone <= 0) continue;

                uint seed = HashSeed.Combine(_settings.Seed, $"{chunkCoord.x},{chunkCoord.y},{entry.Prefab.name}");
                if (seed == 0u) seed = 1u;
                var rng = new Random(seed);

                PoissonDisc.Sample(size, size, entry.MinSeparation, ref rng, _points,
                    maxSamples: entry.DensityPerZone);

                foreach (var pt in _points)
                {
                    var ray = new Ray(new Vector3(ox + pt.x, 10000f, oz + pt.y), Vector3.down);
                    if (!Physics.Raycast(ray, out var hit, 20000f)) continue;

                    float normH = hit.point.y / math.max(1f, _settings.Height.Amplitude);
                    if (normH < entry.MinHeight || normH > entry.MaxHeight) continue;
                    if (Vector3.Angle(hit.normal, Vector3.up) > entry.MaxSlopeDegrees) continue;

                    Object.Instantiate(entry.Prefab, hit.point,
                        Quaternion.Euler(0f, rng.NextFloat(0f, 360f), 0f), parent);
                }
            }
        }
    }
}
