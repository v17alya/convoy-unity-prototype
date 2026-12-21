using ConvoyPrototype.UI.Screens;
using NUnit.Framework;

namespace ConvoyPrototype.UI.Tests
{
    public sealed class ModuleRowTests
    {
        // The row's geometry in Hud.uss (.hud__modules): the largest step, the gap between two icons and the gap kept
        // before the counter. The relations below hold for any such values.
        private const float MaxStep = 58f;
        private const float Gap = 14f;
        private const float CounterGap = 40.5f;

        // Less than the gap, so a row that forgot the last icon's spare gap loses the full step.
        private const float Slack = 1f;

        // Float rounding of a sum of twelve steps.
        private const float Tolerance = 1e-3f;

        [Test]
        public void EightModulesWithRoomForEightKeepTheFullStep()
        {
            const int Count = 8;
            float room = (Count * MaxStep) - Gap + CounterGap + Slack;

            float step = ModuleRow.Step(Count, MaxStep, ModuleRow.Width(room, CounterGap, Gap));

            Assert.That(step, Is.EqualTo(MaxStep));
        }

        [Test]
        public void TwelveModulesFitTheRoomEightFullOnesTake()
        {
            // Exactly the room eight full steps take, so twelve icons must shrink to fit it.
            const int Count = 12;
            float room = (8 * MaxStep) - Gap + CounterGap;

            float rowWidth = ModuleRow.Width(room, CounterGap, Gap);
            float step = ModuleRow.Step(Count, MaxStep, rowWidth);
            float size = ModuleRow.Size(step, Gap);

            Assert.That(Count * step, Is.LessThanOrEqualTo(rowWidth));
            Assert.That(((Count - 1) * step) + size + CounterGap, Is.LessThanOrEqualTo(room + Tolerance),
                "The last icon runs into the counter's gap.");
            Assert.That(size, Is.GreaterThan(0f));
        }
    }
}
