using System;
using System.Collections.Generic;
using ConvoyPrototype.Game.Convoy;
using ConvoyPrototype.Game.Route;
using ConvoyPrototype.Game.Session;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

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
            _convoy = new ConvoyChain(_session, route, _level, new ConvoyComposer(_random, _level));
        }

        [TearDown]
        public void TearDown()
        {
            _convoy.Dispose();
            _session.Dispose();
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
                float expected = before[i] + _level.Speed * 0.5f;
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
            Assert.That(modules.Count, Is.EqualTo(_level.MaxRobots));
            Assert.That(modules.Count, Is.Not.EqualTo(firstCount));
            Assert.That(modules, Has.All.Property(nameof(ConvoyModule.Robot)).EqualTo(_armored));
            for (int i = 0; i < modules.Count; i++)
            {
                Assert.That(modules[i].Distance, Is.EqualTo(_level.HeadStart - i * _level.Spacing).Within(Tolerance), $"module {i}");
            }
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
