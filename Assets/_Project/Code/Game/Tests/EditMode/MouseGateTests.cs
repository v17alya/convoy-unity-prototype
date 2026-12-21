using ConvoyPrototype.Game.Controls;
using NUnit.Framework;

namespace ConvoyPrototype.Game.Tests
{
    public sealed class MouseGateTests
    {
        private const float QuietTime = 0.5f;
        private const float Frame = 1f / 60f;

        [Test]
        public void TheMouseCountsOnADeviceNeverTouched()
        {
            var gate = new MouseGate(QuietTime);

            Assert.That(gate.Allows(false, Frame), Is.True);
        }

        [Test]
        public void ATouchWinsOverTheMouseInTheSameFrame()
        {
            var gate = new MouseGate(QuietTime);

            Assert.That(gate.Allows(true, Frame), Is.False);
        }

        [Test]
        public void TheMouseRightAfterATouchIsIgnoredAndCountsAfterTheQuietTime()
        {
            var gate = new MouseGate(QuietTime);
            gate.Allows(true, Frame);

            bool isEmulatedClickRead = gate.Allows(false, Frame * 3f);
            bool isLaterClickRead = gate.Allows(false, QuietTime);

            Assert.That(isEmulatedClickRead, Is.False);
            Assert.That(isLaterClickRead, Is.True);
        }
    }
}
