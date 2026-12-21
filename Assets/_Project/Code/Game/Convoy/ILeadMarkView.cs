using UnityEngine;

namespace ConvoyPrototype.Game.Convoy
{
    // The red ring and "!" badge on the lead robot.
    public interface ILeadMarkView : IMarkView
    {
        // offset: from the robot's centre to the badge's centre, world units; the badge stays upright.
        void PlaceBadge(Vector2 offset);
    }
}
