using UnityEngine;

namespace ConvoyPrototype.UI.Screens
{
    // The rhythm of the HUD timer's warning: it starts at a threshold of seconds to impact and beats faster the closer
    // the impact is.
    public static class HudPulse
    {
        // Whether the timer warns: the impact is at or below the threshold. A threshold of 0 turns the warning off.
        public static bool IsWarning(float secondsLeft, float warnSeconds)
        {
            return warnSeconds > 0f && secondsLeft <= warnSeconds;
        }

        // Seconds from one beat to the next: the slow period at the threshold, the fast one at the impact, in a straight
        // line between. Zero where there is no beat: no warning, or a period of 0 turned off.
        public static float Period(float secondsLeft, float warnSeconds, float slow, float fast)
        {
            if (!IsWarning(secondsLeft, warnSeconds) || slow <= 0f || fast <= 0f)
            {
                return 0f;
            }

            return Mathf.Lerp(fast, slow, Mathf.Clamp01(secondsLeft / warnSeconds));
        }
    }
}
