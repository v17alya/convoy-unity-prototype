namespace ConvoyPrototype.UI.Screens
{
    // A finished run's numbers on the end screen's card.
    public readonly struct EndStats
    {
        public EndStats(float seconds, int fired, int hits, int destroyed, int total, int destroyedByExplosion)
        {
            Seconds = seconds;
            Fired = fired;
            Hits = hits;
            Destroyed = destroyed;
            Total = total;
            DestroyedByExplosion = destroyedByExplosion;
        }

        public float Seconds { get; }

        public int Fired { get; }

        public int Hits { get; }

        public int Destroyed { get; }

        public int Total { get; }

        public int DestroyedByExplosion { get; }
    }
}
