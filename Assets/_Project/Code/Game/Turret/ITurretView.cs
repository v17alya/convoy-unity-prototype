using UnityEngine;

namespace ConvoyPrototype.Game.Turret
{
    // Draws the turret.
    public interface ITurretView
    {
        // angle: the barrel's direction, degrees from +X, counter-clockwise. recoil: how far the barrel is kicked
        // back along itself, world units.
        void Place(Vector2 position, float angle, float recoil);
    }
}
