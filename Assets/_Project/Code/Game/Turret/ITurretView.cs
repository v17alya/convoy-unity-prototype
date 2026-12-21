using UnityEngine;

namespace ConvoyPrototype.Game.Turret
{
    // Draws the turret.
    public interface ITurretView
    {
        // angle: the barrel's direction, degrees from +X, counter-clockwise.
        void Place(Vector2 position, float angle);
    }
}
