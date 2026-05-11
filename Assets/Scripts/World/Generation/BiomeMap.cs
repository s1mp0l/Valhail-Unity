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
        readonly float2 _offsetC;
        readonly float2 _offsetD;

        public BiomeMap(WorldSettings settings, HeightField height)
        {
            _settings = settings;
            _height   = height;

            uint hA = HashSeed.Combine(settings.Seed, "biomeA"); if (hA == 0u) hA = 1u;
            uint hB = HashSeed.Combine(settings.Seed, "biomeB"); if (hB == 0u) hB = 1u;
            uint hC = HashSeed.Combine(settings.Seed, "biomeC"); if (hC == 0u) hC = 1u;
            uint hD = HashSeed.Combine(settings.Seed, "biomeD"); if (hD == 0u) hD = 1u;
            _offsetA = new Random(hA).NextFloat2(-10000f, 10000f);
            _offsetB = new Random(hB).NextFloat2(-10000f, 10000f);
            _offsetC = new Random(hC).NextFloat2(-10000f, 10000f);
            _offsetD = new Random(hD).NextFloat2(-10000f, 10000f);
        }

        public BiomeType GetBiome(float2 worldPos)
        {
            float radius = math.max(1f, _settings.WorldRadius);
            float dist   = math.length(worldPos) / radius;
            float h      = _height.SampleNormalised(worldPos);

            if (h < _settings.SeaLevelHeight || dist >= 1f) return BiomeType.Ocean;
            if (h > _settings.MountainHeight)               return BiomeType.Mountain;

            float sA = math.max(1f, _settings.BiomeNoiseAScale);
            float sB = math.max(1f, _settings.BiomeNoiseBScale);

            float nA = Sample(worldPos, sA, _offsetA); // Meadows + Ash/DN split
            float nB = Sample(worldPos, sB, _offsetB); // BlackForest
            float nC = Sample(worldPos, sA, _offsetC); // Swamp
            float nD = Sample(worldPos, sB, _offsetD); // Plains

            float mr    = _settings.MeadowsRadius;
            float pr    = _settings.PlainsRadius;
            float rr    = _settings.RimRadius;
            const float blend = 0.75f;

            // Score = zone_affinity * noise — biome with max score wins.
            // Zone affinity peaks inside the ring and ramps smoothly to 0 outside,
            // so adjacent biomes bleed organically across ring boundaries.
            float meadowsScore = ZoneInner(dist, mr, blend) * nA;
            float bfScore      = ZoneRing (dist, mr, pr, blend) * nB;
            float swampScore   = ZoneRing (dist, mr, pr, blend)
                               * math.saturate((nC - _settings.SwampThreshold)
                                               / (1f - _settings.SwampThreshold + 0.001f));
            float plainsScore  = ZoneRing (dist, pr, rr, blend) * nD;
            float rimZone      = ZoneOuter(dist, rr, blend);
            float ashScore     = rimZone * nA;
            float dnScore      = rimZone * (1f - nA);

            BiomeType winner = BiomeType.Meadows;
            float      top   = meadowsScore;
            if (bfScore    > top) { winner = BiomeType.BlackForest; top = bfScore;    }
            if (swampScore > top) { winner = BiomeType.Swamp;       top = swampScore; }
            if (plainsScore> top) { winner = BiomeType.Plains;      top = plainsScore;}
            if (ashScore   > top) { winner = BiomeType.Ashlands;    top = ashScore;   }
            if (dnScore    > top) { winner = BiomeType.DeepNorth; }

            return winner;
        }

        static float Sample(float2 pos, float scale, float2 offset)
            => noise.cnoise(pos / scale + offset) * 0.5f + 0.5f;

        // 1 near dist=0, smoothly falls to 0 past outerR
        static float ZoneInner(float dist, float outerR, float blend)
            => math.smoothstep(outerR + blend, outerR - blend, dist);

        // 1 inside [innerR, outerR], ramps on both edges
        static float ZoneRing(float dist, float innerR, float outerR, float blend)
            => math.smoothstep(innerR - blend, innerR + blend, dist)
             * math.smoothstep(outerR + blend, outerR - blend, dist);

        // 1 beyond innerR, ramps inward
        static float ZoneOuter(float dist, float innerR, float blend)
            => math.smoothstep(innerR - blend, innerR + blend, dist);
    }
}
