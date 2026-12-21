namespace ConvoyPrototype.Shared.Ticking
{
    // Runs after every ITickable of the frame: views that follow what the simulation moved.
    public interface ILateTickable
    {
        // deltaTime: seconds since the last frame, scaled by the game's time scale.
        void LateTick(float deltaTime);
    }
}
