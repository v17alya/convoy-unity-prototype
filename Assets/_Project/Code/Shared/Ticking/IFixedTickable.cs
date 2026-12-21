namespace ConvoyPrototype.Shared.Ticking
{
    // Runs on the fixed time step.
    public interface IFixedTickable
    {
        // deltaTime: the fixed step, in seconds.
        void FixedTick(float deltaTime);
    }
}
