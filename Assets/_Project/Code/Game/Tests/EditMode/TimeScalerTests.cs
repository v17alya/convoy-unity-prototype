using ConvoyPrototype.Game.Session;
using NUnit.Framework;
using UnityEngine;

namespace ConvoyPrototype.Game.Tests
{
    public sealed class TimeScalerTests
    {
        private const float Frame = 0.01f;
        private const float StopTime = 0.04f;
        private const float SlowScale = 0.3f;
        private const float SlowTime = 0.6f;

        private float _scaleBefore;
        private TimeScaler _scaler = null;

        [SetUp]
        public void SetUp()
        {
            _scaleBefore = Time.timeScale;
            Time.timeScale = 1f;
            _scaler = new TimeScaler();
        }

        [TearDown]
        public void TearDown()
        {
            Time.timeScale = _scaleBefore;
        }

        [Test]
        public void AHitStopFreezesGameTimeForItsRealTimeAndThenLetsGo()
        {
            _scaler.HitStop(StopTime);
            Assert.That(Time.timeScale, Is.Zero, "at the stop");

            Advance(StopTime - Frame);
            Assert.That(Time.timeScale, Is.Zero, "a frame before the end");

            Advance(2f * Frame);
            Assert.That(Time.timeScale, Is.EqualTo(1f), "after the end");
        }

        [Test]
        public void ASlowMotionSlowsGameTimeForItsRealTimeAndAHitStopInsideItReturnsToIt()
        {
            _scaler.SlowMotion(SlowScale, SlowTime);
            Assert.That(Time.timeScale, Is.EqualTo(SlowScale), "at the start");

            _scaler.HitStop(StopTime);
            Advance(StopTime + Frame);
            Assert.That(Time.timeScale, Is.EqualTo(SlowScale), "after the hit-stop within it");

            Advance(SlowTime);
            Assert.That(Time.timeScale, Is.EqualTo(1f), "after the end");
        }

        [Test]
        public void NothingIsWrittenWhileThePauseHoldsAndTheTimersWait()
        {
            var pause = new GamePause(_scaler);
            pause.Pause();

            _scaler.SlowMotion(SlowScale, SlowTime);
            Assert.That(Time.timeScale, Is.Zero, "a slow-down overwrote the pause");
            _scaler.HitStop(StopTime);
            Advance(StopTime + Frame);
            Assert.That(Time.timeScale, Is.Zero, "the pause's 0 stays");

            pause.Resume();
            Assert.That(Time.timeScale, Is.Zero, "the hit-stop waited out the pause");

            Advance(StopTime + Frame);
            Assert.That(Time.timeScale, Is.EqualTo(SlowScale), "back to the slow-down after the hit-stop");
        }

        [Test]
        public void ARestartPutsTimeBackToNormal()
        {
            _scaler.SlowMotion(SlowScale, SlowTime);
            _scaler.HitStop(StopTime);

            _scaler.Restart();

            Assert.That(Time.timeScale, Is.EqualTo(1f));
            Assert.That(_scaler.Scale, Is.EqualTo(1f));
        }

        private void Advance(float seconds)
        {
            for (float t = 0f; t < seconds - 1e-5f; t += Frame)
            {
                _scaler.UnscaledTick(Frame);
            }
        }
    }
}
