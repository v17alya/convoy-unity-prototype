namespace ConvoyPrototype.Shared.Randomness
{
    // The game's one source of random numbers, so tests can roll them by hand.
    public interface IRandom
    {
        int Range(int minInclusive, int maxExclusive);

        // A number in [0, 1).
        float Value();
    }
}
