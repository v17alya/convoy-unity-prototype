using System;

namespace ConvoyPrototype.Game.Run
{
    // The convoy's modules as the screens read them: how many, which one is explosive, which are destroyed.
    public interface IModuleRoster
    {
        // Raised when the modules change: one destroyed, or a new convoy after a restart.
        event Action? Changed;

        int Total { get; }

        // Modules destroyed by a blast rather than by a shot.
        int DestroyedByExplosion { get; }

        bool IsExplosive(int index);

        bool IsDestroyed(int index);
    }
}
