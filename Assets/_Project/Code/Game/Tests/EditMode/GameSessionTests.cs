using System.Collections.Generic;
using ConvoyPrototype.Game.Session;
using NUnit.Framework;
using UnityEngine;

namespace ConvoyPrototype.Game.Tests
{
    public sealed class GameSessionTests
    {
        private SessionConfig _config = null!;
        private FakeDragInput _input = null!;
        private CountingRestartable _first = null!;
        private CountingRestartable _second = null!;
        private GameSession _session = null!;

        public enum End
        {
            Win = 0,
            Lose = 1,
        }

        [SetUp]
        public void SetUp()
        {
            _config = ScriptableObject.CreateInstance<SessionConfig>();
            _input = new FakeDragInput();
            _first = new CountingRestartable();
            _second = new CountingRestartable();
            _session = new GameSession(_input, _config, new List<IRestartable> { _first, _second });
        }

        [TearDown]
        public void TearDown()
        {
            _session.Dispose();
            Object.DestroyImmediate(_config);
        }

        [Test]
        public void TheFirstPressStartsTheRun()
        {
            _input.Press();

            Assert.That(_session.State, Is.EqualTo(SessionState.Playing));
        }

        [Test]
        public void PressesDuringTheRunChangeNothing()
        {
            _input.Press();
            int changes = 0;
            _session.StateChanged += _ => changes++;

            _input.Press();
            _session.UnscaledTick(_config.RestartGuard);
            _input.Press();

            Assert.That(changes, Is.Zero);
            Assert.That(_session.State, Is.EqualTo(SessionState.Playing));
        }

        [TestCase(End.Win, SessionState.Won)]
        [TestCase(End.Lose, SessionState.Lost)]
        public void AnEndDuringTheRunEndsIt(End end, SessionState expected)
        {
            _input.Press();

            Finish(end);

            Assert.That(_session.State, Is.EqualTo(expected));
        }

        [TestCase(End.Win, Description = "A win before the run starts is ignored.")]
        [TestCase(End.Lose, Description = "A loss before the run starts is ignored.")]
        public void AnEndBeforeTheRunIsIgnored(End end)
        {
            Finish(end);

            Assert.That(_session.State, Is.EqualTo(SessionState.Ready));
        }

        [Test]
        public void ALossAfterAWinIsIgnored()
        {
            _input.Press();
            _session.Win();

            _session.Lose();

            Assert.That(_session.State, Is.EqualTo(SessionState.Won));
        }

        [Test]
        public void APressWithinTheRestartGuardDoesNotRestart()
        {
            _input.Press();
            _session.Lose();
            _session.UnscaledTick(_config.RestartGuard * 0.5f);

            _input.Press();

            Assert.That(_session.State, Is.EqualTo(SessionState.Lost));
            Assert.That(_first.Count, Is.Zero);
        }

        [Test]
        public void APressAfterTheRestartGuardRestartsEveryPartOnceAndShowsTheStartHint()
        {
            _input.Press();
            _session.Win();
            _session.UnscaledTick(_config.RestartGuard);

            _input.Press();

            Assert.That(_first.Count, Is.EqualTo(1));
            Assert.That(_second.Count, Is.EqualTo(1));
            Assert.That(_session.State, Is.EqualTo(SessionState.Ready));
        }

        [Test]
        [Description("The settings' OK restarts a run being played, with no end and no guard before it.")]
        public void ARestartDuringTheRunRestartsEveryPartOnceAndShowsTheStartHint()
        {
            _input.Press();

            _session.Restart();

            Assert.That(_first.Count, Is.EqualTo(1));
            Assert.That(_second.Count, Is.EqualTo(1));
            Assert.That(_session.State, Is.EqualTo(SessionState.Ready));
        }

        private void Finish(End end)
        {
            if (end == End.Win)
            {
                _session.Win();
            }
            else
            {
                _session.Lose();
            }
        }

        private sealed class CountingRestartable : IRestartable
        {
            public int Count { get; private set; }

            public void Restart()
            {
                Count++;
            }
        }
    }
}
