using UnityEngine;

namespace ConvoyPrototype.Game.Convoy
{
    // One robot of the convoy: where it is along the route and in the world.
    public sealed class ConvoyModule
    {
        public ConvoyModule(int index, RobotConfig robot)
        {
            Index = index;
            Robot = robot;
        }

        // Place in the chain from the head, 0 first.
        public int Index { get; }

        public RobotConfig Robot { get; }

        // World units along the route; negative while the robot is still behind the route's start.
        public float Distance { get; internal set; }

        public Vector2 Position { get; internal set; }

        // Unit direction the route runs at the robot.
        public Vector2 Direction { get; internal set; }

        public bool IsAlive { get; internal set; } = true;
    }
}
