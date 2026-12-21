using System;

namespace ConvoyPrototype.Shared.Randomness
{
    // Random numbers from System.Random, seeded from the clock at start, so every launch rolls differently.
    public sealed class SystemRandom : IRandom
    {
        private readonly Random _random = new Random(Environment.TickCount);

        public int Range(int minInclusive, int maxExclusive)
        {
            return _random.Next(minInclusive, maxExclusive);
        }

        public float Value()
        {
            return (float)_random.NextDouble();
        }
    }
}
