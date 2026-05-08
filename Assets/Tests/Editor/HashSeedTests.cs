using NUnit.Framework;
using Valhail.World.Generation;

namespace Valhail.World.Tests
{
    public class HashSeedTests
    {
        [Test]
        public void Label_IsDeterministic()
        {
            Assert.AreEqual(HashSeed.Label("scatter"), HashSeed.Label("scatter"));
            Assert.AreEqual(HashSeed.Label("dungeon"), HashSeed.Label("dungeon"));
        }

        [Test]
        public void Label_DifferentStrings_DifferentHashes()
        {
            Assert.AreNotEqual(HashSeed.Label("scatter"), HashSeed.Label("dungeon"));
            Assert.AreNotEqual(HashSeed.Label("a"), HashSeed.Label("b"));
        }

        [Test]
        public void Combine_SameInputs_SameHash()
        {
            uint a = HashSeed.Combine(42, "biome", 5, 7);
            uint b = HashSeed.Combine(42, "biome", 5, 7);
            Assert.AreEqual(a, b);
        }

        [Test]
        public void Combine_DifferentSeeds_DifferentHash()
        {
            uint a = HashSeed.Combine(42, "biome", 5, 7);
            uint b = HashSeed.Combine(43, "biome", 5, 7);
            Assert.AreNotEqual(a, b);
        }

        [Test]
        public void Combine_DifferentLabels_DifferentHash()
        {
            uint a = HashSeed.Combine(42, "biomeA", 5, 7);
            uint b = HashSeed.Combine(42, "biomeB", 5, 7);
            Assert.AreNotEqual(a, b);
        }

        [Test]
        public void Combine_DifferentCoords_DifferentHash()
        {
            uint a = HashSeed.Combine(42, "scatter", 0, 0);
            uint b = HashSeed.Combine(42, "scatter", 1, 0);
            uint c = HashSeed.Combine(42, "scatter", 0, 1);
            Assert.AreNotEqual(a, b);
            Assert.AreNotEqual(a, c);
            Assert.AreNotEqual(b, c);
        }

        [Test]
        public void Rng_SameSeed_ProducesSameSequence()
        {
            var r1 = HashSeed.Rng(42, "test");
            var r2 = HashSeed.Rng(42, "test");
            for (int i = 0; i < 16; i++)
                Assert.AreEqual(r1.NextUInt(), r2.NextUInt());
        }

        [Test]
        public void Rng_DifferentSeeds_DifferentSequence()
        {
            var r1 = HashSeed.Rng(42, "test");
            var r2 = HashSeed.Rng(43, "test");
            uint diffs = 0;
            for (int i = 0; i < 16; i++)
                if (r1.NextUInt() != r2.NextUInt()) diffs++;
            Assert.Greater(diffs, 12, "RNG sequences should diverge for different seeds");
        }
    }
}
