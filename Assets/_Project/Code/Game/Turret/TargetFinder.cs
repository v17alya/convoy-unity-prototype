using System.Collections.Generic;
using ConvoyPrototype.Game.Convoy;

namespace ConvoyPrototype.Game.Turret
{
    // The robot a shot would hit now: the first living module the aim ray crosses, by the robot's hit radius.
    public static class TargetFinder
    {
        // Null when the ray crosses no living module.
        public static ConvoyModule? Find(in AimRay ray, IReadOnlyList<ConvoyModule> modules)
        {
            ConvoyModule? target = null;
            float nearest = float.MaxValue;
            for (int i = 0; i < modules.Count; i++)
            {
                ConvoyModule module = modules[i];
                if (module.IsAlive
                    && SegmentCircle.FirstHit(ray.From, ray.To, module.Position, module.Robot.Radius, out float at)
                    && at < nearest)
                {
                    nearest = at;
                    target = module;
                }
            }

            return target;
        }
    }
}
