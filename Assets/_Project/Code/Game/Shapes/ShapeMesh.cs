using System.Collections.Generic;
using UnityEngine;

namespace ConvoyPrototype.Game.Shapes
{
    // Builders of flat neon shapes around the local origin, in world units, appended to a ShapeBuffer. A stroke's
    // radius is its centre line; its width is measured across the stroke. Closed strokes repeat their first pair of
    // vertices at the end, so the distance along them, and with it the dash pattern, runs on across the seam.
    public static class ShapeMesh
    {
        // The chord of a circle's segment: about 4 mockup px, small enough that a ring reads as round.
        private const float CircleSegmentLength = 0.05f;
        private const int MinCircleSegments = 16;
        private const int MaxCircleSegments = 256;

        // A sharp polyline corner keeps its miter to 4 half-widths at most.
        private const float MinMiterCos = 0.25f;

        public static int CircleSegments(float radius)
        {
            int segments = Mathf.CeilToInt(2f * Mathf.PI * radius / CircleSegmentLength);
            return Mathf.Clamp(segments, MinCircleSegments, MaxCircleSegments);
        }

        public static void PolygonOutline(ShapeBuffer buffer, int sides, float radius, float width, float rotation, Color color, float dashPeriod = 0f, float dashOn = 0f)
        {
            sides = Mathf.Max(3, sides);
            float halfStep = Mathf.PI / sides;

            // Each corner moves along its radius so the sides keep the full width.
            float miter = width * 0.5f / Mathf.Cos(halfStep);
            float outer = radius + miter;
            float inner = Mathf.Max(0f, radius - miter);
            float side = 2f * radius * Mathf.Sin(halfStep);
            float start = rotation * Mathf.Deg2Rad;
            FitDash(side * sides, true, ref dashPeriod, ref dashOn);

            int previousOuter = -1;
            int previousInner = -1;
            for (int i = 0; i <= sides; i++)
            {
                float angle = start + 2f * halfStep * i;
                var direction = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
                float along = side * i;
                int outerIndex = buffer.AddVertex(direction * outer, color, new Vector4(1f, along, dashPeriod, dashOn));
                int innerIndex = buffer.AddVertex(direction * inner, color, new Vector4(-1f, along, dashPeriod, dashOn));
                if (i > 0)
                {
                    buffer.AddQuad(previousOuter, previousInner, outerIndex, innerIndex);
                }

                previousOuter = outerIndex;
                previousInner = innerIndex;
            }
        }

        public static void CircleOutline(ShapeBuffer buffer, float radius, float width, Color color, float dashPeriod = 0f, float dashOn = 0f)
        {
            PolygonOutline(buffer, CircleSegments(radius), radius, width, 0f, color, dashPeriod, dashOn);
        }

        public static void PolygonFill(ShapeBuffer buffer, int sides, float radius, float rotation, Color color)
        {
            sides = Mathf.Max(3, sides);
            float step = 2f * Mathf.PI / sides;
            float start = rotation * Mathf.Deg2Rad;
            int centre = buffer.AddVertex(Vector2.zero, color, Vector4.zero);
            int first = centre + 1;
            for (int i = 0; i < sides; i++)
            {
                float angle = start + step * i;
                buffer.AddVertex(new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * radius, color, Vector4.zero);
                buffer.AddTriangle(centre, first + i, first + (i + 1) % sides);
            }
        }

        // A disc whose alpha falls from the colour's alpha at the centre to 0 at the rim: a soft glow.
        public static void RadialDisc(ShapeBuffer buffer, float radius, Color color)
        {
            int segments = CircleSegments(radius);
            float step = 2f * Mathf.PI / segments;
            Color rim = color;
            rim.a = 0f;
            int centre = buffer.AddVertex(Vector2.zero, color, Vector4.zero);
            int first = centre + 1;
            for (int i = 0; i < segments; i++)
            {
                float angle = step * i;
                buffer.AddVertex(new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * radius, rim, Vector4.zero);
                buffer.AddTriangle(centre, first + i, first + (i + 1) % segments);
            }
        }

        // A stroke through the points with mitered corners; uv0.y is the distance from the first point. An open stroke
        // may end in round caps: half discs whose rim fades through the same anti-aliasing as the stroke's edges.
        public static void PolylineStrip(ShapeBuffer buffer, IReadOnlyList<Vector2> points, float width, bool closed, Color color, float dashPeriod = 0f, float dashOn = 0f, bool roundCaps = false)
        {
            int count = points.Count;
            if (count < 2)
            {
                return;
            }

            float half = width * 0.5f;
            int pairs = closed ? count + 1 : count;
            float length = 0f;
            if (closed && dashPeriod > 0f)
            {
                for (int i = 0; i < count; i++)
                {
                    length += Vector2.Distance(points[i], points[(i + 1) % count]);
                }
            }

            FitDash(length, closed, ref dashPeriod, ref dashOn);
            float along = 0f;
            int previousLeft = -1;
            int previousRight = -1;
            for (int i = 0; i < pairs; i++)
            {
                int index = i % count;
                Vector2 point = points[index];
                if (i > 0)
                {
                    along += Vector2.Distance(points[i - 1], point);
                }

                Vector2 offset = MiterOffset(points, index, closed, half);
                int left = buffer.AddVertex(point + offset, color, new Vector4(1f, along, dashPeriod, dashOn));
                int right = buffer.AddVertex(point - offset, color, new Vector4(-1f, along, dashPeriod, dashOn));
                if (i > 0)
                {
                    buffer.AddQuad(previousLeft, previousRight, left, right);
                }

                previousLeft = left;
                previousRight = right;
            }

            if (closed || !roundCaps)
            {
                return;
            }

            // At an open end the miter offset is the end segment's left normal, so turning it gives the way out.
            Vector2 startOffset = MiterOffset(points, 0, false, half);
            Vector2 endOffset = MiterOffset(points, count - 1, false, half);
            RoundCap(buffer, points[0], startOffset, Left(startOffset), color, new Vector4(1f, 0f, dashPeriod, dashOn));
            RoundCap(buffer, points[count - 1], endOffset, -Left(endOffset), color, new Vector4(1f, along, dashPeriod, dashOn));
        }

        // A half disc from the left edge (offset) round through the outward side to the right edge, fanned from the
        // end point. The rim is the stroke's edge (uv0.x 1), the centre its middle (0).
        private static void RoundCap(ShapeBuffer buffer, Vector2 point, Vector2 offset, Vector2 outward, Color color, Vector4 rimUv)
        {
            float radius = offset.magnitude;
            if (radius <= 0f)
            {
                return;
            }

            int segments = Mathf.Max(2, CircleSegments(radius) / 2);
            int centre = buffer.AddVertex(point, color, new Vector4(0f, rimUv.y, rimUv.z, rimUv.w));
            for (int i = 0; i <= segments; i++)
            {
                float angle = Mathf.PI * i / segments;
                int rim = buffer.AddVertex(point + offset * Mathf.Cos(angle) + outward * Mathf.Sin(angle), color, rimUv);
                if (i > 0)
                {
                    buffer.AddTriangle(centre, rim - 1, rim);
                }
            }
        }

        // A dash as long as its period, or with no length set, is a solid stroke. A closed stroke stretches its period
        // and dash alike to a whole number of periods, so the gap at the seam matches the others.
        private static void FitDash(float length, bool closed, ref float period, ref float on)
        {
            if (period <= 0f || on <= 0f || on >= period)
            {
                period = 0f;
                on = 0f;
                return;
            }

            if (!closed || length <= 0f)
            {
                return;
            }

            float count = Mathf.Max(1f, Mathf.Round(length / period));
            float scale = length / (count * period);
            period *= scale;
            on *= scale;
        }

        // The offset from a point to the left edge of the stroke.
        private static Vector2 MiterOffset(IReadOnlyList<Vector2> points, int index, bool closed, float half)
        {
            int count = points.Count;
            bool hasPrevious = closed || index > 0;
            bool hasNext = closed || index < count - 1;
            Vector2 point = points[index];
            Vector2 incoming = hasPrevious ? (point - points[(index - 1 + count) % count]).normalized : Vector2.zero;
            Vector2 outgoing = hasNext ? (points[(index + 1) % count] - point).normalized : Vector2.zero;
            if (incoming == Vector2.zero)
            {
                incoming = outgoing;
            }

            if (outgoing == Vector2.zero)
            {
                outgoing = incoming;
            }

            Vector2 normalOut = Left(outgoing);
            Vector2 miter = Left(incoming) + normalOut;
            if (miter.sqrMagnitude < 1e-6f)
            {
                return normalOut * half;
            }

            miter.Normalize();
            return miter * (half / Mathf.Max(Vector2.Dot(miter, normalOut), MinMiterCos));
        }

        private static Vector2 Left(Vector2 direction)
        {
            return new Vector2(-direction.y, direction.x);
        }
    }
}
