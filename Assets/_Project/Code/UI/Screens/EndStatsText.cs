using System.Globalization;
using UnityEngine;

namespace ConvoyPrototype.UI.Screens
{
    // The end screen's stat values: the run's time as the HUD's timer shows it, the share of shots that hit in whole
    // percent rounded down, and the destroyed modules out of all.
    public static class EndStatsText
    {
        private const int Percent = 100;

        public static string Time(float seconds)
        {
            return HudText.Timer(seconds);
        }

        // A run with no shot fired reads 0%, not a division by zero.
        public static string Accuracy(int hits, int fired)
        {
            return Percentage(AccuracyPercent(hits, fired));
        }

        public static string Destroyed(int destroyed, int total)
        {
            return Count(destroyed) + " / " + Count(total);
        }

        public static string Count(int count)
        {
            return count.ToString(CultureInfo.InvariantCulture);
        }

        // The same texts while they count up: at progress 0 every value reads 0, at 1 the final text, and in between a
        // whole share of the final value rounded down, so a value never reads above its final one. The total stays.
        public static string Time(float seconds, float progress)
        {
            return Time(seconds * Mathf.Clamp01(progress));
        }

        public static string Accuracy(int hits, int fired, float progress)
        {
            return Percentage(Share(AccuracyPercent(hits, fired), progress));
        }

        public static string Destroyed(int destroyed, int total, float progress)
        {
            return Destroyed(Share(destroyed, progress), total);
        }

        public static string Count(int count, float progress)
        {
            return Count(Share(count, progress));
        }

        private static int AccuracyPercent(int hits, int fired)
        {
            return fired > 0 ? hits * Percent / fired : 0;
        }

        private static string Percentage(int percent)
        {
            return percent.ToString(CultureInfo.InvariantCulture) + "%";
        }

        private static int Share(int value, float progress)
        {
            float share = Mathf.Clamp01(progress);
            return share >= 1f ? value : Mathf.FloorToInt(value * share);
        }
    }
}
