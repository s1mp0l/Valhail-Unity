using System.Collections.Generic;
using Unity.Mathematics;
using Random = Unity.Mathematics.Random;

namespace Valhail.World.Generation
{
    public static class PoissonDisc
    {
        public const int DefaultMaxAttempts = 30;

        public static void Sample(
            float width,
            float height,
            float minSeparation,
            ref Random rng,
            List<float2> output,
            int maxAttempts = DefaultMaxAttempts,
            int maxSamples = int.MaxValue)
        {
            output.Clear();
            if (width <= 0f || height <= 0f || minSeparation <= 0f || maxSamples <= 0) return;

            float cellSize = minSeparation / math.SQRT2;
            int gridW = math.max(1, (int)math.ceil(width / cellSize));
            int gridH = math.max(1, (int)math.ceil(height / cellSize));
            int cellCount = gridW * gridH;

            var grid = new int[cellCount];
            for (int i = 0; i < cellCount; i++) grid[i] = -1;

            var active = new List<int>(64);

            float2 first = new float2(rng.NextFloat() * width, rng.NextFloat() * height);
            output.Add(first);
            active.Add(0);
            grid[CellIndex(first, cellSize, gridW)] = 0;

            float r2 = minSeparation * minSeparation;

            while (active.Count > 0 && output.Count < maxSamples)
            {
                int activeIdx = rng.NextInt(0, active.Count);
                int sampleIdx = active[activeIdx];
                float2 sample = output[sampleIdx];

                bool found = false;
                for (int attempt = 0; attempt < maxAttempts; attempt++)
                {
                    float angle = rng.NextFloat(0f, 2f * math.PI);
                    float radius = rng.NextFloat(minSeparation, 2f * minSeparation);
                    float2 candidate = sample + new float2(math.cos(angle), math.sin(angle)) * radius;

                    if (candidate.x < 0f || candidate.x >= width ||
                        candidate.y < 0f || candidate.y >= height) continue;

                    if (!IsValid(candidate, output, grid, cellSize, gridW, gridH, r2)) continue;

                    int newIdx = output.Count;
                    output.Add(candidate);
                    active.Add(newIdx);
                    grid[CellIndex(candidate, cellSize, gridW)] = newIdx;
                    found = true;
                    break;
                }

                if (!found)
                {
                    int last = active.Count - 1;
                    active[activeIdx] = active[last];
                    active.RemoveAt(last);
                }
            }
        }

        static int CellIndex(float2 p, float cellSize, int gridW)
        {
            int gx = (int)(p.x / cellSize);
            int gy = (int)(p.y / cellSize);
            return gy * gridW + gx;
        }

        static bool IsValid(float2 candidate, List<float2> points, int[] grid, float cellSize, int gridW, int gridH, float r2)
        {
            int gx = (int)(candidate.x / cellSize);
            int gy = (int)(candidate.y / cellSize);
            int x0 = math.max(gx - 2, 0);
            int x1 = math.min(gx + 2, gridW - 1);
            int y0 = math.max(gy - 2, 0);
            int y1 = math.min(gy + 2, gridH - 1);

            for (int y = y0; y <= y1; y++)
            {
                int rowOffset = y * gridW;
                for (int x = x0; x <= x1; x++)
                {
                    int idx = grid[rowOffset + x];
                    if (idx < 0) continue;
                    if (math.lengthsq(points[idx] - candidate) < r2) return false;
                }
            }
            return true;
        }
    }
}
