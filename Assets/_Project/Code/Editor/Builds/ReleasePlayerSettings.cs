using System;
using UnityEditor;
using UnityEditor.Build;

namespace ConvoyPrototype.Editor.Builds
{
    // The Player settings hold the fast values of a development build. A release build applies the optimized
    // ones for its own duration: disposing puts back what was there, so no settings file changes.
    public sealed class ReleasePlayerSettings : IDisposable
    {
        public const Il2CppCompilerConfiguration AndroidConfiguration = Il2CppCompilerConfiguration.Master;
        public const WebGLCompressionFormat WebCompression = WebGLCompressionFormat.Brotli;

        private readonly Il2CppCompilerConfiguration _previousAndroidConfiguration;
        private readonly WebGLCompressionFormat _previousWebCompression;
        private bool _isDisposed;

        private ReleasePlayerSettings()
        {
            _previousAndroidConfiguration = PlayerSettings.GetIl2CppCompilerConfiguration(NamedBuildTarget.Android);
            _previousWebCompression = PlayerSettings.WebGL.compressionFormat;
            PlayerSettings.SetIl2CppCompilerConfiguration(NamedBuildTarget.Android, AndroidConfiguration);
            PlayerSettings.WebGL.compressionFormat = WebCompression;
        }

        public static ReleasePlayerSettings Apply()
        {
            return new ReleasePlayerSettings();
        }

        public void Dispose()
        {
            if (_isDisposed)
            {
                return;
            }

            _isDisposed = true;
            PlayerSettings.SetIl2CppCompilerConfiguration(NamedBuildTarget.Android, _previousAndroidConfiguration);
            PlayerSettings.WebGL.compressionFormat = _previousWebCompression;
        }
    }
}
