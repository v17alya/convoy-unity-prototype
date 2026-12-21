using UnityEngine;

namespace ConvoyPrototype.Game.Turret
{
    // Draws the bullets in flight.
    public interface IBulletsView
    {
        // Shows this many dots and hides the rest.
        void Show(int count);

        void Place(int index, Vector2 position);
    }
}
