using System.Collections.Generic;
using ConvoyPrototype.Game.Palette;
using UnityEngine;

namespace ConvoyPrototype.Game.Convoy
{
    // Draws the convoy's robots.
    public interface IConvoyView
    {
        // Shows one unhit robot per module, in module order, and hides the rest.
        void Show(IReadOnlyList<ConvoyModule> modules);

        // angle: degrees from +X, counter-clockwise. bodyScale: the body's size, 1 at rest.
        void Place(int index, Vector2 position, float angle, float bodyScale);

        // Sizes an explosive robot's hot core, 1 at rest; the others have none.
        void ScaleCore(int index, float scale);

        // Hides one robot until the next Show.
        void Hide(int index);

        // Shows one robot's HP bar filled to fraction (0..1) in the fill role's colour.
        void ShowHp(int index, float fraction, PaletteRole fillRole);

        void SetFlash(int index, bool isOn);

        // Shows an explosive robot's blast radius, world units; it hides with the robot.
        void ShowBlastRadius(int index, float radius);
    }
}
