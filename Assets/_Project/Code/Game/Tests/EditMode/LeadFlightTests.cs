using ConvoyPrototype.Game.Convoy;
using NUnit.Framework;
using UnityEngine;

namespace ConvoyPrototype.Game.Tests
{
    public sealed class LeadFlightTests
    {
        private static readonly Vector2 s_from = new Vector2(1f, 2f);
        private static readonly Vector2 s_to = new Vector2(-1f, 2.5f);

        [Test]
        public void TheFlightStartsAtTheOldLeadAndEndsAtTheNew()
        {
            Assert.That(Vector2.Distance(LeadFlight.At(s_from, s_to, 0f, 0.4f), s_from), Is.LessThan(1e-5f));
            Assert.That(Vector2.Distance(LeadFlight.At(s_from, s_to, 1f, 0.4f), s_to), Is.LessThan(1e-5f));
        }

        [Test]
        public void HalfwayTheMarkIsTheArcsHeightAboveTheMiddle()
        {
            Vector2 middle = (s_from + s_to) * 0.5f;

            Vector2 halfway = LeadFlight.At(s_from, s_to, 0.5f, 0.4f);

            Assert.That(halfway.x, Is.EqualTo(middle.x).Within(1e-5f));
            Assert.That(halfway.y, Is.EqualTo(middle.y + 0.4f).Within(1e-5f));
        }

        [Test]
        public void TheFlightEasesInAndOut()
        {
            float early = Vector2.Distance(LeadFlight.At(s_from, s_to, 0.1f, 0f), s_from);
            float middle = Vector2.Distance(LeadFlight.At(s_from, s_to, 0.5f, 0f), LeadFlight.At(s_from, s_to, 0.4f, 0f));

            Assert.That(early, Is.LessThan(middle), "the first tenth covers less than a tenth in the middle");
        }
    }
}
