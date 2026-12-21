using UnityEngine;

namespace ConvoyPrototype.Game.Convoy
{
    // One robot of the convoy: where it is along the route and in the world, and the HP it has left.
    public sealed class ConvoyModule
    {
        public ConvoyModule(int index, RobotConfig robot)
            : this(index, robot, robot.Hp)
        {
        }

        // maxHp: the full HP this run gives the robot, at least 1.
        public ConvoyModule(int index, RobotConfig robot, int maxHp)
        {
            Index = index;
            Robot = robot;
            MaxHp = Mathf.Max(1, maxHp);
            Hp = MaxHp;
        }

        // Place in the chain from the head, 0 first.
        public int Index { get; }

        public RobotConfig Robot { get; }

        // The HP the module starts with.
        public int MaxHp { get; }

        // World units along the route; negative while the robot is still behind the route's start.
        public float Distance { get; internal set; }

        public Vector2 Position { get; internal set; }

        // Unit direction the route runs at the robot.
        public Vector2 Direction { get; internal set; }

        // Starts at the full HP; the module is destroyed at 0 or below.
        public int Hp { get; internal set; }

        // The HP left as a share of the full HP, 0..1.
        public float HpFraction => Mathf.Clamp01((float)Hp / MaxHp);

        public bool IsAlive { get; internal set; } = true;
    }
}
