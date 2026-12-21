namespace ConvoyPrototype.Game.Run
{
    // How close the run is to being lost, for the screens and effects that warn of it.
    public interface IReactorDanger
    {
        // Seconds until the living module farthest along the route reaches the reactor at the chain's speed; positive
        // infinity while no run is played or no module is alive.
        float SecondsToImpact { get; }
    }
}
