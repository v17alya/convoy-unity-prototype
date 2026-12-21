namespace ConvoyPrototype.Game.Run
{
    // How long the current run has been played, in game seconds.
    public interface IRunClock
    {
        float Elapsed { get; }
    }
}
