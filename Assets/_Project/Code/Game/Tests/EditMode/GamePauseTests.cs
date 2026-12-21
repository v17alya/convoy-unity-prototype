using ConvoyPrototype.Game.Session;
using NUnit.Framework;
using UnityEngine;

namespace ConvoyPrototype.Game.Tests
{
    public sealed class GamePauseTests
    {
        // A slow-down running when the game pauses; any scale other than 1 tells a restore from a reset.
        private const float SlowScale = 0.25f;

        private float _scaleBefore;

        [SetUp]
        public void SetUp()
        {
            _scaleBefore = Time.timeScale;
            Time.timeScale = SlowScale;
        }

        [TearDown]
        public void TearDown()
        {
            Time.timeScale = _scaleBefore;
        }

        [Test]
        public void PauseStopsTimeAndResumeRestoresTheScaleItFound()
        {
            var pause = new GamePause();

            pause.Pause();
            float paused = Time.timeScale;
            pause.Resume();

            Assert.That(paused, Is.Zero, "The pause doesn't stop game time.");
            Assert.That(Time.timeScale, Is.EqualTo(SlowScale), "The resume doesn't restore the scale found at the pause.");
        }

        [Test]
        public void ASecondPauseKeepsTheScaleTheFirstFound()
        {
            var pause = new GamePause();

            pause.Pause();
            pause.Pause();
            pause.Resume();

            Assert.That(Time.timeScale, Is.EqualTo(SlowScale));
        }
    }
}
