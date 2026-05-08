using System.Collections.Generic;
using NUnit.Framework;
using Unity.Mathematics;
using Valhail.World.Generation;
using Random = Unity.Mathematics.Random;

namespace Valhail.World.Tests
{
    public class PoissonDiscTests
    {
        [Test]
        public void Sample_RespectsMinSeparation()
        {
            var output = new List<float2>();
            var rng = new Random(42u);
            PoissonDisc.Sample(64f, 64f, 3f, ref rng, output);

            float r2 = 3f * 3f - 1e-4f;
            for (int i = 0; i < output.Count; i++)
            for (int j = i + 1; j < output.Count; j++)
            {
                float d2 = math.lengthsq(output[i] - output[j]);
                Assert.GreaterOrEqual(d2, r2, $"Points {i} and {j} are closer than minSeparation");
            }
        }

        [Test]
        public void Sample_AllPointsInBounds()
        {
            var output = new List<float2>();
            var rng = new Random(123u);
            PoissonDisc.Sample(64f, 64f, 2.5f, ref rng, output);

            foreach (var p in output)
            {
                Assert.GreaterOrEqual(p.x, 0f);
                Assert.Less(p.x, 64f);
                Assert.GreaterOrEqual(p.y, 0f);
                Assert.Less(p.y, 64f);
            }
        }

        [Test]
        public void Sample_IsDeterministic()
        {
            var a = new List<float2>();
            var b = new List<float2>();
            var rngA = new Random(777u);
            var rngB = new Random(777u);
            PoissonDisc.Sample(64f, 64f, 2f, ref rngA, a);
            PoissonDisc.Sample(64f, 64f, 2f, ref rngB, b);

            Assert.AreEqual(a.Count, b.Count);
            for (int i = 0; i < a.Count; i++)
                Assert.AreEqual(a[i], b[i]);
        }

        [Test]
        public void Sample_DifferentSeeds_DifferentOutput()
        {
            var a = new List<float2>();
            var b = new List<float2>();
            var rngA = new Random(1u);
            var rngB = new Random(2u);
            PoissonDisc.Sample(64f, 64f, 3f, ref rngA, a);
            PoissonDisc.Sample(64f, 64f, 3f, ref rngB, b);

            bool different = a.Count != b.Count;
            int n = math.min(a.Count, b.Count);
            for (int i = 0; i < n && !different; i++)
                if (!a[i].Equals(b[i])) different = true;
            Assert.IsTrue(different, "Different seeds must produce different output");
        }

        [Test]
        public void Sample_RespectsMaxSamples()
        {
            var output = new List<float2>();
            var rng = new Random(42u);
            PoissonDisc.Sample(64f, 64f, 1f, ref rng, output, maxSamples: 50);
            Assert.LessOrEqual(output.Count, 50);
        }

        [Test]
        public void Sample_ReasonableDensity()
        {
            var output = new List<float2>();
            var rng = new Random(42u);
            PoissonDisc.Sample(64f, 64f, 4f, ref rng, output);
            Assert.Greater(output.Count, 100, "Expected at least ~100 points in 64x64 area at r=4");
            Assert.Less(output.Count, 400, "Far too many points — packing exceeded theoretical maximum");
        }
    }
}
