using ConvoyPrototype.Game.Settings;
using NUnit.Framework;
using UnityEngine;

namespace ConvoyPrototype.Game.Tests
{
    public sealed class RunTuningTests
    {
        private TuningConfig _defaults = null!;
        private RunTuning _tuning = null!;
        private int _changes;

        public enum Close
        {
            Apply = 0,
            Discard = 1,
        }

        [SetUp]
        public void SetUp()
        {
            _defaults = ScriptableObject.CreateInstance<TuningConfig>();
            _tuning = new RunTuning(_defaults);
            _changes = 0;
            _tuning.Changed += () => _changes++;
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_defaults);
        }

        [TestCase(Close.Apply, true, 1, Description = "OK applies the edits and tells the game.")]
        [TestCase(Close.Discard, false, 0, Description = "CLOSE drops the edits; the game keeps what it plays with.")]
        public void ClosingTheSettingsAppliesOrDropsTheEdits(Close close, bool isApplied, int changes)
        {
            TuningValues edited = Edited();
            TuningValues before = Applied();
            _tuning.Pending.CopyFrom(edited);

            if (close == Close.Apply)
            {
                _tuning.Apply();
            }
            else
            {
                _tuning.Discard();
            }

            TuningValues expected = isApplied ? edited : before;
            AssertSame(Applied(), expected, "applied");
            AssertSame(_tuning.Pending, expected, "pending");
            Assert.That(_changes, Is.EqualTo(changes), "Changed");
        }

        [Test]
        public void AResetSetsThePendingValuesToTheDefaultsWithoutApplyingThem()
        {
            TuningValues edited = Edited();
            _tuning.Pending.CopyFrom(edited);
            _tuning.Apply();
            _changes = 0;

            _tuning.ResetPendingToDefaults();

            var defaults = new TuningValues();
            defaults.CopyFrom(_defaults);
            Assert.That(defaults.Mode, Is.EqualTo(ControlMode.Point), "The defaults' control mode.");
            AssertSame(_tuning.Pending, defaults, "pending");
            AssertSame(Applied(), edited, "applied");
            Assert.That(_changes, Is.Zero, "Changed");
        }

        // Every value other than the defaults'.
        private TuningValues Edited()
        {
            return new TuningValues
            {
                Mode = ControlMode.Dial,
                RobotsMin = _defaults.RobotsMin + 1,
                RobotsMax = _defaults.RobotsMax + 2,
                Explosives = _defaults.Explosives + 1,
                ChainSpeed = _defaults.ChainSpeed + 0.5f,
                RobotHp = _defaults.RobotHp - 0.3f,
                BlastDamage = _defaults.BlastDamage + 1,
                BlastReach = _defaults.BlastReach + 1,
                FireRate = _defaults.FireRate - 3f,
            };
        }

        private TuningValues Applied()
        {
            return new TuningValues
            {
                Mode = _tuning.Mode,
                RobotsMin = _tuning.RobotsMin,
                RobotsMax = _tuning.RobotsMax,
                Explosives = _tuning.Explosives,
                ChainSpeed = _tuning.ChainSpeed,
                RobotHp = _tuning.RobotHp,
                BlastDamage = _tuning.BlastDamage,
                BlastReach = _tuning.BlastReach,
                FireRate = _tuning.FireRate,
            };
        }

        private static void AssertSame(TuningValues actual, TuningValues expected, string which)
        {
            Assert.That(actual.Mode, Is.EqualTo(expected.Mode), which + " mode");
            Assert.That(actual.RobotsMin, Is.EqualTo(expected.RobotsMin), which + " robots min");
            Assert.That(actual.RobotsMax, Is.EqualTo(expected.RobotsMax), which + " robots max");
            Assert.That(actual.Explosives, Is.EqualTo(expected.Explosives), which + " explosives");
            Assert.That(actual.ChainSpeed, Is.EqualTo(expected.ChainSpeed), which + " chain speed");
            Assert.That(actual.RobotHp, Is.EqualTo(expected.RobotHp), which + " robot HP");
            Assert.That(actual.BlastDamage, Is.EqualTo(expected.BlastDamage), which + " blast damage");
            Assert.That(actual.BlastReach, Is.EqualTo(expected.BlastReach), which + " blast reach");
            Assert.That(actual.FireRate, Is.EqualTo(expected.FireRate), which + " fire rate");
        }
    }
}
