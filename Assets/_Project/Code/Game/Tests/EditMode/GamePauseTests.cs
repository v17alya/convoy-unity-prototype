using ConvoyPrototype.Game.Session;
using NUnit.Framework;
using UnityEngine;

namespace ConvoyPrototype.Game.Tests
{
    public sealed class GamePauseTests
    {
        // A slow-down running when the game pauses; any scale other than 1 tells a restore from a reset.
        private const float SlowScale = 0.25f;
        private const float SlowTime = 1f;

        private float _scaleBefore;
        private TimeScaler _scaler = null;
        private GamePause _pause = null;

        [SetUp]
        public void SetUp()
        {
            _scaleBefore = Time.timeScale;
            _scaler = new TimeScaler();
            _pause = new GamePause(_scaler);
        }

        [TearDown]
        public void TearDown()
        {
            Time.timeScale = _scaleBefore;
        }

        [Test]
        public void PauseStopsTimeAndResumeGoesBackToTheScalersScale()
        {
            _scaler.SlowMotion(SlowScale, SlowTime);

            _pause.Pause();
            float paused = Time.timeScale;
            _pause.Resume();

            Assert.That(paused, Is.Zero, "The pause doesn't stop game time.");
            Assert.That(Time.timeScale, Is.EqualTo(SlowScale), "The resume doesn't go back to the slow-down.");
        }

        [Test]
        public void ASecondPauseKeepsTheScaleForTheResume()
        {
            _scaler.SlowMotion(SlowScale, SlowTime);

            _pause.Pause();
            _pause.Pause();
            _pause.Resume();

            Assert.That(Time.timeScale, Is.EqualTo(SlowScale));
        }
    }
}
