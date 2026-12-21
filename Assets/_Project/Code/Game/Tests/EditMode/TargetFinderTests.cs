using ConvoyPrototype.Game.Convoy;
using ConvoyPrototype.Game.Turret;
using NUnit.Framework;
using UnityEngine;

namespace ConvoyPrototype.Game.Tests
{
    // The fixture's robots sit on the X axis, a spacing apart, which is more than a robot's diameter.
    public sealed class TargetFinderTests
    {
        private ConvoyFixture _fixture = null!;

        [SetUp]
        public void SetUp()
        {
            _fixture = new ConvoyFixture();
        }

        [TearDown]
        public void TearDown()
        {
            _fixture.Dispose();
        }

        [Test]
        public void TheNearestOfTheModulesOnTheRayIsTheTarget()
        {
            var ray = new AimRay(new Vector2(10f, 0f), Vector2.left, 20f);
            int onRay = 0;
            foreach (ConvoyModule module in _fixture.Convoy.Modules)
            {
                if (SegmentCircle.FirstHit(ray.From, ray.To, module.Position, module.Robot.Radius, out _))
                {
                    onRay++;
                }
            }

            Assert.That(onRay, Is.GreaterThanOrEqualTo(2), "more than one module lies on the ray");

            ConvoyModule target = TargetFinder.Find(ray, _fixture.Convoy.Modules);

            Assert.That(target, Is.SameAs(_fixture.Convoy.Modules[0]));
        }

        [Test]
        public void ModulesBesideTheRayAreNotTheTarget()
        {
            Vector2 between = (_fixture.Convoy.Modules[1].Position + _fixture.Convoy.Modules[2].Position) * 0.5f;
            Assert.That(_fixture.Convoy.Modules[1].Position.x - between.x, Is.GreaterThan(_fixture.Light.Radius), "the gap is wider than a robot");
            var ray = new AimRay(between + new Vector2(0f, 5f), Vector2.down, 10f);

            ConvoyModule target = TargetFinder.Find(ray, _fixture.Convoy.Modules);

            Assert.That(target, Is.Null);
        }

        [Test]
        public void ADestroyedModuleIsNotTheTarget()
        {
            ConvoyModule nearest = _fixture.Convoy.Modules[0];
            _fixture.Damage.Hit(nearest, nearest.Hp, DamageCause.Shot);
            var ray = new AimRay(new Vector2(10f, 0f), Vector2.left, 20f);

            ConvoyModule target = TargetFinder.Find(ray, _fixture.Convoy.Modules);

            Assert.That(target, Is.SameAs(_fixture.Convoy.Modules[1]));
        }
    }
}
