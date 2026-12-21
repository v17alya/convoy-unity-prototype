using UnityEngine;

namespace ConvoyPrototype.Game.Feel
{
    // The reactor's centre in the world. The route ends at the top of its core, not at its centre.
    public sealed class ReactorPlace
    {
        public ReactorPlace(Vector2 position)
        {
            Position = position;
        }

        public Vector2 Position { get; }
    }
}
