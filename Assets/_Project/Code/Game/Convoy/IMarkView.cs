using UnityEngine;

namespace ConvoyPrototype.Game.Convoy
{
    // Draws a mark on one robot.
    public interface IMarkView
    {
        // position: the robot's centre, world units.
        void Show(Vector2 position);

        void Hide();
    }
}
