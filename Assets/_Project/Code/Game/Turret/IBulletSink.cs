using UnityEngine;

namespace ConvoyPrototype.Game.Turret
{
    // Takes the turret's shots.
    public interface IBulletSink
    {
        // origin: the barrel's tip, world units; direction: a unit vector along the barrel; age: seconds since the
        // shot was due, so the shots of one long frame fly spread out as if each had left on time.
        void Spawn(Vector2 origin, Vector2 direction, float age);
    }
}
