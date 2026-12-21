using System;
using System.Collections.Generic;
using ConvoyPrototype.Game.Field;
using ConvoyPrototype.Game.Session;
using ConvoyPrototype.Game.Settings;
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
        private const float DegreesPerScreenHeight = 100f;

        private static readonly Vector2 s_turretPosition = new Vector2(1f, -2f);

        private SessionConfig _sessionConfig = null!;
        private TurretConfig _config = null!;
        private AimConfig _aimConfig = null!;
        private TuningConfig _tuningConfig = null!;
        private RunTuning _tuning = null!;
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
            config.FindProperty("_barrelLength").floatValue = BarrelLength;
            config.ApplyModifiedPropertiesWithoutUndo();

            _aimConfig = ScriptableObject.CreateInstance<AimConfig>();
            var aimConfig = new SerializedObject(_aimConfig);
            aimConfig.FindProperty("_degreesPerScreenHeight").floatValue = DegreesPerScreenHeight;
            aimConfig.ApplyModifiedPropertiesWithoutUndo();
            _tuningConfig = ScriptableObject.CreateInstance<TuningConfig>();
            _tuning = new RunTuning(_tuningConfig);
            _tuning.Pending.FireRate = FireRate;
            _tuning.Apply();

            _input = new FakeDragInput();
            _sink = new RecordingSink();
            _session = new GameSession(_input, _sessionConfig, Array.Empty<IRestartable>());
            _turret = new TurretGun(_session, _input, new IdentityFieldSpace(), _config, _aimConfig, _tuning, _sink);
            _sink.Turret = _turret;
        }

        [TearDown]
        public void TearDown()
        {
            _turret.Dispose();
            _session.Dispose();
            Object.DestroyImmediate(_tuningConfig);
            Object.DestroyImmediate(_aimConfig);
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

        [Test]
        public void EveryShotIsAnnouncedWithItsOriginAndDirection()
        {
            var announced = new List<(Vector2 Origin, Vector2 Direction)>();
            _turret.Fired += (origin, direction) => announced.Add((origin, direction));
            StartHolding(s_turretPosition + Vector2.right);

            _turret.Tick(0.01f);
            _turret.Tick(0.5f);

            Assert.That(announced.Count, Is.EqualTo(_sink.Shots.Count));
            Assert.That(announced.Count, Is.GreaterThan(1));
            for (int i = 0; i < announced.Count; i++)
            {
                Assert.That(announced[i].Origin, Is.EqualTo(_sink.Shots[i].Origin), $"shot {i}");
                Assert.That(announced[i].Direction, Is.EqualTo(_sink.Shots[i].Direction), $"shot {i}");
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

        [Test]
        public void TheTunedFireRateTakesHoldAtTheNextRestart()
        {
            StartHolding(s_turretPosition + Vector2.right);
            _tuning.Pending.FireRate = FireRate / 2f;
            _tuning.Apply();

            _turret.Tick(0.001f);
            _turret.Tick(0.9f);
            Assert.That(_sink.Shots.Count, Is.EqualTo(6), "the run in progress keeps its rate: the first shot and five more");

            _session.Lose();
            _session.UnscaledTick(_sessionConfig.RestartGuard);
            _input.Press();
            StartHolding(s_turretPosition + Vector2.right);
            _sink.Shots.Clear();
            _turret.Tick(0.001f);
            _turret.Tick(0.9f);

            Assert.That(_sink.Shots.Count, Is.EqualTo(3), "the first shot and two more at half the rate");
        }

        [Test]
        public void InDialModeTheBarrelFollowsTheDragNotTheFinger()
        {
            ApplyDialMode();
            StartHolding(s_turretPosition + (Vector2.right * 5f));

            _turret.Tick(0.5f);
            Assert.That(_turret.Angle, Is.EqualTo(90f), "a finger held still far right turned the barrel");
            Assert.That(_sink.Shots, Is.Not.Empty, "the hold doesn't fire");

            // A tenth of a screen height right turns 10 degrees at once, more than the turn speed allows in the frame.
            _input.Delta = new Vector2(0.1f, 0f);
            _turret.Tick(0.01f);
            Assert.That(_turret.Angle, Is.EqualTo(80f).Within(1e-3f), "the drag right didn't turn the barrel clockwise");
        }

        [Test]
        public void InDialModeTheAimRunsAlongTheBarrelPastTheTipAndTheField()
        {
            ApplyDialMode();
            StartHolding(s_turretPosition + Vector2.right);
            _input.Delta = new Vector2(-0.5f, 0f);

            _turret.Tick(0.01f);

            Vector2 toTarget = _turret.AimTarget - s_turretPosition;
            Assert.That(_turret.Angle, Is.EqualTo(140f).Within(1e-3f), "the drag left didn't turn the barrel");
            Assert.That(Vector2.Distance(toTarget.normalized, Direction(_turret.Angle)), Is.LessThan(Tolerance), "the aim isn't along the barrel");
            Assert.That(toTarget.magnitude, Is.GreaterThan(BarrelLength), "the aim ends before the tip");
            Assert.That(new IdentityFieldSpace().VisibleRect.Contains(_turret.AimTarget), Is.False, "the aim ends inside the field");
        }

        private static Vector2 Direction(float degrees)
        {
            float radians = degrees * Mathf.Deg2Rad;
            return new Vector2(Mathf.Cos(radians), Mathf.Sin(radians));
        }

        private void ApplyDialMode()
        {
            _tuning.Pending.Mode = ControlMode.Dial;
            _tuning.Apply();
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
