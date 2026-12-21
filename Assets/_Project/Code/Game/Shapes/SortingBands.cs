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
        public const int AimLine = -30;
        public const int Bullets = -20;
        public const int BlastRadius = -10;
        public const int Robots = 0;
        public const int RobotHud = 10;
        public const int Lead = 12;
        public const int Target = 14;

        // Effects drawn each frame: sparks, numbers, shards, rings, the reactor's danger.
        public const int Effects = 16;
        public const int Turret = 20;
    }
}
