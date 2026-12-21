using UnityEngine;

namespace ConvoyPrototype.Game.Turret
{
    // Turns a held finger into the barrel's angle, one way per control mode.
    public interface IAimInput
    {
        // The barrel's angle after a frame of the hold, in degrees from +X within ±180, from its angle before the
        // frame; the target is the world point the aim line runs toward.
        float Aim(float angle, float deltaTime, out Vector2 target);
    }
}
