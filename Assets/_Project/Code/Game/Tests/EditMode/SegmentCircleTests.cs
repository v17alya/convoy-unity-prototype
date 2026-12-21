using ConvoyPrototype.Game.Turret;
using NUnit.Framework;
using UnityEngine;

namespace ConvoyPrototype.Game.Tests
{
    public sealed class SegmentCircleTests
    {
        private const float Tolerance = 1e-4f;

        public enum Case
        {
            ThroughTheCentre = 0,
            GrazeWithinTheRadius = 1,
            PassBeside = 2,
            StartInside = 3,
            CircleBehindTheStart = 4,
            CircleBeyondTheEnd = 5,
        }

        // A circle of radius 1 at (5, 0); every segment but one runs along +X.
        [TestCase(Case.ThroughTheCentre, true, 4f, Description = "A segment through the centre touches the near rim.")]
        [TestCase(Case.GrazeWithinTheRadius, true, 4.2f, Description = "A segment 0.6 off the centre still touches, 0.8 short of the centre's x.")]
        [TestCase(Case.PassBeside, false, 0f, Description = "A segment 1.2 off the centre misses.")]
        [TestCase(Case.StartInside, true, 0f, Description = "A start inside the circle hits at once.")]
        [TestCase(Case.CircleBehindTheStart, false, 0f, Description = "A circle behind the start is missed.")]
        [TestCase(Case.CircleBeyondTheEnd, false, 0f, Description = "A circle past the segment's end is not reached yet.")]
        public void FirstHitFindsWhereTheSegmentFirstTouchesTheCircle(Case segment, bool isHit, float distance)
        {
            (Vector2 start, Vector2 end) = segment switch
            {
                Case.ThroughTheCentre => (Vector2.zero, new Vector2(10f, 0f)),
                Case.GrazeWithinTheRadius => (new Vector2(0f, 0.6f), new Vector2(10f, 0.6f)),
                Case.PassBeside => (new Vector2(0f, 1.2f), new Vector2(10f, 1.2f)),
                Case.StartInside => (new Vector2(5.5f, 0f), new Vector2(10f, 0f)),
                Case.CircleBehindTheStart => (new Vector2(7f, 0f), new Vector2(10f, 0f)),
                Case.CircleBeyondTheEnd => (Vector2.zero, new Vector2(3.9f, 0f)),
                _ => throw new System.ArgumentOutOfRangeException(nameof(segment)),
            };

            bool hit = SegmentCircle.FirstHit(start, end, new Vector2(5f, 0f), 1f, out float at);

            Assert.That(hit, Is.EqualTo(isHit));
            if (isHit)
            {
                Assert.That(at, Is.EqualTo(distance).Within(Tolerance));
            }
        }
    }
}
