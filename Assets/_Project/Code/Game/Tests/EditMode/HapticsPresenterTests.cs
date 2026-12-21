using System.Collections.Generic;
using ConvoyPrototype.Game.Haptics;
using ConvoyPrototype.Game.Session;
using NUnit.Framework;
using UnityEngine;

namespace ConvoyPrototype.Game.Tests
{
    public sealed class HapticsPresenterTests
    {
        private SessionConfig _sessionConfig = null!;
        private HapticsConfig _config = null!;
        private FakeDragInput _input = null!;
        private RecordingHaptics _haptics = null!;
        private GameSession _session = null!;
        private HapticsPresenter _presenter = null!;

        [SetUp]
        public void SetUp()
        {
            _sessionConfig = ScriptableObject.CreateInstance<SessionConfig>();
            _config = ScriptableObject.CreateInstance<HapticsConfig>();
            _input = new FakeDragInput();
            _haptics = new RecordingHaptics();
            _session = new GameSession(_input, _sessionConfig, new List<IRestartable>());
            _presenter = new HapticsPresenter(_session, _haptics, _config);
        }

        [TearDown]
        public void TearDown()
        {
            _presenter.Dispose();
            _session.Dispose();
            Object.DestroyImmediate(_config);
            Object.DestroyImmediate(_sessionConfig);
        }

        [Test]
        public void AStartAndALossVibrate()
        {
            _input.Press();
            _session.Lose();

            Assert.That(_haptics.Played, Is.EqualTo(new[] { HapticPattern.Tap, HapticPattern.Failure }));
        }

        private sealed class RecordingHaptics : IHaptics
        {
            public List<HapticPattern> Played { get; } = new List<HapticPattern>();

            public void Play(HapticPattern pattern)
            {
                Played.Add(pattern);
            }
        }
    }
}
