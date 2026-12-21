namespace ConvoyPrototype.Game.Field
{
    // Shakes the camera for a moment.
    public interface ICameraShake
    {
        // amplitude: the largest offset at the start, world units; it dies out over the duration, real seconds.
        void Shake(float amplitude, float duration);
    }
}
