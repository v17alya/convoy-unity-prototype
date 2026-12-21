using System.Collections.Generic;
using UnityEngine;

namespace ConvoyPrototype.Game.Convoy
{
    // Draws the convoy's robots.
    public interface IConvoyView
    {
        // Shows one robot per module, in module order, and hides the rest.
        void Show(IReadOnlyList<ConvoyModule> modules);

        // angle: degrees from +X, counter-clockwise.
        void Place(int index, Vector2 position, float angle);

        // Hides one robot until the next Show.
        void Hide(int index);
    }
}
