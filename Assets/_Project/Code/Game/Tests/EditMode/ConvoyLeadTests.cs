using System.Collections.Generic;
using ConvoyPrototype.Game.Convoy;
using NUnit.Framework;

namespace ConvoyPrototype.Game.Tests
{
    public sealed class ConvoyLeadTests
    {
        private ConvoyFixture _fixture = null!;

        [SetUp]
        public void SetUp()
        {
            _fixture = new ConvoyFixture();
            _fixture.Input.Press();
        }

        [TearDown]
        public void TearDown()
        {
            _fixture.Dispose();
        }

        [Test]
        public void TheHeadLeadsARolledChain()
        {
            Assert.That(_fixture.Convoy.Lead, Is.SameAs(_fixture.Convoy.Modules[0]));
        }

        [Test]
        public void WhenTheLeadDiesTheNextModuleLeads()
        {
            Kill(0);

            Assert.That(_fixture.Convoy.Lead, Is.SameAs(_fixture.Convoy.Modules[1]));
        }

        [Test]
        public void TheLeadSkipsGapsToTheFurthestLivingModule()
        {
            Kill(1);
            Kill(0);

            Assert.That(_fixture.Convoy.Lead, Is.SameAs(_fixture.Convoy.Modules[2]));
        }

        [Test]
        public void ThereIsNoLeadOnceEveryModuleIsDead()
        {
            IReadOnlyList<ConvoyModule> modules = _fixture.Convoy.Modules;
            for (int i = 0; i < modules.Count; i++)
            {
                Kill(i);
            }

            Assert.That(_fixture.Convoy.Lead, Is.Null);
        }

        private void Kill(int index)
        {
            ConvoyModule module = _fixture.Convoy.Modules[index];
            _fixture.Damage.Hit(module, module.Hp, DamageCause.Shot);
        }
    }
}
