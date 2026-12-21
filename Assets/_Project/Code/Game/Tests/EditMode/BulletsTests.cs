using System.Collections.Generic;
using ConvoyPrototype.Game.Convoy;
using ConvoyPrototype.Game.Field;
using ConvoyPrototype.Game.Settings;
using ConvoyPrototype.Game.Turret;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using SessionState = ConvoyPrototype.Game.Session.SessionState;

namespace ConvoyPrototype.Game.Tests
{
    public sealed class BulletsTests
    {
        private const float Tolerance = 1e-3f;
        private const float BulletSpeed = 16f;
        private const float FireRate = 6f;

        private ConvoyFixture _fixture = null!;
        private TurretConfig _config = null!;
        private Bullets _bullets = null!;

        [SetUp]
        public void SetUp()
        {
            _fixture = new ConvoyFixture();
            _config = ScriptableObject.CreateInstance<TurretConfig>();
            var config = new SerializedObject(_config);
            config.FindProperty("_position").vector2Value = new Vector2(0f, -8f);
            config.FindProperty("_bulletSpeed").floatValue = BulletSpeed;
            config.FindProperty("_bulletRadius").floatValue = 0.05f;
            config.FindProperty("_damage").intValue = 1;
            config.ApplyModifiedPropertiesWithoutUndo();
            _bullets = new Bullets(_fixture.Session, _fixture.Convoy, _fixture.Damage, _config, new FixedFieldSpace());
            _fixture.Input.Press();
        }

        [TearDown]
        public void TearDown()
        {
            _bullets.Dispose();
            _fixture.Dispose();
            Object.DestroyImmediate(_config);
        }

        [Test]
        public void ABulletHitsTheFirstModuleOnItsPathNotTheOnesBehind()
        {
            IReadOnlyList<ConvoyModule> modules = _fixture.Convoy.Modules;
            int nearest = 0;

            // Along the chain from ahead of it: the head is the nearest, and the last module the last one checked.
            _bullets.Spawn(new Vector2(8f, 0f), Vector2.left, 0f);
            _bullets.Tick(1f);

            for (int i = 0; i < modules.Count; i++)
            {
                int expected = i == nearest ? modules[i].Robot.Hp - 1 : modules[i].Robot.Hp;
                Assert.That(modules[i].Hp, Is.EqualTo(expected), $"module {i}");
            }

            Assert.That(_bullets.Count, Is.Zero, "the bullet is gone with its hit");
            Assert.That(_bullets.Hits, Is.EqualTo(1));
        }

        [Test]
        public void AFastBulletOverALongFrameStillHits()
        {
            ConvoyModule head = _fixture.Convoy.Modules[0];

            // Starts 5 below the head and ends the frame 11 above it: neither end is near the robot.
            _bullets.Spawn(head.Position + new Vector2(0f, -5f), Vector2.up, 0f);
            _bullets.Tick(1f);

            Assert.That(head.Hp, Is.EqualTo(head.Robot.Hp - 1));
            Assert.That(_bullets.Hits, Is.EqualTo(1));
        }

        [Test]
        public void ABulletThatLeavesTheViewIsGone()
        {
            _bullets.Spawn(new Vector2(0f, 5f), Vector2.up, 0f);

            _bullets.Tick(0.2f);
            Assert.That(_bullets.Count, Is.EqualTo(1), "still in view");

            _bullets.Tick(0.2f);
            Assert.That(_bullets.Count, Is.Zero);
            Assert.That(_bullets.Fired, Is.EqualTo(1));
            Assert.That(_bullets.Hits, Is.Zero);
        }

        [Test]
        public void ADestroyedModuleLetsTheBulletThroughToTheNext()
        {
            IReadOnlyList<ConvoyModule> modules = _fixture.Convoy.Modules;
            ConvoyModule dead = modules[modules.Count - 1];
            ConvoyModule next = modules[modules.Count - 2];
            _fixture.Damage.Hit(dead, dead.Hp);

            _bullets.Spawn(Vector2.zero, Vector2.right, 0f);
            _bullets.Tick(1f);

            Assert.That(next.Hp, Is.EqualTo(next.Robot.Hp - 1));
            Assert.That(_bullets.Hits, Is.EqualTo(1));
        }

        [Test]
        public void ShotsOfOneLongFrameFlyOneIntervalApart()
        {
            // The turret below the chain's left end, aiming straight up, clear of every robot.
            AimConfig aim = ScriptableObject.CreateInstance<AimConfig>();
            TuningConfig tuning = ScriptableObject.CreateInstance<TuningConfig>();
            var run = new RunTuning(tuning);
            run.Pending.FireRate = FireRate;
            run.Apply();
            var turret = new TurretGun(_fixture.Session, _fixture.Input, new FixedFieldSpace(), _config, aim, run, _bullets);
            _fixture.Input.IsHeld = true;
            _fixture.Input.Position = new Vector2(0f, 5f);

            // The hold's first shot leaves at once; the next frame is long and covers two more, while the bullets in
            // flight move first, as they tick before the turret.
            turret.Tick(0.01f);
            _bullets.Tick(0.45f);
            turret.Tick(0.45f);
            turret.Dispose();
            Object.DestroyImmediate(tuning);
            Object.DestroyImmediate(aim);

            Assert.That(_bullets.Count, Is.EqualTo(3));
            var heights = new List<float>();
            for (int i = 0; i < _bullets.Count; i++)
            {
                heights.Add(_bullets.PositionAt(i).y);
            }

            heights.Sort();
            float apart = BulletSpeed / FireRate;
            Assert.That(heights[1] - heights[0], Is.EqualTo(apart).Within(Tolerance));
            Assert.That(heights[2] - heights[1], Is.EqualTo(apart).Within(Tolerance));
        }

        [Test]
        public void ALongFrameFiresNoShotAfterTheOneThatWins()
        {
            IReadOnlyList<ConvoyModule> modules = _fixture.Convoy.Modules;
            for (int i = 1; i < modules.Count; i++)
            {
                _fixture.Damage.Hit(modules[i], modules[i].Hp);
            }

            ConvoyModule last = modules[0];
            _fixture.Damage.Hit(last, last.Hp - 1);
            AimConfig aim = ScriptableObject.CreateInstance<AimConfig>();
            TuningConfig tuning = ScriptableObject.CreateInstance<TuningConfig>();
            var run = new RunTuning(tuning);
            run.Pending.FireRate = FireRate;
            run.Apply();
            var turret = new TurretGun(_fixture.Session, _fixture.Input, new FixedFieldSpace(), _config, aim, run, _bullets);
            int announced = 0;
            turret.Fired += (_, _) => announced++;
            _fixture.Input.IsHeld = true;

            // A first shot straight up misses; then a frame long enough for several shots aims at the last module,
            // and the oldest of them reaches it within the frame.
            _fixture.Input.Position = new Vector2(0f, 5f);
            turret.Tick(0.01f);
            _fixture.Input.Position = last.Position;
            announced = 0;
            turret.Tick((1f / FireRate) + 1f);
            turret.Dispose();
            Object.DestroyImmediate(tuning);
            Object.DestroyImmediate(aim);

            Assert.That(_fixture.Session.State, Is.EqualTo(SessionState.Won));
            Assert.That(announced, Is.EqualTo(1), "shots announced in the long frame");
            Assert.That(_bullets.Fired, Is.EqualTo(2));
            Assert.That(_bullets.Count, Is.Zero);
        }

        [Test]
        public void ARestartClearsTheBulletsAndTheShotCounts()
        {
            _bullets.Spawn(Vector2.zero, Vector2.right, 0f);
            _bullets.Spawn(new Vector2(0f, 2f), Vector2.up, 0f);
            _bullets.Tick(0.1f);
            Assert.That(_bullets.Fired, Is.EqualTo(2));
            Assert.That(_bullets.Hits, Is.EqualTo(1));
            Assert.That(_bullets.Count, Is.EqualTo(1));

            _fixture.Restart();

            Assert.That(_bullets.Count, Is.Zero);
            Assert.That(_bullets.Fired, Is.Zero);
            Assert.That(_bullets.Hits, Is.Zero);
        }

        [TestCase(SessionState.Won)]
        [TestCase(SessionState.Lost)]
        public void TheRunsEndTakesTheBulletsOffAndKeepsTheShotCounts(SessionState end)
        {
            _bullets.Spawn(Vector2.zero, Vector2.right, 0f);
            _bullets.Spawn(new Vector2(0f, 2f), Vector2.up, 0f);
            _bullets.Tick(0.1f);
            Assume.That(_bullets.Count, Is.EqualTo(1));

            if (end == SessionState.Won)
            {
                _fixture.Session.Win();
            }
            else
            {
                _fixture.Session.Lose();
            }

            Assert.That(_bullets.Count, Is.Zero);
            Assert.That(_bullets.Fired, Is.EqualTo(2));
            Assert.That(_bullets.Hits, Is.EqualTo(1));
        }

        [Test]
        public void TheHitThatWinsTheRunLeavesNoBulletBehind()
        {
            IReadOnlyList<ConvoyModule> modules = _fixture.Convoy.Modules;
            for (int i = 1; i < modules.Count; i++)
            {
                _fixture.Damage.Hit(modules[i], modules[i].Hp);
            }

            ConvoyModule last = modules[0];
            _fixture.Damage.Hit(last, last.Hp - 1);
            _bullets.Spawn(new Vector2(0f, 2f), Vector2.up, 0f);
            _bullets.Spawn(new Vector2(8f, 0f), Vector2.left, 0f);

            _bullets.Tick(1f);

            Assert.That(_fixture.Session.State, Is.EqualTo(SessionState.Won));
            Assert.That(_bullets.Count, Is.Zero);
        }

        // Screen points are world points; the camera shows 20 × 20 around the origin.
        private sealed class FixedFieldSpace : IFieldSpace
        {
            public Rect VisibleRect => new Rect(-10f, -10f, 20f, 20f);

            public Vector2 ScreenToWorld(Vector2 screen)
            {
                return screen;
            }
        }
    }
}
