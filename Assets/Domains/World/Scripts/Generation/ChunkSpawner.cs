using Unity.Mathematics;
using UnityEngine;
using Valhail.World.Settings;

namespace Valhail.World.Generation
{
    public sealed class ChunkSpawner : MonoBehaviour
    {
        [SerializeField] WorldSettings _settings;
        [SerializeField] Vector2Int _originChunk = Vector2Int.zero;
        [Min(0)] [SerializeField] int _gridRadius = 2;

        void Start()
        {
            if (_settings == null)
            {
                Debug.LogError("[ChunkSpawner] WorldSettings not assigned.");
                return;
            }

            var height   = new HeightField(_settings.Seed, _settings.Height, _settings.WorldRadius);
            var biomeMap = new BiomeMap(_settings, height);
            var builder  = new TerrainBuilder(_settings);
            var scatter  = new ResourceScatter(_settings);
            int size     = _settings.ChunkSize;

            for (int z = -_gridRadius; z <= _gridRadius; z++)
            {
                for (int x = -_gridRadius; x <= _gridRadius; x++)
                {
                    var coord  = new Vector2Int(_originChunk.x + x, _originChunk.y + z);
                    var center = new float2(coord.x * size + size * 0.5f, coord.y * size + size * 0.5f);

                    var biomeType = biomeMap.GetBiome(center);
                    // TODO Stage 4: remove fallback once all biome definitions are added
                    var biome     = _settings.GetBiomeDefinition(biomeType)
                                 ?? _settings.GetBiomeDefinition(BiomeType.Meadows);

                    var chunk = builder.Build(coord, biome);
                    chunk.transform.SetParent(transform, worldPositionStays: true);

                    if (biome != null)
                        scatter.Scatter(biome, coord, chunk.transform);
                }
            }
        }
    }
}
