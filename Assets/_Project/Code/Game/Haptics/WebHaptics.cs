#if UNITY_WEBGL && !UNITY_EDITOR
using System;
using System.Runtime.InteropServices;

namespace ConvoyPrototype.Game.Haptics
{
    // Browser vibrations through navigator.vibrate. A browser without it (Safari on iPhone) stays silent; a new
    // pattern cuts the one still playing, as the browser does.
    public sealed class WebHaptics : IHaptics
    {
        private readonly int[][] _patterns = new int[Enum.GetValues(typeof(HapticPattern)).Length][];

        public WebHaptics(HapticsConfig config)
        {
            foreach (HapticPattern pattern in Enum.GetValues(typeof(HapticPattern)))
            {
                _patterns[(int)pattern] = VibrationPattern.ToOnOffMilliseconds(config.For(pattern));
            }
        }

        public void Play(HapticPattern pattern)
        {
            int[] milliseconds = _patterns[(int)pattern];
            if (milliseconds.Length > 0)
            {
                ConvoyVibrate(milliseconds, milliseconds.Length);
            }
        }

        [DllImport("__Internal")]
        private static extern void ConvoyVibrate(int[] pattern, int length);
    }
}
#endif
