using ConvoyPrototype.Shared.Randomness;

namespace ConvoyPrototype.Game.Tests
{
    // Rolls what the test sets: a range roll at its lowest or highest value, and one fixed Value().
    public sealed class FakeRandom : IRandom
    {
        public bool IsRangeHigh { get; set; }

        public float NextValue { get; set; }

        public int Range(int minInclusive, int maxExclusive)
        {
            return IsRangeHigh ? maxExclusive - 1 : minInclusive;
        }

        public float Value()
        {
            return NextValue;
        }
    }
}
