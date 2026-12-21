using UnityEngine;

namespace ConvoyPrototype.Game.Turret
{
    // Draws the aim line.
    public interface IAimLineView
    {
        // A line between two world points.
        void Show(Vector2 from, Vector2 to);

        void Hide();
    }
}
