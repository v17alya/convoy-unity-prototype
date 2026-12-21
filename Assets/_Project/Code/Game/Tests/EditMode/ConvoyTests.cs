using System;
using System.Collections.Generic;
using ConvoyPrototype.Game.Convoy;
using ConvoyPrototype.Game.Route;
using ConvoyPrototype.Game.Session;
using ConvoyPrototype.Game.Settings;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;
using SessionState = ConvoyPrototype.Game.Session.SessionState;

namespace ConvoyPrototype.Game.Tests
{
    public sealed class ConvoyTests
    {
        private const float Tolerance = 1e-4f;

        private SessionConfig _sessionConfig = null!;
        private LevelConfig _level = null!;
        private RobotConfig _light = null!;
        private RobotConfig _armored = null!;
        private FakeDragInput _input = null!;
        private FakeRandom _random = null!;
        private TuningConfig _defaults = null!;
        private RunTuning _tuning = null!;
        private GameSession _session = null!;
        private ConvoyChain _convoy = null!;

        [SetUp]
        public void SetUp()
        {
            _sessionConfig = ScriptableObject.CreateInstance<SessionConfig>();
            _light = ScriptableObject.CreateInstance<RobotConfig>();
            _armored = ScriptableObject.CreateInstance<RobotConfig>();
            _level = ScriptableObject.CreateInstance<LevelConfig>();
            var level = new SerializedObject(_level);
            level.FindProperty("_light").objectReferenceValue = _light;
            level.FindProperty("_armored").objectReferenceValue = _armored;
            level.ApplyModifiedPropertiesWithoutUndo();

            _input = new FakeDragInput();
            // The first chain: fewest robots, all light.
            _random = new FakeRandom { NextValue = 0.99f };
            _session = new GameSession(_input, _sessionConfig, Array.Empty<IRestartable>());

            // A straight route along +X, long enough that no test reaches its end.
            var route = new PolylineRoute(new List<Vector2> { Vector2.zero, new Vector2(100f, 0f) });
            _defaults = ScriptableObject.CreateInstance<TuningConfig>();
            _tuning = new RunTuning(_defaults);
            _convoy = new ConvoyChain(_session, route, _level, new ConvoyComposer(_random, _level, _tuning), _tuning);
        }

        [TearDown]
        public void TearDown()
        {
            _convoy.Dispose();
            _session.Dispose();
            Object.DestroyImmediate(_defaults);
            Object.DestroyImmediate(_level);
            Object.DestroyImmediate(_light);
            Object.DestroyImmediate(_armored);
            Object.DestroyImmediate(_sessionConfig);
        }

        [Test]
        public void TheBuiltChainTrailsTheHeadAtTheSpacing()
        {
            IReadOnlyList<ConvoyModule> modules = _convoy.Modules;

            Assert.That(modules, Is.Not.Empty);
            for (int i = 0; i < modules.Count; i++)
            {
                float expected = _level.HeadStart - i * _level.Spacing;
                Assert.That(modules[i].Distance, Is.EqualTo(expected).Within(Tolerance), $"module {i}");
                Assert.That(modules[i].Position.x, Is.EqualTo(expected).Within(Tolerance), $"module {i}");
            }
        }

        [Test]
        public void ATickBeforeTheRunMovesNothing()
        {
            float[] before = Distances();

            _convoy.Tick(0.5f);

            Assert.That(Distances(), Is.EqualTo(before).Within(Tolerance));
        }

        [Test]
        public void ATickDuringTheRunMovesEveryRobotBySpeedTimesTime()
        {
            _input.Press();
            float[] before = Distances();

            _convoy.Tick(0.5f);

            IReadOnlyList<ConvoyModule> modules = _convoy.Modules;
            for (int i = 0; i < modules.Count; i++)
            {
                float expected = before[i] + _convoy.Speed * 0.5f;
                Assert.That(modules[i].Distance, Is.EqualTo(expected).Within(Tolerance), $"module {i}");
                Assert.That(modules[i].Position.x, Is.EqualTo(expected).Within(Tolerance), $"module {i}");
            }
        }

        [Test]
        public void ARestartRollsANewChainAtTheStart()
        {
            int rebuilds = 0;
            _convoy.Rebuilt += () => rebuilds++;
            int firstCount = _convoy.Modules.Count;
            _input.Press();
            _convoy.Tick(1f);
            _session.Lose();
            _session.UnscaledTick(_sessionConfig.RestartGuard);
            _random.IsRangeHigh = true;
            _random.NextValue = 0f;

            _input.Press();

            IReadOnlyList<ConvoyModule> modules = _convoy.Modules;
            Assert.That(rebuilds, Is.EqualTo(1));
            Assert.That(modules.Count, Is.EqualTo(_tuning.RobotsMax));
            Assert.That(modules.Count, Is.Not.EqualTo(firstCount));
            Assert.That(modules, Has.All.Property(nameof(ConvoyModule.Robot)).EqualTo(_armored));
            for (int i = 0; i < modules.Count; i++)
            {
                Assert.That(modules[i].Distance, Is.EqualTo(_level.HeadStart - i * _level.Spacing).Within(Tolerance), $"module {i}");
            }
        }

        [Test]
        public void TwoRobotsPassingTheEndInOneTickLoseTheRunOnce()
        {
            UseRouteEndingAhead(0.01f);
            int losses = 0;
            _session.StateChanged += state => losses += state == SessionState.Lost ? 1 : 0;
            _input.Press();

            // Far enough for the head and the robot behind it.
            _convoy.Tick((_level.Spacing + 0.02f) / _convoy.Speed);

            Assert.That(_convoy.Modules[1].Distance, Is.GreaterThanOrEqualTo(_level.HeadStart + 0.01f), "the second robot passed the end");
            Assert.That(_session.State, Is.EqualTo(SessionState.Lost));
            Assert.That(losses, Is.EqualTo(1));
        }

        [Test]
        public void ATickAfterTheLossMovesNothing()
        {
            UseRouteEndingAhead(0.01f);
            _input.Press();
            _convoy.Tick(0.1f);
            float[] before = Distances();

            _convoy.Tick(0.5f);

            Assert.That(_session.State, Is.EqualTo(SessionState.Lost));
            Assert.That(Distances(), Is.EqualTo(before).Within(Tolerance));
        }

        [Test]
        public void ARobotShortOfTheEndKeepsTheRunGoing()
        {
            UseRouteEndingAhead(_convoy.Speed * 0.5f + 0.01f);
            _input.Press();

            _convoy.Tick(0.5f);

            Assert.That(_session.State, Is.EqualTo(SessionState.Playing));
        }

        [Test]
        public void ALongFrameCannotSkipTheEnd()
        {
            UseRouteEndingAhead(0.01f);
            _input.Press();

            _convoy.Tick(0.5f);

            Assert.That(_session.State, Is.EqualTo(SessionState.Lost));
        }

        // A straight route that ends the given distance ahead of the head's start.
        private void UseRouteEndingAhead(float distance)
        {
            _convoy.Dispose();
            var route = new PolylineRoute(new List<Vector2> { Vector2.zero, new Vector2(_level.HeadStart + distance, 0f) });
            _convoy = new ConvoyChain(_session, route, _level, new ConvoyComposer(_random, _level, _tuning), _tuning);
        }

        private float[] Distances()
        {
            IReadOnlyList<ConvoyModule> modules = _convoy.Modules;
            float[] distances = new float[modules.Count];
            for (int i = 0; i < modules.Count; i++)
            {
                distances[i] = modules[i].Distance;
            }

            return distances;
        }
    }
}
