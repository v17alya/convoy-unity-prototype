using System.Collections.Generic;
using ConvoyPrototype.Editor.Guards;
using NUnit.Framework;

namespace ConvoyPrototype.Editor.Tests
{
    // Every convoy config is within its ranges with its references set, every turret value is above 0, every robot
    // view has its parts wired, and every neon shape in a prefab or a build scene draws with a palette and a material.
    public sealed class ContentGuard
    {
        [Test]
        public void ConvoyConfigsAreValid()
        {
            List<string> found = ContentRules.CheckConvoyConfigs();
            Assert.That(found, Is.Empty, "Convoy configs:\n" + string.Join("\n", found));
        }

        [Test]
        public void TurretConfigsAreValid()
        {
            List<string> found = ContentRules.CheckTurretConfigs();
            Assert.That(found, Is.Empty, "Turret configs:\n" + string.Join("\n", found));
        }

        [Test]
        public void TuningDefaultsAreTheBalance()
        {
            List<string> found = ContentRules.CheckTuningDefaults();
            Assert.That(found, Is.Empty, "Tuning defaults:\n" + string.Join("\n", found));
        }

        [Test]
        public void RobotViewsAreWired()
        {
            List<string> found = ContentRules.CheckRobotViews();
            Assert.That(found, Is.Empty, "Robot views:\n" + string.Join("\n", found));
        }

        [Test]
        public void NeonShapesHaveAPaletteAndAMaterial()
        {
            List<string> found = ContentRules.CheckNeonShapes();
            Assert.That(found, Is.Empty, "Neon shapes:\n" + string.Join("\n", found));
        }
    }
}
