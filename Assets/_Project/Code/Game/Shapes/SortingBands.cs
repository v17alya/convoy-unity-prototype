namespace ConvoyPrototype.Game.Shapes
{
    // Order in Layer of the world's shapes, back to front. Shapes share one transparent material, so this order is
    // the only thing that decides what draws over what.
    public static class SortingBands
    {
        public const int Grid = -100;
        public const int RouteGlow = -60;
        public const int Route = -50;
        public const int Reactor = -40;
        public const int Robots = 0;
    }
}
