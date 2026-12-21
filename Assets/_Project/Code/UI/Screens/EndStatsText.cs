using System.Globalization;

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
            int percent = fired > 0 ? hits * Percent / fired : 0;
            return percent.ToString(CultureInfo.InvariantCulture) + "%";
        }

        public static string Destroyed(int destroyed, int total)
        {
            return Count(destroyed) + " / " + Count(total);
        }

        public static string Count(int count)
        {
            return count.ToString(CultureInfo.InvariantCulture);
        }
    }
}
