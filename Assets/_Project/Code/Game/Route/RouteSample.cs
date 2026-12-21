using UnityEngine;

namespace ConvoyPrototype.Game.Route
{
    // A point on the route in world units and the unit direction the route runs there.
    public readonly struct RouteSample
    {
        public RouteSample(Vector2 position, Vector2 direction)
        {
            Position = position;
            Direction = direction;
        }

        public Vector2 Position { get; }

        public Vector2 Direction { get; }
    }
}
