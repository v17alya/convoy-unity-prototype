using System.Collections.Generic;
using ConvoyPrototype.Game.Convoy;
using NUnit.Framework;
using UnityEngine;

namespace ConvoyPrototype.Game.Tests
{
    public sealed class LeadBadgeTests
    {
        // A level HP bar above the lead, the way the robot prefabs place theirs.
        private static readonly Rect s_bar = new Rect(-0.215f, 0.345f, 0.43f, 0.05f);

        private RobotConfig _robot = null;
        private LeadMarkConfig _config = null;
        private ConvoyModule _lead = null;
        private List<ConvoyModule> _modules = null;

        [SetUp]
        public void SetUp()
        {
            _robot = ScriptableObject.CreateInstance<RobotConfig>();
            _config = ScriptableObject.CreateInstance<LeadMarkConfig>();
            _lead = new ConvoyModule(0, _robot) { Position = Vector2.zero };
            _modules = new List<ConvoyModule> { _lead };
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_robot);
            Object.DestroyImmediate(_config);
        }

        [Test]
        public void TheBadgeTakesThePreferredAngleWhenItIsClear()
        {
            // A robot right below the lead is far from the upper arc.
            AddRobotAt(new Vector2(0f, -0.4f));

            float target = Target(0f, false);

            Assert.That(target, Is.EqualTo(_config.PreferredAngle));
            Assert.That(IsClear(target), Is.True, "the preferred spot covers the HP bar");
        }

        [Test]
        public void ARobotAtTheRightSpotSendsTheBadgeToTheLeftSpotNotOntoTheBar()
        {
            AddRobotAt(BadgeCentre(_config.PreferredAngle));

            float target = Target(0f, false);

            Assert.That(target, Is.GreaterThan(90f), "not on the left side");
            Assert.That(IsClear(target), Is.True, $"target {target}");
            Assert.That(IsClear(target - StepBetweenCandidates()), Is.False, $"target {target} is not the nearest clear one");
        }

        [Test]
        public void TheBadgeNeverTakesASpotOverTheBarWhileAClearOneExists()
        {
            // One robot at a time around the lead; whenever some candidate is clear, the chosen one is clear too.
            for (int i = 0; i < 72; i++)
            {
                _modules.RemoveRange(1, _modules.Count - 1);
                AddRobotAt(BadgeCentre(i * 5f));
                bool anyClear = false;
                for (int k = 0; k < _config.CandidateCount; k++)
                {
                    anyClear |= IsClear(_config.MinAngle + (k * StepBetweenCandidates()));
                }

                float target = Target(0f, false);
                if (anyClear)
                {
                    Assert.That(IsClear(target), Is.True, $"robot at {i * 5f}, target {target}");
                }
            }
        }

        [Test]
        public void TheBadgeNeverLeavesTheUpperArc()
        {
            // Robots all around the lead leave no clear angle; then, and for every single robot around, the target
            // stays on the arc.
            for (int i = 0; i < 12; i++)
            {
                AddRobotAt(BadgeCentre(i * 30f));
            }

            float crowded = Target(0f, false);
            Assert.That(crowded, Is.InRange(_config.MinAngle, _config.MaxAngle));

            for (int i = 0; i < 36; i++)
            {
                _modules.RemoveRange(1, _modules.Count - 1);
                AddRobotAt(BadgeCentre(i * 10f));
                float target = Target(0f, false);
                Assert.That(target, Is.InRange(_config.MinAngle, _config.MaxAngle), $"robot at {i * 10f}");
            }
        }

        [Test]
        public void TheBadgeKeepsItsTargetWhileItIsClear()
        {
            AddRobotAt(BadgeCentre(_config.PreferredAngle));
            float best = Target(0f, false);
            float current = best + 10f;
            Assume.That(IsClear(current), Is.True);

            float target = Target(current, true);

            Assert.That(target, Is.EqualTo(current));
        }

        [Test]
        public void ADisplacedBadgeReturnsOnlyAfterThePreferredSpotStaysClearForTheDwell()
        {
            // Nothing covers the preferred spot; the badge sits elsewhere from before.
            const float DeltaTime = 1f / 60f;
            float current = _config.MaxAngle - 10f;
            Assume.That(IsClear(current), Is.True);
            float clearTime = 0f;
            int frames = Mathf.CeilToInt(_config.ReturnDwell / DeltaTime) + 2;
            int returnedAt = -1;

            for (int i = 0; i < frames && returnedAt < 0; i++)
            {
                float target = LeadBadge.TargetAngle(_lead, _modules, s_bar, _config, current, true, ref clearTime, DeltaTime);
                if (target != current)
                {
                    Assert.That(target, Is.EqualTo(_config.PreferredAngle));
                    returnedAt = i;
                }
            }

            Assert.That(returnedAt, Is.GreaterThanOrEqualTo(0), "never returned");
            Assert.That((returnedAt + 1) * DeltaTime, Is.GreaterThanOrEqualTo(_config.ReturnDwell - 1e-4f));
        }

        [Test]
        public void TheBadgeMovesWithBoundedSpeedAndAccelerationAndReachesTheTarget()
        {
            // Targets that switch abruptly, as when a robot covers the spot. The damping keeps the per-frame turn
            // under the max speed, and the change of that turn from frame to frame under its own limit: velocity
            // moves by at most about 2/smoothTime of itself plus (2/smoothTime)^2 of the clamped gap per second,
            // which stays under 8 * maxSpeed / smoothTime.
            const float DeltaTime = 1f / 60f;
            float speedLimit = _config.MaxAngularSpeed * DeltaTime;
            float turnChangeLimit = 8f * _config.MaxAngularSpeed / _config.SmoothTime * DeltaTime * DeltaTime;
            float shown = _config.PreferredAngle;
            float velocity = 0f;
            float lastTurn = 0f;

            for (int i = 0; i < 400; i++)
            {
                float target = i < 60 ? _config.MaxAngle : i < 120 ? _config.MinAngle : _config.PreferredAngle;
                float next = LeadBadge.Step(shown, target, ref velocity, _config, DeltaTime);
                float turn = next - shown;
                Assert.That(Mathf.Abs(turn), Is.LessThanOrEqualTo(speedLimit + 1e-4f), $"speed at frame {i}");
                Assert.That(Mathf.Abs(turn - lastTurn), Is.LessThanOrEqualTo(turnChangeLimit + 1e-4f), $"acceleration at frame {i}");
                Assert.That(next, Is.InRange(_config.MinAngle, _config.MaxAngle), $"arc at frame {i}");
                lastTurn = turn;
                shown = next;
            }

            Assert.That(shown, Is.EqualTo(_config.PreferredAngle).Within(0.01f));
        }

        private float Target(float current, bool hasCurrent)
        {
            float clearTime = 0f;
            return LeadBadge.TargetAngle(_lead, _modules, s_bar, _config, current, hasCurrent, ref clearTime, 1f / 60f);
        }

        private Vector2 BadgeCentre(float angle)
        {
            return _lead.Position + LeadBadge.Offset(angle, _config.BadgeOffset);
        }

        private void AddRobotAt(Vector2 position)
        {
            _modules.Add(new ConvoyModule(_modules.Count, _robot) { Position = position });
        }

        // Clear of the HP bar and of every other robot.
        private bool IsClear(float angle)
        {
            Vector2 badge = BadgeCentre(angle);
            float dx = Mathf.Max(Mathf.Abs(badge.x - s_bar.center.x) - (s_bar.width / 2f), 0f);
            float dy = Mathf.Max(Mathf.Abs(badge.y - s_bar.center.y) - (s_bar.height / 2f), 0f);
            if (new Vector2(dx, dy).magnitude - _config.BadgeRadius <= _config.ClearanceMargin)
            {
                return false;
            }

            for (int i = 1; i < _modules.Count; i++)
            {
                float gap = Vector2.Distance(badge, _modules[i].Position) - _robot.Radius - _config.BadgeRadius;
                if (gap <= _config.ClearanceMargin)
                {
                    return false;
                }
            }

            return true;
        }

        private float StepBetweenCandidates()
        {
            return (_config.MaxAngle - _config.MinAngle) / (_config.CandidateCount - 1);
        }
    }
}
