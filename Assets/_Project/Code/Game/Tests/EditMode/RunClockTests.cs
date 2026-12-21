using System;
using System.Collections.Generic;
using ConvoyPrototype.Game.Run;
using ConvoyPrototype.Game.Session;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

namespace ConvoyPrototype.Game.Tests
{
    public sealed class RunClockTests
    {
        // Unequal, so a clock that counts the wrong tick reads another sum.
        private const float PlayedTick = 0.25f;
        private const float LaterTick = 0.5f;

        private SessionConfig _config = null!;
        private FakeDragInput _input = null!;
        private GameSession _session = null!;
        private RunClock _clock = null!;

        [SetUp]
        public void SetUp()
        {
            _config = ScriptableObject.CreateInstance<SessionConfig>();
            _input = new FakeDragInput();
            _session = new GameSession(_input, _config, new List<IRestartable>());
            _clock = new RunClock(_session);
        }

        [TearDown]
        public void TearDown()
        {
            _clock.Dispose();
            _session.Dispose();
            Object.DestroyImmediate(_config);
        }

        [TestCase(SessionState.Ready, 0f, Description = "Before the run nothing counts.")]
        [TestCase(SessionState.Playing, PlayedTick + LaterTick, Description = "While played every tick counts.")]
        [TestCase(SessionState.Won, PlayedTick, Description = "A won run holds the time it was played.")]
        [TestCase(SessionState.Lost, PlayedTick, Description = "A lost run holds the time it was played.")]
        public void TheClockCountsTicksOnlyWhileTheRunIsPlayed(SessionState state, float expected)
        {
            if (state != SessionState.Ready)
            {
                _input.Press();
                _clock.Tick(PlayedTick);
            }

            ReachEnd(state);

            _clock.Tick(LaterTick);

            Assert.That(_session.State, Is.EqualTo(state));
            Assert.That(_clock.Elapsed, Is.EqualTo(expected).Within(1e-5f));
        }

        [Test]
        public void ARestartStartsTheClockFromZero()
        {
            _input.Press();
            _clock.Tick(PlayedTick);
            _session.Lose();
            _session.UnscaledTick(_config.RestartGuard);

            _input.Press();

            Assert.That(_session.State, Is.EqualTo(SessionState.Ready));
            Assert.That(_clock.Elapsed, Is.Zero);
        }

        private void ReachEnd(SessionState state)
        {
            switch (state)
            {
                case SessionState.Ready:
                case SessionState.Playing:
                    break;
                case SessionState.Won:
                    _session.Win();
                    break;
                case SessionState.Lost:
                    _session.Lose();
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(state), state, null);
            }
        }
    }
}
