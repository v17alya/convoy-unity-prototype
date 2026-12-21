using System.Collections.Generic;
using ConvoyPrototype.Game.Convoy;
using NUnit.Framework;
using UnityEditor;

namespace ConvoyPrototype.Game.Tests
{
    public sealed class ConvoyRosterTests
    {
        private ConvoyFixture _fixture = null!;
        private ConvoyRoster _roster = null!;
        private int _changes;

        [SetUp]
        public void SetUp()
        {
            _fixture = new ConvoyFixture();
            _roster = new ConvoyRoster(_fixture.Convoy, _fixture.Damage);
            _roster.Changed += OnRosterChanged;
        }

        [TearDown]
        public void TearDown()
        {
            _roster.Dispose();
            _fixture.Dispose();
        }

        [Test]
        public void TheRosterListsTheChainsModulesWithTheirKinds()
        {
            var light = new SerializedObject(_fixture.Light);
            light.FindProperty("_isExplosive").boolValue = true;
            light.ApplyModifiedPropertiesWithoutUndo();
            IReadOnlyList<ConvoyModule> modules = _fixture.Convoy.Modules;

            Assert.That(_roster.Total, Is.EqualTo(modules.Count));
            for (int i = 0; i < modules.Count; i++)
            {
                Assert.That(_roster.IsExplosive(i), Is.EqualTo(modules[i].Robot.IsExplosive).And.True, $"module {i}");
                Assert.That(_roster.IsDestroyed(i), Is.False, $"module {i}");
            }
        }

        [Test]
        public void ADestroyedModuleShowsDestroyedAndChangesTheRosterOnce()
        {
            _fixture.Input.Press();
            ConvoyModule module = _fixture.Convoy.Modules[2];

            _fixture.Damage.Hit(module, 1);
            Assert.That(_changes, Is.Zero, "a hit that leaves HP changes nothing");

            _fixture.Damage.Hit(module, module.Hp);
            Assert.That(_changes, Is.EqualTo(1));
            for (int i = 0; i < _roster.Total; i++)
            {
                Assert.That(_roster.IsDestroyed(i), Is.EqualTo(i == module.Index), $"module {i}");
            }

            Assert.That(_roster.DestroyedByExplosion, Is.Zero);
        }

        [Test]
        public void ARestartChangesTheRosterToTheNewChainWithNothingDestroyed()
        {
            _fixture.Input.Press();
            _fixture.Damage.Hit(_fixture.Convoy.Modules[0], _fixture.Convoy.Modules[0].Hp);
            _changes = 0;
            _fixture.Random.IsRangeHigh = true;

            _fixture.Restart();

            Assert.That(_changes, Is.EqualTo(1));
            Assert.That(_roster.Total, Is.EqualTo(_fixture.Tuning.RobotsMax));
            for (int i = 0; i < _roster.Total; i++)
            {
                Assert.That(_roster.IsDestroyed(i), Is.False, $"module {i}");
            }
        }

        private void OnRosterChanged()
        {
            _changes++;
        }
    }
}
