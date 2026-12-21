using System;
using System.Collections.Generic;
using UnityEngine;

namespace ConvoyPrototype.Game.Route
{
    // A route through straight segments between points. Sampling finds the segment by binary search over the
    // cumulative lengths and allocates nothing.
    public sealed class PolylineRoute : IRoute
    {
        private readonly Vector2[] _points;
        private readonly Vector2[] _directions;
        private readonly float[] _distances;

        public PolylineRoute(IReadOnlyList<Vector2> points)
        {
            if (points.Count < 2)
            {
                throw new ArgumentException("A route needs at least two points.", nameof(points));
            }

            int count = points.Count;
            _points = new Vector2[count];
            _directions = new Vector2[count - 1];
            _distances = new float[count];
            Vector2 lastDirection = Vector2.right;
            bool hasDirection = false;
            for (int i = 0; i < count; i++)
            {
                _points[i] = points[i];
                if (i == 0)
                {
                    continue;
                }

                Vector2 segment = _points[i] - _points[i - 1];
                float length = segment.magnitude;
                _distances[i] = _distances[i - 1] + length;

                // A zero-length segment keeps the direction before it; those at the start take the first real one.
                // A route with no length at all points right.
                if (length > 0f)
                {
                    lastDirection = segment / length;
                    if (!hasDirection)
                    {
                        hasDirection = true;
                        for (int j = 0; j < i - 1; j++)
                        {
                            _directions[j] = lastDirection;
                        }
                    }
                }

                _directions[i - 1] = lastDirection;
            }

            Length = _distances[count - 1];
        }

        public float Length { get; }

        public RouteSample Sample(float distance)
        {
            if (distance <= 0f)
            {
                return new RouteSample(_points[0] + _directions[0] * distance, _directions[0]);
            }

            int last = _points.Length - 1;
            if (distance >= Length)
            {
                return new RouteSample(_points[last], _directions[last - 1]);
            }

            // The segment i whose start is the last cumulative distance not above the given one.
            int low = 0;
            int high = last - 1;
            while (low < high)
            {
                int middle = (low + high + 1) / 2;
                if (_distances[middle] <= distance)
                {
                    low = middle;
                }
                else
                {
                    high = middle - 1;
                }
            }

            float along = distance - _distances[low];
            return new RouteSample(_points[low] + _directions[low] * along, _directions[low]);
        }
    }
}
