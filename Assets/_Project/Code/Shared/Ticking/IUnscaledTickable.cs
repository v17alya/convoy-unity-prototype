namespace ConvoyPrototype.Shared.Ticking
{
    // A plain class that runs every frame on real time: input and timers that a slow-down or a pause must not stretch.
    // The ticker calls these before every ITickable of the frame, in registration order.
    public interface IUnscaledTickable
    {
        // unscaledDeltaTime: seconds since the last frame, whatever the game's time scale.
        void UnscaledTick(float unscaledDeltaTime);
    }
}
