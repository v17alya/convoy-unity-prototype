namespace ConvoyPrototype.Game.Run
{
    // The turret's shots in the current run as the screens read them: how many it fired and how many hit a module.
    public interface IShotStats
    {
        int Fired { get; }

        int Hits { get; }
    }
}
