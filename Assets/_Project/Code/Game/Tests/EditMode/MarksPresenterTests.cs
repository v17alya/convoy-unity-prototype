using ConvoyPrototype.Game.Convoy;
using ConvoyPrototype.Game.Turret;
using NUnit.Framework;
using UnityEngine;
using SessionState = ConvoyPrototype.Game.Session.SessionState;

namespace ConvoyPrototype.Game.Tests
{
    // The turret config's defaults put the turret below the fixture's chain, which runs along the X axis.
    public sealed class MarksPresenterTests
    {
        private static readonly Rect s_visible = new Rect(-10f, -10f, 20f, 20f);

        private ConvoyFixture _fixture = null!;
        private TurretConfig _turret = null!;

        [SetUp]
        public void SetUp()
        {
            _fixture = new ConvoyFixture();
            _turret = ScriptableObject.CreateInstance<TurretConfig>();
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_turret);
            _fixture.Dispose();
        }

        [TestCase(SessionState.Ready)]
        [TestCase(SessionState.Won)]
        [TestCase(SessionState.Lost)]
        public void BothMarksAreHiddenOutsideARun(SessionState state)
        {
            Choose(state, true, _fixture.Convoy.Modules[2].Position, out ConvoyModule lead, out ConvoyModule target);

            Assert.That(lead, Is.Null);
            Assert.That(target, Is.Null);
        }

        [Test]
        public void TheTargetIsHiddenWhileNotAiming()
        {
            Choose(SessionState.Playing, false, _fixture.Convoy.Modules[2].Position, out ConvoyModule lead, out ConvoyModule target);

            Assert.That(lead, Is.Not.Null, "the lead still shows");
            Assert.That(target, Is.Null);
        }

        [Test]
        public void TheLeadMarkGoesOnTheChainsLeadAndTheTargetMarkOnTheAimedModule()
        {
            ConvoyModule head = _fixture.Convoy.Modules[0];
            _fixture.Damage.Hit(head, head.Hp, DamageCause.Shot);

            Choose(SessionState.Playing, true, _fixture.Convoy.Modules[2].Position, out ConvoyModule lead, out ConvoyModule target);

            Assert.That(lead, Is.SameAs(_fixture.Convoy.Modules[1]), "the next module leads once the head is dead");
            Assert.That(target, Is.SameAs(_fixture.Convoy.Modules[2]));
        }

        private void Choose(SessionState state, bool isAiming, Vector2 aimTarget, out ConvoyModule lead, out ConvoyModule target)
        {
            MarksPresenter.Choose(state, _fixture.Convoy, isAiming, aimTarget, _turret, s_visible, out lead, out target);
        }
    }
}
