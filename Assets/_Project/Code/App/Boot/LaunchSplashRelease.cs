using ConvoyPrototype.Shared.Ticking;
#if UNITY_ANDROID && !UNITY_EDITOR
using UnityEngine;
#endif

namespace ConvoyPrototype.App.Boot
{
    // Lets the Android launch screen go (LaunchSplashHold in Plugins/Android/LaunchSplash.androidlib) once the game
    // has drawn a few frames. Until then the launch icon covers the window, so no blank frame shows in between.
    public sealed class LaunchSplashRelease : ITickable
    {
        // Frames right after the first one may not be on screen yet.
        private const int FramesToWait = 5;

        private int _frames;

        public void Tick(float deltaTime)
        {
            if (_frames > FramesToWait)
            {
                return;
            }

            _frames++;
            if (_frames > FramesToWait)
            {
                Release();
            }
        }

        private static void Release()
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            using var hold = new AndroidJavaClass("com.vitaliinovosad.convoyprototype.launchsplash.LaunchSplashHold");
            hold.CallStatic("release");
#endif
        }
    }
}
