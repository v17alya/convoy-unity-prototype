using System.Collections.Generic;
using ConvoyPrototype.Game.Convoy;
using NUnit.Framework;
using SessionState = ConvoyPrototype.Game.Session.SessionState;

namespace ConvoyPrototype.Game.Tests
{
    public sealed class ConvoyDamageTests
    {
        private ConvoyFixture _fixture = null!;
        private List<ConvoyModule> _damaged = null!;
        private List<ConvoyModule> _destroyed = null!;

        [SetUp]
        public void SetUp()
        {
            _fixture = new ConvoyFixture();
            _damaged = new List<ConvoyModule>();
            _destroyed = new List<ConvoyModule>();
            _fixture.Damage.Damaged += _damaged.Add;
            _fixture.Damage.Destroyed += (module, _) => _destroyed.Add(module);
        }

        [TearDown]
        public void TearDown()
        {
            _fixture.Dispose();
        }

        [Test]
        public void AHitTakesItsDamageFromTheModulesHp()
        {
            ConvoyModule module = _fixture.Convoy.Modules[1];
            int full = module.Robot.Hp;

            _fixture.Damage.Hit(module, 1);

            Assert.That(module.Hp, Is.EqualTo(full - 1));
            Assert.That(module.IsAlive, Is.True);
            Assert.That(_damaged, Is.EqualTo(new[] { module }));
            Assert.That(_destroyed, Is.Empty);
        }

        [Test]
        public void TheHitThatEmptiesTheHpDestroysTheModuleAndLaterHitsAreIgnored()
        {
            ConvoyModule module = _fixture.Convoy.Modules[1];
            int full = module.Robot.Hp;
            _fixture.Damage.Hit(module, full - 1);

            _fixture.Damage.Hit(module, 1);
            Assert.That(module.IsAlive, Is.False);
            Assert.That(_destroyed, Is.EqualTo(new[] { module }));
            Assert.That(_damaged, Has.Count.EqualTo(2));

            _fixture.Damage.Hit(module, 1);
            Assert.That(module.Hp, Is.EqualTo(0), "a hit on a destroyed module takes nothing");
            Assert.That(_damaged, Has.Count.EqualTo(2));
            Assert.That(_destroyed, Has.Count.EqualTo(1));
        }

        [Test]
        public void TheKillOfTheLastLivingModuleWinsTheRun()
        {
            _fixture.Input.Press();
            IReadOnlyList<ConvoyModule> modules = _fixture.Convoy.Modules;
            for (int i = 1; i < modules.Count; i++)
            {
                _fixture.Damage.Hit(modules[i], modules[i].Hp);
            }

            _fixture.Damage.Hit(modules[0], modules[0].Hp);

            Assert.That(_fixture.Session.State, Is.EqualTo(SessionState.Won));
        }

        [Test]
        public void AKillThatLeavesAModuleAliveKeepsTheRunGoing()
        {
            _fixture.Input.Press();
            IReadOnlyList<ConvoyModule> modules = _fixture.Convoy.Modules;
            for (int i = 1; i < modules.Count; i++)
            {
                _fixture.Damage.Hit(modules[i], modules[i].Hp);
            }

            Assert.That(_destroyed, Has.Count.EqualTo(modules.Count - 1), "every module but the head was destroyed");
            Assert.That(_fixture.Session.State, Is.EqualTo(SessionState.Playing));
        }

        [Test]
        public void AKillAfterTheRunIsLostDoesNotWin()
        {
            _fixture.Input.Press();
            IReadOnlyList<ConvoyModule> modules = _fixture.Convoy.Modules;
            for (int i = 1; i < modules.Count; i++)
            {
                _fixture.Damage.Hit(modules[i], modules[i].Hp);
            }

            _fixture.Session.Lose();
            _fixture.Damage.Hit(modules[0], modules[0].Hp);

            Assert.That(modules[0].IsAlive, Is.False, "the last kill landed");
            Assert.That(_fixture.Session.State, Is.EqualTo(SessionState.Lost));
        }

        [Test]
        public void ARestartRollsModulesAtFullHp()
        {
            _fixture.Input.Press();
            IReadOnlyList<ConvoyModule> modules = _fixture.Convoy.Modules;
            _fixture.Damage.Hit(modules[0], 1);
            _fixture.Damage.Hit(modules[1], modules[1].Hp);
            Assert.That(modules[0].Hp, Is.EqualTo(modules[0].Robot.Hp - 1), "the hit landed before the restart");
            Assert.That(modules[1].IsAlive, Is.False, "the destroying hit landed before the restart");

            _fixture.Restart();

            Assert.That(modules, Is.Not.Empty);
            foreach (ConvoyModule module in modules)
            {
                Assert.That(module.Hp, Is.EqualTo(module.Robot.Hp), $"module {module.Index}");
                Assert.That(module.IsAlive, Is.True, $"module {module.Index}");
            }
        }
    }
}
