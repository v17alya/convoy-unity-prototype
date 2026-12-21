using ConvoyPrototype.Game.Palette;
using NUnit.Framework;
using UnityEngine;

namespace ConvoyPrototype.Game.Tests
{
    public sealed class PaletteConfigTests
    {
        private PaletteConfig _palette = null!;

        [SetUp]
        public void SetUp()
        {
            _palette = ScriptableObject.CreateInstance<PaletteConfig>();
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_palette);
        }

        [TestCase(PaletteRole.Robot, true, Description = "An HDR role keeps its authored intensity, so it glows as much as authored.")]
        [TestCase(PaletteRole.Grid, false, Description = "A role within 0..1 goes through the gamma-to-linear curve.")]
        public void AVertexColourIsLinearAndKeepsAnHdrIntensity(PaletteRole role, bool isHdr)
        {
            Assume.That(QualitySettings.activeColorSpace, Is.EqualTo(ColorSpace.Linear));
            Color authored = _palette.Get(role);
            float authoredMax = MaxChannel(authored);
            Assume.That(authoredMax > 1f, Is.EqualTo(isHdr));

            Color vertex = _palette.GetVertexColor(role);

            float expectedMax = isHdr ? authoredMax : Mathf.GammaToLinearSpace(authoredMax);
            Assert.That(MaxChannel(vertex), Is.EqualTo(expectedMax).Within(1e-4f));
            Assert.That(vertex.a, Is.EqualTo(authored.a));
        }

        private static float MaxChannel(Color color)
        {
            return Mathf.Max(color.r, Mathf.Max(color.g, color.b));
        }
    }
}
