using System.Collections.Generic;
using ConvoyPrototype.Game.Convoy;
using ConvoyPrototype.Game.Route;
using ConvoyPrototype.Game.Run;
using ConvoyPrototype.Game.Session;
using NUnit.Framework;
using UnityEngine;

namespace ConvoyPrototype.Game.Tests
{
    public sealed class ReactorDangerTests
    {
        private ConvoyFixture _fixture = null!;
        private PolylineRoute _route = null!;
        private ReactorDanger _danger = null!;

        [SetUp]
        public void SetUp()
        {
            _fixture = new ConvoyFixture();
            _route = new PolylineRoute(new List<Vector2> { Vector2.zero, new Vector2(100f, 0f) });
            _danger = new ReactorDanger(_fixture.Convoy, _route, _fixture.Session);
        }

        [TearDown]
        public void TearDown()
        {
            _fixture.Dispose();
        }

        [Test]
        public void TheTimeToImpactIsTheLivingLeadsDistanceLeftOverTheChainsSpeed()
        {
            _fixture.Input.Press();
            ConvoyModule head = _fixture.Convoy.Modules[0];

            Assert.That(_fixture.Session.State, Is.EqualTo(SessionState.Playing));
            Assert.That(_danger.SecondsToImpact, Is.EqualTo((_route.Length - head.Distance) / (_fixture.Level.Speed * _fixture.Tuning.ChainSpeed)).Within(1e-3f));
        }

        [Test]
        public void ATunedChainSpeedShortensTheTimeToImpact()
        {
            _fixture.Tuning.Pending.ChainSpeed = 2f;
            _fixture.Tuning.Apply();
            _fixture.Input.Press();
            _fixture.Restart();
            _fixture.Input.Press();
            ConvoyModule head = _fixture.Convoy.Modules[0];

            Assert.That(_fixture.Session.State, Is.EqualTo(SessionState.Playing));
            Assert.That(_danger.SecondsToImpact, Is.EqualTo((_route.Length - head.Distance) / (_fixture.Level.Speed * 2f)).Within(1e-3f));
        }

        [Test]
        public void ADestroyedHeadHandsTheLeadToTheNextLivingModule()
        {
            _fixture.Input.Press();
            ConvoyModule head = _fixture.Convoy.Modules[0];
            ConvoyModule next = _fixture.Convoy.Modules[1];
            float before = _danger.SecondsToImpact;

            _fixture.Damage.Hit(head, head.Hp);

            Assert.That(_fixture.Session.State, Is.EqualTo(SessionState.Playing), "Only the head is destroyed.");
            Assert.That(_danger.SecondsToImpact, Is.EqualTo((_route.Length - next.Distance) / (_fixture.Level.Speed * _fixture.Tuning.ChainSpeed)).Within(1e-3f));
            Assert.That(_danger.SecondsToImpact, Is.GreaterThan(before));
        }

        [Test]
        public void TheTimeShrinksAsTheChainMoves()
        {
            _fixture.Input.Press();
            float before = _danger.SecondsToImpact;

            _fixture.Convoy.Tick(1f);

            Assert.That(_fixture.Session.State, Is.EqualTo(SessionState.Playing));
            Assert.That(_danger.SecondsToImpact, Is.LessThan(before));
        }

        [Test]
        public void ThereIsNoImpactWhileNoRunIsPlayedOrAfterTheRunIsWon()
        {
            Assert.That(_fixture.Session.State, Is.EqualTo(SessionState.Ready));
            Assert.That(_danger.SecondsToImpact, Is.EqualTo(float.PositiveInfinity), "Ready");

            _fixture.Input.Press();
            foreach (ConvoyModule module in _fixture.Convoy.Modules)
            {
                _fixture.Damage.Hit(module, module.Hp);
            }

            Assert.That(_fixture.Session.State, Is.EqualTo(SessionState.Won));
            Assert.That(_danger.SecondsToImpact, Is.EqualTo(float.PositiveInfinity), "Won");
        }
    }
}
