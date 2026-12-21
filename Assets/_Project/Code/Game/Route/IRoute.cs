namespace ConvoyPrototype.Game.Route
{
    // The path the convoy follows, measured by distance from its start in world units.
    public interface IRoute
    {
        float Length { get; }

        // Before the start the route continues straight back along its first segment; past the end it stays at the end.
        RouteSample Sample(float distance);
    }
}
