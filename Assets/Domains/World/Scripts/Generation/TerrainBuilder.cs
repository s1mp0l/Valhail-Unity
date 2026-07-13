using Unity.Mathematics;
using UnityEngine;
using Valhail.World.Settings;

namespace Valhail.World.Generation
{
    public sealed class TerrainBuilder
    {
        readonly WorldSettings _settings;
        readonly HeightField _height;

        public TerrainBuilder(WorldSettings settings)
        {
            _settings = settings;
            _height = new HeightField(settings.Seed, settings.Height, settings.WorldRadius);
        }

        public WorldChunk Build(Vector2Int chunkCoord, BiomeDefinition biome)
        {
            int size = _settings.ChunkSize;
            int res = size + 1;

            var data = new TerrainData();
            data.heightmapResolution = res;
            data.size = new Vector3(size, _settings.Height.Amplitude, size);
            data.SetHeights(0, 0, SampleHeights(chunkCoord, size, res, biome));

            if (biome?.TerrainLayers != null && biome.TerrainLayers.Length > 0)
                data.terrainLayers = biome.TerrainLayers;

            var go = Terrain.CreateTerrainGameObject(data);
            float ox = chunkCoord.x * size;
            float oz = chunkCoord.y * size;
            go.transform.position = new Vector3(ox, 0f, oz);
            go.name = $"Chunk_{chunkCoord.x}_{chunkCoord.y}";

            var chunk = go.AddComponent<WorldChunk>();
            chunk.Coord = chunkCoord;
            chunk.Biome = biome?.Type ?? BiomeType.Meadows;
            return chunk;
        }

        float[,] SampleHeights(Vector2Int chunkCoord, int size, int res, BiomeDefinition biome)
        {
            float[,] heights = new float[res, res];
            float ox = chunkCoord.x * size;
            float oz = chunkCoord.y * size;

            for (int z = 0; z < res; z++)
            {
                for (int x = 0; x < res; x++)
                {
                    float h = _height.SampleNormalised(new float2(ox + x, oz + z));

                    if (biome != null)
                        h = biome.HeightCurve.Evaluate(h) * biome.HeightAmplitudeMultiplier;

                    heights[z, x] = math.saturate(h);
                }
            }

            return heights;
        }
    }
}
