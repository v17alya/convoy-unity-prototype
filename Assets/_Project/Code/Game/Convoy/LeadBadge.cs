using System.Collections.Generic;
using UnityEngine;

namespace ConvoyPrototype.Game.Convoy
{
    // Where the lead mark's "!" badge goes on the upper arc around the lead. A spot is clear when the badge misses the
    // lead's own HP bar and every other living robot. A badge keeps its spot while the spot is clear; when something
    // covers it, the badge moves to the clear angle nearest to the preferred one (or the one with the most room), and
    // once the preferred spot has stayed clear for a short while it heads back there. The shown angle follows the
    // target with a smooth, speed-capped damping, so it eases in and out.
    public static class LeadBadge
    {
        // leadBar: the lead's HP bar relative to the lead's centre. preferredClearTime: how long the preferred spot
        // has been clear, kept by the caller between frames.
        public static float TargetAngle(ConvoyModule lead, IReadOnlyList<ConvoyModule> modules, Rect leadBar, LeadMarkConfig config, float currentTarget, bool hasCurrent, ref float preferredClearTime, float deltaTime)
        {
            float preferred = Mathf.Clamp(config.PreferredAngle, config.MinAngle, config.MaxAngle);
            bool preferredIsClear = IsClear(lead, modules, leadBar, config, preferred);
            preferredClearTime = preferredIsClear ? preferredClearTime + deltaTime : 0f;

            if (preferredIsClear && (!hasCurrent || currentTarget == preferred || preferredClearTime >= config.ReturnDwell))
            {
                return preferred;
            }

            if (hasCurrent && currentTarget >= config.MinAngle && currentTarget <= config.MaxAngle
                && IsClear(lead, modules, leadBar, config, currentTarget))
            {
                return currentTarget;
            }

            return Best(lead, modules, leadBar, config, preferred);
        }

        // One frame of motion toward the target; velocity is kept by the caller between frames. Both angles lie on
        // the arc, which spans less than half a turn, and the damping doesn't overshoot, so the badge stays on it.
        public static float Step(float shown, float target, ref float velocity, LeadMarkConfig config, float deltaTime)
        {
            return Mathf.SmoothDampAngle(shown, target, ref velocity, config.SmoothTime, config.MaxAngularSpeed, deltaTime);
        }

        // From the lead's centre to the badge's centre.
        public static Vector2 Offset(float angle, float distance)
        {
            float radians = angle * Mathf.Deg2Rad;
            return new Vector2(Mathf.Cos(radians), Mathf.Sin(radians)) * distance;
        }

        // The gap between the badge at this angle and the edge of the lead's HP bar.
        public static float BarClearance(Rect leadBar, LeadMarkConfig config, float angle)
        {
            Vector2 badge = Offset(angle, config.BadgeOffset);
            float dx = Mathf.Max(Mathf.Abs(badge.x - leadBar.center.x) - leadBar.width * 0.5f, 0f);
            float dy = Mathf.Max(Mathf.Abs(badge.y - leadBar.center.y) - leadBar.height * 0.5f, 0f);
            return Mathf.Sqrt(dx * dx + dy * dy) - config.BadgeRadius;
        }

        // The clear candidate nearest to the preferred angle, else the candidate with the most room.
        private static float Best(ConvoyModule lead, IReadOnlyList<ConvoyModule> modules, Rect leadBar, LeadMarkConfig config, float preferred)
        {
            float best = preferred;
            bool found = false;
            float roomiest = preferred;
            float mostRoom = float.NegativeInfinity;
            int count = Mathf.Max(2, config.CandidateCount);
            for (int i = 0; i < count; i++)
            {
                float angle = Mathf.Lerp(config.MinAngle, config.MaxAngle, i / (float)(count - 1));
                float room = Clearance(lead, modules, leadBar, config, angle);
                if (room > mostRoom)
                {
                    mostRoom = room;
                    roomiest = angle;
                }

                if (room > config.ClearanceMargin && (!found || Mathf.Abs(angle - preferred) < Mathf.Abs(best - preferred)))
                {
                    best = angle;
                    found = true;
                }
            }

            return found ? best : roomiest;
        }

        private static bool IsClear(ConvoyModule lead, IReadOnlyList<ConvoyModule> modules, Rect leadBar, LeadMarkConfig config, float angle)
        {
            return Clearance(lead, modules, leadBar, config, angle) > config.ClearanceMargin;
        }

        // The gap between the badge at this angle and the nearest obstacle: the lead's HP bar or another living
        // robot's edge.
        private static float Clearance(ConvoyModule lead, IReadOnlyList<ConvoyModule> modules, Rect leadBar, LeadMarkConfig config, float angle)
        {
            Vector2 badge = lead.Position + Offset(angle, config.BadgeOffset);
            float room = BarClearance(leadBar, config, angle);
            for (int i = 0; i < modules.Count; i++)
            {
                ConvoyModule module = modules[i];
                if (module == lead || !module.IsAlive)
                {
                    continue;
                }

                float gap = Vector2.Distance(badge, module.Position) - module.Robot.Radius - config.BadgeRadius;
                room = Mathf.Min(room, gap);
            }

            return room;
        }
    }
}
