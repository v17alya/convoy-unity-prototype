using System.Collections.Generic;
using ConvoyPrototype.Game.Convoy;
using ConvoyPrototype.Game.Settings;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

namespace ConvoyPrototype.Game.Tests
{
    // The convoy plays with the run's tuning: an applied value takes hold at the next restart, never in the run on.
    // The fire rate's row is in the turret's tests.
    public sealed class RunTuningReadTests
    {
        private TuningConfig _defaults = null!;
        private RunTuning _tuning = null!;
        private ConvoyFixture _fixture = null!;
        private ConvoyBlast _blast = null!;

        [SetUp]
        public void SetUp()
        {
            _defaults = ScriptableObject.CreateInstance<TuningConfig>();
            _tuning = new RunTuning(_defaults);
            _fixture = new ConvoyFixture(explosives: 1, explosiveHp: 1, tuning: _tuning);
            _blast = new ConvoyBlast(_fixture.Session, _fixture.Convoy, _fixture.Damage, _fixture.Blast, _fixture.Level, _tuning);
            _fixture.Input.Press();
        }

        [TearDown]
        public void TearDown()
        {
            _blast.Dispose();
            _fixture.Dispose();
            Object.DestroyImmediate(_defaults);
        }

        [Test]
        public void TheRobotsRangeSetsTheChainsLength()
        {
            int before = _fixture.Convoy.Modules.Count;
            int tuned = before - 2;
            _tuning.Pending.RobotsMin = tuned;
            _tuning.Pending.RobotsMax = tuned;
            _tuning.Apply();
            Assert.That(_fixture.Convoy.Modules.Count, Is.EqualTo(before), "the chain on the field keeps its length");

            Restart();

            Assert.That(_fixture.Convoy.Modules.Count, Is.EqualTo(tuned));
        }

        [Test]
        public void TheExplosivesCountSetsTheExplosivesInTheChain()
        {
            Assert.That(Explosives(), Is.EqualTo(_tuning.Explosives), "the defaults' count");
            _tuning.Pending.Explosives = 3;
            _tuning.Apply();

            Restart();

            Assert.That(Explosives(), Is.EqualTo(3));
        }

        [Test]
        public void TheChainSpeedScalesTheConvoysSpeed()
        {
            _tuning.Pending.ChainSpeed = 2f;
            _tuning.Apply();
            Assert.That(Moved(), Is.EqualTo(_fixture.Level.Speed * _defaults.ChainSpeed).Within(1e-5f), "the run on keeps its speed");

            Restart();

            Assert.That(Moved(), Is.EqualTo(_fixture.Level.Speed * 2f).Within(1e-5f));
        }

        [Test]
        public void TheRobotHpScalesEveryModulesHp()
        {
            _tuning.Pending.RobotHp = 1.5f;
            _tuning.Apply();
            Assert.That(_fixture.Convoy.Modules[0].Hp, Is.EqualTo(_fixture.Convoy.Modules[0].Robot.Hp), "the chain on the field keeps its HP");

            Restart();

            IReadOnlyList<ConvoyModule> modules = _fixture.Convoy.Modules;
            for (int i = 0; i < modules.Count; i++)
            {
                int expected = Mathf.RoundToInt(modules[i].Robot.Hp * 1.5f);
                Assert.That(modules[i].Hp, Is.EqualTo(expected), $"module {i}");
                Assert.That(modules[i].HpFraction, Is.EqualTo(1f), $"module {i} at full HP");
            }
        }

        [Test]
        public void TheBlastDamageIsWhatTheBlastTakes()
        {
            _tuning.Pending.BlastDamage = 2;
            _tuning.Apply();
            Assert.That(BlastLoss(0), Is.EqualTo(_defaults.BlastDamage), "the run on keeps its damage");

            Restart();

            Assert.That(BlastLoss(0), Is.EqualTo(2));
        }

        [Test]
        public void TheBlastReachIsHowFarTheBlastGoes()
        {
            _tuning.Pending.BlastReach = 2;
            _tuning.Apply();
            Assert.That(BlastLoss(3), Is.Zero, "the run on keeps its reach of one place");

            Restart();

            Assert.That(BlastLoss(3), Is.EqualTo(_tuning.BlastDamage), "two places from the explosive");
        }

        private void Restart()
        {
            _fixture.Restart();
            _fixture.Input.Press();
        }

        private int Explosives()
        {
            int count = 0;
            foreach (ConvoyModule module in _fixture.Convoy.Modules)
            {
                count += module.Robot.IsExplosive ? 1 : 0;
            }

            return count;
        }

        private float Moved()
        {
            ConvoyModule head = _fixture.Convoy.Modules[0];
            float before = head.Distance;
            _fixture.Convoy.Tick(1f);
            return head.Distance - before;
        }

        // The fixture's explosive is at place 1: kills it, lets the ring grow and gives what the module lost.
        private int BlastLoss(int index)
        {
            ConvoyModule module = _fixture.Convoy.Modules[index];
            int before = module.Hp;
            ConvoyModule explosive = _fixture.Convoy.Modules[1];
            _fixture.Damage.Hit(explosive, explosive.Hp);
            _blast.Tick(_fixture.Blast.RingTime * 2f);
            return before - module.Hp;
        }
    }
}
