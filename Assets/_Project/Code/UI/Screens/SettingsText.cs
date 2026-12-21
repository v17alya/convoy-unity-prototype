using System.Globalization;

namespace ConvoyPrototype.UI.Screens
{
    // The values the settings rows show: a range "6 – 8", a count "1", a multiplier "1.0×", a reach "±1", a rate
    // "8/s".
    public static class SettingsText
    {
        public static string Range(int low, int high)
        {
            return string.Format(CultureInfo.InvariantCulture, "{0} \u2013 {1}", low, high);
        }

        public static string Count(int value)
        {
            return value.ToString(CultureInfo.InvariantCulture);
        }

        public static string Multiplier(float value)
        {
            return value.ToString("0.0", CultureInfo.InvariantCulture) + "\u00d7";
        }

        public static string Reach(int value)
        {
            return "\u00b1" + value.ToString(CultureInfo.InvariantCulture);
        }

        public static string Rate(float value)
        {
            return value.ToString("0.#", CultureInfo.InvariantCulture) + "/s";
        }
    }
}
