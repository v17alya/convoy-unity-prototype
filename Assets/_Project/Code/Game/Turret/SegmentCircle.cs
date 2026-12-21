using UnityEngine;

namespace ConvoyPrototype.Game.Turret
{
    // Where a moving point first touches a circle: the swept test that keeps a fast bullet from passing through a
    // target between two frames.
    public static class SegmentCircle
    {
        // True when the segment from start to end touches the circle; distance is how far from start it first does,
        // 0 when start is already inside. A circle wholly behind start is missed.
        public static bool FirstHit(Vector2 start, Vector2 end, Vector2 centre, float radius, out float distance)
        {
            distance = 0f;
            Vector2 fromCentre = start - centre;
            float outside = fromCentre.sqrMagnitude - radius * radius;
            if (outside <= 0f)
            {
                return true;
            }

            Vector2 segment = end - start;
            float length = segment.magnitude;
            if (length <= 0f)
            {
                return false;
            }

            Vector2 direction = segment / length;
            float along = Vector2.Dot(fromCentre, direction);
            float discriminant = along * along - outside;
            if (discriminant < 0f)
            {
                return false;
            }

            distance = -along - Mathf.Sqrt(discriminant);
            return distance >= 0f && distance <= length;
        }
    }
}
