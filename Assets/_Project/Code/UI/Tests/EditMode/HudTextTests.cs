using ConvoyPrototype.UI.Screens;
using NUnit.Framework;

namespace ConvoyPrototype.UI.Tests
{
    public sealed class HudTextTests
    {
        [TestCase(0f, "0:00", Description = "The run's start.")]
        [TestCase(59.99f, "0:59", Description = "A second shows only once it has passed.")]
        [TestCase(600f, "10:00", Description = "Minutes grow past one digit.")]
        [TestCase(7200f, "99:59", Description = "A run longer than the timer's slot shows the slot's largest time.")]
        public void TheTimerShowsWholeMinutesAndSeconds(float seconds, string expected)
        {
            Assert.That(HudText.Timer(seconds), Is.EqualTo(expected));
        }
    }
}
