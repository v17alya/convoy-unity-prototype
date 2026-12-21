using UnityEngine;

namespace ConvoyPrototype.Game.Turret
{
    // The ray the turret aims along: from the barrel's length out from the turret toward the aim target, through it
    // and on to the edge of the visible rect. A target nearer than the tip starts the ray at the target, so the ray
    // still passes through it. The aim line draws this ray and the target finder searches it.
    public readonly struct AimRay
    {
        public AimRay(Vector2 from, Vector2 direction, float length)
        {
            From = from;
            Direction = direction;
            Length = length;
        }

        public Vector2 From { get; }

        // Unit length.
        public Vector2 Direction { get; }

        public float Length { get; }

        public Vector2 To => From + Direction * Length;

        // False when the target sits on the turret or the ray starts outside the rect.
        public static bool TryCast(Vector2 turret, Vector2 target, float barrelLength, Rect visible, out AimRay ray)
        {
            ray = default;
            Vector2 toTarget = target - turret;
            if (toTarget.sqrMagnitude < 1e-8f)
            {
                return false;
            }

            float distance = toTarget.magnitude;
            Vector2 direction = toTarget / distance;
            Vector2 from = turret + direction * Mathf.Min(barrelLength, distance);
            float exit = Exit(visible, from, direction);
            if (exit <= 0f)
            {
                return false;
            }

            ray = new AimRay(from, direction, exit);
            return true;
        }

        // How far a ray from a point inside the rect runs before it leaves it.
        private static float Exit(Rect rect, Vector2 from, Vector2 direction)
        {
            float exit = float.MaxValue;
            if (direction.x > 0f)
            {
                exit = Mathf.Min(exit, (rect.xMax - from.x) / direction.x);
            }
            else if (direction.x < 0f)
            {
                exit = Mathf.Min(exit, (rect.xMin - from.x) / direction.x);
            }

            if (direction.y > 0f)
            {
                exit = Mathf.Min(exit, (rect.yMax - from.y) / direction.y);
            }
            else if (direction.y < 0f)
            {
                exit = Mathf.Min(exit, (rect.yMin - from.y) / direction.y);
            }

            return exit;
        }
    }
}
