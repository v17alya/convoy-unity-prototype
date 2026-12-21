using ConvoyPrototype.UI.Screens;
using NUnit.Framework;

namespace ConvoyPrototype.UI.Tests
{
    public sealed class HudPulseTests
    {
        private const float Warn = 6f;
        private const float Slow = 0.8f;
        private const float Fast = 0.3f;
        private const int Steps = 12;

        [Test]
        public void TheBeatIsSlowAtTheThresholdAndFastAtTheImpact()
        {
            Assert.That(HudPulse.Period(Warn, Warn, Slow, Fast), Is.EqualTo(Slow).Within(1e-5f));
            Assert.That(HudPulse.Period(0f, Warn, Slow, Fast), Is.EqualTo(Fast).Within(1e-5f));
        }

        [Test]
        public void TheBeatQuickensWithoutLeavingTheTwoPeriodsAsTheImpactComesCloser()
        {
            float previous = float.MaxValue;
            for (int step = 0; step <= Steps; step++)
            {
                float secondsLeft = Warn * (Steps - step) / Steps;
                float period = HudPulse.Period(secondsLeft, Warn, Slow, Fast);

                Assert.That(period, Is.GreaterThanOrEqualTo(Fast).And.LessThanOrEqualTo(Slow), $"{secondsLeft} s left");
                Assert.That(period, Is.LessThanOrEqualTo(previous), $"{secondsLeft} s left");
                previous = period;
            }
        }

        [TestCase(Warn + 0.01f, Warn, Slow, Fast, Description = "Above the threshold there is no warning.")]
        [TestCase(float.PositiveInfinity, Warn, Slow, Fast, Description = "No impact coming is above every threshold.")]
        [TestCase(3f, 0f, Slow, Fast, Description = "A threshold of 0 turns the warning off.")]
        [TestCase(3f, Warn, 0f, Fast, Description = "A slow period of 0 turns the beat off.")]
        [TestCase(3f, Warn, Slow, 0f, Description = "A fast period of 0 turns the beat off.")]
        public void ThereIsNoBeatOutsideTheWarningOrWithAPeriodTurnedOff(float secondsLeft, float warn, float slow, float fast)
        {
            Assert.That(HudPulse.Period(secondsLeft, warn, slow, fast), Is.Zero);
        }

        [Test]
        public void TheWarningHoldsAtAndBelowTheThresholdOnly()
        {
            Assert.That(HudPulse.IsWarning(Warn, Warn), Is.True);
            Assert.That(HudPulse.IsWarning(Warn + 0.01f, Warn), Is.False);
        }
    }
}
