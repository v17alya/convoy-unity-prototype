using System.Collections.Generic;
using ConvoyPrototype.Game.Convoy;
using NUnit.Framework;
using UnityEditor;
using SessionState = ConvoyPrototype.Game.Session.SessionState;

namespace ConvoyPrototype.Game.Tests
{
    // The fixture's chain has six light robots of 3 HP at places 0..5, the explosives at places 1, 2, ...
    public sealed class ConvoyBlastTests
    {
        private ConvoyFixture _fixture = null!;
        private ConvoyBlast _blast = null!;
        private ConvoyRoster _roster = null!;

        [TearDown]
        public void TearDown()
        {
            _roster.Dispose();
            _blast.Dispose();
            _fixture.Dispose();
        }

        [TestCase(1)]
        [TestCase(2)]
        public void ADeadExplosiveHitsEveryModuleWithinReachAndNoOneBeyond(int reach)
        {
            Start(explosives: 1, explosiveHp: 3, reach: reach, damage: 1, chain: true);
            IReadOnlyList<ConvoyModule> modules = _fixture.Convoy.Modules;

            Kill(1);
            Settle();

            for (int i = 0; i < modules.Count; i++)
            {
                if (i == 1)
                {
                    continue;
                }

                int expected = System.Math.Abs(i - 1) <= reach ? modules[i].Robot.Hp - 1 : modules[i].Robot.Hp;
                Assert.That(modules[i].Hp, Is.EqualTo(expected), $"module {i}");
            }
        }

        [Test]
        public void AGapInsideTheReachUsesUpReachLikeAModule()
        {
            Start(explosives: 1, explosiveHp: 3, reach: 2, damage: 1, chain: true);
            IReadOnlyList<ConvoyModule> modules = _fixture.Convoy.Modules;
            Kill(2);

            Kill(1);
            Settle();

            Assert.That(modules[3].Hp, Is.EqualTo(modules[3].Robot.Hp - 1), "two places away, the gap between");
            Assert.That(modules[4].Hp, Is.EqualTo(modules[4].Robot.Hp), "three places away: the gap doesn't extend the reach");
        }

        [TestCase(true)]
        [TestCase(false)]
        public void AnExplosiveDestroyedByABlastExplodesOnlyWithTheChainOn(bool chain)
        {
            Start(explosives: 2, explosiveHp: 3, reach: 1, damage: 3, chain: chain);
            IReadOnlyList<ConvoyModule> modules = _fixture.Convoy.Modules;

            Kill(1);
            Settle();

            Assert.That(modules[2].IsAlive, Is.False, "the explosive neighbour is destroyed by the first blast");
            Assert.That(modules[3].IsAlive, Is.EqualTo(!chain));
        }

        [Test]
        public void TwoExplosivesSideBySideEachExplodeOnce()
        {
            Start(explosives: 2, explosiveHp: 1, reach: 1, damage: 1, chain: true);
            IReadOnlyList<ConvoyModule> modules = _fixture.Convoy.Modules;

            Kill(1);
            Settle();

            Assert.That(modules[2].IsAlive, Is.False, "the second explosive is destroyed by the first");
            Assert.That(modules[0].Hp, Is.EqualTo(modules[0].Robot.Hp - 1), "hit by the first blast only");
            Assert.That(modules[3].Hp, Is.EqualTo(modules[3].Robot.Hp - 1), "hit by the second blast only");
            Assert.That(modules[4].Hp, Is.EqualTo(modules[4].Robot.Hp));
        }

        [Test]
        public void ModulesABlastDestroysCountAsDestroyedByExplosion()
        {
            Start(explosives: 1, explosiveHp: 3, reach: 1, damage: 3, chain: true);

            Kill(1);
            Settle();

            Assert.That(_roster.DestroyedByExplosion, Is.EqualTo(2), "both neighbours; the shot kill doesn't count");
        }

        [Test]
        public void TheLastModulesDyingInABlastWinOnceAfterTheBlastHasResolved()
        {
            Start(explosives: 1, explosiveHp: 3, reach: 1, damage: 3, chain: true);
            IReadOnlyList<ConvoyModule> modules = _fixture.Convoy.Modules;
            int destroyed = 0;
            var destroyedAtWins = new List<int>();
            _fixture.Damage.Destroyed += (_, _) => destroyed++;
            _fixture.Session.StateChanged += state =>
            {
                if (state == SessionState.Won)
                {
                    destroyedAtWins.Add(destroyed);
                }
            };
            Kill(3);
            Kill(4);
            Kill(5);

            Kill(1);
            Settle();

            Assert.That(_fixture.Session.State, Is.EqualTo(SessionState.Won));
            Assert.That(destroyedAtWins, Is.EqualTo(new[] { modules.Count }), "one win, after every destruction was raised");
        }

        [Test]
        public void TheRingHitsTheNearerNeighbourFirstAndTheFurtherWhenItGetsThere()
        {
            Start(explosives: 1, explosiveHp: 3, reach: 2, damage: 1, chain: true);
            IReadOnlyList<ConvoyModule> modules = _fixture.Convoy.Modules;

            Kill(1);
            Assert.That(modules[0].Hp, Is.EqualTo(modules[0].Robot.Hp), "nothing lands at the moment of the blast");

            // One place of spacing out of the reach plus the margin: the ring reaches the next places first.
            float onePlace = _fixture.Blast.RingTime / (2f + _fixture.Blast.RadiusMargin);
            _blast.Tick(onePlace * 1.05f);
            Assert.That(modules[0].Hp, Is.EqualTo(modules[0].Robot.Hp - 1), "one place away, reached");
            Assert.That(modules[2].Hp, Is.EqualTo(modules[2].Robot.Hp - 1), "one place away, reached");
            Assert.That(modules[3].Hp, Is.EqualTo(modules[3].Robot.Hp), "two places away, not yet");

            _blast.Tick(onePlace);
            Assert.That(modules[3].Hp, Is.EqualTo(modules[3].Robot.Hp - 1), "two places away, reached");
            Assert.That(_blast.Pending, Is.Zero, "every target hit, the ring is done");
        }

        [Test]
        public void TheRunIsWonOnlyWhenTheRingReachesTheLastModule()
        {
            Start(explosives: 1, explosiveHp: 3, reach: 2, damage: 3, chain: true);
            Kill(0);
            Kill(4);
            Kill(5);

            Kill(1);
            Assert.That(_fixture.Session.State, Is.EqualTo(SessionState.Playing), "the neighbours are alive until the ring reaches them");
            _blast.Tick(_fixture.Blast.RingTime * 0.4f);
            Assert.That(_fixture.Session.State, Is.EqualTo(SessionState.Playing), "the place two away is still alive");

            _blast.Tick(_fixture.Blast.RingTime);

            Assert.That(_fixture.Session.State, Is.EqualTo(SessionState.Won));
        }

        [Test]
        public void ARestartDropsTheRingsStillGrowing()
        {
            Start(explosives: 1, explosiveHp: 3, reach: 1, damage: 1, chain: true);
            Kill(1);
            Assert.That(_blast.Pending, Is.EqualTo(1));

            _fixture.Restart();
            _fixture.Input.Press();
            int hits = 0;
            _fixture.Damage.Damaged += _ => hits++;
            _blast.Tick(_fixture.Blast.RingTime * 2f);

            Assert.That(_blast.Pending, Is.Zero);
            Assert.That(hits, Is.Zero, "no hit lands after the restart, on the old chain or the new");
        }

        // The blast subscribes before the test's listeners, as it is made before them in the game.
        private void Start(int explosives, int explosiveHp, int reach, int damage, bool chain)
        {
            _fixture = new ConvoyFixture(explosives, explosiveHp);
            var blast = new SerializedObject(_fixture.Blast);
            blast.FindProperty("_chain").boolValue = chain;
            blast.ApplyModifiedPropertiesWithoutUndo();
            _fixture.Tuning.Pending.BlastReach = reach;
            _fixture.Tuning.Pending.BlastDamage = damage;
            _fixture.Tuning.Apply();
            _blast = new ConvoyBlast(_fixture.Session, _fixture.Convoy, _fixture.Damage, _fixture.Blast, _fixture.Level, _fixture.Tuning);
            _roster = new ConvoyRoster(_fixture.Convoy, _fixture.Damage);
            _fixture.Input.Press();
            Assert.That(_fixture.Convoy.Modules[1].Robot.IsExplosive, Is.True, "the fixture placed an explosive at 1");
        }

        private void Kill(int index)
        {
            ConvoyModule module = _fixture.Convoy.Modules[index];
            _fixture.Damage.Hit(module, module.Hp, DamageCause.Shot);
        }

        // Lets every growing ring, and the rings they set off, grow to the full.
        private void Settle()
        {
            for (int i = 0; i < 10 && _blast.Pending > 0; i++)
            {
                _blast.Tick(_fixture.Blast.RingTime);
            }
        }
    }
}
