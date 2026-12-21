using System;

namespace ConvoyPrototype.Game.Run
{
    // Stands in for the convoy until the game has one: no modules, no shots, and nothing ever changes.
    public sealed class NoConvoy : IModuleRoster, IShotStats
    {
        public event Action? Changed
        {
            add { }
            remove { }
        }

        public int Total => 0;

        public int DestroyedByExplosion => 0;

        public int Fired => 0;

        public int Hits => 0;

        public bool IsExplosive(int index)
        {
            return false;
        }

        public bool IsDestroyed(int index)
        {
            return false;
        }
    }
}
