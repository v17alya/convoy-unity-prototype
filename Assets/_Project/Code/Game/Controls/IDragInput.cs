using System;
using UnityEngine;

namespace ConvoyPrototype.Game.Controls
{
    // One-finger drag as gameplay reads it. The delta is measured in screen heights, so a swipe feels the same on
    // every resolution.
    public interface IDragInput
    {
        // Fires once when a drag starts. A second finger taking over a drag doesn't fire it.
        event Action? Pressed;

        bool IsHeld { get; }

        // The finger's movement since the last frame, in screen heights; zero when nothing is held.
        Vector2 Delta { get; }

        // The held finger's place in screen pixels; after a release, where it was last.
        Vector2 Position { get; }
    }
}
