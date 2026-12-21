using UnityEngine;

namespace ConvoyPrototype.Game.Turret
{
    // Takes the turret's shots while the game has no bullets to fly: they go nowhere.
    public sealed class NoBullets : IBulletSink
    {
        public void Spawn(Vector2 origin, Vector2 direction)
        {
        }
    }
}
