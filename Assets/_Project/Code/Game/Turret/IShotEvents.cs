using System;
using UnityEngine;

namespace ConvoyPrototype.Game.Turret
{
    // Tells when the turret fires.
    public interface IShotEvents
    {
        // Raised for every shot: from the barrel's tip, along the unit direction it flies.
        event Action<Vector2, Vector2>? Fired;
    }
}
