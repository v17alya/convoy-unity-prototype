using UnityEngine;

namespace ConvoyPrototype.Game.Field
{
    // Where the screen sits in the world: what gameplay needs of the camera.
    public interface IFieldSpace
    {
        // The world rect the camera shows.
        Rect VisibleRect { get; }

        Vector2 ScreenToWorld(Vector2 screen);
    }
}
