using ConvoyPrototype.UI.Screens;
using NUnit.Framework;

namespace ConvoyPrototype.UI.Tests
{
    public sealed class EndStatsTextTests
    {
        [TestCase(0, 0, "0%", Description = "No shot fired reads 0%, not a division by zero.")]
        [TestCase(2, 3, "66%", Description = "A share between two whole percents rounds down.")]
        public void AccuracyIsTheShareOfHitsInWholePercentRoundedDown(int hits, int fired, string expected)
        {
            Assert.That(EndStatsText.Accuracy(hits, fired), Is.EqualTo(expected));
        }
    }
}
