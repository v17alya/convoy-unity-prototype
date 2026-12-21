using System.Globalization;
using UnityEngine;

namespace ConvoyPrototype.UI.Screens
{
    // The HUD's texts: the run timer as m:ss and the modules counter as remaining/total.
    public static class HudText
    {
        // The timer's slot fits 99:59; a longer run shows that.
        public const int MaxShownSeconds = (99 * SecondsPerMinute) + 59;

        private const int SecondsPerMinute = 60;
        private const string TwoDigits = "00";

        // The whole seconds the timer shows for a time: the timer's text changes only when this does.
        public static int ShownSecond(float seconds)
        {
            return Mathf.Clamp(Mathf.FloorToInt(seconds), 0, MaxShownSeconds);
        }

        public static string Timer(float seconds)
        {
            int shown = ShownSecond(seconds);
            int minutes = shown / SecondsPerMinute;
            int rest = shown % SecondsPerMinute;
            return minutes.ToString(CultureInfo.InvariantCulture) + ":" + rest.ToString(TwoDigits, CultureInfo.InvariantCulture);
        }

        public static string Counter(int remaining, int total)
        {
            return remaining.ToString(CultureInfo.InvariantCulture) + "/" + total.ToString(CultureInfo.InvariantCulture);
        }
    }
}
