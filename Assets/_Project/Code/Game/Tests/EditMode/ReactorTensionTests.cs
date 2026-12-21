using ConvoyPrototype.Game.Feel;
using NUnit.Framework;
using UnityEngine;

namespace ConvoyPrototype.Game.Tests
{
    public sealed class ReactorTensionTests
    {
        private ReactorFxConfig _config = null!;

        [SetUp]
        public void SetUp()
        {
            _config = ScriptableObject.CreateInstance<ReactorFxConfig>();
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_config);
        }

        [TestCase(float.PositiveInfinity, Description = "No robot alive.")]
        [TestCase(1000f, Description = "Far from the reactor.")]
        public void FarFromImpactTheReactorIsCalm(float seconds)
        {
            var tension = ReactorTension.At(seconds, _config);

            Assert.That(tension.Danger, Is.Zero);
            Assert.That(tension.PulseRate, Is.EqualTo(_config.CalmPulseRate));
            Assert.That(tension.GlowAlpha, Is.Zero);
            Assert.That(tension.EdgeAlpha, Is.Zero);
            Assert.That(tension.ShowsLabel, Is.False);
        }

        [Test]
        public void TheDangerClimbsEvenlyAndTheEdgesComeInLater()
        {
            var half = ReactorTension.At(_config.TensionTime * 0.5f, _config);
            var impact = ReactorTension.At(0f, _config);

            Assert.That(half.Danger, Is.EqualTo(0.5f).Within(1e-5f));
            Assert.That(half.PulseRate, Is.EqualTo(Mathf.Lerp(_config.CalmPulseRate, _config.DangerPulseRate, 0.5f)).Within(1e-5f));
            Assert.That(half.GlowAlpha, Is.EqualTo(_config.GlowAlpha * 0.5f).Within(1e-5f));
            Assert.That(half.EdgeAlpha, Is.EqualTo(_config.EdgeAlpha * 0.25f).Within(1e-5f), "the edges follow the danger's square");
            Assert.That(impact.Danger, Is.EqualTo(1f));
            Assert.That(impact.PulseRate, Is.EqualTo(_config.DangerPulseRate).Within(1e-5f));
            Assert.That(impact.EdgeAlpha, Is.EqualTo(_config.EdgeAlpha).Within(1e-5f));
        }

        [Test]
        public void TheLabelCountsWholeSecondsUpWithinItsTimeAndTheBeepsComeCloser()
        {
            Assume.That(_config.LabelTime, Is.GreaterThan(2.2f));
            var before = ReactorTension.At(_config.LabelTime + 0.01f, _config);
            var start = ReactorTension.At(_config.LabelTime, _config);
            var middle = ReactorTension.At(2.2f, _config);
            var impact = ReactorTension.At(0f, _config);

            Assert.That(before.ShowsLabel, Is.False, "just before the label time");
            Assert.That(start.ShowsLabel, Is.True);
            Assert.That(start.BeepInterval, Is.EqualTo(_config.BeepInterval).Within(1e-5f));
            Assert.That(middle.LabelSeconds, Is.EqualTo(3), "2.2 s left reads 3");
            Assert.That(middle.BeepInterval, Is.InRange(_config.BeepIntervalLast, _config.BeepInterval));
            Assert.That(impact.BeepInterval, Is.EqualTo(_config.BeepIntervalLast).Within(1e-5f));
        }
    }
}
