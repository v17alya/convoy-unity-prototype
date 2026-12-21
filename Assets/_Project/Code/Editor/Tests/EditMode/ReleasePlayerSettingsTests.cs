using ConvoyPrototype.Editor.Builds;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.Build;

namespace ConvoyPrototype.Editor.Tests
{
    public sealed class ReleasePlayerSettingsTests
    {
        private Il2CppCompilerConfiguration _savedAndroidConfiguration;
        private WebGLCompressionFormat _savedWebCompression;

        [SetUp]
        public void SetUp()
        {
            _savedAndroidConfiguration = PlayerSettings.GetIl2CppCompilerConfiguration(NamedBuildTarget.Android);
            _savedWebCompression = PlayerSettings.WebGL.compressionFormat;
            PlayerSettings.SetIl2CppCompilerConfiguration(NamedBuildTarget.Android, Il2CppCompilerConfiguration.Debug);
            PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Disabled;
        }

        [TearDown]
        public void TearDown()
        {
            PlayerSettings.SetIl2CppCompilerConfiguration(NamedBuildTarget.Android, _savedAndroidConfiguration);
            PlayerSettings.WebGL.compressionFormat = _savedWebCompression;
        }

        [Test]
        public void ApplySetsTheReleaseValues()
        {
            using (ReleasePlayerSettings.Apply())
            {
                Assert.That(PlayerSettings.GetIl2CppCompilerConfiguration(NamedBuildTarget.Android), Is.EqualTo(ReleasePlayerSettings.AndroidConfiguration));
                Assert.That(PlayerSettings.WebGL.compressionFormat, Is.EqualTo(ReleasePlayerSettings.WebCompression));
            }
        }

        [Test]
        public void DisposeRestoresThePreviousValues()
        {
            ReleasePlayerSettings.Apply().Dispose();

            Assert.That(PlayerSettings.GetIl2CppCompilerConfiguration(NamedBuildTarget.Android), Is.EqualTo(Il2CppCompilerConfiguration.Debug));
            Assert.That(PlayerSettings.WebGL.compressionFormat, Is.EqualTo(WebGLCompressionFormat.Disabled));
        }
    }
}
