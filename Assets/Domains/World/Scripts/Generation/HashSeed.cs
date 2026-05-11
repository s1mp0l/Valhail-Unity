using Unity.Mathematics;

namespace Valhail.World.Generation
{
    public static class HashSeed
    {
        const uint FnvOffset = 2166136261u;
        const uint FnvPrime  = 16777619u;

        public static uint Label(string label)
        {
            uint h = FnvOffset;
            for (int i = 0; i < label.Length; i++)
                h = (h ^ label[i]) * FnvPrime;
            return h;
        }

        public static uint Combine(int seed, uint labelHash)
            => math.hash(new uint2((uint)seed, labelHash));

        public static uint Combine(int seed, uint labelHash, int x, int y)
            => math.hash(new uint4((uint)seed, labelHash, (uint)x, (uint)y));

        public static uint Combine(int seed, uint labelHash, int x, int y, int z)
        {
            uint a = math.hash(new uint4((uint)seed, labelHash, (uint)x, (uint)y));
            return math.hash(new uint2(a, (uint)z));
        }

        public static uint Combine(int seed, string label) => Combine(seed, Label(label));
        public static uint Combine(int seed, string label, int x, int y) => Combine(seed, Label(label), x, y);
        public static uint Combine(int seed, string label, int x, int y, int z) => Combine(seed, Label(label), x, y, z);

        public static Random Rng(int seed, string label, int x, int y)
        {
            uint h = Combine(seed, Label(label), x, y);
            if (h == 0u) h = 1u;
            return new Random(h);
        }

        public static Random Rng(int seed, string label)
        {
            uint h = Combine(seed, Label(label));
            if (h == 0u) h = 1u;
            return new Random(h);
        }
    }
}
