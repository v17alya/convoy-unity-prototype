using System.Collections.Generic;
using ConvoyPrototype.Game.Route;
using NUnit.Framework;
using UnityEngine;

namespace ConvoyPrototype.Game.Tests
{
    public sealed class PolylineRouteTests
    {
        private const float Tolerance = 1e-4f;

        private PolylineRoute _route = null!;

        [SetUp]
        public void SetUp()
        {
            // Right 3, then up 4: 7 in all.
            _route = new PolylineRoute(new List<Vector2> { new Vector2(0f, 0f), new Vector2(3f, 0f), new Vector2(3f, 4f) });
        }

        [Test]
        public void TheLengthIsTheSumOfTheSegments()
        {
            Assert.That(_route.Length, Is.EqualTo(7f).Within(Tolerance));
        }

        [Test]
        public void ADistanceInTheSecondSegmentGivesThePointOnItAndItsDirection()
        {
            RouteSample sample = _route.Sample(5f);

            AssertVector(sample.Position, new Vector2(3f, 2f));
            AssertVector(sample.Direction, new Vector2(0f, 1f));
        }

        [TestCase(false, Description = "Behind the start along the first segment.")]
        [TestCase(true, Description = "A zero-length first segment takes the direction of the first one with a length.")]
        public void ANegativeDistanceExtendsBehindTheStart(bool hasLeadingZeroSegment)
        {
            // Up 3, then right 4.
            var points = new List<Vector2> { new Vector2(0f, 0f), new Vector2(0f, 3f), new Vector2(4f, 3f) };
            if (hasLeadingZeroSegment)
            {
                points.Insert(0, points[0]);
            }

            RouteSample sample = new PolylineRoute(points).Sample(-2f);

            AssertVector(sample.Position, new Vector2(0f, -2f));
            AssertVector(sample.Direction, new Vector2(0f, 1f));
        }

        [Test]
        public void ADistancePastTheEndStaysAtTheEnd()
        {
            RouteSample sample = _route.Sample(10f);

            AssertVector(sample.Position, new Vector2(3f, 4f));
            AssertVector(sample.Direction, new Vector2(0f, 1f));
        }

        private static void AssertVector(Vector2 actual, Vector2 expected)
        {
            Assert.That(actual.x, Is.EqualTo(expected.x).Within(Tolerance));
            Assert.That(actual.y, Is.EqualTo(expected.y).Within(Tolerance));
        }
    }
}
