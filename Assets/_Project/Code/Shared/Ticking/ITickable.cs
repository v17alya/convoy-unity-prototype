namespace ConvoyPrototype.Shared.Ticking
{
    // A plain class that runs every frame. The ticker calls the registered ones in registration order.
    public interface ITickable
    {
        // deltaTime: seconds since the last frame, scaled by the game's time scale.
        void Tick(float deltaTime);
    }
}
