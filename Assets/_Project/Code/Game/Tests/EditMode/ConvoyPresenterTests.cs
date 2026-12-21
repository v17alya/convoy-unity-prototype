using ConvoyPrototype.Game.Convoy;
using ConvoyPrototype.Game.Palette;
using NUnit.Framework;
using UnityEditor;

namespace ConvoyPrototype.Game.Tests
{
    public sealed class ConvoyPresenterTests
    {
        private ConvoyFixture _fixture = null!;
        private FakeConvoyView _view = null!;
        private ConvoyPresenter _presenter = null!;

        [SetUp]
        public void SetUp()
        {
            _fixture = new ConvoyFixture();
            _view = new FakeConvoyView();
            _presenter = new ConvoyPresenter(_fixture.Convoy, _fixture.Damage, _fixture.Level, _fixture.Blast, _view, _fixture.Tuning);
            _fixture.Input.Press();
        }

        [TearDown]
        public void TearDown()
        {
            _presenter.Dispose();
            _fixture.Dispose();
        }

        [Test]
        public void AHitFlashesTheRobotForTheFlashTimeAndANewHitRestartsIt()
        {
            float flash = _fixture.Level.HitFlashTime;
            _fixture.Damage.Hit(_fixture.Convoy.Modules[1], 1);
            Assert.That(_view.Flashes[1], Is.True, "on at the hit");

            _presenter.LateTick(flash * 0.6f);
            Assert.That(_view.Flashes[1], Is.True, "on within the flash time");

            _fixture.Damage.Hit(_fixture.Convoy.Modules[1], 1);
            _presenter.LateTick(flash * 0.6f);
            Assert.That(_view.Flashes[1], Is.True, "the second hit restarted the flash");

            _presenter.LateTick(flash * 0.6f);
            Assert.That(_view.Flashes[1], Is.False, "off after the flash time");
            Assert.That(_view.Flashes[0], Is.False, "an unhit robot doesn't flash");
        }

        [TestCase(false, PaletteRole.Robot)]
        [TestCase(true, PaletteRole.Explosive)]
        public void AHitShowsTheHpBarFilledToTheHpLeftInTheRobotsColour(bool isExplosive, PaletteRole fillRole)
        {
            var light = new SerializedObject(_fixture.Light);
            light.FindProperty("_isExplosive").boolValue = isExplosive;
            light.ApplyModifiedPropertiesWithoutUndo();
            ConvoyModule module = _fixture.Convoy.Modules[1];
            Assert.That(_view.HpFractions[1], Is.Null, "no bar before the first hit");

            _fixture.Damage.Hit(module, 1);

            Assert.That(_view.HpFractions[1], Is.EqualTo((float)(module.Robot.Hp - 1) / module.Robot.Hp).Within(1e-5f));
            Assert.That(_view.FillRoles[1], Is.EqualTo(fillRole));
            Assert.That(_view.HpFractions[0], Is.Null, "an unhit robot shows no bar");
        }
    }
}
