using System.Globalization;
using ConvoyPrototype.UI.Screens;
using NUnit.Framework;

namespace ConvoyPrototype.UI.Tests
{
    public sealed class EndStatsTextTests
    {
        private const float Seconds = 83.4f;
        private const int Hits = 7;
        private const int Fired = 9;
        private const int Destroyed = 6;
        private const int Total = 8;
        private const int ByExplosion = 3;
        private const int Steps = 20;

        [TestCase(0, 0, "0%", Description = "No shot fired reads 0%, not a division by zero.")]
        [TestCase(2, 3, "66%", Description = "A share between two whole percents rounds down.")]
        public void AccuracyIsTheShareOfHitsInWholePercentRoundedDown(int hits, int fired, string expected)
        {
            Assert.That(EndStatsText.Accuracy(hits, fired), Is.EqualTo(expected));
        }

        [Test]
        public void TheCountUpReadsZeroAtTheStartAndTheFinalTextAtTheEnd()
        {
            Assert.That(EndStatsText.Time(Seconds, 0f), Is.EqualTo(EndStatsText.Time(0f)));
            Assert.That(EndStatsText.Accuracy(Hits, Fired, 0f), Is.EqualTo(EndStatsText.Accuracy(0, Fired)));
            Assert.That(EndStatsText.Destroyed(Destroyed, Total, 0f), Is.EqualTo(EndStatsText.Destroyed(0, Total)));
            Assert.That(EndStatsText.Count(ByExplosion, 0f), Is.EqualTo(EndStatsText.Count(0)));

            Assert.That(EndStatsText.Time(Seconds, 1f), Is.EqualTo(EndStatsText.Time(Seconds)));
            Assert.That(EndStatsText.Accuracy(Hits, Fired, 1f), Is.EqualTo(EndStatsText.Accuracy(Hits, Fired)));
            Assert.That(EndStatsText.Destroyed(Destroyed, Total, 1f), Is.EqualTo(EndStatsText.Destroyed(Destroyed, Total)));
            Assert.That(EndStatsText.Count(ByExplosion, 1f), Is.EqualTo(EndStatsText.Count(ByExplosion)));
        }

        [Test]
        public void TheCountUpNeverReadsAboveTheFinalValueAndOnlyRises()
        {
            int previous = 0;
            for (int step = 0; step <= Steps; step++)
            {
                float progress = (float)step / Steps;
                int shown = int.Parse(EndStatsText.Count(Destroyed, progress), CultureInfo.InvariantCulture);

                Assert.That(shown, Is.GreaterThanOrEqualTo(previous).And.LessThanOrEqualTo(Destroyed), $"progress {progress}");
                previous = shown;
            }

            Assert.That(EndStatsText.Destroyed(Destroyed, Total, 0.5f), Does.EndWith(" / " + Total.ToString(CultureInfo.InvariantCulture)), "The total stays while the count rises.");
        }
    }
}
