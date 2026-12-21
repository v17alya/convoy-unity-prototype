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

        [TestCase(0.25f, Description = "A linear blend over the background gives the sRGB blend at the design alpha on every channel.")]
        public void ABlendedVertexColourOverTheBackgroundMatchesAnSrgbBlend(float designAlpha)
        {
            Assume.That(QualitySettings.activeColorSpace, Is.EqualTo(ColorSpace.Linear));
            Color authored = _palette.Get(PaletteRole.Player);
            Color normalised = authored / MaxChannel(authored);
            Color background = _palette.Get(PaletteRole.Background);

            Color vertex = _palette.GetBlendedVertexColor(PaletteRole.Player, designAlpha);

            for (int channel = 0; channel < 3; channel++)
            {
                float linearBackground = Mathf.GammaToLinearSpace(background[channel]);
                float composite = Mathf.LinearToGammaSpace(linearBackground + vertex.a * (vertex[channel] - linearBackground));
                float expected = background[channel] + designAlpha * (normalised[channel] - background[channel]);
                Assert.That(composite, Is.EqualTo(expected).Within(1f / 255f), $"channel {channel}");
            }

            Assert.That(MaxChannel(vertex), Is.LessThanOrEqualTo(1f));
        }

        [TestCase(0f, 0f, Description = "No design alpha draws nothing.")]
        [TestCase(1f, 1f, Description = "A full design alpha stays opaque.")]
        public void ABlendedVertexColourKeepsTheEndsOfTheAlphaRange(float designAlpha, float expectedAlpha)
        {
            Color vertex = _palette.GetBlendedVertexColor(PaletteRole.Player, designAlpha);

            Assert.That(vertex.a, Is.EqualTo(expectedAlpha).Within(1e-4f));
        }

        private static float MaxChannel(Color color)
        {
            return Mathf.Max(color.r, Mathf.Max(color.g, color.b));
        }
    }
}
