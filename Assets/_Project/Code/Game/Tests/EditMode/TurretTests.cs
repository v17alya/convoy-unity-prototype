using System;
using System.Collections.Generic;
using ConvoyPrototype.Game.Field;
using ConvoyPrototype.Game.Session;
using ConvoyPrototype.Game.Turret;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;
using SessionState = ConvoyPrototype.Game.Session.SessionState;

namespace ConvoyPrototype.Game.Tests
{
    public sealed class TurretTests
    {
        private const float Tolerance = 1e-4f;
        private const float TurnSpeed = 90f;
        private const float FireRate = 6f;
        private const float BarrelLength = 0.5f;

        private static readonly Vector2 s_turretPosition = new Vector2(1f, -2f);

        private SessionConfig _sessionConfig = null!;
        private TurretConfig _config = null!;
        private FakeDragInput _input = null!;
        private RecordingSink _sink = null!;
        private GameSession _session = null!;
        private TurretGun _turret = null!;

        public enum Gate
        {
            Ready = 0,
            Released = 1,
            Lost = 2,
        }

        [SetUp]
        public void SetUp()
        {
            _sessionConfig = ScriptableObject.CreateInstance<SessionConfig>();
            _config = ScriptableObject.CreateInstance<TurretConfig>();
            var config = new SerializedObject(_config);
            config.FindProperty("_position").vector2Value = s_turretPosition;
            config.FindProperty("_turnSpeed").floatValue = TurnSpeed;
            config.FindProperty("_fireRate").floatValue = FireRate;
            config.FindProperty("_barrelLength").floatValue = BarrelLength;
            config.ApplyModifiedPropertiesWithoutUndo();

            _input = new FakeDragInput();
            _sink = new RecordingSink();
            _session = new GameSession(_input, _sessionConfig, Array.Empty<IRestartable>());
            _turret = new TurretGun(_session, _input, new IdentityFieldSpace(), _config, _sink);
            _sink.Turret = _turret;
        }

        [TearDown]
        public void TearDown()
        {
            _turret.Dispose();
            _session.Dispose();
            Object.DestroyImmediate(_config);
            Object.DestroyImmediate(_sessionConfig);
        }

        [TestCase(90f, 0f, 0.5f, 45f, Description = "From the start pointing up, half a second turns 45 of the 90 degrees.")]
        [TestCase(170f, -170f, 0.1f, 179f, Description = "Across the ±180 seam the barrel turns the short way, through 180, not back through 0.")]
        public void TheBarrelTurnsTowardTheFingerTheShortWayNoFasterThanTheTurnSpeed(float startAngle, float fingerAngle, float frameTime, float expectedAngle)
        {
            Vector2 finger = s_turretPosition + Direction(fingerAngle);
            StartHolding(s_turretPosition + Direction(startAngle));
            _turret.Tick(10f);
            _input.Position = finger;

            _turret.Tick(frameTime);
            Assert.That(Mathf.DeltaAngle(_turret.Angle, expectedAngle), Is.EqualTo(0f).Within(1e-3f), "the turn after one frame");
            Assert.That(_turret.IsAiming, Is.True);
            Assert.That(_turret.AimTarget, Is.EqualTo(finger));

            _turret.Tick(10f);
            Assert.That(Mathf.DeltaAngle(_turret.Angle, fingerAngle), Is.EqualTo(0f).Within(1e-3f), "the barrel stops at the finger");
        }

        [TestCase(0.95f, 1, Description = "One long frame fires every shot it covers.")]
        [TestCase(0.05f, 19)]
        [TestCase(0.019f, 50)]
        public void AHoldDuringTheRunFiresAtTheRateAlongTheBarrel(float frameTime, int frames)
        {
            // The finger is to the right, so the barrel is still turning from up while it fires.
            StartHolding(s_turretPosition + Vector2.right);
            _turret.Tick(0.01f);

            for (int i = 0; i < frames; i++)
            {
                _turret.Tick(frameTime);
            }

            // The shot at once, then 0.95 s at 6 shots/s: five more.
            Assert.That(_sink.Shots.Count, Is.EqualTo(6));
            Assert.That(_turret.Angle, Is.GreaterThan(0f), "the barrel hasn't reached the finger yet");
            foreach ((Vector2 origin, Vector2 direction, float angle) in _sink.Shots)
            {
                float radians = angle * Mathf.Deg2Rad;
                var barrel = new Vector2(Mathf.Cos(radians), Mathf.Sin(radians));
                Assert.That(Vector2.Distance(direction, barrel), Is.LessThan(Tolerance), "a shot goes along the barrel");
                Assert.That(Vector2.Distance(origin, s_turretPosition + barrel * BarrelLength), Is.LessThan(Tolerance), "a shot starts at the barrel's tip");
            }
        }

        [TestCase(Gate.Ready, Description = "A held finger before the run starts fires nothing.")]
        [TestCase(Gate.Released, Description = "No finger during the run fires nothing.")]
        [TestCase(Gate.Lost, Description = "A held finger after the run ends fires nothing.")]
        public void OutsideAHoldDuringTheRunTheTurretFiresNothing(Gate gate)
        {
            if (gate != Gate.Ready)
            {
                _input.Press();
            }

            if (gate == Gate.Lost)
            {
                _session.Lose();
            }

            _input.IsHeld = gate != Gate.Released;
            _input.Position = s_turretPosition + Vector2.right;

            _turret.Tick(1f);

            Assert.That(_sink.Shots, Is.Empty);
            Assert.That(_turret.IsAiming, Is.False);
            Assert.That(_turret.Angle, Is.EqualTo(90f), "the barrel doesn't turn");
        }

        [Test]
        public void TheFirstShotOfAHoldAfterAnIdleStretchStartsAtTheTip()
        {
            _input.Press();
            _turret.Tick(1f);
            _input.IsHeld = true;
            _input.Position = s_turretPosition + Vector2.up;

            _turret.Tick(0.1f);

            Assert.That(_sink.Ages, Is.EqualTo(new[] { 0f }), "one shot, fired now rather than a frame ago");
        }

        [Test]
        public void ARestartPointsTheBarrelUpAndTheNextHoldFiresAtOnce()
        {
            StartHolding(s_turretPosition + Vector2.right);
            _turret.Tick(0.5f);
            _turret.Tick(0.05f);
            _session.Lose();
            _session.UnscaledTick(_sessionConfig.RestartGuard);

            _input.Press();

            Assert.That(_session.State, Is.EqualTo(SessionState.Ready));
            Assert.That(_turret.Angle, Is.EqualTo(90f));
            Assert.That(_turret.IsAiming, Is.False);

            _input.Press();
            _sink.Shots.Clear();
            _turret.Tick(0.001f);
            Assert.That(_sink.Shots.Count, Is.EqualTo(1), "the cooldown of the last run is gone");
        }

        private static Vector2 Direction(float degrees)
        {
            float radians = degrees * Mathf.Deg2Rad;
            return new Vector2(Mathf.Cos(radians), Mathf.Sin(radians));
        }

        private void StartHolding(Vector2 finger)
        {
            _input.Press();
            _input.IsHeld = true;
            _input.Position = finger;
        }

        private sealed class RecordingSink : IBulletSink
        {
            // Each shot with the barrel's angle when it was fired.
            public List<(Vector2 Origin, Vector2 Direction, float Angle)> Shots { get; } = new List<(Vector2 Origin, Vector2 Direction, float Angle)>();

            public List<float> Ages { get; } = new List<float>();

            public TurretGun Turret { get; set; } = null!;

            public void Spawn(Vector2 origin, Vector2 direction, float age)
            {
                Shots.Add((origin, direction, Turret.Angle));
                Ages.Add(age);
            }
        }

        private sealed class IdentityFieldSpace : IFieldSpace
        {
            public Rect VisibleRect => new Rect(-10f, -10f, 20f, 20f);

            public Vector2 ScreenToWorld(Vector2 screen)
            {
                return screen;
            }
        }
    }
}
