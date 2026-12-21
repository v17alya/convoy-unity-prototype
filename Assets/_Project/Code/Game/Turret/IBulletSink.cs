using UnityEngine;

namespace ConvoyPrototype.Game.Turret
{
    // Takes the turret's shots.
    public interface IBulletSink
    {
        // origin: the barrel's tip, world units; direction: a unit vector along the barrel.
        void Spawn(Vector2 origin, Vector2 direction);
    }
}
